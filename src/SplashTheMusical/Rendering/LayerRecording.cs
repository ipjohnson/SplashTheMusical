using SplashTheMusical.Animations;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Rendering;

/// <summary>
/// What the attribute output records for <see cref="Mermaid.Render(MermaidDocument, RenderOptions?, CancellationToken)"/>:
/// the places in the document of the elements each animated element's renderer writes between
/// <see cref="SvgWriter.BeginLayer(string)"/> and <see cref="SvgWriter.EndLayer"/>, and the shape and paint of each
/// layer that a painter redraws.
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
	private Affine _spanParent;
	private int _geometryDepth = -1;
	private int _effects;
	private int _apartEffects;

	// The first stop's colour of each linearGradient, which stands in for a url() stroke that names it, and the gradient
	// whose stops are being written.
	private Dictionary<string, Paint>? _gradients;
	private string? _gradient;
	private int _gradientDepth = -1;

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
			Spans.Add(new LayerSpan(_active, _spanStart, Position, _spanParent));
		}

		_active = -1;
		_pending = false;
		_geometryDepth = -1;
	}

	/// <summary>
	/// Starts the elements of an effect, whose shapes are not the layer's <see cref="Geometry"/>. An effect
	/// <paramref name="apart"/> from the element's other shapes is not in its <see cref="Bounds"/> either.
	/// </summary>
	public void BeginEffect(bool apart)
	{
		_effects++;
		_apartEffects += apart ? 1 : 0;
	}

	/// <summary>Ends the elements <see cref="BeginEffect"/> started.</summary>
	public void EndEffect(bool apart)
	{
		_effects--;
		_apartEffects -= apart ? 1 : 0;
	}

	/// <summary>An element starts at <paramref name="depth"/>, after its parent's start tag was written to the document.</summary>
	public void ElementStarts(int depth, bool toDocument)
	{
		if (!_pending || !toDocument)
		{
			return;
		}

		_pending = false;
		_spanStart = Position;
		_spanDepth = depth;
		_spanParent = depth == 0 ? Affine.Identity : _matrix[depth - 1];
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
		if (depth > 0 && name == "svg")
		{
			own = own.Then(Viewport(resolved));
		}

		_matrix[depth] = depth == 0 ? own : _matrix[depth - 1].Then(own);
		if (depth == 0)
		{
			ViewBox = RootBox(resolved);
			return;
		}

		RecordGradient(depth, name, resolved);
		if (_active < 0 || _pending || !toDocument || depth < _spanDepth || style is null)
		{
			return;
		}

		var shape = name is "path" or "line" or "rect" or "circle" or "ellipse" or "polygon" or "polyline";
		if (!shape)
		{
			return;
		}

		if (Painted[_active] && _effects == 0 && Geometry[_active] is null && IsGeometry(Elements[_active].Kind, name))
		{
			var outline = PathData.Outline(name, a => Attribute(resolved, a));
			if (outline is not null)
			{
				var ownTransform = resolved.TryGet("transform", out var text) ? text.ToString() : null;
				var geometry = new LayerGeometry(name, outline, _matrix[depth], ownTransform, style.Fill, style.FillOpacity, Solid(style.Stroke), style.StrokeOpacity, StrokeWidth(style), style.Dashes, style.DashOffset)
				{
					TagStart = _tagStart[depth],
					TagEnd = _tagEnd[depth],
				};
				Geometry[_active] = geometry;
				_geometryDepth = depth;
			}
		}

		if (Scaled[_active] && _apartEffects == 0 && PathData.Outline(name, a => Attribute(resolved, a)) is { } path && PathSampler.Read(path) is { } sampled && sampled.Bounds() is { } box)
		{
			var m = _matrix[depth];
			var bounds = Bounds[_active];
			foreach (var corner in (ReadOnlySpan<(double X, double Y)>)[(box.MinX, box.MinY), (box.MaxX, box.MinY), (box.MinX, box.MaxY), (box.MaxX, box.MaxY)])
			{
				var (px, py) = m.Apply(corner.X, corner.Y);
				if (bounds.HasValue)
				{
					var b = bounds.Value;
					bounds = (Math.Min(b.MinX, px), Math.Min(b.MinY, py), Math.Max(b.MaxX, px), Math.Max(b.MaxY, py));
				}
				else
				{
					bounds = (px, py, px, py);
				}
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

	/// <summary>
	/// The elements written since the active layer's <see cref="Geometry"/> ended are its markers, so a travel along it is
	/// drawn over them.
	/// </summary>
	public void EndMarkers()
	{
		if (_active >= 0 && Geometry[_active] is { End: > 0 } geometry)
		{
			geometry.End = Position;
		}
	}

	/// <summary>
	/// Keeps the first stop's <c>stop-color</c> of each <c>linearGradient</c> with an id, such as a sankey flow's, so a
	/// travel along a shape the gradient strokes takes that colour, as the stylesheet output's travel does.
	/// </summary>
	private void RecordGradient(int depth, string name, ResolvedAttributes resolved)
	{
		if (name == "linearGradient")
		{
			_gradient = resolved.TryGet("id", out var id) ? id.ToString() : null;
			_gradientDepth = depth;
			return;
		}

		if (name == "stop" && _gradient is { } gradient && depth == _gradientDepth + 1 && resolved.TryGet("stop-color", out var color))
		{
			_gradients ??= new Dictionary<string, Paint>(StringComparer.Ordinal);
			_gradients.TryAdd(gradient, Paint.Parse(color.ToString(), Rgba.Black));
			_gradient = null;
		}
	}

	/// <summary>The colour of the gradient a <c>url(#id)</c> paint names, or the paint as it is.</summary>
	private Paint Solid(Paint paint)
	{
		if (!paint.Text.StartsWith("url(#", StringComparison.Ordinal) || !paint.Text.EndsWith(')') || _gradients is null)
		{
			return paint;
		}

		var first = _gradients.GetValueOrDefault(paint.Text[5..^1]);
		return first.Text.StartsWith('#') ? first : paint;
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

	/// <summary>
	/// What a nested <c>svg</c>, such as an icon's, does to its content's coordinates: its <c>viewBox</c> fitted into its
	/// <c>x</c>, <c>y</c>, <c>width</c> and <c>height</c>, centred and kept in proportion unless
	/// <c>preserveAspectRatio</c> is <c>none</c>.
	/// </summary>
	private static Affine Viewport(ResolvedAttributes resolved)
	{
		var x = Number(resolved, "x") ?? 0;
		var y = Number(resolved, "y") ?? 0;
		if (resolved.ViewBox() is not var (left, top, boxWidth, boxHeight) || boxWidth <= 0 || boxHeight <= 0
			|| Number(resolved, "width") is not { } width || Number(resolved, "height") is not { } height)
		{
			return Affine.Translate(x, y);
		}

		var (sx, sy) = (width / boxWidth, height / boxHeight);
		if (!(resolved.TryGet("preserveAspectRatio", out var ratio) && ratio.Trim().SequenceEqual("none")))
		{
			sx = sy = Math.Min(sx, sy);
		}

		var dx = x + ((width - (boxWidth * sx)) / 2) - (left * sx);
		var dy = y + ((height - (boxHeight * sy)) / 2) - (top * sy);
		return new Affine(sx, 0, 0, sy, dx, dy);

		static double? Number(ResolvedAttributes resolved, string name) =>
			resolved.TryGet(name, out var text) && double.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var value) ? value : null;
	}

	private static (double, double, double, double) RootBox(ResolvedAttributes resolved)
	{
		if (resolved.ViewBox() is { } viewBox)
		{
			return viewBox;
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
/// The sibling elements of one layer the renderer wrote together, from <see cref="Start"/> to <see cref="End"/>
/// of the document. <see cref="Parent"/> takes their parent's coordinates to the root's.
/// </summary>
internal readonly struct LayerSpan(int layer, int start, int end, Affine parent)
{
	public int Layer { get; } = layer;

	public int Start { get; } = start;

	public int End { get; } = end;

	public Affine Parent { get; } = parent;
}

/// <summary>
/// The shape of a layer a painter redraws, its outline in its own coordinates, the transform from them to the root's,
/// its own <c>transform</c>, and the paint the cascade gave it.
/// </summary>
internal sealed class LayerGeometry(
	string name,
	string outline,
	Affine toRoot,
	string? ownTransform,
	Paint fill,
	double fillOpacity,
	Paint stroke,
	double strokeOpacity,
	double strokeWidth,
	double[]? dashes,
	double dashOffset)
{
	public string Name { get; } = name;

	public string Outline { get; } = outline;

	public Affine ToRoot { get; } = toRoot;

	public string? OwnTransform { get; } = ownTransform;

	public Paint Fill { get; } = fill;

	public double FillOpacity { get; } = fillOpacity;

	public Paint Stroke { get; } = stroke;

	public double StrokeOpacity { get; } = strokeOpacity;

	public double StrokeWidth { get; } = strokeWidth;

	public double[]? Dashes { get; } = dashes;

	public double DashOffset { get; } = dashOffset;

	/// <summary>Where the element's start tag starts in the document.</summary>
	public int TagStart { get; init; }

	/// <summary>Where the element's start tag ends.</summary>
	public int TagEnd { get; init; }

	/// <summary>Where the element ends, after the markers drawn after it.</summary>
	public int End { get; set; }
}
