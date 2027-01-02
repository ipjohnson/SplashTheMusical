// Upstream: packages/mermaid/src/diagrams/treemap/renderer.ts
using System.Buffers;
using System.Globalization;
using InauguralSwim;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;
using D3Treemap = global::SplashTheMusical.Layout.Treemaps.Treemap;
using D3Node = global::SplashTheMusical.Layout.Treemaps.TreemapNode;
using TreemapPadding = global::SplashTheMusical.Layout.Treemaps.TreemapPadding;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// The arithmetic of <c>draw</c> in <c>renderer.ts</c>: the hierarchy <c>getRoot</c> gives, laid out by d3's treemap
/// with mermaid's padding, the colours of the three ordinal scales in the order <c>draw</c> asks them, the section
/// labels cut to fit, the leaf labels and values sized to fit or hidden, and the viewBox <c>setupViewPortForSVG</c>
/// gives the drawing's box.
/// </summary>
/// <remarks>
/// mermaid.js measures text with <c>getComputedTextLength</c>. STM measures it with the <see cref="ITextMeasurer"/> in
/// the font the stylesheet gives. The viewBox is the box of what is drawn: the rectangles that have an area and the
/// texts that are shown, each text from its baseline by the font's rounded ascent and descent.
/// </remarks>
internal static class TreemapLayoutStep
{
	private const double SectionInnerPadding = 10;
	private const double SectionHeaderHeight = 25;
	private const double ValueScaleFactor = 0.6;
	private const string Ellipsis = "...";

	private static readonly string[] ColorNames = BuildColorNames();

	private static string[] BuildColorNames() => ["cScale0", "cScale1", "cScale2", "cScale3", "cScale4", "cScale5", "cScale6", "cScale7", "cScale8", "cScale9", "cScale10", "cScale11"];

	private static readonly string[] PeerNames = BuildPeerNames();

	private static string[] BuildPeerNames() => ["cScalePeer0", "cScalePeer1", "cScalePeer2", "cScalePeer3", "cScalePeer4", "cScalePeer5", "cScalePeer6", "cScalePeer7", "cScalePeer8", "cScalePeer9", "cScalePeer10", "cScalePeer11"];

	private static readonly string[] LabelNames = BuildLabelNames();

	private static string[] BuildLabelNames() => ["cScaleLabel0", "cScaleLabel1", "cScaleLabel2", "cScaleLabel3", "cScaleLabel4", "cScaleLabel5", "cScaleLabel6", "cScaleLabel7", "cScaleLabel8", "cScaleLabel9", "cScaleLabel10", "cScaleLabel11"];

