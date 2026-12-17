namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The work each search stage of the layered path may do on one graph, and whether the swap rule and the slide rules
/// run. A stage that reaches its limit stops and keeps the best it has. A limit counts steps and never time, so the
/// same graph always gives the same drawing.
/// </summary>
/// <remarks>
/// The research code of ipjohnson/SplashTheMusical#824 keeps these limits in static fields of <c>LayeredLayout</c> and
/// of <c>Cleanup</c>, and the defaults are its values. The limits are the research code's own, and no paper is behind
/// them. What each stage counted on its last layout is in <see cref="DreadScratch"/>.
/// </remarks>
internal sealed class DreadOptions
{
	/// <summary>The swaps the order search may score.</summary>
	public long StepLimit { get; set; } = 2_000_000;

	/// <summary>The trades the swap rule may score.</summary>
	public long TradeLimit { get; set; } = 400;

	/// <summary>The pairs of edges that share an end the swap rule may look at.</summary>
	public long CheckLimit { get; set; } = 20_000_000;

	/// <summary>The pairs of segments the cost may compare before the swap rule stops.</summary>
	public long CompareLimit { get; set; } = 400_000_000;

	/// <summary>The items above which a graph is crowded, and its order search starts from barycentre sweeps.</summary>
	public int CrowdedItems { get; set; } = 1500;

	/// <summary>The swaps the order search of a crowded graph may score, when that is less than <see cref="StepLimit"/>.</summary>
	public long CrowdedStepLimit { get; set; } = 300_000;

	/// <summary>The work the slide rules may do on a crowded graph.</summary>
	public long CrowdedSlideWork { get; set; } = 5_000_000;

	/// <summary>How many places the order search walks a block each way in its rank. In a shorter rank it reaches every place.</summary>
	public int Reach { get; set; } = 1_000_000;

	/// <summary>Whether the swap rule runs after the order search.</summary>
	public bool SwapRule { get; set; } = true;

	/// <summary>Whether the slide rules of <see cref="DreadSlides"/> run on the finished routes of the layered path.</summary>
	public bool Slides { get; set; } = true;

	/// <summary>The most traces the slide rules try on one graph.</summary>
	public long TryLimit { get; set; } = 20_000;

	/// <summary>
	/// The most points of other traces the slide rules look at on one graph that is not crowded, or on a crowded one
	/// when <see cref="CrowdedSlideWork"/> is 0.
	/// </summary>
	public long WorkLimit { get; set; } = 100_000_000;

	/// <summary>Throws <see cref="ArgumentException"/> when a limit is negative.</summary>
	public void Validate()
	{
		if (StepLimit < 0 || TradeLimit < 0 || CheckLimit < 0 || CompareLimit < 0)
		{
			throw new ArgumentException("A limit of the order search or the swap rule is negative.");
		}

		if (TryLimit < 0 || WorkLimit < 0)
		{
			throw new ArgumentException("A limit of the slide rules is negative.");
		}

		if (CrowdedItems < 0 || CrowdedStepLimit < 0 || CrowdedSlideWork < 0)
		{
			throw new ArgumentException("A limit of a crowded graph is negative.");
		}

		if (Reach < 0)
		{
			throw new ArgumentException("The reach of the order search is negative.");
		}
	}
}
