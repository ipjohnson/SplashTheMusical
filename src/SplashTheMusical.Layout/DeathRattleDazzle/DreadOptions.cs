namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The work each search stage of the layered path may do on one graph, the most items a graph may make, and whether the
/// swap rule and the slide rules run. A stage that reaches its limit stops and keeps the best it has. A limit counts
/// steps and never time, so the same graph always gives the same drawing on any machine.
/// </summary>
/// <remarks>
/// <para>
/// Each limit scales with the graph's items. A graph of up to <see cref="FullItems"/> items gets the limit's full value,
/// which is the value ipjohnson/SplashTheMusical#824 keeps in static fields of <c>LayeredLayout</c> and of
/// <c>Cleanup</c>, or half of it for the two that let a graph of 500 items take over a second. A larger graph gets that value times the square of <see cref="FullItems"/> over its items, because a
/// step of each search costs more as the graph grows, and the layout must end inside the host's deadline. The square,
/// the item count of 600 and the bound of <see cref="MostItems"/> are our own, chosen from timings of the corpus and of
/// the research data set that the pull request of this change gives. Every diagram of up to 100 nodes of that data set
/// has fewer than 600 items, so each keeps its drawing. No paper is behind them.
/// </para>
/// <para>
/// A limit that is set to other than <see cref="Scale"/> is used as it is, at any size, as the research code's fixed
/// fields were. The tests that hold the engine to the research code's text set them. What each stage counted on its last layout is in
/// <see cref="DreadScratch"/>.
/// </para>
/// </remarks>
internal sealed class DreadOptions
{
	/// <summary>
	/// The swaps of the order search, half the research code's 2,000,000. The most a diagram of up to 100 nodes of the
	/// research data set takes is 465,696.
	/// </summary>
	public const long FullSteps = 1_000_000;

	/// <summary>The research code's trades of the swap rule.</summary>
	public const long FullTrades = 400;

	/// <summary>The research code's pairs of edges the swap rule looks at.</summary>
	public const long FullChecks = 20_000_000;

	/// <summary>The research code's pairs of segments the cost compares before the swap rule stops.</summary>
	public const long FullCompares = 400_000_000;

	/// <summary>The research code's traces the slide rules try.</summary>
	public const long FullTries = 20_000;

	/// <summary>
	/// The points of other traces the slide rules look at, half the research code's 100,000,000. The most a diagram of up
	/// to 100 nodes of the research data set takes is 26,447,570.
	/// </summary>
	public const long FullWork = 50_000_000;

	/// <summary>The pairs of jogs the order of the nets of the tracks may compare, which the research code does not limit.</summary>
	public const long FullNetChecks = 50_000_000;

	/// <summary>The value of a limit that is not set, which gives the limit's full value scaled to the graph.</summary>
	public const long Scale = -1;

	/// <summary>The swaps the order search may score, or <see cref="Scale"/> for <see cref="FullSteps"/> scaled to the graph.</summary>
	public long StepLimit { get; set; } = Scale;

	/// <summary>The trades the swap rule may score, or <see cref="Scale"/> for <see cref="FullTrades"/> scaled to the graph.</summary>
	public long TradeLimit { get; set; } = Scale;

	/// <summary>The pairs of edges that share an end the swap rule may look at, or <see cref="Scale"/> for <see cref="FullChecks"/> scaled.</summary>
	public long CheckLimit { get; set; } = Scale;

	/// <summary>The pairs of segments the cost may compare before the swap rule stops, or <see cref="Scale"/> for <see cref="FullCompares"/> scaled.</summary>
	public long CompareLimit { get; set; } = Scale;

	/// <summary>The items above which a graph is crowded, and its order search starts from barycentre sweeps.</summary>
	public int CrowdedItems { get; set; } = 1500;

	/// <summary>
	/// The swaps the order search of a crowded graph may score, when that is less than its step limit, or
	/// <see cref="Scale"/> for no such limit. The research code's is 300,000, which the scaled step limit is under on a
	/// graph of more than 1,095 items.
	/// </summary>
	public long CrowdedStepLimit { get; set; } = Scale;

	/// <summary>
	/// The work the slide rules may do on a crowded graph, or <see cref="Scale"/> or 0 for the work limit. The research
	/// code's is 5,000,000, which the scaled work limit is under on a graph of more than 1,897 items.
	/// </summary>
	public long CrowdedSlideWork { get; set; } = Scale;

	/// <summary>How many places the order search walks a block each way in its rank. In a shorter rank it reaches every place.</summary>
	public int Reach { get; set; } = 1_000_000;

	/// <summary>Whether the swap rule runs after the order search.</summary>
	public bool SwapRule { get; set; } = true;

	/// <summary>Whether the slide rules of <see cref="DreadSlides"/> run on the finished routes of the layered path.</summary>
	public bool Slides { get; set; } = true;

	/// <summary>Reserve room for the caller to bend opposing labelled edges around their labels.</summary>
	public bool ReservePairSpace { get; set; }

