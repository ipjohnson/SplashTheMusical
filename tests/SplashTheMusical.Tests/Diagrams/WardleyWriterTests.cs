using AwesomeAssertions;
using SplashTheMusical.Diagrams.Wardley;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class WardleyWriterTests
{
	[Test]
	public void WritesOneStatementPerLineKindByKind()
	{
		var document = new WardleyBuilder("Tea Shop")
			.Stages("Genesis", "Custom", "Product", "Commodity")
			.Anchor("Business", 0.95, 0.63)
			.Component("Cup of Tea", 0.79, 0.61)
			.Component("Kettle", 0.43, 35, WardleyStrategy.Buy, inertia: true)
			.Pipeline("Kettle", ("Electric", 0.53))
			.Link("Business", "Cup of Tea")
			.Link("Cup of Tea", "Kettle", "boils")
			.Evolve("Kettle", 0.62)
			.Note("Kettles evolve", 0.3, 0.49)
			.Build();
		document.Size = new WardleySize(1100, 800);
		document.Stages[0].Boundary = 0.25;
		document.Stages[0].SecondName = "Concept";
		document.Components[0].Label = new WardleyOffset(-0.0, 5);
		document.AnnotationsBox = new WardleyPosition(1, 0.5);
		document.Annotations.Add(new WardleyAnnotation(1, 0.6, 0.65, "Critical"));
		document.Accelerators.Add(new WardleyAccelerator("Go", 0.2, 0.85));
		document.Deaccelerators.Add(new WardleyAccelerator("Legacy Data", 0.4, 0.35));

		Mermaid.Default.Write(document).Should().Be("""
			wardley-beta
			  title Tea Shop
			  size [1100, 800]
			  evolution Genesis@0.25 / Concept -> Custom -> Product -> Commodity
			  anchor Business [0.95, 0.63]
			  component Cup of Tea [0.79, 0.61] label [-0, 5]
			  component Kettle [0.43, 35.0] (buy) inertia
			  pipeline Kettle {
			    component Electric [0.53]
			  }
			  note "Kettles evolve" [0.3, 0.49]
			  annotations [1.0, 0.5]
			  annotation 1, [0.6, 0.65] "Critical"
			  accelerator Go [0.2, 0.85]
			  deaccelerator Legacy Data [0.4, 0.35]
			  Business -> Cup of Tea
			  Cup of Tea -> Kettle ; boils
			  evolve Kettle 0.62

			""".Replace("\r\n", "\n", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("notebook")]
	[Arguments("builder")]
	[Arguments("labels")]
	[Arguments("title case")]
	[Arguments("accTitle x")]
	[Arguments("_x")]
	[Arguments("3D printing")]
	[Arguments("a -> b")]
	[Arguments("A \"B\" \\ #quot;C#quot;")]
	[Arguments("two\nlines")]
	[Arguments("")]
	public void QuotesANameTheLexerWouldNotReadWhole(string name)
	{
		var document = new WardleyBuilder().Component(name, 0.5, 0.5).Build();

		var written = Mermaid.Default.Write(document);

		written.Should().Contain("component \"");
		((WardleyDocument)Mermaid.Default.Parse(written)).Components.Single().Name.Should().Be(name);
	}

	[Test]
	public void QuotesTheSecondNameOfALinkWithoutAnArrowOrPort()
	{
		var document = new WardleyDocument { Links = [new WardleyLink("A", "B"), new WardleyLink("A", "B") { FromPort = WardleyFlow.Both }] };

		Mermaid.Default.Write(document).Should().Be("wardley-beta\n  A \"B\"\n  A +<> B\n");
	}

	[Test]
	public void WritesEveryArrowAndPort()
	{
		var document = new WardleyDocument
		{
			Links =
			[
				new WardleyLink("A", "B") { Arrow = WardleyArrow.Solid, ToPort = WardleyFlow.Forward },
				new WardleyLink("A", "B") { Arrow = WardleyArrow.Dashed, FromPort = WardleyFlow.Backward },
				new WardleyLink("A", "B") { Arrow = WardleyArrow.Head, Label = "" },
				new WardleyLink("A", "B") { Arrow = WardleyArrow.Flow, ArrowLabel = "a<>b", ArrowFlow = WardleyFlow.Backward },
				new WardleyLink("A", "B") { Arrow = WardleyArrow.Flow, ArrowLabel = "", ArrowFlow = WardleyFlow.Both },
			],
		};

		var written = Mermaid.Default.Write(document);

		written.Should().Be("wardley-beta\n  A --> B +>\n  A +< -.-> B\n  A > B ; \n  A +'a<>b'< B\n  A +''<> B\n");
		DocumentDump.Lines((WardleyDocument)Mermaid.Default.Parse(written)).Should().Equal(DocumentDump.Lines(document));
	}

	[Test]
	public void WritesNumbersInPositionalNotation()
	{
		var document = new WardleyBuilder().Component("A", 1e-7, 100).Build();
		document.Size = new WardleySize(1e21, 0);

		var written = Mermaid.Default.Write(document);

		written.Should().Be("wardley-beta\n  size [1000000000000000000000, 0]\n  component A [0.0000001, 100.0]\n");
		var parsed = (WardleyDocument)Mermaid.Default.Parse(written);
		parsed.Components.Single().Visibility.Should().Be(1e-7);
		parsed.Size.Should().Be(new WardleySize(1e21, 0));
	}

	[Test]
	public void RefusesWhatNoTextReadsBack()
	{
		Refuses(new WardleyBuilder("a  b").Build());
		Refuses(new WardleyBuilder("a %% b").Build());
		Refuses(new WardleyBuilder().Stages("Only").Build());
		Refuses(new WardleyDocument { Pipelines = [new WardleyPipeline("A")] });
		Refuses(new WardleyBuilder().Component("A", -0.5, 0.5).Build());
		Refuses(new WardleyBuilder().Component("A", double.NaN, 0.5).Build());
		Refuses(new WardleyBuilder().Component("A", 0.5, 0.5).Link("A", "B", " padded").Build());
		Refuses(new WardleyBuilder().Component("A", 0.5, 0.5).Link("A", "B", "two\nlines").Build());
		Refuses(new WardleyDocument { Links = [new WardleyLink("A", "B") { Arrow = WardleyArrow.Flow, ArrowLabel = "it's", ArrowFlow = WardleyFlow.Forward }] });
		Refuses(new WardleyDocument { Links = [new WardleyLink("A", "B") { Arrow = WardleyArrow.Plain, ArrowLabel = "x" }] });
		Refuses(new WardleyDocument { Size = new WardleySize(1.5, 2) });
		Refuses(new WardleyDocument { Annotations = [new WardleyAnnotation(-1, 0.5, 0.5, "x")] });
		Refuses(new WardleyBuilder().Component("A", 0.5, 0.5).Link("A", "B", "<a href=\"x\">").Build());
	}

	[Test]
	public void RefusesWhatPopulateDbRefuses()
	{
		Refuses(new WardleyBuilder().Component("A", 150, 0.5).Build());
		Refuses(new WardleyBuilder().Component("A", 0.5, 0.5).Pipeline("B", ("C", 0.3)).Build());
		Refuses(new WardleyBuilder().Component("A", 0.5, 0.5).Evolve("A", 150).Build());
	}

	[Test]
	public void WritesAnEvolveOfNoNodeThatPopulateDbDoesNotRead()
	{
		var document = new WardleyBuilder().Evolve("Ghost", 150).Build();

		Mermaid.Default.Write(document).Should().Be("wardley-beta\n  evolve Ghost 150.0\n");
	}

	private static void Refuses(WardleyDocument document)
	{
		var write = () => Mermaid.Default.Write(document);
		write.Should().Throw<ArgumentException>();
	}
}
