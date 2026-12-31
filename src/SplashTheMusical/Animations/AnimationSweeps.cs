using System.Globalization;

namespace SplashTheMusical.Animations;

/// <summary>
/// A gantt chart's plan as its document gives it, which <c>sweep</c> moves the playhead along: the first start, the last
/// end, each task's start and end by its element's id, and the dates a sweep may name.
/// </summary>
internal sealed class AnimationPlan(double start, double end, IReadOnlyDictionary<string, (double Start, double End)> tasks,
	Func<string, double?> parse, Func<double, string> format)
{
	public double Start { get; } = start;

	public double End { get; } = end;

	public IReadOnlyDictionary<string, (double Start, double End)> Tasks { get; } = tasks;

	/// <summary>The time of a date as the chart's <c>dateFormat</c> or ISO 8601 writes it, or <c>null</c>.</summary>
	public Func<string, double?> Parse { get; } = parse;

	/// <summary>A time as the expansion writes it, which <see cref="Parse"/> reads back.</summary>
	public Func<double, string> Format { get; } = format;
}

/// <summary>A task's bar as the layout draws it, which a sweep grows from its start.</summary>
internal sealed class SweepBar(double x, double y, double width, double height, double start, double end, bool grows, string? fill)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public double Start { get; } = start;

	public double End { get; } = end;

	/// <summary>Whether the bar grows, or shows whole once reached, as a milestone or a vertical marker does.</summary>
	public bool Grows { get; } = grows;

	/// <summary>The bar's fill, which its growth is drawn in, or <c>null</c>.</summary>
	public string? Fill { get; } = fill;
}

/// <summary>
/// A bar's start or end as an element of a set. It compares with <see cref="double.Equals(double)"/>, where NaN equals
/// NaN and 0 equals -0, as a set of doubles does in .NET and not in every target.
/// </summary>
internal readonly record struct SweepDate(double Value);

/// <summary>
/// A gantt chart as its layout draws it: where a time is along the axis, how far the playhead runs down, and each
/// task's bar by its element's id.
/// </summary>
internal sealed class SweepGeometry(Func<double, double> x, double top, double bottom, IReadOnlyDictionary<string, SweepBar> bars)
{
	public Func<double, double> X { get; } = x;

	public double Top { get; } = top;

	public double Bottom { get; } = bottom;

	public IReadOnlyDictionary<string, SweepBar> Bars { get; } = bars;
}

/// <summary>
/// The lowering of a <c>sweep</c> track after the layout, to what both players draw: a playhead, a line down the chart
/// that a translate track moves along the axis, and for each task a growth of its bar, a thick line along it that a dash
/// track draws from its start as the playhead passes, and a copy of its name, which shows from when the playhead reaches
/// the task. The task itself, its bar and its name, is hidden until the playhead has passed its end, and the growth and
/// the copy then hide.
/// </summary>
internal static class AnimationSweeps
{
	/// <summary>The width of the playhead's line.</summary>
	public const double PlayheadWidth = 2;

	/// <summary>The keys a segment of the sweep with an ease other than linear is sampled at.</summary>
	private const int EasedSamples = 16;

	private static readonly TimeSpan Step = TimeSpan.FromMilliseconds(1);

