using SplashTheMusical.Animations;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Rendering;

/// <summary>
/// What the attribute output records for <see cref="Mermaid.RenderAnimated(MermaidDocument, RenderOptions?, CancellationToken)"/>:
/// the places in the document of the elements each animated element's renderer writes between
/// <see cref="SvgWriter.BeginLayer(string)"/> and <see cref="SvgWriter.EndLayer"/>, the start tags around them, and the
/// shape and paint of each layer that a painter redraws.
/// </summary>
internal sealed class LayerRecording
{
	private readonly Dictionary<string, int> _index;
	private readonly PooledBufferWriter _document;

	// The start tag of each open element, as places in the document, and the transform from its coordinates to the root's.
	private int[] _tagStart = new int[16];
	private int[] _tagEnd = new int[16];
	private Affine[] _matrix = new Affine[16];

	private int _active = -1;
	private int _nesting;
	private bool _pending;
	private int _spanStart;
	private int _spanDepth;
	private int _tagsStart;
	private Affine _spanParent;
	private int _geometryDepth = -1;

	/// <param name="ids">The id of each animated element, by its layer's slot.</param>
	/// <param name="painted">By slot, whether a painter redraws the layer, so it needs its shape and paint.</param>
	/// <param name="scaled">By slot, whether a track scales the layer, so it needs its centre.</param>
	public LayerRecording(IReadOnlyList<AnimationElement> ids, bool[] painted, bool[] scaled, PooledBufferWriter document)
	{
		Elements = ids;
		_index = new Dictionary<string, int>(ids.Count, StringComparer.Ordinal);
		for (var i = 0; i < ids.Count; i++)
		{
			_index.TryAdd(ids[i].Id, i);
		}

		Painted = painted;
		Scaled = scaled;
		Geometry = new LayerGeometry?[ids.Count];
		Bounds = new (double, double, double, double)?[ids.Count];
		_document = document;
	}

	public IReadOnlyList<AnimationElement> Elements { get; }

	public bool[] Painted { get; }

	public bool[] Scaled { get; }

	/// <summary>The spans of the layers, in document order.</summary>
	public List<LayerSpan> Spans { get; } = [];

	/// <summary>The start tags around the spans, which <see cref="LayerSpan.TagsStart"/> indexes.</summary>
	public List<LayerTag> Tags { get; } = [];

	/// <summary>By slot, the first shape of the layer, as a painter redraws it.</summary>
	public LayerGeometry?[] Geometry { get; }

	/// <summary>By slot, the box of the layer's shapes in the root's coordinates, for a layer a track scales.</summary>
	public (double MinX, double MinY, double MaxX, double MaxY)?[] Bounds { get; }

	/// <summary>The root's <c>viewBox</c>, or its size.</summary>
	public (double X, double Y, double Width, double Height) ViewBox { get; private set; }

	private int Position => _document.WrittenSpan.Length;

	/// <summary>Starts the elements of <paramref name="id"/>'s layer. A layer inside another one is part of it.</summary>
	public void Begin(string id)
	{
		if (_nesting++ > 0)
		{
			return;
		}

		_active = _index.GetValueOrDefault(id, -1);
		_pending = _active >= 0;
	}

	/// <summary>Ends the elements of the layer <see cref="Begin"/> started.</summary>
	public void End()
	{
		if (_nesting == 0 || --_nesting > 0)
		{
			return;
		}

		if (_active >= 0 && !_pending)
		{
			Spans.Add(new LayerSpan(_active, _spanStart, Position, _tagsStart, Tags.Count - _tagsStart, _spanParent));
		}

		_active = -1;
		_pending = false;
		_geometryDepth = -1;
	}

	/// <summary>An element starts at <paramref name="depth"/>, after its parent's start tag was written to the document.</summary>
	public void ElementStarts(int depth, SvgWriter.AttributeOutput styles, bool toDocument)
	{
		if (!_pending || !toDocument)
		{
			return;
		}

		_pending = false;
		_spanStart = Position;
		_spanDepth = depth;
		_tagsStart = Tags.Count;
		_spanParent = depth == 0 ? Affine.Identity : _matrix[depth - 1];
		for (var d = 0; d < depth; d++)
		{
			if (styles.OutputNames[d] is { Length: > 0 } name && _tagEnd[d] > _tagStart[d])
			{
				Tags.Add(new LayerTag(_tagStart[d], _tagEnd[d], name));
			}
		}
	}

	/// <summary>The start tag of the element at <paramref name="depth"/> is about to be written.</summary>
	public void TagStarts(int depth)
	{
		Grow(depth);
		_tagStart[depth] = Position;
		_tagEnd[depth] = Position;
	}

