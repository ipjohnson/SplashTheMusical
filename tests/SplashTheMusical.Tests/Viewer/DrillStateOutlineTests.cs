using SplashTheMusical.Tests.OpenApi;
using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

/// <summary>The open rows of <see cref="DrillState"/>, over renders of data documents.</summary>
public class DrillStateOutlineTests
{
	private const string Shop = "json\n{\"name\": \"Harbour\", \"address\": {\"street\": \"12 Harbour Rd\", \"geo\": {\"lat\": 55.7, \"lon\": 13.2}}, \"tags\": [\"books\", \"coffee\"]}\n";

	[VerifyTest]
	public void TheStateHasTheListOfTheDrawingTheDefaultListIncluded()
	{
		new OutlineViewer(Shop).State.OpenRows.Should().Equal(["address", "tags", "address > geo"]);
		new OutlineViewer(Shop, ["tags"]).State.OpenRows.Should().Equal(["tags"]);
		new OutlineViewer(Shop, []).State.OpenRows.Should().BeEmpty();
	}

	[VerifyTest]
	public void AClickOnPlusShowsTheRowsUnderTheRowAndOneOnMinusHidesThem()
	{
		var viewer = new OutlineViewer(Shop, ["tags"]);

		var open = viewer.Click("address");

		(open.Kind, open.Focus, open.Page, open.Filter, open.Depth, open.Row).Should().Be((DrillMoveKind.OpenRow, "", 0, null, 0, "address"));
		open.OpenRows!.Should().Equal(["tags", "address"]);
		viewer.Lines().Should().Equal(["0 None name", "0 Close address", "1 None address > street", "1 Open address > geo", "0 Close tags", "1 None tags > 0", "1 None tags > 1"]);

		var close = viewer.Click("tags");

		(close.Kind, close.Focus, close.Row).Should().Be((DrillMoveKind.CloseRow, "", "tags"));
		close.OpenRows!.Should().Equal(["address"]);
		viewer.Lines().Should().Equal(["0 None name", "0 Close address", "1 None address > street", "1 Open address > geo", "0 Open tags"]);
	}

	[VerifyTest]
	public void ClosingARowAndOpeningItAgainGivesTheDrawingFromBefore()
	{
		var viewer = new OutlineViewer(Shop);
		var before = viewer.Svg;

		viewer.Click("address").OpenRows!.Should().Equal(["tags", "address > geo"]);
		viewer.Svg.Should().NotBe(before);
		viewer.Click("address");

		viewer.Svg.Should().Be(before);
	}

	/// <summary>Three rows and five in a frame of seven: the order of the list decides which of them is cut.</summary>
	[VerifyTest]
	public void ARowClosedAndOpenedAgainTakesItsRowsBeforeTheOthersAsItDid()
	{
		var viewer = new OutlineViewer("---\nconfig:\n  data:\n    rows: 9\n---\njson\n{\"a\": [1, 2, 3], \"b\": [1, 2, 3, 4, 5]}\n");
		var before = viewer.Svg;
		viewer.Lines().Should().Contain("1 More b");

		viewer.Click("a");
		viewer.Lines().Should().NotContain("1 More b");
		viewer.Click("a").OpenRows!.Should().Equal(["a", "b"]);

		viewer.Svg.Should().Be(before);
	}

	/// <summary>The rows a closed row gives back may all go to a branch that was cut, and the closed row is then drawn with <c>›</c>.</summary>
	[VerifyTest]
	public void ARowClosedInAFullFrameOpensAgainByItsTrailWhenItsMarkMakesItTheTop()
	{
		var viewer = new OutlineViewer(OutlineViewer.Corpus("json-orders.data"));
		var before = viewer.Svg;
		viewer.Click("address");
		viewer.Row("address").Mark.Should().Be(DiagramOutlineMark.Top);

		NotNull(viewer.State.Click(viewer.Row("address").Id)).Kind.Should().Be(DrillMoveKind.Down);
		viewer.State.OpenInPlace("staff").Should().BeNull();
		viewer.Draw(viewer.State.OpenInPlace("address"));

		viewer.Svg.Should().Be(before);
		viewer.State.OpenInPlace("address").Should().BeNull();
	}

	[VerifyTest]
	public void ACloseFindsARowTheListWritesAnotherWay()
	{
		var viewer = new OutlineViewer("yaml\nbase: &base\n  port: 80\n  host: { name: web }\nweb: *base\n", ["base>host", " base ", "*base"]);
		viewer.Lines().Should().Contain("0 Close base");

		viewer.Click("base").OpenRows!.Should().Equal(["base > host", "*base"]);

		viewer.Lines().Should().Equal(["0 Open base", "0 Open web"]);
	}

