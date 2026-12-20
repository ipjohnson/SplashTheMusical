using System.Globalization;
using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>
/// Writes an <see cref="AgentflowDocument"/> as agentflow text in one canonical form: the header, the accessibility
/// statements and classes, each node and connector in order, the flows as nested blocks of member ids, the edges, the
/// edges' <c>@{ }</c> blocks, the global block, then the styles, classes and clicks. A node is written so that
/// <see cref="AgentflowParser"/> gives it the same label, label type, shape and <c>@{ }</c> keys: its block alone, its
/// brackets then its block, or its block then its brackets.
/// </summary>
public static class AgentflowWriter
{
	private const string Indent = "  ";
	private const string Clickable = "clickable";

	public static void Write(AgentflowDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		output.Append("agentflow-beta ").Append(document.Direction).Append('\n');
		if (document.AccessibilityTitle is { } title)
		{
			output.Append(Indent).Append("accTitle: ").Append(title).Append('\n');
		}

		if (document.AccessibilityDescription is { } description)
		{
			if (description.Contains('\n', StringComparison.Ordinal))
			{
				output.Append(Indent).Append("accDescr {\n").Append(description).Append("\n}\n");
			}
			else
			{
				output.Append(Indent).Append("accDescr: ").Append(description).Append('\n');
			}
		}

		foreach (var cls in document.Classes)
		{
			output.Append(Indent).Append("classDef ").Append(cls.Id).Append(' ').AppendJoin(',', cls.Styles).Append('\n');
		}

		foreach (var node in document.Nodes)
		{
			WriteNode(node, output);
		}

		var parents = FlowParents(document.Flows);
		var index = 0;
		for (var i = 0; i < document.Flows.Count; i++)
		{
			if (parents[i] < 0)
			{
				WriteFlow(document.Flows, parents, i, ref index, 1, output);
			}
		}

		foreach (var edge in document.Edges)
		{
			WriteEdge(edge, output);
		}

		foreach (var edge in document.Edges)
		{
			if (edge.Metadata is { Kind: MermaidValueKind.Mapping } metadata && metadata.Entries.Count > 0)
			{
				output.Append(Indent).Append(edge.Id);
				AppendMetadata(output, metadata);
				output.Append('\n');
			}
		}

		if (document.GlobalNodes.Count > 0)
		{
			output.Append(Indent).Append("global\n");
			foreach (var id in document.GlobalNodes)
			{
				output.Append(Indent).Append(Indent).Append(id).Append('\n');
			}

			output.Append(Indent).Append("end\n");
		}

		WriteStyling(document, output);
	}

	private static void WriteNode(AgentflowNode node, StringBuilder output)
	{
		if (node.IsConnector)
		{
			output.Append(Indent).Append("connector ").Append(node.Id);
			if (node.Label != node.Id)
			{
				output.Append("[\"").Append(node.Label).Append("\"]");
			}

			if (node.Metadata is { Kind: MermaidValueKind.Mapping } connectorData && connectorData.Entries.Count > 0)
			{
				AppendMetadata(output, connectorData);
			}

			output.Append('\n');
			return;
		}

		var metadata = node.Metadata is { Kind: MermaidValueKind.Mapping } data && data.Entries.Count > 0 ? data : null;
		if (metadata is null)
		{
			output.Append(Indent).Append(node.Id);
			if (node.Shape is not null || node.Label != node.Id || node.LabelType != AgentflowLabelType.Text)
			{
				AppendBrackets(output, node.Shape ?? "square", node.Label, node.LabelType);
			}

			output.Append('\n');
			return;
		}

		var (shape, label, labelType) = FromMetadata(metadata);
		if (shape == node.Shape && (label ?? node.Id) == node.Label && (label is null ? AgentflowLabelType.Text : labelType) == node.LabelType)
		{
			output.Append(Indent).Append(node.Id);
			AppendMetadata(output, metadata);
			output.Append('\n');
			return;
		}

		var bracketShape = shape is null ? node.Shape : "square";
		if (bracketShape is not null && (shape is null || shape == node.Shape) && (label is null || (label == node.Label && labelType == node.LabelType)))
		{
			output.Append(Indent).Append(node.Id);
			AppendBrackets(output, bracketShape, label is null ? node.Label : node.Id, label is null ? node.LabelType : AgentflowLabelType.String);
			AppendMetadata(output, metadata);
			output.Append('\n');
			return;
		}

		output.Append(Indent).Append(node.Id);
		AppendMetadata(output, metadata);
		output.Append('\n').Append(Indent).Append(node.Id);
		AppendBrackets(output, node.Shape ?? "square", node.Label, node.LabelType);
		output.Append('\n');
	}

