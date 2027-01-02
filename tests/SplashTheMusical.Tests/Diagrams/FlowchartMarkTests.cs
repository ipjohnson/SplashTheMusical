using SplashTheMusical.Looks;
using Box = SplashTheMusical.Tests.Diagrams.SequencePicture.Box;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The numbered marks of the notes in a flowchart and a swimlane diagram: where each stands, its text under the picture
/// and which parts have none. Every diagram is drawn in both outputs, and <see cref="MarkedPicture.Problems"/> finds no
/// fault.
/// </summary>
public class FlowchartMarkTests
{
	/// <summary>A node, an edge, an edge with no label, a loop, a group in a group and an empty group, each with a note.</summary>
	private const string Library = """
		%% @note The node
		desk[Front desk]
		%% @note The edge
		desk -->|sorted| cart
		%% @note The plain edge
		cart --> shelf
		%% @note The loop
		cart -->|again| cart
		%% @note The outer group
		subgraph back[Back room]
		cart
		%% @note The inner group
		subgraph inner[Shelves]
		shelf
		end
		end
		%% @note The empty group
		subgraph spare[Spare room]
		end

		""";

	private static MarkedPicture Draw(string source, int count, RenderOptions? options = null) => MarkedPicture.Draw(source, count, options);

	private static void ShouldBeNear(MarkedPicture picture, string note, Box part, double distance)
	{
		var (x, y) = MarkedPicture.Middle(picture[picture.NumberOf(note)]);
		x.Should().BeInRange(part.Left - distance, part.Right + distance, note);
		y.Should().BeInRange(part.Top - distance, part.Bottom + distance, note);
	}

	[VerifyTest]
	public void AReaderSeesANumberAtTheNodeAndTheTextWithTheSameNumberUnderThePicture()
	{
		var picture = Draw("flowchart TD\n  cart[Book cart]\n  %% @note Closed on Monday.\n  desk[Front desk] --> cart\n  %% @note One reader at a time.\n  desk\n", 2);

		picture.Notes.OrderBy(n => n.Number).Should().Equal([(1, "Front desk", "One reader at a time."), (2, "Front desk and Book cart", "Closed on Monday.")]);
		MarkedPicture.ShouldBeAt(picture[1], picture.Part("desk").Right, picture.Part("desk").Top);
	}

	[VerifyTest]
	[Row("%% @note Paid first: Nothing leaves before.\nA\n", "Paid first")]
	[Row("%% @note N\nA\n", "A")]
	[Row("%% @note N\nA[\"`The **big** one`\"]\n", "The big one")]
	[Row("%% @note N\nA[\"One<br>two #amp; three\"]\n", "One two & three")]
	[Row("%% @note N\nA[One] --> B\n", "One and B")]
	[Row("%% @note N\nA -->|one & two| B\n", "A and B: one & two")]
	[Row("%% @note N\nA --> B --> C\n", "A and B")]
	[Row("A --> B\n%% @note N\nlinkStyle 0 stroke:#f00\n", "A and B")]
	[Row("A\n%% @note N\nclick A \"https://example.com\"\n", "A")]
	[Row("%% @note N\nsubgraph S[The shop]\nA\nend\n", "The shop")]
	[Row("%% @note N\nsubgraph S[The shop]\nend\n", "The shop")]
	[Row("subgraph S[The shop]\nA\nend\n%% @note N\nS --> B\n", "The shop and B")]
	public void TheHeadingIsTheNameOfThePart(string statements, string heading)
	{
		foreach (var header in new[] { "flowchart TD\n", "swimlane-beta TD\n" })
		{
			Draw(header + statements, 1).Notes.Single().Heading.Should().Be(heading, header);
		}
	}

	[VerifyTest]
	[Row("flowchart TB", "")]
	[Row("flowchart BT", "")]
	[Row("flowchart LR", "")]
	[Row("flowchart RL", "")]
	[Row("flowchart-elk TB", "")]
	[Row("flowchart TB", "layout: elk")]
	[Row("flowchart LR", "layout: elk")]
	[Row("flowchart TB", "layout: dread")]
	[Row("flowchart LR", "layout: dread")]
	[Row("flowchart TB", "layout: dread.levels")]
	[Row("flowchart TB", "theme: dark")]
	[Row("flowchart TB", "look: classic")]
	[Row("flowchart TB", "look: handDrawn")]
	[Row("flowchart TB", "htmlLabels: false")]
	public void EachPartHasItsMarkInEveryDirectionAndLayout(string header, string config)
	{
		var picture = Draw($"---\nconfig:\n  {(config.Length == 0 ? "theme: default" : config)}\n---\n{header}\n{Library}", 7);

		var (desk, spare) = (picture.Part("desk"), picture.Part("spare"));
		MarkedPicture.ShouldBeAt(picture[picture.NumberOf("The node")], desk.Right, desk.Top);
		MarkedPicture.ShouldBeAt(picture[picture.NumberOf("The empty group")], spare.Right, spare.Top);
		foreach (var (note, id) in new[] { ("The outer group", "back"), ("The inner group", "inner") })
		{
			MarkedPicture.ShouldBeAt(picture[picture.NumberOf(note)], picture.Part(id).Right, picture.Part(id).Top);
		}

		ShouldBeNear(picture, "The edge", picture.Texts.Single(t => t.Id == "sorted"), 25);
		ShouldBeNear(picture, "The loop", picture.Texts.Single(t => t.Id == "again"), 25);
	}

