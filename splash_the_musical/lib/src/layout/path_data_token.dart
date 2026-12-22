// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PathDataToken {
	int kind = 0;
	int command = 0;
	double number = 0.0;
	late String text;
	static final PathDataToken End = PathDataToken.ofIntCharDoubleString(2, 0, 0.0, "");

	PathDataToken.ofIntCharDoubleString(int Kind, int Command, double Number, String Text) {
		this.kind = Kind;
		this.command = Command;
		this.number = Number;
		this.text = Text;
	}

	PathDataToken();

	PathDataToken._copy(PathDataToken other) {
		this.kind = other.kind;
		this.command = other.command;
		this.number = other.number;
		this.text = other.text;
	}

	PathDataToken copy() {
		return PathDataToken._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PathDataToken && this.kind == other.kind && this.command == other.command && (this.number == other.number || (this.number.isNaN && other.number.isNaN)) && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.command, this.number, this.text);

	bool get isNumber {
		return this.kind == 1;
	}

	bool get isEnd {
		return this.kind == 2;
	}

	static PathDataToken forCommand(int command) {
		return PathDataToken.ofIntCharDoubleString(0, command, 0.0, String.fromCharCode(command));
	}

	static PathDataToken forNumber(double number, String text) {
		return PathDataToken.ofIntCharDoubleString(1, 0, number, text);
	}
}
