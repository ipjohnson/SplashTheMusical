using SplashTheMusical.Diagrams;
using SplashTheMusical.Mockups;

namespace SplashTheMusical.Tests.Parsing;

/// <summary>The place and the length of the token each diagram parser refuses.</summary>
public class DiagnosticLengthTests
{
	[VerifyTest]
	[Row("agentflow-beta\n  flow f\n    a --> --> b\n  end\n", 3, 11, 3)]
	[Row("architecture-beta\n  service Backend(server)[B]\n  service service\n", 2, 11, 1)]
	[Row("block\n  A --> --> B\n", 2, 9, 3)]
	[Row("C4Context\n  Person(a, \"A\")\n  Boundary Boundary\n", 3, 11, 1)]
	[Row("classDiagram\n  class A {\n  }\n  }}}\n", 4, 3, 1)]
	[Row("cynefin-beta\n  complex\n  °\n", 3, 3, 1)]
	[Row("erDiagram\n  A ||--o{ B : r\n  A ||--o{ : r\n", 3, 12, 1)]
	[Row("eventmodeling\n  title a\n", 2, 3, 5)]
	[Row("eventmodeling\ntf 01 ui A\ntf 02 cmd B\nrf 01 evt C\n", 4, 4, 2)]
	[Row("flowchart TD\n  A --> B Ccc\n", 2, 11, 3)]
	[Row("gantt\n  title A\n  section S\n  : a, 1d\n", 4, 4, 6)]
	[Row("gitGraph\n  commit\n  commit oops\n", 3, 10, 4)]
	[Row("info\n  showInfo extra\n", 2, 12, 5)]
	[Row("ishikawa\n  R\n  ishikawa x\n", 3, 3, 8)]
	[Row("journey\n  title A\n  section S\n  Go: 5: Me\n  : 5\n", 5, 4, 2)]
	[Row("kanban\n  a\n    b@{ label: x } extra\n", 3, 19, 1)]
	[Row("mindmap\n  root\n  second\n", 3, 3, 6)]
	[Row("packet-beta\n  0-10: \"A\"\n  bits bits\n", 3, 3, 4)]
	[Row("pie\n  \"a\": 1.25.\n", 2, 11, 2)]
	[Row("pie\n  title A\n  showData\n", 3, 3, 8)]
	[Row("---\ntitle: A\n---\npie\n  title A\n  showData\n", 6, 3, 8)]
	[Row("---\ntitle: A\n---\nsequenceDiagram\n  end end\n", 5, 3, 3)]
	[Row("quadrantChart\n  x-axis a --> b\n  point A: [0.5]\n", 3, 16, 1)]
	[Row("radar-beta\n  axis my-axis my-axis2\n", 2, 16, 8)]
	[Row("railroad-beta\n  r = terminal(x)\n", 2, 16, 1)]
	[Row("requirementDiagram\n  requirement r {\n  id: 1\n  bogus: x\n  }\n", 4, 3, 5)]
	[Row("sankey\na,b,1\na,b,c,d\n", 3, 6, 1)]
	[Row("sequenceDiagram\n  Alice ->> Bob: hi\n  end end\n", 3, 3, 3)]
	[Row("stateDiagram-v2\n  A --> B\n  A --> --> B\n", 3, 9, 3)]
	[Row("timeline\n  2020 : a\n  : b : c\n  : : d\n", 4, 3, 1)]
	[Row("treemap-beta\n  \"A\": x\n", 2, 8, 1)]
	[Row("treeView-beta\n  a icon(x y)\n", 2, 5, 1)]
	[Row("treeView-beta\n│\n├── a\n├── b icon(\n", 4, 7, 1)]
	[Row("usecase-beta\n  actor A\n  actor actor\n", 3, 9, 5)]
	[Row("venn-beta\n  set A\n  union union\n", 3, 9, 5)]
	[Row("wardley-beta\n  title A\n  component component\n", 3, 13, 9)]
	[Row("xychart\n  title A\n  line line\n", 3, 8, 4)]
	[Row("zenuml\n  A->\"\": x\n", 2, 6, 2)]
	public void ARefusedTokenIsAnErrorOverTheToken(string source, int line, int column, int length)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();
		var error = diagnostics.Should().ContainSingle().Which;
		(error.Line, error.Column, error.Length).Should().Be((line, column, length), error.Message);
	}

	[VerifyTest]
	[Row("mockup\nbody:\n  - widget.card: Text\n", 3, 5, 6)]
	[Row("mockup\nbody:\n  - div#a.1x: Text\n", 3, 10, 3)]
	[Row("mockup\nbody:\n  - input: { type: dial }\n", 3, 20, 4)]
	[Row("mockup\nbody:\n  - p: { text: A, colour: red }\n", 3, 19, 6)]
	[Row("mockup\nbody:\n  - p: A\nstyle: |\n  p { colr: red }\n", 5, 7, 9)]
	[Row("mockup\nbody:\n  - p: A\nstyle: |\n  p >> q { color: red }\n", 5, 3, 6)]
	public void ARefusedMockupTokenIsAnErrorOverTheToken(string source, int line, int column, int length)
	{
		Mockup.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();
		var error = diagnostics.Should().ContainSingle().Which;
		(error.Line, error.Column, error.Length).Should().Be((line, column, length), error.Message);
	}

	[VerifyTest]
	[Row("Lexer error on line 2, column 11: unexpected character: ->5<- at offset: 14, skipped 2 characters.", 14, 2)]
	[Row("Lexer error at offset: 3, skipped 1 characters.\nLexer error at offset: 9, skipped 4 characters.", 3, 1)]
	public void ALexerErrorNamesTheCharactersItSkipped(string message, int offset, int length)
	{
		LangiumError.Skipped(message).Should().Be((offset, length));
	}

	[VerifyTest]
	[Row(null)]
	[Row("Parse error on line 2, column 1: Expecting token of type 'EOF' but found `showData`.")]
	[Row("Lexer error at offset: x, skipped 2 characters.")]
	[Row("Lexer error at offset: 3, skipped characters.")]
	public void AMessageWithoutALexerErrorNamesNoCharacters(string? message)
	{
		LangiumError.Skipped(message).Should().BeNull();
	}

	[VerifyTest]
	public void AnErrorThatRefusesNothingIsAtTheBodysStart()
	{
		const string source = "%% a\n  pie\n";
		var diagnostics = new List<MermaidDiagnostic>();
		var context = new DiagramParseContext("pie", source.IndexOf("pie", StringComparison.Ordinal), ResourceLimits.Default, diagnostics);
		LangiumError.Add(context, "Parsing failed:", source, "pie\n", null, -1, 0);
		diagnostics.Should().Equal([new MermaidDiagnostic(DiagnosticSeverity.Error, "Parsing failed:", 2, 3)]);
	}
}
