using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddXsd(List<(IDiagramModule Module, string Source)> sources) =>
		sources.Add((SchemaModules.Xsd, "xsd\n<schema xmlns=\"http://www.w3.org/2001/XMLSchema\"><element name=\"order\" type=\"string\"/></schema>\n"));
}
