using System.Globalization;
using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Animations;

/// <summary>A bar of an XY chart as its layout draws it, which a <c>value</c> track grows from its baseline.</summary>
internal sealed class BarGeometry(double middle, double thickness, bool horizontal, double @base, double far, Func<double, double> at, string? fill,
	double value)
{
	/// <summary>The bar's middle across its length: its centre's x when it stands, its y when it lies.</summary>
	public double Middle { get; } = middle;

	/// <summary>The bar's width when it stands, its height when it lies.</summary>
	public double Thickness { get; } = thickness;

	/// <summary>Whether the bar lies, growing to the right, rather than standing, growing up.</summary>
	public bool Horizontal { get; } = horizontal;

	/// <summary>Where the bar starts along the value axis: the plot's bottom, or its left when it lies.</summary>
	public double Base { get; } = @base;

	/// <summary>The plot's other edge along the value axis, past which a growth does not reach.</summary>
	public double Far { get; } = far;

	/// <summary>Where a value is along the value axis.</summary>
	public Func<double, double> At { get; } = at;

	/// <summary>The bar's fill, which its growth is drawn in, or <c>null</c>.</summary>
	public string? Fill { get; } = fill;

	/// <summary>The value the source gives the bar.</summary>
	public double Value { get; } = value;

	/// <summary>How far the bar of <paramref name="value"/> reaches from its baseline, within the plot.</summary>
	public double Length(double value)
	{
		var reach = Horizontal ? At(value) - Base : Base - At(value);
		return double.IsFinite(reach) ? Math.Clamp(reach, 0, Math.Abs(Far - Base)) : 0;
	}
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
		var keys = new List<AnimationKeyframe>();
		foreach (var key in track.Keyframes)
		{
			if (key.Value is AnimationNumber)
			{
				keys.Add(key);
			}
		}

		if (keys.Count == 0)
		{
			return;
		}

		// The spans between the keys' times, each with the value it holds, or null while the value moves.
		var times = new List<TimeSpan>();
		var seen = new HashSet<TimeSpan>();
		foreach (var key in keys)
		{
			if (seen.Add(key.At))
			{
				times.Add(key.At);
			}
		}

		var spans = new List<(TimeSpan From, double? Held)>();
		if (times[0] > TimeSpan.Zero)
		{
			spans.Add((TimeSpan.Zero, Value(keys[0])));
		}

		for (var i = 0; i < times.Count; i++)
		{
			var last = Value(LastAt(keys, times[i]));
			var holds = i + 1 == times.Count || Value(FirstAt(keys, times[i + 1])) == last;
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
			Add(tracks, element.Id, element, AnimationProperty.Opacity, Toggles(spans, held => held.HasValue && held.Value == bar.Value));
			Add(tracks, growth.Id, Overlay(growth.Id), AnimationProperty.Opacity, Toggles(spans, held => !held.HasValue || held.Value != bar.Value));
			var dashes = new List<AnimationKeyframe>(keys.Count);
			foreach (var key in keys)
			{
				dashes.Add(new AnimationKeyframe(key.At, new AnimationDash([cover, cover], Round(cover - bar.Length(Value(key)))), key.Ease));
			}

			Add(tracks, growth.Id, Overlay(growth.Id), AnimationProperty.Dash, dashes);

			var values = new List<double>();
			foreach (var (_, held) in spans)
			{
				if (held is { } value && value != bar.Value && !values.Contains(value))
				{
					values.Add(value);
				}
			}

			foreach (var value in values)
			{
				var length = bar.Length(value);
				var pill = Add(overlays, new MessageOverlay(name(element, "value"), element, MessageOverlayKind.Value)
				{
					Token = new AnimationToken(JsNumber.ToString(value), null),
					Start = bar.Horizontal ? (Round(bar.Base + length), Round(bar.Middle)) : (Round(bar.Middle), Round(bar.Base - length)),
					Beside = bar.Horizontal,
				});
				Add(tracks, pill.Id, Overlay(pill.Id), AnimationProperty.Opacity, Toggles(spans, held => held.HasValue && held.Value == value));
			}
		}
	}

	private static double Value(AnimationKeyframe key) => ((AnimationNumber)key.Value).Value;

	private static AnimationKeyframe FirstAt(List<AnimationKeyframe> keys, TimeSpan at)
	{
		foreach (var key in keys)
		{
			if (key.At == at)
			{
				return key;
			}
		}

		throw new InvalidOperationException("No key is at the time.");
	}

	private static AnimationKeyframe LastAt(List<AnimationKeyframe> keys, TimeSpan at)
	{
		for (var i = keys.Count - 1; i >= 0; i--)
		{
			if (keys[i].At == at)
			{
				return keys[i];
			}
		}

		throw new InvalidOperationException("No key is at the time.");
	}

	/// <summary>
	/// An opacity of 1 over the spans whose value <paramref name="shown"/> takes and 0 over the others, stepping in the
	/// millisecond after a span begins.
	/// </summary>
	private static List<AnimationKeyframe> Toggles(List<(TimeSpan From, double? Held)> spans, Func<double?, bool> shown)
	{
		var was = shown(spans[0].Held);
		var keys = new List<AnimationKeyframe> { new(TimeSpan.Zero, Number(was ? 1 : 0), AnimationEase.Linear) };
		for (var i = 1; i < spans.Count; i++)
		{
			var (from, held) = spans[i];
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
