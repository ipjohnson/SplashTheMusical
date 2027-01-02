// Upstream: packages/mermaid/src/diagrams/wardley/wardleyRenderer.ts
using InauguralSwim;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Parsing;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Wardley;

/// <summary>
/// <c>draw</c> in <c>wardleyRenderer.ts</c>: the map's background, title, axes, stages and grid, then the pipelines, links,
/// trends, nodes, annotations, notes, accelerators and deaccelerators of <see cref="WardleyData"/>, each projected from
/// its percentages onto the canvas inside the config's <c>padding</c>. A pipeline moves its parent's square to the
/// middle of the pipeline's box, and the links, trends and nodes drawn after it read the moved position.
/// </summary>
/// <remarks>
/// The colours are <c>getTheme</c>'s: the theme's <c>wardley</c> variables, else the fallbacks <c>draw</c> names.
/// mermaid.js's <c>styles.ts</c> rules reach nothing, because <c>draw</c> removes every child of the SVG, the stylesheet
/// included, before it draws. A text is the db's with its entity codes decoded, as the browser shows the SVG mermaid.js
/// writes, and the title is the db's sanitized one. The annotations box is as wide as its longest line's advance, which
/// <c>getComputedTextLength</c> gives, and its height takes half of a line's box, the font's ascent and descent each
/// rounded to whole pixels as Chromium's <c>getBBox</c> rounds them.
/// </remarks>
internal static class WardleyLayoutStep
{
	private static readonly string[] DefaultStages = BuildDefaultStages();

	private static string[] BuildDefaultStages() => ["Genesis", "Custom Built", "Product", "Commodity"];

