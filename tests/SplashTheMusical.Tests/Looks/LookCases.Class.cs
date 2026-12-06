namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	public const string Class = "classDiagram\n  Order \"1\" --> \"*\" Line : holds\n  Order --> Order : replaces\n  Line --> Product : names\n";

	static partial void AddClass(List<(string Name, string Source)> cases) => cases.Add(("class", Class));
}
