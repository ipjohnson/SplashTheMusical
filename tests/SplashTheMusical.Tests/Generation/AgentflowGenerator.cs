using CsCheck;
using SplashTheMusical.Diagrams.Agentflow;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random agentflow diagrams: a direction, accessibility statements, classes, nodes of every bracket shape and of the
/// shape aliases of <c>@{ }</c> blocks, connectors with and without a title, edges of the three operators with labels,
/// user ids, styles and curves, nested flows with titles, directions and <c>@{ }</c> keys, a flow without an id, and a
/// global block. Labels have no <c>"</c>, which ends a string, no <c>%</c>, which can start a comment or a directive, no
/// <c>}</c>, before which <c>agentflowParser.ts</c> folds space, no backtick, which after a quote starts a Markdown
/// string, and no HTML tag but <c>&lt;br&gt;</c>.
/// </summary>
public static class AgentflowGenerator
{
	private static readonly string[] Ids = ["a", "b", "c", "n1", "n2", "step3", "Agent", "x_y", "x-y", "ü"];

	private static readonly string[] BracketShapes =
		["square", "round", "circle", "doublecircle", "ellipse", "stadium", "subroutine", "cylinder", "diamond", "hexagon", "odd", "trapezoid", "inv_trapezoid", "lean_right", "lean_left"];

	private static readonly string[] Aliases = ["task", "tool", "input", "decision", "refdoc", "action", "round", "hexagon", "diamond", "subroutine", "lin-doc"];

	private static readonly string[] Directions = ["TB", "BT", "LR", "RL"];

	private static readonly Gen<string> Label = GenText.Label.Select(l => GenText.WithoutTags(GenText.Without(l, "\"%}`")));

	public static Gen<AgentflowDocument> Document { get; } =
		Gen.Select(Gen.Int, Label.Array[16], GenText.Line.Select(l => GenText.Without(GenText.Folded(l), "%")).OrNull(), Build);

	private static AgentflowDocument Build(int seed, string[] labels, string? accTitle)
	{
		var random = new Random(seed);
		var next = 0;
		string NextLabel() => labels[next++ % labels.Length];
		var document = new AgentflowDocument { Direction = Directions[random.Next(Directions.Length)], AccessibilityTitle = accTitle };
		if (random.Next(3) == 0)
		{
			var cls = new AgentflowClass("hot");
			cls.Styles.AddRange(["fill:#f9f", "stroke:#333"]);
			document.Classes.Add(cls);
		}

		var ids = Ids.OrderBy(_ => random.Next()).Take(random.Next(1, Ids.Length + 1)).ToList();
		foreach (var id in ids)
		{
			document.Nodes.Add(Node(id, random, NextLabel, document.Classes.Count > 0));
		}

		AddEdges(document, ids, random, NextLabel);
		AddFlows(document, ids, random, NextLabel);
		if (random.Next(4) == 0)
		{
			var inFlows = document.Flows.SelectMany(f => f.Nodes).ToHashSet(StringComparer.Ordinal);
			document.GlobalNodes.AddRange(ids.Where(id => !inFlows.Contains(id) && random.Next(2) == 0));
		}

		if (random.Next(4) == 0)
		{
			document.DefaultInterpolate = "basis";
		}

		return document;
	}

	private static AgentflowNode Node(string id, Random random, Func<string> label, bool classes)
	{
		if (random.Next(6) == 0)
		{
			var title = random.Next(2) == 0 ? id : label();
			return new AgentflowNode(id) { IsConnector = true, Label = title };
		}

		var node = new AgentflowNode(id);
		var variant = random.Next(4);
		if (variant is 1 or 3)
		{
			var shape = BracketShapes[random.Next(BracketShapes.Length)];
			var (text, type) = LabelOf(label(), random, plain: shape is "square" or "round" or "diamond" or "hexagon" or "stadium" or "subroutine");
			node.Shape = shape;
			node.Label = text;
			node.LabelType = type;
		}

		if (variant is 2 or 3)
		{
			var metadata = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
			if (random.Next(4) != 0)
			{
				var alias = Aliases[random.Next(Aliases.Length)];
				metadata["shape"] = MermaidValue.FromString(alias);
				node.Shape = AgentflowShapes.Resolve(alias);
			}

			if (random.Next(2) == 0)
			{
				metadata["owner"] = MermaidValue.FromString(random.Next(2) == 0 ? "team a" : "ops");
			}

			if (random.Next(3) == 0)
			{
				metadata["retries"] = MermaidValue.FromNumber(random.Next(0, 5));
			}

			if (metadata.Count == 0)
			{
				metadata["instruction"] = MermaidValue.FromString("Check the input.");
			}

			node.Metadata = MermaidValue.FromEntries(metadata);
		}

		if (random.Next(5) == 0)
		{
			node.Styles.Add("fill:#fff");
		}

		if (classes && random.Next(3) == 0)
		{
			node.Classes.Add("hot");
		}

		return node;
	}

