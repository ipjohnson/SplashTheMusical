namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>Rules with every expression the EBNF notation draws: a choice, an optional, both repetitions, a special sequence and an exception.</summary>
	public const string Railroad =
		"railroad-ebnf-beta\n  title Numbers\n  number = [ \"-\" ] , digit , { digit } , [ \".\" , digit , { digit } ] ;\n"
		+ "  digit = \"0\" | \"1\" | \"2\" | \"3\" | \"4\" | \"5\" | \"6\" | \"7\" | \"8\" | \"9\" ;\n"
		+ "  word = ( letter | \"_\" ) , { letter | digit } - keyword ;\n  letter = ? any letter ? ;\n";

	static partial void AddRailroad(List<(string Name, string Source)> cases) => cases.Add(("railroad", Railroad));
}
