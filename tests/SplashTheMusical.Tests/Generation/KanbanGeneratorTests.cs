using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Kanban;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="KanbanGenerator"/> reaches every node form, shape, key of a block, decoration and text form the writer has.</summary>
public class KanbanGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		KanbanGenerator.Document.Sample(
			document =>
			{
				var written = Mermaid.Default.Write(document);
				lock (seen)
				{
					Visit(document, written, seen);
				}
			},
			iter: 3_000);

		var expected = Enum.GetValues<KanbanNodeShape>().Select(s => $"shape {s}")
			.Concat(["id", "text", "id and text", "card", "last below the first", "repeated id", "empty block"])
			.Concat(["label", "icon", "assigned", "ticket", "priority", "::icon", ":::", "plain text", "quoted text", "line break"]);
		expected.Should().BeSubsetOf(seen);
	}

	private static void Visit(KanbanDocument document, string written, HashSet<string> seen)
	{
		var ids = new HashSet<string>(StringComparer.Ordinal);
		for (var i = 0; i < document.Nodes.Count; i++)
		{
			var node = document.Nodes[i];
			_ = seen.Add(node switch
			{
				{ Id: null } => "text",
				{ Description: null } => "id",
				_ => "id and text",
			});
			if (node.Description is { } description)
			{
				_ = seen.Add($"shape {node.Shape}");
				_ = seen.Add(written.Contains($"\"{description}\"", StringComparison.Ordinal) ? "quoted text" : "plain text");
				if (description.Contains('\n', StringComparison.Ordinal))
				{
					_ = seen.Add("line break");
				}
			}

			if (node.Indent > document.Nodes[0].Indent)
			{
				_ = seen.Add("card");
			}

			if (node.Indent < document.Nodes[0].Indent)
			{
				_ = seen.Add("last below the first");
			}

			if (node.Id is { } id && !ids.Add(id))
			{
				_ = seen.Add("repeated id");
			}

			if (node.Metadata is { } metadata)
			{
				foreach (var (key, value) in new[] { ("label", metadata.Label), ("icon", metadata.Icon), ("assigned", metadata.Assigned), ("ticket", metadata.Ticket), ("priority", metadata.Priority) })
				{
					if (value is not null)
					{
						_ = seen.Add(key);
					}
				}

				if (metadata is { Label: null, Icon: null, Assigned: null, Ticket: null, Priority: null })
				{
					_ = seen.Add("empty block");
				}
			}

			if (node.Icon is not null)
			{
				_ = seen.Add("::icon");
			}

			if (node.CssClasses is not null)
			{
				_ = seen.Add(":::");
			}
		}
	}
}
