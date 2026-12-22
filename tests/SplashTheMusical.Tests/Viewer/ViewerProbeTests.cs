using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;

namespace SplashTheMusical.Tests.Viewer;

/// <summary>
/// <see cref="ViewerProbe"/>, whose lines <c>tools/packages/transpiled-svg.sh</c> holds the viewer kernel of the npm and
/// pub packages to, from the file <see cref="WritesTheFileWhenAsked"/> writes.
/// </summary>
public class ViewerProbeTests
{
	/// <summary>The folder <see cref="WritesTheFileWhenAsked"/> writes <c>dotnet-viewer.txt</c> to, as AppProbeTests writes its files.</summary>
	private const string FolderVariable = "STM_APP_PROBE_DIR";

	[VerifyTest]
	[AllowNoChecks]
	public void WritesTheFileWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(FolderVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		var path = Path.GetFullPath(folder, Repository.Root());
		Directory.CreateDirectory(path);
		File.WriteAllText(Path.Combine(path, "dotnet-viewer.txt"), string.Join('\n', ViewerProbe.Lines(ViewerProbe.Script())) + "\n");
	}

	[VerifyTest]
	public void EveryCaseOfTheScriptGivesALine()
	{
		var script = ViewerProbe.Script();
		var cases = 0;
		foreach (var line in script.Split('\n'))
		{
			if (line.Length > 0 && !line.StartsWith('#'))
			{
				cases++;
			}
		}

		ViewerProbe.Lines(script).Count.Should().Be(cases);
	}

	[VerifyTest]
	public void AZoomOfTheProbeKeepsThePointUnderThePointer()
	{
		var line = ViewerProbe.Lines("camera; viewport 800 600; fit 20; point 250 130; zoom 1.5 250 130; zoom 0.5 250 130; point 250 130")[0];

		var parts = line.Split(" | ");
		parts[2].Should().Be(parts[5]);
	}

	[VerifyTest]
	public void TheProbePrintsThePlayersStateAfterEachSegment()
	{
		var lines = ViewerProbe.Lines("player 6 0 0 0 0 0,3,6; new 0 0 -; play 0; tick 4; next 4; prev 4; prev 4");

		LineAssert.Equal(lines, ["player 6 0 0 0 0 0,3,6 | 6 1 0 1 0 | 0 0 1 0 1 | 4 1 1 1 1 | 1 6 1 0 1 0 | 1 3 0 0 0 1 | 0 3 0 0 0 1"]);
	}

	[VerifyTest]
	public void TheScriptClassifiesEachSourceOfTheClassifierTests()
	{
		var script = ViewerProbe.Script();
		var problems = new List<string>();
		string[] sources = [SourceClassifierTests.Flowchart, SourceClassifierTests.Mockup, SourceClassifierTests.FrontMatter, SourceClassifierTests.Fallback, .. SourceClassifierTests.TypeSources.Values];
		foreach (var source in sources)
		{
			if (!script.Contains(ViewerProbe.Escape(source) + "\n", StringComparison.Ordinal))
			{
				problems.Add($"viewer.txt has no line {ViewerProbe.Escape(source)}");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void AClassifyCasePrintsEachSpanAndReadsItsEscapes()
	{
		var lines = ViewerProbe.Lines("classify graph TD; A-->B\\n%% x\\\\y\tz");

		LineAssert.Equal(lines, ["classify graph TD; A-->B\\n%% x\\\\y\tz | 0 5 diagram-type, 6 2 keyword, 8 1 punctuation, 10 1 id, 11 3 operator, 14 1 id, 16 8 comment"]);
		ViewerProbe.Unescape("a\\nb\\\\c\\td\\re").Should().Be("a\nb\\c\td\re");
		Throws<FormatException>(() => ViewerProbe.Unescape("a\\qb"));
	}

	[VerifyTest]
	public void AnUnknownSegmentIsRefused()
	{
		Throws<FormatException>(() => ViewerProbe.Lines("camera; spin 1"));
		Throws<FormatException>(() => ViewerProbe.Lines("orbit"));
	}
}
