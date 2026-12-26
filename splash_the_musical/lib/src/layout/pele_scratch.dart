// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleScratch {
	Int32List start = Int32List.fromList([]);
	final PeleArena arena = PeleArena();
	final PeleCrossings crossings = PeleCrossings();
	Int32List fill = Int32List.fromList([]);
	Int32List cursor = Int32List.fromList([]);
	Int32List out_ = Int32List.fromList([]);
	Int32List stack_ = Int32List.fromList([]);
	Int32List fed = Int32List.fromList([]);
	Int32List state = Int32List.fromList([]);
	Int32List from = Int32List.fromList([]);
	Int32List to = Int32List.fromList([]);
	Int32List length = Int32List.fromList([]);
	Int32List outStart = Int32List.fromList([]);
	Int32List inStart = Int32List.fromList([]);
	Int32List outEdges = Int32List.fromList([]);
	Int32List inEdges = Int32List.fromList([]);
	Int32List rank = Int32List.fromList([]);
	Int32List inDegree = Int32List.fromList([]);
	Int32List topo = Int32List.fromList([]);
	Int32List stamp = Int32List.fromList([]);
	Int32List spare = Int32List.fromList([]);
	Int32List keptOrder = Int32List.fromList([]);
	Float64List keptFromOffset = Float64List.fromList([]);
	Float64List keptToOffset = Float64List.fromList([]);
	Float64List keys = Float64List.fromList([]);
	PeleCheck? check = null;
	final PeleGraph graph = PeleGraph();
	final PeleOrder order = PeleOrder();
	final PelePlaces places = PelePlaces();
	final PeleEnds ends = PeleEnds();
	final PeleLines lines = PeleLines();
	final PeleTracks tracks = PeleTracks();
	final PeleRoutes routes = PeleRoutes();

	static Int32List ints(Int32List buffer, int count) {
		return (buffer.length >= count) ? buffer : (Int32List(PeleScratch.grow(buffer.length, count)));
	}

	static Float64List doubles(Float64List buffer, int count) {
		return (buffer.length >= count) ? buffer : (Float64List(PeleScratch.grow(buffer.length, count)));
	}

	static Int32List bytes(Int32List buffer, int count) {
		return (buffer.length >= count) ? buffer : (Int32List(PeleScratch.grow(buffer.length, count)));
	}

	static int grow(int length, int count) {
		return math.max(count, math.max(16, length * 2));
	}

	int get size {
		return ((((((((((((((((((((((((((((((this.start.length + this.fill.length) + this.cursor.length) + this.out_.length) + this.stack_.length) + this.fed.length) + this.state.length) + this.from.length) + this.to.length) + this.length.length) + this.outStart.length) + this.inStart.length) + this.outEdges.length) + this.inEdges.length) + this.rank.length) + this.inDegree.length) + this.topo.length) + this.stamp.length) + this.spare.length) + this.keptOrder.length) + this.keptFromOffset.length) + this.keptToOffset.length) + this.arena.size) + this.crossings.size) + (this.keys.length)) + this.graph.size) + this.order.size) + this.places.size) + this.ends.size) + this.lines.size) + this.tracks.size) + this.routes.size;
	}
}
