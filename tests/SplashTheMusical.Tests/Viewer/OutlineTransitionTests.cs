using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

public class OutlineTransitionTests
{
	private const string Shop = "json\n{\"name\": \"Harbour\", \"address\": {\"street\": \"12 Harbour Rd\", \"city\": \"Lund\"}, \"tags\": [\"books\", \"coffee\"], \"open\": true}\n";

	private static (DiagramLevel Before, DiagramLevel After, OutlinePlan Plan) Play(OutlineViewer viewer, string row)
	{
		var before = viewer.State.Level;
		viewer.Click(row);
		return (before, viewer.State.Level, OutlineTransition.Plan(before, viewer.State.Level));
	}

	[VerifyTest]
	public void ARowThatOpensMovesTheRowsUnderItDownAndThenShowsItsOwn()
	{
		var (_, _, plan) = Play(new OutlineViewer(Shop, []), "address");

		// Four rows of 28 under a head of 44, and two more when the address is open.
		VerifyEquivalent(plan.Still, new[] { new ViewerRect(1, 1, 638, 99) });
		VerifyEquivalent(plan.Bands, new[]
		{
			new OutlineBand(OutlineBandKind.Appear, new ViewerRect(1, 100, 638, 56), new ViewerRect(1, 100, 638, 56), 0, 1, OutlineTransition.EnterBegin, OutlineTransition.Duration),
			new OutlineBand(OutlineBandKind.Move, new ViewerRect(1, 100, 638, 55), new ViewerRect(1, 156, 638, 55), 1, 1, 0, OutlineTransition.Duration),
		});
		(plan.FromHeight, plan.ToHeight).Should().Be((156.0, 212.0));
	}

	[VerifyTest]
	public void ARowThatClosesTakesItsRowsAwayAndMovesTheRowsUnderItUp()
	{
		var (_, _, plan) = Play(new OutlineViewer(Shop, ["address"]), "address");

		VerifyEquivalent(plan.Still, new[] { new ViewerRect(1, 1, 638, 99) });
		VerifyEquivalent(plan.Bands, new[]
		{
			new OutlineBand(OutlineBandKind.Leave, new ViewerRect(1, 100, 638, 56), new ViewerRect(1, 100, 638, 56), 1, 0, 0, OutlineTransition.LeaveEnd),
			new OutlineBand(OutlineBandKind.Move, new ViewerRect(1, 156, 638, 55), new ViewerRect(1, 100, 638, 55), 1, 1, 0, OutlineTransition.Duration),
		});
		(plan.FromHeight, plan.ToHeight).Should().Be((212.0, 156.0));
	}

	[VerifyTest]
	public void TheLastRowThatOpensMovesNothing()
	{
		var (_, _, plan) = Play(new OutlineViewer("json\n{\"name\": \"Harbour\", \"tags\": [\"books\"]}\n", []), "tags");

		plan.Bands.Select(b => b.Kind).Should().Equal([OutlineBandKind.Appear]);
		VerifyEquivalent(plan.Still, new[] { new ViewerRect(1, 1, 638, 99) });
	}

	/// <summary>The rows the address gives back go to the orders, whose <c>…</c> row and the rows under it stay at the foot of the full frame.</summary>
	[VerifyTest]
	public void InAFullFrameTheRowsACutBranchGainsAppearAndWhatIsUnderThemStays()
	{
		var (before, after, plan) = Play(new OutlineViewer(OutlineViewer.Corpus("json-orders.data")), "address");

		plan.Bands.Select(b => b.Kind).Should().Equal([OutlineBandKind.Leave, OutlineBandKind.Appear, OutlineBandKind.Move]);
		plan.Still.Should().HaveCount(2);
		var rest = after.Outline!.Rows.Single(r => r.Mark == DiagramOutlineMark.More).Box;
		rest.Should().Be(before.Outline!.Rows.Single(r => r.Mark == DiagramOutlineMark.More).Box);
		plan.Still[1].Y.Should().Be(rest.Y);
		plan.FromHeight.Should().Be(plan.ToHeight);
	}

	[VerifyTest]
	public void ThePagerMovesWithTheFootOfTheFrame()
	{
		var viewer = new OutlineViewer("---\nconfig:\n  data:\n    focus: items\n---\n" + OutlineViewer.Corpus("json-paging.data").Split("---\n")[2]);
		viewer.Draw(viewer.State.NextPage());

		var (before, after, plan) = Play(viewer, "items > 19");

		plan.Bands.Select(b => b.Kind).Should().Equal([OutlineBandKind.Appear, OutlineBandKind.Move]);
		plan.Bands[1].From.Should().Be(new ViewerRect(1, before.Outline!.Height - 28, 638, 27));
		plan.Bands[1].To.Should().Be(new ViewerRect(1, after.Outline!.Height - 28, 638, 27));
	}

