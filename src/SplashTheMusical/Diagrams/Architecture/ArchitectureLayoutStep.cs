// Upstream: packages/mermaid/src/diagrams/architecture/architectureRenderer.ts and svgDraw.ts
using System.Globalization;
using InauguralSwim;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Fcose;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Architecture;

/// <summary>
/// <c>architectureRenderer.ts</c>'s <c>draw</c> without the drawing: the cytoscape graph of the groups, services,
/// junctions and edges, laid out by the port of cytoscape-fcose twice as <c>layoutArchitecture</c> runs it, with the
/// constraints of <see cref="ArchitectureConstraints"/> and the segment weights its <c>layoutstop</c> handler sets
/// between the runs. Then the places <c>drawEdges</c>, <c>drawGroups</c>, <c>drawServices</c> and
/// <c>drawJunctions</c> give each part, from what cytoscape gives: an edge's ends are the side of the node it names,
/// its middle is the middle of a straight edge or the bend of a <c>segments</c> edge, and a group is the box of its
/// children, their labels and its padding.
/// </summary>
/// <remarks>
/// A service's or junction's cytoscape node is <c>iconSize</c> square and centred on fcose's position, while mermaid.js
/// draws its icon from that position down and right. An edge's ends are cytoscape's manual endpoints, relative to the
/// node's centre by its whole size, so they land on the sides of the drawn icon. Cytoscape adds a pixel round each
/// child's box and each group's box, and measures a service's label in its own font, Helvetica, at the config's
/// <c>fontSize</c>, below the node with 2 pixels round it. The oracle's boxes show the label a pixel shorter and the
/// group half a pixel wider on each side than that arithmetic, and the port takes them as they show. fcose centres its
/// result on cytoscape's box of the elements before the run, which only moves the whole diagram, so both runs are
/// centred on the origin. A <c>seed</c> of 0 runs mermaid.js with <c>Math.random</c> unseeded, which no port can
/// repeat, so STM draws it as seed 1.
/// </remarks>
internal static class ArchitectureLayoutStep
{
	private const string ArchitecturePrefix = "mermaid-architecture";

	// The width cytoscape gives a node whose style sets none, which is an empty group's.
	private const double DefaultNodeSize = 30;

	// The font cytoscape measures a service's label in, the family of its default style.
	private const string CytoscapeFamily = "Helvetica";

	// The pixels cytoscape adds round a label's box, and the pixel the oracle's boxes show the label shorter.
	private const double LabelMargin = 2;
	private const double LabelShortfall = 1;

	// The pixel cytoscape adds round each element's box, and the half pixel more a group's box shows.
	private const double BoxExpansion = 1;
	private const double GroupExpansion = 0.5;

