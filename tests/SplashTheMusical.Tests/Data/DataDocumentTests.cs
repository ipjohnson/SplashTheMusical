using SplashTheMusical.Benchmarks;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Data;
using SplashTheMusical.Icons;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Data;

/// <summary>The data documents of <see cref="DataModule"/>: their reading, their levels, their focus and their frame.</summary>
public class DataDocumentTests
{
	[VerifyTest]
	[Row("json\n{}\n", "Json")]
	[Row("yaml\na: 1\n", "Yaml")]
	[Row("toml\na = 1\n", "Toml")]
	[Row("%% a comment\n\ntoml  \r\na = 1\r\n", "Toml")]
	public void TheKeywordLineNamesTheFormat(string source, string format)
	{
		var document = Mermaid.Default.Parse(source);

		document.DiagramType.Should().Be("data");
		NotNull(document as DataDocument).Format.ToString().Should().Be(format);
	}

	[VerifyTest]
	[Row("jsonx\n{}\n")]
	[Row("yamls: 1\n")]
	public void AKeywordThatGoesOnIsNotADataDocument(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[VerifyTest]
	public void AKeywordLineHoldsOnlyTheKeyword()
	{
		Mermaid.Default.TryParse("json {\"a\": 1}\n", out _, out var diagnostics).Should().BeFalse();

		var error = Single(diagnostics);
		error.Message.Should().Contain("holds only 'json'");
		(error.Line, error.Column).Should().Be((1, 6));
	}

	[VerifyTest]
	[Row("json\n{\n  \"a\": 1,\n  \"b\" 2\n}\n", 4)]
	[Row("yaml\na: 1\nb: [1, 2\n", 3)]
	[Row("toml\na = 1\nb = \n", 3)]
	public void AProblemNamesItsLineInTheDiagram(string source, int line)
	{
		var withFrontMatter = "---\ntitle: T\n---\n" + source;

		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();
		Mermaid.Default.TryParse(withFrontMatter, out _, out var shifted).Should().BeFalse();

		diagnostics.First(d => d.Severity == DiagnosticSeverity.Error).Line.Should().Be(line);
		shifted.First(d => d.Severity == DiagnosticSeverity.Error).Line.Should().Be(line + 3);
	}

	[VerifyTest]
	public void AMapsRowsAreItsKeysWithTheirTypesAndPreviews()
	{
		var level = Level("json\n{\"name\": \"splash\", \"size\": 12.5, \"ok\": true, \"none\": null, \"owner\": {\"id\": 1}, \"tags\": [\"a\", \"b\"], \"empty\": {}, \"schema\": {\"$ref\": \"#/x\"}}\n");

		level.Title.Should().Be("root");
		level.Note.Should().Be("JSON · object · 8 keys");
		Rows(level).Should().Equal(
		[
			"name string \"splash\" Leaf",
			"size number 12.5 Leaf",
			"ok boolean true Leaf",
			"none null null Leaf",
			"owner object { id: 1 } Child",
			"tags array [ \"a\", \"b\" ] Child",
			"empty object {} Leaf",
			"schema object { $ref: \"#/x\" } Child",
		]);
	}

	[VerifyTest]
	[Row("json\n{\"a\": {\"street\": \"12 Harbour Rd\", \"city\": \"Lund\"}}\n", "{ street: \"12 Harbour Rd\", city: \"Lund\" }")]
	[Row("json\n{\"a\": [\"books\", \"coffee\"]}\n", "[ \"books\", \"coffee\" ]")]
	[Row("json\n{\"a\": [1.5, true, null, \"\", \"1\"]}\n", "[ 1.5, true, null, \"\", \"1\" ]")]
	[Row("json\n{\"a\": []}\n", "[]")]
	[Row("json\n{\"a\": {\"b\": {}, \"c\": [], \"d\": {\"e\": {}, \"f\": []}}}\n", "{ b: {}, c: [], d: { e: {}, f: [] } }")]
	[Row("json\n{\"a\": {\"ada\": {\"role\": \"owner\", \"since\": {\"year\": 2019}, \"days\": [1, 2]}}}\n", "{ ada: { role: \"owner\", since: { 1 key }, days: [ 2 items ] } }")]
	[Row("json\n{\"a\": {\"\": 1, \" b\": 2, \"c d\": 3, \"e,f\": 4, \"g:\": 5, \"h\\\"\": 6, \"[i]\": 7, \"j.k-l\": 8}}\n", "{ \"\": 1, \" b\": 2, c d: 3, \"e,f\": 4, \"g:\": 5, \"h\\\"\": 6, \"[i]\": 7, j.k-l: 8 }")]
	[Row("json\n{\"a\": [\"say \\\"hi\\\"\", \"c:\\\\x\", \"one\\ttwo\", \"one\\ntwo\"]}\n", "[ \"say \\\"hi\\\"\", \"c:\\\\x\", \"one\\ttwo\", \"one…\" ]")]
	[Row("toml\n[a]\nday = 2026-12-24\nat = 2026-12-23T10:00:00Z\nratio = 2.0\n", "{ day: 2026-12-24, at: 2026-12-23T10:00:00Z, ratio: 2.0 }")]
	[Row("yaml\na: {base: &base {replicas: 3}, web: *base, one: &one 1, again: *one}\n", "{ base: { replicas: 3 }, web: *base, one: 1, again: *one }")]
	public void ARowOfAMapOrAListShowsItsContent(string source, string preview) =>
		Level(source).Rows[0].Preview.Should().Be(preview);

	[VerifyTest]
	public void APreviewStopsAtItsLengthWithAnEllipsis()
	{
		var items = string.Join(", ", Enumerable.Range(0, 5000));
		var faces = string.Join("", Enumerable.Repeat("😀", 30));
		var key = new string('k', 3000);

		Level($"json\n{{\"a\": [{items}]}}\n").Rows[0].Preview.Should().Be(("[ " + items)[..DataLevels.PreviewLength].TrimEnd() + "…");
		Level($"json\n{{\"a\": {{\"{key}\": 1}}}}\n").Rows[0].Preview.Should().Be("{ " + key[..(DataLevels.PreviewLength - 2)] + "…");
		foreach (var pad in new[] { "", "x" })
		{
			var preview = NotNull(Level($"json\n{{\"{pad}a\": {{\"{pad}\": \"{faces}\", \"b\": \"{faces}\", \"c\": \"{faces}\", \"d\": \"{faces}\"}}}}\n").Rows[0].Preview);
			preview.Should().EndWith("…");
			preview.EnumerateRunes().Any(r => r == System.Text.Rune.ReplacementChar).Should().BeFalse();
		}
	}

	[VerifyTest]
	public void ARowKnowsTheRowsOfItsLevelWithoutBuildingIt()
	{
		var rows = Level("yaml\nbase: &base {a: 1, b: 2}\nweb: *base\nlist: [1, 2, 3]\none: 1\nempty: []\ntext: |\n  one\n  two\n").Rows;

		rows.Select(r => r.LevelRows).Should().Equal([2, 2, 3, null, 0, null]);
	}

	[VerifyTest]
	public void TheDocumentOfTheBenchmarkHasItsLinesAndDraws()
	{
		var source = DataBenchmarks.Document();

		source.Count(c => c == '\n').Should().Be(DataBenchmarks.Lines + 1);
		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeTrue();
		diagnostics.Should().BeEmpty();
		Crumbs(Mermaid.Default.RenderSvg(document!, new RenderOptions { Focus = "orders > 600" })).Should().Equal(["root", "orders", "600"]);
	}

	[VerifyTest]
	public void AListsRowsAreItsItemsFromZeroAndARowDrillsIntoAMapOrAList()
	{
		var layout = Layout("json\n{\"bin\": [{\"name\": \"stm\", \"path\": \"src/main.rs\"}, {\"name\": \"viewer\"}]}\n", "bin > 0");

		layout.View.Trail.Crumbs().Should().Equal(["root", "bin", "0"]);
		Rows(layout.View.Trail.LevelAt(1)).Should().Equal(["0 object { name: \"stm\", path: \"src/main.rs\" } Child", "1 object { name: \"viewer\" } Child"]);
		Rows(layout.View.Trail.Level).Should().Equal(["name string \"stm\" Leaf", "path string \"src/main.rs\" Leaf"]);
		layout.View.Trail.Focus().Should().Be("bin > 0");
	}

	[VerifyTest]
	public void ARefStringInJsonIsDrawnAsAString()
	{
		var level = Layout("json\n{\"schema\": {\"$ref\": \"#/components/schemas/Plan\"}}\n", "schema").View.Trail.Level;

		var row = Single(level.Rows);
		row.Kind.Should().Be(LevelRowKind.Leaf);
		(row.Name, row.Type, row.Preview).Should().Be(("$ref", "string", "\"#/components/schemas/Plan\""));
	}

	[VerifyTest]
	public void ALongStringIsCutWithAnEllipsisAndItsTextIsALevelOfItsOwn()
	{
		var text = string.Join(' ', Enumerable.Repeat("seventeen", 12));
		var layout = Layout($"json\n{{\"about\": \"{text}\", \"lines\": \"one\\ntwo\"}}\n", "about");

		var rows = layout.View.Trail.LevelAt(0).Rows;
		rows[0].Preview.Should().Be("\"" + text[..DataNode.LongText].TrimEnd() + "…\"");
		rows[0].Kind.Should().Be(LevelRowKind.Child);
		rows[1].Preview.Should().Be("\"one…\"");
		rows[1].Kind.Should().Be(LevelRowKind.Child);
		var level = layout.View.Trail.Level;
		level.Note.Should().Be($"string · {text.Length} characters");
		level.Rows.Select(r => r.Name).Should().Equal([string.Join(' ', Enumerable.Repeat("seventeen", 7)), string.Join(' ', Enumerable.Repeat("seventeen", 5))]);
		level.Rows.All(r => r.Name.Length <= DataLevels.LineLength).Should().BeTrue();
		Layout($"json\n{{\"lines\": \"one\\n\\ntwo\\n\"}}\n", "lines").View.Trail.Level.Rows.Select(r => r.Name).Should().Equal(["one", "", "two"]);
	}

	[VerifyTest]
	public void AWordLongerThanALineIsBrokenAtTheLine()
	{
		var word = new string('x', DataLevels.LineLength + 10);

		var level = Layout($"json\n{{\"word\": \"{word}\"}}\n", "word").View.Trail.Level;

		level.Rows.Select(r => r.Name.Length).Should().Equal([DataLevels.LineLength, 10]);
	}

	[VerifyTest]
	public void TomlTypesAreNamedAsTomlNamesThem()
	{
		var level = Level("""
			toml
			title = "Plans"
			count = 0x10
			ratio = inf
			whole = 2.0
			at = 2026-12-23T10:00:00Z
			local = 2026-12-23T10:00:00
			day = 2026-12-23
			time = 10:00:00
			owner = { name = "Ada" }
			build.jobs = 8

			[package]
			name = "splash"

			[[bin]]
			name = "stm"
			""");

		Rows(level).Should().Equal(
		[
			"title string \"Plans\" Leaf",
			"count integer 16 Leaf",
			"ratio float inf Leaf",
			"whole float 2.0 Leaf",
			"at offset date-time 2026-12-23T10:00:00Z Leaf",
			"local local date-time 2026-12-23T10:00:00 Leaf",
			"day local date 2026-12-23 Leaf",
			"time local time 10:00:00 Leaf",
			"owner inline table { name: \"Ada\" } Child",
			"build table { jobs: 8 } Child",
			"package table { name: \"splash\" } Child",
			"bin array of tables [ { name: \"stm\" } ] Child",
		]);
	}

	[VerifyTest]
	public void YamlScalarsAreNamedAsTheJsonSchemaResolvesThem()
	{
		var level = Level("yaml\na: 1.50\nb: yes\nc: ~\nd: .inf\ne: [1, 2]\nf: {g: 1}\n");

		Rows(level).Should().Equal(
		[
			"a number 1.5 Leaf",
			"b string \"yes\" Leaf",
			"c null null Leaf",
			"d number .inf Leaf",
			"e sequence [ 1, 2 ] Child",
			"f mapping { g: 1 } Child",
		]);
	}

	[VerifyTest]
	public void AYamlAliasIsARowThatRefersToItsAnchoredNode()
	{
		const string Source = "yaml\nbase: &base\n  replicas: 3\n  image: web\nweb:\n  settings: *base\nscalar: &one 1\nagain: *one\n";

		var top = Layout(Source, null).View.Trail.Level;
		var layout = Layout(Source, "web > settings");

		var anchored = top.Rows[0];
		anchored.Badges.Select(badge => (badge.Text, badge.Tone)).Should().Equal([("&base", LevelTone.Teal)]);
		anchored.Kind.Should().Be(LevelRowKind.Child);
		var alias = Single(layout.View.Trail.LevelAt(1).Rows);
		alias.Kind.Should().Be(LevelRowKind.Reference);
		alias.Reference.Should().Be("&base");
		alias.Badges.Select(badge => (badge.Text, badge.Tone)).Should().Equal([("*base", LevelTone.Teal)]);
		(alias.Type, alias.Preview).Should().Be(("mapping", "{ replicas: 3, image: \"web\" }"));
		layout.View.Trail.Crumbs().Should().Equal(["root", "web", "&base"]);
		Rows(layout.View.Trail.Level).Should().Equal(["replicas number 3 Leaf", "image string \"web\" Leaf"]);
		var scalar = top.Rows[3];
		scalar.Kind.Should().Be(LevelRowKind.Leaf);
		(scalar.Type, scalar.Preview).Should().Be(("number", "1"));
		scalar.Badges.Select(badge => (badge.Text, badge.Tone)).Should().Equal([("*one", LevelTone.Teal)]);
	}

	[VerifyTest]
	public void AFocusNamesAReferenceRowByItsDefinitionToo()
	{
		var layout = Layout("yaml\nbase: &base {a: 1}\nweb: *base\n", "&base");

		layout.View.Trail.Crumbs().Should().Equal(["root", "&base"]);
	}

	[VerifyTest]
	public void AnAnchorNameGivenAgainIsADefinitionOfItsOwn()
	{
		const string Source = "yaml\nfirst: &a {x: 1}\nuse1: *a\nsecond: &a {y: 2, z: 3}\nuse2: *a\n";

		var rows = Layout(Source, null).View.Trail.Level.Rows;

		rows[1].Reference.Should().Be("&a");
		rows[3].Reference.Should().Be("&a (2)");
		Rows(Layout(Source, "use2").View.Trail.Level).Should().Equal(["y number 2 Leaf", "z number 3 Leaf"]);
	}

	[VerifyTest]
	public void AYamlStreamOfSeveralDocumentsHasATopLevelThatListsThem()
	{
		const string Source = "yaml\nkind: Deployment\n---\nkind: Service\nspec: {port: 80}\n---\nplain\n";

		var layout = Layout(Source, "1 > spec");

		var top = layout.View.Trail.LevelAt(0);
		top.Note.Should().Be("YAML · 3 documents");
		Rows(top).Should().Equal(["0 mapping { kind: \"Deployment\" } Child", "1 mapping { kind: \"Service\", spec: { port: 80 } } Child", "2 string \"plain\" Leaf"]);
		layout.View.Trail.LevelAt(1).Title.Should().Be("document 1");
		layout.View.Trail.Crumbs().Should().Equal(["root", "1", "spec"]);
	}

	[VerifyTest]
	public void OneYamlDocumentIsTheTopLevelItself()
	{
		Level("yaml\n---\na: 1\n").Note.Should().Be("YAML · mapping · 1 key");
		Level("yaml\n").Rows.Should().BeEmpty();
	}

	[VerifyTest]
	public void AScalarRootIsOneRow() =>
		Rows(Level("json\n42\n")).Should().Equal(["value number 42 Leaf"]);

	[VerifyTest]
	public void AKeyThatRepeatsInJsonIsAWarningAndBothRowsShow()
	{
		var document = Mermaid.Default.Parse("json\n{\"a\": 1, \"a\": 2}\n");

		Mermaid.Default.TryParse("json\n{\"a\": 1, \"a\": 2}\n", out _, out var diagnostics).Should().BeTrue();
		Single(diagnostics).Severity.Should().Be(DiagnosticSeverity.Warning);
		Rows(Layout(document, null).View.Trail.Level).Should().Equal(["a number 1 Leaf", "a number 2 Leaf"]);
	}

	[VerifyTest]
	public void TheWriterWritesTheKeywordAndTheDocumentWithLineFeeds()
	{
		var document = Mermaid.Default.Parse("---\ntitle: T\n---\ntoml\r\n# kept\r\na = 1");

		NotNull(document as DataDocument).Text.Should().Be("# kept\na = 1\n");
		Mermaid.Default.Write(document).Should().Be("---\ntitle: T\n---\ntoml\n# kept\na = 1\n");
	}

	[VerifyTest]
	public void ADocumentAHostBuiltIsReadWhenItIsDrawn()
	{
		var document = new DataDocument { Format = DataFormat.Yaml, Text = "a: {b: 1}\n" };
		var broken = new DataDocument { Format = DataFormat.Json, Text = "{" };

		Mermaid.Default.Write(document).Should().Be("yaml\na: {b: 1}\n");
		Layout(document, "a").View.Trail.Crumbs().Should().Equal(["root", "a"]);
		Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(broken));
	}

