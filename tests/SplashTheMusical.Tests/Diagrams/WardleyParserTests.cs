using AwesomeAssertions;
using SplashTheMusical.Diagrams.Wardley;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The cases of <c>@mermaid-js/parser</c> 2.0.1's <c>parse("wardley", ...)</c>, the parser of mermaid 12.3.0, and the
/// checks of <c>populateDb</c> in mermaid 12.3.0's <c>wardleyParser.ts</c>.
/// </summary>
public class WardleyParserTests
{
	[Test]
	[Arguments("wardley-beta")]
	[Arguments("wardley-beta component A [0.5, 0.5]")]
	[Arguments("\n\nwardley-beta\ncomponent A [0.5, 0.5]")]
	[Arguments("wardley-beta\nanchorage [0.9, 0.5]")]
	[Arguments("wardley-beta\ncomponent A [0.5, 0.5] %% c")]
	[Arguments("wardley-beta\ncomponent A [0.5, 0.5]\nA -> B ; ")]
	[Arguments("wardley-beta\nevolution A -> B")]
	[Arguments("wardley-beta\nannotation 1,[1, 2] \"x\"")]
	[Arguments("wardley-beta\n---\na: b\n---\ncomponent A [0.5, 0.5]")]
	[Arguments("wardley-beta\ncomponent titles [0.1, 0.2]")]
	[Arguments("wardley-beta\naccTitlex -> B")]
	[Arguments("wardley-beta\nA +'x'<> B")]
	[Arguments("wardley-beta\ntitle")]
	[Arguments("wardley-beta\ncomponent A [0.5, 0.5] label [-3, 4]")]
	[Arguments("wardley-beta\ncomponent A [0.5,0.5]\n\npipeline A {\n\n  component B [0.3]\n\n}")]
	[Arguments("wardley-beta\n\"A\" \"B\"")]
	[Arguments("wardley-beta\nA->B")]
	[Arguments("wardley-beta\nfoo- -> bar")]
	[Arguments("wardley-beta\r\ncomponent A [0.5, 0.5]\r\n")]
	[Arguments("wardley-beta\ntitle x\ncomponent A [0.5, 0.5]\ntitle")]
	[Arguments("wardley-beta\nA +'x\ny'> B")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[Test]
	[Arguments("WARDLEY-BETA")]
	[Arguments("wardley-beta\ncomponent builder [0.5, 0.5]")]
	[Arguments("wardley-beta\ncomponent notebook [0.5, 0.5]")]
	[Arguments("wardley-beta\ncomponent A [1, 0.5]")]
	[Arguments("wardley-beta\ncomponent A [0.5, 0.5] (inertia) (build)")]
	[Arguments("wardley-beta\nevolution A")]
	[Arguments("wardley-beta\npipeline A {\n}")]
	[Arguments("wardley-beta\npipeline A {\n  component B [0.3] }")]
	[Arguments("wardley-beta\nA -> B ;")]
	[Arguments("wardley-beta\nA +< +> B")]
	[Arguments("wardley-beta\nnote text [0.1, 0.2]")]
	[Arguments("wardley-beta\ncomponent A [0.5, 0.5] label [1.5, 2]")]
	[Arguments("wardley-betax")]
	[Arguments("wardley-beta\nsize [1.0, 2]")]
	[Arguments("wardley-beta\nA -> B -> C")]
	[Arguments("wardley-beta\ncomponent A [0.5, 0.5] (rent)")]
	[Arguments("wardley-beta\ncomponent A [0.5., 0.5]")]
	[Arguments("wardley-beta\nA B")]
	[Arguments("wardley-beta\nevolve A 1")]
	[Arguments("wardley-beta\nannotation 1, [0.1, 0.2]")]
	[Arguments("wardley-beta\nA -> B\nC")]
	[Arguments("wardley-beta\nDatabase -.- (0.75, 0.50)")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[Test]
	[Arguments("wardley-beta\ncomponent A [150.0, 0.5]", "Component \"A\" visibility must be between 0-1 (decimal) or 0-100 (percentage). Received: 150")]
	[Arguments("wardley-beta\nanchor A [0.5, 100.5]", "Anchor \"A\" evolution must be between 0-1 (decimal) or 0-100 (percentage). Received: 100.5")]
	[Arguments("wardley-beta\ncomponent A [0.5, 0.5]\nevolve A 150.0", "Evolve target for \"A\" must be between 0-1 (decimal) or 0-100 (percentage). Received: 150")]
	[Arguments("wardley-beta\ncomponent A [0.5, 0.5]\npipeline B {\n  component C [0.3]\n}", "Pipeline \"B\" must reference an existing component with coordinates.")]
	[Arguments("wardley-beta\nannotations [200, 0.5]", "Annotations box visibility must be between 0-1 (decimal) or 0-100 (percentage). Received: 200")]
	[Arguments("wardley-beta\nannotation 3,[0.5, 101] \"x\"", "Annotation 3 evolution must be between 0-1 (decimal) or 0-100 (percentage). Received: 101")]
	[Arguments("wardley-beta\nnote \"n\" [0.5, 300.0]", "Note \"n\" evolution must be between 0-1 (decimal) or 0-100 (percentage). Received: 300")]
	[Arguments("wardley-beta\ndeaccelerator D [0.5, 300.0]", "Deaccelerator \"D\" evolution must be between 0-1 (decimal) or 0-100 (percentage). Received: 300")]
	public void RefusesWhatPopulateDbRefusesWithItsMessage(string source, string message)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();
		diagnostics.Single().Message.Should().Be(message);
	}

	[Test]
	[Arguments("wardley-beta\nevolve Ghost 150.0")]
	[Arguments("wardley-beta\nannotations [0.5, 0.5]\nannotations [200, 0.5]")]
	[Arguments("wardley-beta\ncomponent A [0.5, 0.5]\npipeline A {\n  component B [0.3]\n}\npipeline A_B {\n  component C [0.3]\n}\nevolve A_B_C 0.9")]
	public void AcceptsWhatPopulateDbDoesNotRead(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[Test]
	public void ReadsEachStatement()
	{
		var document = (WardleyDocument)Mermaid.Default.Parse("""
			wardley-beta
			title  Tea   Shop
			size [1100, 800]
			size [1200, 900]
			evolution "Gen esis "@0.3 / Concept -> _x -> 'y z' / Done
			anchor Business [0.95, 0.63]
			component Cup of Tea [0.79, 0.61] label [-0, 5] (buy) (inertia)
			component "A \"B\" #quot;C#quot;" [0.5, 50.0] inertia
			pipeline Business {
			  component Kettle [0.35] label [3, -4]
			}
			Business +< -.-> Cup of Tea +<> ;  a label
			Business +'flow'< "Kettle"
			evolve Business 0.7
			note 'a note' [0.3, 0.4]
			annotations [1, 0.5]
			annotations [0.2, 0.2]
			annotation 2,[0.1, 7] "text"
			accelerator Go [0.3, 0.7]
			deaccelerator Stop [0.7, 0.3]
			accTitle: an  accessible   title
			""".Replace("\r\n", "\n", StringComparison.Ordinal));

		document.DiagramTitle.Should().Be("Tea Shop");
		document.AccessibilityTitle.Should().Be("an accessible title");
		document.Size.Should().Be(new WardleySize(1200, 900));
		document.Stages.Select(s => (s.Name, s.Boundary, s.SecondName)).Should().Equal(("Gen esis ", 0.3, "Concept"), ("_x", null, null), ("y z", null, "Done"));
		document.Anchors.Single().Name.Should().Be("Business");
		var cup = document.Components[0];
		(cup.Name, cup.Visibility, cup.Evolution, cup.Strategy, cup.Inertia).Should().Be(("Cup of Tea", 0.79, 0.61, WardleyStrategy.Buy, true));
		double.IsNegative(cup.Label!.Value.X).Should().BeTrue();
		cup.Label!.Value.Y.Should().Be(5);
		document.Components[1].Name.Should().Be("A \"B\" #quot;C#quot;");
		document.Components[1].Strategy.Should().BeNull();
		var pipeline = document.Pipelines.Single();
		pipeline.Parent.Should().Be("Business");
		(pipeline.Components.Single().Name, pipeline.Components.Single().Evolution, pipeline.Components.Single().Label).Should().Be(("Kettle", 0.35, new WardleyOffset(3, -4)));
		var link = document.Links[0];
		(link.From, link.FromPort, link.Arrow, link.To, link.ToPort, link.Label).Should().Be(("Business", WardleyFlow.Backward, WardleyArrow.Dashed, "Cup of Tea", WardleyFlow.Both, "a label"));
		var flow = document.Links[1];
		(flow.Arrow, flow.ArrowLabel, flow.ArrowFlow, flow.To).Should().Be((WardleyArrow.Flow, "flow", WardleyFlow.Backward, "Kettle"));
		document.Evolves.Single().Target.Should().Be(0.7);
		document.Notes.Single().Text.Should().Be("a note");
		document.AnnotationsBox.Should().Be(new WardleyPosition(1, 0.5));
		var annotation = document.Annotations.Single();
		(annotation.Number, annotation.Visibility, annotation.Evolution, annotation.Text).Should().Be((2, 0.1, 7, "text"));
		document.Accelerators.Single().Name.Should().Be("Go");
		document.Deaccelerators.Single().Name.Should().Be("Stop");
	}

	[Test]
	public void GivesTheDataTheDbBuilds()
	{
		var document = (WardleyDocument)Mermaid.Default.Parse("""
			wardley-beta
			component A [0.50, 0.50] label [1, 2] (build)
			anchor A [0.90, 0.40]
			component B [0.2, 0.2]
			pipeline A {
			  component P [0.30]
			}
			pipeline A {
			  component Q [0.60]
			}
			B +'a<>b'> P
			B -.-> Ghost
			evolve A 0.6
			evolve A 0.7
			""".Replace("\r\n", "\n", StringComparison.Ordinal));

		var data = WardleyData.Build(document);

		data.Nodes.Select(n => (n.Id, n.ClassName, n.X, n.Y, n.LabelOffsetX, n.Inertia, n.IsPipelineParent, n.InPipeline)).Should().Equal(
			("A", "component", 50.0, 50.0, (double?)1, (bool?)false, true, false),
			("B", "component", 20.0, 20.0, null, false, false, false),
			("A_P", "pipeline-component", 30.0, 50.0, null, null, false, true),
			("A_Q", "pipeline-component", 60.0, 50.0, null, null, false, true));
		data.Pipelines.Single().ComponentIds.Should().Equal("A_Q");
		data.Links.Should().Equal(
			new WardleyData.Link("B", "A_P", false, "a<>b", WardleyFlow.Both),
			new WardleyData.Link("B", "Ghost", true, null, null));
		data.Trends.Should().Equal(new WardleyData.Trend("A", 70, 50));
	}
}
