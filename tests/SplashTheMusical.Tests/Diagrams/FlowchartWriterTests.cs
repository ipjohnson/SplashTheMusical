using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Tests.Diagrams;

public class FlowchartWriterTests
{
	[VerifyTest]
	public void WritesNodesThenEdgesThenSubgraphsThenClasses()
	{
		const string Source = """
			flowchart LR
			  subgraph group [The group]
			    A[Start] -->|go| B{Is it?}
			  end
			  B -.-> C((Done)):::done
			  style A fill:#f9f
			  linkStyle 1 stroke:red
			  classDef done fill:#0f0,color:#fff
			""";

		var written = Mermaid.Default.Write(Mermaid.Default.Parse(Source));

		written.Should().Be("""
			flowchart LR
			    A[Start]
			    B{Is it?}
			    C((Done))
			    style A fill:#f9f
			    class C done
			    A -->|go| B
			    B -.-> C
			    linkStyle 1 stroke:red,fill:none
			    subgraph group[The group]
			        B
			        A
			    end
			    classDef done fill:#0f0,color:#fff

			""".ReplaceLineEndings("\n"));
	}

	[VerifyTest]
	[Row("flowchart TD\nA[Text] --> B(\"A string\") --> C[\"`**Markdown**`\"]")]
	[Row("flowchart TD\nA[\"line one\nline two\"]")]
	[Row("flowchart TD\nA[\"#quot;quoted#quot; #9829;\"]")]
	[Row("flowchart TD\nA[\" \"] --> B")]
	[Row("flowchart TD\nA(( )) --> B([stadium]) --> C[[sub]] --> D[(db)] --> E{{hex}} --> F>odd] --> G(((double)))")]
	[Row("flowchart TD\nA[/trap\\] --> B[\\inv/] --> C[/right/] --> D[\\left\\]")]
	[Row("flowchart TD\nA[|borders:lt|Label]")]
	[Row("flowchart TD\nA@{ shape: hex, label: 'He said \"hi\" [twice]' }")]
	[Row("flowchart TD\nA@{ label: \"a [b] | c\", labelType: \"text\" }")]
	[Row("flowchart TD\nA[Shown]@{ shape: hex }")]
	[Row("flowchart TD\nA@{ icon: \"fa:user\", form: square, label: \"User\", pos: t, h: 60 }\nB@{ icon: \"fa:car\" }")]
	[Row("flowchart TD\nA@{ img: \"https://example.com/a.png\", w: 60, constraint: on }")]
	[Row("flowchart TD\nA --- B ---- C ==> D -.-> E -..- F ~~~ G")]
	[Row("flowchart TD\nA <--> B x==x C o-.-o D --o E --x F")]
	[Row("flowchart TD\nA -- a|b --> B\nB == c(d) ==> C")]
	[Row("flowchart TD\nA o-- text --> B\nB --> C")]
	[Row("flowchart TD\nA e1@--> B\nA --> B\nA --> B\ne1@{ animate: true, animation: slow, curve: linear, step: 2 }")]
	[Row("flowchart TD\nA --> B\nlinkStyle default interpolate basis\nB --> C\nlinkStyle default stroke:blue\nlinkStyle 1 interpolate step stroke:red,fill:blue")]
	[Row("flowchart TD\nclick Z href \"https://example.com\" \"Before the node\"\nZ\nA\nB\nC\nclick A href \"https://example.com\" \"tip\" _blank\nclick B call cb(1, 2) \"t2\"\nclick C cb\nclick A call again()")]
	[Row("flowchart TD\nA --> B\nA:::c\nsubgraph A\nB\nend\nclass A d\nclass L_A_B_0 e")]
	[Row("flowchart TD\nsubgraph O\ndirection LR\nsubgraph I\nA\nend\nB\nend\nsubgraph one two\nC\nend\nsubgraph s [\"`**md**`\"]\nD\nend")]
	[Row("flowchart TD\nsubgraph S\nA\nend\nS@{ view: collapsed, n: 2, list: [a, 1] }")]
	[Row("flowchart TD\naccTitle: Title\naccDescr {\nOne\nTwo\n}\nsubgraph S\naccTitle: Title\nA\nend")]
	[Row("flowchart TD\nclassDef c font-family:a\\,b,color:red,fill:#fff\nstyle A stroke:#333,stroke-width:2px")]
	[Row("flowchart TD\nsubgraph S\nend\nsubgraph S\nsubgraph T\ny\nend\nend")]
	[Row("flowchart TD\nsubgraph S[\" \"]\nC\nend")]
	[Row("flowchart TD\nsubgraph S[\"`  `\"]\nC\nend")]
	[Row("flowchart TD\nsubgraph \"a ] b\"\nC\nend")]
	[Row("flowchart TD\nsubgraph S[ ]\nC\nend\nsubgraph \"a]b\"\nD\nend\nsubgraph \"`x ] y`\"\nsubgraph \"in ] ner\"\nE\nend\nend")]
	[Row("---\ntitle: A title\n---\n%%{init: {\"theme\": \"dark\"}}%%\ngraph RL\nA")]
	public void AWrittenFlowchartParsesBackTheSame(string source)
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse(source);

		var written = Mermaid.Default.Write(document);

