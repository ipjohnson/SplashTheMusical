namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The buffers DeathRattleDazzle uses again from one layout to the next, among them the <see cref="DreadResult"/> it
/// fills. A caller that lays out many graphs passes one instance to each layout, and the result of a layout stays valid
/// until the next layout starts with the same instance or <see cref="Release"/> is called.
/// </summary>
/// <remarks>
/// <para>
/// One instance serves one layout at a time on one thread, so the engine keeps no state of its own. A layout gives the
/// same result with a new instance as with one used before, because each layout starts by clearing what it reads.
/// </para>
/// <para>
/// It offers what the layout project's engine scratch interface asks of a scratch, a size, whether it holds a graph and
/// a release, without naming that interface, because InauguralSwim transpiles this folder as a unit of its own. Code
/// outside the folder adapts it. The design is our own.
/// </para>
/// <para>
/// The stages of the layered path read and write the arrays below by index. Each array is at least as long as what a
/// stage writes, and may be longer, so only the counts' part means anything. A stage sizes the arrays it writes with
/// <see cref="Ints"/>, <see cref="Doubles"/> and <see cref="Bools"/>, which keep an array that has room.
/// </para>
/// </remarks>
internal sealed class DreadScratch
{
	private readonly DreadResult _result = new();

	/// <summary>The drawing of the input when the layered path lays out a work graph of its own, which <see cref="DreadEnds"/> writes.</summary>
	private readonly DreadResult _final = new();

	private readonly DreadCheck _noCheck = new(null);

	public DreadScratch()
	{
		Check = _noCheck;
	}

	/// <summary>The host's check of the layout that runs, which <see cref="Begin"/> sets.</summary>
	public DreadCheck Check { get; private set; }

	/// <summary>The holds of the layout under way, which <see cref="DreadLayout.Run"/> sets, or null for none.</summary>
	public DreadHolds? Holds { get; set; }

	/// <summary>The place across its rank each item is held to, from 0 to 1, or NaN for none, when <see cref="HeldWeight"/> is over 0.</summary>
	public double[] ItemHeld { get; set; } = [];

	/// <summary>The cost of one place between an item and the place it is held to, or 0 when no item is held.</summary>
	public double HeldWeight { get; set; }

	/// <summary>The forest test's buffers and its last finding.</summary>
	public DreadForest Forest { get; } = new();

	/// <summary>The tree path's buffers.</summary>
	public DreadTree Tree { get; } = new();

	/// <summary>What the buffers hold room for, counted in doubles, ints and bools.</summary>
	public long Size
	{
		get
		{
			var size = _result.Size + _final.Size + Forest.Size + Tree.Size;
			size += NodeClass.Length + ClassNext.Length + NodeFixed.Length + NodeLoopRoom.Length + NodeLoops.Length + NodeLoopAt.Length + NodeLoopSeen.Length + RankFlatSeen.Length;
			size += EdgeFrameLoop.Length + EdgeCutSource.Length + EdgeCutTarget.Length + RankFlats.Length;
			size += SegmentNearFromBreadth.Length + SegmentNearFromDepth.Length + SegmentNearToBreadth.Length + SegmentNearToDepth.Length;
			size += SegmentFromMarker.Length + SegmentToMarker.Length;
			size += GroupHolds.Length + GroupEnd.Length + GroupFrameNode.Length + GroupDropped.Length + GroupWork.Length;
			size += GroupNode.Length + WorkRep.Length + EndWidth.Length + EndHeight.Length + EndRow.Length + EndTallest.Length;
			size += EndNextX.Length + EndNextY.Length + ItemHeld.Length;
			size += NodeBand.Length + BandGroup.Length + BandFirst.Length + BandLast.Length + BandKey.Length;
			size += BandParent.Length + GroupBand.Length + GroupChain.Length + EmptyWidth.Length + EmptyHeight.Length;
			size += EmptyRow.Length + EmptyTallest.Length + EmptyNextX.Length + EmptyNextY.Length;
			size += FlattenList.Length + FlattenAt.Length + FlattenSlot.Length + BandRoomBefore.Length + BandRoomAfter.Length;
			size += GroupChildStart.Length + GroupChildren.Length + GroupKeys.Length + GroupTrial.Length + GroupBest.Length;
			size += GroupIndex.Length + GroupPlace.Length + GroupPrefix.Length + DemandU.Length + DemandW.Length;
			size += DemandUnit.Length + DemandMask.Length + ItemUnit.Length + UnitItem.Length + UnitGap.Length;
			size += GroupBase.Length + GroupPerm.Length + GroupKeyAt.Length + ItemVar.Length + ImplyStart.Length + ImplyTo.Length;
			size += LiteralValue.Length + Trail.Length;
			size += ItemGap.Length + ItemCut.Length + ItemStartGap.Length + BandItemStart.Length + BandItems.Length + SidesMoved.Length;
			size += FlowHead.Length + FlowNext.Length + FlowTo.Length + FlowCap.Length + FlowVia.Length + FlowQueue.Length;
			size += RankRoomBefore.Length + RankRoomAfter.Length + FrameFirst.Length + FrameLast.Length;
			size += NodeKey.Length + NodeOrder.Length + EdgeSkipped.Length + EdgeTurned.Length + EdgeTail.Length + EdgeHead.Length;
			size += NodeRank.Length + TailStart.Length + TailEdges.Length;
			size += NodeItem.Length + ItemKind.Length + ItemNode.Length + ItemBand.Length + ItemRank.Length + ItemKey.Length;
			size += ItemBreadth.Length + ItemInStart.Length + ItemIn.Length + ItemOutStart.Length + ItemOut.Length;
			size += SegmentFrom.Length + SegmentTo.Length + SegmentEdge.Length + SegmentLabelBreadth.Length + SegmentLabelDepth.Length;
			size += EdgeJoined.Length + ChainStart.Length + Chain.Length + BorderTop.Length + BorderBottom.Length;
			size += SortSpare.Length + OutStart.Length + OutEdges.Length + VisitState.Length + VisitNext.Length + VisitStack.Length;
			size += EdgeKey.Length + EdgeOrder.Length + NodeLow.Length + NodeComponent.Length + ComponentStack.Length;
			size += ReachHead.Length + ReachNext.Length + ReachSeen.Length;
			size += InDegree.Length + Waiting.Length + Queue.Length + BandSinkRank.Length;
			size += EdgeShare.Length + EdgeSharedRun.Length + ShareStart.Length + Passing.Length + TrunkSegment.Length;
			size += ListStart.Length + ListRank.Length + Blocks.Length + TopList.Length + InnerList.Length;
			size += RankStart.Length + RankItems.Length + ItemPlace.Length + RankSegmentStart.Length + RankSegments.Length;
			size += ChannelCost.Length + RankMiddle.Length + PlaceCost.Length + Upper.Length + Lower.Length;
			size += Fenwick.Length + BucketEnd.Length + BucketPlaces.Length + KeptBlocks.Length + SortBlocks.Length + SortKeys.Length;
			size += HeadStart.Length + HeadEdges.Length + FreshCost.Length + Marked.Length + Touched.Length + Affected.Length;
			size += PortOut.Length + PortIn.Length + SegmentFromPort.Length + SegmentToPort.Length + PortOffset.Length;
			size += ItemStart.Length + Wanted.Length + LevelDepth.Length + LevelStart.Length + TrackBase.Length;
			size += SegmentTrack.Length + Jogs.Length + NetLow.Length + NetHigh.Length + NetFirst.Length + NetLast.Length;
			size += NextJog.Length + NetOrder.Length + NetTrack.Length + ItemNet.Length + RoutePoints.Length;
			size += SlideRoute.Length + SlideBox.Length + SlideStale.Length + SlideTargets.Length;
			size += SlideMoved.Length + SlideSimple.Length + KnownSlot.Length + KnownKey.Length + KnownEnd.Length + KnownClear.Length;
			return size;
		}
	}

