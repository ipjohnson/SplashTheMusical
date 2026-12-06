namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>A C4 relation whose own line runs through its text.</summary>
	public const string C4 = "C4Context\n  Person(a, \"Customer\")\n  System(b, \"Banking System\")\n  Person(c, \"Clerk\")\n  Rel(b, a, \"Sends statements to the customer\")\n  Rel(c, b, \"Uses\", \"HTTPS\")\n  Rel(a, c, \"Calls\")\n";

	static partial void AddC4(List<(string Name, string Source)> cases) => cases.Add(("c4", C4));
}
