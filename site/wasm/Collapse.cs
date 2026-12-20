using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Text;
using System.Text.Json;
using SplashTheMusical;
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
	public static string[] RenderCollapsed(string source, string collapsed, string svgId)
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
			var rewritten = tree.Rewrite();
			var options = new RenderOptions
			{
				SvgId = svgId,
				SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
				{
					["layout"] = MermaidValue.FromString("dread"),
				}),
			};
			var svg = Mermaid.Default.RenderSvg(rewritten, options);
			var milliseconds = watch.Elapsed.TotalMilliseconds.ToString("0.0", CultureInfo.InvariantCulture);
			return ["ok", milliseconds, svg, tree.Index()];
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
