// Upstream: packages/mermaid/src/diagrams/sankey/sankeyRenderer.ts
using System.Text;
using InauguralSwim;
using SplashTheMusical.Config;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Layout.Sankey;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;
using D3Sankey = SplashTheMusical.Layout.Sankey.SankeyLayout;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>
/// The arithmetic of <c>draw</c> in <c>sankeyRenderer.ts</c>: d3-sankey's layout of the db's graph with the config's
/// settings, the colour of each node from <c>nodeColors</c> or d3's <c>schemeTableau10</c>, the labels beside the
/// nodes, the links as <c>sankeyLinkHorizontal</c> draws them, and the viewBox <c>setupGraphViewbox</c> sets from the
/// bounding box of everything drawn, with no padding.
/// </summary>
/// <remarks>
/// mermaid.js joins a label's id and value with a line feed, which Chromium draws as a space, so STM writes a space.
/// The ids of the node groups and gradients count from 1 in each render, as mermaid's <c>Uid</c> does on a fresh page,
/// and start with the SVG's id, so two diagrams of one page do not share a gradient.
/// </remarks>
internal static class SankeyLayoutStep
{
	private const double LabelFontSize = 14;
	private const double LabelGap = 6;
	private const double ValuePadding = 15;

	/// <summary>The default <c>sankey.width</c>, which <c>draw</c> also takes for a missing height.</summary>
	private const double DefaultWidth = 600;

	/// <summary>d3-scale-chromatic's <c>schemeTableau10</c>, the range of mermaid's <c>scaleOrdinal</c>.</summary>
	private static readonly string[] Tableau10 = BuildTableau10();

	private static string[] BuildTableau10() => ["#4e79a7", "#f28e2c", "#e15759", "#76b7b2", "#59a14f", "#edc949", "#af7aa1", "#ff9da7", "#9c755f", "#bab0ab"];

	public static SankeyLayout Run(SankeyDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var config = context.Config;
		var sankey = config.Sankey;
		var width = sankey.Width ?? DefaultWidth;
		var height = sankey.Height ?? DefaultWidth;
		var showValues = sankey.ShowValues ?? true;
		var prefix = sankey.Prefix ?? "";
		var suffix = sankey.Suffix ?? "";
		var outlined = sankey.LabelStyle == "outlined";
		var nodeColors = sankey.NodeColors;
		var linkColor = sankey.LinkColor ?? "gradient";

		var db = SankeyDb.From(document);
		var graph = new SankeyGraph();
		var nodes = new SankeyNode[db.Nodes.Count];
		for (var i = 0; i < nodes.Length; i++)
		{
			nodes[i] = graph.AddNode();
		}

		foreach (var link in db.Links)
		{
			graph.AddLink(nodes[link.Source], nodes[link.Target], link.Value);
		}

		var options = new SankeyOptions
		{
			X1 = width,
			Y1 = height,
			NodeWidth = sankey.NodeWidth ?? 10,
			NodePadding = (sankey.NodePadding ?? 12) + (showValues ? ValuePadding : 0),
			Align = sankey.NodeAlignment switch
			{
				"left" => SankeyAlign.Left,
				"right" => SankeyAlign.Right,
				"center" => SankeyAlign.Center,
				_ => SankeyAlign.Justify,
			},
		};
		try
		{
			D3Sankey.Run(graph, options, context.LayoutCheck());
		}
		catch (SankeyException e)
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
		}

		var centralLayer = CentralLayer(graph);
		var scheme = new Dictionary<string, int>(StringComparer.Ordinal);
		string? Color(string id)
		{
			string color;
			if (nodeColors is not null && nodeColors.TryGetValue(id, out var custom))
			{
				color = custom;
			}
			else
			{
				if (!scheme.TryGetValue(id, out var index))
				{
					index = scheme.Count;
					scheme.Add(id, index);
				}

				color = Tableau10[index % Tableau10.Length];
			}

			return SvgValues.IsAllowedPaint(color) ? color : null;
		}

		var uid = 0;
		var nodeDrawings = new SankeyNodeDrawing[nodes.Length];
		for (var i = 0; i < nodes.Length; i++)
		{
			var node = nodes[i];
			var id = db.Nodes[i];
			nodeDrawings[i] = new SankeyNodeDrawing(id, context.SvgId + "-node-" + ++uid, node.X0, node.Y0, node.X1, node.Y1, Color(id));
		}

		var font = new FontSpec(FontFamily(config), LabelFontSize);
		var dy = showValues ? 0 : 0.35 * LabelFontSize;
		var labels = new SankeyLabelDrawing[nodes.Length];
		for (var i = 0; i < nodes.Length; i++)
		{
			var node = nodes[i];
			var id = db.Nodes[i];
			var text = showValues ? id + " " + prefix + JsNumber.ToString(JsMath.Round(node.Value * 100) / 100) + suffix : id;
			var anchorEnd = outlined ? node.Layer < centralLayer : !(node.X0 < width / 2);
			var x = anchorEnd ? node.X0 - LabelGap : node.X1 + LabelGap;
			var y = (node.Y1 + node.Y0) / 2;
			var metrics = Drawn(context.TextMeasurer, text, font);
			var baseline = y + dy;
			var box = new SankeyBox(anchorEnd ? x - metrics.Width : x, baseline - metrics.Ascent, metrics.Width, metrics.Height);
			labels[i] = new SankeyLabelDrawing(text, x, y, anchorEnd, box);
		}

