using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>
/// Places the cards and the groups of an enhanced ER diagram with the engine the diagram names, and runs each
/// relationship's line to its card or to the row of its foreign key.
/// </summary>
/// <remarks>
/// <para>
/// The engine gets a box for each card with a collar around it, where the signs of the lines stand. Where ranks follow
/// each other down or up, a line to a row comes down a lane beside the card and turns into the row, so the engine is laid
/// out twice: the first layout tells from which side each line comes, and the second has the lanes. Where the flow is to
/// a side, a line meets its row straight on, and a line to the card itself meets the part with the table's name, so it
/// points at no column.
/// </para>
/// <para>
/// STM's own engine holds an end where <see cref="LayoutPorts"/> asks for it. A line of another engine ends anywhere on
/// the box, and its last part is turned to the end's own place on the collar. A relationship of a table with itself is not given to the engine: it is a loop
/// in the room kept beside the card.
/// </para>
/// </remarks>
internal sealed class ErPlacement
{
	/// <summary>The room between a card and the lines that turn beside it. The signs of a cardinality stand in it.</summary>
	private const double Collar = 20;

	/// <summary>The collar for an engine that does not hold an end, where the lines turn to their places.</summary>
	private const double WideCollar = 36;

	/// <summary>The room a sign takes, from the card.</summary>
	private const double SignRoom = 18;

	/// <summary>How far from a card the first lane beside it is.</summary>
	private const double Lane = 22;

	/// <summary>The room between two lanes, and between two ends on one side of a card.</summary>
	private const double LaneGap = 12;

	private const double LaneMargin = 8;
	private const double LoopLabelGap = 4;

	/// <summary>What the label of a line to a group is given more, because the group's edge is nearer to it than a card's.</summary>
	private const double GroupLabelRoom = 8;

	private const double CornerRoom = 12;

	/// <summary>The room from an end to a card's corner, and to the next end, that an engine's own places have to keep.</summary>
	private const double LeastCorner = 8;

	/// <inheritdoc cref="LeastCorner"/>
	private const double LeastGap = 9;

	/// <summary>The room between the two ends of a loop on one side of a card.</summary>
	private const double LoopGap = 16;

	/// <summary>A step in a line that is shorter than this is taken out.</summary>
	private const double LeastStep = 1.5;


	/// <summary>The room between a group's sides and its members' boxes.</summary>
	public const double AreaPadding = 16;

	private readonly List<ErCard> _cards;
	private readonly List<ErArea> _areas;
	private readonly List<ErLine> _lines;
	private readonly string _direction;
	private readonly double _nodeSpacing;
	private readonly double _rankSpacing;
	private readonly DiagramRenderContext _context;
	private readonly Func<(List<FlowNode> Nodes, List<FlowEdge> Edges)> _data;
	private readonly ILayoutEngine? _engine;
	private readonly bool _holds;
	private readonly Plan[] _plans;
	private readonly Ending[] _from;
	private readonly Ending[] _to;
	private readonly List<PathPoint>[] _routes;

	/// <summary>The ends at each card, without those of its loops.</summary>
	private readonly List<Ending>[] _endings;

	/// <summary>The relationships of each table with itself.</summary>
	private readonly List<int>[] _loops;

	/// <param name="layout">The name of the layout.</param>
	/// <param name="data">The nodes and edges of <see cref="ErData.Get"/>, for an engine behind <see cref="GraphDrawing"/>.</param>
	/// <param name="isCyclic">Whether a group holds itself, which dagre refuses with mermaid.js's message.</param>
	public ErPlacement(
		List<ErCard> cards,
		List<ErArea> areas,
		List<ErLine> lines,
		string direction,
		string? layout,
		double nodeSpacing,
		double rankSpacing,
		Func<(List<FlowNode> Nodes, List<FlowEdge> Edges)> data,
		bool isCyclic,
		DiagramRenderContext context)
	{
		_cards = cards;
		_areas = areas;
		_lines = lines;
		_direction = direction;
		_nodeSpacing = nodeSpacing;
		_rankSpacing = rankSpacing;
		_context = context;
		_data = data;
		_engine = isCyclic ? null : GraphLayoutChoice.HostEngine(layout, context);
		_holds = _engine is DreadLayoutEngine;
		IsCyclic = isCyclic;
		_plans = new Plan[cards.Count];
		_endings = new List<Ending>[cards.Count];
		_loops = new List<int>[cards.Count];
		for (var i = 0; i < cards.Count; i++)
		{
			(_endings[i], _loops[i]) = ([], []);
			_plans[i] = new Plan(Around(_holds ? 0 : WideCollar));
			_plans[i].Turn(IsSideways(cards[i]), _holds);
		}

		_from = new Ending[lines.Count];
		_to = new Ending[lines.Count];
		_routes = new List<PathPoint>[lines.Count];
		for (var i = 0; i < lines.Count; i++)
		{
			_from[i] = new Ending(lines[i].From);
			_to[i] = new Ending(lines[i].To);
			_routes[i] = [];
			if (lines[i].IsLoop)
			{
				_loops[lines[i].From.Card].Add(i);
				continue;
			}

			foreach (var ending in (ReadOnlySpan<Ending>)[_from[i], _to[i]])
			{
				if (ending.End.Card >= 0)
				{
					_endings[ending.End.Card].Add(ending);
				}
			}
		}
	}

	private bool IsCyclic { get; }

	/// <summary>Gives every card, group and line its place, in a space whose origin is anywhere.</summary>
	public void Run()
	{
		Lay();
		if (Arrange())
		{
			Lay();
		}

		Draw();
	}

	/// <summary>Places everything again after a change of <see cref="ErArea.LabelWidth"/>. The lanes stay as they are.</summary>
	public void RunAgain()
	{
		Lay();
		Draw();
	}

