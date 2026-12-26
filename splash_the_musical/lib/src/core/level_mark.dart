// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelMark {
	late String text;
	int tone = 0;

	LevelMark.ofStringLevelTone(String Text, int Tone) {
		this.text = Text;
		this.tone = Tone;
	}

	LevelMark();

	LevelMark._copy(LevelMark other) {
		this.text = other.text;
		this.tone = other.tone;
	}

	LevelMark copy() {
		return LevelMark._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LevelMark && this.text == other.text && this.tone == other.tone;
	}

	@override
	int get hashCode => Object.hash(this.text, this.tone);
}
