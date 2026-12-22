// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PacketBuilder {
	final PacketDocument _document = PacketDocument();

	PacketBuilder(String? title) {
		this._document.diagramTitle = title;
	}

	PacketBuilder blockDoubleDoubleString(double start, double end, String label) {
		PacketBlock t13248_new = PacketBlock();
		t13248_new.start = start;
		t13248_new.end = end;
		t13248_new.label = label;
		return this.add(t13248_new);
	}

	PacketBuilder blockDoubleString(double bit, String label) {
		PacketBlock t13249_new = PacketBlock();
		t13249_new.start = bit;
		t13249_new.label = label;
		return this.add(t13249_new);
	}

	PacketBuilder bits(double bits, String label) {
		PacketBlock t13250_new = PacketBlock();
		t13250_new.bits = bits;
		t13250_new.label = label;
		return this.add(t13250_new);
	}

	PacketDocument build() {
		return this._document;
	}

	PacketBuilder add(PacketBlock block) {
		String t13251_b = block.label;
		if (t13251_b == null) {
			throw ArgumentError("ArgumentNullException: label");
		}
		this._document.blocks.add(block);
		return this;
	}
}
