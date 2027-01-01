using System.Buffers;
using BenchmarkDotNet.Attributes;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Benchmarks;

/// <summary>One step of STM's pipeline, measured on its own.</summary>
/// <param name="Name"><c>parse</c>, <c>layout</c>, <c>render</c> or <c>write</c>.</param>
/// <param name="Types">The corpus folders of the diagram types the stage handles.</param>
/// <param name="Prepare">Makes the stage's input from the source outside the measurement, such as the parsed model for <c>layout</c>.</param>
/// <param name="Run">The measured call.</param>
public sealed record StmStage(string Name, IReadOnlySet<string> Types, Func<string, object> Prepare, Func<object, object?> Run);

/// <summary>STM's stages on the benchmark set.</summary>
public partial class StmBenchmarks
{
	/// <summary>The corpus folders of the diagram types that have stages.</summary>
	public static readonly IReadOnlySet<string> Measured = BuildMeasured();

	// A type adds its folder when it lands, in StmBenchmarks.<Type>.cs, which implements its Add hook, so types added in
	// parallel do not change this file.
	private static HashSet<string> BuildMeasured()
	{
		HashSet<string> measured = new(StringComparer.Ordinal) { "flowchart", "state", "class", "er", "requirement", "block", "c4", "sequence", "zenuml", "pie", "quadrant-chart", "xychart", "gantt", "sankey" };
		AddTreemap(measured);
		AddMindmap(measured);
		AddPacket(measured);
		AddArchitecture(measured);
		AddVenn(measured);
		AddRadar(measured);
		AddSwimlane(measured);
		AddJourney(measured);
		AddTimeline(measured);
		AddKanban(measured);
		AddTreeView(measured);
		AddUsecase(measured);
		AddAgentflow(measured);
		AddGit(measured);
		AddIshikawa(measured);
		AddRailroad(measured);
		AddWardley(measured);
		AddCynefin(measured);
		AddEventModeling(measured);
		return measured;
	}

	static partial void AddTreemap(HashSet<string> measured);

	static partial void AddMindmap(HashSet<string> measured);

	static partial void AddPacket(HashSet<string> measured);

	static partial void AddArchitecture(HashSet<string> measured);

	static partial void AddVenn(HashSet<string> measured);

	static partial void AddRadar(HashSet<string> measured);

	static partial void AddSwimlane(HashSet<string> measured);

	static partial void AddJourney(HashSet<string> measured);

	static partial void AddTimeline(HashSet<string> measured);

	static partial void AddKanban(HashSet<string> measured);

	static partial void AddTreeView(HashSet<string> measured);

	static partial void AddUsecase(HashSet<string> measured);

	static partial void AddAgentflow(HashSet<string> measured);

	static partial void AddGit(HashSet<string> measured);

	static partial void AddIshikawa(HashSet<string> measured);

	static partial void AddRailroad(HashSet<string> measured);

	static partial void AddWardley(HashSet<string> measured);

	static partial void AddCynefin(HashSet<string> measured);

	static partial void AddEventModeling(HashSet<string> measured);

	/// <summary>
	/// The cases of the types of STM's own, which the manifest of <see cref="BenchmarkSet"/> does not hold, because
	/// mermaid.js draws none of them. Each type gives its cases and the
	/// stages that draw them through its hook, in <c>StmBenchmarks.&lt;Type&gt;.cs</c>.
	/// </summary>
	public static IReadOnlyList<BenchmarkCase> Own => OwnTypes.Cases;

	// Before Stages, whose initializer reads it.
	private static readonly (List<BenchmarkCase> Cases, List<StmStage> Stages) OwnTypes = BuildOwn();

	private static (List<BenchmarkCase> Cases, List<StmStage> Stages) BuildOwn()
	{
		var cases = new List<BenchmarkCase>();
		var stages = new List<StmStage>();
		AddMockup(cases, stages);
		AddFigure(cases, stages);
		return (cases, stages);
	}

	static partial void AddMockup(List<BenchmarkCase> cases, List<StmStage> stages);

	static partial void AddFigure(List<BenchmarkCase> cases, List<StmStage> stages);

	/// <summary>
	/// What the stages parse and draw with: <see cref="Mermaid.Default"/> in the look <c>mermaid</c>, so the budgets hold
	/// mermaid.js's drawing whatever the look of a host that names none draws.
	/// </summary>
	internal static Mermaid Stm { get; } = new(new MermaidOptions { Look = MermaidJsLook.Default.Name });

	private static readonly RenderOptions AttributeOutput = new() { Output = SvgOutput.Attributes };