	public static WardleyLayout Run(WardleyDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var config = context.Config;
		var c = config.WardleyBeta;
		var padding = c.Padding ?? 48;
		var nodeRadius = c.NodeRadius ?? 6;
		var nodeLabelOffset = c.NodeLabelOffset ?? 8;
		var axisFontSize = c.AxisFontSize ?? 12;
		var labelFontSize = c.LabelFontSize ?? 10;
		var theme = new Theme(config.ThemeVariables);
		var squareSize = nodeRadius * 1.6;
		var data = WardleyData.Build(document);
		var title = context.OwnTitle(!string.IsNullOrEmpty(document.DiagramTitle) ? document.DiagramTitle : document.Title);
		var width = data.Size?.Width ?? c.Width ?? 900;
		var height = data.Size?.Height ?? c.Height ?? 600;
		var root = new WardleyGroup("wardley-map");
		var chartWidth = width - (padding * 2);
		var chartHeight = height - (padding * 2);
		if (!string.IsNullOrEmpty(title))
		{
			root.Children.Add(new WardleyText("wardley-title", width / 2, padding / 2, EntityCodes.Decode(FlowchartLabels.Sanitized(title)), theme.AxisTextColor, axisFontSize * 1.05)
			{
				FontWeight = "bold",
				Anchor = "middle",
				Baseline = "middle",
			});
		}

		double ProjectX(double value) => padding + (value / 100 * chartWidth);
		double ProjectY(double value) => height - padding - (value / 100 * chartHeight);

		var axes = new WardleyGroup("wardley-axes");
		root.Children.Add(axes);
		axes.Children.Add(new WardleyLine(null, padding, height - padding, width - padding, height - padding, theme.AxisColor, 1));
		axes.Children.Add(new WardleyLine(null, padding, padding, padding, height - padding, theme.AxisColor, 1));
		axes.Children.Add(new WardleyText("wardley-axis-label wardley-axis-label-x", padding + (chartWidth / 2), height - (padding / 4), "Evolution", theme.AxisTextColor, axisFontSize)
		{
			FontWeight = "bold",
			Anchor = "middle",
		});
		axes.Children.Add(new WardleyText("wardley-axis-label wardley-axis-label-y", padding / 3, padding + (chartHeight / 2), "Visibility", theme.AxisTextColor, axisFontSize)
		{
			FontWeight = "bold",
			Anchor = "middle",
			Rotation = (-90, padding / 3, padding + (chartHeight / 2)),
		});

		AddStages(root, data, theme, padding, chartWidth, height, axisFontSize);
		if (c.ShowGrid ?? false)
		{
			var grid = new WardleyGroup("wardley-grid");
			root.Children.Add(grid);
			for (var i = 1; i < 4; i++)
			{
				var ratio = i / 4.0;
				var x = padding + (chartWidth * ratio);
				grid.Children.Add(new WardleyLine(null, x, padding, x, height - padding, theme.GridColor, 0) { DashArray = "2 6" });
				var y = height - padding - (chartHeight * ratio);
				grid.Children.Add(new WardleyLine(null, padding, y, width - padding, y, theme.GridColor, 0) { DashArray = "2 6" });
			}
		}

		var nodes = new Dictionary<string, WardleyData.Node>(StringComparer.Ordinal);
		var positions = new Dictionary<string, Position>(StringComparer.Ordinal);
		foreach (var node in data.Nodes)
		{
			nodes[node.Id] = node;
			positions[node.Id] = new Position(ProjectX(node.X), ProjectY(node.Y));
		}

		if (data.Pipelines.Count > 0)
		{
			AddPipelines(root, data, nodes, positions, theme, nodeRadius, squareSize, context);
		}

		AddLinks(root, data, nodes, positions, theme, nodeRadius, squareSize, labelFontSize, context);

		var trends = new WardleyGroup("wardley-trends");
		root.Children.Add(trends);
		foreach (var trend in data.Trends)
		{
			if (!positions.TryGetValue(trend.NodeId, out var origin))
			{
				continue;
			}

			var targetX = ProjectX(trend.TargetX);
			var targetY = ProjectY(trend.TargetY);
			var dx = targetX - origin.X;
			var dy = targetY - origin.Y;
			var distance = Math.Sqrt((dx * dx) + (dy * dy));
			var shortenBy = nodeRadius + 2;
			var x2 = distance > shortenBy ? targetX - (dx / distance * shortenBy) : targetX;
			var y2 = distance > shortenBy ? targetY - (dy / distance * shortenBy) : targetY;
			trends.Children.Add(new WardleyLine("wardley-trend", origin.X, origin.Y, x2, y2, theme.EvolutionStroke, 1)
			{
				Owner = WardleyAnimation.EvolveId(trend.NodeId),
				DashArray = "4 4",
				MarkerEnd = WardleyMarker.Trend,
			});
		}

		var nodesGroup = new WardleyGroup("wardley-nodes");
		root.Children.Add(nodesGroup);
		foreach (var node in data.Nodes)
		{
			context.Checkpoint.Check();
			var group = Node(node, positions[node.Id], theme, nodeRadius, nodeLabelOffset, labelFontSize, squareSize);
			var (extent, mark) = Boxes(group, context.TextMeasurer, FontFamily(config));
			group.Extent = extent;
			group.Mark = mark;
			nodesGroup.Children.Add(group);
		}

		if (data.Annotations.Count > 0)
		{
			AddAnnotations(root, data, theme, padding, width, height, ProjectX, ProjectY, context);
		}

		if (data.Notes.Count > 0)
		{
			var notes = new WardleyGroup("wardley-notes");
			root.Children.Add(notes);
			foreach (var note in data.Notes)
			{
				notes.Children.Add(new WardleyText(null, ProjectX(note.X), ProjectY(note.Y), EntityCodes.Decode(note.Text), theme.AxisTextColor, 11)
				{
					Anchor = "start",
					FontWeight = "bold",
				});
			}
		}

		AddForces(root, "wardley-accelerators", data.Accelerators, theme, ProjectX, ProjectY, left: false);
		AddForces(root, "wardley-deaccelerators", data.Deaccelerators, theme, ProjectX, ProjectY, left: true);

		// The title stands in the upper half of the padding, which the map does without when the frame has the title. What the
		// map draws there stays.
		var top = context.TitleInFrame ? Math.Max(0, Math.Min(padding / 2, Top(root, context.TextMeasurer, FontFamily(config)))) : 0;
		root.Children.Insert(0, new WardleyRect("wardley-background", null, top > 0 ? top : null, width, height - top, theme.BackgroundColor));
		return new WardleyLayout(top, width, height, c.UseMaxWidth ?? true, root, theme.EvolutionStroke, theme.LinkStroke);
	}

