using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddWsdl(List<(IDiagramModule Module, string Source)> sources) =>
		sources.Add((SchemaModules.Wsdl, "wsdl\n<definitions xmlns=\"http://schemas.xmlsoap.org/wsdl/\"><portType name=\"Orders\"/></definitions>\n"));
}
