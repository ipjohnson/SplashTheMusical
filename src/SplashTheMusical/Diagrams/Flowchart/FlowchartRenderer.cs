using System.Collections.Immutable;
using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Layout.Markers;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// Writes a <see cref="FlowchartLayout"/> as mermaid.js's dagre renderer builds its DOM: the edge markers, then a
/// <c>g.root</c> of <c>g.clusters</c>, <c>g.edgePaths</c>, <c>g.edgeLabels</c> and <c>g.nodes</c>, with an extracted
/// subgraph's <c>g.root</c> inside <c>g.nodes</c>. Labels are SVG text, a <c>tspan</c> per run of each line, where
/// mermaid.js draws HTML labels in a <c>foreignObject</c>, which <see cref="SvgWriter"/> does not write.
/// </summary>
/// <remarks>
/// The elements carry mermaid.js's classes and ids, and the flowchart stylesheet paints them. Each is also painted with
/// presentation attributes from the theme, which the stylesheet overrides. A styled element also carries the class of its
/// <see cref="FlowchartLayout.ElementRules"/>, which stand in for the <c>style</c> attributes mermaid.js writes.
/// </remarks>
internal static class FlowchartRenderer
{
	public static void Render(FlowchartLayout layout, SvgWriter svg, string svgId, Checkpoint checkpoint, FlowchartPictures? pictures = null, MermaidStyles? styles = null) =>
		Render(layout.Root, layout.Title, layout.Style, svg, svgId, checkpoint, pictures, styles);

	/// <summary>
	/// Writes the drawing of mermaid.js's dagre renderer for any diagram type it draws, such as a state diagram. The
	/// checkpoint is checked before each cluster, edge, edge label and node.
	/// </summary>
	/// <param name="styles">The styles of the render, which keep its markers, or <c>null</c> to write them.</param>
	/// <param name="animation">
	/// The animation of the stylesheet output, whose classes go on a group around each part of an animated node,
	/// subgraph and edge, or <c>null</c>.
	/// </param>
	/// <param name="states">
	/// The state actions' drawings, which follow each edge's path and, in a <c>g.stm-states</c> after the nodes of a
	/// root, its nodes, or <c>null</c>.
	/// </param>
	/// <param name="messages">
	/// The travels' drawings, trails and streams, which follow each edge's path, and their tokens, in a
	/// <c>g.stm-tokens</c> after the nodes and states of a root, or <c>null</c>.
	/// </param>
	public static void Render(
		FlowchartDrawing root,
		FlowchartTitle? title,
		FlowchartStyle style,
		SvgWriter svg,
		string svgId,
		Checkpoint checkpoint,
		FlowchartPictures? pictures = null,
		MermaidStyles? styles = null,
		AnimationStylesheet? animation = null,
		StateDrawing? states = null,
		MessageDrawing? messages = null)
	{
		svg.StartElement("g");
		WriteMarkers(svg, svgId, style, ColoredMarkers(root), styles);
		WriteRoot(svg, root, svgId, style, pictures, checkpoint, animation, states, messages);
		svg.EndElement();
		WriteLookDefs(svg, svgId, style, styles);
		if (style.Sheen is { } sheen)
		{
			FlowchartEffects.WriteSheenGradient(svg, svgId, sheen);
		}

		if (title is not null)
		{
			svg.StartElement("text");
			svg.WriteAttribute("text-anchor", "middle");
			svg.WriteAttribute("x", title.X);
			svg.WriteAttribute("y", title.Y);
			svg.WriteAttribute("class", title.Class);
			Paint(svg, "fill", style.TextColor);
			svg.WriteText(title.Text);
			svg.EndElement();
		}
	}

	/// <summary>
	/// <c>insertLookDefs</c>: the drop shadows the looks' rules filter with, and the gradient they stroke with when the
	/// theme's <c>useGradient</c> is on.
	/// </summary>
	/// <param name="styles">The styles of the render, which keep the definitions, or <c>null</c> to write them.</param>
	private static void WriteLookDefs(SvgWriter svg, string svgId, FlowchartStyle style, MermaidStyles? styles)
	{
		if (styles is not null && svg.WritesFragments)
		{
			svg.WriteFragment(styles.LookDefinitions(style, static (writer, style) => WriteLookDefs(writer, CssSelector.SvgId, style)), svgId);
		}
		else
		{
			WriteLookDefs(svg, svgId, style);
		}
	}

	private static void WriteLookDefs(SvgWriter svg, string svgId, FlowchartStyle style)
	{
		var flood = style.Theme is { } theme && theme.Contains("dark", StringComparison.Ordinal) ? "#FFFFFF" : "#000000";
		foreach (var (suffix, size, offset) in new[] { ("-drop-shadow", "130%", 4), ("-drop-shadow-small", "150%", 2) })
		{
			svg.StartElement("defs");
			svg.StartElement("filter");
			svg.WriteAttribute("id", svgId + suffix);
			svg.WriteAttribute("height", size);
			svg.WriteAttribute("width", size);
			svg.StartElement("feDropShadow");
			svg.WriteAttribute("dx", offset);
			svg.WriteAttribute("dy", offset);
			svg.WriteAttribute("stdDeviation", 0);
			svg.WriteAttribute("flood-opacity", "0.06");
			svg.WriteAttribute("flood-color", flood);
			svg.EndElement();
			svg.EndElement();
			svg.EndElement();
		}

		if (style.Gradient is not { } gradient)
		{
			return;
		}

		svg.StartElement("linearGradient");
		svg.WriteAttribute("id", svgId + "-gradient");
		svg.WriteAttribute("gradientUnits", "objectBoundingBox");
		svg.WriteAttribute("x1", "0%");
		svg.WriteAttribute("y1", "0%");
		svg.WriteAttribute("x2", "100%");
		svg.WriteAttribute("y2", "0%");
		foreach (var (offset, color) in new[] { ("0%", gradient.Start), ("100%", gradient.Stop) })
		{
			svg.StartElement("stop");
			svg.WriteAttribute("offset", offset);
			Paint(svg, "stop-color", color);
			svg.WriteAttribute("stop-opacity", 1);
			svg.EndElement();
		}

		svg.EndElement();
	}

	/// <summary>The marker copies the edges' stroke colours need, each once, in the order the edges are drawn.</summary>
	private static List<ColoredMarker> ColoredMarkers(FlowchartDrawing root)
	{
		var markers = new List<ColoredMarker>();
		HashSet<string>? seen = null;
		Walk(root, markers, ref seen);
		return markers;

		static void Walk(FlowchartDrawing drawing, List<ColoredMarker> markers, ref HashSet<string>? seen)
		{
			foreach (var edge in drawing.Edges)
			{
				var colored = edge.ColoredMarkers;
				for (var i = 0; i < colored.Count; i++)
				{
					if ((seen ??= new HashSet<string>(StringComparer.Ordinal)).Add(colored[i].Id))
					{
						markers.Add(colored[i]);
					}
				}
			}

			foreach (var node in drawing.Nodes)
			{
				if (node.Subgraph is { } subgraph)
				{
					Walk(subgraph, markers, ref seen);
				}
			}
		}
	}

	/// <summary>
	/// <c>insertMarkers</c>, then each copy <c>addEdgeMarker</c> appends after the markers: the marker with the copy's id,
	/// whose paths, circles and lines take the colour as their stroke, and as their fill for an arrow type that fills.
	/// </summary>
	/// <param name="styles">The styles of the render, which keep the markers every diagram of them writes, or <c>null</c> to write them.</param>
	private static void WriteMarkers(SvgWriter svg, string svgId, FlowchartStyle style, List<ColoredMarker> colored, MermaidStyles? styles)
	{
		if (styles is not null && svg.WritesFragments)
		{
			svg.WriteFragment(styles.Markers(style, static (writer, style) => WriteSetMarkers(writer, CssSelector.SvgId, style)), svgId);
		}
		else
		{
			WriteSetMarkers(svg, svgId, style);
		}

		if (colored.Count == 0)
		{
			return;
		}

		var definitions = new Dictionary<string, MarkerDefinition>(StringComparer.Ordinal);
		foreach (var marker in SetMarkers(style))
		{
			definitions[EdgeMarkers.Id(svgId, style.DiagramType, marker)] = marker;
		}

		foreach (var copy in colored)
		{
			if (definitions.TryGetValue(copy.BaseId, out var marker))
			{
				WriteMarker(svg, marker, copy.Id, style, copy);
			}
		}
	}

