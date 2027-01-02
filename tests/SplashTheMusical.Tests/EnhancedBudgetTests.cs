using SplashTheMusical.Benchmarks;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests;

/// <summary>The cases and the limits that tests/SplashTheMusical.Benchmarks.Tests measures in a Release build.</summary>
public class EnhancedBudgetTests
{
	[VerifyTest]
	public void EachCaseOfAnEnhancedTypeHasALimit() =>
		EnhancedBudget.Limits().Keys.Order(StringComparer.Ordinal).Should().Equal(EnhancedBudget.Cases().Select(c => c.Id).Order(StringComparer.Ordinal));

	[VerifyTest]
	public void EachEnhancedTypeHasCases() =>
		EnhancedBudget.Cases().Select(c => Mermaid.Default.Parse(c.Source).DiagramType).Distinct().Order(StringComparer.Ordinal).Should().Equal(EnhancedBudget.Types.Order(StringComparer.Ordinal));

	[VerifyTest]
	public void TheTypesWithAViewAreEnhancedTypes() =>
		EnhancedBudget.ByView.Except(EnhancedDiagrams.Types).Should().BeEmpty();

	[VerifyTest]
	[Row("gantt-small\t1000")]
	[Row("gantt-small\tmany\t2")]
	[Row("gantt-small\t1000\t2\ngantt-small\t1000\t2")]
	public void ALimitThatCannotBeReadThrows(string lines) =>
		Throws<FormatException>(() => EnhancedBudget.Read(lines.Split('\n')));

	[VerifyTest]
	public void AWrittenLimitReadsBack()
	{
		var limit = new EnhancedLimit("gantt-small", 123456, 1.25);

		EnhancedBudget.Read(["# a comment", "", EnhancedBudget.Line(limit)])["gantt-small"].Should().Be(limit);
	}
}
