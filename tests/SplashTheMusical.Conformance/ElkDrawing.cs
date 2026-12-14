using System.Text;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Agentflow;
using SplashTheMusical.Diagrams.Class;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Requirement;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Diagrams.Usecase;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Conformance;

/// <summary>One graph diagram case drawn from ELK's recorded result through <see cref="FlowchartElk.Draw"/>.</summary>
/// <param name="Case">The case's path below the corpus folder, such as <c>flowchart/docs-flowchart-001</c>.</param>
/// <param name="InputSame">Whether the graph STM gives ELK equals the recorded input, as <see cref="ElkInputTests"/> compares it.</param>
/// <param name="Error">The exception the drawing threw, or null when it drew.</param>
/// <param name="Comparison">The comparison of the drawing's facts with the oracle's, or null when it did not draw.</param>
/// <param name="Svg">The SVG, or null when it did not draw.</param>
internal sealed record ElkDrawingOutcome(string Case, bool InputSame, string? Error, CaseComparison? Comparison, string? Svg)
{
	/// <summary>L3 as the parity report counts it: L0 to L3 all pass.</summary>
	public bool PassesL3 => Comparison is { } c && c.Levels.All(level => level.Outcome is Outcome.Pass or Outcome.NotApplicable);

	/// <summary>The geometry alone passes, whatever L1 and L2 say.</summary>
	public bool PassesGeometry => Comparison is { } c && c[Level.L3].Outcome == Outcome.Pass;
}

/// <summary>
/// The ceiling of rollout steps 12 and 13 of docs/layered-layout/design.md: each case of a graph type with an ELK recording drawn
/// from ELK's own result through the ported glue of <c>render.ts</c>, and compared with mermaid.js's facts and boxes.
/// What misses here is the glue's or the renderer's, not the engine's.
/// </summary>
internal static class ElkDrawing
{
	/// <summary>The environment variable that names a folder for the SVGs, which <c>raster.mjs</c> scores at L4.</summary>
	public const string SvgFolderVariable = "STM_ELK_SVG_DIR";

	/// <summary>The environment variable that names a file for each case's outcome and differences.</summary>
	public const string ReportVariable = "STM_ELK_DRAWING_REPORT";

	/// <summary>
	/// ELK's recorded result in the shape of <see cref="LayeredEngine.Run"/>'s: every node's box relative to its parent,
	/// and every edge's first section with its labels' boxes in the order of the edge's labels. An edge without
	/// sections has no points.
	/// </summary>
	public static LayeredLayout Result(ElkRecord record)
	{
		var nodes = new Dictionary<string, LayeredBox>(StringComparer.Ordinal);
		foreach (var place in record.Output.Places)
		{
			nodes.TryAdd(place.Id, new LayeredBox(place.X, place.Y, place.Width, place.Height));
		}

		var labelCounts = record.Input.Labels
			.Where(label => label.OwnerKind == "edge")
			.GroupBy(label => label.Owner, StringComparer.Ordinal)
			.ToDictionary(group => group.Key, group => group.Max(label => label.Index) + 1, StringComparer.Ordinal);
		var edges = new Dictionary<string, LayeredRoute>(StringComparer.Ordinal);
		foreach (var route in record.Output.Routes)
		{
			var points = new List<LayeredPoint>();
			if (route.Sections.Count > 0 && route.Sections[0] is { Start: { } start, End: { } end } section)
			{
				points.Add(new LayeredPoint(start.X, start.Y));
				points.AddRange(section.BendPoints.Select(p => new LayeredPoint(p.X, p.Y)));
				points.Add(new LayeredPoint(end.X, end.Y));
			}

			var labels = new LayeredBox[labelCounts.GetValueOrDefault(route.Id)];
			Array.Fill(labels, new LayeredBox(double.NaN, double.NaN, double.NaN, double.NaN));
			foreach (var label in record.Output.Labels)
			{
				if (label.OwnerKind == "edge" && label.Owner == route.Id && label.Index < labels.Length)
				{
					labels[label.Index] = new LayeredBox(label.X, label.Y, label.Width, label.Height);
				}
			}

			edges.TryAdd(route.Id, new LayeredRoute(route.ElkContainer ?? route.Container, points, labels));
		}

		return new LayeredLayout(nodes, edges);
	}

	/// <summary>ELK's recorded result as <see cref="Result"/> gives it, in the shape the output step of <see cref="FlowchartElk"/> reads.</summary>
	public static ElkResult DrawingResult(ElkRecord record)
	{
		var result = Result(record);
		return new ElkResult(
			result.Nodes.ToDictionary(node => node.Key, node => Box(node.Value), StringComparer.Ordinal),
			result.Edges.ToDictionary(
				edge => edge.Key,
				edge => new ElkResultRoute(edge.Value.Container, [.. edge.Value.Points.Select(point => new ElkPoint(point.X, point.Y))], [.. edge.Value.Labels.Select(Box)]),
				StringComparer.Ordinal));

		static ElkResultBox Box(LayeredBox box) => new(box.X, box.Y, box.Width, box.Height);
	}

