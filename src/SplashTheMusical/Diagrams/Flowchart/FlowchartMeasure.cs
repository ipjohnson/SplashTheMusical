using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// Sizes what the dagre renderer measures in the browser: a node through its shape and <c>labelHelper</c>, as
/// <c>insertMeasuredNode</c> does, an edge's label as <c>insertEdgeLabel</c> does, and a subgraph's title as the
/// cluster's <c>rect</c> does.
/// </summary>
internal sealed class FlowchartMeasure
{
	/// <summary>The width <c>createText</c> wraps at when it is given none, as for edge labels.</summary>
	private const double DefaultWrapWidth = 200;

	/// <summary>The size of the box of the two nodes a self loop is laid out through: a <c>rect</c> 0.1 wide, as a float.</summary>
	private static readonly double DummySize = (double)0.1f;

	/// <summary>The padding the icon and image shapes' styles give each side of the label's <c>p</c>.</summary>
	private const double PicturedLabelPadding = 2;

	/// <summary><c>configureLabelImages</c>' <c>enlargingFactor</c>: a label of images alone shows each this many font sizes wide.</summary>
	private const double ImageSizeFactor = 5;

	/// <summary>
	/// The side of the square STM takes an image node's image to be when the node gives no <c>h</c> or <c>w</c>. mermaid.js
	/// reads the image's natural size once it loads, which STM does not do.
	/// </summary>
	private const double DefaultImageSide = 48;

	private readonly double? _configWrappingWidth;
	private readonly double _wrappingWidth;
	private readonly double _imageSize;
	private readonly double _minNodeWidth;
	private readonly double? _themeRadius;
	private readonly ShapeColors _colors;
	private readonly bool _flowchartHtmlLabels;
	private readonly bool _markdownAutoWrap;

	private readonly HashSet<string> _boxedClasses = new(StringComparer.Ordinal);

	/// <param name="nodeLabels">
	/// The <c>wrappingWidth</c> and <c>minWidth</c> the diagram's <c>getData</c> gives its nodes, or <c>null</c> for
	/// <c>flowchart.wrappingWidth</c> and <c>flowchart.minNodeWidth</c>.
	/// </param>
	/// <param name="checkpoint">The checkpoint of the render, which <see cref="Font"/> carries to the label wrapping.</param>
	public FlowchartMeasure(
		MermaidConfig config,
		string svgId,
		string diagramType,
		ITextMeasurer measurer,
		IReadOnlyList<FlowchartClass>? classes = null,
		(double? WrappingWidth, double? MinNodeWidth)? nodeLabels = null,
		Checkpoint checkpoint = default)
	{
		foreach (var definition in classes ?? [])
		{
			if (definition.Styles.Exists(BoxesInline))
			{
				_boxedClasses.Add(definition.Id);
			}
		}

		SvgId = svgId;
		DiagramType = diagramType;
		Look = config.Look ?? "classic";
		NodeHtmlLabels = config.HtmlLabels ?? true;
		EdgeHtmlLabels = config.HtmlLabels ?? config.Flowchart.HtmlLabels ?? true;
		_flowchartHtmlLabels = config.Flowchart.HtmlLabels ?? false;
		_configWrappingWidth = nodeLabels is { } labels ? labels.WrappingWidth : config.Flowchart.WrappingWidth;
		_wrappingWidth = Truthy(_configWrappingWidth) ? _configWrappingWidth!.Value : DefaultWrapWidth;
		_imageSize = ImageSizeFactor * (config.FontSize ?? 16);
		_minNodeWidth = (nodeLabels is { } minimum ? minimum.MinNodeWidth : config.Flowchart.MinNodeWidth) ?? 0;
		_markdownAutoWrap = config.MarkdownAutoWrap ?? true;
		Padding = Truthy(config.Flowchart.Padding) ? config.Flowchart.Padding!.Value : 8;
		LineColor = ThemeString(config, "lineColor");
		BadgeTextColors = [ThemeString(config, "background"), ThemeString(config, "primaryTextColor")];
		var family = ThemeString(config, "fontFamily") ?? config.FontFamily ?? "\"trebuchet ms\", verdana, arial, sans-serif";
		var size = ParseFontSize(ThemeString(config, "fontSize")) ?? config.FontSize ?? 16;
		Font = new FlowchartFont(measurer, family.TrimEnd(';'), size) { Checkpoint = checkpoint };
		_themeRadius = ParseFontSize(ThemeString(config, "radius"));
		_colors = new ShapeColors(ThemeString(config, "lineColor"), ThemeString(config, "mainBkg"), ThemeString(config, "nodeBorder"), ThemeString(config, "stateBorder"));
		ColorSlots = FlowchartStyles.IsColorTheme(config) ? FlowchartStyles.PaletteLength(config) : 0;
	}

