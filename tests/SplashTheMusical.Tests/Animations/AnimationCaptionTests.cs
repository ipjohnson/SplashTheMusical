using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The label of the one step of an animation without steps of its own, a block of highlights alone, a <c>point</c> or a
/// <c>flow</c>, as docs/animation.md's step labels give it.
/// </summary>
public class AnimationCaptionTests
{
	private const string Orders = """
		flowchart LR
		  Client --> Balancer
		  Balancer --> API1[API 1]
		  Balancer --> API2[API 2]
		  API1 --> DB[Orders DB]
		  API2 --> DB
		""";

	private const string Tea = """
		wardley-beta
		anchor Business [0.95, 0.63]
		component Cup of Tea [0.79, 0.61]
		component Tea [0.63, 0.81]
		component Hot Water [0.52, 0.80]
		component Kettle [0.43, 0.35]
		Business -> Cup of Tea
		Cup of Tea -> Tea
		Cup of Tea -> Hot Water
		Hot Water -> Kettle
		""";

	private const string Pets = """
		pie title Pets adopted by volunteers
		  "Dogs" : 386
		  "Cats" : 85
		  "Rats" : 15
		""";

	private const string Sankey = """
		sankey
		Coal,Electricity,40
		Gas,Electricity,30
		Electricity,Homes,50
		Electricity,Industry,20
		Gas,Industry,10
		""";

	[VerifyTest]
	public void AutoOnAPieCaptionsItsStepWithTheBiggestSlice()
	{
		var animation = Animate("auto", Pets);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-4 Dogs");
		Steps(Animate("point", Pets), "0-4 Dogs");
	}

	[VerifyTest]
	public void AFlowAlongARouteCaptionsItsStepWithTheRoutesEnds()
	{
		var animation = Animate("preset: flow\npath: Balancer -> API 1 -> Orders DB", Orders);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1 Balancer → Orders DB");
	}

	[VerifyTest]
	public void AutoOnAWardleyMapCaptionsItsFlowWithTheLongestChainsEnds()
	{
		var animation = Animate("auto", Tea);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1 Business → Kettle");
	}

	[VerifyTest]
	public void AFlowOfEveryLinkCaptionsItsStepWithTheTitleOrStepOne()
	{
		var titled = Mermaid.Default.Parse("---\ntitle: Order traffic\nanimation: flow\n---\n" + Orders + "\n").Animation!;

		titled.Problems.Should().BeEmpty($"{string.Join('\n', titled.Problems)}");
		Steps(titled, "0-1 Order traffic");
		Steps(Animate("flow", Orders), "0-1 Step 1");
	}

	[VerifyTest]
	[Row("highlights:\n  - node: [API 1, API 2]", "0-4 API 1, API 2")]
	[Row("highlights:\n  - path: Client -> Balancer -> API 1", "0-4 Client → API 1")]
	[Row("highlights:\n  - flow: Balancer -> API 2 -> Orders DB\n    as: ok", "0-4 Balancer → Orders DB")]
	[Row("highlights:\n  - flow: [API1-->DB, Client-->Balancer]", "0-4 API 1 → Balancer")]
	[Row("highlights:\n  - node: Client\n  - path: API 1 -> Orders DB", "0-4 Client")]
	[Row("duration: 6s\nhighlights:\n  - node: Balancer", "0-6 Balancer")]
	public void HighlightsAloneCaptionTheirStepWithWhatTheFirstShows(string block, string step)
	{
		var animation = Animate(block, Orders);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, step);
	}

	[VerifyTest]
	public void AHighlightThatLightsNothingLeavesTheCaptionToTheNext()
	{
		var animation = Animate("highlights:\n  - node: Nowhere\n  - node: API 2", Orders);

		animation.Problems.Should().HaveCount(1);
		Steps(animation, "0-4 API 2");
	}

	[VerifyTest]
	public void TheBiggestFlowsOfASankeyCaptionTheirStepWithTheirEnds()
	{
		var animation = Animate("point", Sankey);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-4 Electricity → Homes");
		Steps(Animate("auto", Sankey), "0-1 Step 1");
	}

	[VerifyTest]
	public void TheBlocksOwnMarksAndTheStepsOfABlockKeepTheirLabels()
	{
		var marked = Animate("highlights:\n  - node: Client\nmarks:\n  - at: 4s\n    label: Look here", Orders);
		marked.Problems.Should().BeEmpty($"{string.Join('\n', marked.Problems)}");
		Steps(marked, "0-4 Look here");

		var stepped = Animate("steps:\n  - show: Balancer\n    label: The balancer\nhighlights:\n  - node: Client", Orders);
		stepped.Problems.Should().BeEmpty($"{string.Join('\n', stepped.Problems)}");
		Steps(stepped, "0-1 The balancer");

		var flowing = Animate("preset: flow\npath: Client -> Balancer\nmarks:\n  - at: 1s\n    label: Traffic", Orders);
		flowing.Problems.Should().BeEmpty($"{string.Join('\n', flowing.Problems)}");
		Steps(flowing, "0-1 Traffic");
	}

	[VerifyTest]
	public void TheExpansionWritesTheCaptionAsAMarkThatReadsBackTheSame()
	{
		foreach (var (block, body) in new[] { ("auto", Pets), ("highlights:\n  - flow: Client -> Balancer -> API 1", Orders), ("preset: flow\npath: Balancer -> API 1 -> Orders DB", Orders) })
		{
			var source = Source(block, body);
			var expanded = Mermaid.Default.ExpandAnimation(source);
			var before = Mermaid.Default.Parse(source).Animation!;
			var after = Mermaid.Default.Parse(expanded).Animation!;

			after.Problems.Should().BeEmpty($"{expanded}\n{string.Join('\n', after.Problems)}");
			before.Steps.Should().Equal(after.Steps, $"{expanded}");
			Lines(before).Should().Equal(Lines(after), $"{expanded}");
			before.Hold.Should().Be(after.Hold, $"{expanded}");
		}
	}
}
