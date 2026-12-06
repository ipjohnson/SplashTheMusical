namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddRailroad(Dictionary<string, string> sources)
	{
		sources.Add("railroad", "railroad-beta\ntitle Numbers\nnumber = sequence(optional(terminal(\"-\")), oneOrMore(nonterminal(\"digit\"))) ;\n");
		sources.Add("railroadEbnf", "railroad-ebnf-beta\ntitle Numbers\nnumber = [ \"-\" ], digit+ ;\ndigit = \"0\" | \"1\" ;\n");
	}
}