	public string SvgId { get; }

	/// <summary>How many colour slots <c>stampColorSlot</c> cycles through, or 0 when the theme is not a colour theme.</summary>
	public int ColorSlots { get; }

	public string DiagramType { get; }

	public string Look { get; }

	/// <summary><c>flowchart.padding</c>, or 8 when it is 0, which each node gets.</summary>
	public double Padding { get; }

	/// <summary>The theme's <c>lineColor</c>, which colours a step edge's marks when its styles set no stroke.</summary>
	public string? LineColor { get; }

	/// <summary>The theme's <c>background</c> and <c>primaryTextColor</c>, the colours a step badge's number tries first.</summary>
	public IReadOnlyList<string?> BadgeTextColors { get; }

	public bool NodeHtmlLabels { get; }

	public bool EdgeHtmlLabels { get; }

	public FlowchartFont Font { get; }

	/// <summary>The width a node label without its own width wraps at: the configured wrapping width, or 200 when it is unset or 0.</summary>
	public double WrappingWidth => _wrappingWidth;

	/// <summary><c>node.minWidth</c>, the narrowest a node's label with text is.</summary>
	public double MinNodeWidth => _minNodeWidth;

	/// <summary>The font size a diagram's stylesheet gives its edge labels, or <c>null</c> for the theme's.</summary>
	public double? EdgeLabelFontSize { get; init; }

	/// <summary>
	/// The padding a diagram's <c>.labelBkg</c> rule, or a classDef on the group every label is in, gives each side of an
	/// HTML edge label, which widens its box.
	/// </summary>
	public double EdgeLabelPaddingX { get; init; }

	/// <summary>
	/// Whether a classDef named for the group mermaid.js draws every node and edge in, such as the block renderer's
	/// <c>block</c>, gives the <c>span</c> of every label a border, padding or margin through its <c>.class span</c> rule.
	/// </summary>
	public bool LabelGroupBoxed { get; init; }

	/// <summary>
	/// Whether a node's SVG label starts at x 0, as in a diagram whose styles give its labels no <c>text-anchor</c>, such
	/// as mindmap's. The label's box then starts at 0 rather than at half its width to the left, and each line starts
	/// at its left.
	/// </summary>
	public bool SvgLabelsStartAnchored { get; init; }

	/// <summary><c>markdownAutoWrap</c>, which is on unless the config sets it false.</summary>
	public bool MarkdownAutoWrap => _markdownAutoWrap;

	/// <summary>The <c>er</c> config and theme values an entity's <c>erBox</c> reads, or <c>null</c> outside an ER diagram.</summary>
	public Er.ErBoxSettings? ErBox { get; init; }

	/// <summary>
	/// Whether a node with a <see cref="FlowNode.Geometry"/> and an edge with a <see cref="FlowEdge.LabelBox"/> keep them, as
	/// those of a diagram that STM draws in a layout of its own do.
	/// </summary>
	public bool KeepsSizes { get; init; }

	/// <summary>
	/// The roughjs state the shapes, clusters and edges of a diagram in the <c>handDrawn</c> look are drawn with, or
	/// <c>null</c> when they are written as plain elements, as in any other look and in the types that do not set it.
	/// </summary>
	public HandDrawn? HandDrawn { get; init; }

