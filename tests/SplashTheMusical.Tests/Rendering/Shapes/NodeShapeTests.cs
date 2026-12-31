using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Tests.Rendering.Shapes;

public class NodeShapeTests
{
	private sealed class FixedLabel(double width, double height) : IShapeLabelMeasurer
	{
		public ShapeLabel Measure(double? nodeWidth, bool ignoreMinWidth) => new(width, height, html: true);
	}

	private static ShapeNode Node(ShapeLook look = ShapeLook.Classic, double width = 120, double height = 24) =>
		new() { Label = new FixedLabel(width, height), Look = look, Padding = 15 };

	public static IEnumerable<(string Handler, string Look)> EveryShapeInEveryLook() =>
		from shape in NodeShapes.All
		from look in new[] { "classic", "neo", "handDrawn" }
		select (shape.Handler, look);

	[VerifyTest]
	[RowSource(nameof(EveryShapeInEveryLook))]
	public void EveryShapeDrawsAnOutlineThatEdgesMeetOnItsBox(string handler, string look)
	{
		var geometry = NodeShapes.ForHandler(handler)!.Draw(Node(look switch
		{
			"neo" => ShapeLook.Neo,
			"handDrawn" => ShapeLook.HandDrawn,
			_ => ShapeLook.Classic,
		}));

		geometry.Width.Should().BeGreaterThan(0);
		geometry.Height.Should().BeGreaterThan(0);
		geometry.Elements.Should().NotBeEmpty();
		foreach (var far in new ShapePoint[] { new(1000, 0), new(-1000, 0), new(0, 1000), new(0, -1000), new(700, 700) })
		{
			var hit = geometry.IntersectFrom(new ShapePoint(0, 0), far);
			Math.Abs(hit.X).Should().BeLessThanOrEqualTo(geometry.Width / 2 + 0.5, $"{handler} towards {far.Fields()}");
			Math.Abs(hit.Y).Should().BeLessThanOrEqualTo(geometry.Height / 2 + 0.5, $"{handler} towards {far.Fields()}");
			if (handler != "hourglass")
			{
				// The hourglass's outline crosses itself at the centre, where a horizontal edge meets it.
				(Math.Abs(hit.X) + Math.Abs(hit.Y)).Should().BeGreaterThan(0, $"{handler} towards {far.Fields()}");
			}
		}
	}

	[VerifyTest]
	public void TheRectFitsItsLabelAndMeetsEdgesOnItsSides()
	{
		var geometry = NodeShapes.Find("rect")!.Draw(Node());

		Math.Abs(geometry.Width - 180).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(geometry.Height - 54).Should().BeLessThanOrEqualTo(1e-9);
		geometry.LabelTranslate.Fields().Should().Be((-60, -12));
		geometry.IntersectFrom(new ShapePoint(100, 50), new ShapePoint(300, 50)).Fields().Should().Be((190, 50));
		geometry.IntersectFrom(new ShapePoint(100, 50), new ShapePoint(100, -100)).Fields().Should().Be((100, 23));
	}

	[VerifyTest]
	public void TheNeoLookPadsTheRectWithItsOwnPaddings()
	{
		var geometry = NodeShapes.Find("rect")!.Draw(Node(ShapeLook.Neo, height: 21));

		Math.Abs(geometry.Width - 152).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(geometry.Height - 45).Should().BeLessThanOrEqualTo(1e-9);
	}

	[VerifyTest]
	public void TheHexagonMeetsAHorizontalEdgeAtItsPoint()
	{
		var geometry = NodeShapes.Find("hex")!.Draw(Node());
		var m = (24 + 15) / 4.0;

		Math.Abs(geometry.Width - (120 + 2 * m + 15)).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(geometry.IntersectFrom(new ShapePoint(0, 0), new ShapePoint(500, 0)).X - (geometry.Width / 2)).Should().BeLessThanOrEqualTo(1e-9);
	}

	[VerifyTest]
	public void TheDiamondMeetsEdgesOnItsSides()
	{
		var geometry = NodeShapes.Find("diam")!.Draw(Node());
		var s = 120 + 15 + 24 + 15;
		var hit = geometry.IntersectFrom(new ShapePoint(0, 0), new ShapePoint(300, 100));

		Math.Abs(geometry.Width - s).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs((Math.Abs(hit.X) + Math.Abs(hit.Y)) - (s / 2.0)).Should().BeLessThanOrEqualTo(1e-9);
	}

	[VerifyTest]
	public void TheCircleMeetsEdgesAtItsRadius()
	{
		var geometry = NodeShapes.Find("circle")!.Draw(Node(width: 30, height: 40));
		var radius = 25 + 7.5;
		var hit = geometry.IntersectFrom(new ShapePoint(10, 10), new ShapePoint(110, 110));

		Math.Abs(geometry.Width - (2 * radius)).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(Math.Sqrt((hit.X - 10) * (hit.X - 10) + (hit.Y - 10) * (hit.Y - 10)) - radius).Should().BeLessThanOrEqualTo(1e-9);
	}

	[VerifyTest]
	public void TheCylinderIsAsTallAsItsSidesAndBothRims()
	{
		var geometry = NodeShapes.Find("database")!.Draw(Node());
		var w = 120 + 15.0;
		var ry = w / 2 / (2.5 + w / 50);
		var h = 24 + 15 + ry;
		var top = geometry.IntersectFrom(new ShapePoint(0, 0), new ShapePoint(0, -500));

		Math.Abs(geometry.Width - w).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(geometry.Height - (h + 2 * ry)).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(top.Y - (-geometry.Height / 2)).Should().BeLessThanOrEqualTo(1e-9);
	}

	[VerifyTest]
	public void ShapesWithoutALabelMeasureNone()
	{
		foreach (var name in new[] { "f-circ", "fork", "bolt", "cross-circ", "sm-circ", "fr-circ" })
		{
			NodeShapes.Find(name)!.Draw(Node()).Label.Should().BeNull();
		}
	}

	[VerifyTest]
	public void ANameOutsideTheTableFindsNoShape()
	{
		NodeShapes.Find("hexagonal").Should().BeNull();
		NodeShapes.Find("classBox").Should().BeNull();
		NodeShapes.Handler("classBox").Should().Be("classBox");
	}
}