	public static TreemapLayout Run(TreemapDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var config = context.Config;
		var treemap = TreemapConfig.Of(context.Styles);
		var variables = config.ThemeVariables;
		MermaidValue? Variable(string name) => variables is { Kind: MermaidValueKind.Mapping } ? variables[name] : null;
		var family = (Variable("fontFamily") is { Kind: MermaidValueKind.String } font ? font.String : config.FontFamily ?? "").TrimEnd(';');
		var measurer = context.TextMeasurer;
		var format = TreemapValueFormat.For(treemap.ValueFormat, context.Limits.MaxOutputLength);

		var title = context.OwnTitle(document.DiagramTitle);
		var titleHeight = string.IsNullOrEmpty(title) ? 0 : 30;
		var width = treemap.Width;
		var height = treemap.Height;

		var names = new Dictionary<D3Node, TreemapNode>(ReferenceEqualityComparer.Instance);
		var root = new D3Node(0);
		Build(document.Nodes, root, names, context);
		D3Treemap.Sum(root);
		D3Treemap.SortByValue(root);
		D3Treemap.Layout(root, width, height, new TreemapPadding(treemap.Padding, SectionHeaderHeight + SectionInnerPadding, SectionInnerPadding, SectionInnerPadding, SectionInnerPadding), round: true);
		string Name(D3Node node) => names.TryGetValue(node, out var source) ? source.Name : "";

		var colors = new Ordinal("transparent", Paints(variables, ColorNames));
		var peers = new Ordinal("transparent", Paints(variables, PeerNames));
		var labels = new Ordinal(null, Paints(variables, LabelNames));
		var rules = new ElementRules();
		var classStyles = ClassStyles(document);
		var bounds = new Bounds();

		var branches = new List<D3Node>();
		foreach (var node in D3Treemap.Descendants(root))
		{
			if (node.HasChildren)
			{
				branches.Add(node);
			}
		}

		var fills = new string?[branches.Count];
		var strokes = new string?[branches.Count];
		var labelFills = new string?[branches.Count];
		for (var i = 0; i < branches.Count; i++)
		{
			fills[i] = colors[Name(branches[i])];
		}

		for (var i = 0; i < branches.Count; i++)
		{
			strokes[i] = peers[Name(branches[i])];
		}

		for (var i = 0; i < branches.Count; i++)
		{
			if (branches[i].Depth > 0)
			{
				labelFills[i] = labels[Name(branches[i])];
			}
		}

		var sections = new List<TreemapSectionDrawing>(branches.Count);
		for (var i = 0; i < branches.Count; i++)
		{
			context.Checkpoint.Check();
			var branch = branches[i];
			var box = new TreemapBox(branch.X0, branch.Y0, branch.X1 - branch.X0, branch.Y1 - branch.Y0);
			if (branch.Depth == 0)
			{
				sections.Add(new TreemapSectionDrawing(null, i, box, fills[i], strokes[i], null, null, null));
				continue;
			}

			var source = names[branch];
			var styles = Styles2String(source.ClassName is { } cls ? classStyles.GetValueOrDefault(cls) : null);
			var rectClass = styles.NodeStyles.Length > 0 ? rules.For(styles.NodeStyles + ";" + styles.BorderStyles, important: true, colorAsFill: false) : null;
			var labelClass = styles.LabelStyles.Length > 0 ? rules.For(styles.LabelStyles, important: true, colorAsFill: true) : null;
			bounds.AddRect(box.X, box.Y, box.Width, SectionHeaderHeight);
			bounds.AddRect(box.X, box.Y, box.Width, box.Height);

			var labelSize = FontSizeOf(styles.LabelStyles) ?? 12;
			var labelFont = new FontSpec(family, labelSize, 700);
			var shownValue = treemap.ShowValues && Truthy(branch.Value);
			var space = shownValue ? box.Width - 10 - 30 - 10 - 6 : box.Width - 6 - 6;
			var labelText = Cut(measurer, Collapse(source.Name), labelFont, Math.Max(15, space));
			var label = new TreemapText(labelText, SectionHeaderHeight / 2, labelSize, labelFills[i], labelClass);
			bounds.AddText(measurer, labelText, labelFont, box.X + 6, box.Y + label.Y, Anchor.Start, Baseline.Middle);

			TreemapText? value = null;
			if (treemap.ShowValues)
			{
				var valueSize = FontSizeOf(styles.LabelStyles) ?? 10;
				var valueText = Truthy(branch.Value) ? format.Format(branch.Value) : "";
				value = new TreemapText(valueText, SectionHeaderHeight / 2, valueSize, labelFills[i], labelClass);
				bounds.AddText(measurer, valueText, new FontSpec(family, valueSize, 400, FontStyle.Italic), box.X + box.Width - 10, box.Y + value.Y, Anchor.End, Baseline.Middle);
			}

			sections.Add(new TreemapSectionDrawing(source, i, box, fills[i], strokes[i], rectClass, label, value));
		}

		var leafNodes = D3Treemap.Leaves(root);
		var leafFills = new string?[leafNodes.Count];
		for (var i = 0; i < leafNodes.Count; i++)
		{
			leafFills[i] = colors[leafNodes[i].Parent is { } parent ? Name(parent) : Name(leafNodes[i])];
		}

		var leafLabelFills = new string?[leafNodes.Count];
		for (var i = 0; i < leafNodes.Count; i++)
		{
			leafLabelFills[i] = labels[Name(leafNodes[i])];
		}

		var complex = leafNodes.Count > 20;
		var sizes = complex ? LeafSizes.Complex : LeafSizes.Simple;
		var leaves = new List<TreemapLeafDrawing>(leafNodes.Count);
		for (var i = 0; i < leafNodes.Count; i++)
		{
			context.Checkpoint.Check();
			var leaf = leafNodes[i];
			names.TryGetValue(leaf, out var source);
			var name = source?.Name ?? "";
			var box = new TreemapBox(leaf.X0, leaf.Y0, leaf.X1 - leaf.X0, leaf.Y1 - leaf.Y0);
			var groupClass = "treemapNode treemapLeafGroup leaf" + i.ToString(CultureInfo.InvariantCulture) + (source?.ClassName is { Length: > 0 } selector ? " " + selector : "") + "x";
			var styles = Styles2String(source?.ClassName is { } cls ? classStyles.GetValueOrDefault(cls) : null);
			var rectClass = styles.NodeStyles.Length > 0 ? rules.For(styles.NodeStyles, important: true, colorAsFill: false) : null;
			bounds.AddRect(box.X, box.Y, box.Width, box.Height);

			var text = Collapse(name);
			var (labelSize, shown) = FitLabel(measurer, text, family, box, FontSizeOf(styles.LabelStyles) ?? sizes.Label, sizes);
			TreemapText? label = null;
			TreemapText? value = null;
			var labelStyles = WithoutFontSize(styles.LabelStyles);
			if (shown)
			{
				var labelY = box.Height / 2;
				label = new TreemapText(name, labelY, labelSize, leafLabelFills[i], rules.For(labelSize, leafLabelFills[i], labelStyles));
				bounds.AddText(measurer, text, new FontSpec(family, labelSize), box.X + (box.Width / 2), box.Y + labelY, Anchor.Middle, Baseline.Middle);
				if (treemap.ShowValues)
				{
					var valueSize = ValueSize(labelSize, sizes);
					var valueText = Truthy(leaf.Value) ? format.Format(leaf.Value) : "";
					var valueTop = (box.Height / 2) + (labelSize / 2) + sizes.Spacing;
					var valueFont = new FontSpec(family, valueSize);
					var fits = !(measurer.Measure(Collapse(valueText), valueFont).Width > box.Width - (2 * sizes.Padding)
						|| valueTop + valueSize > box.Height - 4
						|| valueSize < sizes.MinValue);
					if (fits)
					{
						value = new TreemapText(valueText, valueTop, valueSize, leafLabelFills[i], rules.For(valueSize, leafLabelFills[i], labelStyles));
						bounds.AddText(measurer, Collapse(valueText), valueFont, box.X + (box.Width / 2), box.Y + valueTop, Anchor.Middle, Baseline.Hanging);
					}
				}
			}

			leaves.Add(new TreemapLeafDrawing(source, i, groupClass, box, leafFills[i], rectClass, label, value));
		}

		double? titleX = null;
		TreemapBox? titleBox = null;
		if (titleHeight > 0)
		{
			titleX = width / 2;
			var titleFont = new FontSpec(family, TreemapStyles.TitleFontSize(config));
			var titleText = Collapse(title!);
			var titleMetrics = Measure(measurer, titleText, titleFont);
			if (titleMetrics.Width > 0)
			{
				var shift = TextShift(measurer, titleFont, Baseline.Middle);
				var top = (titleHeight / 2.0) + shift - titleMetrics.Ascent;
				titleBox = new TreemapBox(titleX.Value - (titleMetrics.Width / 2), top, titleMetrics.Width, titleMetrics.Height);
				bounds.Add(titleBox.Value.X, top - titleHeight, titleBox.Value.X + titleMetrics.Width, top - titleHeight + titleMetrics.Height);
			}
		}

		var padding = treemap.DiagramPadding;
		var (minX, minY, maxX, maxY) = bounds.IsEmpty ? (0, 0, 0, 0) : (bounds.MinX, bounds.MinY + titleHeight, bounds.MaxX, bounds.MaxY + titleHeight);
		var viewWidth = maxX - minX + (padding * 2);
		var viewHeight = maxY - minY + (padding * 2);
		return new TreemapLayout(viewWidth, treemap.UseMaxWidth ? null : viewHeight, new SvgViewBox(minX - padding, minY - padding, viewWidth, viewHeight))
		{
			Title = titleHeight > 0 ? title : null,
			TitleX = titleX ?? 0,
			TitleHeight = titleHeight,
			Sections = sections,
			Leaves = leaves,
			TitleBox = titleBox,
			StyleClasses = Classes(document),
			Rules = rules.Rules,
		};
	}

