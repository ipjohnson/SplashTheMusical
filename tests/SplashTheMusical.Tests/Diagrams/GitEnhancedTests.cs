using System.Globalization;
using System.Text;
using CsCheck;
using SplashTheMusical.Diagrams.Git;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The enhanced layout of a git graph. Every graph is drawn in both outputs, and <see cref="GitPicture.Problems"/> and
/// <see cref="GitPicture.SourceProblems"/> find no fault in either. The corpus runs in the conformance project.
/// </summary>
public class GitEnhancedTests
{
	private const string Release = """
		gitGraph
		    commit id: "Release 1" tag: "v1.0"
		    branch search
		    commit id: "Search index"
		    checkout main
		    branch fix-login
		    commit id: "Accept long names"
		    checkout main
		    merge fix-login id: "Fix is in" tag: "v1.0.1"
		    checkout search
		    commit id: "Search page"
		    checkout main
		    merge search id: "Search is in" tag: "v1.1"
		""";

	private static readonly Mermaid Host = new(new MermaidOptions { Limits = ResourceLimits.Unlimited });

	internal static Mermaid HostOf(IDiagramLook look) =>
		new(new MermaidOptions { Look = look.Name, Limits = ResourceLimits.Unlimited }, looks: [look]);

	/// <summary>Draws the graph in both outputs, which have the same texts, and gives the one in the stylesheet output.</summary>
	internal static GitPicture Draw(string source, Mermaid? host = null, string background = "#ffffff", bool hasNames = true, bool hasLabels = true)
	{
		host ??= Host;
		var document = (GitDocument)host.Parse(source)!;
		var pictures = new List<GitPicture>();
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var picture = new GitPicture(host.RenderSvg(document, new RenderOptions { Output = output }), background);
			var problems = picture.Problems().Concat(picture.SourceProblems(document, hasNames, hasLabels)).ToList();
			problems.Should().BeEmpty($"{string.Join('\n', problems)}\n{source}");
			pictures.Add(picture);
		}