	/// <summary>Whether the buffers hold nothing of a graph, as a new instance and <see cref="Release"/> leave them.</summary>
	public bool HoldsNoGraph =>
		_result.NodeCount == 0 && _result.EdgeCount == 0 && _result.GroupCount == 0 && _result.PointCount == 0
		&& _final.NodeCount == 0 && _final.EdgeCount == 0 && _final.GroupCount == 0 && _final.PointCount == 0
		&& BandCount == 0 && RankCount == 0 && ItemCount == 0 && SegmentCount == 0 && ListCount == 0 && SlideRouteCount == 0;

	/// <summary>
	/// Whether the item and order stages keep traces out of foreign frames, which the layered path sets when the
	/// research code's order passes one and <see cref="DreadOptions.ClearFrames"/> is set.
	/// </summary>
	public bool ClearFrames { get; set; }

	/// <summary>The edges the item stage found joined onto a shared dummy in a band that holds neither of their ends.</summary>
	public int Unfit { get; set; }

	/// <summary>The groups that hold a node at any depth, each of which is a band across its ranks.</summary>
	public int BandCount { get; set; }

	/// <summary>
	/// The node that stands for each node's class of nodes that share a rank, the first of the class by
	/// <see cref="NodeKey"/>. A node of no same-rank pair is its own.
	/// </summary>
	public int[] NodeClass { get; set; } = [];

	/// <summary>The next node of each node's class by <see cref="NodeKey"/>, or -1, so a class is a run from its first node.</summary>
	public int[] ClassNext { get; set; } = [];

	/// <summary>Whether each node is the frame of a group that holds no node, which keeps its size and holds its ports inside it.</summary>
	public bool[] NodeFixed { get; set; } = [];

	/// <summary>The room each node keeps across its rank beyond its box for its self loops and their labels, or 0.</summary>
	public double[] NodeLoopRoom { get; set; } = [];

	/// <summary>The self loops of each node, while the routes are written.</summary>
	public int[] NodeLoops { get; set; } = [];

	/// <summary>The self loops of each node drawn so far, while the routes are written.</summary>
	public int[] NodeLoopSeen { get; set; } = [];

	/// <summary>The edges inside each rank drawn so far, while the routes are written.</summary>
	public int[] RankFlatSeen { get; set; } = [];

	/// <summary>Where the next label of a node's self loops starts across its rank, while the routes are written.</summary>
	public double[] NodeLoopAt { get; set; } = [];

	/// <summary>The group whose frame each edge loops on, when it leaves and enters one group that holds a node, or -1.</summary>
	public int[] EdgeFrameLoop { get; set; } = [];

	/// <summary>The group at whose frame each edge's route is cut at its source end, or -1.</summary>
	public int[] EdgeCutSource { get; set; } = [];

	/// <summary>The group at whose frame each edge's route is cut at its target end, or -1.</summary>
	public int[] EdgeCutTarget { get; set; } = [];

	/// <summary>The edges inside each rank, between two nodes of one class, while the routes are written.</summary>
	public int[] RankFlats { get; set; } = [];

	/// <summary>The room after the last rank that the edges inside it take.</summary>
	public double EndRoom { get; set; }

	/// <summary>The breadth across the ranks of the label beside each segment's start, or 0. Only an edge's first segment carries one.</summary>
	public double[] SegmentNearFromBreadth { get; set; } = [];

	/// <summary>The depth along the ranks of the label beside each segment's start, or 0.</summary>
	public double[] SegmentNearFromDepth { get; set; } = [];

