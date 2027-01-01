using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddSql(List<DocumentGenerator> all) =>
		all.Add(new("sql", SqlGenerator.Document.Select(d => (MermaidDocument)d)) { MermaidJsReads = false });
}