	[VerifyTest]
	[Row("TB")]
	[Row("BT")]
	[Row("LR")]
	[Row("RL")]
	public void ASwimlaneHasItsMarksInEveryDirection(string direction)
	{
		var picture = Draw(
			$"swimlane-beta {direction}\n%% @note The first lane\nsubgraph one[Front desk]\n%% @note The node\nA[Take the book]\nB\nend\n%% @note The second lane\nsubgraph two[Back room]\nC\nend\n%% @note The edge\nA -->|late| C\n%% @note The plain edge\nC --> B\n",
			5);

		MarkedPicture.ShouldBeAt(picture[picture.NumberOf("The node")], picture.Part("A").Right, picture.Part("A").Top);
		ShouldBeNear(picture, "The edge", picture.Texts.Single(t => t.Id == "late"), 25);
		foreach (var (note, id) in new[] { ("The first lane", "one"), ("The second lane", "two") })
		{
			ShouldBeNear(picture, note, picture.Part(id), 12);
		}
	}

	/// <summary>A note about what a collapsed group hides is not in the picture, and is back once the group opens.</summary>
	[VerifyTest]
	[Row("flowchart TD", "theme: default")]
	[Row("flowchart TD", "layout: elk")]
	[Row("flowchart TD", "layout: dread")]
	[Row("flowchart LR", "layout: dread\n  dread:\n    collapse:\n      depth: 1")]
	public void ANoteInsideACollapsedGroupIsDrawnOnceTheGroupOpens(string header, string config)
	{
		var closes = config.Contains("depth", StringComparison.Ordinal) ? "" : "S@{ view: collapsed }\n";
		var source = $"---\nconfig:\n  {config}\n---\n{header}\n%% @note The group\nsubgraph S\n%% @note Inside\nA\n%% @note The inner line\nA --> B\nend\n{closes}%% @note The line out\nB --> C\n%% @note Outside\nC\n";

		var closed = Draw(source, 3);
		VerifyEquivalent(closed.Notes.Select(n => n.Text).ToHashSet(), new HashSet<string> { "The group", "The line out", "Outside" });
		closed.Root.Value.Should().NotContain("Inside").And.NotContain("The inner line");
		MarkedPicture.ShouldBeAt(closed[closed.NumberOf("The group")], closed.Part("S").Right, closed.Part("S").Top);

		var open = Draw(source, 5, MarkedPicture.Attributes with { CollapsedGroups = [] });
		VerifyEquivalent(open.Notes.Select(n => n.Text).ToHashSet(), new HashSet<string> { "The group", "The line out", "Outside", "Inside", "The inner line" });
	}

	/// <summary>Mermaid draws no line for <c>~~~</c>, so its note stands under the picture without a number.</summary>
	[VerifyTest]
	public void ANoteAboutWhatIsNotDrawnKeepsItsTextWithoutANumber()
	{
		var picture = Draw("flowchart TD\n%% @note One\nA\n%% @note Lost\nA ~~~ B\n", 1);

		picture.Root.Descendants().Where(e => ((string?)e.Attribute("class"))?.StartsWith("stm-frame-note", StringComparison.Ordinal) == true).Select(e => e.Value)
			.Should().Equal(["A", "One", "A and B", "Lost"]);
	}

	[VerifyTest]
	public void TheLookMermaidDrawsNoMark()
	{
		foreach (var header in new[] { "flowchart TD\n", "flowchart-elk TD\n", "swimlane-beta TD\n" })
		{
			var source = header + Library.Replace("cart -->|again| cart", "cart -->|again| shelf", StringComparison.Ordinal);
			var plain = string.Join('\n', source.Split('\n').Where(l => !l.StartsWith("%%", StringComparison.Ordinal)));
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var mermaid = new RenderOptions { Output = output, Look = "mermaid" };
				Mermaid.Default.RenderSvg(source, mermaid).Should().Be(Mermaid.Default.RenderSvg(plain, mermaid));
				Mermaid.Default.RenderSvg("%% @look mermaid\n" + source, new RenderOptions { Output = output }).Should().Be(Mermaid.Default.RenderSvg(plain, mermaid));
			}
		}
	}

	[VerifyTest]
	public void EveryLookDrawsTheMarks()
	{
		foreach (var look in StmLook.All.Select(l => l.Name).Append(StmDefaultLook.Instance.Name))
		{
			_ = Draw("flowchart TD\n" + Library, 7, new RenderOptions { Look = look });
		}
	}

	[VerifyTest]
	public void StrictStylingKeepsTheNotes()
	{
		var picture = Draw("flowchart TD\n%% @note One\nA:::old --> B\n%% @note Two\nstyle A fill:#f00\n%% @note Three\nsubgraph S\nB\nend\nclassDef old fill:#0f0\n", 3, new RenderOptions { StrictStyling = new StrictStyling() });

		VerifyEquivalent(picture.Notes.Select(n => $"{n.Heading}={n.Text}").ToHashSet(), new HashSet<string> { "A and B=One", "A=Two", "S=Three" });
	}

	[VerifyTest]
	[Row("flowchart LR\n%% @note N\nA --> B\n%% @note M\nA --> B\n%% @note O\nB --> A\n")]
	[Row("flowchart LR\n%% @note N\nA -->|a| B\n%% @note M\nA -->|b| B\n%% @note O\nB -->|c| A\n")]
	[Row("---\ntitle: A title over the node that is far wider than it\n---\nflowchart TD\n%% @note N\nA\n")]
	[Row("flowchart TD\n%% @note N\n%% @note M\n%% @note O\nA((a))\n%% @note P\n%% @note Q\nA --> B\n")]
	[Row("---\nconfig:\n  flowchart:\n    nodeSpacing: 5\n    rankSpacing: 10\n---\nflowchart TD\n%% @note N\nA --> B & C\n%% @note M\nB --> D\n%% @note O\nC --> D\n%% @note P\nB\n%% @note Q\nC\n")]
	public void AMarkMovesOffATextAndOffAnotherMark(string source) => Draw(source, source.Split("@note").Length - 1);
}
