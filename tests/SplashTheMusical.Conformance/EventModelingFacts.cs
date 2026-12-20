using SplashTheMusical.Diagrams.EventModeling;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s eventmodeling extractor over <see cref="EventModelingState"/>: no title, because the db's
/// <c>getDiagramTitle</c> gives none even for a front matter title, each lane with its index and label and no namespace, which the db never stores, each frame with its
/// index, name, entity type as written, entity identifier, lane and inline data, and each relation by its frames'
/// names. The inline data is the db's, with mermaid.js's entity placeholders in it.
/// </summary>
internal static class EventModelingFacts
{
	public static void Add(List<string> facts, EventModelingDocument document, string svg)
	{
		var shown = new List<string>();
		var state = EventModelingState.Of(document);
		foreach (var lane in state.Lanes)
		{
			facts.Add(ConfigLines.Line("lane", Number(lane.Index), Decode(lane.Label)));
			shown.Add(Decode(lane.Label));
		}

		for (var i = 0; i < document.Frames.Count; i++)
		{
			var frame = document.Frames[i];
			facts.Add(ConfigLines.Line(
				"frame",
				Number(i),
				frame.Name,
				EventModelingLexer.EntityTypeName(frame.EntityType),
				frame.EntityIdentifier,
				Number(state.BoxLanes[i]),
				frame.DataInline is { } inline ? EventModelingLayoutStep.Encoded(inline) : ""));
			shown.Add(frame.EntityIdentifier);
		}

		foreach (var relation in state.Relations)
		{
			facts.Add(ConfigLines.Line("relation", document.Frames[relation.Source].Name, document.Frames[relation.Target].Name));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's boxes over <see cref="EventModelingLayout"/>: each lane's group, which its <c>rect</c> bounds, by
	/// its index, each frame's group, which its <c>rect</c> bounds, by the frame's index, and each relation's path by its
	/// frames' names. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, EventModelingDocument document, EventModelingLayout layout)
	{
		foreach (var lane in layout.Lanes)
		{
			boxes.Add(StmFactsProvider.Box("lane", Number(lane.Index), 0, lane.Y, layout.LaneWidth, lane.Height));
		}

		foreach (var box in layout.Boxes)
		{
			boxes.Add(StmFactsProvider.Box("frame", Number(box.Index), box.X, box.Y, box.Width, box.Height));
		}

		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var relation in layout.Relations)
		{
			var name = $"{document.Frames[relation.Source].Name} --> {document.Frames[relation.Target].Name}";
			var count = names[name] = names.GetValueOrDefault(name) + 1;
			boxes.Add(StmFactsProvider.Box(
				"relation",
				count > 1 ? $"{name} #{count}" : name,
				Math.Min(relation.X1, relation.X2),
				Math.Min(relation.Y1, relation.Y2),
				Math.Abs(relation.X2 - relation.X1),
				Math.Abs(relation.Y2 - relation.Y1)));
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	private static string Number(int value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