	public static void Lower(
		AnimationTrack track,
		SweepGeometry geometry,
		List<AnimationTrack> tracks,
		List<MessageOverlay> overlays,
		Func<AnimationElement, string, string> name)
	{
		var keys = new List<AnimationKeyframe>();
		foreach (var key in track.Keyframes)
		{
			if (key.Value is AnimationDate)
			{
				keys.Add(key);
			}
		}

		if (keys.Count == 0 || track.Elements.Count == 0)
		{
			return;
		}

		var bars = new List<AnimationElement>();
		var shapes = new List<SweepBar>();
		foreach (var element in track.Elements)
		{
			if (geometry.Bars.TryGetValue(element.Id, out var shape))
			{
				bars.Add(element);
				shapes.Add(shape);
			}
		}

		var samples = Samples(keys, shapes);
		var owner = track.Elements[0];
		var first = Date(keys, keys[0].At);
		var x0 = geometry.X(first);
		var playhead = Add(overlays, new MessageOverlay(name(owner, "playhead"), owner, MessageOverlayKind.Playhead)
		{
			Path = string.Create(CultureInfo.InvariantCulture, $"M{Round(x0)},{Round(geometry.Top)}V{Round(geometry.Bottom)}"),
			Width = PlayheadWidth,
			Token = new AnimationToken("", AnimationRole.Info),
		});
		if (keys[0].At > TimeSpan.Zero)
		{
			Add(tracks, playhead.Id, AnimationProperty.Opacity, [new(keys[0].At, Number(0), AnimationEase.Linear), new(keys[0].At + Step, Number(1), AnimationEase.Linear)]);
		}

		var moves = new List<AnimationKeyframe>(samples.Count);
		foreach (var t in samples)
		{
			moves.Add(new AnimationKeyframe(t, new AnimationPoint(Round(geometry.X(Date(keys, t)) - x0), 0), AnimationEase.Linear));
		}

		Add(tracks, playhead.Id, AnimationProperty.Translate, moves);

		foreach (var element in bars)
		{
			var bar = geometry.Bars[element.Id];
			bool Reached(double date) => bar.Grows ? date > bar.Start : date >= bar.Start;
			bool Whole(double date) => bar.Grows ? date >= bar.End : Reached(date);
			Add(tracks, track.Target, element, AnimationProperty.Opacity, Toggles(samples, t => Whole(Date(keys, t))));
			if (bar.Grows && bar.Width > 0)
			{
				var cover = Math.Ceiling(bar.Width) + 1;
				var middle = bar.Y + (bar.Height / 2);
				var growth = Add(overlays, new MessageOverlay(name(element, "grow"), element, MessageOverlayKind.Draw)
				{
					Path = string.Create(CultureInfo.InvariantCulture, $"M{Round(bar.X)},{Round(middle)}H{Round(bar.X + bar.Width)}"),
					Width = bar.Height,
					Stroke = bar.Fill,
				});
				var growing = Toggles(samples, t => Reached(Date(keys, t)) && !Whole(Date(keys, t)));
				Add(tracks, growth.Id, AnimationProperty.Opacity, growing);
				var dashes = new List<AnimationKeyframe>(samples.Count);
				foreach (var t in samples)
				{
					dashes.Add(new AnimationKeyframe(t, new AnimationDash([cover, cover], Round(cover - (Grown(bar, Date(keys, t)) * bar.Width))), AnimationEase.Linear));
				}

				Add(tracks, growth.Id, AnimationProperty.Dash, dashes);
			}

			var named = Add(overlays, new MessageOverlay(name(element, "name"), element, MessageOverlayKind.Name));
			Add(tracks, named.Id, AnimationProperty.Opacity, Toggles(samples, t => Reached(Date(keys, t)) && !Whole(Date(keys, t))));
		}
	}

	/// <summary>The share of a bar the playhead at <paramref name="date"/> has grown.</summary>
	private static double Grown(SweepBar bar, double date) =>
		bar.End > bar.Start ? Math.Clamp((date - bar.Start) / (bar.End - bar.Start), 0, 1) : date >= bar.Start ? 1 : 0;

	/// <summary>
	/// The times the lowering keys: each key's, each time the playhead passes a bar's start or end, and on an eased segment
	/// a time every sixteenth of it, in order.
	/// </summary>
	private static List<TimeSpan> Samples(List<AnimationKeyframe> keys, List<SweepBar> bars)
	{
		var times = new SortedSet<TimeSpan>();
		foreach (var key in keys)
		{
			times.Add(key.At);
		}

		var dates = new List<double>();
		var seen = new HashSet<SweepDate>();
		foreach (var bar in bars)
		{
			if (seen.Add(new SweepDate(bar.Start)))
			{
				dates.Add(bar.Start);
			}

			if (seen.Add(new SweepDate(bar.End)))
			{
				dates.Add(bar.End);
			}
		}
		for (var i = 1; i < keys.Count; i++)
		{
			var (from, to) = (keys[i - 1], keys[i]);
			var (d0, d1) = (((AnimationDate)from.Value).Time, ((AnimationDate)to.Value).Time);
			var span = to.At - from.At;
			if (span <= TimeSpan.Zero || d0 == d1)
			{
				continue;
			}

			if (to.Ease != AnimationEase.Linear)
			{
				for (var k = 1; k < EasedSamples; k++)
				{
					times.Add(from.At + Scale(span, k / (double)EasedSamples));
				}
			}

			foreach (var date in dates)
			{
				var share = (date - d0) / (d1 - d0);
				if (share > 0 && share < 1)
				{
					times.Add(from.At + Scale(span, Until(to.Ease, share)));
				}
			}
		}

		return [.. times];
	}

