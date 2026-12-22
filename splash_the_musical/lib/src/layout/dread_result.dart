// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class DreadResult {
	int _lastRoute = -1;
	int nodeCount = 0;
	int edgeCount = 0;
	int groupCount = 0;
	int pointCount = 0;
	double width = 0.0;
	double height = 0.0;
	Float64List nodeX = Float64List.fromList([]);
	Float64List nodeY = Float64List.fromList([]);
	Float64List nodeWidth = Float64List.fromList([]);
	Float64List nodeHeight = Float64List.fromList([]);
	List<bool> groupFramed = List<bool>.of([], growable: false);
	Float64List groupLeft = Float64List.fromList([]);
	Float64List groupTop = Float64List.fromList([]);
	Float64List groupWidth = Float64List.fromList([]);
	Float64List groupHeight = Float64List.fromList([]);
	Int32List routeStart = Int32List.fromList([]);
	Int32List routeLength = Int32List.fromList([]);
	Int32List routeOwner = Int32List.fromList([]);
	Float64List points = Float64List.fromList([]);
	List<bool> labelPlaced = List<bool>.of([], growable: false);
	Float64List labelX = Float64List.fromList([]);
	Float64List labelY = Float64List.fromList([]);

	int get size {
		return (((((((((((((((this.nodeX.length) + (this.nodeY.length)) + (this.nodeWidth.length)) + (this.nodeHeight.length)) + (this.groupFramed.length)) + (this.groupLeft.length)) + (this.groupTop.length)) + (this.groupWidth.length)) + (this.groupHeight.length)) + (this.routeStart.length)) + (this.routeLength.length)) + (this.routeOwner.length)) + (this.points.length)) + (this.labelPlaced.length)) + (this.labelX.length)) + (this.labelY.length);
	}

	void reset(int nodes, int edges, int groups) {
		if (((nodes < 0) || (edges < 0)) || (groups < 0)) {
			throw ArgumentError("A count of a DeathRattleDazzle drawing is negative.");
		}
		this.nodeCount = nodes;
		this.edgeCount = edges;
		this.groupCount = groups;
		this.pointCount = 0;
		this.width = 0.0;
		this.height = 0.0;
		this._lastRoute = -1;
		if (this.nodeX.length < nodes) {
			this.nodeX = Float64List(nodes);
			this.nodeY = Float64List(nodes);
			this.nodeWidth = Float64List(nodes);
			this.nodeHeight = Float64List(nodes);
		} else {
			this.nodeX.fillRange(0, nodes, 0.0);
			this.nodeY.fillRange(0, nodes, 0.0);
			this.nodeWidth.fillRange(0, nodes, 0.0);
			this.nodeHeight.fillRange(0, nodes, 0.0);
		}
		if (this.groupLeft.length < groups) {
			this.groupFramed = List<bool>.filled(groups, false);
			this.groupLeft = Float64List(groups);
			this.groupTop = Float64List(groups);
			this.groupWidth = Float64List(groups);
			this.groupHeight = Float64List(groups);
		} else {
			this.groupFramed.fillRange(0, groups, false);
			this.groupLeft.fillRange(0, groups, 0.0);
			this.groupTop.fillRange(0, groups, 0.0);
			this.groupWidth.fillRange(0, groups, 0.0);
			this.groupHeight.fillRange(0, groups, 0.0);
		}
		if (this.routeStart.length < edges) {
			this.routeStart = Int32List(edges);
			this.routeLength = Int32List(edges);
			this.routeOwner = Int32List(edges);
		} else {
			this.routeStart.fillRange(0, edges, 0);
			this.routeLength.fillRange(0, edges, 0);
		}
		this.routeOwner.fillRange(0, edges, -1);
		int labels = edges * 3;
		if (this.labelX.length < labels) {
			this.labelPlaced = List<bool>.filled(labels, false);
			this.labelX = Float64List(labels);
			this.labelY = Float64List(labels);
		} else {
			this.labelPlaced.fillRange(0, labels, false);
			this.labelX.fillRange(0, labels, 0.0);
			this.labelY.fillRange(0, labels, 0.0);
		}
	}

	void addPoint(int edge, double x, double y) {
		if ((edge < 0) || (edge >= this.edgeCount)) {
			throw ArgumentError("Edge ${edge} is not an edge of the drawing.");
		}
		if (edge != this._lastRoute) {
			if (this.routeLength[edge] > 0) {
				throw StateError("The route of edge ${edge} was ended by another edge's point.");
			}
			this.routeStart[edge] = this.pointCount;
			this._lastRoute = edge;
		}
		if (((2 * this.pointCount) + 2) > this.points.length) {
			Float64List more = Float64List(math.max(16, 2 * this.points.length));
			more.setRange(0, 2 * this.pointCount, this.points, 0);
			this.points = more;
		}
		this.points[2 * this.pointCount] = x;
		this.points[(2 * this.pointCount) + 1] = y;
		this.pointCount++;
		this.routeLength[edge]++;
	}

	void replaceRoute(int edge, Float64List points, int count) {
		if ((edge < 0) || (edge >= this.edgeCount)) {
			throw ArgumentError("Edge ${edge} is not an edge of the drawing.");
		}
		if ((count < 0) || (count > this.routeLength[edge])) {
			throw ArgumentError("A route of ${count} points does not fit in place of edge ${edge}'s ${this.routeLength[edge]}.");
		}
		this.points.setRange(2 * this.routeStart[edge], (2 * this.routeStart[edge]) + (2 * count), points, 0);
		this.routeLength[edge] = count;
	}

	double pointX(int edge, int i) {
		return this.points[2 * (this.routeStart[edge] + i)];
	}

	double pointY(int edge, int i) {
		return this.points[(2 * (this.routeStart[edge] + i)) + 1];
	}
}
