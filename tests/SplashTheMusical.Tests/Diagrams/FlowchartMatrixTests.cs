using System.Xml.Linq;
using CsCheck;
using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// A flowchart with <c>%% @view matrix</c>. Each is drawn in both outputs, and <see cref="FlowchartMatrixPicture.Problems"/>
/// finds no fault in either. The corpus runs in the conformance project.
/// </summary>
public class FlowchartMatrixTests
{
	private const string View = "%% @view matrix\n";

	/// <summary>25 projects. Every one uses Common, and Loans and Members use each other.</summary>
	private const string Projects = """
		flowchart LR
		    subgraph Platform
		        Mail --> Queue
		        Payments --> Queue & Storage
		        Queue --> Storage
		        Printing --> Queue
		        Login --> Storage
		        Common
		    end
		    subgraph Collection
		        Search --> Catalog & Index
		        Catalog --> Covers & Storage
		        Index --> Storage
		        Covers --> Storage
		        Imports --> Catalog & Index
		    end
		    subgraph Lending
		        Loans --> Members & Fines & Holds
		        Members --> Loans & Mail
		        Fines --> Payments & Mail
		        Holds --> Catalog & Mail
		    end
		    Website --> Catalog & Loans & Members & Search & Login
		    Kiosk --> Loans & Catalog & Printing & Login
		    Staff[Staff desk] --> Loans & Members & Fines & Reports
		    Mobile[Mobile app] --> Website & Search
		    Reports --> Storage & Loans
		    Backup --> Storage
		    Audit --> Reports
		    Jobs --> Imports & Fines & Holds
		    Migrations --> Storage
		    Mail & Payments & Queue & Storage & Printing & Login --> Common
		    Search & Catalog & Index & Covers & Imports --> Common
		    Loans & Members & Fines & Holds --> Common
		    Website & Kiosk & Staff & Mobile & Reports & Backup & Audit & Jobs & Migrations --> Common
		""";

	private static readonly Mermaid Host = new(new MermaidOptions { Limits = ResourceLimits.Unlimited });

	/// <summary>Draws the matrix in both outputs, which have the same cells and texts, and gives the one in the stylesheet output.</summary>
	private static FlowchartMatrixPicture Draw(string source, string look = "stm", string background = "#ffffff") =>
		Draw((FlowchartDocument)Host.Parse(source), source, look, background);

	private static FlowchartMatrixPicture Draw(FlowchartDocument document, string source, string look = "stm", string background = "#ffffff")
	{
		var pictures = new List<FlowchartMatrixPicture>();
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var picture = new FlowchartMatrixPicture(Host.RenderSvg(document, new RenderOptions { Look = look, Output = output }), background);
			var problems = picture.Problems(document);
			problems.Should().BeEmpty($"{string.Join('\n', problems)}\n{source}");
			pictures.Add(picture);
		}

