// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelTree {
	final Map<String, LevelTreeLazyLevel> _definitions = <String, LevelTreeLazyLevel>{};
	late final Level root;

	LevelTree(Level root) {
		this.root = root;
	}

	void define(String name, Level Function() build) {
		if (!dictionaryTryAdd(this._definitions, name, LevelTreeLazyLevel(build))) {
			throw ArgumentError("ArgumentException");
		}
	}

	bool defines(String name) {
		return this._definitions.containsKey(name);
	}

	Level? definition(String name) {
		List<LevelTreeLazyLevel?> definition = List<LevelTreeLazyLevel?>.filled(1, null);
		return (dictionaryTryGetValue<String, LevelTreeLazyLevel>(this._definitions, name, definition, null)) ? definition[0]!.level() : null;
	}

	Level? open(LevelRow row) {
		int t19136_s;
		return ((t19136_s = row.kind) == 1) ? row.childLevel() : ((t19136_s == 2) ? this.definition(row.reference!) : null);
	}

	bool opens(LevelRow row) {
		int t19137_s;
		return ((t19137_s = row.kind) == 1) ? true : ((t19137_s == 2) ? this.defines(row.reference!) : false);
	}
}
