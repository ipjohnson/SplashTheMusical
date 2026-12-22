using CsCheck;
using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

public class CameraTests
{
	private static readonly ViewerRect Diagram = new(0, -49.294921875, 1026.96875, 150.44362075975835);
	private static readonly ViewerSize Viewport = new(800, 600);
	private static readonly CameraLimits Limits = CameraLimits.Default;

	private static void Near(double actual, double expected) => actual.Should().BeApproximately(expected, 1e-9);

	[VerifyTest]
	public void FitShowsTheWholeDiagramCentredInsideThePadding()
	{
		var camera = Camera.Fit(Diagram, Viewport, 20, Limits);

		Near(camera.Scale, 760 / Diagram.Width);
		var topLeft = camera.ToScreen(Diagram.X, Diagram.Y);
		var bottomRight = camera.ToScreen(Diagram.Right, Diagram.Bottom);
		Near(topLeft.X, 20);
		Near(bottomRight.X, 780);
		Near(topLeft.Y + bottomRight.Y, 600);
		topLeft.Y.Should().BeGreaterThanOrEqualTo(20);
	}

	[VerifyTest]
	public void FitOfATallBoxIsHeldByItsHeight()
	{
		var camera = Camera.Fit(new ViewerRect(10, 10, 100, 1000), Viewport, 50, Limits);

		Near(camera.Scale, 0.5);
		Near(camera.ToScreen(10, 10).Y, 50);
		Near(camera.ToScreen(60, 510).X, 400);
	}

	[VerifyTest]
	public void FitGoesUnderTheLeastScaleToShowTheWholeBoxAndStopsAtTheGreatest()
	{
		Near(Camera.Fit(new ViewerRect(0, 0, 80000, 10), Viewport, 0, Limits).Scale, 0.01);
		Camera.Fit(new ViewerRect(0, 0, 2, 2), Viewport, 0, Limits).Scale.Should().Be(8);
	}

	[VerifyTest]
	public void FitOfALineOrAPointOrNoRoom()
	{
		Near(Camera.Fit(new ViewerRect(0, 0, 400, 0), Viewport, 0, Limits).Scale, 2);
		Near(Camera.Fit(new ViewerRect(0, 0, 0, 300), Viewport, 0, Limits).Scale, 2);
		var point = Camera.Fit(new ViewerRect(5, 5, 0, 0), Viewport, 0, Limits);
		point.Scale.Should().Be(1);
		Near(point.ToScreen(5, 5).X, 400);
		Camera.Fit(Diagram, new ViewerSize(30, 30), 20, Limits).Scale.Should().Be(Limits.MinScale);
	}

	[VerifyTest]
	public void AZoomKeepsThePointUnderThePointer()
	{
		var camera = Camera.Fit(Diagram, Viewport, 20, Limits);
		var under = camera.ToDiagram(250, 130);

		var zoomed = camera.ZoomAbout(1.5, 250, 130, Limits);

		Near(zoomed.Scale, camera.Scale * 1.5);
		var after = zoomed.ToScreen(under.X, under.Y);
		Near(after.X, 250);
		Near(after.Y, 130);
	}

	[VerifyTest]
	public void AnyZoomInsideTheLimitsKeepsThePointUnderThePointer()
	{
		Gen.Select(Gen.Double[0.2, 4], Gen.Double[-500, 1500], Gen.Double[-500, 1500], Gen.Double[0.5, 2], Gen.Double[0, 800], Gen.Double[0, 600])
			.Sample((scale, offsetX, offsetY, factor, x, y) =>
			{
				var camera = new Camera(scale, offsetX, offsetY);
				var under = camera.ToDiagram(x, y);
				var after = camera.ZoomAbout(factor, x, y, Limits).ToScreen(under.X, under.Y);
				after.X.Should().BeApproximately(x, 1e-6);
				after.Y.Should().BeApproximately(y, 1e-6);
			});
	}

	[VerifyTest]
	public void AZoomStopsAtTheLimits()
	{
		var camera = new Camera(6, 0, 0);

		camera.ZoomAbout(2, 0, 0, Limits).Scale.Should().Be(8);
		new Camera(0.15, 0, 0).ZoomAbout(0.5, 0, 0, Limits).Scale.Should().Be(0.1);
		new Camera(8, 0, 0).ZoomAbout(2, 0, 0, Limits).Should().Be(new Camera(8, 0, 0));
	}

