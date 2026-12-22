using SplashTheMusical.Mockups;

namespace SplashTheMusical.Tests.Parsing;

/// <summary>The place and the length of the token each diagram parser refuses.</summary>
public class DiagnosticLengthTests
{
	[VerifyTest]
	[Row("flowchart TD\n  A --> B Ccc\n", 2, 11, 3)]
	[Row("agentflow-beta\n  flow f\n    a --> --> b\n  end\n", 3, 11, 3)]
	[Row("block\n  A --> --> B\n", 2, 9, 3)]
	[Row("C4Context\n  Person(a, \"A\")\n  Boundary Boundary\n", 3, 11, 1)]
	[Row("classDiagram\n  class A {\n  }\n  }}}\n", 4, 3, 1)]
	[Row("erDiagram\n  A ||--o{ B : r\n  A ||--o{ : r\n", 3, 12, 1)]
	[Row("gantt\n  title A\n  section S\n  : a, 1d\n", 4, 4, 6)]
	[Row("ishikawa\n  R\n  ishikawa x\n", 3, 3, 8)]
	[Row("journey\n  title A\n  section S\n  Go: 5: Me\n  : 5\n", 5, 4, 2)]
	[Row("kanban\n  a\n    b@{ label: x } extra\n", 3, 19, 1)]
	[Row("mindmap\n  root\n  second\n", 3, 3, 6)]
	[Row("quadrantChart\n  x-axis a --> b\n  point A: [0.5]\n", 3, 16, 1)]
	[Row("requirementDiagram\n  requirement r {\n  id: 1\n  bogus: x\n  }\n", 4, 3, 5)]
	[Row("sankey\na,b,1\na,b,c,d\n", 3, 6, 1)]
	[Row("sequenceDiagram\n  Alice ->> Bob: hi\n  end end\n", 3, 3, 3)]
	[Row("stateDiagram-v2\n  A --> B\n  A --> --> B\n", 3, 9, 3)]
	[Row("timeline\n  2020 : a\n  : b : c\n  : : d\n", 4, 3, 1)]
	[Row("usecase-beta\n  actor A\n  actor actor\n", 3, 9, 5)]
	[Row("venn-beta\n  set A\n  union union\n", 3, 9, 5)]
	[Row("xychart\n  title A\n  line line\n", 3, 8, 4)]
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
}
