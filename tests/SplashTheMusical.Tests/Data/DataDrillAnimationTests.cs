using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Diagrams.Data;
using SplashTheMusical.Tests.Animations;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Data;

/// <summary>
/// The step action <c>drill</c> on a data document, which <c>OpenApiDrillAnimationTests</c> covers in full on a spec:
/// the walk down to a key and back up, the tour, a drill that names no level, and what each output draws.
/// </summary>
public class DataDrillAnimationTests
{
	private static readonly XNamespace Ns = "http://www.w3.org/2000/svg";

	private static readonly string Walk = File.ReadAllText(Path.Combine(Repository.Resolve("corpus/data"), "yaml-drill.data")).ReplaceLineEndings("\n");

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	[VerifyTest]
	public void AYamlDocumentPlaysFromItsRootDownToAKeyAndBackUp()
	{
		var animated = NotNull(Mermaid.Default.Render(Walk, Attributes with { Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse } }).Animation);

		var problems = ManifestRules.Problems(animated.Manifest, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var ids = animated.Layers.Select(l => l.Id).ToList();
		ids.Should().Equal(["level:", "level:branches", "level:branches > harbour", "level:branches > harbour > hours"]);
		Steps(animated.Animation, "0-1 branches", "1-2 harbour", "2-3 hours", "3-4 Back to the branches", "4-5 Back to the root");
		string[] shown = [ids[1], ids[2], ids[3], ids[1], ids[0]];
		for (var step = 0; step < shown.Length; step++)
		{
			var frame = animated.StateAt(animated.Animation.Steps[step].End);
			for (var i = 0; i < ids.Count; i++)
			{
				frame.Layers[i].Opacity.Should().Be(ids[i] == shown[step] ? 1 : 0, $"{ids[i]} at the end of step {step}");
			}

			SvgDocuments.Checked(animated.FrameAtStep(step));
		}
	}

	[VerifyTest]
	public void EachOutputDrawsTheLevelsOfTheSteps()
	{
		var played = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(Walk)));
		var still = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(Walk, Attributes)));
		var focused = XDocument.Parse(Mermaid.Default.RenderSvg(Walk, new RenderOptions { Focus = "loans" }));

		Titles(played).Should().Equal(["root", "branches", "harbour", "hours"]);
		var ids = played.Descendants().Select(e => (string?)e.Attribute("id")).OfType<string>().ToList();
		ids.ToHashSet().Should().HaveCount(ids.Count);
		Titles(still).Should().Equal(["root"]);
		Titles(focused).Should().Equal(["loans"]);
	}

	[VerifyTest]
	public void TheStillEndsAtTheLevelOfTheLastDrillOfAnAliasToo()
	{
		var still = XDocument.Parse(Mermaid.Default.RenderSvg(Source("steps:\n  - drill: web\n", "yaml\nbase: &base {a: 1}\nweb: *base\n"), Attributes));

		Titles(still).Should().Equal(["&base"]);
	}

	[VerifyTest]
	public void TourShowsTheRootThenDrillsIntoEachOfItsRowsThatOpens()
	{
		var tour = Animate("tour", "toml\nname = \"shop\"\n[till]\nopen = true\n[stock]\nitems = [1, 2]\n");

		tour.Problems.Should().BeEmpty($"{string.Join('\n', tour.Problems)}");
		tour.Steps.Select(s => s.Label).Should().Equal(["root", "till", "stock"]);
	}

	[VerifyTest]
	public void ADrillThatNamesNoLevelIsAnUnknownTarget()
	{
		var problem = Animate("steps:\n  - drill: shop > name", "json\n{\"shop\": {\"name\": \"Corner\"}}\n").Problems.Single();

		problem.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		problem.Message.Should().StartWith("'shop > name' names no level of the data: ");
	}

	[VerifyTest]
	public void AnAnimationOnADocumentAHostBuiltIsReadFromItsText()
	{
		var built = new DataDocument
		{
			Format = DataFormat.Yaml,
			Text = "shop: {open: true}\n",
			Animation = Animate("steps:\n  - drill: shop", "yaml\nshop: {open: true}\n"),
		};

		Titles(XDocument.Parse(Mermaid.Default.RenderSvg(built))).Should().Equal(["root", "shop"]);
	}

	private static List<string> Titles(XDocument svg) =>
		[.. svg.Descendants(Ns + "text").Where(e => ((string?)e.Attribute("class") ?? "").Split(' ').Contains("stm-level-title")).Select(e => e.Value)];
}
