using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Tests.Transpile.App;

namespace SplashTheMusical.Tests.Transpile;

/// <summary>
/// <see cref="AppProbe"/>, whose lines InauguralSwim's TypeScript and Dart of the core project are held to. InauguralSwim's
/// job <c>stm</c> runs the probe in .NET, in node and in Dart on the same checkout and compares the lines.
/// <c>tools/packages/transpiled-svg.sh</c> holds STM's npm and pub packages to the same lines, from the files
/// <see cref="WritesTheFilesWhenAsked"/> writes.
/// </summary>
public class AppProbeTests
{
	/// <summary>The folder <see cref="WritesTheFilesWhenAsked"/> writes <c>sources.txt</c> and <c>dotnet.txt</c> to.</summary>
	private const string FolderVariable = "STM_APP_PROBE_DIR";

	/// <summary>
	/// Writes each of <see cref="AppProbe.Sources"/> as a line of <c>sources.txt</c>, with each backslash written as
	/// <c>\\</c> and each line feed as <c>\n</c>. <c>dotnet.txt</c> holds <see cref="AppProbe.Lines"/>, and
	/// <c>dotnet-attributes.txt</c> the same SVGs in <see cref="SvgOutput.Attributes"/>.
	/// </summary>
	[VerifyTest]
	[AllowNoChecks]
	public void WritesTheFilesWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(FolderVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		var path = Path.GetFullPath(folder, Repository.Root());
		Directory.CreateDirectory(path);
		var sources = new List<string>();
		foreach (var source in AppProbe.Sources())
		{
			sources.Add(source.Replace("\\", "\\\\").Replace("\n", "\\n"));
		}

		File.WriteAllText(Path.Combine(path, "sources.txt"), string.Join('\n', sources) + "\n");
		File.WriteAllText(Path.Combine(path, "dotnet.txt"), string.Join('\n', AppProbe.Lines()) + "\n");
		var options = new RenderOptions { Output = SvgOutput.Attributes };
		var attributes = new List<string>();
		foreach (var source in AppProbe.Sources())
		{
			attributes.Add(Mermaid.Default.RenderSvg(source, options).Replace("\n", "\\n"));
		}

		File.WriteAllText(Path.Combine(path, "dotnet-attributes.txt"), string.Join('\n', attributes) + "\n");
	}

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
