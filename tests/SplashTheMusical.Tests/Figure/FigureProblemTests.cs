using CsCheck;

namespace SplashTheMusical.Tests.Figure;

/// <summary>Each problem of a figure, as <c>stm</c> prints it: its place, its code and what to write.</summary>
public class FigureProblemTests
{
	// Lines 1 to 14. The cases put their lines after it, from line 15 on.
	private const string Start = """
		figure Life cycle of a pull request
		role work = active: something runs
		mark runner: Uses a CI runner
		kind refund = other: money goes back
		path:
		  checks [work, runner]: The required checks run.
		  > checks passed > (merge rules)
		  queued: Waits for its turn.
		  merged [end]: main holds the change.
		left:
		  conflicted: main moved, and the branch no longer merges.
		  fail queued -> conflicted: main moved
		  refund (merge rules) -> conflicted
		right:

		""";

	[VerifyTest]
	public void TheStartOfTheCasesHasNoProblem() => FigureReaderTests.Parse(Start).Problems.Should().BeEmpty();

	/// <summary>The edge that the design's example of this problem gives.</summary>
	[VerifyTest]
	public void AnEdgeToNoBlockIsRefusedWithItsLineAndTheNearestName()
	{
		var (document, problems) = FigureReaderTests.Parse(Start + "  fail queued -> conflict: main moved\n");

		document.Should().BeNull();
		problems.Should().Equal(["15:18: error UnknownBlock: The edge 'queued -> conflict' names no block 'conflict'. Did you mean 'conflicted'?"]);
		Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(Start + "  fail queued -> conflict: main moved\n"));
	}

	[VerifyTest]
	[Row("  queued -> zebra", "15:13: error UnknownBlock: The edge 'queued -> zebra' names no block 'zebra'. Write a line for it under 'path:', 'left:' or 'right:': 'zebra: <what happens there>'.")]
	[Row("  merge rules -> queued", "15:3: error UnknownBlock: The edge 'merge rules -> queued' names no block 'merge rules'. Did you mean '(merge rules)'?")]
	[Row("  queued -> (merge rule)", "15:13: error UnknownPoint: The edge 'queued -> (merge rule)' names no point '(merge rule)'. Did you mean '(merge rules)'?")]
	[Row("  queued + checks -> merged", "15:12: error UnknownBlock: 'queued' and 'checks' are two blocks. Join them with a comma: 'queued, checks'.")]
	[Row("  fial queued -> merged", "15:3: error UnknownKind: 'fial' is not a kind of this figure. Did you mean 'fail'?")]
	[Row("  weekly queued -> merged", "15:3: error UnknownKind: 'weekly' is not a kind of this figure. The kinds are flow, fail, act and refund. Write one of them, or define it with no indent: 'kind weekly = <tone>: <what it says>'.")]
	[Row("  weekly join -> merged\n    queued: a", "15:3: error UnknownKind: 'weekly' is not a kind of this figure. The kinds are flow, fail, act and refund. Write one of them, or define it with no indent: 'kind weekly = <tone>: <what it says>'.")]
	[Row("  slow [wrok]: Text.", "15:9: error UnknownRole: 'wrok' is neither a role nor a mark of this figure. Did you mean 'work'?")]
	[Row("  slow [zebra]: Text.", "15:9: error UnknownRole: 'zebra' is neither a role nor a mark of this figure. Define it with no indent above the path: 'role zebra = <tone>: <what it says>' or 'mark zebra: <what it says>'.")]
	[Row("role late = purple: it is late", "15:13: error UnknownTone: 'purple' is not a tone. The tones are plain, active, ask, good, muted, other and fail.")]
	[Row("role late =", "15:11: error UnknownTone: The role 'late' has no tone after its '='. The tones are plain, active, ask, good, muted, other and fail.")]
	[Row("role late: it is late", "15:6: error MissingTone: The role 'late' has no tone. Write 'role late = <tone>: <what it says>'. The tones are plain, active, ask, good, muted, other and fail.")]
	[Row("mark cache", "15:6: error MarkWithoutWords: The mark 'cache' has no words. Write 'mark cache: <what it says>'.")]
	[Row("mark cache:", "15:6: error MarkWithoutWords: The mark 'cache' has no words. Write 'mark cache: <what it says>'.")]
	[Row("mark cache = good: kept", "15:12: error InvalidLine: A mark has no tone. Write 'mark cache: <what it says>'.")]
	[Row("role: work", "15:1: error InvalidLine: The role has no name. Write 'role <name> = <tone>: <what it says>'.")]
	[Row("role work = ask", "15:6: error DuplicateName: 'work' is the role of line 2 already. Give this role another name.")]
	[Row("role runner = ask", "15:6: error DuplicateName: 'runner' is the mark of line 3 already. Give this role another name.")]
	[Row("mark end: it is over", "15:6: error DuplicateName: 'end' is a role that every figure has already. Give this mark another name.")]
	[Row("kind refund = ask", "15:6: error DuplicateName: 'refund' is the kind of line 4 already. Give this kind another name.")]
	[Row("kind money back = ask", "15:6: error InvalidLine: 'money back' cannot name a kind, because a kind stands first on an edge's line. Take one word that holds no comma, bracket, quote or arrow and is not any, at, break, join or note.")]
	[Row("  queued: Again.", "15:3: error DuplicateName: The name 'queued' is the block of line 8 already. An edge could mean either, so give this block another name.")]
	[Row("  late [work, work]: Text.", "15:15: error TwoRoles: 'work' stands twice in the brackets.")]
	[Row("  late [end, wait]: Text.", "15:14: error TwoRoles: A block has one role besides 'end' or 'wait', and this one has 'end' and 'wait'. Write what the second says as a mark.")]
	[Row("  late [work: Text.", "15:8: error InvalidLine: The roles and marks of a block stand in one pair of square brackets after its name: 'name [role, mark]: what happens there'.")]
	[Row("  late (again): Text.", "15:3: error NameNeedsQuotes: The name holds '(', which its line reads as syntax. Write it in double quotes: \"late (again)\".")]
	[Row("  at the depot: Text.", "15:3: error NameNeedsQuotes: 'at' starts a line of its own kind. Give the block another name, or write \"at the depot\" in double quotes here and in its edges.")]
	[Row("  refund desk [work]: Pays.", "15:3: error NameNeedsQuotes: 'refund' is a kind, and a kind starts an edge. Give the block another name, or write \"refund desk\" in double quotes here and in its edges.")]
	[Row("  fail safe + late: Text.", "15:3: error NameNeedsQuotes: 'fail' is a kind, and a kind starts an edge. Give the block another name, or write \"fail safe\" in double quotes here and in its edges.")]
	[Row("  fail queued: main moved", "15:3: error NameNeedsQuotes: 'fail' is a kind, and a kind starts an edge. Give the block another name, or write \"fail queued\" in double quotes here and in its edges.")]
	[Row("  \"refund desk\": Pays.\n  refund desk -> merged: paid", "16:3: error NameNeedsQuotes: 'refund' is a kind, and a kind starts an edge. Write the block's name in double quotes: \"refund desk\".")]
	[Row("  fail -> queued", "15:3: error NameNeedsQuotes: 'fail' starts a line of its own kind. Write the name in double quotes: \"fail\".")]
	[Row("  \"late: Text.", "15:3: error InvalidLine: A name in double quotes ends at its second quote, holds no other one and is not empty.")]
	[Row("  queued->merged: text", "15:3: error NameNeedsQuotes: An edge is written 'from -> to: what happens', with a space at each side of '->'. A name that holds '->' stands in double quotes.")]
	[Row("  queued ->: text", "15:3: error InvalidLine: An edge names a block at each side of its arrow. Write 'from -> to: what happens'.")]
	[Row("  queued, -> merged", "15:11: error InvalidLine: A name is missing here.")]
	[Row("  queued -> any", "15:13: error InvalidLine: 'any' stands for every state that has not ended, so it is the one source of an edge with one arrow: 'any -> closed: close'. Write a block named any in double quotes.")]
	[Row("  > passed", "15:3: error InvalidLine: A hop stands between two blocks of 'path:'. Write an edge here: 'from -> to: what happens'.")]
	[Row("  join -> merged", "15:3: error InvalidLine: The 'join' joins nothing. Write 'join -> target: text' with a row under it for each source, 'source: text'.")]
	[Row("  join -> merged\n    -> checks: a", "15:3: error InvalidLine: The 'join' has no source. Write 'join -> target: text' with a row under it for each source, 'source: text'.")]
	[Row("  join -> merged, checks\n    queued: a", "15:11: error InvalidLine: A 'join' has one target. Write another one as a row, '-> target: text'.")]
	[Row("  join -> merged\n    queued, checks: a", "16:5: error InvalidLine: A row of a 'join' names one block. Write the other on a row of its own.")]
	[Row("  join -> merged\n    queued -> checks: a", "16:5: error InvalidLine: A row of a 'join' is a source and its text, 'source: text', or an edge that leaves the line, '-> target: text'.")]
	[Row("  join -> merged\n    any: a", "16:5: error InvalidLine: 'any' stands for every state that has not ended, and no 'join' takes it. Write 'any -> target: text' on a line of its own.")]
	[Row("  queued -> merged: a\n    more", "16:5: error InvalidIndent: The line has more indent than an edge that is not a 'join' above it, which takes no lines. Give both the same indent.")]
	[Row("  late: Text.\n    queued -> late: a", "16:5: error MisplacedEdge: The edge has more indent than the block above it, so it would be a row of that block. Write it under 'left:' or 'right:' with the indent of the blocks there.")]
	[Row("  late: Text.\n  note: Later.", "16:3: error InvalidIndent: A note about a block has more indent than the block, and stands on a line under it.")]
	[Row("  late: Text.\n\t  Takes: a day", "16:1: error InvalidIndent: The line is indented with something other than spaces. Write two spaces for each level, and no tab.")]
	[Row("  late: 100%%{x}", "15:12: error InvalidLine: '%%{' starts a directive, which stands on a line of its own.")]
	[Row("queued -> merged: a", "15:1: error UnknownKey: An edge has an indent, and stands under 'left:' or 'right:', the side it is drawn at.")]
	[Row("patj: The way", "15:1: error UnknownKey: 'patj' starts no line of a figure. Did you mean 'path'? A line with no indent starts with figure, subtitle:, source:, leftout:, direction:, role, kind, mark, point:, row:, path:, left:, right:, outcomes:, questions:, trace, stages:, track, table:, time, strip, panels:, lane, count, callout, map:, route or notes:, and a block stands indented under 'path:', 'left:' or 'right:'.")]
	[Row("blocks:\n  A: Text.", "15:1: error NotBuilt: 'blocks' belongs to an arrangement that is not built yet. A figure has 'path:' now, with 'row:' above it and 'left:' and 'right:' beside it, 'questions:' with 'outcomes:', 'stages:' with a 'track' for each process, 'time' with a 'lane' for each thing on the clock, or 'map:' with a 'route' through its parts.")]
	[Row("questions:\n  Did it pass?\n    Yes -> merged", "15:1: error TwoArrangements: 'questions' and the 'path' of line 5 belong to two arrangements, and a figure has one: 'path:' with 'row:', 'left:' and 'right:', 'questions:' with 'outcomes:' and 'trace', 'stages:' with 'track', 'time' with 'lane', 'strip', 'panels:', 'count' and 'callout', or 'map:' with 'route'. A 'table:' goes with the first and the third. Write two figures.")]
	[Row("path:\n  a: First.", "15:1: error DuplicateLine: A figure has one 'path:', and it is on line 5. Write both as one.")]
	[Row("figure Another", "15:1: error DuplicateLine: The source has one figure, whose keyword line is its first.")]
	[Row("subtitle A word", "15:1: error InvalidLine: Write 'subtitle: <one sentence>', with a colon after the word and a space after the colon.")]
	[Row("subtitle:Close", "15:1: error InvalidLine: Write 'subtitle: <one sentence>', with a colon after the word and a space after the colon.")]
	[Row("source:", "15:1: error InvalidLine: 'source:' has no text. Write 'source: <the file, page or person it was made from>', or leave the line out.")]
	[Row("direction: up", "15:1: error InvalidLine: 'up' is not a direction. A path runs 'right' or 'down', which is what it does without the line.")]
	[Row("notes: One note", "15:8: error InvalidLine: 'notes:' has no text. Write each note on an indented line under it.")]
	public void AnErrorStopsARenderAndSaysWhatToWrite(string lines, string problem)
	{
		var (document, problems) = FigureReaderTests.Parse(Start + lines + "\n");

		document.Should().BeNull();
		problems.Where(p => p.Contains(" error ", StringComparison.Ordinal)).Should().Equal([problem]);
	}

	[VerifyTest]
	[Row("figure: A title\npath:\n  a: First.", "1:1: error InvalidLine: The title stands after the keyword with no colon between them. Write 'figure <title>'.")]
	[Row("figure A\nnotes:\n  One.", "1:1: error NoArrangement: The figure has no 'path:', no 'questions:', no 'stages:', no 'lane' and no 'map:'. Write 'path:' with a line under it for each block of the usual way, 'outcomes:' and 'questions:' to say which case leads where, 'stages:' with a 'track' for each process that the figure compares, 'time' with a 'lane' for each thing that shares the clock, or 'map:' with a 'route' for a way through the parts of a system. Write a 'flowchart' when none of them fits.")]
	[Row("figure A\nleft:\n  a [end]", "1:1: error NoArrangement: The figure has no 'path:'. Write 'path:' with a line under it for each block of the usual way, or write a 'flowchart' when no way is the usual one.")]
	[Row("figure A\npath:", "2:1: error NoArrangement: The path has no blocks. Write each on an indented line, 'name [role, mark]: what happens there'.")]
	[Row("figure A\n  path:\nrow:", "2:3: error InvalidIndent: The line has an indent, and no line above it takes one. Write it under 'path:', 'left:' or 'right:', or with no indent.")]
	[Row("figure A\npatj:\n  a: 1", "2:1: error UnknownKey: 'patj' starts no line of a figure. Did you mean 'path'? A line with no indent starts with figure, subtitle:, source:, leftout:, direction:, role, kind, mark, point:, row:, path:, left:, right:, outcomes:, questions:, trace, stages:, track, table:, time, strip, panels:, lane, count, callout, map:, route or notes:, and a block stands indented under 'path:', 'left:' or 'right:'.")]
	[Row("figure A\npath:\n  a: 1\n  b: 2\n  a: 3", "5:3: error PathRepeats: The path visits 'a' twice, first on line 3. A path goes one way. Write a way back as an edge under 'left:', such as 'b -> a: <what happens>'.")]
	[Row("figure A\npath:\n  a: 1\n  a -> b: on\n  b: 2", "4:3: error MisplacedEdge: An edge stands under 'left:' or 'right:', the side it is drawn at. The blocks of a path and of a row are joined in their order without one.")]
	[Row("figure A\npath:\n  > on\n  a: 1", "3:3: error InvalidLine: A hop stands between two blocks of the path, and no block stands above this one.")]
	[Row("figure A\npath:\n  a: 1\n  > on\n  > off\n  b: 2", "5:3: error InvalidLine: A hop stands between two blocks of the path, and no block stands above this one.")]
	[Row("figure A\npath:\n  a: 1\n  > on", "4:3: error InvalidLine: A hop stands between two blocks of the path, and no block stands under this one.")]
	[Row("figure A\npath:\n  a: 1\n    > on\n  b: 2", "4:5: error InvalidIndent: A hop has the indent of the blocks it stands between, and this one has more.")]
	[Row("figure A\npath:\n  a: 1\n  > on > rules\n  b: 2", "4:5: error InvalidLine: A hop has one event, and a point after it in round brackets. Write '> event > (point)', '> event' or '> (point)'.")]
	[Row("figure A\npath:\n  a: 1\n  > on > (rules) now\n  b: 2", "4:10: error InvalidLine: A point's name stands in round brackets at the end of the hop. Write '> event > (point)', '> event' or '> (point)'.")]
	[Row("figure A\npath:\n  a: 1\n  > (x)\n  b: 2\n  > (x)\n  c: 3", "6:5: error DuplicateName: The point '(x)' is on the hop of line 4 already. Give this one another name.")]
	[Row("figure A\npath:\n  a: 1\n    Row: x\n      more: y", "5:7: error InvalidIndent: The line has more indent than a row of a block above it, which takes no lines. Give both the same indent.")]
	[Row("figure A\npath:\n  a: 1\n    note:", "4:5: error InvalidLine: The note has no text. Write 'note: <what a reader should know>'.")]
	[Row("figure A\npath:\n  a: 1\n    note :", "4:5: error InvalidLine: The note has no text. Write 'note: <what a reader should know>'.")]
	public void AnErrorOfAWholeFigureSaysWhatToWrite(string source, string problem)
	{
		var (document, problems) = FigureReaderTests.Parse(source);

		document.Should().BeNull();
		problems.Should().Equal([problem]);
	}

	[VerifyTest]
	[Row("  late\n  queued -> late", "15:3: warning NoSentence: The block 'late' has no sentence. Say in one sentence what happens here.")]
	[Row("  late: Text.\n  queued -> late: one two three four five six seven eight nine", "16:19: warning LongLabel: The text of 'queued -> late' has 9 words. An edge's text is 8 or fewer.")]
	[Row("  join -> merged\n    queued: one two three four five six seven eight nine", "16:13: warning LongLabel: The text of 'queued' in 'join -> merged' has 9 words. An edge's text is 8 or fewer.")]
	[Row("  late: Text.", "15:3: warning Unreached: No edge reaches the block 'late'. Write one under it, such as 'checks -> late: <what happens>'.")]
	[Row("role late = other: it is late", "15:6: warning UnusedWords: The legend has no entry for the role 'late', because no block has it. Use it or leave the line out.")]
	[Row("mark late: it is late", "15:6: warning UnusedWords: The legend has no entry for the mark 'late', because no block has it. Use it or leave the line out.")]
	[Row("kind late = other: it is late", "15:6: warning UnusedWords: The legend has no entry for the kind 'late', because no edge has it. Use it or leave the line out.")]
	[Row("kind flow: goes on", "15:6: warning UnusedWords: The legend never names the kind 'flow', so its words are not drawn. Leave them out.")]
	public void AWarningComesWithTheDocument(string lines, string problem)
	{
		var (document, problems) = FigureReaderTests.Parse(Start + lines + "\n");

		document.Should().NotBeNull();
		problems.Should().Equal([problem]);
	}

	/// <summary>The name of a refused block is one problem, wherever the edges use it, and the rest of their lines is still read.</summary>
	[VerifyTest]
	public void ABlockNamedAfterAKindIsOneProblemAndNotOneForEachOfItsEdges()
	{
		var problems = FigureReaderTests.Parse(Start + """
			  refund desk + till: Pays.
			  queued -> refund desk: asks
			  refund desk -> till: pays
			  fail refund desk -> mergd: no money
			  any -> till
			  join -> merged
			    refund desk: paid
			""").Problems;

		problems.Should().Equal([
			"15:3: error NameNeedsQuotes: 'refund' is a kind, and a kind starts an edge. Give the block another name, or write \"refund desk\" in double quotes here and in its edges.",
			"18:23: error UnknownBlock: The edge 'refund desk -> mergd' names no block 'mergd'. Did you mean 'merged'?",
		]);
	}

	/// <summary>A kind before a name that is a block too is the kind, as the line reads.</summary>
	[VerifyTest]
	public void AKindBeforeABlockIsTheKindWhereBothReadingsNameABlock()
	{
		var (document, problems) = FigureReaderTests.Parse(Start + "  \"refund desk\": Pays.\n  desk: Where the payer sits.\n  refund desk -> \"refund desk\"\n");

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		NotNull(document).Right!.Edges[0].Kind.Should().Be("refund");
	}

	/// <summary>A point has a second answer where an edge leaves it, and an edge into it gives none.</summary>
	[VerifyTest]
	[Row("", false)]
	[Row("  a -> (rule)", false)]
	[Row("  join -> (rule)\n    a: 1\n    b: 2", false)]
	[Row("  (rule) -> c", true)]
	[Row("  a, (rule) -> c", true)]
	[Row("  a -> (rule) -> c", true)]
	[Row("  a <-> (rule)", true)]
	[Row("  join -> c\n    (rule): no\n    a: 1", true)]
	public void APointThatNoEdgeLeavesGetsAWarning(string edges, bool leaves)
	{
		foreach (var side in new[] { "left:", "right:" })
		{
			var (document, problems) = FigureReaderTests.Parse($"figure\npath:\n  a: First.\n  > asked > (rule)\n  b: Second.\n  c [end]\n{side}\n{edges}\n");

			document.Should().NotBeNull();
			problems.Should().Equal(leaves ? [] : [
				"4:3: warning Unreached: No edge leaves the point '(rule)', so it has one answer and decides nothing. Write where its other answer leads under 'left:' or 'right:', such as 'fail (rule) -> <block>: <what happens>', or leave the point out.",
			]);
		}
	}

	[VerifyTest]
	public void ASentenceOfMoreThanThreeLinesAndWordsForNoPointGetAWarning()
	{
		var (document, problems) = FigureReaderTests.Parse($"figure\npoint: a rule decides\npath:\n  a: {new string('x', 121)}\n  b: {new string('x', 120)}\n  c [end]\n");

		document.Should().NotBeNull();
		problems.Should().Equal([
			"2:1: warning UnusedWords: The legend has no entry for 'point:', because the path has no point. Leave the line out. A point is for a rule with more than one answer: it stands on a hop, '> what happens > (its name)', and an edge leaves it for each other answer.",
			"4:6: warning LongText: The sentence of 'a' has 121 characters, which is more than three lines. Keep it to 120, and write the rest as rows, 'Heading: text', on indented lines under it.",
		]);
	}

	// Lines 1 to 12. The cases put their lines after it, from line 13 on, as answers of the second question.
	private const string Questions = """
		figure A card is declined
		role over = muted: the order ends
		outcomes: What happens
		  same card: The shop tries once more.
		  another card: The page asks for one.
		  cancel [over]: The goods go back.
		questions:
		  Did the bank answer?
		    No -> same card: after 2 s
		    No, for the third time -> another card
		  What is the reason?
		    It was stolen -> cancel

		""";

	[VerifyTest]
	public void TheStartOfTheQuestionsHasNoProblem() => FigureReaderTests.Parse(Questions).Problems.Should().BeEmpty();

	[VerifyTest]
	[Row("    It has expired -> another crad", "13:23: error UnknownOutcome: The answer 'It has expired' of the question 'What is the reason?' names no outcome 'another crad'. Did you mean 'another card'?")]
	[Row("    It has expired -> zebra: now", "13:23: error UnknownOutcome: The answer 'It has expired' of the question 'What is the reason?' names no outcome 'zebra'. The outcomes are same card, another card and cancel. Write one of them, or a line for it under 'outcomes:': 'zebra: <what happens there>'.")]
	[Row("    None -> Did the bank answer?", "13:13: error UnknownOutcome: The answer 'None' of the question 'What is the reason?' names no outcome 'Did the bank answer?'. An answer leads to an outcome and not to a question. The questions are asked in order, so leave out an answer that only goes on to the next one.")]
	[Row("    None -> same card + cancel", "13:25: error UnknownOutcome: 'same card' and 'cancel' are two outcomes, and an answer leads to one.")]
	[Row("    None -> same card, cancel", "13:13: error InvalidLine: An answer leads to one outcome, 'answer -> outcome: text'. Put a name that holds a comma in double quotes, and the words of an answer that hold ' -> '.")]
	[Row("    None -> same card -> cancel", "13:13: error InvalidLine: An answer leads to one outcome, 'answer -> outcome: text'. Put a name that holds a comma in double quotes, and the words of an answer that hold ' -> '.")]
	[Row("    None ->: text", "13:10: error InvalidLine: The answer 'None' leads nowhere. Write the name of an outcome after its '->'.")]
	[Row("    -> cancel", "13:5: error InvalidLine: The answer has no words before its '->'. Write 'answer -> outcome: text'.")]
	[Row("    None: cancel", "13:5: error InvalidLine: An answer is written 'answer -> outcome: text', with a space at each side of '->'. Put its words in double quotes when they hold ' -> ' or ': '.")]
	[Row("    None->cancel", "13:5: error InvalidLine: An answer is written 'answer -> outcome: text', with a space at each side of '->'. Put its words in double quotes when they hold ' -> ' or ': '.")]
	[Row("    None <-> cancel", "13:5: error InvalidLine: An answer is written 'answer -> outcome: text', with a space at each side of '->'. Put its words in double quotes when they hold ' -> ' or ': '.")]
	[Row("    The note says: no -> cancel", "13:5: error InvalidLine: An answer is written 'answer -> outcome: text', with a space at each side of '->'. Put its words in double quotes when they hold ' -> ' or ': '.")]
	[Row("    \"No\" or so -> cancel", "13:5: error InvalidLine: An answer in double quotes ends at its second quote, holds no other one and is not empty.")]
	[Row("    It was stolen -> same card", "13:5: error DuplicateName: 'It was stolen' is an answer of this question already, on line 12. Give this one other words.")]
	[Row("    None -> cancel\n      more", "14:7: error InvalidIndent: The line has more indent than an answer above it, which takes no lines. Give both the same indent.")]
	[Row("  None -> cancel", "13:3: error InvalidLine: An answer has more indent than its question, and stands on a line under it. Write the question on the line above it.")]
	[Row("  Is a -> b so?\n    None -> cancel", "13:3: error InvalidLine: The question holds an arrow, which its line reads as an answer's. Write the question in double quotes.")]
	[Row("  \"Is it\" so?\n    None -> cancel", "13:3: error InvalidLine: A question in double quotes ends at its second quote, holds no other one and is not empty.")]
	[Row("  Is it late?:\n    None -> cancel", "13:14: error InvalidLine: A question ends with no colon. Write 'Is it late?', and its answers on lines under it.")]
	[Row("  Is it late?", "13:3: error InvalidLine: The question 'Is it late?' has no answer. Write each on a line with more indent under it, 'answer -> outcome: text'.")]
	[Row("None -> cancel", "13:1: error UnknownKey: An answer has more indent than its question, and stands on a line under it.")]
	[Row("questions:\n  Is it late?\n    None -> cancel", "13:1: error DuplicateLine: A figure has one 'questions:', and it is on line 7. Write both as one.")]
	[Row("outcomes:\n  late: L.", "13:1: error DuplicateLine: A figure has one 'outcomes:', and it is on line 3. Write both as one.")]
	[Row("trace It was stoln: On Monday.", "13:7: error UnknownAnswer: The trace names no answer 'It was stoln'. Did you mean 'It was stolen'?")]
	[Row("trace 7-10: On Monday.", "13:7: error UnknownAnswer: The trace names no answer '7-10'. Write the words of the answer that decided as they stand under its question.")]
	[Row("    No -> cancel\ntrace No: On Monday.", "14:7: error DuplicateName: 'No' is an answer on line 9 and on line 13, and the trace could mean either. Give the answer it follows words of its own.")]
	[Row("trace It was stolen: On Monday.\ntrace No: On Friday.", "14:1: error DuplicateLine: A figure follows one case, and its 'trace' is on line 13. Leave one of them out.")]
	[Row("trace: On Monday.", "13:1: error InvalidLine: The trace names no answer. Write 'trace <the words of an answer>: <the case>'.")]
	[Row("trace", "13:1: error InvalidLine: The trace names no answer. Write 'trace <the words of an answer>: <the case>'.")]
	[Row("trace \"No: On Monday.", "13:7: error InvalidLine: An answer in double quotes ends at its second quote, holds no other one and is not empty.")]
	[Row("trace It was stolen: On Monday.\n  more", "14:3: error InvalidIndent: The line has more indent than 'trace' above it, which takes no lines. Give both the same indent.")]
	[Row("path:\n  a: First.\nleft:\n  b: Later.", "13:1: error TwoArrangements: 'path' and the 'outcomes' of line 3 belong to two arrangements, and a figure has one: 'path:' with 'row:', 'left:' and 'right:', 'questions:' with 'outcomes:' and 'trace', 'stages:' with 'track', 'time' with 'lane', 'strip', 'panels:', 'count' and 'callout', or 'map:' with 'route'. A 'table:' goes with the first and the third. Write two figures.")]
	public void AnErrorInTheQuestionsSaysWhatToWrite(string lines, string problem)
	{
		var (document, problems) = FigureReaderTests.Parse(Questions + lines + "\n");

		document.Should().BeNull();
		problems.Should().Equal([problem]);
	}

	[VerifyTest]
	[Row("figure\nquestions:\n  Is it?\n    Yes -> x", "2:1: error NoArrangement: The figure has no 'outcomes:', where its answers lead. Write 'outcomes:' with an indented line under it for each, 'name [role, mark]: what happens there'.")]
	[Row("figure\noutcomes:\n  x: X.", "2:1: error NoArrangement: The figure has no 'questions:', which lead to its outcomes. Write 'questions:' with an indented line under it for each, and under each question its answers, 'answer -> outcome: text'.")]
	[Row("figure\nquestions:\noutcomes:\n  x: X.", "2:1: error NoArrangement: 'questions:' has no question. Write each on an indented line, and its answers on lines with more indent under it, 'answer -> outcome: text'.")]
	[Row("figure\nquestions:\n  Is it?\n    Yes -> x\noutcomes:", "5:1: error NoArrangement: 'outcomes:' has no outcome. Write each on an indented line, 'name [role, mark]: what happens there'.")]
	[Row("figure\nquestion:\n  Is it?\n    Yes -> x\noutcomes:\n  x: X.", "2:1: error UnknownKey: 'question' starts no line of a figure. Did you mean 'questions'? A line with no indent starts with figure, subtitle:, source:, leftout:, direction:, role, kind, mark, point:, row:, path:, left:, right:, outcomes:, questions:, trace, stages:, track, table:, time, strip, panels:, lane, count, callout, map:, route or notes:, and a block stands indented under 'outcomes:' or 'questions:'.")]
	[Row("figure\noutcomes What happens\n  x: X.\nquestions:\n  Is it?\n    Yes -> x", "2:1: error InvalidLine: Write 'outcomes: <heading>', with a colon after the word and a space after the colon.")]
	[Row("figure\noutcomes:\n  x: X.\n  any time: Y.\nquestions:\n  Is it?\n    Yes -> x\n    No -> any time", "4:3: error NameNeedsQuotes: 'any' starts a line of its own kind. Give the block another name, or write \"any time\" in double quotes here and in its answers.")]
	[Row("figure\noutcomes:\n  x: X.\n  x: Y.\nquestions:\n  Is it?\n    Yes -> x", "4:3: error DuplicateName: The name 'x' is the block of line 3 already. An answer could mean either, so give this block another name.")]
	[Row("figure\noutcomes:\n  x: X.\n  Yes -> x\nquestions:\n  Is it?\n    Yes -> x", "4:3: error MisplacedEdge: An outcome has no arrow. Write where an answer leads under its question in 'questions:', 'answer -> outcome: text'.")]
	[Row("figure\noutcomes:\n  x: X.\n    Yes -> x: on\nquestions:\n  Is it?\n    Yes -> x", "4:5: error MisplacedEdge: A row of an outcome has no arrow before its colon. Write where an answer leads under its question in 'questions:', 'answer -> outcome: text'.")]
	[Row("figure\noutcomes:\n  x: X.\n  > on\nquestions:\n  Is it?\n    Yes -> x", "4:3: error InvalidLine: A hop stands between two blocks of 'path:'. Write an outcome here: 'name [role, mark]: what happens there'.")]
	[Row("figure\n  outcomes:\nquestions:\n  Is it?\n    Yes -> x", "2:3: error InvalidIndent: The line has an indent, and no line above it takes one. Write it under 'outcomes:' or 'questions:', or with no indent.")]
	public void AnErrorOfAWholeFigureOfQuestionsSaysWhatToWrite(string source, string problem)
	{
		var (document, problems) = FigureReaderTests.Parse(source);

		document.Should().BeNull();
		problems.Should().Equal([problem]);
	}

	/// <summary>A trace may name an answer that is refused, or stand in a figure whose answers are, and gets no error of its own.</summary>
	[VerifyTest]
	[Row("    It has expired -> zebra\ntrace It has expired: On Monday.")]
	[Row("    It has expired: zebra\ntrace It has expired: On Monday.")]
	public void ATraceOfARefusedAnswerIsOneProblem(string lines) => FigureReaderTests.Parse(Questions + lines + "\n").Problems.Should().HaveCount(1);

	[VerifyTest]
	[Row("outcomes-late", "  late: The shop waits.\n", "7:3: warning Unreached: No answer leads to the outcome 'late'. Write one under its question, such as '<answer> -> late', or leave the outcome out.")]
	[Row("outcomes-bare", "  late\n", "7:3: warning NoSentence: The block 'late' has no sentence. Say in one sentence what happens here.|7:3: warning Unreached: No answer leads to the outcome 'late'. Write one under its question, such as '<answer> -> late', or leave the outcome out.")]
	[Row("end", "trace It was stolen\n", "13:1: warning NoSentence: The trace does not say which case it follows. Write 'trace <the words of an answer>: <the case>'.")]
	[Row("end", "direction: right\n", "13:1: warning UnusedWords: Only a path has a direction, and this figure has none. Leave the line out.")]
	[Row("end", "point: a rule decides\n", "13:1: warning UnusedWords: The legend has no entry for 'point:', because only a path has points. Leave the line out.")]
	[Row("end", "role late = ask\n", "13:6: warning UnusedWords: The legend has no entry for the role 'late', because no block has it. Use it or leave the line out.")]
	public void AWarningComesWithTheQuestions(string place, string lines, string expected)
	{
		var source = place == "end" ? Questions + lines : Questions.Replace("questions:\n", lines + "questions:\n", StringComparison.Ordinal);
		var (document, problems) = FigureReaderTests.Parse(source);

		document.Should().NotBeNull();
		problems.Should().Equal(expected.Split('|'));
	}

	[VerifyTest]
	public void EveryProblemIsReportedInTheOrderOfTheSource()
	{
		var problems = FigureReaderTests.Parse("figure\nleft:\n  a -> x\n  b -> y\npath:\n  a [late]: 1\n  b\nrole late = red\n").Problems;

		problems.Select(p => string.Join(' ', p.Split(' ')[..3])).Should().Equal([
			"3:8: error UnknownBlock:", "4:8: error UnknownBlock:", "7:3: warning NoSentence:", "8:13: error UnknownTone:",
		]);
	}

	[VerifyTest]
	public void AProblemCoversTheTextItIsAbout()
	{
		_ = Mermaid.Default.TryParse(Start + "  fail queued -> conflict: main moved\n", out _, out var diagnostics);

		diagnostics[0].Code.Should().Be("UnknownBlock");
		diagnostics[0].Length.Should().Be("conflict".Length);
	}

	/// <summary>A reader of any text gives a document or an error, and a document is written and read back.</summary>
	[VerifyTest]
	public void AnyMixOfLinesIsReadOrRefused()
	{
		string[] heads = ["path:", "left:", "right:", "row: r", "questions: q", "outcomes:", "trace b: t", "trace a", "notes:", "role w = ask", "kind k = fail: no", "mark m: yes", "subtitle: s", "", "%% c", "zebra"];
		string[] parts = ["a", "b", "\"", "\"c, d\"", " + ", ",", " -> ", " <-> ", "->", "(", ")", "[", "]", ":", ": ", " ", ">", "> ", "any", "join", "fail ", "k ", "note: ", "note", " : ", "[w, m]", "=", "%%", "`", "`c`", "\t"];
		var line = Gen.Select(Gen.Int[0, 3], Gen.OneOf(heads), Gen.OneOf(parts).Array[1, 6], (indent, head, rest) =>
			indent == 0 ? head : new string(' ', indent * 2) + string.Concat(rest));
		var read = 0;
		Check.Sample(
			line.Array[0, 8],
			lines =>
			{
				foreach (var start in new[] { "path:\n  a: A.\n  b: B.\n", "outcomes:\n  a: A.\n  b: B.\nquestions:\n  Is it?\n    b -> a\n" })
				{
					var source = "figure t\n" + start + string.Join('\n', lines.Where(l => l != "path:"));
					var (document, problems) = FigureReaderTests.Parse(source);
					(document is null).Should().Be(problems.Exists(p => p.Contains(" error ", StringComparison.Ordinal)), source);
					if (document is not null)
					{
						_ = Interlocked.Increment(ref read);
						Generation.RoundTripPropertyTests.AssertRoundTrips(document);
					}
				}
			},
			iter: 20_000);

		read.Should().BeGreaterThan(200);
	}

	/// <summary>What a read accepts, a write never refuses: every line of three fragments, in each place a line can stand.</summary>
	[VerifyTest]
	public void EveryLineThatIsReadIsWrittenBack()
	{
		string[] parts = ["", "a", "note", "fail", "join", "any", " ", ":", " : ", "::", " -> ", "> ", " > ", "(a)", "(", ")", "\"", "`", "`c`", " + ", ", ", "[w]", "=", "%%"];
		string[] places =
		[
			"  a: A.\n    {0}\n  b: B.\n",
			"  a: A.\n  {0}\n  b: B.\n",
			"  a: A.\n  > {0}\n  b: B.\n",
			"  a: A.\n  b: B.\nleft:\n  c: C.\n    {0}\n",
			"  a: A.\n  b: B.\nleft:\n  {0}\n",
			"  a: A.\n  b: B.\nleft: {0}\n  c: C.\n",
			"  a: A.\n  b: B.\nleft:\n  join -> b\n    {0}\n",
			"  a: A.\n  b: B.\nrow:\n  {0}\n",
			"  a: A.\n  b: B.\nnotes:\n  {0}\n",
			"  a: A.\n  b: B.\nrole {0} = ask\n",
			"  a: A.\n  b: B.\nkind {0} = ask\n",
			"  a: A.\n  b: B.\nmark {0}: M\n",
		];
		string[] questions =
		[
			"  {0}\nquestions:\n  Is it?\n    Yes -> a\n",
			"questions:\n  {0}\n    Yes -> a\n",
			"questions:\n  Is it?\n    {0}\n",
			"questions:\n  Is it?\n    {0} -> a\n",
			"questions:\n  Is it?\n    Yes -> {0}\n",
			"questions:\n  Is it?\n    a \"{0} -> a\n",
			"questions:\n  Is it?\n    Yes -> a\ntrace {0}: t\n",
			"questions:\n  Is it?\n    a -> a\n    a : -> a\ntrace {0}\n",
		];
		var lines = new HashSet<string>(from a in parts from b in parts from c in parts select a + b + c, StringComparer.Ordinal);
		var problems = new System.Collections.Concurrent.ConcurrentQueue<string>();
		var read = 0;
		var sources = places.Select(place => "path:\n" + place).Concat(questions.Select(place => "outcomes:\n  a: A.\n" + place));
		Parallel.ForEach(from place in sources from line in lines select "figure t\nrole w = ask\n" + place.Replace("{0}", line, StringComparison.Ordinal), source =>
		{
			if (FigureReaderTests.Parse(source).Document is not { } document)
			{
				return;
			}

			_ = Interlocked.Increment(ref read);
			try
			{
				var (again, diagnostics) = FigureReaderTests.Parse(Mermaid.Default.Write(document));
				var difference = again is null
					? string.Join("; ", diagnostics)
					: Generation.DocumentDump.FirstDifference(Generation.DocumentDump.Lines(document), Generation.DocumentDump.Lines(again));
				if (difference is not null)
				{
					problems.Enqueue($"{source}{difference}");
				}
			}
			catch (ArgumentException exception)
			{
				problems.Enqueue($"{source}{exception.Message}");
			}
		});

		problems.Should().BeEmpty($"{problems.Count} sources\n{string.Join("\n\n", problems.Take(10))}");
		read.Should().BeGreaterThan(1_000);
	}
}
