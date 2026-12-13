using SplashTheMusical.Conformance.Fuzzing;

namespace SplashTheMusical.Conformance;

public class MinimizerTests
{
	[VerifyTest]
	public void RemovesEveryLineAndTokenTheTestDoesNotNeed()
	{
		const string Source = "flowchart LR\n  A-->B\n  B-->C\n  C[needle]-->D\n  D-->E\n  E-->F\n";

		var minimized = Minimizer.Minimize(Source, s => s.Contains("flowchart", StringComparison.Ordinal) && s.Contains("needle", StringComparison.Ordinal), 1000, out var tests);

		minimized.Should().Be("flowchartneedle");
		tests.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void StopsAfterItsTests()
	{
		var calls = 0;

		var minimized = Minimizer.Minimize("a\nb\nc\nd\ne\nf\n", s =>
		{
			calls++;
			return true;
		}, 3, out var tests);

		calls.Should().Be(3);
		tests.Should().Be(3);
		minimized.Length.Should().BeLessThan(12);
	}

	[VerifyTest]
	public void LeavesASourceItCannotShrink()
	{
		var minimized = Minimizer.Minimize("A-->B", s => s == "A-->B", 100, out _);

		minimized.Should().Be("A-->B");
	}
}
