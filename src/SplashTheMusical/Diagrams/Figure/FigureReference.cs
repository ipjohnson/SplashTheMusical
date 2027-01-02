using System.Text;
using SplashTheMusical.Mockups;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// The figure language on one page, which <c>stm figure --reference</c> prints for an agent's instructions. Its lines,
/// tones, roles and kinds are the tables of <see cref="FigureSyntax"/>, and a test parses each form and each example.
/// </summary>
internal static class FigureReference
{
	/// <summary>The forms of a block, each as the lines a source has under <c>path:</c>.</summary>
	internal static readonly (string Form, string Says)[] BlockForms = BuildBlockForms();

	/// <summary>The forms of a hop, each between two blocks of a path.</summary>
	internal static readonly (string Form, string Says)[] HopForms = BuildHopForms();

	/// <summary>The forms of an edge, each as the lines a source has under <c>left:</c> or <c>right:</c>.</summary>
	internal static readonly (string Form, string Says)[] EdgeForms = BuildEdgeForms();

	/// <summary>The forms of a question, each as the lines a source has under <c>questions:</c>.</summary>
	internal static readonly (string Form, string Says)[] QuestionForms = BuildQuestionForms();

	/// <summary>The forms of a line under a <c>track</c>.</summary>
	internal static readonly (string Form, string Says)[] TrackForms = BuildTrackForms();

	/// <summary>The forms of a line under a <c>lane</c>.</summary>
	internal static readonly (string Form, string Says)[] LaneForms = BuildLaneForms();

	/// <summary>The forms of a line under <c>panels:</c>, which has two panels with the last form between them.</summary>
	internal static readonly (string Form, string Says)[] PanelForms = BuildPanelForms();

	/// <summary>The form of the lines under a <c>count</c>.</summary>
	internal static readonly (string Form, string Says)[] CountForms = BuildCountForms();

	/// <summary>The worked example of lanes, a whole source that has no problem.</summary>
	internal const string LanesExample = """
		figure Why Ben waits for a haircut
		role cut = active: hair is cut
		time 09:00 .. 12:00, tick 30 min
		strip Ben's hour:
		  waits [wait] 09:10 .. 09:40: 30 min
		  hair is cut [cut] .. 10:10: 30 min
		panels:
		  09:00 .. 10:20, tick 10 min
		  break: 1 h 10 min, and no one comes
		  11:30 .. 12:00, tick 10 min
		lane The bench: Who waits
		  Ben [wait] 09:10 .. 09:40
		lane The chairs: Two
		  Left
		    Ada [cut] 09:00 .. 09:40
		    Ben [cut] .. 10:10
		  Right
		    Cleo [cut] 09:05 .. 09:55
		    Dan [cut] 11:40 ..
		  at 09:40 -> The bench: a chair is free
		count People in a chair: both are taken
		  of: The chairs
		  full at: 2
		callout Ben in The bench: Ten minutes late: He comes when both chairs are taken.
		""";

	/// <summary>The forms of a group and a part, each as the lines a source has under <c>map:</c>.</summary>
	internal static readonly (string Form, string Says)[] MapForms = BuildMapForms();

	/// <summary>The forms of a line under a <c>route</c>.</summary>
	internal static readonly (string Form, string Says)[] RouteForms = BuildRouteForms();

	/// <summary>The worked example of a map, a whole source that has no problem but that the lines of its route are not drawn.</summary>
	internal const string MapExample = """
		figure How a book comes to the desk
		map:
		  The reader: At home.
		    Phone: Shows which books are in.
		  The library: One house with two rooms.
		    Desk: Staff read each request.
		    Shelves [store]: 9,000 books, by subject.
		route A request: From the phone to the shelf
		  Phone -> Desk: The reader asks for a book.
		  Desk -> Shelves: Staff fetch it.
		""";

	/// <summary>The forms of a block under <c>nest</c>.</summary>
	internal static readonly (string Form, string Says)[] NestForms = BuildNestForms();

	/// <summary>The form of a line under <c>blocks:</c>.</summary>
	internal static readonly (string Form, string Says)[] DetailForms = BuildDetailForms();

