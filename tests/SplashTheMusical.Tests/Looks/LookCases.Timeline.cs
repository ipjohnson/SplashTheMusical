namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>A timeline with a title, two sections, wrapped period and event text, and stacked events.</summary>
	public const string Timeline =
		"timeline\n  title Product history\n  section Early days\n    2019 : First release : Plugin system for third party extensions\n    2020 : Cloud sync\n"
		+ "  section Growth\n    2021 : Mobile apps\n         : Offline mode\n    2022 a year of many changes : Teams\n";

	static partial void AddTimeline(List<(string Name, string Source)> cases) => cases.Add(("timeline", Timeline));
}
