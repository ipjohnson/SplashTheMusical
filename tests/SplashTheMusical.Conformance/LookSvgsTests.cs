using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Looks;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Writes STM's two outputs of flowcharts and of the diagrams of <see cref="LookCases"/> in <see cref="TestLook"/>, of
/// <see cref="LookSpread"/> in each of <see cref="StmLook.All"/>, and of <see cref="SchemeCases"/> in four built-in
/// colour schemes and one of two colours, as a corpus of their own, for <c>tools/oracle/same-picture.mjs</c>, and each
/// in the mermaid.js look to <c>mermaid-svg</c> beside them. mermaid.js has no such look, so the cases are not in the
/// corpus.
/// </summary>
public class LookSvgsTests
{
	/// <summary>The environment variable that names the folder <c>mise run same-picture-looks</c> writes to.</summary>
	public const string FolderVariable = "STM_LOOK_SVG_DIR";

	/// <summary>A scheme a host makes from a background and a foreground alone.</summary>
	public static readonly ColorSchemeLook TwoColours = new("two-colours", new ColorScheme("#fdfcf8", "#2b2b2b"));

	/// <summary>The schemes <see cref="SchemeCases"/> are drawn in: two light and two dark built-in ones, and <see cref="TwoColours"/>.</summary>
	public static readonly string[] Schemes =
		["scheme-zinc-light", "scheme-solarized-light", "scheme-nord", "scheme-tokyo-night", TwoColours.Name];

	/// <summary>The cases of the test look, by the name each has under the folder's <c>corpus</c>, <c>svg</c> and <c>attribute-svg</c>.</summary>
	public static readonly (string Name, string Source)[] TestLookCases =
	[
		("test-look/flowchart", "flowchart TD\n  A[Start] --> B{Ready?}\n  B -->|yes| C([Done])\n  B -->|no| D[(Store)]\n  D -.-> A\n  class A,C done\n"),
		("test-look/flowchart-classdef", "flowchart LR\n  A[Start] ==> B[Done]\n  B --> C((End))\n  class B done\n  classDef done fill:#f9f,stroke:#333,stroke-width:4px\n"),
		("test-look/flowchart-subgraph", "flowchart TD\n  subgraph one [Group]\n    A[Start] --> B[Next]\n  end\n  B --> C[Done]\n  class C done\n"),
		.. LookCases.All.Select(c => ("test-look/" + c.Name, c.Source)),
	];

	/// <summary>The cases of the colour schemes, each with the scheme it is drawn in.</summary>
	public static readonly (string Name, string Look, string Source)[] SchemeLookCases =
	[
		.. Schemes.SelectMany(scheme => SchemeCases.All.Select(c => (scheme + "/" + c.Name, scheme, c.Source))),
	];

	/// <summary>Every case, each with the look it is drawn in.</summary>
	public static readonly (string Name, string Look, string Source)[] Cases =
	[
		.. TestLookCases.Select(c => (c.Name, TestLook.LookName, c.Source)),
		.. StmLook.All.SelectMany(look => LookSpread.Cases(CorpusCheck.CorpusRoot).Select(c => (look.Name + "/" + c.Name, look.Name, c.Source))),
		.. SchemeLookCases,
	];

	/// <summary>Each of <see cref="StmLook.All"/> with <see cref="LookOptions.CompactOutput"/> off, by the name of the look.</summary>
	private static readonly Dictionary<string, PlainLook> PlainLooks = StmLook.All.ToDictionary(l => l.Name, l => new PlainLook(l), StringComparer.Ordinal);

	private static readonly Mermaid MermaidJsLook = new(new MermaidOptions { Look = StmFactsProvider.OracleLook, DagreForElk = true }, [Mockup.Module]);

	private static readonly Mermaid Stylesheet = new(new MermaidOptions { Look = StmFactsProvider.OracleLook, DagreForElk = true, Limits = ResourceLimits.Unlimited }, [Mockup.Module], looks: [TestLook.Instance, TwoColours, .. PlainLooks.Values]);

	private static readonly Mermaid Attributes = new(
		new MermaidOptions { Look = StmFactsProvider.OracleLook, DagreForElk = true, Limits = ResourceLimits.Unlimited, Output = SvgOutput.Attributes },
		[Mockup.Module],
		looks: [TestLook.Instance, TwoColours, .. PlainLooks.Values]);