	/// <summary>Runs each line from the engine's route to its card or its row.</summary>
	private void Draw()
	{
		for (var i = 0; i < _cards.Count; i++)
		{
			_context.Checkpoint.Check();
			SpreadAlong(i, ErSide.Top);
			SpreadAlong(i, ErSide.Bottom);
		}

		for (var i = 0; i < _lines.Count; i++)
		{
			_context.Checkpoint.Check();
			var line = _lines[i];
			if (line.IsLoop)
			{
				Loop(i);
			}
			else
			{
				var points = new List<PathPoint>();
				Arrive(_from[i], points);
				points.Reverse();
				for (var k = 1; k < _routes[i].Count - 1; k++)
				{
					points.Add(_routes[i][k]);
				}

				Arrive(_to[i], points);
				line.Points = points;
			}

			Straighten(line.Points);
			line.Points = Simple(line.Points);
			if (!_holds && !line.IsLoop && line.HasLabel)
			{
				KeepOnLine(line);
			}
		}
	}

	private static Inset Around(double room) => new(room, room, room, room);

	// Whether the flow around the card is to a side, as its nearest group with a direction says, or the diagram.
	private bool IsSideways(ErCard card)
	{
		for (var i = card.Area; i >= 0; i = _areas[i].Parent)
		{
			if (!string.IsNullOrEmpty(_areas[i].Direction))
			{
				return _areas[i].Direction is "LR" or "RL";
			}
		}

		return _direction is "LR" or "RL";
	}

	/// <summary>The card with its collar and its lanes.</summary>
	private SequenceRect Outer(int card)
	{
		var (box, room, aside) = (_cards[card].Box, _plans[card].Room, _plans[card].Aside);
		return SequenceRect.FromEdges(box.X - room.Left - aside, box.Y - room.Top, box.Right + room.Right + aside, box.Bottom + room.Bottom);
	}

	private void Lay()
	{
		if (_engine is not null)
		{
			LayWith(_engine);
		}
		else
		{
			LayWithPainter();
		}

		for (var i = 0; i < _lines.Count; i++)
		{
			if (!_lines[i].IsLoop)
			{
				Meet(i);
			}
		}
	}

	private void LayWith(ILayoutEngine engine)
	{
		var edges = new List<int>(_lines.Count);
		for (var i = 0; i < _lines.Count; i++)
		{
			if (!_lines[i].IsLoop)
			{
				edges.Add(i);
			}
		}

		var ports = _holds ? new LayoutPorts(_cards.Count, edges.Count) : null;
		var graph = new LayoutGraph { Direction = FlowchartElk.HostDirection(_direction), NodeSpacing = _nodeSpacing, RankSpacing = _rankSpacing };
		for (var i = 0; i < _areas.Count; i++)
		{
			var area = _areas[i];
			graph.Groups.Add(new LayoutGroup
			{
				Id = area.Id,
				Group = area.Parent,
				LabelWidth = Math.Max(area.LabelWidth, area.TitleWidth),
				LabelHeight = area.TitleHeight,
				Padding = AreaPadding,
				Direction = string.IsNullOrEmpty(area.Direction) ? null : FlowchartElk.HostDirection(area.Direction),
			});
			if (area.Parent >= 0)
			{
				graph.Groups[area.Parent].Groups.Add(i);
			}
		}

		for (var i = 0; i < _cards.Count; i++)
		{
			var (card, plan) = (_cards[i], _plans[i]);
			var box = Outer(i);
			var (width, height) = (box.Width, box.Height);
			if (ports is not null && plan.Sideways)
			{
				height = card.Height;
				(ports.RoomBefore[i], ports.RoomAfter[i]) = (plan.Room.Top, plan.Room.Bottom);
			}
			else if (ports is not null)
			{
				width = card.Width;
				(ports.RoomBefore[i], ports.RoomAfter[i]) = (plan.Room.Left, plan.Room.Right);
			}

			graph.Nodes.Add(new LayoutNode { Id = card.Id, Width = width, Height = height, Group = card.Area, Declared = i });
			if (card.Area >= 0)
			{
				graph.Groups[card.Area].Nodes.Add(i);
			}
		}

		for (var e = 0; e < edges.Count; e++)
		{
			var line = _lines[edges[e]];
			var room = line.From.Area >= 0 || line.To.Area >= 0 ? GroupLabelRoom : 0;
			graph.Edges.Add(new LayoutEdge
			{
				Id = line.Id,
				Source = line.From.Card,
				Target = line.To.Card,
				SourceGroup = line.From.Area,
				TargetGroup = line.To.Area,
				Line = line.IsDashed ? LayoutLine.Dashed : LayoutLine.Solid,
				Labels = !line.HasLabel ? [] : [new LayoutLabel { Width = line.LabelWidth + room, Height = line.LabelHeight + room }],
				Declared = e,
			});
			if (ports is not null)
			{
				ports.SourceAt[e] = HeldAt(_from[edges[e]]);
				ports.TargetAt[e] = HeldAt(_to[edges[e]]);
			}
		}

		ResourceGuard.NodesAfterLayout(_cards.Count + _areas.Count + 1, _context.Limits);
		FlowchartElk.Call(engine, graph, _context, null, ports);
		if (graph.Nodes.Count != _cards.Count || graph.Groups.Count != _areas.Count || graph.Edges.Count != edges.Count)
		{
			throw new InvalidOperationException($"The layout engine {engine.Name} added or removed nodes, groups or edges of the graph.");
		}

		for (var i = 0; i < _cards.Count; i++)
		{
			var (card, node, plan) = (_cards[i], graph.Nodes[i], _plans[i]);
			FlowchartElk.Finite(engine.Name, node.X, node.Y, "the node " + node.Id);
			card.X = ports is not null && !plan.Sideways ? node.X - (card.Width / 2) : node.X - (node.Width / 2) + plan.Room.Left;
			card.Y = ports is not null && plan.Sideways ? node.Y - (card.Height / 2) : node.Y - (node.Height / 2) + plan.Room.Top;
		}

		for (var i = 0; i < _areas.Count; i++)
		{
			var group = graph.Groups[i];
			FlowchartElk.Finite(engine.Name, group.X, group.Y, "the group " + group.Id);
			FlowchartElk.Finite(engine.Name, group.Width, group.Height, "the group " + group.Id);
			_areas[i].Box = new SequenceRect(group.X - (group.Width / 2), group.Y - (group.Height / 2), group.Width, group.Height);
		}

		for (var e = 0; e < edges.Count; e++)
		{
			var (edge, route) = (graph.Edges[e], new List<PathPoint>(graph.Edges[e].Points.Count));
			foreach (var point in edge.Points)
			{
				FlowchartElk.Finite(engine.Name, point.X, point.Y, "the edge " + edge.Id);
				route.Add(new PathPoint(point.X, point.Y));
			}

			_routes[edges[e]] = route;
			if (edge.Labels.Count > 0)
			{
				var line = _lines[edges[e]];
				FlowchartElk.Finite(engine.Name, edge.Labels[0].X, edge.Labels[0].Y, "a label of the edge " + edge.Id);
				(line.LabelX, line.LabelY) = (edge.Labels[0].X, edge.Labels[0].Y);
			}
		}
	}