	/// <summary>The shape, label and label type a node's <c>@{ }</c> keys give it, as <c>addVertex</c> reads them.</summary>
	private static (string? Shape, string? Label, AgentflowLabelType LabelType) FromMetadata(MermaidValue metadata)
	{
		var shape = metadata["shape"] is { Kind: MermaidValueKind.String } shapeText && shapeText.String.Length > 0 ? AgentflowShapes.Resolve(shapeText.String) : null;
		string? label = null;
		var labelType = AgentflowLabelType.Markdown;
		if (metadata["label"] is { } labelValue && PreambleParser.IsTruthy(labelValue))
		{
			label = PreambleParser.ToJsString(labelValue);
			labelType = metadata["labelType"] is { Kind: MermaidValueKind.String } type
				? type.String switch
				{
					"string" => AgentflowLabelType.String,
					"text" => AgentflowLabelType.Text,
					_ => AgentflowLabelType.Markdown,
				}
				: AgentflowLabelType.Markdown;
		}

		return (shape, label, labelType);
	}

	/// <summary>
	/// The flow each flow is written inside, or -1. A flow is nested in the flow that holds it when it comes earlier in
	/// <see cref="AgentflowDocument.Flows"/>, which is the order flows end, and every flow between them is nested in that
	/// flow too. Otherwise the holder names it as a bare id, as a flow that mentions a flow declared outside it does.
	/// </summary>
	private static int[] FlowParents(List<AgentflowFlow> flows)
	{
		var parents = new int[flows.Count];
		for (var child = flows.Count - 1; child >= 0; child--)
		{
			parents[child] = -1;
			var owner = -1;
			for (var p = child + 1; p < flows.Count && owner < 0; p++)
			{
				if (flows[p].Nodes.Contains(flows[child].Id))
				{
					owner = p;
				}
			}

			if (owner < 0)
			{
				continue;
			}

			var inside = true;
			for (var k = child + 1; k < owner && inside; k++)
			{
				var ancestor = parents[k];
				while (ancestor >= 0 && ancestor != owner)
				{
					ancestor = parents[ancestor];
				}

				inside = ancestor == owner;
			}

			if (inside)
			{
				parents[child] = owner;
			}
		}

		return parents;
	}

	private static void WriteFlow(List<AgentflowFlow> flows, int[] parents, int at, ref int index, int depth, StringBuilder output)
	{
		var flow = flows[at];
		var indent = "";
		for (var i = 0; i < depth; i++)
		{
			indent += Indent;
		}

		output.Append(indent).Append("flow");
		if (flow.Id != string.Create(CultureInfo.InvariantCulture, $"subGraph{index}") || flow.Title.Length > 0 || flow.LabelType != AgentflowLabelType.Markdown)
		{
			output.Append(' ').Append(flow.Id);
			if (flow.Title.Length > 0 || flow.LabelType != AgentflowLabelType.Text)
			{
				AppendBrackets(output, "square", flow.Title, flow.LabelType);
			}
		}

		if (flow.Metadata is { Kind: MermaidValueKind.Mapping } metadata && metadata.Entries.Count > 0)
		{
			AppendMetadata(output, metadata);
		}

		output.Append('\n');
		if (flow.Direction is { } direction)
		{
			output.Append(indent).Append(Indent).Append("direction ").Append(direction).Append('\n');
		}

		foreach (var member in flow.Nodes)
		{
			var child = -1;
			for (var i = 0; i < at && child < 0; i++)
			{
				if (parents[i] == at && flows[i].Id == member)
				{
					child = i;
				}
			}

			if (child >= 0)
			{
				WriteFlow(flows, parents, child, ref index, depth + 1, output);
			}
			else
			{
				output.Append(indent).Append(Indent).Append(member).Append('\n');
			}
		}

		output.Append(indent).Append("end\n");
		index++;
	}

