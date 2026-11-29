namespace SplashTheMusical.Conformance;

/// <summary>The targets of the rollout steps of <c>docs/layered-layout/design.md</c> on the engine's entries.</summary>
public class ElkEngineEntriesTests
{
	private static readonly string[] FiveTypes = ["flowchart", "state", "class", "er", "requirement"];

	private static List<ElkStageOutcome> Scored(int entry) =>
		[.. ElkStageComparerTests.Outcomes.Value.Where(o => o.Entry == ElkEngineEntries.Entries[entry] && o.Passed is not null)];

	private static double Share(IReadOnlyCollection<ElkStageOutcome> outcomes) =>
		outcomes.Count == 0 ? 0 : (double)outcomes.Count(o => o.Passed == true) / outcomes.Count;

	private static string Failures(IEnumerable<ElkStageOutcome> outcomes) =>
		string.Join('\n', outcomes.Where(o => o.Passed == false).Select(o => o.Case));

	[Test]
	public void ComponentsReachStepThreesTarget()
	{
		var scored = Scored(0);
		Verify(() => scored.Count == 378);
		Verify(Share(scored) >= 0.98, $"{Share(scored):P1}\n{Failures(scored)}");
	}

	[Test]
	public void GraphsWithoutEdgesReachStepThreesTarget()
	{
		var scored = Scored(1);
		Verify(() => scored.Count == 639);
		Verify(Share(scored) >= 0.95, $"{Share(scored):P1}\n{Failures(scored)}");
		foreach (var type in FiveTypes)
		{
			var part = scored.Where(o => o.Type == type).ToList();
			Verify(Share(part) >= 0.90, $"{type}: {Share(part):P1}\n{Failures(part)}");
		}
	}
}