	/// <summary>The top of the highest shape or text of the map, or infinity for a map without one.</summary>
	private static double Top(WardleyGroup map, ITextMeasurer measurer, string family)
	{
		var top = double.PositiveInfinity;
		foreach (var shape in WardleyAnimation.Shapes(map))
		{
			var y = shape switch
			{
				WardleyCircle circle => circle.Cy - circle.R - (circle.StrokeWidth / 2),
				WardleyRect rect => (rect.Y ?? 0) - ((rect.StrokeWidth ?? 0) / 2),

				// An arrow's head is six wide.
				WardleyLine line => Math.Min(line.Y1, line.Y2) - (line.MarkerStart == WardleyMarker.None && line.MarkerEnd == WardleyMarker.None ? line.StrokeWidth / 2 : 3),
				WardleyArrowPath arrow => Top(arrow),
				WardleyText text => Top(text, measurer, family),
				_ => double.PositiveInfinity,
			};

			// The line of a link whose ends share a place has no coordinates, and draws nothing.
			if (!double.IsNaN(y))
			{
				top = Math.Min(top, y);
			}
		}

		return top;
	}

	private static double Top(WardleyArrowPath arrow)
	{
		var top = double.PositiveInfinity;
		foreach (var (_, y) in arrow.Points)
		{
			top = Math.Min(top, y);
		}

		// The stroke is one wide, and its corners are sharp.
		return top - 2;
	}

	/// <summary>The top of a text from its ascent, which the baselines <c>middle</c> and <c>central</c> only bring lower, at the angle it is turned by.</summary>
	private static double Top(WardleyText text, ITextMeasurer measurer, string family)
	{
		var metrics = measurer.Measure(Collapse(text.Text), new FontSpec(family, text.FontSize, text.FontWeight == "bold" ? 700 : 400));
		var ascent = Math.Ceiling(metrics.Ascent);

		// The label of a link whose ends share a place has no coordinates, and is drawn at the origin.
		var y = double.IsFinite(text.Y) ? text.Y : 0;
		if (text.Rotation is not { } rotation || !double.IsFinite(rotation.Angle) || !double.IsFinite(rotation.Y))
		{
			return y - ascent;
		}

		// A turned text has the anchor middle, and is turned about it by no more than a quarter.
		var angle = rotation.Angle * Math.PI / 180;
		return y - (metrics.Width / 2 * Math.Abs(JsMath.Sin(angle))) - (ascent * JsMath.Cos(angle));
	}

	/// <summary>
	/// The stage labels and the dashed lines between them: the document's stages with their boundaries when every stage
	/// has one, else <see cref="DefaultStages"/> or the document's stages spread evenly.
	/// </summary>
	private static void AddStages(WardleyGroup root, WardleyData data, Theme theme, double padding, double chartWidth, double height, double axisFontSize)
	{
		IReadOnlyList<string> stages = data.Stages.Count > 0 ? data.Stages : DefaultStages;
		var group = new WardleyGroup("wardley-stages");
		root.Children.Add(group);
		var custom = data.Stages.Count > 0 && data.StageBoundaries.Count == stages.Count;
		var previous = 0.0;
		var stageWidth = 1.0 / stages.Count;
		for (var index = 0; index < stages.Count; index++)
		{
			double start, end;
			if (custom)
			{
				start = previous;
				end = data.StageBoundaries[index];
				previous = end;
			}
			else
			{
				start = index * stageWidth;
				end = (index + 1) * stageWidth;
			}

			var startX = padding + (start * chartWidth);
			var endX = padding + (end * chartWidth);
			if (index > 0)
			{
				group.Children.Add(new WardleyLine(null, startX, padding, startX, height - padding, "#000", 1) { DashArray = "5 5", Opacity = 0.8 });
			}

			group.Children.Add(new WardleyText("wardley-stage-label", (startX + endX) / 2, height - (padding / 1.5), EntityCodes.Decode(stages[index]), theme.AxisTextColor, axisFontSize - 2)
			{
				Anchor = "middle",
			});
		}
	}