	[VerifyTest]
	public void AScalePastALimitMovesOnlyTowardTheLimits()
	{
		var fitted = new Camera(0.01, 0, 0);

		Near(fitted.ZoomAbout(1.25, 0, 0, Limits).Scale, 0.0125);
		fitted.ZoomAbout(0.5, 0, 0, Limits).Scale.Should().Be(0.01);
		new Camera(12, 0, 0).ZoomAbout(2, 0, 0, Limits).Scale.Should().Be(12);
		new Camera(12, 0, 0).ZoomAbout(0.5, 0, 0, Limits).Scale.Should().Be(6);
	}

	[VerifyTest]
	public void AFactorThatIsNotAPositiveNumberChangesNothing()
	{
		var camera = new Camera(2, 3, 4);

		camera.ZoomAbout(0, 1, 1, Limits).Should().Be(camera);
		camera.ZoomAbout(-1, 1, 1, Limits).Should().Be(camera);
		camera.ZoomAbout(double.NaN, 1, 1, Limits).Should().Be(camera);
		camera.ZoomAbout(double.PositiveInfinity, 1, 1, Limits).Should().Be(camera);
		camera.ScaleAbout(double.NaN, 1, 1, Limits).Should().Be(camera);
	}

	[VerifyTest]
	public void ScaleAboutSetsTheScaleAboutAPointWithinTheLimits()
	{
		var camera = Camera.Fit(Diagram, Viewport, 20, Limits);
		var middle = camera.ToDiagram(400, 300);

		var actual = camera.ScaleAbout(1, 400, 300, Limits);

		actual.Scale.Should().Be(1);
		Near(actual.ToScreen(middle.X, middle.Y).X, 400);
		Near(actual.ToScreen(middle.X, middle.Y).Y, 300);
		camera.ScaleAbout(100, 400, 300, Limits).Scale.Should().Be(8);
	}

	[VerifyTest]
	public void PanMovesByPixelsAndToDiagramUndoesToScreen()
	{
		var camera = new Camera(2, 10, 20).Pan(5, -7);

		camera.Should().Be(new Camera(2, 15, 13));
		camera.ToScreen(1, 1).Should().Be(new ViewerPoint(17, 15));
		camera.ToDiagram(17, 15).Should().Be(new ViewerPoint(1, 1));
		camera.Visible(Viewport).Should().Be(new ViewerRect(-7.5, -6.5, 400, 300));
	}

	[VerifyTest]
	public void ClampKeepsTheViewerInsideTheDiagramAndItsMargin()
	{
		var big = new ViewerRect(0, 0, 2000, 1500);
		var camera = new Camera(1, 0, 0);

		camera.Pan(500, 500).Clamp(big, Viewport, Limits).Should().Be(new Camera(1, 40, 40));
		camera.Pan(-5000, -5000).Clamp(big, Viewport, Limits).Should().Be(new Camera(1, -1240, -940));
		camera.Pan(-300, -200).Clamp(big, Viewport, Limits).Should().Be(new Camera(1, -300, -200));
	}

	[VerifyTest]
	public void ClampKeepsASmallDiagramInsideTheViewerAndItsMargin()
	{
		var small = new ViewerRect(10, 10, 100, 100);
		var camera = new Camera(1, 0, 0);

		camera.Pan(-500, 0).Clamp(small, Viewport, Limits).Should().Be(new Camera(1, 30, 30));
		camera.Pan(5000, 5000).Clamp(small, Viewport, Limits).Should().Be(new Camera(1, 650, 450));
		camera.Pan(100, 100).Clamp(small, Viewport, Limits).Should().Be(new Camera(1, 100, 100));
	}

	[VerifyTest]
	public void ClampHoldsTheScaleBetweenTheLimitsOrTheFitOfTheWholeDiagram()
	{
		var huge = new ViewerRect(0, 0, 80000, 10);

		new Camera(20, 0, 0).Clamp(Diagram, Viewport, Limits).Scale.Should().Be(8);
		new Camera(0.05, 0, 0).Clamp(Diagram, Viewport, Limits).Scale.Should().Be(0.1);
		Near(new Camera(0.001, 0, 0).Clamp(huge, Viewport, Limits).Scale, 0.01);
	}