	/// <summary>The worked example of blocks inside blocks, a whole source that has no problem.</summary>
	internal const string NestExample = """
		figure Whose bicycle it is, and where it stands
		role owner = ask: whose it is
		nest Whose is it?
		  Family [owner]: Four people on the second floor.
		    Car: Parks in the street.
		    Bicycle
		nest Where does it stand?
		  House: Ten flats.
		    Cellar: Dry in winter.
		      Bicycle
		blocks:
		  Bicycle: Red, with a basket.
		    Lock: a chain with four digits
		""";

	/// <summary>The worked example of tracks, a whole source that has no problem.</summary>
	internal const string TracksExample = """
		figure Two ways to return a tool
		role staff = active: staff do this
		stages:
		  At the desk
		    brought
		    checked
		  shelved: The next person can take it.
		track By hand: Someone is at the desk.
		  brought
		  checked [staff]: Staff look for damage.
		  beside checked as in repair [wait]: A part is missing.
		  shelved [end]
		  fail checked -> brought: not clean, at most twice
		track By the hatch: It opens at night.
		  brought as dropped in
		  shelved [staff]: The next morning.
		table:
		  It takes: 5 minutes | 1 night
		""";

	/// <summary>The worked example of a path, a whole source that has no problem.</summary>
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

	/// <summary>The worked example of questions, a whole source that has no problem.</summary>
	internal const string QuestionsExample = """
		figure A reader brings a book back late. What does it cost?
		role pays = ask: the reader pays
		outcomes:
		  nothing: The desk takes the book back.
		    Next loan: at once
		  fee [pays]: 1 euro for each week.
		    Next loan: when it is paid
		questions:
		  Was the branch open on the last day?
		    No, it was closed -> nothing
		  How late is it?
		    3 days or less -> nothing: as a courtesy
		    More than 3 days -> fee
		trace 3 days or less: Due on Friday, and back on Monday.
		""";

	public static string Text { get; } = Build();

	private static (string Form, string Says)[] BuildBlockForms() =>
	[
		("name [role, mark]: One sentence.", "One role at most, besides 'end' or 'wait', and any marks"),
		("name: One sentence.\n  Heading: text\n  note: text", "More about the block: rows and notes"),
		("one + two: One sentence.", "Two states in one block. An edge names either"),
		("`name`: One sentence.", "A name in the monospaced face"),
	];

	private static (string Form, string Says)[] BuildHopForms() =>
	[
		("> event > (rule)", "What makes it go on, then a point"),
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
		("(rule) -> b: text", "A point's other answer. 'a -> (rule)' goes to one"),
		("any -> b: text", "From every state that has not ended. Stands alone before one arrow"),
		("fail join -> c: text\n  a: its own text\n  b: its own text\n  -> d: text", "Edges of one meaning in one line. The kind and the line's text may be\nleft out. '->' leaves the line for another block"),
	];

	private static (string Form, string Says)[] BuildQuestionForms() =>
	[
		("What is asked?\n  answer -> outcome: text", "Asked from the top, and the first answer that fits decides.\nIt leads to one outcome. The text may be left out"),
	];

	private static (string Form, string Says)[] BuildTrackForms() =>
	[
		("stage [role, mark]: What happens.", "A stage it has, in the order of 'stages:'. Rows and notes as in a block"),
		("stage as own name: What happens.", "The track's own name for the stage"),
		("beside stage as name [wait]: Why.", "A block off the line that comes back to it, or does not as an [end]"),
		("fail stage -> stage: text", "A way back, or one that skips stages. One arrow. A count is in the text"),
	];

	private static (string Form, string Says)[] BuildLaneForms() =>
	[
		("name [role, mark] 08:10 .. 08:30: text", "A span: whose time it is. Rows and notes as in a block. '08:10 ..' runs on"),
		("name [role] .. 08:45: text", "Starts where the span above it ends"),
		("at 08:20: text", "A moment"),
		("fail at 08:30 -> other lane: text", "What starts or stops something in another lane. The kind may be left out"),
		("place: text\n  name 08:10 .. 08:30", "A row of the lane, with its spans"),
		("note: text", "A note beside the lane"),
	];

