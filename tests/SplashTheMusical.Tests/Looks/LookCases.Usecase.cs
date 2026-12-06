namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>Two actors, a boundary of two use cases, a labelled association and an include.</summary>
	public const string Usecase =
		"usecase-beta\n  actor User\n  actor Admin@{ type: hollow }\n  systemBoundary shop[\"Shop\"]\n    Browse(\"Browse items\")\n    Pay(\"Pay\")\n  end\n"
		+ "  User --> Browse\n  User -- \"checks out\" --> Pay\n  Browse ..> : include Pay\n  Admin --> Pay\n";

	static partial void AddUsecase(List<(string Name, string Source)> cases) => cases.Add(("usecase", Usecase));
}