	// How far across from the middle of its card the engine holds the end, or NaN.
	private double HeldAt(Ending ending)
	{
		if (ending.End.Card < 0)
		{
			return double.NaN;
		}

		var (card, plan) = (_cards[ending.End.Card], _plans[ending.End.Card]);
		if (plan.Sideways)
		{
			return plan.IsArranged ? Level(ending, card) - (card.Height / 2) : double.NaN;
		}

		return ending.LaneAt == 0 ? double.NaN : (ending.OnLeft ? -1 : 1) * ((card.Width / 2) + ending.LaneAt);
	}

	/// <summary>The layout of an engine behind <see cref="GraphDrawing"/>: dagre, or a host's ELK.</summary>
	private void LayWithPainter()
	{
		var (nodes, edges) = _data();
		var titled = KeepTitleWidths();
		var byId = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < _cards.Count; i++)
		{
			byId.Add(_cards[i].Id, i);
		}

		foreach (var node in nodes)
		{
			if (node.IsGroup && titled.Contains(node.Id))
			{
				node.Label = "";
			}

			if (!node.IsGroup && byId.TryGetValue(node.Id, out var index))
			{
				var box = Outer(index);
				node.Width = box.Width;
				node.Height = box.Height;
				var geometry = new ShapeGeometry
				{
					Width = box.Width,
					Height = box.Height,
					Bounds = new ShapeBounds(-box.Width / 2, -box.Height / 2, box.Width / 2, box.Height / 2),
					Elements = [],
					Intersect = ShapeIntersect.Rect,
				};
				node.Geometry = geometry;
			}
		}

		var kept = new List<FlowEdge>(edges.Count);
		for (var i = 0; i < edges.Count; i++)
		{
			if (_lines[i].IsLoop)
			{
				continue;
			}

			var (edge, line) = (edges[i], _lines[i]);
			kept.Add(new FlowEdge
			{
				Id = edge.Id,
				Index = i,
				Start = IdOf(line.From),
				End = IdOf(line.To),
				Label = edge.Label,
				LabelType = edge.LabelType,
				ArrowTypeStart = "none",
				ArrowTypeEnd = "none",
				KeepsPoints = true,
				LabelBox = !line.HasLabel
					? FlowchartLabelBox.Empty(false)
					: new FlowchartLabelBox([[new LabelRun(edge.Label, false, false)]], line.LabelWidth + (2 * ErLine.LabelPadX), line.LabelHeight + (2 * ErLine.LabelPadY), line.LabelHeight, false),
			});
		}

		var config = _context.Config;
		var measure = new FlowchartMeasure(config, _context.SvgId, FlowchartDagre.ErDiagramType, _context.TextMeasurer, checkpoint: _context.Checkpoint) { KeepsSizes = true };
		var margin = config.Flowchart.SubGraphTitleMargin;
		var painter = new FlowchartDagre(measure, FlowchartDagre.ErDiagramType, margin.Top ?? 0, margin.Bottom ?? 0, _context);
		FlowchartDrawing drawing;
		if (IsCyclic)
		{
			try
			{
				drawing = painter.Render(nodes, kept, _direction, _nodeSpacing, _rankSpacing);
			}
			catch (DagreException e)
			{
				throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
			}
		}
		else
		{
			drawing = GraphDrawing.Draw(measure, painter, nodes, kept, _direction, _nodeSpacing, _rankSpacing, _context);
		}

