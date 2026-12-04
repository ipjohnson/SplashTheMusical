namespace SplashTheMusical.Animations;

/// <summary>
/// A mistake in the front matter's <c>animation</c> block, found when the document is parsed. <see cref="Line"/>,
/// <see cref="Column"/> and <see cref="Length"/> are its span in the source, 1-based, and 0 when unknown.
/// <see cref="Path"/> is its place in the block, such as <c>tracks[2].travel.begin</c>, and <see cref="Suggestion"/> the
/// id the source may have meant, given only when one id is close.
/// </summary>
public readonly record struct AnimationProblem(
	AnimationProblemCode Code,
	DiagnosticSeverity Severity,
	string Message,
	int Line,
	int Column,
	int Length,
	string? Path,
	string? Suggestion)
{
	/// <summary>The code as a compiler prints it, such as <c>STM-A001</c>.</summary>
	public string CodeName => CodeNameOf(Code);

	/// <summary>The problem as a <see cref="MermaidDiagnostic"/> with its <see cref="CodeName"/>, and the suggestion in its message.</summary>
	public MermaidDiagnostic ToDiagnostic() => new(
		Severity,
		Suggestion is null ? Message : $"{Message} (did you mean '{Suggestion}'?)",
		Line,
		Column)
	{
		Code = CodeName,
	};

	internal static string CodeNameOf(AnimationProblemCode code) => code switch
	{
		AnimationProblemCode.UnknownTarget => "STM-A001",
		AnimationProblemCode.UnknownReference => "STM-A002",
		AnimationProblemCode.ReferenceCycle => "STM-A003",
		AnimationProblemCode.PropertyNotApplicable => "STM-A004",
		AnimationProblemCode.InvalidValue => "STM-A005",
		AnimationProblemCode.OptionNotApplicable => "STM-A006",
		AnimationProblemCode.OverlappingTracks => "STM-A007",
		AnimationProblemCode.LimitExceeded => "STM-A008",
		_ => throw new ArgumentOutOfRangeException(nameof(code), code, null),
	};
}

/// <summary>The kinds of <see cref="AnimationProblem"/>. Each says what it drops.</summary>
public enum AnimationProblemCode
{
	/// <summary>An error: a target names nothing. The track, or the action, is dropped.</summary>
	UnknownTarget = 1,

	/// <summary>An error: <c>at</c> or <c>begin</c> names no track. The track or the mark is dropped.</summary>
	UnknownReference = 2,

	/// <summary>An error: references that depend on each other. Every track in the cycle is dropped.</summary>
	ReferenceCycle = 3,

	/// <summary>An error: a property the target cannot take, such as <c>travel</c> on a node. The property is dropped.</summary>
	PropertyNotApplicable = 4,

	/// <summary>An error: a value outside its grammar, such as a colour STM does not read. The keyframe is dropped.</summary>
	InvalidValue = 5,

	/// <summary>A warning: a preset option that does not apply to the type. The option is dropped.</summary>
	OptionNotApplicable = 6,

	/// <summary>A warning: two tracks on one target and property that overlap in time. The earlier track is dropped from the overlap on.</summary>
	OverlappingTracks = 7,

	/// <summary>An error: past a limit of <see cref="ResourceLimits"/>. The whole block is dropped, so the diagram is still.</summary>
	LimitExceeded = 8,
}
