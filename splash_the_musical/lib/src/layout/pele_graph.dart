// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleGraph {
	int n = 0;
	int real = 0;
	int maxRank = 0;
	int edgeCount = 0;
	int segments = 0;
	int step = 0;
	Float64List w = Float64List.fromList([]);
	Float64List h = Float64List.fromList([]);
	Float64List left = Float64List.fromList([]);
	Float64List right = Float64List.fromList([]);
	Int32List kind = Int32List.fromList([]);
	Int32List rank = Int32List.fromList([]);
	Float64List key = Float64List.fromList([]);
	Int32List from = Int32List.fromList([]);
	Int32List to = Int32List.fromList([]);
	Float64List fromOffset = Float64List.fromList([]);
	Float64List toOffset = Float64List.fromList([]);
	Int32List fromHeld = Int32List.fromList([]);
	Int32List toHeld = Int32List.fromList([]);
	Int32List fromShared = Int32List.fromList([]);
	Int32List toShared = Int32List.fromList([]);
	bool hasEnds = false;
	Int32List fromEnd = Int32List.fromList([]);
	Int32List toEnd = Int32List.fromList([]);
	Int32List succStart = Int32List.fromList([]);
	Int32List succEdges = Int32List.fromList([]);
	Int32List predStart = Int32List.fromList([]);
	Int32List predEdges = Int32List.fromList([]);
	Int32List layerStart = Int32List.fromList([]);
	Int32List order = Int32List.fromList([]);
	Int32List pos = Int32List.fromList([]);
	bool offsets = false;
	Int32List fixed_ = Int32List.fromList([]);
	bool hasGroups = false;
	Int32List group = Int32List.fromList([]);
	Int32List groupParent = Int32List.fromList([]);
	int groupCount = 0;
	Int32List span = Int32List.fromList([]);
	Int32List direct = Int32List.fromList([]);
	Int32List firstBend = Int32List.fromList([]);
	Int32List labelItem = Int32List.fromList([]);
	Int32List firstSegment = Int32List.fromList([]);
	Int32List lastSegment = Int32List.fromList([]);
	Int32List heads = Int32List.fromList([]);
	int crossings = 0;
	int declared = 0;

	int get size {
		return ((((((((((((((((((((((((((((((((this.w.length + this.h.length) + this.left.length) + this.right.length) + this.kind.length) + this.rank.length) + this.key.length) + this.from.length) + this.to.length) + this.fromOffset.length) + this.toOffset.length) + this.fromHeld.length) + this.toHeld.length) + this.fromShared.length) + this.toShared.length) + this.fromEnd.length) + this.toEnd.length) + this.succStart.length) + this.succEdges.length) + this.predStart.length) + this.predEdges.length) + this.layerStart.length) + this.order.length) + this.pos.length) + this.fixed_.length) + this.group.length) + this.groupParent.length) + this.span.length) + this.direct.length) + this.firstBend.length) + this.labelItem.length) + this.firstSegment.length) + this.lastSegment.length) + this.heads.length;
	}
}
