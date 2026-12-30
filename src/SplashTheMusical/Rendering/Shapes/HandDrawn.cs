using SplashTheMusical.Config;
using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Rough;
using SplashTheMusical.Layout.Venn;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Rendering.Shapes;

/// <summary>
/// The roughjs state of one render in the <c>handDrawn</c> look: the <c>handDrawnSeed</c> each call passes, the stand-in
/// for <c>Math.random</c>, which roughjs draws from when the seed is 0, and the theme colours <c>userNodeOverrides</c>
/// reads. mermaid.js draws every node at measure time, then the clusters and then the edges, and a caller makes its
/// calls in that order, because each draw of <c>Math.random</c> moves the one stream of the render.
/// </summary>
internal sealed class HandDrawn
{
	private readonly Mulberry32 _random;
	private readonly MermaidConfig _config;
	private readonly LayoutCheck _check;
	private readonly RoughStrokeBudget _budget;
	private List<(int Texts, int Order, Action Draw)>? _queue;

	private HandDrawn(MermaidConfig config, uint randomSeed, Checkpoint checkpoint, ResourceLimits limits, HandDrawnDetail detail)
	{
		_config = config;
		_check = new LayoutCheck(checkpoint.IsActive ? () => checkpoint.Check() : null);
		var maxLength = limits.MaxOutputLength;
		_budget = new RoughStrokeBudget(
			maxLength,
			chars => throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxOutputLength), chars, maxLength),
			detail == HandDrawnDetail.Light);
		Seed = SeedOf(config.HandDrawnSeed);
		_random = new Mulberry32(randomSeed);
		MathRandom = _random.Next;
		MainBackground = Theme("mainBkg");
		NodeBorder = Theme("nodeBorder");
	}

	/// <summary><c>handDrawnSeed</c> as roughjs's <c>Math.imul</c> reads it. 0 draws from <see cref="MathRandom"/>.</summary>
	public int Seed { get; }

	/// <summary>The render's <c>Math.random</c>, mulberry32 from <see cref="Diagrams.DiagramRenderContext.MathRandomSeed"/>.</summary>
	public Func<double> MathRandom { get; }

	public string? MainBackground { get; }

	public string? NodeBorder { get; }

	/// <summary>
	/// Whether the render draws in <see cref="HandDrawnDetail.Light"/>, where an edge keeps the classic look's path and a
	/// node the size its geometry gives it.
	/// </summary>
	public bool Light => _budget.Light;

	/// <summary>
	/// The state of a render in the <c>handDrawn</c> look, or <c>null</c> in any other look. Its fills check the
	/// context's <see cref="Diagrams.DiagramRenderContext.Checkpoint"/>, and throw
	/// <see cref="MermaidResourceLimitException"/> once their ops alone would write more than
	/// <see cref="ResourceLimits.MaxOutputLength"/>. Its options draw as the config's <c>handDrawn</c> asks, or
	/// else the context's <see cref="LookOptions.HandDrawnDetail"/>.
	/// </summary>
	public static HandDrawn? For(MermaidConfig config, Diagrams.DiagramRenderContext context) =>
		config.Look == "handDrawn"
			? new HandDrawn(config, context.MathRandomSeed, context.Checkpoint, context.Limits, config.HandDrawnDetail ?? context.Look.HandDrawnDetail)
			: null;

	/// <summary>A theme variable of the render's config as a string, or <c>null</c> when it is unset.</summary>
	public string? Theme(string name) =>
		_config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables && variables.Entries.TryGetValue(name, out var value)
			? value.Kind switch
			{
				MermaidValueKind.String => value.String,
				MermaidValueKind.Number => JsNumber.ToString(value.Number),
				_ => null,
			}
			: null;

	/// <summary>
	/// Runs a node's roughjs calls, or keeps them for <see cref="DrawQueued"/> after <see cref="BeginQueue"/>. mermaid.js
	/// inserts the nodes of a graph under one <c>Promise.all</c>, and a shape makes its roughjs calls once the texts it
	/// measures before them are done, so a node that measures fewer texts draws first, and nodes that measure as many
	/// draw in their order.
	/// </summary>
	/// <param name="texts">The texts the shape measures before the calls, each one <c>await</c> of <c>createText</c>.</param>
	public void Queue(int texts, Action draw)
	{
		ArgumentNullException.ThrowIfNull(draw);
		if (_queue is { } queue)
		{
			queue.Add((texts, queue.Count, draw));
		}
		else
		{
			draw();
		}
	}

	/// <summary>Keeps the calls <see cref="Queue"/> is given from now until <see cref="DrawQueued"/>.</summary>
	public void BeginQueue() => _queue ??= [];

	/// <summary>Runs the kept calls, fewest texts first and then in the order they came, and stops keeping them.</summary>
	public void DrawQueued()
	{
		if (_queue is not { } queue)
		{
			return;
		}

		_queue = null;
		var order = new List<(int Texts, int Order, int Index)>(queue.Count);
		for (var i = 0; i < queue.Count; i++)
		{
			order.Add((queue[i].Texts, queue[i].Order, i));
		}

		order.Sort((a, b) => a.Texts != b.Texts ? a.Texts.CompareTo(b.Texts) : a.Order != b.Order ? a.Order.CompareTo(b.Order) : a.Index.CompareTo(b.Index));
		foreach (var (_, _, index) in order)
		{
			queue[index].Draw();
		}
	}

	/// <summary>Draws <paramref name="count"/> numbers from <see cref="MathRandom"/>, for what mermaid.js draws before or between its roughjs calls.</summary>
	public void Skip(int count)
	{
		for (var i = 0; i < count; i++)
		{
			_random.Next();
		}
	}

	/// <summary>
	/// roughjs's defaults with the render's seed and <c>Math.random</c>, the options of a call that passes only <c>seed</c>.
	/// In <see cref="HandDrawnDetail.Light"/> these and <see cref="NodeOverrides"/> also set <c>disableMultiStroke</c> and
	/// <c>disableMultiStrokeFill</c>, and their budget gives <see cref="RoughOptions.Light"/>.
	/// </summary>
	public RoughOptions Defaults() => new()
	{
		Seed = Seed,
		Unseeded = MathRandom,
		Check = _check,
		Budget = _budget,
		DisableMultiStroke = _budget.Light,
		DisableMultiStrokeFill = _budget.Light,
	};

	/// <summary>
	/// <c>userNodeOverrides(node, {})</c>: roughness 0.7, a hachure fill 1.5 wide and 1.5 apart, and the node's fill,
	/// stroke, stroke width and dash array from its class and own styles over the theme's <c>mainBkg</c> and
	/// <c>nodeBorder</c>.
	/// </summary>
	public RoughOptions NodeOverrides(IReadOnlyList<string> compiledStyles, IReadOnlyList<string> styles)
	{
		var map = StylesMap(compiledStyles, styles);
		var strokeWidth = map.TryGetValue("stroke-width", out var width) && width is { Length: > 0 } ? JsDate.ToNumber(width.Replace("px", "", StringComparison.Ordinal)) : 1.3;
		return new RoughOptions
		{
			Roughness = 0.7,
			Fill = Truthy(map.GetValueOrDefault("fill")) ?? MainBackground,
			FillStyle = "hachure",
			FillWeight = 1.5,
			HachureGap = 1.5,
			Stroke = Truthy(map.GetValueOrDefault("stroke")) ?? NodeBorder ?? "undefined",
			Seed = Seed,
			Unseeded = MathRandom,
			Check = _check,
			Budget = _budget,
			StrokeWidth = strokeWidth,
			FillLineDash = [0, 0],
			StrokeLineDash = StrokeDashArray(map.GetValueOrDefault("stroke-dasharray")),
			DisableMultiStroke = _budget.Light,
			DisableMultiStrokeFill = _budget.Light,
		};
	}

	/// <summary>The options of <paramref name="element"/>'s roughjs call: its own, or the node's <see cref="NodeOverrides"/> under them.</summary>
	public RoughOptions Options(ShapeRough? rough, IReadOnlyList<string> compiledStyles, IReadOnlyList<string> styles)
	{
		var o = rough is { NodeOverrides: false } ? Defaults() : NodeOverrides(compiledStyles, styles);
		if (rough is null)
		{
			return o;
		}

		var fill = rough.FillVariable is { } fillVariable ? Theme(fillVariable) ?? ShapeRough.NoFill : rough.Fill;
		var stroke = rough.StrokeVariables is { } strokeVariables ? FirstThemed(strokeVariables) ?? "undefined" : rough.Stroke;
		return new RoughOptions(o)
		{
			Roughness = rough.Roughness ?? o.Roughness,
			Fill = fill is null ? o.Fill : fill == ShapeRough.NoFill ? null : fill,
			FillStyle = rough.FillStyle ?? o.FillStyle,
			FillWeight = rough.FillWeight ?? o.FillWeight,
			HachureGap = rough.HachureGap ?? o.HachureGap,
			HachureAngle = rough.HachureAngle ?? o.HachureAngle,
			Stroke = stroke ?? o.Stroke,
			StrokeWidth = rough.StrokeWidth ?? o.StrokeWidth,
			StrokeLineDash = rough.StrokeLineDash ?? o.StrokeLineDash,
		};
	}

	private string? FirstThemed(IReadOnlyList<string> variables)
	{
		foreach (var variable in variables)
		{
			if (Theme(variable) is { Length: > 0 } value)
			{
				return value;
			}
		}

		return null;
	}

	/// <summary>The roughjs drawable of a rough element, in its own space.</summary>
	public static RoughDrawable Draw(ShapeElement element, RoughOptions o) => element.Kind switch
	{
		ShapeElementKind.Rect => RoughGenerator.Rectangle(element.X, element.Y, element.Width, element.Height, o),
		ShapeElementKind.Polygon => RoughGenerator.Polygon(RoughPoints(element.Points!), o),
		ShapeElementKind.Path => RoughGenerator.Path(element.PathData, o),
		ShapeElementKind.Circle => RoughGenerator.Circle(element.X, element.Y, element.Rx * 2, o),
		ShapeElementKind.Ellipse => RoughGenerator.Ellipse(element.X, element.Y, element.Rx * 2, element.Ry * 2, o),
		ShapeElementKind.Line => RoughGenerator.Line(element.X, element.Y, element.Width, element.Height, o),
		_ => throw new InvalidOperationException($"roughjs draws no {element.Kind}."),
	};

	private static RoughPoint[] RoughPoints(IReadOnlyList<ShapePoint> points)
	{
		var rough = new RoughPoint[points.Count];
		for (var i = 0; i < points.Count; i++)
		{
			rough[i] = new RoughPoint(points[i].X, points[i].Y);
		}

		return rough;
	}

	/// <summary>
	/// The geometry with each rough element drawn through roughjs, in the order of their <see cref="ShapeElement.RoughOrder"/>
	/// and then of the document, and sized again by the drawn elements and the label, as <c>insertMeasuredNode</c>
	/// measures the node's group.
	/// </summary>
	public ShapeGeometry Apply(ShapeGeometry geometry, IReadOnlyList<string> compiledStyles, IReadOnlyList<string> styles)
	{
		var rough = new List<ShapeElement>();
		Collect(geometry.Elements, rough);
		if (rough.Count == 0)
		{
			return geometry;
		}

		var drawn = new RoughDrawable[rough.Count];
		var order = new List<(int RoughOrder, int Index)>(rough.Count);
		for (var i = 0; i < rough.Count; i++)
		{
			order.Add((rough[i].RoughOrder, i));
		}

		order.Sort((a, b) => a.RoughOrder != b.RoughOrder ? a.RoughOrder.CompareTo(b.RoughOrder) : a.Index.CompareTo(b.Index));
		foreach (var (_, index) in order)
		{
			var element = rough[index];
			var drawable = Draw(element, Options(element.RoughCall, compiledStyles, styles));

			// An element the geometry holds twice takes the drawable drawn for it last at both places.
			for (var i = 0; i < rough.Count; i++)
			{
				if (ReferenceEquals(rough[i], element))
				{
					drawn[i] = drawable;
				}
			}
		}

		var next = 0;
		var elements = Replace(geometry.Elements, drawn, ref next);
		var bounds = ShapeDrawings.BoundsOf(elements, geometry.Label, geometry.LabelTranslate);
		return new ShapeGeometry
		{
			Width = bounds.Width,
			Height = bounds.Height,
			Bounds = bounds,
			Elements = elements,
			Label = geometry.Label,
			LabelTranslate = geometry.LabelTranslate,
			Intersect = geometry.Intersect,
			Picture = geometry.Picture,
		};
	}

	private static bool IsRough(ShapeElement element) => element.Rough && element.Drawable is null && element.Kind != ShapeElementKind.Group;

	private static void Collect(IReadOnlyList<ShapeElement> elements, List<ShapeElement> rough)
	{
		foreach (var element in elements)
		{
			if (IsRough(element))
			{
				rough.Add(element);
			}

			if (element.Children is { } children)
			{
				Collect(children, rough);
			}
		}
	}

	/// <summary>
	/// The elements with the drawables of <paramref name="drawn"/>, which <see cref="Collect"/> gave in the order this
	/// walk meets the rough elements. <paramref name="next"/> is the index of the next one.
	/// </summary>
	private static ShapeElement[] Replace(IReadOnlyList<ShapeElement> elements, RoughDrawable[] drawn, ref int next)
	{
		var result = new ShapeElement[elements.Count];
		for (var i = 0; i < elements.Count; i++)
		{
			var element = elements[i];
			if (IsRough(element))
			{
				element = element with { Drawable = drawn[next++] };
			}

			if (element.Children is { } children)
			{
				element = element with { Children = Replace(children, drawn, ref next) };
			}

			result[i] = element;
		}

		return result;
	}

	/// <summary><c>compileStyles</c>' map: the class styles, then the node's own, each split at its first colon and trimmed, the last of a key winning.</summary>
	public static Dictionary<string, string?> StylesMap(IReadOnlyList<string> compiledStyles, IReadOnlyList<string> styles)
	{
		var map = new Dictionary<string, string?>(StringComparer.Ordinal);
		for (var i = 0; i < compiledStyles.Count + styles.Count; i++)
		{
			var style = i < compiledStyles.Count ? compiledStyles[i] : styles[i - compiledStyles.Count];
			var parts = style.Split(':');
			map[parts[0].Trim()] = parts.Length > 1 ? parts[1].Trim() : null;
		}

		return map;
	}

	/// <summary><c>getStrokeDashArray</c>: the first two numbers of a dash array, one repeated, NaN read as 0, or <c>[0, 0]</c> for none.</summary>
	private static double[] StrokeDashArray(string? style)
	{
		if (string.IsNullOrEmpty(style))
		{
			return [0, 0];
		}

		var parts = style.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
		double Number(int i) => i < parts.Length && JsDate.ToNumber(parts[i]) is var n && !double.IsNaN(n) ? n : 0;
		return parts.Length <= 1 ? [Number(0), Number(0)] : [Number(0), Number(1)];
	}

	private static string? Truthy(string? value) => string.IsNullOrEmpty(value) ? null : value;

	/// <summary>The seed <c>Math.imul</c> makes of <c>handDrawnSeed</c>: its integer part, modulo 2 to the 32.</summary>
	private static int SeedOf(double? seed) =>
		seed is { } value && double.IsFinite(value) ? unchecked((int)(uint)(long)Math.Truncate(value % 4294967296.0)) : 0;
}

