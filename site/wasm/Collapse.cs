using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Text;
using System.Text.Json;
using SplashTheMusical;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;

/// <summary>The collapse prototype on <c>prototype/collapse.md</c>.</summary>
[SupportedOSPlatform("browser")]
public static partial class Playground
{
	/// <summary>
	/// Draws a flowchart with the subgraphs <paramref name="collapsed"/> names, separated by newlines, each drawn as one
	/// node, and lays it out with <c>layout: dread</c>. The result is the status <c>ok</c> or <c>error</c>, the
	/// milliseconds of the parse, rewrite and render, the SVG, and the index: a JSON array with an entry per node and
	/// subgraph of the source. Of an error, the second entry is the message.
	/// </summary>
	[JSExport]
	public static string[] RenderCollapsed(string source, string collapsed, string svgId, string variant)
	{
		try
		{
			var watch = Stopwatch.StartNew();
			if (Mermaid.Default.Parse(source) is not FlowchartDocument document)
			{
				return ["error", "The prototype draws flowcharts only."];
			}

			var ids = new HashSet<string>(collapsed.Split('\n', StringSplitOptions.RemoveEmptyEntries), StringComparer.Ordinal);
			var tree = new SubgraphTree(document, ids);

			// The derived variant draws the whole graph, and the page derives each state from it.
			var drawn = variant == "derived" ? new SubgraphTree(document, []) : tree;

			// Spike knobs after a tilde, such as areas-bundled~w300 for a search window of 300.
			GridRouter.Window = 0;
			GridRouter.BundleEstimate = 1;
			if (variant.IndexOf('~') is var tilde and >= 0)
			{
				foreach (var knob in variant[(tilde + 1)..].Split(',', StringSplitOptions.RemoveEmptyEntries))
				{
					var value = double.Parse(knob[1..], CultureInfo.InvariantCulture);
					if (knob[0] == 'w')
					{
						GridRouter.Window = value;
					}
					else if (knob[0] == 'e')
					{
						GridRouter.BundleEstimate = value;
					}
				}

				variant = variant[..tilde];
			}
			var rewritten = drawn.Rewrite();
			var svg = variant switch
			{
				"baseline" => Mermaid.Default.RenderSvg(rewritten, Options(svgId, "dread", 0)),
				"dagre" => Mermaid.Default.RenderSvg(rewritten, Options(svgId, "dagre", 0)),
				"compact" or "derived" => Engine(Compact(rewritten, null, 0)).RenderSvg(rewritten, Options(svgId, "dread", CompactSpacing)),
				"stable-soft" => Engine(Compact(rewritten, Hints(source, document, tree, rewritten), 0.3)).RenderSvg(rewritten, Options(svgId, "dread", CompactSpacing)),
				"stable-strong" => Engine(Compact(rewritten, Hints(source, document, tree, rewritten), 3)).RenderSvg(rewritten, Options(svgId, "dread", CompactSpacing)),
				"areas" => Areas(source, AreaPorts.Rough).RenderSvg(rewritten, Options(svgId, "dread", CompactSpacing, straight: true)),
				"areas-bundled" => Areas(source, AreaPorts.Bundled).RenderSvg(rewritten, Options(svgId, "dread", CompactSpacing, straight: true)),
				"areas-lines" => Areas(source, AreaPorts.PerLine).RenderSvg(rewritten, Options(svgId, "dread", CompactSpacing, straight: true)),
				"areas-trunks" => Areas(source, AreaPorts.Trunks).RenderSvg(rewritten, Options(svgId, "dread", CompactSpacing, straight: true)),
				_ when variant.StartsWith("dread:", StringComparison.Ordinal) => Flags(rewritten, variant, out var spacing).RenderSvg(rewritten, Options(svgId, "dread", spacing)),
				_ => throw new ArgumentException($"No variant {variant}."),
			};
			var milliseconds = watch.Elapsed.TotalMilliseconds.ToString("0.0", CultureInfo.InvariantCulture);
			var timing = new StringBuilder("{");
			if (variant.StartsWith("areas", StringComparison.Ordinal) && AreaStates.TryGetValue($"{PortsOf(variant)}\n{source}", out var areas))
			{
				foreach (var (name, value) in areas.Timing)
				{
					timing.Append(CultureInfo.InvariantCulture, $"\"{name}\":{value:0.0},");
				}
			}

			timing.Append(CultureInfo.InvariantCulture, $"\"total\":{milliseconds}}}");
			return ["ok", milliseconds, svg, tree.Index(), timing.ToString()];
		}
		catch (MermaidParseException e)
		{
			return ["error", string.Join("\n", e.Diagnostics.Select(Entry))];
		}
		catch (Exception e)
		{
			return ["error", $"{e.GetType().Name}: {e.Message}"];
		}
	}

