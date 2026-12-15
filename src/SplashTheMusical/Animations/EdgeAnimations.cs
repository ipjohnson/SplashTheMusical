using System.Globalization;
using System.Linq;
using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Animations;

/// <summary>
/// A module whose source can animate its edges without an <c>animation</c> block, as mermaid.js's own syntax does, which
/// the animation of <see cref="Mermaid.Render(MermaidDocument, RenderOptions?, CancellationToken)"/> plays with the
/// block's tracks.
/// </summary>
internal interface IEdgeAnimations
{
	/// <summary>
	/// Whether the source of <paramref name="document"/> may animate an edge, read without a layout, so a diagram that
	/// cannot is drawn once.
	/// </summary>
	bool MayAnimateEdges(MermaidDocument document);

	/// <summary>The edges <paramref name="layout"/> draws that mermaid.js animates, or <c>null</c> when it animates none.</summary>
	EdgeAnimations? EdgeAnimations(DiagramLayout layout);
}

/// <summary>
/// An edge whose dashes mermaid.js's stylesheet moves: the dash pattern and offset its path has, the units a second the
/// offset falls by, which is negative when the dashes run backwards, and the length of the stylesheet's animation.
/// </summary>
internal sealed record EdgeFlow(string Edge, IReadOnlyList<double> Pattern, double Offset, double Speed, TimeSpan Period);

/// <summary>An edge of <c>step</c> <paramref name="Step"/>, whose dot mermaid.js runs along it in that step.</summary>
internal sealed record EdgeStep(string Edge, int Step);

/// <summary>
/// mermaid.js's own animations of a diagram's edges, as basic actions read them: each edge whose dashes move is a
/// <c>flow</c> for the whole cycle, and each step edge a <c>travel</c> in its step.
/// </summary>
/// <param name="Flows">The edges whose dashes move, in source order.</param>
/// <param name="Steps">The step edges, in source order.</param>
/// <param name="StepDuration">The time of one step, <c>flowchart.stepDuration</c>.</param>
/// <param name="StepCount">The highest step of the diagram, which sets the length of mermaid.js's cycle of steps.</param>
internal sealed record EdgeAnimations(IReadOnlyList<EdgeFlow> Flows, IReadOnlyList<EdgeStep> Steps, TimeSpan StepDuration, long StepCount)
{
	/// <summary>The width of a travel's highlight, as mermaid.js's <c>edge-step-highlight</c> draws it.</summary>
	private const double HighlightWidth = 4;

	/// <summary>The opacity of a travel's highlight, as mermaid.js's <c>edge-step-highlight</c> draws it.</summary>
	private const double HighlightOpacity = 0.6;