	public static ArchitectureLayout Run(ArchitectureDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		if (ArchitectureModule.DuplicateElementId(document) is { } duplicate)
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, $"Can not create second element with ID `{duplicate}`", 0, 0));
		}

		var config = context.Config;
		var architecture = config.Architecture;
		var padding = architecture.Padding ?? 40;
		var iconSize = architecture.IconSize ?? 80;
		var family = (ThemeString(config, "fontFamily") ?? config.FontFamily ?? "\"trebuchet ms\", verdana, arial, sans-serif").TrimEnd(';');
		var fontSize = ParseFontSize(ThemeString(config, "fontSize")) ?? config.FontSize ?? 16;
		var font = new FlowchartFont(context.TextMeasurer, family, fontSize) { Checkpoint = context.Checkpoint };

		var (first, positions) = LayOut(document, context, padding, iconSize);
		(double X, double Y) At(Dictionary<string, (double X, double Y)> from, string node) =>
			from.TryGetValue(node, out var p) ? (Finite(p.X), Finite(p.Y)) : (0, 0);

		var junctionIds = new HashSet<string>(StringComparer.Ordinal);
		foreach (var junction in document.Junctions)
		{
			junctionIds.Add(junction.Id);
		}

		var edges = new List<ArchitectureEdgeDrawing>(document.Edges.Count);
		foreach (var edge in document.Edges)
		{
			context.Checkpoint.Check();
			var (weight, distance) = SegmentWeights(edge, At(first, edge.LhsId), At(first, edge.RhsId), iconSize);
			edges.Add(Edge(edge, At(positions, edge.LhsId), At(positions, edge.RhsId), weight, distance, padding, iconSize, junctionIds, font));
		}

		var services = new List<ArchitectureServiceDrawing>(document.Services.Count);
		foreach (var service in document.Services)
		{
			context.Checkpoint.Check();
			services.Add(Service(service, At(positions, service.Id), iconSize, font, context));
		}

		var junctions = new List<ArchitectureJunctionDrawing>(document.Junctions.Count);
		foreach (var junction in document.Junctions)
		{
			var center = At(positions, junction.Id);
			junctions.Add(new ArchitectureJunctionDrawing(junction.Id, center.X, center.Y, iconSize));
		}

		var groups = Groups(document, id => At(positions, id), padding, iconSize, architecture.FontSize ?? 16, font, context);

		var bounds = Bounds(edges, services, junctions, groups);
		var viewBox = new SvgViewBox(bounds.X - padding, bounds.Y - padding, bounds.Width + (2 * padding), bounds.Height + (2 * padding));
		return new ArchitectureLayout(viewBox.Width, architecture.UseMaxWidth is false ? viewBox.Height : null, viewBox, edges, services, junctions, groups, fontSize);
	}

	/// <summary>
	/// The centre of each node after the first of <c>layoutArchitecture</c>'s two runs of fcose and after the second, by
	/// id. A group with children has no entry, because cytoscape places it by its children.
	/// </summary>
	private static (Dictionary<string, (double X, double Y)> First, Dictionary<string, (double X, double Y)> Second) LayOut(
		ArchitectureDocument document,
		DiagramRenderContext context,
		double padding,
		double iconSize)
	{
		var parents = new HashSet<string>(StringComparer.Ordinal);
		foreach (var group in document.Groups)
		{
			if (group.Parent is { } parent)
			{
				parents.Add(parent);
			}
		}

		foreach (var service in document.Services)
		{
			if (service.Parent is { } parent)
			{
				parents.Add(parent);
			}
		}

		foreach (var junction in document.Junctions)
		{
			if (junction.Parent is { } parent)
			{
				parents.Add(parent);
			}
		}

		var nodes = new List<FcoseNode>();
		var parentOf = new Dictionary<string, string?>(StringComparer.Ordinal);
		var cssPadding = Math.Truncate(padding);
		var emptyGroupSize = DefaultNodeSize + (2 * padding);
		foreach (var group in document.Groups)
		{
			nodes.Add(new FcoseNode(group.Id, group.Parent, emptyGroupSize, 0, 0, emptyGroupSize, double.IsFinite(cssPadding) ? cssPadding : 0));
			parentOf[group.Id] = group.Parent;
		}

		foreach (var service in document.Services)
		{
			nodes.Add(new FcoseNode(service.Id, service.Parent, iconSize, 0, 0));
			parentOf[service.Id] = service.Parent;
		}

		foreach (var junction in document.Junctions)
		{
			nodes.Add(new FcoseNode(junction.Id, junction.Parent, iconSize, 0, 0));
			parentOf[junction.Id] = junction.Parent;
		}

		var first = new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal);
		if (nodes.Count == 0)
		{
			return (first, first);
		}

		var architecture = context.Config.Architecture;
		var multiplier = architecture.IdealEdgeLengthMultiplier ?? 1.5;
		var elasticity = architecture.EdgeElasticity ?? 0.45;
		var edges = new List<FcoseEdge>(document.Edges.Count);
		foreach (var e in document.Edges)
		{
			var (ideal, edgeElasticity) = FcoseLayout.MermaidEdge(parentOf.GetValueOrDefault(e.LhsId), parentOf.GetValueOrDefault(e.RhsId), iconSize, multiplier, elasticity);
			edges.Add(new FcoseEdge(e.LhsId, e.RhsId, ideal, edgeElasticity));
		}

		var constraints = ArchitectureConstraints.Of(document, multiplier * iconSize);
		var options = new FcoseLayoutOptions
		{
			Randomize = architecture.Randomize ?? false,
			NodeSeparation = architecture.NodeSeparation ?? 75,
			NumIter = architecture.NumIter ?? 2500,
		};
		var seed = architecture.Seed ?? 1;
		var check = context.LayoutCheck();
		check.NodesAfterNormalize(nodes.Count);
		var firstRun = Run(new FcoseGraph(nodes, edges), constraints, options, seed, check);
		var second = new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal);
		for (var i = 0; i < nodes.Count; i++)
		{
			if (!parents.Contains(nodes[i].Id))
			{
				var center = firstRun[i];
				first[nodes[i].Id] = (center.X, center.Y);
			}
		}

		var secondStart = new List<FcoseNode>(nodes.Count);
		for (var i = 0; i < nodes.Count; i++)
		{
			var node = nodes[i];
			secondStart.Add(new FcoseNode(node.Id, node.Parent, node.OuterWidth, firstRun[i].X, firstRun[i].Y, node.OuterHeight, node.Padding));
		}

		var secondRun = Run(new FcoseGraph(secondStart, edges), constraints, options, seed, check);
		for (var i = 0; i < nodes.Count; i++)
		{
			if (!parents.Contains(nodes[i].Id))
			{
				var center = secondRun[i];
				second[nodes[i].Id] = (center.X, center.Y);
			}
		}

		return (first, second);
	}

	private static FcoseCenter[] Run(FcoseGraph graph, FcoseConstraints constraints, FcoseLayoutOptions options, double seed, LayoutCheck check)
	{
		var random = FcoseSpectral.MermaidRandom(seed) ?? FcoseSpectral.MermaidRandom(1)!;
		try
		{
			return FcoseLayout.Run(graph, constraints, options, random, 0, 0, check);
		}
		catch (FcoseException e)
		{
			var message = e.Message.Contains("Invalid array length", StringComparison.Ordinal)
				? "Architecture layout failed: a declared `align row|column` directive likely contradicts the edge directions, or two declared alignments overlap on a shared node. Check that the order of members in each `align` chain is consistent with the edges between them, and that no node appears in two `align` directives along the same axis."
				: e.Message;
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, message, 0, 0));
		}
	}

	/// <summary>
	/// The <c>segment-weights</c> and <c>segment-distances</c> of an edge after the <c>layoutstop</c> handler of the first
	/// run: 0 and 0.5 from the style, unless the edge's nodes differ on both axes, when <c>getSegmentWeights</c> puts the
	/// bend at the corner of the edge's ends. Cytoscape refuses a value that is not a number, which keeps the style's.
	/// </summary>
	private static (double Weight, double Distance) SegmentWeights(ArchitectureEdge edge, (double X, double Y) source, (double X, double Y) target, double size)
	{
		var weight = 0.0;
		var distance = 0.5;
		if (source.X == target.X || source.Y == target.Y)
		{
			return (weight, distance);
		}

		var (sX, sY) = Endpoint(source, edge.LhsDir, size);
		var (tX, tY) = Endpoint(target, edge.RhsDir, size);
		var (pointX, pointY) = ArchitectureConstraints.IsX(edge.LhsDir) ? (tX, sY) : (sX, tY);
		var d = (pointY - sY + ((sX - pointX) * (sY - tY) / (sX - tX))) / Math.Sqrt(1 + JsMath.Pow((sY - tY) / (sX - tX), 2));
		var w = Math.Sqrt(JsMath.Pow(pointY - sY, 2) + JsMath.Pow(pointX - sX, 2) - JsMath.Pow(d, 2));
		var distAB = Math.Sqrt(JsMath.Pow(tX - sX, 2) + JsMath.Pow(tY - sY, 2));
		w /= distAB;
		var delta1 = Sign(((tX - sX) * (pointY - sY)) - ((tY - sY) * (pointX - sX)));
		var delta2 = Sign(((tX - sX) * (pointX - sX)) + ((tY - sY) * (pointY - sY)));
		d = Math.Abs(d) * delta1;
		w *= delta2;
		return (double.IsFinite(w) ? w : weight, double.IsFinite(d) ? d : distance);
	}

	// The switch of getSegmentWeights: 1 at or above 0, -1 below it, and NaN left as it is.
	private static double Sign(double value) => value >= 0 ? 1 : value < 0 ? -1 : value;

	/// <summary>
	/// The manual endpoint of an edge's end: <c>0 50%</c>, <c>100% 50%</c>, <c>50% 0</c> or <c>50% 100%</c> of the node's
	/// size from its centre.
	/// </summary>
	private static (double X, double Y) Endpoint((double X, double Y) center, ArchitectureDirection direction, double size) =>
		direction switch
		{
			ArchitectureDirection.Left => (center.X, center.Y + (0.5 * size)),
			ArchitectureDirection.Right => (center.X + size, center.Y + (0.5 * size)),
			ArchitectureDirection.Top => (center.X + (0.5 * size), center.Y),
			_ => (center.X + (0.5 * size), center.Y + size),
		};

	/// <summary><c>drawEdges</c> for one edge, from cytoscape's endpoints and midpoint of it.</summary>
	private static ArchitectureEdgeDrawing Edge(
		ArchitectureEdge edge,
		(double X, double Y) source,
		(double X, double Y) target,
		double weight,
		double distance,
		double padding,
		double iconSize,
		HashSet<string> junctions,
		FlowchartFont font)
	{
		var (sourceDir, targetDir) = (edge.LhsDir, edge.RhsDir);
		var (startX, startY) = Endpoint(source, sourceDir, iconSize);
		var (endX, endY) = Endpoint(target, targetDir, iconSize);
		double midX;
		double midY;
		if (ArchitectureConstraints.IsX(sourceDir) != ArchitectureConstraints.IsX(targetDir))
		{
			// findSegmentsPoints with edge-distances: endpoints, one bend.
			var dx = endX - startX;
			var dy = endY - startY;
			var length = Math.Sqrt((dx * dx) + (dy * dy));
			midX = (startX * (1 - weight)) + (endX * weight) + (-dy / length * distance);
			midY = (startY * (1 - weight)) + (endY * weight) + (dx / length * distance);
			if (!double.IsFinite(midX) || !double.IsFinite(midY))
			{
				(midX, midY) = ((startX + endX) / 2, (startY + endY) / 2);
			}
		}
		else
		{
			midX = (startX + endX + startX + endX) / 4;
			midY = (startY + endY + startY + endY) / 4;
		}

		var halfIconSize = iconSize / 2;
		var groupEdgeShift = padding + 4;
		if (edge.LhsGroup)
		{
			if (ArchitectureConstraints.IsX(sourceDir))
			{
				startX += sourceDir == ArchitectureDirection.Left ? -groupEdgeShift : groupEdgeShift;
			}
			else
			{
				startY += sourceDir == ArchitectureDirection.Top ? -groupEdgeShift : groupEdgeShift + 18;
			}
		}

		if (edge.RhsGroup)
		{
			if (ArchitectureConstraints.IsX(targetDir))
			{
				endX += targetDir == ArchitectureDirection.Left ? -groupEdgeShift : groupEdgeShift;
			}
			else
			{
				endY += targetDir == ArchitectureDirection.Top ? -groupEdgeShift : groupEdgeShift + 18;
			}
		}

		if (!edge.LhsGroup && junctions.Contains(edge.LhsId))
		{
			if (ArchitectureConstraints.IsX(sourceDir))
			{
				startX += sourceDir == ArchitectureDirection.Left ? halfIconSize : -halfIconSize;
			}
			else
			{
				startY += sourceDir == ArchitectureDirection.Top ? halfIconSize : -halfIconSize;
			}
		}

		if (!edge.RhsGroup && junctions.Contains(edge.RhsId))
		{
			if (ArchitectureConstraints.IsX(targetDir))
			{
				endX += targetDir == ArchitectureDirection.Left ? halfIconSize : -halfIconSize;
			}
			else
			{
				endY += targetDir == ArchitectureDirection.Top ? halfIconSize : -halfIconSize;
			}
		}

		var arrowSize = iconSize / 6;
		var sourceArrow = edge.LhsInto ? Arrow(sourceDir, startX, startY, arrowSize) : (ArchitectureArrow?)null;
		var targetArrow = edge.RhsInto ? Arrow(targetDir, endX, endY, arrowSize) : (ArchitectureArrow?)null;
		ArchitectureLabel? label = null;
		if (!string.IsNullOrEmpty(edge.Title))
		{
			label = EdgeLabel(edge.Title, sourceDir, targetDir, (startX, startY), (midX, midY), (endX, endY), font);
		}

		return new ArchitectureEdgeDrawing(
			edge.LhsId,
			edge.RhsId,
			new ArchitecturePoint(startX, startY),
			new ArchitecturePoint(midX, midY),
			new ArchitecturePoint(endX, endY),
			sourceArrow,
			targetArrow,
			label);
	}

	/// <summary><c>ArchitectureDirectionArrow</c> and <c>ArchitectureDirectionArrowShift</c> at an end of an edge.</summary>
	private static ArchitectureArrow Arrow(ArchitectureDirection direction, double x, double y, double size)
	{
		var half = size / 2;
		double Shift(double orig) => direction is ArchitectureDirection.Left or ArchitectureDirection.Top ? orig - size + 2 : orig - 2;
		var xShift = ArchitectureConstraints.IsX(direction) ? Shift(x) : x - half;
		var yShift = ArchitectureConstraints.IsX(direction) ? y - half : Shift(y);
		var s = N(size);
		var h = N(size / 2);
		var points = direction switch
		{
			ArchitectureDirection.Left => $"{s},{h} 0,{s} 0,0",
			ArchitectureDirection.Right => $"0,{h} {s},0 {s},{s}",
			ArchitectureDirection.Top => $"0,0 {s},0 {h},{s}",
			_ => $"{h},0 {s},{s} 0,{s}",
		};
		return new ArchitectureArrow(points, xShift, yShift, size);
	}

	/// <summary>
	/// An edge's title: <c>createText</c> wrapped at the edge's length along its axis, centred on its middle, turned a
	/// quarter for a vertical edge and an eighth for a bent one, as <c>drawEdges</c> places it.
	/// </summary>
	private static ArchitectureLabel EdgeLabel(
		string title,
		ArchitectureDirection sourceDir,
		ArchitectureDirection targetDir,
		(double X, double Y) start,
		(double X, double Y) mid,
		(double X, double Y) end,
		FlowchartFont font)
	{
		var bent = ArchitectureConstraints.IsX(sourceDir) != ArchitectureConstraints.IsX(targetDir);
		var horizontal = !bent && ArchitectureConstraints.IsX(sourceDir);
		var width = bent ? Math.Abs(start.X - end.X) / 2
			: horizontal ? Math.Abs(start.X - end.X)
			: Math.Abs(start.Y - end.Y) / 1.5;
		var text = Measure(title, font, width);
		var middleShift = MiddleShift(font);
		var local = new ArchitectureBox(text.X, text.Y + middleShift, text.Width, text.Height);
		if (horizontal)
		{
			return new ArchitectureLabel(text, $"translate({N(mid.X)}, {N(mid.Y)})", "middle", "middle", Translate(local, mid.X, mid.Y));
		}

		if (!bent)
		{
			return new ArchitectureLabel(text, $"translate({N(mid.X)}, {N(mid.Y)}) rotate(-90)", "middle", "middle", Translate(Rotate(local, -90, 0, 0), mid.X, mid.Y));
		}

		// getArchitectureDirectionXYFactors, and the box of the label turned under dominant-baseline auto.
		var pair = string.Concat(ArchitectureConstraints.Letter(sourceDir), ArchitectureConstraints.Letter(targetDir));
		var (x, y) = pair switch
		{
			"LT" or "TL" => (1, 1),
			"BL" or "LB" => (1, -1),
			"BR" or "RB" => (-1, -1),
			_ => (-1, 1),
		};
		var angle = -1 * x * y * 45;
		var alphabetic = new ArchitectureBox(text.X, text.Y, text.Width, text.Height);
		var turned = Rotate(alphabetic, angle, 0, 0);
		var originalHeight = local.Height;
		var dx = mid.X + (x * turned.Width / 2);
		var dy = mid.Y - (originalHeight / 2) + (y * turned.Height / 2);
		var box = Translate(Rotate(alphabetic, angle, 0, originalHeight / 2), dx, dy);
		var transform = $"translate({N(mid.X)}, {N(mid.Y - (originalHeight / 2))}) translate({N(x * turned.Width / 2)}, {N(y * turned.Height / 2)}) rotate({N(angle)}, 0, {N(originalHeight / 2)})";
		return new ArchitectureLabel(text, transform, "auto", "middle", box);
	}

	/// <summary>
	/// <c>drawServices</c> for one service: its title below its icon, wrapped at one and a half icons, and its icon, its
	/// icon text on the blank icon, or the rounded square.
	/// </summary>
	private static ArchitectureServiceDrawing Service(ArchitectureService service, (double X, double Y) at, double iconSize, FlowchartFont font, DiagramRenderContext context)
	{
		var box = new ArchitectureBox(at.X, at.Y, iconSize, iconSize);
		ArchitectureLabel? title = null;
		if (!string.IsNullOrEmpty(service.Title))
		{
			var text = Measure(service.Title, font, iconSize * 1.5);
			var local = new ArchitectureBox(text.X, text.Y + MiddleShift(font), text.Width, text.Height);
			var labelBox = Translate(local, at.X + (iconSize / 2), at.Y + iconSize);
			title = new ArchitectureLabel(text, $"translate({N(iconSize / 2)}, {N(iconSize)})", "middle", "middle", labelBox);
			if (text.HasText)
			{
				box = box.Union(labelBox);
			}
		}

		MermaidIcon? icon = null;
		ArchitectureIconText? iconText = null;
		if (!string.IsNullOrEmpty(service.Icon))
		{
			icon = Icon(service.Icon, "service", service.Id, context);
		}
		else if (!string.IsNullOrEmpty(service.IconText))
		{
			icon = Icon("blank", "service", service.Id, context);
			iconText = IconText(service.IconText, iconSize, font);
		}

		return new ArchitectureServiceDrawing(service.Id, at.X, at.Y, iconSize, icon, iconText, title, box);
	}

	/// <summary>
	/// The <c>node-icon-text</c> HTML of a service: its lines, broken only at <c>&lt;br&gt;</c>, as HTML treats a newline
	/// as a space, wrapped inside the icon less a pixel's margin on each side and cut to the lines
	/// <c>-webkit-line-clamp</c> keeps, one per font size of the icon less 2. The flex row centres the block vertically
	/// and leaves it at its start, as wide as its widest line, with each line centred in it.
	/// </summary>
	private static ArchitectureIconText IconText(string text, double iconSize, FlowchartFont font)
	{
		var html = text.Replace('\n', ' ').Replace('\r', ' ');
		var measured = FlowchartLabelText.MeasureSvg(FlowchartLabels.SvgLines(html, FlowchartLabelType.Text), font, iconSize - 2, 0, false);
		var clamp = Math.Max(0, (int)Math.Floor((iconSize - 2) / font.Size));
		var kept = Math.Min(clamp, measured.Lines.Count);
		var lines = new List<string>(kept);
		for (var i = 0; i < kept; i++)
		{
			var runs = measured.Lines[i];
			var texts = new string[runs.Count];
			for (var j = 0; j < texts.Length; j++)
			{
				texts[j] = runs[j].Text;
			}

			lines.Add(string.Concat(texts));
		}

		var metrics = font.Metrics("");
		var lineHeight = metrics.Ascent + metrics.Descent;
		var top = (iconSize - (lines.Count * lineHeight)) / 2;
		return new ArchitectureIconText(lines, 1 + (measured.Width / 2), top + metrics.Ascent, lineHeight, font.Size);
	}

	/// <summary>
	/// The icon <c>getIconSVG</c> draws for a name, with <c>mermaid-architecture</c> as the prefix of a name without
	/// one. mermaid.js registers that pack when the renderer loads, so it is there whatever the host's icon provider
	/// holds. An icon no pack has is mermaid's unknown icon, with a warning.
	/// </summary>
	private static MermaidIcon Icon(string name, string kind, string id, DiagramRenderContext context)
	{
		var (prefix, icon) = IconRegistry.Split(name) ?? (ArchitecturePrefix, name);
		var found = context.Icons.GetIcon(prefix + ":" + icon)
			?? (prefix == ArchitecturePrefix ? MermaidIcons.Architecture.GetIcon(icon) : null);
		if (found is not null)
		{
			return found;
		}

		context.Report(new MermaidDiagnostic(
			DiagnosticSeverity.Warning,
			$"The icon '{name}' of {kind} '{id}' is in no registered icon pack, so it is drawn as mermaid's unknown icon.",
			0,
			0));
		return MermaidIcons.Unknown;
	}

	/// <summary>
	/// <c>drawGroups</c>: each group's dashed box, which is cytoscape's box of the group moved by half an icon as the
	/// services are, its icon in the corner and its title beside the icon.
	/// </summary>
	private static List<ArchitectureGroupDrawing> Groups(
		ArchitectureDocument document,
		Func<string, (double X, double Y)> at,
		double padding,
		double iconSize,
		double cytoscapeFontSize,
		FlowchartFont font,
		DiagramRenderContext context)
	{
		var children = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		void AddChild(string? parent, string child)
		{
			if (parent is null)
			{
				return;
			}

			if (!children.TryGetValue(parent, out var list))
			{
				list = [];
				children[parent] = list;
			}

			list.Add(child);
		}

		foreach (var group in document.Groups)
		{
			AddChild(group.Parent, group.Id);
		}

		foreach (var service in document.Services)
		{
			AddChild(service.Parent, service.Id);
		}

		foreach (var junction in document.Junctions)
		{
			AddChild(junction.Parent, junction.Id);
		}

		var services = new Dictionary<string, ArchitectureService>(document.Services.Count, StringComparer.Ordinal);
		foreach (var service in document.Services)
		{
			services.Add(service.Id, service);
		}

		var groupIds = new HashSet<string>(StringComparer.Ordinal);
		foreach (var group in document.Groups)
		{
			groupIds.Add(group.Id);
		}
		var halfIconSize = iconSize / 2;
		var boxes = new Dictionary<string, ArchitectureBox>(StringComparer.Ordinal);

		// The box cytoscape gives a node as a child of its group, and for a group its own box.
		ArchitectureBox Box(string id)
		{
			if (boxes.TryGetValue(id, out var known))
			{
				return known;
			}

			context.Checkpoint.Check();
			ArchitectureBox box;
			var (x, y) = at(id);
			if (groupIds.Contains(id))
			{
				if (children.TryGetValue(id, out var list))
				{
					var inner = Box(list[0]);
					for (var i = 1; i < list.Count; i++)
					{
						inner = inner.Union(Box(list[i]));
					}

					box = Expand(inner, padding + GroupExpansion + BoxExpansion);
				}
				else
				{
					var size = DefaultNodeSize + (2 * padding);
					box = Expand(new ArchitectureBox(x - (size / 2), y - (size / 2), size, size), BoxExpansion);
				}
			}
			else
			{
				box = new ArchitectureBox(x - halfIconSize, y - halfIconSize, iconSize, iconSize);
				if (services.TryGetValue(id, out var service) && !string.IsNullOrEmpty(service.Title))
				{
					var lines = service.Title.Split('\n');
					var width = 0.0;
					foreach (var line in lines)
					{
						width = Math.Max(width, Math.Ceiling(context.TextMeasurer.Measure(line, new FontSpec(CytoscapeFamily, cytoscapeFontSize)).Width));
					}

					var height = cytoscapeFontSize * lines.Length;
					var labelY = y + halfIconSize;
					box = box.Union(ArchitectureBox.FromEdges(
						x - (width / 2) - LabelMargin,
						labelY - LabelMargin,
						x + (width / 2) + LabelMargin,
						labelY + height + LabelMargin - LabelShortfall));
				}

				box = Expand(box, BoxExpansion);
			}

			boxes[id] = box;
			return box;
		}

		var groupIconSize = padding * 0.75;
		var fontSize = cytoscapeFontSize;
		var drawings = new List<ArchitectureGroupDrawing>(document.Groups.Count);
		foreach (var group in document.Groups)
		{
			var box = Box(group.Id);
			var shiftedX1 = box.X;
			var shiftedY1 = box.Y;
			MermaidIcon? icon = null;
			var iconX = shiftedX1 + halfIconSize + 1;
			var iconY = shiftedY1 + halfIconSize + 1;
			if (!string.IsNullOrEmpty(group.Icon))
			{
				icon = Icon(group.Icon, "group", group.Id, context);
				shiftedX1 += groupIconSize;
				shiftedY1 += (fontSize / 2) - 1 - 2;
			}

			ArchitectureLabel? title = null;
			if (!string.IsNullOrEmpty(group.Title))
			{
				var text = Measure(group.Title, font, box.Width);
				var x = shiftedX1 + halfIconSize + 4;
				var y = shiftedY1 + halfIconSize + 2;
				var local = new ArchitectureBox(0, text.Y, text.Width, text.Height);
				title = new ArchitectureLabel(text, $"translate({N(x)}, {N(y)})", "start", "start", Translate(local, x, y));
			}

			drawings.Add(new ArchitectureGroupDrawing(group.Id, box with { X = box.X + halfIconSize, Y = box.Y + halfIconSize }, icon, iconX, iconY, groupIconSize, title));
		}

		return drawings;
	}

	/// <summary><c>getBBox</c> of the drawing: every path, arrowhead, label, icon and box.</summary>
	private static ArchitectureBox Bounds(
		List<ArchitectureEdgeDrawing> edges,
		List<ArchitectureServiceDrawing> services,
		List<ArchitectureJunctionDrawing> junctions,
		List<ArchitectureGroupDrawing> groups)
	{
		ArchitectureBox? bounds = null;
		void Add(ArchitectureBox box) => bounds = bounds is { } b ? b.Union(box) : box;
		foreach (var edge in edges)
		{
			Add(edge.Box);
			foreach (var arrow in (ReadOnlySpan<ArchitectureArrow?>)[edge.SourceArrow, edge.TargetArrow])
			{
				if (arrow is { } a)
				{
					Add(new ArchitectureBox(a.X, a.Y, a.Size, a.Size));
				}
			}

			if (edge.Label is { } label && label.Text.HasText)
			{
				Add(label.Box);
			}
		}

		foreach (var service in services)
		{
			Add(service.Box);
		}

		foreach (var junction in junctions)
		{
			Add(junction.Box);
		}

		foreach (var group in groups)
		{
			Add(group.Box);
			if (group.Icon is not null)
			{
				Add(new ArchitectureBox(group.IconX, group.IconY, group.IconSize, group.IconSize));
			}

			if (group.Title is { } title && title.Text.HasText)
			{
				Add(title.Box);
			}
		}

		return bounds ?? new ArchitectureBox(0, 0, 0, 0);
	}

	/// <summary>
	/// <c>createText</c>'s SVG label of a title: Markdown lines, wrapped at <paramref name="width"/>, measured with the
	/// baseline of its first line at one font size below its origin.
	/// </summary>
	private static FlowchartLabelBox Measure(string text, FlowchartFont font, double width) =>
		FlowchartLabelText.MeasureSvg(FlowchartLabels.SvgLines(text, FlowchartLabelType.Markdown), font, width, 0, false);

	/// <summary>How far <c>dominant-baseline: middle</c> moves text down: half the x-height.</summary>
	private static double MiddleShift(FlowchartFont font)
	{
		var metrics = font.Metrics("x");
		return metrics.XHeight > 0 ? metrics.XHeight / 2 : font.Size / 4;
	}

	private static ArchitectureBox Expand(ArchitectureBox box, double by) => new(box.X - by, box.Y - by, box.Width + (2 * by), box.Height + (2 * by));

	private static ArchitectureBox Translate(ArchitectureBox box, double x, double y) => box with { X = box.X + x, Y = box.Y + y };

	/// <summary>The box round <paramref name="box"/> turned by <paramref name="degrees"/> about a point.</summary>
	private static ArchitectureBox Rotate(ArchitectureBox box, double degrees, double cx, double cy)
	{
		var radians = degrees * Math.PI / 180;
		var (cos, sin) = (JsMath.Cos(radians), JsMath.Sin(radians));
		var x1 = double.PositiveInfinity;
		var y1 = double.PositiveInfinity;
		var x2 = double.NegativeInfinity;
		var y2 = double.NegativeInfinity;
		foreach (var corner in (ReadOnlySpan<(double X, double Y)>)[(box.X, box.Y), (box.Right, box.Y), (box.X, box.Bottom), (box.Right, box.Bottom)])
		{
			var px = corner.X;
			var py = corner.Y;
			var x = cx + ((px - cx) * cos) - ((py - cy) * sin);
			var y = cy + ((px - cx) * sin) + ((py - cy) * cos);
			(x1, y1, x2, y2) = (Math.Min(x1, x), Math.Min(y1, y), Math.Max(x2, x), Math.Max(y2, y));
		}

		return ArchitectureBox.FromEdges(x1, y1, x2, y2);
	}

	private static double Finite(double value) => double.IsNaN(value) ? 0 : value;

	private static string N(double value) => JsNumber.ToString(value);

	internal static string? ThemeString(MermaidConfig config, string name) =>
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
}
