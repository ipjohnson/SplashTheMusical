using SplashTheMusical.Animations;

namespace SplashTheMusical.Levels;

/// <summary>
/// The levels of a <see cref="LevelTree"/> that an animation's <c>drill</c> steps walk, as docs/animation.md gives them.
/// Each level a step names is a layer whose id is <see cref="Prefix"/> and the focus of its trail, such as
/// <c>level:/plans/{id}/steps &gt; POST</c>, and <c>level:</c> for the top level. A tree has no bound on its levels, so
/// a trail is resolved when a step or a track names it, and never listed ahead.
/// </summary>
internal sealed class LevelDrill
{
	/// <summary>What the animation id of a level starts with.</summary>
	public const string Prefix = "level:";

	public LevelDrill(LevelTree tree)
	{
		ArgumentNullException.ThrowIfNull(tree);
		Tree = tree;
	}

	public LevelTree Tree { get; }

	/// <summary>The animation id of the level <paramref name="trail"/> shows.</summary>
	public static string IdOf(LevelTrail trail)
	{
		ArgumentNullException.ThrowIfNull(trail);
		return Prefix + trail.Focus();
	}

	/// <summary>
	/// The trail <paramref name="focus"/> names, as <see cref="LevelTrail.TryResolve"/> reads it, or <c>null</c> with why
	/// in <paramref name="why"/>.
	/// </summary>
	public LevelTrail? Resolve(string focus, out string? why) => LevelTrail.TryResolve(Tree, focus, out why);

	/// <summary>The trail of the level whose animation id is <paramref name="id"/>, or <c>null</c> when it names none.</summary>
	public LevelTrail? TrailOf(string id) =>
		id.StartsWith(Prefix, StringComparison.Ordinal) ? LevelTrail.TryResolve(Tree, id.Substring(Prefix.Length), out _) : null;

	/// <summary>The element a target and a track name the level of <paramref name="trail"/> by, a group labelled with its title.</summary>
	public static ScopeElement ElementOf(LevelTrail trail)
	{
		var id = IdOf(trail);
		return new ScopeElement(new AnimationElement(id, AnimationElementKind.Group), id, trail.Level.Title, null, null, []);
	}

	/// <summary>
	/// The element of each level a track of <paramref name="animation"/> names, once each in the order of the tracks, which
	/// a scope of levels does not list because it resolves a level when a target names it.
	/// </summary>
	public List<ScopeElement> Elements(DiagramAnimation animation)
	{
		ArgumentNullException.ThrowIfNull(animation);
		var elements = new List<ScopeElement>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var track in animation.Tracks)
		{
			foreach (var element in track.Elements)
			{
				if (seen.Add(element.Id) && TrailOf(element.Id) is { } trail)
				{
					elements.Add(ElementOf(trail));
				}
			}
		}

		return elements;
	}

	/// <summary>
	/// The levels <paramref name="animation"/> shows: the top level, then each level an opacity track fades, in the order
	/// of the tracks, and the index among them of the level shown at the end of the cycle. A track's level is shown at
	/// the end when its last key is over one half and no other such key is later. The top level is shown at the end when
	/// no track fades a level in.
	/// </summary>
	public (List<LevelTrail> Shown, int Final) Shown(DiagramAnimation animation)
	{
		ArgumentNullException.ThrowIfNull(animation);
		var shown = new List<LevelTrail> { LevelTrail.Top(Tree) };
		var ids = new List<string> { IdOf(shown[0]) };
		var final = 0;
		TimeSpan? latest = null;
		foreach (var track in animation.Tracks)
		{
			if (track.Property != AnimationProperty.Opacity || track.Elements.Count != 1 || track.Keyframes.Count == 0)
			{
				continue;
			}

			var id = track.Elements[0].Id;
			var index = ids.IndexOf(id);
			if (index < 0)
			{
				if (TrailOf(id) is not { } trail)
				{
					continue;
				}

				index = shown.Count;
				shown.Add(trail);
				ids.Add(id);
			}

			var last = track.Keyframes[^1];
			if ((latest is null || last.At >= latest.Value) && last.Value is AnimationNumber { Value: > 0.5 })
			{
				(final, latest) = (index, last.At);
			}
		}

		return (shown, final);
	}
}
