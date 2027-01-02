namespace SplashTheMusical.Animations;

/// <summary>
/// The elements a focus lights from just after <see cref="At"/>, and whether the view moves in on them. When
/// <see cref="Lit"/> is empty nothing is dimmed and the view is the whole diagram.
/// </summary>
internal sealed class FocusChange(TimeSpan at, IReadOnlyList<AnimationElement> lit, bool close)
{
	public TimeSpan At { get; } = at;

	public IReadOnlyList<AnimationElement> Lit { get; } = lit;

	public bool Close { get; } = close;
}

/// <summary>
/// The <c>focus</c> tracks lowered to what both players draw: the elements a focus does not light get an
/// <c>opacity</c> track that fades them to <see cref="Dimmed"/> and back, multiplied into the opacity their own tracks
/// give, and a close focus gives the view's changes, which the renderer turns into the view's transform.
/// </summary>
internal static class FocusLowering
{
	/// <summary>The opacity a focus dims the other elements to.</summary>
	public const double Dimmed = 0.25;

	/// <summary>How long a dim fades in or out, or less when the focus changes again sooner.</summary>
	public static readonly TimeSpan Fade = TimeSpan.FromMilliseconds(250);

	/// <summary>
	/// The changes of what the focus lights: the elements whose focus is on or close, the ends of the edges and messages
	/// among them, and the edges and messages between two of them. The first change is at 0. Empty when nothing is ever
	/// focused.
	/// </summary>
	public static List<FocusChange> Changes(List<(AnimationElement Element, AnimationStates.Timeline Line)> lines, AnimationScope? scope, TimeSpan duration)
	{
		var times = new List<TimeSpan>();
		var seen = new HashSet<TimeSpan>();
		foreach (var (_, line) in lines)
		{
			foreach (var (at, _) in line.Changes)
			{
				if (at < duration && seen.Add(at))
				{
					times.Add(at);
				}
			}
		}

		times.Sort();
		var changes = new List<FocusChange> { Lit(TimeSpan.Zero, l => l.Initial) };
		foreach (var time in times)
		{
			var change = Lit(time, l => l.At(time + TimeSpan.FromTicks(1)));
			var last = changes[^1];
			if (change.Close != last.Close || !new HashSet<AnimationElement>(change.Lit).SetEquals(last.Lit))
			{
				changes.Add(change);
			}
		}

		return changes.Exists(c => c.Lit.Count > 0) ? changes : [];

		FocusChange Lit(TimeSpan at, Func<AnimationStates.Timeline, AnimationValue> value)
		{
			var focused = new List<AnimationElement>();
			var close = false;
			foreach (var (element, line) in lines)
			{
				if (value(line) is AnimationFocus focus)
				{
					focused.Add(element);
					close |= focus.Close;
				}
			}

			var lit = new List<AnimationElement>(focused);
			if (scope is not null && focused.Count > 0)
			{
				var ends = new HashSet<string>(StringComparer.Ordinal);
				foreach (var element in scope.Elements)
				{
					if (focused.Contains(element.Element) && element.SourceId is not null)
					{
						ends.Add(element.SourceId);
					}
				}

				foreach (var element in scope.Elements)
				{
					if (element.From is null || element.To is null)
					{
						continue;
					}

					if (focused.Contains(element.Element))
					{
						foreach (var end in (string[])[element.From, element.To])
						{
							if (scope.Find(end) is { } found && !lit.Contains(found.Element))
							{
								lit.Add(found.Element);
							}
						}
					}
					else if (ends.Contains(element.From) && ends.Contains(element.To) && !lit.Contains(element.Element))
					{
						lit.Add(element.Element);
					}
				}
			}

			return new FocusChange(at, lit, close && lit.Count > 0);
		}
	}

	/// <summary>
	/// <paramref name="tracks"/> with the opacity of each element of <paramref name="scope"/> the focus dims, and of the
	/// overlays drawn on it, multiplied by the dim: one opacity track per such element, which replaces the element in its
	/// own opacity tracks. A note or an activation keeps its opacity, as the parts no target names do.
	/// </summary>
	public static List<AnimationTrack> Dim(List<AnimationTrack> tracks, IReadOnlyList<FocusChange> focus, AnimationScope scope, IReadOnlyList<StateOverlay> overlays, TimeSpan duration)
	{
		foreach (var scoped in scope.Elements)
		{
			var element = scoped.Element;
			// A screen's frame is its canvas, which a focus does not dim.
			if (element.Kind is AnimationElementKind.Note or AnimationElementKind.Activation || scope.StateOfFrame(element) is not null)
			{
				continue;
			}

			var dims = Factors(focus, element, duration);
			if (dims is null)
			{
				continue;
			}

			tracks = Merge(tracks, element, dims);
			foreach (var overlay in overlays)
			{
				if (overlay.OnElement && overlay.Owner == element)
				{
					tracks = Merge(tracks, new AnimationElement(overlay.Id, AnimationElementKind.Overlay), dims);
				}
			}
		}

		return tracks;
	}

