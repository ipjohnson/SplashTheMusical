using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Git;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The git graph layout and renderer: commits and branches in each orientation, parallel commits, arrows, labels,
/// tags, the title, the viewBox, the styles and both SVG outputs. The expected boxes are mermaid.js 12.3.0's boxes of
/// the corpus cases named.
/// </summary>
public class GitRenderTests
{
	private const string Merged =
		"---\ntitle: Example Git diagram\n---\ngitGraph\n   commit\n   commit\n   branch develop\n   checkout develop\n   commit\n   commit\n"
		+ "   checkout main\n   merge develop\n   commit\n   commit\n";

	private const string Tagged =
		"gitGraph\n  commit id: \"Normal Commit with tag\" tag: \"v1.0.0\"\n  commit id: \"Reverse Commit with tag\" type: REVERSE tag: \"RC_1\"\n"
		+ "  commit id: \"Highlight Commit\" type: HIGHLIGHT  tag: \"8.8.4\"\n";

	[VerifyTest]
	public void CommitsStepAlongTheirBranchesLeftToRight()
	{
		// corpus/git/docs-gitgraph-001.
		var layout = Layout(Merged);
		var centres = layout.Commits.Select(c => $"{c.Bullet[0].X},{c.Bullet[0].Y}");
		string.Join(' ', centres).Should().Be("10,-2 60,-2 110,88 160,88 210,-2 260,-2 310,-2");
		var branches = layout.Branches.Select(b => $"{b.Name} {b.X1},{b.Y1} {b.X2},{b.Y2} {Box(b.LabelBox)}");
		string.Join('\n', branches).Should().Be("main 0,-2 350,-2 -87.688,-12.5,52.688,21\ndevelop 0,88 350,88 -109.047,77.34,74.047,21.32");
		Box(layout.ViewBox!.Value).Should().Be("-117.047,-49,475.047,202.667");
		(layout.Title is { Text: "Example Git diagram", Y: -25 }).Should().BeTrue();
		layout.Height.Should().NotHaveValue();
	}

	[VerifyTest]
	public void ALabelAndATagSitOnEachCommit()
	{
		// corpus/git/e2e-git-nightly-check-4-should-render-a-simple-gitgraph-with-tags-committypes-on-main-branch.
		var layout = Layout(Tagged);
		var tags = layout.Commits.SelectMany(c => c.Tags).Select(t => $"{t.Text} {Box(t.Box)}");
		string.Join('\n', tags).Should().Be("v1.0.0 -15.625,-28.7,43.25,15\nRC_1 35.211,-28.7,41.578,15\n8.8.4 86.875,-28.7,38.25,15");
		Box(layout.ViewBox!.Value).Should().Be("-95.688,-36.7,253.688,144.721");
		var kinds = layout.Commits.Select(c => string.Join('+', c.Bullet.Select(s => s.Kind)));
		string.Join(' ', kinds).Should().Be("Circle Circle+Path Rect+Rect");
	}

	[VerifyTest]
	public void VerticalTagsAndLabelsTurnAboutTheirCommit()
	{
		// corpus/git/e2e-git-nightly-check-18-should-render-a-simple-gitgraph-with-tags-committypes-on-main-branch-vertical-branch.
		var layout = Layout(Tagged.Replace("gitGraph\n", "gitGraph TB:\n", StringComparison.Ordinal));
		var tags = layout.Commits.SelectMany(c => c.Tags).Select(t => Box(t.Box));
		string.Join(' ', tags).Should().Be("6.697,36.697,39.775,39.775 6.697,86.697,38.593,38.593 6.697,136.697,36.239,36.239");
		Box(layout.ViewBox!.Value).Should().Be("-110.321,-8,164.792,226.863");
	}

