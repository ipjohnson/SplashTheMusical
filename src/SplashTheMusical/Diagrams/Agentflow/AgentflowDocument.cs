namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>
/// An agentflow diagram: what mermaid.js's <c>AgentFlowDB</c> holds after <c>agentflow.jison</c> has parsed the
/// source. Labels keep entity codes such as <c>#quot;</c> as written, and are not sanitized.
/// </summary>
public sealed class AgentflowDocument : MermaidDocument
{
	public override string DiagramType => "agentflow";

	/// <summary>
	/// The direction, as <c>setDirection</c> normalizes it: <c>TB</c>, <c>BT</c>, <c>LR</c> or <c>RL</c>, with <c>TD</c>
	/// and <c>v</c> read as <c>TB</c>, <c>&lt;</c> as <c>RL</c>, <c>&gt;</c> as <c>LR</c> and <c>^</c> as <c>BT</c>.
	/// <c>BR</c> stays <c>BR</c>.
	/// </summary>
	public string Direction { get; set; } = "TB";

	/// <summary>The nodes and connectors, in the order the source first names them.</summary>
	public List<AgentflowNode> Nodes { get; init; } = [];

	/// <summary>The edges, in source order. <c>linkStyle</c> numbers them from 0 in this order.</summary>
	public List<AgentflowEdge> Edges { get; init; } = [];

	/// <summary>
	/// The flows, in the order mermaid.js adds them: a flow is added at its <c>end</c>, so a nested one comes before the
	/// flow that holds it.
	/// </summary>
	public List<AgentflowFlow> Flows { get; init; } = [];

	/// <summary>The ids of the <c>global … end</c> blocks, which no flow holds, in the order the source names them.</summary>
	public List<string> GlobalNodes { get; init; } = [];

	/// <summary>The <c>classDef</c> classes, in the order the source first defines them.</summary>
	public List<AgentflowClass> Classes { get; init; } = [];

	/// <summary>The styles of <c>linkStyle default</c>, or <c>null</c> when the source has none.</summary>
	public List<string>? DefaultEdgeStyles { get; set; }

	/// <summary>The curve of <c>linkStyle default interpolate</c>, or <c>null</c> when the source has none.</summary>
	public string? DefaultInterpolate { get; set; }
}

/// <summary>How mermaid.js reads a label: plain text, a <c>"string"</c>, or a <c>"`Markdown string`"</c>.</summary>
public enum AgentflowLabelType
{
	Text,
	String,
	Markdown,
}

/// <summary>The three edge operators of agentflow and the meaning <c>computeEdgeSemantic</c> gives each.</summary>
public enum AgentflowEdgeKind
{
	/// <summary><c>--&gt;</c>, <c>arrow_point</c>: execution order.</summary>
	Sequence,

	/// <summary><c>--x</c>, <c>arrow_cross</c>: failure, cancellation or escalation.</summary>
	Failure,

	/// <summary><c>-.-</c>, <c>arrow_open</c> and dotted: a reference document attached.</summary>
	Reference,
}

public sealed class AgentflowNode
{
	public AgentflowNode(string id)
	{
		ArgumentNullException.ThrowIfNull(id);
		Id = id;
		Label = id;
	}

	public string Id { get; }

	/// <summary>
	/// The label, trimmed, with the quotes of a quoted label taken off, or the <c>label</c> of a <c>@{ }</c> block. A node
	/// the source gives no label is labelled with its id, and a connector with its id or title.
	/// </summary>
	public string Label { get; set; }

	public AgentflowLabelType LabelType { get; set; }

	/// <summary>
	/// The vertex type: the bracket shape's name, such as <c>square</c>, <c>round</c> or <c>diamond</c>, or the
	/// <c>shape</c> of a <c>@{ }</c> block with its alias resolved, such as <c>roundedRect</c> for <c>task</c>. <c>null</c>
	/// for a node without brackets or shape.
	/// </summary>
	public string? Shape { get; set; }

	/// <summary>Whether the <c>connector</c> keyword declares it.</summary>
	public bool IsConnector { get; set; }

