// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PacketBuilder {
	final PacketDocument _document = PacketDocument();

	PacketBuilder(String? title) {
		this._document.diagramTitle = title;
	}

	PacketBuilder blockDoubleDoubleString(double start, double end, String label) {
		PacketBlock t13393_new = PacketBlock();
		t13393_new.start = start;
		t13393_new.end = end;
		t13393_new.label = label;
		return this.add(t13393_new);
	}

	PacketBuilder blockDoubleString(double bit, String label) {
		PacketBlock t13394_new = PacketBlock();
		t13394_new.start = bit;
		t13394_new.label = label;
		return this.add(t13394_new);
	}

	PacketBuilder bits(double bits, String label) {
		PacketBlock t13395_new = PacketBlock();
		t13395_new.bits = bits;
		t13395_new.label = label;
		return this.add(t13395_new);
	}

	PacketDocument build() {
		return this._document;
	}

	PacketBuilder add(PacketBlock block) {
		String t13396_b = block.label;
		if (t13396_b == null) {
			throw ArgumentError("ArgumentNullException: label");
		}
		this._document.blocks.add(block);
		return this;
	}
}
