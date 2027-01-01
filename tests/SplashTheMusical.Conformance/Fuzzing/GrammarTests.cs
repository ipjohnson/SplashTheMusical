using SplashTheMusical.Conformance.Fuzzing;

namespace SplashTheMusical.Conformance;

public class GrammarTests
{
	[VerifyTest]
	public void SamplesTextAPatternMatches()
	{
		static string Sample(string pattern, bool jison, int index) => PatternSampler.Parse(pattern, jison).Sample(FuzzRandom.For(11, index));

		for (var i = 0; i < 20; i++)
		{
			var call = Sample("\"call\"[\\s]+", true, i);
			call.Should().StartWith("call");
			call.Length.Should().BeGreaterThan(4);
			call[4..].All(char.IsWhiteSpace).Should().BeTrue();
			Sample("[0-9]+", false, i).All(char.IsAsciiDigit).Should().BeTrue();
			Sample("[^\"\\s]+", false, i).Any(c => c == '"' || char.IsWhiteSpace(c)).Should().BeFalse();
			Sample("(?!x)a{2}\\u0041$", false, i).Should().Be("aaA");
			(Sample("(?:ab|cd)", false, i) is "ab" or "cd").Should().BeTrue();
			Sample("\\s*\"{\"[^}]*\\}", true, i).Trim()[0].Should().Be('{');
		}
	}

	[VerifyTest]
	public void EmitsSentencesOfAJisonGrammarWithTheTextOfTheStatesAroundATokenThatNeedsThem()
	{
		const string Text = """
			%lex
			%x string
			%%
			<*>["]                 this.pushState("string");
			<string>[^"]+          return 'STR';
			<string>["]            this.popState();
			"graph"                { if (true) { this.begin("x"); } return 'GRAPH'; }
			\s+                    /* skip */
			"-->"                  return 'ARROW';
			[a-z]+                 return 'ID';
			<<EOF>>                return 'EOF';
			/lex
			%start start
			%%
			start : GRAPH stmts EOF ;
			stmts
				: /* empty */
				| stmts stmt { $$ = "}"; }
				;
			stmt : ID ARROW ID | ID STR | ID '&' ID ;
			%%
			""";
		var grammar = JisonGrammar.Read(Text);

		var sentences = Enumerable.Range(0, 100).Select(i => grammar.Sentence(FuzzRandom.For(3, i))).ToList();

		sentences.All(s => s.StartsWith("graph", StringComparison.Ordinal)).Should().BeTrue();
		sentences.All(s => s.Count(c => c == '"') % 2 == 0).Should().BeTrue();
		sentences.Any(s => s.Contains(" --> ", StringComparison.Ordinal)).Should().BeTrue();
		sentences.Any(s => s.Contains(" & ", StringComparison.Ordinal)).Should().BeTrue();
		sentences.Any(s => s.Contains('"', StringComparison.Ordinal)).Should().BeTrue();
	}

	[VerifyTest]
	public void EmitsSentencesOfALangiumGrammarAndTheGrammarsItImports()
	{
		var folder = Directory.CreateTempSubdirectory("stm-langium-").FullName;
		try
		{
			Directory.CreateDirectory(Path.Combine(folder, "common"));
			File.WriteAllText(Path.Combine(folder, "main.langium"), """
				grammar Main
				import "./common/common";

				// A comment
				entry Main:
					NEWLINE* "main" NEWLINE* (items+=Item)* {infer Main};
				Item: name=ID ':' value=Number NEWLINE;
				""");
			File.WriteAllText(Path.Combine(folder, "common", "common.langium"), """
				terminal ID: /[a-z]+/;
				terminal Number returns number: INT;
				terminal INT returns number: /[1-9][0-9]*/;
				terminal NEWLINE: /\r?\n/;
				hidden terminal WS: /[\t ]+/;
				""");
			var grammar = LangiumGrammar.Read(Path.Combine(folder, "main.langium"));

			var sentences = Enumerable.Range(0, 50).Select(i => grammar.Sentence(FuzzRandom.For(5, i))).ToList();

			sentences.All(s => s.Trim().StartsWith("main", StringComparison.Ordinal)).Should().BeTrue();
			sentences.Any(s => s.Contains(" : ", StringComparison.Ordinal)).Should().BeTrue();
			var item = sentences.SelectMany(s => s.Split('\n')).First(l => l.Contains(':', StringComparison.Ordinal)).Trim().Split(' ');
			item[0].All(char.IsAsciiLetterLower).Should().BeTrue();
			item[2].All(char.IsAsciiDigit).Should().BeTrue();
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}

	/// <summary>With <see cref="FuzzRunTests.MermaidVariable"/> set, STM must accept some sentences of each fuzzed type's grammar.</summary>
	[VerifyTest]
	public void EmitsSentencesStmAcceptsFromEachUpstreamGrammarWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(FuzzRunTests.MermaidVariable) is not { Length: > 0 } checkout)
		{
			return;
		}

		var stm = new Mermaid(new MermaidOptions { Look = StmFactsProvider.OracleLook, Limits = ResourceLimits.Default });
		foreach (var type in FuzzTypes.Folders(CorpusCheck.CorpusRoot))
		{
			if (FuzzTypes.GrammarPath(CorpusCheck.RepositoryRoot, type) is not { } path)
			{
				continue;
			}

			var grammar = FuzzTypes.ReadGrammar(checkout, path);
			var accepted = Enumerable.Range(0, 300).Count(i => stm.TryParse(grammar.Sentence(FuzzRandom.For(1, i)), out _, out _));
			Console.WriteLine($"{type}: STM accepts {accepted} of 300 sentences");

			accepted.Should().BeGreaterThan(0);
		}
	}

	[VerifyTest]
	public void FindsTheGrammarOfEachFuzzedTypeInItsParserSources()
	{
		var root = CorpusCheck.RepositoryRoot;

		FuzzTypes.GrammarPath(root, "flowchart").Should().Be("packages/mermaid/src/diagrams/flowchart/parser/flow.jison");
		FuzzTypes.GrammarPath(root, "info").Should().Be("packages/parser/src/language/info/info.langium");
		FuzzTypes.GrammarPath(root, "gantt").Should().Be("packages/mermaid/src/diagrams/gantt/parser/gantt.jison");
		FuzzTypes.GrammarPath(root, "packet").Should().Be("packages/parser/src/language/packet/packet.langium");
		FuzzTypes.GrammarPath(root, "git").Should().Be("packages/parser/src/language/gitGraph/gitGraph.langium");
		FuzzTypes.GrammarPath(root, "journey").Should().Be("packages/mermaid/src/diagrams/user-journey/parser/journey.jison");
		FuzzTypes.GrammarPath(root, "timeline").Should().Be("packages/mermaid/src/diagrams/timeline/parser/timeline.jison");
		FuzzTypes.GrammarPath(root, "zenuml").Should().BeNull();
	}
}