	/// <summary>
	/// The animation <paramref name="block"/> and these edges play together. The edges' tracks follow the block's, and a
	/// track of the block replaces an edge's track of the same property when it names the edge, as a track replaces
	/// what a basic form gave. A flow runs from 0 to the end of the cycle, and a step edge's travel runs in its step,
	/// with a highlight until the step ends.
	/// </summary>
	/// <remarks>
	/// Without a block, or with one that lasts no time, the cycle is mermaid.js's cycle of steps, or else the longest
	/// stylesheet animation of the flows. Its steps are mermaid.js's, each labelled as a <c>travel</c> of its first edge
	/// is, or one step for flows alone, and it loops with no hold, as mermaid.js's animations repeat. With a block, the
	/// cycle is the longer of the block's and the cycle of steps, and the steps are the block's, with a last step after
	/// them when the cycle of steps runs past them.
	/// </remarks>
	/// <param name="dropped">
	/// Why the edges' animations were left out, when they would pass <see cref="ResourceLimits.MaxAnimationTracks"/>,
	/// <see cref="ResourceLimits.MaxAnimationKeyframes"/> or <see cref="ResourceLimits.MaxAnimationDuration"/>, or <c>null</c>.
	/// </param>
	public DiagramAnimation? With(DiagramAnimation? block, AnimationScope scope, ResourceLimits limits, out string? dropped)
	{
		ArgumentNullException.ThrowIfNull(scope);
		ArgumentNullException.ThrowIfNull(limits);
		dropped = null;
		var edges = new Dictionary<string, ScopeElement>(StringComparer.Ordinal);
		foreach (var element in scope.Elements)
		{
			if (element.Element.Kind == AnimationElementKind.Edge)
			{
				edges.TryAdd(element.Element.Id, element);
			}
		}

		var flows = Flows.Where(f => edges.ContainsKey(f.Edge)).ToList();
		var steps = Steps.Where(s => edges.ContainsKey(s.Edge)).OrderBy(s => s.Step).ToList();
		if (flows.Count == 0 && steps.Count == 0)
		{
			return block;
		}

		var own = block is { Duration.Ticks: > 0 } ? block : null;
		var stepCycle = steps.Count == 0 ? 0 : StepDuration.TotalSeconds * StepCount;
		var seconds = own is not null ? Math.Max(own.Duration.TotalSeconds, stepCycle)
			: steps.Count > 0 ? stepCycle
			: flows.Max(f => f.Period.TotalSeconds);
		var trackCount = flows.Count + steps.Count + (own?.Tracks.Count ?? 0);
		var keyframes = (2 * flows.Count) + (own is null ? Math.Max(StepCount, 1) : 1);
		if (trackCount > limits.MaxAnimationTracks)
		{
			dropped = $"The edge animations make {trackCount} tracks, more than ResourceLimits.MaxAnimationTracks, {limits.MaxAnimationTracks}, so the animated render leaves them out.";
			return block;
		}

		if (keyframes > limits.MaxAnimationKeyframes)
		{
			dropped = $"The edge animations make {keyframes} keyframes and steps, more than ResourceLimits.MaxAnimationKeyframes, {limits.MaxAnimationKeyframes}, so the animated render leaves them out.";
			return block;
		}

		if (!double.IsFinite(seconds) || seconds > limits.MaxAnimationDuration.TotalSeconds || seconds >= TimeSpan.MaxValue.TotalSeconds)
		{
			dropped = $"The edge animations last {seconds.ToString("0.###", CultureInfo.InvariantCulture)}s, longer than ResourceLimits.MaxAnimationDuration, {AnimationGrammar.Seconds(limits.MaxAnimationDuration)}, so the animated render leaves them out.";
			return block;
		}

		var cycle = TimeSpan.FromSeconds(seconds);
		var tracks = new List<AnimationTrack>(flows.Count + steps.Count);
		foreach (var flow in flows)
		{
			tracks.Add(FlowTrack(flow, edges[flow.Edge], scope, cycle));
		}

		foreach (var step in steps)
		{
			var (begin, end) = StepSpan(step.Step);
			var element = edges[step.Edge];
			tracks.Add(new AnimationTrack
			{
				Target = scope.NameOf(element),
				Elements = [element.Element],
				Property = AnimationProperty.Travel,
				Travel = new AnimationTravel(begin, end - begin, AnimationEase.Linear, AnimationDot.Default, new AnimationHighlight(HighlightWidth, HighlightOpacity, end)),
				Begin = begin,
				End = end,
			});
		}

		if (own is not null)
		{
			var kept = tracks.Where(t => !own.Tracks.Any(o => o.Property == t.Property && o.Elements.Contains(t.Elements[0])));
			var ownSteps = own.Steps;
			if (cycle > own.Duration)
			{
				ownSteps = [.. ownSteps, new AnimationStep(own.Duration, cycle, StepLabel(ownSteps.Count + 1), null, null)];
			}

			return own with { Duration = cycle, Tracks = [.. own.Tracks, .. kept], Steps = ownSteps };
		}

		var played = new List<AnimationStep>();
		if (steps.Count == 0)
		{
			played.Add(new AnimationStep(TimeSpan.Zero, cycle, StepLabel(1), null, null));
		}
		else
		{
			var next = 0;
			for (var number = 1L; number <= StepCount; number++)
			{
				var (begin, end) = StepSpan(number);
				while (next < steps.Count && steps[next].Step < number)
				{
					next++;
				}

				played.Add(next < steps.Count && steps[next].Step == number && edges[steps[next].Edge] is var first
					? new AnimationStep(begin, end, TravelLabel(first, scope), first.From, first.To)
					: new AnimationStep(begin, end, StepLabel(number), null, null));
			}
		}

		return new DiagramAnimation
		{
			Duration = cycle,
			Loop = true,
			Hold = TimeSpan.Zero,
			Intro = TimeSpan.Zero,
			Tracks = tracks,
			Steps = played,
			Problems = block?.Problems ?? [],
		};
	}

	/// <summary>Step <paramref name="number"/>'s place in the cycle: it begins after the steps before it and lasts <see cref="StepDuration"/>.</summary>
	private (TimeSpan Begin, TimeSpan End) StepSpan(long number) =>
		(TimeSpan.FromSeconds(StepDuration.TotalSeconds * (number - 1)), TimeSpan.FromSeconds(StepDuration.TotalSeconds * number));

	/// <summary>
	/// A <c>dash</c> track from the edge's own pattern and offset at 0 to the end of the cycle, at the flow's speed
	/// rounded to whole patterns, so a loop starts again without a jump. A pattern of an odd count is written twice, as
	/// SVG repeats it.
	/// </summary>
	private static AnimationTrack FlowTrack(EdgeFlow flow, ScopeElement element, AnimationScope scope, TimeSpan cycle)
	{
		IReadOnlyList<double> pattern = flow.Pattern.Count % 2 == 1 ? [.. flow.Pattern, .. flow.Pattern] : flow.Pattern;
		var period = pattern.Sum();
		var patterns = Math.Max(1, Math.Round(Math.Abs(flow.Speed) * cycle.TotalSeconds / period));
		var end = flow.Offset - (Math.Sign(flow.Speed) * patterns * period);
		return new AnimationTrack
		{
			Target = scope.NameOf(element),
			Elements = [element.Element],
			Property = AnimationProperty.Dash,
			Keyframes =
			[
				new AnimationKeyframe(TimeSpan.Zero, new AnimationDash(pattern, flow.Offset), AnimationEase.Linear),
				new AnimationKeyframe(cycle, new AnimationDash(pattern, end), AnimationEase.Linear),
			],
			Begin = TimeSpan.Zero,
			End = cycle,
		};
	}

	/// <summary>The label a step that travels <paramref name="edge"/> gets without one: its label, or its ends' labels.</summary>
	private static string TravelLabel(ScopeElement edge, AnimationScope scope)
	{
		if (!string.IsNullOrWhiteSpace(edge.Label))
		{
			return edge.Label;
		}

		string Node(string? id) => id is null ? "" : scope.Find(id)?.Label ?? id;
		return $"{Node(edge.From)} → {Node(edge.To)}";
	}

	private static string StepLabel(long number) => "Step " + number.ToString(CultureInfo.InvariantCulture);
}
