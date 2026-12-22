// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceNote extends SequenceStatement {
	int placement = 0;
	late final String actor;
	String? secondActor = null;
	String text = "";
	bool? wrap = null;

	SequenceNote(int placement, String actor, String? secondActor) {
		if (actor == null) {
			throw ArgumentError("ArgumentNullException: actor");
		}
		if ((actor ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: actor");
		}
		if ((secondActor != null) && (placement != 2)) {
			throw ArgumentError("ArgumentException: Only a note over participants has a second participant.");
		}
		this.placement = placement;
		this.actor = actor;
		this.secondActor = secondActor;
	}
}
