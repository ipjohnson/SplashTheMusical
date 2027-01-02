// Upstream: packages/mermaid/src/diagrams/venn/vennRenderer.ts
using InauguralSwim;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Layout.Rough;
using SplashTheMusical.Layout.Venn;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;
using VennJs = SplashTheMusical.Layout.Venn.VennLayout;

namespace SplashTheMusical.Diagrams.Venn;

/// <summary>
/// The arithmetic of <c>draw</c> in <c>vennRenderer.ts</c>: the subsets with the pairs <c>ensurePairwiseSubsets</c>
/// adds, venn.js's <c>VennDiagram</c> chart, which draws the areas and their labels, and its <c>layout()</c>, which
/// places the text nodes, and the styles both write on each element.
/// </summary>
/// <remarks>
/// <para>
/// venn.js and mermaid.js style the elements through <c>style</c>, which the browser ignores for a value it cannot
/// parse, keeping the value before it. <see cref="InlineStyle"/> keeps the declarations the same way, and each element
/// that has any gets a rule of its own. venn.js wraps an area's label with <c>getComputedTextLength</c> on an element
/// that is not in the document yet, which measures 0, so it never wraps and only joins the label's words with one space.
/// </para>
/// <para>
/// mermaid.js leaves venn.js's <c>Math.random</c>, which starts the layout of eight areas and more, unseeded. STM gives
/// each call mulberry32 from seed 1, as <c>tools/oracle/venn.mjs</c> does. A text node is HTML in a
/// <c>foreignObject</c>, which STM draws as SVG text centred in the same box, broken at spaces to its width, with lines
/// as high as the font's rounded ascent and descent. In the <c>handDrawn</c> look, rough.js draws the circles and the
/// styled intersections from the render's <c>Math.random</c>, which the layout of eight areas and more does not share.
/// </para>
/// </remarks>
internal static class VennLayoutStep
{
	private const double ReferenceWidth = 1600;

	private static readonly string[] PaletteNames = BuildPaletteNames();

	private static string[] BuildPaletteNames() => ["venn1", "venn2", "venn3", "venn4", "venn5", "venn6", "venn7", "venn8"];

	/// <summary>d3's <c>schemeCategory10</c>, which venn.js's chart colours the sets with before mermaid.js does.</summary>
	private static readonly string[] Category10 = BuildCategory10();

	private static string[] BuildCategory10() =>
		["#1f77b4", "#ff7f0e", "#2ca02c", "#d62728", "#9467bd", "#8c564b", "#e377c2", "#7f7f7f", "#bcbd22", "#17becf"];

