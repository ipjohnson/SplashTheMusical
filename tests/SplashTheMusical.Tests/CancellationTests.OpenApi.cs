using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.OpenApi;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddOpenApi(List<(IDiagramModule Module, string Source)> sources) =>
		sources.Add((OpenApiModule.Instance, "openapi: 3.1.0\ninfo:\n  title: Plans\n  version: 1.0.0\npaths:\n  /plans:\n    get:\n      responses:\n        '200':\n          description: The plans\n"));
}
