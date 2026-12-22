// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class MarkerSet {
	late String name;
	late List<MarkerDefinition> markers;

	MarkerSet(String Name, List<MarkerDefinition> Markers) {
		this.name = Name;
		this.markers = Markers;
	}

	MarkerSet._copy(MarkerSet other) {
		this.name = other.name;
		this.markers = other.markers;
	}

	MarkerSet copy() {
		return MarkerSet._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MarkerSet && this.name == other.name && this.markers == other.markers;
	}

	@override
	int get hashCode => Object.hash(this.name, this.markers);
}