	/// <summary>
	/// Whether the layered path keeps each trace out of the frame of every group that holds neither of its ends: by
	/// <see cref="DreadGroupOrder"/> and <see cref="DreadSides"/> before the order search, by the charge of
	/// <see cref="DreadCost.Foreign"/> in the order's cost, and by an edge that parts from the dummies it shares with
	/// another where they lie in such a group. The research code does none of these, and its drawing is the one without
	/// them.
	/// </summary>
	public bool ClearFrames { get; set; } = true;

	/// <summary>
	/// The steps that <see cref="DreadClauses"/>, the tries of the siblings' orders and the cuts of
	/// <see cref="DreadSides"/> may take together on one graph. Past it each item keeps the side its key gave it. The
	/// value is our own, and no graph of the corpus or of the random graphs of the tests comes near it.
	/// </summary>
	public long SideWorkLimit { get; set; } = 20_000_000;

	/// <summary>The most traces the slide rules try on one graph, or <see cref="Scale"/> for <see cref="FullTries"/> scaled.</summary>
	public long TryLimit { get; set; } = Scale;

	/// <summary>
	/// The most points of other traces the slide rules look at on one graph that is not crowded, or on a crowded one
	/// without <see cref="CrowdedSlideWork"/>, or <see cref="Scale"/> for <see cref="FullWork"/> scaled.
	/// </summary>
	public long WorkLimit { get; set; } = Scale;

	/// <summary>The pairs of jogs the order of the nets may compare on one graph, or <see cref="Scale"/> for <see cref="FullNetChecks"/> scaled.</summary>
	public long NetCheckLimit { get; set; } = Scale;

	/// <summary>The items up to which a graph gets each limit at its full value.</summary>
	public int FullItems { get; set; } = 600;

	/// <summary>
	/// The most items, and the most slots of the groups' tables of borders, the layered path may make, and the most groups
	/// a graph may have. A graph that would make more, or has more groups, gets <see cref="DreadTooLargeException"/>
	/// before the engine allocates for its items.
	/// </summary>
	public int MostItems { get; set; } = 40_000;

	/// <summary>The swaps the order search may score on a graph of <paramref name="items"/> items.</summary>
	public long Steps(int items) => StepLimit != Scale ? StepLimit : Scaled(FullSteps, items);

	/// <summary>The trades the swap rule may score on a graph of <paramref name="items"/> items.</summary>
	public long Trades(int items) => TradeLimit != Scale ? TradeLimit : Scaled(FullTrades, items);

	/// <summary>The pairs of edges the swap rule may look at on a graph of <paramref name="items"/> items.</summary>
	public long Checks(int items) => CheckLimit != Scale ? CheckLimit : Scaled(FullChecks, items);

	/// <summary>The pairs of segments the cost may compare before the swap rule stops, on a graph of <paramref name="items"/> items.</summary>
	public long Compares(int items) => CompareLimit != Scale ? CompareLimit : Scaled(FullCompares, items);

	/// <summary>The traces the slide rules may try on a graph of <paramref name="items"/> items.</summary>
	public long Tries(int items) => TryLimit != Scale ? TryLimit : Scaled(FullTries, items);

	/// <summary>The points of other traces the slide rules may look at on a graph of <paramref name="items"/> items.</summary>
	public long Work(int items)
	{
		if (items > CrowdedItems && CrowdedSlideWork > 0)
		{
			return CrowdedSlideWork;
		}

		return WorkLimit != Scale ? WorkLimit : Scaled(FullWork, items);
	}

	/// <summary>The pairs of jogs the order of the nets may compare on a graph of <paramref name="items"/> items.</summary>
	public long NetChecks(int items) => NetCheckLimit != Scale ? NetCheckLimit : Scaled(FullNetChecks, items);

	/// <summary>
	/// <paramref name="full"/> for a graph of up to <see cref="FullItems"/> items, and <paramref name="full"/> times the
	/// square of <see cref="FullItems"/> over <paramref name="items"/> for a larger one, rounded down.
	/// </summary>
	public long Scaled(long full, int items)
	{
		if (items <= FullItems)
		{
			return full;
		}

		var share = (double)FullItems / items;
		return (long)Math.Floor(full * share * share);
	}

	/// <summary>Throws <see cref="ArgumentException"/> when a limit is negative and not <see cref="Scale"/>, or a count is negative.</summary>
	public void Validate()
	{
		if (Negative(StepLimit) || Negative(TradeLimit) || Negative(CheckLimit) || Negative(CompareLimit))
		{
			throw new ArgumentException("A limit of the order search or the swap rule is negative.");
		}

		if (Negative(TryLimit) || Negative(WorkLimit) || Negative(NetCheckLimit))
		{
			throw new ArgumentException("A limit of the slide rules or the tracks is negative.");
		}

		if (CrowdedItems < 0 || Negative(CrowdedStepLimit) || Negative(CrowdedSlideWork))
		{
			throw new ArgumentException("A limit of a crowded graph is negative.");
		}

		if (SideWorkLimit < 0)
		{
			throw new ArgumentException("The work limit of the sides is negative.");
		}

		if (Reach < 0)
		{
			throw new ArgumentException("The reach of the order search is negative.");
		}

		if (FullItems < 0 || MostItems < 0)
		{
			throw new ArgumentException("A count of items of the limits is negative.");
		}
	}

	private static bool Negative(long limit) => limit < 0 && limit != Scale;
}
