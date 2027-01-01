using System.Text.Json.Nodes;
using System.Xml.Linq;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The stylesheet output of an animated diagram, as docs/animation.md designs it: scoped keyframes per element and
/// property, the paused and autoplay forms, the reduced-motion rule and the <c>metadata</c> element.
/// </summary>
public class AnimationStylesheetTests
{
	private const string Steps = """
		---
		config:
		  layout: dagre
		animation:
		  steps:
		    - show: [A]
		    - show: [B, e1]
		      travel: e1
		---
		flowchart LR
		  A e1@--> B
		""";

	// A step with a blank label up to the mark at 1 s, and the step "Step 2" after it.
	private const string Marked = """
		---
		config:
		  layout: dagre
		animation:
		  duration: 4s
		  tracks:
		    - target: A
		      opacity:
		        - { at: 0s, value: 0 }
		        - { at: 0.5s, value: 1 }
		  marks:
		    - { at: 1s, label: " " }
		---
		flowchart LR
		  A e1@--> B
		""";

	private const string Still = """
		---
		config:
		  layout: dagre
		---
		flowchart LR
		  A e1@--> B
		""";

	private static string Render(string source, AnimationOptions? animation = null, SvgOutput? output = null, string? look = null) =>
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { SvgId = "login", Animation = animation, Output = output ?? SvgOutput.Stylesheet, Look = look }));

	private static XElement Root(string svg) => XDocument.Parse(svg).Root!;

	private static string Style(string svg) => Root(svg).Elements().Single(e => e.Name.LocalName == "style").Value;

	private static JsonNode Metadata(string svg) =>
		JsonNode.Parse(Root(svg).Elements().Single(e => e.Name.LocalName == "metadata" && (string?)e.Attribute("class") == "stm-animation").Value)!;

	[VerifyTest]
	[Row("request-flow")]
	[Row("request-sequence")]
	public void TheMetadataOfAFixtureHoldsItsStepsAndTheManifestsMembers(string name)
	{
		var metadata = Metadata(Render(AnimationBasicTests.Fixture(name + ".mmd")));
		var steps = JsonNode.Parse(AnimationBasicTests.Fixture(name + ".steps.json"));
		var manifest = JsonNode.Parse(AnimationBasicTests.Fixture(name + ".manifest.json"))!;

		JsonNode.DeepEquals(metadata["steps"], steps).Should().BeTrue($"{metadata["steps"]!.ToJsonString()}");
		foreach (var member in new[] { "version", "duration", "autoplay", "loop", "hold", "intro", "names" })
		{
			JsonNode.DeepEquals(metadata[member], manifest[member]).Should().BeTrue($"{member}: {metadata[member]?.ToJsonString()}");
		}

		metadata.AsObject().Count.Should().Be(8);
	}

	[VerifyTest]
	public void TheMetadataFollowsTheStyleAsAChildOfTheRoot()
	{
		var names = Root(Render(Steps)).Elements().Select(e => e.Name.LocalName).ToList();

		names.IndexOf("metadata").Should().Be(names.IndexOf("style") + 1);
	}

	[VerifyTest]
	public void WithoutAutoplayEveryAnimationIsPausedAtTheEndOfOneCycle()
	{
		var animation = new AnimationOptions { Autoplay = false };
		var svg = Render(Steps, animation);
		var rules = AnimatedRules(Style(svg));

		rules.Count.Should().BeGreaterThanOrEqualTo(4);
		foreach (var rule in rules)
		{
			rule.Should().Contain("animation-duration:2s;animation-timing-function:linear;animation-delay:-2s;animation-iteration-count:1;animation-fill-mode:both;animation-play-state:paused;", rule);
		}

		Metadata(svg)["autoplay"]!.GetValue<bool>().Should().BeFalse();
	}

	[VerifyTest]
	public void ByDefaultEveryAnimationPlaysTheCycleOnceOnLoad()
	{
		var svg = Render(Steps);
		var rules = AnimatedRules(Style(svg));

		rules.Count.Should().BeGreaterThanOrEqualTo(4);
		foreach (var rule in rules)
		{
			rule.Should().Contain("animation-duration:2s;animation-timing-function:linear;animation-delay:0s;animation-iteration-count:1;animation-fill-mode:both;animation-play-state:running;", rule);
		}

		Metadata(svg)["autoplay"]!.GetValue<bool>().Should().BeTrue();
	}

	[VerifyTest]
	public void TheMetadataCarriesTheLoopItsHoldAndItsIntroForAHost()
	{
		var metadata = Metadata(Render(Steps));
		var once = Metadata(Render(Steps.Replace("animation:\n", "animation:\n  loop: false\n", StringComparison.Ordinal)));

		metadata["loop"]!.GetValue<bool>().Should().BeTrue();
		metadata["hold"]!.GetValue<double>().Should().Be(1);
		metadata["intro"]!.GetValue<double>().Should().Be(1);
		once["loop"]!.GetValue<bool>().Should().BeFalse();
		once["intro"]!.GetValue<double>().Should().Be(1);
	}

	[VerifyTest]
	[Row(true)]
	[Row(false)]
	public void ReducedMotionKeepsTheAnimationsPausedAtTheFinalStateAndHidesTheDots(bool autoplay)
	{
		var style = Style(Render(Steps, new AnimationOptions { Autoplay = autoplay }));

		style.Should().Contain("@media (prefers-reduced-motion: reduce){#login .stm-anim{animation-delay:-2s!important;animation-play-state:paused!important;}#login .stm-anim-dot{display:none;}}");
	}

	[VerifyTest]
	[Row(true)]
	[Row(false)]
	public void APrintedPageShowsTheFrameAtTheLastStepsEnd(bool autoplay)
	{
		var style = Style(Render(Steps, new AnimationOptions { Autoplay = autoplay }));

		style.Should().EndWith("@media print{#login .stm-anim{animation-delay:-2s!important;animation-play-state:paused!important;}#login .stm-anim-dot{display:none;}}");
	}

	/// <summary>A dash animates the edge's path inside its group, which does not carry the class <c>stm-anim</c>.</summary>
	[VerifyTest]
	public void ReducedMotionAndPrintAlsoPauseTheShapesAPaintTrackAnimates()
	{
		var style = Style(Render("---\nconfig:\n  layout: dagre\nanimation:\n  steps:\n    - flow: [e1]\n---\nflowchart LR\n  A e1@--> B\n"));

		style.Should().Contain("#login .stm-anim-0>[data-edge]{animation-name:", style);
		style.Should().Contain("@media (prefers-reduced-motion: reduce){#login .stm-anim,#login .stm-anim-0>[data-edge]{animation-delay:", style);
		style.Should().Contain("@media print{#login .stm-anim,#login .stm-anim-0>[data-edge]{animation-delay:", style);
	}

	[VerifyTest]
	public void TheDescriptionHoldsTheStepLabelsInOrderAfterTheAuthorsDescription()
	{
		var root = Root(Render(Steps.Replace("flowchart LR\n", "flowchart LR\n  accDescr: A request from A to B\n", StringComparison.Ordinal)));
		var desc = root.Elements().Single(e => e.Name.LocalName == "desc");

		((string?)root.Attribute("aria-describedby")).Should().Be("chart-desc-login");
		((string?)desc.Attribute("id")).Should().Be("chart-desc-login");
		desc.Value.Should().Be("A request from A to B\n1. A\n2. B", desc.Value);
	}

	[VerifyTest]
	public void WithoutTheAuthorsDescriptionTheDescriptionIsTheSteps()
	{
		var svg = Render(AnimationBasicTests.Fixture("request-flow.mmd"));
		var root = Root(svg);
		var desc = root.Elements().Single(e => e.Name.LocalName == "desc");
		var labels = Metadata(svg)["steps"]!.AsArray().Select((s, i) => $"{i + 1}. {s!["label"]!.GetValue<string>()}");

		var expected = string.Join('\n', labels);

		((string?)root.Attribute("aria-describedby")).Should().Be("chart-desc-login");
		desc.Value.Should().Be(expected, desc.Value);
	}

	[VerifyTest]
	public void AStepWithABlankLabelHasNoLineInTheDescription()
	{
		var desc = Root(Render(Marked)).Elements().Single(e => e.Name.LocalName == "desc");

		desc.Value.Should().Be("2. Step 2", desc.Value);
	}

	[VerifyTest]
	public void ADisabledAnimationLeavesTheDescriptionToTheAuthor()
	{
		var source = Steps.Replace("flowchart LR\n", "flowchart LR\n  accDescr: A request from A to B\n", StringComparison.Ordinal);
		var desc = Root(Render(source, new AnimationOptions { Enabled = false })).Elements().Single(e => e.Name.LocalName == "desc");

		desc.Value.Should().Be("A request from A to B", desc.Value);
	}

	[VerifyTest]
	[Row("request-flow")]
	[Row("request-sequence")]
	public void TheTravelDotsAndHighlightsAreHiddenFromTheAccessibilityTree(string name)
	{
		var marks = Root(Render(AnimationBasicTests.Fixture(name + ".mmd"))).Descendants()
			.Where(e => ((string?)e.Attribute("class"))?.Split(' ') is { } classes && (classes.Contains("stm-anim-dot") || classes.Contains("stm-anim-trail")))
			.ToList();

		marks.Count.Should().BeGreaterThan(0);
		marks.TrueForAll(e => (string?)e.Attribute("aria-hidden") == "true").Should().BeTrue();
	}

	[VerifyTest]
	public void EachAnimatedElementGetsAClassAndScopedKeyframes()
	{
		var svg = Render(Steps);
		var style = Style(svg);

		svg.Should().Contain("<g class=\"stm-anim stm-anim-0\"><g class=\"node default\" id=\"login-flowchart-A-0\"");
		svg.Should().Contain("<g class=\"stm-anim stm-anim-1\"><g class=\"node default\" id=\"login-flowchart-B-1\"");
		svg.Should().Contain("<g class=\"stm-anim stm-anim-2\"><path d=\"");
		style.Should().Contain("@keyframes login-stm-anim-0{0%{opacity:0;animation-timing-function:cubic-bezier(0,0,0.58,1);}24.999999%{opacity:1;}100%{opacity:1;}}");
		style.Should().Contain("#login .stm-anim-0{animation-name:login-stm-anim-0;");
		var names = style.Split("@keyframes ").Skip(1).Select(k => k[..k.IndexOf('{', StringComparison.Ordinal)]).ToList();
		names.Count(n => n.StartsWith("login-stm-anim-", StringComparison.Ordinal)).Should().Be(names.Count - 2, $"{string.Join(", ", names)}");
	}

	[VerifyTest]
	public void ATravelsDotRunsAlongItsEdgesPathAndShowsOnlyWhileItMoves()
	{
		var svg = Render(Steps);
		var style = Style(svg);
		var path = Root(svg).Descendants().Single(e => (string?)e.Attribute("data-id") == "e1" && e.Name.LocalName == "path");
		var d = (string)path.Attribute("d")!;

		style.Should().Contain($"#login .stm-anim-2-dot-0{{offset-path:path(\"{d}\");animation-name:");
		style.Should().Contain("{0%{offset-distance:0%;animation-timing-function:linear;}49.999999%{offset-distance:0%;animation-timing-function:linear;}100%{offset-distance:100%;}}");
		style.Should().Contain("{0%{visibility:hidden;animation-timing-function:step-end;}50.049999%{visibility:visible;animation-timing-function:step-end;}100%{visibility:hidden;}}");
		var group = path.Parent!;
		var marks = group.Elements().Skip(1).Select(e => ((string)e.Attribute("class")!, e.Name.LocalName)).ToList();
		((string?)group.Attribute("class")).Should().Be("stm-anim stm-anim-2");
		marks.Should().Equal(new[] { ("stm-anim stm-anim-trail stm-anim-2-trail-0", "path"), ("stm-anim stm-anim-dot stm-anim-2-dot-0", "circle") }, $"{string.Join(", ", marks)}");
	}

	/// <summary>
	/// The request flow's fifth travel ends at 4.8 s of 6 s, where Chromium's progress is 4.8 / 6, 0.7999999999999999, so
	/// its dot must hide a millionth before 80% to be gone at the step's end.
	/// </summary>
	[VerifyTest]
	public void AKeyIsAMillionthBeforeItsTimeSoASeekToItReachesIt()
	{
		var style = Style(Render(AnimationBasicTests.Fixture("request-flow.mmd")));

		(4.8 / 6).Should().BeLessThan(0.8);
		style.Should().Contain("66.683333%{visibility:visible;animation-timing-function:step-end;}79.999999%{visibility:hidden;}100%{visibility:hidden;}}", style);
		style.Should().NotContain("}80%{", style);
	}

	[VerifyTest]
	public void AReplyRunsItsDotFromThePathsEndAndDrawsItsHighlightFromThere()
	{
		var style = Style(Render("---\nconfig:\n  layout: dagre\nanimation:\n  steps:\n    - travel: B -> A\n---\nflowchart LR\n  A e1@--> B\n"));

		style.Should().Contain("{0%{offset-distance:100%;animation-timing-function:linear;}100%{offset-distance:0%;}}", style);
		style.Should().Contain("{0%{stroke-dashoffset:-1;animation-timing-function:linear;}100%{stroke-dashoffset:0;}}", style);
	}

	[VerifyTest]
	public void AHighlightThatLastsToTheEndOfTheCycleIsInTheFinalFrame()
	{
		var style = Style(Render(Steps));

		style.Should().Contain("{0%{visibility:hidden;animation-timing-function:step-end;}50.049999%{visibility:visible;}100%{visibility:visible;}}");
		style.Should().Contain("{0%{stroke-dashoffset:1;animation-timing-function:linear;}49.999999%{stroke-dashoffset:1;animation-timing-function:linear;}100%{stroke-dashoffset:0;}}");
	}

	[VerifyTest]
	public void TheAttributeOutputOfAnAnimatedDiagramIsTheStillDiagramsOutput() =>
		Render(Steps, output: SvgOutput.Attributes).Should().Be(Render(Still, output: SvgOutput.Attributes));

	[VerifyTest]
	public void ADisabledAnimationWritesTheStillDiagram()
	{
		var disabled = new AnimationOptions { Enabled = false };
		Render(Steps, disabled).Should().Be(Render(Still));
	}

	[VerifyTest]
	public void ADiagramWithoutABlockHasNoAnimation()
	{
		var svg = Render(Still);

		svg.Should().NotContain("stm-anim");
		svg.Should().NotContain("<metadata");
	}

	[VerifyTest]
	public void AParticipantScalesInItsOwnGroupAndItsLifelineOnlyFades()
	{
		const string source = """
			---
			animation:
			  steps:
			    - show: [Bob]
			    - highlight: Alice
			---
			sequenceDiagram
			  Alice->>Bob: Hi
			""";
		var svg = Render(source, look: "mermaid");
		var style = Style(svg);
		var root = Root(svg);
		string? Wrapper(Func<XElement, bool> part) => (string?)root.Descendants().Single(part).Parent!.Attribute("class");

		style.Should().Contain("#login .stm-anim-0{transform-box:fill-box;transform-origin:50% 50%;animation-name:login-stm-anim-0;");
		style.Should().Contain("@keyframes login-stm-anim-0{0%{scale:1;animation-timing-function:linear;}49.999999%{scale:1;animation-timing-function:cubic-bezier(0,0,0.58,1);}62.499999%{scale:1.12;");
		style.Should().Contain("#login .stm-anim-1{animation-name:login-stm-anim-1;");
		style.Should().Contain("#login .stm-anim-1-fade{animation-name:login-stm-anim-1;");
		style.Should().NotContain("#login .stm-anim-0-fade");
		Wrapper(e => (string?)e.Attribute("data-et") == "life-line" && (string?)e.Attribute("data-id") == "Bob").Should().Be("stm-anim stm-anim-1-fade");
		Wrapper(e => (string?)e.Attribute("data-et") == "participant" && (string?)e.Attribute("data-id") == "Alice").Should().Be("stm-anim stm-anim-0");
		Wrapper(e => (string?)e.Attribute("data-et") == "life-line" && (string?)e.Attribute("data-id") == "Alice").Should().BeNull();
	}

	[VerifyTest]
	public void AMessageIsOneGroupWithItsTravel()
	{
		var svg = Render(AnimationBasicTests.Fixture("request-sequence.mmd"), look: "mermaid");
		var line = Root(svg).Descendants().Single(e => (string?)e.Attribute("data-et") == "message" && (string?)e.Attribute("data-from") == "Client");
		var parts = line.Parent!.Elements().Select(e => e.Name.LocalName).ToList();

		((string?)line.Parent!.Attribute("class")).Should().Be("stm-anim stm-anim-0");
		parts.Should().Equal(new[] { "text", "line", "path", "circle" }, $"{string.Join(", ", parts)}");
		Style(svg).Should().Contain($"#login .stm-anim-0-dot-0{{offset-path:path(\"M{line.Attribute("x1")!.Value},{line.Attribute("y1")!.Value}L{line.Attribute("x2")!.Value},{line.Attribute("y1")!.Value}\");");
	}

	[VerifyTest]
	public void APaintTrackReachesTheShapesAndInheritReturnsToTheThemesPaint()
	{
		const string source = """
			---
			animation:
			  tracks:
			    - target: A
			      stroke:
			        - { at: 0s, value: "#dd3333" }
			        - { at: 1s, value: inherit }
			    - target: A
			      translate:
			        - { at: 0s, value: [0, 0] }
			        - { at: 2s, value: [10, -4.5] }
			---
			flowchart LR
			  A --> B
			""";
		var style = Style(Render(source));
		var border = Mermaid.Default.ResolveStyles(Mermaid.Default.Parse(source)).Config.ThemeVariables!["nodeBorder"]!.String;

		style.Should().Contain($"{{0%{{stroke:#dd3333;animation-timing-function:linear;}}49.999999%{{stroke:{border};}}100%{{stroke:{border};}}}}");
		style.Should().Contain("{0%{translate:0px 0px;animation-timing-function:linear;}100%{translate:10px -4.5px;}}");
		style.Should().Contain("#login .stm-anim-0>g:not(.stm-shadow):not(.stm-glow)>:not(.label),#login .stm-anim-0>g:not(.stm-shadow):not(.stm-glow)>:not(.label) *{animation-name:");
	}

	[VerifyTest]
	public void ANodesShadowOrGlowIsInItsNodesGroupUnderTheNode()
	{
		var (a, b, glow, shadow) = Effects(Steps + "\n  class A active");

		((string?)a.Parent!.Attribute("class")).Should().Be("stm-anim stm-anim-0");
		((string?)b.Parent!.Attribute("class")).Should().Be("stm-anim stm-anim-1");
		glow.Parent.Should().BeSameAs(a.Parent);
		shadow.Parent.Should().BeSameAs(b.Parent);
		glow.IsBefore(a).Should().BeTrue();
		shadow.IsBefore(b).Should().BeTrue();

		// A paint track's selectors reach the node's shapes and not its shadow's.
		var painted = SvgDocuments.Checked(Mermaid.Default.RenderSvg(
			"---\nanimation:\n  tracks:\n    - target: A\n      fill:\n        - { at: 0s, value: \"#dd3333\" }\n        - { at: 1s, value: inherit }\n---\nflowchart LR\n  A --> B\n",
			new RenderOptions { SvgId = "login", Look = "midnight" }));
		var wrappers = Root(painted).Descendants().Where(e => (string?)e.Attribute("class") == "stm-shadow").Select(e => (string?)e.Parent!.Attribute("class")).ToList();
		Style(painted).Should().Contain("#login .stm-anim-0>g:not(.stm-shadow):not(.stm-glow)>:not(.label)");
		wrappers.Should().Equal(["stm-anim stm-anim-0", "nodes"], $"{string.Join(", ", wrappers)}");
	}

	[VerifyTest]
	public void WhereAShadowWouldCoverAnEarlierNodeEachShadowIsInAGroupOfItsNodesClassesBeforeEveryNode()
	{
		// Nodes 2 apart, which neon's glow and shadow reach past.
		var source = Steps.Replace("layout: dagre\n", "layout: dagre\n  flowchart:\n    nodeSpacing: 2\n    rankSpacing: 2\n", StringComparison.Ordinal) + "\n  class A active";
		var (a, b, glow, shadow) = Effects(source);

		((string?)glow.Parent!.Attribute("class")).Should().Be("stm-anim stm-anim-0");
		((string?)shadow.Parent!.Attribute("class")).Should().Be("stm-anim stm-anim-1");
		((string?)glow.Parent!.Parent!.Attribute("class")).Should().Be("stm-shadows");
		glow.IsBefore(a).Should().BeTrue();
		shadow.IsBefore(a).Should().BeTrue();
		b.Parent!.Parent.Should().BeSameAs(a.Parent!.Parent);

		// Each group starts with an unpainted rect centred on its node, so a scale moves the shadow with the node.
		foreach (var (node, effect) in new[] { (a, glow), (b, shadow) })
		{
			var rect = effect.Parent!.Elements().First();
			var at = ((string)node.Attribute("transform")!)["translate(".Length..^1].Split(", ").Select(v => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
			double Value(string name) => double.Parse((string)rect.Attribute(name)!, System.Globalization.CultureInfo.InvariantCulture);
			rect.Name.LocalName.Should().Be("rect");
			((string?)rect.Attribute("fill")).Should().Be("none");
			((string?)rect.Attribute("stroke")).Should().Be("none");
			Math.Abs(Value("x") + (Value("width") / 2) - at[0]).Should().BeLessThan(0.01);
			Math.Abs(Value("y") + (Value("height") / 2) - at[1]).Should().BeLessThan(0.01);
		}
	}

	// The g of nodes A and B, and the groups of A's glow and B's shadow, in neon.
	private static (XElement A, XElement B, XElement Glow, XElement Shadow) Effects(string source)
	{
		var root = Root(SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { SvgId = "login", Look = "neon" })));
		XElement Node(string id) => root.Descendants().Single(e => (string?)e.Attribute("data-id") == id && e.Name.LocalName == "g");
		XElement Effect(string name) => root.Descendants().Single(e => (string?)e.Attribute("class") == name);
		return (Node("A"), Node("B"), Effect("stm-glow"), Effect("stm-shadow"));
	}

	[VerifyTest]
	public void InALookWithAShadowTheStillOfAnAnimatedDiagramIsTheStillDiagram()
	{
		foreach (var look in new[] { "lift", "neon" })
		{
			string Draw(string source, AnimationOptions? animation, SvgOutput output) =>
				SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { SvgId = "login", Look = look, Animation = animation, Output = output }));
			var steps = Steps + "\n  class A active";
			var still = Still + "\n  class A active";

			Draw(steps, new AnimationOptions { Enabled = false }, SvgOutput.Stylesheet).Should().Be(Draw(still, null, SvgOutput.Stylesheet), look);
			Draw(steps, null, SvgOutput.Attributes).Should().Be(Draw(still, null, SvgOutput.Attributes), look);
		}
	}

	[VerifyTest]
	[Row("animation-name", "login-stm-anim-0,login-stm-anim-12", true)]
	[Row("animation-name", "dash", false)]
	[Row("animation-name", "login-stm-anim-", false)]
	[Row("animation-delay", "-6s", true)]
	[Row("animation-duration", "-6s", false)]
	[Row("animation-duration", "1e3s", false)]
	[Row("animation-timing-function", "cubic-bezier(0,0,0.58,1)", true)]
	[Row("animation-timing-function", "cubic-bezier(0,0,1)", false)]
	[Row("animation-timing-function", "steps(4)", false)]
	[Row("offset-path", "path(\"M1,2L3.5,-4C1 2 3 4 5 6Z\")", true)]
	[Row("offset-path", "path(\"M1,2\");background:url(x)", false)]
	[Row("offset-path", "url(#a)", false)]
	[Row("offset-distance", "12.5%", true)]
	[Row("offset-distance", "12px", false)]
	[Row("translate", "1px -2.5px", true)]
	[Row("translate", "1px", false)]
	[Row("scale", "1.12", true)]
	[Row("scale", "calc(1)", false)]
	[Row("transform-origin", "50% 50%", true)]
	[Row("animation-play-state", "paused", true)]
	[Row("opacity", "0", false)]
	public void AnAnimationDeclarationTakesOnlyItsGrammar(string property, string value, bool allowed) =>
		(CssDeclaration.Animated(property, value) is not null).Should().Be(allowed);

	[VerifyTest]
	[Row("animation-name: login-stm-anim-0")]
	[Row("offset-path: path(\"M0,0\")")]
	[Row("offset-distance: 50%")]
	[Row("animation-play-state: running")]
	[Row("scale: 2")]
	[Row("translate: 1px 2px")]
	public void TheSourceCannotGiveAnAnimationDeclaration(string declaration)
	{
		CssDeclaration.FromSource(declaration, important: false).Should().BeNull();
		var colon = declaration.IndexOf(':', StringComparison.Ordinal);
		CssDeclaration.FromTheme(declaration[..colon], declaration[(colon + 1)..]).Should().BeNull();
	}

	[VerifyTest]
	public void TheSanitizerKeepsOnlyKeyframeNamesOfTheSvgsOwnId()
	{
		CssDeclaration.IsAllowedText("animation-name:login-stm-anim-0", "login").Should().BeTrue();
		CssDeclaration.IsAllowedText("animation-name:other-stm-anim-0", "login").Should().BeFalse();
		CssDeclaration.IsAllowedText("animation-name:dash", "login").Should().BeFalse();
	}

	[VerifyTest]
	public void TheSanitizerKeepsTheMetadatasTextAndDropsItsElements()
	{
		const string svg = """<svg xmlns="http://www.w3.org/2000/svg"><metadata class="stm-animation">{"a":1}<rect width="1"/></metadata></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.Svg.Should().Contain("<metadata class=\"stm-animation\">{\"a\":1}</metadata>", result.Svg);
		result.Violations.Should().HaveCount(1);
	}

	// The style rules that start animations, without the reduced-motion rule.
	private static List<string> AnimatedRules(string style)
	{
		var media = style.IndexOf("@media", StringComparison.Ordinal);
		return [.. style[..media].Split('}').Where(r => r.Contains("animation-name:", StringComparison.Ordinal))];
	}
}
