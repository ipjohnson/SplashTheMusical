using CsCheck;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// The random document generator of each diagram type with a writer. <see cref="RoundTripPropertyTests"/> runs the
/// round trip on each, <c>OracleSampleTests</c> writes a sample of each for the oracle, and
/// <see cref="RoundTripPropertyTests.EveryCoreModuleAndSchemaModuleHasAGenerator"/> fails when a module of
/// <see cref="Mermaid.CoreModules"/> or <see cref="SchemaModules.All"/> has none.
/// </summary>
public static partial class DocumentGenerators
{
	public static IReadOnlyList<DocumentGenerator> All { get; } = Build();

	// A type without a generator here adds it in DocumentGenerators.<Type>.cs, which implements its Add hook, so types
	// added in parallel do not change this file.
	private static List<DocumentGenerator> Build()
	{
		List<DocumentGenerator> all =
		[
			new("info", InfoGenerator.Document.Select(d => (MermaidDocument)d)),
			new("flowchart", FlowchartGenerator.Document.Select(d => (MermaidDocument)d)),
			new("state", StateGenerator.Document.Select(d => (MermaidDocument)d)),
			new("class", ClassGenerator.Document.Select(d => (MermaidDocument)d)),
			new("er", ErGenerator.Document.Select(d => (MermaidDocument)d)),
			new("requirement", RequirementGenerator.Document.Select(d => (MermaidDocument)d)),
			new("block", BlockGenerator.Document.Select(d => (MermaidDocument)d)),
			new("c4", C4Generator.Document.Select(d => (MermaidDocument)d)),
			new("sequence", SequenceGenerator.Document.Select(d => (MermaidDocument)d)),
			new("zenuml", ZenUmlGenerator.Document.Select(d => (MermaidDocument)d)),
			new("pie", PieGenerator.Document.Select(d => (MermaidDocument)d)),
			new("xychart", XyChartGenerator.Document.Select(d => (MermaidDocument)d)),
			new("gantt", GanttGenerator.Document.Select(d => (MermaidDocument)d)),
			new("quadrant", QuadrantGenerator.Document.Select(d => (MermaidDocument)d)),
			new("swimlane", SwimlaneGenerator.Document.Select(d => (MermaidDocument)d)),
			new("treemap", TreemapGenerator.Document.Select(d => (MermaidDocument)d)),
			new("sankey", SankeyGenerator.Document.Select(d => (MermaidDocument)d)),
			new("mindmap", MindmapGenerator.Document.Select(d => (MermaidDocument)d)),
			new("packet", PacketGenerator.Document.Select(d => (MermaidDocument)d)),
			new("architecture", ArchitectureGenerator.Document.Select(d => (MermaidDocument)d)),
			new("venn", VennGenerator.Document.Select(d => (MermaidDocument)d)),
			new("radar", RadarGenerator.Document.Select(d => (MermaidDocument)d)),
		];
		AddJourney(all);
		AddTimeline(all);
		AddKanban(all);
		AddTreeView(all);
		AddUsecase(all);
		AddAgentflow(all);
		AddGit(all);
		AddIshikawa(all);
		AddRailroad(all);
		AddWardley(all);
		AddCynefin(all);
		AddEventModeling(all);
		AddMockup(all);
		AddOpenApi(all);
		AddAsyncApi(all);
		AddJsonSchema(all);
		AddAvro(all);
		AddGraphQL(all);
		AddProtobuf(all);
		AddXsd(all);
		AddWsdl(all);
		AddSql(all);
		AddData(all);
		AddFigure(all);
		return all;
	}

	static partial void AddJourney(List<DocumentGenerator> all);

	static partial void AddTimeline(List<DocumentGenerator> all);

	static partial void AddKanban(List<DocumentGenerator> all);

	static partial void AddTreeView(List<DocumentGenerator> all);

	static partial void AddUsecase(List<DocumentGenerator> all);

	static partial void AddAgentflow(List<DocumentGenerator> all);

	static partial void AddGit(List<DocumentGenerator> all);

	static partial void AddIshikawa(List<DocumentGenerator> all);

	static partial void AddRailroad(List<DocumentGenerator> all);

	static partial void AddWardley(List<DocumentGenerator> all);

	static partial void AddCynefin(List<DocumentGenerator> all);

	static partial void AddEventModeling(List<DocumentGenerator> all);

	static partial void AddMockup(List<DocumentGenerator> all);

	static partial void AddOpenApi(List<DocumentGenerator> all);

	static partial void AddAsyncApi(List<DocumentGenerator> all);

	static partial void AddJsonSchema(List<DocumentGenerator> all);

	static partial void AddAvro(List<DocumentGenerator> all);

	static partial void AddGraphQL(List<DocumentGenerator> all);

	static partial void AddXsd(List<DocumentGenerator> all);

	static partial void AddWsdl(List<DocumentGenerator> all);

	static partial void AddProtobuf(List<DocumentGenerator> all);

	static partial void AddSql(List<DocumentGenerator> all);

	static partial void AddData(List<DocumentGenerator> all);

	static partial void AddFigure(List<DocumentGenerator> all);

	/// <summary>The names of <see cref="All"/>, for <c>[RowSource]</c>.</summary>
	public static IEnumerable<string> Names() => All.Select(g => g.Name);

	public static DocumentGenerator Named(string name) => All.Single(g => g.Name == name);
}

/// <param name="Name">The generator's name, which names its oracle sample folder.</param>
/// <param name="Documents">Random documents the writer can write. A document may be of more than one diagram type, as a flowchart is <c>flowchart-v2</c> or <c>flowchart-elk</c>.</param>
public sealed record DocumentGenerator(string Name, Gen<MermaidDocument> Documents)
{
	/// <summary>
	/// Whether mermaid.js reads the written documents, so <c>OracleSampleTests</c> writes a sample of them for the oracle.
	/// A type of STM's own, such as <c>mockup</c>, is not one.
	/// </summary>
	public bool MermaidJsReads { get; init; } = true;
}
