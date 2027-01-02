using System.Text;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>
/// Writes a <see cref="ZenUmlDocument"/> as <c>sequenceParser.g4</c> reads it: the title, the participants and groups
/// one per line, the starter, then one statement per line, indented two spaces a level, with each block's closing brace
/// on its own line. A comment goes before its statement as <c>//</c> lines, after the statement's annotations.
/// The participants of a group stand on one line, and on a line each when one has an annotation above it. A name is written bare when it is one
/// <c>ID</c> token and in quotes otherwise. Text kept as written, such as a signature or a condition, is written as it
/// is.
/// </summary>
/// <remarks>
/// Line breaks are not significant to the grammar, so a statement that could run on into the next one ends with
/// <c>;</c>: a message without a method, <c>new</c> without a constructor and <c>return</c> without an expression.
/// A name with a line break or a quote, and text that must stay on one line but has a line break, is refused.
/// </remarks>
internal static class ZenUmlWriter
{
	public static void Write(ZenUmlDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		if (document.AccessibilityTitle is not null || document.AccessibilityDescription is not null)
		{
			throw new ArgumentException("ZenUML has no accTitle or accDescr.", nameof(document));
		}

		output.Append("zenuml\n");
		if (document.DiagramTitle is { } title)
		{
			Line(title, nameof(document));
			if (title.Length > 0 && (title[0] is '.' or '=' or '(' || title.Trim().Length != title.Length))
			{
				throw new ArgumentException($"The title {title} does not read back as a title: isTitle refuses a '.', '=' or '(' after it, and the text is trimmed.", nameof(document));
			}

			output.Append("  title");
			if (title.Length > 0)
			{
				output.Append(' ').Append(title);
			}

			output.Append('\n');
		}

		foreach (var declaration in document.Declarations)
		{
			WriteAnnotations(declaration.Annotations, output, 1);
			output.Append("  ");
			if (declaration is ZenUmlGroup group)
			{
				WriteGroup(group, output);
			}
			else
			{
				WriteParticipant((ZenUmlParticipant)declaration, output);
			}

			output.Append('\n');
		}

		if (document.Starter is { } starter)
		{
			WriteAnnotations(starter.Annotations, output, 1);
			output.Append("  @Starter");
			if (starter.Name is { } name)
			{
				output.Append('(');
				Name(name, output);
				output.Append(')');
			}

			output.Append('\n');
		}

		WriteStatements(document.Statements, output, 1);
	}

	private static void WriteAnnotations(IReadOnlyList<MermaidAnnotation> annotations, StringBuilder output, int depth)
	{
		if (annotations.Count > 0)
		{
			AnnotationWriter.WriteAbove(output, annotations, ZenUmlParser.Words, new string(' ', depth * 2));
		}
	}

	private static void WriteGroup(ZenUmlGroup group, StringBuilder output)
	{
		output.Append("group");
		if (group.Name is { } name)
		{
			output.Append(' ');
			Name(name, output);
		}

		if (group.Participants is { } participants)
		{
			var lines = participants.Exists(static participant => participant.Annotations.Count > 0);
			output.Append(" {");
			foreach (var participant in participants)
			{
				output.Append(lines ? "\n" : " ");
				if (lines)
				{
					WriteAnnotations(participant.Annotations, output, 2);
					output.Append("    ");
				}

				WriteParticipant(participant, output);
			}

			output.Append(lines ? "\n  }" : " }");
		}
	}

