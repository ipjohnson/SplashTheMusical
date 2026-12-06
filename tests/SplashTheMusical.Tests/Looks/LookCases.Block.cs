namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	public const string Block = "block-beta\n  columns 3\n  A space B\n  space space space\n  C space D\n  A -- \"to B\" --> B\n  A -- \"down\" --> C\n  C -- \"across to B\" --> B\n";

	static partial void AddBlock(List<(string Name, string Source)> cases) => cases.Add(("block", Block));
}
