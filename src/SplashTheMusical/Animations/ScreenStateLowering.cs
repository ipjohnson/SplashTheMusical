namespace SplashTheMusical.Animations;

/// <summary>
/// The opacity of a screen's frames lowered to what both players draw. A player gives a layer one opacity and does not
/// nest one layer in another, so each box a state draws, and each overlay on one of those boxes, takes the opacity of
/// its state's frame multiplied into its own, as <see cref="FocusLowering"/> multiplies a dim.
/// </summary>
internal static class ScreenStateLowering
{
	/// <summary>
	/// <paramref name="animation"/> with the opacity of each frame a track fades multiplied into the boxes of its state and
	/// the overlays of <paramref name="overlays"/> on them, or <paramref name="animation"/> when no track fades a frame.
	/// </summary>
	public static DiagramAnimation Lower(DiagramAnimation animation, AnimationScope scope, IReadOnlyList<StateOverlay>? overlays)
	{
		ArgumentNullException.ThrowIfNull(animation);
		ArgumentNullException.ThrowIfNull(scope);
		if (scope.States.Count == 0)
		{
			return animation;
		}

		var merges = new List<(AnimationElement Element, List<(TimeSpan At, double Factor)> Factor)>();
		foreach (var track in animation.Tracks)
		{
			if (track.Property != AnimationProperty.Opacity || track.Elements.Count != 1 || scope.StateOfFrame(track.Elements[0]) is not { } state)
			{
				continue;
			}

			var factor = new List<(TimeSpan At, double Factor)>(track.Keyframes.Count);
			foreach (var key in track.Keyframes)
			{
				factor.Add((key.At, key.Value is AnimationNumber number ? number.Value : 1));
			}

			if (factor.Count == 0)
			{
				continue;
			}

			var boxes = new HashSet<AnimationElement>();
			foreach (var element in state.Scope.Elements)
			{
				boxes.Add(element.Element);
				merges.Add((element.Element, factor));
			}

			foreach (var overlay in overlays ?? [])
			{
				if (boxes.Contains(overlay.Owner))
				{
					merges.Add((new AnimationElement(overlay.Id, AnimationElementKind.Overlay), factor));
				}
			}
		}

		return merges.Count == 0 ? animation : animation with { Tracks = FocusLowering.MergeAll([.. animation.Tracks], merges) };
	}

	/// <summary>
	/// The states whose frames <paramref name="animation"/> shows, in the order of the scope's states: the default state
	/// and each state a track fades the frame of, and the state shown at the end of the cycle. Empty for a scope without
	/// states.
	/// </summary>
	public static (List<ScreenState> Shown, ScreenState? Final) Shown(DiagramAnimation animation, AnimationScope scope)
	{
		ArgumentNullException.ThrowIfNull(animation);
		ArgumentNullException.ThrowIfNull(scope);
		var shown = new List<ScreenState>();
		if (scope.States.Count == 0)
		{
			return (shown, null);
		}

		var final = scope.States[0];
		TimeSpan? latest = null;
		var faded = new HashSet<ScreenState>();
		foreach (var track in animation.Tracks)
		{
			if (track.Property != AnimationProperty.Opacity || track.Elements.Count != 1 || scope.StateOfFrame(track.Elements[0]) is not { } state || track.Keyframes.Count == 0)
			{
				continue;
			}

			faded.Add(state);
			var last = track.Keyframes[^1];
			if ((latest is null || last.At >= latest.Value) && last.Value is AnimationNumber { Value: > 0.5 })
			{
				(final, latest) = (state, last.At);
			}
		}

		foreach (var state in scope.States)
		{
			if (state == scope.States[0] || faded.Contains(state))
			{
				shown.Add(state);
			}
		}

		return (shown, final);
	}
}
