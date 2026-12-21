using System.Buffers;
using System.Text;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Info;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Tests;

public class MermaidTests
{
	[VerifyTest]
	public void TheDefaultInstanceRendersInfo()
	{
		var svg = Mermaid.Default.RenderSvg("info");

		SvgDocuments.Checked(svg).Should().StartWith("<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"mermaid\" width=\"400\"");
		svg.Should().Contain("aria-roledescription=\"info\"");
		svg.Should().Contain("<style>#mermaid{font-family:");
		svg.Should().EndWith("<g/><g><text x=\"100\" y=\"40\" class=\"version\" font-size=\"32\" text-anchor=\"middle\">v12.3.0</text></g></svg>");
	}

	[VerifyTest]
	public void RenderingToABufferWritesTheSameUtf8()
	{
		var buffer = new ArrayBufferWriter<byte>();
		var document = Mermaid.Default.Parse("info");

		Mermaid.Default.RenderSvg(document, buffer);

		Encoding.UTF8.GetString(buffer.WrittenSpan).Should().Be(Mermaid.Default.RenderSvg(document));
	}

	[VerifyTest]
	public void RenderingToABufferAddsToWhatItHolds()
	{
		var buffer = new ArrayBufferWriter<byte>();
		buffer.Write("<!-- -->"u8);
		var document = Mermaid.Default.Parse("info");

		Mermaid.Default.RenderSvg(document, buffer);

		Encoding.UTF8.GetString(buffer.WrittenSpan).Should().Be("<!-- -->" + Mermaid.Default.RenderSvg(document));
	}

	[VerifyTest]
	public void RenderingToABufferOverTheOutputLimitThrows()
	{
		var document = Mermaid.Default.Parse("info");
		var limits = ResourceLimits.Default with { MaxOutputLength = 100 };

		var thrown = Throws<MermaidResourceLimitException>(() =>
			Mermaid.Default.RenderSvg(document, new ArrayBufferWriter<byte>(), new RenderOptions { Limits = limits }));

		thrown.LimitName.Should().Be(nameof(ResourceLimits.MaxOutputLength));
	}

	[VerifyTest]
	public void ARenderToABufferDoesNotHoldTheWholeSvgInTheScratch()
	{
		var pool = new MermaidBufferPool(maxRetained: 1);
		var mermaid = new Mermaid(bufferPool: pool);
		var document = mermaid.Parse("graph TD\n" + string.Join('\n', Enumerable.Range(0, 40).Select(i => $"A{i} --> A{i + 1}")));
		var buffer = new ArrayBufferWriter<byte>();

		mermaid.RenderSvg(document, buffer);

		var scratch = pool.Rent();
		scratch.Output.Capacity.Should().BeLessThan(buffer.WrittenCount / 2);
		scratch.Output.Sink.Should().BeNull();
		pool.Return(scratch);
		Encoding.UTF8.GetString(buffer.WrittenSpan).Should().Be(mermaid.RenderSvg(document));
	}

	[VerifyTest]
	public void AnAddedModuleAndAReplacedMeasurerAreUsed()
	{
		var measurer = new FixedMeasurer(123);
		var mermaid = new Mermaid(modules: [new BoxModule()], textMeasurer: measurer);

		var document = mermaid.Parse("%% a comment\nbox Hello");
		var svg = SvgDocuments.Checked(mermaid.RenderSvg(document));

		document.Should().BeOfType<BoxDocument>().Which.Label.Should().Be("Hello");
		svg.Should().Contain("<rect width=\"123\" height=\"20\"/>");
		svg.Should().Contain("aria-roledescription=\"box\"");
		measurer.Calls.Should().Be(1);
		mermaid.Write(document).Should().Be("box Hello\n");
		mermaid.RenderSvg("info").Should().Be(Mermaid.Default.RenderSvg("info"));
	}

