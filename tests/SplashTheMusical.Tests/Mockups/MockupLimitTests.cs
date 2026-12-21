using System.Text;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>A mockup held to <see cref="ResourceLimits"/>: its element count, its deadline and its cancellation token.</summary>
public class MockupLimitTests
{
	private static readonly ResourceLimits FiveElements = ResourceLimits.Default with { MaxElements = 5, RenderDeadline = null };

	private const string SixElements = "mockup\nbody:\n  - .card:\n      - h4: Plan\n      - p: Text\n      - .row:\n          - button: Open\n          - button: Close\n";

	/// <summary>A source of <paramref name="cards"/> cards of five elements each.</summary>
	private static string Cards(int cards)
	{
		var source = new StringBuilder("mockup\nbody:\n");
		for (var i = 0; i < cards; i++)
		{
			source.Append("  - .card:\n      - h4: Plan ").Append(i).Append("\n      - p: Twelve of fourteen steps are done.\n      - button: Open\n      - span.badge: new\n");
		}

		return source.ToString();
	}

	[VerifyTest]
	public void ASourceWithMoreElementsThanMaxElementsIsRefusedAtTheElementPastIt()
	{
		var parse = Throws<MermaidResourceLimitException>(() => Mockup.Default.Parse(SixElements, new ParseOptions { Limits = FiveElements }));
		var render = Throws<MermaidResourceLimitException>(() => Mockup.Default.RenderSvg(SixElements, new RenderOptions { Limits = FiveElements }));

		foreach (var thrown in (MermaidResourceLimitException[])[parse, render])
		{
			(thrown.LimitName, thrown.ObservedValue, thrown.LimitValue).Should().Be((nameof(ResourceLimits.MaxElements), 6L, 5L));
			(thrown.Diagnostics[0].Line, thrown.Diagnostics[0].Column).Should().Be((8, 13));
		}

		Mockup.Default.Parse(SixElements, new ParseOptions { Limits = FiveElements with { MaxElements = 6 } }).DiagramType.Should().Be("mockup");
	}

	[VerifyTest]
	public void ADocumentParsedWithoutTheLimitIsRefusedByTheLayoutOfEachState()
	{
		var document = Mockup.Default.Parse(SixElements);

		var thrown = Throws<MermaidResourceLimitException>(() => Mockup.Default.RenderSvg(document, new RenderOptions { Limits = FiveElements }));

		(thrown.LimitName, thrown.ObservedValue, thrown.LimitValue).Should().Be((nameof(ResourceLimits.MaxElements), 6L, 5L));
		(thrown.Diagnostics[0].Line, thrown.Diagnostics[0].Column).Should().Be((8, 13));
		Mockup.Default.RenderSvg(document, new RenderOptions { Limits = FiveElements with { MaxElements = 6 } }).Should().Contain(">Close</text>");
	}

	[VerifyTest]
	public void TheStatesARenderDrawsAreHeldToMaxElementsTogether()
	{
		const string threeStates = "mockup\nstates: [Empty, List, Dialog]\nbody:\n  - h1: Plans\n  - p: Text\n  - button: Open\n";
		var document = Mockup.Default.Parse(threeStates, new ParseOptions { Limits = FiveElements });

		var thrown = Throws<MermaidResourceLimitException>(() => Mockup.Default.RenderSvg(document, new RenderOptions { Limits = FiveElements }));

		(thrown.LimitName, thrown.ObservedValue, thrown.LimitValue).Should().Be((nameof(ResourceLimits.MaxElements), 6L, 5L));
		(thrown.Diagnostics[0].Line, thrown.Diagnostics[0].Column).Should().Be((6, 5));
		Mockup.Default.RenderSvg(document, new RenderOptions { Limits = FiveElements, State = "Dialog" }).Should().Contain(">Open</text>");
		Mockup.Default.RenderSvg(document, new RenderOptions { Limits = FiveElements with { MaxElements = 9 } }).Should().Contain(">Dialog</text>");
	}

	[VerifyTest]
	public void ATokenCancelledPartWayThroughTheParseStopsItAtTheNextElement()
	{
		using var source = new CancellationTokenSource();
		var clock = new CancellingClock(source, cancelAt: 50);

		var thrown = Throws<OperationCanceledException>(() => Mockup.Default.Parse(Cards(100), new ParseOptions { Limits = Limits(clock) }, source.Token));

		thrown.CancellationToken.Should().Be(source.Token);
		clock.Calls.Should().Be(50);
	}

	[VerifyTest]
	public void ATokenCancelledPartWayThroughTheLayoutOrTheDrawingStopsItAtTheNextBox()
	{
		var document = Mockup.Default.Parse(Cards(100));
		var counting = new CancellingClock(null, cancelAt: 0);
		Mockup.Default.RenderSvg(document, new RenderOptions { Limits = Limits(counting) });

		// The layout and the drawing each check once for each of the 500 elements, and the drawing once more for each text.
		var total = counting.Calls;
		total.Should().BeGreaterThan(1_000);
		foreach (var cancelAt in (int[])[20, total - 50])
		{
			using var source = new CancellationTokenSource();
			var clock = new CancellingClock(source, cancelAt);

			var thrown = Throws<OperationCanceledException>(() => Mockup.Default.RenderSvg(document, new RenderOptions { Limits = Limits(clock) }, source.Token));

			thrown.CancellationToken.Should().Be(source.Token);
			clock.Calls.Should().Be(cancelAt);
		}
	}

	[VerifyTest]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	[Trait("Category", "Deadline")]
	public void AMockupOfMaxElementsRendersInsideTheDefaultDeadline()
	{
		var source = Cards(ResourceLimits.Default.MaxElements / 5);

		var svg = Mockup.Default.RenderSvg(source);

		svg.Should().Contain($">Plan {(ResourceLimits.Default.MaxElements / 5) - 1}</text>");
	}

	private static ResourceLimits Limits(TimeProvider clock) =>
		ResourceLimits.Unlimited with { RenderDeadline = TimeSpan.FromHours(1), TimeProvider = clock };

	/// <summary>Counts the reads of the clock, one per check of the deadline, and cancels the source on the given read.</summary>
	private sealed class CancellingClock(CancellationTokenSource? source, int cancelAt) : TimeProvider
	{
		public int Calls { get; private set; }

		public override long GetTimestamp()
		{
			Calls++;
			if (Calls == cancelAt)
			{
				source!.Cancel();
			}

			return 0;
		}
	}
}