	/// <exception cref="MermaidParseException">venn.js or khroma fails, as they make mermaid.js's render fail.</exception>
	public static VennLayout Run(VennDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		try
		{
			return new Step(document, context).Run();
		}
		catch (VennException e)
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
		}
		catch (MermaidFormatException e)
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
		}
		catch (RoughPathException e)
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
		}
	}

	/// <summary>An entry of <c>ensurePairwiseSubsets</c>'s result: the db's subset, or a pair it adds without a label.</summary>
	internal sealed class RenderSet(IReadOnlyList<string> sets, double size, string? label)
	{
		public IReadOnlyList<string> Sets { get; } = sets;

		public double Size { get; } = size;

		public string? Label { get; } = label;
	}

	/// <summary>The sets of size 0, which venn.js leaves out with every area that names one.</summary>
	internal static HashSet<string> Removed(List<RenderSet> renderSets)
	{
		var removed = new HashSet<string>(StringComparer.Ordinal);
		foreach (var set in renderSets)
		{
			if (set.Size == 0 && set.Sets.Count == 1)
			{
				removed.Add(set.Sets[0]);
			}
		}

		return removed;
	}

	/// <summary>Whether <paramref name="sets"/> names one of <paramref name="removed"/>.</summary>
	internal static bool NamesAny(IReadOnlyList<string> sets, HashSet<string> removed)
	{
		foreach (var set in sets)
		{
			if (removed.Contains(set))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// The db's subsets, each with its sets sorted and its size, then <c>ensurePairwiseSubsets</c>'s pairs: for each union
	/// of three sets or more, each pair of its sets no subset names, of a quarter of the smaller set's size.
	/// </summary>
	internal static List<RenderSet> RenderSets(VennDocument document)
	{
		var subsets = new List<RenderSet>(document.Subsets.Count);
		foreach (var subset in document.Subsets)
		{
			var sets = subset.Sets.ToArray();
			Array.Sort(sets, StringComparer.Ordinal);
			subsets.Add(new RenderSet(sets, subset.Size ?? 10 / (double)(subset.Sets.Count * subset.Sets.Count), subset.Label));
		}

		var existing = new HashSet<string>(StringComparer.Ordinal);
		var sizes = new Dictionary<string, double>(StringComparer.Ordinal);
		foreach (var subset in subsets)
		{
			existing.Add(string.Join('|', subset.Sets));
			if (subset.Sets.Count == 1)
			{
				sizes[subset.Sets[0]] = subset.Size;
			}
		}

		var synthetic = new List<RenderSet>();
		foreach (var subset in subsets)
		{
			if (subset.Sets.Count < 3)
			{
				continue;
			}

			var members = subset.Sets;
			for (var i = 0; i < members.Count - 1; i++)
			{
				for (var j = i + 1; j < members.Count; j++)
				{
					if (existing.Add(members[i] + "|" + members[j]))
					{
						var size = sizes.TryGetValue(members[i], out var a) && sizes.TryGetValue(members[j], out var b) ? Math.Min(a, b) / 4 : 2.5;
						synthetic.Add(new RenderSet([members[i], members[j]], size, ""));
					}
				}
			}
		}

		subsets.AddRange(synthetic);
		return subsets;
	}

	/// <summary>
	/// The declarations of an element's <c>style</c> attribute, in the order they were first set. A value that is not
	/// valid for its property leaves the declaration as it was, and a missing or empty one removes it.
	/// </summary>
	private sealed class InlineStyle
	{
		private readonly List<CssDeclaration> _declarations = [];

		public void Set(string property, string? value)
		{
			var at = _declarations.FindIndex(d => d.Property == property);
			if (string.IsNullOrEmpty(value))
			{
				if (at >= 0)
				{
					_declarations.RemoveAt(at);
				}

				return;
			}

			// FromSource refuses a parenthesis, so a colour function such as khroma's hsl() is read with the theme grammar.
			var declaration = CssDeclaration.FromSource(property + ":" + value, important: false)
				?? (value.Contains('(', StringComparison.Ordinal) ? CssDeclaration.FromTheme(property, value) : null);
			if (declaration is null)
			{
				return;
			}

			if (at >= 0)
			{
				_declarations[at] = declaration;
			}
			else
			{
				_declarations.Add(declaration);
			}
		}

		public CssDeclaration?[] Declarations => [.. _declarations];

		public bool IsEmpty => _declarations.Count == 0;
	}

	private sealed class Step(VennDocument document, DiagramRenderContext context)
	{
		private readonly List<CssRule> _rules = [];
		private readonly MermaidValue? _variables = context.Config.ThemeVariables;

		public VennLayout Run()
		{
			var config = context.Config;
			var venn = config.Venn;
			var width = venn.Width ?? 800;
			var height = venn.Height ?? 450;
			var scale = width / ReferenceWidth;
			var title = context.OwnTitle(document.DiagramTitle);
			var titleHeight = string.IsNullOrEmpty(title) ? 0 : 48 * scale;
			var chartHeight = height - titleHeight;

			var themeColors = new List<string>(PaletteNames.Length);
			foreach (var name in PaletteNames)
			{
				if (Truthy(name) is { } color)
				{
					themeColors.Add(color);
				}
			}

			var styleByKey = StyleByKey();
			var renderSets = RenderSets(document);
			var setCount = 0;
			foreach (var set in renderSets)
			{
				if (set.Sets.Count == 1)
				{
					setCount++;
				}
			}

			ResourceGuard.NodesAfterLayout(renderSets.Count + ((long)setCount * (setCount - 1) / 2), context.Limits);

			VennTitleDrawing? titleDrawing = null;
			if (!string.IsNullOrEmpty(title))
			{
				var titleStyle = new InlineStyle();
				titleStyle.Set("fill", Truthy("vennTitleTextColor") ?? Value("titleColor"));
				titleDrawing = new VennTitleDrawing(title, width / 2, 32 * scale, JsNumber.ToString(32 * scale) + "px", Rule("text", titleStyle));
			}

			var areas = new List<VennArea>(renderSets.Count);
			foreach (var set in renderSets)
			{
				areas.Add(new VennArea(set.Sets, set.Size));
			}

			var checkpoint = context.Checkpoint;
			Action? check = checkpoint.IsActive ? () => checkpoint.Check() : null;
			var chart = VennJs.Chart(areas, width, chartHeight, 15, new Mulberry32(1).Next, check);
			var layout = VennJs.Layout(areas, width, chartHeight, venn.Padding ?? 15, new Mulberry32(1).Next, check);

			var drawn = Areas(renderSets, chart, layout, HandDrawn.For(config, context), themeColors, styleByKey, scale);
			var textAreas = document.Texts.Count > 0 ? TextAreas(renderSets, layout, styleByKey, scale) : null;
			return new VennLayout(width, !(venn.UseMaxWidth ?? true) ? height : null, new SvgViewBox(0, 0, width, height), _rules)
			{
				Title = titleDrawing,
				OffsetY = titleHeight,
				Areas = drawn,
				TextAreas = textAreas ?? [],
				HasTextNodes = textAreas is not null,
			};
		}

		/// <summary>
		/// The areas of the chart's data: the render sets without those that name a set of size 0. In the <c>handDrawn</c>
		/// look, roughjs draws each set's circle of the <c>layout()</c> solution in place of its path, and then each
		/// intersection that has a style's fill, cross-hatched.
		/// </summary>
		private List<VennAreaDrawing> Areas(
			List<RenderSet> renderSets,
			VennSolution chart,
			VennSolution layout,
			HandDrawn? hand,
			List<string> themeColors,
			Dictionary<string, Dictionary<string, string>> styleByKey,
			double scale)
		{
			var removed = Removed(renderSets);
			var data = new List<RenderSet>(renderSets.Count);
			foreach (var set in renderSets)
			{
				if (!NamesAny(set.Sets, removed))
				{
					data.Add(set);
				}
			}

			var labels = new JsObject<string>();
			foreach (var datum in data)
			{
				var key = string.Join(',', datum.Sets);
				if (!string.IsNullOrEmpty(datum.Label) && key != "__proto__")
				{
					labels[key] = datum.Label;
				}
			}

			var colours = new JsObject<string>();
			var colourIndex = 0;
			string? Colour(string key)
			{
				if (colours.In(key))
				{
					return colours.TryGetValue(key, out var known) ? known : null;
				}

				var colour = colours[key] = Category10[colourIndex];
				colourIndex = (colourIndex + 1) % Category10.Length;
				return colour;
			}

			var vennColours = new string?[data.Count];
			for (var i = 0; i < data.Count; i++)
			{
				if (data[i].Sets.Count == 1)
				{
					vennColours[i] = Colour(data[i].Sets[0]);
				}
			}

			var themeDark = Khroma.IsDark(Truthy("background") ?? "#f4f4f4");
			var fontSize = JsNumber.ToString(48 * scale) + "px";
			var drawn = new List<VennAreaDrawing>(data.Count);
			var crossHatched = new List<(int Index, string Fill)>();
			var circleIndex = 0;
			for (var n = 0; n < data.Count; n++)
			{
				var datum = data[n];
				var key = string.Join(',', datum.Sets);
				var label = Words(Label(labels, datum, key));
				var circles = new List<VennCircleState>(datum.Sets.Count);
				foreach (var set in datum.Sets)
				{
					circles.Add(chart.Circles[set]);
				}

				var arcs = new List<VennArc>();
				CircleIntersection.IntersectionArea(circles, arcs);
				var centre = chart.TextCentres[key];
				var custom = styleByKey.GetValueOrDefault(string.Join('|', datum.Sets));
				var pathStyle = new InlineStyle();
				var textStyle = new InlineStyle();
				pathStyle.Set("fill-opacity", "0");
				RoughDrawable? rough = null;
				string? fill = null;
				string? fillOpacity = null;
				string className;
				if (datum.Sets.Count == 1)
				{
					var i = circleIndex++;
					pathStyle.Set("fill", vennColours[n]);
					pathStyle.Set("fill-opacity", ".25");
					textStyle.Set("fill", vennColours[n]);

					var paletteColor = themeColors.Count > 0 ? themeColors[i % themeColors.Count] : null;
					var baseColor = NonEmpty(custom, "fill") ?? paletteColor ?? Value("primaryColor");
					fill = baseColor;
					fillOpacity = custom?.GetValueOrDefault("fill-opacity") ?? "0.1";
					var strokeColor = NonEmpty(custom, "stroke") ?? baseColor;
					var strokeWidth = NonEmpty(custom, "stroke-width") ?? JsNumber.ToString(5 * scale);
					if (hand is not null)
					{
						if (layout.Circles.TryGetValue(datum.Sets[0], out var circle))
						{
							rough = RoughGenerator.Circle(circle.X, circle.Y, circle.Radius * 2, new RoughOptions(hand.Defaults())
							{
								Roughness = 0.7,
								Fill = Khroma.Transparentize(baseColor ?? "undefined", 0.7),
								FillStyle = "hachure",
								FillWeight = 2,
								HachureGap = 8,
								HachureAngle = -41 + (i * 60),
								Stroke = strokeColor ?? "undefined",
								StrokeWidth = Sankey.SankeyNumber.ParseFloat(strokeWidth),
							});
						}
					}
					else
					{
						pathStyle.Set("fill", baseColor);
						pathStyle.Set("fill-opacity", fillOpacity);
						pathStyle.Set("stroke", strokeColor);
						pathStyle.Set("stroke-width", strokeWidth);
						pathStyle.Set("stroke-opacity", "0.95");
					}

					var textColor = NonEmpty(custom, "color")
						?? (themeDark ? Khroma.Lighten(baseColor ?? "undefined", 30) : Khroma.Darken(baseColor ?? "undefined", 30));
					textStyle.Set("font-size", fontSize);
					textStyle.Set("fill", textColor);
					className = "venn-area venn-circle venn-set-" + (i % 8).ToString(System.Globalization.CultureInfo.InvariantCulture);
				}
				else
				{
					textStyle.Set("fill", "#444");
					textStyle.Set("font-size", fontSize);
					textStyle.Set("fill", custom?.GetValueOrDefault("color") ?? Value("vennSetTextColor") ?? Value("primaryTextColor") ?? Value("textColor"));
					if (hand is null)
					{
						pathStyle.Set("fill-opacity", NonEmpty(custom, "fill") is not null ? "1" : "0");
						pathStyle.Set("fill", custom?.GetValueOrDefault("fill") ?? "transparent");
					}
					else if (NonEmpty(custom, "fill") is { } customFill)
					{
						crossHatched.Add((drawn.Count, customFill));
					}

					className = "venn-area venn-intersection";
				}

				drawn.Add(new VennAreaDrawing(
					datum.Sets,
					className,
					new VennPath(arcs),
					Rule("path", pathStyle),
					label,
					Math.Floor(centre.X),
					Math.Floor(centre.Y),
					Rule("text", textStyle))
				{
					Rough = rough,
					Fill = fill,
					FillOpacity = fillOpacity,
				});
			}

			// mermaid.js styles every circle before any intersection, so their roughjs calls come in that order.
			foreach (var (index, fill) in crossHatched)
			{
				var area = drawn[index];
				var pathText = SvgText.Format(area.Path);
				var options = new RoughOptions(hand!.Defaults())
				{
					Roughness = 0.7,
					Fill = Khroma.Transparentize(fill, 0.3),
					FillStyle = "cross-hatch",
					FillWeight = 2,
					HachureGap = 6,
					HachureAngle = 60,
					Stroke = "none",
				};
				area.Rough = RoughGenerator.Path(pathText, options);
			}

			return drawn;
		}

		/// <summary>
		/// <c>renderTextNodes</c>: the text nodes of each area, in a grid inside the room the layout's text centre has in
		/// the area's circles.
		/// </summary>
		private List<VennTextAreaDrawing> TextAreas(
			List<RenderSet> renderSets, VennSolution layout, Dictionary<string, Dictionary<string, string>> styleByKey, double scale)
		{
			var areaByKey = new Dictionary<string, RenderSet>(StringComparer.Ordinal);
			foreach (var set in renderSets)
			{
				areaByKey[string.Join('|', set.Sets)] = set;
			}

			var nodesByArea = new Dictionary<string, List<VennText>>(StringComparer.Ordinal);
			var order = new List<string>();
			foreach (var node in document.Texts)
			{
				var sets = node.Sets.ToArray();
				Array.Sort(sets, StringComparer.Ordinal);
				var key = string.Join('|', sets);
				if (!nodesByArea.TryGetValue(key, out var nodes))
				{
					nodesByArea[key] = nodes = [];
					order.Add(key);
				}

				nodes.Add(node);
			}

			var debug = context.Config.Venn.UseDebugLayout ?? false;
			var areaFontSize = 40 * scale;
			var font = new FontSpec(FontFamily(), areaFontSize);
			var fontSizeText = JsNumber.ToString(areaFontSize) + "px";
			var result = new List<VennTextAreaDrawing>(order.Count);
			foreach (var key in order)
			{
				if (!areaByKey.TryGetValue(key, out var area) || !layout.TextCentres.TryGetValue(string.Join(',', area.Sets), out var text))
				{
					continue;
				}

				var nodes = nodesByArea[key];
				var minCircleRadius = double.PositiveInfinity;
				var innerRadiusRaw = double.PositiveInfinity;
				foreach (var set in area.Sets)
				{
					var circle = layout.Circles[set];
					minCircleRadius = Math.Min(minCircleRadius, circle.Radius);
					innerRadiusRaw = Math.Min(innerRadiusRaw, circle.Radius - JsMath.Hypot(text.X - circle.X, text.Y - circle.Y));
				}

				var innerRadius = double.IsFinite(innerRadiusRaw) ? Math.Max(0, innerRadiusRaw) : 0;
				if (innerRadius == 0 && double.IsFinite(minCircleRadius))
				{
					innerRadius = minCircleRadius * 0.6;
				}

				var innerWidth = Math.Max(80 * scale, innerRadius * 2 * 0.95);
				var innerHeight = Math.Max(60 * scale, innerRadius * 2 * 0.95);
				var labelOffsetBase = !string.IsNullOrEmpty(area.Label) ? Math.Min(32 * scale, innerRadius * 0.25) : 0;
				var labelOffset = labelOffsetBase + (nodes.Count <= 2 ? 30 * scale : 0);
				var startX = text.X - (innerWidth / 2);
				var startY = text.Y - (innerHeight / 2) + labelOffset;
				var cols = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(nodes.Count)));
				var rows = Math.Max(1, (int)Math.Ceiling(nodes.Count / (double)cols));
				var cellWidth = innerWidth / cols;
				var cellHeight = innerHeight / rows;

				var drawnNodes = new List<VennTextNodeDrawing>(nodes.Count);
				for (var i = 0; i < nodes.Count; i++)
				{
					context.Checkpoint.Check();
					var col = i % cols;
					var row = i / cols;
					var x = startX + (cellWidth * (col + 0.5));
					var y = startY + (cellHeight * (row + 0.5));
					var boxWidth = cellWidth * 0.9;
					var boxHeight = cellHeight * 0.9;
					var style = new InlineStyle();
					var nodeStyle = styleByKey.GetValueOrDefault(nodes[i].Id);
					style.Set("fill", nodeStyle?.GetValueOrDefault("color"));
					drawnNodes.Add(new VennTextNodeDrawing(
						x - (boxWidth / 2),
						y - (boxHeight / 2),
						boxWidth,
						boxHeight,
						Lines(nodes[i].Label ?? nodes[i].Id, font, boxWidth, y),
						Rule("text", style),
						debug ? new VennDebugCell(startX + (cellWidth * col), startY + (cellHeight * row), cellWidth, cellHeight, scale) : null));
				}

				var debugCircle = debug ? new VennDebugCircle(text.X, text.Y, innerRadius, scale) : null;
				result.Add(new VennTextAreaDrawing(fontSizeText, debugCircle, drawnNodes) { Sets = area.Sets });
			}

			return result;
		}

		/// <summary>
		/// The lines of a text node's HTML text in a box <paramref name="width"/> wide: its words, at its spaces, as many on
		/// a line as fit, and a word wider than the box on a line of its own, centred on <paramref name="middle"/>.
		/// </summary>
		private List<(string Text, double Baseline)> Lines(string text, FontSpec font, double width, double middle)
		{
			var measurer = context.TextMeasurer;
			var lines = new List<string>();
			var line = "";
			foreach (var range in text.AsSpan().SplitAny(" \t\n\f\r"))
			{
				var word = text[range];
				if (word.Length == 0)
				{
					continue;
				}

				var candidate = line.Length == 0 ? word : line + " " + word;
				if (line.Length > 0 && measurer.Measure(candidate, font).Width > width)
				{
					lines.Add(line);
					line = word;
				}
				else
				{
					line = candidate;
				}
			}

			if (line.Length > 0 || lines.Count == 0)
			{
				lines.Add(line);
			}

			var metrics = measurer.Measure("", font);
			var ascent = JsMath.Round(metrics.Ascent);
			var lineHeight = ascent + JsMath.Round(metrics.Descent);
			var top = middle - (lines.Count * lineHeight / 2);
			var result = new List<(string, double)>(lines.Count);
			for (var i = 0; i < lines.Count; i++)
			{
				result.Add((lines[i], top + (i * lineHeight) + ascent));
			}

			return result;
		}

		/// <summary>venn.js's <c>label</c>: the subset's label, or a set's id, as <c>wrapText</c> writes it.</summary>
		private static string Label(JsObject<string> labels, RenderSet datum, string key)
		{
			if (labels.TryGetValue(key, out var label))
			{
				return label;
			}

			if (labels.In(key))
			{
				throw new VennException("label.split is not a function");
			}

			return datum.Sets.Count == 1 ? datum.Sets[0] : "";
		}

		/// <summary><c>wrapText</c>'s words of the label, split at runs of white space and joined by one space.</summary>
		private static string Words(string label)
		{
			var start = 0;
			var words = new List<string>();
			for (var i = 0; i <= label.Length; i++)
			{
				if (i == label.Length || IsJsSpace(label[i]))
				{
					if (i > start)
					{
						words.Add(label[start..i]);
					}

					start = i + 1;
				}
			}

			return words.Count == 1 ? words[0] : string.Join(' ', words);
		}

		private static bool IsJsSpace(char c) => c == '﻿' || (c != '\u0085' && char.IsWhiteSpace(c));

		/// <summary><c>buildStyleByKey</c>: each <c>style</c> statement's properties by its sorted targets, merged in order.</summary>
		private Dictionary<string, Dictionary<string, string>> StyleByKey()
		{
			var result = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
			foreach (var style in document.Styles)
			{
				var targets = style.Targets.ToArray();
				Array.Sort(targets, StringComparer.Ordinal);
				var key = string.Join('|', targets);
				if (!result.TryGetValue(key, out var properties))
				{
					result[key] = properties = new Dictionary<string, string>(StringComparer.Ordinal);
				}

				foreach (var property in style.Properties)
				{
					properties[property.Name] = property.Value;
				}
			}

			return result;
		}

		private static string? NonEmpty(Dictionary<string, string>? style, string name) =>
			style?.GetValueOrDefault(name) is { Length: > 0 } value ? value : null;

		/// <summary>The class of a rule that holds the element's style, or <c>null</c> when the style is empty.</summary>
		private string? Rule(string element, InlineStyle style)
		{
			if (style.IsEmpty)
			{
				return null;
			}

			var name = "stm-style-" + _rules.Count.ToString(System.Globalization.CultureInfo.InvariantCulture);
			_rules.Add(new CssStyleRule([CssSelector.Parse(element + "." + name)], style.Declarations));
			return name;
		}

		private string FontFamily() => (Value("fontFamily") ?? context.Config.FontFamily ?? "").TrimEnd(';');

		/// <summary>A theme variable that is a string, as <c>??</c> reads it.</summary>
		private string? Value(string name) =>
			_variables is { Kind: MermaidValueKind.Mapping } && _variables[name] is { Kind: MermaidValueKind.String } value ? value.String : null;

		/// <summary>A theme variable that is a string that is not empty, as <c>||</c> reads it.</summary>
		private string? Truthy(string name) => Value(name) is { Length: > 0 } value ? value : null;
	}
}