	/// <summary>
	/// Each pipeline's dotted links between its components in the order of their evolution and its box around them, which
	/// moves the parent's square to the box's top, two thirds of it outside.
	/// </summary>
	private static void AddPipelines(
		WardleyGroup root,
		WardleyData data,
		Dictionary<string, WardleyData.Node> nodes,
		Dictionary<string, Position> positions,
		Theme theme,
		double nodeRadius,
		double squareSize,
		DiagramRenderContext context)
	{
		var boxes = new WardleyGroup("wardley-pipelines");
		var links = new WardleyGroup("wardley-pipeline-links");
		root.Children.Add(boxes);
		root.Children.Add(links);
		foreach (var pipeline in data.Pipelines)
		{
			context.Checkpoint.Check();
			if (pipeline.ComponentIds.Count == 0)
			{
				continue;
			}

			var placed = new List<string>(pipeline.ComponentIds.Count);
			foreach (var id in pipeline.ComponentIds)
			{
				if (positions.ContainsKey(id) && nodes.ContainsKey(id))
				{
					placed.Add(id);
				}
			}

			var sorted = SortedBy(placed, id => nodes[id].X);
			for (var i = 0; i < sorted.Count - 1; i++)
			{
				var current = positions[sorted[i]];
				var next = positions[sorted[i + 1]];
				links.Children.Add(new WardleyLine("wardley-pipeline-evolution-link", current.X, current.Y, next.X, next.Y, theme.LinkStroke, 1) { DashArray = "4 4" });
			}

			var minX = double.PositiveInfinity;
			var maxX = double.NegativeInfinity;
			var y = 0.0;
			foreach (var id in pipeline.ComponentIds)
			{
				if (positions.TryGetValue(id, out var position))
				{
					minX = Math.Min(minX, position.X);
					maxX = Math.Max(maxX, position.X);
					y = position.Y;
				}
			}

			if (double.IsPositiveInfinity(minX) || double.IsNegativeInfinity(maxX))
			{
				continue;
			}

			const double Padding = 15;
			var boxHeight = nodeRadius * 4;
			var boxTop = y - (boxHeight / 2);
			if (positions.TryGetValue(pipeline.NodeId, out var parent))
			{
				parent.X = (minX + maxX) / 2;
				parent.Y = boxTop - (squareSize / 6);
			}

			boxes.Children.Add(new WardleyRect("wardley-pipeline-box", minX - Padding, boxTop, maxX - minX + (Padding * 2), boxHeight, "none")
			{
				Stroke = theme.AxisColor,
				StrokeWidth = 1.5,
				Radius = 4,
			});
		}
	}

	/// <summary>
	/// The links whose ends both have a position, except a pipeline component's link to its pipeline's parent, each from
	/// the edge of one node to the edge of the other, then the labels of those with a label, beside the middle of the
	/// line and turned along it.
	/// </summary>
	private static void AddLinks(
		WardleyGroup root,
		WardleyData data,
		Dictionary<string, WardleyData.Node> nodes,
		Dictionary<string, Position> positions,
		Theme theme,
		double nodeRadius,
		double squareSize,
		double labelFontSize,
		DiagramRenderContext context)
	{
		var group = new WardleyGroup("wardley-links");
		root.Children.Add(group);
		var valid = DrawnLinks(data);
		double Radius(string id) => nodes[id].IsPipelineParent ? squareSize / Math.Sqrt(2) : nodeRadius;
		for (var index = 0; index < valid.Count; index++)
		{
			var link = valid[index];
			context.Checkpoint.Check();
			var source = positions[link.Source];
			var target = positions[link.Target];
			var dx = target.X - source.X;
			var dy = target.Y - source.Y;
			var distance = Math.Sqrt((dx * dx) + (dy * dy));
			var sourceRadius = Radius(link.Source);
			var targetRadius = Radius(link.Target);
			var backX = source.X - target.X;
			var backY = source.Y - target.Y;
			var backDistance = Math.Sqrt((backX * backX) + (backY * backY));
			var forward = link.Flow is WardleyFlow.Forward or WardleyFlow.Both;
			var backward = link.Flow is WardleyFlow.Backward or WardleyFlow.Both;
			group.Children.Add(new WardleyLine(
				link.Dashed ? "wardley-link wardley-link--dashed" : "wardley-link",
				source.X + (dx / distance * sourceRadius),
				source.Y + (dy / distance * sourceRadius),
				target.X + (backX / backDistance * targetRadius),
				target.Y + (backY / backDistance * targetRadius),
				theme.LinkStroke,
				1)
			{
				Owner = WardleyAnimation.LinkId(index + 1),
				DashArray = link.Dashed ? "6 6" : null,
				MarkerEnd = forward ? WardleyMarker.LinkEnd : WardleyMarker.None,
				MarkerStart = backward ? WardleyMarker.LinkStart : WardleyMarker.None,
			});
		}

		const double Offset = 8;
		for (var index = 0; index < valid.Count; index++)
		{
			var link = valid[index];
			if (string.IsNullOrEmpty(link.Label))
			{
				continue;
			}

			var source = positions[link.Source];
			var target = positions[link.Target];
			var midX = (source.X + target.X) / 2;
			var midY = (source.Y + target.Y) / 2;
			var dx = target.X - source.X;
			var dy = target.Y - source.Y;
			var distance = Math.Sqrt((dx * dx) + (dy * dy));
			var labelX = midX + (dy / distance * Offset);
			var labelY = midY + (-dx / distance * Offset);
			var angle = JsMath.Atan2(dy, dx) * 180 / Math.PI;
			if (angle > 90 || angle < -90)
			{
				angle += 180;
			}

			group.Children.Add(new WardleyText("wardley-link-label", labelX, labelY, EntityCodes.Decode(link.Label), theme.AxisTextColor, labelFontSize)
			{
				Owner = WardleyAnimation.LinkId(index + 1),
				Anchor = "middle",
				Baseline = "middle",
				Rotation = (angle, labelX, labelY),
			});
		}
	}

