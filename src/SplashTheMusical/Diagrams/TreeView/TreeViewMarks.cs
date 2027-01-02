using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// The notes above the rows of a tree view, and where their marks stand: after the name, or after the description where
/// the description leaves no room.
/// </summary>
internal static class TreeViewMarks
{
	private const double Radius = NumberedMark.Height / 2;

	public static List<PartNote> Notes(TreeViewDocument document)
	{
		var notes = new List<PartNote>();
		Dictionary<TreeViewNode, string>? ids = null;
		Walk(document.Nodes);
		return notes;

		void Walk(List<TreeViewNode> nodes)
		{
			foreach (var node in nodes)
			{
				if (node.Annotations.Count > 0)
				{
					ids ??= TreeViewAnimation.Ids(document);
					PartNote.Add(notes, node.Annotations, new AnimationElement(ids[node], AnimationElementKind.Node), TreeViewLayoutStep.Shown(node.Name));
				}

				Walk(node.Children);
			}
		}
	}

	public static MarkPlace? Place(TreeViewLayout layout, PartNote note)
	{
		foreach (var part in layout.Parts)
		{
			if (part is not TreeViewRow row || row.Owner != note.Element.Id)
			{
				continue;
			}

			var box = Bounds(row.Box);
			var spots = new List<MarkSpot>();
			foreach (var right in (ReadOnlySpan<double>)[box.MaxX, Bounds(row.Texts[^1]).MaxX + 4])
			{
				spots.Add(new MarkSpot(right + Radius, row.CenterY, MarkAlign.First));
			}

			spots.AddRange(MarkPlace.Beside(box).Spots);
			return new MarkPlace(box, spots);
		}

		return null;
	}

	public static MarkSurroundings Surroundings(TreeViewLayout layout)
	{
		var around = new MarkSurroundings();
		foreach (var part in layout.Parts)
		{
			if (part is TreeViewRow row)
			{
				foreach (var text in row.Texts)
				{
					around.Texts.Add(Bounds(text));
				}
			}
			else if (part is TreeViewLine line)
			{
				around.AddLine(line.X1, line.Y1, line.X2, line.Y2);
			}
		}

		return around;
	}

	private static ShapeBounds Bounds(TreeViewBox box) => new(box.X, box.Y, box.X + box.Width, box.Y + box.Height);
}
