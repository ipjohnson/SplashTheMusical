using System.Text;
using SplashTheMusical.Config;
using SplashTheMusical.Levels;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Data;

/// <summary>
/// STM's own data documents: a keyword line <c>json</c>, <c>yaml</c> or <c>toml</c>, then the document, drawn one level
/// at a time in a frame of fixed size under breadcrumbs by <see cref="LevelRenderer"/>. mermaid.js has no such type. The
/// config's <c>data</c> block sets the frame and the focus, and <see cref="RenderOptions.Focus"/> comes before its focus.
/// </summary>
internal sealed class DataModule : DiagramModule<DataDocument, DataLayout>
{
	internal const string Type = "data";

	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static DataModule Instance { get; } = new();

	public override string DiagramType => Type;

	/// <summary>Whether the text starts with a keyword, <c>json</c>, <c>yaml</c> or <c>toml</c>, that ends at a space or the end.</summary>
	public override bool Detect(ReadOnlySpan<char> text) =>
		(text.StartsWith("json", StringComparison.Ordinal) || text.StartsWith("yaml", StringComparison.Ordinal) || text.StartsWith("toml", StringComparison.Ordinal))
		&& (text.Length == 4 || char.IsWhiteSpace(text[4]));

	protected override DataDocument? AsDocument(MermaidDocument document) => document as DataDocument;

	protected override DataLayout? AsLayout(DiagramLayout layout) => layout as DataLayout;

	public override DataDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return DataReader.Read(source, context);
	}

	public override void Write(DataDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		output.Append(DataDocument.Keyword(document.Format)).Append('\n').Append(document.Text);
		if (document.Text.Length > 0 && document.Text[^1] != '\n')
		{
			output.Append('\n');
		}
	}

	/// <summary>
	/// Lays out the level, page and filter that <see cref="RenderOptions.Focus"/>, <see cref="RenderOptions.LevelPage"/>
	/// and <see cref="RenderOptions.LevelFilter"/> name, or else the level the <c>focus</c> of the config's <c>data</c>
	/// block names, in the frame the block sets. A focus that names no level and a frame that cannot be drawn are
	/// warnings, and the top level and <see cref="LevelFrame.Default"/> are drawn.
	/// </summary>
	/// <exception cref="MermaidParseException">A document a host built has text its format's reader refuses.</exception>
	public override DataLayout Layout(DataDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var warnings = new List<MermaidDiagnostic>();
		var view = Resolve(document, context.Config, context.Level, context.Limits, context.Checkpoint, warnings);
		foreach (var warning in warnings)
		{
			context.Report(warning);
		}

		return new DataLayout(view);
	}

	internal override LevelView View(MermaidDocument document, MermaidConfig config, LevelChoice? choice, ICollection<MermaidDiagnostic>? diagnostics)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(config);
		var data = AsDocument(document) ?? throw new ArgumentException("The data module draws a data document.", nameof(document));
		return Resolve(data, config, choice, ResourceLimits.Default, default, diagnostics);
	}

	public override void Render(DataDocument document, DataLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		var view = layout.View;
		LevelRenderer.Render(svg, view.Trail, view.Frame, LevelStyle.From(context), context.TextMeasurer, context.SvgId, view.Page, view.Filter);
	}

	private static LevelView Resolve(DataDocument document, MermaidConfig config, LevelChoice? choice, ResourceLimits limits, Checkpoint checkpoint, ICollection<MermaidDiagnostic>? diagnostics)
	{
		var data = document.Tree ?? Read(document, limits, checkpoint);
		var block = config.Data;
		var frame = LevelBlock.FrameOf(block, LevelConfig.DataKey, diagnostics);
		return LevelView.Resolve(DataLevels.Tree(data, document.Format), frame, choice, block.Focus, diagnostics);
	}

	private static DataTree Read(DataDocument document, ResourceLimits limits, Checkpoint checkpoint)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		return DataReader.ReadTree(document.Format, document.Text, 1, limits, checkpoint, diagnostics)
			?? throw new MermaidParseException(diagnostics);
	}
}

/// <summary>The level a render draws, with the way down to it, its page and filter, and the frame it is drawn in.</summary>
internal sealed class DataLayout : DiagramLayout
{
	internal DataLayout(LevelView view)
		: base(view.Frame.Width, view.Frame.Height)
	{
		View = view;
		ViewBox = new SvgViewBox(0, 0, view.Frame.Width, view.Frame.Height);
	}

	public LevelView View { get; }

	public LevelTrail Trail => View.Trail;

	/// <summary>The focus that names the level drawn, as <see cref="RenderOptions.Focus"/> takes it, and empty for the top level.</summary>
	public string Focus => Trail.Focus();

	/// <summary>The breadcrumbs' texts, from the top level to the level drawn.</summary>
	public IReadOnlyList<string> Crumbs => Trail.Crumbs();
}
