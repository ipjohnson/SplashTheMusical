using System.Text;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// Writes a <see cref="UsecaseDocument"/> in one canonical form that <see cref="UsecaseParser"/> reads back to the same
/// document: the header, the accessibility text, then one statement per line, a boundary's children indented by two
/// spaces. Every label is a string, in double quotes, or in single quotes when it holds a double quote or starts with
/// <c>`</c>, and a Markdown label is <c>"`...`"</c>. A key or value of metadata is written bare when it lexes as an <c>IDENTIFIER</c>, and
/// quoted otherwise. A <c>,</c> in a style is written <c>\,</c>.
/// </summary>
internal static class UsecaseWriter
{
	public static void Write(UsecaseDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		output.Append("usecase-beta\n");
		PreambleWriter.WriteAccessibility(output, document, "");
		foreach (var statement in document.Statements)
		{
			WriteStatement(output, statement, "");
		}
	}

	private static void WriteStatement(StringBuilder output, UsecaseStatement statement, string indent)
	{
		output.Append(indent);
		switch (statement)
		{
			case UsecaseDirectionStatement direction:
				output.Append("direction ").Append(Name(direction.Direction));
				break;
			case UsecaseActorStatement actors:
				output.Append("actor ");
				for (var i = 0; i < actors.Actors.Count; i++)
				{
					if (i > 0)
					{
						output.Append(", ");
					}

					WriteNode(output, actors.Actors[i]);
				}

				WriteRelation(output, actors.Relation);
				break;
			case UsecaseNodeStatement node:
				WriteNode(output, node.Node);
				WriteRelation(output, node.Relation);
				break;
			case UsecaseBoundaryStatement boundary:
				output.Append("systemBoundary ");
				WriteNode(output, boundary.Boundary);
				output.Append('\n');
				foreach (var child in boundary.Children)
				{
					WriteStatement(output, child, indent + "  ");
				}

				output.Append(indent).Append("end");
				break;
			case UsecaseNoteStatement note:
				output.Append("note for ").Append(note.Target).Append(' ');
				WriteText(output, note.Text);
				break;
			case UsecaseJsonStatement json:
				output.Append("json ").Append(json.Id).Append(" @ ").Append(json.Json);
				WriteClasses(output, json.Classes);
				break;
			case UsecaseClassDefStatement classDef:
				output.Append("classDef ");
				WriteList(output, classDef.Names);
				output.Append(' ');
				WriteStyles(output, classDef.Styles);
				break;
			case UsecaseClassStatement classes:
				output.Append("class ");
				WriteList(output, classes.Targets);
				output.Append(' ');
				WriteList(output, classes.Classes);
				break;
			case UsecaseStyleStatement style:
				output.Append("style ").Append(style.Target).Append(' ');
				WriteStyles(output, style.Styles);
				break;
			case UsecaseMetadataStatement metadata:
				if (metadata.Id is { } id)
				{
					output.Append(id);
				}
				else if (metadata.Name is { } name)
				{
					WriteText(output, name);
				}

				WriteMetadata(output, metadata.Properties);
				break;
		}

		output.Append('\n');
	}

	/// <summary>A node's name, then its metadata, stereotype and classes.</summary>
	private static void WriteNode(StringBuilder output, UsecaseNode node)
	{
		if (node.Id is { } id)
		{
			output.Append(id);
			if (node.Label is { } label)
			{
				output.Append(node.Square ? '[' : '(');
				WriteText(output, label);
				output.Append(node.Square ? ']' : ')');
			}
		}
		else if (node.Label is { } name)
		{
			WriteText(output, name);
		}

		if (node.Metadata is { } metadata)
		{
			WriteMetadata(output, metadata);
		}

		if (node.Stereotype is { } stereotype)
		{
			// The space before >> keeps a stereotype that ends with > from reaching into the >>.
			output.Append(" <<").Append(stereotype).Append(" >>");
		}

		WriteClasses(output, node.Classes);
	}

	private static void WriteClasses(StringBuilder output, List<string> classes)
	{
		if (classes.Count > 0)
		{
			output.Append(":::");
			WriteList(output, classes);
		}
	}

