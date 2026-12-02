namespace SplashTheMusical.Tests.Looks;

/// <summary>
/// The diagrams STM's own looks are shown and held on: a corpus case of each type AgentDriver draws, and a flowchart
/// whose nodes carry the classes <c>idle</c>, <c>active</c>, <c>done</c> and <c>blocked</c>. None sets a theme or a
/// look of its own. The conformance project compiles this file too, for the same-picture test.
/// </summary>
public static class LookSpread
{
	/// <summary>The corpus cases, by type and name under <c>corpus</c>.</summary>
	public static readonly string[] CorpusCases =
	[
		"flowchart/mermaider-rfc-build-flow",
		"sequence/mermaider-sequence-full",
		"state/parser-statediagram-v2-027",
		"er/docs-entityRelationshipDiagram-003",
		"block/mermaider-block-labelled-edges",
		"class/mermaider-spec-class-complex-class-hierarchy",
	];

	/// <summary>The name of <see cref="SemanticClasses"/> among the cases.</summary>
	public const string SemanticName = "flowchart/semantic-classes";

	/// <summary>A run of AgentDriver's step as a flowchart, each node marked with the class of its state.</summary>
	public const string SemanticClasses =
		"flowchart LR\n"
		+ "  subgraph run [Step run]\n"
		+ "    plan[Plan the change] --> code[Write the code]\n"
		+ "    code -->|tests pass| review[Review]\n"
		+ "  end\n"
		+ "  code -.->|needs an answer| wait[Wait for the owner]\n"
		+ "  review -->|approved| publish[Publish]\n"
		+ "  publish --> merged((Merged))\n"
		+ "  class plan done\n"
		+ "  class code active\n"
		+ "  class review,publish idle\n"
		+ "  class wait blocked\n";

	/// <summary>The node ids of <see cref="SemanticClasses"/> by the class each carries, and one that carries none.</summary>
	public static readonly (string Node, string? Class)[] SemanticNodes =
		[("plan", "done"), ("code", "active"), ("review", "idle"), ("wait", "blocked"), ("merged", null)];

	/// <summary>Each case by its name, the corpus cases read from <paramref name="corpusRoot"/>.</summary>
	public static IEnumerable<(string Name, string Source)> Cases(string corpusRoot) =>
	[
		.. CorpusCases.Select(name => (name, File.ReadAllText(Path.Combine(corpusRoot, name + ".mmd")))),
		(SemanticName, SemanticClasses),
	];
}
