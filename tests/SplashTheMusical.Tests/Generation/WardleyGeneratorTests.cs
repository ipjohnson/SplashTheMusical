using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Wardley;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="WardleyGenerator"/> reaches every statement, every port, arrow and strategy, names written bare and
/// quoted, and an <c>evolve</c> of no node, and makes only documents <c>populateDb</c> accepts.
/// </summary>
public class WardleyGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var refused = 0;
		WardleyGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string>();
				if (WardleyParser.PopulateError(document) is not null)
				{
					Interlocked.Increment(ref refused);
				}

				parts.Add(document.DiagramTitle switch { null => "no title", "" => "empty title", _ => "title" });
				if (document.AccessibilityTitle is not null)
				{
					parts.Add("accTitle");
				}

				if (document.AccessibilityDescription is { } description)
				{
					parts.Add(description.Contains('\n', StringComparison.Ordinal) ? "accDescr block" : "accDescr");
				}

				if (document.Size is not null)
				{
					parts.Add("size");
				}

				foreach (var stage in document.Stages)
				{
					parts.Add("stage");
					if (stage.Boundary is not null)
					{
						parts.Add("boundary");
					}

					if (stage.SecondName is not null)
					{
						parts.Add("second name");
					}
				}

				var names = document.Anchors.Select(a => a.Name).Concat(document.Components.Select(c => c.Name)).ToList();
				foreach (var name in names)
				{
					parts.Add(Bare(name) ? "bare name" : "quoted name");
				}

				parts.AddRange(document.Anchors.Select(_ => "anchor"));
				foreach (var component in document.Components)
				{
					parts.Add("component");
					parts.Add(component.Strategy?.ToString() ?? "no strategy");
					if (component.Inertia)
					{
						parts.Add("inertia");
					}

					if (component.Label is { } label)
					{
						parts.Add(double.IsNegative(label.X) || double.IsNegative(label.Y) ? "negative offset" : "offset");
					}

					if (component.Visibility > 1 || component.Evolution > 1)
					{
						parts.Add("percentage");
					}
				}

				foreach (var pipeline in document.Pipelines)
				{
					parts.Add("pipeline");
					if (pipeline.Components.Any(c => c.Label is not null))
					{
						parts.Add("pipeline offset");
					}
				}

				foreach (var link in document.Links)
				{
					parts.Add(link.Arrow?.ToString() ?? "no arrow");
					if (link.ArrowFlow is { } flow)
					{
						parts.Add("flow " + flow);
					}

					if (link.FromPort is { } from)
					{
						parts.Add("from port " + from);
					}

					if (link.ToPort is { } to)
					{
						parts.Add("to port " + to);
					}

					parts.Add(link.Label switch { null => "no link label", "" => "empty link label", _ => "link label" });
				}

				foreach (var evolve in document.Evolves)
				{
					parts.Add(names.Contains(evolve.Component) ? "evolve" : "evolve of no node");
				}

				parts.AddRange(document.Notes.Select(_ => "note"));
				parts.AddRange(document.Annotations.Select(_ => "annotation"));
				parts.AddRange(document.Accelerators.Select(_ => "accelerator"));
				parts.AddRange(document.Deaccelerators.Select(_ => "deaccelerator"));
				if (document.AnnotationsBox is not null)
				{
					parts.Add("annotations");
				}

				lock (seen)
				{
					seen.UnionWith(parts);
				}
			},
			iter: 3_000);

		string[] expected =
		[
			"no title", "empty title", "title", "accTitle", "accDescr", "accDescr block", "size", "stage", "boundary", "second name",
			"bare name", "quoted name", "anchor", "component", "Build", "Buy", "Outsource", "Market", "no strategy", "inertia",
			"offset", "negative offset", "percentage", "pipeline", "pipeline offset", "no arrow", "Plain", "Solid", "Dashed",
			"Head", "Flow", "flow Forward", "flow Backward", "flow Both", "from port Forward", "from port Backward",
			"from port Both", "to port Forward", "to port Backward", "to port Both", "no link label", "empty link label",
			"link label", "evolve", "evolve of no node", "note", "annotation", "accelerator", "deaccelerator", "annotations",
		];
		expected.Should().BeSubsetOf(seen);
		Verify(() => refused == 0);
	}

	private static bool Bare(string name) =>
		name.Length > 0 && WardleyLexer.Name(name) == name.Length && WardleyLexer.Strategy(name) == 0 && WardleyLexer.Keyword(name, out _) == 0;
}
