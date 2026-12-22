// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4Value {
	String? str = null;
	C4Argument? argument = null;
	double num_ = 0.0;
	bool isNumber = false;
	bool wrapped = false;

	C4Value.ofStringC4ArgumentDoubleBoolBool(String? Str, C4Argument? Argument, double Num, bool IsNumber, bool Wrapped) {
		this.str = Str;
		this.argument = Argument;
		this.num_ = Num;
		this.isNumber = IsNumber;
		this.wrapped = Wrapped;
	}

	C4Value();

	C4Value._copy(C4Value other) {
		this.str = other.str;
		this.argument = other.argument;
		this.num_ = other.num_;
		this.isNumber = other.isNumber;
		this.wrapped = other.wrapped;
	}

	C4Value copy() {
		return C4Value._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is C4Value && this.str == other.str && this.argument == other.argument && (this.num_ == other.num_ || (this.num_.isNaN && other.num_.isNaN)) && this.isNumber == other.isNumber && this.wrapped == other.wrapped;
	}

	@override
	int get hashCode => Object.hash(this.str, this.argument, this.num_, this.isNumber, this.wrapped);

	static C4Value string(String text) {
		return C4Value.ofStringC4ArgumentDoubleBoolBool(text, null, 0.0, false, false);
	}

	static C4Value number(double number) {
		return C4Value.ofStringC4ArgumentDoubleBoolBool(null, null, number, true, false);
	}

	static C4Value object(C4Argument argument) {
		return C4Value.ofStringC4ArgumentDoubleBoolBool(null, argument, 0.0, false, false);
	}

	static C4Value textObject(String text) {
		return C4Value.ofStringC4ArgumentDoubleBoolBool(text, null, 0.0, false, true);
	}

	static C4Value wrap(C4Value value) {
		C4Value t7573_new = value.copy();
		t7573_new.wrapped = true;
		return t7573_new;
	}

	String get text {
		return this.wrapped ? "[object Object]" : ((this.argument != null) ? "[object Object]" : (this.isNumber ? JsNumber.toString_(this.num_) : (this.str ?? "undefined")));
	}

	String? get wrappedText {
		if (!this.wrapped) {
			return null;
		}
		C4Value unwrapped = this.copy();
		unwrapped.wrapped = false;
		return unwrapped.text;
	}

	static bool same(C4Value? a, C4Value? b) {
		if ((a == null) || (b == null)) {
			return (a == null) && (b == null);
		}
		if (a!.wrapped || b!.wrapped) {
			return false;
		}
		if ((a!.argument != null) || (b!.argument != null)) {
			return identical(a!.argument, b!.argument);
		}
		return (a!.isNumber == b!.isNumber) && (a!.isNumber ? (a!.num_ == b!.num_) : (a!.str == b!.str));
	}
}