	/// <summary>The breadth of the label beside each segment's end, or 0. Only an edge's last segment carries one.</summary>
	public double[] SegmentNearToBreadth { get; set; } = [];

	/// <summary>The depth of the label beside each segment's end, or 0.</summary>
	public double[] SegmentNearToDepth { get; set; } = [];

	/// <summary>
	/// The length of the marker at each segment's start, the longest of its edges' when compaction shares it, or 0. Only
	/// an edge's first segment starts at a node and has one.
	/// </summary>
	public double[] SegmentFromMarker { get; set; } = [];

	/// <summary>The length of the marker at each segment's end, or 0. Only an edge's last segment ends at a node and has one.</summary>
	public double[] SegmentToMarker { get; set; } = [];

	/// <summary>Whether each group of the input holds a node at any depth, or the frame node of a group, while the work graph is made.</summary>
	public bool[] GroupHolds { get; set; } = [];

	/// <summary>Whether each group of the input is an end of an edge.</summary>
	public bool[] GroupEnd { get; set; } = [];

	/// <summary>Whether each group of the input is an end of an edge and holds no node, so the work graph lays out its frame as a node.</summary>
	public bool[] GroupFrameNode { get; set; } = [];

	/// <summary>Whether each group of the input is a frame node's group or inside one, so the work graph leaves it out.</summary>
	public bool[] GroupDropped { get; set; } = [];

	/// <summary>The group of the work graph of each group of the input, or -1 for a group it leaves out.</summary>
	public int[] GroupWork { get; set; } = [];

	/// <summary>The node of the work graph that is the frame of each group of the input, or -1.</summary>
	public int[] GroupNode { get; set; } = [];

	/// <summary>The node each group of the work graph stands in for as an edge's end: the first it holds at any depth by declared order.</summary>
	public int[] WorkRep { get; set; } = [];

	/// <summary>The width of the frame of each group of the input that the work graph leaves out.</summary>
	public double[] EndWidth { get; set; } = [];

	/// <summary>The height of the frame of each group of the input that the work graph leaves out.</summary>
	public double[] EndHeight { get; set; } = [];

	/// <summary>The width of the row of the frames each left out group holds, or -1, while the sizes are found.</summary>
	public double[] EndRow { get; set; } = [];

	/// <summary>The height of the tallest frame each left out group holds, while the sizes are found.</summary>
	public double[] EndTallest { get; set; } = [];

	/// <summary>The left of the next frame each left out group takes in.</summary>
	public double[] EndNextX { get; set; } = [];

	/// <summary>The top of the frames each left out group takes in.</summary>
	public double[] EndNextY { get; set; } = [];

	/// <summary>The band of the group that holds each node directly, or -1 for a node in no group.</summary>
	public int[] NodeBand { get; set; } = [];

	/// <summary>The group of the input that each band is.</summary>
	public int[] BandGroup { get; set; } = [];

	/// <summary>The band of the group that holds each band's group, or -1 for an outermost band. A parent comes first.</summary>
	public int[] BandParent { get; set; } = [];

	/// <summary>The band of each group, or -1 for a group that holds no node.</summary>
	public int[] GroupBand { get; set; } = [];

	/// <summary>The groups from a node's group out to the first that has a band, while the bands are numbered.</summary>
	public int[] GroupChain { get; set; } = [];

	/// <summary>The width of the frame of each group that holds no node, or 0 for a band's group.</summary>
	public double[] EmptyWidth { get; set; } = [];

	/// <summary>The height of the frame of each group that holds no node, or 0 for a band's group.</summary>
	public double[] EmptyHeight { get; set; } = [];

	/// <summary>The width of the row of the frames each group holds, or -1 when it holds none, while the sizes are found.</summary>
	public double[] EmptyRow { get; set; } = [];

	/// <summary>The height of the tallest frame each group holds, while the sizes are found.</summary>
	public double[] EmptyTallest { get; set; } = [];

	/// <summary>The left of the next frame each group that holds no node takes in, while the frames are placed.</summary>
	public double[] EmptyNextX { get; set; } = [];

	/// <summary>The top of the frames each group that holds no node takes in.</summary>
	public double[] EmptyNextY { get; set; } = [];

	/// <summary>The list each depth of the walk that flattens a rank is in.</summary>
	public int[] FlattenList { get; set; } = [];

	/// <summary>The next block of the list of each depth of the walk.</summary>
	public int[] FlattenAt { get; set; } = [];

	/// <summary>The slot of the band whose list each depth of the walk is, or -1 for a top list.</summary>
	public int[] FlattenSlot { get; set; } = [];

	/// <summary>The room each band's frame keeps before its members along the ranks, at most.</summary>
	public double[] BandRoomBefore { get; set; } = [];

	/// <summary>The room each band's frame keeps after its members along the ranks, at most.</summary>
	public double[] BandRoomAfter { get; set; } = [];

	/// <summary>The most room the frames of the bands that start in each rank keep before it.</summary>
	public double[] RankRoomBefore { get; set; } = [];

	/// <summary>The most room the frames of the bands that end in each rank keep after it.</summary>
	public double[] RankRoomAfter { get; set; } = [];

	/// <summary>Where each band's frame starts along the ranks, while the frames are written.</summary>
	public double[] FrameFirst { get; set; } = [];

	/// <summary>Where each band's frame ends along the ranks.</summary>
	public double[] FrameLast { get; set; } = [];

	/// <summary>
	/// Where the siblings of each parent start in <see cref="GroupChildren"/>, the outermost bands' at index 0 and the
	/// bands held by band b at index b + 1, and their end at index <see cref="BandCount"/> + 1.
	/// </summary>
	public int[] GroupChildStart { get; set; } = [];

