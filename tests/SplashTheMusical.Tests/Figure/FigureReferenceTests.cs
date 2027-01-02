using SplashTheMusical.Diagrams.Figure;

namespace SplashTheMusical.Tests.Figure;

/// <summary>
/// The page <c>stm figure --reference</c> prints names every line, tone, role and kind the parser takes and nothing it
/// refuses, and each form it shows parses. The parser is probed with words an agent writes by habit.
/// </summary>
public class FigureReferenceTests
{
	private static readonly string[] Habits =
	[
		"title:", "subtitle:", "description:", "source:", "sources:", "leftout:", "direction:", "layout:", "theme:", "look:",
		"role", "roles:", "kind", "kinds:", "mark", "marks:", "tone", "color", "style", "classDef", "class", "node", "edge", "edges:", "block",
		"blocks:", "point:", "points:", "row:", "column:", "path:", "main:", "left:", "right:", "top:", "bottom:", "side:", "notes:", "note:",
		"legend:", "subgraph", "group", "section", "join", "any", "questions:", "outcomes:", "trace", "stages:", "track", "table:", "time",
		"lane", "strip", "panels:", "count", "callout", "map:", "route", "nest", "figure",
	];

	private const string Scaffold = """
		figure T
		role role = plain
		mark mark: m
		path:
		  a: First.
		  > (rule)
		  b: Second.
		  c: Third.
		  d: Last.

		""";

	[VerifyTest]
	public void ThePageNamesEveryLineWithNoIndentTheParserTakesAndNoOther()
	{
		var printed = Rows("LINES WITH NO INDENT").Select(row => row.Split(' ')[0]).ToHashSet();
		var taken = printed.Concat(Habits).Where(word => word == "figure" || !Problems(Scaffold + word + " x\n").Any(problem =>
			problem.Contains(" UnknownKey: ", StringComparison.Ordinal))).ToHashSet();

		VerifyEquivalent(printed, taken);
	}

	/// <summary>A line that may not repeat is refused when it stands twice, and one that may is not.</summary>
	[VerifyTest]
	public void ThePageSaysWhichLinesMayRepeat()
	{
		foreach (var (word, _, says) in FigureSyntax.LineTable)
		{
			if (word == "figure")
			{
				continue;
			}

			string Line(string name) => word.EndsWith(':') ? $"{word} {(word == "direction:" ? "right" : name)}\n" : word == "nest" ? $"nest {name}\n" : word == "mark" ? $"mark {name}: m\n" : $"{word} {name} = ask\n";
			var problems = Problems("figure T\n" + Line("x") + Line("y"));

			problems.Any(problem => problem.Contains(" DuplicateLine: ", StringComparison.Ordinal)).Should().Be(!says.Contains("May repeat", StringComparison.Ordinal), word);
		}
	}

	[VerifyTest]
	public void ThePageNamesEveryToneTheParserTakesAndNoOther()
	{
		string[] habits = ["plain", "active", "ask", "good", "muted", "other", "fail", "red", "green", "blue", "info", "ok", "error", "warning", "done", "blocked", "idle", "neutral", "success"];
		var printed = Rows("TONES").Select(row => row.Split(' ')[0]).ToHashSet();
		var taken = printed.Concat(habits).Where(tone => !Problems(Scaffold + $"role x = {tone}\n").Any(IsError)).ToHashSet();

		VerifyEquivalent(printed, taken);
		FigureSyntax.Tones.Should().HaveCount(Enum.GetValues<SplashTheMusical.Looks.DiagramTone>().Length);
	}

	[VerifyTest]
	public void ThePageNamesEveryRoleAndKindThatNeedsNoLineAndNoOther()
	{
		string[] habits = ["end", "start", "wait", "work", "decision", "flow", "fail", "act", "error", "success", "retry", "back", "note"];
		var rows = Rows("KNOWN").Select(row => row.Split(' ')).ToList();
		var roles = rows.Where(row => row[0] == "role").Select(row => row[1]).ToHashSet();
		var kinds = rows.Where(row => row[0] == "kind").Select(row => row[1]).ToHashSet();

		VerifyEquivalent(roles, habits.Where(word => !Problems(Scaffold + $"left:\n  x [{word}]: X.\n").Any(IsError)).ToHashSet());
		VerifyEquivalent(kinds, habits.Where(word => !Problems(Scaffold + $"left:\n  {word} a -> b\n").Any(IsError)).ToHashSet());
		foreach (var row in rows)
		{
			Problems(Scaffold + $"{row[0]} {row[1]} = {row[3]}\n").Any(IsError).Should().BeFalse(row[1]);
		}
	}