	/// <summary><c>createText</c>'s label of <paramref name="text"/> at <paramref name="wrapWidth"/>, as HTML or as SVG text.</summary>
	public FlowchartLabelBox Text(string text, FlowchartLabelType type, double wrapWidth, bool html, FlowchartFont? font = null) =>
		html
			? FlowchartLabelText.Measure(FlowchartLabelText.Lines(text, type, true, _markdownAutoWrap), font ?? Font, wrapWidth, 0, true)
			: FlowchartLabelText.MeasureSvg(FlowchartLabels.SvgLines(text, type), font ?? Font, wrapWidth, 0, false);

	/// <summary>Draws the node's shape at its label's size and gives the node the size of the drawing.</summary>
	/// <param name="width">
	/// <c>node.width</c>, which a type that sizes its nodes itself, as block does, sets before <c>insertNode</c>.
	/// </param>
	/// <param name="height"><c>node.height</c>.</param>
	/// <param name="draw">The drawing function of a shape the library does not hold, such as block's <c>composite</c>.</param>
	public void Node(FlowNode node, string direction, double? width = null, double? height = null, Func<ShapeNode, ShapeGeometry>? draw = null)
	{
		if (KeepsSizes && node.Geometry is not null)
		{
			return;
		}

		if (node.Shape == "labelRect")
		{
			var dummy = new ShapeElement { Kind = ShapeElementKind.Rect, Width = DummySize, Height = DummySize };
			var dummyGeometry = new ShapeGeometry
			{
				Width = DummySize,
				Height = DummySize,
				Bounds = new ShapeBounds(0, 0, DummySize, DummySize),
				Elements = [dummy],
				Intersect = ShapeIntersect.Rect,
			};
			node.Geometry = dummyGeometry;
			node.Width = DummySize;
			node.Height = DummySize;
			return;
		}

		if (node.Shape == "rectWithTitle")
		{
			RectWithTitle(node);
			return;
		}

		if (node.Shape == "classBox" && node.ClassBox is { } content)
		{
			Class.ClassBox.Measure(this, node, content);
			return;
		}

		if (node.Shape == "erBox" && ErBox is { } erBox)
		{
			Er.ErBox.Draw(this, erBox, node);
			return;
		}

		if (node.Shape == "requirementBox" && node.RequirementBox is { } requirement)
		{
			Requirement.RequirementBox.Draw(this, requirement, node);
			return;
		}

		if (node.Usecase is { } usecase)
		{
			Usecase.UsecaseShapes.Draw(this, usecase, node);
			return;
		}

		var lines = NodeHtmlLabels ? FlowchartLabelText.Lines(node.Label, node.LabelType, true, _markdownAutoWrap) : FlowchartLabels.SvgLines(node.Label, node.LabelType);
		var pictured = node.Shape is "icon" or "iconCircle" or "iconRounded" or "iconSquare" or "imageSquare";
		var measurer = new LabelMeasurer(this, lines, node.Label.Length > 0)
		{
			ExtraLines = NodeHtmlLabels && EdgeHtmlLabels && lines.Count > 0 && (LabelGroupBoxed || BoxedSpan(node.Classes)) ? 2 : 0,
			Inset = NodeHtmlLabels && pictured && lines.Count > 0 ? PicturedLabelPadding : 0,
			Pictured = pictured,
			Images = NodeHtmlLabels ? FlowchartLabels.Images(node.Label) : default,
			HasMinWidth = !node.IsSubgraph && !node.IsGroup,
			NoWrap = NodeHtmlLabels && NoWrap(node),
			Font = node.LabelFont,
		};
		var vertex = node.Vertex;
		var imageSide = vertex?.AssetHeight ?? vertex?.AssetWidth ?? DefaultImageSide;
		var shape = draw is null ? NodeShapes.Find(node.Shape) ?? NodeShapes.Find("squareRect")! : null;
		var shapeNode = new ShapeNode
		{
			Width = width,
			Height = height,
			HasLabel = node.Label.Length > 0,
			AssetWidth = vertex is null ? null : vertex.AssetWidth,
			AssetHeight = vertex is null ? null : vertex.AssetHeight,
			LabelPosition = vertex?.LabelPosition,
			Constraint = vertex?.Constraint,
			ImageNaturalWidth = imageSide,
			ImageNaturalHeight = imageSide,
			WrappingWidth = _configWrappingWidth,
			ContainerType = node.ContainerType,
			Label = measurer,
			Look = Look switch
			{
				"neo" => ShapeLook.Neo,
				"handDrawn" => ShapeLook.HandDrawn,
				_ => ShapeLook.Classic,
			},
			Padding = node.Padding,
			DomId = node.Shape == "defaultMindmapNode" && node.DomId.Length > 0 ? SvgId + "-" + node.DomId : null,
			Type = node.Type,
			CenterLabel = node.CenterLabel,
			Direction = direction,
			ThemeRadius = _themeRadius,
			Colors = _colors,
			HtmlLabels = NodeHtmlLabels,
			FlowchartHtmlLabels = _flowchartHtmlLabels,
		};
		var geometry = shape is not null ? shape.Draw(shapeNode) : draw!(shapeNode);
		if (HandDrawn is { } handDrawn)
		{
			handDrawn.Queue(1, () => Place(node, handDrawn.Apply(geometry, node.CssCompiledStyles, node.CssStyles), measurer));
		}
		else
		{
			Place(node, geometry, measurer);
		}
	}

