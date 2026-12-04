using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddTreeView(List<DocumentGenerator> all) => all.Add(new("treeView", TreeViewGenerator.Document.Select(d => (MermaidDocument)d)));
}
