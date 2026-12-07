namespace SplashTheMusical;

/// <summary>The host's policy for the front matter's <c>animation</c> block of the diagrams it draws.</summary>
public sealed record AnimationOptions
{
	/// <summary>Whether a render animates. <c>false</c> draws the final state and writes no animation. Default: <c>true</c>.</summary>
	public bool Enabled { get; init; } = true;

	/// <summary>
	/// Whether the animation plays on load. The stylesheet output then plays its cycle once without a host, and the
	/// <c>metadata</c> element and the manifest tell a host's player to start playing. <c>false</c> starts paused at the
	/// final state. Default: <c>true</c>.
	/// </summary>
	public bool Autoplay { get; init; } = true;

	/// <summary>What a parse or a render does with the block's problems. Default: <see cref="AnimationProblemMode.Drop"/>.</summary>
	public AnimationProblemMode OnProblem { get; init; } = AnimationProblemMode.Drop;

	/// <summary>
	/// The name of the ending a render plays, of an animation with <c>endings</c>. <c>null</c>, the default, plays the
	/// first. A name the animation has no ending of plays the first, with a warning in
	/// <see cref="RenderOptions.Diagnostics"/>.
	/// </summary>
	public string? Ending { get; init; }

	public static AnimationOptions Default { get; } = new();
}

/// <summary>What a parse or a render does with the problems of an animation block.</summary>
public enum AnimationProblemMode
{
	/// <summary>
	/// Plays what is valid, and a render adds each problem to <see cref="RenderOptions.Diagnostics"/> with its code.
	/// </summary>
	Drop,

	/// <summary>Throws a <see cref="MermaidParseException"/> that names the first error.</summary>
	Refuse,
}