	[VerifyTest]
	public void LerpMovesEachMemberAndKeepsACommonFixedPoint()
	{
		var from = Camera.Fit(Diagram, Viewport, 20, Limits);
		var to = from.ZoomAbout(3, 200, 100, Limits);
		var fixedPoint = from.ToDiagram(200, 100);

		for (var p = 0.0; p <= 1; p += 0.125)
		{
			var at = Camera.Lerp(from, to, p).ToScreen(fixedPoint.X, fixedPoint.Y);
			at.X.Should().BeApproximately(200, 1e-6);
			at.Y.Should().BeApproximately(100, 1e-6);
		}

		Camera.Lerp(from, to, 1).Should().Be(to);
		Camera.Lerp(from, to, 2).Should().Be(to);
		Camera.Lerp(from, to, -1).Should().Be(from);
		Camera.Lerp(from, to, double.NaN).Should().Be(from);
	}

	[VerifyTest]
	public void ATransitionGoesFromItsStartToItsEndOverItsDuration()
	{
		var from = new Camera(1, 0, 0);
		var to = new Camera(3, 100, -50);
		var move = new CameraTransition(from, to, 10, 0.25, CameraEasing.Linear);

		move.At(9).Should().Be(from);
		move.At(10).Should().Be(from);
		move.At(10.125).Should().Be(new Camera(2, 50, -25));
		move.IsDone(10.2).Should().BeFalse();
		move.At(10.25).Should().Be(to);
		move.IsDone(10.25).Should().BeTrue();
		new CameraTransition(from, to, 10, 0, CameraEasing.EaseInOut).At(10).Should().Be(to);
	}

	[VerifyTest]
	public void TheEasingsStartAtZeroEndAtOneAndPassTheMiddle()
	{
		foreach (var easing in new[] { CameraEasing.Linear, CameraEasing.EaseOut, CameraEasing.EaseInOut })
		{
			CameraTransition.Ease(easing, 0).Should().Be(0);
			CameraTransition.Ease(easing, 1).Should().Be(1);
			CameraTransition.Ease(easing, -1).Should().Be(0);
			CameraTransition.Ease(easing, 2).Should().Be(1);
		}

		CameraTransition.Ease(CameraEasing.EaseInOut, 0.5).Should().Be(0.5);
		CameraTransition.Ease(CameraEasing.EaseInOut, 0.25).Should().Be(0.0625);
		CameraTransition.Ease(CameraEasing.EaseInOut, 0.75).Should().Be(0.9375);
		CameraTransition.Ease(CameraEasing.EaseOut, 0.5).Should().Be(0.875);
	}

	[VerifyTest]
	public void ATransitionTakesNoLongerThanTheBudget()
	{
		CameraTransition.DefaultDuration.Should().BeLessThanOrEqualTo(0.3);
	}

	[VerifyTest]
	public void RevealLeavesACameraThatShowsTheBox()
	{
		var camera = new Camera(1, 0, 0);

		camera.Reveal(new ViewerRect(100, 100, 200, 200), new ViewerSize(800, 600), 24, CameraLimits.Default).Should().BeSameAs(camera);
	}

	[VerifyTest]
	public void RevealMovesByTheLeastThatShowsABoxThatFits()
	{
		var camera = new Camera(1, 0, 0);
		var viewport = new ViewerSize(800, 600);

		// The box ends 100 past the right edge and starts above the top, so it moves 124 left and 44 down, and no more.
		var revealed = camera.Reveal(new ViewerRect(700, -20, 200, 200), viewport, 24, CameraLimits.Default);

		revealed.Should().Be(new Camera(1, -124, 44));
		revealed.ToScreen(900, 180).X.Should().Be(776);
		revealed.ToScreen(700, -20).Y.Should().Be(24);
	}

	[VerifyTest]
	public void RevealFitsABoxTooLargeForTheViewer()
	{
		var viewport = new ViewerSize(800, 600);
		var box = new ViewerRect(0, 0, 2000, 300);

		var revealed = new Camera(1, 0, 0).Reveal(box, viewport, 24, CameraLimits.Default);

		revealed.Should().Be(Camera.Fit(box, viewport, 24, CameraLimits.Default));
	}

	[VerifyTest]
	public void HoldingKeepsTheScaleAndDrawsTheNewPointAtTheOldPixel()
	{
		var camera = new Camera(1.5, 40, -10);

		var held = camera.Holding(new ViewerPoint(120, 80), new ViewerPoint(300, 140));

		held.Scale.Should().Be(1.5);
		held.ToScreen(300, 140).Should().Be(camera.ToScreen(120, 80));
	}
}
