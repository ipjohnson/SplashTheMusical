using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Quadrant;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="QuadrantGenerator"/> reaches every statement, axis form, quadrant and point form, and every text form the writer has.</summary>
public class QuadrantGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		QuadrantGenerator.Document.Sample(
			document =>
			{
				var written = Mermaid.Default.Write(document);
				lock (seen)
				{
					Visit(document, written, seen);
				}
			},
			iter: 3_000);

		var expected = new[] { "QuadrantAxis", "QuadrantLabel", "QuadrantPoint", "QuadrantClassDef" }
			.Concat(Enum.GetValues<QuadrantAxisKind>().SelectMany(a => new[] { $"{a} start", $"{a} arrow", $"{a} end" }))
			.Concat(Enumerable.Range(1, 4).Select(q => $"quadrant {q}"))
			.Concat(["class", "styles", "title", "empty title", "accTitle", "accDescr", "accDescr multiline", "bare text", "quoted text"]);
		expected.Should().BeSubsetOf(seen);
	}

	private static void Visit(QuadrantDocument document, string written, HashSet<string> seen)
	{
		_ = seen.Add(document.DiagramTitle switch { null => "no title", "" => "empty title", _ => "title" });
		if (document.AccessibilityTitle is not null)
		{
			_ = seen.Add("accTitle");
		}

		if (document.AccessibilityDescription is { } description)
		{
			_ = seen.Add(description.Contains('\n', StringComparison.Ordinal) ? "accDescr multiline" : "accDescr");
		}

		foreach (var statement in document.Statements)
		{
			_ = seen.Add(statement.GetType().Name);
			switch (statement)
			{
				case QuadrantAxis axis:
					_ = seen.Add($"{axis.Axis} {(axis.End is not null ? "end" : axis.Arrow ? "arrow" : "start")}");
					break;
				case QuadrantLabel label:
					_ = seen.Add($"quadrant {label.Quadrant}");
					_ = seen.Add(written.Contains($"quadrant-{label.Quadrant} \"", StringComparison.Ordinal) ? "quoted text" : "bare text");
					break;
				case QuadrantPoint point:
					if (point.ClassName is not null)
					{
						_ = seen.Add("class");
					}

					if (point.Styles.Count > 0)
					{
						_ = seen.Add("styles");
					}

					break;
			}
		}
	}
}
