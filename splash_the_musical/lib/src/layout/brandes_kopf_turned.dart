// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class BrandesKopfTurned {
	late List<Int32List?> layering;
	bool reverseLayers = false;
	bool reverseNodes = false;

	BrandesKopfTurned.ofIntArrayArrayBoolBool(List<Int32List?> layering, bool reverseLayers, bool reverseNodes) {
		this.layering = layering;
		this.reverseLayers = reverseLayers;
		this.reverseNodes = reverseNodes;
	}

	BrandesKopfTurned();

	BrandesKopfTurned._copy(BrandesKopfTurned other) {
		this.layering = other.layering;
		this.reverseLayers = other.reverseLayers;
		this.reverseNodes = other.reverseNodes;
	}

	BrandesKopfTurned copy() {
		return BrandesKopfTurned._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is BrandesKopfTurned && this.layering == other.layering && this.reverseLayers == other.reverseLayers && this.reverseNodes == other.reverseNodes;
	}

	@override
	int get hashCode => Object.hash(this.layering, this.reverseLayers, this.reverseNodes);

	int get count {
		return this.layering.length;
	}

	int length(int layer) {
		return this.row(layer).length;
	}

	int getItem(int layer, int order) {
		Int32List row = this.row(layer);
		return row[this.reverseNodes ? ((row.length - 1) - order) : order];
	}

	Int32List row(int layer) {
		return this.layering[this.reverseLayers ? ((this.layering.length - 1) - layer) : layer]!;
	}
}
