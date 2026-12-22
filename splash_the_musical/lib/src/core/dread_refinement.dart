// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DreadRefinement {
	static const double PortOffset = 6.0;
	static const double Turn = 22.0;
	bool canSpreadPairs = false;
	late LayoutGraph _graph;
	DreadCheck? _check = null;
	bool _horizontal = false;
	int _sign = 0;

	DreadRefinement.ofLayoutGraphDreadCheck(LayoutGraph graph, DreadCheck? check) {
		this.canSpreadPairs = DreadRefinement.eligibleForPairs(graph);
		this._graph = graph;
		this._check = check;
		int t8754_p;
		this._horizontal = ((t8754_p = graph.direction) == 2) || (t8754_p == 3);
		int t8755_p;
		this._sign = (((t8755_p = graph.direction) == 3) || (t8755_p == 1)) ? (-1) : 1;
	}

	DreadRefinement();

	DreadRefinement._copy(DreadRefinement other) {
		this.canSpreadPairs = other.canSpreadPairs;
		this._graph = other._graph;
		this._check = other._check;
		this._horizontal = other._horizontal;
		this._sign = other._sign;
	}

	DreadRefinement copy() {
		return DreadRefinement._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DreadRefinement && this.canSpreadPairs == other.canSpreadPairs && this._graph == other._graph && this._check == other._check && this._horizontal == other._horizontal && this._sign == other._sign;
	}

	@override
	int get hashCode => Object.hash(this.canSpreadPairs, this._graph, this._check, this._horizontal, this._sign);

	double rank(int index) {
		LayoutNode node = this._graph.nodes[index];
		return this.along(LayoutPoint.ofDoubleDouble(node.x, node.y));
	}

	double lane(int index) {
		LayoutNode node = this._graph.nodes[index];
		return this.across(LayoutPoint.ofDoubleDouble(node.x, node.y));
	}

	double half(int index) {
		LayoutNode node = this._graph.nodes[index];
		return (this._horizontal ? node.height : node.width) / 2.0;
	}

	double face(int index, int side) {
		LayoutNode node = this._graph.nodes[index];
		return this.rank(index) + (((side.toDouble()) * (this._horizontal ? node.width : node.height)) / 2.0);
	}

	LayoutEdge? link(int source, int target) {
		List<LayoutEdge> t8718_l = this._graph.edges;
		int t8719_n = t8718_l.length;
		for (int t8720_i = 0; t8720_i < t8719_n; t8720_i++) {
			LayoutEdge edge = t8718_l[t8720_i];
			{
				if ((edge.source == source) && (edge.target == target)) {
					return edge;
				}
			}
		}
		return null;
	}

	bool room(int node, int side, int expected) {
		List<LayoutEdge> t8721_l = this._graph.edges;
		int t8722_n = t8721_l.length;
		for (int t8723_i = 0; t8723_i < t8722_n; t8723_i++) {
			LayoutEdge edge = t8721_l[t8723_i];
			{
				if (((edge.source == node) && (((side.toDouble()) * (this.rank(edge.target) - this.rank(node))) > 0.0)) || ((edge.target == node) && (((side.toDouble()) * (this.rank(edge.source) - this.rank(node))) > 0.0))) {
					expected--;
				}
			}
		}
		return expected == 0;
	}

	static bool eligibleForPairs(LayoutGraph graph) {
		int t8724_p = 0;
		if (((graph.nodes.length > 8) || (((t8724_p = graph.edges.length) < 2) || (t8724_p > 10))) || (graph.groups.length != 0)) {
			return false;
		}
		List<LayoutEdge> t8725_l = graph.edges;
		int t8726_n = t8725_l.length;
		for (int t8727_i = 0; t8727_i < t8726_n; t8727_i++) {
			LayoutEdge edge = t8725_l[t8727_i];
			{
				LayoutLabel t8729_p;
				List<LayoutLabel> t8728_p;
				if (((((edge.invisible || (edge.source < 0)) || (edge.target < 0)) || (edge.source == edge.target)) || (edge.labels.length > 1)) || (((t8728_p = edge.labels) != null) && ((t8728_p.length == 1) && (((t8729_p = t8728_p[0]) != null) && (!(t8729_p.placement == 0)))))) {
					return false;
				}
			}
		}
		return true;
	}

	void spreadPairs() {
		if (!this.canSpreadPairs) {
			return;
		}
		List<LayoutEdge> t8731_l = this._graph.edges;
		int t8732_n = t8731_l.length;
		for (int t8733_i = 0; t8733_i < t8732_n; t8733_i++) {
			LayoutEdge edge = t8731_l[t8733_i];
			{
				int t8734_p;
				if (((t8734_p = edge.points.length) < 2) || (t8734_p > 12)) {
					return;
				}
				if (DreadRefinement.named(edge)) {
					LayoutLabel label = edge.labels[0];
					LayoutPoint centre = LayoutPoint.ofDoubleDouble(label.x, label.y);
					if (!this.free(centre, centre, edge, label.width, label.height)) {
						return;
					}
				}
			}
		}
		for (int n = 0; n < this._graph.nodes.length; n++) {
			if ((this.half(n) < 14.0) || (!this.room(n, 1, 2))) {
				continue;
			}
			LayoutEdge? first = null;
			LayoutEdge? second = null;
			List<LayoutEdge> t8735_l = this._graph.edges;
			int t8736_n = t8735_l.length;
			for (int t8737_i = 0; t8737_i < t8736_n; t8737_i++) {
				LayoutEdge edge = t8735_l[t8737_i];
				{
					if (((edge.source == n) && DreadRefinement.named(edge)) && (this.face(n, 1) < this.face(edge.target, -1))) {
						second = first;
						first = edge;
					}
				}
			}
			if (first == null) {
				continue;
			}
			if (second == null) {
				LayoutEdge? reverse = this.link(first!.target, n);
				if (((reverse != null) && DreadRefinement.named(reverse!)) && this.room(first!.target, -1, 2)) {
					this.opposite(first!, reverse!);
				}
			} else if (first!.target != second!.target) {
				if (this.rank(first!.target) >= this.rank(second!.target)) {
					LayoutEdge t8738_d = second!;
					LayoutEdge t8739_d = first!;
					first = t8738_d;
					second = t8739_d;
				}
				this.fork(first!, second!);
			}
		}
	}

	void opposite(LayoutEdge forward, LayoutEdge reverse) {
		int source = forward.source;
		int target = forward.target;
		double start = this.face(source, 1);
		double end = this.face(target, -1);
		double axis = this.lane(source);
		LayoutLabel a = forward.labels[0];
		LayoutLabel b = reverse.labels[0];
		double spare = ((end - start) - math.max(this.length(a), this.length(b))) / 2.0;
		if (((spare < 32.0) || (this.half(target) < 14.0)) || (!DreadRefinement.same(axis, this.lane(target)))) {
			return;
		}
		double turn = math.min(22.0, spare - 14.0);
		double spread = math.max((math.max(this.depth(a), this.depth(b)) / 2.0) + 9.0, math.min(32.0, math.min(this.half(source), this.half(target))));
		double middle = (start + end) / 2.0;
		double top = axis - spread;
		double bottom = axis + spread;
		double up = axis - 6.0;
		double down = axis + 6.0;
		this.tryPair(forward, this.point(middle, top), <LayoutPoint?>[this.point(start, up), this.point(start + turn, up), this.point(start + turn, top), this.point(end - turn, top), this.point(end - turn, up), this.point(end, up)], 0, 6, reverse, this.point(middle, bottom), <LayoutPoint?>[this.point(end, down), this.point(end - turn, down), this.point(end - turn, bottom), this.point(start + turn, bottom), this.point(start + turn, down), this.point(start, down)], 0, 6, null, const <LayoutPoint?>[], 0, 0);
	}

	void fork(LayoutEdge near, LayoutEdge far) {
		int source = near.source;
		int branch = near.target;
		int target = far.target;
		double start = this.face(source, 1);
		double end = this.face(branch, -1);
		double axis = this.lane(source);
		double lane = this.lane(branch);
		int side = (lane - axis).sign.toInt();
		double width = math.max(this.length(near.labels[0]), this.length(far.labels[0]));
		if ((((lane - axis).abs() <= 6.0) || (!this.room(branch, -1, 1))) || ((end - start) < (width + 50.0))) {
			return;
		}
		double turn = start + 22.0;
		double middle = ((turn + end) - 6.0) / 2.0;
		double exit = axis + ((side.toDouble()) * 6.0);
		double other = axis - ((side.toDouble()) * 6.0);
		double finish = this.face(target, -1);
		List<LayoutPoint?> shortRoute_a = <LayoutPoint?>[this.point(start, exit), this.point(turn, exit), this.point(turn, lane), this.point(end, lane)];
		int shortRoute_o = 0;
		int shortRoute_n = 4;
		LayoutEdge? join = this.link(branch, target);
		if (join == null) {
			double farLane = this.lane(target);
			if (((DreadRefinement.same(this.rank(branch), this.rank(target)) && this.room(target, -1, 1)) && (((side.toDouble()) * (farLane - axis)) < (-6.0))) && (finish >= ((middle + (width / 2.0)) + 15.0))) {
				this.tryPair(near, this.point(middle, lane), shortRoute_a, shortRoute_o, shortRoute_n, far, this.point(middle, farLane), <LayoutPoint?>[this.point(start, other), this.point(turn, other), this.point(turn, farLane), this.point(finish, farLane)], 0, 4, null, const <LayoutPoint?>[], 0, 0);
			}
			return;
		}
		double leave = this.face(branch, 1);
		if ((((((DreadRefinement.named(join!) || (!this.room(branch, 1, 1))) || (!this.room(target, -1, 2))) || (!DreadRefinement.same(this.lane(target), axis))) || ((finish - leave) < 44.0)) || (this.half(target) < 14.0)) || ((lane - axis).abs() <= 8.0)) {
			return;
		}
		double bypass = axis - ((side.toDouble()) * math.max((lane - axis).abs(), math.min(this.half(target), this.half(branch))));
		if ((bypass - lane).abs() < (this.half(branch) + 10.0)) {
			return;
		}
		double bend = (leave + finish) / 2.0;
		double arrival = axis - ((side * 8).toDouble());
		double merge = axis + ((side * 8).toDouble());
		this.tryPair(near, this.point(middle, lane), shortRoute_a, shortRoute_o, shortRoute_n, far, this.point(middle, bypass), <LayoutPoint?>[this.point(start, other), this.point(turn, other), this.point(turn, bypass), this.point(bend, bypass), this.point(bend, arrival), this.point(finish, arrival)], 0, 6, join!, <LayoutPoint?>[this.point(leave, lane), this.point(bend, lane), this.point(bend, merge), this.point(finish, merge)], 0, 4);
	}

	void tryPair(LayoutEdge a, LayoutPoint labelA, List<LayoutPoint?> routeA_a, int routeA_o, int routeA_n, LayoutEdge b, LayoutPoint labelB, List<LayoutPoint?> routeB_a, int routeB_o, int routeB_n, LayoutEdge? join, List<LayoutPoint?> routeJoin_a, int routeJoin_o, int routeJoin_n) {
		List<LayoutPoint?> t8740_a = List<LayoutPoint?>.filled(a.points.length, null);
		List<LayoutPoint?> oldA_a = t8740_a;
		int oldA_o = 0;
		int oldA_n = t8740_a.length;
		List<LayoutPoint?> t8741_a = List<LayoutPoint?>.filled(b.points.length, null);
		List<LayoutPoint?> oldB_a = t8741_a;
		int oldB_o = 0;
		int oldB_n = t8741_a.length;
		List<LayoutPoint?> t8742_a = List<LayoutPoint?>.filled((join == null) ? 0 : join!.points.length, null);
		List<LayoutPoint?> oldJoin_a = t8742_a;
		int oldJoin_o = 0;
		int oldJoin_n = t8742_a.length;
		List<LayoutPoint> t8743_l = a.points;
		int t8745_c = t8743_l.length;
		if (t8745_c > oldA_n) {
			throw ArgumentError("ArgumentException: Destination is too short.");
		}
		for (int t8744_i = 0; t8744_i < t8745_c; t8744_i++) {
			oldA_a[oldA_o + t8744_i] = t8743_l[t8744_i];
		}
		List<LayoutPoint> t8746_l = b.points;
		int t8748_c = t8746_l.length;
		if (t8748_c > oldB_n) {
			throw ArgumentError("ArgumentException: Destination is too short.");
		}
		for (int t8747_i = 0; t8747_i < t8748_c; t8747_i++) {
			oldB_a[oldB_o + t8747_i] = t8746_l[t8747_i];
		}
		if (join != null) {
			List<LayoutPoint> t8749_l = join!.points;
			int t8751_c = t8749_l.length;
			if (t8751_c > oldJoin_n) {
				throw ArgumentError("ArgumentException: Destination is too short.");
			}
			for (int t8750_i = 0; t8750_i < t8751_c; t8750_i++) {
				oldJoin_a[oldJoin_o + t8750_i] = t8749_l[t8750_i];
			}
		}
		LayoutPoint oldLabelA = LayoutPoint.ofDoubleDouble(a.labels[0].x, a.labels[0].y);
		LayoutPoint oldLabelB = LayoutPoint.ofDoubleDouble(b.labels[0].x, b.labels[0].y);
		DreadRefinement.replace(a, routeA_a, routeA_o, routeA_n, labelA);
		DreadRefinement.replace(b, routeB_a, routeB_o, routeB_n, labelB);
		DreadRefinement.replace(join, routeJoin_a, routeJoin_o, routeJoin_n, LayoutPoint());
		if (((!this.clearRoute(a)) || (!this.clearRoute(b))) || ((join != null) && (!this.clearRoute(join!)))) {
			DreadRefinement.replace(a, oldA_a, oldA_o, oldA_n, oldLabelA);
			DreadRefinement.replace(b, oldB_a, oldB_o, oldB_n, oldLabelB);
			DreadRefinement.replace(join, oldJoin_a, oldJoin_o, oldJoin_n, LayoutPoint());
		}
	}

	static void replace(LayoutEdge? edge, List<LayoutPoint?> route_a, int route_o, int route_n, LayoutPoint position) {
		if (edge == null) {
			return;
		}
		edge!.points.clear();
		List<LayoutPoint> t8752_l = edge!.points;
		for (int t8753_i = 0; t8753_i < route_n; t8753_i++) {
			t8752_l.add(route_a[route_o + t8753_i]!);
		}
		if (DreadRefinement.named(edge!)) {
			DreadRefinement.move(edge!.labels[0], position);
		}
	}

	bool clearRoute(LayoutEdge edge) {
		List<LayoutPoint> points = edge.points;
		if (((this.along(points[1]) - this.along(points[0])).abs() < (edge.sourceMarker + 4.0)) || ((this.along(points[points.length - 1]) - this.along(points[points.length - 2])).abs() < (edge.targetMarker + 4.0))) {
			return false;
		}
		if (DreadRefinement.named(edge)) {
			LayoutLabel label = edge.labels[0];
			LayoutPoint centre = LayoutPoint.ofDoubleDouble(label.x, label.y);
			if ((!this.free(centre, centre, edge, label.width, label.height)) || ((this.along(points[points.length - 1]) - this.along(centre)).abs() < (((this.length(label) / 2.0) + edge.targetMarker) + 4.0))) {
				return false;
			}
		}
		for (int i = 1; i < points.length; i++) {
			if (!this.free(points[i - 1], points[i], edge, 0.0, 0.0)) {
				return false;
			}
		}
		return true;
	}

	double along(LayoutPoint p) {
		return (this._sign.toDouble()) * (this._horizontal ? p.x : p.y);
	}

	double across(LayoutPoint p) {
		return this._horizontal ? p.y : p.x;
	}

	LayoutPoint point(double along, double across) {
		return this._horizontal ? (LayoutPoint.ofDoubleDouble((this._sign.toDouble()) * along, across)) : (LayoutPoint.ofDoubleDouble(across, (this._sign.toDouble()) * along));
	}

	double length(LayoutLabel label) {
		return this._horizontal ? label.width : label.height;
	}

	double depth(LayoutLabel label) {
		return this._horizontal ? label.height : label.width;
	}

	static bool same(double a, double b) {
		return (a - b).abs() < 0.01;
	}

	static bool named(LayoutEdge edge) {
		LayoutLabel t8757_p;
		List<LayoutLabel> t8756_p;
		return (!edge.invisible) && (((t8756_p = edge.labels) != null) && ((t8756_p.length == 1) && (((((t8757_p = t8756_p[0]) != null) && (t8757_p.placement == 0)) && (t8757_p.width > 0.0)) && (t8757_p.height > 0.0))));
	}

	void apply() {
		List<LayoutEdge> edges = this._graph.edges;
		int t8761_p;
		if (((t8761_p = edges.length) < 2) || (t8761_p > 256)) {
			return;
		}
		int items = this._graph.nodes.length + this._graph.groups.length;
		bool named = false;
		List<LayoutEdge> t8762_l = edges;
		int t8763_n = t8762_l.length;
		for (int t8764_i = 0; t8764_i < t8763_n; t8764_i++) {
			LayoutEdge edge = t8762_l[t8764_i];
			{
				items += edge.points.length + edge.labels.length;
				named |= DreadRefinement.named(edge);
			}
		}
		if ((!named) || ((items * (edges.length)) > 250000)) {
			return;
		}
		this.align();
		if (this._graph.groups.length == 0) {
			this.clearLabels();
			this.spreadPairs();
		}
		if (this._check != null) {
			this._check!.now();
		}
	}

	bool interval(LayoutEdge edge, Float64List low, Float64List high) {
		LayoutLabel label = edge.labels[0];
		LayoutPoint p = LayoutPoint.ofDoubleDouble(label.x, label.y);
		List<LayoutPoint> points = edge.points;
		for (int i = 1; i < points.length; i++) {
			LayoutPoint a = points[i - 1];
			LayoutPoint b = points[i];
			if (((DreadRefinement.same(this.across(a), this.across(p)) && DreadRefinement.same(this.across(b), this.across(p))) && (this.along(a) <= this.along(p))) && (this.along(p) <= this.along(b))) {
				low[0] = (this.along(a) + (this.length(label) / 2.0)) + ((i == 1) ? math.max(8.0, edge.sourceMarker + 4.0) : 8.0);
				high[0] = (this.along(b) - (this.length(label) / 2.0)) - ((i == (points.length - 1)) ? math.max(15.0, edge.targetMarker + 4.0) : 8.0);
				return low[0] <= high[0];
			}
		}
		low[0] = high[0] = 0.0;
		return false;
	}

	void align() {
		List<DreadRefinementRun?> t8765_a = List<DreadRefinementRun?>.filled(this._graph.edges.length, null);
		List<DreadRefinementRun?> runs_a = t8765_a;
		int runs_o = 0;
		int runs_n = t8765_a.length;
		int count = 0;
		for (int i = 0; i < this._graph.edges.length; i++) {
			LayoutEdge edge = this._graph.edges[i];
			Float64List low = Float64List(1);
			Float64List high = Float64List(1);
			if ((((DreadRefinement.named(edge) && (edge.target >= 0)) && (edge.source >= 0)) && (edge.source != edge.target)) && this.interval(edge, low, high)) {
				LayoutNode target = this._graph.nodes[edge.target];
				runs_a[runs_o + (count++)] = DreadRefinementRun.ofIntDoubleDoubleDouble(i, this.along(LayoutPoint.ofDoubleDouble(target.x, target.y)), low[0], high[0]);
			}
		}
		while (count > 1) {
			DreadRefinementRun first = runs_a[runs_o]!;
			double low = first.low;
			double high = first.high;
			double min = double.infinity;
			double max = double.negativeInfinity;
			int end = 0;
			for (int i = 0; i < count; i++) {
				if (this._check != null) {
					this._check!.tick();
				}
				DreadRefinementRun run = runs_a[runs_o + i]!;
				if ((i == 0) || DreadRefinement.same(run.rank, first.rank)) {
					LayoutLabel label = this._graph.edges[run.edge].labels[0];
					double along = this.along(LayoutPoint.ofDoubleDouble(label.x, label.y));
					min = math.min(min, along);
					max = math.max(max, along);
					low = math.max(low, run.low);
					high = math.min(high, run.high);
					runs_a[runs_o + i] = runs_a[runs_o + end]!;
					runs_a[runs_o + (end++)] = run;
				}
			}
			double middle = (low + high) / 2.0;
			if ((((end > 1) && (low <= high)) && ((max - min) >= 2.0)) && this.rowClear(runs_a, runs_o, end, middle)) {
				for (int i = 0; i < end; i++) {
					LayoutLabel label = this._graph.edges[runs_a[runs_o + i]!.edge].labels[0];
					DreadRefinement.move(label, this.point(middle, this.across(LayoutPoint.ofDoubleDouble(label.x, label.y))));
				}
			}
			int t8766_o = runs_o + end;
			int t8767_n = runs_n - end;
			runs_a = runs_a;
			runs_o = t8766_o;
			runs_n = t8767_n;
			count -= end;
		}
	}

	static void move(LayoutLabel label, LayoutPoint point) {
		double t8768_d = point.x;
		double t8769_d = point.y;
		label.x = t8768_d;
		label.y = t8769_d;
	}

	bool rowClear(List<DreadRefinementRun?> row_a, int row_o, int row_n, double middle) {
		for (int i = 0; i < row_n; i++) {
			LayoutEdge edge = this._graph.edges[row_a[row_o + i]!.edge];
			LayoutLabel label = edge.labels[0];
			double lane = this.across(LayoutPoint.ofDoubleDouble(label.x, label.y));
			LayoutPoint point = this.point(middle, lane);
			for (int j = 0; j < i; j++) {
				LayoutLabel other = this._graph.edges[row_a[row_o + j]!.edge].labels[0];
				if ((lane - this.across(LayoutPoint.ofDoubleDouble(other.x, other.y))).abs() < (((this.depth(label) + this.depth(other)) / 2.0) + 2.0)) {
					return false;
				}
			}
			List<LayoutGroup> t8770_l = this._graph.groups;
			int t8771_n = t8770_l.length;
			for (int t8772_i = 0; t8772_i < t8771_n; t8772_i++) {
				LayoutGroup frame = t8770_l[t8772_i];
				{
					double dx = (point.x - frame.x).abs();
					double dy = (point.y - frame.y).abs();
					bool inside = ((label.x - frame.x).abs() < (frame.width / 2.0)) && ((label.y - frame.y).abs() < (frame.height / 2.0));
					if (inside ? ((((dx + (label.width / 2.0)) > (frame.width / 2.0)) || ((dy + (label.height / 2.0)) > (frame.height / 2.0))) || ((point.y - (label.height / 2.0)) < ((frame.y - (frame.height / 2.0)) + frame.labelHeight))) : ((dx < ((frame.width + label.width) / 2.0)) && (dy < ((frame.height + label.height) / 2.0)))) {
						return false;
					}
				}
			}
			if (!this.free(point, point, edge, label.width, label.height)) {
				return false;
			}
		}
		return true;
	}

	bool free(LayoutPoint a, LayoutPoint b, LayoutEdge owner, double width, double height) {
		List<LayoutNode> t8773_l = this._graph.nodes;
		int t8774_n = t8773_l.length;
		for (int t8775_i = 0; t8775_i < t8774_n; t8775_i++) {
			LayoutNode node = t8773_l[t8775_i];
			{
				if (this._check != null) {
					this._check!.tick();
				}
				if (DreadSlides.hitsBox(a.x, a.y, b.x, b.y, node.x, node.y, node.width + width, node.height + height, 0.0)) {
					return false;
				}
			}
		}
		List<LayoutEdge> t8776_l = this._graph.edges;
		int t8777_n = t8776_l.length;
		for (int t8778_i = 0; t8778_i < t8777_n; t8778_i++) {
			LayoutEdge edge = t8776_l[t8778_i];
			{
				if (edge == owner) {
					continue;
				}
				List<LayoutLabel> t8779_l = edge.labels;
				int t8780_n = t8779_l.length;
				for (int t8781_i = 0; t8781_i < t8780_n; t8781_i++) {
					LayoutLabel label = t8779_l[t8781_i];
					{
						if (((label.width > 0.0) && (label.height > 0.0)) && DreadSlides.hitsBox(a.x, a.y, b.x, b.y, label.x, label.y, label.width + width, label.height + height, 2.0)) {
							return false;
						}
					}
				}
				for (int i = 1; i < edge.points.length; i++) {
					if (this._check != null) {
						this._check!.tick();
					}
					if (DreadRefinement.meets(a, b, edge.points[i - 1], edge.points[i], width, height)) {
						return false;
					}
				}
			}
		}
		return true;
	}

	void clearLabels() {
		List<LayoutEdge> t8782_l = this._graph.edges;
		int t8783_n = t8782_l.length;
		for (int t8784_i = 0; t8784_i < t8783_n; t8784_i++) {
			LayoutEdge edge = t8782_l[t8784_i];
			{
				if (((edge.invisible || (edge.source == edge.target)) || (edge.points.length < 4)) || (edge.labels.length > 1)) {
					continue;
				}
				List<LayoutEdge> t8785_l = this._graph.edges;
				int t8786_n = t8785_l.length;
				for (int t8787_i = 0; t8787_i < t8786_n; t8787_i++) {
					LayoutEdge other = t8785_l[t8787_i];
					{
						if (((edge != other) && DreadRefinement.named(other)) && this.trySlide(edge, other.labels[0])) {
							break;
						}
					}
				}
			}
		}
	}

	bool trySlide(LayoutEdge edge, LayoutLabel label) {
		List<LayoutPoint> points = edge.points;
		LayoutPoint centre = LayoutPoint.ofDoubleDouble(label.x, label.y);
		for (int i = 2; i < (points.length - 1); i++) {
			if (this._check != null) {
				this._check!.tick();
			}
			LayoutPoint a = points[i - 1];
			LayoutPoint b = points[i];
			double lane = this.across(a);
			if ((!DreadRefinement.same(lane, this.across(b))) || (!DreadSlides.hitsBox(a.x, a.y, b.x, b.y, label.x, label.y, label.width, label.height, 0.0))) {
				continue;
			}
			LayoutPoint before = points[i - 2];
			LayoutPoint after = points[i + 1];
			double next = this.across(centre) + ((((lane < this.across(centre)) ? (-1) : 1).toDouble()) * ((this.depth(label) / 2.0) + 10.0));
			LayoutPoint start = this.point(this.along(a), next);
			LayoutPoint end = this.point(this.along(b), next);
			if (((((((((DreadRefinement.same(this.along(before), this.along(a)) && DreadRefinement.same(this.along(after), this.along(b))) && (((lane - this.across(before)) * (next - this.across(before))) > 0.0)) && (((lane - this.across(after)) * (next - this.across(after))) > 0.0)) && ((next - this.across(before)).abs() >= ((i == 2) ? (edge.sourceMarker + 4.0) : 4.0))) && ((next - this.across(after)).abs() >= ((i == (points.length - 2)) ? (edge.targetMarker + 4.0) : 4.0))) && this.sweepClear(edge, i, a, end)) && this.free(before, start, edge, 0.0, 0.0)) && this.free(start, end, edge, 0.0, 0.0)) && this.free(end, after, edge, 0.0, 0.0)) {
				points[i - 1] = start;
				points[i] = end;
			}
			return true;
		}
		return false;
	}

	bool sweepClear(LayoutEdge edge, int at, LayoutPoint a, LayoutPoint b) {
		List<LayoutLabel> t8788_l = edge.labels;
		int t8789_n = t8788_l.length;
		for (int t8790_i = 0; t8790_i < t8789_n; t8790_i++) {
			LayoutLabel label = t8788_l[t8790_i];
			{
				if (((label.width > 0.0) && (label.height > 0.0)) && DreadSlides.hitsBox(a.x, a.y, b.x, b.y, label.x, label.y, label.width, label.height, 2.0)) {
					return false;
				}
			}
		}
		for (int i = 1; i < edge.points.length; i++) {
			if (this._check != null) {
				this._check!.tick();
			}
			if (((i - at).abs() > 1) && DreadRefinement.meets(a, b, edge.points[i - 1], edge.points[i], 0.0, 0.0)) {
				return false;
			}
		}
		return true;
	}

	static bool meets(LayoutPoint a, LayoutPoint b, LayoutPoint p, LayoutPoint q, double width, double height) {
		return DreadSlides.hitsBox(a.x, a.y, b.x, b.y, (p.x + q.x) / 2.0, (p.y + q.y) / 2.0, (p.x - q.x).abs() + width, (p.y - q.y).abs() + height, 2.0);
	}
}
