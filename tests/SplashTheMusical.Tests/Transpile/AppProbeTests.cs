using SplashTheMusical.Conformance;
using SplashTheMusical.Tests.Transpile.App;

namespace SplashTheMusical.Tests.Transpile;

/// <summary>
/// <see cref="AppProbe"/>, whose lines InauguralSwim's TypeScript and Dart of the core project are held to. InauguralSwim's
/// job <c>stm</c> runs the probe in .NET, in node and in Dart on the same checkout and compares the lines.
/// </summary>
public class AppProbeTests
{
	[VerifyTest]
	public void EverySourceGivesAnSvgOnOneLine()
	{
		var lines = AppProbe.Lines();

		lines.Count.Should().Be(AppProbe.Sources().Count);
		var bad = new List<string>();
		foreach (var line in lines)
		{
			if (!line.StartsWith("<svg ", StringComparison.Ordinal) || !line.EndsWith("</svg>", StringComparison.Ordinal) || line.Contains('\n'))
			{
				bad.Add(line.Length > 80 ? line[..80] : line);
			}
		}

		bad.Should().BeEmpty($"{string.Join('\n', bad)}");
	}

	[VerifyTest]
	public void TheProbeRendersTheTypesInauguralSwimIsHeldTo()
	{
		var lines = AppProbe.Lines();
		string[] types = ["flowchart-v2", "sequence", "pie", "classDiagram", "stateDiagram", "gantt"];

		var missing = new List<string>();
		foreach (var type in types)
		{
			if (!lines.Exists(line => line.Contains($"aria-roledescription=\"{type}\"", StringComparison.Ordinal)))
			{
				missing.Add(type);
			}
		}

		missing.Should().BeEmpty($"{string.Join('\n', missing)}");
	}

	[VerifyTest]
	public void TwoRunsGiveTheSameLines()
	{
		LineAssert.Equal(AppProbe.Lines(), AppProbe.Lines());
	}
}
