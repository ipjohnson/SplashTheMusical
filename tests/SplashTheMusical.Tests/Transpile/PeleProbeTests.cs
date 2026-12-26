using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Tests.Transpile.Pele;

namespace SplashTheMusical.Tests.Transpile;

/// <summary>
/// The lines of <see cref="PeleProbe"/>, which <c>tools/swim/run.sh Pele</c> holds InauguralSwim's TypeScript, Dart and
/// Java of src/SplashTheMusical.Layout/Pele to. <c>mise run probe</c> rewrites the committed lines.
/// </summary>
public class PeleProbeTests
{
	private const string WriteVariable = "STM_WRITE_PROBE";

	[VerifyTest]
	public void TheProbesLinesAreTheCommittedLines()
	{
		var path = Path.Combine(Repository.Root(), "tests", "SplashTheMusical.Tests", "Transpile", "pele-probe.txt");
		var lines = PeleProbe.Lines();
		if (Environment.GetEnvironmentVariable(WriteVariable) is { Length: > 0 })
		{
			File.WriteAllText(path, string.Join('\n', lines) + "\n");
		}

		var committed = File.Exists(path) ? File.ReadAllText(path).ReplaceLineEndings("\n").TrimEnd('\n').Split('\n') : [];
		LineAssert.Equal(lines, committed, $"the probe's lines changed. Run with {WriteVariable}=1 to rewrite {path} and commit it");
	}

	[VerifyTest]
	public void TwoRunsGiveTheSameLines()
	{
		LineAssert.Equal(PeleProbe.Lines(), PeleProbe.Lines());
	}

	[VerifyTest]
	public void TheProbeTakesEveryPathItNames()
	{
		var lines = PeleProbe.Lines();

		lines.Should().NotBeEmpty();
		lines.Exists(line => line.StartsWith("pele stairs ", StringComparison.Ordinal)).Should().BeTrue();
		lines.Exists(line => line.Contains(" start ", StringComparison.Ordinal) && line.Contains(" end ", StringComparison.Ordinal)).Should().BeTrue();
		lines.Exists(line => line.StartsWith("pele levels-tb group", StringComparison.Ordinal)).Should().BeTrue();
	}
}
