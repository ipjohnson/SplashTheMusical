using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.ZenUml;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The ZenUML layout and renderer: the parts <c>composeSvg</c> of @zenuml/core draws, the positions of
/// <c>Coordinates</c> and <c>VerticalCoordinates</c>, and <c>find_optimal</c>. Every document goes through
/// <see cref="SvgDocuments.Checked"/>.
/// </summary>
public class ZenUmlRenderTests
{
	private const string EveryPart = """
		zenuml
		  title Every part
		  @Actor Customer
		  <<Repo>> [db] Store as "The Store" #ffeecc
		  @Boundary Gate
		  @Control Brain
		  @Entity Thing
		  @Database Db
		  group Backend { Api Worker }
		  // a **comment**
		  Customer->Api.call(x) {
		    w = new Worker(x)
		    self()
		    Api->Api: note
		    r = Store.load()
		    if(r) {
		      return r
		    } else if (s) {
		      @return
		      Api->Customer: early
		    } else {
		      Api->Db: fail
		    }
		    try {
		      Worker->Gate: go
		    } catch(Error e) {
		      Worker-->Api: oops
		    } finally {
		      Brain->Thing: done
		    }
		  }
		  == Phase two ==
		  while(more) {
		    Customer->Api: again
		  }
		  opt(maybe) {
		    Api->Db: maybe
		  }
		  par {
		    Api->Gate: a
		    Api->Brain: b
		  }
		  critical(lock) {
		    Api->Thing: c
		  }
		  section(s1) {
		    Api->Store: d
		  }
		  ref(Other, Api, Db)
		""";

	[VerifyTest]
	public void EveryPartIsDrawnAndPassesTheSanitizer()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(EveryPart));

		foreach (var part in new[]
		{
			"class=\"frame-border-outer\"", "class=\"frame-title\"", "class=\"participant-group\"", "class=\"lifeline\"",
			"class=\"participant\"", "class=\"occurrence\"", "class=\"message\"",
			"class=\"message self-call\"", "class=\"creation\"", "class=\"return\"", "class=\"fragment fragment-alt\"",
			"class=\"fragment fragment-tcf\"", "class=\"fragment fragment-loop\"", "class=\"fragment fragment-opt\"",
			"class=\"fragment fragment-par\"", "class=\"fragment fragment-critical\"", "class=\"fragment fragment-section\"",
			"class=\"fragment fragment-ref\"", "class=\"divider\"", "class=\"comment-text\"", "class=\"seq-number\"",
			"class=\"stereotype-label\"", "class=\"participant-icon\"", "class=\"fragment-separator\"",
		})
		{
			svg.Should().Contain(part, $"{part}");
		}

		svg.Should().Contain(">The Store<");
		svg.Should().Contain(">«Repo»<");
		svg.Should().Contain(">Phase two<");
		svg.Should().Contain("fill:#ffeecc", $"the participant's colour is a rule of its class");
	}

	[VerifyTest]
	public void ParticipantsAndMessagesAreWhereRenderToSvgPutsThem()
	{
		var layout = Layout("""
			zenuml
			    title Demo
			    Alice->John: Hello John, how are you?
			    John->Alice: Great!
			    Alice->John: See you later!
			""");

		// Liberation Sans: the message's width of 176 plus the arrow head and occurrence widths sets John's gap.
		layout.Participants.Should().HaveCount(2);
		layout.Participants[0].X.Should().Be(50);
		layout.Participants[1].X.Should().Be(251);
		layout.Participants[0].Y.Should().Be(28);
		layout.Participants[0].Width.Should().Be(80);
		layout.Messages.Should().HaveCount(3);
		layout.Messages[0].Y.Should().Be(87.5);
		layout.Messages[1].Y.Should().Be(119.5);
		layout.Messages[2].Y.Should().Be(151.5);
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 323, 243));
		layout.Height.Should().NotHaveValue();
		var title = layout.Boxes[0];
		(title.Kind, title.Name).Should().Be(("title", "Demo"));
		(title.Rect.X, title.Rect.Y, title.Rect.Width, title.Rect.Height).Should().Be((5, 8.25, 44.453125, 17));
	}

	[VerifyTest]
	public void AnEmptyDiagramDrawsTheStarterAlone()
	{
		var layout = Layout("zenuml\n");

		layout.Participants.Should().HaveCount(1);
		layout.Participants[0].IsStarter.Should().BeTrue();
		layout.Participants[0].Width.Should().Be(80);
		layout.Messages.Should().BeEmpty();
		layout.Fragments.Should().BeEmpty();
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("zenuml\n"));
		svg.Should().Contain("class=\"participant participant-starter\"");
	}

	[VerifyTest]
	public void UseMaxWidthFalseGivesTheHeight()
	{
		var layout = Layout("%%{init: {\"sequence\": {\"useMaxWidth\": false}}}%%\nzenuml\nA->B: hi\n");

		layout.Height.Should().Be(layout.ViewBox!.Value.Height);
	}

	[VerifyTest]
	public void ACreatedParticipantStartsAtItsCreation()
	{
		var layout = Layout("zenuml\nnew A1\nnew A2(with, parameters)\n");

		layout.Creations.Should().HaveCount(2);
		layout.Participants[1].Y.Should().Be(72);
		layout.Participants[2].Y.Should().Be(150);
		layout.Creations[1].Message.Label.Should().Be("«with,parameters»");
	}

	[VerifyTest]
	public void NestedFragmentsWidenTheFrame()
	{
		var flat = Layout("zenuml\nA->B: x\nif(c) {\n  A->B: y\n}\n");
		var nested = Layout("zenuml\nA->B: x\nif(c) {\n  while(d) {\n    A->B: y\n  }\n}\n");

		flat.ContentX.Should().Be(21);
		nested.ContentX.Should().Be(31);
		nested.Fragments.Should().HaveCount(2);
		nested.Fragments[1].X.Should().Be(nested.Fragments[0].X + 10);
	}

	[VerifyTest]
	public void FindOptimalSpreadsTheSlackOverTheGaps()
	{
		// Three participants 100 apart, and a message between the outer two that needs 300.
		var matrix = new double[3, 3];
		matrix[0, 1] = 100;
		matrix[1, 2] = 100;
		matrix[0, 2] = 300;

		var positions = ZenUmlLayoutStep.FindOptimal(matrix, 3);

		positions[0].Should().Be(0);
		positions[1].Should().Be(150);
		positions[2].Should().Be(300);
	}

	[VerifyTest]
	public void FindOptimalKeepsAGapThatIsWideEnough()
	{
		var matrix = new double[3, 3];
		matrix[0, 1] = 250;
		matrix[1, 2] = 100;
		matrix[0, 2] = 300;

		var positions = ZenUmlLayoutStep.FindOptimal(matrix, 3);

		positions[1].Should().Be(250);
		positions[2].Should().Be(350);
	}

	private static ZenUmlLayout Layout(string source)
	{
		Mermaid.Default.TryParse(source, out var document, out _).Should().BeTrue();
		var config = SplashTheMusical.Config.MermaidConfig.Resolve(null, document!, "zenuml");
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new ZenUmlModule().Layout((ZenUmlDocument)document!, context);
	}
}
