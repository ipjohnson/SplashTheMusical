using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Mockups;
using SplashTheMusical.Tests.Transpile.Mockup;

namespace SplashTheMusical.Tests.Transpile;

/// <summary>
/// <see cref="MockupProbe"/> against Transpile/mockup-probe.txt, the lines InauguralSwim's TypeScript of the mockup type
/// is held to by tools/swim/mockup.sh. The file has a line of each case of corpus/mockup, in the ordinal order of the
/// file names, and after it a line of each of the case's states. <c>STM_WRITE_PROBE=1</c> rewrites the file.
/// </summary>
public class MockupProbeTests
{
	private const string WriteVariable = "STM_WRITE_PROBE";

	[VerifyTest]
	public void TheProbesLinesAreTheCommittedLines()
	{
		var path = Path.Combine(Repository.Root(), "tests", "SplashTheMusical.Tests", "Transpile", "mockup-probe.txt");
		var lines = Lines();
		if (Environment.GetEnvironmentVariable(WriteVariable) is { Length: > 0 })
		{
			File.WriteAllText(path, string.Join('\n', lines) + "\n");
		}

		var committed = File.Exists(path) ? File.ReadAllText(path).ReplaceLineEndings("\n").TrimEnd('\n').Split('\n') : [];
		LineAssert.Equal(lines, committed, $"the probe's lines changed. Run mise run probe to rewrite {path} and commit it");
	}

	[VerifyTest]
	public void EachStateOfACaseHasALine()
	{
		var lines = Lines();

		lines.Should().Contain(line => line.StartsWith("states\t\t", StringComparison.Ordinal));
		lines.Should().Contain(line => line.StartsWith("states\tIn Review\t", StringComparison.Ordinal));
	}

	/// <summary>The probe's line of each case of corpus/mockup and of each of its states.</summary>
	private static List<string> Lines()
	{
		var folder = Path.Combine(Repository.Root(), "corpus", "mockup");
		var files = Directory.GetFiles(folder, "*.mockup");
		Array.Sort(files, StringComparer.Ordinal);
		var lines = new List<string>();
		foreach (var file in files)
		{
			var name = Path.GetFileNameWithoutExtension(file);
			var source = File.ReadAllText(file);
			lines.Add(MockupProbe.Line(name, source, null));
			var document = (MockupDocument)SplashTheMusical.Mockup.Default.Parse(source);
			foreach (var state in document.States)
			{
				lines.Add(MockupProbe.Line(name, source, state.Name));
			}
		}

		return lines;
	}
}
