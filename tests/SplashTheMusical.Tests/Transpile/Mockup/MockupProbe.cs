// Mockup is experimental. swim compiles the unit without the project's NoWarn.
#pragma warning disable STM0001

namespace SplashTheMusical.Tests.Transpile.Mockup;

/// <summary>
/// Renders a mockup's source through <see cref="SplashTheMusical.Mockup.Default"/> as one line of text, so that
/// InauguralSwim's TypeScript of the mockup type can be held to .NET's lines. <c>MockupProbeTests</c> writes .NET's line
/// of each case of corpus/mockup and each of its states to Transpile/mockup-probe.txt, and tools/swim/mockup/main.ts
/// renders the same cases and states through the TypeScript of this file. The probe calls only the public API and keeps
/// to InauguralSwim's subset: no LINQ, no file and no console.
/// </summary>
internal static class MockupProbe
{
	/// <summary>
	/// The line of a case: its name, a tab, the state or nothing for the render of every state, a tab, and the SVG with
	/// each line feed written as <c>\n</c>.
	/// </summary>
	public static string Line(string name, string source, string? state)
	{
		var options = state is null ? null : new RenderOptions { State = state };
		var svg = SplashTheMusical.Mockup.Default.RenderSvg(source, options);
		return name + "\t" + (state ?? "") + "\t" + svg.Replace("\n", "\\n");
	}
}
