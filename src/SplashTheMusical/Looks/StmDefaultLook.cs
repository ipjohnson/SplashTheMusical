namespace SplashTheMusical.Looks;

/// <summary>
/// The look of a host that names none: mermaid.js's config, themes and stylesheet, as <see cref="MermaidJsLook"/> has
/// them, and STM's enhanced layout for the diagram types of <see cref="LookOptions.EnhancedTypes"/>. Every
/// <see cref="Mermaid"/> knows it, and <see cref="MermaidJsLook"/> gives mermaid.js's drawing of every type.
/// </summary>
public sealed class StmDefaultLook : IDiagramLook
{
	private StmDefaultLook()
	{
	}

	public static StmDefaultLook Instance { get; } = new();

	/// <summary><c>stm</c>.</summary>
	public string Name => "stm";

	public MermaidValue? ConfigDefaults => null;

	/// <summary><see cref="LookOptions.Default"/> with the types STM enhances.</summary>
	public LookOptions Options { get; } = MakeOptions();

	private static LookOptions MakeOptions() => new() { EnhancedTypes = EnhancedDiagrams.Types };
}

/// <summary>The diagram types STM's own looks and the colour schemes draw in their enhanced layout.</summary>
internal static class EnhancedDiagrams
{
	/// <summary>
	/// Each type by its <see cref="Diagrams.IDiagramModule.DiagramType"/>, such as <c>gantt</c>. The last step of a
	/// type's enhanced layout adds the type here, and every look that turns the layouts on takes it from here. A
	/// <c>treemap</c> is enhanced only where its source has <c>%% @view bars</c>, and a flowchart only where it has
	/// <c>%% @view matrix</c>.
	/// </summary>
	public static string[] Types { get; } = BuildTypes();

	private static string[] BuildTypes() => ["gantt", "sequence", "er", "xychart", "journey", "gitGraph", "treemap", "flowchart-v2", "flowchart-elk"];
}
