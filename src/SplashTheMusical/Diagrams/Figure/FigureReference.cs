using System.Text;
using SplashTheMusical.Mockups;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// The figure language on one page, which <c>stm figure --reference</c> prints for an agent's instructions. Its lines,
/// tones, roles and kinds are the tables of <see cref="FigureSyntax"/>, and a test parses each form and the example.
/// </summary>
internal static class FigureReference
{
	/// <summary>The forms of a block, each as the lines a source has under <c>path:</c>.</summary>
	internal static readonly (string Form, string Says)[] BlockForms = BuildBlockForms();

	/// <summary>The forms of a hop, each between two blocks of a path.</summary>
	internal static readonly (string Form, string Says)[] HopForms = BuildHopForms();

	/// <summary>The forms of an edge, each as the lines a source has under <c>left:</c> or <c>right:</c>.</summary>
	internal static readonly (string Form, string Says)[] EdgeForms = BuildEdgeForms();

	/// <summary>The worked example, a whole source that has no problem.</summary>
	internal const string Example = """
		figure Life of a library loan
		subtitle: One branch, with a queue for books that are out.
		role work = active: staff handle the book
		role decision = ask: waits on the reader
		role stopped = muted: ended without a loan
		mark fee: May cost the reader money
		point: a rule decides
		path: From a request to the shelf
		  requested: The reader asks for a book.
		  > a copy is in > (card check)
		  fetched + labelled [work]: Staff take the copy to the desk.
		  ready [decision]: It waits at the desk for 7 days.
		  > the reader signs
		  on loan: The reader has it for 3 weeks.
		  > brought back
		  shelved [end]: The next reader can ask for it.
		left:
		  queued [wait]: Every copy is out.
		  requested -> queued -> fetched: no copy is in
		right:
		  refused [end, stopped]: The card has expired.
		  missing [decision, fee]: Staff write to the reader.
		  fail (card check) -> refused: expired
		  fail join -> missing: the book is not where it should be
		    on loan: 3 weeks late
		    ready: not at the desk
		  act missing -> shelved: found
		  any -> withdrawn: the reader cancels
		  withdrawn [end, stopped]: The request is deleted.
		notes:
		  Why 7 days: most readers come within 3.
		leftout: Loans between branches
		""";

	public static string Text { get; } = Build();

	private static (string Form, string Says)[] BuildBlockForms() =>
	[
		("name [role, mark]: One sentence.", "At most one role, besides 'end' or 'wait', and any number of marks"),
		("name: One sentence.\n  Heading: text\n  note: text", "More about the block: rows and notes"),
		("one + two: One sentence.", "Two states in one block. An edge names either"),
		("`name`: One sentence.", "A name in the monospaced face"),
	];

	private static (string Form, string Says)[] BuildHopForms() =>
	[
		("> event > (rule)", "What makes it go on, then a point, which is a check that takes no time"),
		("> event", "Without a point. '> (rule)' has no event"),
	];

	private static (string Form, string Says)[] BuildEdgeForms() =>
	[
		("a -> b: what happens", "The text may be left out"),
		("fail a -> b: text", "A kind stands first"),
		("a, b -> c: text", "Sources that share one line"),
		("a -> b, c: text", "One line that splits"),
		("a -> b -> c: text", "Two edges in a row"),
		("a <-> b: text", "There and back"),
		("(rule) -> b: text", "From a point. 'a -> (rule)' goes to one"),
		("any -> b: text", "From every state that has not ended. It stands alone, before one arrow"),
		("fail join -> c: text\n  a: its own text\n  b: its own text\n  -> d: text", "Edges of one meaning in one line, each with its text. The kind and the line's\ntext may be left out. '->' leaves the line for another block"),
	];

	private static string Build()
	{
		var page = new StringBuilder();
		MockupReference.Lines(page, "", """
			figure: the .figure format on one page

			Write a figure to explain how something works when one way through it is the usual one and other things happen off
			it, as in a life cycle, and a Mermaid type otherwise: sequenceDiagram for messages, erDiagram for tables, gantt for
			dates, and flowchart or stateDiagram-v2 when no way is the usual one.

			Write what things mean and no colour, size, position or route, because STM places and draws them.
			'stm figure --check life.figure' prints each problem and what to write.
			""");

		MockupReference.Heading(page, "LINES WITH NO INDENT  in any order after the first, each once unless it may repeat");
		foreach (var (word, rest, says) in FigureSyntax.LineTable)
		{
			MockupReference.Row(page, word + rest, 40, says);
		}

		MockupReference.Lines(page, "  ", """
			Everything else is indented under a part, by two spaces a level and never a tab. What follows a line's first ': '
			is text and needs no quotes. In it `code` is monospaced and **words** are bold. Headings may be left out. Define
			only what you use. A line that starts with %% is a comment, and '%% @look midnight' picks a look. Front matter may
			stand first.
			""");

		MockupReference.Heading(page, "BLOCKS  under row:, path:, left: and right:");
		Forms(page, BlockForms);
		MockupReference.Lines(page, "  ", $"""
			Every block but an end needs a sentence, of at most {FigureReader.LongestSentence} characters, that says what happens there.
			A name stands once in a figure. Put it in double quotes, here and in edges, when it holds a comma, a bracket, ' + ',
			'->' or ': ', or starts with the word {string.Join(", ", FigureSyntax.LineStarts)} or a kind.
			""");

		MockupReference.Heading(page, "HOPS  a line between two blocks of the path, which may be left out");
		Forms(page, HopForms);

		MockupReference.Heading(page, "EDGES  under left: or right:, the side they are drawn at, with the indent of its blocks");
		Forms(page, EdgeForms);
		MockupReference.Lines(page, "  ", $"""
			An edge may name any block of the figure. Its text is at most {FigureReader.LongestLabel} words. Every block of a side needs an edge.
			The path joins its own blocks, so write no edge for a hop.
			""");

		MockupReference.Heading(page, "TONES  for role and kind");
		foreach (var (word, says) in FigureSyntax.ToneTable)
		{
			MockupReference.Row(page, word, 11, says);
		}

		MockupReference.Heading(page, "KNOWN  without a line. A role or kind line may give one another tone or other words");
		foreach (var (word, tone, says) in FigureSyntax.KnownRoleTable)
		{
			MockupReference.Row(page, $"role {word} = {FigureSyntax.WordOf(tone)}", 23, says);
		}

		foreach (var (word, tone, says) in FigureSyntax.KnownKindTable)
		{
			MockupReference.Row(page, $"kind {word} = {FigureSyntax.WordOf(tone)}", 23, says);
		}

		MockupReference.Heading(page, "EXAMPLE");
		MockupReference.Lines(page, "", Example);
		return page.ToString();
	}

	/// <summary>Each form with what it says from the page's column 40, both on as many lines as they have.</summary>
	private static void Forms(StringBuilder page, (string Form, string Says)[] forms)
	{
		foreach (var (form, says) in forms)
		{
			var left = form.Split('\n');
			var right = says.Split('\n');
			for (var i = 0; i < left.Length; i++)
			{
				MockupReference.Row(page, left[i], 40, i < right.Length ? right[i] : "");
			}
		}
	}
}