	[VerifyTest]
	public void TheRenderOptionsFocusComesBeforeTheConfigs()
	{
		const string Source = "---\nconfig:\n  data:\n    focus: a > b\n---\njson\n{\"a\": {\"b\": {\"c\": 1}}, \"d\": [1]}\n";

		Crumbs(Mermaid.Default.RenderSvg(Source)).Should().Equal(["root", "a", "b"]);
		Crumbs(Mermaid.Default.RenderSvg(Source, new RenderOptions { Focus = "d" })).Should().Equal(["root", "d"]);
	}

	[VerifyTest]
	public void AFocusThatNamesNoLevelIsAWarningAndTheTopLevelIsDrawn()
	{
		var warnings = new List<MermaidDiagnostic>();

		var svg = Mermaid.Default.RenderSvg("json\n{\"a\": 1}\n", new RenderOptions { Focus = "a > b", Diagnostics = warnings });

		Crumbs(svg).Should().BeEmpty();
		Single(warnings).Message.Should().Contain("The row 'a' of root opens no level.");
	}

	[VerifyTest]
	public void TheConfigSetsTheFrame()
	{
		var svg = Mermaid.Default.RenderSvg("---\nconfig:\n  data:\n    width: 480\n    height: 300\n    rows: 4\n---\njson\n[1, 2, 3, 4, 5]\n");

		svg.Should().Contain("viewBox=\"0 0 480 272\"");
		svg.Should().Contain(">1–4 of 5<");
	}