	[VerifyTest]
	public void AnAddedModuleReplacesTheCoreModuleOfItsType()
	{
		var mermaid = new Mermaid(modules: [new BoxModule("info")]);

		mermaid.Parse("info").Should().BeOfType<BoxDocument>();
	}

	[VerifyTest]
	public void AReplacedThemeProviderComputesTheThemeVariables()
	{
		var themes = new CountingThemes();
		var mermaid = new Mermaid(themes: themes);

		mermaid.RenderSvg("%%{init: {\"theme\": \"forest\"}}%%\ninfo");

		themes.Names.Should().Contain("forest");
	}

	[VerifyTest]
	public async Task SixteenThreadsGetTheSameOutputFromOneInstance()
	{
		IMermaid mermaid = new Mermaid();
		string[] sources =
		[
			"info",
			"---\ntitle: T\nconfig:\n  theme: dark\n---\ninfo showInfo",
			"%%{init: {\"theme\": \"forest\", \"themeVariables\": {\"primaryColor\": \"#ff0000\"}}}%%\ninfo\naccTitle: A\naccDescr: B\n",
		];
		var expected = sources.Select(s => mermaid.RenderSvg(s)).ToArray();
		using var start = new Barrier(16);
		var threads = Enumerable.Range(0, 16)
			.Select(_ => Task.Factory.StartNew(
				() =>
				{
					start.SignalAndWait();
					var outputs = new List<string>();
					for (var i = 0; i < 20; i++)
					{
						outputs.AddRange(sources.Select(s => mermaid.RenderSvg(s)));
					}

					return outputs;
				},
				TaskCreationOptions.LongRunning))
			.ToArray();

		var results = await Task.WhenAll(threads);

		foreach (var outputs in results)
		{
			outputs.Should().Equal(Enumerable.Repeat(expected, 20).SelectMany(e => e));
		}
	}

	[VerifyTest]
	[Row("")]
	[Row("not a diagram")]
	[Row("info unsupported")]
	[Row("info: key: value")]
	[Row("info showInfo showInfo")]
	[Row("eventmodeling\ntitle a")]
	[Row("---\ntitle: [unclosed\n---\ninfo")]
	[Row("---\nnot closed\ninfo")]
	[Row("%%{init: {\"theme\": \"dark\"\ninfo")]
	public void TryParseReturnsFalseWithAnErrorAndDoesNotThrow(string source)
	{
		var parsed = Mermaid.Default.TryParse(source, out var document, out var diagnostics);

		parsed.Should().BeFalse();
		document.Should().BeNull();
		diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Should().NotBeEmpty();
	}

	[VerifyTest]
	public void TryParseReportsAnExceededLimitAsADiagnostic()
	{
		var options = new ParseOptions { Limits = ResourceLimits.Default with { MaxInputLength = 3 } };

		var parsed = Mermaid.Default.TryParse("info", out _, out var diagnostics, options);

		parsed.Should().BeFalse();
		diagnostics.Should().ContainSingle().Which.Message.Should().Contain("MaxInputLength");
	}

	[VerifyTest]
	public void ParseThrowsWithTheDiagnostics()
	{
		Action parse = () => Mermaid.Default.Parse("gitGraph\n  checkout nowhere\n");

		parse.Should().Throw<MermaidParseException>().Which.Diagnostics.Should().ContainSingle()
			.Which.Message.Should().Be("Trying to checkout branch which is not yet created. (Help try using \"branch nowhere\")");
	}

	[VerifyTest]
	public void RenderRefusesAThemeColourMermaidJsCannotRead()
	{
		const string Source = "%%{init: {\"theme\": \"base\", \"themeVariables\": {\"primaryColor\": \"411d4e\"}}}%%\nflowchart LR\n  A --> B";

		Action render = () => Mermaid.Default.RenderSvg(Source);

		render.Should().Throw<MermaidParseException>().Which.Diagnostics.Should().ContainSingle()
			.Which.Message.Should().Be("Unsupported color format: \"411d4e\"");
	}