		var links = new SankeyLinkDrawing[graph.Links.Count];
		var path = new StringBuilder();
		for (var i = 0; i < links.Length; i++)
		{
			var link = graph.Links[i];
			var source = db.Nodes[link.Source.Index];
			var target = db.Nodes[link.Target.Index];
			string? gradientId = null;
			string? startColor = null;
			string? endColor = null;
			string? stroke;
			if (linkColor == "gradient")
			{
				gradientId = context.SvgId + "-linearGradient-" + ++uid;
				startColor = Color(source);
				endColor = Color(target);
				stroke = "url(#" + gradientId + ")";
			}
			else if (linkColor == "source")
			{
				stroke = Color(source);
			}
			else if (linkColor == "target")
			{
				stroke = Color(target);
			}
			else
			{
				stroke = SvgValues.IsAllowedPaint(linkColor) ? linkColor : null;
			}

			var x0 = link.Source.X1;
			var x1 = link.Target.X0;
			path.Clear();
			var writer = new PathWriter(path, null);
			writer.MoveTo(x0, link.Y0);
			var middle = (x0 + x1) / 2;
			writer.BezierCurveTo(middle, link.Y0, middle, link.Y1, x1, link.Y1);
			var box = new SankeyBox(Math.Min(x0, x1), Math.Min(link.Y0, link.Y1), Math.Abs(x1 - x0), Math.Abs(link.Y1 - link.Y0));
			links[i] = new SankeyLinkDrawing(source, target, gradientId, x0, x1, startColor, endColor, path.ToString(), stroke, Math.Max(1, link.Width), box);
		}

		var bounds = new Bounds();
		foreach (var node in nodeDrawings)
		{
			bounds.Add(node.X0, node.Y0, node.X1, node.Y1);
		}

		foreach (var label in labels)
		{
			bounds.Add(label.Box.X, label.Box.Y, label.Box.X + label.Box.Width, label.Box.Y + label.Box.Height);
		}

		foreach (var link in links)
		{
			bounds.Add(link.Box.X, link.Box.Y, link.Box.X + link.Box.Width, link.Box.Y + link.Box.Height);
		}

		var viewBox = bounds.Empty ? new SvgViewBox(0, 0, 0, 0) : new SvgViewBox(bounds.MinX, bounds.MinY, bounds.MaxX - bounds.MinX, bounds.MaxY - bounds.MinY);
		return new SankeyLayout(viewBox.Width, (sankey.UseMaxWidth ?? false) ? null : viewBox.Height)
		{
			ViewBox = viewBox,
			Nodes = nodeDrawings,
			Labels = labels,
			Outlined = outlined,
			LabelDy = showValues ? "0em" : "0.35em",
			Links = links,
		};
	}

	/// <summary><c>findCentralNodeLayer</c>: the layer of the first node of the largest value.</summary>
	private static int CentralLayer(SankeyGraph graph)
	{
		var maxValue = 0.0;
		var layer = 0;
		foreach (var node in graph.Nodes)
		{
			if (node.Value > maxValue)
			{
				maxValue = node.Value;
				layer = node.Layer;
			}
		}

		return layer;
	}

	/// <summary>The family of the stylesheet's <c>.node-labels</c> rule, the theme's <c>fontFamily</c>.</summary>
	private static string FontFamily(MermaidConfig config)
	{
		var variables = config.ThemeVariables;
		var value = variables is { Kind: MermaidValueKind.Mapping } ? variables["fontFamily"] : null;
		return (value is { Kind: MermaidValueKind.String } font ? font.String : config.FontFamily ?? "").TrimEnd(';');
	}

	/// <summary>
	/// The box Chromium gives a line of SVG text: its advance laid out in 64ths of a pixel and rounded up, and the font's
	/// ascent and descent each rounded to whole pixels.
	/// </summary>
	private static TextMetrics Drawn(ITextMeasurer measurer, string text, FontSpec font)
	{
		var collapsed = string.Join(' ', text.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries));
		var metrics = measurer.Measure(collapsed, font);
		return new TextMetrics(Math.Ceiling(metrics.Width * 64) / 64, JsMath.Round(metrics.Ascent), JsMath.Round(metrics.Descent));
	}

	/// <summary>The union of boxes, as <c>getBBox</c> unites a group's children, skipping a box with a coordinate that is not a number.</summary>
	private struct Bounds()
	{
		public double MinX = double.PositiveInfinity;
		public double MinY = double.PositiveInfinity;
		public double MaxX = double.NegativeInfinity;
		public double MaxY = double.NegativeInfinity;

		public readonly bool Empty => double.IsInfinity(MinX);

		public void Add(double x0, double y0, double x1, double y1)
		{
			if (double.IsNaN(x0) || double.IsNaN(y0) || double.IsNaN(x1) || double.IsNaN(y1))
			{
				return;
			}

			MinX = Math.Min(MinX, x0);
			MinY = Math.Min(MinY, y0);
			MaxX = Math.Max(MaxX, x1);
			MaxY = Math.Max(MaxY, y1);
		}
	}
}
