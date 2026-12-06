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

	[Test]
	public void CommitsStepAlongTheirBranchesLeftToRight()
	{
		// corpus/git/docs-gitgraph-001.
		var layout = Layout(Merged);
		var centres = layout.Commits.Select(c => $"{c.Bullet[0].X},{c.Bullet[0].Y}");
		Verify(() => string.Join(' ', centres) == "10,-2 60,-2 110,88 160,88 210,-2 260,-2 310,-2");
		var branches = layout.Branches.Select(b => $"{b.Name} {b.X1},{b.Y1} {b.X2},{b.Y2} {Box(b.LabelBox)}");
		Verify(() => string.Join('\n', branches) == "main 0,-2 350,-2 -87.688,-12.5,52.688,21\ndevelop 0,88 350,88 -109.047,77.34,74.047,21.32");
		Verify(() => Box(layout.ViewBox!.Value) == "-117.047,-49,475.047,202.667");
		Verify(() => layout.Title is { Text: "Example Git diagram", Y: -25 });
		Verify(() => layout.Height is null);
	}

	[Test]
	public void ALabelAndATagSitOnEachCommit()
	{
		// corpus/git/e2e-git-nightly-check-4-should-render-a-simple-gitgraph-with-tags-committypes-on-main-branch.
		var layout = Layout(Tagged);
		var tags = layout.Commits.SelectMany(c => c.Tags).Select(t => $"{t.Text} {Box(t.Box)}");
		Verify(() => string.Join('\n', tags) == "v1.0.0 -15.625,-28.7,43.25,15\nRC_1 35.211,-28.7,41.578,15\n8.8.4 86.875,-28.7,38.25,15");
		Verify(() => Box(layout.ViewBox!.Value) == "-95.688,-36.7,253.688,144.721");
		var kinds = layout.Commits.Select(c => string.Join('+', c.Bullet.Select(s => s.Kind)));
		Verify(() => string.Join(' ', kinds) == "Circle Circle+Path Rect+Rect");
	}

	[Test]
	public void VerticalTagsAndLabelsTurnAboutTheirCommit()
	{
		// corpus/git/e2e-git-nightly-check-18-should-render-a-simple-gitgraph-with-tags-committypes-on-main-branch-vertical-branch.
		var layout = Layout(Tagged.Replace("gitGraph\n", "gitGraph TB:\n", StringComparison.Ordinal));
		var tags = layout.Commits.SelectMany(c => c.Tags).Select(t => Box(t.Box));
		Verify(() => string.Join(' ', tags) == "6.697,36.697,39.775,39.775 6.697,86.697,38.593,38.593 6.697,136.697,36.239,36.239");
		Verify(() => Box(layout.ViewBox!.Value) == "-110.321,-8,164.792,226.863");
	}

	[Test]
	public void ParallelCommitsBottomToTopShareRows()
	{
		// corpus/git/e2e-git-nightly-check-71-should-render-gitgraph-with-parallel-commits-vertical-branch-bottom-to-top.
		var layout = Layout(
			"---\nconfig:\n  gitGraph:\n    parallelCommits: true\n---\ngitGraph BT:\n  commit id:\"1-abcdefg\"\n  commit id:\"2-abcdefg\"\n  branch develop\n"
			+ "  commit id:\"3-abcdefg\"\n  commit id:\"4-abcdefg\"\n  checkout main\n  branch feature\n  commit id:\"5-abcdefg\"\n  commit id:\"6-abcdefg\"\n"
			+ "  checkout main\n  commit id:\"7-abcdefg\"\n  commit id:\"8-abcdefg\"\n");
		var centres = layout.Commits.Select(c => $"{c.Id[0]}:{N(c.Bullet[0].X)},{N(c.Bullet[0].Y)}");
		Verify(() => string.Join(' ', centres) == "8:0,20 7:0,70 6:225.367,20 5:225.367,70 4:107.344,20 3:107.344,70 2:0,120 1:0,170");
		Verify(() => Box(layout.ViewBox!.Value) == "-62.79,2,329.063,237.32");
		Verify(() => layout.Branches.All(b => b.Y1 == 210 && b.Y2 == 30));
	}

	[Test]
	public void AnArrowAroundACommitOfTheBranchItTurnsOntoIsRerouted()
	{
		// The commit B on develop, between C and the merge of main into develop, sends C's arrow along a lane of its own.
		const string Source = "gitGraph\n  commit id: \"A\"\n  branch develop\n  checkout main\n  commit id: \"C\"\n  checkout develop\n  commit id: \"B\"\n  merge main id: \"M\"\n";
		var layout = Layout(Source);
		var arrows = layout.Arrows.Select(a => $"{a.Points.Count}/{a.Radius}");
		Verify(() => string.Join(' ', arrows) == "2/20 4/20 2/20 6/10");
		var svg = SvgDocuments.Checked(Render(Source));
		Verify(() => svg.Contains("A 10 10, 0, 0, 0,", StringComparison.Ordinal) && svg.Contains("A 20 20, 0, 0, 0,", StringComparison.Ordinal), $"{svg}");
	}

	[Test]
	public void ACommitWithoutAnIdGetsADrawnIdOfItsNumber()
	{
		var layout = Layout("gitGraph\n  commit\n  commit\n");
		Verify(() => layout.Commits[0].Id == GitData.GeneratedId(0) && layout.Commits[1].Id == GitData.GeneratedId(1));
		Verify(() => GitData.GeneratedId(0) != GitData.GeneratedId(1) && GitData.GeneratedId(12).StartsWith("12-", StringComparison.Ordinal) && GitData.GeneratedId(12).Length == 10);
		Verify(() => layout.Commits[0].Label!.Text == GitData.GeneratedId(0));
	}

	[Test]
	public void AMergeAndACherryPickHaveNoLabelUnlessTheMergeHasAnId()
	{
		var layout = Layout("gitGraph\n  commit id: \"A\"\n  branch b\n  commit id: \"B\"\n  checkout main\n  merge b\n  checkout b\n  commit id: \"C\"\n  checkout main\n  cherry-pick id: \"C\"\n  merge b id: \"N\"\n");
		var labels = layout.Commits.Select(c => c.Label?.Text ?? "-");
		Verify(() => string.Join(' ', labels) == "A B - C - N");
		var cherry = layout.Commits.Single(c => c.Bullet.Count == 5);
		Verify(() => cherry.Tags.Single().Text == "cherry-pick:C");
		Verify(() => cherry.Bullet.Count(s => s.Paint == "#fff") == 4);
	}

	[Test]
	public void TheBranchesFollowTheirOrderAndTheMainBranchOrder()
	{
		// corpus/git/docs-gitgraph-017.
		var layout = Layout("---\nconfig:\n  gitGraph:\n    mainBranchOrder: 2\n---\ngitGraph\n  commit\n  branch test1 order: 3\n  branch test2\n  branch test3\n  branch test4 order: 1\n");
		var branches = layout.Branches.Select(b => $"{b.Name}:{b.Y1}");
		Verify(() => string.Join(' ', branches) == "test2:-2 test3:88 test4:178 main:268 test1:358");
	}

	[Test]
	public void HiddenBranchesAndLabelsDrawNothing()
	{
		var layout = Layout("---\nconfig:\n  gitGraph:\n    showBranches: false\n    showCommitLabel: false\n---\ngitGraph\n  commit\n  commit\n");
		Verify(() => layout.Branches.Count == 0 && layout.Commits.All(c => c.Label is null));
	}

	[Test]
	public void BothOutputsDrawTheGraph()
	{
		var stylesheet = SvgDocuments.Checked(Render(Merged));
		Verify(() => stylesheet.Contains("<style>", StringComparison.Ordinal), $"{stylesheet}");
		Verify(() => stylesheet.Contains("class=\"branch branch0\"", StringComparison.Ordinal) && stylesheet.Contains("class=\"commit-label\"", StringComparison.Ordinal), $"{stylesheet}");
		Verify(() => stylesheet.Contains("class=\"gitTitleText\">Example Git diagram</text>", StringComparison.Ordinal), $"{stylesheet}");
		var attributes = SvgDocuments.Checked(Render(Merged, SvgOutput.Attributes));
		Verify(() => !attributes.Contains("<style", StringComparison.Ordinal), $"{attributes}");
		Verify(() => attributes.Contains("stroke-dasharray=\"2,2\"", StringComparison.Ordinal), $"{attributes}");
		Verify(() => attributes.Contains("stroke-linecap=\"round\"", StringComparison.Ordinal), $"{attributes}");
	}

	[Test]
	public void TheStylesFollowTheTheme()
	{
		var config = MermaidConfig.Resolve(null, Mermaid.Default.Parse("gitGraph\n  commit\n"), "gitGraph");
		var rules = GitStyles.Rules(config).OfType<CssStyleRule>().ToList();
		Verify(() => rules.Count(r => r.Selectors.Any(s => s.ToString() == ".commit0")) == 1);
		Verify(() => rules.Any(r => r.Selectors.Any(s => s.ToString() == ".arrow")));

		var neo = MermaidConfig.Resolve(null, Mermaid.Default.Parse("---\nconfig:\n  look: neo\n  theme: redux\n---\ngitGraph\n  commit\n"), "gitGraph");
		Verify(() => GitStyles.Rules(neo).OfType<CssStyleRule>().Any(r => r.Selectors.Any(s => s.ToString() == ".branchLabelBkg")));
		var layout = Layout("---\nconfig:\n  look: neo\n  theme: redux\n---\ngitGraph\n  commit\n");
		Verify(() => layout.DropShadow is not null && layout.Branches[0].Neo && layout.Commits[0].Bullet[0].Size == 7);
	}

	[Test]
	public void AReduxColourLimitOfZeroGivesTheBranchesTheClassesOfNaN()
	{
		// mermaid.js reads the branch colour as index % THEME_COLOR_LIMIT, which is NaN for 0, and draws the graph.
		const string Source =
			"---\nconfig:\n  theme: redux\n  themeVariables:\n    THEME_COLOR_LIMIT: 0\n  gitGraph:\n    showBranches: true\n---\ngitGraph\n  commit\n  branch dev\n  commit\n";
		var layout = Layout(Source);
		Verify(() => layout.Branches.Count == 2 && layout.Branches.All(b => double.IsNaN(b.Color)));
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var svg = SvgDocuments.Checked(Render(Source, output));
			Verify(() => svg.Contains("class=\"branch branchNaN\"", StringComparison.Ordinal), $"{svg}");
			Verify(() => svg.Contains("class=\"branchLabelBkg labelNaN\"", StringComparison.Ordinal) && svg.Contains("class=\"label branch-labelNaN\"", StringComparison.Ordinal), $"{svg}");
		}

		// A colour theme skips colour 0, so a limit of 1 divides by 0 for every branch after the first.
		var colour = Layout(Source.Replace("theme: redux", "theme: redux-color", StringComparison.Ordinal).Replace("LIMIT: 0", "LIMIT: 1", StringComparison.Ordinal));
		Verify(() => colour.Branches[0].Color == 0 && double.IsNaN(colour.Branches[1].Color));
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
