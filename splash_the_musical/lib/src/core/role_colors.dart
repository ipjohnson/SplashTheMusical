// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RoleColors {
	late String ok;
	late String fail;
	late String warn;
	late String info;

	RoleColors.ofStringStringStringString(String Ok, String Fail, String Warn, String Info) {
		this.ok = Ok;
		this.fail = Fail;
		this.warn = Warn;
		this.info = Info;
	}

	RoleColors();

	RoleColors._copy(RoleColors other) {
		this.ok = other.ok;
		this.fail = other.fail;
		this.warn = other.warn;
		this.info = other.info;
	}

	RoleColors copy() {
		return RoleColors._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RoleColors && this.ok == other.ok && this.fail == other.fail && this.warn == other.warn && this.info == other.info;
	}

	@override
	int get hashCode => Object.hash(this.ok, this.fail, this.warn, this.info);
}
