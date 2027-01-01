using System.Text;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// Writes a <see cref="GitDocument"/> as <c>gitGraph.langium</c> reads it: <c>gitGraph</c>, or <c>gitGraph LR:</c>
/// with a direction, then the title, the accessibility statements and the statements, one per line and indented four
/// spaces. A commit writes its options in the order <c>id:</c>, <c>msg:</c>, <c>tag:</c>, <c>type:</c>, a merge
/// <c>id:</c>, <c>tag:</c>, <c>type:</c>, and a cherry-pick <c>id:</c>, <c>parent:</c>, <c>tag:</c>. A branch name is
/// written as it is when it lexes as one <c>REFERENCE</c>, and as a <c>STRING</c> otherwise. Every other text is a
/// <c>STRING</c>, as <see cref="PieWriter.WriteLabel"/> writes a pie label. The annotations of a statement stand above it.
/// </summary>
/// <remarks>
/// A value that no text reads back as itself is refused: a title or an accessibility text that the value converter
/// changes, that has a <c>%%</c>, which starts a comment, or that mermaid.js rewrites before the lexer reads it, an
/// <c>accDescr</c> block with a <c>}</c>, text with the placeholders of <c>encodeEntities</c>, and an order that is
/// negative, -0 or not whole, which <c>INT</c> does not read. So are statements the db refuses, as
/// <see cref="GitDb"/> names them, and an annotation that reads back as another one or above another statement.
/// </remarks>
internal static class GitWriter
{
	private const string Indent = "    ";

	public static void Write(GitDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		Check(document);
		var body = new StringBuilder();
		var annotated = Append(document, body);
		var written = body.ToString();
		if (written.Contains("ﬂ°", StringComparison.Ordinal) || written.Contains("¶ß", StringComparison.Ordinal) || !(annotated ? ReadsBack(written) : PieWriter.Survives(written)))
		{
			throw new ArgumentException($"The text {written} cannot be written so that it reads back as itself.", nameof(document));
		}

		output.Append(written);
	}

	/// <summary>Appends the text and returns whether a statement has an annotation.</summary>
	private static bool Append(GitDocument document, StringBuilder body)
	{
		body.Append(document.Direction switch
		{
			null => "gitGraph\n",
			GitDirection.TB => "gitGraph TB:\n",
			GitDirection.BT => "gitGraph BT:\n",
			_ => "gitGraph LR:\n",
		});
		if (document.DiagramTitle is { } title)
		{
			var line = title.Length > 0 ? "title " + title : "title";
			CheckLine(line, title, GitTokenKind.Title);
			body.Append(Indent).Append(line).Append('\n');
		}

		if (document.AccessibilityTitle is { } accTitle)
		{
			CheckLine("accTitle: " + accTitle, accTitle, GitTokenKind.AccTitle);
		}

		if (document.AccessibilityDescription is { } accDescr)
		{
			if (accDescr.AsSpan().IndexOfAny('\r', '\n') < 0)
			{
				CheckLine("accDescr: " + accDescr, accDescr, GitTokenKind.AccDescr);
			}
			else
			{
				CheckLine("accDescr {\n" + accDescr + "\n}", accDescr, GitTokenKind.AccDescr);
			}
		}

		PreambleWriter.WriteAccessibility(body, document, Indent);
		var annotated = false;
		foreach (var statement in document.Statements)
		{
			if (statement.Annotations.Count > 0)
			{
				annotated = true;
				AnnotationWriter.Write(body, statement.Annotations, Indent);
			}

			body.Append(Indent);
			WriteStatement(body, statement);
			body.Append('\n');
		}

		return annotated;
	}

	/// <summary>
	/// Whether <paramref name="text"/> reads as a git graph whose text it is. <see cref="PieWriter.Survives"/> cannot hold
	/// text with annotations, because mermaid.js takes comments out before the lexer reads it.
	/// </summary>
	private static bool ReadsBack(string text)
	{
		if (GitParser.Parse(text, new DiagramParseContext("gitGraph", 0, ResourceLimits.Unlimited, [])) is not { } document)
		{
			return false;
		}

		var read = new StringBuilder(text.Length);
		_ = Append(document, read);
		return read.ToString() == text;
	}

