// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlToken {
	int kind = 0;
	int start = 0;
	int length = 0;

	ZenUmlToken.ofZenUmlTokenKindIntInt(int Kind, int Start, int Length) {
		this.kind = Kind;
		this.start = Start;
		this.length = Length;
	}

	ZenUmlToken();

	ZenUmlToken._copy(ZenUmlToken other) {
		this.kind = other.kind;
		this.start = other.start;
		this.length = other.length;
	}

	ZenUmlToken copy() {
		return ZenUmlToken._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlToken && this.kind == other.kind && this.start == other.start && this.length == other.length;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.start, this.length);

	int get end {
		return this.start + this.length;
	}

	bool get isVisible {
		int t18462_p;
		return !(((((t18462_p = this.kind) == 1) || (t18462_p == 2)) || (t18462_p == 3)) || (t18462_p == 4));
	}
}
