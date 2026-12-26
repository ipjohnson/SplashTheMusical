// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleCompoundSnapshot {
	late final Float64List _x;
	late final Float64List _y;
	late final Float64List _width;
	late final Float64List _height;
	late final List<PeleRoute?> _routes;
	late final Float64List _labelX;
	late final Float64List _labelY;
	late final Float64List _levelX;
	late final Float64List _levelY;
	late final Float64List _portX;
	late final Float64List _portY;
	double _totalWidth = 0.0;
	double _totalHeight = 0.0;

	PeleCompoundSnapshot(PeleCompoundState c) {
		PeleCompound g = c.graph;
		this._x = PeleCompoundSnapshot.copy(c.arena, g.x, g.itemCount);
		this._y = PeleCompoundSnapshot.copy(c.arena, g.y, g.itemCount);
		this._width = PeleCompoundSnapshot.copy(c.arena, g.width, g.itemCount);
		this._height = PeleCompoundSnapshot.copy(c.arena, g.height, g.itemCount);
		this._routes = List<PeleRoute?>.filled(g.edgeCount, null);
		for (int e = 0; e < g.edgeCount; e++) {
			this._routes[e] = c.arena.route();
			this._routes[e]!.set(g.route[e]!);
		}
		this._labelX = PeleCompoundSnapshot.copy(c.arena, g.labelX, g.edgeCount);
		this._labelY = PeleCompoundSnapshot.copy(c.arena, g.labelY, g.edgeCount);
		this._levelX = c.arena.doubles(c.levelCount);
		this._levelY = c.arena.doubles(c.levelCount);
		for (int q = 0; q < c.levelCount; q++) {
			this._levelX[q] = c.order[q]!.x;
			this._levelY[q] = c.order[q]!.y;
		}
		this._portX = PeleCompoundSnapshot.copy(c.arena, c.portX, c.portCount);
		this._portY = PeleCompoundSnapshot.copy(c.arena, c.portY, c.portCount);
		this._totalWidth = g.totalWidth;
		this._totalHeight = g.totalHeight;
	}

	void restore(PeleCompoundState c) {
		PeleCompound g = c.graph;
		g.x.setRange(0, g.itemCount, this._x, 0);
		g.y.setRange(0, g.itemCount, this._y, 0);
		g.width.setRange(0, g.itemCount, this._width, 0);
		g.height.setRange(0, g.itemCount, this._height, 0);
		for (int e = 0; e < g.edgeCount; e++) {
			g.route[e]!.set(this._routes[e]!);
		}
		g.labelX.setRange(0, g.edgeCount, this._labelX, 0);
		g.labelY.setRange(0, g.edgeCount, this._labelY, 0);
		for (int q = 0; q < c.levelCount; q++) {
			c.order[q]!.x = this._levelX[q];
			c.order[q]!.y = this._levelY[q];
		}
		c.portX.setRange(0, c.portCount, this._portX, 0);
		c.portY.setRange(0, c.portCount, this._portY, 0);
		g.totalWidth = this._totalWidth;
		g.totalHeight = this._totalHeight;
	}

	static Float64List copy(PeleArena arena, Float64List from, int count) {
		Float64List to = arena.doubles(count);
		to.setRange(0, count, from, 0);
		return to;
	}
}
