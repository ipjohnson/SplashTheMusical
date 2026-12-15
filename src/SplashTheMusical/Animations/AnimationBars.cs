using System.Globalization;
using System.Linq;
using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Animations;

/// <summary>A bar of an XY chart as its layout draws it, which a <c>value</c> track grows from its baseline.</summary>
/// <param name="Middle">The bar's middle across its length: its centre's x when it stands, its y when it lies.</param>
/// <param name="Thickness">The bar's width when it stands, its height when it lies.</param>
/// <param name="Horizontal">Whether the bar lies, growing to the right, rather than standing, growing up.</param>
/// <param name="Base">Where the bar starts along the value axis: the plot's bottom, or its left when it lies.</param>
/// <param name="Far">The plot's other edge along the value axis, past which a growth does not reach.</param>
/// <param name="At">Where a value is along the value axis.</param>
/// <param name="Fill">The bar's fill, which its growth is drawn in, or <c>null</c>.</param>
/// <param name="Value">The value the source gives the bar.</param>
internal sealed record BarGeometry(double Middle, double Thickness, bool Horizontal, double Base, double Far, Func<double, double> At, string? Fill, double Value)
{
	/// <summary>How far the bar of <paramref name="value"/> reaches from its baseline, within the plot.</summary>
	public double Length(double value)
	{
		var reach = Horizontal ? At(value) - Base : Base - At(value);
		return double.IsFinite(reach) ? Math.Clamp(reach, 0, Math.Abs(Far - Base)) : 0;
	}
}

/// <summary>A module whose bars a <c>value</c> track grows.</summary>
internal interface IBarRenderer
{
	/// <summary>Each bar <paramref name="layout"/> draws, by its element's id.</summary>
	IReadOnlyDictionary<string, BarGeometry> Bars(DiagramLayout layout);
}

/// <summary>
/// The lowering of a <c>value</c> track after the layout, to what both players draw: a growth of the bar, a thick line
/// from its baseline in its fill, which a dash track draws as long as the value reaches, and a pill with each value the
/// bar holds still at other than its own, beyond the end the value reaches. While the bar shows its own value and holds
/// still, the bar itself shows and the growth hides, so a chart that ends on its data ends on the still chart.
/// </summary>
internal static class AnimationBars
{
	private static readonly TimeSpan Step = TimeSpan.FromMilliseconds(1);

	public static void Lower(
		AnimationTrack track,
		IReadOnlyDictionary<string, BarGeometry> bars,
		List<AnimationTrack> tracks,
		List<MessageOverlay> overlays,
		Func<AnimationElement, string, string> name)
	{
		var keys = track.Keyframes.Where(k => k.Value is AnimationNumber).ToList();
		if (keys.Count == 0)
		{
			return;
		}

		// The spans between the keys' times, each with the value it holds, or null while the value moves.
		var times = keys.Select(k => k.At).Distinct().ToList();
		var spans = new List<(TimeSpan From, double? Held)>();
		if (times[0] > TimeSpan.Zero)
		{
			spans.Add((TimeSpan.Zero, Value(keys[0])));
		}

		for (var i = 0; i < times.Count; i++)
		{
			var last = Value(keys.Last(k => k.At == times[i]));
			var holds = i + 1 == times.Count || Value(keys.First(k => k.At == times[i + 1])) == last;
			spans.Add((times[i], holds ? last : null));
		}

		foreach (var element in track.Elements)
		{
			if (!bars.TryGetValue(element.Id, out var bar))
			{
				continue;
			}

			var reach = Math.Abs(bar.Far - bar.Base);
			var cover = Math.Ceiling(reach) + 1;
			var path = bar.Horizontal
				? string.Create(CultureInfo.InvariantCulture, $"M{Round(bar.Base)},{Round(bar.Middle)}H{Round(bar.Far)}")
				: string.Create(CultureInfo.InvariantCulture, $"M{Round(bar.Middle)},{Round(bar.Base)}V{Round(bar.Far)}");
			var growth = Add(overlays, new MessageOverlay(name(element, "grow"), element, MessageOverlayKind.Draw)
			{
				Path = path,
				Width = bar.Thickness,
				Stroke = bar.Fill,
			});
			Add(tracks, element.Id, element, AnimationProperty.Opacity, Toggles(spans, held => held == bar.Value));
			Add(tracks, growth.Id, Overlay(growth.Id), AnimationProperty.Opacity, Toggles(spans, held => held != bar.Value));
			Add(tracks, growth.Id, Overlay(growth.Id), AnimationProperty.Dash, [.. keys.Select(k => new AnimationKeyframe(k.At, new AnimationDash([cover, cover], Round(cover - bar.Length(Value(k)))), k.Ease))]);

			foreach (var value in spans.Select(s => s.Held).OfType<double>().Where(v => v != bar.Value).Distinct())
			{
				var length = bar.Length(value);
				var pill = Add(overlays, new MessageOverlay(name(element, "value"), element, MessageOverlayKind.Value)
				{
					Token = new AnimationToken(JsNumber.ToString(value), null),
					Start = bar.Horizontal ? (Round(bar.Base + length), Round(bar.Middle)) : (Round(bar.Middle), Round(bar.Base - length)),
					Beside = bar.Horizontal,
				});
				Add(tracks, pill.Id, Overlay(pill.Id), AnimationProperty.Opacity, Toggles(spans, held => held == value));
			}
		}
	}

	private static double Value(AnimationKeyframe key) => ((AnimationNumber)key.Value).Value;

	/// <summary>
	/// An opacity of 1 over the spans whose value <paramref name="shown"/> takes and 0 over the others, stepping in the
	/// millisecond after a span begins.
	/// </summary>
	private static List<AnimationKeyframe> Toggles(List<(TimeSpan From, double? Held)> spans, Func<double?, bool> shown)
	{
		var was = shown(spans[0].Held);
		var keys = new List<AnimationKeyframe> { new(TimeSpan.Zero, Number(was ? 1 : 0), AnimationEase.Linear) };
		foreach (var (from, held) in spans.Skip(1))
		{
			var now = shown(held);
			if (now != was)
			{
				if (from > keys[^1].At)
				{
					keys.Add(new(from, Number(was ? 1 : 0), AnimationEase.Linear));
				}

				keys.Add(new(from + Step, Number(now ? 1 : 0), AnimationEase.Linear));
				was = now;
			}
		}

		return keys;
	}

	private static AnimationElement Overlay(string id) => new(id, AnimationElementKind.Overlay);

	private static MessageOverlay Add(List<MessageOverlay> overlays, MessageOverlay overlay)
	{
		overlays.Add(overlay);
		return overlay;
	}

	private static void Add(List<AnimationTrack> tracks, string target, AnimationElement element, AnimationProperty property, List<AnimationKeyframe> keys)
	{
		// A track that never changes from a shown element's rest adds nothing.
		if (property == AnimationProperty.Opacity && keys.TrueForAll(k => k.Value is AnimationNumber { Value: 1 }))
		{
			return;
		}

		tracks.Add(new AnimationTrack
		{
			Target = target,
			Elements = [element],
			Property = property,
			Keyframes = keys,
			Begin = keys[0].At,
			End = keys[^1].At,
		});
	}

	private static double Round(double value) => Math.Round(value, 3);

	private static AnimationNumber Number(double value) => new(value);
}
