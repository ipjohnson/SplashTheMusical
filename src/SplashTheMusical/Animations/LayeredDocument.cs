using System.Buffers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Animations;

/// <summary>
/// The still attribute output of an animated diagram with the places of its animated elements, which the base, the
/// layers, the manifest and each frame are cut from.
/// </summary>
internal sealed partial class LayeredDocument
{
	private static readonly JsonWriterOptions IndentedJson = new() { Indented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
	private static readonly JsonWriterOptions CompactJson = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

	private readonly byte[] _still;
	private readonly List<LayerTag> _tags;
	private readonly List<LayerSpan> _spans;
	private readonly IReadOnlyList<(string Id, string Label)> _names;

	public LayeredDocument(byte[] still, LayerRecording recording, DiagramAnimation animation, AnimationScope scope)
	{
		_still = still;
		_tags = recording.Tags;
		_spans = recording.Spans;
		Animation = animation;
		ViewBox = recording.ViewBox;

		// A layer per element that has a span, in the order of its first span in the document.
		var bySlot = new int[recording.Elements.Count];
		Array.Fill(bySlot, -1);
		var layers = new List<Layer>();
		foreach (var span in _spans)
		{
			if (bySlot[span.Layer] < 0)
			{
				bySlot[span.Layer] = layers.Count;
				var element = recording.Elements[span.Layer];
				var center = recording.Bounds[span.Layer] is { } box ? ((box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2) : ((double, double)?)null;
				layers.Add(new Layer(element.Id, element.Kind, layers.Count, recording.Painted[span.Layer] ? recording.Geometry[span.Layer] : null, center));
			}

			layers[bySlot[span.Layer]].Spans.Add(span);
		}

		Layers = layers;
		var byId = layers.ToDictionary(l => l.Id, StringComparer.Ordinal);
		foreach (var track in animation.Tracks)
		{
			foreach (var element in track.Elements)
			{
				if (byId.TryGetValue(element.Id, out var layer))
				{
					Tracks.Add((layer, track));
					layer.Tracks.Add(track);
				}
			}
		}

		_names = Names(scope, animation, byId);
	}

	public DiagramAnimation Animation { get; }

	public IReadOnlyList<Layer> Layers { get; }

	/// <summary>The manifest's tracks: each track of the model once per element of it that has a layer, in the model's order.</summary>
	public List<(Layer Layer, AnimationTrack Track)> Tracks { get; } = [];

	public (double X, double Y, double Width, double Height) ViewBox { get; }

	/// <summary>The still attribute output.</summary>
	public string Still => Encoding.UTF8.GetString(_still);

	/// <summary>The still with every span of every layer left out.</summary>
	public string Base()
	{
		var output = new ArrayBufferWriterOf(_still.Length);
		var at = 0;
		foreach (var span in _spans)
		{
			output.Write(_still.AsSpan(at, span.Start - at));
			at = span.End;
		}

		output.Write(_still.AsSpan(at));
		return output.Text;
	}

	/// <summary>The layer's spans inside the start tags around them, with the root's start tag first.</summary>
	public string LayerSvg(Layer layer)
	{
		var output = new ArrayBufferWriterOf(1024);
		var open = new List<LayerTag>();
		foreach (var span in layer.Spans)
		{
			var tags = _tags.GetRange(span.TagsStart, span.TagsCount);
			var common = 0;
			while (common < open.Count && common < tags.Count && open[common] == tags[common])
			{
				common++;
			}

			Close(output, open, common);
			for (var i = common; i < tags.Count; i++)
			{
				output.Write(_still.AsSpan(tags[i].Start, tags[i].End - tags[i].Start));
				open.Add(tags[i]);
			}

			output.Write(_still.AsSpan(span.Start, span.End - span.Start));
		}

		Close(output, open, 0);
		return output.Text;

		static void Close(ArrayBufferWriterOf output, List<LayerTag> open, int keep)
		{
			for (var i = open.Count - 1; i >= keep; i--)
			{
				output.Write("</"u8);
				output.Write(Encoding.ASCII.GetBytes(open[i].Name));
				output.Write(">"u8);
				open.RemoveAt(i);
			}
		}
	}

	/// <summary>
	/// The manifest, which names the base and the layers by file in the file form, and holds their text in the bundle
	/// form.
	/// </summary>
	public string Manifest(string? baseText, IReadOnlyList<string>? layerTexts)
	{
		var bundle = baseText is not null;
		var buffer = new ArrayBufferWriterOf(4096);
		using (var json = new Utf8JsonWriter(buffer, bundle ? CompactJson : IndentedJson))
		{
			json.WriteStartObject();
			json.WriteNumber("version", 1);
			if (bundle)
			{
				json.WriteString("svgText", baseText);
			}
			else
			{
				json.WriteString("svg", "base.svg");
			}

			json.WriteStartArray("viewBox");
			json.WriteNumberValue(ViewBox.X);
			json.WriteNumberValue(ViewBox.Y);
			json.WriteNumberValue(ViewBox.Width);
			json.WriteNumberValue(ViewBox.Height);
			json.WriteEndArray();
			json.WriteNumber("duration", Seconds(Animation.Duration));
			json.WriteBoolean("loop", Animation.Loop);
			json.WriteNumber("hold", Seconds(Animation.Hold));
			json.WriteStartArray("steps");
			foreach (var step in Animation.Steps)
			{
				json.WriteStartObject();
				json.WriteNumber("begin", Seconds(step.Begin));
				json.WriteNumber("end", Seconds(step.End));
				json.WriteString("label", step.Label);
				NullableString(json, "from", step.From);
				NullableString(json, "to", step.To);
				json.WriteEndObject();
			}

			json.WriteEndArray();
			json.WriteStartObject("names");
			foreach (var (id, label) in _names)
			{
				json.WriteString(id, label);
			}

			json.WriteEndObject();
			json.WriteStartArray("layers");
			foreach (var layer in Layers)
			{
				WriteLayer(json, layer, layerTexts?[layer.Index]);
			}

			json.WriteEndArray();
			json.WriteStartArray("tracks");
			foreach (var (layer, track) in Tracks)
			{
				WriteTrack(json, layer, track);
			}

			json.WriteEndArray();
			json.WriteEndObject();
		}

		return buffer.Text;
	}

	private static void WriteLayer(Utf8JsonWriter json, Layer layer, string? text)
	{
		json.WriteStartObject();
		json.WriteString("id", layer.Id);
		if (text is not null)
		{
			json.WriteString("svgText", text);
		}
		else
		{
			json.WriteString("svg", layer.FileName);
		}

		if (layer.Geometry is { } geometry && PathData.Transform(geometry.Outline, geometry.ToRoot) is { } path)
		{
			json.WriteString("path", path);

			// A line has no inside to fill.
			if (geometry.Name != "line" && Color(geometry.Fill, geometry.FillOpacity) is { } fill)
			{
				json.WriteString("fill", fill);
			}

			if (Color(geometry.Stroke, geometry.StrokeOpacity) is { } stroke)
			{
				json.WriteString("stroke", stroke);
			}

			json.WriteNumber("strokeWidth", geometry.StrokeWidth);
			if (geometry.Dashes is { } dashes)
			{
				json.WritePropertyName("dash");
				Dash(json, dashes, geometry.DashOffset);
			}
		}

		if (layer.Center is { } center && layer.Tracks.Exists(t => t.Property == AnimationProperty.Scale))
		{
			json.WriteStartArray("center");
			json.WriteNumberValue(center.X);
			json.WriteNumberValue(center.Y);
			json.WriteEndArray();
		}

		json.WriteEndObject();
	}

	private static void WriteTrack(Utf8JsonWriter json, Layer layer, AnimationTrack track)
	{
		json.WriteStartObject();
		json.WriteString("layer", layer.Id);
		json.WriteString("property", PropertyName(track.Property));
		if (track.Travel is { } travel)
		{
			json.WriteNumber("begin", Seconds(travel.Begin));
			json.WriteNumber("dur", Seconds(travel.Duration));
			Ease(json, travel.Ease);
			if (travel.Dot is { } dot)
			{
				json.WriteStartObject("dot");
				json.WriteNumber("r", dot.Radius);
				json.WriteString("fill", dot.Fill ?? layer.StrokeColor);
				json.WriteEndObject();
			}

			if (travel.Highlight is { } highlight)
			{
				json.WriteStartObject("highlight");
				json.WriteNumber("width", highlight.Width);
				json.WriteNumber("opacity", highlight.Opacity);
				json.WriteNumber("until", Seconds(highlight.Until));
				json.WriteEndObject();
			}
		}
		else
		{
			json.WriteStartArray("keys");
			for (var i = 0; i < track.Keyframes.Count; i++)
			{
				var key = track.Keyframes[i];
				json.WriteStartObject();
				json.WriteNumber("t", Seconds(key.At));
				json.WritePropertyName("v");
				Value(json, layer, track.Property, key.Value);
				if (i > 0)
				{
					Ease(json, key.Ease);
				}

				json.WriteEndObject();
			}

			json.WriteEndArray();
		}

		json.WriteEndObject();
	}

	private static void Value(Utf8JsonWriter json, Layer layer, AnimationProperty property, AnimationValue value)
	{
		switch (value)
		{
			case AnimationNumber number:
				json.WriteNumberValue(number.Value);
				break;
			case AnimationPoint point:
				json.WriteStartArray();
				json.WriteNumberValue(point.X);
				json.WriteNumberValue(point.Y);
				json.WriteEndArray();
				break;
			case AnimationColor color:
				json.WriteStringValue(color.IsInherit ? layer.OwnColor(property) : color.Value);
				break;
			case AnimationDash dash:
				Dash(json, dash.Pattern, dash.Offset);
				break;
		}
	}

	private static void Dash(Utf8JsonWriter json, IReadOnlyList<double> pattern, double offset)
	{
		json.WriteStartObject();
		json.WriteStartArray("pattern");
		foreach (var length in pattern)
		{
			json.WriteNumberValue(length);
		}

		json.WriteEndArray();
		json.WriteNumber("offset", offset);
		json.WriteEndObject();
	}

	private static void Ease(Utf8JsonWriter json, AnimationEase ease)
	{
		json.WriteStartArray("ease");
		json.WriteNumberValue(ease.X1);
		json.WriteNumberValue(ease.Y1);
		json.WriteNumberValue(ease.X2);
		json.WriteNumberValue(ease.Y2);
		json.WriteEndArray();
	}

	private static void NullableString(Utf8JsonWriter json, string name, string? value)
	{
		if (value is null)
		{
			json.WriteNull(name);
		}
		else
		{
			json.WriteString(name, value);
		}
	}

	internal static string PropertyName(AnimationProperty property) => property switch
	{
		AnimationProperty.Opacity => "opacity",
		AnimationProperty.Translate => "translate",
		AnimationProperty.Scale => "scale",
		AnimationProperty.Fill => "fill",
		AnimationProperty.Stroke => "stroke",
		AnimationProperty.StrokeWidth => "stroke-width",
		AnimationProperty.Dash => "dash",
		_ => "travel",
	};

	internal static double Seconds(TimeSpan time) => time.Ticks / (double)TimeSpan.TicksPerSecond;

	/// <summary><c>#rrggbb</c>, or <c>#rrggbbaa</c> below full alpha, of a paint that is a colour, or <c>null</c>.</summary>
	internal static string? Color(Paint paint, double opacity)
	{
		var text = paint.Text;
		if (text.Length != 7 || text[0] != '#')
		{
			return null;
		}

		var alpha = (int)Math.Round(Math.Clamp(paint.Alpha * opacity, 0, 1) * 255, MidpointRounding.AwayFromZero);
		return alpha == 255 ? text : text + alpha.ToString("x2", System.Globalization.CultureInfo.InvariantCulture);
	}

	/// <summary>The label of each id a step's <c>from</c> or <c>to</c> names and of each layer's id, in the scope's order.</summary>
	private static List<(string, string)> Names(AnimationScope scope, DiagramAnimation animation, Dictionary<string, Layer> layers)
	{
		var wanted = new HashSet<string>(layers.Keys, StringComparer.Ordinal);
		foreach (var step in animation.Steps)
		{
			if (step.From is not null)
			{
				wanted.Add(step.From);
			}

			if (step.To is not null)
			{
				wanted.Add(step.To);
			}
		}

		var names = new List<(string, string)>();
		foreach (var element in scope.Elements)
		{
			var id = element.Element.Id;
			if (!wanted.Remove(id))
			{
				continue;
			}

			var label = element.Label.Length == 0 && element.From is not null && element.To is not null
				? $"{Label(element.From)} → {Label(element.To)}"
				: element.Label;
			names.Add((id, label));
		}

		// An id the scope does not hold, which no renderer draws, is named by itself.
		foreach (var id in wanted.Order(StringComparer.Ordinal))
		{
			names.Add((id, id));
		}

		return names;

		string Label(string id) => scope.Find(id)?.Label ?? id;
	}

	/// <summary>One animated element's layer: its spans, the shape a painter redraws, its centre and its tracks.</summary>
	internal sealed class Layer(string id, AnimationElementKind kind, int index, LayerGeometry? geometry, (double X, double Y)? center)
	{
		public string Id { get; } = id;

		public AnimationElementKind Kind { get; } = kind;

		public int Index { get; } = index;

		public string FileName => "layer-" + Index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".svg";

		public LayerGeometry? Geometry { get; } = geometry;

		public (double X, double Y)? Center { get; } = center;

		public List<LayerSpan> Spans { get; } = [];

		public List<AnimationTrack> Tracks { get; } = [];

		/// <summary>The stroke a travel's dot takes when it names no fill: the path's stroke, or black.</summary>
		public string StrokeColor => Geometry is { } g && Color(g.Stroke, g.StrokeOpacity) is { } stroke ? stroke : "#000000";

		/// <summary>The element's own <c>fill</c> or <c>stroke</c>, which <c>inherit</c> names, or transparent.</summary>
		public string OwnColor(AnimationProperty property) => Geometry is { } g
			&& (property == AnimationProperty.Fill ? Color(g.Fill, g.FillOpacity) : Color(g.Stroke, g.StrokeOpacity)) is { } color
				? color
				: "#00000000";
	}

	/// <summary>A growing UTF-8 buffer whose text is the document.</summary>
	private sealed class ArrayBufferWriterOf(int capacity) : System.Buffers.IBufferWriter<byte>
	{
		private readonly System.Buffers.ArrayBufferWriter<byte> _inner = new(Math.Max(capacity, 256));

		public string Text => Encoding.UTF8.GetString(_inner.WrittenSpan);

		public void Write(ReadOnlySpan<byte> bytes) => _inner.Write(bytes);

		public void Advance(int count) => _inner.Advance(count);

		public Memory<byte> GetMemory(int sizeHint = 0) => _inner.GetMemory(sizeHint);

		public Span<byte> GetSpan(int sizeHint = 0) => _inner.GetSpan(sizeHint);
	}
}