	[VerifyTest]
	[Row("    width: 100\n", "too small")]
	[Row("    rows: 2.5\n", "a whole number of rows")]
	[Row("    rows: 30\n", "too small")]
	public void AFrameTooSmallIsAWarningAndTheDefault(string block, string why)
	{
		var warnings = new List<MermaidDiagnostic>();

		var svg = Mermaid.Default.RenderSvg("---\nconfig:\n  data:\n" + block + "---\njson\n[1]\n", new RenderOptions { Diagnostics = warnings });

		svg.Should().Contain("viewBox=\"0 0 640 72\"");
		Single(warnings).Message.Should().Contain(why);
	}

	[VerifyTest]
	public void TheBlockKeepsOnlyItsOwnKeysAndASecureKeyStaysTheSites()
	{
		var config = MermaidConfig.Resolve(null, Mermaid.Default.Parse("---\nconfig:\n  data:\n    width: 500\n    focus: a > b\n    rows: many\n    other: 1\n---\njson\n{}\n"), "data");
		var secured = new Mermaid(new MermaidOptions { SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["secure"] = MermaidValue.FromItems([MermaidValue.FromString("focus")]) }) });

		config.Level.Width.Should().Be(500);
		config.Level.Focus.Should().Be("a > b");
		config.Level.Rows.Should().BeNull();
		Crumbs(secured.RenderSvg("---\nconfig:\n  data:\n    focus: a\n---\njson\n{\"a\": [1]}\n")).Should().BeEmpty();
		ReferenceEquals(MermaidConfig.Resolve(null, Mermaid.Default.Parse("json\n{}\n"), "data").Level, LevelConfig.Default).Should().BeTrue();
	}

	[VerifyTest]
	public void BothOutputsDrawTheLevel()
	{
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("toml\n[package]\nname = \"splash\"\n", new RenderOptions { Output = output, SvgId = "d" }));

			svg.Should().Contain("id=\"d-row-0\"");
			svg.Should().Contain(">package<");
		}
	}

	private static Level Level(string source) => Layout(source, null).View.Trail.Level;

	private static LevelLayout Layout(string source, string? focus) => Layout(Mermaid.Default.Parse(source), focus);

	private static LevelLayout Layout(MermaidDocument document, string? focus)
	{
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited) { Level = focus is null ? null : new LevelChoice(focus, null, null) };
		return (LevelLayout)DataModule.Instance.LayoutDocument(document, context);
	}

	private static List<string> Rows(Level level) => [.. level.Rows.Select(r => $"{r.Name} {r.Type} {r.Preview} {r.Kind}")];

	private static List<string> Crumbs(string svg)
	{
		var crumbs = new List<string>();
		var at = 0;
		while ((at = svg.IndexOf("-crumb-", at, StringComparison.Ordinal)) >= 0)
		{
			var text = svg.IndexOf("<text", at, StringComparison.Ordinal);
			var start = svg.IndexOf('>', text) + 1;
			crumbs.Add(svg[start..svg.IndexOf('<', start)]);
			at = start;
		}

		return crumbs;
	}
}
