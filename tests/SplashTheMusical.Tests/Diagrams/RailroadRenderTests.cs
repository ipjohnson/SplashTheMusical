using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Railroad;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The railroad layout and renderer: the dimensions of each expression, the lines <c>PathBuilder</c> writes, the
/// options from the theme and the config, the styles and both SVG outputs. The expected sizes are mermaid.js 12.3.0's
/// boxes of the corpus cases named.
/// </summary>
public class RailroadRenderTests
{
	private const string Expressions =
		"railroad-beta\nr = sequence(optional(terminal(\"a\")), oneOrMore(nonterminal(\"b\")), zeroOrMore(special(\"c\"))) ;\n";

	[VerifyTest]
	public void AChoiceStacksItsAlternativesAboutItsCentre()
	{
		// corpus/railroad/docs-railroad-001: the rule box 0, 10, 167.047 by 442, the canvas 187.047 by 490, and the
		// terminals at x 103.141, 45 apart, each 28.906 by 37.
		var layout = Layout("railroad-ebnf-beta\ntitle \"Digit Definition\"\n\ndigit = \"0\" | \"1\" | \"2\" | \"3\" | \"4\" | \"5\" | \"6\" | \"7\" | \"8\" | \"9\" ;\n");
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 187.046875, 490));
		layout.Width.Should().Be(187.046875);
		layout.Height.Should().NotHaveValue();
		var rule = layout.Rules[0];
		rule.Name.Should().Be("digit =");
		rule.Y.Should().Be(10);
		rule.DefinitionX.Should().Be(83.140625);
		rule.DefinitionY.Should().Be(0);
		rule.BaselineY.Should().Be(221);
		rule.StartX.Should().Be(63.140625);
		rule.EndX.Should().Be(162.046875);
		rule.MarkerRadius.Should().Be(5);
		var choice = rule.Definition;
		choice.Kind.Should().Be(RailroadItemKind.Choice);
		choice.Placed.Should().BeFalse();
		choice.Width.Should().Be(68.90625);
		choice.Height.Should().Be(442);
		choice.Up.Should().Be(221);
		choice.Children.Should().HaveCount(10);
		choice.Paths.Should().HaveCount(20);
		var first = choice.Children[0];
		first.Kind.Should().Be(RailroadItemKind.Terminal);
		first.Text.Should().Be("0");
		first.Width.Should().Be(28.90625);
		first.Height.Should().Be(37);
		first.Placed.Should().BeTrue();
		first.X.Should().Be(20);
		first.Y.Should().Be(0);
		choice.Children[1].Y.Should().Be(45);
		SvgText.Format(choice.Paths[0].Data).Should().Be("M 0 221 A 10 10 0 0 0 10 211 L 10 28.5 A 10 10 0 0 1 20 18.5 L 20 18.5");
		SvgText.Format(choice.Paths[1].Data).Should().Be("M 48.90625 18.5 L 48.90625 18.5 A 10 10 0 0 1 58.90625 28.5 L 58.90625 211 A 10 10 0 0 0 68.90625 221");
	}

	[VerifyTest]
	public void TheOptionalAndRepetitionsDrawTheirBypassAndLoop()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Expressions));
		svg.Should().Contain("<g class=\"railroad-optional\" transform=\"translate(0, 0)\"><g class=\"railroad-terminal\" transform=\"translate(20, 20)\"><rect x=\"0\" y=\"0\" width=\"28.90625\" height=\"37\" rx=\"10\" ry=\"10\"/><text x=\"14.453125\" y=\"18.5\" dominant-baseline=\"middle\">a</text></g><path class=\"railroad-line\" d=\"M 0 38.5 L 20 38.5 M 48.90625 38.5 L 68.90625 38.5 M 0 38.5 A 10 10 0 0 0 10 28.5 L 10 10 A 10 10 0 0 1 20 0 L 48.90625 0 A 10 10 0 0 1 58.90625 10 L 58.90625 28.5 A 10 10 0 0 0 68.90625 38.5\"/></g>", $"{svg}");

		var sequence = Layout(Expressions).Rules[0].Definition;
		var (oneOrMore, zeroOrMore) = (sequence.Children[1], sequence.Children[2]);
		oneOrMore.Kind.Should().Be(RailroadItemKind.Repetition);
		oneOrMore.Paths.Should().HaveCount(3);
		oneOrMore.Height.Should().Be(57);
		oneOrMore.Up.Should().Be(18.5);
		SvgText.Format(oneOrMore.Paths[2].Data).Should().Be("M 48.90625 18.5 A 10 10 0 0 1 58.90625 28.5 L 58.90625 47 A 10 10 0 0 1 48.90625 57 L 20 57 A 10 10 0 0 1 10 47 L 10 28.5 A 10 10 0 0 1 20 18.5");
		zeroOrMore.Paths.Should().HaveCount(4);
		zeroOrMore.Height.Should().Be(77);
		zeroOrMore.Up.Should().Be(38.5);
		zeroOrMore.Children[0].Kind.Should().Be(RailroadItemKind.Special);
		zeroOrMore.Children[0].Text.Should().Be("? c ?");
		sequence.Up.Should().Be(38.5);
		sequence.Down.Should().Be(38.5);
		sequence.Height.Should().Be(77);
		oneOrMore.Y.Should().Be(20);
		zeroOrMore.Y.Should().Be(0);
	}

	[VerifyTest]
	public void ARuleDrawsItsNameMarkersAndLines()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Expressions));
		svg.Should().Contain("<g class=\"railroad-rule-name-group\"><text class=\"railroad-rule-name\" x=\"0\" y=\"38.5\">r =</text></g><g class=\"railroad-start\"><circle cx=\"39.125\" cy=\"38.5\" r=\"5\"/></g><g class=\"railroad-end\"><circle cx=\"321.625\" cy=\"38.5\" r=\"5\"/></g><path class=\"railroad-line\" d=\"M 44.125 38.5 L 59.125 38.5 M 311.625 38.5 L 316.625 38.5\"/></g>", $"{svg}");
		svg.Should().Contain("</g><path class=\"railroad-line\" d=\"M 68.90625 38.5 L 78.90625 38.5\"/><g class=\"railroad-repetition\"");
		svg.Should().Contain("<g class=\"railroad-rule\" transform=\"translate(0, 10)\"><g transform=\"translate(59.125, 0)\"><g class=\"railroad-sequence\">");
	}

	[VerifyTest]
	public void ASmallDefinitionSitsOnALineTwentyDown()
	{
		// corpus/railroad/e2e-railroad-pr-check-ir-a-simple-rule draws one terminal, whose up of 18.5 is under 20.
		var rule = Layout("railroad-beta\nr = terminal(\"a\") ;\n").Rules[0];
		rule.BaselineY.Should().Be(20);
		rule.DefinitionY.Should().Be(1.5);
	}

	[VerifyTest]
	public void ADiagramWithoutRulesIsTwoHundredByOneHundred()
	{
		var layout = Layout("railroad-beta\ntitle T\n");
		layout.Rules.Should().BeEmpty();
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 200, 100));
		layout.Width.Should().Be(200);
		var fixedSize = Layout("---\nconfig:\n  railroad:\n    useMaxWidth: false\n---\nrailroad-beta\ntitle T\n");
		fixedSize.Height.Should().Be(100);
	}

	[VerifyTest]
	public void AnExceptionIsDrawnAsASequenceWithAMinus()
	{
		var definition = Layout("railroad-ebnf-beta\nr = a - b ;\n").Rules[0].Definition;
		definition.Kind.Should().Be(RailroadItemKind.Sequence);
		definition.Children.Should().HaveCount(3);
		definition.Children[1].Kind.Should().Be(RailroadItemKind.Terminal);
		definition.Children[1].Text.Should().Be("-");
	}

	[VerifyTest]
	public void ALookaheadIsDrawnAsASpecialOfItsOperatorAndLabel()
	{
		// corpus/railroad/docs-railroad-013: pegParser.ts gives the db the special "!Keyword".
		var definition = Layout("railroad-peg-beta\nIdentifier <- !Keyword Letter ;\n").Rules[0].Definition;
		definition.Children[0].Kind.Should().Be(RailroadItemKind.Special);
		definition.Children[0].Text.Should().Be("? !Keyword ?");
		var nested = Layout("railroad-peg-beta\nr <- &(\"a\" / b) ;\n").Rules[0].Definition;
		nested.Kind.Should().Be(RailroadItemKind.Special);
		nested.Text.Should().Be("? &(...) ?");
	}

	[VerifyTest]
	public void AnEntityCodeIsMeasuredAsItsPlaceholderAndShownAsItsCharacter()
	{
		// corpus/railroad/stm-railroad-ebnf-entities: the special box is 137.281 wide.
		var definition = Layout("railroad-ebnf-beta\nr = \"#amp; #9829;\" ? a #quot; b ? ;\n").Rules[0].Definition;
		var special = definition.Children[1];
		special.Text.Should().Be("? a \" b ?");
		Math.Abs(special.Width - 137.281).Should().BeLessThan(0.001);
		definition.Children[0].Text.Should().Be("& ♥");
	}

	[VerifyTest]
	public void TheConfigSetsTheFontAndDropsTheSpacing()
	{
		// corpus/railroad/mermaider-railroad-config: the special box is 63.359 by 42 at 83.906, 30. mermaid.js keeps only
		// the railroad keys of its default config, which has no arcRadius.
		var source = "---\nconfig:\n  railroad:\n    fontSize: 20\n    arcRadius: 4\n---\nrailroad-beta\nr = optional(special(\"x\")) ;\n";
		var rule = Layout(source).Rules[0];
		var special = rule.Definition.Children[0];
		special.X.Should().Be(20);
		special.Y.Should().Be(20);
		special.Width.Should().Be(63.359375);
		special.Height.Should().Be(42);
		(rule.DefinitionX + special.X).Should().Be(83.90625);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));
		svg.Should().Contain("#mermaid .railroad-special text{fill:#131300;font-family:\"trebuchet ms\",verdana,arial,sans-serif;font-size:20px;text-anchor:middle;}", $"{svg}");
	}

	[VerifyTest]
	public void TheThemeColoursTheStylesheet()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("railroad-beta\nr = terminal(\"a\") ;\n"));
		svg.Should().Contain("#mermaid .railroad-terminal rect{fill:#ffffde;stroke:hsl(60, 60%, 83.5294117647%);stroke-width:2px;}", $"{svg}");
		svg.Should().Contain("#mermaid .railroad-nonterminal rect{fill:#ECECFF;stroke:hsl(240, 60%, 86.2745098039%);stroke-width:2px;}");
		svg.Should().Contain("#mermaid .railroad-special rect{fill:hsl(80, 100%, 96.2745098039%);stroke:hsl(80, 60%, 86.2745098039%);stroke-width:2px;stroke-dasharray:5,3;}");
		svg.Should().Contain("#mermaid .railroad-rule-name{font-weight:bold;fill:#333;");
		svg.Should().Contain("#mermaid .railroad-start circle,#mermaid .railroad-end circle{fill:#333333;}");
	}

	[VerifyTest]
	public void AConfigValueOutsideItsPatternFallsBackToTheTheme()
	{
		var options = RailroadStyleOptions.From(Config("---\nconfig:\n  railroad:\n    terminalFill: \"red; x\"\n    lineColor: \"rgb(1, 2, 3)\"\n    nonTerminalFill: \" teal \"\n    specialFill: \"#12345\"\n    fontFamily: \"a{b}\"\n    fontSize: -3\n---\nrailroad-beta\n"));
		options.TerminalFill.Should().Be("#ffffde");
		options.LineColor.Should().Be("rgb(1, 2, 3)");
		options.NonTerminalFill.Should().Be("teal");
		options.SpecialFill.Should().Be("hsl(80, 100%, 96.2745098039%)");
		options.FontFamily.Should().Be("\"trebuchet ms\", verdana, arial, sans-serif");
		options.FontSize.Should().Be(16);
		options.Padding.Should().Be(10);
		options.MarkerRadius.Should().Be(5);
		var dark = RailroadStyleOptions.From(Config("---\nconfig:\n  theme: dark\n---\nrailroad-beta\n"));
		dark.FontSize.Should().Be(16);
		dark.LineColor.Should().NotBe("#333333");
	}

	[VerifyTest]
	public void TheAttributeOutputWritesTheCascade()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Expressions, new RenderOptions { Output = SvgOutput.Attributes }));
		svg.Should().NotContain("<style", $"{svg}");
		svg.Should().NotContain("dominant-baseline", $"{svg}");
		(svg.Contains("stroke-dasharray=\"5,3\"", StringComparison.Ordinal) || svg.Contains("stroke-dasharray=\"5 3\"", StringComparison.Ordinal)).Should().BeTrue($"{svg}");
		svg.Should().Contain("fill=\"#ffffde\"");
	}

	[VerifyTest]
	[Row("calm")]
	[Row("paper-dark")]
	public void StmsLooksRoundTheSquareBoxes(string look)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Expressions, new RenderOptions { Look = look }));
		var start = svg.IndexOf("<g class=\"railroad-nonterminal\"", StringComparison.Ordinal);
		var group = svg[start..svg.IndexOf("</g>", start, StringComparison.Ordinal)];
		group.Should().Contain(" rx=\"", $"{svg}");
	}

	private static MermaidConfig Config(string source)
	{
		var document = Mermaid.Default.Parse(source);
		return MermaidConfig.Resolve(null, document, document.DiagramType);
	}

	private static RailroadLayout Layout(string source)
	{
		var document = (RailroadDocument)Mermaid.Default.Parse(source);
		var context = new DiagramRenderContext(Config(source), "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new RailroadModule(document.Notation).Layout(document, context);
	}
}
