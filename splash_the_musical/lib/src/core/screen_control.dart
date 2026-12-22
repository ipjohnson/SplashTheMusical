// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ScreenControl {
	late ScopeElement element;
	int kind = 0;
	String? value = null;
	int state = 0;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	int words = 0;
	bool password = false;
	bool primary = false;
	bool disabled = false;
	bool placeholder = false;

	ScreenControl(ScopeElement Element, int Kind, String? Value, int State, double X, double Y, double Width, int Words) {
		this.element = Element;
		this.kind = Kind;
		this.value = Value;
		this.state = State;
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.words = Words;
	}

	ScreenControl._copy(ScreenControl other) {
		this.element = other.element;
		this.kind = other.kind;
		this.value = other.value;
		this.state = other.state;
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.words = other.words;
		this.password = other.password;
		this.primary = other.primary;
		this.disabled = other.disabled;
		this.placeholder = other.placeholder;
	}

	ScreenControl copy() {
		return ScreenControl._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ScreenControl && this.element == other.element && this.kind == other.kind && this.value == other.value && this.state == other.state && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && this.words == other.words && this.password == other.password && this.primary == other.primary && this.disabled == other.disabled && this.placeholder == other.placeholder;
	}

	@override
	int get hashCode => Object.hash(this.element, this.kind, this.value, this.state, this.x, this.y, this.width, this.words, this.password, this.primary, this.disabled, this.placeholder);
}
