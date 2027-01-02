namespace SplashTheMusical.Animations;

/// <summary>
/// The tracks of the scope's <see cref="ScopeFollower"/>s, made from their leaders' tracks after the layout, so both
/// players draw a follower as an element of its own: each <c>opacity</c> track of a leader, with the focus's dims merged
/// into it, and each <c>translate</c> track as a move of at most <see cref="Nudge"/> towards the chart. A follower of
/// another <see cref="FollowerKind"/> gets the tracks its kind names as they are.
/// </summary>
internal static class AnimationFollowers
{
	/// <summary>How far a follower moves towards the chart while its leader is moved out by a highlight's pull or more.</summary>
	public const double Nudge = 4;

	/// <summary>The width of the line of a follower that <see cref="FollowerKind.Outlines"/> its leader, while nothing scales the leader.</summary>
	public const double RestingOutline = 1.25;

	private const double WidestOutline = 3;

	/// <summary>
	/// The id of the follower that holds what an enhanced layout draws of an element beside its own shape, such as a gantt
	/// task's texts and a message's time. It fades with the element and stands still while the shape is raised.
	/// </summary>
	public static string TextsId(string element) => element + "~texts";

	/// <summary>The id of the follower that holds the numbered marks of the notes about an element.</summary>
	public static string MarksId(string element) => element + "~marks";

	/// <summary>
	/// <paramref name="animation"/> with a track per follower after each of its leader's opacity and translate tracks.
	/// A leader moved <c>d</c> out moves its follower <see cref="Nudge"/> times <c>d</c> over
	/// <see cref="AnimationReader.HighlightPull"/>, at most <see cref="Nudge"/>, along <paramref name="toward"/>.
	/// </summary>
	/// <param name="toward">
	/// The unit direction from the followers towards the chart, such as left for a legend on its right, or 0 for followers
	/// that stand still.
	/// </param>
	public static DiagramAnimation Lower(DiagramAnimation animation, IReadOnlyList<ScopeFollower> followers, (double X, double Y) toward)
	{
		ArgumentNullException.ThrowIfNull(animation);
		ArgumentNullException.ThrowIfNull(followers);
		if (followers.Count == 0)
		{
			return animation;
		}

		var byLeader = new Dictionary<AnimationElement, List<AnimationElement>>();
		var mirrors = new Dictionary<AnimationElement, List<ScopeFollower>>();
		foreach (var follower in followers)
		{
			if (follower.Kind != FollowerKind.Fades)
			{
				if (!mirrors.TryGetValue(follower.Leader.Element, out var others))
				{
					mirrors[follower.Leader.Element] = others = [];
				}

				others.Add(follower);
				continue;
			}

			if (!byLeader.TryGetValue(follower.Leader.Element, out var own))
			{
				byLeader[follower.Leader.Element] = own = [];
			}

			own.Add(follower.Element);
		}

		var tracks = new List<AnimationTrack>(animation.Tracks.Count);
		var added = false;
		foreach (var track in animation.Tracks)
		{
			tracks.Add(track);
			foreach (var element in track.Elements)
			{
				if (!mirrors.TryGetValue(element, out var others))
				{
					continue;
				}

				foreach (var other in others)
				{
					if (Mirrored(track, other.Kind) is { } mirrored)
					{
						tracks.Add(mirrored with { Id = null, Target = other.Element.Id, Elements = [other.Element], Reversed = [] });
						added = true;
					}
				}
			}

			if (track.Property is not (AnimationProperty.Opacity or AnimationProperty.Translate) || (track.Property == AnimationProperty.Translate && toward.X == 0 && toward.Y == 0))
			{
				continue;
			}

			var elements = new List<AnimationElement>();
			foreach (var element in track.Elements)
			{
				if (byLeader.TryGetValue(element, out var own))
				{
					elements.AddRange(own);
				}
			}

			if (elements.Count == 0)
			{
				continue;
			}

			// A translate track moves one element, because each element moves along a direction of its own.
			var keyframes = track.Keyframes;
			if (track.Property == AnimationProperty.Translate)
			{
				var nudged = new AnimationKeyframe[keyframes.Count];
				for (var i = 0; i < keyframes.Count; i++)
				{
					nudged[i] = keyframes[i] with { Value = Nudged(keyframes[i].Value, toward) };
				}

				keyframes = nudged;
			}

			tracks.Add(track with
			{
				Id = null,
				Target = elements.Count == 1 ? elements[0].Id : track.Target,
				Elements = elements,
				Reversed = [],
				Keyframes = keyframes,
			});
			added = true;
		}

		return added ? animation with { Tracks = tracks } : animation;
	}

	/// <summary>
	/// The width of the line around an element scaled to <paramref name="scale"/>: twice as wide at the scale a
	/// <c>highlight</c> keeps, and never so wide that it reaches what stands beside it.
	/// </summary>
	public static double OutlineWidth(double scale) => Math.Round(Math.Clamp(RestingOutline + ((scale - 1) * 20), RestingOutline, WidestOutline), 3);

	/// <summary>What a follower of the kind plays of <paramref name="track"/>, or <c>null</c> for nothing.</summary>
	private static AnimationTrack? Mirrored(AnimationTrack track, FollowerKind kind)
	{
		if (kind == FollowerKind.Mirrors || track.Property is AnimationProperty.Opacity or AnimationProperty.Translate)
		{
			return track;
		}

		if (track.Property != AnimationProperty.Scale)
		{
			return kind == FollowerKind.Stays ? track : null;
		}

		if (kind == FollowerKind.Stays)
		{
			return null;
		}

		var keyframes = new AnimationKeyframe[track.Keyframes.Count];
		for (var i = 0; i < keyframes.Length; i++)
		{
			var keyframe = track.Keyframes[i];
			keyframes[i] = keyframe.Value is AnimationNumber scale ? keyframe with { Value = new AnimationNumber(OutlineWidth(scale.Value)) } : keyframe;
		}

		return track with { Property = AnimationProperty.StrokeWidth, Keyframes = keyframes };
	}

	private static AnimationValue Nudged(AnimationValue value, (double X, double Y) toward)
	{
		if (value is not AnimationPoint point)
		{
			return value;
		}

		var moved = Math.Sqrt((point.X * point.X) + (point.Y * point.Y));
		var nudge = Math.Round(Nudge * Math.Min(moved / AnimationReader.HighlightPull, 1), 3);

		// Adding 0 writes -0 as 0.
		return new AnimationPoint(Math.Round(toward.X * nudge, 3) + 0, Math.Round(toward.Y * nudge, 3) + 0);
	}
}
