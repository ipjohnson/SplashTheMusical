// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderTrackDraft {
	AnimationReaderNode node = AnimationReaderNode();
	String? id = null;
	String? target = null;
	AnimationReaderNode targetNode = AnimationReaderNode();
	int property = 0;
	AnimationReaderNode? propertyNode = null;
	final List<AnimationElement> elements = <AnimationElement>[];
	final List<AnimationElement> reversed = <AnimationElement>[];
	final List<AnimationReaderKeyDraft> keys = <AnimationReaderKeyDraft>[];
	AnimationReaderTravelDraft? travel = null;
	final List<(AnimationReaderTrackDraft, AnimationReaderTimeRef)> dependencies = <(AnimationReaderTrackDraft, AnimationReaderTimeRef)>[];
	bool failed = false;
	bool resolved = false;
	bool plays = true;
	TimeSpan begin = TimeSpan();
	TimeSpan end = TimeSpan();

	AnimationReaderTrackDraft(AnimationReaderNode node) {
		this.node = node;
	}

	List<AnimationReaderTimeRef> times() {
		AnimationReaderTravelDraft? travel = null;
		if ((travel = this.travel) != null) {
			return <AnimationReaderTimeRef>[travel!.begin];
		}
		List<AnimationReaderTimeRef> times = <AnimationReaderTimeRef>[];
		List<AnimationReaderKeyDraft> t4739_l = this.keys;
		int t4740_n = t4739_l.length;
		for (int t4741_i = 0; t4741_i < t4740_n; t4741_i++) {
			AnimationReaderKeyDraft key = t4739_l[t4741_i];
			{
				times.add(key.at);
			}
		}
		return times;
	}
}
