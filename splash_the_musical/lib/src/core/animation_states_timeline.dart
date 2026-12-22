// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationStatesTimeline {
	late AnimationValue initial;
	late List<(TimeSpan, AnimationValue)> changes;

	AnimationStatesTimeline(AnimationValue Initial, List<(TimeSpan, AnimationValue)> Changes) {
		this.initial = Initial;
		this.changes = Changes;
	}

	AnimationStatesTimeline._copy(AnimationStatesTimeline other) {
		this.initial = other.initial;
		this.changes = other.changes;
	}

	AnimationStatesTimeline copy() {
		return AnimationStatesTimeline._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationStatesTimeline && this.initial == other.initial && this.changes == other.changes;
	}

	@override
	int get hashCode => Object.hash(this.initial, this.changes);

	AnimationValue at(TimeSpan time) {
		AnimationValue value = this.initial;
		List<(TimeSpan, AnimationValue)> t5158_l = this.changes;
		int t5159_n = t5158_l.length;
		for (int t5160_i = 0; t5160_i < t5159_n; t5160_i++) {
			(TimeSpan, AnimationValue) t5161_e = t5158_l[t5160_i];
			TimeSpan at = t5161_e.$1;
			AnimationValue changed = t5161_e.$2;
			{
				if (TimeSpan.greaterThanOrEqual(at, time)) {
					break;
				}
				value = changed!;
			}
		}
		return value;
	}
}
