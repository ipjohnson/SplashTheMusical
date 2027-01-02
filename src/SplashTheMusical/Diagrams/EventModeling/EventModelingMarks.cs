using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>
/// The notes above the statements of an event model. mermaid.js draws the frames alone, so a note above another
/// statement stands at a frame: an entity's at the first frame with the entity, a data block's at the first frame that
/// names it, and that of a <c>note</c> or a <c>gwt</c> at the frame it is on.
/// </summary>
internal static class EventModelingMarks
{
	public static List<PartNote> Notes(EventModelingDocument document)
	{
		var notes = new List<PartNote>();
		foreach (var above in document.EntityAnnotations ?? [])
		{
			if (above.Index < document.Entities.Count)
			{
				var entity = document.Entities[above.Index];
				Add(notes, above.Annotations, document.Frames.Find(frame => frame.EntityIdentifier == entity), EventModelingLayoutStep.ExtractName(entity));
			}
		}

		foreach (var frame in document.Frames)
		{
			Add(notes, frame.Annotations, frame, "");
		}

		foreach (var data in document.Data)
		{
			Add(notes, data.Annotations, document.Frames.Find(frame => frame.DataReference == data.Name), data.Name);
		}

		foreach (var note in document.Notes)
		{
			Add(notes, note.Annotations, document.Frames.Find(frame => frame.Name == note.Frame), note.Frame);
		}

		foreach (var gwt in document.Gwts)
		{
			Add(notes, gwt.Annotations, document.Frames.Find(frame => frame.Name == gwt.Frame), gwt.Frame);
		}

		return notes;
	}

	public static MarkSurroundings Surroundings(EventModelingLayout layout, ITextMeasurer measurer)
	{
		var around = new MarkSurroundings();
		foreach (var lane in layout.Lanes)
		{
			AddText(lane.Label, LaneLabelX, lane.Y + LaneLabelY, bold: true, centred: false);
		}

		foreach (var box in layout.Boxes)
		{
			around.Shapes.Add((box.Name, EventModelingAnimation.Bounds(box)));
			foreach (var line in box.Lines)
			{
				AddText(line.Text, line.X, line.Y, line.Bold, centred: line.Bold);
			}
		}

		foreach (var relation in layout.Relations)
		{
			around.AddLine(relation.X1, relation.Y1, relation.X2, relation.Y2);
			around.Shapes.Add((null, new ShapeBounds(relation.X2 - ArrowReach, relation.Y2 - ArrowReach, relation.X2 + ArrowReach, relation.Y2 + ArrowReach)));
		}

		return around;

		void AddText(string text, double x, double baseline, bool bold, bool centred)
		{
			if (text.Length > 0)
			{
				var metrics = measurer.Measure(text, new FontSpec(layout.FontFamily, EventModelingLayoutStep.FontSize, bold ? 700 : 400));
				var left = centred ? x - (metrics.Width / 2) : x;
				around.Texts.Add(new ShapeBounds(left, baseline - metrics.Ascent, left + metrics.Width, baseline + metrics.Descent));
			}
		}
	}

	// Where EventModelingRenderer writes a lane's label.
	private const double LaneLabelX = 30;
	private const double LaneLabelY = 30;

	// How far the arrowhead reaches from the end of a relation.
	private const double ArrowReach = 8;

	/// <param name="frame">The frame the mark stands at, or <c>null</c> for a note about what no frame draws.</param>
	/// <param name="name">What a note without a frame is under.</param>
	private static void Add(List<PartNote> notes, IReadOnlyList<MermaidAnnotation> annotations, EventModelingFrame? frame, string name)
	{
		if (annotations.Count > 0)
		{
			// No frame has the id of an empty name, so the note stands under the picture without a number.
			var element = new AnimationElement(frame?.Name ?? "", AnimationElementKind.Node);
			PartNote.Add(notes, annotations, element, frame is null ? name : EventModelingLayoutStep.ExtractName(frame.EntityIdentifier));
		}
	}
}
