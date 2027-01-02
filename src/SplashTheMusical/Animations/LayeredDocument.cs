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
	private readonly List<LayerSpan> _spans;
	private readonly int[] _spanOwners;
	private readonly IReadOnlyList<(string Id, string Label)> _names;
	private readonly FramedPicture? _framed;

	// The group of the picture in its frame, when there is one and the view moves in it.
	private readonly SvgElement? _picture;

	// The clipPath elements of the still by the clip-path value that names them.
	private readonly Dictionary<string, SvgElement> _clips = new(StringComparer.Ordinal);

	/// <param name="fontFamily">The <see cref="SvgOutput.FontFamily"/> the still names on each <c>text</c> and measures its labels with.</param>
	/// <param name="animation">The animation the layers play, with its state tracks lowered to overlays.</param>
	/// <param name="model">The document's animation, as the reader gave it.</param>
	/// <param name="states">The lowering of the state tracks, whose overlays are named by their element, or <c>null</c>.</param>
	/// <param name="messages">The lowering of the travels, whose overlays are named by their link, or <c>null</c>.</param>
	/// <param name="view">The keys of the view a close focus moves, in the picture's coordinates, or none.</param>
	/// <param name="framed">The frame around the picture, which the view does not move, or <c>null</c>.</param>
	public LayeredDocument(
		byte[] still,
		LayerRecording recording,
		string fontFamily,
		DiagramAnimation animation,
		bool autoplay,
		AnimationScope scope,
		Checkpoint checkpoint,
		DiagramAnimation? model = null,
		AnimationStates? states = null,
		AnimationMessages? messages = null,
		IReadOnlyList<ViewKey>? view = null,
		FramedPicture? framed = null)
	{
		_still = still;
		Autoplay = autoplay;
		View = InRoot(view ?? [], framed);
		_framed = framed;
		_spans = recording.Spans;
		Animation = animation;
		Model = model ?? animation;
		ViewBox = recording.ViewBox;
		FontFamily = fontFamily;

		// An animated element per slot that has a span, in the order of its first span in the document.
		var bySlot = new int[recording.Elements.Count];
		Array.Fill(bySlot, -1);
		var layers = new List<Layer>();
		_spanOwners = new int[_spans.Count];
		for (var i = 0; i < _spans.Count; i++)
		{
			var span = _spans[i];
			if (bySlot[span.Layer] < 0)
			{
				bySlot[span.Layer] = layers.Count;
				var element = recording.Elements[span.Layer];
				(double X, double Y)? center = null;
				var bounds = recording.Bounds[span.Layer];
				if (bounds.HasValue)
				{
					var box = bounds.Value;
					center = ((box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2);
				}

				layers.Add(new Layer(element.Id, element.Kind, layers.Count, recording.Painted[span.Layer] ? recording.Geometry[span.Layer] : null, center) { Box = bounds });
			}

			_spanOwners[i] = bySlot[span.Layer];
			layers[bySlot[span.Layer]].Spans.Add(span);
		}

		Layers = layers;
		checkpoint.Check();
		var root = SvgElement.Scan(still);
		CollectClips(root);
		_picture = framed is not null && View.Count > 0 ? PictureOf(root) : null;
		Parts = Cut(root);
		var byId = new Dictionary<string, Layer>(layers.Count, StringComparer.Ordinal);
		foreach (var layer in layers)
		{
			byId.Add(layer.Id, layer);
		}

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

		_names = Names(scope, animation, byId, states, messages);
	}

	private static IReadOnlyList<ViewKey> InRoot(IReadOnlyList<ViewKey> view, FramedPicture? framed)
	{
		if (framed is null)
		{
			return view;
		}

		var keys = new ViewKey[view.Count];
		for (var i = 0; i < keys.Length; i++)
		{
			keys[i] = framed.InRoot(view[i]);
		}

		return keys;
	}

	// Only FramedPicture writes a group right below the root with its class.
	private SvgElement PictureOf(SvgElement root)
	{
		foreach (var child in root.Children)
		{
			if (Attribute(child, "class") == FramedPicture.PictureClass)
			{
				return child;
			}
		}

		throw new InvalidOperationException("The still of a framed diagram has no picture.");
	}

	private void CollectClips(SvgElement element)
	{
		if (element.Name == "clipPath" && Attribute(element, "id") is { } id)
		{
			_clips.TryAdd($"url(#{id})", element);
		}

		foreach (var child in element.Children)
		{
			CollectClips(child);
		}
	}

	// The value of an attribute in the element's start tag, as the writer wrote it, or null.
	private string? Attribute(SvgElement element, string name)
	{
		var tag = Encoding.UTF8.GetString(_still, element.Start, element.TagEnd - element.Start);
		var start = tag.IndexOf($" {name}=\"", StringComparison.Ordinal);
		if (start < 0)
		{
			return null;
		}

		start += name.Length + 3;
		return tag[start..tag.IndexOf('"', start)];
	}

	public DiagramAnimation Animation { get; }

	/// <summary>The document's animation, before its state tracks were lowered.</summary>
	public DiagramAnimation Model { get; }

	/// <summary>Whether a player starts playing on load, as <see cref="AnimationOptions.Autoplay"/> asks.</summary>
	public bool Autoplay { get; }

	/// <summary>The keys of the view a close focus moves, in the root's coordinates, the first at 0, or none when the view stays.</summary>
	public IReadOnlyList<ViewKey> View { get; }

	/// <summary>The animated elements that the still draws, in the order of their first elements in it.</summary>
	public IReadOnlyList<Layer> Layers { get; }

	/// <summary>
	/// The still cut in its own order: the base first, then the manifest's layers. Each is a run of untouched elements or
	/// a run of one animated element's elements, so drawing them in this order draws the still.
	/// </summary>
	public IReadOnlyList<Part> Parts { get; }

	/// <summary>The manifest's tracks: each track of the model once per element of it that has a layer, in the model's order.</summary>
	public List<(Layer Layer, AnimationTrack Track)> Tracks { get; } = [];

	public (double X, double Y, double Width, double Height) ViewBox { get; }

	/// <summary>The family the still names on each <c>text</c> and measures its labels with.</summary>
	public string FontFamily { get; }

	/// <summary>The still attribute output.</summary>
	public string Still => Encoding.UTF8.GetString(_still);

	/// <summary>
	/// The part's elements inside the start tags of the groups around them, as the still has them, in the root's start
	/// tag. A group that is clipped has its <c>clipPath</c> before it, because another part holds it in the still.
	/// </summary>
	public string PartSvg(Part part) => PartSvg(part, 0, int.MaxValue);

	/// <summary>
	/// The part's SVG with only what lies between the places <paramref name="from"/> and <paramref name="to"/> of the
	/// still: an element across a place keeps its start tag and its children inside the range.
	/// </summary>
	private string PartSvg(Part part, int from, int to)
	{
		var output = new System.Buffers.ArrayBufferWriter<byte>(1024);
		var root = part.Root;
		output.Write(_still.AsSpan(root.Start, root.TagEnd - root.Start));
		var open = new List<SvgElement>();
		var clips = new HashSet<string>(StringComparer.Ordinal);
		foreach (var (element, groups) in part.Units)
		{
			if (element.End <= from || element.Start >= to)
			{
				continue;
			}

			var common = 0;
			while (common < open.Count && common < groups.Count && ReferenceEquals(open[common], groups[common]))
			{
				common++;
			}

			Close(output, open, common);
			for (var i = common; i < groups.Count; i++)
			{
				if (Attribute(groups[i], "clip-path") is { } clip && _clips.TryGetValue(clip, out var path) && clips.Add(clip) && !part.Holds(path))
				{
					output.Write(_still.AsSpan(path.Start, path.End - path.Start));
				}

				output.Write(_still.AsSpan(groups[i].Start, groups[i].TagEnd - groups[i].Start));
				open.Add(groups[i]);
			}

			Clipped(output, element, from, to);
		}

		Close(output, open, 0);
		output.Write("</"u8);
		output.Write(Encoding.ASCII.GetBytes(root.Name));
		output.Write(">"u8);
		return Encoding.UTF8.GetString(output.WrittenSpan);

		void Clipped(System.Buffers.ArrayBufferWriter<byte> output, SvgElement element, int from, int to)
		{
			if (from <= element.Start && element.End <= to)
			{
				output.Write(_still.AsSpan(element.Start, element.End - element.Start));
				return;
			}

			output.Write(_still.AsSpan(element.Start, element.TagEnd - element.Start));
			foreach (var child in element.Children)
			{
				if (child.End > from && child.Start < to)
				{
					Clipped(output, child, from, to);
				}
			}

			output.Write("</"u8);
			output.Write(Encoding.ASCII.GetBytes(element.Name));
			output.Write(">"u8);
		}

		static void Close(System.Buffers.ArrayBufferWriter<byte> output, List<SvgElement> open, int keep)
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

	/// <summary>The box of the part's element, on the part the manifest gives its centre on, when a track scales it.</summary>
	public AnimationBox? Box(Part part) =>
		part.Painter && part.Layer is { Box: { } box } layer && layer.Tracks.Exists(t => t.Property == AnimationProperty.Scale)
			? new AnimationBox(box.MinX, box.MinY, box.MaxX - box.MinX, box.MaxY - box.MinY)
			: null;

	/// <summary>
	/// The shape of a part that holds its element's shape, cut out of the part's SVG, or <c>null</c> for any other part.
	/// </summary>
	public AnimatedShape? Shape(Part part)
	{
		if (!part.Painter || part.Layer?.Geometry is not { } geometry || geometry.End <= 0)
		{
			return null;
		}

		SvgElement? shape = null;
		foreach (var (element, _) in part.Units)
		{
			shape ??= Find(element, geometry.TagStart);
		}

		if (shape is null)
		{
			return null;
		}

		var m = geometry.ToRoot;
		var end = Math.Max(shape.End, geometry.End);
		return new AnimatedShape(
			PartSvg(part, 0, shape.Start),
			PartSvg(part, shape.Start, shape.End),
			PartSvg(part, shape.End, end),
			PartSvg(part, end, int.MaxValue),
			geometry.Name,
			geometry.Outline,
			new AnimationMatrix(m.A, m.B, m.C, m.D, m.E, m.F));

		static SvgElement? Find(SvgElement element, int start)
		{
			if (element.Start == start)
			{
				return element;
			}

			if (start < element.TagEnd || start >= element.End)
			{
				return null;
			}

			foreach (var child in element.Children)
			{
				if (Find(child, start) is { } found)
				{
					return found;
				}
			}

			return null;
		}
	}

	/// <summary>
	/// Cuts the still into parts. Below the root, an element inside a span is a unit of that span's animated element; one
	/// with a span inside it is a group whose children are cut in turn; any other is an untouched unit. Consecutive units
	/// of one owner make a part. An untouched empty <c>g</c> or <c>defs</c> draws nothing, so it joins the part before it.
	/// When a view moves the picture in its frame, what stands after the picture is a part of its own, which is fixed.
	/// </summary>
	private List<Part> Cut(SvgElement root)
	{
		var parts = new List<Part> { new("base", null, root, -1) };
		var statics = 0;
		Walk(root, []);
		foreach (var layer in Layers)
		{
			var painter = layer.Geometry is { } geometry
				? parts.Find(p => p.Layer == layer && p.Units.Exists(u => u.Element.Start <= geometry.TagStart && geometry.TagStart < u.Element.End))
				: null;
			painter ??= parts.Find(p => p.Layer == layer);
			painter!.Painter = true;
		}

		return parts;

		void Walk(SvgElement group, List<SvgElement> groups)
		{
			foreach (var child in group.Children)
			{
				var owner = Owner(child);
				if (owner < 0 && ContainsSpan(child))
				{
					Walk(child, [.. groups, child]);
					continue;
				}

				var current = parts[^1];
				var layer = owner < 0 ? null : Layers[owner];
				if (layer is null && child.DrawsNothing)
				{
					current.Units.Add((child, groups));
				}
				else if (layer == current.Layer && !(_picture is { } picture && child.Start >= picture.End && !current.Fixed))
				{
					current.Units.Add((child, groups));
				}
				else
				{
					var id = layer?.Id ?? "static:" + (statics++).ToString(System.Globalization.CultureInfo.InvariantCulture);
					var part = new Part(id, layer, root, parts.Count - 1) { Fixed = _picture is { } before && child.Start >= before.End };
					part.Units.Add((child, groups));
					parts.Add(part);
				}
			}
		}
	}

	// The animated element whose span holds the element, or -1.
	private int Owner(SvgElement element)
	{
		var i = LastSpanFrom(element.Start);
		return i >= 0 && element.End <= _spans[i].End ? _spanOwners[i] : -1;
	}

	private bool ContainsSpan(SvgElement element)
	{
		var i = LastSpanFrom(element.End - 1);
		return i >= 0 && _spans[i].Start >= element.TagEnd;
	}

	// The last span that starts at or before the place, or -1.
	private int LastSpanFrom(int place)
	{
		int low = 0, high = _spans.Count - 1, found = -1;
		while (low <= high)
		{
			var middle = (low + high) / 2;
			if (_spans[middle].Start <= place)
			{
				found = middle;
				low = middle + 1;
			}
			else
			{
				high = middle - 1;
			}
		}

		return found;
	}

	/// <summary>
	/// The manifest, which names the base and the layers by file in the file form, and holds their text in the bundle
	/// form. <paramref name="others"/> gives the render of each ending this one does not play, by its place among the
	/// endings, whose manifest is that ending's <c>manifest</c>.
	/// </summary>
	public string Manifest(string? baseText, IReadOnlyList<string>? layerTexts, IReadOnlyList<AnimatedSvg?>? others = null)
	{
		var buffer = new System.Buffers.ArrayBufferWriter<byte>(4096);
		using (var json = new Utf8JsonWriter(buffer, baseText is not null ? CompactJson : IndentedJson))
		{
			WriteManifest(json, baseText, layerTexts, "", others);
		}

		return Encoding.UTF8.GetString(buffer.WrittenSpan);
	}

	/// <summary>
	/// Writes the manifest, as <see cref="Manifest"/> gives it, with the names of its files in the file form preceded by
	/// <paramref name="folder"/>.
	/// </summary>
	public void WriteManifest(Utf8JsonWriter json, string? baseText, IReadOnlyList<string>? layerTexts, string folder, IReadOnlyList<AnimatedSvg?>? others)
	{
		var bundle = baseText is not null;
		json.WriteStartObject();
		json.WriteNumber("version", 1);
		if (bundle)
		{
			json.WriteString("svgText", baseText);
		}
		else
		{
			json.WriteString("svg", folder + "base.svg");
		}

		json.WriteStartArray("viewBox");
		json.WriteNumberValue(ViewBox.X);
		json.WriteNumberValue(ViewBox.Y);
		json.WriteNumberValue(ViewBox.Width);
		json.WriteNumberValue(ViewBox.Height);
		json.WriteEndArray();
		json.WriteString("fontFamily", FontFamily);
		json.WriteNumber("duration", Seconds(Animation.Duration));
		json.WriteBoolean("autoplay", Autoplay);
		json.WriteBoolean("loop", Animation.Loop);
		json.WriteNumber("hold", Seconds(Animation.Hold));
		json.WriteNumber("intro", Seconds(Animation.Intro));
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
		foreach (var part in Parts)
		{
			if (part.Index >= 0)
			{
				WriteLayer(json, part, layerTexts?[part.Index], folder);
			}
		}

		json.WriteEndArray();
		json.WriteStartArray("tracks");
		foreach (var (layer, track) in Tracks)
		{
			WriteTrack(json, layer, track);
		}

		json.WriteEndArray();
		if (View.Count > 0)
		{
			WriteView(json);
		}

		if (Model.Endings.Count > 0)
		{
			WriteEndings(json, bundle, others);
		}

		json.WriteEndObject();
	}

	// The ending this manifest plays, and every ending with the manifest of each other one that animates.
	private void WriteEndings(Utf8JsonWriter json, bool bundle, IReadOnlyList<AnimatedSvg?>? others)
	{
		json.WriteNumber("ending", Model.Playing);
		json.WriteStartArray("endings");
		for (var i = 0; i < Model.Endings.Count; i++)
		{
			var ending = Model.Endings[i];
			json.WriteStartObject();
			json.WriteString("name", ending.Name);
			NullableString(json, "as", ending.Role is { } role ? AnimationRoles.Name(role) : null);
			json.WriteNumber("begin", Seconds(ending.Begin));
			if (others is not null && i < others.Count && others[i] is { } other)
			{
				json.WritePropertyName("manifest");
				other.WriteManifest(json, bundle, "ending-" + i.ToString(System.Globalization.CultureInfo.InvariantCulture) + "/");
			}

			json.WriteEndObject();
		}

		json.WriteEndArray();
	}

	private static void WriteLayer(Utf8JsonWriter json, Part part, string? text, string folder)
	{
		json.WriteStartObject();
		json.WriteString("id", part.Id);
		json.WriteNumber("index", part.Index);
		if (text is not null)
		{
			json.WriteString("svgText", text);
		}
		else
		{
			json.WriteString("svg", folder + part.FileName);
		}

		if (part.Fixed)
		{
			json.WriteBoolean("fixed", true);
		}

		if (!part.Painter || part.Layer is not { } layer)
		{
			json.WriteEndObject();
			return;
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
			if (Reverses(track, layer))
			{
				json.WriteBoolean("reverse", true);
			}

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

	// The view's keys, each [x, y, scale]: a point p of the diagram is drawn at (x, y) + scale p in the view box, and of a
	// diagram with a frame in the picture's box.
	private void WriteView(Utf8JsonWriter json)
	{
		json.WriteStartObject("view");
		if (_framed?.Box is { } box)
		{
			json.WriteStartArray("box");
			json.WriteNumberValue(box.X);
			json.WriteNumberValue(box.Y);
			json.WriteNumberValue(box.Width);
			json.WriteNumberValue(box.Height);
			json.WriteEndArray();
		}

		json.WriteStartArray("keys");
		for (var i = 0; i < View.Count; i++)
		{
			var key = View[i];
			json.WriteStartObject();
			json.WriteNumber("t", Seconds(key.At));
			json.WriteStartArray("v");
			json.WriteNumberValue(key.X);
			json.WriteNumberValue(key.Y);
			json.WriteNumberValue(key.Scale);
			json.WriteEndArray();
			if (i > 0)
			{
				Ease(json, key.Ease);
			}

			json.WriteEndObject();
		}

		json.WriteEndArray();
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
		AnimationProperty.Travel => "travel",
		_ => throw new InvalidOperationException($"The manifest has no {property} track: AnimationStates lowers it to opacity and stroke tracks."),
	};

	internal static double Seconds(TimeSpan time) => time.Ticks / (double)TimeSpan.TicksPerSecond;

	/// <summary>Whether <paramref name="track"/> runs its travel backwards along the layer's link.</summary>
	private static bool Reverses(AnimationTrack track, Layer layer)
	{
		foreach (var element in track.Reversed)
		{
			if (element.Id == layer.Id)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// The name of a state overlay: its element's label, or "from → to" for a link without one, and for a group or a
	/// reason or a note <see cref="AttentionDrawing.Name"/>.
	/// </summary>
	internal static string StateName(AnimationScope scope, StateOverlay overlay) =>
		overlay.Kind is StateOverlayKind.Group or StateOverlayKind.Because or StateOverlayKind.Note ? AttentionDrawing.Name(scope, overlay) : OwnerName(scope, overlay.Owner);

	/// <summary>The name of an overlay's element: its label, or "from → to" for a link without one.</summary>
	internal static string OwnerName(AnimationScope scope, AnimationElement owner)
	{
		ScopeElement? element = null;
		foreach (var candidate in scope.Elements)
		{
			if (candidate.Element == owner)
			{
				element = candidate;
				break;
			}
		}

		if (element is null)
		{
			return owner.Id;
		}

		return element.Label.Length == 0 && element.From is not null && element.To is not null
			? $"{scope.LabelOf(element.From)} → {scope.LabelOf(element.To)}"
			: element.Label;
	}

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
	private static List<(string, string)> Names(AnimationScope scope, DiagramAnimation animation, Dictionary<string, Layer> layers, AnimationStates? states, AnimationMessages? messages)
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

		// A follower, such as a pie's legend entry, is named as its leader.
		foreach (var follower in scope.Followers)
		{
			if (wanted.Remove(follower.Element.Id))
			{
				names.Add((follower.Element.Id, follower.Leader.Label));
			}
		}

		foreach (var layer in scope.Layers)
		{
			if (wanted.Remove(layer.Element.Id))
			{
				names.Add((layer.Element.Id, layer.Label));
			}
		}

		// A state or message overlay is named as the element it is drawn on.
		foreach (var overlay in states?.Overlays ?? [])
		{
			if (wanted.Remove(overlay.Id))
			{
				names.Add((overlay.Id, StateName(scope, overlay)));
			}
		}

		foreach (var overlay in messages?.Overlays ?? [])
		{
			if (wanted.Remove(overlay.Id))
			{
				names.Add((overlay.Id, OwnerName(scope, overlay.Owner)));
			}
		}

		foreach (var level in scope.Drill?.Elements(animation) ?? [])
		{
			if (wanted.Remove(level.Element.Id))
			{
				names.Add((level.Element.Id, level.Label));
			}
		}

		// An id the scope does not hold, which no renderer draws, is named by itself.
		var unnamed = new List<string>(wanted);
		unnamed.Sort(StringComparer.Ordinal);
		foreach (var id in unnamed)
		{
			names.Add((id, id));
		}

		return names;

		string Label(string id) => scope.LabelOf(id);
	}

	/// <summary>
	/// One SVG cut from the still: the base, a run of untouched elements, <c>static:&lt;n&gt;</c>, or a run of one animated
	/// element's elements, by its id. <see cref="Index"/> is its place in the manifest's layers, or -1 for the base.
	/// </summary>
	internal sealed class Part(string id, Layer? layer, SvgElement root, int index)
	{
		public string Id { get; } = id;

		/// <summary>The animated element, or <c>null</c> for untouched elements.</summary>
		public Layer? Layer { get; } = layer;

		public SvgElement Root { get; } = root;

		public int Index { get; } = index;

		public string FileName => "layer-" + Index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".svg";

		/// <summary>Each element of the part with the groups around it below the root, in the still's order.</summary>
		public List<(SvgElement Element, List<SvgElement> Groups)> Units { get; } = [];

		/// <summary>Whether the manifest gives this part the animated element's path, paint, dash and centre.</summary>
		public bool Painter { get; set; }

		/// <summary>Whether the view leaves the part where it is.</summary>
		public bool Fixed { get; init; }

		/// <summary>Whether <paramref name="element"/> is in one of the part's elements.</summary>
		public bool Holds(SvgElement element)
		{
			foreach (var (unit, _) in Units)
			{
				if (unit.Start <= element.Start && element.End <= unit.End)
				{
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>
	/// An element of the still, as places in its bytes: where its start tag starts and ends and where the element ends.
	/// <see cref="Scan"/> reads the writer's own output, whose attribute values and text escape every <c>&lt;</c> and
	/// <c>&gt;</c>.
	/// </summary>
	internal sealed class SvgElement(string name, int start, int tagEnd)
	{
		public string Name { get; } = name;

		public int Start { get; } = start;

		public int TagEnd { get; } = tagEnd;

		public int End { get; private set; } = tagEnd;

		public List<SvgElement> Children { get; } = [];

		public bool HasText { get; private set; }

		/// <summary>An empty <c>g</c> or <c>defs</c>, which draws nothing wherever it is.</summary>
		public bool DrawsNothing => Children.Count == 0 && !HasText && Name is "g" or "defs";

		public static SvgElement Scan(ReadOnlySpan<byte> bytes)
		{
			SvgElement? root = null;
			var open = new Stack<SvgElement>();
			var at = 0;
			while (at < bytes.Length)
			{
				if (bytes[at] != (byte)'<')
				{
					var next = bytes[at..].IndexOf((byte)'<');
					if (open.TryPeek(out var parent))
					{
						parent.HasText = true;
					}

					at = next < 0 ? bytes.Length : at + next;
					continue;
				}

				var close = at + bytes[at..].IndexOf((byte)'>');
				if (bytes[at + 1] == (byte)'/')
				{
					open.Pop().End = close + 1;
					at = close + 1;
					continue;
				}

				var nameEnd = at + 1 + bytes[(at + 1)..close].IndexOfAny((byte)' ', (byte)'/');
				nameEnd = nameEnd <= at ? close : nameEnd;
				var element = new SvgElement(Encoding.ASCII.GetString(bytes[(at + 1)..nameEnd]), at, close + 1);
				if (open.TryPeek(out var container))
				{
					container.Children.Add(element);
				}
				else
				{
					root ??= element;
				}

				if (bytes[close - 1] != (byte)'/')
				{
					open.Push(element);
				}

				at = close + 1;
			}

			return root ?? throw new InvalidOperationException("The still has no root element.");
		}
	}

	/// <summary>One animated element: its spans, the shape a painter redraws, its centre and its tracks.</summary>
	internal sealed class Layer(string id, AnimationElementKind kind, int index, LayerGeometry? geometry, (double X, double Y)? center)
	{
		public string Id { get; } = id;

		public AnimationElementKind Kind { get; } = kind;

		public int Index { get; } = index;

		public LayerGeometry? Geometry { get; } = geometry;

		public (double X, double Y)? Center { get; } = center;

		/// <summary>The box of the element's shapes, recorded when a track scales it.</summary>
		public (double MinX, double MinY, double MaxX, double MaxY)? Box { get; init; }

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
}