	/// <summary><c>buildHierarchy</c>'s tree under <c>getRoot</c>'s root, with each node's own value. A section has none.</summary>
	internal static void Build(List<TreemapNode> nodes, D3Node parent, Dictionary<D3Node, TreemapNode> names, DiagramRenderContext context)
	{
		foreach (var node in nodes)
		{
			context.Checkpoint.Check();
			var child = new D3Node(node.Value ?? 0);
			names[child] = node;
			parent.Add(child);
			Build(node.Children, child, names, context);
		}
	}

	/// <summary>The classes <c>getClasses</c> returns, in the order their names first appear.</summary>
	internal static List<StyleClass> Classes(TreemapDocument document)
	{
		var classes = new List<StyleClass>();
		foreach (var (name, styles) in ClassStyles(document))
		{
			var labelStyles = new List<string>();
			foreach (var style in styles)
			{
				if (IsLabelStyle(style))
				{
					labelStyles.Add(style);
				}
			}

			classes.Add(new StyleClass(name, styles, labelStyles));
		}

		return classes;
	}

	/// <summary>
	/// <c>addClass</c>'s styles of each class: each statement's text with <c>\,</c> kept as a comma and every other
	/// comma read as <c>;</c>, split at each <c>;</c>, added to the statements of the name before.
	/// </summary>
	internal static Dictionary<string, List<string>> ClassStyles(TreemapDocument document)
	{
		var classes = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var classDef in document.ClassDefs)
		{
			if (!classes.TryGetValue(classDef.Name, out var styles))
			{
				classes[classDef.Name] = styles = [];
			}

			styles.AddRange(classDef.Styles.Replace("\\,", "§§§", StringComparison.Ordinal).Replace(',', ';').Replace("§§§", ",", StringComparison.Ordinal).Split(';'));
		}

