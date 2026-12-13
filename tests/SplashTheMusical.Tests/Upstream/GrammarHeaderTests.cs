using SplashTheMusical.Upstream;

namespace SplashTheMusical.Tests.Upstream;

public class GrammarHeaderTests
{
	[VerifyTest]
	public void EveryParserSourceNamesItsUpstreamGrammar()
	{
		var repository = UpstreamFixture.Repository();
		var sources = GrammarHeaders.ParserSources(repository);
		sources.Should().NotBeEmpty();
		foreach (var source in sources)
		{
			var paths = GrammarHeaders.Read(File.ReadAllText(source));
			paths.Should().NotBeEmpty($"{source} starts with a \"{GrammarHeaders.Prefix}<path>\" line per upstream file it implements");
			foreach (var p in paths)
			{
				p.Should().StartWith("packages/", "the path is relative to the root of mermaid-js/mermaid");
			}
		}
	}

	[VerifyTest]
	public void TheHeaderIsTheLeadingRunOfGrammarLines() =>
		GrammarHeaders
			.Read("// Upstream grammar: a.jison\n// Upstream grammar:  b.langium \nusing System;\n// Upstream grammar: c.jison\n")
			.Should()
			.Equal(["a.jison", "b.langium"]);

	[VerifyTest]
	public void TheMapNamesTheParserOfEachGrammar() =>
		GrammarHeaders
			.Map(UpstreamFixture.Repository())["packages/parser/src/language/info/info.langium"]
			.Should()
			.Equal(["src/SplashTheMusical/Diagrams/Info/InfoParser.cs"]);
}