	private static void WriteSetMarkers(SvgWriter svg, string svgId, FlowchartStyle style)
	{
		foreach (var marker in SetMarkers(style))
		{
			WriteMarker(svg, marker, EdgeMarkers.Id(svgId, style.DiagramType, marker), style, null);
		}
	}

	private static List<MarkerDefinition> SetMarkers(FlowchartStyle style)
	{
		var markers = new List<MarkerDefinition>();
		foreach (var name in EdgeMarkers.SetsFor(style.Markers, style.Look == "neo"))
		{
			if (EdgeMarkers.FindSet(name) is { } set)
			{
				foreach (var marker in set.Markers)
				{
					markers.Add(marker);
				}
			}
		}

		return markers;
	}

	private static void WriteMarker(SvgWriter svg, MarkerDefinition marker, string id, FlowchartStyle style, ColoredMarker? color)
	{
		if (marker.InDefs)
		{
			svg.StartElement("defs");
		}

		svg.StartElement("marker");
		svg.WriteAttribute("id", id);
		if (marker.Class is { } cls)
		{
			svg.WriteAttribute("class", cls + " " + style.DiagramType);
		}

		WriteMarkerAttributes(svg, marker.Attributes, style, null);
		foreach (var child in marker.Children)
		{
			WriteMarkerElement(svg, child, style, color);
		}

		svg.EndElement();
		if (marker.InDefs)
		{
			svg.EndElement();
		}
	}

	private static void WriteMarkerElement(SvgWriter svg, MarkerElement element, FlowchartStyle style, ColoredMarker? color)
	{
		if (!SvgValues.WriterElements.Contains(element.Tag))
		{
			return;
		}

		svg.StartElement(element.Tag);
		WriteMarkerAttributes(svg, element.Attributes, style, element.Tag is "path" or "circle" or "line" ? color : null);
		foreach (var child in element.Children)
		{
			WriteMarkerElement(svg, child, style, color);
		}

		svg.EndElement();
	}

	/// <summary>
	/// The marker's inline styles as presentation attributes, then its attributes that no style overrides, then the
	/// colour of a copy, which replaces the stroke and fill attributes but not a style.
	/// </summary>
	private static void WriteMarkerAttributes(SvgWriter svg, ImmutableArray<MarkerAttribute> attributes, FlowchartStyle style, ColoredMarker? color)
	{
		// The styles go first, then the attributes, each name once.
		foreach (var styles in (ReadOnlySpan<bool>)[true, false])
		{
			for (var i = 0; i < attributes.Length; i++)
			{
				var attribute = attributes[i];
				if (attribute.IsStyle != styles
					|| Written(attributes, i, styles)
					|| (!attribute.IsStyle && color is not null && (attribute.Name == "stroke" || (color.Fill && attribute.Name == "fill"))))
				{
					continue;
				}

				var value = attribute.Theme switch
				{
					MarkerThemeValue.MainBackground => style.NodeFill ?? attribute.Value,
					MarkerThemeValue.TransitionColor => style.LineColor ?? attribute.Value,
					MarkerThemeValue.StrokeWidth => style.MarkerStrokeWidth ?? attribute.Value,
					_ => attribute.Value,
				};
				WriteChecked(svg, attribute.Name, value);
			}
		}

		if (color is not null)
		{
			if (!Has(attributes, "stroke", color))
			{
				Paint(svg, "stroke", color.Color);
			}

			if (color.Fill && !Has(attributes, "fill", color))
			{
				Paint(svg, "fill", color.Color);
			}
		}

		// Whether an attribute of the same name was written before the one at index: a style before it, or one of its own
		// kind earlier in the list.
		static bool Written(ImmutableArray<MarkerAttribute> attributes, int index, bool styles)
		{
			var name = attributes[index].Name;
			for (var j = 0; j < attributes.Length; j++)
			{
				var other = attributes[j];
				if (other.Name == name && (styles ? other.IsStyle && j < index : other.IsStyle || j < index))
				{
					return true;
				}
			}

			return false;
		}

		// Whether the loop above wrote the name: a style, or an attribute the colour does not replace.
		static bool Has(ImmutableArray<MarkerAttribute> attributes, string name, ColoredMarker color)
		{
			foreach (var attribute in attributes)
			{
				if (attribute.Name == name && (attribute.IsStyle || !(attribute.Name == "stroke" || (color.Fill && attribute.Name == "fill"))))
				{
					return true;
				}
			}

			return false;
		}
	}

	private static void WriteRoot(SvgWriter svg, FlowchartDrawing drawing, string svgId, FlowchartStyle style, FlowchartPictures? pictures, Checkpoint checkpoint, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", "root");

		svg.StartElement("g");
		svg.WriteAttribute("class", "clusters");
		foreach (var cluster in drawing.Clusters)
		{
			checkpoint.Check();
			svg.BeginLayer(cluster.Id);
			var animated = StartAnimated(svg, animation?.ClassOf(cluster.Id));
			WriteCluster(svg, cluster, svgId, style);
			EndAnimated(svg, animated);
			svg.EndLayer();
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "edgePaths");
		foreach (var edge in drawing.Edges)
		{
			checkpoint.Check();
			var animated = edge.PathData.Length > 0 && StartAnimated(svg, animation?.ClassOf(edge.Id));
			WriteEdge(svg, edge, svgId, style, animated ? animation : null);
			EndAnimated(svg, animated);
			if (states is not null && !edge.Invisible)
			{
				states.WriteLink(svg, edge.Id, edge.PathData, edge.Thick ? 3.5 : 1, edge.Classes.Contains("edge-pattern-dotted", StringComparison.Ordinal) ? "3" : null);
			}

			messages?.WriteLink(svg, edge.Id);
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "edgeLabels");
		foreach (var edge in drawing.Edges)
		{
			checkpoint.Check();
			var animated = (edge.Label is { HasText: true } || TerminalHasText(edge)) && StartAnimated(svg, animation?.ClassOf(edge.Id));
			WriteEdgeLabel(svg, edge, style);
			EndAnimated(svg, animated);
		}

		svg.EndElement();

		// Each node's shadow goes in its group, under its shapes, unless a shadow would then cover a node written earlier.
		var shadowEach = style.Shadow;
		if (style.Shadow is { } shadow && FlowchartEffects.ShadowOverlapsANode(drawing, shadow))
		{
			FlowchartEffects.WriteShadows(svg, drawing, style, shadow, animation);
			shadowEach = null;
		}

		WriteReplicas(svg, drawing, states);
		svg.StartElement("g");
		svg.WriteAttribute("class", "nodes");
		foreach (var background in drawing.Backgrounds)
		{
			WriteNode(svg, background, svgId, style, pictures, checkpoint);
		}

		foreach (var node in drawing.Nodes)
		{
			checkpoint.Check();
			var animated = node is { Subgraph: null, IsDummy: false, Geometry: not null } && StartAnimated(svg, animation?.ClassOf(node.Id));
			WriteNode(svg, node, svgId, style, pictures, checkpoint, animation, states, messages, shadowEach);
			EndAnimated(svg, animated);
		}

		svg.EndElement();
		WriteStates(svg, drawing, states);
		WriteTokens(svg, drawing, messages);
		WriteStepBadges(svg, drawing);
		svg.EndElement();
	}

