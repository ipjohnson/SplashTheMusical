// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PacketPiece {
	double start = 0.0;
	double end = 0.0;
	double bits = 0.0;
	late String label;

	PacketPiece.ofDoubleDoubleDoubleString(double Start, double End, double Bits, String Label) {
		this.start = Start;
		this.end = End;
		this.bits = Bits;
		this.label = Label;
	}

	PacketPiece();

	PacketPiece._copy(PacketPiece other) {
		this.start = other.start;
		this.end = other.end;
		this.bits = other.bits;
		this.label = other.label;
	}

	PacketPiece copy() {
		return PacketPiece._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PacketPiece && (this.start == other.start || (this.start.isNaN && other.start.isNaN)) && (this.end == other.end || (this.end.isNaN && other.end.isNaN)) && (this.bits == other.bits || (this.bits.isNaN && other.bits.isNaN)) && this.label == other.label;
	}

	@override
	int get hashCode => Object.hash(this.start, this.end, this.bits, this.label);
}