	[VerifyTest]
	public void ParallelCommitsBottomToTopShareRows()
	{
		// corpus/git/e2e-git-nightly-check-71-should-render-gitgraph-with-parallel-commits-vertical-branch-bottom-to-top.
		var layout = Layout(
			"---\nconfig:\n  gitGraph:\n    parallelCommits: true\n---\ngitGraph BT:\n  commit id:\"1-abcdefg\"\n  commit id:\"2-abcdefg\"\n  branch develop\n"
			+ "  commit id:\"3-abcdefg\"\n  commit id:\"4-abcdefg\"\n  checkout main\n  branch feature\n  commit id:\"5-abcdefg\"\n  commit id:\"6-abcdefg\"\n"
			+ "  checkout main\n  commit id:\"7-abcdefg\"\n  commit id:\"8-abcdefg\"\n");
		var centres = layout.Commits.Select(c => $"{c.Id[0]}:{N(c.Bullet[0].X)},{N(c.Bullet[0].Y)}");
		string.Join(' ', centres).Should().Be("8:0,20 7:0,70 6:225.367,20 5:225.367,70 4:107.344,20 3:107.344,70 2:0,120 1:0,170");
		Box(layout.ViewBox!.Value).Should().Be("-62.79,2,329.063,237.32");
		layout.Branches.All(b => b.Y1 == 210 && b.Y2 == 30).Should().BeTrue();
	}

	[VerifyTest]
	public void AnArrowAroundACommitOfTheBranchItTurnsOntoIsRerouted()
	{
		// The commit B on develop, between C and the merge of main into develop, sends C's arrow along a lane of its own.
		const string Source = "gitGraph\n  commit id: \"A\"\n  branch develop\n  checkout main\n  commit id: \"C\"\n  checkout develop\n  commit id: \"B\"\n  merge main id: \"M\"\n";
		var layout = Layout(Source);
		var arrows = layout.Arrows.Select(a => $"{a.Points.Count}/{a.Radius}");
		string.Join(' ', arrows).Should().Be("2/20 4/20 2/20 6/10");
		var svg = SvgDocuments.Checked(Render(Source));
		svg.Should().Contain("A 10 10, 0, 0, 0,", $"{svg}");
		svg.Should().Contain("A 20 20, 0, 0, 0,", $"{svg}");
	}

	[VerifyTest]
	public void ACommitWithoutAnIdGetsADrawnIdOfItsNumber()
	{
		var layout = Layout("gitGraph\n  commit\n  commit\n");
		layout.Commits[0].Id.Should().Be(GitData.GeneratedId(0));
		layout.Commits[1].Id.Should().Be(GitData.GeneratedId(1));
		GitData.GeneratedId(0).Should().NotBe(GitData.GeneratedId(1));
		GitData.GeneratedId(12).Should().StartWith("12-");
		GitData.GeneratedId(12).Length.Should().Be(10);
		layout.Commits[0].Label!.Text.Should().Be(GitData.GeneratedId(0));
	}

	[VerifyTest]
	public void AMergeAndACherryPickHaveNoLabelUnlessTheMergeHasAnId()
	{
		var layout = Layout("gitGraph\n  commit id: \"A\"\n  branch b\n  commit id: \"B\"\n  checkout main\n  merge b\n  checkout b\n  commit id: \"C\"\n  checkout main\n  cherry-pick id: \"C\"\n  merge b id: \"N\"\n");
		var labels = layout.Commits.Select(c => c.Label?.Text ?? "-");
		string.Join(' ', labels).Should().Be("A B - C - N");
		var cherry = layout.Commits.Single(c => c.Bullet.Count == 5);
		cherry.Tags.Single().Text.Should().Be("cherry-pick:C");
		cherry.Bullet.Count(s => s.Paint == "#fff").Should().Be(4);
	}

	[VerifyTest]
	public void TheBranchesFollowTheirOrderAndTheMainBranchOrder()
	{
		// corpus/git/docs-gitgraph-017.
		var layout = Layout("---\nconfig:\n  gitGraph:\n    mainBranchOrder: 2\n---\ngitGraph\n  commit\n  branch test1 order: 3\n  branch test2\n  branch test3\n  branch test4 order: 1\n");
		var branches = layout.Branches.Select(b => $"{b.Name}:{b.Y1}");
		string.Join(' ', branches).Should().Be("test2:-2 test3:88 test4:178 main:268 test1:358");
	}

	[VerifyTest]
	public void HiddenBranchesAndLabelsDrawNothing()
	{
		var layout = Layout("---\nconfig:\n  gitGraph:\n    showBranches: false\n    showCommitLabel: false\n---\ngitGraph\n  commit\n  commit\n");
		layout.Branches.Should().BeEmpty();
		layout.Commits.All(c => c.Label is null).Should().BeTrue();
	}