	/// <summary>
	/// <paramref name="tracks"/> with a <see cref="StateOverlayKind.Region"/> overlay of each element of the scope's
	/// <see cref="AnimationScope.Regions"/> a focus lights, added to <paramref name="overlays"/>, and its opacity track,
	/// which fades it in as the focus lights its element and out as the focus ends, as a dim fades.
	/// </summary>
	public static List<AnimationTrack> Light(List<AnimationTrack> tracks, IReadOnlyList<FocusChange> focus, AnimationScope scope, List<StateOverlay> overlays, TimeSpan duration)
	{
		foreach (var region in scope.Regions)
		{
			var element = region.Element;
			if (Keys(focus, c => Holds(c.Lit, element) ? 1 : 0, duration) is not { } keys)
			{
				continue;
			}

			var overlay = new StateOverlay(element.Id + "~region", element, StateOverlayKind.Region);
			foreach (var change in focus)
			{
				overlay.Changes.Add((change.At, Holds(change.Lit, element)));
			}

			overlays.Add(overlay);
			var frames = new List<AnimationKeyframe>(keys.Count);
			foreach (var (at, factor) in keys)
			{
				frames.Add(new AnimationKeyframe(at, new AnimationNumber(factor), AnimationEase.Linear));
			}

			tracks.Add(new AnimationTrack
			{
				Target = overlay.Id,
				Elements = [new AnimationElement(overlay.Id, AnimationElementKind.Overlay)],
				Property = AnimationProperty.Opacity,
				Keyframes = frames,
				Begin = frames[0].At,
				End = frames[^1].At,
			});
		}

		return tracks;
	}

	/// <summary>The keys of the factor the focus multiplies the element's opacity by, or <c>null</c> when it never dims it.</summary>
	private static List<(TimeSpan At, double Factor)>? Factors(IReadOnlyList<FocusChange> focus, AnimationElement element, TimeSpan duration)
	{
		foreach (var change in focus)
		{
			if (Dims(change, element) < 1)
			{
				return Keys(focus, c => Dims(c, element), duration);
			}
		}

		return null;
	}

	private static double Dims(FocusChange change, AnimationElement element) => change.Lit.Count > 0 && !Holds(change.Lit, element) ? Dimmed : 1;

