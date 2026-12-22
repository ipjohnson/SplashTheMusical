// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DreadLevelsEngineHop {
	late DreadLevelsEngineLevel level;
	late DreadLevelsEngineLine line;
	DreadLevelsEngineStub? enter = null;
	DreadLevelsEngineStub? exit = null;

	DreadLevelsEngineHop.ofDreadLevelsEngineLevelDreadLevelsEngineLineDreadLevelsEngineStubDreadLevelsEngineStub(DreadLevelsEngineLevel Level, DreadLevelsEngineLine Line, DreadLevelsEngineStub? Enter, DreadLevelsEngineStub? Exit) {
		this.level = Level;
		this.line = Line;
		this.enter = Enter;
		this.exit = Exit;
	}

	DreadLevelsEngineHop();

	DreadLevelsEngineHop._copy(DreadLevelsEngineHop other) {
		this.level = other.level;
		this.line = other.line;
		this.enter = other.enter;
		this.exit = other.exit;
	}

	DreadLevelsEngineHop copy() {
		return DreadLevelsEngineHop._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DreadLevelsEngineHop && this.level == other.level && this.line == other.line && this.enter == other.enter && this.exit == other.exit;
	}

	@override
	int get hashCode => Object.hash(this.level, this.line, this.enter, this.exit);
}
