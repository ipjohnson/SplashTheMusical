using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.JsonSchema;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddJsonSchema(List<(IDiagramModule Module, string Source)> sources) =>
		sources.Add((JsonSchemaModule.Instance, "$schema: https://json-schema.org/draft/2020-12/schema\nproperties:\n  title:\n    type: string\n"));
}