	[VerifyTest]
	public void BothOutputsDrawTheGraph()
	{
		var stylesheet = SvgDocuments.Checked(Render(Merged));
		stylesheet.Should().Contain("<style>", $"{stylesheet}");
		stylesheet.Should().Contain("class=\"branch branch0\"", $"{stylesheet}");
		stylesheet.Should().Contain("class=\"commit-label\"", $"{stylesheet}");
		stylesheet.Should().Contain("class=\"gitTitleText\">Example Git diagram</text>", $"{stylesheet}");
		var attributes = SvgDocuments.Checked(Render(Merged, SvgOutput.Attributes));
		attributes.Should().NotContain("<style", $"{attributes}");
		attributes.Should().Contain("stroke-dasharray=\"2,2\"", $"{attributes}");
		attributes.Should().Contain("stroke-linecap=\"round\"", $"{attributes}");
	}

	[VerifyTest]
	public void TheStylesFollowTheTheme()
	{
		var config = MermaidConfig.Resolve(null, Mermaid.Default.Parse("gitGraph\n  commit\n"), "gitGraph");
		var rules = GitStyles.Rules(config).OfType<CssStyleRule>().ToList();
		rules.Count(r => r.Selectors.Any(s => s.ToString() == ".commit0")).Should().Be(1);
		rules.Any(r => r.Selectors.Any(s => s.ToString() == ".arrow")).Should().BeTrue();

		var neo = MermaidConfig.Resolve(null, Mermaid.Default.Parse("---\nconfig:\n  look: neo\n  theme: redux\n---\ngitGraph\n  commit\n"), "gitGraph");
		GitStyles.Rules(neo).OfType<CssStyleRule>().Any(r => r.Selectors.Any(s => s.ToString() == ".branchLabelBkg")).Should().BeTrue();
		var layout = Layout("---\nconfig:\n  look: neo\n  theme: redux\n---\ngitGraph\n  commit\n");
		NotNull(layout.DropShadow);
		layout.Branches[0].Neo.Should().BeTrue();
		layout.Commits[0].Bullet[0].Size.Should().Be(7);
	}

	[VerifyTest]
	public void AReduxColourLimitOfZeroGivesTheBranchesTheClassesOfNaN()
	{
		// mermaid.js reads the branch colour as index % THEME_COLOR_LIMIT, which is NaN for 0, and draws the graph.
		const string Source =
			"---\nconfig:\n  theme: redux\n  themeVariables:\n    THEME_COLOR_LIMIT: 0\n  gitGraph:\n    showBranches: true\n---\ngitGraph\n  commit\n  branch dev\n  commit\n";
		var layout = Layout(Source);
		layout.Branches.Should().HaveCount(2);
		layout.Branches.All(b => double.IsNaN(b.Color)).Should().BeTrue();
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var svg = SvgDocuments.Checked(Render(Source, output));
			svg.Should().Contain("class=\"branch branchNaN\"", $"{svg}");
			svg.Should().Contain("class=\"branchLabelBkg labelNaN\"", $"{svg}");
			svg.Should().Contain("class=\"label branch-labelNaN\"", $"{svg}");
		}

		// A colour theme skips colour 0, so a limit of 1 divides by 0 for every branch after the first.
		var colour = Layout(Source.Replace("theme: redux", "theme: redux-color", StringComparison.Ordinal).Replace("LIMIT: 0", "LIMIT: 1", StringComparison.Ordinal));
		colour.Branches[0].Color.Should().Be(0);
		double.IsNaN(colour.Branches[1].Color).Should().BeTrue();
	}

	private static string Render(string source, SvgOutput? output = null) =>
		Mermaid.Default.RenderSvg(source, new RenderOptions { Output = output ?? SvgOutput.Stylesheet });

	private static GitLayout Layout(string source)
	{
		var document = (GitDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new GitModule().Layout(document, context);
	}

	private static string N(double value) => Math.Round(value, 3, MidpointRounding.AwayFromZero).ToString(CultureInfo.InvariantCulture);

	private static string Box(GitBox box) => $"{N(box.X)},{N(box.Y)},{N(box.Width)},{N(box.Height)}";

	private static string Box(SvgViewBox box) => $"{N(box.X)},{N(box.Y)},{N(box.Width)},{N(box.Height)}";
}
