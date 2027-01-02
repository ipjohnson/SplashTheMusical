using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>
/// The notes above the effect and the causes of an Ishikawa diagram, and where their marks stand: on the curve of the
/// head, half over the edge of a cause's label box, and beside the text of a bone.
/// </summary>
internal static class IshikawaMarks
{
	// The points the head's outline is read at, along the curve and along its straight edge.
	private const int OutlinePoints = 64;

	// What a mark leaves free around the text of a bone, where many stand close together.
	private const double TextRoom = 1;

	public static List<PartNote> Notes(IshikawaDocument document)
	{
		var notes = new List<PartNote>();
		Dictionary<IshikawaNode, string>? ids = null;
		if (document.Root is { } root)
		{
			Walk(root);
		}

		return notes;

		void Walk(IshikawaNode node)
		{
			if (node.Annotations.Count > 0)
			{
				ids ??= IshikawaAnimation.Ids(document);
				PartNote.Add(notes, node.Annotations, new AnimationElement(ids[node], AnimationElementKind.Node), IshikawaLayoutStep.Shown(IshikawaLayoutStep.DbText(node.Text)));
			}

			foreach (var child in node.Children)
			{
				Walk(child);
			}
		}
	}

	public static MarkPlace? Place(IshikawaLayout layout, PartNote note)
	{
		if (layout.Drawing is not { } drawing)
		{
			return null;
		}

		var id = note.Element.Id;
		if (layout.IdOf(drawing.Head.Node) == id)
		{
			return OnHead(drawing.Head);
		}

		foreach (var pair in drawing.Pairs)
		{
			foreach (var branch in pair.Branches)
			{
				if (layout.IdOf(branch.Node) == id)
				{
					return MarkPlace.Around(IshikawaAnimation.Bounds(branch.LabelBox));
				}

				foreach (var bone in branch.Bones)
				{
					if (layout.IdOf(bone.Node) == id)
					{
						return MarkPlace.Beside(IshikawaAnimation.Bounds(bone.Label.Box));
					}
				}
			}
		}

		return null;
	}

	public static MarkSurroundings Surroundings(IshikawaLayout layout)
	{
		var around = new MarkSurroundings();
		if (layout.Drawing is not { } drawing)
		{
			return around;
		}

		var head = drawing.Head;
		var label = head.Label.Box;
		around.Texts.Add(new ShapeBounds(label.X + head.LabelDx, label.Y + head.LabelDy + head.Y, label.Right + head.LabelDx, label.Bottom + head.LabelDy + head.Y));
		around.Shapes.Add((layout.IdOf(head.Node), IshikawaAnimation.Bounds(head.Box)));
		Add(drawing.Spine);
		foreach (var pair in drawing.Pairs)
		{
			foreach (var branch in pair.Branches)
			{
				Add(branch.Line);
				around.Texts.Add(IshikawaAnimation.Bounds(branch.Label.Box));
				around.Shapes.Add((layout.IdOf(branch.Node), IshikawaAnimation.Bounds(branch.LabelBox)));
				foreach (var bone in branch.Bones)
				{
					Add(bone.Line);
					var text = IshikawaAnimation.Bounds(bone.Label.Box);
					around.Texts.Add(new ShapeBounds(text.MinX - TextRoom, text.MinY - TextRoom, text.MaxX + TextRoom, text.MaxY + TextRoom));
				}
			}
		}

		return around;

		void Add(IshikawaLine line) => around.AddLine(line.X1, line.Y1, line.X2, line.Y2);
	}

	/// <summary>On the curve that <see cref="IshikawaRenderer"/> draws from the bottom of the head's straight edge to its top.</summary>
	private static MarkPlace OnHead(IshikawaHead head)
	{
		var half = head.Height / 2;
		var reach = head.Width * 2.4;
		var outline = new List<ShapePoint>(2 * OutlinePoints);
		for (var i = 0; i < OutlinePoints; i++)
		{
			var t = (double)i / OutlinePoints;
			outline.Add(new ShapePoint(2 * t * (1 - t) * reach, head.Y + (half * (1 - (2 * t)))));
		}

		for (var i = 0; i < OutlinePoints; i++)
		{
			outline.Add(new ShapePoint(0, head.Y - half + (head.Height * i / OutlinePoints)));
		}

		return MarkPlace.OnOutline(new ShapeBounds(0, head.Y - half, reach / 2, head.Y + half), outline);
	}
}
