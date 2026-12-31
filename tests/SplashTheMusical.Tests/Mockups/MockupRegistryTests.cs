using SplashTheMusical.Mockups;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// docs/mockup.md's registry and Libraries: <see cref="MockupRegistry"/> built from a host's presets and libraries, a
/// source's <c>preset</c> and <c>use</c> drawn from it, and the problems of each file.
/// </summary>
public class MockupRegistryTests
{
	private static readonly MermaidOptions Options = new() { Limits = ResourceLimits.Default with { RenderDeadline = null } };

	private const string App = """
		mockup
		style: |
		  :root { --accent: #0b6e4f }
		  :root.dark { --accent: #7fd1b9 }
		  .shell-title { color: var(--accent) }
		components:
		  AppShell:
		    props:
		      title:
		    style: |
		      main { padding: 12px }
		    body:
		      - .shell:
		          - header.toolbar:
		              - h1.shell-title: $title
		          - main:
		              - slot:
		  PlanCard:
		    props:
		      title:
		      steps: ""
		    style: |
		      h3 { color: #1565c0 }
		    body:
		      - .card:
		          - h3: $title
		          - p.muted: { if: steps, text: $steps }
		""";

	private const string Plans = """
		mockup
		preset: brand
		use: [app]
		body:
		  - AppShell:
		      title: Plans
		      children:
		        - PlanCard: { title: Ship the editor, steps: 12 of 14 }
		  - h3: Outside
		""";

	/// <summary>A preset of its own: wireframe's rules, with a surface of its own.</summary>
	private static readonly string Brand = "mockup\nstyle: |\n  :root { --surface: #fafafa }\n" + string.Join('\n', MockupPresets.WireframeText.Split('\n').Select(line => "  " + line)) + "\n";

	private static MockupRegistry Registry() =>
		MockupRegistry.Build(presets: new Dictionary<string, string> { ["brand"] = Brand }, libraries: new Dictionary<string, string> { ["app"] = App });

	private static Mermaid With(MockupRegistry registry) => new(Options, [Mockup.ModuleWith(registry)]);

	private static List<MockupNode> Nodes(MockupDocument document, bool dark = false)
	{
		var nodes = new List<MockupNode>();
		Walk(new MockupCascade(document).Root(document, dark), nodes);
		return nodes;
	}

	private static void Walk(MockupNode node, List<MockupNode> into)
	{
		into.Add(node);
		foreach (var child in node.Children)
		{
			Walk(child, into);
		}
	}

	private static MockupNode Text(List<MockupNode> nodes, string text) => Single(nodes.Where(node => node.Element?.Text == text).ToList());

	[VerifyTest]
	public void ARegistryOfTwoFilesDrawsAppShellAndPlanCardFromTheLibrary()
	{
		var registry = Registry();
		var stm = With(registry);

		var document = (MockupDocument)stm.Parse(Plans);
		var svg = stm.RenderSvg(Plans);

		var shell = document.Drawn[0];
		(shell.Tag, string.Join(' ', shell.Classes)).Should().Be(("div", "shell"));
		shell.Children[0].Children[0].Text.Should().Be("Plans");
		var card = shell.Children[1].Children[0];
		(string.Join(' ', card.Classes), card.Children[0].Text, card.Children[1].Text).Should().Be(("card", "Ship the editor", "12 of 14"));
		(document.Preset, document.Uses.Single().Name).Should().Be(("brand", "app"));
		svg.Should().Contain(">Plans</text>");
		svg.Should().Contain(">Ship the editor</text>");
		svg.Should().Contain(">12 of 14</text>");
	}

	[VerifyTest]
	public void ALibrarysTopStyleReachesEveryElementAndAComponentsStyleOnlyItsOwn()
	{
		var document = (MockupDocument)With(Registry()).Parse(Plans);
		var nodes = Nodes(document);

		Text(nodes, "Plans").Style.Color.Fields().Should().Be(MockupValues.Rgb(0x0b6e4f));
		Text(nodes, "Ship the editor").Style.Color.Fields().Should().Be(MockupValues.Rgb(0x1565c0));
		Text(nodes, "Outside").Style.Color.Fields().Should().NotBe(MockupValues.Rgb(0x1565c0));
		nodes[0].Style.Variables["--surface"].Should().Be("#fafafa");
	}