		Mermaid.Default.TryParse(written, out var again, out var diagnostics).Should().BeTrue($"{string.Join("; ", diagnostics)}\n{written}");
		SequenceAssert.Equal(DocumentDump.Lines(again!), DocumentDump.Lines(document).ToArray());
	}

	[VerifyTest]
	public void AnEdgeWhoseHalvesDisagreeIsWrittenWithDisagreeingHalves()
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse("flowchart TD\nA o-- text --> B");

		document.Edges.Single().Type.Should().Be(FlowchartEdgeType.Invalid);
		Mermaid.Default.Write(document).Should().EndWith("    A x-- text --> B\n");
	}

	[VerifyTest]
	public void ALabelBracketsCannotHoldGoesInTheDataBlock()
	{
		var document = new FlowchartDocument { Nodes = { new FlowchartNode("A") { Label = "a ] b", Shape = "round" } } };

		Mermaid.Default.Write(document).Should().Be("flowchart TB\n    A(\"_\")@{ label: \"a ] b\", labelType: text }\n");
	}

	[VerifyTest]
	public void ATitleBracketsCannotHoldIsWrittenAsTheSubgraphsOnlyText()
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse("flowchart TD\nsubgraph A\nend\nsubgraph \"a ] b\"\nC\nend");

		Mermaid.Default.Write(document).Should().EndWith("    subgraph A\n    end\n    subgraph \"a ] b\"\n        C\n    end\n");
	}

	[VerifyTest]
	public void AMemberAnEarlierSubgraphHoldsIsListedAgainInTheSubgraphItWasDroppedFrom()
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse("swimlane-beta LR\nsubgraph lane1\nsubgraph inner\na\nend\nend\nsubgraph lane2\na\nb\nend");

		var written = Mermaid.Default.Write(document);

		written.Should().EndWith("    subgraph lane2\n        b\n        a\n    end\n");
		var again = (FlowchartDocument)Mermaid.Default.Parse(written);
		SequenceAssert.Equal(again.DroppedSubgraphMembers, [.. document.DroppedSubgraphMembers]);
		Mermaid.Default.Write(again).Should().Be(written);
	}

	[VerifyTest]
	public void ATitleNeitherBracketsNorTheBareFormReadBackIsRefused()
	{
		var document = new FlowchartDocument { Subgraphs = { new FlowchartSubgraph("S", "a ] b") } };

		var writing = () => Mermaid.Default.Write(document);

		Throws<ArgumentException>(() => writing()).Message.Should().Contain("'S'");
	}

	[VerifyTest]
	public void ADataStringEscapesWhatTheLexerWouldRead()
	{
		var document = new FlowchartDocument { Nodes = { new FlowchartNode("A") { Label = "say \"hi\" 100%\nnow", LabelType = FlowchartLabelType.Markdown } } };

		var written = Mermaid.Default.Write(document);

		written.Should().Be("flowchart TB\n    A@{ label: \"say \\x22hi\\x22 100\\x25\\nnow\", labelType: markdown }\n");
		SequenceAssert.Equal(DocumentDump.Lines(Mermaid.Default.Parse(written)), DocumentDump.Lines(document).ToArray());
	}

	// The cases below are ones the round trip property of RoundTripPropertyTests found.

	[VerifyTest]
	public void ATagALabelOpensIsEscapedSoItCannotReachTheNextStatements()
	{
		var document = new FlowchartDocument
		{
			Nodes =
			{
				new FlowchartNode("A") { Label = "<b>ok</b> <a~", Shape = "cyl" },
				new FlowchartNode("B") { Label = "=", LabelType = FlowchartLabelType.String, Shape = "cyl" },
			},
			Edges = { new FlowchartEdge("A", "B", "L_A_B_0") { Type = FlowchartEdgeType.DoublePoint } },
		};

		var written = Mermaid.Default.Write(document);

		written.Should().Contain("label: \"<b>ok</b> \\x3Ca~\"");
		SequenceAssert.Equal(DocumentDump.Lines(Mermaid.Default.Parse(written)), DocumentDump.Lines(document).ToArray());
	}

	[VerifyTest]
	public void ALabelWithAnAtSignGoesInTheDataBlock()
	{
		var document = new FlowchartDocument { Nodes = { new FlowchartNode("A") { Label = ",@!", Shape = "odd" } } };

		var written = Mermaid.Default.Write(document);

		written.Should().Be("flowchart TB\n    A>\"_\"]@{ label: \",@!\", labelType: text }\n");
		SequenceAssert.Equal(DocumentDump.Lines(Mermaid.Default.Parse(written)), DocumentDump.Lines(document).ToArray());
	}

	[VerifyTest]
	public void AStringLabelWithABraceBeforeALineBreakAndAPercentPairIsWrittenAsAString()
	{
		var document = new FlowchartDocument
		{
			Nodes = { new FlowchartNode("A"), new FlowchartNode("B") },
			Edges = { new FlowchartEdge("A", "B", "L_A_B_0") { Label = "a}\nb %% c", LabelType = FlowchartLabelType.String } },
		};

		var written = Mermaid.Default.Write(document);

		written.Should().Contain("A -->|\"a}\nb %% c\"| B");
		SequenceAssert.Equal(DocumentDump.Lines(Mermaid.Default.Parse(written)), DocumentDump.Lines(document).ToArray());
	}
}
