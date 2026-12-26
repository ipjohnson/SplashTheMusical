// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleCompoundLevel {
	late final PeleArena _arena;
	int id = 0;
	int direction = 0;
	Int32List items = Int32List.fromList([]);
	int itemCount = 0;
	Int32List edges = Int32List.fromList([]);
	Int32List edgeFrom = Int32List.fromList([]);
	Int32List edgeTo = Int32List.fromList([]);
	int edgeCount = 0;
	Int32List own = Int32List.fromList([]);
	int ownCount = 0;
	Int32List ports = Int32List.fromList([]);
	int portCount = 0;
	double x = 0.0;
	double y = 0.0;
	PeleLevel? layer = null;
	Int32List dummies = Int32List.fromList([]);
	bool vertical = false;
	bool flip = false;
	double layerHeight = 0.0;
	double contentWidth = 0.0;
	double contentHeight = 0.0;
	double padTop = 0.0;
	double boxWidth = 0.0;
	double boxHeight = 0.0;
	double offX = 0.0;
	double offY = 0.0;

	PeleCompoundLevel(PeleArena arena) {
		this._arena = arena;
	}

	void addEdge(int edge, int from, int to) {
		if (this.edges.length <= this.edgeCount) {
			int size = math.max(8, this.edgeCount * 2);
			this.edges = this.grown(this.edges, size);
			this.edgeFrom = this.grown(this.edgeFrom, size);
			this.edgeTo = this.grown(this.edgeTo, size);
		}
		this.edges[this.edgeCount] = edge;
		this.edgeFrom[this.edgeCount] = from;
		this.edgeTo[this.edgeCount] = to;
		this.edgeCount++;
	}

	void addOwn(int edge) {
		if (this.own.length <= this.ownCount) {
			this.own = this.grown(this.own, math.max(4, this.ownCount * 2));
		}
		this.own[this.ownCount++] = edge;
	}

	int indexOf(int item) {
		for (int i = 0; i < this.itemCount; i++) {
			if (this.items[i] == item) {
				return i;
			}
		}
		return -1;
	}

	Int32List grown(Int32List from, int size) {
		Int32List to = this._arena.ints(size);
		to.setRange(0, from.length, from, 0);
		return to;
	}

	double boxX(double lx, double ly) {
		return this.offX + (this.vertical ? lx : this.across(ly));
	}

	double boxY(double lx, double ly) {
		return this.offY + (this.vertical ? this.across(ly) : lx);
	}

	double across(double ly) {
		return this.flip ? (this.layerHeight - ly) : ly;
	}
}
