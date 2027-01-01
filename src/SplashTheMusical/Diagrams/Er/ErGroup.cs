using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>
/// The tables that the <c>@group</c> lines of one name put together. Each table is in one place: a <c>subgraph</c> keeps
/// its tables, because a comment changes nothing that the source draws, and else the first group that names a table has it.
/// </summary>
internal sealed class ErGroup(string id, string name)
{
	/// <summary>The name, or the name with a number where a table or a <c>subgraph</c> has it.</summary>
	public string Id { get; } = id;

	public string Name { get; } = name;

	/// <summary>The names of the tables in the source.</summary>
	public List<string> Tables { get; } = [];

	/// <summary>The groups that hold a table, in the source's order.</summary>
	/// <param name="context">What gets the warnings, or <c>null</c> for a document that was parsed before.</param>
	public static List<ErGroup> Of(ErDocument document, ErDb db, DiagramParseContext? context = null)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(db);
		var groups = new List<ErGroup>();
		Dictionary<string, string>? subgraphs = null;
		HashSet<string>? ids = null;
		var byName = new Dictionary<string, ErGroup>(StringComparer.Ordinal);
		var holders = new Dictionary<string, ErGroup>(StringComparer.Ordinal);
		for (var i = 0; i < document.DiagramAnnotations.Count; i++)
		{
			var annotation = document.DiagramAnnotations[i];
			if (annotation is not { Word: "group", Ignored: false, Value: { } value } || ErAnnotations.Group(value) is not { } given)
			{
				continue;
			}

			if (Missing(given.Tables, db) is { } missing)
			{
				if (context is not null)
				{
					AnnotationReader.RefuseValue(context, annotation, $"'@group' names the table '{missing}', which the source does not have.");
				}

				continue;
			}

			subgraphs ??= SubgraphsOf(db);
			ids ??= IdsOf(db);
			if (!byName.TryGetValue(given.Name, out var group))
			{
				group = new ErGroup(FreeId(given.Name, ids), given.Name);
				byName.Add(given.Name, group);
			}

			var wasEmpty = group.Tables.Count == 0;
			foreach (var table in given.Tables)
			{
				if (subgraphs.TryGetValue(table, out var subgraph))
				{
					Warn($"'@group' names the table '{table}', which stays in the subgraph '{subgraph}'.");
				}
				else if (!holders.TryGetValue(table, out var holder))
				{
					holders.Add(table, group);
					group.Tables.Add(table);
				}
				else if (holder != group)
				{
					Warn($"'@group' names the table '{table}', which stays in the group '{holder.Name}'.");
				}
			}

			if (wasEmpty && group.Tables.Count > 0)
			{
				groups.Add(group);
			}

			void Warn(string message)
			{
				if (context is not null)
				{
					AnnotationReader.WarnOfValue(context, annotation, message);
				}
			}
		}

		return groups;
	}

	/// <summary>Adds a node for each group to those of <see cref="ErData.Get"/>, and puts the nodes of its tables in it.</summary>
	public static void AddTo(List<FlowNode> nodes, List<ErGroup> groups, ErDb db)
	{
		ArgumentNullException.ThrowIfNull(nodes);
		ArgumentNullException.ThrowIfNull(groups);
		ArgumentNullException.ThrowIfNull(db);
		if (groups.Count == 0)
		{
			return;
		}

		var parents = new Dictionary<string, string>(StringComparer.Ordinal);
		var added = new List<FlowNode>(groups.Count);
		foreach (var group in groups)
		{
			foreach (var table in group.Tables)
			{
				parents.Add(db.Entity(table)!.Id, group.Id);
			}

			added.Add(new FlowNode
			{
				Id = group.Id,
				DomId = group.Id,
				Label = group.Name,
				LabelType = FlowchartLabelType.Text,
				Padding = 8,
				Shape = "rect",
				IsGroup = true,
				IsSubgraph = true,
			});
		}

		foreach (var node in nodes)
		{
			if (parents.TryGetValue(node.Id, out var parent))
			{
				node.ParentId = parent;
			}
		}

		nodes.InsertRange(db.Subgraphs.Count, added);
	}

	private static string? Missing(List<string> tables, ErDb db)
	{
		foreach (var table in tables)
		{
			if (db.Entity(table) is null || db.IsSubgraph(table))
			{
				return table;
			}
		}

		return null;
	}

	/// <summary>The id of the subgraph that holds each table of one.</summary>
	private static Dictionary<string, string> SubgraphsOf(ErDb db)
	{
		var subgraphs = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var subgraph in db.Subgraphs)
		{
			foreach (var name in subgraph.Nodes)
			{
				_ = subgraphs.TryAdd(name, subgraph.Id);
			}
		}

		return subgraphs;
	}

	/// <summary>The ids that the tables and the subgraphs have in the drawing.</summary>
	private static HashSet<string> IdsOf(ErDb db)
	{
		var ids = new HashSet<string>(StringComparer.Ordinal);
		foreach (var entity in db.Entities)
		{
			_ = ids.Add(entity.Name);
			_ = ids.Add(entity.Id);
		}

		foreach (var subgraph in db.Subgraphs)
		{
			_ = ids.Add(subgraph.Id);
		}

		return ids;
	}

	private static string FreeId(string name, HashSet<string> ids)
	{
		var id = name;
		for (var i = 2; !ids.Add(id); i++)
		{
			id = $"{name}-{i.ToString(CultureInfo.InvariantCulture)}";
		}

		return id;
	}
}
