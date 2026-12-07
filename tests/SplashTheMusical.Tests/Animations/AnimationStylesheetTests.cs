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

	private static string Render(string source, AnimationOptions? animation = null, SvgOutput? output = null) =>
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { SvgId = "login", Animation = animation, Output = output ?? SvgOutput.Stylesheet }));

	private static XElement Root(string svg) => XDocument.Parse(svg).Root!;

	private static string Style(string svg) => Root(svg).Elements().Single(e => e.Name.LocalName == "style").Value;

	private static JsonNode Metadata(string svg) =>
		JsonNode.Parse(Root(svg).Elements().Single(e => e.Name.LocalName == "metadata" && (string?)e.Attribute("class") == "stm-animation").Value)!;

	[Test]
	[Arguments("request-flow")]
	[Arguments("request-sequence")]
	public void TheMetadataOfAFixtureHoldsItsStepsAndTheManifestsMembers(string name)
	{
		var metadata = Metadata(Render(AnimationBasicTests.Fixture(name + ".mmd")));
		var steps = JsonNode.Parse(AnimationBasicTests.Fixture(name + ".steps.json"));
		var manifest = JsonNode.Parse(AnimationBasicTests.Fixture(name + ".manifest.json"))!;

		Verify(() => JsonNode.DeepEquals(metadata["steps"], steps), $"{metadata["steps"]!.ToJsonString()}");
		foreach (var member in new[] { "version", "duration", "autoplay", "loop", "hold", "intro", "names" })
		{
			Verify(() => JsonNode.DeepEquals(metadata[member], manifest[member]), $"{member}: {metadata[member]?.ToJsonString()}");
		}

		Verify(() => metadata.AsObject().Count == 8);
	}

	[Test]
	public void TheMetadataFollowsTheStyleAsAChildOfTheRoot()
	{
		var names = Root(Render(Steps)).Elements().Select(e => e.Name.LocalName).ToList();

		Verify(() => names.IndexOf("metadata") == names.IndexOf("style") + 1);
	}

	[Test]
	public void WithoutAutoplayEveryAnimationIsPausedAtTheEndOfOneCycle()
	{
		var animation = new AnimationOptions { Autoplay = false };
		var svg = Render(Steps, animation);
		var rules = AnimatedRules(Style(svg));

		Verify(() => rules.Count >= 4);
		foreach (var rule in rules)
		{
			Verify(
				() => rule.Contains("animation-duration:2s;animation-timing-function:linear;animation-delay:-2s;animation-iteration-count:1;animation-fill-mode:both;animation-play-state:paused;", StringComparison.Ordinal),
				rule);
		}

		Verify(() => !Metadata(svg)["autoplay"]!.GetValue<bool>());
	}

	[Test]
	public void ByDefaultEveryAnimationPlaysTheCycleOnceOnLoad()
	{
		var svg = Render(Steps);
		var rules = AnimatedRules(Style(svg));

		Verify(() => rules.Count >= 4);
		foreach (var rule in rules)
		{
			Verify(
				() => rule.Contains("animation-duration:2s;animation-timing-function:linear;animation-delay:0s;animation-iteration-count:1;animation-fill-mode:both;animation-play-state:running;", StringComparison.Ordinal),
				rule);
		}

		Verify(() => Metadata(svg)["autoplay"]!.GetValue<bool>());
	}

	[Test]
	public void TheMetadataCarriesTheLoopItsHoldAndItsIntroForAHost()
	{
		var metadata = Metadata(Render(Steps));
		var once = Metadata(Render(Steps.Replace("animation:\n", "animation:\n  loop: false\n", StringComparison.Ordinal)));

		Verify(() => metadata["loop"]!.GetValue<bool>() && metadata["hold"]!.GetValue<double>() == 1 && metadata["intro"]!.GetValue<double>() == 1);
		Verify(() => !once["loop"]!.GetValue<bool>() && once["intro"]!.GetValue<double>() == 1);
	}

	[Test]
	[Arguments(true)]
	[Arguments(false)]
	public void ReducedMotionKeepsTheAnimationsPausedAtTheFinalStateAndHidesTheDots(bool autoplay)
	{
		var style = Style(Render(Steps, new AnimationOptions { Autoplay = autoplay }));

		Verify(style.Contains(
			"@media (prefers-reduced-motion: reduce){#login .stm-anim{animation-delay:-2s!important;animation-play-state:paused!important;}#login .stm-anim-dot{display:none;}}",
			StringComparison.Ordinal));
	}

	[Test]
	[Arguments(true)]
	[Arguments(false)]
	public void APrintedPageShowsTheFrameAtTheLastStepsEnd(bool autoplay)
	{
		var style = Style(Render(Steps, new AnimationOptions { Autoplay = autoplay }));

		Verify(style.EndsWith(
			"@media print{#login .stm-anim{animation-delay:-2s!important;animation-play-state:paused!important;}#login .stm-anim-dot{display:none;}}",
			StringComparison.Ordinal));
	}

	/// <summary>A dash animates the edge's path inside its group, which does not carry the class <c>stm-anim</c>.</summary>
	[Test]
	public void ReducedMotionAndPrintAlsoPauseTheShapesAPaintTrackAnimates()
	{
		var style = Style(Render("---\nconfig:\n  layout: dagre\nanimation:\n  steps:\n    - flow: [e1]\n---\nflowchart LR\n  A e1@--> B\n"));

		Verify(style.Contains("#login .stm-anim-0>[data-edge]{animation-name:", StringComparison.Ordinal), style);
		Verify(style.Contains("@media (prefers-reduced-motion: reduce){#login .stm-anim,#login .stm-anim-0>[data-edge]{animation-delay:", StringComparison.Ordinal), style);
		Verify(style.Contains("@media print{#login .stm-anim,#login .stm-anim-0>[data-edge]{animation-delay:", StringComparison.Ordinal), style);
	}

	[Test]
	public void TheDescriptionHoldsTheStepLabelsInOrderAfterTheAuthorsDescription()
	{
		var root = Root(Render(Steps.Replace("flowchart LR\n", "flowchart LR\n  accDescr: A request from A to B\n", StringComparison.Ordinal)));
		var desc = root.Elements().Single(e => e.Name.LocalName == "desc");

		Verify(() => (string?)root.Attribute("aria-describedby") == "chart-desc-login" && (string?)desc.Attribute("id") == "chart-desc-login");
		Verify(() => desc.Value == "A request from A to B\n1. A\n2. B", desc.Value);
	}

	[Test]
	public void WithoutTheAuthorsDescriptionTheDescriptionIsTheSteps()
	{
		var svg = Render(AnimationBasicTests.Fixture("request-flow.mmd"));
		var root = Root(svg);
		var desc = root.Elements().Single(e => e.Name.LocalName == "desc");
		var labels = Metadata(svg)["steps"]!.AsArray().Select((s, i) => $"{i + 1}. {s!["label"]!.GetValue<string>()}");

		var expected = string.Join('\n', labels);

		Verify(() => (string?)root.Attribute("aria-describedby") == "chart-desc-login");
		Verify(() => desc.Value == expected, desc.Value);
	}

	[Test]
	public void AStepWithABlankLabelHasNoLineInTheDescription()
	{
		var desc = Root(Render(Marked)).Elements().Single(e => e.Name.LocalName == "desc");

		Verify(() => desc.Value == "2. Step 2", desc.Value);
	}

	[Test]
	public void ADisabledAnimationLeavesTheDescriptionToTheAuthor()
	{
		var source = Steps.Replace("flowchart LR\n", "flowchart LR\n  accDescr: A request from A to B\n", StringComparison.Ordinal);
		var desc = Root(Render(source, new AnimationOptions { Enabled = false })).Elements().Single(e => e.Name.LocalName == "desc");

		Verify(() => desc.Value == "A request from A to B", desc.Value);
	}

	[Test]
	[Arguments("request-flow")]
	[Arguments("request-sequence")]
	public void TheTravelDotsAndHighlightsAreHiddenFromTheAccessibilityTree(string name)
	{
		var marks = Root(Render(AnimationBasicTests.Fixture(name + ".mmd"))).Descendants()
			.Where(e => ((string?)e.Attribute("class"))?.Split(' ') is { } classes && (classes.Contains("stm-anim-dot") || classes.Contains("stm-anim-trail")))
			.ToList();

		Verify(() => marks.Count > 0);
		Verify(() => marks.TrueForAll(e => (string?)e.Attribute("aria-hidden") == "true"));
	}

	[Test]
	public void EachAnimatedElementGetsAClassAndScopedKeyframes()
	{
		var svg = Render(Steps);
		var style = Style(svg);

		Verify(svg.Contains("<g class=\"stm-anim stm-anim-0\"><g class=\"node default\" id=\"login-flowchart-A-0\"", StringComparison.Ordinal));
		Verify(svg.Contains("<g class=\"stm-anim stm-anim-1\"><g class=\"node default\" id=\"login-flowchart-B-1\"", StringComparison.Ordinal));
		Verify(svg.Contains("<g class=\"stm-anim stm-anim-2\"><path d=\"", StringComparison.Ordinal));
		Verify(style.Contains("@keyframes login-stm-anim-0{0%{opacity:0;animation-timing-function:cubic-bezier(0,0,0.58,1);}24.999999%{opacity:1;}100%{opacity:1;}}", StringComparison.Ordinal));
		Verify(style.Contains("#login .stm-anim-0{animation-name:login-stm-anim-0;", StringComparison.Ordinal));
		var names = style.Split("@keyframes ").Skip(1).Select(k => k[..k.IndexOf('{', StringComparison.Ordinal)]).ToList();
		Verify(() => names.Count(n => n.StartsWith("login-stm-anim-", StringComparison.Ordinal)) == names.Count - 2, $"{string.Join(", ", names)}");
	}

	[Test]
	public void ATravelsDotRunsAlongItsEdgesPathAndShowsOnlyWhileItMoves()
	{
		var svg = Render(Steps);
		var style = Style(svg);
		var path = Root(svg).Descendants().Single(e => (string?)e.Attribute("data-id") == "e1" && e.Name.LocalName == "path");
		var d = (string)path.Attribute("d")!;

		Verify(style.Contains($"#login .stm-anim-2-dot-0{{offset-path:path(\"{d}\");animation-name:", StringComparison.Ordinal));
		Verify(style.Contains("{0%{offset-distance:0%;animation-timing-function:linear;}49.999999%{offset-distance:0%;animation-timing-function:linear;}100%{offset-distance:100%;}}", StringComparison.Ordinal));
		Verify(style.Contains("{0%{opacity:0;animation-timing-function:step-end;}50.049999%{opacity:1;animation-timing-function:step-end;}100%{opacity:0;}}", StringComparison.Ordinal));
		var group = path.Parent!;
		var marks = group.Elements().Skip(1).Select(e => ((string)e.Attribute("class")!, e.Name.LocalName)).ToList();
		Verify(() => (string?)group.Attribute("class") == "stm-anim stm-anim-2");
		Verify(() => marks.SequenceEqual(new[] { ("stm-anim stm-anim-trail stm-anim-2-trail-0", "path"), ("stm-anim stm-anim-dot stm-anim-2-dot-0", "circle") }), $"{string.Join(", ", marks)}");
	}

	/// <summary>
	/// The request flow's fifth travel ends at 4.8 s of 6 s, where Chromium's progress is 4.8 / 6, 0.7999999999999999, so
	/// its dot must hide a millionth before 80% to be gone at the step's end.
	/// </summary>
	[Test]
	public void AKeyIsAMillionthBeforeItsTimeSoASeekToItReachesIt()
	{
		var style = Style(Render(AnimationBasicTests.Fixture("request-flow.mmd")));

		Verify(() => 4.8 / 6 < 0.8);
		Verify(style.Contains("66.683333%{opacity:1;animation-timing-function:step-end;}79.999999%{opacity:0;}100%{opacity:0;}}", StringComparison.Ordinal), style);
		Verify(!style.Contains("}80%{", StringComparison.Ordinal), style);
	}

	[Test]
	public void AReplyRunsItsDotFromThePathsEndAndDrawsItsHighlightFromThere()
	{
		var style = Style(Render("---\nconfig:\n  layout: dagre\nanimation:\n  steps:\n    - travel: B -> A\n---\nflowchart LR\n  A e1@--> B\n"));

		Verify(style.Contains("{0%{offset-distance:100%;animation-timing-function:linear;}100%{offset-distance:0%;}}", StringComparison.Ordinal), style);
		Verify(style.Contains("{0%{stroke-dashoffset:-1;animation-timing-function:linear;}100%{stroke-dashoffset:0;}}", StringComparison.Ordinal), style);
	}

	[Test]
	public void AHighlightThatLastsToTheEndOfTheCycleIsInTheFinalFrame()
	{
		var style = Style(Render(Steps));

		Verify(style.Contains("{0%{opacity:0;animation-timing-function:step-end;}50.049999%{opacity:1;}100%{opacity:1;}}", StringComparison.Ordinal));
		Verify(style.Contains("{0%{stroke-dashoffset:1;animation-timing-function:linear;}49.999999%{stroke-dashoffset:1;animation-timing-function:linear;}100%{stroke-dashoffset:0;}}", StringComparison.Ordinal));
	}

	[Test]
	public void TheAttributeOutputOfAnAnimatedDiagramIsTheStillDiagramsOutput() =>
		Verify(Render(Steps, output: SvgOutput.Attributes) == Render(Still, output: SvgOutput.Attributes));

	[Test]
	public void ADisabledAnimationWritesTheStillDiagram()
	{
		var disabled = new AnimationOptions { Enabled = false };
		Verify(Render(Steps, disabled) == Render(Still));
	}

	[Test]
	public void ADiagramWithoutABlockHasNoAnimation()
	{
		var svg = Render(Still);

		Verify(!svg.Contains("stm-anim", StringComparison.Ordinal));
		Verify(!svg.Contains("<metadata", StringComparison.Ordinal));
	}

	[Test]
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
		var svg = Render(source);
		var style = Style(svg);
		var root = Root(svg);
		string? Wrapper(Func<XElement, bool> part) => (string?)root.Descendants().Single(part).Parent!.Attribute("class");

		Verify(style.Contains("#login .stm-anim-0{transform-box:fill-box;transform-origin:50% 50%;animation-name:login-stm-anim-0;", StringComparison.Ordinal));
		Verify(style.Contains("@keyframes login-stm-anim-0{0%{scale:1;animation-timing-function:linear;}49.999999%{scale:1;animation-timing-function:cubic-bezier(0,0,0.58,1);}62.499999%{scale:1.12;", StringComparison.Ordinal));
		Verify(style.Contains("#login .stm-anim-1{animation-name:login-stm-anim-1;", StringComparison.Ordinal));
		Verify(style.Contains("#login .stm-anim-1-fade{animation-name:login-stm-anim-1;", StringComparison.Ordinal));
		Verify(!style.Contains("#login .stm-anim-0-fade", StringComparison.Ordinal));
		Verify(() => Wrapper(e => (string?)e.Attribute("data-et") == "life-line" && (string?)e.Attribute("data-id") == "Bob") == "stm-anim stm-anim-1-fade");
		Verify(() => Wrapper(e => (string?)e.Attribute("data-et") == "participant" && (string?)e.Attribute("data-id") == "Alice") == "stm-anim stm-anim-0");
		Verify(() => Wrapper(e => (string?)e.Attribute("data-et") == "life-line" && (string?)e.Attribute("data-id") == "Alice") is null);
	}

	[Test]
	public void AMessageIsOneGroupWithItsTravel()
	{
		var svg = Render(AnimationBasicTests.Fixture("request-sequence.mmd"));
		var line = Root(svg).Descendants().Single(e => (string?)e.Attribute("data-et") == "message" && (string?)e.Attribute("data-from") == "Client");
		var parts = line.Parent!.Elements().Select(e => e.Name.LocalName).ToList();

		Verify(() => (string?)line.Parent!.Attribute("class") == "stm-anim stm-anim-0");
		Verify(() => parts.SequenceEqual(new[] { "text", "line", "path", "circle" }), $"{string.Join(", ", parts)}");
		Verify(Style(svg).Contains($"#login .stm-anim-0-dot-0{{offset-path:path(\"M{line.Attribute("x1")!.Value},{line.Attribute("y1")!.Value}L{line.Attribute("x2")!.Value},{line.Attribute("y1")!.Value}\");", StringComparison.Ordinal));
	}

	[Test]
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

		Verify(style.Contains($"{{0%{{stroke:#dd3333;animation-timing-function:linear;}}49.999999%{{stroke:{border};}}100%{{stroke:{border};}}}}", StringComparison.Ordinal));
		Verify(style.Contains("{0%{translate:0px 0px;animation-timing-function:linear;}100%{translate:10px -4.5px;}}", StringComparison.Ordinal));
		Verify(style.Contains("#login .stm-anim-0>g:not(.stm-shadow):not(.stm-glow)>:not(.label),#login .stm-anim-0>g:not(.stm-shadow):not(.stm-glow)>:not(.label) *{animation-name:", StringComparison.Ordinal));
	}

	[Test]
	public void ANodesShadowOrGlowIsInItsNodesGroupUnderTheNode()
	{
		var (a, b, glow, shadow) = Effects(Steps + "\n  class A active");

		Verify(() => (string?)a.Parent!.Attribute("class") == "stm-anim stm-anim-0" && (string?)b.Parent!.Attribute("class") == "stm-anim stm-anim-1");
		Verify(() => glow.Parent == a.Parent && shadow.Parent == b.Parent);
		Verify(() => glow.IsBefore(a) && shadow.IsBefore(b));

		// A paint track's selectors reach the node's shapes and not its shadow's.
		var painted = SvgDocuments.Checked(Mermaid.Default.RenderSvg(
			"---\nanimation:\n  tracks:\n    - target: A\n      fill:\n        - { at: 0s, value: \"#dd3333\" }\n        - { at: 1s, value: inherit }\n---\nflowchart LR\n  A --> B\n",
			new RenderOptions { SvgId = "login", Look = "midnight" }));
		var wrappers = Root(painted).Descendants().Where(e => (string?)e.Attribute("class") == "stm-shadow").Select(e => (string?)e.Parent!.Attribute("class")).ToList();
		Verify(() => Style(painted).Contains("#login .stm-anim-0>g:not(.stm-shadow):not(.stm-glow)>:not(.label)", StringComparison.Ordinal));
		Verify(() => wrappers.SequenceEqual(["stm-anim stm-anim-0", "nodes"]), $"{string.Join(", ", wrappers)}");
	}

	[Test]
	public void WhereAShadowWouldCoverAnEarlierNodeEachShadowIsInAGroupOfItsNodesClassesBeforeEveryNode()
	{
		// Nodes 2 apart, which neon's glow and shadow reach past.
		var source = Steps.Replace("layout: dagre\n", "layout: dagre\n  flowchart:\n    nodeSpacing: 2\n    rankSpacing: 2\n", StringComparison.Ordinal) + "\n  class A active";
		var (a, b, glow, shadow) = Effects(source);

		Verify(() => (string?)glow.Parent!.Attribute("class") == "stm-anim stm-anim-0" && (string?)shadow.Parent!.Attribute("class") == "stm-anim stm-anim-1");
		Verify(() => (string?)glow.Parent!.Parent!.Attribute("class") == "stm-shadows" && glow.IsBefore(a) && shadow.IsBefore(a) && b.Parent!.Parent == a.Parent!.Parent);

		// Each group starts with an unpainted rect centred on its node, so a scale moves the shadow with the node.
		foreach (var (node, effect) in new[] { (a, glow), (b, shadow) })
		{
			var rect = effect.Parent!.Elements().First();
			var at = ((string)node.Attribute("transform")!)["translate(".Length..^1].Split(", ").Select(v => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
			double Value(string name) => double.Parse((string)rect.Attribute(name)!, System.Globalization.CultureInfo.InvariantCulture);
			Verify(() => rect.Name.LocalName == "rect" && (string?)rect.Attribute("fill") == "none" && (string?)rect.Attribute("stroke") == "none");
			Verify(() => Math.Abs(Value("x") + (Value("width") / 2) - at[0]) < 0.01 && Math.Abs(Value("y") + (Value("height") / 2) - at[1]) < 0.01);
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

	[Test]
	public void InALookWithAShadowTheStillOfAnAnimatedDiagramIsTheStillDiagram()
	{
		foreach (var look in new[] { "lift", "neon" })
		{
			string Draw(string source, AnimationOptions? animation, SvgOutput output) =>
				SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { SvgId = "login", Look = look, Animation = animation, Output = output }));
			var steps = Steps + "\n  class A active";
			var still = Still + "\n  class A active";

			Verify(() => Draw(steps, new AnimationOptions { Enabled = false }, SvgOutput.Stylesheet) == Draw(still, null, SvgOutput.Stylesheet), look);
			Verify(() => Draw(steps, null, SvgOutput.Attributes) == Draw(still, null, SvgOutput.Attributes), look);
		}
	}

	[Test]
	[Arguments("animation-name", "login-stm-anim-0,login-stm-anim-12", true)]
	[Arguments("animation-name", "dash", false)]
	[Arguments("animation-name", "login-stm-anim-", false)]
	[Arguments("animation-delay", "-6s", true)]
	[Arguments("animation-duration", "-6s", false)]
	[Arguments("animation-duration", "1e3s", false)]
	[Arguments("animation-timing-function", "cubic-bezier(0,0,0.58,1)", true)]
	[Arguments("animation-timing-function", "cubic-bezier(0,0,1)", false)]
	[Arguments("animation-timing-function", "steps(4)", false)]
	[Arguments("offset-path", "path(\"M1,2L3.5,-4C1 2 3 4 5 6Z\")", true)]
	[Arguments("offset-path", "path(\"M1,2\");background:url(x)", false)]
	[Arguments("offset-path", "url(#a)", false)]
	[Arguments("offset-distance", "12.5%", true)]
	[Arguments("offset-distance", "12px", false)]
	[Arguments("translate", "1px -2.5px", true)]
	[Arguments("translate", "1px", false)]
	[Arguments("scale", "1.12", true)]
	[Arguments("scale", "calc(1)", false)]
	[Arguments("transform-origin", "50% 50%", true)]
	[Arguments("animation-play-state", "paused", true)]
	[Arguments("opacity", "0", false)]
	public void AnAnimationDeclarationTakesOnlyItsGrammar(string property, string value, bool allowed) =>
		Verify(() => (CssDeclaration.Animated(property, value) is not null) == allowed);

	[Test]
	[Arguments("animation-name: login-stm-anim-0")]
	[Arguments("offset-path: path(\"M0,0\")")]
	[Arguments("offset-distance: 50%")]
	[Arguments("animation-play-state: running")]
	[Arguments("scale: 2")]
	[Arguments("translate: 1px 2px")]
	public void TheSourceCannotGiveAnAnimationDeclaration(string declaration)
	{
		Verify(CssDeclaration.FromSource(declaration, important: false) is null);
		var colon = declaration.IndexOf(':', StringComparison.Ordinal);
		Verify(CssDeclaration.FromTheme(declaration[..colon], declaration[(colon + 1)..]) is null);
	}

	[Test]
	public void TheSanitizerKeepsOnlyKeyframeNamesOfTheSvgsOwnId()
	{
		Verify(CssDeclaration.IsAllowedText("animation-name:login-stm-anim-0", "login"));
		Verify(!CssDeclaration.IsAllowedText("animation-name:other-stm-anim-0", "login"));
		Verify(!CssDeclaration.IsAllowedText("animation-name:dash", "login"));
	}

	[Test]
	public void TheSanitizerKeepsTheMetadatasTextAndDropsItsElements()
	{
		const string svg = """<svg xmlns="http://www.w3.org/2000/svg"><metadata class="stm-animation">{"a":1}<rect width="1"/></metadata></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		Verify(result.Svg.Contains("<metadata class=\"stm-animation\">{\"a\":1}</metadata>", StringComparison.Ordinal), result.Svg);
		Verify(() => result.Violations.Count == 1);
	}

	// The style rules that start animations, without the reduced-motion rule.
	private static List<string> AnimatedRules(string style)
	{
		var media = style.IndexOf("@media", StringComparison.Ordinal);
		return [.. style[..media].Split('}').Where(r => r.Contains("animation-name:", StringComparison.Ordinal))];
	}
}