	private const int CompactSpacing = 25;

	// What the areas variant keeps of each source's levels between clicks.
	private static readonly Dictionary<string, AreasState> AreaStates = new(StringComparer.Ordinal);

	private static AreaPorts PortsOf(string variant) => variant switch
	{
		"areas-bundled" => AreaPorts.Bundled,
		"areas-lines" => AreaPorts.PerLine,
		"areas-trunks" => AreaPorts.Trunks,
		_ => AreaPorts.Rough,
	};

	private static Mermaid Areas(string source, AreaPorts ports)
	{
		var key = $"{ports}\n{source}";
		if (!AreaStates.TryGetValue(key, out var state))
		{
			AreaStates[key] = state = new AreasState();
		}

		var engine = new AreasEngine(state, declared => new DreadVariant
		{
			Declared = declared,
			TurnLatest = true,
			TightAlign = true,
			NoSinkMove = true,
		}, CompactSpacing, ports);
		return new Mermaid(layoutEngines: [engine]);
	}

	// A dread variant of named changes, such as dread:tight,latest,declared,nosink,c1,s25, to see what each buys.
	private static Mermaid Flags(FlowchartDocument document, string variant, out int spacing)
	{
		var flags = new HashSet<string>(variant["dread:".Length..].Split(',', StringSplitOptions.RemoveEmptyEntries), StringComparer.Ordinal);
		spacing = flags.Contains("s25") ? CompactSpacing : 0;
		var declared = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var node in document.Nodes)
		{
			declared.TryAdd(node.Id, declared.Count);
		}

