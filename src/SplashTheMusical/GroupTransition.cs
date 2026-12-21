using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical;

/// <summary>
/// The drawing after a group opens or closes, and the motion from the drawing before: an <see cref="AnimatedSvg"/> that
/// starts with each node where it was and ends with the drawing after, which a viewer plays as it plays an
/// <c>animation:</c> block, over the drawing before as it fades out.
/// </summary>
public sealed class GroupTransition
{
	internal GroupTransition(RenderedSvg still, AnimatedSvg? motion, double shiftX, double shiftY, double fadeOut)
	{
		Still = still;
		Motion = motion;
		ShiftX = shiftX;
		ShiftY = shiftY;
		FadeOut = fadeOut;
	}

	/// <summary>The render with the groups closed that the state after closes, which the viewer shows once the motion ends.</summary>
	public RenderedSvg Still { get; }

	/// <summary>The motion, which ends with the drawing after, or <c>null</c> when the diagram has no group that moves.</summary>
	public AnimatedSvg? Motion { get; }

	/// <summary>
	/// How far the anchor's title moved, in the diagram's units: the drawing after's minus the drawing before's. The
	/// viewer moves its camera by it, so the title stays under the pointer, and draws the drawing before moved by it.
	/// </summary>
	public double ShiftX { get; }

	/// <inheritdoc cref="ShiftX"/>
	public double ShiftY { get; }

	/// <summary>The seconds from the start of the motion over which the drawing before fades out.</summary>
	public double FadeOut { get; }
}

/// <summary>Renders a <see cref="GroupTransition"/> of a flowchart's groups, for a viewer that opens and closes them, as docs/viewers.md says.</summary>
public static class GroupTransitions
{
	/// <summary>The seconds a transition lasts: within the 300 ms docs/viewers.md sets.</summary>
	public const double DefaultDuration = 0.3;

	/// <summary>How far below the top of an open group's frame its title's middle is taken to be.</summary>
	public const double TitleOffset = 12;

	/// <summary>
	/// The transition of <paramref name="source"/> from the closed groups <paramref name="from"/> to the closed groups
	/// <paramref name="to"/>, each a value of <see cref="RenderOptions.CollapsedGroups"/>. <paramref name="anchor"/>, the group that was clicked, keeps its title in place.
	/// <paramref name="options"/> are the render's, such as the attribute output and a look. A source that is not a
	/// flowchart gives the still alone.
	/// </summary>
	public static GroupTransition Render(Mermaid mermaid, string source, RenderOptions? options, IReadOnlyCollection<string> from, IReadOnlyCollection<string> to, string? anchor, double duration = DefaultDuration)
	{
		ArgumentNullException.ThrowIfNull(mermaid);
		ArgumentNullException.ThrowIfNull(source);
		var shared = (options ?? new RenderOptions()) with { CollapsedGroups = to };
		var still = mermaid.Render(source.AsSpan(), shared);
		if (mermaid.Parse(source.AsSpan()) is not FlowchartDocument flowchart || !(duration > 0))
		{
			return new GroupTransition(still, null, 0, 0, 0);
		}

		var quiet = shared with { Diagnostics = null, Animation = new AnimationOptions { Enabled = true, Autoplay = true } };
		var before = Boxes(mermaid, source, quiet with { CollapsedGroups = from }, flowchart);
		var after = Boxes(mermaid, source, quiet, flowchart);
		double shiftX = 0, shiftY = 0;
		if (anchor is not null && before.TryGetValue(anchor, out var a) && after.TryGetValue(anchor, out var b))
		{
			var (x0, y0) = Title(a, Contains(from, anchor));
			var (x1, y1) = Title(b, Contains(to, anchor));
			(shiftX, shiftY) = (x1 - x0, y1 - y0);
		}

		var parents = Parents(flowchart, mermaid.Groups(source, shared));
		var span = TimeSpan.FromTicks((long)Math.Round(duration * TimeSpan.TicksPerSecond));
		var tracks = new List<AnimationTrack>();
		foreach (var entry in after)
		{
			var id = entry.Key;
			var (cx, cy) = Center(entry.Value);
			var start = before.TryGetValue(id, out var was) ? was : null;
			var fades = start is null;
			if (start is null)
			{
				var parent = Parent(parents, id);
				while (parent is not null && !before.TryGetValue(parent, out start))
				{
					parent = Parent(parents, parent);
				}
			}

			if (start is not null)
			{
				var (sx, sy) = Center(start);
				var (dx, dy) = (sx + shiftX - cx, sy + shiftY - cy);
				if (Math.Abs(dx) > 0.01 || Math.Abs(dy) > 0.01)
				{
					tracks.Add(Track(id, AnimationElementKind.Node, AnimationProperty.Translate, TimeSpan.Zero, span, new AnimationPoint(dx, dy), new AnimationPoint(0, 0)));
				}
			}

			if (fades)
			{
				var begin = start is null ? TimeSpan.FromTicks(span.Ticks * 3 / 10) : TimeSpan.Zero;
				tracks.Add(Track(id, AnimationElementKind.Node, AnimationProperty.Opacity, begin, span, new AnimationNumber(0), new AnimationNumber(1)));
			}
		}

		foreach (var edge in flowchart.Edges)
		{
			tracks.Add(Track(edge.Id, AnimationElementKind.Edge, AnimationProperty.Opacity, TimeSpan.FromTicks(span.Ticks / 2), span, new AnimationNumber(0), new AnimationNumber(1)));
		}

		if (tracks.Count == 0)
		{
			return new GroupTransition(still, null, shiftX, shiftY, 0);
		}

		var moved = (FlowchartDocument)mermaid.Parse(source.AsSpan());
		moved.Animation = Animation(tracks, span);
		var motion = mermaid.Render(moved, quiet).Animation;
		return new GroupTransition(still, motion, shiftX, shiftY, duration / 2);
	}