	[VerifyTest]
	public void EachFormIsOnThePageAndParses()
	{
		var problems = new List<string>();
		void Check(string form, string source)
		{
			foreach (var line in form.Split('\n'))
			{
				FigureReference.Text.Should().Contain("\n  " + line);
			}

			problems.AddRange(Problems(source).Select(problem => $"{form}: {problem}"));
		}

		foreach (var (form, _) in FigureReference.BlockForms)
		{
			Check(form, "figure T\nrole role = plain\nmark mark: m\npath:\n" + Indented(form)
				+ (form.Contains("[role", StringComparison.Ordinal) ? "" : "  tagged [role, mark]: Uses both.\n"));
		}

		foreach (var (form, _) in FigureReference.HopForms)
		{
			Check(form, "figure T\npath:\n  a: First.\n" + Indented(form) + "  b: Last.\n" + (form.Contains("(rule)", StringComparison.Ordinal) ? "left:\n  (rule) -> a\n" : ""));
		}

		foreach (var (form, _) in FigureReference.QuestionForms)
		{
			Check(form, "figure T\noutcomes:\n  outcome: O.\nquestions:\n" + Indented(form));
		}

		foreach (var (form, _) in FigureReference.EdgeForms)
		{
			Check(form, Scaffold.Replace("a: First.", "a [role, mark]: First.", StringComparison.Ordinal) + "left:\n" + Indented(form) + "right:\n  (rule) -> d\n");
		}

		foreach (var (form, _) in FigureReference.TrackForms)
		{
			Check(form, "figure T\nrole role = plain\nmark mark: m\nstages:\n  stage\n  next\ntrack One: First.\n" + (form.StartsWith("stage", StringComparison.Ordinal) ? "" : "  stage\n") + Indented(form)
				+ "  next [role, mark]\ntrack Two: Second.\n  next\n");
		}

		foreach (var (form, _) in FigureReference.LaneForms)
		{
			var place = form.StartsWith("place", StringComparison.Ordinal) ? "" : "  first [role, mark] 08:00 .. 08:10\n";
			Check(form, "figure T\nrole role = plain\nmark mark: m\ntime 08:00 .. 09:00\nlane lane\n" + place + Indented(form)
				+ "lane other lane\n  name [role, mark] 08:10 .. 08:30\n");
		}

		var clock = "figure T\ntime 08:00 .. 10:00\nlane lane\n  name 08:10 .. 08:30\n";
		foreach (var (form, _) in FigureReference.PanelForms)
		{
			Check(form, clock + "panels:\n" + (form.StartsWith("break", StringComparison.Ordinal) ? "  08:00 .. 08:30\n" + Indented(form) + "  09:00 .. 10:00\n" : Indented(form)));
		}

		foreach (var (form, _) in FigureReference.CountForms)
		{
			Check(form, clock + "count name: words\n" + Indented(form));
		}

		foreach (var (form, _) in FigureReference.MapForms)
		{
			Check(form, "figure T\nrole role = plain\nmark mark: m\nmap:\n  other: O.\n    one [role, mark]: 1.\n    two: 2.\n" + Indented(form) + "route R\n  one -> two: Goes.\n");
		}

		foreach (var (form, _) in FigureReference.RouteForms)
		{
			Check(form, "figure T\nmap:\n  part one: 1.\n  part two: 2.\nroute R\n" + Indented(form).Replace("part -> part", "part one -> part two", StringComparison.Ordinal));
		}

		const string Chain = "figure T\nrole role = plain\nmark mark: m\nnest\n";
		foreach (var (form, _) in FigureReference.NestForms)
		{
			Check(form, Chain + "  a: A.\n  b: B.\n" + Indented(form) + (form == "name" ? "" : "  name\n") + "nest\n  other [role, mark]: O.\n    name\nblocks:\n  name: N.\n");
		}

		foreach (var (form, _) in FigureReference.DetailForms)
		{
			Check(form, Chain + "  name\nnest\n  other: O.\n    name\nblocks:\n" + Indented(form));
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	/// <summary>Every shape the document of an edge can have is the shape of a form on the page.</summary>
	[VerifyTest]
	public void TheFormsOfAnEdgeHoldEveryShapeOfOne()
	{
		var edges = FigureReference.EdgeForms.SelectMany(form => NotNull(FigureReaderTests.Parse(Scaffold + "left:\n" + Indented(form.Form)).Document).Left!.Edges).ToList();
		var chains = edges.OfType<FigureChain>().ToList();
		var join = Single(edges.OfType<FigureJoin>().ToList());

		chains.Any(chain => chain.Kind is not null).Should().BeTrue();
		chains.Any(chain => chain.Stops[0].Ends.Count > 1).Should().BeTrue();
		chains.Any(chain => chain.Stops[1].Ends.Count > 1).Should().BeTrue();
		chains.Any(chain => chain.Stops.Count > 2).Should().BeTrue();
		chains.Any(chain => chain.Stops[1].Both).Should().BeTrue();
		VerifyEquivalent(chains.Select(chain => chain.Stops[0].Ends[0].Kind).ToHashSet(), Enum.GetValues<FigureEndKind>().ToHashSet());
		(join.Kind, join.Text, join.Members.Count, join.Leaving.Count).Should().Be(("fail", "text", 2, 1));
	}

	/// <summary>The page says which names need quotes: what they hold, and the words they start with.</summary>
	[VerifyTest]
	public void ANameNeedsQuotesWhereThePageSaysSo()
	{
		string[] refused = ["x, y", "x (y", "x) y", "x [y", "x] y", "x -> y"];
		string[] taken = ["x-y", "x+y", "x:y", "x/y", "x.y", "x & y", "x > y", "x = y", "x 'y'", "x | y", "x # y", "x {y}", "on any", "node x"];
		foreach (var name in refused.Concat(FigureSyntax.LineStarts.Select(word => word + " x")).Append("fail x"))
		{
			Problems(Scaffold + $"left:\n  {name}: X.\n").Any(IsError).Should().BeTrue(name);
			Problems(Scaffold + $"left:\n  \"{name}\": X.\n").Any(IsError).Should().BeFalse(name);
		}

		NotNull(FigureReaderTests.Parse(Scaffold + "left:\n  x + y: X.\n").Document).Left!.Blocks[0].Names.Should().HaveCount(2);
		NotNull(FigureReaderTests.Parse(Scaffold + "left:\n  \"x + y\": X.\n").Document).Left!.Blocks[0].Names.Should().HaveCount(1);
		foreach (var name in taken)
		{
			Problems(Scaffold + $"left:\n  {name}: X.\n").Any(IsError).Should().BeFalse(name);
		}
	}

	[VerifyTest]
	public void TheExampleHasNoProblemAndUsesEveryPartButTheRow()
	{
		var (document, problems) = FigureReaderTests.Parse(FigureReference.Example);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		FigureReference.Text.Should().Contain("\nEXAMPLE OF A PATH  Define your own roles and marks\n" + FigureReference.Example.ReplaceLineEndings("\n") + "\n\nEXAMPLE OF QUESTIONS\n");
		var figure = NotNull(document);
		figure.Path!.Blocks.Any(block => block.Names.Count > 1).Should().BeTrue();
		figure.Path.Hops.Any(hop => hop.Point is not null).Should().BeTrue();
		figure.Left!.Edges.Should().NotBeEmpty();
		figure.Right!.Edges.OfType<FigureJoin>().Should().HaveCount(1);
		figure.Notes.Should().NotBeEmpty();
		figure.LeftOut.Should().NotBeEmpty();
	}

	[VerifyTest]
	public void TheExampleOfQuestionsHasNoProblemAndUsesEveryPartOfThem()
	{
		var (document, problems) = FigureReaderTests.Parse(FigureReference.QuestionsExample);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		FigureReference.Text.Should().EndWith("\nEXAMPLE OF QUESTIONS\n" + FigureReference.QuestionsExample.ReplaceLineEndings("\n") + "\n");
		var figure = NotNull(document);
		figure.Outcomes!.Blocks.All(block => block.Rows.Count > 0).Should().BeTrue();
		figure.Questions!.Questions.SelectMany(question => question.Answers).Any(answer => answer.Text is not null).Should().BeTrue();
		figure.Trace.Should().NotBeNull();
	}

	[VerifyTest]
	public void TheExampleOfTracksHasNoProblemAndUsesEveryPart()
	{
		var (document, problems) = FigureReaderTests.Parse(FigureReference.TracksExample);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		FigureReference.Text.Should().Contain("\n\n" + string.Concat(FigureReference.TracksExample.ReplaceLineEndings("\n").Split('\n').Select(line => $"  {line}\n")));
		var figure = NotNull(document);
		figure.Stages!.Stages.Any(stage => stage.Stages.Count > 0).Should().BeTrue();
		figure.Stages.Stages.Any(stage => stage.Words is not null).Should().BeTrue();
		figure.Tracks.Any(track => track.Stations.Exists(station => station.Beside is not null)).Should().BeTrue();
		figure.Tracks.Any(track => track.Stations.Exists(station => station.Block.Display != station.Stage)).Should().BeTrue();
		figure.Tracks.Any(track => track.Edges.Count > 0).Should().BeTrue();
		figure.Table.Should().NotBeNull();
	}

	[VerifyTest]
	public void TheExampleOfLanesHasNoProblemAndUsesEveryPart()
	{
		var (document, problems) = FigureReaderTests.Parse(FigureReference.LanesExample);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		FigureReference.Text.Should().Contain("\n\n" + string.Concat(FigureReference.LanesExample.ReplaceLineEndings("\n").Split('\n').Select(line => $"  {line}\n")));
		var figure = NotNull(document);
		var spans = figure.Lanes.SelectMany(lane => lane.Rows).SelectMany(row => row.Spans).ToList();
		figure.Strip.Should().NotBeNull();
		figure.Panels!.Panels.Any(panel => panel.Break is not null).Should().BeTrue();
		figure.Lanes.Any(lane => lane.Rows.Exists(row => row.Name is not null)).Should().BeTrue();
		figure.Lanes.Any(lane => lane.Moments.Exists(moment => moment.Target is not null)).Should().BeTrue();
		spans.Any(span => span.Follows).Should().BeTrue();
		spans.Any(span => span.End is null).Should().BeTrue();
		figure.Counts[0].Limit.Should().Be(2);
		figure.Callouts[0].Text.Heading.Should().Be("Ten minutes late");
	}

	[VerifyTest]
	public void TheExampleOfAMapHasNoProblemAndUsesItsParts()
	{
		var (document, problems) = FigureReaderTests.Parse(FigureReference.MapExample);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		FigureReference.Text.Should().Contain("\n\n" + string.Concat(FigureReference.MapExample.ReplaceLineEndings("\n").Split('\n').Select(line => $"  {line}\n")));
		var figure = NotNull(document);
		figure.Map!.Parts.Should().HaveCount(2);
		figure.Map.Parts.SelectMany(group => group.Parts).Any(part => part.Block.Shape == FigureShape.Store).Should().BeTrue();
		Single(figure.Routes).Steps.Should().HaveCount(2);
	}

	[VerifyTest]
	public void TheExampleOfBlocksInsideBlocksHasNoProblemAndUsesEveryPart()
	{
		var (document, problems) = FigureReaderTests.Parse(FigureReference.NestExample);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		FigureReference.Text.Should().Contain("\n\n" + string.Concat(FigureReference.NestExample.ReplaceLineEndings("\n").Split('\n').Select(line => $"  {line}\n")));
		var figure = NotNull(document);
		figure.Nests.Should().HaveCount(2);
		var shared = Single(FigureChains.Shared(figure.Nests));
		shared.Sentence.Should().NotBeNull();
		shared.Rows.Should().HaveCount(1);
		figure.Nests[1].Blocks[0].Held[0].Held.Should().HaveCount(1);
	}

	/// <summary>
	/// A host puts the page in every session, so it stays under about 3,700 tokens. The bound is in characters, and the
	/// page has about four of them to a token.
	/// </summary>
	[VerifyTest]
	public void ThePageIsShortAndNoWiderThanAPage()
	{
		FigureReference.Text.Length.Should().BeLessThanOrEqualTo(14_700);
		FigureReference.Text.Split('\n').Where(line => line.Length > 118).Should().BeEmpty();
	}

	private static string Indented(string form) => string.Concat(form.Split('\n').Select(line => "  " + line + "\n"));

	private static IReadOnlyList<string> Problems(string source) => [.. FigureReaderTests.Parse(source).Problems];

	private static bool IsError(string problem) => problem.Contains(" error ", StringComparison.Ordinal);

	/// <summary>The rows of a table of the page, without their indent. The prose under the lines' table starts at its first sentence.</summary>
	private static List<string> Rows(string heading)
	{
		var page = FigureReference.Text;
		var start = page.IndexOf("\n\n" + heading, StringComparison.Ordinal);
		start = page.IndexOf('\n', start + 2) + 1;
		var end = page.IndexOf("\n\n", start, StringComparison.Ordinal);
		var rows = page[start..end].Split('\n').Select(row => row[2..]).ToList();
		var prose = rows.FindIndex(row => row.StartsWith("Everything else", StringComparison.Ordinal));
		return prose < 0 ? rows : rows[..prose];
	}
}