	private static void WriteParticipant(ZenUmlParticipant participant, StringBuilder output)
	{
		var parts = 0;
		void Space()
		{
			if (parts++ > 0)
			{
				output.Append(' ');
			}
		}

		if (participant.Type is { } type)
		{
			Space();
			output.Append('@').Append(type);
		}

		if (participant.Stereotype is { } stereotype)
		{
			Space();
			output.Append("<<");
			if (stereotype.Length > 0)
			{
				Name(stereotype, output);
			}

			output.Append(">>");
		}

		if (participant.Name is not { } name)
		{
			return;
		}

		Space();
		if (participant.Emoji is { } emoji)
		{
			output.Append('[');
			Name(emoji, output);
			output.Append(']');
		}

		Name(name, output);
		if (participant.Width is { } width)
		{
			output.Append(' ').Append(width);
		}

		if (participant.Label is { } label)
		{
			output.Append(" as ");
			Name(label, output);
		}

		if (participant.Color is { } color)
		{
			output.Append(' ').Append(color);
		}
	}

	private static void WriteStatements(List<ZenUmlStatement> statements, StringBuilder output, int depth)
	{
		foreach (var statement in statements)
		{
			WriteAnnotations(statement.Annotations, output, depth);
			if (statement.Comment is { } comment)
			{
				foreach (var line in comment.Split('\n'))
				{
					Line(line, nameof(statements));
					output.Append(' ', depth * 2).Append("//").Append(line).Append('\n');
				}
			}

			output.Append(' ', depth * 2);
			WriteStatement(statement, output, depth);
			output.Append('\n');
		}
	}

	private static void WriteStatement(ZenUmlStatement statement, StringBuilder output, int depth)
	{
		switch (statement)
		{
			case ZenUmlMessage { Assignment: null, To: null, Signature: null, Statements: null }:
				// Only ANTLR's recovery reads a message with nothing in it. A method named "" draws the same.
				output.Append("\"\"");
				break;
			case ZenUmlMessage message:
				Assignment(message.Assignment, output);
				if (message.To is { } to)
				{
					if (message.From is { } from)
					{
						Endpoint(from, message.FromEmoji, output);
						output.Append("->");
					}

					Endpoint(to, message.ToEmoji, output);
					output.Append('.');
				}

				if (message.Signature is { } signature)
				{
					output.Append(signature);
				}

				Body(message.Statements, open: message.Signature is null, output, depth);
				break;
			case ZenUmlAsyncMessage async:
				if (async.Reply)
				{
					output.Append("@return ");
				}

				WriteAsync(async.From, async.FromEmoji, "->", async.To, async.ToEmoji, async.Content, output);
				break;
			case ZenUmlReturnMessage reply:
				WriteAsync(reply.From, reply.FromEmoji, " --> ", reply.To, reply.ToEmoji, reply.Content, output);
				break;
			case ZenUmlReturn @return:
				output.Append("return");
				if (@return.Expression is { } expression)
				{
					output.Append(' ').Append(expression);
				}
				else
				{
					output.Append(';');
				}

				break;
			case ZenUmlCreation creation:
				Assignment(creation.Assignment, output);
				output.Append("new");
				if (creation.Constructor is { } constructor)
				{
					output.Append(' ');
					Name(constructor, output);
					if (creation.Parameters is { } parameters)
					{
						output.Append('(').Append(parameters).Append(')');
					}
				}

				Body(creation.Statements, open: creation.Constructor is null, output, depth);
				break;
			case ZenUmlDivider divider:
				output.Append(divider.Text);
				break;
			case ZenUmlFragment fragment:
				output.Append(fragment.Kind switch
				{
					ZenUmlFragmentKind.Loop => "while",
					ZenUmlFragmentKind.Opt => "opt",
					ZenUmlFragmentKind.Par => "par",
					ZenUmlFragmentKind.Critical => "critical",
					_ => "section",
				});
				if (fragment.Condition is { } condition)
				{
					output.Append('(').Append(condition).Append(')');
				}

				Body(fragment.Statements, open: false, output, depth);
				break;
			case ZenUmlAlt alt:
				output.Append("if(").Append(alt.Condition).Append(')');
				Body(alt.Statements, open: false, output, depth);
				foreach (var branch in alt.ElseIfs)
				{
					Continue(alt.Statements is not null, output, depth);
					output.Append("else if(").Append(branch.Condition).Append(')');
					Body(branch.Statements, open: false, output, depth);
				}

				if (alt.Else is { } otherwise)
				{
					Continue((alt.ElseIfs.Count > 0 ? alt.ElseIfs[^1].Statements : alt.Statements) is not null, output, depth);
					output.Append("else");
					Body(otherwise.Statements, open: false, output, depth);
				}

				break;
			case ZenUmlTry @try:
				output.Append("try");
				Body(@try.Statements, open: false, output, depth);
				foreach (var @catch in @try.Catches)
				{
					output.Append(" catch");
					if (@catch.Condition is { } parameters)
					{
						output.Append('(').Append(parameters).Append(')');
					}

					Body(@catch.Statements ?? [], open: false, output, depth);
				}

				if (@try.Finally is { } @finally)
				{
					output.Append(" finally");
					Body(@finally, open: false, output, depth);
				}

				break;
			case ZenUmlRef @ref:
				output.Append("ref(").Append(@ref.Text).Append(')');
				break;
			default:
				throw new ArgumentException($"A ZenUML diagram has no {statement?.GetType().Name} statement.", nameof(statement));
		}
	}

