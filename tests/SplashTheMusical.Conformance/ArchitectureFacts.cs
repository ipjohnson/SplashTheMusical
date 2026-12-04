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

	/// <summary>
	/// The extractor's boxes over <see cref="ArchitectureLayout"/>: each group's dashed box, each service's icon and
	/// title, each junction's square and each edge's path, named by its ends. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, ArchitectureLayout layout)
	{
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		void Add(string kind, string name, ArchitectureBox box)
		{
			var key = kind + "\t" + name;
			var n = names.GetValueOrDefault(key) + 1;
			names[key] = n;
			boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{name} #{n}" : name, box.X, box.Y, box.Width, box.Height));
		}

		foreach (var group in layout.Groups)
		{
			Add("group", group.Id, group.Box);
		}

		foreach (var service in layout.Services)
		{
			Add("service", service.Id, service.Box);
		}

		foreach (var junction in layout.Junctions)
		{
			Add("junction", junction.Id, junction.Box);
		}

		foreach (var edge in layout.Edges)
		{
			Add("edge", $"{edge.Source} --> {edge.Target}", edge.Box);
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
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
