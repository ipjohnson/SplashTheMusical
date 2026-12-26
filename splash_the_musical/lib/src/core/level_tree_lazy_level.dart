// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelTreeLazyLevel {
	late final Level Function() _build;
	Level? _level = null;

	LevelTreeLazyLevel(Level Function() build) {
		this._build = build;
	}

	Level level() {
		Level? level = this._level;
		if (level != null) {
			return level!;
		}
		Level made = this._build();
		return (() {
			Level? t5_atomic = this._level;
			if (identical(t5_atomic, null)) {
				this._level = made;
			}
			return t5_atomic;
		})() ?? made;
	}
}