	/// <summary>The playhead's date at <paramref name="at"/>: the first key's before it, the last's after it, and eased between.</summary>
	private static double Date(List<AnimationKeyframe> keys, TimeSpan at)
	{
		if (at <= keys[0].At)
		{
			return ((AnimationDate)keys[0].Value).Time;
		}

		for (var i = 1; i < keys.Count; i++)
		{
			if (at <= keys[i].At)
			{
				var (from, to) = (keys[i - 1], keys[i]);
				var d0 = ((AnimationDate)from.Value).Time;
				var d1 = ((AnimationDate)to.Value).Time;
				var x = (at - from.At).Ticks / (double)(to.At - from.At).Ticks;
				return d0 + ((d1 - d0) * LayeredDocument.Ease(to.Ease, x));
			}
		}

		return ((AnimationDate)keys[^1].Value).Time;
	}

	/// <summary>The share of a segment's time at which its eased progress reaches <paramref name="share"/>.</summary>
	private static double Until(AnimationEase ease, double share)
	{
		double low = 0, high = 1;
		for (var i = 0; i < 48; i++)
		{
			var middle = (low + high) / 2;
			if (LayeredDocument.Ease(ease, middle) < share)
			{
				low = middle;
			}
			else
			{
				high = middle;
			}
		}

		return high;
	}

	/// <summary>
	/// An opacity of 1 while <paramref name="shown"/> holds and 0 while it does not, from the first time. Every passing
	/// of a start or an end is a sample, so the state holds between two samples and is read at their middle. A change at
	/// a sample steps in the millisecond before it, so the frame at that time shows it, and a change just after a
	/// sample, where the playhead leaves a start it stood on, steps in the millisecond after it.
	/// </summary>
	private static List<AnimationKeyframe> Toggles(List<TimeSpan> samples, Func<TimeSpan, bool> shown)
	{
		var keys = new List<AnimationKeyframe>();
		var was = shown(samples[0]);
		keys.Add(new(TimeSpan.Zero, Number(was ? 1 : 0), AnimationEase.Linear));
		for (var i = 0; i < samples.Count; i++)
		{
			Change(samples[i], before: true);
			if (i + 1 < samples.Count && samples[i + 1] - samples[i] > Step + Step)
			{
				Change(samples[i] + ((samples[i + 1] - samples[i]) / 2), before: false, from: samples[i]);
			}
		}

		return keys;

		void Change(TimeSpan at, bool before, TimeSpan from = default)
		{
			var now = shown(at);
			if (now == was)
			{
				return;
			}

			var (old, step) = before
				? (at - Step > keys[^1].At ? at - Step : keys[^1].At, at)
				: (from > keys[^1].At ? from : keys[^1].At, (from > keys[^1].At ? from : keys[^1].At) + Step);
			if (old > keys[^1].At)
			{
				keys.Add(new(old, Number(was ? 1 : 0), AnimationEase.Linear));
			}

			keys.Add(new(step > old ? step : old + Step, Number(now ? 1 : 0), AnimationEase.Linear));
			was = now;
		}
	}

	private static MessageOverlay Add(List<MessageOverlay> overlays, MessageOverlay overlay)
	{
		overlays.Add(overlay);
		return overlay;
	}

	private static void Add(List<AnimationTrack> tracks, string id, AnimationProperty property, List<AnimationKeyframe> keys) =>
		Add(tracks, id, new AnimationElement(id, AnimationElementKind.Overlay), property, keys);

	private static void Add(List<AnimationTrack> tracks, string target, AnimationElement element, AnimationProperty property, List<AnimationKeyframe> keys)
	{
		var kept = new List<AnimationKeyframe>(keys.Count);
		foreach (var key in keys)
		{
			if (kept.Count > 0 && key.At <= kept[^1].At)
			{
				var merged = kept[^1] with { Value = key.Value };
				kept[^1] = merged;
				continue;
			}

			// A key between two of the same value adds nothing.
			if (kept.Count >= 2 && kept[^1].Value.Equals(key.Value) && kept[^2].Value.Equals(key.Value))
			{
				kept[^1] = key;
				continue;
			}

			kept.Add(key);
		}

		if (kept.Count == 0)
		{
			return;
		}

		tracks.Add(new AnimationTrack
		{
			Target = target,
			Elements = [element],
			Property = property,
			Keyframes = kept,
			Begin = kept[0].At,
			End = kept[^1].At,
		});
	}

	private static TimeSpan Scale(TimeSpan time, double factor) => TimeSpan.FromTicks((long)Math.Round(time.Ticks * factor));

	private static double Round(double value) => Math.Round(value, 3);

	private static AnimationNumber Number(double value) => new(value);
}
