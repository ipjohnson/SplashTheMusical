using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.EventModeling;
using SplashTheMusical.Diagrams.Ishikawa;
using SplashTheMusical.Diagrams.Kanban;
using SplashTheMusical.Diagrams.Mindmap;
using SplashTheMusical.Diagrams.TreeView;
using SplashTheMusical.Diagrams.ZenUml;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>A statement that a note can stand above.</summary>
public sealed class NestedNotePart(string name, IReadOnlyList<MermaidAnnotation> annotations, Action<IReadOnlyList<MermaidAnnotation>> set)
{
	public string Name { get; } = name;

	public IReadOnlyList<MermaidAnnotation> Annotations { get; } = annotations;

	/// <summary>Gives the statement other annotations.</summary>
	public void Set(IReadOnlyList<MermaidAnnotation> annotations) => set(annotations);
}

/// <summary>
/// The statements a note can stand above, in source order, in a kanban board, a mindmap, a tree view, an event model, an
/// Ishikawa diagram and a ZenUML diagram. An event model's are in the order of its model's lists.
/// </summary>
public static class NestedNoteParts
{
	public static List<NestedNotePart> Of(MermaidDocument document)
	{
		var parts = new List<NestedNotePart>();
		switch (document)
		{
			case KanbanDocument kanban:
				parts.AddRange(kanban.Nodes.Select(n => new NestedNotePart(n.Description ?? n.Id!, n.Annotations, a => n.Annotations = a)));
				break;
			case MindmapDocument mindmap:
				AddMindmap(mindmap.Root);
				break;
			case TreeViewDocument tree:
				AddRows(tree.Nodes);
				break;
			case IshikawaDocument ishikawa:
				AddCause(ishikawa.Root);
				break;
			case EventModelingDocument model:
				parts.AddRange(model.Entities.Select((e, i) => new NestedNotePart(
					"entity " + e,
					model.EntityAnnotations?.Find(a => a.Index == i)?.Annotations ?? [],
					annotations => SetEntity(model, i, annotations))));
				parts.AddRange(model.Frames.Select(f => new NestedNotePart("frame " + f.Name, f.Annotations, a => f.Annotations = a)));
				parts.AddRange(model.Data.Select(d => new NestedNotePart("data " + d.Name, d.Annotations, a => d.Annotations = a)));
				parts.AddRange(model.Notes.Select(n => new NestedNotePart("note " + n.Frame, n.Annotations, a => n.Annotations = a)));
				parts.AddRange(model.Gwts.Select(g => new NestedNotePart("gwt " + g.Frame, g.Annotations, a => g.Annotations = a)));
				break;
			case ZenUmlDocument zen:
				foreach (var declaration in zen.Declarations)
				{
					var name = declaration is ZenUmlGroup group ? "group " + group.Name : ((ZenUmlParticipant)declaration).Name ?? "";
					parts.Add(new NestedNotePart(name, declaration.Annotations, a => declaration.Annotations = a));
					parts.AddRange((declaration as ZenUmlGroup)?.Participants?.Select(p => new NestedNotePart(p.Name ?? "", p.Annotations, a => p.Annotations = a)) ?? []);
				}

				if (zen.Starter is { } starter)
				{
					parts.Add(new NestedNotePart("@Starter", starter.Annotations, a => starter.Annotations = a));
				}

				AddStatements(zen.Statements);
				break;
			default:
				throw new ArgumentException($"{document.DiagramType} has no parts here.", nameof(document));
		}

		return parts;

		void AddMindmap(MindmapNode? node)
		{
			if (node is not null)
			{
				parts.Add(new NestedNotePart(node.Label, node.Annotations, a => node.Annotations = a));
				node.Children.ForEach(AddMindmap);
			}
		}

		void AddRows(List<TreeViewNode> nodes)
		{
			foreach (var node in nodes)
			{
				parts.Add(new NestedNotePart(node.Name, node.Annotations, a => node.Annotations = a));
				AddRows(node.Children);
			}
		}

		void AddCause(IshikawaNode? node)
		{
			if (node is not null)
			{
				parts.Add(new NestedNotePart(node.Text, node.Annotations, a => node.Annotations = a));
				node.Children.ForEach(AddCause);
			}
		}

		void AddStatements(List<ZenUmlStatement>? statements)
		{
			foreach (var statement in statements ?? [])
			{
				parts.Add(new NestedNotePart(statement.GetType().Name["ZenUml".Length..], statement.Annotations, a => statement.Annotations = a));
				foreach (var block in Blocks(statement))
				{
					AddStatements(block);
				}
			}
		}
	}

	/// <summary>Takes every annotation out of the document.</summary>
	public static void Clear(MermaidDocument document)
	{
		document.DiagramAnnotations = [];
		Of(document).ForEach(part => part.Set([]));
	}

	private static List<List<ZenUmlStatement>?> Blocks(ZenUmlStatement statement) => statement switch
	{
		ZenUmlMessage message => [message.Statements],
		ZenUmlCreation creation => [creation.Statements],
		ZenUmlFragment fragment => [fragment.Statements],
		ZenUmlAlt alt => [alt.Statements, .. alt.ElseIfs.Select(b => b.Statements), alt.Else?.Statements],
		ZenUmlTry attempt => [attempt.Statements, .. attempt.Catches.Select(b => b.Statements), attempt.Finally],
		_ => [],
	};

	private static void SetEntity(EventModelingDocument model, int index, IReadOnlyList<MermaidAnnotation> annotations)
	{
		var above = (model.EntityAnnotations ?? []).Where(a => a.Index != index).ToList();
		if (annotations.Count > 0)
		{
			above.Add(new EventModelingEntityAnnotations(index, annotations));
		}

		model.EntityAnnotations = above.Count == 0 ? null : [.. above.OrderBy(a => a.Index)];
	}
}
