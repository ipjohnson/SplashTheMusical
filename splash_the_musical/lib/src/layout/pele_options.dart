// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleOptions {
	double nodeSep = 50.0;
	double edgeSep = 20.0;
	double rankSep = 50.0;
	double portSep = 20.0;
	bool tracks = false;
	bool straight = false;
	bool apart = false;
	double headRoom = 0.0;
	bool orderOnly = false;
	Int32List? groupOf = null;
	Int32List? groupParent = null;
	bool centre = false;
	bool endsInLine = false;
	bool narrow = false;
	bool pack = false;
	bool keepOrder = false;
	bool choosePull = false;
	PeleMetrics metrics = PeleMetrics();

	PeleOptions copy() {
		PeleOptions t1254_new = PeleOptions();
		t1254_new.nodeSep = this.nodeSep;
		t1254_new.edgeSep = this.edgeSep;
		t1254_new.rankSep = this.rankSep;
		t1254_new.portSep = this.portSep;
		t1254_new.tracks = this.tracks;
		t1254_new.straight = this.straight;
		t1254_new.apart = this.apart;
		t1254_new.headRoom = this.headRoom;
		t1254_new.orderOnly = this.orderOnly;
		t1254_new.groupOf = this.groupOf;
		t1254_new.groupParent = this.groupParent;
		t1254_new.centre = this.centre;
		t1254_new.endsInLine = this.endsInLine;
		t1254_new.narrow = this.narrow;
		t1254_new.pack = this.pack;
		t1254_new.keepOrder = this.keepOrder;
		t1254_new.choosePull = this.choosePull;
		t1254_new.metrics = this.metrics;
		return t1254_new;
	}
}