	private static bool Holds(IReadOnlyList<AnimationElement> elements, AnimationElement element)
	{
		for (var i = 0; i < elements.Count; i++)
		{
			if (elements[i] == element)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// The keys of a value <paramref name="of"/> gives each change of the focus, each change fading over <see cref="Fade"/>
	/// or until the next, or <c>null</c> when the value is 0 at every change.
	/// </summary>
	private static List<(TimeSpan At, double Factor)>? Keys(IReadOnlyList<FocusChange> focus, Func<FocusChange, double> of, TimeSpan duration)
	{
		var never = true;
		foreach (var change in focus)
		{
			if (of(change) != 0)
			{
				never = false;
				break;
			}
		}

		if (never)
		{
			return null;
		}

		var keys = new List<(TimeSpan At, double Factor)> { (TimeSpan.Zero, of(focus[0])) };
		for (var i = 1; i < focus.Count; i++)
		{
			var before = of(focus[i - 1]);
			var after = of(focus[i]);
			if (before == after)
			{
				continue;
			}

			var at = focus[i].At;
			var limit = i + 1 < focus.Count ? focus[i + 1].At : duration;
			var end = at + Fade < limit ? at + Fade : limit;
			if (end <= at)
			{
				continue;
			}

			if (keys[^1].At < at)
			{
				keys.Add((at, before));
			}

			keys.Add((end, after));
		}

		return keys;
	}

	private static List<AnimationTrack> Merge(List<AnimationTrack> tracks, AnimationElement element, List<(TimeSpan At, double Factor)> dims) =>
		MergeAll(tracks, [(element, dims)]);

	/// <summary>
	/// <paramref name="tracks"/> with the opacity of each element of <paramref name="merges"/> multiplied by its factor:
	/// one opacity track per element, after the others in the order of <paramref name="merges"/>, which replaces the
	/// element in its own opacity tracks. An element without one is opaque before the factor.
	/// </summary>
	internal static List<AnimationTrack> MergeAll(List<AnimationTrack> tracks, IReadOnlyList<(AnimationElement Element, List<(TimeSpan At, double Factor)> Factor)> merges)
	{
		var index = new Dictionary<AnimationElement, int>(merges.Count);
		for (var i = 0; i < merges.Count; i++)
		{
			index.TryAdd(merges[i].Element, i);
		}

		var own = new List<AnimationTrack>?[merges.Count];
		var merged = new List<AnimationTrack>(tracks.Count + merges.Count);
		foreach (var track in tracks)
		{
			if (track.Property != AnimationProperty.Opacity || track.Keyframes.Count == 0)
			{
				merged.Add(track);
				continue;
			}

			List<AnimationElement>? others = null;
			for (var e = 0; e < track.Elements.Count; e++)
			{
				var element = track.Elements[e];
				if (index.TryGetValue(element, out var slot))
				{
					(own[slot] ??= []).Add(track);
					if (others is null)
					{
						others = new List<AnimationElement>(track.Elements.Count);
						for (var before = 0; before < e; before++)
						{
							others.Add(track.Elements[before]);
						}
					}
				}
				else
				{
					others?.Add(element);
				}
			}

			if (others is null)
			{
				merged.Add(track);
			}
			else if (others.Count > 0)
			{
				merged.Add(track with { Elements = others });
			}
		}

		for (var i = 0; i < merges.Count; i++)
		{
			var (element, dims) = merges[i];
			if (index[element] != i)
			{
				continue;
			}

			var keys = MergedKeys(own[i] ?? [], dims);
			merged.Add(new AnimationTrack
			{
				Target = element.Id,
				Elements = [element],
				Property = AnimationProperty.Opacity,
				Keyframes = keys,
				Begin = keys[0].At,
				End = keys[^1].At,
				DrawsLink = own[i] is { } tracksOfIt && tracksOfIt.Exists(t => t.DrawsLink),
			});
		}

		return merged;
	}

	/// <summary>The keys of the opacity <paramref name="own"/> gives multiplied by <paramref name="dims"/>, at the times of both.</summary>
	private static List<AnimationKeyframe> MergedKeys(List<AnimationTrack> own, List<(TimeSpan At, double Factor)> dims)
	{
		var times = new List<TimeSpan>();
		var seen = new HashSet<TimeSpan>();
		foreach (var track in own)
		{
			foreach (var key in track.Keyframes)
			{
				if (seen.Add(key.At))
				{
					times.Add(key.At);
				}
			}
		}

		foreach (var (at, _) in dims)
		{
			if (seen.Add(at))
			{
				times.Add(at);
			}
		}

		times.Sort();
		var keys = new List<AnimationKeyframe>(times.Count);
		for (var i = 0; i < times.Count; i++)
		{
			var time = times[i];
			var value = Math.Clamp(Opacity(own, time) * Factor(dims, time), 0, 1);
			var ease = i == 0 ? AnimationEase.Linear : Ease(own, dims, times[i - 1], time);
			keys.Add(new AnimationKeyframe(time, new AnimationNumber(value), ease));
		}

		return keys;
	}

	/// <summary>
	/// The ease of the change into the key at <paramref name="to"/>: the element's own ease where its track has keys at
	/// both ends and the dim holds, else linear.
	/// </summary>
	private static AnimationEase Ease(List<AnimationTrack> own, List<(TimeSpan At, double Factor)> dims, TimeSpan from, TimeSpan to)
	{
		if (Factor(dims, from) != Factor(dims, to))
		{
			return AnimationEase.Linear;
		}

		foreach (var track in own)
		{
			for (var i = 1; i < track.Keyframes.Count; i++)
			{
				if (track.Keyframes[i - 1].At == from && track.Keyframes[i].At == to)
				{
					return track.Keyframes[i].Ease;
				}
			}
		}

		return AnimationEase.Linear;
	}

	/// <summary>The opacity the element's own tracks give at the time, as a player reads several tracks of one property.</summary>
	private static double Opacity(List<AnimationTrack> own, TimeSpan time)
	{
		AnimationTrack? spanning = null, ended = null, first = null;
		foreach (var track in own)
		{
			if (track.Begin <= time && time <= track.End)
			{
				spanning = track;
			}
			else if (track.End < time && (ended is null || track.End >= ended.End))
			{
				ended = track;
			}

			if (first is null || track.Begin < first.Begin)
			{
				first = track;
			}
		}

		if ((spanning ?? ended ?? first) is not { } chosen)
		{
			return 1;
		}

		var keys = chosen.Keyframes;
		if (time <= keys[0].At)
		{
			return Number(keys[0].Value);
		}

		for (var i = 1; i < keys.Count; i++)
		{
			if (time < keys[i].At)
			{
				var length = (keys[i].At - keys[i - 1].At).Ticks;
				var progress = LayeredDocument.Ease(keys[i].Ease, length == 0 ? 1 : (time - keys[i - 1].At).Ticks / (double)length);
				return Number(keys[i - 1].Value) + ((Number(keys[i].Value) - Number(keys[i - 1].Value)) * progress);
			}
		}

		return Number(keys[^1].Value);

		static double Number(AnimationValue value) => value is AnimationNumber number ? number.Value : 1;
	}

	private static double Factor(List<(TimeSpan At, double Factor)> dims, TimeSpan time)
	{
		if (time <= dims[0].At)
		{
			return dims[0].Factor;
		}

		for (var i = 1; i < dims.Count; i++)
		{
			if (time < dims[i].At)
			{
				var length = (dims[i].At - dims[i - 1].At).Ticks;
				return dims[i - 1].Factor + ((dims[i].Factor - dims[i - 1].Factor) * (time - dims[i - 1].At).Ticks / length);
			}
		}

		return dims[^1].Factor;
	}
}
