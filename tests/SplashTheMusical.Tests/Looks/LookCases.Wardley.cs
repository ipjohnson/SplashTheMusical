namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>
	/// A Wardley map with a title, custom stages, every sourcing, inertia, a pipeline, every link form, a trend, an
	/// annotations box, a note and both forces.
	/// </summary>
	public const string Wardley =
		"wardley-beta\ntitle Tea shop\nevolution Genesis@0.2 -> Custom@0.5 -> Product@0.8 -> Commodity@1.0\n"
		+ "anchor Business [0.95, 0.63]\ncomponent Cup of Tea [0.79, 0.61] label [-70, 4]\ncomponent Tea [0.63, 0.81] (buy)\n"
		+ "component Hot Water [0.52, 0.80] (build) (inertia)\ncomponent Kettle [0.43, 0.35] (outsource)\ncomponent Power [0.10, 0.70] (market)\n"
		+ "component Cups [0.30, 0.55]\npipeline Cups {\n  component Paper [0.25]\n  component Ceramic [0.60]\n}\n"
		+ "Business -> Cup of Tea\nCup of Tea -.-> Tea; dashed\nCup of Tea +'pours'> Hot Water\nHot Water +<> Kettle\nKettle +< Power\nCup of Tea -> Cups\n"
		+ "evolve Kettle 0.62\nannotations [0.05, 0.95]\nannotation 1,[0.48, 0.70] \"Standardise\"\nannotation 2,[0.20, 0.40] \"Outsource power\"\n"
		+ "note \"Kettles evolve faster\" [0.30, 0.49]\naccelerator \"Cloud\" [0.20, 0.15]\ndeaccelerator \"Habit\" [0.65, 0.15]\n";

	static partial void AddWardley(List<(string Name, string Source)> cases) => cases.Add(("wardley", Wardley));
}