	[VerifyTest]
	public void AClickOnAChevronOrOnARowThatCountsTheRestMakesThatBranchTheTop()
	{
		var viewer = new OutlineViewer(OutlineViewer.Corpus("json-orders.data"));
		var open = viewer.State.OpenRows!;

		var rest = NotNull(viewer.State.Click(viewer.Row("orders", DiagramOutlineMark.More).Id));
		var staff = NotNull(viewer.State.Click(viewer.Row("staff").Id));

		(rest.Kind, rest.Focus, rest.Page, rest.Depth, rest.Row).Should().Be((DrillMoveKind.Down, "orders", 0, 1, null));
		rest.OpenRows!.Should().Equal(open);
		(staff.Kind, staff.Focus, staff.Depth).Should().Be((DrillMoveKind.Down, "staff", 1));
		viewer.Draw(rest);
		viewer.State.Level.Focus.Should().Be("orders");
		viewer.State.Depth.Should().Be(1);
		viewer.State.OpenRows!.Should().Equal(open);
	}

	[VerifyTest]
	public void ARowBelowTheTopsOwnRowsGoesDownMoreThanOneLevel()
	{
		var items = string.Join(", ", Enumerable.Range(0, 40));
		var viewer = new OutlineViewer($"json\n{{\"shop\": {{\"orders\": [{items}], \"tags\": [\"books\", \"tea\"]}}}}\n");

		var rest = NotNull(viewer.State.Click(viewer.Row("shop > orders", DiagramOutlineMark.More).Id));
		var tags = NotNull(viewer.State.Click(viewer.Row("shop > tags").Id));

		(rest.Focus, rest.Depth).Should().Be(("shop > orders", 2));
		(tags.Focus, tags.Depth).Should().Be(("shop > tags", 2));
		viewer.Draw(rest);
		viewer.State.Depth.Should().Be(2);
		viewer.State.Stops[0].OpenRows!.Should().Equal(["shop", "shop > orders"]);
		viewer.State.Stops[1].OpenRows.Should().BeNull();

		// The level between them was never drawn, so it is drawn with the rows that are open.
		viewer.Draw(viewer.State.Up());
		viewer.State.Level.Focus.Should().Be("shop");
		viewer.Row("shop > orders").Mark.Should().Be(DiagramOutlineMark.Close);
	}

	[VerifyTest]
	public void AMoveBackUpOpensTheRowsThatWereOpenBeforeTheDrill()
	{
		var viewer = new OutlineViewer(OutlineViewer.Corpus("json-orders.data"));
		var before = viewer.Svg;
		viewer.Click("orders", DiagramOutlineMark.More);

		viewer.Draw(viewer.State.Up());

		viewer.Svg.Should().Be(before);
	}

	[VerifyTest]
	public void AMoveBackUpKeepsWhatWasOpenedBelowAfterTheRowsThatWereOpen()
	{
		var viewer = new OutlineViewer("json\n{\"list\": [[1, 2], [3, 4]], \"more\": [5, 6]}\n", ["list", "list > 0"]);
		var before = viewer.Svg;
		viewer.Draw(new DrillMove(DrillMoveKind.Down, "list", 0, null, 1) { OpenRows = viewer.State.OpenRows });
		viewer.Click("list > 0");
		viewer.Draw(viewer.State.Up());
		viewer.Svg.Should().Be(before);

		viewer.Draw(new DrillMove(DrillMoveKind.Down, "list", 0, null, 1) { OpenRows = viewer.State.OpenRows });
		viewer.Click("list > 1");
		viewer.Click("list > 0");
		viewer.Draw(viewer.State.ToCrumb(0));

		viewer.State.OpenRows.Should().Equal(["list", "list > 0", "list > 1"]);
		viewer.Row("list > 1").Mark.Should().Be(DiagramOutlineMark.Close);
	}

	[VerifyTest]
	public void APageKeepsTheListAndTheRowsOfItsLastPageOpenInPlace()
	{
		var viewer = new OutlineViewer(OutlineViewer.Corpus("json-paging.data"));
		viewer.State.Depth.Should().Be(1);
		viewer.Draw(viewer.State.Click(viewer.State.Level.SvgId + "-page-next"));

		viewer.Click("items > 12");

		viewer.State.Level.Page.Should().Be(1);
		viewer.Row("items > 12").Mark.Should().Be(DiagramOutlineMark.Close);
		var open = viewer.State.OpenRows!;
		NotNull(viewer.State.PreviousPage()).OpenRows!.Should().Equal(open);
		viewer.Draw(viewer.State.PreviousPage());
		viewer.Draw(viewer.State.NextPage());
		viewer.Row("items > 12").Mark.Should().Be(DiagramOutlineMark.Close);
	}

	[VerifyTest]
	public void TheMovesByIndexAndByTrailAreThoseOfAClick()
	{
		var viewer = new OutlineViewer(Shop, ["tags"]);
		var state = viewer.State;

		NotNull(state.Open(1)).OpenRows!.Should().Equal(NotNull(state.Click(viewer.Row("address").Id)).OpenRows!);
		NotNull(state.OpenInPlace("address")).OpenRows!.Should().Equal(["tags", "address"]);
		NotNull(state.Close(2)).OpenRows!.Should().BeEmpty();
		NotNull(state.CloseInPlace("tags")).Row.Should().Be("tags");
		state.RowAt("tags > 1").Should().Be(4);

		// Each of these moves nothing: a leaf, a row that is open, a closed one, a row not shown and no row.
		state.Open(0).Should().BeNull();
		state.Open(2).Should().BeNull();
		state.Open(5).Should().BeNull();
		state.Close(1).Should().BeNull();
		state.Close(-1).Should().BeNull();
		state.Close(5).Should().BeNull();
		state.OpenInPlace("tags").Should().BeNull();
		state.OpenInPlace("address > geo").Should().BeNull();
		state.CloseInPlace("address").Should().BeNull();
		state.CloseInPlace("nowhere").Should().BeNull();
		state.Click(viewer.Row("name").Id).Should().BeNull();
		state.RowAt("nowhere").Should().Be(-1);
	}

