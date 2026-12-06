namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>Two lanes with a labelled edge across them and a node outside every lane.</summary>
	public const string Swimlane = "swimlane-beta TB\n  subgraph Sales\n    A[Order] --> B{Approved?}\n  end\n  subgraph Ops\n    C[Ship]\n  end\n  B -- yes --> C\n  C --> D[Invoice]\n";

	static partial void AddSwimlane(List<(string Name, string Source)> cases) => cases.Add(("swimlane", Swimlane));
}
