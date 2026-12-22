using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical;

/// <summary>
/// What a viewer that draws pictures rather than a DOM needs to play the viewer kernel's collapse plan: a flowchart drawn
/// with each node and group on a layer of its own, with its box, and the options a collapsible flowchart is drawn with. docs/viewers.md's "The motion of a collapse" describes the plan.
/// </summary>
public static class CollapseLayers
{
	/// <summary>The layout a collapsible flowchart is drawn with unless its source names one, so a group opens in place.</summary>
	public const string Layout = "dread.levels";

	/// <summary>
	/// <paramref name="options"/> with the site config's layout <see cref="Layout"/>, which a source's own layout
	/// overrides, and the closed groups <paramref name="collapsed"/>, or the source's when it is <c>null</c>.
	/// </summary>
	public static RenderOptions Collapsible(RenderOptions? options, IReadOnlyCollection<string>? collapsed)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		if (options?.SiteConfig is { Entries: { } known })
		{
			foreach (var entry in known)
			{
				entries[entry.Key] = entry.Value;
			}
		}

		entries["layout"] = MermaidValue.FromString(Layout);
		return (options ?? new RenderOptions()) with { SiteConfig = MermaidValue.FromEntries(entries), CollapsedGroups = collapsed };
	}

	/// <summary>
	/// The drawing of <paramref name="source"/> in the attribute output with each node and group of a flowchart on a layer
	/// of its own. Each layer has its <see cref="AnimatedLayer.Box"/>, and each group's its frame cut out as
	/// <see cref="AnimatedLayer.Shape"/>, so a viewer moves a node, resizes a frame and moves its title. The edges and
	/// their labels are in the <c>static:&lt;n&gt;</c> layers between, which a viewer fades as one. The tracks only mark
	/// the layers, and the animation is not meant to be played: at its end it draws the still. <c>null</c> for a source
	/// that is not a flowchart.
	/// </summary>
	public static AnimatedSvg? Render(Mermaid mermaid, string source, RenderOptions? options)
	{
		ArgumentNullException.ThrowIfNull(mermaid);
		ArgumentNullException.ThrowIfNull(source);
		if (mermaid.Parse(source.AsSpan()) is not FlowchartDocument flowchart)
		{
			return null;
		}

		var span = TimeSpan.FromSeconds(1);
		var tracks = new List<AnimationTrack>();
		foreach (var node in flowchart.Nodes)
		{
			tracks.Add(Track(node.Id, AnimationElementKind.Node, AnimationProperty.Scale, span, new AnimationNumber(1)));
		}

		foreach (var group in flowchart.Subgraphs)
		{
			tracks.Add(Track(group.Id, AnimationElementKind.Group, AnimationProperty.Scale, span, new AnimationNumber(1)));
			tracks.Add(Track(group.Id, AnimationElementKind.Group, AnimationProperty.Fill, span, AnimationColor.Inherit));
		}

		var animation = new DiagramAnimation
		{
			Tracks = tracks,
			Steps = [new AnimationStep(TimeSpan.Zero, span, "", null, null)],
			Duration = span,
			Loop = false,
		};
		flowchart.Animation = animation;
		var given = options ?? new RenderOptions();
		var layered = given with
		{
			Output = given.Output is { PresentationAttributes: true } output ? output : SvgOutput.Attributes,
			Animation = new AnimationOptions { Enabled = true, Autoplay = false },
		};
		return mermaid.Render(flowchart, layered).Animation;
	}

	private static AnimationTrack Track(string id, AnimationElementKind kind, AnimationProperty property, TimeSpan end, AnimationValue value) => new()
	{
		Target = id,
		Property = property,
		Elements = [new AnimationElement(id, kind)],
		Reversed = [],
		Begin = TimeSpan.Zero,
		End = end,
		Keyframes = [new AnimationKeyframe(TimeSpan.Zero, value, AnimationEase.Linear), new AnimationKeyframe(end, value, AnimationEase.Linear)],
	};
}
