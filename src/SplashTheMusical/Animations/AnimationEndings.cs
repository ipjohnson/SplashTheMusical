namespace SplashTheMusical.Animations;

/// <summary>The choice of the ending a render plays, by <see cref="AnimationOptions.Ending"/>.</summary>
internal static class AnimationEndings
{
	/// <summary>
	/// The animation a render of <paramref name="animation"/> plays: itself, which is its first ending's, or the ending
	/// <see cref="AnimationOptions.Ending"/> names, with the block's endings and problems and its place among the endings
	/// in <see cref="DiagramAnimation.Playing"/>. A name that applies to no ending is a warning in
	/// <paramref name="diagnostics"/>.
	/// </summary>
	public static DiagramAnimation? Played(DiagramAnimation? animation, AnimationOptions options, ICollection<MermaidDiagnostic>? diagnostics)
	{
		if (animation is null || !options.Enabled || options.Ending is not { } name)
		{
			return animation;
		}

		if (animation.Endings.Count == 0)
		{
			diagnostics?.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, $"The animation has no endings, so AnimationOptions.Ending '{name}' does not apply.", 0, 0));
			return animation;
		}

		var index = Index(animation, name);
		if (index < 0)
		{
			var quoted = new string[animation.Endings.Count];
			for (var i = 0; i < quoted.Length; i++)
			{
				quoted[i] = $"'{animation.Endings[i].Name}'";
			}

			var names = string.Join(", ", quoted);
			diagnostics?.Add(new MermaidDiagnostic(
				DiagnosticSeverity.Warning,
				$"The animation has no ending named '{name}', so it plays '{animation.Endings[0].Name}'. Its endings are {names}.",
				0,
				0));
			return animation;
		}

		if (index == 0)
		{
			return animation;
		}

		return animation.Endings[index].Animation with { Endings = animation.Endings, Problems = animation.Problems, Playing = index };
	}

	/// <summary>The animation of each ending but <paramref name="played"/>'s, by its place among the endings, each with the block's endings and its place.</summary>
	public static List<(int Index, DiagramAnimation Animation)> Others(DiagramAnimation played)
	{
		var others = new List<(int Index, DiagramAnimation Animation)>(played.Endings.Count);
		for (var i = 0; i < played.Endings.Count; i++)
		{
			if (i != played.Playing)
			{
				var other = played.Endings[i].Animation with { Endings = played.Endings, Playing = i };
				others.Add((i, other));
			}
		}

		return others;
	}

	private static int Index(DiagramAnimation animation, string name)
	{
		for (var i = 0; i < animation.Endings.Count; i++)
		{
			if (animation.Endings[i].Name == name)
			{
				return i;
			}
		}

		return -1;
	}
}
