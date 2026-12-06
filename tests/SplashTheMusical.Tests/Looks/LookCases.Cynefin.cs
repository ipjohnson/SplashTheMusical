namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>A title, items in every domain, confusion's items past the third, and labelled transitions.</summary>
	public const string Cynefin =
		"cynefin-beta\n  title Incident response\n  complex\n    \"Run experiments\"\n  complicated\n    \"Ask the experts\"\n    \"Profile the service\"\n"
		+ "  clear\n    \"Follow the runbook\"\n  chaotic\n    \"Stop the bleeding\"\n  confusion\n    \"Triage\"\n    \"Gather facts\"\n    \"Assign an owner\"\n    \"Wait\"\n"
		+ "  chaotic --> complex : \"Stabilised\"\n  complex --> complicated : \"Pattern found\"\n  complicated --> clear\n";

	static partial void AddCynefin(List<(string Name, string Source)> cases) => cases.Add(("cynefin", Cynefin));
}