	[VerifyTest]
	public void InADarkLookTheLibrarysRootDarkRuleApplies()
	{
		var document = (MockupDocument)With(Registry()).Parse(Plans);

		Text(Nodes(document, dark: false), "Plans").Style.Color.Fields().Should().Be(MockupValues.Rgb(0x0b6e4f));
		Text(Nodes(document, dark: true), "Plans").Style.Color.Fields().Should().Be(MockupValues.Rgb(0x7fd1b9));
	}

	[VerifyTest]
	public void ACallsOptionsGiveARegistryToAMermaidBuiltWithoutOne()
	{
		var registry = Registry();

		var parsed = (MockupDocument)Mockup.Default.Parse(Plans, new ParseOptions { MockupRegistry = registry });
		var svg = Mockup.Default.RenderSvg(Plans, new RenderOptions { MockupRegistry = registry });

		parsed.Drawn[0].Classes.Should().Equal(["shell"]);
		svg.Should().Contain(">Ship the editor</text>");
		Mockup.Default.TryParse(Plans, out _, out var diagnostics, new ParseOptions { MockupRegistry = registry }).Should().BeTrue($"{string.Join('\n', diagnostics)}");
	}

	[VerifyTest]
	public void ANameTheRegistryLacksIsAProblemThatListsWhatItHas()
	{
		Mockup.Default.TryParse(Plans, out _, out var diagnostics).Should().BeFalse();

		var messages = diagnostics.Select(d => (d.Code, d.Line, d.Column, d.Message)).ToList();
		messages.Should().Contain(("UnknownPreset", 2, 9, "'brand' is not a preset. The presets are wireframe, clean and none."));
		messages.Should().Contain(("UnknownLibrary", 3, 7, "'app' is not a library. The libraries are standard."));
		With(Registry()).TryParse("mockup\nuse: [ap]\nbody:\n  - p: x\n", out _, out var named).Should().BeFalse();
		named[0].Message.Should().Be("'ap' is not a library. The libraries are standard and app.");
		With(Registry()).TryParse("mockup\npreset: brnd\nbody:\n  - p: x\n", out _, out var presets).Should().BeFalse();
		presets[0].Message.Should().Be("'brnd' is not a preset. The presets are wireframe, clean, none and brand.");
	}

	[VerifyTest]
	public void AUseOfAComponentNoLibraryHasListsTheComponentsTheSourceSees()
	{
		With(Registry()).TryParse("mockup\nuse: [app]\nbody:\n  - PlanCrad: { title: x }\n", out _, out var diagnostics).Should().BeFalse();

		diagnostics[0].Code.Should().Be("UnknownComponent");
		diagnostics[0].Message.Should().StartWith("'PlanCrad' is not a component. The components are AppShell and PlanCard. The built-in components are AppBar, NavigationRail, ");
	}

	[VerifyTest]
	public void TheDefaultLibrariesAreThereWithoutUseAndTheDefaultPresetWhenTheSourceNamesNone()
	{
		var registry = MockupRegistry.Build(
			presets: new Dictionary<string, string> { ["brand"] = Brand },
			libraries: new Dictionary<string, string> { ["app"] = App },
			defaultPreset: "brand",
			defaultLibraries: ["app"]);
		var stm = With(registry);

		var document = (MockupDocument)stm.Parse("mockup\nbody:\n  - PlanCard: { title: Ship }\n");

		(registry.DefaultPreset, registry.DefaultLibraries.Single()).Should().Be(("brand", "app"));
		(document.Preset, document.Drawn[0].Classes.Single()).Should().Be(("brand", "card"));
		stm.Write(document).Should().Be("mockup\nbody:\n  - PlanCard: { title: Ship }\n");
		stm.Write(stm.Parse("mockup\npreset: wireframe\nuse: [app]\nbody:\n  - p: x\n")).Should().Be("mockup\nbody:\n  - p: x\npreset: wireframe\nuse: [app]\n");
	}