	private static (string Text, AgentflowLabelType Type) LabelOf(string text, Random random, bool plain) =>
		random.Next(3) switch
		{
			0 when plain && AgentflowWriter.IsPlainText(text) => (text, AgentflowLabelType.Text),
			1 when !text.Contains('`', StringComparison.Ordinal) => (text, AgentflowLabelType.Markdown),
			_ => (text, AgentflowLabelType.String),
		};

	private static void AddEdges(AgentflowDocument document, List<string> ids, Random random, Func<string> label)
	{
		var pairs = new Dictionary<(string, string), int>();
		var count = random.Next(0, 6);
		for (var i = 0; i < count; i++)
		{
			var start = ids[random.Next(ids.Count)];
			var end = ids[random.Next(ids.Count)];
			var existing = pairs.GetValueOrDefault((start, end));
			string id;
			var userDefined = random.Next(4) == 0;
			if (userDefined)
			{
				id = $"e{i}";
			}
			else
			{
				id = $"L_{start}_{end}_{(existing == 0 ? 0 : existing + 1)}";
				pairs[(start, end)] = existing + 1;
			}

			var edge = new AgentflowEdge(start, end, id)
			{
				IsUserDefinedId = userDefined,
				Kind = (AgentflowEdgeKind)random.Next(3),
				Length = random.Next(1, 4),
			};
			if (userDefined)
			{
				pairs[(start, end)] = existing + 1;
			}

			if (random.Next(2) == 0)
			{
				(edge.Label, edge.LabelType) = LabelOf(label(), random, plain: true);
			}

			if (random.Next(5) == 0)
			{
				edge.Styles = ["stroke-width:2px", "fill:none"];
			}

			if (random.Next(5) == 0)
			{
				edge.Interpolate = "linear";
			}

			document.Edges.Add(edge);
		}
	}

	/// <summary>Up to three flows in a tree, each holding some of the nodes, in the order mermaid.js completes them.</summary>
	private static void AddFlows(AgentflowDocument document, List<string> ids, Random random, Func<string> label)
	{
		var count = random.Next(0, 4);
		if (count == 0)
		{
			return;
		}

		var parents = new int[count];
		var members = new List<string>[count];
		for (var i = 0; i < count; i++)
		{
			parents[i] = i == 0 ? -1 : random.Next(-1, i);
			members[i] = [];
		}

		foreach (var id in ids)
		{
			var flow = random.Next(-1, count);
			if (flow >= 0)
			{
				members[flow].Add(id);
			}
		}

		var order = new List<int>();
		void Visit(int flow)
		{
			for (var child = 0; child < count; child++)
			{
				if (parents[child] == flow)
				{
					Visit(child);
				}
			}

			order.Add(flow);
		}

		for (var root = 0; root < count; root++)
		{
			if (parents[root] == -1)
			{
				Visit(root);
			}
		}

		var flowIds = new string[count];
		for (var position = 0; position < order.Count; position++)
		{
			var i = order[position];
			var anonymous = random.Next(5) == 0;
			flowIds[i] = anonymous ? $"subGraph{position}" : $"f{i + 1}";
			var flow = new AgentflowFlow(flowIds[i]);
			if (anonymous)
			{
				flow.LabelType = AgentflowLabelType.Markdown;
			}
			else if (random.Next(3) == 0)
			{
				flow.LabelType = AgentflowLabelType.Text;
			}
			else
			{
				(flow.Title, flow.LabelType) = LabelOf(label(), random, plain: true);
			}

			flow.Nodes.AddRange(members[i]);
			for (var child = 0; child < count; child++)
			{
				if (parents[child] == i)
				{
					flow.Nodes.Add(flowIds[child]);
				}
			}

			if (random.Next(3) == 0)
			{
				flow.Direction = Directions[random.Next(Directions.Length)];
			}

			if (!anonymous && random.Next(3) == 0)
			{
				flow.Metadata = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["view"] = MermaidValue.FromString("collapsed") });
			}

			document.Flows.Add(flow);
		}
	}
}
