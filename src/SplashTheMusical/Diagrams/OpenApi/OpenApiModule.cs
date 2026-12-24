using System.Text;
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
	/// Lays out the level, page and filter that <see cref="RenderOptions.Focus"/>, <see cref="RenderOptions.LevelPage"/>
	/// and <see cref="RenderOptions.LevelFilter"/> name, or else the level the <c>focus</c> of the config's <c>openapi</c>
	/// block names, in the frame the block's <c>width</c>, <c>height</c> and <c>rows</c> set. A frame that cannot be drawn
	/// is a warning, and <see cref="LevelFrame.Default"/> is drawn.
	/// </summary>
	public override OpenApiLayout Layout(OpenApiDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var warnings = new List<MermaidDiagnostic>();
		var view = Resolve(document, context.Config, context.Level, warnings);
		foreach (var warning in warnings)
		{
			context.Report(warning);
		}

		return new OpenApiLayout(view) { ViewBox = new SvgViewBox(0, 0, view.Frame.Width, view.Frame.Height) };
	}

	internal override LevelView View(MermaidDocument document, MermaidConfig config, LevelChoice? choice, ICollection<MermaidDiagnostic>? diagnostics)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(config);
		return Resolve(AsDocument(document) ?? throw new ArgumentException("The openapi module draws an openapi document.", nameof(document)), config, choice, diagnostics);
	}

	private static LevelView Resolve(OpenApiDocument spec, MermaidConfig config, LevelChoice? choice, ICollection<MermaidDiagnostic>? diagnostics)
	{
		var block = config.OpenApi;
		var frame = LevelFrame.Default;
		if (block.SetsFrame)
		{
			if (Frame(block, out var problem) is { } set)
			{
				frame = set;
			}
			else
			{
				diagnostics?.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, $"The frame of the openapi block cannot be drawn, so the frame of 640 by 360 with 8 rows is. {problem}", 0, 0));
			}
		}

		return LevelView.Resolve(OpenApiLevels.Build(spec), frame, choice, block.Focus, diagnostics);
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
		var view = layout.View;
		LevelRenderer.Render(svg, view.Trail, view.Frame, LevelStyle.From(context), context.TextMeasurer, context.SvgId, view.Page, view.Filter);
	}
}

/// <summary>The level a render draws, with the way down to it, its page and filter, and the frame it is drawn in.</summary>
internal sealed class OpenApiLayout(LevelView view) : DiagramLayout(view.Frame.Width, view.Frame.Height)
{
	public LevelView View { get; } = view;

	public LevelTrail Trail => View.Trail;

	public LevelFrame Frame => View.Frame;
}