	private static void WriteRelation(StringBuilder output, UsecaseRelation? relation)
	{
		if (relation is null)
		{
			return;
		}

		output.Append(' ');
		if (relation.Id is { } id)
		{
			output.Append(id).Append("@ ");
		}

		var dashes = new string('-', Math.Max(1, relation.Length) + 1);
		var label = relation.Label;
		switch (relation.Type)
		{
			case UsecaseRelationshipType.Include:
				output.Append("..>:include");
				break;
			case UsecaseRelationshipType.Extend:
				output.Append("..>:extend");
				break;
			case UsecaseRelationshipType.Generalization:
				output.Append("--|>");
				break;
			default:
				var (head, tail) = relation.Arrow switch
				{
					UsecaseArrowType.BackArrow => ("<--", dashes),
					UsecaseArrowType.LineSolid => ("--", dashes),
					UsecaseArrowType.CircleArrow => ("--", "--o"),
					UsecaseArrowType.CrossArrow => ("--", "--x"),
					UsecaseArrowType.CircleArrowReversed => ("o--", "--"),
					UsecaseArrowType.CrossArrowReversed => ("x--", "--"),
					_ => ("--", dashes + ">"),
				};
				if (label is null)
				{
					output.Append(relation.Arrow switch
					{
						UsecaseArrowType.BackArrow => "<" + dashes,
						UsecaseArrowType.CircleArrowReversed or UsecaseArrowType.CrossArrowReversed => head,
						_ => tail,
					});
				}
				else
				{
					output.Append(head).Append(' ');
					WriteText(output, label);
					output.Append(' ').Append(tail);
				}

				break;
		}

		output.Append(' ');
		WriteNode(output, relation.Target);
	}

	private static void WriteMetadata(StringBuilder output, List<UsecaseProperty> properties)
	{
		output.Append("@{");
		for (var i = 0; i < properties.Count; i++)
		{
			output.Append(i > 0 ? ", " : " ");
			WriteWord(output, properties[i].Key);
			output.Append(": ");
			if (properties[i].Flag is { } flag)
			{
				output.Append(flag ? "true" : "false");
			}
			else
			{
				WriteWord(output, properties[i].Value ?? "");
			}
		}

		output.Append(properties.Count > 0 ? " }" : "}");
	}

	/// <summary>The text bare when it lexes as one <c>IDENTIFIER</c>, else as a string.</summary>
	private static void WriteWord(StringBuilder output, string text)
	{
		if (IsIdentifier(text))
		{
			output.Append(text);
		}
		else
		{
			WriteText(output, new UsecaseText(text));
		}
	}

	/// <summary>Whether <paramref name="text"/> is <c>\w+</c> and no keyword, so the lexer reads it as an <c>IDENTIFIER</c>.</summary>
	public static bool IsIdentifier(string text)
	{
		if (text.Length == 0)
		{
			return false;
		}

		foreach (var c in text)
		{
			if (!UsecaseLexer.IsWordChar(c))
			{
				return false;
			}
		}

		return text is not ("actor" or "systemBoundary" or "end" or "direction" or "TD" or "TB" or "BT" or "LR" or "RL" or "note"
			or "for" or "json" or "classDef" or "class" or "style" or "true" or "false")
			&& !text.Equals("include", StringComparison.OrdinalIgnoreCase)
			&& !text.Equals("extend", StringComparison.OrdinalIgnoreCase);
	}

	private static void WriteText(StringBuilder output, UsecaseText text)
	{
		if (text.Markdown)
		{
			output.Append("\"`").Append(text.Text).Append("`\"");
		}
		else
		{
			// "` opens a Markdown string.
			var quote = text.Text.Contains('"', StringComparison.Ordinal) || text.Text.StartsWith('`') ? '\'' : '"';
			output.Append(quote).Append(text.Text).Append(quote);
		}
	}

	private static void WriteList(StringBuilder output, List<string> items)
	{
		for (var i = 0; i < items.Count; i++)
		{
			if (i > 0)
			{
				output.Append(", ");
			}

			output.Append(items[i]);
		}
	}

	private static void WriteStyles(StringBuilder output, List<string> styles)
	{
		for (var i = 0; i < styles.Count; i++)
		{
			if (i > 0)
			{
				output.Append(", ");
			}

			output.Append(styles[i].Replace(",", "\\,", StringComparison.Ordinal));
		}
	}

	private static string Name(UsecaseDirection direction) => direction switch
	{
		UsecaseDirection.TD => "TD",
		UsecaseDirection.TB => "TB",
		UsecaseDirection.BT => "BT",
		UsecaseDirection.RL => "RL",
		_ => "LR",
	};
}
