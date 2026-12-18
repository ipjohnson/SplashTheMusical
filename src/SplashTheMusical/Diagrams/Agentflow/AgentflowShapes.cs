namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>
/// The shape vocabulary of <c>packages/mermaid/src/diagrams/agentflow/shapes.ts</c>, and the vertex kinds
/// <c>deriveVertexKind</c> of <c>agentflowDb.ts</c> reads from a vertex's type.
/// </summary>
public static class AgentflowShapes
{
	/// <summary><c>resolveShapeAlias</c>: the canonical shape of an alias, such as <c>roundedRect</c> for <c>task</c>, or the name itself.</summary>
	public static string Resolve(string shape) => shape switch
	{
		"task" => "roundedRect",
		"tool" => "subroutine",
		"input" or "lean_right" => "lean-right",
		"decision" => "diamond",
		"refdoc" => "lin-doc",
		"action" => "hexagon",
		"round" => "rect",
		_ => shape,
	};

	/// <summary>
	/// <c>deriveVertexKind</c>: <c>tool</c>, <c>action</c>, <c>input</c>, <c>refdoc</c>, <c>decision</c> or <c>task</c>, from
	/// the vertex type of <see cref="AgentflowNode.Shape"/>.
	/// </summary>
	public static string VertexKind(string? type)
	{
		if (type is "subroutine" or "subprocess" or "subproc" or "framed-rectangle" or "tool")
		{
			return "tool";
		}

		var resolved = type is null ? null : Resolve(type);
		return resolved switch
		{
			"hexagon" or "hex" => "action",
			"lean-right" or "lean_right" => "input",
			"lin-doc" or "lined-document" => "refdoc",
			"diamond" => "decision",
			_ => "task",
		};
	}
}