	/// <summary>
	/// The start tag of the element at <paramref name="depth"/> was written, with the attributes the cascade gave it.
	/// </summary>
	public void TagWritten(int depth, string name, ResolvedAttributes resolved, ComputedStyle? style, bool toDocument)
	{
		Grow(depth);
		if (toDocument)
		{
			_tagEnd[depth] = Position;
		}

		var own = resolved.TryGet("transform", out var transform) && Affine.Parse(transform) is { } parsed ? parsed : Affine.Identity;
		_matrix[depth] = depth == 0 ? own : _matrix[depth - 1].Then(own);
		if (depth == 0)
		{
			ViewBox = RootBox(resolved);
			return;
		}

		if (_active < 0 || _pending || !toDocument || depth < _spanDepth || style is null)
		{
			return;
		}

		var shape = name is "path" or "line" or "rect" or "circle" or "ellipse" or "polygon" or "polyline";
		if (!shape)
		{
			return;
		}

		if (Painted[_active] && Geometry[_active] is null && IsGeometry(Elements[_active].Kind, name))
		{
			var outline = PathData.Outline(name, a => Attribute(resolved, a));
			if (outline is not null)
			{
				var ownTransform = resolved.TryGet("transform", out var text) ? text.ToString() : null;
				Geometry[_active] = new LayerGeometry(name, outline, _matrix[depth], ownTransform, style.Fill, style.FillOpacity, style.Stroke, style.StrokeOpacity, StrokeWidth(style), style.Dashes, style.DashOffset)
				{
					TagStart = _tagStart[depth],
					TagEnd = _tagEnd[depth],
				};
				_geometryDepth = depth;
			}
		}

		if (Scaled[_active] && PathData.Outline(name, a => Attribute(resolved, a)) is { } path && PathSampler.Read(path)?.Bounds() is { } box)
		{
			var m = _matrix[depth];
			var bounds = Bounds[_active];
			foreach (var (x, y) in (ReadOnlySpan<(double, double)>)[(box.MinX, box.MinY), (box.MaxX, box.MinY), (box.MinX, box.MaxY), (box.MaxX, box.MaxY)])
			{
				var (px, py) = m.Apply(x, y);
				bounds = bounds is { } b ? (Math.Min(b.MinX, px), Math.Min(b.MinY, py), Math.Max(b.MaxX, px), Math.Max(b.MaxY, py)) : (px, py, px, py);
			}

			Bounds[_active] = bounds;
		}
	}

	/// <summary>The element at <paramref name="depth"/> ended, with the markers drawn after it.</summary>
	public void ElementEnded(int depth)
	{
		if (depth == _geometryDepth && _active >= 0 && Geometry[_active] is { } geometry)
		{
			geometry.End = Position;
			_geometryDepth = -1;
		}
	}

	// An edge or a message is redrawn by its line, and any other element by its outline.
	private static bool IsGeometry(AnimationElementKind kind, string name) =>
		kind is AnimationElementKind.Edge or AnimationElementKind.Message ? name is "path" or "line" or "polyline" : name != "line";

	private static string? Attribute(ResolvedAttributes resolved, string name) => resolved.TryGet(name, out var value) ? value.ToString() : null;

	private static double StrokeWidth(ComputedStyle style)
	{
		var text = (style.WrittenStrokeWidth ?? "1").AsSpan().Trim();
		if (text.EndsWith("px", StringComparison.Ordinal))
		{
			text = text[..^2];
		}

		var at = 0;
		return Affine.TryNumber(text, ref at, out var width) && at == text.Length && width >= 0 ? width : 1;
	}

	private static (double, double, double, double) RootBox(ResolvedAttributes resolved)
	{
		Span<double> numbers = stackalloc double[4];
		if (resolved.TryGet("viewBox", out var box))
		{
			var at = 0;
			var count = 0;
			while (count < 4)
			{
				while (at < box.Length && (char.IsWhiteSpace(box[at]) || box[at] == ','))
				{
					at++;
				}

				if (!Affine.TryNumber(box, ref at, out numbers[count]))
				{
					break;
				}

				count++;
			}

			if (count == 4)
			{
				return (numbers[0], numbers[1], numbers[2], numbers[3]);
			}
		}

		var width = resolved.TryGet("width", out var w) && double.TryParse(w, System.Globalization.CultureInfo.InvariantCulture, out var wv) ? wv : 0;
		var height = resolved.TryGet("height", out var h) && double.TryParse(h, System.Globalization.CultureInfo.InvariantCulture, out var hv) ? hv : 0;
		return (0, 0, width, height);
	}

	private void Grow(int depth)
	{
		if (depth < _tagStart.Length)
		{
			return;
		}

		var size = Math.Max(depth + 1, _tagStart.Length * 2);
		Array.Resize(ref _tagStart, size);
		Array.Resize(ref _tagEnd, size);
		Array.Resize(ref _matrix, size);
	}
}

/// <summary>
/// The elements of one layer the renderer wrote together, from <paramref name="Start"/> to <paramref name="End"/> of the
/// document, inside the start tags <see cref="LayerRecording.Tags"/> holds from <paramref name="TagsStart"/>.
/// <paramref name="Parent"/> takes their parent's coordinates to the root's.
/// </summary>
internal readonly record struct LayerSpan(int Layer, int Start, int End, int TagsStart, int TagsCount, Affine Parent);

/// <summary>A start tag around a span, from <paramref name="Start"/> to <paramref name="End"/> of the document, and its element's name.</summary>
internal readonly record struct LayerTag(int Start, int End, string Name);

/// <summary>
/// The shape of a layer a painter redraws, its outline in its own coordinates, the transform from them to the root's,
/// its own <c>transform</c>, and the paint the cascade gave it.
/// </summary>
internal sealed record LayerGeometry(
	string Name,
	string Outline,
	Affine ToRoot,
	string? OwnTransform,
	Paint Fill,
	double FillOpacity,
	Paint Stroke,
	double StrokeOpacity,
	double StrokeWidth,
	double[]? Dashes,
	double DashOffset)
{
	/// <summary>Where the element's start tag starts in the document.</summary>
	public int TagStart { get; init; }

	/// <summary>Where the element's start tag ends.</summary>
	public int TagEnd { get; init; }

	/// <summary>Where the element ends, after the markers drawn after it.</summary>
	public int End { get; set; }
}
