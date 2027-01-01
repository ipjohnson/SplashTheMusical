using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddGraphQL(List<DocumentGenerator> all) =>
		all.Add(new("graphql", GraphQLGenerator.Document.Select(d => (MermaidDocument)d)) { MermaidJsReads = false });
}
