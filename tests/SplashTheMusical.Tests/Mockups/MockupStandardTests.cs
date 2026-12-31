using SplashTheMusical.Icons;
using SplashTheMusical.Mockups;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// docs/mockup.md's built-in components: the library <c>standard</c> of STM's own registry, which every source sees
/// without <c>use</c>, styled by <c>wireframe</c> and <c>clean</c>, and replaced or restyled by a project.
/// </summary>
public class MockupStandardTests
{
	private static readonly MermaidOptions Options = new() { Limits = ResourceLimits.Default with { RenderDeadline = null } };

	private static Mermaid With(MockupRegistry registry) => new(Options, [Mockup.ModuleWith(registry)]);

	private const string Screen = """
		mockup
		preset: PRESET
		canvas: { width: 720 }
		body:
		  - .shell:
		      - NavigationRail:
		          - NavigationDestination.selected: { text: Plans, badge: "3" }
		          - NavigationDestination: { text: People }
		      - .main:
		          - AppBar: { text: Plans, subtitle: 3 open }
		          - Card: { text: Ship the editor, subhead: Due Friday }
		          - List:
		              - ListItem: { text: Alex Morgan, supporting_text: Owns the editor, leading_avatar: AM }
		          - DataTable:
		              pagination: 1-2 of 2
		              children:
		                - tr:
		                    - th: Plan
		                - tr:
		                    - td: Editor
		  - Dialog:
		      text: Delete version 1?
		      children:
		        - button: { slot: buttons, text: Delete }
		""";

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

	private static MockupNode Classed(List<MockupNode> nodes, string name) => nodes.First(node => node.Element?.Classes.Contains(name) == true);

	[VerifyTest]
	[Row("wireframe", 18)]
	[Row("clean", 20)]
	public void ASourceWithNoUseDrawsTheBuiltInComponentsInThePresetsLook(string preset, int headline)
	{
		var source = Screen.Replace("PRESET", preset, StringComparison.Ordinal);
		var diagnostics = new List<MermaidDiagnostic>();

		var document = (MockupDocument)Mockup.Default.Parse(source);
		var svg = Mockup.Default.RenderSvg(source, new RenderOptions { Diagnostics = diagnostics });

		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		var shell = document.Drawn[0];
		shell.Children[0].Classes.Should().Equal(["navigation-rail"]);
		var main = shell.Children[1];
		main.Children.Select(c => string.Join(' ', c.Classes)).Should().Equal(["app-bar toolbar", "card", "list", "data-table"]);
		main.Children[2].Children[0].Classes.Should().Equal(["list-item", "item"]);
		document.Drawn[1].Classes.Should().Equal(["dialog-scrim", "overlay"]);
		document.Drawn[1].Children[0].Classes.Should().Equal(["dialog-container", "dialog"]);
		var nodes = Nodes(document);
		Classed(nodes, "app-bar-headline").Style.FontSize.Should().Be(headline);
		Classed(nodes, "navigation-rail").Style.Width.Should().NotBeNull();
		svg.Should().Contain(">Ship the editor</text>");
		svg.Should().Contain(">Delete version 1?</text>");
	}

	[VerifyTest]
	public void TheBuiltInLibraryIsInSTMsOwnRegistryWithNoWarning()
	{
		var standard = NotNull(MockupRegistry.Default.Files.Library(MockupStandard.Name));

		MockupRegistry.Default.Libraries.Should().Equal([MockupStandard.Name]);
		MockupRegistry.Default.DefaultLibraries.Should().BeEmpty();
		MockupRegistry.Default.Warnings.Should().BeEmpty();
		standard.File.Components.Select(c => c.Name).ToList().Should().Equal(["AppBar", "NavigationRail", "NavigationBar", "NavigationDrawer", "NavigationDestination", "Tabs", "Tab", "Card", "List", "ListItem", "Dialog", "Menu", "Divider", "DataTable", "Button", "IconButton", "Chip", "TextField", "Checkbox", "Radio", "Switch", "Badge", "Snackbar", "ProgressIndicator"]);
		MockupStandard.UseClasses.Select(c => c.Component).ToList().Should().Equal(standard.File.Components.Select(c => c.Name).ToList());
		standard.File.Rules.Should().BeEmpty();
	}