	/// <summary>
	/// The stages. <c>render</c> starts from the source, as Mermaider's <c>render</c> does, so it is parse, layout and render
	/// together. <c>render-attributes</c> is <c>render</c> in <see cref="SvgOutput.Attributes"/>. <c>render-dread</c> is
	/// <c>render</c> with <c>layout: dread</c>, <see cref="DreadRender"/>, on the flowcharts. <c>write</c> writes the
	/// document's Mermaid text. <c>write-svg</c> and <c>write-svg-attributes</c> write the SVG of a laid-out diagram in
	/// each output, so they hold the cost of the attribute output's cascade, markers and text placement alone. A type of
	/// <see cref="Own"/> gives the stages of these names that measure its cases.
	/// </summary>
	public static readonly StmStage[] Stages =
	[
		.. OwnTypes.Stages,
		new("parse", Measured, source => source, source => Stm.Parse((string)source)),
		new("layout", Measured, PrepareLayout, layout => ((Func<DiagramLayout>)layout)()),
		new("render", Measured, source => source, source => Stm.RenderSvg((string)source)),
		new("render-attributes", Measured, source => source, source => Stm.RenderSvg((string)source, AttributeOutput)),
		new(DreadRender.Stage, DreadRender.Types, source => source, source => DreadRender.Mermaid.RenderSvg((string)source)),
		new("write", Measured, source => Stm.Parse(source), document => Stm.Write((MermaidDocument)document)),
		new("write-svg", Measured, source => PrepareSvg(source, SvgOutput.Stylesheet), write => ((Func<int>)write)()),
		new("write-svg-attributes", Measured, source => PrepareSvg(source, SvgOutput.Attributes), write => ((Func<int>)write)()),
	];

	/// <summary>
	/// Parses the source and resolves its config, as <c>Mermaid.RenderSvg</c> does before it calls the module's layout.
	/// Each layout gets a context of its own, as each render does, because the context starts the render's deadline.
	/// </summary>
	private static Func<DiagramLayout> PrepareLayout(string source) => PrepareLayout(Stm, source);

	/// <inheritdoc cref="PrepareLayout(string)"/>
	internal static Func<DiagramLayout> PrepareLayout(Mermaid mermaid, string source)
	{
		var document = mermaid.Parse(source);
		var module = ModuleOf(document);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		return () => module.LayoutDocument(document, new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Default));
	}

	/// <summary>
	/// Parses, lays out and builds the stylesheet outside the measurement, and returns the SVG writing of
	/// <c>Mermaid.RenderSvg</c>: the root, the stylesheet and the module's render, into a new buffer. It returns the
	/// number of bytes written. The context has no deadline, so one serves every call.
	/// </summary>
	private static Func<int> PrepareSvg(string source, SvgOutput output)
	{
		var document = Stm.Parse(source);
		var module = ModuleOf(document);
		var styles = Stm.ResolveStyles(document);
		var context = new DiagramRenderContext(styles, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited, false, null, Checkpoint.Start(ResourceLimits.Unlimited, default));
		var layout = module.LayoutDocument(document, context);
		var own = MermaidStylesheet.Own(styles.Config, layout.Classes, layout.ElementRules);
		return () =>
		{
			var buffer = new PooledBufferWriter(0);
			var svg = new SvgWriter(buffer, output, TextMeasurer.Default);
			Mermaid.WriteStart(svg, document, layout, "mermaid", styles, own);
			module.RenderDocument(document, layout, svg, context);
			svg.EndElement();
			return buffer.WrittenCount;
		};
	}

	/// <summary>The core module of the document's type. The types of <see cref="Own"/> have core modules too.</summary>
	private static IDiagramModule ModuleOf(MermaidDocument document) =>
		Mermaid.CoreModules.First(m => m.DiagramType == document.DiagramType);

	private StmStage _stage = null!;
	private object _input = null!;

	/// <summary>Each case and stage pair, as <c>case/stage</c>.</summary>
	public static IEnumerable<string> Cases() =>
		from c in BenchmarkSet.Selected().Concat(BenchmarkSet.SelectedOwn())
		from s in Stages
		where s.Types.Contains(c.Type) && BenchmarkSet.Measures(c.Id + "/" + s.Name)
		select c.Id + "/" + s.Name;

	/// <summary>The case id and the stage, as <c>case/stage</c>.</summary>
	[ParamsSource(nameof(Cases))]
	public string Case { get; set; } = "";

	[GlobalSetup]
	public void Setup()
	{
		var slash = Case.IndexOf('/', StringComparison.Ordinal);
		var benchmark = BenchmarkSet.Find(Case[..slash]);
		_stage = Stages.Single(s => s.Name == Case[(slash + 1)..] && s.Types.Contains(benchmark.Type));
		_input = _stage.Prepare(benchmark.Source);
	}

	[Benchmark(Description = "stage")]
	public object? Run() => _stage.Run(_input);
}
