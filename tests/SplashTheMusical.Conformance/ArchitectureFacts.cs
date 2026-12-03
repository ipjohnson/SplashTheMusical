using SplashTheMusical.Diagrams.Architecture;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s architecture extractor over the document, as <c>architectureDb.ts</c> keeps it: each group,
/// service and junction with its parent, the icon of each group and service that has one, the icon text of each service
/// whose text is not empty, and each edge with its sides, arrowheads, <c>{group}</c> ends and title. The shown labels
/// are the group and service titles. Text is what the extractor's <c>decode</c> makes of the db's.
/// </summary>
internal static class ArchitectureFacts
{
	public static void Add(List<string> facts, ArchitectureDocument document, string svg)
	{
		var shown = new List<string>();
		foreach (var group in document.Groups)
		{
			facts.Add(ConfigLines.Line("group", group.Id, Decode(group.Title), group.Parent ?? ""));
			shown.Add(Decode(group.Title));
			if (group.Icon is { Length: > 0 } icon)
			{
				facts.Add(ConfigLines.Line("icon", group.Id, icon));
			}
		}

		foreach (var service in document.Services)
		{
			facts.Add(ConfigLines.Line("service", service.Id, Decode(service.Title), service.Parent ?? ""));
			shown.Add(Decode(service.Title));
			if (service.Icon is { Length: > 0 } icon)
			{
				facts.Add(ConfigLines.Line("icon", service.Id, icon));
			}

			if (service.IconText is { Length: > 0 } iconText)
			{
				facts.Add(ConfigLines.Line("icon-text", service.Id, Decode(iconText)));
			}
		}

		foreach (var junction in document.Junctions)
		{
			facts.Add(ConfigLines.Line("junction", junction.Id, junction.Parent ?? ""));
		}

		foreach (var edge in document.Edges)
		{
			facts.Add(ConfigLines.Line(
				"edge",
				edge.LhsId,
				Letter(edge.LhsDir),
				edge.RhsId,
				Letter(edge.RhsDir),
				edge.LhsInto ? "arrow" : "none",
				edge.RhsInto ? "arrow" : "none",
				edge.LhsGroup || edge.RhsGroup ? "group" : "",
				Decode(edge.Title)));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	private static string Letter(ArchitectureDirection direction) =>
		direction switch
		{
			ArchitectureDirection.Left => "L",
			ArchitectureDirection.Right => "R",
			ArchitectureDirection.Top => "T",
			_ => "B",
		};

	private static string Decode(string? text) => text is null ? "" : FlowchartLabels.HtmlTextOf(text);
}
