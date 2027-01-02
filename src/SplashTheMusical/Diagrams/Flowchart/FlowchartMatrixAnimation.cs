using System.Globalization;
using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// What an animation plays on a flowchart drawn as a matrix. A node is its name before its row, with the name over its column
/// as a <see cref="FollowerKind.Mirrors"/> follower and its two counts as one that fades with it. A subgraph is its
/// band, a follower that no <c>scale</c> moves off the grid, and a line around its cells that grows instead. An edge is its cell, whose outline is the path that a highlight and a role are drawn along.
/// </summary>
internal static class FlowchartMatrixAnimation
{
	/// <summary>The width of a role, a drawing and a ghost of a cell, which stand in the room between the cell and the lines around it.</summary>
	public const double OutlineWidth = 3;

	/// <summary>The id of the follower that is the name over the column of the node with the id.</summary>
	public static string ColumnId(string node) => node + "~column";

	/// <summary>The id of the follower that is the bar, the title, the outline of the cells and the line beside the names of the subgraph with the id.</summary>
	public static string BandId(string subgraph) => subgraph + "~band";

	/// <summary>The id of the follower that is the line which grows around the cells of the subgraph with the id while it is highlighted.</summary>
	public static string OutlineId(string subgraph) => subgraph + "~outline";

	/// <summary>
	/// The followers of the nodes and the subgraphs of <paramref name="elements"/>, since a subgraph that an edge ends at has a
	/// row too. Such a subgraph is an element as a node as well, which a target's name finds first, so its followers have that one
	/// as their leader.
	/// </summary>
	public static List<ScopeFollower> Followers(IReadOnlyList<ScopeElement> elements)
	{
		ArgumentNullException.ThrowIfNull(elements);
		var leaders = new Dictionary<string, ScopeElement>(StringComparer.Ordinal);
		var followers = new List<ScopeFollower>();
		foreach (var element in elements)
		{
			if (element.Element.Kind is not (AnimationElementKind.Node or AnimationElementKind.Group))
			{
				continue;
			}

			var id = element.Element.Id;
			if (leaders.TryAdd(id, element))
			{
				followers.Add(new ScopeFollower(new AnimationElement(ColumnId(id), AnimationElementKind.Node), element, FollowerKind.Mirrors));
				followers.Add(new ScopeFollower(new AnimationElement(AnimationFollowers.TextsId(id), AnimationElementKind.Node), element));
			}

			if (element.Element.Kind == AnimationElementKind.Group)
			{
				followers.Add(new ScopeFollower(new AnimationElement(BandId(id), AnimationElementKind.Group), leaders[id], FollowerKind.Stays));
				followers.Add(new ScopeFollower(new AnimationElement(OutlineId(id), AnimationElementKind.Node), leaders[id], FollowerKind.Outlines));
			}
		}

		return followers;
	}

	/// <summary>A subgraph's bar, and an edge's outlines with the colours of its cells. A name has no paint of its own.</summary>
	public static AnimationTarget Target(FlowchartMatrixDrawing drawing, AnimationElement element)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		foreach (var band in drawing.Bands)
		{
			if (element.Kind == AnimationElementKind.Group && element.Id == BandId(band.Id))
			{
				return new AnimationTarget(drawing.Colors.Band, "transparent", null);
			}
		}

		if (element.Kind != AnimationElementKind.Edge)
		{
			return new AnimationTarget("transparent", "transparent", null);
		}

		if (!drawing.CellsOf.TryGetValue(element.Id, out var cells))
		{
			return default;
		}

		var path = new StringBuilder();
		foreach (var cell in cells)
		{
			path.Append(Outline(cell.Box, OutlineWidth / 2));
		}