	// The box of each node and group the render draws, from a render whose animation scales each of them by 1.
	private static Dictionary<string, AnimationBox> Boxes(Mermaid mermaid, string source, RenderOptions options, FlowchartDocument flowchart)
	{
		var tracks = new List<AnimationTrack>();
		var span = TimeSpan.FromSeconds(1);
		foreach (var node in flowchart.Nodes)
		{
			tracks.Add(Track(node.Id, AnimationElementKind.Node, AnimationProperty.Scale, TimeSpan.Zero, span, new AnimationNumber(1), new AnimationNumber(1)));
		}

		foreach (var group in flowchart.Subgraphs)
		{
			tracks.Add(Track(group.Id, AnimationElementKind.Group, AnimationProperty.Scale, TimeSpan.Zero, span, new AnimationNumber(1), new AnimationNumber(1)));
		}

		var boxes = new Dictionary<string, AnimationBox>(StringComparer.Ordinal);
		var probe = (FlowchartDocument)mermaid.Parse(source.AsSpan());
		probe.Animation = Animation(tracks, span);
		if (mermaid.Render(probe, options).Animation is { } animated)
		{
			foreach (var layer in animated.Layers)
			{
				if (layer.Box is { } box && !boxes.ContainsKey(layer.Id))
				{
					boxes[layer.Id] = box;
				}
			}
		}

		return boxes;
	}

	// The innermost group around each node and group.
	private static Dictionary<string, string> Parents(FlowchartDocument flowchart, IReadOnlyList<DiagramGroup> groups)
	{
		var depth = new Dictionary<string, int>(StringComparer.Ordinal);
		var parents = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var group in groups)
		{
			depth[group.Id] = group.Depth;
			if (group.Parent is not null)
			{
				parents[group.Id] = group.Parent;
			}
		}

		foreach (var subgraph in flowchart.Subgraphs)
		{
			var own = depth.TryGetValue(subgraph.Id, out var d) ? d : 0;
			foreach (var member in subgraph.Nodes)
			{
				if (depth.ContainsKey(member))
				{
					continue;
				}

				if (!parents.TryGetValue(member, out var known) || !depth.TryGetValue(known, out var knownDepth) || knownDepth < own)
				{
					parents[member] = subgraph.Id;
				}
			}
		}

		return parents;
	}

	private static bool Contains(IReadOnlyCollection<string> ids, string id)
	{
		foreach (var each in ids)
		{
			if (each == id)
			{
				return true;
			}
		}

		return false;
	}

	private static string? Parent(Dictionary<string, string> parents, string id) => parents.TryGetValue(id, out var parent) ? parent : null;

	private static (double X, double Y) Center(AnimationBox box) => (box.X + (box.Width / 2), box.Y + (box.Height / 2));

	private static (double X, double Y) Title(AnimationBox box, bool closed) =>
		closed ? Center(box) : (box.X + (box.Width / 2), box.Y + Math.Min(box.Height / 2, TitleOffset));

	private static AnimationTrack Track(string id, AnimationElementKind kind, AnimationProperty property, TimeSpan begin, TimeSpan end, AnimationValue from, AnimationValue to) => new()
	{
		Target = id,
		Property = property,
		Elements = [new AnimationElement(id, kind)],
		Reversed = [],
		Begin = begin,
		End = end,
		Keyframes = [new AnimationKeyframe(begin, from, AnimationEase.Linear), new AnimationKeyframe(end, to, AnimationEase.EaseOut)],
	};

	private static DiagramAnimation Animation(List<AnimationTrack> tracks, TimeSpan duration) => new()
	{
		Tracks = tracks,
		Steps = [new AnimationStep(TimeSpan.Zero, duration, "", null, null)],
		Duration = duration,
		Loop = false,
	};
}
