// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceActivationPlace {
	late String actor;
	late SequenceRect rect;
	int level = 0;
	int startId = 0;
	String? paletteClass = null;

	SequenceActivationPlace(String Actor, SequenceRect Rect, int Level) {
		this.actor = Actor;
		this.rect = Rect;
		this.level = Level;
	}

	SequenceActivationPlace._copy(SequenceActivationPlace other) {
		this.actor = other.actor;
		this.rect = other.rect;
		this.level = other.level;
		this.startId = other.startId;
		this.paletteClass = other.paletteClass;
	}

	SequenceActivationPlace copy() {
		return SequenceActivationPlace._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SequenceActivationPlace && this.actor == other.actor && this.rect == other.rect && this.level == other.level && this.startId == other.startId && this.paletteClass == other.paletteClass;
	}

	@override
	int get hashCode => Object.hash(this.actor, this.rect, this.level, this.startId, this.paletteClass);
}
