using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Levels;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.OpenApi;

/// <summary>
/// The module of the diagram type <c>openapi</c>, STM's own: an OpenAPI 3.0 or 3.1 spec, drawn as the one level that
/// <see cref="RenderOptions.Focus"/> names in a frame of fixed size, with the breadcrumbs of the way down to it.
/// <see cref="OpenApiLevels"/> maps the spec onto the levels, and <see cref="LevelRenderer"/> draws one.
/// </summary>
internal sealed class OpenApiModule : DiagramModule<OpenApiDocument, OpenApiLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static OpenApiModule Instance { get; } = new();

	public override string DiagramType => OpenApiDocument.Type;

	public override bool Detect(ReadOnlySpan<char> text) => OpenApiDetector.IsSpec(text, allowMarker: false);

	internal override bool Animated => true;

	/// <remarks>A target names a level by its trail, which a step's <c>drill</c> walks.</remarks>
	internal override AnimationScope AnimationScope(MermaidDocument document) =>
		Animations.AnimationScope.Drilled(OpenApiDocument.Type, new LevelDrill(OpenApiLevels.Build((OpenApiDocument)document)));

	/// <remarks>A tour shows the Paths level, then drills into each of its rows that opens a level.</remarks>
	internal override string Auto(MermaidDocument document, AnimationScope scope) => "tour";

	/// <remarks>The layout draws the levels the animation shows over each other.</remarks>
	internal override bool LaysOutPlayed => true;

	/// <remarks>The layers draw each level the animation shows, and the still only the level it ends in.</remarks>
	internal override bool LayersDrawMore(MermaidDocument document, DiagramAnimation animation) =>
		document is OpenApiDocument spec && new LevelDrill(OpenApiLevels.Build(spec)).Shown(animation).Shown.Count > 1;

	protected override OpenApiDocument? AsDocument(MermaidDocument document) => document as OpenApiDocument;

	protected override OpenApiLayout? AsLayout(DiagramLayout layout) => layout as OpenApiLayout;

	public override OpenApiDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => OpenApiReader.Read(source, context);

	/// <summary>
	/// Writes the spec as it is. A spec that starts with the YAML document marker gets the front matter <c>{}</c> before
	/// it when the preamble wrote none, so the marker is not read as the start of front matter. Front matter with nothing
	/// between its fences is not front matter.
	/// </summary>
	public override void Write(OpenApiDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		if (OpenApiDetector.StartsWithMarker(document.Spec) && !OpenApiDetector.HasFrontMatter(output.ToString()))
		{
			output.Insert(0, "---\n{}\n---\n");
		}

		output.Append(document.Spec);
	}

	/// <summary>
	/// Lays out the level that <see cref="RenderOptions.Focus"/> names, or else the <c>focus</c> of the config's
	/// <c>openapi</c> block, in the frame the block's <c>width</c>, <c>height</c> and <c>rows</c> set. A frame that
	/// cannot be drawn is a warning, and <see cref="LevelFrame.Default"/> is drawn. A render that plays an animation
	/// whose steps drill, without <see cref="RenderOptions.Focus"/>, lays out the top level and each level the steps drill
	/// to, and the level the animation ends in is the one shown.
	/// </summary>
	public override OpenApiLayout Layout(OpenApiDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var block = context.Config.OpenApi;
		var frame = LevelFrame.Default;
		if (block.SetsFrame)
		{
			if (Frame(block, out var problem) is { } set)
			{
				frame = set;
			}
			else
			{
				context.Report(new MermaidDiagnostic(DiagnosticSeverity.Warning, $"The frame of the openapi block cannot be drawn, so the frame of 640 by 360 with 8 rows is. {problem}", 0, 0));
			}
		}

		var tree = OpenApiLevels.Build(document);
		if (context.Played is { } played && context.Focus is null)
		{
			var (shown, final) = new LevelDrill(tree).Shown(played);
			if (shown.Count > 1)
			{
				return new OpenApiLayout(shown[final], frame)
				{
					ViewBox = new SvgViewBox(0, 0, frame.Width, frame.Height),
					Played = shown,
					Final = final,
				};
			}
		}

		var warnings = new List<MermaidDiagnostic>();
		var trail = LevelTrail.Resolve(tree, context.Focus ?? block.Focus, warnings);
		foreach (var warning in warnings)
		{
			context.Report(warning);
		}

		return new OpenApiLayout(trail, frame) { ViewBox = new SvgViewBox(0, 0, frame.Width, frame.Height) };
	}

	/// <summary>
	/// The frame <paramref name="block"/> sets, with <see cref="LevelFrame.Default"/>'s size where it sets none, or
	/// <c>null</c> with the reason in <paramref name="problem"/> when the frame cannot be drawn.
	/// </summary>
	internal static LevelFrame? Frame(LevelConfig block, out string? problem)
	{
		var standard = LevelFrame.Default;
		var rows = block.Rows ?? standard.Rows;
		if (rows < 1 || rows > int.MaxValue || Math.Floor(rows) != rows)
		{
			problem = $"Its rows are {JsNumber.ToString(rows)}, and a page holds a whole number of rows from 1.";
			return null;
		}

		var frame = new LevelFrame(block.Width ?? standard.Width, block.Height ?? standard.Height, (int)rows);
		problem = LevelRenderer.Problem(frame);
		return problem is null ? frame : null;
	}

	public override void Render(OpenApiDocument document, OpenApiLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		var style = LevelStyle.From(context);
		if (layout.Played is not { } played)
		{
			LevelRenderer.Render(svg, layout.Trail, layout.Frame, style, context.TextMeasurer, context.SvgId);
			return;
		}

		// An output that plays draws each level as a layer. A still output draws the level the animation ends in.
		var finalOnly = context.Animation is null && !svg.RecordsLayers;
		for (var i = 0; i < played.Count; i++)
		{
			if (finalOnly && i != layout.Final)
			{
				continue;
			}

			var id = LevelDrill.IdOf(played[i]);
			svg.BeginLayer(id);
			var grouped = AnimationStylesheet.StartGroup(svg, context.Animation?.ClassOf(id));
			LevelRenderer.Render(svg, played[i], layout.Frame, style, context.TextMeasurer, i == layout.Final ? context.SvgId : $"{context.SvgId}-level-{i}");
			AnimationStylesheet.EndGroup(svg, grouped);
			svg.EndLayer();
		}
	}
}

/// <summary>The level a render draws, with the way down to it, and the frame it is drawn in.</summary>
internal sealed class OpenApiLayout(LevelTrail trail, LevelFrame frame) : DiagramLayout(frame.Width, frame.Height)
{
	public LevelTrail Trail { get; } = trail;

	public LevelFrame Frame { get; } = frame;

	/// <summary>
	/// The levels an animation's drill steps show, the top level first, which the render draws as layers, or
	/// <c>null</c> when it shows one level.
	/// </summary>
	public IReadOnlyList<LevelTrail>? Played { get; init; }

	/// <summary>The index in <see cref="Played"/> of the level shown at the end of the cycle, which <see cref="Trail"/> is.</summary>
	public int Final { get; init; }
}