		return Engine(new DreadVariant
		{
			Declared = flags.Contains("declared") ? declared : null,
			TurnLatest = flags.Contains("latest"),
			TightAlign = flags.Contains("tight"),
			NoSinkMove = flags.Contains("nosink"),
			Compaction = flags.Contains("c1") ? 1 : 0,
		});
	}

	private static Mermaid Engine(DreadVariant variant) => new(layoutEngines: [new DreadVariantEngine(variant)]);

	private static RenderOptions Options(string svgId, string layout, int spacing, bool straight = false)
	{
		var config = new OrderedDictionary<string, MermaidValue> { ["layout"] = MermaidValue.FromString(layout) };
		if (spacing > 0)
		{
			var flowchart = new OrderedDictionary<string, MermaidValue>
			{
				["nodeSpacing"] = MermaidValue.FromNumber(spacing),
				["rankSpacing"] = MermaidValue.FromNumber(spacing),
			};
			if (straight)
			{
				flowchart["curve"] = MermaidValue.FromString("linear");
			}

			config["flowchart"] = MermaidValue.FromEntries(flowchart);
		}

		return new RenderOptions { SvgId = svgId, SiteConfig = MermaidValue.FromEntries(config) };
	}

	// Dread tuned for space: the author's order, each cycle broken at the edge written last, borders lined up without
	// pushing what has room, no move of a group's end nodes to its last rank, and edges that share lines.
	private static DreadVariant Compact(FlowchartDocument document, Dictionary<string, (int Rank, double Place)>? hints, double weight)
	{
		var declared = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var node in document.Nodes)
		{
			declared.TryAdd(node.Id, declared.Count);
		}

		return new DreadVariant
		{
			Declared = declared,
			TurnLatest = true,
			TightAlign = true,
			NoSinkMove = true,
			Compaction = 1,
			Hints = hints,
			HintWeight = weight,
		};
	}

	// The reference drawing of each source: the compact layout of the whole graph, its nodes' ranks and places.
	private static readonly Dictionary<string, Dictionary<string, (int Rank, double Place)>> References = new(StringComparer.Ordinal);

	private static Dictionary<string, (int Rank, double Place)> Hints(string source, FlowchartDocument document, SubgraphTree tree, FlowchartDocument rewritten)
	{
		if (!References.TryGetValue(source, out var reference))
		{
			var full = new SubgraphTree(document, []).Rewrite();
			var variant = Compact(full, null, 0);
			Engine(variant).RenderSvg(full, Options("reference", "dread", CompactSpacing));
			reference = new Dictionary<string, (int Rank, double Place)>(variant.Captured, StringComparer.Ordinal);
			References[source] = reference;
		}

		// A collapsed group takes the least rank and the mean place of the nodes it holds.
		var hints = new Dictionary<string, (int Rank, double Place)>(StringComparer.Ordinal);
		foreach (var node in rewritten.Nodes)
		{
			if (reference.TryGetValue(node.Id, out var hint))
			{
				hints[node.Id] = hint;
				continue;
			}

			var rank = int.MaxValue;
			var place = 0.0;
			var count = 0;
			foreach (var member in tree.Members(node.Id))
			{
				if (reference.TryGetValue(member, out var m))
				{
					rank = Math.Min(rank, m.Rank);
					place += m.Place;
					count++;
				}
			}

			if (count > 0)
			{
				hints[node.Id] = (rank, place / count);
			}
		}

		return hints;
	}

	private sealed class SubgraphTree
	{
		private const string CollapsedClass = "stmCollapsed";

		private readonly FlowchartDocument _document;
		private readonly HashSet<string> _collapsed;
		private readonly Dictionary<string, FlowchartSubgraph> _subgraphs = new(StringComparer.Ordinal);
		private readonly Dictionary<string, string> _parent = new(StringComparer.Ordinal);
		private readonly Dictionary<string, string> _hiddenBy = new(StringComparer.Ordinal);
		private readonly Dictionary<string, int> _leaves = new(StringComparer.Ordinal);

		public SubgraphTree(FlowchartDocument document, HashSet<string> collapsed)
		{
			_document = document;
			foreach (var subgraph in document.Subgraphs)
			{
				_subgraphs[subgraph.Id] = subgraph;
			}

			// A subgraph lists its direct members, nodes and subgraphs.
			foreach (var subgraph in document.Subgraphs)
			{
				foreach (var member in subgraph.Nodes)
				{
					_parent.TryAdd(member, subgraph.Id);
				}
			}

			_collapsed = new HashSet<string>(collapsed.Where(_subgraphs.ContainsKey), StringComparer.Ordinal);
			foreach (var id in _parent.Keys.Concat(_subgraphs.Keys).Distinct())
			{
				if (Outermost(id) is { } ancestor)
				{
					_hiddenBy[id] = ancestor;
				}
			}

			foreach (var subgraph in document.Subgraphs)
			{
				_leaves[subgraph.Id] = CountLeaves(subgraph.Id, 0);
			}
		}

		// The outermost collapsed subgraph that holds id, or id itself when it is a collapsed subgraph and none holds it.
		private string? Outermost(string id)
		{
			string? result = null;
			var depth = 0;
			for (string? current = id; current is not null && depth < 64; current = _parent.GetValueOrDefault(current), depth++)
			{
				if (_collapsed.Contains(current))
				{
					result = current;
				}
			}

			return result;
		}

		private int CountLeaves(string id, int depth)
		{
			if (!_subgraphs.TryGetValue(id, out var subgraph) || depth > 64)
			{
				return 1;
			}

			var count = 0;
			foreach (var member in subgraph.Nodes)
			{
				count += CountLeaves(member, depth + 1);
			}

			return count;
		}

		private string Title(FlowchartSubgraph subgraph) =>
			string.IsNullOrWhiteSpace(subgraph.Title) ? subgraph.Id : subgraph.Title;

		// Where an end of an edge goes: to the collapsed subgraph that holds it, or to itself.
		private string Visible(string id) => _hiddenBy.GetValueOrDefault(id) ?? id;

		public FlowchartDocument Rewrite()
		{
			var result = new FlowchartDocument(_document.DiagramType)
			{
				Keyword = _document.Keyword,
				Direction = _document.Direction,
				Title = _document.Title,
				FrontMatterConfig = _document.FrontMatterConfig,
				AccessibilityTitle = _document.AccessibilityTitle,
				AccessibilityDescription = _document.AccessibilityDescription,
				DefaultEdgeStyles = _document.DefaultEdgeStyles,
				DefaultInterpolate = _document.DefaultInterpolate,
				Directives = _document.Directives,
			};
			result.Classes.AddRange(_document.Classes);
			var collapsedClass = new FlowchartClass(CollapsedClass);
			collapsedClass.Styles.AddRange(["fill:#fff4d6", "stroke:#b7791f", "stroke-width:2px", "stroke-dasharray:6 3"]);
			result.Classes.Add(collapsedClass);

			// A collapsed subgraph takes the place in the node list of its first member, so the layout sees it about
			// where it saw that member.
			var added = new HashSet<string>(StringComparer.Ordinal);
			foreach (var node in _document.Nodes)
			{
				if (_hiddenBy.TryGetValue(node.Id, out var ancestor))
				{
					if (added.Add(ancestor))
					{
						result.Nodes.Add(CollapsedNode(ancestor));
					}

					continue;
				}

				if (_collapsed.Contains(node.Id))
				{
					continue;
				}

				result.Nodes.Add(node);
			}

			foreach (var id in _collapsed)
			{
				if (_hiddenBy.GetValueOrDefault(id) == id && added.Add(id))
				{
					result.Nodes.Add(CollapsedNode(id));
				}
			}

			foreach (var subgraph in _document.Subgraphs)
			{
				if (_hiddenBy.ContainsKey(subgraph.Id))
				{
					continue;
				}

				var copy = new FlowchartSubgraph(subgraph.Id, subgraph.Title)
				{
					LabelType = subgraph.LabelType,
					Direction = subgraph.Direction,
					Metadata = subgraph.Metadata,
				};
				copy.Classes.AddRange(subgraph.Classes);
				foreach (var member in subgraph.Nodes)
				{
					var visible = Visible(member);
					if (!copy.Nodes.Contains(visible))
					{
						copy.Nodes.Add(visible);
					}
				}

				result.Subgraphs.Add(copy);
			}

			// Edges with an end in a collapsed subgraph end on its node, and those with the same two ends become one.
			var merged = new Dictionary<(string, string), (FlowchartEdge Edge, int Count, HashSet<string> Labels)>();
			foreach (var edge in _document.Edges)
			{
				var start = Visible(edge.Start);
				var end = Visible(edge.End);
				var moved = start != edge.Start || end != edge.End;
				if (!moved)
				{
					result.Edges.Add(edge);
					continue;
				}

				if (start == end)
				{
					continue;
				}

				if (merged.TryGetValue((start, end), out var entry))
				{
					entry.Labels.Add(edge.Label);
					merged[(start, end)] = (entry.Edge, entry.Count + 1, entry.Labels);
					continue;
				}

				var copy = new FlowchartEdge(start, end, edge.Id)
				{
					IsUserDefinedId = edge.IsUserDefinedId,
					Type = edge.Type,
					Stroke = edge.Stroke,
					Length = edge.Length,
					Label = edge.Label,
					LabelType = edge.LabelType,
					Interpolate = edge.Interpolate,
					Styles = edge.Styles,
				};
				copy.Classes.AddRange(edge.Classes);
				merged[(start, end)] = (copy, 1, new HashSet<string>(StringComparer.Ordinal) { edge.Label });
				result.Edges.Add(copy);
			}

			foreach (var (edge, count, labels) in merged.Values)
			{
				if (count > 1)
				{
					var label = labels.Count == 1 ? labels.First() : "";
					edge.Label = label.Length == 0 ? $"×{count}" : $"{label} ×{count}";
					edge.LabelType = FlowchartLabelType.String;
				}
			}

			return result;
		}

		private FlowchartNode CollapsedNode(string id)
		{
			var subgraph = _subgraphs[id];
			var leaves = _leaves[id];
			var node = new FlowchartNode(id)
			{
				Label = $"{Title(subgraph)}<br/>({leaves} {(leaves == 1 ? "node" : "nodes")})",
				LabelType = FlowchartLabelType.String,
			};
			node.Classes.Add(CollapsedClass);
			return node;
		}

		// The nodes of the source that the collapsed group id holds at any depth.
		public IEnumerable<string> Members(string id)
		{
			foreach (var node in _document.Nodes)
			{
				if (_hiddenBy.GetValueOrDefault(node.Id) == id)
				{
					yield return node.Id;
				}
			}
		}

		public string Index()
		{
			using var stream = new MemoryStream();
			using (var json = new Utf8JsonWriter(stream))
			{
				json.WriteStartArray();
				foreach (var subgraph in _document.Subgraphs)
				{
					json.WriteStartObject();
					json.WriteString("id", subgraph.Id);
					json.WriteString("kind", "subgraph");
					json.WriteString("label", Title(subgraph));
					WriteParent(json, subgraph.Id);
					json.WriteBoolean("collapsed", _collapsed.Contains(subgraph.Id));
					json.WriteNumber("leaves", _leaves[subgraph.Id]);
					json.WriteEndObject();
				}

				foreach (var node in _document.Nodes)
				{
					if (_subgraphs.ContainsKey(node.Id))
					{
						continue;
					}

					json.WriteStartObject();
					json.WriteString("id", node.Id);
					json.WriteString("kind", "node");
					json.WriteString("label", node.Label);
					WriteParent(json, node.Id);
					json.WriteEndObject();
				}

				foreach (var edge in _document.Edges)
				{
					json.WriteStartObject();
					json.WriteString("id", edge.Id);
					json.WriteString("kind", "edge");
					json.WriteString("start", edge.Start);
					json.WriteString("end", edge.End);
					json.WriteString("label", edge.Label);
					json.WriteEndObject();
				}

				json.WriteEndArray();
			}

			return Encoding.UTF8.GetString(stream.ToArray());
		}

		private void WriteParent(Utf8JsonWriter json, string id)
		{
			if (_parent.TryGetValue(id, out var parent))
			{
				json.WriteString("parent", parent);
			}
			else
			{
				json.WriteNull("parent");
			}

			var hiddenBy = _hiddenBy.GetValueOrDefault(id);
			if (hiddenBy is not null && hiddenBy != id)
			{
				json.WriteString("hiddenBy", hiddenBy);
			}
			else
			{
				json.WriteNull("hiddenBy");
			}
		}
	}
}