	private static void Place(FlowNode node, ShapeGeometry geometry, LabelMeasurer measurer)
	{
		node.Geometry = geometry;
		node.LabelBox = geometry.Label is null ? null : measurer.Box;
		node.Width = geometry.Width;
		node.Height = geometry.Height;
	}

	/// <summary>
	/// <c>rectWithTitle</c>, a state with descriptions: the title over the descriptions joined by <c>&lt;br/&gt;</c>, each
	/// through <c>createLabel</c>, which does not wrap, the narrower centred on the wider. A line under the title divides
	/// the frame, which is the labels padded by the node's padding.
	/// </summary>
	private void RectWithTitle(FlowNode node)
	{
		var html = EdgeHtmlLabels;
		var title = UnwrappedLabel(node.Label, html);
		var description = UnwrappedLabel(string.Join("<br/>", node.Description), html);
		var padding = node.Padding;
		var halfPadding = padding / 2;
		var titleX = description.Width < title.Width ? 0 : (description.Width - title.Width) / 2;
		var descriptionX = description.Width > title.Width ? 0 : (title.Width - description.Width) / 2;
		var descriptionY = title.Height + halfPadding + 5;
		var width = Math.Max(title.Width, description.Width);
		var height = descriptionY + description.Height;
		var labelX = -width / 2;
		var labelY = (-height / 2) - halfPadding + 3;
		var x = -width / 2 - halfPadding;
		var y = -height / 2 - halfPadding;
		var dividerY = y + title.Height + halfPadding;
		var rect = new ShapeElement { Kind = ShapeElementKind.Rect, Class = "outer title-state", X = x, Y = y, Width = width + padding, Height = height + padding };
		var line = new ShapeElement { Kind = ShapeElementKind.Line, Class = "divider", X = x, Y = dividerY, Width = width / 2 + halfPadding, Height = dividerY };
		var bounds = new ShapeBounds(x, y, x + width + padding, y + height + padding);
		var group = new ShapeElement { Kind = ShapeElementKind.Group, Children = [rect, line] };
		var geometry = new ShapeGeometry
		{
			Width = bounds.Width,
			Height = bounds.Height,
			Bounds = bounds,
			Elements = [group],
			Intersect = ShapeIntersect.Rect,
		};
		node.Geometry = geometry;
		node.Labels = [(title, labelX + titleX, labelY), (description, labelX + descriptionX, labelY + descriptionY)];
		node.Width = bounds.Width;
		node.Height = bounds.Height;
	}

	/// <summary><c>createLabel</c>'s text: not Markdown, at an unbounded width.</summary>
	private FlowchartLabelBox UnwrappedLabel(string label, bool html) =>
		html
			? FlowchartLabelText.Measure(FlowchartLabelText.Lines(label, FlowchartLabelType.String, true, _markdownAutoWrap), Font, double.PositiveInfinity, 0, true)
			: FlowchartLabelText.MeasureSvg(FlowchartLabels.SvgLines(label, FlowchartLabelType.String), Font, double.PositiveInfinity, 0, false);

