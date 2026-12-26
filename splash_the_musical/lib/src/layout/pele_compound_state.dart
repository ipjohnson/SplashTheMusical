// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleCompoundState {
	late final PeleCompound graph;
	int rootDirection = 0;
	late final PeleOptions options;
	late final PeleMetrics metrics;
	late final PeleScratch scratch;
	late final PeleArena arena;
	List<PeleCompoundLevel?> order = <PeleCompoundLevel?>[];
	int levelCount = 0;
	late final Int32List levelOf;
	late final Int32List depth;
	int budget = 0;
	int portCount = 0;
	Int32List portEdge = Int32List.fromList([]);
	Int32List portInner = Int32List.fromList([]);
	List<bool> portOut = List<bool>.of([], growable: false);
	Int32List portSide = Int32List.fromList([]);
	List<bool> portBelow = List<bool>.of([], growable: false);
	Float64List portHint = Float64List.fromList([]);
	Float64List portX = Float64List.fromList([]);
	Float64List portY = Float64List.fromList([]);
	List<PeleRoute?> portRoute = <PeleRoute?>[];
	Int32List portLevel = Int32List.fromList([]);
	late final Int32List pathStart;
	late final Int32List loops;
	int loopCount = 0;
	late final Int32List stray;
	int strayCount = 0;
	Int32List ownEdge = Int32List.fromList([]);
	Int32List ownGroup = Int32List.fromList([]);
	Int32List ownMember = Int32List.fromList([]);
	List<bool> ownFromGroup = List<bool>.of([], growable: false);
	Float64List ownOffset = Float64List.fromList([]);
	int ownCount = 0;
	double ownGapX = 0.0;
	double ownGapY = 0.0;
	late final Int32List local;
	bool ordered = false;
	late final Float64List key;
	bool levels = false;
	bool keyed = false;
	bool flat = false;
	int flatCrossings = 0;
	PeleLevel? flatLayer = null;
	Int32List flatEdgeOf = Int32List.fromList([]);
	Int32List flatLast = Int32List.fromList([]);

	PeleCompoundState(PeleCompound graph, int rootDirection, PeleOptions options, PeleScratch scratch) {
		this.graph = graph;
		this.rootDirection = rootDirection;
		this.options = options;
		this.metrics = options.metrics;
		this.scratch = scratch;
		this.arena = scratch.arena;
		int n = graph.itemCount;
		this.levelOf = this.arena.ints(n);
		this.depth = this.arena.ints(n);
		this.local = this.arena.ints(n);
		this.key = this.arena.doubles(n);
		for (int i = 0; i < n; i++) {
			this.levelOf[i] = -1;
			this.key[i] = double.nan;
		}
		this.pathStart = this.arena.ints((2 * graph.edgeCount) + 1);
		this.loops = this.arena.ints(graph.edgeCount);
		this.stray = this.arena.ints(graph.edgeCount);
	}

	int portOf(int level, int edge, bool leaves) {
		int from = this.pathStart[(2 * edge) + (leaves ? 0 : 1)];
		int to = this.pathStart[(2 * edge) + (leaves ? 1 : 2)];
		for (int p = from; p < to; p++) {
			if (this.portLevel[p] == level) {
				return p;
			}
		}
		return -1;
	}

	bool endpointBelow(int item, int edge, bool leaves) {
		return (leaves ? this.graph.source[edge] : this.graph.target[edge]) != item;
	}

	PeleCompoundLevel levelAround(int item) {
		return this.order[this.levelIndexAround(item)]!;
	}

	int levelIndexAround(int item) {
		return (this.graph.parent[item] < 0) ? 0 : this.levelOf[this.graph.parent[item]];
	}

	void addPort(int level, int edge, int inner, bool leaves, int a, int b) {
		int p = this.portCount;
		if (this.portEdge.length <= p) {
			int size = math.max(16, p * 2);
			this.portEdge = this.grown(this.portEdge, size);
			this.portInner = this.grown(this.portInner, size);
			this.portSide = this.grown(this.portSide, size);
			this.portLevel = this.grown(this.portLevel, size);
			List<bool> outs = this.arena.bools(size);
			outs.setRange(0, p, this.portOut, 0);
			this.portOut = outs;
			List<bool> below = this.arena.bools(size);
			below.setRange(0, p, this.portBelow, 0);
			this.portBelow = below;
			this.portHint = this.grownDoubles(this.portHint, size);
			this.portX = this.grownDoubles(this.portX, size);
			this.portY = this.grownDoubles(this.portY, size);
			List<PeleRoute?> routes = List<PeleRoute?>.filled(size, null);
			routes.setRange(0, p, this.portRoute, 0);
			this.portRoute = routes;
		}
		PeleCompoundLevel? lv = this.order[level];
		int side = 0;
		if (a == b) {
			side = leaves ? PeleDirection.opposite(PeleDirection.startSide(lv!.direction)) : PeleDirection.startSide(lv!.direction);
		}
		this.portEdge[p] = edge;
		this.portInner[p] = inner;
		this.portOut[p] = leaves;
		this.portSide[p] = side;
		this.portBelow[p] = ((a == b) && (lv!.id == a)) && (side == 0);
		this.portHint[p] = double.nan;
		this.portX[p] = 0.0;
		this.portY[p] = 0.0;
		this.portRoute[p] = this.arena.route();
		this.portLevel[p] = level;
		this.portCount = p + 1;
		lv!.portCount++;
	}

	Int32List grown(Int32List from, int size) {
		Int32List to = this.arena.ints(size);
		to.setRange(0, from.length, from, 0);
		return to;
	}

	Float64List grownDoubles(Float64List from, int size) {
		Float64List to = this.arena.doubles(size);
		to.setRange(0, from.length, from, 0);
		return to;
	}
}
