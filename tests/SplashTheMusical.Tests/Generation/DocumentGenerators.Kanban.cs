using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddKanban(List<DocumentGenerator> all) => all.Add(new("kanban", KanbanGenerator.Document.Select(d => (MermaidDocument)d)));
}
