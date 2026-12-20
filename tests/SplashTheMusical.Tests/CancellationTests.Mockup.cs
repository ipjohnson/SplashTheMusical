using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddMockup(List<(IDiagramModule Module, string Source)> sources) =>
		sources.Add((Mockup.Module, "mockup\nbody:\n  - .card: Draft the plan\n"));
}
