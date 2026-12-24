using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Data;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddData(List<(IDiagramModule Module, string Source)> sources) =>
		sources.Add((DataModule.Instance, "json\n{\"plan\": {\"steps\": [1, 2]}}\n"));
}
