// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlCreationGeometry {
	late ZenUmlParticipantGeometry participant;
	late ZenUmlMessageGeometry message;

	ZenUmlCreationGeometry(ZenUmlParticipantGeometry Participant, ZenUmlMessageGeometry Message) {
		this.participant = Participant;
		this.message = Message;
	}

	ZenUmlCreationGeometry._copy(ZenUmlCreationGeometry other) {
		this.participant = other.participant;
		this.message = other.message;
	}

	ZenUmlCreationGeometry copy() {
		return ZenUmlCreationGeometry._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlCreationGeometry && this.participant == other.participant && this.message == other.message;
	}

	@override
	int get hashCode => Object.hash(this.participant, this.message);
}
