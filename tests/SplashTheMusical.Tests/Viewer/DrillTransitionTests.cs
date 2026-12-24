using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

public class DrillTransitionTests
{
	private static DiagramLevel Level(string focus, int page = 0, int filter = -1) =>
		new("spec", focus, [new DiagramCrumb("Paths", focus, page)], [], [], filter, page, 3, 8, 640, 360, 28);

	[VerifyTest]
	public void AMoveDownSlidesTheBodyLeftAndFadesTheCrumbs()
	{
		var plan = DrillTransition.Plan(DrillMoveKind.Down, Level(""), Level("/plans"));

		plan.Bar.Should().Be(new ViewerRect(1, 1, 638, 27));
		plan.Body.Should().Be(new ViewerRect(1, 28, 638, 331));
		VerifyEquivalent(plan.Slides, new[]
		{
			new DrillSlide(DrillBand.Body, true, 0, -160, 1, 0, 0, DrillTransition.LeaveEnd),
			new DrillSlide(DrillBand.Body, false, 160, 0, 0, 1, DrillTransition.EnterBegin, DrillTransition.Duration),
			new DrillSlide(DrillBand.Bar, true, 0, 0, 1, 0, 0, DrillTransition.LeaveEnd),
			new DrillSlide(DrillBand.Bar, false, 0, 0, 0, 1, DrillTransition.EnterBegin, DrillTransition.Duration),
		});
	}

	[VerifyTest]
	public void AMoveUpSlidesTheBodyRight()
	{
		var plan = DrillTransition.Plan(DrillMoveKind.Up, Level("/plans"), Level(""));

		plan.Slides[0].ToX.Should().Be(160);
		plan.Slides[1].FromX.Should().Be(-160);
		plan.Slides.Count.Should().Be(4);
	}

	[VerifyTest]
	public void APageSlidesTheBodyAloneAndASwitchFadesItInPlace()
	{
		var next = DrillTransition.Plan(DrillMoveKind.NextPage, Level("/plans", 0), Level("/plans", 1));
		var previous = DrillTransition.Plan(DrillMoveKind.PreviousPage, Level("/plans", 1), Level("/plans", 0));
		var swap = DrillTransition.Plan(DrillMoveKind.Switch, Level("/plans", 0, 1), Level("/plans", 0, 0));

		next.Slides.Count.Should().Be(2);
		next.Slides[0].ToX.Should().Be(-160);
		previous.Slides[0].ToX.Should().Be(160);
		swap.Slides.Count.Should().Be(2);
		swap.Slides[0].ToX.Should().Be(0);
		swap.Slides[1].FromX.Should().Be(0);
	}

	[VerifyTest]
	public void AMoveThatDrewTheSameLevelHasNoSlides()
	{
		DrillTransition.Plan(DrillMoveKind.Down, Level(""), Level("")).Slides.Should().BeEmpty();
	}

	[VerifyTest]
	public void EverySlideStartsWithinTheFirstFrameBudgetAndEndsWithinTheTransitionBudget()
	{
		foreach (var kind in new[] { DrillMoveKind.Down, DrillMoveKind.Up, DrillMoveKind.NextPage, DrillMoveKind.PreviousPage, DrillMoveKind.Switch })
		{
			var plan = DrillTransition.Plan(kind, Level("", 0), Level("/a", 1));
			foreach (var slide in plan.Slides)
			{
				slide.Begin.Should().BeLessThanOrEqualTo(0.1);
				slide.End.Should().BeLessThanOrEqualTo(0.3);
			}

			plan.Slides[0].Begin.Should().Be(0);
		}
	}
}
