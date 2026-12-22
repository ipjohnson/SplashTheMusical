// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderTravelDraft {
	late AnimationReaderTimeRef begin;
	late TimeSpan duration;
	late AnimationEase ease;
	AnimationDot? dot = null;
	AnimationReaderHighlightDraft? highlight = null;
	AnimationToken? token = null;
	AnimationToken? becomes = null;
	int ends = 0;
	int? stream = null;
	int? link = null;

	AnimationReaderTravelDraft(AnimationReaderTimeRef Begin, TimeSpan Duration, AnimationEase Ease, AnimationDot? Dot, AnimationReaderHighlightDraft? Highlight) {
		this.begin = Begin;
		this.duration = Duration;
		this.ease = Ease;
		this.dot = Dot;
		this.highlight = Highlight;
	}

	AnimationReaderTravelDraft._copy(AnimationReaderTravelDraft other) {
		this.begin = other.begin;
		this.duration = other.duration;
		this.ease = other.ease;
		this.dot = other.dot;
		this.highlight = other.highlight;
		this.token = other.token;
		this.becomes = other.becomes;
		this.ends = other.ends;
		this.stream = other.stream;
		this.link = other.link;
	}

	AnimationReaderTravelDraft copy() {
		return AnimationReaderTravelDraft._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationReaderTravelDraft && this.begin == other.begin && this.duration == other.duration && this.ease == other.ease && this.dot == other.dot && this.highlight == other.highlight && this.token == other.token && this.becomes == other.becomes && this.ends == other.ends && this.stream == other.stream && this.link == other.link;
	}

	@override
	int get hashCode => Object.hash(this.begin, this.duration, this.ease, this.dot, this.highlight, this.token, this.becomes, this.ends, this.stream, this.link);
}
