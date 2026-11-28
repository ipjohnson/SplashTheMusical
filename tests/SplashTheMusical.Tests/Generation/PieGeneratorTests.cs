using AwesomeAssertions;
using CsCheck;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="PieGenerator"/> reaches every statement, repeated labels, escaped labels and every kind of value.</summary>
public class PieGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		PieGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string>();
				if (document.ShowData)
				{
					parts.Add("showData");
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

				parts.Add(document.Sections.Count == 0 ? "no sections" : "sections");
				if (document.Sections.GroupBy(s => s.Label).Any(g => g.Count() > 1))
				{
					parts.Add("repeated label");
				}

				foreach (var section in document.Sections)
				{
					parts.Add(section.Label.Length == 0 ? "empty label" : "label");
					if (section.Label.AsSpan().IndexOfAny("\"\\\n") >= 0)
					{
						parts.Add("escaped label");
					}

					parts.Add(section.Value switch
					{
						0 => "zero",
						> 1e21 or < 1e-6 => "exponent",
						_ when section.Value % 1 != 0 => "decimal",
						_ => "whole",
					});
				}

				lock (seen)
				{
					seen.UnionWith(parts);
				}
			},
			iter: 3_000);

		string[] expected =
		[
			"showData", "no title", "empty title", "title", "accTitle", "accDescr", "accDescr block", "no sections", "sections",
			"repeated label", "empty label", "label", "escaped label", "zero", "exponent", "decimal", "whole",
		];
		expected.Should().BeSubsetOf(seen);
	}
}