	/// <summary>
	/// The title of a state's <c>roundedWithTitle</c> frame, which <c>createLabel</c> draws without Markdown at an
	/// unbounded width.
	/// </summary>
	public FlowchartLabelBox StateClusterLabel(FlowNode node) => UnwrappedLabel(node.Label, EdgeHtmlLabels);

	/// <summary>Sizes the edge's label, which dagre makes room for. An SVG label has a background 2 wider on each side.</summary>
	public void Edge(FlowEdge edge)
	{
		if (KeepsSizes && edge.LabelBox is { } given)
		{
			(edge.Width, edge.Height) = (given.Width, given.Height);
			return;
		}

		var font = Font;
		if (EdgeLabelFontSize is { } size)
		{
			font = new FlowchartFont(Font.Measurer, Font.Family, size) { Checkpoint = Font.Checkpoint };
		}

		var box = EdgeHtmlLabels
			? FlowchartLabelText.Measure(FlowchartLabelText.Lines(edge.Label, edge.LabelType, true, _markdownAutoWrap), font, DefaultWrapWidth, 0, true)
			: FlowchartLabelText.MeasureSvg(FlowchartLabels.SvgLines(edge.Label, edge.LabelType), font, DefaultWrapWidth, 0, edge.Label.Length > 0);
		if (EdgeLabelPaddingX != 0 && EdgeHtmlLabels && box.HasText)
		{
			box = new FlowchartLabelBox(box.Lines, box.Width + (EdgeLabelPaddingX * 2), box.Height, box.LineHeight, box.Html);
		}

		edge.LabelBox = box;
		edge.Width = box.Width;
		edge.Height = box.Height;
	}

	/// <summary>
	/// A subgraph's title: Markdown goes through <c>createText</c> and wraps at the frame's width, and other text goes
	/// through <c>createLabel</c> and does not wrap.
	/// </summary>
	public FlowchartLabelBox ClusterLabel(FlowNode node)
	{
		var markdown = node.LabelType == FlowchartLabelType.Markdown;
		var width = markdown ? (Truthy(node.Width) ? node.Width : DefaultWrapWidth) : double.PositiveInfinity;
		if (markdown && !EdgeHtmlLabels)
		{
			return FlowchartLabelText.MeasureSvg(FlowchartLabels.SvgLines(node.Label, node.LabelType), Font, width, 0, false);
		}

		var lines = FlowchartLabelText.Lines(node.Label, node.LabelType, EdgeHtmlLabels, _markdownAutoWrap);
		return FlowchartLabelText.Measure(lines, Font, width, 0, EdgeHtmlLabels);
	}