	/// <summary>The bands by parent, and within a parent in the order of their keys once the group order has run.</summary>
	public int[] GroupChildren { get; set; } = [];

	/// <summary>The keys of one parent's siblings in their order, while the group order runs.</summary>
	public double[] GroupKeys { get; set; } = [];

	/// <summary>An order of one parent's siblings the group order scores, each named by its place in the keys' order.</summary>
	public int[] GroupTrial { get; set; } = [];

	/// <summary>The best order of one parent's siblings the group order has found.</summary>
	public int[] GroupBest { get; set; } = [];

	/// <summary>The place of each sibling in <see cref="GroupTrial"/>, by its place in the keys' order.</summary>
	public int[] GroupIndex { get; set; } = [];

	/// <summary>
	/// The place of each band among its siblings: in the order of their keys while the group order scores them, and in
	/// the order it keeps after.
	/// </summary>
	public int[] GroupPlace { get; set; } = [];

	/// <summary>How many counted siblings lie before each place of an order, for one ask.</summary>
	public int[] GroupPrefix { get; set; } = [];

	/// <summary>The sibling that holds an end of each ask of the group order, or -1 for an end outside the parent.</summary>
	public int[] DemandU { get; set; } = [];

	/// <summary>The sibling that holds the other end of each ask of two siblings, or -1.</summary>
	public int[] DemandW { get; set; } = [];

	/// <summary>The unit of the item of the parent's own list that each ask is made for, or -1 for an ask of siblings alone.</summary>
	public int[] DemandUnit { get; set; } = [];

	/// <summary>Whether each sibling counts for each ask: it spans the ask's channel and holds neither end of its edge.</summary>
	public bool[] DemandMask { get; set; } = [];

	/// <summary>The unit of each item of a parent's own list that the group order has an ask for, or -1.</summary>
	public int[] ItemUnit { get; set; } = [];

	/// <summary>The item of each unit.</summary>
	public int[] UnitItem { get; set; } = [];

	/// <summary>The units of the parent the group order orders now.</summary>
	public int UnitCount { get; set; }

	/// <summary>The passes of each unit's segments from each gap between the siblings, while an order is scored.</summary>
	public int[] UnitGap { get; set; } = [];

	/// <summary>The gap between the bands of its parent's list that each item of the list lies in, once the sides are placed.</summary>
	public int[] ItemGap { get; set; } = [];

	/// <summary>The siblings in the order <see cref="DreadGroupOrder"/> chose, while other orders are tried.</summary>
	public int[] GroupBase { get; set; } = [];

	/// <summary>The order of each parent's siblings that is tried, as places in <see cref="GroupBase"/>.</summary>
	public int[] GroupPerm { get; set; } = [];

	/// <summary>The key of the sibling at each place of <see cref="GroupBase"/>, which the sibling at that place takes.</summary>
	public double[] GroupKeyAt { get; set; } = [];

	/// <summary>The first variable of each item of a list that has bands, one for each band, or -1.</summary>
	public int[] ItemVar { get; set; } = [];

	/// <summary>Where the implications of each literal start in <see cref="ImplyTo"/>.</summary>
	public int[] ImplyStart { get; set; } = [];

	/// <summary>The literal each implication leads to. Literal 2v is variable v, and 2v + 1 its negation.</summary>
	public int[] ImplyTo { get; set; } = [];

	/// <summary>The value of each literal: 1 true, -1 false and 0 not set.</summary>
	public int[] LiteralValue { get; set; } = [];

	/// <summary>The literals set true, in the order they were set.</summary>
	public int[] Trail { get; set; } = [];

	/// <summary>The literals of <see cref="Trail"/>.</summary>
	public int TrailLength { get; set; }

	/// <summary>The first band whose near side each item of a list lies on, or -1, while the list's cuts run.</summary>
	public int[] ItemCut { get; set; } = [];

	/// <summary>The gap each item's key gives it.</summary>
	public int[] ItemStartGap { get; set; } = [];

	/// <summary>
	/// Where the items of each band's own list start in <see cref="BandItems"/>, those of no band at index 0 and those of
	/// band b at index b + 1, and their end at index <see cref="BandCount"/> + 1.
	/// </summary>
	public int[] BandItemStart { get; set; } = [];

	/// <summary>The items that are not borders, by the band whose own list holds them.</summary>
	public int[] BandItems { get; set; } = [];

	/// <summary>Whether an item of the list of no band, at index 0, or of band b, at index b + 1, left the gap of its key.</summary>
	public bool[] SidesMoved { get; set; } = [];

	/// <summary>The first arc of each node of a cut, or -1.</summary>
	public int[] FlowHead { get; set; } = [];

	/// <summary>The next arc of the same node, or -1.</summary>
	public int[] FlowNext { get; set; } = [];

	/// <summary>The node each arc leads to. An arc and its reverse are an even index and the odd one after it.</summary>
	public int[] FlowTo { get; set; } = [];

	/// <summary>What each arc can still carry.</summary>
	public int[] FlowCap { get; set; } = [];

	/// <summary>The arc each node of a cut was reached by, -1 for the source and -2 for a node not reached.</summary>
	public int[] FlowVia { get; set; } = [];

	/// <summary>The nodes of a cut a walk has reached, in the order it reached them.</summary>
	public int[] FlowQueue { get; set; } = [];

	/// <summary>The arcs of the cut that is built.</summary>
	public int FlowArcs { get; set; }

	/// <summary>The source of the cut that is built, which follows its items. The sink follows the source.</summary>
	public int FlowSource { get; set; }

	/// <summary>The steps the clauses, the tries of orders and the cuts of the last layout took.</summary>
	public long SidesWork { get; set; }