	/// <summary>
	/// A node's group: its sourcing overlay, its circle unless it is an anchor, a pipeline's parent or bought from the
	/// market, the market's triangle of dots, a pipeline parent's square, the inertia bar and the label.
	/// </summary>
	private static WardleyGroup Node(WardleyData.Node node, Position position, Theme theme, double nodeRadius, double nodeLabelOffset, double labelFontSize, double squareSize)
	{
		var group = new WardleyGroup("wardley-node wardley-node--" + node.ClassName, node.Id) { Owner = node.Id };
		var (x, y) = (position.X, position.Y);
		var anchor = node.ClassName == "anchor";
		switch (node.SourceStrategy)
		{
			case WardleyStrategy.Outsource:
				group.Children.Add(new WardleyCircle("wardley-outsource-overlay", x, y, nodeRadius * 2, "#666", theme.ComponentStroke, 1));
				break;
			case WardleyStrategy.Buy:
				group.Children.Add(new WardleyCircle("wardley-buy-overlay", x, y, nodeRadius * 2, "#ccc", theme.ComponentStroke, 1));
				break;
			case WardleyStrategy.Build:
				group.Children.Add(new WardleyCircle("wardley-build-overlay", x, y, nodeRadius * 2, "#eee", "#000", 1));
				break;
			case WardleyStrategy.Market:
				group.Children.Add(new WardleyCircle("wardley-market-overlay", x, y, nodeRadius * 2, "white", theme.ComponentStroke, 1));
				break;
		}

		if (!node.IsPipelineParent && node.SourceStrategy.GetValueOrDefault() != WardleyStrategy.Market && !anchor)
		{
			group.Children.Add(new WardleyCircle(null, x, y, nodeRadius, theme.ComponentFill, theme.ComponentStroke, 1));
		}

		if (node.SourceStrategy.GetValueOrDefault() == WardleyStrategy.Market)
		{
			var triangleRadius = nodeRadius * 1.2;
			var across = triangleRadius * JsMath.Cos(Math.PI / 6);
			var down = triangleRadius * JsMath.Sin(Math.PI / 6);
			(double X, double Y) top = (x, y - triangleRadius), left = (x - across, y + down), right = (x + across, y + down);
			group.Children.Add(new WardleyLine("wardley-market-line", top.X, top.Y, left.X, left.Y, theme.ComponentStroke, 1));
			group.Children.Add(new WardleyLine("wardley-market-line", left.X, left.Y, right.X, right.Y, theme.ComponentStroke, 1));
			group.Children.Add(new WardleyLine("wardley-market-line", right.X, right.Y, top.X, top.Y, theme.ComponentStroke, 1));
			foreach (var dot in (ReadOnlySpan<(double X, double Y)>)[top, left, right])
			{
				group.Children.Add(new WardleyCircle("wardley-market-dot", dot.X, dot.Y, nodeRadius * 0.7, "white", theme.ComponentStroke, 2));
			}
		}

		if (node.IsPipelineParent)
		{
			group.Children.Add(new WardleyRect(null, x - (squareSize / 2), y - (squareSize / 2), squareSize, squareSize, theme.ComponentFill)
			{
				Stroke = theme.ComponentStroke,
				StrokeWidth = 1,
			});
		}

		if (node.Inertia ?? false)
		{
			var offset = node.IsPipelineParent ? (squareSize / 2) + 15 : nodeRadius + 15;
			if (node.SourceStrategy is not null)
			{
				offset += nodeRadius + 10;
			}

			var lineHeight = node.IsPipelineParent ? squareSize : nodeRadius * 2;
			group.Children.Add(new WardleyLine("wardley-inertia", x + offset, y - (lineHeight / 2), x + offset, y + (lineHeight / 2), theme.ComponentStroke, 6));
		}

		double labelX, labelY;
		if (anchor)
		{
			labelX = node.LabelOffsetX is { } ax ? x + ax : x;
			labelY = node.LabelOffsetY is { } ay ? y + ay : y - 3;
		}
		else
		{
			var defaultX = nodeLabelOffset + (node.SourceStrategy is not null && node.LabelOffsetX is null ? 10 : 0);
			var defaultY = -nodeLabelOffset - (node.SourceStrategy is not null && node.LabelOffsetY is null ? 10 : 0);
			labelX = x + (node.LabelOffsetX ?? defaultX);
			labelY = y + (node.LabelOffsetY ?? defaultY);
		}

		group.Children.Add(new WardleyText("wardley-node-label", labelX, labelY, EntityCodes.Decode(node.Label), anchor ? "#000" : theme.ComponentLabelColor, labelFontSize)
		{
			FontWeight = anchor ? "bold" : "normal",
			Anchor = anchor ? "middle" : "start",
			Baseline = anchor ? "middle" : "auto",
		});
		return group;
	}

