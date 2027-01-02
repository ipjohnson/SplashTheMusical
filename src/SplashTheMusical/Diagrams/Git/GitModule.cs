using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// The git graph of <c>packages/mermaid/src/diagrams/git</c>: the detector <c>/^\s*gitGraph/</c> of
/// <c>gitGraphDetector.ts</c>, the parser of <see cref="GitParser"/> and the writer of <see cref="GitWriter"/>, the
/// layout of <see cref="GitLayoutStep"/> and the renderer of <see cref="GitRenderer"/>, which port
/// <c>gitGraphRenderer.ts</c>, and the styles of <see cref="GitStyles"/>. It animates on the elements
/// <see cref="GitAnimation"/> names, and its commits land in order, the arrows into each drawing first. In a look that
/// enhances the type, <see cref="GitEnhancedLayoutStep"/> and <see cref="GitEnhancedRenderer"/> draw it.
/// </summary>
public sealed class GitModule : DiagramModule<GitDocument, GitLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static GitModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => GitAnimation.Scope((GitDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Landing(scope, from);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "walk";

	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		var drawn = (GitLayout)layout;
		return drawn.Enhanced is { } enhanced ? GitAnimation.Target(enhanced, element) : GitAnimation.Target(drawn, context.Config, element);
	}

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element)
	{
		var drawn = (GitLayout)layout;
		return drawn.Enhanced is { } enhanced ? GitAnimation.Place(enhanced, element) : GitAnimation.Place(drawn, element);
	}

	internal override IReadOnlyList<ShapeBounds> Texts(DiagramLayout layout, DiagramRenderContext context) =>
		((GitLayout)layout).Enhanced is { } enhanced ? enhanced.TextBoxes() : [];

	internal override ShapeBounds StatesBox(DiagramLayout layout, AnimationStates states, Func<string, double> pillWidth) =>
		((GitLayout)layout).Enhanced is { } enhanced ? GitAnimation.StatesBox(enhanced, states, pillWidth) : ShapeBounds.None;

	/// <remarks>A follower fades with its commit or its branch and moves nowhere. mermaid.js's layout has none.</remarks>
	internal override (double X, double Y)? FollowerNudge(DiagramLayout layout) => ((GitLayout)layout).Enhanced is null ? null : (0, 0);

	internal override bool TravelsOverRows(DiagramLayout layout)
	{
		foreach (var path in ((GitLayout)layout).Enhanced?.Paths ?? [])
		{
			if (path.Runs.Count > 1)
			{
				return true;
			}
		}

		return false;
	}

	/// <remarks>A highlight of an arrow over two rows is drawn by overlays, which the layout alone knows.</remarks>
	internal override bool LayersDrawMore(MermaidDocument document, DiagramAnimation animation)
	{
		foreach (var track in animation.Tracks)
		{
			if (track.Travel?.Highlight is not null)
			{
				return true;
			}
		}

		return false;
	}

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => GitStyles.Rules(config);

	public override string DiagramType => "gitGraph";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("gitGraph", StringComparison.Ordinal);

	protected override GitDocument? AsDocument(MermaidDocument document) => document as GitDocument;

	protected override GitLayout? AsLayout(DiagramLayout layout) => layout as GitLayout;

	public override GitDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return GitParser.Parse(source, context);
	}

	public override void Write(GitDocument document, StringBuilder output) => GitWriter.Write(document, output);

	internal override bool DrawsFrame(DiagramRenderContext context) => context.Look.Enhances(DiagramType);

	public override GitLayout Layout(GitDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return DrawsFrame(context) ? GitEnhancedLayoutStep.Run(document, context) : GitLayoutStep.Run(document, context);
	}

	public override void Render(GitDocument document, GitLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(context);
		if (layout.Enhanced is { } enhanced)
		{
			GitEnhancedRenderer.Render(enhanced, svg, Mermaid.FontFamily(context.Config), context.TextMeasurer, context.Checkpoint, new AnimationPlayers(context.Animation, context.States, context.Messages, context.Scaled, svg.RecordsLayers));
			return;
		}

		var arrowWidth = context.States is null ? 0 : GitAnimation.ArrowWidth(context.Config);
		GitRenderer.Render(layout, svg, context.SvgId, context.Animation, context.States, context.Messages, arrowWidth);
	}
}