	/// <summary>The <see cref="DreadOptions.SideWorkLimit"/> of the layout that runs.</summary>
	public long SideWorkLimit { get; set; } = 20_000_000;

	/// <summary>The orders of the siblings other than the first that the last layout tried.</summary>
	public int SideOrders { get; set; }

	/// <summary>Whether the last layout placed the sides by the cuts, because no order it tried kept every frame clear.</summary>
	public bool SidesCut { get; set; }

	/// <summary>The first rank of each band.</summary>
	public int[] BandFirst { get; set; } = [];

	/// <summary>The last rank of each band.</summary>
	public int[] BandLast { get; set; } = [];

	/// <summary>The least <see cref="NodeKey"/> of each band's nodes, which orders a band among the blocks of a rank.</summary>
	public double[] BandKey { get; set; } = [];

	/// <summary>
	/// The key each node is ordered by: its declared order, or 1e9 and its index for a node the author did not declare.
	/// </summary>
	public double[] NodeKey { get; set; } = [];

	/// <summary>The nodes by <see cref="NodeKey"/>, and by index where two keys are equal.</summary>
	public int[] NodeOrder { get; set; } = [];

	/// <summary>
	/// Whether each edge is left out of the ranks: a self loop, an edge between two nodes of one class, or an edge with an
	/// end that is no node. The routes draw the first two otherwise, and the work graph of <see cref="DreadEnds"/> has none
	/// of the third.
	/// </summary>
	public bool[] EdgeSkipped { get; set; } = [];

	/// <summary>Whether each edge closes a cycle, and so runs from its target to its source in the ranks.</summary>
	public bool[] EdgeTurned { get; set; } = [];

	/// <summary>The node each edge leaves in the ranks, its target when it is turned, or -1 when it is skipped.</summary>
	public int[] EdgeTail { get; set; } = [];

	/// <summary>The node each edge enters in the ranks, its source when it is turned, or -1 when it is skipped.</summary>
	public int[] EdgeHead { get; set; } = [];

	/// <summary>The ranks, so each node's rank is from 0 to <c>RankCount - 1</c>.</summary>
	public int RankCount { get; set; }

	public int[] NodeRank { get; set; } = [];

	/// <summary>
	/// The first of each node's edges in <see cref="TailEdges"/>, and their end at index <c>NodeCount</c>, so node
	/// <c>v</c> is the tail of the edges from <c>TailStart[v]</c> to <c>TailStart[v + 1]</c>.
	/// </summary>
	public int[] TailStart { get; set; } = [];

	/// <summary>The edges that are not skipped, by their tail and then by index.</summary>
	public int[] TailEdges { get; set; } = [];

	/// <summary>The items: nodes, then dummies, then the border items of the bands, then the items of groups that hold no node.</summary>
	public int ItemCount { get; set; }

	/// <summary>The segments, each of which joins two items of neighbouring ranks.</summary>
	public int SegmentCount { get; set; }

	/// <summary>The item of each node, which is the node's index.</summary>
	public int[] NodeItem { get; set; } = [];

	/// <summary>The <see cref="DreadItemKind"/> of each item.</summary>
	public int[] ItemKind { get; set; } = [];

	/// <summary>The node of each item, the group of a <see cref="DreadItemKind.Group"/> item, or -1.</summary>
	public int[] ItemNode { get; set; } = [];

	/// <summary>The band each item lies in, or -1.</summary>
	public int[] ItemBand { get; set; } = [];

	public int[] ItemRank { get; set; } = [];

	/// <summary>The key that orders each item in its rank before the order search. A border item's is 0.</summary>
	public double[] ItemKey { get; set; } = [];

	/// <summary>The room each item takes across its rank.</summary>
	public double[] ItemBreadth { get; set; } = [];

	/// <summary>
	/// The first of each item's incoming segments in <see cref="ItemIn"/>, and their end at index <see cref="ItemCount"/>.
	/// </summary>
	public int[] ItemInStart { get; set; } = [];

	/// <summary>The segments that enter each item, in the order of their index.</summary>
	public int[] ItemIn { get; set; } = [];

	/// <summary>
	/// The first of each item's outgoing segments in <see cref="ItemOut"/>, and their end at index <see cref="ItemCount"/>.
	/// </summary>
	public int[] ItemOutStart { get; set; } = [];

	/// <summary>The segments that leave each item, in the order of their index.</summary>
	public int[] ItemOut { get; set; } = [];

	/// <summary>The item each segment leaves, in the rank before the one of <see cref="SegmentTo"/>.</summary>
	public int[] SegmentFrom { get; set; } = [];

	public int[] SegmentTo { get; set; } = [];

	/// <summary>The edge that made each segment. A segment that compaction shares is the first such edge's.</summary>
	public int[] SegmentEdge { get; set; } = [];

	/// <summary>The breadth across the ranks of the label each segment carries, or 0. Only an edge's last segment carries one.</summary>
	public double[] SegmentLabelBreadth { get; set; } = [];

	/// <summary>The depth along the ranks of the label each segment carries, or 0.</summary>
	public double[] SegmentLabelDepth { get; set; } = [];

	/// <summary>Whether compaction let each edge share its dummies with other edges of its tail and line style.</summary>
	public bool[] EdgeJoined { get; set; } = [];

	/// <summary>
	/// The first of each edge's segments in <see cref="Chain"/>, and their end at index <c>EdgeCount</c>. An edge has one
	/// segment for each rank it crosses, and a skipped edge has none.
	/// </summary>
	public int[] ChainStart { get; set; } = [];

	/// <summary>The segments of each edge from its tail to its head.</summary>
	public int[] Chain { get; set; } = [];