	/// <summary>
	/// Puts a branch that follows a block after its closing brace, and one that follows a branch without braces on the
	/// next line.
	/// </summary>
	private static void Continue(bool afterBlock, StringBuilder output, int depth)
	{
		if (afterBlock)
		{
			output.Append(' ');
		}
		else
		{
			output.Append('\n').Append(' ', depth * 2);
		}
	}

	/// <summary>
	/// The statements of a block in braces, ending with the closing brace, or <c>;</c> when there is no block and the
	/// statement is <paramref name="open"/>, so the next statement cannot continue it.
	/// </summary>
	private static void Body(List<ZenUmlStatement>? statements, bool open, StringBuilder output, int depth)
	{
		if (statements is null)
		{
			if (open)
			{
				output.Append(';');
			}

			return;
		}

		output.Append(" {");
		if (statements.Count > 0)
		{
			output.Append('\n');
			WriteStatements(statements, output, depth + 1);
			output.Append(' ', depth * 2);
		}

		output.Append('}');
	}

	private static void WriteAsync(string? from, string? fromEmoji, string arrow, string? to, string? toEmoji, string? content, StringBuilder output)
	{
		if (from is not null)
		{
			Endpoint(from, fromEmoji, output);
			output.Append(to is null && arrow == "->" ? " -" : arrow);
		}

		if (to is not null)
		{
			Endpoint(to, toEmoji, output);
		}

		if (content is not null)
		{
			Line(content, nameof(content));
			output.Append(':').Append(content);
		}
	}

	private static void Assignment(ZenUmlAssignment? assignment, StringBuilder output)
	{
		if (assignment is null)
		{
			return;
		}

		if (assignment.Type is { } type)
		{
			output.Append(type).Append(' ');
		}

		output.Append(assignment.Assignee).Append(" = ");
	}

	private static void Endpoint(string name, string? emoji, StringBuilder output)
	{
		if (emoji is not null)
		{
			output.Append('[');
			Name(emoji, output);
			output.Append(']');
		}

		Name(name, output);
	}

	/// <summary>A name bare when it is one <c>ID</c> token, and in quotes otherwise.</summary>
	private static void Name(string name, StringBuilder output)
	{
		if (ZenUmlLexer.IsBareName(name))
		{
			output.Append(name);
			return;
		}

		if (name.AsSpan().ContainsAny('\r', '\n') || name.Replace("\"\"", "", StringComparison.Ordinal).Contains('"', StringComparison.Ordinal))
		{
			throw new ArgumentException($"The name {name} cannot be written in quotes.", nameof(name));
		}

		output.Append('"').Append(name).Append('"');
	}

	private static void Line(string text, string parameter)
	{
		if (text.AsSpan().ContainsAny('\r', '\n'))
		{
			throw new ArgumentException($"The text {text} must stay on one line.", parameter);
		}
	}
}
