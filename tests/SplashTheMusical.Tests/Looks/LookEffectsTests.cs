using System.Xml.Linq;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Looks;

/// <summary>
/// <see cref="LookOptions.Shadow"/> and <see cref="LookOptions.Sheen"/> in STM's looks <c>lift</c>, <c>studio</c>,
/// <c>midnight</c> and <c>neon</c>, and in looks a host makes from a <see cref="LookDesign"/> or its own
/// <see cref="IDiagramLook"/>.
/// </summary>
public class LookEffectsTests
{
	private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

	private static readonly StmLook[] EffectLooks = [StmLook.Lift, StmLook.Studio, StmLook.Midnight, StmLook.Neon];

	private static readonly LookShadow HostShadow = new(2, 4, 6, "#102030", 0.3) { ActiveColor = "#ff8800", ActiveOpacity = 0.6 };

	private static readonly LookSheen HostSheen = new(0.6, 0.1) { Color = "#fff8e0", BottomColor = "#e0f0ff" };

	/// <summary>A look a host describes from scratch, with every colour of its own.</summary>
	private static readonly LookDesign HostDesign = new(
		"acme",
		new LookPalette
		{
			Background = "#fafaf7",
			Node = new("#fff1d6", "#b45309"),
			NodeText = "#3b2405",
			Text = "#3b2405",
			Line = "#92400e",
			Group = new("#fef7e8", "#e7c58f"),
			GroupTitle = "#6b4212",
			Note = new("#eef6ff", "#7aa7d9"),
			NoteText = "#1e3a5f",
			Lifeline = "#d6b27a",
			Activation = "#fde9c4",
			RowEven = "#fff7e6",
			Idle = new("#f4f1ea", "#a8a29e"),
			Active = new("#ffedd5", "#ea580c"),
			Done = new("#dcfce7", "#15803d"),
			Blocked = new("#fee2e2", "#b91c1c"),
		},
		new LookShape(StrokeWidth: 1.5, GroupStrokeWidth: 1, GroupDash: null, CornerRadius: 9, RoundRadius: 16, Spacing: 1.25))
	{
		Shadow = HostShadow,
		Sheen = HostSheen,
	};

	/// <summary>A diagram of each type whose nodes the effects reach, by name.</summary>
	public static IEnumerable<(string Name, string Source)> Diagrams() =>
	[
		.. LookSpread.Cases(Repository.Resolve("corpus")),
		("requirement", LookCases.Requirement),
	];

	public static IEnumerable<(string, string)> DiagramData() => Diagrams();