	/// <summary>The border item at the start of band <c>b</c> in rank <c>r</c>, at <c>r * BandCount + b</c>, or -1 outside the band's ranks.</summary>
	public int[] BorderTop { get; set; } = [];

	/// <summary>The border item at the end of band <c>b</c> in rank <c>r</c>, at <c>r * BandCount + b</c>, or -1.</summary>
	public int[] BorderBottom { get; set; } = [];

	/// <summary>The second half of the merges that sort <see cref="NodeOrder"/> and <see cref="EdgeOrder"/>.</summary>
	public int[] SortSpare { get; set; } = [];

	/// <summary>The key each edge is taken in by the cycle stage, its declared order, or a value after every declared one.</summary>
	public double[] EdgeKey { get; set; } = [];

	/// <summary>The edges by <see cref="EdgeKey"/>, and by index where two keys are equal.</summary>
	public int[] EdgeOrder { get; set; } = [];

	/// <summary>The first of each class's edges by source in <see cref="OutEdges"/>, for the walk that finds its strong components.</summary>
	public int[] OutStart { get; set; } = [];

	/// <summary>The edges that are not skipped, by the class of their source and then by index.</summary>
	public int[] OutEdges { get; set; } = [];

	/// <summary>The place each class is reached in by the walk that finds the strong components, or -1 before it is.</summary>
	public int[] VisitState { get; set; } = [];

	/// <summary>The next of each class's edges in <see cref="OutEdges"/> that the walk follows.</summary>
	public int[] VisitNext { get; set; } = [];

	/// <summary>The classes on the walk's path, from the first, and then the queue of the search for a path.</summary>
	public int[] VisitStack { get; set; } = [];

	/// <summary>The least <see cref="VisitState"/> each class's walk reaches, which finds the strong components.</summary>
	public int[] NodeLow { get; set; } = [];

	/// <summary>The class that stands for each class's strong component, or -1 while the walk has not closed it.</summary>
	public int[] NodeComponent { get; set; } = [];

	/// <summary>The classes the walk reached whose strong component is not closed yet.</summary>
	public int[] ComponentStack { get; set; } = [];

	/// <summary>The last edge taken so far that leaves each class inside its strong component, or -1.</summary>
	public int[] ReachHead { get; set; } = [];

	/// <summary>The edge taken before each edge that leaves the same class inside its strong component, or -1.</summary>
	public int[] ReachNext { get; set; } = [];

	/// <summary>The number of the last search for a path that reached each class, or 0.</summary>
	public int[] ReachSeen { get; set; } = [];

	/// <summary>The edges that enter each node in the ranks.</summary>
	public int[] InDegree { get; set; } = [];

	/// <summary>The edges into each node that the longest path has not yet passed.</summary>
	public int[] Waiting { get; set; } = [];

	/// <summary>The nodes whose rank the longest path knows, in the order it learnt them.</summary>
	public int[] Queue { get; set; } = [];

	/// <summary>The last rank of each band's nodes that leave no edge.</summary>
	public int[] BandSinkRank { get; set; } = [];

	/// <summary>The first edge of each edge's tail and line style, whose run of <see cref="Passing"/> the edge counts in.</summary>
	public int[] EdgeShare { get; set; } = [];

	/// <summary>The ranks each edge passes where another edge of its tail and line style passes too.</summary>
	public int[] EdgeSharedRun { get; set; } = [];

	/// <summary>The first of the ranks of each <see cref="EdgeShare"/> in <see cref="Passing"/> and <see cref="TrunkSegment"/>.</summary>
	public int[] ShareStart { get; set; } = [];

	/// <summary>The edges of one tail and line style that pass each rank after the tail.</summary>
	public int[] Passing { get; set; } = [];

	/// <summary>The segment that enters the dummy joined edges share in each rank after the tail, or -1.</summary>
	public int[] TrunkSegment { get; set; } = [];

	/// <summary>
	/// The lists of blocks the order search moves blocks in: for each rank its top list, then the list of each band that
	/// spans the rank, in band order. A block is an item, or <c>-(b + 1)</c> for band <c>b</c> in a top list or in the
	/// list of its parent band.
	/// </summary>
	public int ListCount { get; set; }

	/// <summary>The first of each list's blocks in <see cref="Blocks"/>, and their end at index <see cref="ListCount"/>.</summary>
	public int[] ListStart { get; set; } = [];

	/// <summary>The rank of each list.</summary>
	public int[] ListRank { get; set; } = [];

	/// <summary>The blocks of every list, each list in its order.</summary>
	public int[] Blocks { get; set; } = [];

	/// <summary>The list of the loose items and the bands of each rank.</summary>
	public int[] TopList { get; set; } = [];

	/// <summary>The list of the items of band <c>b</c> in rank <c>r</c>, at <c>r * BandCount + b</c>, or -1 outside the band's ranks.</summary>
	public int[] InnerList { get; set; } = [];

	/// <summary>The first of each rank's items in <see cref="RankItems"/>, and their end at index <see cref="RankCount"/>.</summary>
	public int[] RankStart { get; set; } = [];

	/// <summary>The items of each rank in their order across it, with a band's items between its two border items.</summary>
	public int[] RankItems { get; set; } = [];

	/// <summary>The place of each item in its rank, from 0.</summary>
	public int[] ItemPlace { get; set; } = [];

	/// <summary>The first of the segments that leave each rank in <see cref="RankSegments"/>, and their end at index <see cref="RankCount"/>.</summary>
	public int[] RankSegmentStart { get; set; } = [];

	/// <summary>The segments by the rank they leave, and then by index.</summary>
	public int[] RankSegments { get; set; } = [];

	/// <summary>The cost of the channel between each rank and the next, as the order stage last counted it.</summary>
	public double[] ChannelCost { get; set; } = [];