	private static void WriteStatement(StringBuilder output, GitStatement statement)
	{
		switch (statement)
		{
			case GitCommit commit:
				output.Append("commit");
				Option(output, "id", commit.Id);
				Option(output, "msg", commit.Message);
				Tags(output, commit.Tags);
				Type(output, commit.Type);
				break;
			case GitBranch branch:
				output.Append("branch ");
				Name(output, branch.Name);
				if (branch.Order is { } order)
				{
					output.Append(" order: ");
					Number(output, order);
				}

				break;
			case GitMerge merge:
				output.Append("merge ");
				Name(output, merge.Branch);
				Option(output, "id", merge.Id);
				Tags(output, merge.Tags);
				Type(output, merge.Type);
				break;
			case GitCheckout checkout:
				output.Append("checkout ");
				Name(output, checkout.Branch);
				break;
			case GitCherryPick cherryPick:
				output.Append("cherry-pick");
				Option(output, "id", cherryPick.Id);
				Option(output, "parent", cherryPick.Parent);
				Tags(output, cherryPick.Tags);
				break;
			default:
				throw new ArgumentException($"A git graph has no statement {statement?.GetType().Name ?? "null"}.", nameof(statement));
		}
	}

	private static void Option(StringBuilder output, string name, string? value)
	{
		if (value is not null)
		{
			output.Append(' ').Append(name).Append(": ");
			PieWriter.WriteLabel(output, value);
		}
	}

	private static void Tags(StringBuilder output, List<string> tags)
	{
		foreach (var tag in tags)
		{
			ArgumentNullException.ThrowIfNull(tag, nameof(tags));
			Option(output, "tag", tag);
		}
	}

	private static void Type(StringBuilder output, GitCommitType? type)
	{
		if (type is { } value)
		{
			output.Append(" type: ").Append(value switch
			{
				GitCommitType.Reverse => "REVERSE",
				GitCommitType.Highlight => "HIGHLIGHT",
				_ => "NORMAL",
			});
		}
	}

	private static void Name(StringBuilder output, string name)
	{
		if (GitLexer.IsReference(name))
		{
			output.Append(name);
		}
		else
		{
			PieWriter.WriteLabel(output, name);
		}
	}

	/// <summary>A whole number in positional notation, which <c>INT</c> reads and <c>parseInt</c> reads back as the same double.</summary>
	private static void Number(StringBuilder output, double value)
	{
		if (double.IsNegative(value) || !(double.IsInteger(value) || double.IsPositiveInfinity(value)))
		{
			throw new ArgumentException($"A git branch's order {value} is not a whole number of 0 or more, which INT does not read.", nameof(value));
		}

		PieWriter.WriteNumber(output, value);
	}

	/// <summary>Refuses statements the db refuses.</summary>
	private static void Check(GitDocument document)
	{
		var db = GitDb.Start();
		try
		{
			for (var i = 0; i < document.Statements.Count; i++)
			{
				if (db.Apply(document.Statements[i], i) is { } error)
				{
					throw new ArgumentException($"mermaid.js refuses the git graph: {error}", nameof(document));
				}
			}
		}
		finally
		{
			db.Dispose();
		}
	}

	/// <summary>Refuses a value that the statement would not read back as itself.</summary>
	private static void CheckLine(string statement, string value, GitTokenKind kind)
	{
		var read = new PooledChars(statement.Length);
		try
		{
			var length = kind switch
			{
				GitTokenKind.Title => CommonTerminals.Title(statement),
				GitTokenKind.AccTitle => CommonTerminals.AccTitle(statement),
				_ => CommonTerminals.AccDescr(statement),
			};
			if (length == statement.Length)
			{
				switch (kind)
				{
					case GitTokenKind.Title:
						CommonTerminals.TitleValue(statement, ref read);
						break;
					case GitTokenKind.AccTitle:
						CommonTerminals.AccTitleValue(statement, ref read);
						break;
					default:
						CommonTerminals.AccDescrValue(statement, ref read);
						break;
				}
			}

			if (length != statement.Length || !read.AsSpan().SequenceEqual(value))
			{
				throw new ArgumentException($"The text {value} of a git graph's {kind} statement does not read back as itself.", nameof(value));
			}
		}
		finally
		{
			read.Dispose();
		}
	}
}