	[VerifyTest]
	public void TheSourcesOwnComponentWinsOverALibrarysWithNoWarning()
	{
		var source = "mockup\nuse: [app]\ncomponents:\n  PlanCard:\n    props: { title: }\n    body:\n      - p.mine: $title\nbody:\n  - PlanCard: { title: Ship }\n";
		var diagnostics = new List<MermaidDiagnostic>();

		var document = (MockupDocument)With(Registry()).Parse(source);
		With(Registry()).RenderSvg(source, new RenderOptions { Diagnostics = diagnostics });

		(document.Drawn[0].Tag, document.Drawn[0].Classes.Single()).Should().Be(("p", "mine"));
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
	}

	private const string One = "mockup\ncomponents:\n  Pill:\n    props: { text: }\n    body:\n      - span.one: $text\n";

	private const string Two = "mockup\ncomponents:\n  Pill:\n    props: { text: }\n    body:\n      - span.two: $text\n";

	[VerifyTest]
	public void ANameTwoLibrariesDefineIsTheLatersWithAWarning()
	{
		var registry = MockupRegistry.Build(libraries: new Dictionary<string, string>
		{
			["one"] = One,
			["two"] = Two,
			["both"] = "mockup\nuse: [one, two]\n",
		});
		var source = "mockup\nuse: [one, two]\nbody:\n  - Pill: Blocked\n";
		var diagnostics = new List<MermaidDiagnostic>();

		var document = (MockupDocument)With(registry).Parse(source);
		With(registry).RenderSvg(source, new RenderOptions { Diagnostics = diagnostics });

		document.Drawn[0].Classes.Should().Equal(["two"]);
		var warning = Single(diagnostics);
		(warning.Severity, warning.Code, warning.File, warning.Line, warning.Column).Should().Be((DiagnosticSeverity.Warning, "Shadowed", null, 2, 12));
		warning.Message.Should().Be("Pill is a component of the libraries 'one' and 'two', and the source draws the one of 'two', the later in 'use'. Rename one, or name only the library whose Pill you mean.");
		var built = Single(registry.Warnings);
		(built.Code, built.File, built.Line, built.Column).Should().Be(("Shadowed", "both", 2, 12));
	}

	[VerifyTest]
	public void ALibraryUsesAnotherAndASourceThatUsesItSeesBoth()
	{
		var registry = MockupRegistry.Build(libraries: new Dictionary<string, string>
		{
			["chips"] = One,
			["cards"] = "mockup\nuse: chips\nstyle: |\n  .one { color: #aa0000 }\ncomponents:\n  Card:\n    props: { title: }\n    body:\n      - .card:\n          - Pill: $title\n",
		});

		var document = (MockupDocument)With(registry).Parse("mockup\nuse: [cards]\nbody:\n  - Card: { title: Ship }\n  - Pill: Alone\n");

		document.Libraries.Select(file => file.Name).Should().Equal(["standard", "chips", "cards"]);
		(document.Drawn[0].Children[0].Text, document.Drawn[1].Text).Should().Be(("Ship", "Alone"));
		Text(Nodes(document), "Alone").Style.Color.Fields().Should().Be(MockupValues.Rgb(0xaa0000));
	}

