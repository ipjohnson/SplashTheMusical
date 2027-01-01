using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Levels;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// The base of the module of a type drawn one level at a time in a frame of fixed size, with the breadcrumbs of the way
/// down to it. A type gives the levels of its document with <see cref="Tree"/>. The base gives it
/// <see cref="RenderOptions.Focus"/>, <see cref="RenderOptions.LevelPage"/> and <see cref="RenderOptions.LevelFilter"/>,
/// the config block that <see cref="DiagramModuleBase.DiagramType"/> names, <see cref="Mermaid.Level"/> and the
/// <c>drill</c> steps of an animation. <see cref="LevelRenderer"/> draws a level.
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
	/// when the frame has no room for them.
	/// </summary>
	protected virtual LevelTree Tree(TDocument document, LevelFrame frame, ResourceLimits limits, Checkpoint checkpoint) => Tree(document, limits, checkpoint);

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
	/// level and each level the steps drill to, and the level the animation ends in is the one shown.
	/// </summary>
	/// <exception cref="MermaidParseException">A document a host built has text its reader refuses.</exception>
	public sealed override LevelLayout Layout(TDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var warnings = new List<MermaidDiagnostic>();
		var frame = LevelBlock.FrameOf(context.Config.Level, DiagramType, warnings);
		var tree = Tree(document, frame, context.Limits, context.Checkpoint);
		var view = LevelView.Resolve(tree, frame, context.Level, context.Config.Level.Focus, warnings);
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
				return new LevelLayout(new LevelView(ended, view.Frame, 0, ended.Level.DefaultFilter)) { Played = shown, Final = final };
			}
		}

		return new LevelLayout(view);
	}

	internal sealed override LevelView View(MermaidDocument document, MermaidConfig config, LevelChoice? choice, ICollection<MermaidDiagnostic>? diagnostics)
	{
		ArgumentNullException.ThrowIfNull(config);
		var frame = LevelBlock.FrameOf(config.Level, DiagramType, diagnostics);
		return LevelView.Resolve(TreeOf(document, frame), frame, choice, config.Level.Focus, diagnostics);
	}

	public sealed override void Render(TDocument document, LevelLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		var style = LevelStyle.From(context);
		var view = layout.View;
		if (layout.Played is not { } played)
		{
			LevelRenderer.Render(svg, view.Trail, view.Frame, style, context.TextMeasurer, context.SvgId, view.Page, view.Filter);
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
			LevelRenderer.Render(svg, played[i], view.Frame, style, context.TextMeasurer, i == layout.Final ? context.SvgId : $"{context.SvgId}-level-{i}");
			AnimationStylesheet.EndGroup(svg, grouped);
			svg.EndLayer();
		}
	}

	/// <summary>The levels in the frame that the document's own config sets, which an animation's steps name.</summary>
	private LevelTree TreeOf(MermaidDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		return TreeOf(document, LevelBlock.FrameOf(MermaidConfig.Resolve(null, document, DiagramType).Level, DiagramType, null));
	}

	private LevelTree TreeOf(MermaidDocument document, LevelFrame frame)
	{
		ArgumentNullException.ThrowIfNull(document);
		var own = AsDocument(document) ?? throw new ArgumentException($"A {document.DiagramType} document is not one the {DiagramType} module reads.", nameof(document));
		return Tree(own, frame, ResourceLimits.Default, default);
	}
}
