using System.Globalization;
using System.Text;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Animations;

internal sealed partial class LayeredDocument
{
	private PathSampler?[]? _samplers;

	/// <summary>
	/// The still with each layer's tracks at <paramref name="time"/>: a layer that is not at rest is wrapped in a <c>g</c>
	/// with its opacity and transform, its redrawn shape gets its paint, and a running travel draws its highlight and dot
	/// after the shape. A layer at rest leaves its bytes as they are.
	/// </summary>
	public string FrameAt(TimeSpan time)
	{
		var events = new List<(int At, int Order, int Layer, LayerSpan Span)>();
		var states = new LayerState[Layers.Count];
		for (var i = 0; i < Layers.Count; i++)
		{
			states[i] = State(Layers[i], time);
			var layer = Layers[i];
			if (states[i].Wraps)
			{
				foreach (var span in layer.Spans)
				{
					events.Add((span.Start, 2, i, span));
					events.Add((span.End, 1, i, span));
				}
			}

			if (layer.Geometry is { } geometry && geometry.End > 0)
			{
				if (states[i].Paint.Count > 0)
				{
					events.Add((geometry.TagStart, 3, i, default));
				}

				if (states[i].Marks.Count > 0)
				{
					events.Add((geometry.End, 0, i, default));
				}
			}
		}

		events.Sort((a, b) => a.At != b.At ? a.At.CompareTo(b.At) : a.Order != b.Order ? a.Order.CompareTo(b.Order) : a.Layer.CompareTo(b.Layer));
		var output = new StringBuilder(_still.Length + (events.Count * 64));
		var at = 0;
		if (ViewAt(time) is { } view)
		{
			var root = Parts[0].Root;
			output.Append(MovedRoot(Encoding.UTF8.GetString(_still, root.Start, root.TagEnd - root.Start), view));
			at = root.TagEnd;
		}
		foreach (var (position, order, index, span) in events)
		{
			Append(output, at, position);
			at = position;
			var state = states[index];
			switch (order)
			{
				case 0:
					WriteMarks(output, Layers[index], state);
					break;
				case 1:
					output.Append("</g>");
					break;
				case 2:
					WriteWrapper(output, Layers[index], state, span);
					break;
				default:
					var geometry = Layers[index].Geometry!;
					RewriteTag(output, _still.AsSpan(geometry.TagStart, geometry.TagEnd - geometry.TagStart), state.Paint);
					at = geometry.TagEnd;
					break;
			}
		}

		Append(output, at, _still.Length);
		return output.ToString();
	}

	/// <summary>The view's transform at the time, read from its keys as a track's, or <c>null</c> when the view is at rest.</summary>
	private (double X, double Y, double Scale)? ViewAt(TimeSpan time)
	{
		if (View.Count == 0)
		{
			return null;
		}

		var (x, y, scale) = (View[^1].X, View[^1].Y, View[^1].Scale);
		if (time <= View[0].At)
		{
			(x, y, scale) = (View[0].X, View[0].Y, View[0].Scale);
		}
		else
		{
			for (var i = 1; i < View.Count; i++)
			{
				if (time < View[i].At)
				{
					var (from, to) = (View[i - 1], View[i]);
					var length = (to.At - from.At).Ticks;
					var p = Ease(to.Ease, length == 0 ? 1 : (time - from.At).Ticks / (double)length);
					(x, y, scale) = (Lerp(from.X, to.X, p), Lerp(from.Y, to.Y, p), Lerp(from.Scale, to.Scale, p));
					break;
				}
			}
		}

		return x == 0 && y == 0 && scale == 1 ? null : (x, y, scale);
	}

	/// <summary>
	/// The root's start tag with its view box moved so the diagram is drawn as the view's transform draws it: the part of
	/// the diagram that the transform maps onto the view box.
	/// </summary>
	private static string MovedRoot(string tag, (double X, double Y, double Scale) view)
	{
		const string Name = " viewBox=\"";
		var start = tag.IndexOf(Name, StringComparison.Ordinal);
		if (start < 0 || !(view.Scale > 0))
		{
			return tag;
		}

		start += Name.Length;
		var end = tag.IndexOf('"', start);
		var parts = tag[start..end].Split(' ', StringSplitOptions.RemoveEmptyEntries);
		if (parts.Length != 4)
		{
			return tag;
		}

		var box = new double[parts.Length];
		for (var i = 0; i < parts.Length; i++)
		{
			box[i] = double.Parse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture);
		}