	[VerifyTest]
	[Row("mockup\ncomponents:\n  Card:\n    body:\n      - blink: x\n", 5, 9, "UnknownTag")]
	[Row("mockup\nstyle: |\n  .card { float: left }\n", 3, 11, "UnknownProperty")]
	[Row("mockup\nbody:\n  - p: x\n", 2, 1, "UnknownKey", "A library draws nothing by itself, so it has no 'body'. A source that names it in 'use' draws its components.")]
	[Row("mockup\nhtml: |\n  <p>x</p>\n", 2, 1, "UnknownKey", "A library draws nothing by itself, so it has no 'html'. A source that names it in 'use' draws its components.")]
	[Row("mockup\ncanvas: { width: 300 }\n", 2, 1, "UnknownKey", "'canvas' is a key of a source, and a library holds style, components and use.")]
	[Row("mockup\ncomponents:\n  Card:\n    body:\n      - Missing: x\n", 5, 9, "UnknownComponent")]
	[Row("mockup\nuse: [nowhere]\n", 2, 7, "UnknownLibrary", "'nowhere' is not a library. The libraries are app and standard.")]
	[Row("mockup\ncomponents:\n  Card:\n    props: { title: x }\n    body:\n      - h3: $titel\n", 6, 9, "UnknownProp", "'$titel' is not a prop of Card, and a component sees its props and nothing else. Its props are title.")]
	[Row("mockup\ncomponents:\n  Card:\n    props: { title: x }\n    body:\n      - h3: { if: open, text: $title }\n", 6, 19, "UnknownProp")]
	[Row("mockup\ncomponents:\n  Card:\n    body:\n      - p: { text: x, in: Dialog }\n", 5, 27, "UnknownState")]
	[Row("mockup\ncomponents:\n  Card:\n    body:\n      - p: x\n  Wrap:\n    body:\n      - div:\n          - Card: { tone: x }\n", 9, 21, "UnknownProp")]
	[Row("flowchart LR\n  a --> b\n", 1, 1, "Yaml", "A library is a file of the type mockup, so it starts with the line 'mockup', and its 'style', 'components' and 'use' come after it.")]
	public void AProblemInALibraryNamesItsFileLineAndColumnWhenTheRegistryIsBuilt(string library, int line, int column, string code, string? message = null)
	{
		var problem = Throws<MermaidParseException>(() => MockupRegistry.Build(libraries: new Dictionary<string, string> { ["app"] = library })).Diagnostics[0];

		(problem.Severity, problem.File, problem.Line, problem.Column, problem.Code).Should().Be((DiagnosticSeverity.Error, "app", line, column, code));
		if (message is not null)
		{
			problem.Message.Should().Be(message);
		}

		problem.ToString().Should().StartWith($"app:{line}:{column}: error {code}: ");
	}

	[VerifyTest]
	public void ALibraryThatUsesItselfIsAProblemInTheFileThatClosesTheCycle()
	{
		var self = Throws<MermaidParseException>(() => MockupRegistry.Build(libraries: new Dictionary<string, string> { ["a"] = "mockup\nuse: [a]\n" })).Diagnostics.Single();
		var through = Throws<MermaidParseException>(() => MockupRegistry.Build(libraries: new Dictionary<string, string>
		{
			["a"] = "mockup\nuse: [b]\n",
			["b"] = "mockup\nuse: [c]\n",
			["c"] = "mockup\nuse: [a]\n",
		})).Diagnostics.Single();

		(self.File, self.Line, self.Column, self.Message).Should().Be(("a", 2, 7, "The library 'a' uses itself, and a library may not. Write its components in it, and name in 'use' only the libraries it draws from."));
		(through.File, through.Line, through.Column, through.Message).Should().Be(("c", 2, 7, "The library 'a' uses itself through b and c, and a library may not. Move what both need into a library that uses neither."));
	}

	[VerifyTest]
	public void APresetCoversTheClassesOfThePresetsAndDefinesNoComponents()
	{
		var partial = Throws<MermaidParseException>(() => MockupRegistry.Build(presets: new Dictionary<string, string> { ["base"] = "mockup\nstyle: |\n  .card { padding: 4px }\n" })).Diagnostics.Single();
		var components = Throws<MermaidParseException>(() => MockupRegistry.Build(presets: new Dictionary<string, string> { ["base"] = Brand + "components:\n  Pill:\n    body:\n      - span: x\n" })).Diagnostics.Single();

		(partial.File, partial.Line, partial.Column, partial.Code).Should().Be(("base", 2, 1, "InvalidValue"));
		partial.Message.Should().StartWith("A preset styles every class a source may use, so a source changes its preset without changing its tree, and this one has no rule for .row, .grow, .spacer, .window, .panel, .dialog,");
		partial.Message.Should().NotContain(".card,");
		(components.File, components.Code, components.Message).Should().Be(("base", "UnknownKey", "A preset styles the tags and the classes, and defines no components. Put them in a library, which a source names in 'use'."));
	}

