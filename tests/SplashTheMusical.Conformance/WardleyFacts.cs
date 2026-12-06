using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Wardley;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s Wardley extractor over <see cref="WardleyData"/>: the title, the size, the stages and their
/// boundaries, then each node, link, trend, pipeline, note, annotation, the annotations position, accelerators and
/// deaccelerators. The title is what the extractor's <c>decode</c> makes of the db's. The extractor reads a db that
/// <c>getDiagramFromText</c> fills without the front matter, so only a <c>title</c> statement gives one. The other texts
/// are the db's as they are, so an entity code such as <c>#quot;</c> is mermaid.js's placeholder for it.
/// </summary>
internal static class WardleyFacts
{
	public static void Add(List<string> facts, WardleyDocument document, string svg)
	{
		var data = WardleyData.Build(document);
		var shown = new List<string>();
		if (document.DiagramTitle is { Length: > 0 } title)
		{
			var decoded = FlowchartLabels.HtmlTextOf(FlowchartLabels.Sanitized(title));
			facts.Add(ConfigLines.Line("title", decoded));
			shown.Add(decoded);
		}

		if (data.Size is { } size)
		{
			facts.Add(ConfigLines.Line("size", Number(size.Width), Number(size.Height)));
		}

		for (var i = 0; i < data.Stages.Count; i++)
		{
			facts.Add(ConfigLines.Line("stage", i.ToString(System.Globalization.CultureInfo.InvariantCulture), Db(data.Stages[i])));
			shown.Add(Db(data.Stages[i]));
		}

		if (data.StageBoundaries.Count > 0)
		{
			facts.Add(ConfigLines.Line("boundaries", string.Join(',', data.StageBoundaries.Select(Number))));
		}

		foreach (var node in data.Nodes)
		{
			facts.Add(ConfigLines.Line(
				"node",
				Db(node.Id),
				Db(node.Label),
				node.ClassName,
				Number(node.X),
				Number(node.Y),
				node.LabelOffsetX is { } x ? Number(x) : "",
				node.LabelOffsetY is { } y ? Number(y) : "",
				node.Inertia == true ? "yes" : "",
				node.SourceStrategy is { } strategy ? strategy.ToString().ToLowerInvariant() : "",
				node.IsPipelineParent ? "yes" : ""));
			shown.Add(Db(node.Label));
		}

		foreach (var link in data.Links)
		{
			var flow = link.Flow switch
			{
				WardleyFlow.Forward => "forward",
				WardleyFlow.Backward => "backward",
				WardleyFlow.Both => "bidirectional",
				_ => "none",
			};
			facts.Add(ConfigLines.Line("link", Db(link.Source), Db(link.Target), link.Dashed ? "yes" : "", flow, link.Label is { } label ? Db(label) : ""));
			if (link.Label is { } shownLabel)
			{
				shown.Add(Db(shownLabel));
			}
		}

		foreach (var trend in data.Trends)
		{
			facts.Add(ConfigLines.Line("trend", Db(trend.NodeId), Number(trend.TargetX), Number(trend.TargetY)));
		}

		foreach (var pipeline in data.Pipelines)
		{
			facts.Add(ConfigLines.Line("pipeline", Db(pipeline.NodeId), string.Join(',', pipeline.ComponentIds.Select(Db))));
		}

		foreach (var note in data.Notes)
		{
			facts.Add(ConfigLines.Line("note", Db(note.Text), Number(note.X), Number(note.Y)));
			shown.Add(Db(note.Text));
		}

		foreach (var annotation in data.Annotations)
		{
			facts.Add(ConfigLines.Line("annotation", JsNumber.ToString(annotation.Number), Number(annotation.X), Number(annotation.Y), Db(annotation.Text)));
			shown.Add(Db(annotation.Text));
		}

		if (data.AnnotationsBox is { } box)
		{
			facts.Add(ConfigLines.Line("annotations", Number(box.X), Number(box.Y)));
		}

		foreach (var accelerator in data.Accelerators)
		{
			facts.Add(ConfigLines.Line("accelerator", Db(accelerator.Text), Number(accelerator.X), Number(accelerator.Y)));
			shown.Add(Db(accelerator.Text));
		}

		foreach (var deaccelerator in data.Deaccelerators)
		{
			facts.Add(ConfigLines.Line("deaccelerator", Db(deaccelerator.Text), Number(deaccelerator.X), Number(deaccelerator.Y)));
			shown.Add(Db(deaccelerator.Text));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	private static string Number(double value) => StmFactsProvider.Number(value);

	/// <summary>
	/// The text as the db holds it: each <c>#name;</c> and <c>#123;</c> of <paramref name="text"/> as <c>encodeEntities</c>
	/// writes it, <c>ﬂ°name¶ß</c> and <c>ﬂ°°123¶ß</c>.
	/// </summary>
	internal static string Db(string text)
	{
		if (!text.Contains('#', StringComparison.Ordinal))
		{
			return text;
		}

		var output = new StringBuilder(text.Length + 8);
		var at = 0;
		while (at < text.Length)
		{
			var end = at + 1;
			while (text[at] == '#' && end < text.Length && FlowchartText.IsWordChar(text[end]))
			{
				end++;
			}

			if (text[at] != '#' || end == at + 1 || end == text.Length || text[end] != ';')
			{
				output.Append(text[at]);
				at++;
				continue;
			}

			var inner = text.AsSpan(at + 1, end - at - 1);
			output.Append(inner.ContainsAnyExceptInRange('0', '9') ? "ﬂ°" : "ﬂ°°").Append(inner).Append("¶ß");
			at = end + 1;
		}

		return output.ToString();
	}
}