	/// <summary>The cost of the order the search and the swap rule kept, which only the order stage reads.</summary>
	public double OrderCost { get; set; }

	/// <summary>The swaps the order search of the last layout scored.</summary>
	public long Steps { get; set; }

	/// <summary>The trades the swap rule of the last layout scored.</summary>
	public long Trades { get; set; }

	/// <summary>The pairs of segments the cost of the last layout compared.</summary>
	public long Compared { get; set; }

	/// <summary>The pairs of edges that share an end the swap rule of the last layout looked at.</summary>
	public long Checked { get; set; }

	/// <summary>The trades the swap rule of the last layout kept.</summary>
	public int Swaps { get; set; }

	/// <summary>The pairs of jogs the order of the nets of the last layout compared.</summary>
	public long NetChecks { get; set; }

	/// <summary>The barycentre sweeps the last layout ran, which is 0 for a graph that is not crowded.</summary>
	public int Sweeps { get; set; }

	/// <summary>The middle place of each rank, from which the cost measures how far apart a segment's ends sit.</summary>
	public double[] RankMiddle { get; set; } = [];

	/// <summary>The cost of the order with the walked block at each place of its list.</summary>
	public double[] PlaceCost { get; set; } = [];

	/// <summary>The items of the first of two blocks that trade places.</summary>
	public int[] Upper { get; set; } = [];

	/// <summary>The items of the second of two blocks that trade places.</summary>
	public int[] Lower { get; set; } = [];

	/// <summary>The binary indexed tree that counts the crossings of a long channel.</summary>
	public int[] Fenwick { get; set; } = [];

	/// <summary>The end of each place's segments in <see cref="BucketPlaces"/>, for the count of a long channel.</summary>
	public int[] BucketEnd { get; set; } = [];

	/// <summary>The places of the far ends of a long channel's segments, by the place of their near ends.</summary>
	public int[] BucketPlaces { get; set; } = [];

	/// <summary>The blocks of the best order the sweeps found.</summary>
	public int[] KeptBlocks { get; set; } = [];

	/// <summary>The blocks of one list, or the segments of one item or channel, while <see cref="DreadSort"/> sorts them.</summary>
	public int[] SortBlocks { get; set; } = [];

	/// <summary>The keys of <see cref="SortBlocks"/>.</summary>
	public double[] SortKeys { get; set; } = [];

	/// <summary>
	/// The first of each node's edges in <see cref="HeadEdges"/>, and their end at index <c>NodeCount</c>, so node
	/// <c>v</c> is the head of the edges from <c>HeadStart[v]</c> to <c>HeadStart[v + 1]</c>.
	/// </summary>
	public int[] HeadStart { get; set; } = [];

	/// <summary>The edges that are not skipped, by their head and then by index.</summary>
	public int[] HeadEdges { get; set; } = [];

	/// <summary>The cost of each channel next to a trade of the swap rule.</summary>
	public double[] FreshCost { get; set; } = [];

	/// <summary>Whether a channel is in <see cref="Affected"/>.</summary>
	public bool[] Marked { get; set; } = [];

	/// <summary>The ranks a trade of the swap rule changed.</summary>
	public int[] Touched { get; set; } = [];

	/// <summary>The channels next to the ranks a trade of the swap rule changed.</summary>
	public int[] Affected { get; set; } = [];

	/// <summary>
	/// The segments that leave each item, in the layout of <see cref="ItemOut"/>: a node's in the order of its ports,
	/// which is the order of the places of what they lead to, and any other item's as <see cref="ItemOut"/> holds them.
	/// </summary>
	public int[] PortOut { get; set; } = [];

	/// <summary>The segments that enter each item, in the layout of <see cref="ItemIn"/>, a node's in the order of its ports.</summary>
	public int[] PortIn { get; set; } = [];

	/// <summary>Where each segment leaves its <see cref="SegmentFrom"/>, across the rank from the item's centre.</summary>
	public double[] SegmentFromPort { get; set; } = [];

	/// <summary>Where each segment enters its <see cref="SegmentTo"/>, across the rank from the item's centre.</summary>
	public double[] SegmentToPort { get; set; } = [];

	/// <summary>The offset of each port into a node from the node's first, before the ports are centred.</summary>
	public double[] PortOffset { get; set; } = [];

	/// <summary>Where each item starts across its rank. It ends <see cref="ItemBreadth"/> further on.</summary>
	public double[] ItemStart { get; set; } = [];

	/// <summary>Where an item's segments ask it to be, whose median it slides toward.</summary>
	public double[] Wanted { get; set; } = [];

	/// <summary>The depth along the ranks of each rank's deepest node.</summary>
	public double[] LevelDepth { get; set; } = [];

	/// <summary>Where each rank starts along the ranks.</summary>
	public double[] LevelStart { get; set; } = [];

	/// <summary>Where the first track of the channel after each rank lies along the ranks.</summary>
	public double[] TrackBase { get; set; } = [];

	/// <summary>The track of each segment's jog in its channel, or -1 for a segment that runs straight.</summary>
	public int[] SegmentTrack { get; set; } = [];

	/// <summary>The jogs of one channel in the order they take tracks: those that go up, then those that go down.</summary>
	public int[] Jogs { get; set; } = [];

	/// <summary>
	/// The nets of one channel. A net is the jogs that take one track together: the branches that leave one shared
	/// dummy, or one jog alone.
	/// </summary>
	public int NetCount { get; set; }

	/// <summary>The least cross coordinate each net's jogs reach.</summary>
	public double[] NetLow { get; set; } = [];

	/// <summary>The most cross coordinate each net's jogs reach.</summary>
	public double[] NetHigh { get; set; } = [];