	[VerifyTest]
	public void AThemeRefusesAColourKhromaCannotRead()
	{
		var overrides = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["primaryColor"] = MermaidValue.FromString("411d4e") });

		Action variables = () => MermaidThemes.Default.GetThemeVariables("base", overrides);

		variables.Should().Throw<MermaidFormatException>().Which.Message.Should().Be("Unsupported color format: \"411d4e\"");
	}

	[VerifyTest]
	public void RenderRefusesAFlowchartMermaidJssDagreCannotRank()
	{
		// mermaid.js 12.3.0 with layout: dagre throws in dagre's ranking, because the edge ends at subgraph B.
		const string Source = "---\nconfig:\n  layout: dagre\n---\nflowchart\nb-->B\nsubgraph O\nA\nend\nsubgraph B\nc\nend\nsubgraph A\nb\nB\nend\n";

		Action render = () => Mermaid.Default.RenderSvg(Source);

		render.Should().Throw<MermaidParseException>().Which.Diagnostics.Should().ContainSingle()
			.Which.Message.Should().Be("Cannot set properties of undefined (setting 'rank')");
	}

	[VerifyTest]
	public void RenderRefusesAFlowchartWhoseSubgraphHoldsItsOwnParent()
	{
		// TOP is a member of B2, which is a member of TOP, and graphlib's setParent refuses the cycle.
		const string Source = "flowchart\nsubgraph TOP\nsubgraph B2\nTOP-->f2\nend\nend\n";

		Action render = () => Mermaid.Default.RenderSvg(Source);

		render.Should().Throw<MermaidParseException>().Which.Diagnostics.Should().ContainSingle()
			.Which.Message.Should().Be("Setting TOP as parent of B2 would create a cycle");
	}

	[VerifyTest]
	[Row("---\nconfig:\n  layout: dagre\n---\nflowchart TD\n")]
	[Row("---\nconfig:\n  layout: dagre\n---\nswimlane-beta TD\n")]
	[Row("swimlane-beta TD\n")]
	public void RenderDrawsADiagramWhoseClusterOrderConstraintsCycle(string header)
	{
		// Swimlanes source 38948 of crash fuzz seed 47167351311, minimized. The subgraphs' order constraints form a cycle,
		// so dagre's resolveConflicts drops entries and a sweep leaves a hole in the layer matrix. mermaid.js draws all three.
		const string Body = "subgraph A\n3\n24\n39\nend\nsubgraph C\n12\n29\nend\nsubgraph D\n10\n30\nend\nsubgraph E\n14\n26\nend\n"
			+ "subgraph H\n23\nend\nsubgraph J\na\nb\nend\n"
			+ "3-->4-->5-->6-->7-->9-->10-->11-->12-->13-->14-->15-->16-->17-->18-->19-->20-->21-->22-->23-->24-->25-->26-->27-->28-->29-->30\n"
			+ "a & b-->39\n";

		var svg = Mermaid.Default.RenderSvg(header + Body);

		SvgDocuments.Checked(svg).Should().Contain("id=\"mermaid-flowchart-39-");
	}

	[VerifyTest]
	public void TheOptionsOfACallOverrideTheInstancesOptions()
	{
		var mermaid = new Mermaid(new MermaidOptions { SiteConfig = Site("theme", "dark") });

		var dark = mermaid.RenderSvg("info");
		var forest = mermaid.RenderSvg("info", new RenderOptions { SvgId = "chart", SiteConfig = Site("theme", "forest") });

		dark.Should().Contain("#mermaid{font-family:\"trebuchet ms\",verdana,arial,sans-serif;font-size:16px;fill:#ccc;}");
		forest.Should().Contain("id=\"chart\"").And.Contain("#chart{font-family:\"trebuchet ms\",verdana,arial,sans-serif;font-size:16px;fill:#000000;}");
	}

	[VerifyTest]
	public void ALockedKeyKeepsItsSiteValue()
	{
		var locked = new Mermaid(new MermaidOptions { LockedKeys = ["theme"] });
		const string Source = "%%{init: {\"theme\": \"dark\"}}%%\ninfo";

		locked.RenderSvg(Source).Should().Be(Mermaid.Default.RenderSvg("info"));
		Mermaid.Default.RenderSvg(Source).Should().NotBe(Mermaid.Default.RenderSvg("info"));
	}

	[VerifyTest]
	public void ADocumentOfATypeNoModuleHandlesIsRefused()
	{
		Action render = () => Mermaid.Default.RenderSvg(new BoxDocument("x"));
		Action write = () => Mermaid.Default.Write(new BoxDocument("x"));

		render.Should().Throw<NotSupportedException>();
		write.Should().Throw<NotSupportedException>();
	}

	[VerifyTest]
	public void TheAccessibilityTextIsTheSvgsTitleAndDescription()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("info\naccTitle: The version\naccDescr: Of mermaid"));

		svg.Should().Contain("aria-labelledby=\"chart-title-mermaid\" aria-describedby=\"chart-desc-mermaid\"");
		svg.Should().Contain("<title id=\"chart-title-mermaid\">The version</title><desc id=\"chart-desc-mermaid\">Of mermaid</desc><style>");
	}

	[VerifyTest]
	public void WriteUsesTheNewLineOfTheOptions()
	{
		var document = Mermaid.Default.Parse("info\nshowInfo");

		Mermaid.Default.Write(document, new WriteOptions { NewLine = "\r\n" }).Should().Be("info\r\nshowInfo\r\n");
	}

	private static MermaidValue Site(string key, string value) =>
		MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { [key] = MermaidValue.FromString(value) });

	internal sealed class FixedMeasurer(double width) : ITextMeasurer
	{
		private int _calls;

		public int Calls => _calls;

		public TextMetrics Measure(ReadOnlySpan<char> text, in FontSpec font)
		{
			Interlocked.Increment(ref _calls);
			return new TextMetrics(width, 15, 5);
		}
	}

	private sealed class CountingThemes : IThemeProvider
	{
		private readonly List<string> _names = [];

		public IReadOnlyList<string> Names
		{
			get
			{
				lock (_names)
				{
					return [.. _names];
				}
			}
		}

		public bool HasTheme(string name) => MermaidThemes.Default.HasTheme(name);

		public MermaidValue GetThemeVariables(string name, MermaidValue? overrides)
		{
			lock (_names)
			{
				_names.Add(name);
			}

			return MermaidThemes.Default.GetThemeVariables(name, overrides);
		}
	}

	internal sealed class BoxDocument(string label, string type = "box") : MermaidDocument
	{
		public override string DiagramType => type;

		public string Label { get; } = label;
	}

	/// <summary>A host's diagram: <c>box</c> and a label, drawn as a rectangle as wide as the label.</summary>
	internal sealed class BoxModule(string type = "box") : DiagramModule<BoxDocument, DiagramLayout>
	{
		public override string DiagramType => type;

		public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("box", StringComparison.Ordinal);

		protected override BoxDocument? AsDocument(MermaidDocument document) => document as BoxDocument;

		protected override DiagramLayout? AsLayout(DiagramLayout layout) => layout;

		public override BoxDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
		{
			var body = source[context.BodyStart..];
			var keyword = body.IndexOf(' ');
			return new BoxDocument(keyword < 0 ? "" : body[(keyword + 1)..].Trim().ToString(), type);
		}

		public override void Write(BoxDocument document, StringBuilder output) => output.Append("box ").Append(document.Label).Append('\n');

		public override DiagramLayout Layout(BoxDocument document, DiagramRenderContext context)
		{
			var width = context.TextMeasurer.Measure(document.Label, new FontSpec("arial", 16)).Width;
			return new DiagramLayout(width, 20);
		}

		public override void Render(BoxDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("width", layout.Width);
			svg.WriteAttribute("height", layout.Height!.Value);
			svg.EndElement();
		}
	}
}
