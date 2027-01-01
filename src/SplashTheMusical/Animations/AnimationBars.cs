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

	/// <summary>
	/// The plot's edge on the other side of <see cref="Base"/>, to which the bar of a value there grows, or <c>null</c> for
	/// a bar that only grows towards <see cref="Far"/>.
	/// </summary>
	public double? Back { get; init; }

	/// <summary>The fill inside <see cref="Fill"/>, which is then only the outline of the bar, or <c>null</c>.</summary>
	public string? Inner { get; init; }

	/// <summary>The width of the outline around <see cref="Inner"/>.</summary>
	public double Outline { get; init; }

	/// <summary>Whether the pill of a value stays in the plot, where it covers the end of a bar that reaches the plot's edge.</summary>
	public bool KeepsValuesInside { get; init; }

	/// <summary>
	/// How far the bar of <paramref name="value"/> reaches from its baseline, within the plot. It is under 0 for a value on
	/// the side of <see cref="Back"/>.
	/// </summary>
	public double Length(double value)
	{
		var reach = Horizontal ? At(value) - Base : Base - At(value);
		return double.IsFinite(reach) ? Math.Clamp(reach, -BackReach, Math.Abs(Far - Base)) : 0;
	}

	/// <summary>The room behind the baseline.</summary>
	public double BackReach => Back is { } back ? Math.Abs(back - Base) : 0;
}

/// <summary>
/// The lowering of a <c>value</c> track after the layout, to what both players draw: a growth of the bar, a thick line
/// from its baseline in its fill, which a dash track draws as long as the value reaches, and a pill with each value the
/// bar holds still at other than its own, beyond the end the value reaches. While the bar shows its own value and holds
/// still, the bar itself shows and the growth hides, so a chart that ends on its data ends on the still chart. A bar
/// whose values are on both sides of its baseline has a growth to each side, and one with an outline a second growth inside
/// the first.
/// </summary>
internal static class AnimationBars
{
	private static readonly TimeSpan Step = TimeSpan.FromMilliseconds(1);

	/// <summary>
	/// Lowers <paramref name="track"/>. A bar that <paramref name="source"/> also fades, as the focus of another bar does,
	/// gives its opacity to its growths and its pills, and <paramref name="merges"/> gets what multiplies the opacity of each
	/// of them, for <see cref="FocusLowering.MergeAll"/>, because an element takes one opacity track.
	/// </summary>
	public static void Lower(
		AnimationTrack track,
		IReadOnlyList<AnimationTrack> source,
		IReadOnlyDictionary<string, BarGeometry> bars,
		List<AnimationTrack> tracks,
		List<MessageOverlay> overlays,
		List<(AnimationElement Element, List<(TimeSpan At, double Factor)> Factor)> merges,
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

			Show(element, element, Toggles(spans, held => held.HasValue && held.Value == bar.Value));
			var (forward, backward) = (false, false);
			foreach (var key in keys)
			{
				var length = bar.Length(Value(key));
				(forward, backward) = (forward || length > 0, backward || length < 0);
			}

			if (forward || !backward)
			{
				Grow(bar, element, 1, backward);
			}

			if (backward)
			{
				Grow(bar, element, -1, forward);
			}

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
					Behind = length < 0,
					Limit = !bar.KeepsValuesInside ? null : length < 0 ? bar.Back : bar.Far,
				});
				Show(Overlay(pill.Id), element, Toggles(spans, held => held.HasValue && held.Value == value));
			}
		}

		void Show(AnimationElement shown, AnimationElement bar, List<AnimationKeyframe> toggles, bool under = false)
		{
			var fades = Fades(source, bar);
			if (fades.Count == 0)
			{
				Add(tracks, shown.Id, shown, AnimationProperty.Opacity, toggles);
				return;
			}

			if (shown != bar)
			{
				foreach (var fade in fades)
				{
					tracks.Add(fade with { Target = shown.Id, Elements = [shown], Keyframes = under ? Fainter(fade.Keyframes) : fade.Keyframes });
				}
			}

			var factor = new List<(TimeSpan At, double Factor)>(toggles.Count);
			foreach (var key in toggles)
			{
				factor.Add((key.At, Value(key)));
			}

			merges.Add((shown, factor));
		}

		void Grow(BarGeometry bar, AnimationElement element, int side, bool both)
		{
			Line(bar, element, side, both, bar.Fill, 0);
			if (bar.Inner is { } inner && bar.Thickness > 2 * bar.Outline)
			{
				Line(bar, element, side, both, inner, bar.Outline);
			}
		}

		// The line of a growth to one side, inset from the bar's outline. Its dash is the length of the value, and the gap after
		// it is longer than the line. When the values are on both sides, the line of each side hides while the value is on the
		// other one, which the longer gap leaves room for, so the two meet at the baseline in time.
		void Line(BarGeometry bar, AnimationElement element, int side, bool both, string? fill, double inset)
		{
			var far = side > 0 ? bar.Far : bar.Back ?? bar.Base;
			var reach = Math.Abs(far - bar.Base);
			var cover = Math.Ceiling(reach) + 1;
			var gap = both ? Math.Ceiling(bar.BackReach + Math.Abs(bar.Far - bar.Base) + (2 * inset)) + 1 : cover;
			var from = bar.Base + (inset * side * (bar.Horizontal ? 1 : -1));
			var growth = Add(overlays, new MessageOverlay(name(element, "grow"), element, MessageOverlayKind.Draw)
			{
				Path = bar.Horizontal
					? string.Create(CultureInfo.InvariantCulture, $"M{Round(from)},{Round(bar.Middle)}H{Round(far)}")
					: string.Create(CultureInfo.InvariantCulture, $"M{Round(bar.Middle)},{Round(from)}V{Round(far)}"),
				Width = bar.Thickness - (2 * inset),
				Stroke = fill,
			});
			Show(Overlay(growth.Id), element, Toggles(spans, held => !held.HasValue || held.Value != bar.Value), under: inset == 0 && bar.Inner is not null);
			var dashes = new List<AnimationKeyframe>(keys.Count);
			foreach (var key in keys)
			{
				var length = (bar.Length(Value(key)) * side) - (2 * inset);
				dashes.Add(new AnimationKeyframe(key.At, new AnimationDash([cover, gap], Round(cover - (both ? length : Math.Max(0, length)))), key.Ease));
			}

			Add(tracks, growth.Id, Overlay(growth.Id), AnimationProperty.Dash, dashes);
		}
	}

	/// <summary>The opacity tracks of <paramref name="source"/> that change <paramref name="element"/>.</summary>
	private static List<AnimationTrack> Fades(IReadOnlyList<AnimationTrack> source, AnimationElement element)
	{
		var fades = new List<AnimationTrack>();
		foreach (var track in source)
		{
			if (track.Property == AnimationProperty.Opacity && track.Keyframes.Count > 0 && AnimationMessages.Holds(track.Elements, element))
			{
				fades.Add(track);
			}
		}

		return fades;
	}

	/// <summary>
	/// The keys of a fade for the outline under a pale growth, whose colour would show through the growth while both are
	/// half transparent.
	/// </summary>
	private static List<AnimationKeyframe> Fainter(IReadOnlyList<AnimationKeyframe> keys)
	{
		var fainter = new List<AnimationKeyframe>(keys.Count);
		foreach (var key in keys)
		{
			fainter.Add(key.Value is AnimationNumber number ? new AnimationKeyframe(key.At, Number(number.Value * number.Value), key.Ease) : key);
		}

		return fainter;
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