	/// <summary>
	/// The numbered circle of each annotation, and with an <c>annotations</c> position the box that lists the annotations
	/// with a text in the order of their numbers, kept inside the chart.
	/// </summary>
	private static void AddAnnotations(
		WardleyGroup root,
		WardleyData data,
		Theme theme,
		double mapPadding,
		double width,
		double height,
		Func<double, double> projectX,
		Func<double, double> projectY,
		DiagramRenderContext context)
	{
		var group = new WardleyGroup("wardley-annotations");
		root.Children.Add(group);
		foreach (var annotation in data.Annotations)
		{
			var mark = new WardleyGroup("wardley-annotation");
			var x = projectX(annotation.X);
			var y = projectY(annotation.Y);
			mark.Children.Add(new WardleyCircle(null, x, y, 10, "white", theme.AxisColor, 1.5));
			mark.Children.Add(new WardleyText(null, x, y, JsNumber.ToString(annotation.Number), theme.AxisTextColor, 10)
			{
				Anchor = "middle",
				Baseline = "central",
				FontWeight = "bold",
			});
			group.Children.Add(mark);
		}

		if (data.AnnotationsBox is not { } at)
		{
			return;
		}

		const double Padding = 10;
		const double LineHeight = 16;
		const double FontSize = 11;
		var box = new WardleyGroup("wardley-annotations-box");
		group.Children.Add(box);
		var written = data.Annotations.FindAll(annotation => annotation.Text.Length > 0);
		var lines = new List<string>(written.Count);
		foreach (var annotation in SortedBy(written, annotation => annotation.Number))
		{
			lines.Add(JsNumber.ToString(annotation.Number) + ". " + EntityCodes.Decode(annotation.Text));
		}
		if (lines.Count == 0)
		{
			return;
		}

		var font = new FontSpec(FontFamily(context.Config), FontSize);
		var maxWidth = 0.0;
		var maxHeight = 0.0;
		foreach (var line in lines)
		{
			var metrics = context.TextMeasurer.Measure(Collapse(line), font);
			maxWidth = Math.Max(maxWidth, metrics.Width);
			maxHeight = Math.Max(maxHeight, JsMath.Round(metrics.Ascent) + JsMath.Round(metrics.Descent));
		}

		var boxWidth = maxWidth + (Padding * 2) + 105;
		var boxHeight = (lines.Count * LineHeight) + (Padding * 2) + (maxHeight / 2);
		var boxX = Math.Max(mapPadding, Math.Min(projectX(at.X), width - mapPadding - boxWidth));
		var boxY = Math.Max(mapPadding, Math.Min(projectY(at.Y), height - mapPadding - boxHeight));
		box.Children.Add(new WardleyRect(null, boxX, boxY, boxWidth, boxHeight, "white")
		{
			Stroke = theme.AxisColor,
			StrokeWidth = 1.5,
			Radius = 4,
		});
		for (var i = 0; i < lines.Count; i++)
		{
			box.Children.Add(new WardleyText(null, boxX + Padding, boxY + Padding + ((i + 1) * LineHeight), lines[i], theme.AxisTextColor, FontSize)
			{
				Anchor = "start",
				Baseline = "middle",
			});
		}
	}