		pictures[1].Labels.Select(l => l.Words).Should().Equal(pictures[0].Labels.Select(l => l.Words));
		return pictures[0];
	}

	internal static Gen<string> OneOf(params string[] words) => Gen.Int[0, words.Length - 1].Select(i => words[i]);

	internal static string With(string config, string source) => $"---\nconfig:\n  gitGraph:\n    {config}\n---\n{source}";

	/// <summary>A graph of 60 commits on five lanes at most, each with a label.</summary>
	internal static string Sixty(string direction)
	{
		var source = new StringBuilder($"gitGraph {direction}:\n  commit id: \"Start\"\n");
		for (var i = 1; i < 60; i++)
		{
			source.Append((i % 10) switch
			{
				1 => $"  branch part-{i / 10}\n  commit id: \"{i} Begin the part\"\n",
				4 => $"  checkout main\n  commit id: \"{i} Update the texts\"\n  checkout part-{i / 10}\n",
				8 => $"  checkout main\n  merge part-{i / 10} id: \"{i} Part is in\" tag: \"v1.{i / 10}\"\n",
				_ => $"  commit id: \"{i} Move the tests\"\n",
			});
		}

		return source.ToString();
	}

	[VerifyTest]
	[Row("")]
	[Row("---\nanimation: build\n---\n")]
	public void TheDefaultIsTheEnhancedLayoutAndTheLookMermaidIsTheWayBack(string before)
	{
		var source = before + Release;
		var mermaid = Mermaid.Default.RenderSvg(source, new RenderOptions { Look = "mermaid" });
		mermaid.Should().Contain("commit-bullets");
		mermaid.Should().NotContain("stm-git");

		var plain = Mermaid.Default.RenderSvg(source);
		plain.Should().Contain("stm-git-commit");
		plain.Should().NotContain("commit-bullets");
		Mermaid.Default.RenderSvg($"{before}%% @look mermaid\n{Release}").Should().Be(mermaid);
		foreach (var look in StmLook.All)
		{
			look.Options.Enhances("gitGraph").Should().BeTrue(look.Name);
		}
	}

	[VerifyTest]
	public void ABranchIsALaneWithItsNameAtItsStart()
	{
		var picture = Draw(Release);

		picture.Names.Select(n => n.Words).Should().Equal(["main", "search", "fix-login"]);
		picture["Search index"].Y.Should().Be(picture["Search page"].Y);
		picture["Release 1"].Y.Should().BeLessThan(picture["Search index"].Y);
		picture["Search index"].Y.Should().BeLessThan(picture["Accept long names"].Y);
		foreach (var (name, first) in new[] { ("search", "Search index"), ("fix-login", "Accept long names") })
		{
			picture.NameOf(name).Box.Bottom.Should().BeLessThan(picture[first].Box.Top);
			picture.NameOf(name).Box.Left.Should().BeLessThan(picture[first].X);
			picture.NameOf(name).Box.Right.Should().BeGreaterThan(picture["Release 1"].X);
		}
	}

	[VerifyTest]
	public void TheCommitsStandInOrder()
	{
		var picture = Draw(Release);

		picture.Commits.Zip(picture.Commits.Skip(1)).All(p => p.First.X < p.Second.X).Should().BeTrue();
		picture.Labels.Select(l => l.Words).Should().Equal(["Release 1", "Search index", "Accept long names", "Fix is in", "Search page", "Search is in"]);
	}

	[VerifyTest]
	[Row("TB", 1)]
	[Row("BT", -1)]
	public void AnUprightGraphHasItsLabelsBesideItsLanes(string direction, int down)
	{
		var picture = Draw(Release.Replace("gitGraph", $"gitGraph {direction}:", StringComparison.Ordinal));

		picture.Commits.Zip(picture.Commits.Skip(1)).All(p => Math.Sign(p.Second.Y - p.First.Y) == down).Should().BeTrue();
		picture["Search index"].X.Should().Be(picture["Search page"].X);
		picture.Labels[0].Box.Left.Should().BeGreaterThan(picture["Release 1"].Box.Right);
		Math.Sign(picture["Release 1"].Y - picture.NameOf("main").Box.Top).Should().Be(down);
		picture.NameOf("search").Box.Left.Should().BeGreaterThan(picture["Search index"].Box.Right);
	}

	[VerifyTest]
	public void EachKindOfCommitHasItsSignAndItsWordsInTheLegend()
	{
		var picture = Draw("""
			gitGraph
			    commit id: "plain"
			    commit id: "big" type: HIGHLIGHT
			    commit id: "undo" type: REVERSE
			    branch side
			    commit id: "a"
			    checkout main
			    merge side id: "in"
			    checkout side
			    commit id: "b"
			    checkout main
			    cherry-pick id: "b"
			    checkout side
			    commit id: "c"
			    checkout main
			    merge side id: "all in" type: HIGHLIGHT
			    checkout side
			    commit id: "d"
			    checkout main
			    merge side id: "back" type: REVERSE
			""");

		picture.Commits.Select(c => c.Sign).Should().Equal(
			["commit", "highlight", "reverse", "commit", "merge", "commit", "cherry-pick", "commit", "highlighted merge", "commit", "reverse"]);
		picture.Words("stm-frame-legend").Should().Equal(["Merge", "Cherry-pick", "Highlight", "Highlighted merge", "Reverse"]);
		Draw("gitGraph\n  commit\n").Words("stm-frame-legend").Should().BeEmpty();
	}

	[VerifyTest]
	public void AGeneratedIdIsLeftOut()
	{
		var picture = Draw("gitGraph\n  commit\n  commit tag: \"v1\"\n  branch b\n  commit\n  checkout main\n  merge b\n");

		picture.Labels.Should().BeEmpty();
		picture.Commits.Should().HaveCount(4);
		picture.Tags.Select(t => t.Words).Should().Equal(["v1"]);
	}

	[VerifyTest]
	public void AMessageStandsUnderTheIdAndAloneWithoutOne()
	{
		var picture = Draw("gitGraph\n  commit id: \"a1\" msg: \"Fix it\"\n  commit \"Only words\"\n  commit id: \"same\" msg: \"same\"\n");

		picture.Labels.Select(l => l.Words).Should().Equal(["a1 Fix it", "Only words", "same"]);
		picture.Labels[0].Colors.Distinct().Should().HaveCount(2);
		picture.Labels[1].Colors[0].Should().Be(picture.Labels[0].Colors[0]);
	}

	[VerifyTest]
	public void ACherryPickNamesItsSourceUnlessItHasATag()
	{
		const string Source = "gitGraph\n  commit id: \"z\"\n  branch b\n  commit id: \"a\"\n  commit id: \"x\"\n  checkout main\n  commit id: \"y\"\n";

		var plain = Draw(Source + "  cherry-pick id: \"a\"\n");
		plain.Labels[^1].Words.Should().Be("from a");
		plain.Tags.Should().BeEmpty();
		plain.Lines.Count(l => l.Kind == "pick").Should().Be(1);

		var tagged = Draw(Source + "  cherry-pick id: \"a\" tag: \"copied\"\n");
		tagged.Labels.Select(l => l.Words).Should().NotContain("from a");
		tagged.Tags.Select(t => t.Words).Should().Equal(["copied"]);
		Draw(Source + "  cherry-pick id: \"a\" tag: \"\"\n").Tags.Should().BeEmpty();
		Draw(Source + "  merge b id: \"m\"\n  branch c\n  checkout b\n  cherry-pick id: \"m\" parent: \"y\"\n").Labels[^1].Words.Should().Be("from m, parent y");
	}

	[VerifyTest]
	public void AFinishedBranchFreesItsLaneAndAnOpenOneDoesNot()
	{
		const string Source = "gitGraph\n  commit id: \"1\"\n  branch a\n  commit id: \"2\"\n  checkout main\n{0}  commit id: \"3\"\n  branch b\n  commit id: \"4\"\n";

		var merged = Draw(Source.Replace("{0}", "  merge a\n", StringComparison.Ordinal));
		merged["4"].Y.Should().Be(merged["2"].Y);
		var open = Draw(Source.Replace("{0}", "", StringComparison.Ordinal));
		open["4"].Y.Should().BeGreaterThan(open["2"].Y);

		// A branch that goes on after its merge keeps its lane.
		var goesOn = Draw(Source.Replace("{0}", "  merge a\n", StringComparison.Ordinal) + "  checkout a\n  commit id: \"5\"\n");
		goesOn["4"].Y.Should().BeGreaterThan(goesOn["2"].Y);
	}

	[VerifyTest]
	public void TheOrderOfTheBranchesIsTheOrderOfTheirLanes()
	{
		const string Source = "gitGraph\n  commit id: \"m\"\n  branch c order: 3\n  commit id: \"c\"\n  checkout main\n  branch a order: 1\n  commit id: \"a\"\n  checkout main\n  branch b order: 2\n  commit id: \"b\"\n";

		var picture = Draw(Source);
		picture.Commits.OrderBy(c => c.Y).Select(c => c.Id).Should().Equal(["m", "a", "b", "c"]);
		Draw(With("mainBranchOrder: 2", Source)).Commits.OrderBy(c => c.Y).Select(c => c.Id).Should().Equal(["a", "m", "b", "c"]);
		Draw(Source.Replace("gitGraph", "gitGraph TB:", StringComparison.Ordinal)).Commits.OrderBy(c => c.X).Select(c => c.Id).Should().Equal(["m", "a", "b", "c"]);
	}

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	[Row("BT")]
	public void ParallelCommitsShareAPlace(string direction)
	{
		var picture = Draw(With("parallelCommits: true", $"gitGraph {direction}:\n  commit id: \"1\"\n  branch a\n  commit id: \"a1\"\n  commit id: \"a2\"\n  checkout main\n  branch b\n  commit id: \"b1\"\n  checkout main\n  commit id: \"2\"\n"));

		double At(string id) => direction == "LR" ? picture[id].X : picture[id].Y;
		At("b1").Should().Be(At("a1"));
		At("2").Should().Be(At("a1"));
		At("a2").Should().NotBe(At("a1"));
	}

	[VerifyTest]
	public void AMergeOfAnEarlierCommitGoesBesideTheLaterOnes()
	{
		// With parallel commits a3 stands before the merge of a1.
		var picture = Draw(With("parallelCommits: true", "gitGraph\n  commit id: \"1\"\n  branch a\n  commit id: \"a1\"\n  checkout main\n  commit id: \"2\"\n  commit id: \"3\"\n  commit id: \"4\"\n  merge a id: \"m\"\n  checkout a\n  commit id: \"a2\"\n  commit id: \"a3\"\n"));

		picture["a3"].X.Should().BeLessThan(picture["m"].X);
		picture.LineOf("a1", "m").Parts.Count.Should().BeGreaterThan(4);
	}

	[VerifyTest]
	public void HiddenNamesAndLabelsAreLeftOut()
	{
		var names = Draw(With("showBranches: false", Release), hasNames: false);
		names.Names.Should().BeEmpty();
		names.Labels.Should().HaveCount(6);
		names.Height.Should().BeLessThan(Draw(Release).Height);

		var labels = Draw(With("showCommitLabel: false", Release), hasLabels: false);
		labels.Labels.Should().BeEmpty();
		labels.Tags.Should().HaveCount(3);
		Draw(With("showBranches: false", "gitGraph\n  commit\n  branch empty\n"), hasNames: false).Lines.Should().BeEmpty();
	}

	[VerifyTest]
	[Row("TB")]
	[Row("BT")]
	[Row("LR")]
	public void SixtyCommitsDraw(string direction)
	{
		var picture = Draw(Sixty(direction));

		picture.Commits.Should().HaveCount(60);
		picture.Width.Should().BeLessThan(1021);
		if (direction == "LR")
		{
			// Each row has the name of every lane that goes on in it.
			picture.Names.Count(n => n.Words == "main").Should().BeInRange(4, 12);
			picture.Onward.Should().BeGreaterThan(3);
		}
		else
		{
			picture.Names.Should().HaveCount(7);
			picture.Onward.Should().Be(0);
		}
	}

	[VerifyTest]
	public void TheConfigGivesTheWidthOfARow()
	{
		Draw(With("useWidth: 400", Sixty("LR"))).Width.Should().BeLessThan(401);
		Draw(With("useWidth: 1", Release)).Names.Count(n => n.Words == "main").Should().Be(6);
	}

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	[Row("BT")]
	public void ALongLabelWrapsAndAVeryLongOneStandsUnderTheGraph(string direction)
	{
		const string Long = "The form accepts names of every length and says what is wrong with an address before it is sent to the other service, in the words of the person who reads it and not in those of the service, so that nobody has to guess";
		var picture = Draw($"gitGraph {direction}:\n  commit id: \"Move the tests to a folder of their own\"\n  commit id: \"{Long}\" tag: \"v1\"\n  commit id: \"short\" msg: \"{Long}\"\n  branch \"a branch whose name is longer than any lane is wide for it\"\n  commit id: \"Donaudampfschifffahrtsgesellschaftskapitaen\"\n  commit tag: \"a tag that says more than a tag should say\" tag: \"v2\" tag: \"v3\" tag: \"stable\"\n");

		picture.Labels.Select(l => l.Words).Should().Contain("Move the tests to a folder of their own");
		picture.Marks.Select(m => m.Words).Should().Equal(["1", "2"]);
		string.Join(' ', picture.Words("stm-frame-note")).Should().Be($"{Long} {Long}");
		picture.Words("stm-frame-note-heading").Should().Equal(["short"]);
	}

	[VerifyTest]
	public void ALongWordIsNotLostBesideManyLanes()
	{
		var source = new StringBuilder("gitGraph TB:\n  commit id: \"settlement_of_orders_of_the_year\"\n");
		for (var i = 0; i < 9; i++)
		{
			source.Append(CultureInfo.InvariantCulture, $"  branch b{i}\n");
		}

		Draw(source.ToString()).Labels.Select(l => l.Words).Should().Equal(["settlement_of_orders_of_the_year"]);
	}

	[VerifyTest]
	[Row("gitGraph\n", 1, 0)]
	[Row("gitGraph\n  commit\n", 1, 1)]
	[Row("gitGraph\n  branch a\n  branch b\n", 3, 0)]
	[Row("gitGraph\n  branch a\n  commit\n", 2, 1)]
	[Row("gitGraph\n  commit\n  branch a\n  checkout main\n  commit\n  merge a\n", 2, 3)]
	[Row("gitGraph\n  commit\n  branch a\n  branch b\n  commit\n  branch c\n", 4, 2)]
	[Row("gitGraph TB:\n  branch a\n  commit\n  checkout main\n  commit\n  merge a\n", 2, 3)]
	public void AGraphWithAlmostNothingDraws(string source, int names, int commits)
	{
		var picture = Draw(source);

		picture.Names.Should().HaveCount(names);
		picture.Commits.Should().HaveCount(commits);
	}

	[VerifyTest]
	public void ACommitWithTheIdOfAnEarlierOneTakesItsPlace()
	{
		var picture = Draw("gitGraph\n  commit id: \"a\"\n  branch b\n  commit id: \"x\"\n  checkout main\n  commit id: \"a\"\n  merge b\n");

		picture.Commits.Should().HaveCount(3);
		picture["x"].X.Should().BeLessThan(picture["a"].X);
		Draw("gitGraph\n  commit id: \"a\"\n  branch b\n  commit id: \"b\"\n  checkout main\n  commit id: \"c\"\n  checkout b\n  commit id: \"b\"\n  branch d\n  commit id: \"b\"\n  checkout main\n  merge b\n").Commits.Should().HaveCount(4);
	}

	[VerifyTest]
	public void NoBranchHasTheColourOfTheMainOne()
	{
		var source = new StringBuilder("gitGraph\n  commit\n");
		for (var i = 0; i < 24; i++)
		{
			source.Append(CultureInfo.InvariantCulture, $"  branch b{i}\n  commit\n  checkout main\n");
		}

		var picture = Draw(source.ToString());
		picture.Names.Count(n => n.Fill == picture.NameOf("main").Fill).Should().Be(1);
	}

	[VerifyTest]
	public void AnEntityCodeIsTheCharacterItNames()
	{
		var picture = Draw("gitGraph\n  commit id: \"Tea #amp; cake\" tag: \"#lt;1\"\n  branch \"a#amp;b\"\n  commit\n");

		picture.Labels[0].Words.Should().Be("Tea & cake");
		picture.Tags[0].Words.Should().Be("<1");
		picture.Names[1].Words.Should().Be("a&b");
	}

	[VerifyTest]
	public void EveryLookDrawsItInItsColours()
	{
		foreach (var look in StmLook.All)
		{
			Draw(Release, HostOf(look), look.Background);
		}

		foreach (var (theme, background) in new[] { ("dark", "#333333"), ("forest", "#ffffff"), ("neutral", "#ffffff"), ("base", "#ffffff") })
		{
			Draw($"---\nconfig:\n  theme: {theme}\n---\n{Release}", background: background);
		}
	}

	[VerifyTest]
	public void TheWordsOfTheWholeDiagramStandAroundIt()
	{
		var picture = Draw("%% @title A fix from the released version\n%% @subtitle The work in progress stayed out.\n%% @source The log of May\n" + Release);

		picture.Words("stm-frame-title").Should().Equal(["A fix from the released version"]);
		picture.Words("stm-frame-subtitle").Should().Equal(["The work in progress stayed out."]);
		picture.Words("stm-frame-source").Should().Equal(["Source: The log of May"]);
	}

	[VerifyTest]
	public void TheRootFollowsUseMaxWidth()
	{
		var source = With("useMaxWidth: false", Release);
		var height = string.Create(CultureInfo.InvariantCulture, $" height=\"{Draw(source).Height}\" viewBox");

		Host.RenderSvg(Release).Should().NotContain(height);
		Host.RenderSvg(source).Should().Contain(height);
	}

	[VerifyTest]
	public void AnAnimatedGraphDraws()
	{
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			foreach (var preset in new[] { "auto", "build", "tour" })
			{
				Host.Render($"---\nanimation: {preset}\n---\n{Release}", new RenderOptions { Output = output }).Svg.Should().Contain("stm-git-commit");
			}
		}
	}

	[VerifyTest]
	public void NoGraphHasALabelThatTouchesSomething()
	{
		var word = OneOf("", "Go", "Search index", "Accept long names in the form of the shop", "settlement_of_orders_of_the_year", "八月の図書館", "W");
		var config = Gen.Select(OneOf("LR", "TB", "BT"), Gen.Bool, Gen.Int[0, 3]);
		Gen.Select(config, Gen.Select(Gen.Int[0, 99], word, Gen.Int[0, 20]).Array[0, 50]).Sample(
			(config, steps) => Draw(Random(config, steps)),
			iter: 300);
	}

	/// <summary>A graph of random statements without those that mermaid.js refuses.</summary>
	internal static string Random((string Direction, bool IsParallel, int Order) config, (int Kind, string Word, int Pick)[] steps)
	{
		var statements = new List<string>();
		var branches = new List<string> { "main" };
		var ids = new List<string>();

		string Source(string? next = null) =>
			$"---\nconfig:\n  gitGraph:\n    parallelCommits: {(config.IsParallel ? "true" : "false")}\n    mainBranchOrder: {config.Order}\n---\ngitGraph {config.Direction}:\n{string.Concat(statements.Concat(next is null ? [] : [next]).Select(s => $"  {s}\n"))}";

		// The db says what it refuses, such as a merge of two branches with one head.
		void Try(string statement, Action? then = null)
		{
			if (Host.TryParse(Source(statement), out _, out _))
			{
				statements.Add(statement);
				then?.Invoke();
			}
		}

		for (var i = 0; i < steps.Length; i++)
		{
			var (kind, word, pick) = steps[i];
			var id = $"{i} {word}".Trim();
			var tag = pick % 4 == 0 ? $" tag: \"v{pick}\"" : "";
			switch (kind)
			{
				case < 12:
					Try($"branch \"b{i}{word}\"{(pick % 5 == 0 ? $" order: {pick % 3}" : "")}", () => branches.Add($"b{i}{word}"));
					break;
				case < 35:
					Try($"checkout \"{branches[pick % branches.Count]}\"");
					break;
				case < 50:
					Try($"merge \"{branches[pick % branches.Count]}\"{(pick % 3 == 0 ? $" id: \"{id}\"" : "")}{tag}");
					break;
				case < 60 when ids.Count > 0:
					Try($"cherry-pick id: \"{ids[pick % ids.Count]}\"{tag}");
					break;
				default:
					Try($"commit{(word.Length > 0 ? $" id: \"{id}\"" : "")}{tag}{(pick % 7 == 0 ? " type: HIGHLIGHT" : "")}", () => ids.AddRange(word.Length > 0 ? [id] : []));
					break;
			}
		}

		return Source();
	}
}