		return new AnimationTarget(null, FlowchartMatrixRenderer.LineOf(drawing.Colors, cells[0]), path.ToString(), OutlineWidth)
		{
			Highlight = drawing.Colors.Tones[DiagramTone.Plain].Text,
		};
	}

	/// <summary>
	/// The outline of a cell, <paramref name="room"/> outside its box. It starts at the corner at the bottom left and runs up
	/// first, so its middle is the corner at the top right, where a cut's cross leaves the mark in the cell free.
	/// </summary>
	public static string Outline(ShapeBounds box, double room)
	{
		const double Radius = 3;
		var (left, top, right, bottom) = (Round(box.MinX - room), Round(box.MinY - room), Round(box.MaxX + room), Round(box.MaxY + room));
		var (x1, y1, x2, y2) = (Round(left + Radius), Round(top + Radius), Round(right - Radius), Round(bottom - Radius));
		return string.Create(
			CultureInfo.InvariantCulture,
			$"M{left},{y2}L{left},{y1}Q{left},{top} {x1},{top}L{x2},{top}Q{right},{top} {right},{y1}L{right},{y2}Q{right},{bottom} {x2},{bottom}L{x1},{bottom}Q{left},{bottom} {left},{y2}");
	}

	/// <summary>The room that a callout's leader leaves before a name.</summary>
	private const double Room = 4;

	/// <summary>The name before a node's row, a subgraph's band, or an edge's cells.</summary>
	public static AttentionPlace? Place(FlowchartMatrixDrawing drawing, AnimationElement element)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		if (element.Kind == AnimationElementKind.Edge)
		{
			if (!drawing.CellsOf.TryGetValue(element.Id, out var cells))
			{
				return null;
			}

			var box = ShapeBounds.None;
			foreach (var cell in cells)
			{
				box = box.Union(cell.Box);
			}

			return new AttentionPlace(box, cells[0].Box);
		}

		if (element.Kind == AnimationElementKind.Group && BandOf(drawing, element.Id) is { IsEmpty: false } band)
		{
			return new AttentionPlace(band, band);
		}

		foreach (var node in drawing.Nodes)
		{
			if (node.Id == element.Id)
			{
				var name = node.Row.Box;
				foreach (var mark in drawing.Marks)
				{
					name = mark.Owner == node.Id ? name.Union(mark.Box) : name;
				}

				var box = new ShapeBounds(name.MinX - Room, name.MinY, name.MaxX + Room, name.MaxY);
				return new AttentionPlace(box, box);
			}
		}

		return null;
	}

	/// <summary>The rows of a subgraph with its title, in one box where they stand apart, or <see cref="ShapeBounds.None"/>.</summary>
	public static ShapeBounds BandOf(FlowchartMatrixDrawing drawing, string id)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		var box = ShapeBounds.None;
		foreach (var band in drawing.Bands)
		{
			if (band.Id == id)
			{
				box = box.Union(band.Bar).Union(band.Block);
			}
		}

		return box;
	}

	/// <summary>The boxes of the names, the titles, their marks, the counts and the captions.</summary>
	public static List<ShapeBounds> TextBoxes(FlowchartMatrixDrawing drawing)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		var boxes = new List<ShapeBounds>();
		foreach (var band in drawing.Bands)
		{
			if (band.Title is { } title)
			{
				boxes.Add(title.Box);
			}
		}

		foreach (var node in drawing.Nodes)
		{
			boxes.AddRange([node.Row.Box, node.Column.Box, node.RowCount.Box, node.ColumnCount.Box]);
		}

		foreach (var mark in drawing.Marks)
		{
			boxes.Add(mark.Box);
		}

		foreach (var caption in drawing.Captions)
		{
			boxes.Add(caption.Box);
		}

		return boxes;
	}

	/// <summary>The room that the badges, the counts and the meters after the rows take.</summary>
	public static ShapeBounds StatesBox(FlowchartMatrixDrawing drawing, AnimationStates states, Func<string, double> pillWidth)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(states);
		var box = ShapeBounds.None;
		foreach (var node in drawing.Nodes)
		{
			if (states.Of(node.Id) is { Count: > 0 } overlays)
			{
				box = box.Union(new StateRow(overlays, drawing.Right, Middle(node), pillWidth).Bounds);
			}
		}

		return box;
	}

	/// <summary>The height of the middle of a node's row.</summary>
	public static double Middle(FlowchartMatrixNode node)
	{
		ArgumentNullException.ThrowIfNull(node);
		return Round((node.Row.Box.MinY + node.Row.Box.MaxY) / 2);
	}

	private static double Round(double value) => FrameLayout.Round(value);
}
