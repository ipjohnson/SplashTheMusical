using System.Buffers;
using System.Text;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests;

// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public partial class CancellationTests
{
	private const int Statements = 2_000;

	/// <summary>
	/// A small diagram of each core module's type, by <see cref="IDiagramModule.DiagramType"/>, which
	/// <see cref="CoreModuleRenderTests"/> also draws.
	/// </summary>
	internal static readonly Dictionary<string, string> Sources = BuildSources();

	// A type without a source here adds it in CancellationTests.<Type>.cs, which implements its Add hook, so types added
	// in parallel do not change this file.
	private static Dictionary<string, string> BuildSources()
	{
		var sources = new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["info"] = "info\n",
			["flowchart-v2"] = "flowchart TD\n  A --> B\n",
			["flowchart-elk"] = "flowchart-elk TD\n  A --> B\n",
			["stateDiagram"] = "stateDiagram-v2\n  [*] --> A\n",
			["classDiagram"] = "classDiagram\n  A <|-- B\n",
			["er"] = "erDiagram\n  A ||--o{ B : has\n",
			["requirement"] = "requirementDiagram\n  requirement r {\n    id: 1\n  }\n",
			["block"] = "block\n  a b\n",
			["c4"] = "C4Context\n  Person(a, \"A\")\n",
			["sequence"] = "sequenceDiagram\n  A->>B: hi\n",
			["zenuml"] = "zenuml\n  A->B: hi\n",
			["pie"] = "pie\n  \"a\" : 1\n",
			["xychart"] = "xychart\n  line [1, 2]\n",
			["gantt"] = "gantt\n  dateFormat YYYY-MM-DD\n  a :a1, 2024-01-01, 2d\n",
			["quadrantChart"] = "quadrantChart\n  title T\n  A: [0.3, 0.6]\n",
			["swimlane"] = "swimlane-beta LR\n  subgraph L\n    A --> B\n  end\n",
			["treemap"] = "treemap\n\"A\": 1\n",
			["sankey"] = "sankey\n  a,b,1\n",
			["mindmap"] = "mindmap\n  root((Root))\n    Child\n",
			["packet"] = "packet\n  0-7: \"a\"\n",
			["architecture"] = "architecture-beta\n  service a(server)[A]\n  service b(disk)[B]\n  a:R -- L:b\n",
			["venn"] = "venn-beta\n  set A\n  set B\n  union A, B\n",
			["radar"] = "radar-beta\n  axis A, B\n  curve c{1, 2}\n",
		};
		AddJourney(sources);
		AddTimeline(sources);
		AddKanban(sources);
		AddTreeView(sources);
		AddUsecase(sources);
		AddAgentflow(sources);
		AddGit(sources);
		AddIshikawa(sources);
		AddRailroad(sources);
		AddWardley(sources);
		AddCynefin(sources);
		AddEventModeling(sources);
		return sources;
	}

	static partial void AddJourney(Dictionary<string, string> sources);

	static partial void AddTimeline(Dictionary<string, string> sources);

	static partial void AddKanban(Dictionary<string, string> sources);

	static partial void AddTreeView(Dictionary<string, string> sources);

	static partial void AddUsecase(Dictionary<string, string> sources);

	static partial void AddAgentflow(Dictionary<string, string> sources);

	static partial void AddGit(Dictionary<string, string> sources);

	static partial void AddIshikawa(Dictionary<string, string> sources);

	static partial void AddRailroad(Dictionary<string, string> sources);

	static partial void AddWardley(Dictionary<string, string> sources);

	static partial void AddCynefin(Dictionary<string, string> sources);

	static partial void AddEventModeling(Dictionary<string, string> sources);

	/// <summary>
	/// A small diagram of each of STM's own types, which mermaid.js does not have, with the module that reads it. A type
	/// that <see cref="Mermaid.CoreModules"/> or <see cref="SchemaModules.All"/> lists, such as <c>openapi</c> or
	/// <c>avro</c>, needs no entry in <see cref="Sources"/>.
	/// </summary>
	internal static readonly List<(IDiagramModule Module, string Source)> OwnSources = BuildOwnSources();

	private static List<(IDiagramModule Module, string Source)> BuildOwnSources()
	{
		var sources = new List<(IDiagramModule Module, string Source)>();
		AddMockup(sources);
		AddOpenApi(sources);
		AddAsyncApi(sources);
		AddJsonSchema(sources);
		AddAvro(sources);
		AddGraphQL(sources);
		AddProtobuf(sources);
		AddXsd(sources);
		AddWsdl(sources);
		AddSql(sources);
		AddData(sources);
		AddFigure(sources);
		return sources;
	}

	static partial void AddMockup(List<(IDiagramModule Module, string Source)> sources);

	static partial void AddJsonSchema(List<(IDiagramModule Module, string Source)> sources);

	static partial void AddAvro(List<(IDiagramModule Module, string Source)> sources);

	static partial void AddGraphQL(List<(IDiagramModule Module, string Source)> sources);

	static partial void AddXsd(List<(IDiagramModule Module, string Source)> sources);

	static partial void AddWsdl(List<(IDiagramModule Module, string Source)> sources);

	static partial void AddProtobuf(List<(IDiagramModule Module, string Source)> sources);

	static partial void AddSql(List<(IDiagramModule Module, string Source)> sources);

	static partial void AddOpenApi(List<(IDiagramModule Module, string Source)> sources);

	static partial void AddAsyncApi(List<(IDiagramModule Module, string Source)> sources);

	static partial void AddData(List<(IDiagramModule Module, string Source)> sources);

	static partial void AddFigure(List<(IDiagramModule Module, string Source)> sources);

	private static object? Sink;

	[VerifyTest]
	public void EveryCoreModuleAndSchemaModuleHasASource()
	{
		IDiagramModule[] modules = [.. Mermaid.CoreModules, .. SchemaModules.All];
		var types = string.Join(',', modules.Select(m => m.DiagramType).Order(StringComparer.Ordinal));
		var own = OwnSources.Select(s => s.Module.DiagramType).Where(t => modules.Any(m => m.DiagramType == t));
		var sources = string.Join(',', Sources.Keys.Union(own).Order(StringComparer.Ordinal));

		types.Should().Be(sources);
		foreach (var (type, source) in Sources)
		{
			Mermaid.Default.Parse(source).DiagramType.Should().Be(type);
		}
	}

	[VerifyTest]
	public void ATokenCancelledBeforeTheCallThrowsFromEveryEntryPointOfEachCoreModule()
	{
		using var cancelled = new CancellationTokenSource();
		cancelled.Cancel();
		var token = cancelled.Token;
		foreach (var source in Sources.Values)
		{
			EveryEntryPointThrows(Mermaid.Default, source, token);
		}
	}

	[VerifyTest]
	public void ATokenCancelledBeforeTheCallThrowsFromEveryEntryPointOfEachOwnType()
	{
		using var cancelled = new CancellationTokenSource();
		cancelled.Cancel();
		var token = cancelled.Token;
		OwnSources.Should().NotBeEmpty();
		foreach (var (module, source) in OwnSources)
		{
			var mermaid = new Mermaid(modules: [module]);
			mermaid.Parse(source).DiagramType.Should().Be(module.DiagramType);
			EveryEntryPointThrows(mermaid, source, token);
		}
	}

	private static void EveryEntryPointThrows(IMermaid mermaid, string source, CancellationToken token)
	{
		var document = mermaid.Parse(source);
		Action[] calls =
		[
			() => mermaid.Parse(source, cancellationToken: token),
			() => mermaid.TryParse(source, out _, out _, cancellationToken: token),
			() => mermaid.RenderSvg(source, cancellationToken: token),
			() => mermaid.RenderSvg(document, cancellationToken: token),
			() => mermaid.RenderSvg(document, new ArrayBufferWriter<byte>(), cancellationToken: token),
		];
		foreach (var call in calls)
		{
			var thrown = Throws<OperationCanceledException>(call);
			thrown.CancellationToken.Should().Be(token);
		}
	}

	[VerifyTest]
	public void ATokenCancelledPartWayThroughALongFlowchartStopsTheParseAtTheNextStatement()
	{
		using var source = new CancellationTokenSource();
		var clock = new CancellingClock(source, cancelAt: 50);
		var options = new ParseOptions { Limits = Limits(clock) };

		var thrown = Throws<OperationCanceledException>(() => Mermaid.Default.Parse(LongFlowchart(), options, source.Token));

		thrown.CancellationToken.Should().Be(source.Token);
		clock.Calls.Should().Be(50);
	}

	[VerifyTest]
	public void ATokenCancelledPartWayThroughALongGanttChartStopsTheParseAtTheNextStatement()
	{
		var chart = new StringBuilder("gantt\n  dateFormat YYYY-MM-DD\n  first :t0, 2024-01-01, 1d\n");
		for (var i = 1; i < Statements; i++)
		{
			chart.Append("  task ").Append(i).Append(" :1d\n");
		}

		using var source = new CancellationTokenSource();
		var clock = new CancellingClock(source, cancelAt: 50);
		var options = new ParseOptions { Limits = Limits(clock) };

		var thrown = Throws<OperationCanceledException>(() => Mermaid.Default.Parse(chart.ToString(), options, source.Token));

		thrown.CancellationToken.Should().Be(source.Token);
		clock.Calls.Should().Be(50);
	}

	[VerifyTest]
	public void ATokenCancelledPartWayThroughALongArchitectureDiagramStopsTheParseAtTheNextStatement()
	{
		var diagram = new StringBuilder("architecture-beta\n");
		for (var i = 0; i < Statements; i++)
		{
			diagram.Append("  service s").Append(i).Append("(server)[S]\n");
		}

		using var source = new CancellationTokenSource();
		var clock = new CancellingClock(source, cancelAt: 50);
		var options = new ParseOptions { Limits = Limits(clock) };

		var thrown = Throws<OperationCanceledException>(() => Mermaid.Default.Parse(diagram.ToString(), options, source.Token));

		thrown.CancellationToken.Should().Be(source.Token);
		clock.Calls.Should().Be(50);
	}

	[VerifyTest]
	public void TheClockOfTheLongFlowchartIsReadOncePerStatement()
	{
		var clock = new CancellingClock(null, cancelAt: 0);

		var document = Mermaid.Default.Parse(LongFlowchart(), new ParseOptions { Limits = Limits(clock) });

		document.DiagramType.Should().Be("flowchart-v2");
		clock.Calls.Should().BeGreaterThan(Statements);
	}

	[VerifyTest]
	public void TryParseLetsACancellationThroughInsteadOfReportingADiagnostic()
	{
		using var source = new CancellationTokenSource();
		var clock = new CancellingClock(source, cancelAt: 50);
		var options = new ParseOptions { Limits = Limits(clock) };
		IReadOnlyList<MermaidDiagnostic>? diagnostics = null;

		var thrown = Throws<OperationCanceledException>(
			() => Mermaid.Default.TryParse(LongFlowchart(), out _, out diagnostics, options, source.Token));

		thrown.CancellationToken.Should().Be(source.Token);
		diagnostics!.Should().BeEmpty($"{string.Join('\n', diagnostics!)}");
		clock.Calls.Should().Be(50);
	}

	[VerifyTest]
	public void ATokenCancelledInTheFrontMatterStopsTheYaml()
	{
		var yaml = new StringBuilder("---\nconfig:\n");
		for (var i = 0; i < 100; i++)
		{
			yaml.Append("  key").Append(i).Append(": ").Append(i).Append('\n');
		}

		yaml.Append("---\ninfo\n");
		using var source = new CancellationTokenSource();
		var clock = new CancellingClock(source, cancelAt: 20);

		var thrown = Throws<OperationCanceledException>(
			() => Mermaid.Default.Parse(yaml.ToString(), new ParseOptions { Limits = Limits(clock) }, source.Token));

		thrown.CancellationToken.Should().Be(source.Token);
		clock.Calls.Should().Be(20);
	}

	[VerifyTest]
	public void ATokenCancelledBetweenDirectivesStopsThePreamble()
	{
		var directives = new StringBuilder();
		for (var i = 0; i < 100; i++)
		{
			directives.Append("%%{init: {}}%%\n");
		}

		directives.Append("info\n");
		using var source = new CancellationTokenSource();
		var clock = new CancellingClock(source, cancelAt: 20);

		Throws<OperationCanceledException>(
			() => Mermaid.Default.Parse(directives.ToString(), new ParseOptions { Limits = Limits(clock) }, source.Token));

		clock.Calls.Should().Be(20);
	}

	[VerifyTest]
	public void APassedDeadlineStillThrowsTheResourceLimitAndACancellationComesFirst()
	{
		var limits = ResourceLimits.Unlimited with { RenderDeadline = TimeSpan.FromSeconds(10), TimeProvider = new SteppingClock() };

		var exceeded = Throws<MermaidResourceLimitException>(() => Mermaid.Default.Parse(LongFlowchart(), new ParseOptions { Limits = limits }));
		exceeded.LimitName.Should().Be(nameof(ResourceLimits.RenderDeadline));
		var parsed = Mermaid.Default.TryParse(LongFlowchart(), out _, out var diagnostics, new ParseOptions { Limits = limits });
		parsed.Should().BeFalse();
		diagnostics.Single().Message.Should().Contain(nameof(ResourceLimits.RenderDeadline));

		using var cancelled = new CancellationTokenSource();
		cancelled.Cancel();
		Throws<OperationCanceledException>(() => Mermaid.Default.Parse(LongFlowchart(), new ParseOptions { Limits = limits }, cancelled.Token));
	}

	[VerifyTest]
	public void AnAddedModuleReadsTheTokenFromItsContexts()
	{
		var module = new RecordingModule();
		var mermaid = new Mermaid(modules: [module]);
		using var source = new CancellationTokenSource();

		mermaid.RenderSvg("recorded", cancellationToken: source.Token);

		module.ParseToken.Should().Be(source.Token);
		module.LayoutToken.Should().Be(source.Token);
		module.RenderToken.Should().Be(source.Token);
	}

	[VerifyTest]
	public void TheContextsHandTheTokenTheyAreMadeWith()
	{
		using var source = new CancellationTokenSource();
		var document = Mermaid.Default.Parse("info");
		var parse = new DiagramParseContext("info", 0, ResourceLimits.Default, [], source.Token);
		var render = new DiagramRenderContext(
			MermaidConfig.Resolve(null, document, document.DiagramType),
			"mermaid",
			TextMeasurer.Default,
			IconRegistry.Default,
			[],
			ResourceLimits.Default,
			cancellationToken: source.Token);

		parse.CancellationToken.Should().Be(source.Token);
		render.CancellationToken.Should().Be(source.Token);
		new DiagramParseContext("info", 0, ResourceLimits.Default, []).CancellationToken.Should().Be(CancellationToken.None);
	}

	[VerifyTest]
	public void ALiveTokenAllocatesNothingMoreThanTheDefault()
	{
		const string source = "flowchart LR\n  subgraph S [Group]\n    A[Start] -->|go| B\n  end\n";
		using var live = new CancellationTokenSource();
		var token = live.Token;

		var withDefault = Allocations.Measure(() => Sink = Mermaid.Default.Parse(source));
		var withToken = Allocations.Measure(() => Sink = Mermaid.Default.Parse(source, cancellationToken: token));

		withToken.Should().Be(withDefault);
	}

	private static ResourceLimits Limits(TimeProvider clock) =>
		ResourceLimits.Unlimited with { RenderDeadline = TimeSpan.FromHours(1), TimeProvider = clock };

	private static string LongFlowchart()
	{
		var source = new StringBuilder("flowchart TD\n");
		for (var i = 0; i < Statements; i++)
		{
			source.Append("  A").Append(i).Append(" --> B").Append(i).Append('\n');
		}

		return source.ToString();
	}

	/// <summary>Counts the reads of the clock, one per check of the deadline, and cancels the source on the given read.</summary>
	private sealed class CancellingClock(CancellationTokenSource? source, int cancelAt) : TimeProvider
	{
		public int Calls { get; private set; }

		public override long GetTimestamp()
		{
			Calls++;
			if (Calls == cancelAt)
			{
				source!.Cancel();
			}

			return 0;
		}
	}

	/// <summary>A clock that moves one second on each read.</summary>
	private sealed class SteppingClock : TimeProvider
	{
		private long _now;

		public override long TimestampFrequency => TimeSpan.TicksPerSecond;

		public override long GetTimestamp() => _now += TimeSpan.TicksPerSecond;
	}

	private sealed class RecordedDocument : MermaidDocument
	{
		public override string DiagramType => "recorded";
	}

	/// <summary>A host's module that records the token of each context it gets.</summary>
	private sealed class RecordingModule : DiagramModule<RecordedDocument, DiagramLayout>
	{
		public CancellationToken ParseToken { get; private set; }

		public CancellationToken LayoutToken { get; private set; }

		public CancellationToken RenderToken { get; private set; }

		public override string DiagramType => "recorded";

		public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("recorded", StringComparison.Ordinal);

		protected override RecordedDocument? AsDocument(MermaidDocument document) => document as RecordedDocument;

		protected override DiagramLayout? AsLayout(DiagramLayout layout) => layout;

		public override RecordedDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
		{
			ParseToken = context.CancellationToken;
			return new RecordedDocument();
		}

		public override void Write(RecordedDocument document, StringBuilder output) => output.Append("recorded\n");

		public override DiagramLayout Layout(RecordedDocument document, DiagramRenderContext context)
		{
			LayoutToken = context.CancellationToken;
			return new DiagramLayout(10, 10);
		}

		public override void Render(RecordedDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context) =>
			RenderToken = context.CancellationToken;
	}
}