	/// <summary>Clicks a row of a corpus case, or of a source below, and clicks it again where it is still open or opens in place.</summary>
	/// <param name="open">The open rows, joined by commas, and <c>-</c> for none given.</param>
	[VerifyTest]
	[Row("shop", "", "address")]
	[Row("shop", "", "tags")]
	[Row("shop", "-", "address")]
	[Row("shop", "-", "tags")]
	[Row("json-orders.data", "-", "address")]
	[Row("json-orders.data", "-", "orders")]
	[Row("json-orders.data", "", "orders")]
	[Row("yaml-alias.data", "-", "services")]
	[Row("yaml-alias.data", "-", "x-service")]
	[Row("cut above", "b,a", "b")]
	public void EveryRowIsWhereThePlanPutsItAndEveryMotionIsWithinTheBudget(string source, string open, string row)
	{
		var text = source switch
		{
			"shop" => Shop,
			"cut above" => "json\n{\"a\": [1, 2, 3, 4, 5, 6, 7, 8, 9], \"b\": [1, 2, 3]}\n",
			_ => OutlineViewer.Corpus(source),
		};
		var viewer = new OutlineViewer(text, open == "-" ? null : open.Split(',', StringSplitOptions.RemoveEmptyEntries));
		for (var turn = 0; turn < 2; turn++)
		{
			var level = viewer.State.Level;
			if (turn == 1 && !level.Outline!.Rows.Any(r => r.Trail == row && r.Mark is (DiagramOutlineMark.Open or DiagramOutlineMark.Close)))
			{
				return;
			}

			var (before, after, plan) = Play(viewer, row);
			plan.Bands.Should().NotBeEmpty();
			plan.FromHeight.Should().Be(before.Outline!.Height);
			plan.ToHeight.Should().Be(after.Outline!.Height);
			foreach (var band in plan.Bands)
			{
				band.Begin.Should().BeLessThanOrEqualTo(0.1);
				band.End.Should().BeLessThanOrEqualTo(0.3);
				(band.To.Width, band.To.Height).Should().Be((band.From.Width, band.From.Height));
				band.To.Height.Should().BeGreaterThan(0);
			}

			string Key(DiagramOutlineRow r) => r.Trail + (r.Mark == DiagramOutlineMark.More ? " …" : "");
			var olds = before.Outline.Rows.ToDictionary(Key, r => r.Box);
			var news = after.Outline.Rows.ToDictionary(Key, r => r.Box);
			foreach (var (key, box) in news)
			{
				var at = Middle(box);
				if (!olds.TryGetValue(key, out var old))
				{
					plan.Bands.Should().Contain(b => b.Kind == OutlineBandKind.Appear && b.To.Contains(320, at));
				}
				else if (old == box)
				{
					plan.Still.Should().Contain(s => s.Contains(320, at));
				}
				else
				{
					plan.Bands.Should().Contain(b => b.Kind == OutlineBandKind.Move && b.To.Contains(320, at) && b.From.Contains(320, Middle(old)) && Math.Abs(b.To.Y - b.From.Y - (box.Y - old.Y)) < 0.001);
				}
			}

			foreach (var (key, box) in olds)
			{
				plan.Bands.Any(b => b.Kind == OutlineBandKind.Leave && b.From.Contains(320, Middle(box))).Should().Be(!news.ContainsKey(key));
			}

			// The boxes of the new drawing fill it, without a gap and with none over another.
			var boxes = plan.Still.Concat(plan.Bands.Where(b => b.Kind != OutlineBandKind.Leave).Select(b => b.To)).OrderBy(b => b.Y).ToList();
			boxes[0].Y.Should().Be(1);
			for (var i = 1; i < boxes.Count; i++)
			{
				boxes[i].Y.Should().BeApproximately(boxes[i - 1].Bottom, 1.001);
				boxes[i].Y.Should().BeGreaterThanOrEqualTo(boxes[i - 1].Bottom - 0.001);
			}

			boxes[^1].Bottom.Should().BeApproximately(after.Outline.Height - 1, 1.001);
		}
	}

	[VerifyTest]
	public void AMoveToAnotherTopOrPageHasNoBandsAndADrillHasNoSlidesForARowInPlace()
	{
		var viewer = new OutlineViewer(OutlineViewer.Corpus("json-orders.data"));
		var root = viewer.State.Level;
		viewer.Click("orders", DiagramOutlineMark.More);
		var orders = viewer.State.Level;
		viewer.Draw(viewer.State.NextPage());

		var down = OutlineTransition.Plan(root, orders);

		down.Bands.Should().BeEmpty();
		VerifyEquivalent(down.Still, new[] { new ViewerRect(1, 1, 638, orders.Outline!.Height - 2) });
		OutlineTransition.Plan(orders, viewer.State.Level).Bands.Should().BeEmpty();
		OutlineTransition.Plan(orders with { Outline = null }, orders with { Outline = null }).ToHeight.Should().Be(orders.Height);
		DrillTransition.Plan(DrillMoveKind.Down, root, orders).Slides.Should().HaveCount(4);
		DrillTransition.Plan(DrillMoveKind.OpenRow, root, root).Slides.Should().BeEmpty();
	}

	private static double Middle(DiagramBox box) => box.Y + (box.Height / 2);
}
