// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleLevelResult {
	late final Float64List _nodeX;
	late final Float64List _nodeY;
	late final Int32List _nodeRank;
	late final List<bool> _turned;
	late final Float64List _tailOffset;
	late final Float64List _headOffset;
	late final Float64List _labelX;
	late final Float64List _labelY;
	late final Int32List _pointStart;
	late final Float64List _points;
	double _width = 0.0;
	double _height = 0.0;
	int straight = 0;

	PeleLevelResult(PeleLevel level, PeleArena arena) {
		int n = level.nodeCount;
		int m = level.edgeCount;
		this._nodeX = arena.doubles(n);
		this._nodeY = arena.doubles(n);
		this._nodeRank = arena.ints(n);
		this._nodeX.setRange(0, n, level.nodeX, 0);
		this._nodeY.setRange(0, n, level.nodeY, 0);
		this._nodeRank.setRange(0, n, level.nodeRank, 0);
		this._turned = arena.bools(m);
		this._tailOffset = arena.doubles(m);
		this._headOffset = arena.doubles(m);
		this._labelX = arena.doubles(m);
		this._labelY = arena.doubles(m);
		this._pointStart = arena.ints(m + 1);
		this._turned.setRange(0, m, level.edgeTurned, 0);
		this._tailOffset.setRange(0, m, level.edgeTailOffset, 0);
		this._headOffset.setRange(0, m, level.edgeHeadOffset, 0);
		this._labelX.setRange(0, m, level.edgeLabelX, 0);
		this._labelY.setRange(0, m, level.edgeLabelY, 0);
		this._pointStart.setRange(0, m + 1, level.edgePointStart, 0);
		this._points = arena.doubles(this._pointStart[m]);
		this._points.setRange(0, this._points.length, level.points, 0);
		this._width = level.width;
		this._height = level.height;
		this.straight = PeleLayout.straight(level);
	}

	double get area {
		return this._width * this._height;
	}

	void restore(PeleLevel level) {
		int n = level.nodeCount;
		int m = level.edgeCount;
		level.nodeX.setRange(0, n, this._nodeX, 0);
		level.nodeY.setRange(0, n, this._nodeY, 0);
		level.nodeRank.setRange(0, n, this._nodeRank, 0);
		level.edgeTurned.setRange(0, m, this._turned, 0);
		level.edgeTailOffset.setRange(0, m, this._tailOffset, 0);
		level.edgeHeadOffset.setRange(0, m, this._headOffset, 0);
		level.edgeLabelX.setRange(0, m, this._labelX, 0);
		level.edgeLabelY.setRange(0, m, this._labelY, 0);
		level.edgePointStart.setRange(0, m + 1, this._pointStart, 0);
		if (level.points.length < this._points.length) {
			level.points = Float64List(this._points.length);
		}
		level.points.setRange(0, this._points.length, this._points, 0);
		level.width = this._width;
		level.height = this._height;
	}
}
