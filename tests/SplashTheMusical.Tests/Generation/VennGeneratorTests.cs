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

	[Test]
	public void LeavesOutWhatEachTextCannotHold()
	{
		var problems = new List<string>();
		VennGenerator.Document.Sample(
			document =>
			{
				var found = new List<string>();
				if (document.DiagramTitle is { } title && (title.AsSpan().IndexOfAny("#;") >= 0 || title.Contains("%%", StringComparison.Ordinal)))
				{
					found.Add($"title {title}");
				}

				var labels = document.Subsets.Select(s => s.Label).Concat(document.Texts.Select(t => t.Label)).OfType<string>();
				found.AddRange(labels.Where(Refused).Select(l => $"label {l}"));
				found.AddRange(document.Texts.Select(t => t.Id).Where(id => Refused(id) || HasBareSemicolon(id)).Select(id => $"text id {id}"));
				lock (problems)
				{
					problems.AddRange(found);
				}
			},
			iter: 100_000);

		problems.Should().BeEmpty($"{string.Join('\n', problems.Distinct().Take(20))}");
	}

	[Test]
	[Arguments("%;%", "\";", "x")]
	[Arguments("a%\"%b", "\"", "ab")]
	[Arguments("%#%{x", "#;", "{x")]
	[Arguments("a;<b", "\";", "ab")]
	[Arguments("50%", "\"", "50%")]
	public void CleanChecksPercentsAfterTheRemovals(string text, string removed, string expected) =>
		VennGenerator.Clean(text, removed).Should().Be(expected);

	private static bool Refused(string text) =>
		text.Contains('"', StringComparison.Ordinal) || text.Contains("%%", StringComparison.Ordinal);

	/// <summary>Whether the id has a <c>;</c> that does not end an entity code such as <c>#35;</c>.</summary>
	private static bool HasBareSemicolon(string id)
	{
		for (var i = 0; i < id.Length; i++)
		{
			if (id[i] != ';')
			{
				continue;
			}

			var start = i;
			while (start > 0 && char.IsAsciiDigit(id[start - 1]))
			{
				start--;
			}

			if (start == i || start == 0 || id[start - 1] != '#')
			{
				return true;
			}
		}

		return false;
	}

	private static string Id(string id) =>
		id.Length > 0 && (char.IsAsciiLetter(id[0]) || id[0] == '_') && id.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-')
			? "plain id"
			: "quoted id";
}