	/// <summary>The accelerators' arrows pointing right, or the deaccelerators' pointing left, each with its name below.</summary>
	private static void AddForces(
		WardleyGroup root,
		string cls,
		List<WardleyData.Mark> forces,
		Theme theme,
		Func<double, double> projectX,
		Func<double, double> projectY,
		bool left)
	{
		if (forces.Count == 0)
		{
			return;
		}

		const double ArrowWidth = 60;
		const double ArrowHeight = 30;
		const double ArrowHeadWidth = 20;
		var group = new WardleyGroup(cls);
		root.Children.Add(group);
		foreach (var force in forces)
		{
			var x = projectX(force.X);
			var y = projectY(force.Y);
			(double X, double Y)[] points = left
				?
				[
					(x + ArrowWidth, y - (ArrowHeight / 2)),
					(x + ArrowHeadWidth, y - (ArrowHeight / 2)),
					(x + ArrowHeadWidth, y - (ArrowHeight / 2) - 8),
					(x, y),
					(x + ArrowHeadWidth, y + (ArrowHeight / 2) + 8),
					(x + ArrowHeadWidth, y + (ArrowHeight / 2)),
					(x + ArrowWidth, y + (ArrowHeight / 2)),
				]
				:
				[
					(x, y - (ArrowHeight / 2)),
					(x + ArrowWidth - ArrowHeadWidth, y - (ArrowHeight / 2)),
					(x + ArrowWidth - ArrowHeadWidth, y - (ArrowHeight / 2) - 8),
					(x + ArrowWidth, y),
					(x + ArrowWidth - ArrowHeadWidth, y + (ArrowHeight / 2) + 8),
					(x + ArrowWidth - ArrowHeadWidth, y + (ArrowHeight / 2)),
					(x, y + (ArrowHeight / 2)),
				];
			group.Children.Add(new WardleyArrowPath(points, "white", theme.ComponentStroke));
			group.Children.Add(new WardleyText(null, x + (ArrowWidth / 2), y + (ArrowHeight / 2) + 15, EntityCodes.Decode(force.Text), theme.AxisTextColor, 10)
			{
				Anchor = "middle",
				FontWeight = "bold",
			});
		}
	}

	/// <summary>
	/// The links <see cref="AddLinks"/> draws: those whose ends are both nodes, except a pipeline component's link to its
	/// pipeline's parent.
	/// </summary>
	internal static List<WardleyData.Link> DrawnLinks(WardleyData data)
	{
		var ids = new HashSet<string>(StringComparer.Ordinal);
		foreach (var node in data.Nodes)
		{
			ids.Add(node.Id);
		}

		var pipelines = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
		foreach (var pipeline in data.Pipelines)
		{
			pipelines[pipeline.NodeId] = new HashSet<string>(pipeline.ComponentIds, StringComparer.Ordinal);
		}

		return data.Links.FindAll(link => ids.Contains(link.Source) && ids.Contains(link.Target)
			&& !(pipelines.TryGetValue(link.Target, out var members) && members.Contains(link.Source)));
	}

	/// <summary>The items in the order of their keys, and in their own order where the keys tie.</summary>
	private static List<T> SortedBy<T>(List<T> items, Func<T, double> key)
	{
		var keys = new double[items.Count];
		var order = new int[items.Count];
		for (var i = 0; i < items.Count; i++)
		{
			keys[i] = key(items[i]);
			order[i] = i;
		}

		Array.Sort(order, (a, b) =>
		{
			var byKey = keys[a].CompareTo(keys[b]);
			return byKey != 0 ? byKey : a.CompareTo(b);
		});
		var sorted = new List<T>(items.Count);
		foreach (var i in order)
		{
			sorted.Add(items[i]);
		}

		return sorted;
	}