		var moved = $"{Number((box[0] - view.X) / view.Scale)} {Number((box[1] - view.Y) / view.Scale)} {Number(box[2] / view.Scale)} {Number(box[3] / view.Scale)}";
		return tag[..start] + moved + tag[end..];
	}

	private void Append(StringBuilder output, int from, int to)
	{
		if (to > from)
		{
			output.Append(Encoding.UTF8.GetString(_still, from, to - from));
		}
	}

	private LayerState State(Layer layer, TimeSpan time)
	{
		var state = new LayerState();
		var opacity = ValueAt(layer, AnimationProperty.Opacity, time) as AnimationNumber;
		state.Opacity = Math.Clamp(opacity?.Value ?? 1, 0, 1);
		if (ValueAt(layer, AnimationProperty.Translate, time) is AnimationPoint point)
		{
			state.Translate = (point.X, point.Y);
		}

		if (ValueAt(layer, AnimationProperty.Scale, time) is AnimationNumber scale)
		{
			state.Scale = scale.Value;
		}

		if (layer.Geometry is { } geometry)
		{
			Paint(state, layer, geometry, time);
			foreach (var track in layer.Tracks)
			{
				if (track.Travel is not { } travel)
				{
					continue;
				}

				var begin = travel.Begin;
				var dotEnd = travel.Begin + travel.Duration;
				var showsDot = travel.Dot is not null && time > begin && time < dotEnd;
				var showsHighlight = travel.Highlight is { } highlight && time > begin && time <= highlight.Until;
				if (showsDot || showsHighlight)
				{
					var progress = Ease(travel.Ease, (time - begin).Ticks / (double)travel.Duration.Ticks);
					state.Marks.Add((travel, showsDot, showsHighlight, progress, Reverses(track, layer)));
				}
			}
		}

		return state;
	}

	private void Paint(LayerState state, Layer layer, LayerGeometry geometry, TimeSpan time)
	{
		var stroke = layer.OwnColor(AnimationProperty.Stroke);
		if (ValueAt(layer, AnimationProperty.Fill, time) is AnimationColor fill)
		{
			var own = layer.OwnColor(AnimationProperty.Fill);
			var value = fill.IsInherit ? own : fill.Value;
			if (!value.Equals(own, StringComparison.OrdinalIgnoreCase))
			{
				AddPaint(state, "fill", "fill-opacity", value);
			}
		}

		if (ValueAt(layer, AnimationProperty.Stroke, time) is AnimationColor strokeValue)
		{
			var value = strokeValue.IsInherit ? stroke : strokeValue.Value;
			if (!value.Equals(stroke, StringComparison.OrdinalIgnoreCase))
			{
				AddPaint(state, "stroke", "stroke-opacity", value);
				stroke = value;
			}
		}

		if (ValueAt(layer, AnimationProperty.StrokeWidth, time) is AnimationNumber width && width.Value != geometry.StrokeWidth)
		{
			state.Paint.Add(("stroke-width", Number(Math.Max(width.Value, 0))));
		}

		if (ValueAt(layer, AnimationProperty.Dash, time) is AnimationDash dash
			&& !(geometry.Dashes is { } ownDashes && ownDashes.AsSpan().SequenceEqual([.. dash.Pattern]) && geometry.DashOffset == dash.Offset))
		{
			state.Paint.Add(("stroke-dasharray", AttributeStyles.FoldDashes([.. dash.Pattern], dash.Offset)));
		}

		state.Stroke = stroke;
	}

	private static void AddPaint(LayerState state, string name, string opacityName, string color)
	{
		state.Paint.Add((name, color[..7]));
		var alpha = color.Length == 9 ? int.Parse(color.AsSpan(7, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0 : 1;
		state.Paint.Add((opacityName, Number(alpha)));
	}

	/// <summary>
	/// The value of <paramref name="property"/> at <paramref name="time"/>: from the track whose keys span the time, else
	/// the last one that ended before it, else the first one. <c>null</c> when no track animates the property.
	/// </summary>
	private static AnimationValue? ValueAt(Layer layer, AnimationProperty property, TimeSpan time)
	{
		AnimationTrack? spanning = null, ended = null, first = null;
		foreach (var track in layer.Tracks)
		{
			if (track.Property != property || track.Keyframes.Count == 0)
			{
				continue;
			}

			if (track.Begin <= time && time <= track.End)
			{
				spanning = track;
			}
			else if (track.End < time && (ended is null || track.End >= ended.End))
			{
				ended = track;
			}

			if (first is null || track.Begin < first.Begin)
			{
				first = track;
			}
		}

		return (spanning ?? ended ?? first) is { } chosen ? KeyedValue(chosen.Keyframes, time, layer, property) : null;
	}

	private static AnimationValue KeyedValue(IReadOnlyList<AnimationKeyframe> keys, TimeSpan time, Layer layer, AnimationProperty property)
	{
		if (time <= keys[0].At)
		{
			return keys[0].Value;
		}

		for (var i = 1; i < keys.Count; i++)
		{
			if (time < keys[i].At)
			{
				var (from, to) = (keys[i - 1], keys[i]);
				var length = (to.At - from.At).Ticks;
				var progress = Ease(to.Ease, length == 0 ? 1 : (time - from.At).Ticks / (double)length);
				return Interpolate(from.Value, to.Value, progress, layer, property);
			}
		}

		return keys[^1].Value;
	}

	private static AnimationValue Interpolate(AnimationValue from, AnimationValue to, double p, Layer layer, AnimationProperty property) => from switch
	{
		AnimationNumber a when to is AnimationNumber b => new AnimationNumber(Lerp(a.Value, b.Value, p)),
		AnimationPoint a when to is AnimationPoint b => new AnimationPoint(Lerp(a.X, b.X, p), Lerp(a.Y, b.Y, p)),
		AnimationColor a when to is AnimationColor b => new AnimationColor(LerpColor(
			a.IsInherit ? layer.OwnColor(property) : a.Value,
			b.IsInherit ? layer.OwnColor(property) : b.Value,
			p)),
		AnimationDash a when to is AnimationDash b && a.Pattern.Count == b.Pattern.Count =>
			new AnimationDash(LerpPattern(a.Pattern, b.Pattern, p), Lerp(a.Offset, b.Offset, p)),
		AnimationDash a when to is AnimationDash b => new AnimationDash(p < 0.5 ? a.Pattern : b.Pattern, Lerp(a.Offset, b.Offset, p)),
		_ => p < 0.5 ? from : to,
	};

	private static double Lerp(double a, double b, double p) => a + ((b - a) * p);

	private static double[] LerpPattern(IReadOnlyList<double> a, IReadOnlyList<double> b, double p)
	{
		var pattern = new double[a.Count];
		for (var i = 0; i < pattern.Length; i++)
		{
			pattern[i] = Lerp(a[i], b[i], p);
		}

		return pattern;
	}

	private static string LerpColor(string from, string to, double p)
	{
		Span<double> a = stackalloc double[4];
		Span<double> b = stackalloc double[4];
		Channels(from, a);
		Channels(to, b);
		var builder = new StringBuilder("#", 9);
		for (var i = 0; i < 4; i++)
		{
			var channel = (int)Math.Round(Lerp(a[i], b[i], p), MidpointRounding.AwayFromZero);
			if (i < 3 || channel != 255)
			{
				builder.Append(channel.ToString("x2", CultureInfo.InvariantCulture));
			}
		}

		return builder.ToString();

		static void Channels(string color, Span<double> channels)
		{
			for (var i = 0; i < 4; i++)
			{
				channels[i] = 1 + (2 * i) < color.Length ? int.Parse(color.AsSpan(1 + (2 * i), 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) : 255;
			}
		}
	}

	/// <summary>
	/// CSS's <c>cubic-bezier</c> at <paramref name="x"/>, from 0 to 1: the curve's y where its x is <paramref name="x"/>,
	/// found by Newton's method and, where that stalls, by bisection.
	/// </summary>
	internal static double Ease(AnimationEase ease, double x)
	{
		if (!(x > 0))
		{
			return 0;
		}

		if (x >= 1)
		{
			return 1;
		}

		if (ease == AnimationEase.Linear)
		{
			return x;
		}

		var u = x;
		for (var i = 0; i < 8; i++)
		{
			var error = Bezier(ease.X1, ease.X2, u) - x;
			if (Math.Abs(error) < 1e-9)
			{
				return Bezier(ease.Y1, ease.Y2, u);
			}

			var slope = Slope(ease.X1, ease.X2, u);
			if (Math.Abs(slope) < 1e-9)
			{
				break;
			}

			u -= error / slope;
		}

		double low = 0, high = 1;
		u = x;
		for (var i = 0; i < 64; i++)
		{
			var value = Bezier(ease.X1, ease.X2, u);
			if (Math.Abs(value - x) < 1e-9)
			{
				break;
			}

			if (value < x)
			{
				low = u;
			}
			else
			{
				high = u;
			}

			u = (low + high) / 2;
		}

		return Bezier(ease.Y1, ease.Y2, u);

		static double Bezier(double p1, double p2, double t) => (((1 - (3 * p2) + (3 * p1)) * t + ((3 * p2) - (6 * p1))) * t + (3 * p1)) * t;

		static double Slope(double p1, double p2, double t) => (3 * (1 - (3 * p2) + (3 * p1)) * t * t) + (2 * ((3 * p2) - (6 * p1)) * t) + (3 * p1);
	}

	private void WriteWrapper(StringBuilder output, Layer layer, LayerState state, LayerSpan span)
	{
		output.Append("<g");
		if (state.Opacity < 1)
		{
			output.Append(" opacity=\"").Append(Number(state.Opacity)).Append('"');
		}

		if (state.Transform(layer) is { } transform)
		{
			// The transform moves the layer in the root's coordinates, and the g sits in the span's parent's.
			var local = span.Parent.Invert().Then(transform).Then(span.Parent);
			output.Append(" transform=\"").Append(TransformText(local)).Append('"');
		}

		output.Append('>');
	}

	private void WriteMarks(StringBuilder output, Layer layer, LayerState state)
	{
		var geometry = layer.Geometry!;
		_samplers ??= new PathSampler?[Layers.Count];
		var sampler = _samplers[layer.Index] ??= PathSampler.Read(geometry.Outline);
		if (sampler is null)
		{
			return;
		}

		var color = state.Stroke;
		if (geometry.OwnTransform is { } own)
		{
			output.Append("<g transform=\"").Append(Escape(own)).Append("\">");
		}

		foreach (var (travel, dot, highlight, progress, reverse) in state.Marks)
		{
			if (highlight && travel.Highlight is { } h)
			{
				// The stylesheet output draws the highlight up to the dot until the travel ends, from the path's end on a
				// reverse travel. A dash array that starts with a gap would start with an empty dash, which a round cap
				// draws as a dot, so a reverse highlight draws the path backwards.
				var total = sampler.TotalLength;
				var outline = geometry.Outline;
				var dashes = progress < 1 ? $"{Number(progress * total)},{Number(total)}" : null;
				if (reverse && dashes is not null)
				{
					if (PathData.Reverse(outline) is { } backwards)
					{
						outline = backwards;
					}
					else
					{
						dashes = AttributeStyles.FoldDashes([progress * total, total], -(1 - progress) * total);
					}
				}

				output.Append("<path d=\"").Append(Escape(outline)).Append("\" fill=\"none\" stroke=\"").Append(color[..7])
					.Append("\" stroke-width=\"").Append(Number(h.Width)).Append("\" stroke-opacity=\"").Append(Number(h.Opacity * Alpha(color)))
					.Append("\" stroke-linecap=\"round\"");
				if (dashes is not null)
				{
					output.Append(" stroke-dasharray=\"").Append(dashes).Append('"');
				}

				output.Append("/>");
			}

			var along = reverse ? 1 - progress : progress;
			if (dot && travel.Dot is { } d && sampler.PointAtLength(along * sampler.TotalLength) is { } point)
			{
				var fill = d.Fill ?? color;
				output.Append("<circle cx=\"").Append(Number(point.X)).Append("\" cy=\"").Append(Number(point.Y)).Append("\" r=\"").Append(Number(d.Radius))
					.Append("\" fill=\"").Append(fill[..7]).Append('"');
				if (Alpha(fill) < 1)
				{
					output.Append(" fill-opacity=\"").Append(Number(Alpha(fill))).Append('"');
				}

				output.Append("/>");
			}
		}

		if (geometry.OwnTransform is not null)
		{
			output.Append("</g>");
		}
	}

	// The start tag with the attributes the paint replaces left out and the new values added at its end.
	private static void RewriteTag(StringBuilder output, ReadOnlySpan<byte> tag, List<(string Name, string Value)> paint)
	{
		var text = Encoding.UTF8.GetString(tag).AsSpan();
		var close = text.EndsWith("/>") ? 2 : 1;
		var nameEnd = text.IndexOfAny(' ', '/', '>');
		output.Append(text[..nameEnd]);
		var at = nameEnd;
		while (at < text.Length - close)
		{
			while (at < text.Length - close && text[at] == ' ')
			{
				at++;
			}

			var equals = text[at..].IndexOf('=');
			if (equals < 0)
			{
				break;
			}

			var name = text.Slice(at, equals);
			var valueStart = at + equals + 2;
			var valueEnd = valueStart + text[valueStart..].IndexOf('"');
			var replaced = false;
			foreach (var (paintName, _) in paint)
			{
				replaced |= name.SequenceEqual(paintName);
			}

			if (!replaced)
			{
				output.Append(' ').Append(text[at..(valueEnd + 1)]);
			}

			at = valueEnd + 1;
		}

		foreach (var (name, value) in paint)
		{
			output.Append(' ').Append(name).Append("=\"").Append(value).Append('"');
		}

		output.Append(text[^close..]);
	}

	private static string TransformText(Affine m)
	{
		if (m.B == 0 && m.C == 0)
		{
			var translate = $"translate({Number(m.E)}, {Number(m.F)})";
			return m.A == 1 && m.D == 1 ? translate : $"{translate} scale({Number(m.A)}, {Number(m.D)})";
		}

		return $"matrix({Number(m.A)}, {Number(m.B)}, {Number(m.C)}, {Number(m.D)}, {Number(m.E)}, {Number(m.F)})";
	}

	private static double Alpha(string color) =>
		color.Length == 9 ? int.Parse(color.AsSpan(7, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0 : 1;

	private static string Number(double value)
	{
		Span<char> buffer = stackalloc char[JsNumber.MaxLength];
		var rounded = Math.Round(value, 6, MidpointRounding.AwayFromZero);
		return new string(buffer[..JsNumber.Format(rounded == 0 ? 0 : rounded, buffer)]);
	}

	private static string Escape(string text) => text.Replace("&", "&amp;", StringComparison.Ordinal).Replace("\"", "&quot;", StringComparison.Ordinal).Replace("<", "&lt;", StringComparison.Ordinal);

	private sealed class LayerState
	{
		public double Opacity { get; set; } = 1;

		public (double X, double Y) Translate { get; set; }

		public double Scale { get; set; } = 1;

		public string Stroke { get; set; } = "#000000";

		public List<(string Name, string Value)> Paint { get; } = [];

		public List<(AnimationTravel Travel, bool Dot, bool Highlight, double Progress, bool Reverse)> Marks { get; } = [];

		public bool Wraps => Opacity < 1 || Translate != default || Scale != 1;

		/// <summary>The layer's translate and its scale about its centre, in the root's coordinates, or <c>null</c> at rest.</summary>
		public Affine? Transform(Layer layer)
		{
			if (Translate == default && Scale == 1)
			{
				return null;
			}

			var (cx, cy) = layer.Center ?? (0, 0);
			return Affine.Translate(Translate.X, Translate.Y)
				.Then(Affine.Translate(cx, cy))
				.Then(Affine.Scale(Scale, Scale))
				.Then(Affine.Translate(-cx, -cy));
		}
	}
}