	[VerifyTest]
	public void ARowTheRuleGaveNoRowsIsInTheListAndShownAsTheDrawingShowsIt()
	{
		var viewer = new OutlineViewer(OutlineViewer.Corpus("json-orders.data"));
		var move = new DrillMove(DrillMoveKind.OpenRow, "", 0, null, 0) { Row = "staff", OpenRows = [.. viewer.State.OpenRows!, "staff"] };

		viewer.Draw(move);

		viewer.State.OpenRows.Should().Equal(["address", "orders", "staff"]);
		viewer.Row("staff").Mark.Should().Be(DiagramOutlineMark.Top);
	}

	[VerifyTest]
	public void AnUpMarkGoesToTheOpenRowItRefersTo()
	{
		DiagramOutlineRow Row(string trail, int indent, DiagramOutlineMark mark, string? focus) => new(trail, trail, indent, mark, "d-row-" + indent, new DiagramBox(0, 72 + (28 * indent), 640, 28), focus);
		DiagramOutlineRow[] rows = [Row("branch", 0, DiagramOutlineMark.Close, null), Row("branch > desk", 1, DiagramOutlineMark.Close, null), Row("branch > desk > at", 2, DiagramOutlineMark.Up, "branch")];
		var level = new DiagramLevel("d", "", [new DiagramCrumb("root", "", 0)], [new("branch", "branch"), new("desk", "branch > desk"), new("at", "branch")], [], -1, 0, 1, 12, 640, 436, 28)
		{
			Outline = new DiagramOutline(rows, ["branch", "branch > desk"], new DiagramBox(0, 0, 640, 44), 128),
		};

		var move = NotNull(DrillState.From(level).Click("d-row-2"));

		(move.Kind, move.Focus, move.Depth).Should().Be((DrillMoveKind.Down, "branch", 1));
	}

	[VerifyTest]
	public void TheFrameOfAnOutlineIsAtItsMostHeightWhateverIsOpen()
	{
		var viewer = new OutlineViewer(Shop, []);
		var frame = viewer.State.Frame;
		viewer.Click("address");

		frame.Should().Be(new ViewerRect(0, 0, 640, 436));
		viewer.State.Frame.Should().Be(frame);
	}

	[VerifyTest]
	public void ALevelDrawnAloneHasNoOpenRowsAndItsMovesSayNothingOfThem()
	{
		foreach (var source in new[] { OpenApiCorpus.Source("plans.yaml"), "---\nconfig:\n  data:\n    view: levels\n---\n" + Shop })
		{
			var viewer = new OutlineViewer(source);
			var row = Enumerable.Range(0, viewer.State.Level.Rows.Count).First(viewer.State.Opens);
			var focus = viewer.State.Level.Rows[row].Focus!;

			viewer.State.OpenRows.Should().BeNull();
			viewer.State.Close(row).Should().BeNull();
			viewer.State.OpenInPlace(focus).Should().BeNull();
			viewer.State.Open(row).Should().Be(new DrillMove(DrillMoveKind.Down, focus, 0, null, 1));
			viewer.Draw(viewer.State.Open(row));
			viewer.State.Up().Should().Be(new DrillMove(DrillMoveKind.Up, "", 0, viewer.State.Stops[0].Filter, 0));
		}
	}

	[VerifyTest]
	public void TheRequestKeepsItsOwnListWhenTheMoveHasNone()
	{
		string[] list = ["tags"];
		var request = new ViewerRequest { OpenRows = list };

		new DrillMove(DrillMoveKind.Down, "a", 0, null, 1).Request(request).OpenRows!.Should().Equal(list);
		new DrillMove(DrillMoveKind.Down, "a", 0, null, 1) { OpenRows = [] }.Request(request).OpenRows!.Should().BeEmpty();
	}

	[VerifyTest]
	public void TheOptionsOfADrawingHoldTheOpenRowsAndDrawItAgain()
	{
		var document = Mermaid.Default.Parse(Shop);

		var drawing = ViewerRender.Draw(Mermaid.Default, Shop, document, new ViewerRequest { OpenRows = ["tags"] }, new RenderOptions { OpenRows = ["address"] });
		var kept = ViewerRender.Draw(Mermaid.Default, Shop, document, new ViewerRequest(), new RenderOptions { OpenRows = ["address"] });

		drawing.Options.OpenRows!.Should().Equal(["tags"]);
		Mermaid.Default.RenderSvg(document, drawing.Options).Should().Be(drawing.Rendered.Svg);
		NotNull(kept.Level).Outline!.OpenRows.Should().Equal(["address"]);
	}
}