/// <summary>
/// The options a shape passes roughjs for one element, over <c>userNodeOverrides(node, {})</c>, or over roughjs's
/// defaults when <see cref="NodeOverrides"/> is false. A null value keeps the base's.
/// </summary>
internal sealed record ShapeRough
{
	/// <summary>Options that fill nothing.</summary>
	internal static ShapeRough Unfilled { get; } = BuildUnfilled();

	private static ShapeRough BuildUnfilled()
	{
		return new ShapeRough { Fill = "none" };
	}

	/// <summary>The fill value that stands for roughjs's <c>fill: undefined</c>, no fill at all, as <c>fill: 'none'</c> is not.</summary>
	public const string NoFill = "\0undefined";

	public bool NodeOverrides { get; init; } = true;

	public double? Roughness { get; init; }

	public string? Fill { get; init; }

	public string? FillStyle { get; init; }

	public double? FillWeight { get; init; }

	public double? HachureGap { get; init; }

	public double? HachureAngle { get; init; }

	public string? Stroke { get; init; }

	public double? StrokeWidth { get; init; }

	public IReadOnlyList<double>? StrokeLineDash { get; init; }

	/// <summary>The theme variable whose value is the fill, read when <see cref="Fill"/> is null. Unset, it gives no fill.</summary>
	public string? FillVariable { get; init; }

	/// <summary>The theme variables whose first set value is the stroke, read when <see cref="Stroke"/> is null.</summary>
	public IReadOnlyList<string>? StrokeVariables { get; init; }
}