	/// <summary>
	/// The keys of its <c>@{ }</c> blocks, merged in source order, with <c>shape</c> as the source wrote it. <c>null</c>
	/// when it has none.
	/// </summary>
	public MermaidValue? Metadata { get; set; }

	/// <summary>The classes of <c>class</c> and <c>:::</c>, in source order.</summary>
	public List<string> Classes { get; init; } = [];

	/// <summary>The declarations of <c>style</c>, in source order.</summary>
	public List<string> Styles { get; init; } = [];

	/// <summary>The URL of <c>click … href</c>, as the source wrote it.</summary>
	public string? Link { get; set; }

	/// <summary>The target of <c>click … href</c>, such as <c>_blank</c>.</summary>
	public string? LinkTarget { get; set; }

	/// <summary>The tooltip of <c>click</c>, as the source wrote it.</summary>
	public string? Tooltip { get; set; }
}

public sealed class AgentflowEdge
{
	public AgentflowEdge(string start, string end, string id)
	{
		ArgumentNullException.ThrowIfNull(start);
		ArgumentNullException.ThrowIfNull(end);
		ArgumentNullException.ThrowIfNull(id);
		Start = start;
		End = end;
		Id = id;
	}

	public string Start { get; }

	public string End { get; }

	/// <summary>The id: the source's, as in <c>a e1@--&gt; b</c>, or <c>L_start_end_n</c>.</summary>
	public string Id { get; }

	/// <summary>Whether the source gave the id.</summary>
	public bool IsUserDefinedId { get; init; }

	public AgentflowEdgeKind Kind { get; set; }

	/// <summary>The number of dashes, or of dots of <c>-.-</c>, less one for the dashes: 1 for <c>--&gt;</c>, at most 10.</summary>
	public int Length { get; set; } = 1;

	/// <summary>The label, trimmed, with the quotes of a quoted label taken off, or empty.</summary>
	public string Label { get; set; } = "";

	public AgentflowLabelType LabelType { get; set; }

	/// <summary>The keys of the <c>@{ }</c> blocks of its id, merged in source order, or <c>null</c>.</summary>
	public MermaidValue? Metadata { get; set; }

	/// <summary>The classes of <c>class</c>, in source order.</summary>
	public List<string> Classes { get; init; } = [];

	/// <summary>The declarations of <c>linkStyle</c>, with the <c>fill:none</c> mermaid.js adds, or <c>null</c>.</summary>
	public List<string>? Styles { get; set; }

	/// <summary>The curve of <c>linkStyle … interpolate</c>, or of the <c>curve</c> of its <c>@{ }</c> block.</summary>
	public string? Interpolate { get; set; }
}

public sealed class AgentflowFlow
{
	public AgentflowFlow(string id)
	{
		ArgumentNullException.ThrowIfNull(id);
		Id = id;
	}

	/// <summary>The id: the source's, or <c>subGraphN</c> for a <c>flow</c> without one.</summary>
	public string Id { get; }

	/// <summary>The title, trimmed, or empty.</summary>
	public string Title { get; set; } = "";

	public AgentflowLabelType LabelType { get; set; }

	/// <summary>The ids it holds directly: nodes and the flows nested in it, without those an earlier flow holds.</summary>
	public List<string> Nodes { get; init; } = [];

	/// <summary>The direction of its last <c>direction</c> statement, or <c>null</c>.</summary>
	public string? Direction { get; set; }

	/// <summary>The keys of its <c>@{ }</c> blocks, merged in source order, or <c>null</c>.</summary>
	public MermaidValue? Metadata { get; set; }

	/// <summary>The classes of <c>class</c>, in source order.</summary>
	public List<string> Classes { get; init; } = [];
}

public sealed class AgentflowClass
{
	public AgentflowClass(string id)
	{
		ArgumentNullException.ThrowIfNull(id);
		Id = id;
	}

	public string Id { get; }

	/// <summary>The declarations, as <c>addClass</c> splits them.</summary>
	public List<string> Styles { get; init; } = [];
}
