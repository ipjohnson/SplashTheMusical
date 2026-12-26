// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleCompound {
	int itemCount = 0;
	int edgeCount = 0;
	late final Float64List width;
	late final Float64List height;
	late final Int32List parent;
	late final List<bool> isGroup;
	late final Int32List direction;
	late final Float64List padX;
	late final Float64List padTop;
	late final Float64List padBottom;
	late final Float64List minWidth;
	late final List<bool> titleLow;
	late final Int32List titleSide;
	late final Int32List seq;
	late final Float64List span;
	late final Float64List loopWidth;
	late final Float64List loopHeight;
	late final Float64List biasX;
	late final Float64List biasY;
	late final Float64List x;
	late final Float64List y;
	late final Int32List source;
	late final Int32List target;
	late final Int32List minLen;
	late final Float64List labelWidth;
	late final Float64List labelHeight;
	late final Int32List heads;
	late final Float64List sourceOffset;
	late final Float64List targetOffset;
	late final List<bool> sourceShared;
	late final List<bool> targetShared;
	late final Float64List startRoomAcross;
	late final Float64List startRoomDown;
	late final Float64List endRoomAcross;
	late final Float64List endRoomDown;
	late final List<PeleRoute?> route;
	late final Float64List labelX;
	late final Float64List labelY;
	double totalWidth = 0.0;
	double totalHeight = 0.0;

	PeleCompound(int items, int edges, PeleArena arena) {
		this.itemCount = items;
		this.edgeCount = edges;
		this.width = arena.doubles(items);
		this.height = arena.doubles(items);
		this.parent = arena.ints(items);
		this.isGroup = arena.bools(items);
		this.direction = arena.ints(items);
		this.padX = arena.doubles(items);
		this.padTop = arena.doubles(items);
		this.padBottom = arena.doubles(items);
		this.minWidth = arena.doubles(items);
		this.titleLow = arena.bools(items);
		this.titleSide = arena.ints(items);
		this.seq = arena.ints(items);
		this.span = arena.doubles(items);
		this.loopWidth = arena.doubles(items);
		this.loopHeight = arena.doubles(items);
		this.biasX = arena.doubles(items);
		this.biasY = arena.doubles(items);
		this.x = arena.doubles(items);
		this.y = arena.doubles(items);
		for (int i = 0; i < items; i++) {
			this.parent[i] = -1;
			this.direction[i] = -1;
		}
		this.source = arena.ints(edges);
		this.target = arena.ints(edges);
		this.minLen = arena.ints(edges);
		this.labelWidth = arena.doubles(edges);
		this.labelHeight = arena.doubles(edges);
		this.heads = arena.ints(edges);
		this.sourceOffset = arena.doubles(edges);
		this.targetOffset = arena.doubles(edges);
		this.sourceShared = arena.bools(edges);
		this.targetShared = arena.bools(edges);
		this.startRoomAcross = arena.doubles(edges);
		this.startRoomDown = arena.doubles(edges);
		this.endRoomAcross = arena.doubles(edges);
		this.endRoomDown = arena.doubles(edges);
		this.route = List<PeleRoute?>.filled(edges, null);
		this.labelX = arena.doubles(edges);
		this.labelY = arena.doubles(edges);
		for (int i = 0; i < edges; i++) {
			this.minLen[i] = 1;
			this.heads[i] = 1;
			this.sourceOffset[i] = double.nan;
			this.targetOffset[i] = double.nan;
			this.route[i] = arena.route();
		}
	}
}