		return classes;
	}

	/// <summary>
	/// <c>styles2String</c> of the class styles: each property once, in the order it first appears, with its last value,
	/// written <c>key:value !important</c>. The label properties go to the label styles and the rest to the node styles,
	/// and those whose name holds <c>stroke</c> also to the border styles.
	/// </summary>
	internal static (string NodeStyles, string LabelStyles, string BorderStyles) Styles2String(List<string>? styles)
	{
		if (styles is null or { Count: 0 })
		{
			return ("", "", "");
		}

		var map = new OrderedDictionary<string, string?>(StringComparer.Ordinal);
		foreach (var style in styles)
		{
			var parts = style.Split(':');
			map[parts[0].Trim()] = parts.Length > 1 ? parts[1].Trim() : null;
		}

		var node = new List<string>();
		var label = new List<string>();
		var border = new List<string>();
		foreach (var (key, value) in map)
		{
			var text = key + ":" + value + " !important";
			if (IsLabelStyle(key))
			{
				label.Add(text);
			}
			else
			{
				node.Add(text);
				if (key.Contains("stroke", StringComparison.Ordinal))
				{
					border.Add(text);
				}
			}
		}

		return (string.Join(';', node), string.Join(';', label), string.Join(';', border));
	}

	/// <summary>The size of the last <c>font-size</c> of label styles in pixels, as <c>parseInt</c> reads the computed style, or <c>null</c>.</summary>
	private static double? FontSizeOf(string labelStyles)
	{
		double? size = null;
		foreach (var range in labelStyles.AsSpan().Split(';'))
		{
			var style = labelStyles.AsSpan()[range];
			var colon = style.IndexOf(':');
			if (colon < 0 || !style[..colon].Trim().SequenceEqual("font-size"))
			{
				continue;
			}

			var value = style[(colon + 1)..].Trim();
			if (value.EndsWith("!important", StringComparison.Ordinal))
			{
				value = value[..^"!important".Length].TrimEnd();
			}

			if (value.EndsWith("px", StringComparison.Ordinal) && double.TryParse(value[..^2], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var pixels) && pixels > 0)
			{
				size = Math.Floor(pixels);
			}
		}

		return size;
	}

	/// <summary>Label styles without their <c>font-size</c>, which d3's <c>style("font-size", ...)</c> replaces.</summary>
	private static string WithoutFontSize(string labelStyles)
	{
		if (labelStyles.Length == 0)
		{
			return labelStyles;
		}

		var kept = new List<string>();
		foreach (var style in labelStyles.Split(';'))
		{
			if (style.Split(':')[0].Trim() != "font-size")
			{
				kept.Add(style);
			}
		}

		return string.Join(';', kept);
	}

	/// <summary><c>isLabelStyle</c> of <c>handDrawnShapeStyles.ts</c>.</summary>
	private static bool IsLabelStyle(string key) => key is "color" or "font-size" or "font-family" or "font-weight" or "font-style"
		or "text-decoration" or "text-align" or "text-transform" or "line-height" or "letter-spacing" or "word-spacing" or "text-shadow"
		or "text-overflow" or "white-space" or "word-wrap" or "word-break" or "overflow-wrap" or "hyphens";

	/// <summary>
	/// The section label's text: the name, or when it is wider than the room, the longest start of it that fits with
	/// <c>...</c> after it, <c>...</c> alone, or nothing.
	/// </summary>
	/// <remarks>
	/// mermaid.js tries each shorter start in turn. The width grows with the start's length, so STM finds the same start
	/// by halving the range, which measures a long name a few times rather than once per character.
	/// </remarks>
	private static string Cut(ITextMeasurer measurer, string name, FontSpec font, double available)
	{
		if (Measure(measurer, name, font).Width <= available)
		{
			return name;
		}

		var buffer = ArrayPool<char>.Shared.Rent(name.Length + Ellipsis.Length);
		try
		{
			bool Fits(int length)
			{
				name.AsSpan(0, length).CopyTo(buffer);
				Ellipsis.AsSpan().CopyTo(buffer.AsSpan(length));
				return measurer.Measure(buffer.AsSpan(0, length + Ellipsis.Length), font).Width <= available;
			}

			// The longest length under the name's that fits, or 0 when none of 1 and more does.
			int low = 0, high = name.Length - 1;
			while (low < high)
			{
				var middle = (low + high + 1) / 2;
				if (Fits(middle))
				{
					low = middle;
				}
				else
				{
					high = middle - 1;
				}
			}

			if (low > 0)
			{
				return name[..low] + Ellipsis;
			}

			return measurer.Measure(Ellipsis, font).Width > available ? "" : Ellipsis;
		}
		finally
		{
			ArrayPool<char>.Shared.Return(buffer);
		}
	}

	/// <summary>
	/// The leaf label's loop: the font size that makes the label fit the width and, with the value under it, the
	/// height, and whether the label is shown.
	/// </summary>
	private static (double Size, bool Shown) FitLabel(ITextMeasurer measurer, string text, string family, TreemapBox box, double start, LeafSizes sizes)
	{
		var availableWidth = box.Width - (2 * sizes.Padding);
		var availableHeight = box.Height - (2 * sizes.Padding);
		if (availableWidth < sizes.Threshold || availableHeight < sizes.Threshold)
		{
			return (start, false);
		}

		var size = start;
		double Width(double s) => measurer.Measure(text, new FontSpec(family, s)).Width;
		while (Width(size) > availableWidth && size > sizes.MinLabel)
		{
			size--;
		}

		var combined = size + sizes.Spacing + ValueSize(size, sizes);
		while (combined > availableHeight && size > sizes.MinLabel)
		{
			size--;
			combined = size + sizes.Spacing + ValueSize(size, sizes);
		}

		var shown = sizes == LeafSizes.Complex
			? !(size < sizes.MinLabel || availableHeight < sizes.MinLabel)
			: !(Width(size) > availableWidth || size < sizes.MinLabel || availableHeight < size);
		return (size, shown);
	}

	private static double ValueSize(double labelSize, LeafSizes sizes) =>
		Math.Max(sizes.MinValue, Math.Min(sizes.Value, JsMath.Round(labelSize * ValueScaleFactor)));

	/// <summary>JavaScript's truthiness of a number.</summary>
	private static bool Truthy(double value) => value != 0 && !double.IsNaN(value);

	/// <summary>The text an SVG <c>text</c> draws: runs of white space as one space, with none at the ends.</summary>
	internal static string Collapse(string text)
	{
		var span = text.AsSpan();
		if (span.IndexOfAny(" \t\n\r") < 0)
		{
			return text;
		}

		return string.Join(' ', text.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries));
	}

	private static TextMetrics Measure(ITextMeasurer measurer, string text, FontSpec font)
	{
		var metrics = measurer.Measure(text, font);
		return new TextMetrics(metrics.Width, Math.Floor(metrics.Ascent + 0.5), Math.Floor(metrics.Descent + 0.5)) { XHeight = metrics.XHeight };
	}

	/// <summary>How far below the alphabetic baseline Chromium draws a baseline, as <see cref="TextPlacement"/> moves it.</summary>
	private static double TextShift(ITextMeasurer measurer, FontSpec font, Baseline baseline)
	{
		var metrics = Measure(measurer, "x", font);
		return baseline switch
		{
			Baseline.Hanging => 0.8 * metrics.Ascent,
			_ => (metrics.XHeight > 0 ? metrics.XHeight : font.Size / 2) / 2,
		};
	}

	/// <summary>The colours of a theme's scale, each <c>null</c> when it is missing or not a paint the writer accepts.</summary>
	private static string?[] Paints(MermaidValue? variables, string[] names)
	{
		var paints = new string?[names.Length];
		for (var i = 0; i < names.Length; i++)
		{
			paints[i] = variables is { Kind: MermaidValueKind.Mapping } && variables[names[i]] is { Kind: MermaidValueKind.String } color && SvgValues.IsAllowedPaint(color.String)
				? color.String
				: null;
		}

		return paints;
	}

	private enum Anchor
	{
		Start,
		Middle,
		End,
	}

	private enum Baseline
	{
		Middle,
		Hanging,
	}

	/// <summary>The leaf constants of <c>draw</c>, which differ for a treemap of more than 20 leaves.</summary>
	private sealed class LeafSizes(double label, double value, double minLabel, double minValue, double padding, double threshold, double spacing)
	{
		public double Label { get; } = label;

		public double Value { get; } = value;

		public double MinLabel { get; } = minLabel;

		public double MinValue { get; } = minValue;

		public double Padding { get; } = padding;

		public double Threshold { get; } = threshold;

		public double Spacing { get; } = spacing;

		public static readonly LeafSizes Simple = new(38, 28, 8, 6, 4, 10, 2);

		public static readonly LeafSizes Complex = new(16, 14, 4, 4, 2, 8, 1);
	}

	/// <summary>d3's <c>scaleOrdinal</c> with an implicit domain: each new name takes the next colour of the range, in turn.</summary>
	private sealed class Ordinal
	{
		private readonly Dictionary<string, int> _index = new(StringComparer.Ordinal);
		private readonly string?[] _range;

		public Ordinal(string? first, string?[] rest)
		{
			_range = first is null ? rest : [first, .. rest];
		}

		public string? this[string name]
		{
			get
			{
				if (!_index.TryGetValue(name, out var i))
				{
					_index[name] = i = _index.Count;
				}

				return _range[i % _range.Length];
			}
		}
	}

	/// <summary>
	/// The rules that stand in for the <c>style</c> attributes <c>draw</c> writes, one per distinct style, each on a
	/// class <c>stm-style-N</c>.
	/// </summary>
	internal sealed class ElementRules
	{
		private readonly Dictionary<string, string> _classes = new(StringComparer.Ordinal);

		public List<CssRule> Rules { get; } = [];

		public string? For(string styles, bool important, bool colorAsFill)
		{
			var key = (important ? "!" : "") + (colorAsFill ? "c" : "") + "\n" + styles;
			if (_classes.TryGetValue(key, out var cls))
			{
				return cls;
			}

			var declarations = FlowchartStyles.Declarations(styles, important, colorAsFill);
			foreach (var declaration in declarations)
			{
				if (declaration is not null)
				{
					return Add(key, declarations);
				}
			}

			return null;
		}

		/// <summary>A leaf text's style: its font size and the label colour, then the label styles of its class.</summary>
		public string For(double fontSize, string? fill, string labelStyles)
		{
			var size = JsNumber.ToString(fontSize) + "px";
			var key = size + "\n" + fill + "\n" + labelStyles;
			if (_classes.TryGetValue(key, out var cls))
			{
				return cls;
			}

			CssDeclaration?[] own = [CssDeclaration.FromTheme("font-size", size), fill is null ? null : CssDeclaration.FromTheme("fill", fill)];
			return Add(key, labelStyles.Length == 0 ? own : [.. own, .. FlowchartStyles.Declarations(labelStyles, important: true, colorAsFill: true)]);
		}

		private string Add(string key, CssDeclaration?[] declarations)
		{
			var cls = "stm-style-" + Rules.Count.ToString(CultureInfo.InvariantCulture);
			Rules.Add(new CssStyleRule([CssSelector.Parse("." + cls)], declarations));
			_classes[key] = cls;
			return cls;
		}
	}

	/// <summary>The box of what is drawn, in the treemap group's space.</summary>
	private sealed class Bounds
	{
		public double MinX { get; private set; } = double.PositiveInfinity;

		public double MinY { get; private set; } = double.PositiveInfinity;

		public double MaxX { get; private set; } = double.NegativeInfinity;

		public double MaxY { get; private set; } = double.NegativeInfinity;

		public bool IsEmpty => MinX > MaxX;

		/// <summary>A rectangle, which counts only when it has an area, as Chromium leaves an empty shape out of a group's box.</summary>
		public void AddRect(double x, double y, double width, double height)
		{
			if (width > 0 && height > 0)
			{
				Add(x, y, x + width, y + height);
			}
		}

		public void AddText(ITextMeasurer measurer, string text, FontSpec font, double x, double y, Anchor anchor, Baseline baseline)
		{
			if (text.Length == 0)
			{
				return;
			}

			var metrics = Measure(measurer, text, font);
			var left = anchor switch
			{
				Anchor.Middle => x - (metrics.Width / 2),
				Anchor.End => x - metrics.Width,
				_ => x,
			};
			var line = y + TextShift(measurer, font, baseline);
			Add(left, line - metrics.Ascent, left + metrics.Width, line + metrics.Descent);
		}

		public void Add(double minX, double minY, double maxX, double maxY)
		{
			MinX = Math.Min(MinX, minX);
			MinY = Math.Min(MinY, minY);
			MaxX = Math.Max(MaxX, maxX);
			MaxY = Math.Max(MaxY, maxY);
		}
	}
}
