using CsCheck;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Figure;

/// <summary>What the reader keeps of a figure of lanes on one clock, and each problem of one with what it says to write.</summary>
public class FigureLanesTests
{
	// Lines 1 to 16. The cases put their lines after it, from line 17 on, as lines of the lane "The bar".
	private const string Start = """
		figure Two baristas
		role making = active: a drink is made
		time 08:00 .. 10:20, tick 20 min
		strip Ada's 11 minutes:
		  waits [wait] 08:02 .. 08:10
		  is made [making] .. 08:13
		lane The line: Has ordered
		  Ada [wait] 08:02 .. 08:10
		  Ben [wait] 08:03 .. 08:12
		  at 08:10 -> The bar: Ada's turn
		lane The machine
		  Left place
		    Cleo 08:01 .. 08:10
		  Right place
		    Dan 08:02 .. 08:12
		lane The bar: Two places

		""";

	private const string Span = "  Eve 08:30 .. 08:40\n";

	[VerifyTest]
	public void TheStartOfTheCasesHasNoProblem() => FigureReaderTests.Parse(Start + Span).Problems.Should().BeEmpty();

	/// <summary>The step that this arrangement came from asks for this: both times are in the message.</summary>
	[VerifyTest]
	public void ASpanThatEndsBeforeItStartsIsRefusedWithBothTimes()
	{
		const string Source = Start + "  Ada [making] 08:13 .. 08:10: a flat white\n";
		var (document, problems) = FigureReaderTests.Parse(Source);

		document.Should().BeNull();
		problems.Should().Equal(["17:3: error TimeOrder: The span 'Ada' ends at 08:10, before it starts at 08:13. Change one of them."]);
		Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(Source));
	}

	[VerifyTest]
	// A span.
	[Row("  Ada 08:10 .. 08:10", "17:3: error TimeOrder: The span 'Ada' starts and ends at 08:10, so it takes no time. Change one of them, or write a moment: 'at 08:10: Ada'.")]
	[Row("  Ada 07:50 .. 08:10", "17:3: error OutsideTime: The span 'Ada' runs from 07:50 to 08:10, and the figure's 'time' from 08:00 to 10:20. Change one of them.")]
	[Row("  Ada 10:10 .. 10:30", "17:3: error OutsideTime: The span 'Ada' runs from 10:10 to 10:30, and the figure's 'time' from 08:00 to 10:20. Change one of them.")]
	[Row("  Ada 10:20 ..", "17:3: error OutsideTime: The span 'Ada' runs from 10:20 on, and the figure's 'time' from 08:00 to 10:20. Change one of them.")]
	[Row("  Ada 08:10 .. 08:20\n  Ada 08:15 .. 08:30", "18:3: error SpansOverlap: The span 'Ada' starts at 08:15, and 'Ada' of line 17, which starts at 08:10 in the same row, ends at 08:20. One name is one thing, which is not here twice at once. Change a time, or give one of them another name.")]
	[Row("  Left\n    Ada 08:10 .. 08:20\n    Ben 08:15 .. 08:30", "19:5: error SpansOverlap: The span 'Ben' starts at 08:15, and 'Ada' of line 18, which starts at 08:10 in the same row, ends at 08:20. Change a time, or move one of them to another row.")]
	[Row("  Left\n    Ben 08:15 .. 08:30\n    Ada 08:10 .. 08:20", "18:5: error SpansOverlap: The span 'Ben' starts at 08:15, and 'Ada' of line 19, which starts at 08:10 in the same row, ends at 08:20. Change a time, or move one of them to another row.")]
	[Row("  Left\n    Ada 08:10 ..\n    Ben 08:15 .. 08:30", "19:5: error SpansOverlap: The span 'Ben' starts at 08:15, and 'Ada' of line 18, which starts at 08:10 in the same row, has no end. Change a time, or move one of them to another row.")]
	[Row("  Ada .. 08:10", "17:3: error InvalidTime: The span 'Ada' has no start, and no span stands above it. Write one before its '..', such as '08:00'.")]
	[Row("  Ada 08:10 ..\n  Ben .. 08:30", "18:3: error InvalidTime: The span 'Ben' has no start, and 'Ada' above it has no end. Write one of them.")]
	[Row("  Ada 8h10 .. 08:30", "17:7: error InvalidTime: '8h10' is not a time. Write it as the 'time' line has its times, such as '08:00'. When it is part of the name, write the name in double quotes: \"Ada 8h10\".")]
	[Row("  Ada [making] soon .. 08:30", "17:16: error InvalidTime: 'soon' is not a time. Write it as the 'time' line has its times, such as '08:00'.")]
	[Row("  Ada 08:10 .. 08:61", "17:16: error InvalidTime: '08:61' is not a time. Write it as the 'time' line has its times, such as '08:00'.")]
	[Row("  Job 7 .. 08:30", "17:7: error InvalidTime: '7' is not written as the 'time' line has its times, such as '08:00'. When it is part of the name, write the name in double quotes: \"Job 7\".")]
	[Row("  Ada 2027-03-03 08:10 .. 08:30", "17:7: error InvalidTime: '2027-03-03 08:10' is not written as the 'time' line has its times, such as '08:00'. When it is part of the name, write the name in double quotes: \"Ada 2027-03-03 08:10\".")]
	[Row("  Ada 08:10 - 08:30", "17:3: error InvalidLine: A span has a start and an end, 'name [role] <start> .. <end>: text', with a space at each side of '..'. A moment is 'at <time>: text', and a row has its spans on lines with more indent under it.")]
	[Row("  Ada 08:10..08:30", "17:3: error InvalidLine: A span has a start and an end, 'name [role] <start> .. <end>: text', with a space at each side of '..'. A moment is 'at <time>: text', and a row has its spans on lines with more indent under it.")]
	[Row("  08:10 .. 08:30: nobody", "17:3: error InvalidLine: The span has no name before its times. Write 'name [role] <start> .. <end>: text'.")]
	[Row("  [making] 08:10 .. 08:30", "17:3: error InvalidLine: The span has no name before its role. Write 'name [role] <start> .. <end>: text'.")]
	[Row("  Ada [makin] 08:10 .. 08:30", "17:8: error UnknownRole: 'makin' is neither a role nor a mark of this figure. Did you mean 'making'?")]
	[Row("  Ada [zebra] 08:10 .. 08:30", "17:8: error UnknownRole: 'zebra' is neither a role nor a mark of this figure. Define it with no indent: 'role zebra = <tone>: <what it says>' or 'mark zebra: <what it says>'.")]
	[Row("  Ada [end] 08:10 .. 08:30", "17:7: error InvalidLine: 'end' is a role of a block, and a span ends at its end time. Leave it out.")]
	[Row("  fail safe 08:10 .. 08:30", "17:3: error NameNeedsQuotes: 'fail' is a kind, and a kind starts a moment. Give the span another name, or write \"fail safe\" in double quotes.")]
	[Row("  Ada, Ben 08:10 .. 08:30", "17:3: error NameNeedsQuotes: The name holds ',', which its line reads as syntax. Write it in double quotes: \"Ada, Ben\".")]
	[Row("  Ada 08:10 .. 08:30\n    at 08:20 -> The line: x", "18:5: error MisplacedEdge: A row of a span has no arrow before its colon. A line to another lane stands in the lane, with the indent of its spans: 'at <time> -> <lane>: what happens'.")]
	// A row.
	[Row("  Left\n    Ada 08:10 .. 08:20\n  Left\n    Ben 08:20 .. 08:30", "19:3: error DuplicateName: 'Left' is the row of line 17 already. Give this row another name, or write its spans there.")]
	[Row("  Left\n    Ada 08:10 .. 08:20\n  Ben 08:20 .. 08:30", "19:3: error InvalidLine: The lane 'The bar' has rows, so each of its spans stands under one of them. Give this line more indent, under its row.")]
	[Row("  Left\n    Ada 08:10 .. 08:20\n    at 08:20: full", "19:5: error InvalidIndent: A moment belongs to the whole lane. Give it the indent of the lane's rows.")]
	[Row("  Left\n    note: full\n    Ada 08:10 .. 08:20", "18:5: error InvalidIndent: A note belongs to the whole lane. Give it the indent of the lane's rows.")]
	// A moment.
	[Row(Span + "  at: full", "18:3: error InvalidLine: The moment has no time. Write 'at <time> -> <lane>: what happens', or 'at <time>: what happens' for one that leads nowhere.")]
	[Row(Span + "  at 07:20: full", "18:6: error OutsideTime: The moment stands at 07:20, and the figure's 'time' runs from 08:00 to 10:20. Change one of them.")]
	[Row(Span + "  at noon: full", "18:6: error InvalidTime: 'noon' is not a time. Write it as the 'time' line has its times, such as '08:00'.")]
	[Row(Span + "  at 08:20 .. 08:30: full", "18:3: error InvalidLine: A moment has one time. What takes some is a span, which starts with a name: 'name [role] <start> .. <end>: text'.")]
	[Row(Span + "  at 08:20 -> The lime: full", "18:15: error UnknownLane: The moment names no lane 'The lime'. Did you mean 'The line'?")]
	[Row(Span + "  at 08:20 -> zebra: full", "18:15: error UnknownLane: The moment names no lane 'zebra'. The lanes are The line, The machine and The bar.")]
	[Row(Span + "  at 08:20 -> The bar: full", "18:15: error InvalidLine: The moment leads to the lane that it stands in. Name another lane, or write 'at 08:20: <what happens>'.")]
	[Row(Span + "  at 08:20 -> The line, The machine: full", "18:12: error InvalidLine: A moment leads to one other lane, 'at <time> -> <lane>: what happens'. Write each on a line of its own.")]
	[Row(Span + "  Eve -> The line: full", "18:3: error MisplacedEdge: A line to another lane starts with its time: 'at <time> -> <lane>: what happens'.")]
	[Row(Span + "at 08:20 -> The line: full", "18:1: error UnknownKey: A line to another lane has an indent, and stands under the 'lane' that it starts in: 'at <time> -> <lane>: what happens'.")]
	// A lane.
	[Row("", "16:1: error InvalidLine: The lane 'The bar' has no span and no moment. Write each on an indented line, 'name [role] <start> .. <end>: text' or 'at <time> -> <lane>: what happens'.")]
	[Row(Span + "lane The line\n  Fay 09:00 .. 09:10", "18:1: error DuplicateName: 'The line' is the lane of line 7 already. Give this lane another name.")]
	[Row(Span + "lane: more\n  Fay 09:00 .. 09:10", "18:1: error InvalidLine: The lane has no name. Write 'lane <name>: <one sentence>'.")]
	// The clock and the strip.
	[Row(Span + "time 08:00 .. 10:20", "18:1: error DuplicateLine: A figure has one 'time', and it is on line 3. Leave one of them out.")]
	[Row(Span + "strip Ben's:\n  waits 08:03 .. 08:12", "18:1: error DuplicateLine: A figure has one 'strip', and it is on line 4. Leave one of them out.")]
	// The panels.
	[Row(Span + "panels:", "18:1: error InvalidLine: 'panels:' has no panel. Write each on an indented line, '<start> .. <end>, tick <length>: what it shows', or leave the line out.")]
	[Row(Span + "panels:\n  08:00 .. 09:00\n  08:50 .. 10:00", "20:3: error TimeOrder: The panel starts at 08:50, before the one above it ends at 09:00. Panels stand in the order of their times, and none runs into the next.")]
	[Row(Span + "panels:\n  08:00 .. 11:00", "19:3: error OutsideTime: The panel runs from 08:00 to 11:00, and the figure's 'time' from 08:00 to 10:20. Change one of them.")]
	[Row(Span + "panels:\n  09:00 .. 08:00", "19:3: error TimeOrder: The panel ends at 08:00, before it starts at 09:00. Change one of them.")]
	[Row(Span + "panels:\n  08:00 ..", "19:3: error InvalidTime: A panel has a start and an end: '<start> .. <end>, tick <length>: what it shows'.")]
	[Row(Span + "panels:\n  08:00 .. 09:00, tick 5", "19:19: error InvalidTime: After the comma stands the distance between two ticks, such as 'tick 5 min'. The units are s, min and h.")]
	[Row(Span + "panels:\n  08:00 .. 09:00, tick 1 s", "19:3: error InvalidTime: A tick for each 1 s from 08:00 to 09:00 makes 3600 of them, and 200 is the most. Write a longer one.")]
	[Row(Span + "panels:\n  the morning", "19:3: error InvalidLine: Write '<start> .. <end>, tick <length>: what it shows', with a space at each side of '..'.")]
	[Row(Span + "panels:\n  break: quiet\n  08:00 .. 09:00", "19:3: error InvalidLine: A 'break' stands between two panels, and no panel stands above this one.")]
	[Row(Span + "panels:\n  08:00 .. 09:00\n  break: quiet", "20:3: error InvalidLine: A 'break' stands between two panels, and no panel stands under this one.")]
	[Row(Span + "panels:\n  08:00 .. 09:00\n  break: quiet\n  09:00 .. 10:00", "20:3: error InvalidLine: Nothing lies between the two panels, because one ends and the next starts at 09:00. Leave the 'break' out.")]
	[Row(Span + "panels:\n  08:00 .. 09:00\n  break quiet\n  09:10 .. 10:00", "20:3: error InvalidLine: Write 'break: <what is not drawn>', with a colon after the word and a space after the colon.|20:3: warning NoSentence: Nothing says what is not drawn between 09:00 and 09:10. Write it on a line between the two panels: 'break: <what is not drawn>'.")]
	// A count.
	[Row(Span + "count Drinks\n  of: The bra", "19:7: error UnknownLane: The count names no lane 'The bra'. Did you mean 'The bar'?")]
	[Row(Span + "count Drinks: many", "18:1: error InvalidLine: The count does not say what it counts. Write 'of: <lane>' on an indented line under it.")]
	[Row(Span + "count Drinks\n  of: The bar\n  full at: two", "20:3: error InvalidLine: 'full at:' has a whole number from 1 on, which is how many spans are the most.")]
	[Row(Span + "count Drinks\n  of: The bar\n  full at: 0", "20:3: error InvalidLine: 'full at:' has a whole number from 1 on, which is how many spans are the most.")]
	[Row(Span + "count Drinks\n  of: The bar\n  limit: 2", "20:3: error InvalidLine: The rows of a count are 'of: <lane>' and 'full at: <number>'.")]
	[Row(Span + "count Drinks\n  of: The bar\n  of: The line", "20:3: error DuplicateLine: The count has 'of:' already. Leave one of them out.")]
	[Row(Span + "count Drinks\n  of: The bar\ncount Drinks\n  of: The line", "20:1: error DuplicateName: 'Drinks' is the count of line 18 already. Give this count another name.")]
	// A callout.
	[Row(Span + "callout 08:35: late", "18:1: error InvalidLine: A callout names its place and its lane. Write 'callout <time or span> in <lane>: <text>'.")]
	[Row(Span + "callout 08:35 in The bar", "18:1: error InvalidLine: The callout has no text. Write 'callout <time or span> in <lane>: <text>'.")]
	[Row(Span + "callout 07:35 in The bar: late", "18:9: error OutsideTime: The callout stands at 07:35, and the figure's 'time' runs from 08:00 to 10:20. Change one of them.")]
	[Row(Span + "callout 08:35 in The bat: late", "18:18: error UnknownLane: The callout names no lane 'The bat'. Did you mean 'The bar'?")]
	[Row(Span + "callout Evi in The bar: late", "18:9: error UnknownSpan: The lane 'The bar' has no span 'Evi'. Did you mean 'Eve'?")]
	[Row(Span + "callout zebra in The bar: late", "18:9: error UnknownSpan: The lane 'The bar' has no span 'zebra'. Write the name of one that it has, or a time.")]
	[Row(Span + "  Eve 08:50 .. 08:55\ncallout Eve in The bar: late", "19:9: error DuplicateName: The lane 'The bar' has 'Eve' on line 17 and on line 18, and the callout could mean either. Write a time in its place, such as '08:50'.")]
	[Row(Span + "callout Eve in Waiting in line: late", "18:8: error NameNeedsQuotes: The line has ' in ' twice, and one of them is part of a name. Write that name in double quotes, such as 'callout Ben in \"Waiting in line\"'.")]
	public void AnErrorSaysWhatToWrite(string lines, string problem)
	{
		var (document, problems) = FigureReaderTests.Parse(Start + lines + "\n");

		document.Should().BeNull();
		problems.Should().Equal(problem.Split('|'));
	}

	[VerifyTest]
	[Row("time 10:20 .. 08:00", "2:6: error TimeOrder: The clock starts at 10:20 and ends at 08:00, which is not later. Change one of them. A clock that runs past midnight has dates: 'time 2027-03-03 22:00 .. 2027-03-04 02:00'.")]
	[Row("time 2027-03-04 08:00 .. 2027-03-03 08:00", "2:6: error TimeOrder: The clock starts at 2027-03-04 08:00 and ends at 2027-03-03 08:00, which is not later. Change one of them.")]
	[Row("time 0 .. 30", "2:6: error InvalidTime: Nothing says what the numbers of the clock count. Write a unit after its end, such as 'time 0 .. 30 min'. The units are s, min and h.")]
	[Row("time 0 ..", "2:6: error InvalidTime: Nothing says what the numbers of the clock count. Write a unit after its start, such as 'time 0 .. 30 min'. The units are s, min and h.")]
	[Row("time 08:00 .. 30 min", "2:15: error InvalidTime: The clock starts at '08:00' and ends at '30 min', which are two forms of a time. Write both in one.")]
	[Row("time 2027-02-30 08:00 .. 10:00", "2:6: error InvalidTime: '2027-02-30 08:00' is not a time. A figure has clock times, as '08:30', dates with a time, as '2027-03-03 08:30', or numbers with a unit, as '30 min'.")]
	[Row("time 2027-03-03 .. 2027-03-04", "2:6: error InvalidTime: '2027-03-03' is not a time. A figure has clock times, as '08:30', dates with a time, as '2027-03-03 08:30', or numbers with a unit, as '30 min'.|2:20: error InvalidTime: '2027-03-04' is not a time. A figure has clock times, as '08:30', dates with a time, as '2027-03-03 08:30', or numbers with a unit, as '30 min'.")]
	[Row("time 08:00 to 10:00", "2:1: error InvalidLine: Write 'time <start> .. <end>', with a space at each side of '..'.")]
	[Row("time", "2:1: error InvalidLine: Write 'time <start> .. <end>', with a space at each side of '..'.")]
	[Row("time .. 10:00", "2:1: error InvalidTime: The clock has no start. Write 'time <start> .. <end>'.")]
	[Row("time: 08:00 .. 10:00", "2:1: error InvalidLine: The times stand after the word with no colon between them. Write 'time <start> .. <end>'.")]
	[Row("time 08:00 .. 10:00: the morning", "2:20: error InvalidLine: The clock takes no text. Write 'time <start> .. <end>', and what it covers in 'subtitle:'.")]
	[Row("time 08:00 .. 10:00, every 5 min", "2:22: error InvalidTime: After the comma stands the distance between two ticks, such as 'tick 5 min'. The units are s, min and h.")]
	[Row("time 08:00 .. 10:00, tick 0 min", "2:22: error InvalidTime: After the comma stands the distance between two ticks, such as 'tick 5 min'. The units are s, min and h.")]
	[Row("time 08:00 .. 20:00, tick 10 s", "2:1: error InvalidTime: A tick for each 10 s from 08:00 to 20:00 makes 4320 of them, and 200 is the most. Write a longer one.")]
	[Row("subtitle: No clock", "3:1: error NoArrangement: The figure has no 'time', the clock that its lanes share. Write 'time <start> .. <end>', such as 'time 08:00 .. 10:30'.")]
	public void AnErrorOfTheClockIsTheOnlyOneOfItsFigure(string time, string problem)
	{
		var (document, problems) = FigureReaderTests.Parse($"figure\n{time}\nlane A\n  one 08:10 .. 08:20\n  two .. 08:30\n");

		document.Should().BeNull();
		problems.Should().Equal(problem.Split('|'));
	}

	[VerifyTest]
	[Row("figure\ntime 08:00 .. 10:00", "2:1: error NoArrangement: The figure has no 'lane', which stands on its clock. Write 'lane <name>: <one sentence>' for each, with an indented line under it for each time that something takes there, 'name [role] <start> .. <end>: text'.")]
	[Row("figure\ntime 08:00 ..\nlane A\n  one 08:00 ..", "2:1: error InvalidTime: The clock runs on from 08:00, and no other time of the figure says how far to draw it. Give it an end: 'time <start> .. <end>'.")]
	[Row("figure\ntime 08:00 .., tick 1 s\nlane A\n  one 08:00 .. 09:00", "2:1: error InvalidTime: A tick for each 1 s from 08:00 to 09:00 makes 3600 of them, and 200 is the most. Write a longer one.")]
	[Row("figure\ntime 2027-03-03 08:00 .. 2027-03-04 20:00\nlane A\n  one 09:00 .. 10:00", "4:7: error InvalidTime: '09:00' has no date, and the figure's times are on more than one day. Write '2027-03-03 09:00', or another date.")]
	[Row("figure\ntime 2027-03-03 08:00 .. 2027-03-04 20:00\nlane A\n  one 2027-03-03 23:00 .. 01:00", "4:3: error TimeOrder: The span 'one' ends at 2027-03-03 01:00, before it starts at 2027-03-03 23:00. Change one of them. Write the date of its end when that is on a later day.")]
	[Row("figure\ntime 0 .. 30 min\nlane A\n  one 8 .. 5", "4:3: error TimeOrder: The span 'one' ends at 5 min, before it starts at 8 min. Change one of them.")]
	[Row("figure\ntime 08:00 .. 10:00\nlane A\n  one 08:00 .. 09:00\npath:\n  a: A.", "5:1: error TwoArrangements: 'path' and the 'time' of line 2 belong to two arrangements, and a figure has one: 'path:' with 'row:', 'left:' and 'right:', 'questions:' with 'outcomes:' and 'trace', 'stages:' with 'track', 'time' with 'lane', 'strip', 'panels:', 'count' and 'callout', 'map:' with 'route' and 'blocks:', or 'nest' with 'blocks:'. A 'table:' goes with the first and the third. Write two figures.")]
	[Row("figure\ntime 08:00 .. 10:00\nlane A\n  one 08:00 .. 09:00\ntable:\n  Cost: 1 | 2", "5:1: error TwoArrangements: 'table:' stands under a 'path:' or under tracks, and the 'time' of line 2 makes this a figure of lanes, which has none. Write what it says as a 'note:' of a lane or under 'notes:'.")]
	[Row("figure\ntable:\n  Cost: 1 | 2\ntime 08:00 .. 10:00\nlane A\n  one 08:00 .. 09:00", "2:1: error TwoArrangements: 'table:' stands under a 'path:' or under tracks, and the 'time' of line 4 makes this a figure of lanes, which has none. Write what it says as a 'note:' of a lane or under 'notes:'.")]
	[Row("figure\ntime 08:00 .. 10:00\nstrip S:\nlane A\n  one 08:00 .. 09:00", "3:1: error InvalidLine: The strip has no span. Write each on an indented line, 'name [role] <start> .. <end>: text', or leave the strip out.")]
	[Row("figure\ntime 08:00 .. 10:00\nstrip S:\n  one 08:00 .. 09:00\n  two 08:30 .. 09:30\nlane A\n  one 08:00 .. 09:00", "5:3: error SpansOverlap: The span 'two' starts at 08:30, and 'one' of line 4, which starts at 08:00 in the same row, ends at 09:00. Change a time, or move one of them to another row.")]
	[Row("figure\ntime 08:00 .. 10:00\nstrip S:\n  one 08:00 .. 09:00\n  at 08:30: half\nlane A\n  one 08:00 .. 09:00", "5:3: error InvalidLine: A strip has spans alone. Write a moment under a 'lane'.")]
	[Row("figure\ntime 08:00 .. 10:00\nlane A\n  one 08:00 .. 09:00\nlan B\n  two 08:00 .. 09:00", "5:1: error UnknownKey: 'lan' starts no line of a figure. Did you mean 'lane'? A line with no indent starts with figure, subtitle:, source:, leftout:, direction:, role, kind, mark, point:, row:, path:, left:, right:, outcomes:, questions:, trace, stages:, track, table:, time, strip, panels:, lane, count, callout, map:, route, nest, blocks: or notes:, and a block stands indented under a 'lane', the 'strip', a 'count' or 'panels:'.")]
	public void AnErrorOfAWholeFigureSaysWhatToWrite(string source, string problem)
	{
		var (document, problems) = FigureReaderTests.Parse(source + "\n");

		document.Should().BeNull();
		problems.Should().Equal([problem]);
	}

	[VerifyTest]
	[Row("  at 08:35\n", "18:3: warning NoSentence: The moment 'at 08:35' has no text. Say after it what happens then.")]
	[Row("  at 08:35 -> The line: one two three four five six seven eight nine\n", "18:25: warning LongLabel: The text of 'at 08:35 -> The line' has 9 words. An edge's text is 8 or fewer.")]
	[Row("panels:\n  08:00 .. 08:20\n  08:25 .. 09:00\n", "20:3: warning NoSentence: Nothing says what is not drawn between 08:20 and 08:25. Write it on a line between the two panels: 'break: <what is not drawn>'.")]
	[Row("panels:\n  08:00 .. 08:20\n  break\n  08:25 .. 09:00\n", "20:3: warning NoSentence: Nothing says what is not drawn between 08:20 and 08:25. Write it on a line between the two panels: 'break: <what is not drawn>'.")]
	[Row("panels:\n  08:00 .. 08:30\n", "17:3: warning NotShown: The span 'Eve' runs from 08:30 to 08:40, which no panel shows. Write a panel that does, or leave it out.")]
	[Row("  at 09:10: late\ncallout 09:10 in The bar: late\npanels:\n  08:00 .. 09:00\n", "18:3: warning NotShown: The moment stands at 09:10, which no panel shows. Write a panel that does, or leave it out.|19:1: warning NotShown: The callout stands at 09:10, which no panel shows. Write a panel that does, or leave it out.")]
	[Row("role late = ask\n", "18:6: warning UnusedWords: The legend has no entry for the role 'late', because no span has it. Use it or leave the line out.")]
	[Row("kind late = ask\n", "18:6: warning UnusedWords: The legend has no entry for the kind 'late', because no moment has it. Use it or leave the line out.")]
	[Row("direction: right\n", "18:1: warning UnusedWords: Only a path has a direction, and this figure has none. Leave the line out.")]
	public void AWarningComesWithTheLanes(string lines, string expected)
	{
		var (document, problems) = FigureReaderTests.Parse(Start + Span + lines);

		document.Should().NotBeNull();
		problems.Should().Equal(expected.Split('|'));
	}

	/// <summary>A line that is refused is one problem, and what follows from it or names it gets none.</summary>
	[VerifyTest]
	[Row("  Ada 08:61 .. 08:10\n  Ben .. 08:30")]
	[Row("  Ada 08:30 .. 08:10\ncallout Ada in The bar: late")]
	[Row("  any bar\n    Ada 08:10 .. 08:20\ncallout Ada in The bar: late")]
	[Row(Span + "lane a, b\n  Fay 09:00 .. 09:10\ncallout Fay in zebra: late")]
	public void ARefusedLineIsOneProblem(string lines)
	{
		var problems = FigureReaderTests.Parse(Start + lines + "\n").Problems;

		problems.Should().HaveCount(1, $"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheIncidentKeepsWhatItsSourceSaid()
	{
		var document = NotNull(FigureReaderTests.Parse(FigureCorpusTests.Source("night-outage")).Document);

		document.Path.Should().BeNull();
		var clock = NotNull(document.Clock);
		clock.Form.Should().Be(FigureTimeForm.Date);
		clock.Start.Should().Be(JsDate.Parse("2027-03-03T12:00:00Z"));
		clock.End.Should().Be(clock.Start + JsDate.MsPerDay);
		NotNull(clock.Tick).Text.Should().Be("3 h");

		// Each part of the strip starts where the one above it ends, on the next day too.
		var strip = NotNull(document.Strip);
		(strip.Name.Text, strip.Sentence).Should().Be(("What a visitor saw", "The whole day to scale"));
		string.Join('|', strip.Spans.Select(span => $"{span.Name} {span.Block.Role} {clock.Shown(span.Start)} {clock.Shown(NotNull(span.End))} {span.Follows}")).Should().Be(
			"all is well sells 2027-03-03 12:00 2027-03-03 21:40 False|slow slow 2027-03-03 21:40 2027-03-04 06:05 True|an error page down 2027-03-04 06:05 2027-03-04 07:10 True|well again sells 2027-03-04 07:10 2027-03-04 12:00 True");

		var panels = NotNull(document.Panels);
		panels.Heading.Should().Be("The two times when something changed");
		string.Join('|', panels.Panels.Select(panel => $"{clock.Shown(panel.Start)} {clock.Shown(panel.End)} {panel.Tick?.Text} {panel.Words} ({panel.Break})")).Should().Be(
			"2027-03-03 21:30 2027-03-03 22:00 5 min The disk fills up ()|2027-03-04 06:00 2027-03-04 07:20 10 min The day's visitors come (8 h, in which 3 orders came in)");

		string.Join('|', document.Lanes.Select(lane => $"{lane.Name.Text}: {lane.Rows.Single().Spans.Count} {lane.Moments.Count} {lane.Notes.Count}")).Should().Be(
			"The shop: 4 0 0|The disk: 2 2 1|The people on call: 3 2 0");
		document.Lanes[1].Rows[0].Spans[0].Block.Rows.Single().Heading.Should().Be("Started by");
		string.Join('|', document.Lanes[2].Moments.Select(moment => $"{moment.Kind} {clock.Shown(moment.Time)} {moment.Target}: {moment.Text}")).Should().Be(
			" 2027-03-04 06:12 : The first visitor calls|ends 2027-03-04 07:08 The disk: the copy is gone");
		string.Join('|', document.Callouts.Select(callout => $"{callout.Lane} {callout.Time is not null} {callout.Span} {callout.Text.Heading}")).Should().Be(
			"The shop True  No alarm|The people on call False asleep ");
	}

	[VerifyTest]
	public void ThePoolKeepsItsRowsItsCountAndItsOpenEnd()
	{
		var document = NotNull(FigureReaderTests.Parse(FigureCorpusTests.Source("poster-printers")).Document);

		var clock = NotNull(document.Clock);
		(clock.Form, clock.Unit, clock.Start, clock.End).Should().Be((FigureTimeForm.Number, FigureTimeUnit.Minute, 0, 1_800_000));
		var (orders, printers) = (document.Lanes[0], document.Lanes[1]);
		orders.Rows.Single().Name.Should().BeNull();
		string.Join('|', printers.Rows.Select(row => $"{row.Name!.Text} ({row.Words}) {row.Spans.Count}")).Should().Be("Printer A () 4|Printer B () 3|Printer C (The one for wide paper) 4");
		(printers.Rows[0].Spans[3].Start, printers.Rows[0].Spans[3].End).Should().Be((1_110_000, 1_440_000));
		printers.Rows[2].Spans[3].End.Should().BeNull();
		printers.Rows[2].Spans[0].Block.Marks.Should().Equal(["wide"]);
		var count = document.Counts.Single();
		(count.Name.Text, count.Lane, count.Limit).Should().Be(("Printers that take no new poster", "Printers", 3));
	}

	/// <summary>A time is read in each form and written in the shortest one that reads back as the same.</summary>
	[VerifyTest]
	[Row("8:00 .. 24:00", "9:05 .. 10:00:30", "08:00 .. 24:00", "09:05 .. 10:00:30")]
	[Row("08:00 .. 09:00", "08:00:00.5 .. 08:00:01", "08:00 .. 09:00", "08:00:00.500 .. 08:00:01")]
	[Row("2027-03-03 00:00 .. 24:00", "2027-03-03 09:00 .. 24:00", "2027-03-03 00:00 .. 2027-03-04 00:00", "09:00 .. 24:00")]
	[Row("2027-03-03 08:00 .. 12:00", "9:00 .. 2027-03-03 10:00", "2027-03-03 08:00 .. 12:00", "09:00 .. 10:00")]
	[Row("2028-02-28 08:00 .. 2028-03-01 08:00", "2028-02-29 09:00 .. 10:00", "2028-02-28 08:00 .. 2028-03-01 08:00", "2028-02-29 09:00 .. 10:00")]
	[Row("2027-03-03 08:00 ..", "2027-03-03 09:00 .. 2027-03-04 00:00", "2027-03-03 08:00 ..", "2027-03-03 09:00 .. 2027-03-04 00:00")]
	[Row("0 min .. 30", "7.25 .. 8 min", "0 .. 30 min", "7.25 .. 8")]
	[Row("0 .. 2 h, tick 10 min", "1 min .. 1.5", "0 .. 2 h, tick 10 min", "1 min .. 1.5")]
	[Row("0 s ..", "0.125 .. 1 min", "0 s ..", "0.125 .. 60")]
	public void ATimeIsWrittenInItsShortestForm(string time, string span, string writtenTime, string writtenSpan)
	{
		var (document, problems) = FigureReaderTests.Parse($"figure\ntime {time}\nlane A\n  one {span}\n");

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var written = Mermaid.Default.Write(NotNull(document));
		written.Should().Be($"figure\n\ntime {writtenTime}\n\nlane A\n  one {writtenSpan}\n");
		RoundTripPropertyTests.AssertRoundTrips(document!);
	}

	/// <summary>A name that ends as a time does, or holds what a line of a lane reads, is written in double quotes.</summary>
	[VerifyTest]
	public void ANameThatItsLineWouldReadAsATimeStandsInQuotes()
	{
		const string Source = """
			figure

			time 0 .. 30 min

			lane "Waiting in line"
			  "Job 7" 3 .. 5
			  "Job 7" .. 6
			  Job 7 [wait] 8 .. 9
			  "a .. b" .. 10
			  "at the door" 11 .. 12
			  `npm test` 13 .. 14

			callout "a .. b" in "Waiting in line": late
			callout 7 in "Waiting in line": A time: and not a name
			callout "in" in B: early

			lane B
			  in 1 .. 2

			""";
		var (document, problems) = FigureReaderTests.Parse(Source);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		string.Join('|', NotNull(document).Lanes[0].Rows[0].Spans.Select(span => span.Name)).Should().Be("Job 7|Job 7|Job 7|a .. b|at the door|npm test");
		var written = Mermaid.Default.Write(document!);
		written.Should().Contain("\nlane Waiting in line\n  \"Job 7\" 3 .. 5\n  \"Job 7\" .. 6\n  Job 7 [wait] 8 .. 9\n  \"a .. b\" .. 10\n  \"at the door\" 11 .. 12\n  `npm test` 13 .. 14\n");
		written.Should().Contain("\ncallout a .. b in \"Waiting in line\": late\ncallout 7 in \"Waiting in line\": A time: and not a name\ncallout \"in\" in B: early\n");
		RoundTripPropertyTests.AssertRoundTrips(document!);
	}

	/// <summary>The lines stand in any order, so a lane may stand over the clock and a moment may lead to a later lane.</summary>
	[VerifyTest]
	public void TheLinesStandInAnyOrder()
	{
		var (document, problems) = FigureReaderTests.Parse("figure\ncallout one in A: late\ncount C\n  of: A\nlane B\n  fail at 08:10 -> A: broken\nlane A\n  one 08:10 .. 08:20\ntime 08:00 .. 09:00\n");

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var figure = NotNull(document);
		figure.Lanes[0].Rows.Should().BeEmpty();
		(figure.Lanes[0].Moments[0].Kind, figure.Lanes[0].Moments[0].Target, figure.Counts[0].Lane, figure.Callouts[0].Span).Should().Be(("fail", "A", "A", "one"));
	}

	[VerifyTest]
	[Row("strip S:\n  a 1 .. 2\n", "'strip'")]
	[Row("panels:\n  0 .. 9\n", "'panels'")]
	[Row("count N:\n  of: A\n", "'count'")]
	[Row("callout 5 in A: late\n", "'callout'")]
	[Row("callout 5 in A: late\npanels:\n  0 .. 9\n", "'panels' and 'callout'")]
	[Row("callout 5 in A: late\ncount N:\n  of: A\npanels:\n  0 .. 9\nstrip S:\n  a 1 .. 2\n", "'strip', 'panels', 'count' and 'callout'")]
	public void ARenderRefusesAFigureWithAPartThatIsNotDrawnYet(string parts, string named)
	{
		const string Lanes = "figure\ntime 0 .. 9 min\nlane A\n  a 1 .. 2\n";

		Throws<DiagramNotDrawnException>(() => Mermaid.Default.RenderSvg(Lanes + parts)).Message.Should().Be($"STM parses and writes a figure with {named} but does not draw it yet.");
		Mermaid.Default.RenderSvg(Lanes).Should().StartWith("<svg");
	}

	[VerifyTest]
	public void LanesAreHeldToTheLimits()
	{
		// A lane, its three spans and its moment.
		const string Source = "figure\ntime 0 .. 30 min\nlane A\n  a 1 .. 2\n  b 2 .. 3\n  c 3 .. 4\n  at 4: done\n";

		Mermaid.Default.Parse(Source, new ParseOptions { Limits = ResourceLimits.Default with { MaxElements = 5 } }).Should().NotBeNull();
		Throws<MermaidResourceLimitException>(() => Mermaid.Default.Parse(Source, new ParseOptions { Limits = ResourceLimits.Default with { MaxElements = 4 } })).Diagnostics[0].Line.Should().Be(7);
	}

	/// <summary>The numbers of a figure count in the unit of its <c>time</c> line, so a clock whose line would name another one is not written.</summary>
	[VerifyTest]
	public void AClockThatItsUnitDoesNotHoldIsNotWritten()
	{
		new FigureClock(FigureTimeForm.Number, FigureTimeUnit.Minute, 0, 90_000).Text().Should().Be("0 .. 1.5 min");
		Throws<ArgumentException>(() => new FigureClock(FigureTimeForm.Number, FigureTimeUnit.Minute, 0, 90_001).Text());
	}

	/// <summary>A reader of any text gives a document or an error, and a document is written and read back.</summary>
	[VerifyTest]
	public void AnyMixOfLinesIsReadOrRefused()
	{
		string[] heads = ["lane B", "lane \"C in d\": c", "strip S:", "panels: p", "count N: n", "callout a in A: t", "callout 5 in A: h: t", "callout 7 in \"C in d\": t", "time 0 ..", "kind k = ask", "", "zebra"];
		string[] parts = ["a", "b", "7", "3", "5", "9 min", "60 s", " .. ", "..", " ", " -> ", "A", "B", "at ", "fail ", "k ", "break", ": ", ":", "of: A", "full at: 2", "[w]", "\"", "\"x 7\"", ", tick 1 min", "note: ", "08:30", "`c`", " in "];
		var line = Gen.Select(Gen.Int[0, 3], Gen.OneOf(heads), Gen.OneOf(parts).Array[1, 6], (indent, head, rest) =>
			indent == 0 ? head : new string(' ', indent * 2) + string.Concat(rest));
		var read = 0;
		Check.Sample(
			line.Array[0, 7],
			lines =>
			{
				var source = "figure t\nrole w = ask\ntime 0 .. 20 min\nlane A\n  a 1 .. 3\n" + string.Join('\n', lines);
				var (document, problems) = FigureReaderTests.Parse(source);
				(document is null).Should().Be(problems.Exists(p => p.Contains(" error ", StringComparison.Ordinal)), source);
				if (document is not null)
				{
					_ = Interlocked.Increment(ref read);
					RoundTripPropertyTests.AssertRoundTrips(document);
				}
			},
			iter: 20_000);

		read.Should().BeGreaterThan(200);
	}

	/// <summary>What a read accepts, a write never refuses: every line of three fragments, in each place a line can stand.</summary>
	[VerifyTest]
	public void EveryLineThatIsReadIsWrittenBack()
	{
		string[] parts = ["", "a", "7", "3 min", "note", "fail", "at", " ", ":", " : ", " -> ", " .. ", "..", " 9", "\"", "`c`", " in ", ", ", "[w]", "%%", "in"];
		string[] places =
		[
			"  {0} 5 .. 6\n",
			"  a 1 .. 3\n  {0} .. 6\n",
			"  {0}\n",
			"  {0} [w] 5 .. 6\n",
			"  {0}\n    a 5 .. 6\n",
			"  a 5 .. 6: {0}\n",
			"  a 5 .. 6\n    {0}\n",
			"  a 5 .. 6\n  at 5{0}\n",
			"  a 5 .. 6\n  at 5 -> {0}\nlane c\n  b 5 .. 6\n",
			"  a 5 .. 6\nlane {0}\n  b 5 .. 6\n",
			"  a 5 .. 6\nstrip {0}\n  b 5 .. 6\n",
			"  a 5 .. 6\ncount {0}\n  of: A\n",
			"  a 5 .. 6\ncallout {0} in A: t\n",
			"  a 5 .. 6\ncallout 5 in A{0}\n",
			"  a 5 .. 6\npanels: {0}\n  4 .. 9{0}\n",
			"  a 5 .. 6\npanels:\n  4 .. 9\n  break{0}\n  10 .. 11\n",
		];
		var lines = new HashSet<string>(from a in parts from b in parts from c in parts select a + b + c, StringComparer.Ordinal);
		var problems = new System.Collections.Concurrent.ConcurrentQueue<string>();
		var read = 0;
		Parallel.ForEach(from place in places from line in lines select "figure t\nrole w = ask\ntime 0 .. 20 min\nlane A\n" + place.Replace("{0}", line, StringComparison.Ordinal), source =>
		{
			if (FigureReaderTests.Parse(source).Document is not { } document)
			{
				return;
			}

			_ = Interlocked.Increment(ref read);
			try
			{
				RoundTripPropertyTests.AssertRoundTrips(document);
			}
			catch (Exception e)
			{
				problems.Enqueue($"{source}\n{e.Message}");
			}
		});

		problems.Should().BeEmpty($"{problems.Count}:\n{string.Join("\n\n", problems.Take(5))}");
		read.Should().BeGreaterThan(5000);
	}
}