	/// <summary>A module that lays out from <paramref name="layout"/> and does the rest as <paramref name="inner"/> does.</summary>
	private sealed class RecordedModule<TDocument, TLayout>(DiagramModule<TDocument, TLayout> inner, Func<TDocument, DiagramRenderContext, TLayout> layout)
		: DiagramModule<TDocument, TLayout>, IDiagramStyles
		where TDocument : MermaidDocument
		where TLayout : DiagramLayout
	{
		IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => ((IDiagramStyles)inner).StyleRules(config);

		public override string DiagramType => inner.DiagramType;

		public override bool Detect(ReadOnlySpan<char> text) => inner.Detect(text);

		public override TDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => inner.Parse(source, context);

		public override void Write(TDocument document, StringBuilder output) => inner.Write(document, output);

		public override TLayout Layout(TDocument document, DiagramRenderContext context) => layout(document, context);

		public override void Render(TDocument document, TLayout layout, SvgWriter svg, DiagramRenderContext context) =>
			inner.Render(document, layout, svg, context);
	}

	/// <summary>The recording of the case being drawn.</summary>
	private sealed class Recording
	{
		public ElkRecord? Current { get; set; }

		public ElkResult Result(ElkGraph graph) => ElkDrawing.DrawingResult(Current ?? throw new InvalidOperationException("No recording is set."));
	}

	/// <summary>An instance whose graph diagram modules lay out from the current recording.</summary>
	private static Mermaid RecordedStm(Recording recording)
	{
		RecordedModule<FlowchartDocument, FlowchartLayout> Flowchart(string type) =>
			new(new FlowchartModule(type), (document, context) => new FlowchartModule(type).LayoutFromElk(document, context, recording.Result));
		return new Mermaid(
			new MermaidOptions { SiteConfig = StmFactsProvider.OracleSite, Limits = ResourceLimits.Unlimited },
			[
				Flowchart(FlowchartModule.FlowchartV2),
				Flowchart(FlowchartModule.FlowchartElk),
				new RecordedModule<StateDocument, StateLayout>(new StateModule(), (document, context) => StateLayoutStep.Run(document, context, recording.Result)),
				new RecordedModule<ClassDocument, ClassLayout>(new ClassModule(), (document, context) => ClassLayoutStep.Run(document, context, recording.Result)),
				new RecordedModule<ErDocument, ErLayout>(new ErModule(), (document, context) => ErLayoutStep.Run(document, context, recording.Result)),
				new RecordedModule<RequirementDocument, RequirementLayout>(new RequirementModule(), (document, context) => RequirementLayoutStep.Run(document, context, recording.Result)),
				new RecordedModule<AgentflowDocument, AgentflowLayout>(new AgentflowModule(), (document, context) => AgentflowLayoutStep.Run(document, context, recording.Result)),
				new RecordedModule<UsecaseDocument, UsecaseLayout>(new UsecaseModule(), (document, context) => UsecaseLayoutStep.Run(document, context, recording.Result)),
			]);
	}

	/// <summary>
	/// Draws every case of <paramref name="type"/> with an ELK recording, in ordinal order: from the recorded result, or
	/// with <paramref name="engine"/> as the type's module draws it, through the layered engine.
	/// </summary>
	/// <param name="type">The corpus folder: <c>flowchart</c>, <c>state</c>, <c>class</c>, <c>er</c>, <c>requirement</c>, <c>agentflow</c> or <c>usecase</c>.</param>
	public static List<ElkDrawingOutcome> Run(string corpus, IReadOnlyList<ElkInputOutcome> inputs, string type = "flowchart", bool engine = false)
	{
		var recording = new Recording();
		var provider = engine
			? new StmFactsProvider()
			: new StmFactsProvider(RecordedStm(recording), recording.Result);
		var tolerances = Tolerance.Read(Path.Combine(corpus, "tolerances"), []);
		var inputSame = inputs.ToDictionary(outcome => outcome.Case, outcome => outcome.Same, StringComparer.Ordinal);
		var outcomes = new List<ElkDrawingOutcome>();
		foreach (var file in ElkRecords.Files(corpus).Where(file => file.StartsWith(type + "/", StringComparison.Ordinal)))
		{
			var name = file[..^".elk.txt".Length];
			var records = ElkRecords.ReadLayered(Path.Combine(corpus, file));
			if (records.Count == 0 && !engine)
			{
				// A call that repeats a node id, as some fuzz finds give mermaid.js, has no result to draw from.
				continue;
			}

			if (records.Count != 1 && !engine)
			{
				outcomes.Add(new ElkDrawingOutcome(name, false, $"{records.Count} layered calls", null, null));
				continue;
			}

			recording.Current = records.Count == 1 ? records[0] : null;
			try
			{
				var facts = provider.Facts(CorpusComparison.Source(corpus, name), name);
				var comparison = Comparer.Compare(name, OracleFiles.Read(corpus, name), facts, tolerances.GetValueOrDefault(type));
				outcomes.Add(new ElkDrawingOutcome(name, inputSame.GetValueOrDefault(name), null, comparison, facts.Svg));
			}
			catch (Exception e) when (e is not OutOfMemoryException)
			{
				outcomes.Add(new ElkDrawingOutcome(name, inputSame.GetValueOrDefault(name), e.GetType().Name + ": " + e.Message, null, null));
			}
		}

		return outcomes;
	}
}