	private static void WriteEdge(AgentflowEdge edge, StringBuilder output)
	{
		output.Append(Indent).Append(edge.Start).Append(' ');
		if (edge.IsUserDefinedId)
		{
			output.Append(edge.Id).Append('@');
		}

		var length = Math.Clamp(edge.Length, 1, 10);
		switch (edge.Kind)
		{
			case AgentflowEdgeKind.Reference:
				output.Append('-').Append('.', length).Append('-');
				break;
			case AgentflowEdgeKind.Failure:
				output.Append('-', length + 1).Append('x');
				break;
			default:
				output.Append('-', length + 1).Append('>');
				break;
		}

		if (edge.Label.Length > 0 || edge.LabelType != AgentflowLabelType.Text)
		{
			output.Append('|');
			AppendLabel(output, edge.Label, edge.LabelType);
			output.Append('|');
		}

		output.Append(' ').Append(edge.End).Append('\n');
	}

	private static void WriteStyling(AgentflowDocument document, StringBuilder output)
	{
		foreach (var node in document.Nodes)
		{
			if (node.Styles.Count > 0)
			{
				output.Append(Indent).Append("style ").Append(node.Id).Append(' ').AppendJoin(',', node.Styles).Append('\n');
			}

			var clicked = node.Link is not null || node.Tooltip is not null;
			var skipped = false;
			foreach (var cls in node.Classes)
			{
				if (clicked && !skipped && cls == Clickable)
				{
					skipped = true;
					continue;
				}

				output.Append(Indent).Append("class ").Append(node.Id).Append(' ').Append(cls).Append('\n');
			}

			if (node.Link is { } link)
			{
				output.Append(Indent).Append("click ").Append(node.Id).Append(" href \"").Append(link).Append('"');
				if (node.Tooltip is { } tooltip)
				{
					output.Append(" \"").Append(tooltip).Append('"');
				}

				if (node.LinkTarget is { } target)
				{
					output.Append(' ').Append(target);
				}

				output.Append('\n');
			}
			else if (node.Tooltip is { } tooltip)
			{
				output.Append(Indent).Append("click ").Append(node.Id).Append(" stmTooltip \"").Append(tooltip).Append("\"\n");
			}
		}

		foreach (var flow in document.Flows)
		{
			foreach (var cls in flow.Classes)
			{
				output.Append(Indent).Append("class ").Append(flow.Id).Append(' ').Append(cls).Append('\n');
			}
		}

		for (var i = 0; i < document.Edges.Count; i++)
		{
			var edge = document.Edges[i];
			foreach (var cls in edge.Classes)
			{
				output.Append(Indent).Append("class ").Append(edge.Id).Append(' ').Append(cls).Append('\n');
			}

			var dataCurve = edge.Metadata?["curve"] is { Kind: not MermaidValueKind.Null } curve ? PreambleParser.ToJsString(curve) : null;
			if (edge.Interpolate is { } interpolate && interpolate != dataCurve)
			{
				output.Append(Indent).Append("linkStyle ").Append(i.ToString(CultureInfo.InvariantCulture)).Append(" interpolate ").Append(interpolate).Append('\n');
			}

			if (edge.Styles is { Count: > 0 } styles)
			{
				output.Append(Indent).Append("linkStyle ").Append(i.ToString(CultureInfo.InvariantCulture)).Append(' ').AppendJoin(',', styles).Append('\n');
			}
		}

		if (document.DefaultInterpolate is { } defaultInterpolate)
		{
			output.Append(Indent).Append("linkStyle default interpolate ").Append(defaultInterpolate).Append('\n');
		}

		if (document.DefaultEdgeStyles is { Count: > 0 } defaultStyles)
		{
			output.Append(Indent).Append("linkStyle default ").AppendJoin(',', defaultStyles).Append('\n');
		}
	}

	/// <summary>
	/// A <c>@{ }</c> block: one line of flow YAML, or block YAML over several lines when a value holds a mapping, whose
	/// braces would end the block.
	/// </summary>
	private static void AppendMetadata(StringBuilder output, MermaidValue metadata)
	{
		if (AnyEntryHoldsMapping(metadata))
		{
			output.Append("@{\n");
			AppendBlockMapping(output, metadata, 4, firstIndented: true);
			output.Append(Indent).Append('}');
			return;
		}

		output.Append("@{ ");
		var first = true;
		foreach (var (key, value) in metadata.Entries)
		{
			output.Append(first ? "" : ", ");
			first = false;
			FlowchartWriter.AppendYamlValue(output, MermaidValue.FromString(key));
			output.Append(": ");
			FlowchartWriter.AppendYamlValue(output, value);
		}

		output.Append(" }");
	}

	private static bool HoldsMapping(MermaidValue value) => value.Kind switch
	{
		MermaidValueKind.Mapping => true,
		MermaidValueKind.Sequence => AnyHoldsMapping(value.Items),
		_ => false,
	};

