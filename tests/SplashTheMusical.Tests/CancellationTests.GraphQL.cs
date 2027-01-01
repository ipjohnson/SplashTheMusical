using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddGraphQL(List<(IDiagramModule Module, string Source)> sources) =>
		sources.Add((SchemaModules.GraphQL, "graphql\ntype Query { order(id: ID!): Order }\ntype Order { id: ID! }\n"));
}