	/// <summary>
	/// The box of a node's shapes and label, and the box of its mark: its circles and square, or its label when it has
	/// neither. A text's box is its measured width placed by its anchor, from its ascent above its baseline to its
	/// descent below it, or centred on its y with <c>middle</c>.
	/// </summary>
	private static (Rendering.Shapes.ShapeBounds Extent, Rendering.Shapes.ShapeBounds Mark) Boxes(WardleyGroup group, ITextMeasurer measurer, string family)
	{
		var mark = Rendering.Shapes.ShapeBounds.None;
		var label = Rendering.Shapes.ShapeBounds.None;
		var rest = Rendering.Shapes.ShapeBounds.None;
		foreach (var shape in group.Children)
		{
			switch (shape)
			{
				case WardleyCircle circle:
					mark = mark.Union(new(circle.Cx - circle.R, circle.Cy - circle.R, circle.Cx + circle.R, circle.Cy + circle.R));
					break;
				case WardleyRect rect:
					if (rect.X.HasValue && rect.Y.HasValue)
					{
						var x = rect.X.Value;
						var y = rect.Y.Value;
						mark = mark.Union(new(x, y, x + rect.Width, y + rect.Height));
					}

					break;
				case WardleyLine { Class: "wardley-inertia" } inertia:
					rest = rest.Union(Box(inertia));
					break;
				case WardleyLine line:
					mark = mark.Union(Box(line));
					break;
				case WardleyText text:
					var metrics = measurer.Measure(text.Text, new FontSpec(family, text.FontSize, text.FontWeight == "bold" ? 700 : 400));
					var left = text.Anchor == "middle" ? text.X - (metrics.Width / 2) : text.X;
					var (top, bottom) = text.Baseline == "middle"
						? (text.Y - ((metrics.Ascent + metrics.Descent) / 2), text.Y + ((metrics.Ascent + metrics.Descent) / 2))
						: (text.Y - metrics.Ascent, text.Y + metrics.Descent);
					label = label.Union(new(left, top, left + metrics.Width, bottom));
					break;
			}
		}

		return (mark.Union(label).Union(rest), mark.IsEmpty ? label : mark);

		static Rendering.Shapes.ShapeBounds Box(WardleyLine line) =>
			new(Math.Min(line.X1, line.X2), Math.Min(line.Y1, line.Y2), Math.Max(line.X1, line.X2), Math.Max(line.Y1, line.Y2));
	}

	/// <summary>The theme's <c>fontFamily</c>, or the config's.</summary>
	private static string FontFamily(MermaidConfig config)
	{
		var variables = config.ThemeVariables;
		var value = variables is { Kind: MermaidValueKind.Mapping } ? variables["fontFamily"] : null;
		return (value is { Kind: MermaidValueKind.String } font ? font.String : config.FontFamily ?? "").TrimEnd(';');
	}

	/// <summary>The text an SVG <c>text</c> draws: runs of white space as one space, with none at the ends.</summary>
	private static string Collapse(string text) => string.Join(' ', text.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries));

	/// <summary>A node's place on the canvas, which a pipeline moves.</summary>
	private sealed class Position(double x, double y)
	{
		public double X { get; set; } = x;

		public double Y { get; set; } = y;
	}

	/// <summary><c>getTheme</c>: each colour from the theme's <c>wardley</c> variables, else its fallback.</summary>
	private sealed class Theme(MermaidValue? variables)
	{
		private readonly MermaidValue? _wardley = Member(variables, "wardley");

		public string? BackgroundColor => Get("backgroundColor") ?? Text(Member(variables, "background")) ?? "#fff";

		public string? AxisColor => Get("axisColor") ?? "#000";

		public string? AxisTextColor => Get("axisTextColor") ?? Text(Member(variables, "primaryTextColor")) ?? "#222";

		public string? GridColor => Get("gridColor") ?? "rgba(100, 100, 100, 0.2)";

		public string? ComponentFill => Get("componentFill") ?? "#fff";

		public string? ComponentStroke => Get("componentStroke") ?? "#000";

		public string? ComponentLabelColor => Get("componentLabelColor") ?? Text(Member(variables, "primaryTextColor")) ?? "#222";

		public string? LinkStroke => Get("linkStroke") ?? "#000";

		public string? EvolutionStroke => Get("evolutionStroke") ?? "#dc3545";

		private string? Get(string name) => Text(Member(_wardley, name));

		private static MermaidValue? Member(MermaidValue? value, string name) => value is { Kind: MermaidValueKind.Mapping } ? value[name] : null;

		private static string? Text(MermaidValue? value) =>
			value is null ? null : value.Kind switch
			{
				MermaidValueKind.String => value.String,
				MermaidValueKind.Number => JsNumber.ToString(value.Number),
				_ => null,
			};
	}
}
