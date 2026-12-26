// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelRow {
	Level Function()? _child = null;
	String? _reference = null;
	Level? _childLevel = null;
	late String name;
	String? key = null;
	bool continues = false;
	List<String> pills = <String>[];
	List<LevelMark> chips = <LevelMark>[];
	List<LevelMark> badges = <LevelMark>[];
	String? type = null;
	String? preview = null;
	int flags = 0;

	Level Function()? get child {
		return this._child;
	}

	set child(Level Function()? value) {
		if ((value != null) && (this._reference != null)) {
			throw StateError("The row '${this.name}' refers to '${this._reference!}' and cannot drill to a child level too.");
		}
		this._child = value;
	}

	String? get reference {
		return this._reference;
	}

	set reference(String? value) {
		if ((value != null) && (this._child != null)) {
			throw StateError("The row '${this.name}' drills to a child level and cannot refer to '${value!}' too.");
		}
		this._reference = value;
	}

	String get trailKey {
		return this.key ?? this.name;
	}

	int get kind {
		return (this._child != null) ? 1 : ((this._reference != null) ? 2 : 0);
	}

	Level? childLevel() {
		if (this._child == null) {
			return null;
		}
		Level? level = this._childLevel;
		if (level != null) {
			return level!;
		}
		Level made = this._child!();
		return (() {
			Level? t4_atomic = this._childLevel;
			if (identical(t4_atomic, null)) {
				this._childLevel = made;
			}
			return t4_atomic;
		})() ?? made;
	}
}
