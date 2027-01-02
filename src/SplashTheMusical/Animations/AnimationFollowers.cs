namespace SplashTheMusical.Animations;

/// <summary>
/// The tracks of the scope's <see cref="ScopeFollower"/>s, made from their leaders' tracks after the layout, so both
/// players draw a follower as an element of its own: each <c>opacity</c> track of a leader, with the focus's dims merged
/// into it, and each <c>translate</c> track as a move of at most <see cref="Nudge"/> towards the chart. A follower that
/// <see cref="ScopeFollower.Mirrors"/> its leader gets each track of it as it is.
/// </summary>
internal static class AnimationFollowers
{
	/// <summary>How far a follower moves towards the chart while its leader is moved out by a highlight's pull or more.</summary>
	public const double Nudge = 4;

	/// <summary>
	/// The id of the follower that holds what an enhanced layout draws of an element beside its own shape, such as a gantt
	/// task's texts and a message's time. It fades with the element and stands still while the shape is raised.
	/// </summary>
	public static string TextsId(string element) => element + "~texts";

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
		var mirrors = new Dictionary<AnimationElement, AnimationElement>();
		foreach (var follower in followers)
		{
			if (follower.Mirrors)
			{
				mirrors[follower.Leader.Element] = follower.Element;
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
				if (mirrors.TryGetValue(element, out var mirror))
				{
					tracks.Add(track with { Id = null, Target = mirror.Id, Elements = [mirror], Reversed = [] });
					added = true;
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