	[VerifyTest]
	public void ADefaultTheRegistryLacksAndAFileGivenTwiceAreProblems()
	{
		var preset = Throws<MermaidParseException>(() => MockupRegistry.Build(defaultPreset: "brand")).Diagnostics.Single();
		var library = Throws<MermaidParseException>(() => MockupRegistry.Build(defaultLibraries: ["app"])).Diagnostics.Single();
		var twice = Throws<MermaidParseException>(() => MockupRegistry.Build(
			presets: new Dictionary<string, string> { ["app"] = Brand },
			libraries: new Dictionary<string, string> { ["app"] = App })).Diagnostics.Single();
		var path = Throws<MermaidParseException>(() => MockupRegistry.Build(libraries: new Dictionary<string, string> { ["design/app.mockup"] = App })).Diagnostics.Single();

		(preset.Code, preset.File, preset.Message).Should().Be(("UnknownPreset", null, "The default preset 'brand' is not a preset of the registry. The presets are wireframe, clean and none."));
		(library.Code, library.Message).Should().Be(("UnknownLibrary", "The default library 'app' is not a library of the registry. The libraries are standard."));
		(twice.File, twice.Message).Should().Be(("app", "'app' is given as a preset and as a library. Give each file a name of its own."));
		path.Code.Should().Be("InvalidValue");
	}

	[VerifyTest]
	public void TheVersionIsAHashOfTheFilesContent()
	{
		var registry = Registry();
		var same = Registry();
		var changed = registry.With("app", App.Replace("#1565c0", "#1565c1", StringComparison.Ordinal));

		MockupRegistry.Default.Version.Length.Should().Be(16);
		MockupRegistry.Default.Version.All(char.IsAsciiHexDigitLower).Should().BeTrue();
		registry.Version.Should().Be(same.Version);
		registry.Version.Should().NotBe(MockupRegistry.Default.Version);
		changed.Version.Should().NotBe(registry.Version);
		registry.With("app", App).Version.Should().Be(registry.Version);
		MockupRegistry.Build(libraries: new Dictionary<string, string> { ["app"] = App }, defaultLibraries: ["app"]).Version
			.Should().NotBe(MockupRegistry.Build(libraries: new Dictionary<string, string> { ["app"] = App }).Version);
	}

	[VerifyTest]
	public void WithReusesTheParsedFormOfEveryFileThatDidNotChange()
	{
		var registry = MockupRegistry.Build(libraries: new Dictionary<string, string>
		{
			["chips"] = One,
			["cards"] = "mockup\nuse: [chips]\ncomponents:\n  Card:\n    props: { title: }\n    body:\n      - .card:\n          - Pill: $title\n",
			["other"] = Two,
		});

		var other = registry.With("other", Two.Replace("two", "three", StringComparison.Ordinal));
		var chips = registry.With("chips", Two);

		ReferenceEquals(other.Files.Library("cards"), registry.Files.Library("cards")).Should().BeTrue();
		ReferenceEquals(other.Files.Library("chips"), registry.Files.Library("chips")).Should().BeTrue();
		ReferenceEquals(other.Files.Library("other"), registry.Files.Library("other")).Should().BeFalse();
		ReferenceEquals(chips.Files.Library("cards")!.File, registry.Files.Library("cards")!.File).Should().BeTrue();
		ReferenceEquals(chips.Files.Library("cards"), registry.Files.Library("cards")).Should().BeFalse();
		var drawn = ((MockupDocument)With(chips).Parse("mockup\nuse: [cards]\nbody:\n  - Card: { title: Ship }\n")).Drawn[0];
		drawn.Children[0].Classes.Should().Equal(["two"]);
	}

	[VerifyTest]
	public void WithRefusesAFileThatBreaksALibraryThatUsesIt()
	{
		var registry = MockupRegistry.Build(libraries: new Dictionary<string, string>
		{
			["chips"] = One,
			["cards"] = "mockup\nuse: [chips]\ncomponents:\n  Card:\n    body:\n      - Pill: x\n",
		});

		var problem = Throws<MermaidParseException>(() => registry.With("chips", "mockup\n")).Diagnostics.Single();

		(problem.File, problem.Line, problem.Column, problem.Code).Should().Be(("cards", 6, 9, "UnknownComponent"));
		registry.With("new", Two).Libraries.Should().Equal(["standard", "cards", "chips", "new"]);
		MockupRegistry.Default.With("clean", Brand).Files.Preset("clean")!.Text.Should().Be(Brand);
	}