	// The state actions' drawings on the nodes of one root, after all its nodes, so no node is drawn over them.
	private static void WriteStates(SvgWriter svg, FlowchartDrawing drawing, StateDrawing? states)
	{
		if (states is null || !drawing.Nodes.Exists(n => n is { Subgraph: null, IsDummy: false, Geometry: not null } && states.Draws(n.Id)))
		{
			return;
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-states");
		foreach (var node in drawing.Nodes)
		{
			if (node is { Subgraph: null, IsDummy: false } && node.Geometry is { } geometry)
			{
				states.WriteOn(svg, node.Id, node.X, node.Y, geometry.Width, geometry.Height);
			}
		}

		svg.EndElement();
	}

	// The travels' tokens along the edges of one root, after its nodes and states, so no node is drawn over them.
	private static void WriteTokens(SvgWriter svg, FlowchartDrawing drawing, MessageDrawing? messages, string edgeIdPrefix = "")
	{
		if (messages is null)
		{
			return;
		}

		// A loop rather than a lambda, which would allocate its closure on every still render.
		var draws = false;
		foreach (var edge in drawing.Edges)
		{
			if (messages.DrawsTokens(ElementId(edge, edgeIdPrefix)))
			{
				draws = true;
				break;
			}
		}

		if (!draws)
		{
			return;
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-tokens");
		foreach (var edge in drawing.Edges)
		{
			messages.WriteTokens(svg, ElementId(edge, edgeIdPrefix));
		}

		svg.EndElement();
	}

	// The replicas of the nodes of one root, before all its nodes, so every node is drawn over them.
	private static void WriteReplicas(SvgWriter svg, FlowchartDrawing drawing, StateDrawing? states)
	{
		if (states is null || !drawing.Nodes.Exists(n => n is { Subgraph: null, IsDummy: false, Geometry: not null } && states.DrawsBehind(n.Id)))
		{
			return;
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-replicas");
		foreach (var node in drawing.Nodes)
		{
			if (node is { Subgraph: null, IsDummy: false } && node.Geometry is { } geometry)
			{
				states.WriteBehind(svg, node.Id, node.X, node.Y, geometry.Width, geometry.Height);
			}
		}

		svg.EndElement();
	}

	private static bool TerminalHasText(FlowchartEdgeDrawing edge)
	{
		foreach (var terminal in edge.Terminals)
		{
			if (terminal.Label.HasText)
			{
				return true;
			}
		}

		return false;
	}

	private static bool StartAnimated(SvgWriter svg, string? classes) => AnimationStylesheet.StartGroup(svg, classes);

	private static void EndAnimated(SvgWriter svg, bool animated) => AnimationStylesheet.EndGroup(svg, animated);

	/// <summary>
	/// What the stylesheet output's animation needs of an element: a node's and a subgraph's theme paint, and an edge's
	/// stroke colour and path. A self loop's segments carry ids of their own, so an animation does not find them.
	/// </summary>
	internal static AnimationTarget TargetOf(FlowchartDrawing root, FlowchartStyle style, AnimationElement element)
	{
		return element.Kind switch
		{
			AnimationElementKind.Node => new(style.NodeFill, style.NodeStroke, null),
			AnimationElementKind.Group => new(style.ClusterFill, style.ClusterStroke, null),
			_ => EdgeOf(root, element.Id) is { } edge
				? new(null, edge.StrokePaint ?? style.LineColor, edge.PathData, edge.Invisible ? 0 : edge.Thick ? 3.5 : 1)
				: new(null, style.LineColor, null),
		};
	}

	/// <summary>The edge <paramref name="id"/> names in <paramref name="drawing"/> or a subgraph's drawing in it, or <c>null</c>.</summary>
	internal static FlowchartEdgeDrawing? EdgeOf(FlowchartDrawing drawing, string id)
	{
		foreach (var edge in drawing.Edges)
		{
			if (edge.Id == id)
			{
				return edge;
			}
		}

		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is { } subgraph && EdgeOf(subgraph, id) is { } found)
			{
				return found;
			}
		}

		return null;
	}

	/// <summary>
	/// Where a node, a subgraph or an edge of <paramref name="drawing"/> is drawn, in the coordinates of the root that
	/// <paramref name="dx"/> and <paramref name="dy"/> move the drawing by: a node's shape, a subgraph's frame, or an
	/// edge's path and label with its label's centre, or the middle of its path, as the anchor.
	/// </summary>
	internal static AttentionPlace? PlaceOf(FlowchartDrawing drawing, AnimationElement element, double dx, double dy)
	{
		var offset = new ShapePoint(dx, dy);
		switch (element.Kind)
		{
			case AnimationElementKind.Node:
				foreach (var node in drawing.Nodes)
				{
					if (node is { Subgraph: null, IsDummy: false } && node.Geometry is { } geometry && node.Id == element.Id)
					{
						var box = geometry.Bounds.Offset(new ShapePoint(node.X + dx, node.Y + dy));
						return new AttentionPlace(box, box);
					}
				}

				break;
			case AnimationElementKind.Group:
				foreach (var cluster in drawing.Clusters)
				{
					if (cluster.Id == element.Id)
					{
						var box = new ShapeBounds(cluster.X, cluster.Y, cluster.X + cluster.Width, cluster.Y + cluster.Height).Offset(offset);
						return new AttentionPlace(box, box);
					}
				}

				foreach (var node in drawing.Nodes)
				{
					if (node.Subgraph is { } extracted && node.Id == element.Id && extracted.Bounds() is { IsEmpty: false } bounds)
					{
						var box = bounds.Offset(new ShapePoint(node.X + dx, node.Y + dy));
						return new AttentionPlace(box, box);
					}
				}

				break;
			default:
				foreach (var edge in drawing.Edges)
				{
					if (edge.Id != element.Id || edge.Invisible)
					{
						continue;
					}

					var box = edge.PathBounds;
					ShapeBounds anchor;
					if (edge.Label is { HasText: true } label)
					{
						var labelBox = new ShapeBounds(edge.LabelX - (label.Width / 2), edge.LabelY - (label.Height / 2), edge.LabelX + (label.Width / 2), edge.LabelY + (label.Height / 2));
						box = box.Union(labelBox);
						anchor = new ShapeBounds(edge.LabelX, edge.LabelY, edge.LabelX, edge.LabelY);
					}
					else if (PathSampler.Read(edge.PathData) is { } sampler && sampler.PointAtLength(sampler.TotalLength / 2) is { } middle)
					{
						anchor = new ShapeBounds(middle.X, middle.Y, middle.X, middle.Y);
					}
					else
					{
						anchor = box;
					}

					return box.IsEmpty ? null : new AttentionPlace(box.Offset(offset), anchor.Offset(offset));
				}

				break;
		}

		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is { } subgraph && PlaceOf(subgraph, element, dx + node.X, dy + node.Y) is { } found)
			{
				return found;
			}
		}