		var areas = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < _areas.Count; i++)
		{
			areas.TryAdd(_areas[i].Id, i);
		}

		Read(drawing, 0, 0, byId, areas);
	}

	/// <summary>
	/// Keeps the width of each group's title beside one card of the group, because dagre places the groups without their
	/// titles, and one that a title widens after that may come over another. Returns the ids of the groups with a card.
	/// </summary>
	private HashSet<string> KeepTitleWidths()
	{
		var titled = new HashSet<string>(StringComparer.Ordinal);
		var seen = new bool[_areas.Count];
		for (var i = 0; i < _cards.Count; i++)
		{
			var (width, room) = (0.0, _plans[i].Room);
			for (var at = _cards[i].Area; at >= 0 && !seen[at]; at = _areas[at].Parent)
			{
				seen[at] = true;
				_ = titled.Add(_areas[at].Id);
				width = Math.Max(width, Math.Max(_areas[at].LabelWidth, _areas[at].TitleWidth) + AreaPadding);
			}

			_plans[i].Aside = Math.Max(0, width - _cards[i].Width - room.Left - room.Right) / 2;
		}

		return titled;
	}

	// An end that a later subgraph has the name of is at the subgraph, where the edge of the db still names the entity.
	private string IdOf(ErEnd end) => end.Card >= 0 ? _cards[end.Card].Id : _areas[end.Area].Id;

	private void Read(FlowchartDrawing drawing, double dx, double dy, Dictionary<string, int> cards, Dictionary<string, int> areas)
	{
		foreach (var cluster in drawing.Clusters)
		{
			if (areas.TryGetValue(cluster.Id, out var area))
			{
				_areas[area].Box = new SequenceRect(cluster.X + dx, cluster.Y + dy, cluster.Width, cluster.Height);
			}
		}

		foreach (var node in drawing.Nodes)
		{
			var (x, y) = (node.X + dx, node.Y + dy);
			if (node.Subgraph is { } inner)
			{
				Read(inner, x, y, cards, areas);
			}
			else if (!node.IsGroup && cards.TryGetValue(node.Id, out var index))
			{
				var (box, room) = (Outer(index), _plans[index].Room);
				_cards[index].X = x - (box.Width / 2) + room.Left + _plans[index].Aside;
				_cards[index].Y = y - (box.Height / 2) + room.Top;
			}
			else if (node.IsGroup && areas.TryGetValue(node.Id, out var area) && node.Geometry is { } geometry)
			{
				_areas[area].Box = new SequenceRect(geometry.Bounds.MinX + x, geometry.Bounds.MinY + y, geometry.Bounds.Width, geometry.Bounds.Height);
			}
		}

		foreach (var edge in drawing.Edges)
		{
			var route = new List<PathPoint>(edge.DataPoints.Count);
			foreach (var point in edge.DataPoints)
			{
				route.Add(new PathPoint(point.X + dx, point.Y + dy));
			}

			_routes[edge.Index] = route;
			(_lines[edge.Index].LabelX, _lines[edge.Index].LabelY) = (edge.LabelX + dx, edge.LabelY + dy);
		}
	}

	/// <summary>Cuts the engine's route at the boxes of its ends, and tells where and from which side it comes to each.</summary>
	private void Meet(int index)
	{
		var (from, to, route) = (_from[index], _to[index], _routes[index]);
		var (a, b) = (BoxOf(from.End), BoxOf(to.End));
		var first = 0;
		while (first < route.Count && IsInside(a, route[first]))
		{
			first++;
		}

		var last = route.Count - 1;
		while (last >= first && IsInside(b, route[last]))
		{
			last--;
		}

		var cut = new List<PathPoint>(last - first + 3);
		for (var i = first; i <= last; i++)
		{
			cut.Add(route[i]);
		}

		var (middleA, middleB) = (Middle(a), Middle(b));
		var start = Border(a, first > 0 && first <= route.Count ? route[first - 1] : middleA, cut.Count > 0 ? cut[0] : middleB);
		var end = Border(b, last >= 0 && last + 1 < route.Count ? route[last + 1] : middleB, cut.Count > 0 ? cut[^1] : middleA);
		if (cut.Count == 0 || !IsNear(cut[0], start))
		{
			cut.Insert(0, start);
		}

		if (!IsNear(cut[^1], end))
		{
			cut.Add(end);
		}

		(from.OtherX, from.OtherY) = (middleB.X, middleB.Y);
		(to.OtherX, to.OtherY) = (middleA.X, middleA.Y);
		cut[0] = Enter(from, a, cut[0], cut.Count > 1 ? cut[1] : end);
		cut[^1] = Enter(to, b, cut[^1], cut.Count > 1 ? cut[^2] : start);
		_routes[index] = cut;
	}

	private SequenceRect BoxOf(ErEnd end) => end.Card >= 0 ? Outer(end.Card) : _areas[end.Area].Box;

	private static PathPoint Middle(SequenceRect box) => new(box.X + (box.Width / 2), box.Y + (box.Height / 2));

	private static bool IsInside(SequenceRect box, PathPoint point) =>
		point.X > box.X + 0.5 && point.X < box.Right - 0.5 && point.Y > box.Y + 0.5 && point.Y < box.Bottom - 0.5;

	private static bool IsNear(PathPoint a, PathPoint b) => Math.Abs(a.X - b.X) < 1 && Math.Abs(a.Y - b.Y) < 1;

	// Where the line from a point in the box to one outside it leaves the box. A point on the border stays.
	private static PathPoint Border(SequenceRect box, PathPoint inside, PathPoint outside)
	{
		if (outside.X >= box.X - 0.6 && outside.X <= box.Right + 0.6 && outside.Y >= box.Y - 0.6 && outside.Y <= box.Bottom + 0.6)
		{
			return outside;
		}

		var (dx, dy) = (outside.X - inside.X, outside.Y - inside.Y);
		var share = 1.0;
		if (dx != 0)
		{
			share = Math.Min(share, ((dx > 0 ? box.Right : box.X) - inside.X) / dx);
		}

		if (dy != 0)
		{
			share = Math.Min(share, ((dy > 0 ? box.Bottom : box.Y) - inside.Y) / dy);
		}

		share = Math.Clamp(share, 0, 1);
		return new PathPoint(inside.X + (dx * share), inside.Y + (dy * share));
	}

	/// <summary>
	/// Sets the side and the point the line comes to the box at. A slanted line that comes to a card from the rank before
	/// or after it meets the side that faces that rank, so every line of a card meets one of two sides.
	/// </summary>
	private PathPoint Enter(Ending ending, SequenceRect box, PathPoint point, PathPoint next)
	{
		var side = SideOf(box, point, next);
		if (ending.End.Card >= 0)
		{
			var sideways = _plans[ending.End.Card].Sideways;
			if (!sideways && side is ErSide.Left or ErSide.Right && !(next.Y >= box.Y && next.Y <= box.Bottom))
			{
				side = next.Y < box.Y ? ErSide.Top : ErSide.Bottom;
				point = new PathPoint(Math.Clamp(next.X, box.X + 2, box.Right - 2), side == ErSide.Top ? box.Y : box.Bottom);
			}
			else if (sideways && side is ErSide.Top or ErSide.Bottom && !(next.X >= box.X && next.X <= box.Right))
			{
				side = next.X < box.X ? ErSide.Left : ErSide.Right;
				point = new PathPoint(side == ErSide.Left ? box.X : box.Right, Math.Clamp(next.Y, box.Y + 2, box.Bottom - 2));
			}
		}

		(ending.Side, ending.X, ending.Y) = (side, point.X, point.Y);
		return point;
	}

	private static ErSide SideOf(SequenceRect box, PathPoint point, PathPoint next)
	{
		var (left, right) = (Math.Abs(point.X - box.X), Math.Abs(point.X - box.Right));
		var (top, bottom) = (Math.Abs(point.Y - box.Y), Math.Abs(point.Y - box.Bottom));
		var nearest = Math.Min(Math.Min(left, right), Math.Min(top, bottom));
		if (Math.Min(left, right) <= nearest + 0.5 && Math.Min(top, bottom) <= nearest + 0.5)
		{
			// At a corner the way the line leaves tells the side.
			return Math.Abs(next.X - point.X) > Math.Abs(next.Y - point.Y)
				? (next.X < point.X ? ErSide.Left : ErSide.Right)
				: next.Y < point.Y ? ErSide.Top : ErSide.Bottom;
		}

		return nearest == top ? ErSide.Top : nearest == bottom ? ErSide.Bottom : nearest == left ? ErSide.Left : ErSide.Right;
	}

	/// <summary>Gives the lines their lanes and their levels at each card. False when the first layout already has every end at its place.</summary>
	private bool Arrange()
	{
		var again = false;
		for (var i = 0; i < _cards.Count; i++)
		{
			_context.Checkpoint.Check();
			var (plan, endings, loops) = (_plans[i], _endings[i], _loops[i]);
			var (along, rows) = (0, 0);
			foreach (var ending in endings)
			{
				along += ending.Side is ErSide.Top or ErSide.Bottom ? 1 : -1;
				rows += ending.End.Row >= 0 ? 1 : 0;
			}

			var sideways = along == 0 ? plan.Sideways : along < 0;
			if (sideways != plan.Sideways)
			{
				plan.Room = Around(_holds ? 0 : WideCollar);
				plan.Turn(sideways, _holds);
				again = true;
			}

			if (sideways)
			{
				if (endings.Count + loops.Count > 0)
				{
					ArrangeAcross(i, endings, loops);
					plan.IsArranged = true;
					again = true;
				}
			}
			else if (rows + loops.Count > 0)
			{
				ArrangeBeside(i, endings, loops);
				again = true;
			}

			_cards[i].Stack();
		}

		return again;
	}

	/// <summary>The lanes at the left and the right of a card whose lines come from above and below.</summary>
	private void ArrangeBeside(int index, List<Ending> endings, List<int> loops)
	{
		var (card, plan) = (_cards[index], _plans[index]);
		var middle = card.X + (card.Width / 2);
		Span<int> taken = [0, 0];
		foreach (var ending in endings)
		{
			if (ending.End.Row < 0)
			{
				continue;
			}

			var away = ending.OtherX - middle;
			ending.OnLeft = Math.Abs(away) > card.Width / 4 || taken[0] == taken[1] ? away <= 0 : taken[0] < taken[1];
			taken[ending.OnLeft ? 0 : 1]++;
		}

		foreach (var loop in loops)
		{
			var left = taken[0] < taken[1];
			(_from[loop].OnLeft, _to[loop].OnLeft) = (left, left);
			taken[left ? 0 : 1]++;
		}

		var leftRoom = Beside(card, endings, loops, true);
		var rightRoom = Beside(card, endings, loops, false);
		var room = plan.Room with { Left = Math.Max(plan.Room.Left, leftRoom), Right = Math.Max(plan.Room.Right, rightRoom) };
		plan.Room = room;
	}

	/// <summary>Gives the lines on one side of the card their lanes, and returns the room they take.</summary>
	private double Beside(ErCard card, List<Ending> endings, List<int> loops, bool onLeft)
	{
		var (down, up) = (new List<Ending>(), new List<Ending>());
		foreach (var ending in endings)
		{
			if (ending.End.Row >= 0 && ending.OnLeft == onLeft)
			{
				(ending.Side == ErSide.Bottom ? up : down).Add(ending);
			}
		}

		// The line to the nearest row has the lane next to the card, so no line crosses another on its way to its row.
		down.Sort(static (a, b) => a.End.Row != b.End.Row ? a.End.Row.CompareTo(b.End.Row) : a.OtherX.CompareTo(b.OtherX));
		up.Sort(static (a, b) => a.End.Row != b.End.Row ? b.End.Row.CompareTo(a.End.Row) : a.OtherX.CompareTo(b.OtherX));
		Share(card, down, 1);
		Share(card, up, -1);
		var meet = down.Count > 0 && up.Count > 0 && down[^1].End.Row >= up[^1].End.Row;
		for (var i = 0; i < down.Count; i++)
		{
			down[i].LaneAt = Lane + (i * LaneGap);
		}

		for (var i = 0; i < up.Count; i++)
		{
			up[i].LaneAt = Lane + ((i + (meet ? down.Count : 0)) * LaneGap);
		}

		var lanes = meet ? down.Count + up.Count : Math.Max(down.Count, up.Count);
		var room = lanes == 0 ? 0 : Lane + ((lanes - 1) * LaneGap) + LaneMargin;

		// A loop stands outside the lanes, and one to a row outside one with both ends at the table's name.
		var (plain, toRow) = Loops(loops, onLeft);
		var slots = (2 * plain.Count) + toRow.Count;
		card.HeadHeight = Math.Max(card.HeadHeight, slots == 0 ? 0 : ((slots - 1) * LoopGap) + 18);
		double Slot(int at) => (at - ((slots - 1) / 2.0)) * LoopGap;
		for (var i = 0; i < plain.Count; i++)
		{
			_from[plain[i]].Shift = Slot(toRow.Count + plain.Count - 1 - i);
			_to[plain[i]].Shift = Slot(toRow.Count + plain.Count + i);
			room = LoopLane(plain[i], room);
		}

		for (var i = 0; i < toRow.Count; i++)
		{
			(_lines[toRow[i]].From.Row < 0 ? _from : _to)[toRow[i]].Shift = Slot(toRow.Count - 1 - i);
			room = LoopLane(toRow[i], room);
		}

		return room;
	}

	// A loop's lane past what stands beside the card already, with the loop's label outside it. Returns the room so far.
	private double LoopLane(int loop, double room)
	{
		var lane = Math.Max(Lane, room + 4);
		(_from[loop].LaneAt, _to[loop].LaneAt) = (lane, lane);
		var line = _lines[loop];
		return lane + LaneMargin + (!line.HasLabel ? 0 : LoopLabelGap + line.LabelWidth + (2 * ErLine.LabelPadX));
	}

	// The loops on one side: those with both ends at the table's name, and those to a row, by the row.
	private (List<int> Plain, List<int> ToRow) Loops(List<int> loops, bool onLeft)
	{
		var (plain, toRow) = (new List<int>(), new List<int>());
		foreach (var loop in loops)
		{
			if (_from[loop].OnLeft == onLeft)
			{
				(RowOf(loop) < 0 ? plain : toRow).Add(loop);
			}
		}

		toRow.Sort((a, b) => RowOf(a) != RowOf(b) ? RowOf(a).CompareTo(RowOf(b)) : a.CompareTo(b));
		return (plain, toRow);
	}

	private int RowOf(int line) => Math.Max(_lines[line].From.Row, _lines[line].To.Row);

	/// <summary>Spreads the ends that share a row, and makes the row high enough for them.</summary>
	private static void Share(ErCard card, List<Ending> endings, int step)
	{
		for (var i = 0; i < endings.Count;)
		{
			var end = i + 1;
			while (end < endings.Count && endings[end].End.Row == endings[i].End.Row)
			{
				end++;
			}

			var row = card.Rows[endings[i].End.Row];
			row.Height = Math.Max(row.Height, ((end - i) * LaneGap) + 2);
			for (var k = i; k < end; k++)
			{
				endings[k].Shift = (k - i - ((end - i - 1) / 2.0)) * LaneGap * step;
			}

			i = end;
		}
	}

	/// <summary>The levels at the left and the right of a card whose lines come from a side, and its loops above it.</summary>
	private void ArrangeAcross(int index, List<Ending> endings, List<int> loops)
	{
		var (card, plan) = (_cards[index], _plans[index]);
		Span<int> taken = [0, 0];
		foreach (var left in (ReadOnlySpan<bool>)[true, false])
		{
			var (heads, rows) = (new List<Ending>(), new List<Ending>());
			foreach (var ending in endings)
			{
				if (ending.Side == ErSide.Left == left)
				{
					(ending.End.Row < 0 ? heads : rows).Add(ending);
				}
			}

			heads.Sort(static (a, b) => a.OtherY != b.OtherY ? a.OtherY.CompareTo(b.OtherY) : a.Y.CompareTo(b.Y));
			rows.Sort(static (a, b) => a.End.Row != b.End.Row ? a.End.Row.CompareTo(b.End.Row) : a.OtherY.CompareTo(b.OtherY));
			Share(card, rows, 1);
			card.HeadHeight = Math.Max(card.HeadHeight, ((heads.Count + 1) * LaneGap) + 2);
			for (var i = 0; i < heads.Count; i++)
			{
				heads[i].Shift = (i - ((heads.Count - 1) / 2.0)) * LaneGap;
			}

			taken[left ? 0 : 1] = rows.Count;
		}

		if (loops.Count == 0)
		{
			return;
		}

		foreach (var loop in loops)
		{
			var onLeft = RowOf(loop) >= 0 && taken[0] < taken[1];
			(_from[loop].OnLeft, _to[loop].OnLeft) = (onLeft, onLeft);
			if (RowOf(loop) >= 0)
			{
				taken[onLeft ? 0 : 1]++;
			}
		}

		// Each loop goes up from the card's top. One to a row comes down beside the card.
		var (leftPlain, leftRows) = Loops(loops, true);
		var (plain, rightRows) = Loops(loops, false);
		plain.AddRange(leftPlain);
		var above = Lane;
		for (var i = 0; i < plain.Count; i++)
		{
			(_from[plain[i]].LaneAt, _to[plain[i]].LaneAt) = (LaneGap * (i + 1), LaneGap * (i + 1));
			above = LoopAbove(plain[i], above);
		}

		var reach = plain.Count * LaneGap;
		foreach (var side in (ReadOnlySpan<List<int>>)[leftRows, rightRows])
		{
			for (var i = 0; i < side.Count; i++)
			{
				(_from[side[i]].LaneAt, _to[side[i]].LaneAt) = (Lane + (i * LaneGap), Lane + (i * LaneGap));
				(_from[side[i]].Inward, _to[side[i]].Inward) = (CornerRoom + (i * LaneGap), CornerRoom + (i * LaneGap));
				above = LoopAbove(side[i], above);
			}
		}

		card.Width = Math.Max(card.Width, 2 * (reach + CornerRoom + (Math.Max(leftRows.Count, rightRows.Count) * LaneGap)));
		double Room(List<int> side) => side.Count == 0 ? 0 : Lane + ((side.Count - 1) * LaneGap) + LaneMargin;
		var room = plan.Room with
		{
			Left = Math.Max(plan.Room.Left, Room(leftRows)),
			Right = Math.Max(plan.Room.Right, Room(rightRows)),
			Top = Math.Max(plan.Room.Top, above),
		};
		plan.Room = room;
	}

	// The height of a loop over the card, with its label on it. Returns where the next one starts.
	private double LoopAbove(int loop, double above)
	{
		_from[loop].Above = _to[loop].Above = above;
		var line = _lines[loop];
		return above + LaneGap + (!line.HasLabel ? 0 : LoopLabelGap + line.LabelHeight + (2 * ErLine.LabelPadY));
	}

	/// <summary>Keeps the ends at a card's top or bottom apart, and off its corners.</summary>
	private void SpreadAlong(int index, ErSide side)
	{
		var (card, ends) = (_cards[index], new List<Ending>());
		foreach (var ending in _endings[index])
		{
			if (ending.End.Row < 0 && ending.Side == side)
			{
				ends.Add(ending);
			}
		}

		if (ends.Count == 0)
		{
			return;
		}

		ends.Sort(static (a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.OtherX.CompareTo(b.OtherX));
		var isApart = ends[0].X >= card.X + LeastCorner && ends[^1].X <= card.Right - LeastCorner;
		for (var i = 1; i < ends.Count; i++)
		{
			isApart &= ends[i].X - ends[i - 1].X >= LeastGap;
		}

		if (isApart)
		{
			foreach (var ending in ends)
			{
				ending.At = ending.X;
			}

			return;
		}

		var corner = Math.Min(CornerRoom, card.Width / 2);
		var (low, high) = (card.X + corner, card.Right - corner);
		var gap = ends.Count == 1 ? 0 : Math.Min(LaneGap, (high - low) / (ends.Count - 1));
		for (var i = 0; i < ends.Count; i++)
		{
			ends[i].At = Math.Max(Math.Clamp(ends[i].X, low, high), i == 0 ? low : ends[i - 1].At + gap);
		}

		for (var i = ends.Count - 1; i >= 0; i--)
		{
			ends[i].At = Math.Min(ends[i].At, i == ends.Count - 1 ? high : ends[i + 1].At - gap);
		}
	}

	/// <summary>How far under the card's top the line meets a side of it.</summary>
	private static double Level(Ending ending, ErCard card) =>
		(ending.End.Row >= 0 ? card.Rows[ending.End.Row].Middle : card.HeadHeight / 2) + ending.Shift;

	/// <summary>Adds the points from where the engine's line comes to the card's collar to the card itself.</summary>
	private void Arrive(Ending ending, List<PathPoint> points)
	{
		var end = ending.End;
		end.Side = ending.Side;
		if (end.Card < 0)
		{
			end.Point = new PathPoint(ending.X, ending.Y);
			points.Add(end.Point);
			return;
		}

		var card = _cards[end.Card];
		if (ending.Side is ErSide.Top or ErSide.Bottom)
		{
			var isTop = ending.Side == ErSide.Top;
			var x = end.Row < 0 ? ending.At : ending.OnLeft ? card.X - Math.Max(Lane, ending.LaneAt) : card.Right + Math.Max(Lane, ending.LaneAt);
			if (Math.Abs(x - ending.X) < 0.5)
			{
				x = ending.X;
				points.Add(new PathPoint(x, ending.Y));
			}
			else if (_holds)
			{
				var level = isTop ? card.Y - SignRoom : card.Bottom + SignRoom;
				points.Add(new PathPoint(ending.X, ending.Y));
				points.Add(new PathPoint(ending.X, level));
				points.Add(new PathPoint(x, level));
			}
			else
			{
				points.Add(new PathPoint(x, ending.Y));
			}

			if (end.Row < 0)
			{
				end.Point = new PathPoint(x, isTop ? card.Y : card.Bottom);
			}
			else
			{
				end.Side = ending.OnLeft ? ErSide.Left : ErSide.Right;
				end.Point = new PathPoint(ending.OnLeft ? card.X : card.Right, card.Y + Level(ending, card));
				points.Add(new PathPoint(x, end.Point.Y));
			}
		}
		else
		{
			var isLeft = ending.Side == ErSide.Left;
			var y = card.Y + Level(ending, card);
			if (Math.Abs(y - ending.Y) < 0.5)
			{
				y = ending.Y;
				points.Add(new PathPoint(ending.X, y));
			}
			else if (_holds)
			{
				var x = isLeft ? card.X - SignRoom : card.Right + SignRoom;
				points.Add(new PathPoint(ending.X, ending.Y));
				points.Add(new PathPoint(x, ending.Y));
				points.Add(new PathPoint(x, y));
			}
			else
			{
				points.Add(new PathPoint(ending.X, y));
			}

			end.Point = new PathPoint(isLeft ? card.X : card.Right, y);
		}

		points.Add(end.Point);
	}

	private void Loop(int index)
	{
		var (line, from, to) = (_lines[index], _from[index], _to[index]);
		var card = _cards[line.From.Card];
		var (left, edge) = (from.OnLeft, from.OnLeft ? card.X : card.Right);
		var lane = left ? edge - from.LaneAt : edge + from.LaneAt;
		if (!_plans[line.From.Card].Sideways)
		{
			var (y1, y2) = (card.Y + Level(from, card), card.Y + Level(to, card));
			(line.From.Side, line.To.Side) = left ? (ErSide.Left, ErSide.Left) : (ErSide.Right, ErSide.Right);
			(line.From.Point, line.To.Point) = (new PathPoint(edge, y1), new PathPoint(edge, y2));
			line.Points = [line.From.Point, new PathPoint(lane, y1), new PathPoint(lane, y2), line.To.Point];
			var aside = LoopLabelGap + ErLine.LabelPadX + (line.LabelWidth / 2);
			(line.LabelX, line.LabelY) = (left ? lane - aside : lane + aside, (y1 + y2) / 2);
			return;
		}

		var top = card.Y - from.Above;
		line.LabelY = top - LoopLabelGap - ErLine.LabelPadY - (line.LabelHeight / 2);
		if (RowOf(index) < 0)
		{
			var middle = card.X + (card.Width / 2);
			(line.From.Side, line.To.Side) = (ErSide.Top, ErSide.Top);
			(line.From.Point, line.To.Point) = (new PathPoint(middle - from.LaneAt, card.Y), new PathPoint(middle + from.LaneAt, card.Y));
			line.Points = [line.From.Point, new PathPoint(line.From.Point.X, top), new PathPoint(line.To.Point.X, top), line.To.Point];
			line.LabelX = middle;
			return;
		}

		var atFrom = line.From.Row >= 0;
		var (row, head) = atFrom ? (from, to) : (to, from);
		var x = left ? edge + head.Inward : edge - head.Inward;
		head.End.Side = ErSide.Top;
		head.End.Point = new PathPoint(x, card.Y);
		row.End.Side = left ? ErSide.Left : ErSide.Right;
		row.End.Point = new PathPoint(edge, card.Y + Level(row, card));
		line.Points = [head.End.Point, new PathPoint(x, top), new PathPoint(lane, top), new PathPoint(lane, row.End.Point.Y), row.End.Point];
		if (atFrom)
		{
			line.Points.Reverse();
		}

		line.LabelX = left ? lane + (line.LabelWidth / 2) : lane - (line.LabelWidth / 2);
	}

	/// <summary>Puts the label in the middle of the line where the line is cut at a group and no longer comes past it.</summary>
	private static void KeepOnLine(ErLine line)
	{
		var (length, box) = (0.0, line.LabelBox);
		for (var i = 1; i < line.Points.Count; i++)
		{
			var (a, b) = (line.Points[i - 1], line.Points[i]);
			length += Length(a, b);

			// The part comes past the label when it crosses the box's middle from side to side, or from top to bottom.
			var down = (line.LabelY - a.Y) / (b.Y - a.Y);
			var across = (line.LabelX - a.X) / (b.X - a.X);
			if ((down is >= 0 and <= 1 && Math.Abs(a.X + ((b.X - a.X) * down) - line.LabelX) < box.Width / 2)
				|| (across is >= 0 and <= 1 && Math.Abs(a.Y + ((b.Y - a.Y) * across) - line.LabelY) < box.Height / 2))
			{
				return;
			}
		}

		var left = length / 2;
		for (var i = 1; i < line.Points.Count; i++)
		{
			var (a, b) = (line.Points[i - 1], line.Points[i]);
			var part = Length(a, b);
			if (part >= left && part > 0)
			{
				(line.LabelX, line.LabelY) = (a.X + ((b.X - a.X) * left / part), a.Y + ((b.Y - a.Y) * left / part));
				return;
			}

			left -= part;
		}
	}

	private static double Length(PathPoint a, PathPoint b) => Math.Sqrt(((b.X - a.X) * (b.X - a.X)) + ((b.Y - a.Y) * (b.Y - a.Y)));

	/// <summary>Takes out the steps of under a pixel or so that are left where two parts of an engine's route meet.</summary>
	private static void Straighten(List<PathPoint> points)
	{
		for (var i = 1; i + 2 < points.Count; i++)
		{
			var (before, from, to, after) = (points[i - 1], points[i], points[i + 1], points[i + 2]);
			var isDown = before.X == from.X && to.X == after.X && from.Y == to.Y && Math.Abs(to.X - from.X) < LeastStep;
			var isAcross = before.Y == from.Y && to.Y == after.Y && from.X == to.X && Math.Abs(to.Y - from.Y) < LeastStep;
			if (isDown == isAcross)
			{
				continue;
			}

			// The part that does not end at a card moves onto the other.
			var moves = i + 2 < points.Count - 1 ? (i + 1, i + 2, from) : i - 1 > 0 ? (i - 1, i, to) : (-1, -1, from);
			if (moves.Item1 >= 0)
			{
				var (first, second, onto) = moves;
				points[first] = isDown ? new PathPoint(onto.X, points[first].Y) : new PathPoint(points[first].X, onto.Y);
				points[second] = isDown ? new PathPoint(onto.X, points[second].Y) : new PathPoint(points[second].X, onto.Y);
			}
		}
	}

	/// <summary>The line without the points that do not turn it.</summary>
	private static List<PathPoint> Simple(List<PathPoint> points)
	{
		var simple = new List<PathPoint>(points.Count);
		foreach (var point in points)
		{
			if (simple.Count > 0 && Math.Abs(simple[^1].X - point.X) < 0.01 && Math.Abs(simple[^1].Y - point.Y) < 0.01)
			{
				continue;
			}

			if (simple.Count > 1 && IsStraight(simple[^2], simple[^1], point))
			{
				simple[^1] = point;
				continue;
			}

			simple.Add(point);
		}

		return simple;
	}

	private static bool IsStraight(PathPoint a, PathPoint b, PathPoint c)
	{
		var (x1, y1, x2, y2) = (b.X - a.X, b.Y - a.Y, c.X - b.X, c.Y - b.Y);
		return Math.Abs((x1 * y2) - (y1 * x2)) < 0.01 * (Math.Abs(x1) + Math.Abs(y1)) * (Math.Abs(x2) + Math.Abs(y2)) && (x1 * x2) + (y1 * y2) >= 0;
	}

	/// <summary>The room around a card that belongs to it.</summary>
	private readonly struct Inset(double left, double top, double right, double bottom)
	{
		public double Left { get; init; } = left;

		public double Top { get; init; } = top;

		public double Right { get; init; } = right;

		public double Bottom { get; init; } = bottom;
	}

	/// <summary>What is decided about a card between the two layouts.</summary>
	private sealed class Plan(Inset room)
	{
		public Inset Room { get; set; } = room;

		/// <summary>The room at each side past <see cref="Room"/>, for the title of a group around the card.</summary>
		public double Aside { get; set; }

		/// <summary>Whether the card's lines come from the left and the right.</summary>
		public bool Sideways { get; private set; }

		/// <summary>Whether the lines that come from a side have their levels.</summary>
		public bool IsArranged { get; set; }

		/// <summary>Sets the flow, and the collar where its lines come to the card.</summary>
		public void Turn(bool sideways, bool holds)
		{
			Sideways = sideways;
			if (holds)
			{
				Room = sideways ? new Inset(Collar, 0, Collar, 0) : new Inset(0, Collar, 0, Collar);
			}
		}
	}

	/// <summary>An end of a line while it is placed.</summary>
	private sealed class Ending(ErEnd end)
	{
		public ErEnd End { get; } = end;

		/// <summary>The side of the card's box the engine's line comes to, and where.</summary>
		public ErSide Side { get; set; }

		public double X { get; set; }

		public double Y { get; set; }

		/// <summary>The middle of what the line's other end is at.</summary>
		public double OtherX { get; set; }

		public double OtherY { get; set; }

		/// <summary>Whether the lane is at the card's left, and not at its right.</summary>
		public bool OnLeft { get; set; }

		/// <summary>How far from the card the lane is, or 0 without one. For a loop over the card, half its width.</summary>
		public double LaneAt { get; set; }

		/// <summary>How far under the middle of the row, or of the table's name, the line meets the card.</summary>
		public double Shift { get; set; }

		/// <summary>Where a line meets the card's top or bottom.</summary>
		public double At { get; set; }

		/// <summary>How far over the card a loop goes.</summary>
		public double Above { get; set; }

		/// <summary>How far from the card's corner a loop to a row leaves its top.</summary>
		public double Inward { get; set; }
	}
}
