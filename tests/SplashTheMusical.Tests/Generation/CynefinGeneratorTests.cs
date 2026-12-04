using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Cynefin;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="CynefinGenerator"/> reaches every statement, every domain, a domain's second block, blocks without
/// items, transitions with, without and with an empty label, transitions from a domain to itself and escaped labels.
/// </summary>
public class CynefinGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		CynefinGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string>();
				parts.Add(document.DiagramTitle switch { null => "no title", "" => "empty title", _ => "title" });
				if (document.AccessibilityTitle is not null)
				{
					parts.Add("accTitle");
				}

				if (document.AccessibilityDescription is { } description)
				{
					parts.Add(description.Contains('\n', StringComparison.Ordinal) ? "accDescr block" : "accDescr");
				}

				parts.Add(document.Domains.Count == 0 ? "no domains" : "domains");
				var domains = new HashSet<CynefinDomain>();
				foreach (var block in document.Domains)
				{
					parts.Add(block.Domain.ToString());
					parts.Add(block.Items.Count == 0 ? "block without items" : "block with items");
					if (!domains.Add(block.Domain))
					{
						parts.Add("second block of a domain");
					}

					parts.AddRange(block.Items.Select(Label));
				}

				parts.Add(document.Transitions.Count == 0 ? "no transitions" : "transitions");
				foreach (var transition in document.Transitions)
				{
					parts.Add(transition.Label switch { null => "no label", "" => "empty label", _ => "label" });
					if (transition.Label is { } label)
					{
						parts.Add(Label(label));
					}

					if (transition.From == transition.To)
					{
						parts.Add("self loop");
					}
				}

				lock (seen)
				{
					seen.UnionWith(parts);
				}
			},
			iter: 3_000);

		string[] expected =
		[
			"no title", "empty title", "title", "accTitle", "accDescr", "accDescr block", "no domains", "domains",
			"Complex", "Complicated", "Clear", "Chaotic", "Confusion", "block without items", "block with items",
			"second block of a domain", "no transitions", "transitions", "no label", "empty label", "label", "self loop",
			"escaped label",
		];
		expected.Should().BeSubsetOf(seen);
	}

	private static string Label(string label) => label.AsSpan().IndexOfAny("\"\\\n") >= 0 ? "escaped label" : "plain label";
}