		pictures[1].Edges.Should().Equal(pictures[0].Edges);
		pictures[1].Texts.Select(t => t.ToString()).Should().Equal(pictures[0].Texts.Select(t => t.ToString()));
		return pictures[0];
	}

	private static string Chain(int nodes) => "flowchart LR\n" + string.Concat(Enumerable.Range(1, nodes - 1).Select(i => $"N{i} --> N{i + 1}\n"));

	[VerifyTest]
	public void AReaderOf25ProjectsSeesWhatAllUseAndWhichTwoUseEachOther()
	{
		var picture = Draw(View + Projects);

		picture.Rows.Should().HaveCount(25);
		picture.Order[^1].Should().Be("Common");
		picture.Counts(ofColumns: true)[^1].Should().Be(24);
		var counts = picture.Texts.Where(t => t.Kind == "stm-matrix-count").ToList();
		counts.Where(t => t.Color != counts[0].Color).SelectMany(t => t.Lines).Should().Equal(["24"]);

		picture.Edges.Where(e => e.EndsWith('*')).Should().Equal(["Members>Loans*"]);
		var usual = picture.Rows[0].Color;
		picture.Rows.Where(r => r.Color != usual).Select(r => r.Id).Should().Equal(["Loans", "Members"]);
		picture.Columns.Where(r => r.Color != usual).Select(r => r.Id).Should().Equal(["Loans", "Members"]);
		picture.Titles.Select(t => t.Lines[0]).Should().Equal(["Lending", "Collection", "Platform"]);
	}

	[VerifyTest]
	[Row("flowchart")]
	[Row("flowchart-elk")]
	[Row("graph")]
	public void TheViewIsNeverTheDefaultAndTheLookMermaidDrawsTheFlowchart(string keyword)
	{
		var source = Projects.Replace("flowchart", keyword, StringComparison.Ordinal);
		var flowchart = Host.RenderSvg(source);
		flowchart.Should().NotContain("stm-matrix");
		flowchart.Should().Be(Host.RenderSvg(source, new RenderOptions { Look = "mermaid" }));

		Host.RenderSvg(View + source).Should().Contain("stm-matrix-cell");
		Host.RenderSvg(View + source, new RenderOptions { Look = "mermaid" }).Should().Be(flowchart);
		Host.RenderSvg($"%% @view matrix @look mermaid\n{source}").Should().Be(flowchart);
	}

	[VerifyTest]
	[Row("%% @view bars\n", "1:10: warning: '@view' takes matrix, and 'bars' is none.")]
	[Row("%% @view\n", "1:4: warning: '@view' takes matrix, and none is given.")]
	[Row("%% @view matrix\n%% @view Matrix\n", "1:4: warning: '@view' is given again on line 2, and the last one counts.|2:10: warning: '@view' takes matrix, and 'Matrix' is none.")]
	public void AnotherViewIsAWarningAndDrawsTheFlowchart(string before, string warnings)
	{
		const string Source = "flowchart LR\n    A --> B\n";
		Host.TryParse(before + Source, out var document, out var diagnostics).Should().BeTrue();

		diagnostics.Select(d => d.ToString()).Should().Equal(warnings.Split('|'));
		Host.RenderSvg(NotNull(document)).Should().Be(Host.RenderSvg(Source));
		Host.Write(document!).Should().StartWith(before.Replace("\n%%", "", StringComparison.Ordinal));
	}

	[VerifyTest]
	[Row("stateDiagram-v2\n    A --> B\n", "A state diagram")]
	[Row("swimlane-beta LR\n    subgraph one\n        A --> B\n    end\n", "A swimlane diagram")]
	[Row("pie\n    \"a\" : 1\n", "A pie chart")]
	public void ATypeWithNoViewWarnsOfIt(string source, string subject)
	{
		Host.TryParse(View + source, out var document, out var diagnostics).Should().BeTrue();

		diagnostics.Select(d => d.ToString()).Single().Should().StartWith($"1:4: warning: {subject} has no word '@view'.");
		Host.RenderSvg(NotNull(document)).Should().Be(Host.RenderSvg(source));
	}

	[VerifyTest]
	public void ATreemapHasNoMatrixAndKeepsItsOwnView()
	{
		Host.TryParse(View + "treemap\n\"A\": 1\n", out _, out var diagnostics).Should().BeTrue();

		diagnostics.Select(d => d.ToString()).Should().Equal(["1:10: warning: '@view' takes bars, and 'matrix' is none."]);
	}

	[VerifyTest]
	public void TheViewIsReadAnywhereAndWrittenOverTheKeyword()
	{
		const string Source = "flowchart TB\n    A --> B\n    %% @view matrix @look calm\n    B --> C\n";
		var written = Host.Write(Host.Parse(Source));

		written.Should().StartWith("%% @view matrix @look calm\nflowchart TB\n");
		Draw(Source, "calm").Order.Should().Equal(["A", "B", "C"]);
		Host.Write(Host.Parse(written)).Should().Be(written);
	}

	[VerifyTest]
	public void AGraphOf60NodesIsAMatrixAndOneOf61Warns()
	{
		Draw(View + Chain(60)).Rows.Should().HaveCount(60);

		Host.TryParse(View + Chain(61), out var document, out var diagnostics).Should().BeTrue();
		diagnostics.Select(d => d.ToString()).Should().Equal(["1:10: warning: '@view matrix' draws 60 nodes at most, and this flowchart has 61, so the flowchart is drawn."]);
		Host.RenderSvg(NotNull(document)).Should().Be(Host.RenderSvg(Chain(61)));
		Host.Write(document!).Should().StartWith(View);
	}

	[VerifyTest]
	public void ADocumentWithMoreNodesThanItsParseSawDrawsTheFlowchart()
	{
		var document = (FlowchartDocument)Host.Parse(View + Chain(60));
		document.Nodes.Add(new FlowchartNode("extra"));

		Host.RenderSvg(document).Should().NotContain("stm-matrix");
	}

	[VerifyTest]
	public void AFlowchartWithNoNodeIsDrawnAsBefore() => Host.RenderSvg(View + "flowchart LR\n").Should().Be(Host.RenderSvg("flowchart LR\n"));

	[VerifyTest]
	[Row("A", "A", "")]
	[Row("A --> B", "A B", "A>B")]
	[Row("C --> B\nB --> A", "C B A", "C>B B>A")]
	[Row("A --> B\nB --> C\nC --> A", "A B C", "A>B B>C C>A*")]
	[Row("A --> B --> C --> D\nD --> B", "A B C D", "A>B B>C C>D D>B*")]
	[Row("A --> A", "A", "A>A*")]
	[Row("A <--> B", "A B", "A>B B>A*")]
	[Row("A <--> A", "A", "A>A*")]
	[Row("A --- B\nB --> C", "A B C", "A>B- B>C")]
	[Row("A --- B --- C --- A", "A B C", "A>B- B>C- C>A*-")]
	[Row("A --- B\nA --> B", "A B", "A>B")]
	[Row("A ~~~ B\nB --> C", "A B C", "B>C")]
	[Row("A --x B\nA --o C\nA ==> D\nA -.-> E", "A B C D E", "A>B A>C A>D A>E")]
	[Row("A --> B\nA --> B\nA -.-> B", "A B", "A>B")]
	public void EachEdgeIsACell(string statements, string order, string cells)
	{
		var picture = Draw($"{View}flowchart LR\n{statements}\n");

		string.Join(' ', picture.Order).Should().Be(order);
		string.Join(' ', picture.Edges).Should().Be(cells);
	}

	[VerifyTest]
	public void ALabelHasANumberedMarkWithItsTextUnderThePicture()
	{
		var picture = Draw($"{View}flowchart LR\nA[Shop] -->|orders| B[\"Stock<br/>room\"]\nB -->|counts| A\nA -->|returns| B\nB --> C\nC -- \"a<br/>b\" --> C\n");

		string.Join(" | ", picture.Edges).Should().Be("A>B 1 | B>A* 2 | B>C | C>C* 3");
		string.Join('|', picture.FrameLines.SkipWhile(t => t != "Shop → Stock room")).Should().Be("Shop → Stock room|orders|returns|Stock room → Shop|counts|C → C|a b");
	}

	[VerifyTest]
	public void ANoteHasItsNumberAtTheNameOrTheCellOfItsPart()
	{
		var picture = Draw($"""
			{View}flowchart LR
			%% @note The group
			subgraph S [The team]
			%% @note The node
			%% @note The node again
			A[Shop]
			B
			end
			%% @note The edge
			A -->|orders| B
			%% @note Only here: The plain edge
			B --> C
			%% @note Another edge
			A --> C
			%% @note Not drawn
			C ~~~ A
			%% @note The last
			C
			""");

		string.Join(" | ", picture.Edges).Should().Be("A>B 4 | A>C 5 | B>C 6");
		string.Join('|', picture.FrameLines.SkipWhile(t => t != "The team")).Should().Be(
			"The team|The group|Shop|The node|Shop|The node again|Shop → B|orders|The edge|Shop → C|Another edge|Only here|The plain edge|C|The last|C and Shop|Not drawn");
		var (shop, team) = (picture.Rows[0], picture.Titles.Single());
		foreach (var (number, name) in new (int, FlowchartMatrixPicture.Box)[] { (1, team), (2, shop), (3, shop), (7, picture.Rows[2]) })
		{
			var mark = picture.Marks.First(m => m.Number == number).Box;
			mark.MiddleY.Should().BeInRange(name.MiddleY - 1, name.MiddleY + 1);
			(mark.Left - name.Right).Should().BeInRange(0, 30);
		}
	}

	[VerifyTest]
	public void TheLongestNameKeepsRoomForItsNumbers()
	{
		var notes = string.Concat(Enumerable.Range(1, 12).Select(i => $"%% @note Text {i}\n"));
		Draw($"{View}flowchart LR\n{notes}A[The page that lists every room with its free days] --> B\n%% @note One\n%% @note Two\nA\n%% @note Three\nsubgraph S[The team that looks after everything a visitor sees]\nB\nend\n")
			.Marks.Should().HaveCount(8);
	}

	[VerifyTest]
	public void TheLegendHasAnEntryForEachSortOfCellThatIsDrawn()
	{
		const string Points = "The row points at the column";
		const string Line = "A line with no arrowhead";
		const string Back = "Points back, which closes a cycle";
		const string LineBack = "A line with no arrowhead that closes a cycle";
		Legend("A --> B").Should().Equal([Points]);
		Legend("A --- B").Should().Equal([Line]);
		Legend("A --> A").Should().Equal([Back]);
		Legend("A --> B --> A --- C\nC --- A").Should().Equal([Points, Line, Back, LineBack]);
		Legend("A & B").Should().BeEmpty();

		static List<string> Legend(string statements) =>
			Draw($"{View}flowchart LR\n{statements}\n").FrameLines;
	}

	[VerifyTest]
	public void ABandKeepsItsRowsTogetherWhereNoEdgeWouldTurnBack()
	{
		// Without the bands, the source's order would mix the two.
		var picture = Draw($"{View}flowchart LR\nsubgraph one [First]\nA1\nA2\nend\nsubgraph two [Second]\nB1\nB2\nend\nB1 --> A1\nB2 --> A2\n");

		picture.Order.Should().Equal(["B1", "B2", "A1", "A2"]);
		picture.Titles.Select(t => t.Lines[0]).Should().Equal(["Second", "First"]);
	}

	[VerifyTest]
	public void ABandIsPartedWhereItsEdgesWouldOtherwiseLookLikeACycle()
	{
		var picture = Draw($"{View}flowchart LR\nsubgraph one [First]\nA1\nA2\nend\nsubgraph two [Second]\nB1\nend\nA1 --> B1 --> A2\n");

		picture.Order.Should().Equal(["A1", "B1", "A2"]);
		picture.Titles.Select(t => t.Lines[0]).Should().Equal(["First", "Second", "First"]);
		picture.Cells.Where(c => c.ClosesCycle).Should().BeEmpty();
	}

	[VerifyTest]
	public void BandsOnOneCycleStayWhole()
	{
		var picture = Draw($"{View}flowchart LR\nsubgraph one [First]\nA1\nA2\nend\nsubgraph two [Second]\nB1\nB2\nend\nA1 --> B1 --> A2 --> B2 --> A1\n");

		picture.Titles.Select(t => t.Lines[0]).Should().Equal(["First", "Second"]);
	}

	[VerifyTest]
	public void ABandStandsInTheBandThatHoldsIt()
	{
		var picture = Draw($"{View}flowchart LR\nsubgraph out [Outer]\nA\nsubgraph in [Inner]\nB --> C\nend\nA --> B\nend\nC --> D\n");

		picture.Titles.Select(t => t.Lines[0]).Should().Equal(["Outer", "Inner"]);
		picture.Titles[1].Left.Should().BeGreaterThan(picture.Titles[0].Left);
		picture.Order.Should().Equal(["A", "B", "C", "D"]);
		picture.Rows[1].Left.Should().BeGreaterThan(picture.Rows[0].Left);
		picture.Rows[0].Left.Should().BeGreaterThan(picture.Rows[3].Left);
	}

	[VerifyTest]
	public void ASubgraphThatAnEdgeEndsAtHasARowOfItsOwnInThePlaceOfItsTitle()
	{
		var picture = Draw($"{View}flowchart LR\nsubgraph team [The team]\nA --> B\nend\nX --> team\nsubgraph none [Nobody]\nend\n");

		picture.Order.Should().Equal(["X", "team", "A", "B", "none"]);
		picture.Titles.Should().BeEmpty();
		picture.Edges.Should().Equal(["X>team", "A>B"]);
	}

	[VerifyTest]
	public void ACollapsedSubgraphIsOneNode()
	{
		const string Source = $"{View}flowchart LR\nsubgraph team [The team]\nA --> B\nend\nX --> A\nB --> Y\n";
		var closed = new FlowchartMatrixPicture(Host.RenderSvg(Source, new RenderOptions { CollapsedGroups = ["team"] }));

		closed.Order.Should().Equal(["X", "team", "Y"]);
		closed.Edges.Should().Equal(["X>team", "team>Y"]);
		Draw(Source + "team@{ view: collapsed }\n").Order.Should().Equal(closed.Order);
	}

	[VerifyTest]
	public void LongNamesWrapAndNoneIsCut()
	{
		var picture = Draw($$"""
			{{View}}flowchart TD
			    subgraph one["The team that looks after everything a visitor to the library sees first"]
			        A["The page that lists every room with its free days"] -->|asks for the days of the next six months| B["`A **service** with a name that *nobody* ever shortened`"]
			        C[Donaudampfschifffahrtselektrizitätenhauptbetriebswerkbauunterbeamtengesellschaft]
			    end
			    B --> C --> A
			    D["#quot;Reports#quot; &amp; more"] --> B
			    E["fa:fa-user"] --> D
			""");

		picture.Columns.Max(c => c.Lines.Count).Should().BeGreaterThan(2);
		picture.Rows.Single(r => r.Id == "B").Lines[0].Should().StartWith("A service with");
		picture.Rows.Single(r => r.Id == "D").Lines.Should().Equal(["\"Reports\" & more"]);
		picture.Rows.Single(r => r.Id == "E").Lines.Should().Equal(["E"]);
	}

	[VerifyTest]
	public void TheFrameHasTheWordsOfTheWholeDiagram()
	{
		var picture = Draw($"---\ntitle: Who uses whom\n---\n{View}%% @subtitle One of each.\n%% @source The code\n%% @leftout The tests\n%% @note Names: as written\nflowchart LR\nA\n");

		string.Join('|', picture.FrameLines).Should().Be("Who uses whom|One of each.|Names|as written|Source: The code|Left out: The tests");
	}

	[VerifyTest]
	public void EveryLookDrawsTheMatrix()
	{
		foreach (var look in StmLook.All)
		{
			Draw(View + Projects, look.Name, look.Background).Rows.Should().HaveCount(25);
		}
	}

	[VerifyTest]
	public void AnAnimationPlaysOnTheFlowchartWithAWarning()
	{
		const string Animated = "---\nanimation: build\n---\n";
		const string Source = "flowchart LR\n    A --> B\n";
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var diagnostics = new List<MermaidDiagnostic>();
			var options = new RenderOptions { Output = output, Diagnostics = diagnostics };
			Host.RenderSvg(Animated + View + Source, options).Should().Be(Host.RenderSvg(Animated + Source, options with { Diagnostics = null }));
			diagnostics.Select(d => d.ToString()).Should().Equal(["4:10: warning: A matrix plays no animation yet, so the flowchart is drawn."]);
		}

		Host.Render(Animated + View + Source, new RenderOptions { Output = SvgOutput.Attributes }).Animation.Should().NotBeNull();
	}

	[VerifyTest]
	public void AnEdgeThatMermaidAnimatesIsAStillCell()
	{
		const string Source = $"{View}flowchart LR\nA e1@--> B\ne1@{{ animate: true }}\n";

		Draw(Source).Edges.Should().Equal(["A>B"]);
		Host.Render(Source, new RenderOptions { Output = SvgOutput.Attributes }).Animation.Should().BeNull();
	}

	[VerifyTest]
	public void TheLayersOfACollapseDrawTheMatrix()
	{
		var options = new RenderOptions { Output = SvgOutput.Attributes };
		const string Source = $"{View}flowchart LR\nA --> B\nsubgraph S [Group]\nB --> C\nend\n";

		var layered = NotNull(CollapseLayers.Render(Host, Source, options));

		layered.FrameAt(layered.Animation!.Duration).Should().Be(Host.RenderSvg(Source, options));
	}

	[VerifyTest]
	public void RandomFlowchartsDrawWithoutAFault() =>
		FlowchartGenerator.Document.Sample(
			document =>
			{
				document.DiagramAnnotations = [new MermaidAnnotation("view", "matrix")];
				_ = Draw(document, string.Join('\n', DocumentDump.Lines(document)));
			},
			iter: 400);

	/// <summary>Graphs up to the largest size, with bands in bands, half of them without a cycle.</summary>
	[VerifyTest]
	public void RandomLargeGraphsHaveEveryEdgeOnItsSide()
	{
		var graph =
			from nodes in Gen.Int[5, 60]
			from edges in Gen.Select(Gen.Int[0, nodes - 1], Gen.Int[0, nodes - 1]).Array[0, nodes * 3]
			from holders in Gen.Int[0, 7].Array[nodes]
			from isSorted in Gen.Bool
			select (nodes, edges, holders, isSorted);
		graph.Sample(
			g =>
			{
				// The groups 1 to 3 hold nodes, 4 and 5 stand in the group 1, and the others are none.
				string Members(int group) => string.Concat(Enumerable.Range(0, g.nodes).Where(i => g.holders[i] == group).Select(i => $"N{i}\n"));
				var source = $"{View}flowchart LR\nsubgraph G1\n{Members(1)}subgraph G4\n{Members(4)}X4\nend\nsubgraph G5\n{Members(5)}X5\nend\nend\nsubgraph G2\n{Members(2)}X2\nend\nsubgraph G3\n{Members(3)}X3\nend\n"
					+ string.Concat(g.edges.Where(e => !g.isSorted || e.Item1 != e.Item2).Select(e => g.isSorted && e.Item1 > e.Item2 ? $"N{e.Item2} --> N{e.Item1}\n" : $"N{e.Item1} --> N{e.Item2}\n"));
				var document = (FlowchartDocument)Host.Parse(source);
				if (FlowchartAnnotations.AsksForMatrix(document) is null)
				{
					return;
				}

				var picture = Draw(document, source);
				if (g.isSorted)
				{
					picture.Cells.Where(c => c.ClosesCycle).Should().BeEmpty(source);
				}
			},
			iter: 150);
	}
}