	private static (string Form, string Says)[] BuildPanelForms() =>
	[
		("08:00 .. 08:30, tick 5 min: text", "A part of the clock. The tick and the text may be left out"),
		("break: what is not drawn", "Between two panels"),
	];

	private static (string Form, string Says)[] BuildCountForms() =>
	[
		("of: lane\nfull at: 2", "The lane whose spans are counted, and a limit or none"),
	];

	private static (string Form, string Says)[] BuildMapForms() =>
	[
		("group [role, mark]: What its parts share.\n  part [role, mark]: What it does.\n    note: text", "\nA group may stand in a group"),
		("part [store]: What it keeps.", "Drawn as a store. 'folder' is for one that keeps files"),
		("group below other: What it is.", "Stands under the other group. No group in a group has it"),
	];

	private static (string Form, string Says)[] BuildRouteForms() =>
	[
		("part -> part: What happens.", "A step, in the order they happen. It names parts and no group"),
	];

	private static (string Form, string Says)[] BuildNestForms() =>
	[
		("holder [role, mark]: What it is.\n  inner: What it is.", "A block around another one, to any depth"),
		("name", "The block in both chains. Its words stand once, best under 'blocks:'"),
	];

	private static (string Form, string Says)[] BuildDetailForms() =>
	[
		("name [role, mark]: What it is.\n  Heading: text\n  note: text", "What the block's own line leaves out: brackets, sentence, rows, notes"),
	];