		return null;
	}

	/// <summary>
	/// Writes the drawing as <c>blockRenderer.ts</c> builds its DOM: the edge markers, then a <c>g.block</c> of the
	/// nodes, followed by each edge's path and label, so edges are drawn over the blocks. The animation's drawings follow
	/// as <see cref="Render"/> writes them.
	/// </summary>
	/// <param name="edgeIdPrefix">What each edge's id starts with before the id an animation names the edge by.</param>
	public static void RenderBlock(
		FlowchartDrawing drawing,
		FlowchartStyle style,
		SvgWriter svg,
		string svgId,
		Checkpoint checkpoint,
		MermaidStyles? styles = null,
		string edgeIdPrefix = "",
		AnimationStylesheet? animation = null,
		StateDrawing? states = null,
		MessageDrawing? messages = null)
	{
		WriteLookDefs(svg, svgId, style, styles);
		WriteMarkers(svg, svgId, style, ColoredMarkers(drawing), styles);
		if (style.Sheen is { } sheen)
		{
			FlowchartEffects.WriteSheenGradient(svg, svgId, sheen);
		}

		if (style.Shadow is { } shadow)
		{
			FlowchartEffects.WriteShadows(svg, drawing, style, shadow, animation);
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", Block.BlockLayoutStep.GroupClass);

		// The state writers' lambdas allocate their closures on entry, so a still render does not call them.
		if (states is not null)
		{
			WriteReplicas(svg, drawing, states);
		}

		foreach (var node in drawing.Nodes)
		{
			checkpoint.Check();
			var animated = node is { Subgraph: null, IsDummy: false, Geometry: not null } && StartAnimated(svg, animation?.ClassOf(node.Id));
			WriteNode(svg, node, svgId, style, null, checkpoint);
			EndAnimated(svg, animated);
		}

		// An opaque label box, and a tag, is drawn after every edge line, so no later line crosses it.
		var labelsLast = style.EdgeLabelBackground is { Opaque: true } || style.EdgeLabelTag is not null;
		var named = animation is not null || states is not null || messages is not null || svg.RecordsLayers;
		foreach (var edge in drawing.Edges)
		{
			checkpoint.Check();
			var id = named ? ElementId(edge, edgeIdPrefix) : edge.Id;
			var animated = edge.PathData.Length > 0 && StartAnimated(svg, animation?.ClassOf(id));
			WriteEdge(svg, edge, svgId, style, animated ? animation : null, id);
			EndAnimated(svg, animated);
			if (states is not null && !edge.Invisible)
			{
				states.WriteLink(svg, id, edge.PathData, edge.Thick ? 3.5 : 1, edge.Classes.Contains("edge-pattern-dotted", StringComparison.Ordinal) ? "3" : null);
			}

			messages?.WriteLink(svg, id);
			if (!labelsLast)
			{
				WriteBlockEdgeLabel(edge, id);
			}
		}

		if (labelsLast)
		{
			foreach (var edge in drawing.Edges)
			{
				checkpoint.Check();
				WriteBlockEdgeLabel(edge, named ? ElementId(edge, edgeIdPrefix) : edge.Id);
			}
		}

		if (states is not null)
		{
			WriteStates(svg, drawing, states);
		}

		WriteTokens(svg, drawing, messages, edgeIdPrefix);
		svg.EndElement();

		void WriteBlockEdgeLabel(FlowchartEdgeDrawing edge, string id)
		{
			var animated = animation is not null && (edge.Label is { HasText: true } || TerminalHasText(edge)) && StartAnimated(svg, animation.ClassOf(id));
			WriteEdgeLabel(svg, edge, style, id);
			EndAnimated(svg, animated);
		}
	}

	/// <summary>The id an animation names <paramref name="edge"/> by: its id after <paramref name="prefix"/>.</summary>
	private static string ElementId(FlowchartEdgeDrawing edge, string prefix) =>
		prefix.Length > 0 && edge.Id.StartsWith(prefix, StringComparison.Ordinal) ? edge.Id[prefix.Length..] : edge.Id;

	/// <param name="layer">The id the edge's layer and animation name it by, or <c>null</c> for its own id.</param>
	private static void WriteEdgeLabel(SvgWriter svg, FlowchartEdgeDrawing edge, FlowchartStyle style, string? layer = null)
	{
		svg.BeginLayer(layer ?? edge.Id);
		WriteCentreLabel(svg, edge, style);

		// insertEdgeLabel's g.edgeTerminals, which positionEdgeLabel moves to the label's place.
		foreach (var terminal in edge.Terminals)
		{
			if (!terminal.Label.HasText)
			{
				continue;
			}

			svg.StartElement("g");
			svg.WriteAttribute("class", "edgeTerminals");
			svg.WriteAttribute("transform", Translate(terminal.X, terminal.Y));
			svg.StartElement("g");
			svg.WriteAttribute("class", "inner");
			svg.WriteAttribute("transform", Translate(-terminal.Label.Width / 2, -terminal.Label.Height / 2));
			if (style.EdgeLabelBackground is { Opaque: true } opaque)
			{
				WriteLabelBox(svg, terminal.Label, opaque.Paint);
			}

			WriteText(svg, terminal.Label, style, "edgeLabel", FlowchartElk.TerminalFontSize);
			svg.EndElement();
			svg.EndElement();
		}

		svg.EndLayer();
	}

	private static void WriteCentreLabel(SvgWriter svg, FlowchartEdgeDrawing edge, FlowchartStyle style)
	{
		if (edge.Label is not { HasText: true } label)
		{
			return;
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, WithStyleClass("edgeLabel", edge.LabelStyleClass));
		svg.WriteAttribute(SvgName.Transform, Translate(edge.LabelX, edge.LabelY));
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "label");
		svg.WriteAttribute(SvgName.DataId, edge.Id);
		svg.WriteAttribute(SvgName.Transform, Translate(-label.Width / 2, -label.Height / 2));
		if (style.EdgeLabelTag is { } tag)
		{
			WriteLabelTag(svg, label, tag);
		}
		else if (style.EdgeLabelBackground is { Html: true } html)
		{
			for (var layer = 0; layer < html.Layers; layer++)
			{
				WriteLabelBox(svg, label, html.Paint);
			}
		}
		else if (style.EdgeLabelBackground is { } background)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("class", "background");
			svg.WriteAttribute("width", label.Width);
			svg.WriteAttribute("height", label.Height);
			Paint(svg, "fill", background.Paint);
			svg.EndElement();
		}

		WriteText(svg, label, style, "edgeLabel", style.EdgeLabelFontSize);
		svg.EndElement();
		svg.EndElement();
	}

	private static void WritePictureLabelBackground(SvgWriter svg, FlowchartLabelBox label, PictureLabelBackground background)
	{
		if (label.Html)
		{
			if (background.Faded is { } faded)
			{
				WriteLabelBox(svg, label, faded);
			}

			WriteLabelBox(svg, label, background.Paint);
			return;
		}

		// The measure took the background's 2 px on each side into the label's box.
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.Class, "background");
		svg.WriteAttribute(SvgName.X, label.X);
		svg.WriteAttribute(SvgName.Y, label.Y);
		svg.WriteAttribute(SvgName.Width, label.Width);
		svg.WriteAttribute(SvgName.Height, label.Height);
		svg.WriteAttribute(SvgName.Stroke, "none");
		svg.EndElement();
	}

	// A path, which the stylesheets' .edgeLabel rect rules do not match. Its origin is the label's top left corner.
	private static void WriteLabelTag(SvgWriter svg, FlowchartLabelBox label, EdgeLabelTag tag)
	{
		var left = -EdgeLabelTag.PatchX / 2;
		var top = -EdgeLabelTag.PatchY / 2;
		var right = label.Width + (EdgeLabelTag.PatchX / 2);
		var bottom = label.Height + (EdgeLabelTag.PatchY / 2);
		var r = Math.Min(EdgeLabelTag.Radius, Math.Min(right - left, bottom - top) / 2);
		svg.StartElement("path");
		svg.WriteAttribute("class", "labelTag");
		svg.WriteAttribute("d", $"M{left + r},{top}H{right - r}A{r},{r} 0 0 1 {right},{top + r}V{bottom - r}A{r},{r} 0 0 1 {right - r},{bottom}H{left + r}A{r},{r} 0 0 1 {left},{bottom - r}V{top + r}A{r},{r} 0 0 1 {left + r},{top}Z");
		Paint(svg, "fill", tag.Fill);
		Paint(svg, "stroke", tag.Stroke);
		svg.WriteAttribute("stroke-width", 1);
		svg.EndElement();
	}

	// A path, which the stylesheets' .edgeLabel rect rules do not match.
	private static void WriteLabelBox(SvgWriter svg, FlowchartLabelBox label, string paint)
	{
		svg.StartElement("path");
		svg.WriteAttribute("class", "labelBkg");
		svg.WriteAttribute("d", $"M0,0H{label.Width}V{label.Height}H0Z");
		Paint(svg, "fill", paint);
		svg.EndElement();
	}

	private static void WriteCluster(SvgWriter svg, FlowchartClusterDrawing cluster, string svgId, FlowchartStyle style)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", WithStyleClass(cluster.Classes, cluster.StyleClass));
		svg.WriteAttribute("id", $"{svgId}-{cluster.DomId}");
		if (cluster.Shape is "rect" or "roundedWithTitle" or "swimlane")
		{
			svg.WriteAttribute("data-id", cluster.Id);
		}

		if (cluster.Shape != "noteGroup")
		{
			svg.WriteAttribute("data-look", style.Look);
		}

		if (cluster.ColorId is { } colorId)
		{
			svg.WriteAttribute("data-color-id", colorId);
		}

		if (cluster.Rough is { } frames)
		{
			// roundedWithTitle appends its inner frame after its title, and the other clusters put their title last.
			var beforeLabel = cluster.Shape == "roundedWithTitle" ? Math.Min(1, frames.Count) : frames.Count;
			for (var i = 0; i < frames.Count; i++)
			{
				if (i == beforeLabel)
				{
					WriteClusterLabel(svg, cluster, style);
				}

				WriteShapeElement(svg, frames[i], style);
			}

			if (beforeLabel == frames.Count && cluster.Shape != "divider")
			{
				WriteClusterLabel(svg, cluster, style);
			}

			svg.EndElement();
			return;
		}

		if (cluster.Shape == "swimlane")
		{
			WriteLane(svg, cluster, style);
			svg.EndElement();
			return;
		}

		if (cluster.Shape == "flowGroup")
		{
			WriteFlowGroup(svg, cluster, style);
			svg.EndElement();
			return;
		}

		if (cluster.Shape == "usecaseSystemBoundary")
		{
			WriteBoundary(svg, cluster, style);
			svg.EndElement();
			return;
		}

		if (cluster.Shape != "rect")
		{
			WriteStateCluster(svg, cluster, style);
			svg.EndElement();
			return;
		}

		svg.StartElement("rect");
		svg.WriteAttribute("x", cluster.X);
		svg.WriteAttribute("y", cluster.Y);
		svg.WriteAttribute("width", cluster.Width);
		svg.WriteAttribute("height", cluster.Height);
		WriteCorners(svg, style.CornerRadius);
		Paint(svg, "fill", style.ClusterFill);
		Paint(svg, "stroke", style.ClusterStroke);
		svg.EndElement();
		svg.StartElement("g");
		svg.WriteAttribute("class", "cluster-label");
		svg.WriteAttribute("transform", Translate(cluster.LabelX, cluster.LabelY));
		WriteText(svg, cluster.Label, style, "nodeLabel");
		svg.EndElement();
		svg.EndElement();
	}

	/// <summary>A cluster's title, turned a quarter to the left in a left to right lane.</summary>
	private static void WriteClusterLabel(SvgWriter svg, FlowchartClusterDrawing cluster, FlowchartStyle style)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", cluster.Shape == "swimlane" ? "cluster-label swimlane-label" : "cluster-label");
		if (cluster.LabelTurned)
		{
			svg.WriteAttribute("transform", $"translate({cluster.LabelX}, {cluster.LabelY}) rotate(-90) translate({-cluster.Label.Width / 2}, {-cluster.Label.Height / 2})");
		}
		else
		{
			svg.WriteAttribute("transform", Translate(cluster.LabelX, cluster.LabelY));
		}

		WriteText(svg, cluster.Label, style, "nodeLabel");
		svg.EndElement();
	}

	/// <summary><c>usecaseSystemBoundary</c>: a package's tab, the body and the title.</summary>
	private static void WriteBoundary(SvgWriter svg, FlowchartClusterDrawing cluster, FlowchartStyle style)
	{
		WriteBoundaryBand(svg, cluster.BoundaryTab, "boundary-tab system-boundary-package-tab label-container", style);
		WriteBoundaryBand(svg, cluster.BoundaryBody, "boundary-body label-container", style);
		svg.StartElement("g");
		svg.WriteAttribute("class", "cluster-label system-boundary-title");
		svg.WriteAttribute("transform", Translate(cluster.LabelX, cluster.LabelY));
		WriteText(svg, cluster.Label, style, "nodeLabel");
		svg.EndElement();
	}

	private static void WriteBoundaryBand(SvgWriter svg, SwimlaneBand? band, string cls, FlowchartStyle style)
	{
		if (band is not { } rect)
		{
			return;
		}

		svg.StartElement("rect");
		svg.WriteAttribute("class", cls);
		svg.WriteAttribute("x", rect.X);
		svg.WriteAttribute("y", rect.Y);
		svg.WriteAttribute("width", rect.Width);
		svg.WriteAttribute("height", rect.Height);
		WriteCorners(svg, style.CornerRadius);
		Paint(svg, "fill", style.ClusterFill);
		Paint(svg, "stroke", style.ClusterStroke);
		svg.EndElement();
	}

	/// <summary>
	/// <c>createContainerGroup</c>'s frame of an agentflow <c>flow</c>: an unfilled rect with corners of 10 and a stroke
	/// of 0.75, which the stylesheet's <c>.flow-cluster rect</c> and colour slot rules paint, and the title.
	/// </summary>
	private static void WriteFlowGroup(SvgWriter svg, FlowchartClusterDrawing cluster, FlowchartStyle style)
	{
		svg.StartElement("rect");
		svg.WriteAttribute("rx", 10);
		svg.WriteAttribute("ry", 10);
		svg.WriteAttribute("x", cluster.X);
		svg.WriteAttribute("y", cluster.Y);
		svg.WriteAttribute("width", cluster.Width);
		svg.WriteAttribute("height", cluster.Height);
		svg.WriteAttribute("fill", "none");
		svg.WriteAttribute("stroke-width", "0.75px");
		svg.EndElement();
		svg.StartElement("g");
		svg.WriteAttribute("class", "cluster-label");
		svg.WriteAttribute("transform", Translate(cluster.LabelX, cluster.LabelY));
		WriteText(svg, cluster.Label, style, "nodeLabel");
		svg.EndElement();
	}

	/// <summary>
	/// <c>clusters/swimlane.js</c>'s lane: the body, unfilled, then the title band filled with the cluster colour, and
	/// the title, turned a quarter to the left in a left to right lane.
	/// </summary>
	private static void WriteLane(SvgWriter svg, FlowchartClusterDrawing cluster, FlowchartStyle style)
	{
		if (cluster.LaneBody is { } body)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("class", "swimlane-body");
			svg.WriteAttribute("x", body.X);
			svg.WriteAttribute("y", body.Y);
			svg.WriteAttribute("width", body.Width);
			svg.WriteAttribute("height", body.Height);
			svg.WriteAttribute("fill", "none");
			Paint(svg, "stroke", style.ClusterStroke);
			svg.EndElement();
		}

		if (cluster.LaneTitle is { } title)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("class", "swimlane-title");
			svg.WriteAttribute("x", title.X);
			svg.WriteAttribute("y", title.Y);
			svg.WriteAttribute("width", title.Width);
			svg.WriteAttribute("height", title.Height);
			Paint(svg, "fill", style.ClusterFill);
			Paint(svg, "stroke", style.ClusterStroke);
			svg.EndElement();
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", "cluster-label swimlane-label");
		if (cluster.LabelTurned)
		{
			svg.WriteAttribute("transform", $"translate({cluster.LabelX}, {cluster.LabelY}) rotate(-90) translate({-cluster.Label.Width / 2}, {-cluster.Label.Height / 2})");
		}
		else
		{
			svg.WriteAttribute("transform", Translate(cluster.LabelX, cluster.LabelY));
		}

		WriteText(svg, cluster.Label, style, "nodeLabel");
		svg.EndElement();
	}

	/// <summary>
	/// The state cluster shapes of <c>clusters.js</c>: <c>roundedWithTitle</c>'s outer frame, title and inner frame,
	/// <c>divider</c>'s frame, and <c>noteGroup</c>'s unfilled frame.
	/// </summary>
	private static void WriteStateCluster(SvgWriter svg, FlowchartClusterDrawing cluster, FlowchartStyle style)
	{
		if (cluster.Shape == "noteGroup")
		{
			svg.StartElement("rect");
			svg.WriteAttribute("x", cluster.X);
			svg.WriteAttribute("y", cluster.Y);
			svg.WriteAttribute("width", cluster.Width);
			svg.WriteAttribute("height", cluster.Height);
			svg.WriteAttribute("fill", "none");
			svg.EndElement();
			return;
		}

		svg.StartElement("g");
		svg.StartElement("rect");
		svg.WriteAttribute("class", cluster.Shape == "divider" ? "divider" : "outer");
		svg.WriteAttribute("x", cluster.X);
		svg.WriteAttribute("y", cluster.Y);
		svg.WriteAttribute("width", cluster.Width);
		svg.WriteAttribute("height", cluster.Height);
		if (cluster.Shape != "divider")
		{
			var radius = style.CornerRadius;
			if (radius is null && style.StateCorners.HasValue)
			{
				radius = style.StateCorners.Value.Cluster;
			}

			WriteCorners(svg, radius);
		}

		svg.WriteAttribute("data-look", style.Look);
		Paint(svg, "fill", style.ClusterFill);
		Paint(svg, "stroke", style.NodeStroke);
		svg.EndElement();
		svg.EndElement();
		if (cluster.Shape == "divider")
		{
			return;
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", "cluster-label");
		svg.WriteAttribute("transform", Translate(cluster.LabelX, cluster.LabelY));
		WriteText(svg, cluster.Label, style, "nodeLabel");
		svg.EndElement();
		if (cluster.Inner is { } inner)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("class", "inner");
			svg.WriteAttribute("x", cluster.X);
			svg.WriteAttribute("y", inner.Y);
			svg.WriteAttribute("width", cluster.Width);
			svg.WriteAttribute("height", inner.Height);
			WriteCorners(svg, style.CornerRadius);
			Paint(svg, "fill", style.NodeFill);
			Paint(svg, "stroke", style.NodeStroke);
			svg.EndElement();
		}
	}

	private static void WriteCorners(SvgWriter svg, double? radius)
	{
		if (radius is { } r)
		{
			svg.WriteAttribute("rx", r);
			svg.WriteAttribute("ry", r);
		}
	}

	/// <param name="animation">The animation whose travel dots and highlights follow the path, or <c>null</c>.</param>
	/// <param name="layer">The id the edge's layer and animation name it by, or <c>null</c> for its own id.</param>
	private static void WriteEdge(SvgWriter svg, FlowchartEdgeDrawing edge, string svgId, FlowchartStyle style, AnimationStylesheet? animation = null, string? layer = null)
	{
		if (edge.PathData.Length == 0)
		{
			return;
		}

		svg.BeginLayer(layer ?? edge.Id);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, edge.PathData);
		svg.WriteAttribute(SvgName.Id, $"{svgId}-{edge.Id}");
		svg.WriteAttribute(SvgName.Class, WithStyleClass(edge.Classes, edge.StyleClass));
		svg.WriteAttribute(SvgName.Fill, "none");
		if (edge.Invisible)
		{
			svg.WriteAttribute("stroke-width", 0);
		}
		else
		{
			Paint(svg, SvgName.Stroke, style.LineColor);
			svg.WriteAttribute("stroke-width", edge.Thick ? 3.5 : 1);
			if (edge.Classes.Contains("edge-pattern-dotted", StringComparison.Ordinal))
			{
				svg.WriteAttribute("stroke-dasharray", "3");
			}
		}

		svg.WriteAttribute("data-edge", "true");
		svg.WriteAttribute("data-et", "edge");
		svg.WriteAttribute(SvgName.DataId, edge.Id);
		svg.WriteAttribute(SvgName.DataLook, style.Look);
		if (edge.MarkerStart is { } start)
		{
			WriteChecked(svg, "marker-start", "url(#" + start + ")");
		}

		if (edge.MarkerEnd is { } end)
		{
			WriteChecked(svg, "marker-end", "url(#" + end + ")");
		}

		svg.EndElement();
		animation?.WriteTravels(svg, layer ?? edge.Id);
		if (edge.Step is { } step && step.MotionPath.Length > 0 && svg.WritesAnimation)
		{
			WriteStepMarks(svg, edge, step, svgId);
		}

		svg.EndLayer();
	}

	/// <summary>
	/// <c>insertEdgeStepDot</c>: a highlight over the edge and a dot that <c>animateMotion</c> moves along it, both parked
	/// at the path's start at <c>scale(0)</c> and shown by an <c>animateTransform</c> only while the dot moves. The dot
	/// starts at its step's place in the cycle and starts again after the other steps.
	/// </summary>
	private static void WriteStepMarks(SvgWriter svg, FlowchartEdgeDrawing edge, FlowchartEdgeStep step, string svgId)
	{
		var motionId = AnimationId($"{svgId}-{edge.Id}-step");
		var parked = ParkedTransform(step.MotionPath);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "edge-step-highlight");
		svg.WriteAttribute("aria-hidden", "true");
		svg.WriteAttribute(SvgName.D, step.MotionPath);
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, step.Color ?? "currentColor");
		svg.WriteAttribute("stroke-width", 4);
		svg.WriteAttribute("stroke-linecap", "round");
		svg.WriteAttribute("stroke-opacity", 0.6);
		svg.WriteAttribute("pointer-events", "none");
		svg.WriteAttribute(SvgName.Transform, parked);
		svg.WriteAttribute("data-step", step.Step);
		WriteShowWhilePlaying(svg, motionId, step.Duration);
		svg.EndElement();

		svg.StartElement("circle");
		svg.WriteAttribute(SvgName.Class, "edge-step-dot");
		svg.WriteAttribute("r", 4);
		svg.WriteAttribute("aria-hidden", "true");
		svg.WriteAttribute(SvgName.Transform, parked);
		svg.WriteAttribute("data-step", step.Step);
		if (step.Color is { } color)
		{
			svg.WriteAttribute(SvgName.Fill, color);
			svg.WriteAttribute(SvgName.Stroke, "none");
		}

		svg.StartElement("animateMotion");
		svg.WriteAttribute(SvgName.Id, motionId);
		svg.WriteAttribute("path", step.MotionPath);
		svg.WriteAttribute("dur", $"{step.Duration}s");
		svg.WriteAttribute("begin", $"{step.Begin}s;{motionId}.end+{step.Gap}s");
		svg.WriteAttribute(SvgName.Fill, "remove");
		svg.EndElement();
		WriteShowWhilePlaying(svg, motionId, step.Duration);
		svg.EndElement();
	}

	// showWhileStepPlays: scale(1), which replaces the parked transform, for as long as the dot moves.
	private static void WriteShowWhilePlaying(SvgWriter svg, string motionId, double duration)
	{
		svg.StartElement("animateTransform");
		svg.WriteAttribute("attributeName", "transform");
		svg.WriteAttribute("type", "scale");
		svg.WriteAttribute("values", "1;1");
		svg.WriteAttribute("dur", $"{duration}s");
		svg.WriteAttribute("begin", motionId + ".begin");
		svg.WriteAttribute(SvgName.Fill, "remove");
		svg.EndElement();
	}

	/// <summary>
	/// <c>toAnimationId</c>: <c>step_</c> and the value with each character other than an ASCII letter or digit written
	/// as <c>_</c>, its code point in hex and <c>_</c>, so the id can be named in an animation's <c>begin</c>.
	/// </summary>
	internal static string AnimationId(string value)
	{
		var id = new System.Text.StringBuilder("step_", value.Length + 5);
		foreach (var rune in value.EnumerateRunes())
		{
			if (rune.IsAscii && char.IsAsciiLetterOrDigit((char)rune.Value))
			{
				id.Append((char)rune.Value);
			}
			else
			{
				id.Append('_').Append(rune.Value.ToString("x", CultureInfo.InvariantCulture)).Append('_');
			}
		}

		return id.ToString();
	}

	/// <summary>
	/// The parked transform of a step mark: <c>pathStartTranslate</c>'s <c>translate(x,y) </c> with the numbers of the
	/// path's first move as its text writes them, then <c>scale(0)</c>.
	/// </summary>
	internal static string ParkedTransform(string pathData)
	{
		var data = pathData.AsSpan().Trim();
		if (data.IsEmpty || data[0] is not ('M' or 'm'))
		{
			return "scale(0)";
		}

		var at = 1;
		while (at < data.Length && char.IsWhiteSpace(data[at]))
		{
			at++;
		}

		var x = Number(data, ref at);
		var separators = at;
		while (at < data.Length && (data[at] == ',' || char.IsWhiteSpace(data[at])))
		{
			at++;
		}

		if (x.IsEmpty || at == separators)
		{
			return "scale(0)";
		}

		var y = Number(data, ref at);
		return y.IsEmpty ? "scale(0)" : $"translate({x},{y}) scale(0)";

		// The regex's -?[\d.e]+.
		static ReadOnlySpan<char> Number(ReadOnlySpan<char> text, ref int at)
		{
			var start = at;
			if (at < text.Length && text[at] == '-')
			{
				at++;
			}

			var digits = at;
			while (at < text.Length && (char.IsAsciiDigit(text[at]) || text[at] is '.' or 'e' or 'E'))
			{
				at++;
			}

			return at == digits ? [] : text[start..at];
		}
	}

	/// <summary><c>placeQueuedStepBadges</c>'s layer of a <c>g.root</c>, drawn over everything else in it.</summary>
	private static void WriteStepBadges(SvgWriter svg, FlowchartDrawing drawing)
	{
		if (!drawing.Edges.Exists(e => e.Badge is not null))
		{
			return;
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "edge-step-badges");
		foreach (var edge in drawing.Edges)
		{
			if (edge.Badge is not { } badge || edge.Step is not { } step)
			{
				continue;
			}

			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, "edge-step-badge");
			svg.WriteAttribute(SvgName.Transform, $"translate({badge.X},{badge.Y})");
			if (svg.WritesAnimation)
			{
				svg.WriteAttribute("pointer-events", "none");
			}

			svg.WriteAttribute("data-step", step.Step);
			svg.StartElement("circle");
			svg.WriteAttribute("r", FlowchartStepBadges.Radius);
			svg.WriteAttribute(SvgName.Fill, step.BadgeFill);
			svg.EndElement();
			svg.StartElement(SvgName.TextElement);
			svg.WriteAttribute(SvgName.TextAnchor, "middle");
			svg.WriteAttribute("dominant-baseline", "central");
			svg.WriteAttribute(SvgName.FontSize, FlowchartStepBadges.FontSize);
			Paint(svg, SvgName.Fill, step.BadgeText);
			svg.WriteText(step.Step.ToString(CultureInfo.InvariantCulture));
			svg.EndElement();
			svg.EndElement();
		}

		svg.EndElement();
	}

	private static void WriteNode(SvgWriter svg, FlowchartNodeDrawing node, string svgId, FlowchartStyle style, FlowchartPictures? pictures, Checkpoint checkpoint, AnimationStylesheet? animation = null, StateDrawing? states = null, MessageDrawing? messages = null, Looks.LookShadow? shadow = null)
	{
		if (node.Subgraph is { } subgraph)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "root");
			svg.WriteAttribute("id", $"{svgId}-{node.DomId}");
			svg.WriteAttribute("transform", Translate(node.X, node.Y));
			WriteRoot(svg, subgraph, svgId, style, pictures, checkpoint, animation, states, messages);
			svg.EndElement();
			return;
		}

		if (node.IsDummy || node.Geometry is not { } geometry)
		{
			return;
		}

		if (!node.IsBackground)
		{
			svg.BeginLayer(node.Id);
		}

		if (shadow is not null)
		{
			FlowchartEffects.WriteShadow(svg, node, style, shadow);
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, WithStyleClass(node.Classes, node.StyleClass));
		svg.WriteAttribute(SvgName.Id, $"{svgId}-{node.DomId}");
		if (!node.IsBackground)
		{
			svg.WriteAttribute(SvgName.DataId, node.Id);
		}

		if (!node.Linked && !node.IsBackground)
		{
			svg.WriteAttribute(SvgName.DataLook, style.Look);
		}

		if (node.ColorId is { } colorId)
		{
			svg.WriteAttribute("data-color-id", colorId);
		}

		svg.WriteAttribute(SvgName.Transform, Translate(node.X, node.Y));
		var stateRadius = style.CornerRadius is null && style.StateCorners is { } corners && HasClass(node.Classes, "statediagram-state") ? corners.State : (double?)null;
		for (var i = 0; i < geometry.Elements.Count; i++)
		{
			WriteShapeElement(svg, geometry.Elements[i], style, style.CornerRadius, stateRadius);
		}

		if (style.Sheen is not null)
		{
			FlowchartEffects.WriteSheen(svg, geometry, style, svgId);
		}

		if (node.LabelGroups is { } groups)
		{
			foreach (var group in groups)
			{
				svg.StartElement(SvgName.G);
				svg.WriteAttribute(SvgName.Class, group.Class);
				svg.WriteAttribute(SvgName.Transform, Translate(group.X, group.Y));
				foreach (var (box, y) in group.Labels)
				{
					svg.StartElement(SvgName.G);
					svg.WriteAttribute(SvgName.Class, "label");
					svg.WriteAttribute(SvgName.Transform, Translate(0, y));
					WriteText(svg, box, style, "nodeLabel");
					svg.EndElement();
				}

				svg.EndElement();
			}
		}
		else if (node.Labels is { } labels)
		{
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, "label");
			for (var i = 0; i < labels.Count; i++)
			{
				var (box, x, y) = labels[i];
				svg.StartElement(SvgName.G);
				svg.WriteAttribute(SvgName.Transform, Translate(x, y));
				WriteText(svg, box, style, "nodeLabel");
				svg.EndElement();
			}

			svg.EndElement();
		}
		else if (node.Label is { HasText: true } label)
		{
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, "label");
			svg.WriteAttribute(SvgName.Transform, Translate(geometry.LabelTranslate.X, geometry.LabelTranslate.Y));
			if (style.PictureLabelBackground is { } background && (HasClass(node.Classes, "icon-shape") || HasClass(node.Classes, "image-shape")))
			{
				WritePictureLabelBackground(svg, label, background);
			}

			WriteText(svg, label, style, "nodeLabel", atShapeOrigin: true);
			svg.EndElement();
		}

		if (geometry.Picture is { } picture)
		{
			pictures?.Write(svg, node, picture, style);
		}

		svg.EndElement();
		if (!node.IsBackground)
		{
			svg.EndLayer();
		}
	}

	/// <summary>Whether a rect of a node's shape is its outline: a class of <c>label-container</c> or <c>outer-path</c>.</summary>
	private static bool IsOutline(string? classes) => HasClass(classes, "label-container") || HasClass(classes, "outer-path");

	private static bool HasClass(string? classes, string name)
	{
		foreach (var range in (classes ?? "").AsSpan().Split(' '))
		{
			if (classes.AsSpan()[range].SequenceEqual(name))
			{
				return true;
			}
		}

		return false;
	}

	/// <param name="cornerRadius">The radius a square outline of the node gets, or <c>null</c>.</param>
	/// <param name="stateRadius">The <see cref="StateCorners.State"/> of a state's node, or <c>null</c>.</param>
	private static void WriteShapeElement(SvgWriter svg, ShapeElement element, FlowchartStyle style, double? cornerRadius = null, double? stateRadius = null)
	{
		if (element.Drawable is { } drawable)
		{
			svg.StartElement(SvgName.G);
			if (element.Class is { } roughClass)
			{
				svg.WriteAttribute(SvgName.Class, roughClass);
			}

			if (element.Translate is { } roughTranslate)
			{
				svg.WriteAttribute(SvgName.Transform, Translate(roughTranslate.X, roughTranslate.Y));
			}

			// The fill, stroke and stroke width are the classic drawing's, which roughjs's options replace.
			foreach (var attribute in element.Attributes ?? [])
			{
				var key = attribute.Key;
				var value = attribute.Value;
				if (key is not ("fill" or "stroke" or "stroke-width"))
				{
					WriteChecked(svg, key, value);
				}
			}

			RoughElements.WritePaths(svg, drawable);
			foreach (var child in element.Children ?? [])
			{
				WriteShapeElement(svg, child, style);
			}

			svg.EndElement();
			return;
		}

		// A look that rounds the outline keeps it a rect.
		if (element.Roughjs is { } paint && !(cornerRadius is not null && element.Kind == ShapeElementKind.Rect && IsOutline(element.Class)))
		{
			svg.StartElement(SvgName.G);
			if (element.Class is { } groupClass)
			{
				svg.WriteAttribute(SvgName.Class, groupClass);
			}

			if (element.Translate is { } groupTranslate)
			{
				svg.WriteAttribute(SvgName.Transform, Translate(groupTranslate.X, groupTranslate.Y));
			}

			foreach (var path in RoughOutline.Paths(element, paint))
			{
				WriteShapeElement(svg, path, style);
			}

			svg.EndElement();
			return;
		}

		switch (element.Kind)
		{
			case ShapeElementKind.Rect:
				svg.StartElement(SvgName.Rect);
				svg.WriteAttribute(SvgName.X, element.X);
				svg.WriteAttribute(SvgName.Y, element.Y);
				svg.WriteAttribute(SvgName.Width, element.Width);
				svg.WriteAttribute(SvgName.Height, element.Height);
				if (stateRadius is { } state && (HasClass(element.Class, "basic") || HasClass(element.Class, "title-state")))
				{
					svg.WriteAttribute("rx", state);
					svg.WriteAttribute("ry", state);
				}
				else if (element.Rx != 0)
				{
					svg.WriteAttribute("rx", element.Rx);
					svg.WriteAttribute("ry", element.Ry);
				}
				else if (cornerRadius is { } radius && IsOutline(element.Class))
				{
					svg.WriteAttribute("rx", radius);
					svg.WriteAttribute("ry", radius);
				}

				break;
			case ShapeElementKind.Polygon:
				svg.StartElement("polygon");
				svg.WriteAttribute("points", new SvgPoints(element.Points!));
				break;
			case ShapeElementKind.Path:
				svg.StartElement(SvgName.Path);
				svg.WriteAttribute(SvgName.D, element.PathData!);
				break;
			case ShapeElementKind.Circle:
				svg.StartElement("circle");
				svg.WriteAttribute("cx", element.X);
				svg.WriteAttribute("cy", element.Y);
				svg.WriteAttribute("r", element.Rx);
				break;
			case ShapeElementKind.Ellipse:
				svg.StartElement("ellipse");
				svg.WriteAttribute("cx", element.X);
				svg.WriteAttribute("cy", element.Y);
				svg.WriteAttribute("rx", element.Rx);
				svg.WriteAttribute("ry", element.Ry);
				break;
			case ShapeElementKind.Line:
				svg.StartElement("line");
				svg.WriteAttribute("x1", element.X);
				svg.WriteAttribute("y1", element.Y);
				svg.WriteAttribute("x2", element.Width);
				svg.WriteAttribute("y2", element.Height);
				break;
			case ShapeElementKind.Text:
				svg.StartElement("text");
				svg.WriteAttribute("x", element.X);
				svg.WriteAttribute("y", element.Y);
				break;
			case ShapeElementKind.Group:
				svg.StartElement("g");
				break;
			default:
				return;
		}

		if (element.Class is { } cls)
		{
			svg.WriteAttribute(SvgName.Class, cls);
		}

		if (element.Translate is { } translate)
		{
			svg.WriteAttribute(SvgName.Transform, Translate(translate.X, translate.Y));
		}

		if (element.Kind is not ShapeElementKind.Group and not ShapeElementKind.Text && !element.Unpainted)
		{
			if (!Sets(element, "fill"))
			{
				Paint(svg, SvgName.Fill, style.NodeFill);
			}

			if (!Sets(element, "stroke"))
			{
				Paint(svg, SvgName.Stroke, style.NodeStroke);
			}
		}

		if (element.Attributes is { } attributes)
		{
			for (var i = 0; i < attributes.Count; i++)
			{
				WriteChecked(svg, attributes[i].Key, attributes[i].Value);
			}
		}

		if (element.Kind == ShapeElementKind.Text && element.Text is { } text)
		{
			svg.WriteText(text);
		}

		foreach (var child in element.Children ?? [])
		{
			WriteShapeElement(svg, child, style, stateRadius: stateRadius);
		}

		svg.EndElement();
	}

	/// <summary>
	/// The label's lines as <c>tspan</c> elements, centred in its box, each line's baseline in the middle of its line box
	/// as a browser sets an HTML label's lines.
	/// </summary>
	/// <param name="fontSize">The size of the text, or null for the style's.</param>
	/// <param name="atShapeOrigin">
	/// Whether the label's group is placed by a shape's label translate, which takes off an SVG label's
	/// <see cref="FlowchartLabelBox.X"/> and <see cref="FlowchartLabelBox.Y"/>. The group's origin is then the text's, so a
	/// centred SVG label's lines are centred on x 0 and line i's baseline is at <c>createTspan</c>'s (1.1i + 1)em.
	/// </param>
	private static void WriteText(SvgWriter svg, FlowchartLabelBox label, FlowchartStyle style, string cls, double? fontSize = null, bool atShapeOrigin = false)
	{
		if (!label.HasText)
		{
			return;
		}

		var size = fontSize ?? label.FontSize ?? style.FontSize;
		svg.StartElement(SvgName.TextElement);
		svg.WriteAttribute(SvgName.Class, cls);
		svg.WriteAttribute(SvgName.TextAnchor, label.AlignStart ? "start" : "middle");
		svg.WriteAttribute(SvgName.FontSize, size);
		if (label.Underline)
		{
			svg.WriteAttribute("text-decoration", "underline");
		}

		Paint(svg, SvgName.Fill, style.TextColor);

		// A classDef's ".class>*" rule strokes the label's group, which mermaid.js's HTML label ignores and SVG text would inherit.
		svg.WriteAttribute(SvgName.Stroke, "none");
		var svgText = !label.Html && ((atShapeOrigin && !label.AlignStart) || label.AtTextOrigin);
		var left = atShapeOrigin ? label.X : 0;
		var baseline = svgText ? size : label.Inset + (label.LineHeight / 2) + (size * 0.35);
		for (var i = 0; i < label.Lines.Count; i++)
		{
			var line = label.Lines[i];
			var placed = false;
			for (var j = 0; j < line.Count; j++)
			{
				// An empty run, such as an icon's place, has no character to carry the line's position.
				var run = line[j];
				if (run.Text.Length == 0)
				{
					continue;
				}

				svg.StartElement(SvgName.Tspan);
				if (!placed)
				{
					svg.WriteAttribute(SvgName.X, left + (label.AlignStart ? 0 : (label.Width / 2) + (label.LineShifts?[i] ?? 0)));
					svg.WriteAttribute(SvgName.Y, (i * label.LineHeight) + baseline);
					placed = true;
				}

				if (run.Bold || label.RunsSetStyle)
				{
					svg.WriteAttribute("font-weight", run.Bold ? "bold" : "normal");
				}

				if (run.Italic || label.RunsSetStyle)
				{
					svg.WriteAttribute("font-style", run.Italic ? "italic" : "normal");
				}

				svg.WriteText(run.Text);
				svg.EndElement();
			}
		}

		svg.EndElement();
	}

	private static bool Sets(ShapeElement element, string name)
	{
		if (element.Attributes is not { } attributes)
		{
			return false;
		}

		for (var i = 0; i < attributes.Count; i++)
		{
			if (string.Equals(attributes[i].Key, name, StringComparison.Ordinal))
			{
				return true;
			}
		}

		return false;
	}

	private static string WithStyleClass(string classes, string? styleClass) => styleClass is null ? classes : classes + " " + styleClass;

	private static void Paint(SvgWriter svg, string name, string? value) => Paint(svg, SvgName.Of(name), value);

	private static void Paint(SvgWriter svg, SvgName name, string? value)
	{
		if (value is not null && SvgValues.IsAllowedPaint(value))
		{
			svg.WriteAttribute(name, value);
		}
	}

	/// <summary>Writes an attribute the writer allows with a value its grammar allows, and leaves out any other.</summary>
	private static void WriteChecked(SvgWriter svg, string name, string value)
	{
		var svgName = SvgName.Of(name);
		if ((svgName.IsWriterAttribute || svgName.IsDataOrAria) && SvgValues.IsAllowedValue(svgName.Grammar, value))
		{
			svg.WriteAttribute(svgName, value);
		}
	}

	private static SvgTranslate Translate(double x, double y) => new(x, y);
}
