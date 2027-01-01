using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Levels;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// The base of the module of a type drawn one level at a time in a frame, with the breadcrumbs of the way down to it. A
/// type gives the levels of its document with <see cref="Tree(TDocument, ResourceLimits, Checkpoint)"/>. The base gives it
/// <see cref="RenderOptions.Focus"/>, <see cref="RenderOptions.LevelPage"/> and <see cref="RenderOptions.LevelFilter"/>,
/// the config block that <see cref="DiagramModuleBase.DiagramType"/> names, <see cref="Mermaid.Level"/> and the
/// <c>drill</c> steps of an animation. <see cref="LevelRenderer"/> draws a level alone in a frame of fixed size. A type
/// that <see cref="HasOutline"/> is drawn by <see cref="LevelOutlineRenderer"/> with the rows of
/// <see cref="RenderOptions.OpenRows"/> open in place, unless its block's <c>view</c> is <c>levels</c>.
/// </summary>
internal abstract class LevelModule<TDocument> : DiagramModule<TDocument, LevelLayout>
	where TDocument : LevelDocument
{
	/// <summary>
	/// The levels of <paramref name="document"/>. <paramref name="limits"/> and <paramref name="checkpoint"/> hold a
	/// module that reads the text of a document a host built.
	/// </summary>
	protected abstract LevelTree Tree(TDocument document, ResourceLimits limits, Checkpoint checkpoint);

	/// <summary>
	/// The levels of <paramref name="document"/> that <paramref name="frame"/> draws, for a type whose rows open a level
	/// when the frame has no room for them, or whose texts differ in an <paramref name="outline"/>.
	/// </summary>
	protected virtual LevelTree Tree(TDocument document, LevelFrame frame, bool outline, ResourceLimits limits, Checkpoint checkpoint) => Tree(document, limits, checkpoint);

	/// <summary>Whether the type is drawn as an outline. Default: <c>false</c>, and its block's <c>view</c> and <c>open</c> are ignored.</summary>
	protected virtual bool HasOutline => false;

	internal sealed override bool DrawnInLevels => true;

	internal sealed override bool Animated => true;

	/// <remarks>A target names a level by its trail, which a step's <c>drill</c> walks.</remarks>
	internal sealed override AnimationScope AnimationScope(MermaidDocument document) =>
		Animations.AnimationScope.Drilled(DiagramType, new LevelDrill(TreeOf(document)));

	/// <remarks>A tour shows the top level, then drills into each of its rows that opens a level.</remarks>
	internal sealed override string Auto(MermaidDocument document, AnimationScope scope) => "tour";

	/// <remarks>The layout draws the levels the animation shows over each other.</remarks>
	internal sealed override bool LaysOutPlayed => true;

	/// <remarks>The layers draw each level the animation shows, and the still only the level it ends in.</remarks>
	internal sealed override bool LayersDrawMore(MermaidDocument document, DiagramAnimation animation) =>
		new LevelDrill(TreeOf(document)).Shown(animation).Shown.Count > 1;

	protected sealed override LevelLayout? AsLayout(DiagramLayout layout) => layout as LevelLayout;

	/// <summary>
	/// Lays out the level, page and filter that <see cref="RenderOptions.Focus"/>, <see cref="RenderOptions.LevelPage"/>
	/// and <see cref="RenderOptions.LevelFilter"/> name, or else the level the <c>focus</c> of the type's config block
	/// names, in the frame the block's <c>width</c>, <c>height</c> and <c>rows</c> set. A focus that names no level and a
	/// frame that cannot be drawn are warnings, and the top level and <see cref="LevelFrame.Default"/> are drawn. A
	/// render that plays an animation whose steps drill, without <see cref="RenderOptions.Focus"/>, lays out the top
	/// level and each level the steps drill to, and the level the animation ends in is the one shown. Each of them that is
	/// an outline opens the rows it opens without a list, in a frame of the most height, because they lie over each other.
	/// </summary>
	/// <exception cref="MermaidParseException">A document a host built has text its reader refuses.</exception>
	public sealed override LevelLayout Layout(TDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var warnings = new List<MermaidDiagnostic>();
		var (frame, outline) = LevelBlock.Read(context.Config.Level, DiagramType, HasOutline, warnings);
		var tree = Tree(document, frame, outline, context.Limits, context.Checkpoint);
		var view = Resolve(tree, frame, outline, context.Level, context.Config.Level, warnings, context.Checkpoint);
		foreach (var warning in warnings)
		{
			context.Report(warning);
		}

		if (context.Played is { } played && context.Focus is null)
		{
			var (shown, final) = new LevelDrill(tree).Shown(played);
			if (shown.Count > 1)
			{
				var ended = shown[final];
				return new LevelLayout(PlayedView(ended, frame, outline), frame.Height) { Played = shown, Final = final };
			}
		}

		return new LevelLayout(view);
	}

	internal sealed override LevelView View(MermaidDocument document, MermaidConfig config, LevelChoice? choice, ICollection<MermaidDiagnostic>? diagnostics)
	{
		ArgumentNullException.ThrowIfNull(config);
		var (frame, outline) = LevelBlock.Read(config.Level, DiagramType, HasOutline, diagnostics);
		return Resolve(TreeOf(document, frame, outline), frame, outline, choice, config.Level, diagnostics, default);
	}

	private static LevelView Resolve(LevelTree tree, LevelFrame frame, bool outline, LevelChoice? choice, LevelConfig block, ICollection<MermaidDiagnostic>? diagnostics, Checkpoint checkpoint) =>
		outline
			? LevelView.ResolveOutline(tree, frame, choice, block.Focus, block.Open, diagnostics, checkpoint)
			: LevelView.Resolve(tree, frame, choice, block.Focus, diagnostics);

	/// <summary>The view of a level that an animation shows: its first page, with its first filter and without a list of open rows.</summary>
	private static LevelView PlayedView(LevelTrail trail, LevelFrame frame, bool outline) =>
		new(trail, frame, 0, trail.Level.DefaultFilter, outline ? LevelOutline.Of(trail, 0, null, frame.Rows) : null);

	public sealed override void Render(TDocument document, LevelLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		var style = LevelStyle.From(context);
		var view = layout.View;
		if (layout.Played is not { } played)
		{
			Draw(svg, view, view.Height, style, context.TextMeasurer, context.SvgId);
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
			var shown = i == layout.Final ? view : PlayedView(played[i], view.Frame, view.Outline is not null);
			Draw(svg, shown, view.Frame.Height, style, context.TextMeasurer, i == layout.Final ? context.SvgId : $"{context.SvgId}-level-{i}");
			AnimationStylesheet.EndGroup(svg, grouped);
			svg.EndLayer();
		}
	}

	private static void Draw(SvgWriter svg, LevelView view, double height, LevelStyle style, ITextMeasurer measurer, string svgId)
	{
		if (view.Outline is { } outline)
		{
			LevelOutlineRenderer.Render(svg, outline, view.Frame, height, style, measurer, svgId);
		}
		else
		{
			LevelRenderer.Render(svg, view.Trail, view.Frame, style, measurer, svgId, view.Page, view.Filter);
		}
	}

	/// <summary>The levels in the frame that the document's own config sets, which an animation's steps name.</summary>
	private LevelTree TreeOf(MermaidDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var (frame, outline) = LevelBlock.Read(MermaidConfig.Resolve(null, document, DiagramType).Level, DiagramType, HasOutline, null);
		return TreeOf(document, frame, outline);
	}

	private LevelTree TreeOf(MermaidDocument document, LevelFrame frame, bool outline)
	{
		ArgumentNullException.ThrowIfNull(document);
		var own = AsDocument(document) ?? throw new ArgumentException($"A {document.DiagramType} document is not one the {DiagramType} module reads.", nameof(document));
		return Tree(own, frame, outline, ResourceLimits.Default, default);
	}
}
