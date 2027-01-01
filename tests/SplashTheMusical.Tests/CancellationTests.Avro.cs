using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddAvro(List<(IDiagramModule Module, string Source)> sources) =>
		sources.Add((SchemaModules.Avro, "avro\n{\"type\": \"record\", \"name\": \"Order\", \"fields\": [{\"name\": \"id\", \"type\": \"long\"}]}\n"));
}
