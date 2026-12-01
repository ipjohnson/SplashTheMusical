using System.Text;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Conformance;

/// <summary>One flowchart case drawn from ELK's recorded result through <see cref="FlowchartElk.Draw"/>.</summary>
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
/// The ceiling of rollout step 12 of docs/layered-layout/design.md: each flowchart case with an ELK recording drawn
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

	/// <summary>The flowchart module of one diagram type, laying out with the glue from the current case's recording.</summary>
	private sealed class RecordedModule(string diagramType, Recording recording) : DiagramModule<FlowchartDocument, FlowchartLayout>, IDiagramStyles
	{
		private readonly FlowchartModule _inner = new(diagramType);

		IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => ((IDiagramStyles)_inner).StyleRules(config);

		public override string DiagramType => _inner.DiagramType;

		public override bool Detect(ReadOnlySpan<char> text) => _inner.Detect(text);

		public override FlowchartDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => _inner.Parse(source, context);

		public override void Write(FlowchartDocument document, StringBuilder output) => _inner.Write(document, output);

		public override FlowchartLayout Layout(FlowchartDocument document, DiagramRenderContext context) => recording.Layout(document, context);

		public override void Render(FlowchartDocument document, FlowchartLayout layout, SvgWriter svg, DiagramRenderContext context) =>
			_inner.Render(document, layout, svg, context);
	}

	/// <summary>The recording of the case being drawn.</summary>
	private sealed class Recording(bool engine)
	{
		public ElkRecord? Current { get; set; }

		public FlowchartLayout Layout(FlowchartDocument document, DiagramRenderContext context)
		{
			if (engine)
			{
				return new FlowchartModule(document.DiagramType).Layout(document, context);
			}

			var record = Current ?? throw new InvalidOperationException("No recording is set.");
			return new FlowchartModule(document.DiagramType).LayoutFromElk(document, context, _ => Result(record));
		}
	}

	/// <summary>
	/// Draws every flowchart case with an ELK recording, in ordinal order: from the recorded result, or with
	/// <paramref name="engine"/> as <see cref="FlowchartModule.Layout"/> draws it, through the layered engine.
	/// </summary>
	public static List<ElkDrawingOutcome> Run(string corpus, IReadOnlyList<ElkInputOutcome> inputs, bool engine = false)
	{
		var recording = new Recording(engine);
		var stm = new Mermaid(
			new MermaidOptions { SiteConfig = StmFactsProvider.OracleSite, Limits = ResourceLimits.Unlimited },
			[new RecordedModule(FlowchartModule.FlowchartV2, recording), new RecordedModule(FlowchartModule.FlowchartElk, recording)]);
		var provider = new StmFactsProvider(stm, recording.Layout);
		var tolerances = Tolerance.Read(Path.Combine(corpus, "tolerances"), []);
		var inputSame = inputs.ToDictionary(outcome => outcome.Case, outcome => outcome.Same, StringComparer.Ordinal);
		var outcomes = new List<ElkDrawingOutcome>();
		foreach (var file in ElkRecords.Files(corpus).Where(file => file.StartsWith("flowchart/", StringComparison.Ordinal)))
		{
			var name = file[..^".elk.txt".Length];
			var records = ElkRecords.ReadLayered(Path.Combine(corpus, file));
			if (records.Count != 1 && !engine)
			{
				outcomes.Add(new ElkDrawingOutcome(name, false, $"{records.Count} layered calls", null, null));
				continue;
			}

			recording.Current = records.Count == 1 ? records[0] : null;
			try
			{
				var facts = provider.Facts(CorpusComparison.Source(corpus, name));
				var comparison = Comparer.Compare(name, OracleFiles.Read(corpus, name), facts, tolerances.GetValueOrDefault("flowchart"));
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