	[VerifyTest]
	[RowSource(nameof(DiagramData))]
	public void EachEffectLookDrawsShadowsAndSheensWithoutAFilterInBothOutputs(string name, string source)
	{
		var sequence = name.StartsWith("sequence/", StringComparison.Ordinal);
		foreach (var look in EffectLooks)
		{
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var svg = Mermaid.Default.RenderSvg(source, new RenderOptions { Look = look.Name, Output = output });
				var document = XDocument.Parse(SvgDocuments.Checked(svg));
				var at = $"{look.Name} {output} {name}";
				var id = (string)document.Root!.Attribute("id")!;
				var sheenFill = $"url(#{id}-stm-sheen)";
				var shadows = Groups(document, "stm-shadow");
				var sheens = Groups(document, "stm-sheen");

				document.Descendants().Any(e => e.Name.LocalName == "filter" || e.Attribute("filter") is not null).Should().BeFalse(at);
				shadows.Length.Should().BeGreaterThan(0, at);
				(sequence || shadows.Concat(Groups(document, "stm-glow")).All(UnderItsNode)).Should().BeTrue(at);
				shadows.All(g => g.Elements().Any(e => (string?)e.Attribute("fill") == look.Options.Shadow!.Color)).Should().BeTrue(at);
				if (look.Options.Sheen is { } sheen)
				{
					var gradient = document.Descendants(Svg + "linearGradient").SingleOrDefault(g => (string?)g.Attribute("id") == id + "-stm-sheen");
					sheens.Length.Should().BeGreaterThan(0, at);
					sheens.All(g => g.Elements().Any() && g.Elements().All(e => (string?)e.Attribute("fill") == sheenFill)).Should().BeTrue(at);
					NotNull(gradient);
					gradient.Elements(Svg + "stop").Count().Should().Be(2, at);
					((string?)gradient!.Elements(Svg + "stop").First().Attribute("stop-color")).Should().Be(sheen.Color, at);
				}
				else
				{
					sheens.Should().BeEmpty(at);
					document.Descendants().Any(e => e.Name.LocalName.EndsWith("Gradient", StringComparison.Ordinal)).Should().BeFalse(at);
				}

				if (output == SvgOutput.Stylesheet && !sequence && look.Options.Sheen is not null)
				{
					svg.Should().Contain(SheenRule(id), at);
				}
			}
		}
	}

	[VerifyTest]
	public void ANodeOfTheClassActiveGlowsInsteadOfCastingAShadow()
	{
		foreach (var look in EffectLooks)
		{
			var document = XDocument.Parse(Mermaid.Default.RenderSvg(LookSpread.SemanticClasses, new RenderOptions { Look = look.Name, Output = SvgOutput.Attributes }));
			var glows = Groups(document, "stm-glow");
			var shadows = Groups(document, "stm-shadow");

			// code is active, and plan, review, wait, publish and merged cast shadows.
			glows.Should().HaveCount(1, look.Name);
			shadows.Should().HaveCount(5, look.Name);
			glows[0].Elements().Where(e => e.Name.LocalName != "text" || e.Nodes().Any()).All(e => (string?)e.Attribute("fill") == look.Options.Shadow!.ActiveColor).Should().BeTrue(look.Name);
		}
	}

	[VerifyTest]
	public void AShadowThatCouldReachTheTextOfAnEarlierNodeKeepsEveryShadowBeforeTheNodes()
	{
		// A's label of the corpus case e2e-katex-pr-check-2, with B active. A's outline ends 56 before B's, past neon's
		// glow, but in that case Chromium draws A's label in courier from x -32.9 to 629.3, where STM measured 68.1 to
		// 528.2, and B's glow starts at 628.35.
		const string Wide = "---\nconfig:\n  fontFamily: courier\n---\ngraph LR\n  A[\"$$\\alpha\\beta\\gamma\\delta\\epsilon\\zeta\\eta\\theta\\iota\\kappa\\lambda\\mu\\nu\\xi\\omicron\\pi\\rho\\sigma\\tau\\upsilon\\phi\\chi\\psi\\omega$$\"] --> B[\"$$\\Alpha\\Beta\\Gamma$$\"]\n  class B active\n";
		const string Narrow = "graph LR\n  A[alpha] --> B[beta]\n  class B active\n";
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var wide = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(Wide, new RenderOptions { Look = "neon", Output = output })));
			var narrow = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(Narrow, new RenderOptions { Look = "neon", Output = output })));
			var nodes = wide.Descendants(Svg + "g").Where(g => g.Attribute("data-id") is not null).ToList();
			var everyShadow = Groups(wide, "stm-shadows").SingleOrDefault();

			NotNull(everyShadow);
			everyShadow.IsBefore(nodes[0]).Should().BeTrue($"{output}");
			everyShadow!.Elements().Select(e => (string?)e.Attribute("class")).Should().Equal(["stm-shadow", "stm-glow"], $"{output}");
			Groups(narrow, "stm-shadows").Should().BeEmpty($"{output}");
			Groups(narrow, "stm-shadow").Concat(Groups(narrow, "stm-glow")).All(UnderItsNode).Should().BeTrue($"{output}");
		}
	}

	[VerifyTest]
	public void TheMermaidJsLookAndTheLooksWithoutEffectsDrawNone()
	{
		foreach (var look in new IDiagramLook[] { MermaidJsLook.Default, StmLook.Calm, StmLook.PaperDark })
		{
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var svg = Mermaid.Default.RenderSvg(LookSpread.SemanticClasses, new RenderOptions { Look = look.Name, Output = output });

				svg.Should().NotContain("stm-shadow", look.Name);
				svg.Should().NotContain("stm-sheen", look.Name);
				svg.Should().NotContain("stm-glow", look.Name);
			}
		}
	}

	[VerifyTest]
	[RowSource(nameof(DiagramData))]
	public void AHostsLookFromADesignDrawsItsShadowsAndSheensInBothOutputs(string name, string source)
	{
		var sequence = name.StartsWith("sequence/", StringComparison.Ordinal);
		var mermaid = new Mermaid(new MermaidOptions { Look = "acme", Limits = ResourceLimits.Default with { RenderDeadline = null } }, looks: [HostDesign.ToLook()]);
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var svg = mermaid.RenderSvg(source, new RenderOptions { Output = output });
			var document = XDocument.Parse(SvgDocuments.Checked(svg));
			var at = $"{output} {name}";
			var sheenFill = $"url(#{(string)document.Root!.Attribute("id")!}-stm-sheen)";

			Groups(document, "stm-shadow").Length.Should().BeGreaterThan(0, at);
			Groups(document, "stm-sheen").Length.Should().BeGreaterThan(0, at);
			Groups(document, "stm-sheen").SelectMany(g => g.Elements()).All(e => (string?)e.Attribute("fill") == sheenFill).Should().BeTrue(at);
			document.Descendants(Svg + "stop").Select(s => (string?)s.Attribute("stop-color")).Should().Equal([HostSheen.Color, HostSheen.BottomColor], at);
			svg.Should().Contain(HostDesign.Palette.Node.Fill, at);
			(sequence || output == SvgOutput.Attributes || svg.Contains(SheenRule((string)document.Root!.Attribute("id")!), StringComparison.Ordinal)).Should().BeTrue(at);
		}
	}

	[VerifyTest]
	public void TheSheensRuleIsWrittenForAnyLookWithASheen()
	{
		var own = new EffectsLook("own-effects", new LookOptions { Shadow = HostShadow, Sheen = HostSheen });
		var plain = new EffectsLook("own-plain", new LookOptions { Shadow = HostShadow });
		var mermaid = new Mermaid(looks: [own, plain]);

		var withSheen = mermaid.RenderSvg(LookSpread.SemanticClasses, new RenderOptions { Look = own.Name });
		var withoutSheen = mermaid.RenderSvg(LookSpread.SemanticClasses, new RenderOptions { Look = plain.Name });
		var attributes = XDocument.Parse(mermaid.RenderSvg(LookSpread.SemanticClasses, new RenderOptions { Look = own.Name, Output = SvgOutput.Attributes }));

		withSheen.Should().Contain(SheenRule("mermaid"));
		withoutSheen.Should().NotContain("stm-sheen");
		withoutSheen.Should().Contain("class=\"stm-shadow\"");
		Groups(attributes, "stm-sheen").Should().HaveCount(6);
		var sheens = Groups(attributes, "stm-sheen").SelectMany(g => g.Elements()).Where(e => e.Name.LocalName != "text" || e.Nodes().Any()).Where(e => (string?)e.Attribute("fill") != "url(#mermaid-stm-sheen)" || (string?)e.Attribute("stroke") != "none");
		var shadows = Groups(attributes, "stm-shadow").SelectMany(g => g.Elements()).Where(e => e.Name.LocalName != "text" || e.Nodes().Any()).Where(e => (string?)e.Attribute("fill") != HostShadow.Color);
		sheens.Should().BeEmpty($"{string.Join('\n', sheens)}");
		shadows.Should().BeEmpty($"{string.Join('\n', shadows)}");
	}

	[VerifyTest]
	public void ADesignIsTheLookItMakes()
	{
		var look = HostDesign.ToLook();

		look.Name.Should().Be("acme");
		look.Design.Should().Be(HostDesign);
		look.Background.Should().Be(HostDesign.Palette.Background);
		look.Dark.Should().BeFalse();
		look.Options.Shadow.Should().Be(HostShadow);
		look.Options.Sheen.Should().Be(HostSheen);
		look.Options.CornerRadius.Should().Be(9);
		look.Options.LayeredSpacing.Should().Be(1.25);
		look.Options.OpaqueEdgeLabels.Should().BeTrue();
		look.Options.SeparateEdgeLabels.Should().BeTrue();
		look.Options.CompactOutput.Should().BeTrue();
		look.Classes.Select(c => c.Name).Should().Equal(new[] { "idle", "active", "done", "blocked" });
		look.Themes!.HasTheme("acme").Should().BeTrue();
		StmLook.All.All(l => l.Design.ToLook().Options == l.Options).Should().BeTrue("a look's design makes the same look");
		(HostDesign with { Dark = true }).ToLook().Dark.Should().BeTrue();
	}

	[VerifyTest]
	public void ADesignOrAnEffectWithAValueStmCannotDrawIsRefused()
	{
		var calm = StmLook.Calm.Design;

		Throws<ArgumentException>(() => (calm with { Name = "" }).ToLook());
		Throws<ArgumentException>(() => (calm with { Palette = calm.Palette with { Line = "not a colour" } }).ToLook());
		Throws<ArgumentException>(() => (calm with { Palette = calm.Palette with { Node = new("#ffffff80", "#000000") } }).ToLook());
		Throws<ArgumentOutOfRangeException>(() => (calm with { Shape = calm.Shape with { Spacing = 0 } }).ToLook());
		Throws<ArgumentOutOfRangeException>(() => (calm with { Shape = calm.Shape with { StrokeWidth = -1 } }).ToLook());
		Throws<ArgumentException>(() => (calm with { Shape = calm.Shape with { GroupDash = "4;fill:red" } }).ToLook());
		Throws<ArgumentException>(() => new LookShadow(0, 2, 4, "url(#x)", 0.2));
		Throws<ArgumentOutOfRangeException>(() => new LookShadow(0, 2, 4, "#000000", 1.5));
		Throws<ArgumentOutOfRangeException>(() => new LookShadow(0, 2, double.NaN, "#000000", 0.2));
		Throws<ArgumentOutOfRangeException>(() => new LookShadow(double.PositiveInfinity, 2, 4, "#000000", 0.2));
		Throws<ArgumentException>(() => _ = HostShadow with { ActiveColor = "#ff000080" });
		Throws<ArgumentOutOfRangeException>(() => new LookSheen(-0.1, 0));
		Throws<ArgumentException>(() => _ = HostSheen with { BottomColor = "};" });
	}

	/// <summary>The stylesheet's rule that paints a sheen over the node's own rules, in the SVG of <paramref name="id"/>.</summary>
	private static string SheenRule(string id) => $"#{id} .node .stm-sheen *{{fill:url(#{id}-stm-sheen)!important;stroke:none!important;}}";

	// A node's shadow or glow is written just before the node's g, or with every other shadow before all the nodes where
	// one would cover a node written before it.
	private static bool UnderItsNode(XElement effect) =>
		(string?)effect.Parent?.Attribute("class") is "stm-shadows" or "stm-er-shadows"
		|| effect.ElementsAfterSelf().FirstOrDefault() is { } next && next.Name == Svg + "g" && next.Attribute("data-id") is not null;

	private static XElement[] Groups(XDocument document, string className) =>
		[.. document.Descendants(Svg + "g").Where(g => ((string?)g.Attribute("class"))?.Split(' ').Contains(className) == true)];

	/// <summary>A host's look that is no <see cref="StmLook"/>, and so adds no rules of its own.</summary>
	private sealed class EffectsLook(string name, LookOptions options) : IDiagramLook
	{
		public string Name => name;

		public MermaidValue? ConfigDefaults => null;

		public LookOptions Options => options;
	}
}