	private static bool AnyEntryHoldsMapping(MermaidValue mapping)
	{
		foreach (var (_, value) in mapping.Entries)
		{
			if (HoldsMapping(value))
			{
				return true;
			}
		}

		return false;
	}

	private static bool AnyHoldsMapping(IReadOnlyList<MermaidValue> values)
	{
		foreach (var value in values)
		{
			if (HoldsMapping(value))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The entries of a mapping, one per line at <paramref name="indent"/>, the first after the caller's <c>- </c> unless <paramref name="firstIndented"/>.</summary>
	private static void AppendBlockMapping(StringBuilder output, MermaidValue mapping, int indent, bool firstIndented)
	{
		var first = true;
		foreach (var (key, value) in mapping.Entries)
		{
			if (!first || firstIndented)
			{
				output.Append(' ', indent);
			}

			first = false;
			FlowchartWriter.AppendYamlValue(output, MermaidValue.FromString(key));
			output.Append(':');
			AppendBlockValue(output, value, indent);
		}
	}

	private static void AppendBlockValue(StringBuilder output, MermaidValue value, int indent)
	{
		if (value is { Kind: MermaidValueKind.Mapping } && value.Entries.Count > 0)
		{
			output.Append('\n');
			AppendBlockMapping(output, value, indent + 2, firstIndented: true);
		}
		else if (value is { Kind: MermaidValueKind.Sequence } && value.Items.Count > 0 && HoldsMapping(value))
		{
			output.Append('\n');
			foreach (var item in value.Items)
			{
				output.Append(' ', indent + 2).Append('-');
				if (item is { Kind: MermaidValueKind.Mapping } && item.Entries.Count > 0)
				{
					output.Append(' ');
					AppendBlockMapping(output, item, indent + 4, firstIndented: false);
				}
				else
				{
					AppendBlockValue(output, item, indent + 2);
				}
			}
		}
		else
		{
			output.Append(' ');
			FlowchartWriter.AppendYamlValue(output, value);
			output.Append('\n');
		}
	}

	private static void AppendBrackets(StringBuilder output, string shape, string label, AgentflowLabelType type)
	{
		var (open, close) = shape switch
		{
			"round" => ("(", ")"),
			"circle" => ("((", "))"),
			"doublecircle" => ("(((", ")))"),
			"ellipse" => ("(-", "-)"),
			"stadium" => ("([", "])"),
			"subroutine" => ("[[", "]]"),
			"cylinder" => ("[(", ")]"),
			"diamond" => ("{", "}"),
			"hexagon" => ("{{", "}}"),
			"odd" => (">", "]"),
			"trapezoid" => ("[/", "\\]"),
			"inv_trapezoid" => ("[\\", "/]"),
			"lean_right" => ("[/", "/]"),
			"lean_left" => ("[\\", "\\]"),
			_ => ("[", "]"),
		};
		output.Append(open);
		AppendLabel(output, label, type);
		output.Append(close);
	}

	/// <summary>A label in its type's form: plain text when it lexes as <c>TEXT</c>, else a string or a Markdown string.</summary>
	private static void AppendLabel(StringBuilder output, string label, AgentflowLabelType type)
	{
		switch (type)
		{
			case AgentflowLabelType.Text when IsPlainText(label):
				output.Append(label);
				break;
			case AgentflowLabelType.Markdown:
				output.Append("\"`").Append(label.Length == 0 ? " " : label).Append("`\"");
				break;
			default:
				output.Append('"').Append(label.Length == 0 ? " " : label).Append('"');
				break;
		}
	}

	/// <summary>
	/// Whether a label reads back as itself without quotes: text with no bracket, pipe, quote or <c>%%</c>, no space at its
	/// ends, no <c>@</c>, which after an edge's <c>|</c> would make the text from the <c>|</c> a <c>LINK_ID</c>, and no
	/// <c>/</c>, <c>\</c> or <c>-</c> at its start, which after a bracket opens a trapezoid or an ellipse.
	/// </summary>
	public static bool IsPlainText(string label) =>
		label.Length > 0
		&& label[0] is not '/' and not '\\' and not '-'
		&& !PreambleParser.IsSpace(label[0])
		&& !PreambleParser.IsSpace(label[^1])
		&& label.AsSpan().IndexOfAny("[](){}|\"@") < 0
		&& !label.Contains("%%", StringComparison.Ordinal)
		&& label[^1] != '%';
}
