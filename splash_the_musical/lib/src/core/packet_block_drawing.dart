// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PacketBlockDrawing {
	double start = 0.0;
	double end = 0.0;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	late PacketText label;
	PacketText? leadingBit = null;
	PacketText? trailingBit = null;

	PacketBlockDrawing(double Start, double End, double X, double Y, double Width, double Height, PacketText Label, PacketText? LeadingBit, PacketText? TrailingBit) {
		this.start = Start;
		this.end = End;
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.label = Label;
		this.leadingBit = LeadingBit;
		this.trailingBit = TrailingBit;
	}

	PacketBlockDrawing._copy(PacketBlockDrawing other) {
		this.start = other.start;
		this.end = other.end;
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.label = other.label;
		this.leadingBit = other.leadingBit;
		this.trailingBit = other.trailingBit;
	}

	PacketBlockDrawing copy() {
		return PacketBlockDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PacketBlockDrawing && (this.start == other.start || (this.start.isNaN && other.start.isNaN)) && (this.end == other.end || (this.end.isNaN && other.end.isNaN)) && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.label == other.label && this.leadingBit == other.leadingBit && this.trailingBit == other.trailingBit;
	}

	@override
	int get hashCode => Object.hash(this.start, this.end, this.x, this.y, this.width, this.height, this.label, this.leadingBit, this.trailingBit);
}
