// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class DreadScratch {
	final DreadResult _result = DreadResult();
	final DreadResult _final = DreadResult();
	final DreadCheck _noCheck = DreadCheck(null);
	late DreadCheck check;
	DreadHolds? holds = null;
	Float64List itemHeld = Float64List.fromList([]);
	double heldWeight = 0.0;
	final DreadForest forest = DreadForest();
	final DreadTree tree = DreadTree();
	bool clearFrames = false;
	int unfit = 0;
	int bandCount = 0;
	Int32List nodeClass = Int32List.fromList([]);
	Int32List classNext = Int32List.fromList([]);
	List<bool> nodeFixed = List<bool>.of([], growable: false);
	Float64List nodeLoopRoom = Float64List.fromList([]);
	Int32List nodeLoops = Int32List.fromList([]);
	Int32List nodeLoopSeen = Int32List.fromList([]);
	Int32List rankFlatSeen = Int32List.fromList([]);
	Float64List nodeLoopAt = Float64List.fromList([]);
	Int32List edgeFrameLoop = Int32List.fromList([]);
	Int32List edgeCutSource = Int32List.fromList([]);
	Int32List edgeCutTarget = Int32List.fromList([]);
	Int32List rankFlats = Int32List.fromList([]);
	double endRoom = 0.0;
	Float64List segmentNearFromBreadth = Float64List.fromList([]);
	Float64List segmentNearFromDepth = Float64List.fromList([]);
	Float64List segmentNearToBreadth = Float64List.fromList([]);
	Float64List segmentNearToDepth = Float64List.fromList([]);
	Float64List segmentFromMarker = Float64List.fromList([]);
	Float64List segmentToMarker = Float64List.fromList([]);
	List<bool> groupHolds = List<bool>.of([], growable: false);
	List<bool> groupEnd = List<bool>.of([], growable: false);
	List<bool> groupFrameNode = List<bool>.of([], growable: false);
	List<bool> groupDropped = List<bool>.of([], growable: false);
	Int32List groupWork = Int32List.fromList([]);
	Int32List groupNode = Int32List.fromList([]);
	Int32List workRep = Int32List.fromList([]);
	Float64List endWidth = Float64List.fromList([]);
	Float64List endHeight = Float64List.fromList([]);
	Float64List endRow = Float64List.fromList([]);
	Float64List endTallest = Float64List.fromList([]);
	Float64List endNextX = Float64List.fromList([]);
	Float64List endNextY = Float64List.fromList([]);
	Int32List nodeBand = Int32List.fromList([]);
	Int32List bandGroup = Int32List.fromList([]);
	Int32List bandParent = Int32List.fromList([]);
	Int32List groupBand = Int32List.fromList([]);
	Int32List groupChain = Int32List.fromList([]);
	Float64List emptyWidth = Float64List.fromList([]);
	Float64List emptyHeight = Float64List.fromList([]);
	Float64List emptyRow = Float64List.fromList([]);
	Float64List emptyTallest = Float64List.fromList([]);
	Float64List emptyNextX = Float64List.fromList([]);
	Float64List emptyNextY = Float64List.fromList([]);
	Int32List flattenList = Int32List.fromList([]);
	Int32List flattenAt = Int32List.fromList([]);
	Int32List flattenSlot = Int32List.fromList([]);
	Float64List bandRoomBefore = Float64List.fromList([]);
	Float64List bandRoomAfter = Float64List.fromList([]);
	Float64List rankRoomBefore = Float64List.fromList([]);
	Float64List rankRoomAfter = Float64List.fromList([]);
	Float64List frameFirst = Float64List.fromList([]);
	Float64List frameLast = Float64List.fromList([]);
	Int32List groupChildStart = Int32List.fromList([]);
	Int32List groupChildren = Int32List.fromList([]);
	Float64List groupKeys = Float64List.fromList([]);
	Int32List groupTrial = Int32List.fromList([]);
	Int32List groupBest = Int32List.fromList([]);
	Int32List groupIndex = Int32List.fromList([]);
	Int32List groupPlace = Int32List.fromList([]);
	Int32List groupPrefix = Int32List.fromList([]);
	Int32List demandU = Int32List.fromList([]);
	Int32List demandW = Int32List.fromList([]);
	Int32List demandUnit = Int32List.fromList([]);
	List<bool> demandMask = List<bool>.of([], growable: false);
	Int32List itemUnit = Int32List.fromList([]);
	Int32List unitItem = Int32List.fromList([]);
	int unitCount = 0;
	Int32List unitGap = Int32List.fromList([]);
	Int32List itemGap = Int32List.fromList([]);
	Int32List groupBase = Int32List.fromList([]);
	Int32List groupPerm = Int32List.fromList([]);
	Float64List groupKeyAt = Float64List.fromList([]);
	Int32List itemVar = Int32List.fromList([]);
	Int32List implyStart = Int32List.fromList([]);
	Int32List implyTo = Int32List.fromList([]);
	Int32List literalValue = Int32List.fromList([]);
	Int32List trail = Int32List.fromList([]);
	int trailLength = 0;
	Int32List itemCut = Int32List.fromList([]);
	Int32List itemStartGap = Int32List.fromList([]);
	Int32List bandItemStart = Int32List.fromList([]);
	Int32List bandItems = Int32List.fromList([]);
	List<bool> sidesMoved = List<bool>.of([], growable: false);
	Int32List flowHead = Int32List.fromList([]);
	Int32List flowNext = Int32List.fromList([]);
	Int32List flowTo = Int32List.fromList([]);
	Int32List flowCap = Int32List.fromList([]);
	Int32List flowVia = Int32List.fromList([]);
	Int32List flowQueue = Int32List.fromList([]);
	int flowArcs = 0;
	int flowSource = 0;
	int sidesWork = 0;
	int sideWorkLimit = 20000000;
	int sideOrders = 0;
	bool sidesCut = false;
	Int32List bandFirst = Int32List.fromList([]);
	Int32List bandLast = Int32List.fromList([]);
	Float64List bandKey = Float64List.fromList([]);
	Float64List nodeKey = Float64List.fromList([]);
	Int32List nodeOrder = Int32List.fromList([]);
	List<bool> edgeSkipped = List<bool>.of([], growable: false);
	List<bool> edgeTurned = List<bool>.of([], growable: false);
	Int32List edgeTail = Int32List.fromList([]);
	Int32List edgeHead = Int32List.fromList([]);
	int rankCount = 0;
	Int32List nodeRank = Int32List.fromList([]);
	Int32List tailStart = Int32List.fromList([]);
	Int32List tailEdges = Int32List.fromList([]);
	int itemCount = 0;
	int segmentCount = 0;
	Int32List nodeItem = Int32List.fromList([]);
	Int32List itemKind = Int32List.fromList([]);
	Int32List itemNode = Int32List.fromList([]);
	Int32List itemBand = Int32List.fromList([]);
	Int32List itemRank = Int32List.fromList([]);
	Float64List itemKey = Float64List.fromList([]);
	Float64List itemBreadth = Float64List.fromList([]);
	Int32List itemInStart = Int32List.fromList([]);
	Int32List itemIn = Int32List.fromList([]);
	Int32List itemOutStart = Int32List.fromList([]);
	Int32List itemOut = Int32List.fromList([]);
	Int32List segmentFrom = Int32List.fromList([]);
	Int32List segmentTo = Int32List.fromList([]);
	Int32List segmentEdge = Int32List.fromList([]);
	Float64List segmentLabelBreadth = Float64List.fromList([]);
	Float64List segmentLabelDepth = Float64List.fromList([]);
	List<bool> edgeJoined = List<bool>.of([], growable: false);
	Int32List chainStart = Int32List.fromList([]);
	Int32List chain = Int32List.fromList([]);
	Int32List borderTop = Int32List.fromList([]);
	Int32List borderBottom = Int32List.fromList([]);
	Int32List sortSpare = Int32List.fromList([]);
	Float64List edgeKey = Float64List.fromList([]);
	Int32List edgeOrder = Int32List.fromList([]);
	Int32List outStart = Int32List.fromList([]);
	Int32List outEdges = Int32List.fromList([]);
	Int32List visitState = Int32List.fromList([]);
	Int32List visitNext = Int32List.fromList([]);
	Int32List visitStack = Int32List.fromList([]);
	Int32List nodeLow = Int32List.fromList([]);
	Int32List nodeComponent = Int32List.fromList([]);
	Int32List componentStack = Int32List.fromList([]);
	Int32List reachHead = Int32List.fromList([]);
	Int32List reachNext = Int32List.fromList([]);
	Int32List reachSeen = Int32List.fromList([]);
	Int32List inDegree = Int32List.fromList([]);
	Int32List waiting = Int32List.fromList([]);
	Int32List queue = Int32List.fromList([]);
	Int32List bandSinkRank = Int32List.fromList([]);
	Int32List edgeShare = Int32List.fromList([]);
	Int32List edgeSharedRun = Int32List.fromList([]);
	Int32List shareStart = Int32List.fromList([]);
	Int32List passing = Int32List.fromList([]);
	Int32List trunkSegment = Int32List.fromList([]);
	int listCount = 0;
	Int32List listStart = Int32List.fromList([]);
	Int32List listRank = Int32List.fromList([]);
	Int32List blocks = Int32List.fromList([]);
	Int32List topList = Int32List.fromList([]);
	Int32List innerList = Int32List.fromList([]);
	Int32List rankStart = Int32List.fromList([]);
	Int32List rankItems = Int32List.fromList([]);
	Int32List itemPlace = Int32List.fromList([]);
	Int32List rankSegmentStart = Int32List.fromList([]);
	Int32List rankSegments = Int32List.fromList([]);
	Float64List channelCost = Float64List.fromList([]);
	double orderCost = 0.0;
	int steps = 0;
	int trades = 0;
	int compared = 0;
	int checked_ = 0;
	int swaps = 0;
	int netChecks = 0;
	int sweeps = 0;
	Float64List rankMiddle = Float64List.fromList([]);
	Float64List placeCost = Float64List.fromList([]);
	Int32List upper = Int32List.fromList([]);
	Int32List lower = Int32List.fromList([]);
	Int32List fenwick = Int32List.fromList([]);
	Int32List bucketEnd = Int32List.fromList([]);
	Int32List bucketPlaces = Int32List.fromList([]);
	Int32List keptBlocks = Int32List.fromList([]);
	Int32List sortBlocks = Int32List.fromList([]);
	Float64List sortKeys = Float64List.fromList([]);
	Int32List headStart = Int32List.fromList([]);
	Int32List headEdges = Int32List.fromList([]);
	Float64List freshCost = Float64List.fromList([]);
	List<bool> marked = List<bool>.of([], growable: false);
	Int32List touched = Int32List.fromList([]);
	Int32List affected = Int32List.fromList([]);
	Int32List portOut = Int32List.fromList([]);
	Int32List portIn = Int32List.fromList([]);
	Float64List segmentFromPort = Float64List.fromList([]);
	Float64List segmentToPort = Float64List.fromList([]);
	Float64List portOffset = Float64List.fromList([]);
	Float64List itemStart = Float64List.fromList([]);
	Float64List wanted = Float64List.fromList([]);
	Float64List levelDepth = Float64List.fromList([]);
	Float64List levelStart = Float64List.fromList([]);
	Float64List trackBase = Float64List.fromList([]);
	Int32List segmentTrack = Int32List.fromList([]);
	Int32List jogs = Int32List.fromList([]);
	int netCount = 0;
	Float64List netLow = Float64List.fromList([]);
	Float64List netHigh = Float64List.fromList([]);
	Int32List netFirst = Int32List.fromList([]);
	Int32List netLast = Int32List.fromList([]);
	Int32List nextJog = Int32List.fromList([]);
	Int32List netOrder = Int32List.fromList([]);
	Int32List netTrack = Int32List.fromList([]);
	Int32List itemNet = Int32List.fromList([]);
	Float64List routePoints = Float64List.fromList([]);
	int slideRouteCount = 0;
	Int32List slideRoute = Int32List.fromList([]);
	Float64List slideBox = Float64List.fromList([]);
	List<bool> slideStale = List<bool>.of([], growable: false);
	Float64List slideTargets = Float64List.fromList([]);
	Float64List slideMoved = Float64List.fromList([]);
	Float64List slideSimple = Float64List.fromList([]);
	Int32List knownSlot = Int32List.fromList([]);
	Float64List knownKey = Float64List.fromList([]);
	List<bool> knownEnd = List<bool>.of([], growable: false);
	List<bool> knownClear = List<bool>.of([], growable: false);
	int knownStamp = 0;
	int knownCount = 0;
	int slideTries = 0;
	int slideWork = 0;
	int slideMoves = 0;

	DreadScratch() {
		this.check = this._noCheck;
	}

	int get size {
		int size = ((this._result.size + this._final.size) + this.forest.size) + this.tree.size;
		size += ((((((this.nodeClass.length + this.classNext.length) + this.nodeFixed.length) + this.nodeLoopRoom.length) + this.nodeLoops.length) + this.nodeLoopAt.length) + this.nodeLoopSeen.length) + this.rankFlatSeen.length;
		size += ((this.edgeFrameLoop.length + this.edgeCutSource.length) + this.edgeCutTarget.length) + this.rankFlats.length;
		size += ((this.segmentNearFromBreadth.length + this.segmentNearFromDepth.length) + this.segmentNearToBreadth.length) + this.segmentNearToDepth.length;
		size += this.segmentFromMarker.length + this.segmentToMarker.length;
		size += (((this.groupHolds.length + this.groupEnd.length) + this.groupFrameNode.length) + this.groupDropped.length) + this.groupWork.length;
		size += ((((this.groupNode.length + this.workRep.length) + this.endWidth.length) + this.endHeight.length) + this.endRow.length) + this.endTallest.length;
		size += (this.endNextX.length + this.endNextY.length) + this.itemHeld.length;
		size += (((this.nodeBand.length + this.bandGroup.length) + this.bandFirst.length) + this.bandLast.length) + this.bandKey.length;
		size += (((this.bandParent.length + this.groupBand.length) + this.groupChain.length) + this.emptyWidth.length) + this.emptyHeight.length;
		size += ((this.emptyRow.length + this.emptyTallest.length) + this.emptyNextX.length) + this.emptyNextY.length;
		size += (((this.flattenList.length + this.flattenAt.length) + this.flattenSlot.length) + this.bandRoomBefore.length) + this.bandRoomAfter.length;
		size += (((this.groupChildStart.length + this.groupChildren.length) + this.groupKeys.length) + this.groupTrial.length) + this.groupBest.length;
		size += (((this.groupIndex.length + this.groupPlace.length) + this.groupPrefix.length) + this.demandU.length) + this.demandW.length;
		size += (((this.demandUnit.length + this.demandMask.length) + this.itemUnit.length) + this.unitItem.length) + this.unitGap.length;
		size += ((((this.groupBase.length + this.groupPerm.length) + this.groupKeyAt.length) + this.itemVar.length) + this.implyStart.length) + this.implyTo.length;
		size += this.literalValue.length + this.trail.length;
		size += ((((this.itemGap.length + this.itemCut.length) + this.itemStartGap.length) + this.bandItemStart.length) + this.bandItems.length) + this.sidesMoved.length;
		size += ((((this.flowHead.length + this.flowNext.length) + this.flowTo.length) + this.flowCap.length) + this.flowVia.length) + this.flowQueue.length;
		size += ((this.rankRoomBefore.length + this.rankRoomAfter.length) + this.frameFirst.length) + this.frameLast.length;
		size += ((((this.nodeKey.length + this.nodeOrder.length) + this.edgeSkipped.length) + this.edgeTurned.length) + this.edgeTail.length) + this.edgeHead.length;
		size += (this.nodeRank.length + this.tailStart.length) + this.tailEdges.length;
		size += ((((this.nodeItem.length + this.itemKind.length) + this.itemNode.length) + this.itemBand.length) + this.itemRank.length) + this.itemKey.length;
		size += (((this.itemBreadth.length + this.itemInStart.length) + this.itemIn.length) + this.itemOutStart.length) + this.itemOut.length;
		size += (((this.segmentFrom.length + this.segmentTo.length) + this.segmentEdge.length) + this.segmentLabelBreadth.length) + this.segmentLabelDepth.length;
		size += (((this.edgeJoined.length + this.chainStart.length) + this.chain.length) + this.borderTop.length) + this.borderBottom.length;
		size += ((((this.sortSpare.length + this.outStart.length) + this.outEdges.length) + this.visitState.length) + this.visitNext.length) + this.visitStack.length;
		size += (((this.edgeKey.length + this.edgeOrder.length) + this.nodeLow.length) + this.nodeComponent.length) + this.componentStack.length;
		size += (this.reachHead.length + this.reachNext.length) + this.reachSeen.length;
		size += ((this.inDegree.length + this.waiting.length) + this.queue.length) + this.bandSinkRank.length;
		size += (((this.edgeShare.length + this.edgeSharedRun.length) + this.shareStart.length) + this.passing.length) + this.trunkSegment.length;
		size += (((this.listStart.length + this.listRank.length) + this.blocks.length) + this.topList.length) + this.innerList.length;
		size += (((this.rankStart.length + this.rankItems.length) + this.itemPlace.length) + this.rankSegmentStart.length) + this.rankSegments.length;
		size += (((this.channelCost.length + this.rankMiddle.length) + this.placeCost.length) + this.upper.length) + this.lower.length;
		size += ((((this.fenwick.length + this.bucketEnd.length) + this.bucketPlaces.length) + this.keptBlocks.length) + this.sortBlocks.length) + this.sortKeys.length;
		size += ((((this.headStart.length + this.headEdges.length) + this.freshCost.length) + this.marked.length) + this.touched.length) + this.affected.length;
		size += (((this.portOut.length + this.portIn.length) + this.segmentFromPort.length) + this.segmentToPort.length) + this.portOffset.length;
		size += (((this.itemStart.length + this.wanted.length) + this.levelDepth.length) + this.levelStart.length) + this.trackBase.length;
		size += ((((this.segmentTrack.length + this.jogs.length) + this.netLow.length) + this.netHigh.length) + this.netFirst.length) + this.netLast.length;
		size += (((this.nextJog.length + this.netOrder.length) + this.netTrack.length) + this.itemNet.length) + this.routePoints.length;
		size += ((this.slideRoute.length + this.slideBox.length) + this.slideStale.length) + this.slideTargets.length;
		size += ((((this.slideMoved.length + this.slideSimple.length) + this.knownSlot.length) + this.knownKey.length) + this.knownEnd.length) + this.knownClear.length;
		return size;
	}

	bool get holdsNoGraph {
		return (((((((((((((this._result.nodeCount == 0) && (this._result.edgeCount == 0)) && (this._result.groupCount == 0)) && (this._result.pointCount == 0)) && (this._final.nodeCount == 0)) && (this._final.edgeCount == 0)) && (this._final.groupCount == 0)) && (this._final.pointCount == 0)) && (this.bandCount == 0)) && (this.rankCount == 0)) && (this.itemCount == 0)) && (this.segmentCount == 0)) && (this.listCount == 0)) && (this.slideRouteCount == 0);
	}

	DreadResult start(DreadInput input) {
		this._result.reset(input.nodeCount, input.edgeCount, input.groupCount);
		this._final.reset(0, 0, 0);
		this.bandCount = 0;
		this.rankCount = 0;
		this.itemCount = 0;
		this.segmentCount = 0;
		this.clearFrames = false;
		this.clearOrder();
		return this._result;
	}

	DreadResult drawing(DreadInput input) {
		this._final.reset(input.nodeCount, input.edgeCount, input.groupCount);
		return this._final;
	}

	void begin(DreadCheck? check) {
		this.check = check ?? this._noCheck;
	}

	void release() {
		this.check = this._noCheck;
		this._result.reset(0, 0, 0);
		this._final.reset(0, 0, 0);
		this.bandCount = 0;
		this.rankCount = 0;
		this.itemCount = 0;
		this.segmentCount = 0;
		this.clearOrder();
	}

	void clearOrder() {
		this.listCount = 0;
		this.unitCount = 0;
		this.flowArcs = 0;
		this.trailLength = 0;
		this.flowSource = 0;
		this.sidesWork = 0;
		this.sideOrders = 0;
		this.sidesCut = false;
		this.netCount = 0;
		this.orderCost = 0.0;
		this.steps = 0;
		this.trades = 0;
		this.compared = 0;
		this.checked_ = 0;
		this.swaps = 0;
		this.sweeps = 0;
		this.netChecks = 0;
		this.endRoom = 0.0;
		this.slideRouteCount = 0;
		this.slideTries = 0;
		this.slideWork = 0;
		this.slideMoves = 0;
	}

	static Int32List ints(Int32List array, int length) {
		return (array.length >= length) ? array : (Int32List(length));
	}

	static Float64List doubles(Float64List array, int length) {
		return (array.length >= length) ? array : (Float64List(length));
	}

	static List<bool> bools(List<bool> array, int length) {
		return (array.length >= length) ? array : (List<bool>.filled(length, false));
	}
}
