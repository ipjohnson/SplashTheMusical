// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class DreadHolds {
	static const int PinFirst = 1;
	static const int PinLast = 2;
	static const double Free = double.nan;
	Int32List? nodePin = null;
	List<bool>? nodePortsGiven = null;
	Float64List? edgeSourcePort = null;
	Float64List? edgeTargetPort = null;
	Float64List? nodePlace = null;
	double placeWeight = 0.0;

	void validate(DreadInput input) {
		if (input.groupCount > 0) {
			throw ArgumentError("A graph with holds has a group.");
		}
		if ((((this.nodePin != null) && (this.nodePin!.length != input.nodeCount)) || ((this.nodePortsGiven != null) && (this.nodePortsGiven!.length != input.nodeCount))) || ((this.nodePlace != null) && (this.nodePlace!.length != input.nodeCount))) {
			throw ArgumentError("The pins, the given ports or the held places are not one for each node.");
		}
		if (((this.edgeSourcePort != null) && (this.edgeSourcePort!.length != input.edgeCount)) || ((this.edgeTargetPort != null) && (this.edgeTargetPort!.length != input.edgeCount))) {
			throw ArgumentError("The given ports are not one for each edge.");
		}
		if ((!(this.placeWeight >= 0.0)) || (!this.placeWeight.isFinite)) {
			throw ArgumentError("The weight of a held place is negative or not finite.");
		}
		if (this.nodePin == null) {
			return;
		}
		for (int v = 0; v < input.nodeCount; v++) {
			if ((this.nodePin![v] < 0) || (this.nodePin![v] > 2)) {
				throw ArgumentError("Node ${v} has a pin that is not 0, PinFirst or PinLast.");
			}
		}
		for (int e = 0; e < input.edgeCount; e++) {
			if (((input.edgeTarget[e] >= 0) && (this.nodePin![input.edgeTarget[e]] == 1)) || ((input.edgeSource[e] >= 0) && (this.nodePin![input.edgeSource[e]] == 2))) {
				throw ArgumentError("Edge ${e} enters a node pinned first or leaves a node pinned last.");
			}
		}
	}
}
