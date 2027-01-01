using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddProtobuf(List<(IDiagramModule Module, string Source)> sources) =>
		sources.Add((SchemaModules.Protobuf, "protobuf\nsyntax = \"proto3\";\nmessage Order { string id = 1; Line line = 2; }\nmessage Line {}\n"));
}
