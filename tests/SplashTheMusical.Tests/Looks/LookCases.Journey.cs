namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>Two sections with a title, a task before the first section, a shared task, every face and a long legend name.</summary>
	public const string Journey =
		"journey\n  title My working day\n  Wake up: 4: Me\n  section Go to work\n    Make tea: 5: Me\n    Go upstairs: 3: Me\n"
		+ "    Do work: 1: Me, Cat, The neighbour's very talkative parrot\n  section Go home\n    Go downstairs: 5: Me\n";

	static partial void AddJourney(List<(string Name, string Source)> cases) => cases.Add(("journey", Journey));
}