	private static string Build()
	{
		var page = new StringBuilder();
		MockupReference.Lines(page, "", """
			figure: the .figure format on one page

			Write a figure to explain how something goes from a start to an end when one way is the usual one and other things
			happen off it, as in a life cycle: that is a path. Write one too for which case leads where: those are questions
			over their outcomes. Write one to compare processes stage by stage: those are tracks. And write one for what sits
			inside what when one thing sits in two others at once: that is a nest. Otherwise write a Mermaid type:
			stateDiagram-v2 for what goes round between its states and never ends, such as a lock, sequenceDiagram for
			messages, erDiagram for tables, gantt for dates, and flowchart for a system's parts. Lanes on one clock show how
			things hold each other up. STM checks them and does not draw them yet, so write a gantt where the picture is needed.
			A map: shows a system's parts too. STM draws them with the steps of each route under them, and not yet the lines.

			Write what things mean, with no colour, size or position. STM places and draws them.
			'stm figure --check life.figure' prints each problem and what to write.
			""");

		MockupReference.Heading(page, "LINES WITH NO INDENT  in any order after the first, each once unless it may repeat");
		foreach (var (word, rest, says) in FigureSyntax.LineTable)
		{
			MockupReference.Row(page, word + rest, 40, says);
		}

		MockupReference.Lines(page, "  ", """
			Everything else is indented under a part, two spaces a level, with no tab. What follows a line's first ': '
			is text and needs no quotes. In it `code` is monospaced and **words** are bold. Headings may be left out. Define
			only what you use. %% starts a comment line. '%% @look midnight' picks a look.
			A figure has one of path:, outcomes: with questions:, stages: with track, time with lane, map: with route, and nest.
			row:, left: and right: go with path:, strip, panels:, count and callout with lane, and blocks: with map: and nest.
			A table: goes with a path or with tracks. It has a cell for each track. Under a path every row has as many cells as
			the first, which may name them.
			""");

		MockupReference.Heading(page, "BLOCKS  under row:, path:, left:, right: and outcomes:");
		Forms(page, BlockForms);
		MockupReference.Lines(page, "  ", $"""
			Every block but an end needs a sentence, of at most {FigureReader.LongestSentence} characters.
			A name stands once in a figure. Put it in double quotes, here and where a line uses it, when it holds a comma, a
			bracket, ' + ', '->' or ': ', or starts with the word {string.Join(", ", FigureSyntax.LineStarts)} or a kind.
			""");

		MockupReference.Heading(page, "HOPS  between two blocks of the path, or left out");
		Forms(page, HopForms);
		MockupReference.Lines(page, "  ", "A point is a rule with more than one answer. One goes on, and an edge from the point gives each other one.");

		MockupReference.Heading(page, "EDGES  under left: or right:, the side they are drawn at, with the indent of its blocks");
		Forms(page, EdgeForms);
		MockupReference.Lines(page, "  ", $"""
			An edge names any block of the figure. Its text is at most {FigureReader.LongestLabel} words. Every side block needs an edge, and a
			hop needs none.
			""");

		MockupReference.Heading(page, "QUESTIONS  under questions:");
		Forms(page, QuestionForms);
		MockupReference.Lines(page, "  ", """
			The words of an answer need double quotes only when they hold ' -> ' or ': '. The rows of the outcomes are one
			table, so give each outcome the same headings. Every outcome needs an answer that leads to it.
			""");

		MockupReference.Heading(page, "TRACKS  under each 'track', in a figure with 'stages:' and no 'path:'");
		Forms(page, TrackForms);
		MockupReference.Lines(page, "  ", """
			Leave out a stage that the process does not have: its line passes the stage thin. A stage needs no sentence, and a
			track needs one. A cell with ' | ' in it stands in backticks.
			""");
		page.Append('\n');
		MockupReference.Lines(page, "  ", TracksExample);

		MockupReference.Heading(page, "LANES  under each 'lane', in a figure with 'time'");
		Forms(page, LaneForms);
		MockupReference.Lines(page, "  ", $"""
			A time is 08:30, 2027-03-03 08:30, or a number as in 'time 0 .. 30 min' with {string.Join(", ", FigureTimes.Units)}: one form in a figure.
			An end on its start's day needs no date. Spans of one row do not overlap. In a lane with no rows those of different
			names may. A strip has spans alone.
			""");
		page.Append("\n  Under panels:\n");
		Forms(page, PanelForms);
		page.Append("\n  Under a count\n");
		Forms(page, CountForms);
		page.Append('\n');
		MockupReference.Lines(page, "  ", LanesExample);

		MockupReference.Heading(page, "MAPS  under 'map:', in a figure with no 'path:'");
		Forms(page, MapForms);
		MockupReference.Heading(page, "ROUTES  under each 'route' of a map");
		Forms(page, RouteForms);
		MockupReference.Lines(page, "  ", """
			A map needs a route, because the routes place its groups: one column to the right for each group that a step comes
			to. The parts of a group stand in the order of their lines, so write them in the order the route reaches them.
			STM numbers the steps, and a step two routes share has one number. A part's rows go under 'blocks:'.
			""");
		page.Append('\n');
		MockupReference.Lines(page, "  ", MapExample);

		MockupReference.Heading(page, "NEST  under each 'nest', and then under 'blocks:'");
		Forms(page, NestForms);
		Forms(page, DetailForms);
		MockupReference.Lines(page, "  ", """
			The first nest closes in from the left and the second from the right. What is in both stands between them. A
			figure has no third. A block stands once in a chain, never inside itself, and has no edge.
			""");
		page.Append('\n');
		MockupReference.Lines(page, "  ", NestExample);

		MockupReference.Heading(page, "TONES  for role and kind");
		foreach (var (word, says) in FigureSyntax.ToneTable)
		{
			MockupReference.Row(page, word, 11, says);
		}

		MockupReference.Heading(page, "KNOWN  without a line, which may still change the tone or the words");
		foreach (var (word, tone, says) in FigureSyntax.KnownRoleTable)
		{
			MockupReference.Row(page, $"role {word} = {FigureSyntax.WordOf(tone)}", 23, says);
		}

		foreach (var (word, tone, says) in FigureSyntax.KnownKindTable)
		{
			MockupReference.Row(page, $"kind {word} = {FigureSyntax.WordOf(tone)}", 23, says);
		}

		MockupReference.Heading(page, "EXAMPLE OF A PATH  Define your own roles and marks");
		MockupReference.Lines(page, "", Example);
		MockupReference.Heading(page, "EXAMPLE OF QUESTIONS");
		MockupReference.Lines(page, "", QuestionsExample);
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
