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

	[Test]
	public void AChoiceStacksItsAlternativesAboutItsCentre()
	{
		// corpus/railroad/docs-railroad-001: the rule box 0, 10, 167.047 by 442, the canvas 187.047 by 490, and the
		// terminals at x 103.141, 45 apart, each 28.906 by 37.
		var layout = Layout("railroad-ebnf-beta\ntitle \"Digit Definition\"\n\ndigit = \"0\" | \"1\" | \"2\" | \"3\" | \"4\" | \"5\" | \"6\" | \"7\" | \"8\" | \"9\" ;\n");
		Verify(() => layout.ViewBox == new SvgViewBox(0, 0, 187.046875, 490));
		Verify(() => layout.Width == 187.046875 && layout.Height is null);
		var rule = layout.Rules[0];
		Verify(() => rule.Name == "digit =" && rule.Y == 10 && rule.DefinitionX == 83.140625 && rule.DefinitionY == 0 && rule.BaselineY == 221);
		Verify(() => rule.StartX == 63.140625 && rule.EndX == 162.046875 && rule.MarkerRadius == 5);
		var choice = rule.Definition;
		Verify(() => choice.Kind == RailroadItemKind.Choice && !choice.Placed && choice.Width == 68.90625 && choice.Height == 442 && choice.Up == 221);
		Verify(() => choice.Children.Count == 10 && choice.Paths.Count == 20);
		var first = choice.Children[0];
		Verify(() => first.Kind == RailroadItemKind.Terminal && first.Text == "0" && first.Width == 28.90625 && first.Height == 37);
		Verify(() => first.Placed && first.X == 20 && first.Y == 0 && choice.Children[1].Y == 45);
		Verify(() => choice.Paths[0].Data.ToString() == "M 0 221 A 10 10 0 0 0 10 211 L 10 28.5 A 10 10 0 0 1 20 18.5 L 20 18.5");
		Verify(() => choice.Paths[1].Data.ToString() == "M 48.90625 18.5 L 48.90625 18.5 A 10 10 0 0 1 58.90625 28.5 L 58.90625 211 A 10 10 0 0 0 68.90625 221");
	}

	[Test]
	public void TheOptionalAndRepetitionsDrawTheirBypassAndLoop()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Expressions));
		Verify(() => svg.Contains("<g class=\"railroad-optional\" transform=\"translate(0, 0)\"><g class=\"railroad-terminal\" transform=\"translate(20, 20)\"><rect x=\"0\" y=\"0\" width=\"28.90625\" height=\"37\" rx=\"10\" ry=\"10\"/><text x=\"14.453125\" y=\"18.5\" dominant-baseline=\"middle\">a</text></g><path class=\"railroad-line\" d=\"M 0 38.5 L 20 38.5 M 48.90625 38.5 L 68.90625 38.5 M 0 38.5 A 10 10 0 0 0 10 28.5 L 10 10 A 10 10 0 0 1 20 0 L 48.90625 0 A 10 10 0 0 1 58.90625 10 L 58.90625 28.5 A 10 10 0 0 0 68.90625 38.5\"/></g>", StringComparison.Ordinal), $"{svg}");

		var sequence = Layout(Expressions).Rules[0].Definition;
		var (oneOrMore, zeroOrMore) = (sequence.Children[1], sequence.Children[2]);
		Verify(() => oneOrMore.Kind == RailroadItemKind.Repetition && oneOrMore.Paths.Count == 3 && oneOrMore.Height == 57 && oneOrMore.Up == 18.5);
		Verify(() => oneOrMore.Paths[2].Data.ToString() == "M 48.90625 18.5 A 10 10 0 0 1 58.90625 28.5 L 58.90625 47 A 10 10 0 0 1 48.90625 57 L 20 57 A 10 10 0 0 1 10 47 L 10 28.5 A 10 10 0 0 1 20 18.5");
		Verify(() => zeroOrMore.Paths.Count == 4 && zeroOrMore.Height == 77 && zeroOrMore.Up == 38.5);
		Verify(() => zeroOrMore.Children[0].Kind == RailroadItemKind.Special && zeroOrMore.Children[0].Text == "? c ?");
		Verify(() => sequence.Up == 38.5 && sequence.Down == 38.5 && sequence.Height == 77);
		Verify(() => oneOrMore.Y == 20 && zeroOrMore.Y == 0);
	}

	[Test]
	public void ARuleDrawsItsNameMarkersAndLines()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Expressions));
		Verify(() => svg.Contains("<g class=\"railroad-rule-name-group\"><text class=\"railroad-rule-name\" x=\"0\" y=\"38.5\">r =</text></g><g class=\"railroad-start\"><circle cx=\"39.125\" cy=\"38.5\" r=\"5\"/></g><g class=\"railroad-end\"><circle cx=\"321.625\" cy=\"38.5\" r=\"5\"/></g><path class=\"railroad-line\" d=\"M 44.125 38.5 L 59.125 38.5 M 311.625 38.5 L 316.625 38.5\"/></g>", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("</g><path class=\"railroad-line\" d=\"M 68.90625 38.5 L 78.90625 38.5\"/><g class=\"railroad-repetition\"", StringComparison.Ordinal));
		Verify(() => svg.Contains("<g class=\"railroad-rule\" transform=\"translate(0, 10)\"><g transform=\"translate(59.125, 0)\"><g class=\"railroad-sequence\">", StringComparison.Ordinal));
	}

	[Test]
	public void ASmallDefinitionSitsOnALineTwentyDown()
	{
		// corpus/railroad/e2e-railroad-pr-check-ir-a-simple-rule draws one terminal, whose up of 18.5 is under 20.
		var rule = Layout("railroad-beta\nr = terminal(\"a\") ;\n").Rules[0];
		Verify(() => rule.BaselineY == 20 && rule.DefinitionY == 1.5);
	}

	[Test]
	public void ADiagramWithoutRulesIsTwoHundredByOneHundred()
	{
		var layout = Layout("railroad-beta\ntitle T\n");
		Verify(() => layout.Rules.Count == 0 && layout.ViewBox == new SvgViewBox(0, 0, 200, 100) && layout.Width == 200);
		var fixedSize = Layout("---\nconfig:\n  railroad:\n    useMaxWidth: false\n---\nrailroad-beta\ntitle T\n");
		Verify(() => fixedSize.Height == 100);
	}

	[Test]
	public void AnExceptionIsDrawnAsASequenceWithAMinus()
	{
		var definition = Layout("railroad-ebnf-beta\nr = a - b ;\n").Rules[0].Definition;
		Verify(() => definition.Kind == RailroadItemKind.Sequence && definition.Children.Count == 3);
		Verify(() => definition.Children[1].Kind == RailroadItemKind.Terminal && definition.Children[1].Text == "-");
	}

	[Test]
	public void ALookaheadIsDrawnAsASpecialOfItsOperatorAndLabel()
	{
		// corpus/railroad/docs-railroad-013: pegParser.ts gives the db the special "!Keyword".
		var definition = Layout("railroad-peg-beta\nIdentifier <- !Keyword Letter ;\n").Rules[0].Definition;
		Verify(() => definition.Children[0].Kind == RailroadItemKind.Special && definition.Children[0].Text == "? !Keyword ?");
		var nested = Layout("railroad-peg-beta\nr <- &(\"a\" / b) ;\n").Rules[0].Definition;
		Verify(() => nested.Kind == RailroadItemKind.Special && nested.Text == "? &(...) ?");
	}

	[Test]
	public void AnEntityCodeIsMeasuredAsItsPlaceholderAndShownAsItsCharacter()
	{
		// corpus/railroad/stm-railroad-ebnf-entities: the special box is 137.281 wide.
		var definition = Layout("railroad-ebnf-beta\nr = \"#amp; #9829;\" ? a #quot; b ? ;\n").Rules[0].Definition;
		var special = definition.Children[1];
		Verify(() => special.Text == "? a \" b ?" && Math.Abs(special.Width - 137.281) < 0.001);
		Verify(() => definition.Children[0].Text == "& ♥");
	}

	[Test]
	public void TheConfigSetsTheFontAndDropsTheSpacing()
	{
		// corpus/railroad/mermaider-railroad-config: the special box is 63.359 by 42 at 83.906, 30. mermaid.js keeps only
		// the railroad keys of its default config, which has no arcRadius.
		var source = "---\nconfig:\n  railroad:\n    fontSize: 20\n    arcRadius: 4\n---\nrailroad-beta\nr = optional(special(\"x\")) ;\n";
		var rule = Layout(source).Rules[0];
		var special = rule.Definition.Children[0];
		Verify(() => special.X == 20 && special.Y == 20 && special.Width == 63.359375 && special.Height == 42);
		Verify(() => rule.DefinitionX + special.X == 83.90625);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));
		Verify(() => svg.Contains("#mermaid .railroad-special text{fill:#131300;font-family:\"trebuchet ms\",verdana,arial,sans-serif;font-size:20px;text-anchor:middle;}", StringComparison.Ordinal), $"{svg}");
	}

	[Test]
	public void TheThemeColoursTheStylesheet()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("railroad-beta\nr = terminal(\"a\") ;\n"));
		Verify(() => svg.Contains("#mermaid .railroad-terminal rect{fill:#ffffde;stroke:hsl(60, 60%, 83.5294117647%);stroke-width:2px;}", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("#mermaid .railroad-nonterminal rect{fill:#ECECFF;stroke:hsl(240, 60%, 86.2745098039%);stroke-width:2px;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .railroad-special rect{fill:hsl(80, 100%, 96.2745098039%);stroke:hsl(80, 60%, 86.2745098039%);stroke-width:2px;stroke-dasharray:5,3;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .railroad-rule-name{font-weight:bold;fill:#333;", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .railroad-start circle,#mermaid .railroad-end circle{fill:#333333;}", StringComparison.Ordinal));
	}

	[Test]
	public void AConfigValueOutsideItsPatternFallsBackToTheTheme()
	{
		var options = RailroadStyleOptions.From(Config("---\nconfig:\n  railroad:\n    terminalFill: \"red; x\"\n    lineColor: \"rgb(1, 2, 3)\"\n    nonTerminalFill: \" teal \"\n    specialFill: \"#12345\"\n    fontFamily: \"a{b}\"\n    fontSize: -3\n---\nrailroad-beta\n"));
		Verify(() => options.TerminalFill == "#ffffde" && options.LineColor == "rgb(1, 2, 3)" && options.NonTerminalFill == "teal");
		Verify(() => options.SpecialFill == "hsl(80, 100%, 96.2745098039%)");
		Verify(() => options.FontFamily == "\"trebuchet ms\", verdana, arial, sans-serif" && options.FontSize == 16 && options.Padding == 10 && options.MarkerRadius == 5);
		var dark = RailroadStyleOptions.From(Config("---\nconfig:\n  theme: dark\n---\nrailroad-beta\n"));
		Verify(() => dark.FontSize == 16 && dark.LineColor != "#333333");
	}

	[Test]
	public void TheAttributeOutputWritesTheCascade()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Expressions, new RenderOptions { Output = SvgOutput.Attributes }));
		Verify(() => !svg.Contains("<style", StringComparison.Ordinal) && !svg.Contains("dominant-baseline", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("stroke-dasharray=\"5,3\"", StringComparison.Ordinal) || svg.Contains("stroke-dasharray=\"5 3\"", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("fill=\"#ffffde\"", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("calm")]
	[Arguments("paper-dark")]
	public void StmsLooksRoundTheSquareBoxes(string look)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Expressions, new RenderOptions { Look = look }));
		var start = svg.IndexOf("<g class=\"railroad-nonterminal\"", StringComparison.Ordinal);
		var group = svg[start..svg.IndexOf("</g>", start, StringComparison.Ordinal)];
		Verify(() => group.Contains(" rx=\"", StringComparison.Ordinal), $"{svg}");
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
