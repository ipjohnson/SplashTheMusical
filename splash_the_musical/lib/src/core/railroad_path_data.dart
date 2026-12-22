// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadPathData implements ISvgValue {
	late String commands;
	late Float64List values;

	RailroadPathData.ofStringDoubleArray(String Commands, Float64List Values) {
		this.commands = Commands;
		this.values = Values;
	}

	RailroadPathData();

	RailroadPathData._copy(RailroadPathData other) {
		this.commands = other.commands;
		this.values = other.values;
	}

	RailroadPathData copy() {
		return RailroadPathData._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RailroadPathData && this.commands == other.commands && this.values == other.values;
	}

	@override
	int get hashCode => Object.hash(this.commands, this.values);

	bool tryFormat(Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		SvgText text = SvgText.ofCharSpan(destination_a, destination_o, destination_n);
		int at = 0;
		for (int i = 0; i < this.commands.length; i++) {
			if (i > 0) {
				text.appendCharSpan(chars(" "), 0, 1);
			}
			int command = this.commands.codeUnitAt(i);
			Uint16List t13918_a = chars((command == 65) ? "A" : ((command == 76) ? "L" : "M"));
			text.appendCharSpan(t13918_a, 0, t13918_a.length);
			int count = (command == 65) ? 7 : 2;
			for (int n = 0; n < count; n++) {
				text.appendCharSpan(chars(" "), 0, 1);
				text.appendDouble(this.values[at++]);
			}
		}
		written[0] = text.length;
		return !text.overflowed;
	}
}
