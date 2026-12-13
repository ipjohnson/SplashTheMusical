using SplashTheMusical.Diagrams.Class;

namespace SplashTheMusical.Tests.Diagrams;

public class ClassParserTests
{
	[VerifyTest]
	public void ReadsTheStatementsAfterAMultilineAccessibilityDescription()
	{
		var document = (ClassDocument)Mermaid.Default.Parse("classDiagram\n  accDescr {\n  My description\n  }\n  note \"x\"\n  class A\n");

		document.AccessibilityDescription.Should().Be("My description");
		document.Statements.Should().HaveCount(2);
		(document.Statements[0] is ClassNote { Text: "x" }).Should().BeTrue();
		(document.Statements[1] is ClassDefinition { Name: "A" }).Should().BeTrue();
	}

	[VerifyTest]
	public void RefusesAStatementOnTheLineThatEndsAMultilineAccessibilityDescription() =>
		Mermaid.Default.TryParse("classDiagram\n  accDescr {\n  a\n  } class A\n", out _, out _).Should().BeFalse($"the grammar needs a NEWLINE after the description");
}