	/// <summary>
	/// Whether a class of the node gives its label's <c>span</c> a border, padding or margin. mermaid.js writes a
	/// class's styles to <c>.class span</c> when <c>getEffectiveHtmlLabels</c> is true, and an inline box with one is
	/// not empty, so the empty pieces of the span before and after the label's <c>p</c> each take a line.
	/// </summary>
	private bool BoxedSpan(string classes)
	{
		foreach (var range in classes.AsSpan().Split(' '))
		{
			if (_boxedClasses.Contains(classes[range]))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether the declaration sets a border, padding or margin that is not zero.</summary>
	internal static bool BoxesInline(string declaration)
	{
		var colon = declaration.IndexOf(':', StringComparison.Ordinal);
		if (colon < 0)
		{
			return false;
		}

		var property = declaration.AsSpan(0, colon).Trim();
		var value = declaration.AsSpan(colon + 1).Trim();
		var boxing = property is "border" or "border-left" or "border-right" or "border-width" or "padding" or "padding-left" or "padding-right" or "margin" or "margin-left" or "margin-right";
		return boxing && value.Length > 0 && value[0] != '0' && !value.StartsWith("none", StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>
	/// The left and right padding and margin, in px, that the declarations give an inline box. A later declaration of a
	/// side replaces an earlier one, and a value that is not in px counts as 0.
	/// </summary>
	internal static double InlineInset(List<string> styles)
	{
		var (paddingLeft, paddingRight, marginLeft, marginRight) = (0.0, 0.0, 0.0, 0.0);
		foreach (var style in styles)
		{
			var colon = style.IndexOf(':', StringComparison.Ordinal);
			if (colon < 0)
			{
				continue;
			}

			var property = style.AsSpan(0, colon).Trim();
			var value = style.AsSpan(colon + 1);
			var bang = value.IndexOf('!');
			value = (bang < 0 ? value : value[..bang]).Trim();
			switch (property)
			{
				case "padding":
					(paddingLeft, paddingRight) = Sides(value);
					break;
				case "padding-left":
					paddingLeft = Pixels(value);
					break;
				case "padding-right":
					paddingRight = Pixels(value);
					break;
				case "margin":
					(marginLeft, marginRight) = Sides(value);
					break;
				case "margin-left":
					marginLeft = Pixels(value);
					break;
				case "margin-right":
					marginRight = Pixels(value);
					break;
			}
		}

		return paddingLeft + paddingRight + marginLeft + marginRight;
	}

	/// <summary>The left and right sides of a shorthand of one to four lengths, such as <c>4px 8px</c>.</summary>
	private static (double Left, double Right) Sides(ReadOnlySpan<char> value)
	{
		Span<double> lengths = stackalloc double[4];
		var count = 0;
		foreach (var range in value.SplitAny(' ', '\t'))
		{
			if (value[range].Length == 0)
			{
				continue;
			}

			if (count == lengths.Length)
			{
				return (0, 0);
			}

			lengths[count++] = Pixels(value[range]);
		}

		return count switch
		{
			1 => (lengths[0], lengths[0]),
			2 or 3 => (lengths[1], lengths[1]),
			4 => (lengths[3], lengths[1]),
			_ => (0, 0),
		};
	}

	private static double Pixels(ReadOnlySpan<char> length)
	{
		length = length.Trim();
		var number = length.EndsWith("px", StringComparison.Ordinal) ? length[..^2] : length is "0" ? length : [];
		return double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : 0;
	}

	private static bool Truthy(double? value) => value is { } number && number != 0 && !double.IsNaN(number);

	private static string? ThemeString(MermaidConfig config, string name) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables && variables.Entries.TryGetValue(name, out var value)
			? value.Kind switch
			{
				MermaidValueKind.String => value.String,
				MermaidValueKind.Number => JsNumber.ToString(value.Number),
				_ => null,
			}
			: null;

	/// <summary>The number at the start of a size such as <c>16px</c>.</summary>
	private static double? ParseFontSize(string? text)
	{
		if (text is null)
		{
			return null;
		}

		var span = text.AsSpan().Trim();
		var end = 0;
		while (end < span.Length && (char.IsAsciiDigit(span[end]) || span[end] == '.'))
		{
			end++;
		}

		return end > 0 && double.TryParse(span[..end], NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : null;
	}

	/// <summary>
	/// Whether the node's styles end with <c>white-space: nowrap</c>, which <c>styles2String</c> gives the label's
	/// <c>span</c>. A class diagram's note has it.
	/// </summary>
	private static bool NoWrap(FlowNode node)
	{
		var noWrap = false;
		foreach (var styles in (ReadOnlySpan<IReadOnlyList<string>>)[node.CssCompiledStyles, node.CssStyles])
		{
			for (var i = 0; i < styles.Count; i++)
			{
				// The value is the text between the first and the second colon, as split(':')[1] gives it.
				var style = styles[i].AsSpan();
				var colon = style.IndexOf(':');
				if ((colon < 0 ? style : style[..colon]).Trim() is not "white-space")
				{
					continue;
				}

				if (colon < 0)
				{
					noWrap = false;
					continue;
				}

				var value = style[(colon + 1)..];
				var next = value.IndexOf(':');
				noWrap = (next < 0 ? value : value[..next]).Trim().TrimEnd(';').Trim() is "nowrap";
			}
		}

		return noWrap;
	}

	/// <summary><c>labelHelper</c>'s measurement of a node's label at the width the shape sets.</summary>
	private sealed class LabelMeasurer(FlowchartMeasure measure, List<List<LabelRun>> lines, bool hasLabel) : IShapeLabelMeasurer
	{
		public FlowchartLabelBox Box { get; private set; } = FlowchartLabelBox.Empty(measure.NodeHtmlLabels);

		/// <summary>
		/// Whether the node has <c>node.minWidth</c>, <c>flowchart.minNodeWidth</c>, which <c>FlowDB</c> gives only a
		/// vertex that is not a group. A subgraph's node, such as a collapsed or an empty one, has none.
		/// </summary>
		public bool HasMinWidth { get; init; } = true;

		/// <summary>The empty lines the label's <c>div</c> holds besides its text.</summary>
		public int ExtraLines { get; init; }

		/// <summary>The padding of each side of the label's <c>p</c>.</summary>
		public double Inset { get; init; }

		/// <summary>
		/// Whether the node is an icon or image shape, whose SVG label <c>createFormattedText</c> draws on a background
		/// 2 px wider on each side, which its box includes.
		/// </summary>
		public bool Pictured { get; init; }

		/// <summary>
		/// Whether the HTML label's <c>span</c> has <c>white-space: nowrap</c>. Its lines then do not wrap: when the
		/// <c>div</c> reaches the wrapping width, <c>addHtmlSpan</c> makes it a table, which widens to the unbroken lines.
		/// </summary>
		public bool NoWrap { get; init; }

		/// <summary>The label's <c>img</c> tags.</summary>
		public (int WithSource, int WithoutSource) Images { get; init; }

		/// <summary>The font of <see cref="FlowNode.LabelFont"/>, or <c>null</c> for the measure's.</summary>
		public FlowchartFont? Font { get; init; }

		public ShapeLabel Measure(double? nodeWidth, bool ignoreMinWidth)
		{
			var width = Truthy(nodeWidth) ? nodeWidth!.Value : measure._wrappingWidth;
			var minWidth = hasLabel && !Truthy(nodeWidth) && !ignoreMinWidth && HasMinWidth ? measure._minNodeWidth : 0;
			var font = Font ?? measure.Font;
			Box = measure.NodeHtmlLabels
				? FlowchartLabelText.Measure(lines, font, NoWrap ? double.PositiveInfinity : width, minWidth, true, Inset)
				: FlowchartLabelText.MeasureSvg(lines, font, width, minWidth, Pictured && hasLabel);
			if (!Box.Html && measure.SvgLabelsStartAnchored)
			{
				Box = new FlowchartLabelBox(Box.Lines, Box.Width, Box.Height, Box.LineHeight, false) { Y = Box.Y, AlignStart = true };
			}

			if (ExtraLines > 0)
			{
				// Half the extra lines are above the label's p.
				Box = new FlowchartLabelBox(Box.Lines, Box.Width, Box.Height + (ExtraLines * Box.LineHeight), Box.LineHeight, Box.Html)
				{
					LineShifts = Box.LineShifts,
					Inset = Box.Inset + (ExtraLines / 2 * Box.LineHeight),
				};
			}

			if (Images.WithSource + Images.WithoutSource > 0)
			{
				Box = WithImages(width, minWidth);
			}

			if (Font is not null)
			{
				Box.FontSize = Font.Size;
			}

			return Box.ToShapeLabel();
		}

		/// <summary>
		/// The box with the label's images, which <c>configureLabelImages</c> makes blocks of their own. Without text, each
		/// is <see cref="ImageSizeFactor"/> font sizes wide. With text, each is as wide as the label, which the image's own
		/// width makes wrap. An image without a <c>src</c> shows nothing. STM takes each image to be square.
		/// </summary>
		private FlowchartLabelBox WithImages(double wrapWidth, double minWidth)
		{
			var shown = Images.WithSource;
			if (Box.Lines.Count == 0)
			{
				return new FlowchartLabelBox([], Math.Max(measure._imageSize, minWidth), shown * measure._imageSize, Box.LineHeight, true);
			}

			var width = Math.Max(Box.Width, wrapWidth);
			return new FlowchartLabelBox(Box.Lines, width, Box.Height + (shown * width), Box.LineHeight, true);
		}
	}
}