	/// <summary>The first jog of each net, whose next is in <see cref="NextJog"/>.</summary>
	public int[] NetFirst { get; set; } = [];

	/// <summary>The last jog of each net.</summary>
	public int[] NetLast { get; set; } = [];

	/// <summary>The next jog of each segment's net, or -1.</summary>
	public int[] NextJog { get; set; } = [];

	/// <summary>The nets of one channel in the order they take tracks.</summary>
	public int[] NetOrder { get; set; } = [];

	/// <summary>The track of the net at each place of <see cref="NetOrder"/>.</summary>
	public int[] NetTrack { get; set; } = [];

	/// <summary>The net of each shared dummy whose branches the channel has met, or -1.</summary>
	public int[] ItemNet { get; set; } = [];

	/// <summary>The points of one route while it is built, as x and y in turn.</summary>
	public double[] RoutePoints { get; set; } = [];

	/// <summary>The routes the slide rules try, each an edge with a route, in the order of the edges.</summary>
	public int SlideRouteCount { get; set; }

	/// <summary>The edge of each route the slide rules try.</summary>
	public int[] SlideRoute { get; set; } = [];

	/// <summary>The box around each route the slide rules try, as its least x, least y, most x and most y in turn.</summary>
	public double[] SlideBox { get; set; } = [];

	/// <summary>Whether something near each route changed since the slide rules last tried it.</summary>
	public bool[] SlideStale { get; set; } = [];

	/// <summary>The places one segment of a route is tried at.</summary>
	public double[] SlideTargets { get; set; } = [];

	/// <summary>The points of a route with one segment slid, as x and y in turn.</summary>
	public double[] SlideMoved { get; set; } = [];

	/// <summary>The points of <see cref="SlideMoved"/> without the points that no longer turn.</summary>
	public double[] SlideSimple { get; set; } = [];

	/// <summary>
	/// The stamp of each slot of the table of segments the slide rules found clear or not. A slot holds a segment when
	/// its stamp is <see cref="KnownStamp"/>.
	/// </summary>
	public int[] KnownSlot { get; set; } = [];

	/// <summary>The segment of each slot, as the x and y of its two points in turn.</summary>
	public double[] KnownKey { get; set; } = [];

	/// <summary>Whether the segment of each slot is the first or the last of its route.</summary>
	public bool[] KnownEnd { get; set; } = [];

	/// <summary>Whether the segment of each slot is clear.</summary>
	public bool[] KnownClear { get; set; } = [];

	/// <summary>The stamp of the slots the table holds now.</summary>
	public int KnownStamp { get; set; }

	/// <summary>The segments the table holds now.</summary>
	public int KnownCount { get; set; }

	/// <summary>The traces the slide rules of the last layout tried.</summary>
	public long SlideTries { get; set; }

	/// <summary>The points of other traces the slide rules of the last layout looked at.</summary>
	public long SlideWork { get; set; }

	/// <summary>The slides the slide rules of the last layout kept.</summary>
	public int SlideMoves { get; set; }

	/// <summary>Starts a layout of <paramref name="input"/>: gives the result, empty and sized to the graph.</summary>
	public DreadResult Start(DreadInput input)
	{
		_result.Reset(input.NodeCount, input.EdgeCount, input.GroupCount);
		_final.Reset(0, 0, 0);
		BandCount = 0;
		RankCount = 0;
		ItemCount = 0;
		SegmentCount = 0;
		ClearFrames = false;
		ClearOrder();
		return _result;
	}

	/// <summary>
	/// Gives the drawing of <paramref name="input"/>, empty and sized to it, while the result of <see cref="Start"/> holds
	/// the drawing of the work graph the layered path made of it.
	/// </summary>
	public DreadResult Drawing(DreadInput input)
	{
		_final.Reset(input.NodeCount, input.EdgeCount, input.GroupCount);
		return _final;
	}

	/// <summary>Makes <paramref name="check"/> the check of the layout that starts, or no check when it is null.</summary>
	public void Begin(DreadCheck? check)
	{
		Check = check ?? _noCheck;
	}

	/// <summary>Empties the buffers and keeps their room.</summary>
	public void Release()
	{
		Check = _noCheck;
		_result.Reset(0, 0, 0);
		_final.Reset(0, 0, 0);
		BandCount = 0;
		RankCount = 0;
		ItemCount = 0;
		SegmentCount = 0;
		ClearOrder();
	}

	private void ClearOrder()
	{
		ListCount = 0;
		UnitCount = 0;
		FlowArcs = 0;
		TrailLength = 0;
		FlowSource = 0;
		SidesWork = 0;
		SideOrders = 0;
		SidesCut = false;
		NetCount = 0;
		OrderCost = 0;
		Steps = 0;
		Trades = 0;
		Compared = 0;
		Checked = 0;
		Swaps = 0;
		Sweeps = 0;
		NetChecks = 0;
		EndRoom = 0;
		SlideRouteCount = 0;
		SlideTries = 0;
		SlideWork = 0;
		SlideMoves = 0;
	}

	/// <summary>Gives <paramref name="array"/> when it holds <paramref name="length"/> ints, or a new array of that length.</summary>
	public static int[] Ints(int[] array, int length) => array.Length >= length ? array : new int[length];

	/// <summary>Gives <paramref name="array"/> when it holds <paramref name="length"/> doubles, or a new array of that length.</summary>
	public static double[] Doubles(double[] array, int length) => array.Length >= length ? array : new double[length];

	/// <summary>Gives <paramref name="array"/> when it holds <paramref name="length"/> bools, or a new array of that length.</summary>
	public static bool[] Bools(bool[] array, int length) => array.Length >= length ? array : new bool[length];
}