	[VerifyTest]
	public void TheTestLookChangesEachCase()
	{
		foreach (var (name, source) in TestLookCases)
		{
			var options = new RenderOptions { Look = TestLook.LookName };
			var svg = Stylesheet.RenderSvg(source, options);
			svg.Should().NotBe(MermaidJsLook.RenderSvg(source), $"{name} draws as in the mermaid.js look");

			// A treemap, a radar chart and a timeline paint the colour scale and a venn diagram its sets with venn1 to venn8,
			// which the base theme derives from the primary colour, not the colour itself. A kanban board lightens the colour
			// scale for its columns and outlines its cards with nodeBorder, which the base theme takes from the primary border
			// colour. A Wardley map paints with its wardley variables, and its labels take the primary text colour. A
			// mockup's chip and img take the look's node fill, which it writes as rgb(). A figure's plain card is not in the
			// theme's node colour, and its path or its traced case is in the line colour. A data document's outline has the
			// look's border round its frame, and its node fill only under the breadcrumbs and the pager's arrows, which a
			// document drawn whole does not have.
			var colour = name.EndsWith("/mockup", StringComparison.Ordinal) ? LookCases.MockupPrimaryColor
				: name.EndsWith("/treemap", StringComparison.Ordinal) || name.EndsWith("/radar", StringComparison.Ordinal)
				|| name.EndsWith("/timeline", StringComparison.Ordinal)
				? Stylesheet.ResolveStyles("treemap", options).Config.ThemeVariables!["cScale0"]!.String
				: name.EndsWith("/venn", StringComparison.Ordinal)
					? Stylesheet.ResolveStyles(Stylesheet.Parse(source), options).Config.ThemeVariables!["venn1"]!.String
					: name.EndsWith("/kanban", StringComparison.Ordinal) || name.EndsWith("/data", StringComparison.Ordinal)
						? TestLook.PrimaryBorderColor
						: name.EndsWith("/wardley", StringComparison.Ordinal)
							? Stylesheet.ResolveStyles("wardley", options).Config.ThemeVariables!["primaryTextColor"]!.String
							: name.EndsWith("/figure", StringComparison.Ordinal) || name.EndsWith("/figure-questions", StringComparison.Ordinal)
								? TestLook.LineColor
								: TestLook.PrimaryColor;
			svg.Should().Contain(colour, $"{name} lacks the look's colour {colour}");
		}
	}

	[VerifyTest]
	public void EachSchemeColoursItsCases()
	{
		foreach (var (name, look, source) in SchemeLookCases)
		{
			var options = new RenderOptions { Look = look };
			var svg = Stylesheet.RenderSvg(source, options);
			var colour = Stylesheet.ResolveStyles(Stylesheet.Parse(source), options).Config.ThemeVariables!["mainBkg"]!.String;
			svg.Should().NotBe(MermaidJsLook.RenderSvg(source), $"{name} draws as in the mermaid.js look");
			svg.Should().Contain(colour, $"{name} lacks the scheme's node colour {colour}");
		}
	}

	/// <summary><c>mise run same-picture-looks</c> runs this with <see cref="FolderVariable"/> set. Otherwise it writes nothing.</summary>
	[VerifyTest]
	public void WritesTheTestLookWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(FolderVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}

		foreach (var (name, look, source) in Cases)
		{
			var options = new RenderOptions { Look = look };
			Write(Path.Combine(folder, "corpus", name + ".mmd"), source);
			Write(Path.Combine(folder, "corpus", name + ".facts.txt"), "accept\tyes\n");
			Write(Path.Combine(folder, "svg", name + ".svg"), Stylesheet.RenderSvg(source, options));
			Write(Path.Combine(folder, "attribute-svg", name + ".svg"), Attributes.RenderSvg(source, options));
			Write(Path.Combine(folder, "mermaid-svg", name + ".svg"), MermaidJsLook.RenderSvg(source));

			// STM's looks write the compact output, and mise run same-picture-looks holds it to the output without it.
			var plain = new RenderOptions { Look = PlainLooks.TryGetValue(look, out var without) ? without.Name : look };
			Write(Path.Combine(folder, "plain-svg", name + ".svg"), Stylesheet.RenderSvg(source, plain));
			Write(Path.Combine(folder, "plain-attribute-svg", name + ".svg"), Attributes.RenderSvg(source, plain));
		}

		// The background each of STM's looks is drawn on, for tools/oracle/look-sheets.mjs.
		Write(Path.Combine(folder, "looks.txt"), string.Concat(StmLook.All.Select(l => $"{l.Name}\t{l.Background}\n")));

		Directory.GetFiles(folder, "*.svg", SearchOption.AllDirectories).Should().HaveCount(Cases.Length * 5);
	}

	/// <summary>STM's own looks turn <see cref="LookOptions.CompactOutput"/> on, and their SVGs differ from those of the look with it off.</summary>
	[VerifyTest]
	public void StmsLooksWriteTheCompactOutput()
	{
		foreach (var look in StmLook.All)
		{
			var source = LookSpread.Cases(CorpusCheck.CorpusRoot).First().Source;
			var compact = Stylesheet.RenderSvg(source, new RenderOptions { Look = look.Name });
			var plain = Stylesheet.RenderSvg(source, new RenderOptions { Look = PlainLooks[look.Name].Name });
			look.Options.CompactOutput.Should().BeTrue(look.Name);
			compact.Length.Should().BeLessThan(plain.Length, look.Name);
		}
	}

	/// <summary>A look of <see cref="StmLook.All"/> with <see cref="LookOptions.CompactOutput"/> off, named with <c>-plain</c>.</summary>
	private sealed class PlainLook(StmLook look) : IDiagramLook, ILookRules
	{
		public string Name { get; } = look.Name + "-plain";

		public MermaidValue? ConfigDefaults => look.ConfigDefaults;

		public Themes.IThemeProvider? Themes => look.Themes;

		public IReadOnlyList<LookClass> Classes => look.Classes;

		public LookOptions Options { get; } = look.Options with { CompactOutput = false };

		public IReadOnlyList<Rendering.CssRule> TypeRules(string diagramType, Config.MermaidConfig config) => look.TypeRules(diagramType, config);
	}

	private static void Write(string path, string text)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		File.WriteAllText(path, text);
	}
}