	[VerifyTest]
	public void ARegistryIsBuiltOnAnotherAndItsFilesReplaceTheBasesOfTheSameName()
	{
		var app = Registry();
		var project = MockupRegistry.Build(
			libraries: new Dictionary<string, string> { ["screens"] = "mockup\nuse: [app]\ncomponents:\n  Screen:\n    body:\n      - AppShell: { title: Home }\n" },
			baseRegistry: app);

		var document = (MockupDocument)With(project).Parse("mockup\npreset: brand\nuse: [screens]\nbody:\n  - Screen:\n");

		ReferenceEquals(project.Base, app).Should().BeTrue();
		ReferenceEquals(app.Base, MockupRegistry.Default).Should().BeTrue();
		project.Presets.Should().Equal(["wireframe", "clean", "none", "brand"]);
		project.Libraries.Should().Equal(["standard", "app", "screens"]);
		document.Drawn[0].Children[0].Children[0].Text.Should().Be("Home");
		var replaced = MockupRegistry.Build(libraries: new Dictionary<string, string> { ["app"] = One }, baseRegistry: app);
		((MockupDocument)With(replaced).Parse("mockup\nuse: [app]\nbody:\n  - Pill: x\n")).Drawn[0].Classes.Should().Equal(["one"]);
	}

	[VerifyTest]
	public void AProblemOfALibrarysBodyThatASourceDrawsNamesTheLibrary()
	{
		var registry = MockupRegistry.Build(libraries: new Dictionary<string, string>
		{
			["rows"] = "mockup\ncomponents:\n  Row:\n    props: { icon: }\n    body:\n      - tr:\n          - td:\n              - icon: $icon\n",
		});

		With(registry).TryParse("mockup\nuse: [rows]\nbody:\n  - Row: { icon: x }\n", out _, out var diagnostics).Should().BeFalse();
		var diagnosticsOfRender = new List<MermaidDiagnostic>();
		With(registry).RenderSvg("mockup\nuse: [rows]\nbody:\n  - table:\n      - Row: { icon: nothing:here }\n", new RenderOptions { Diagnostics = diagnosticsOfRender });

		var placed = diagnostics[0];
		(placed.Code, placed.File, placed.Line, placed.Column).Should().Be(("InvalidElement", "rows", 6, 9));
		var icon = Single(diagnosticsOfRender.Where(d => d.Code == "UnknownIcon").ToList());
		(icon.File, icon.Line, icon.Column).Should().Be(("rows", 8, 17));
	}

	[VerifyTest]
	public void ALibraryMayHaveFrontMatterAndAnEmptyBody()
	{
		var registry = MockupRegistry.Build(libraries: new Dictionary<string, string> { ["empty"] = "mockup\n", ["titled"] = "---\ntitle: Parts\n---\nmockup\n" + One["mockup\n".Length..] });

		registry.Libraries.Should().Equal(["standard", "empty", "titled"]);
		((MockupDocument)With(registry).Parse("mockup\nuse: [empty, titled]\nbody:\n  - Pill: x\n")).Drawn[0].Classes.Should().Equal(["one"]);
	}

	[VerifyTest]
	public void ComponentsListsEachComponentUnderTheLibraryThatDefinesItWithItsPropsAndSlots()
	{
		var registry = MockupRegistry.Build(libraries: new Dictionary<string, string>
		{
			["app"] = App,
			["extra"] = "mockup\nuse: [app]\ncomponents:\n  Panel:\n    body:\n      - section:\n          - slot: header\n          - slot:\n",
		});

		var components = registry.Components.Where(c => c.Library != MockupStandard.Name).ToList();

		components.Select(c => $"{c.Library}.{c.Name}").Should().Equal(["app.AppShell", "app.PlanCard", "extra.Panel"]);
		components[1].Props.Should().Equal([new MockupPropInfo("title", null), new MockupPropInfo("steps", "")]);
		components[1].Slots.Should().BeEmpty();
		components[0].Slots.Should().Equal([""]);
		components[2].Props.Should().BeEmpty();
		components[2].Slots.Should().Equal(["header", ""]);
		MockupRegistry.Default.Components.Select(c => c.Library).Distinct().ToList().Should().Equal([MockupStandard.Name]);
	}
}
