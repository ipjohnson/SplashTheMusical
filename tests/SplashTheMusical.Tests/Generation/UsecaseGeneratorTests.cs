using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Usecase;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="UsecaseGenerator"/> reaches every statement, name form, arrow and relationship type, metadata form and
/// label form.
/// </summary>
public class UsecaseGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		UsecaseGenerator.Document.Sample(
			document =>
			{
				lock (seen)
				{
					Visit(document, seen);
				}
			},
			iter: 3_000);

		string[] expected =
		[
			"accTitle", "accDescr", "direction", "actor list", "actor relation", "node", "node relation", "boundary",
			"boundary actor list", "boundary node", "note", "json", "classDef", "class", "style", "metadata statement",
			"id", "id label", "id square label", "string name", "markdown label", "metadata", "empty metadata", "stereotype",
			"classes", "flag", "relation id", "relation label", "relation length",
			.. Enum.GetNames<UsecaseRelationshipType>(), .. Enum.GetNames<UsecaseArrowType>(),
		];
		expected.Should().BeSubsetOf(seen);
	}

	private static void Visit(UsecaseDocument document, HashSet<string> seen)
	{
		if (document.AccessibilityTitle is not null)
		{
			_ = seen.Add("accTitle");
		}

		if (document.AccessibilityDescription is not null)
		{
			_ = seen.Add("accDescr");
		}

		foreach (var statement in document.Statements)
		{
			Statement(statement, seen, "");
		}
	}

	private static void Statement(UsecaseStatement statement, HashSet<string> seen, string prefix)
	{
		switch (statement)
		{
			case UsecaseDirectionStatement:
				_ = seen.Add("direction");
				break;
			case UsecaseActorStatement actors:
				_ = seen.Add(prefix + (actors.Relation is null ? "actor list" : "actor relation"));
				actors.Actors.ForEach(a => Node(a, seen));
				Relation(actors.Relation, seen);
				break;
			case UsecaseNodeStatement node:
				_ = seen.Add(prefix + (node.Relation is null ? "node" : "node relation"));
				Node(node.Node, seen);
				Relation(node.Relation, seen);
				break;
			case UsecaseBoundaryStatement boundary:
				_ = seen.Add("boundary");
				Node(boundary.Boundary, seen);
				boundary.Children.ForEach(c => Statement(c, seen, "boundary "));
				break;
			case UsecaseNoteStatement:
				_ = seen.Add("note");
				break;
			case UsecaseJsonStatement:
				_ = seen.Add("json");
				break;
			case UsecaseClassDefStatement:
				_ = seen.Add("classDef");
				break;
			case UsecaseClassStatement:
				_ = seen.Add("class");
				break;
			case UsecaseStyleStatement:
				_ = seen.Add("style");
				break;
			case UsecaseMetadataStatement metadata:
				_ = seen.Add("metadata statement");
				Properties(metadata.Properties, seen);
				break;
		}
	}

	private static void Node(UsecaseNode node, HashSet<string> seen)
	{
		_ = seen.Add(node.Id is null ? "string name" : node.Label is null ? "id" : node.Square ? "id square label" : "id label");
		if (node.Label is { Markdown: true })
		{
			_ = seen.Add("markdown label");
		}

		if (node.Metadata is { } metadata)
		{
			_ = seen.Add(metadata.Count == 0 ? "empty metadata" : "metadata");
			Properties(metadata, seen);
		}

		if (node.Stereotype is not null)
		{
			_ = seen.Add("stereotype");
		}

		if (node.Classes.Count > 0)
		{
			_ = seen.Add("classes");
		}
	}

	private static void Properties(List<UsecaseProperty> properties, HashSet<string> seen)
	{
		if (properties.Exists(p => p.Flag is not null))
		{
			_ = seen.Add("flag");
		}
	}

	private static void Relation(UsecaseRelation? relation, HashSet<string> seen)
	{
		if (relation is null)
		{
			return;
		}

		_ = seen.Add(relation.Type.ToString());
		if (relation.Type == UsecaseRelationshipType.Association)
		{
			_ = seen.Add(relation.Arrow.ToString());
		}

		if (relation.Id is not null)
		{
			_ = seen.Add("relation id");
		}

		if (relation.Label is not null)
		{
			_ = seen.Add("relation label");
		}

		if (relation.Length > 1)
		{
			_ = seen.Add("relation length");
		}

		Node(relation.Target, seen);
	}
}
