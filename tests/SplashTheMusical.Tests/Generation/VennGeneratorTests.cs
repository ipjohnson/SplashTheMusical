using AwesomeAssertions;
using CsCheck;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="VennGenerator"/> reaches every statement, both forms of a text, quoted and plain ids, every kind of
/// label and size, and each kind of style value.
/// </summary>
public class VennGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		VennGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string> { document.DiagramTitle is null ? "no title" : "title" };
				foreach (var subset in document.Subsets)
				{
					parts.Add(subset.Sets.Count == 1 ? "set" : "union");
					if (subset.Sets.Distinct().Count() < subset.Sets.Count)
					{
						parts.Add("repeated set");
					}

					parts.Add(subset.Label switch { null => "no label", "" => "empty label", _ => "label" });
					parts.Add(subset.Size switch { null => "no size", 0 => "zero", _ when subset.Size % 1 != 0 => "decimal", _ => "whole" });
					parts.AddRange(subset.Sets.Select(Id));
				}

				foreach (var text in document.Texts)
				{
					parts.Add(document.Subsets.Exists(s => s.Sets.SequenceEqual(text.Sets)) ? "text of a subset" : "text of other sets");
					parts.Add(text.Label is null ? "text without label" : "text with label");
					parts.Add(Id(text.Id));
				}

				foreach (var style in document.Styles)
				{
					parts.Add(style.Targets.Count == 1 ? "style of one" : "style of a union");
					parts.AddRange(style.Properties.Select(p => p.Value.Contains(' ', StringComparison.Ordinal) ? "value of words" : "value"));
				}

				lock (seen)
				{
					seen.UnionWith(parts);
				}
			},
			iter: 3_000);

		string[] expected =
		[
			"no title", "title", "set", "union", "repeated set", "no label", "empty label", "label", "no size", "zero", "decimal",
			"whole", "plain id", "quoted id", "text of a subset", "text of other sets", "text without label", "text with label",
			"style of one", "style of a union", "value", "value of words",
		];
		expected.Should().BeSubsetOf(seen);
	}

	private static string Id(string id) =>
		id.Length > 0 && (char.IsAsciiLetter(id[0]) || id[0] == '_') && id.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-')
			? "plain id"
			: "quoted id";
}