	[VerifyTest]
	public void BothPresetsStyleEveryClassAndVariantOfTheBuiltInComponents()
	{
		var problems = new List<string>();
		foreach (var preset in new[] { MockupPresets.Default, MockupPresets.Clean })
		{
			var named = new HashSet<string>(StringComparer.Ordinal);
			foreach (var rule in MockupPresets.Rules(preset))
			{
				foreach (var selector in rule.Selectors)
				{
					foreach (var compound in selector.Compounds)
					{
						named.UnionWith(compound.Classes);
					}
				}
			}

			foreach (var name in BodyClasses().Concat(MockupStandard.Variants).Where(name => !named.Contains(name)))
			{
				problems.Add($"{preset} has no rule for .{name}");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	/// <summary>The classes in the bodies of the components of <c>standard</c>.</summary>
	internal static HashSet<string> BodyClasses()
	{
		var classes = new HashSet<string>(StringComparer.Ordinal);
		foreach (var component in MockupRegistry.Default.Files.Library(MockupStandard.Name)!.File.Components)
		{
			Classes(component.Root!, classes);
		}

		return classes;
	}

	private static void Classes(MockupElement element, HashSet<string> into)
	{
		into.UnionWith(element.Classes);
		foreach (var child in element.Children)
		{
			Classes(child, into);
		}
	}

	private const string Cards = """
		mockup
		components:
		  Card:
		    props:
		      text: ""
		    body:
		      - section.mine: $text
		""";

	private const string Shell = """
		mockup
		components:
		  AppShell:
		    props:
		      title:
		    body:
		      - .shell:
		          - AppBar: { text: $title }
		          - slot:
		""";

	[VerifyTest]
	public void ALibraryThatDefinesCardReplacesTheBuiltInCardWithNoWarning()
	{
		var registry = MockupRegistry.Build(libraries: new Dictionary<string, string> { ["cards"] = Cards, ["shell"] = Shell });
		var source = "mockup\nuse: [cards, shell]\nbody:\n  - AppShell:\n      title: Plans\n      children:\n        - Card: { text: Ship }\n  - ListItem: Inbox\n";
		var diagnostics = new List<MermaidDiagnostic>();

		var document = (MockupDocument)With(registry).Parse(source);
		With(registry).RenderSvg(source, new RenderOptions { Diagnostics = diagnostics });

		registry.Warnings.Should().BeEmpty();
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		var shell = document.Drawn[0];
		shell.Children[0].Classes.Should().Equal(["app-bar", "toolbar"]);
		(shell.Children[1].Tag, shell.Children[1].Classes.Single(), shell.Children[1].Text).Should().Be(("section", "mine", "Ship"));
		document.Drawn[1].Classes.Should().Equal(["list-item", "item"]);
	}

	[VerifyTest]
	public void ADefaultLibraryOrTheSourceThatDefinesCardReplacesTheBuiltInCardWithNoWarning()
	{
		var registry = MockupRegistry.Build(libraries: new Dictionary<string, string> { ["cards"] = Cards }, defaultLibraries: ["cards"]);
		var own = "mockup\ncomponents:\n  Card:\n    body:\n      - p.own: x\nbody:\n  - Card:\n";
		var diagnostics = new List<MermaidDiagnostic>();

		var fromDefault = (MockupDocument)With(registry).Parse("mockup\nbody:\n  - Card: { text: Ship }\n");
		var fromSource = (MockupDocument)Mockup.Default.Parse(own);
		With(registry).RenderSvg("mockup\nbody:\n  - Card: { text: Ship }\n", new RenderOptions { Diagnostics = diagnostics });
		Mockup.Default.RenderSvg(own, new RenderOptions { Diagnostics = diagnostics });

		fromDefault.Drawn[0].Classes.Should().Equal(["mine"]);
		fromSource.Drawn[0].Classes.Should().Equal(["own"]);
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
	}

	[VerifyTest]
	public void AHostsLibraryNamedStandardReplacesTheBuiltInLibrary()
	{
		var registry = MockupRegistry.Build(libraries: new Dictionary<string, string> { [MockupStandard.Name] = Cards });

		var document = (MockupDocument)With(registry).Parse("mockup\nbody:\n  - Card: { text: Ship }\n");

		document.Drawn[0].Classes.Should().Equal(["mine"]);
		With(registry).TryParse("mockup\nbody:\n  - AppBar:\n", out _, out var diagnostics).Should().BeFalse();
		diagnostics[0].Message.Should().Be("'AppBar' is not a component, and the source defines none. Define it under 'components', with its props and a body of one element, such as 'components:' with '  AppBar:' and '    body: [.card: $text]' under it. The built-in components are Card.");
	}

	[VerifyTest]
	public void AProjectsPresetRestylesTheBuiltInComponentsWithoutDefiningAny()
	{
		var brand = "mockup\nstyle: |\n" + string.Join('\n', MockupPresets.WireframeText.Split('\n').Select(line => "  " + line)) + "\n  .card-headline { color: #aa0000 }\n";
		var registry = MockupRegistry.Build(presets: new Dictionary<string, string> { ["brand"] = brand });
		var minimal = MockupRegistry.Build(presets: new Dictionary<string, string> { ["bare"] = "mockup\nstyle: |\n  .row, .grow, .spacer, .window, .panel, .card, .dialog, .overlay, .toolbar, .sidebar, .tabs, .tab, .list, .item, .chip, .badge, .avatar, .selected, .disabled, .primary, .danger, .muted, .ok, .warn, .fail, .info { padding: 0 }\n" });

		var document = (MockupDocument)With(registry).Parse("mockup\npreset: brand\nbody:\n  - Card: { text: Ship }\n");
		var bare = (MockupDocument)With(minimal).Parse("mockup\npreset: bare\nbody:\n  - Card: { text: Ship }\n");

		Classed(Nodes(document), "card-headline").Style.Color.Fields().Should().Be(MockupValues.Rgb(0xaa0000));
		bare.Drawn[0].Classes.Should().Equal(["card"]);
	}

	[VerifyTest]
	[Row("wireframe", 0xc2c2c2, 0x5a5a5a)]
	[Row("clean", 0xf5f7fa, 0x20242b)]
	public void InADarkLookTheComponentsTakeThePresetsDarkColours(string preset, int light, int dark)
	{
		var document = (MockupDocument)Mockup.Default.Parse($"mockup\npreset: {preset}\nbody:\n  - NavigationRail:\n      - NavigationDestination.selected: {{ text: Plans }}\n");

		Classed(Nodes(document), "navigation-destination-active-indicator").Style.Background.Fields().Should().Be(MockupValues.Rgb(light));
		Classed(Nodes(document, dark: true), "navigation-destination-active-indicator").Style.Background.Fields().Should().Be(MockupValues.Rgb(dark));
	}

	private sealed class Symbols : IIconProvider
	{
		private static readonly MermaidIcon Icon = new("<path d=\"M0 0h16v16H0z\" fill=\"currentColor\"/>");

		public MermaidIcon? GetIcon(string name) => name is "material-symbols:add" or "material-symbols:check" ? Icon : null;
	}

	private static MockupLayout Layout(string source, IIconProvider icons, bool dark = false)
	{
		var document = (MockupDocument)Mockup.Default.Parse(source);
		var styles = Mockup.Default.ResolveStyles(document);
		var context = new SplashTheMusical.Diagrams.DiagramRenderContext(styles.Config, "mermaid", TextMeasurer.Default, icons, [], ResourceLimits.Default);
		return (MockupLayout)Mockup.Module.LayoutDocument(document, context);
	}

	[VerifyTest]
	[Row("wireframe")]
	[Row("clean")]
	public void AButtonWithABareIconNameDrawsTheIconBesideItsLabel(string preset)
	{
		var source = $"mockup\npreset: {preset}\nbody:\n  - Button: {{ icon: add, text: New plan }}\n";
		var diagnostics = new List<MermaidDiagnostic>();
		var mermaid = new Mermaid(Options, [Mockup.Module], icons: new Symbols());

		var svg = mermaid.RenderSvg(source, new RenderOptions { Diagnostics = diagnostics });
		var button = Layout(source, new Symbols()).Root.Children[0];

		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		svg.Should().Contain("fill=\"currentColor\"");
		svg.Should().NotContain("#087ebf");
		var (icon, label) = (button.Children[0], button.Children[1]);
		(icon.Tag, label.Tag).Should().Be(("icon", "span"));
		icon.Box.BoxWidth.Should().BeGreaterThan(0);
		(icon.Box.X + icon.Box.BoxWidth).Should().BeLessThan(label.Box.X);
		(icon.Box.Y + (icon.Box.BoxHeight / 2)).Should().BeApproximately(label.Box.Y + (label.Box.BoxHeight / 2), 0.5);
	}

	[VerifyTest]
	public void ABareIconNameTheHostLacksInEveryPackIsAWarningThatNamesMaterialSymbols()
	{
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = Mockup.Default.RenderSvg("mockup\nbody:\n  - Button: { icon: nothing, text: New plan }\n", new RenderOptions { Diagnostics = diagnostics });

		var warning = Single(diagnostics);
		(warning.Code, warning.Message).Should().Be(("UnknownIcon", "The icon 'nothing' is not one the host gives, so it is drawn as the unknown icon. A name is the pack's prefix and the icon's name, such as mdi:magnify, and a name without a prefix is one of material-symbols, as add is material-symbols:add."));
		svg.Should().Contain("#087ebf");
	}

	private const string Inputs = """
		mockup
		preset: PRESET
		body:
		  - TextField: { text: Name, placeholder: Your name }
		  - TextField: { text: Name, value: Alex Morgan }
		  - Checkbox: Email me
		  - Checkbox: { text: Email me, checked: "true" }
		  - Radio: Weekly
		  - Radio: { text: Weekly, checked: "true" }
		  - Switch: Alerts
		  - Switch.selected: Alerts
		""";

	private static (double R, double G, double B, double A, bool Current) Variable(string preset, bool dark, string name) => MockupValues.Rgb(Convert.ToInt32(MockupPresets.Variables(preset, dark)[name][1..], 16));

	[VerifyTest]
	[Row("wireframe", false)]
	[Row("wireframe", true)]
	[Row("clean", false)]
	[Row("clean", true)]
	public void TheInputsDrawWithAndWithoutAValueInThePresetsLook(string preset, bool dark)
	{
		var source = Inputs.Replace("PRESET", preset, StringComparison.Ordinal);
		var diagnostics = new List<MermaidDiagnostic>();
		var document = (MockupDocument)Mockup.Default.Parse(source);

		var svg = Mockup.Default.RenderSvg((dark ? "---\nconfig:\n  theme: dark\n---\n" : "") + source, new RenderOptions { Diagnostics = diagnostics });
		var nodes = Nodes(document, dark);
		var root = Layout(source, IconRegistry.Default).Root;

		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		svg.Should().Contain(">Your name</text>");
		svg.Should().Contain(">Alex Morgan</text>");
		var (empty, filled) = (root.Children[0].Children[0].Children[0], root.Children[1].Children[0].Children[0]);
		(empty.Children[1].Element!.Value, filled.Children[1].Element!.Value).Should().Be(("", "Alex Morgan"));
		filled.Children[0].Box.Y.Should().BeLessThan(filled.Children[1].Box.Y);
		root.Children.Skip(2).Take(4).Select(box => box.Children[0].Element!.Checked).Should().Equal([false, true, false, true]);
		var accent = Variable(preset, dark, "--accent");
		var checks = nodes.Where(node => node.Element?.Classes.Contains("checkbox-container") == true || node.Element?.Classes.Contains("radio-icon") == true).ToList();
		checks.Select(node => node.Style.Background.Fields() == accent).Should().Equal([false, true, false, true]);
		var tracks = nodes.Where(node => node.Element?.Classes.Contains("switch-track") == true).ToList();
		(tracks[0].Style.Background.Fields(), tracks[1].Style.Background.Fields()).Should().Be((Variable(preset, dark, "--surface"), accent));
		var (off, on) = (root.Children[6].Children[0], root.Children[7].Children[0]);
		off.Children[0].Box.X.Should().BeLessThan(on.Children[0].Box.X);
		(on.Children[0].Box.X + on.Children[0].Box.BoxWidth).Should().BeGreaterThan(on.Box.BoxWidth - 4);
		(off.Children[0].Box.X + off.Children[0].Box.BoxWidth).Should().BeLessThan(on.Box.BoxWidth / 2);
	}
}
