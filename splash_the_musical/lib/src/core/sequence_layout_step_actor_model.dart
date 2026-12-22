// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceLayoutStepActorModel {
	late final SequenceDbActor source;
	late String description;
	SequenceLayoutStepBoxModel? box = null;
	double x = 0.0;
	double width = 0.0;
	double height = 0.0;
	double margin = 0.0;
	double textHeight = 0.0;
	double startY = 0.0;
	double? stopY = null;
	double footerHeight = 0.0;
	double lifelineStartY = 0.0;

	SequenceLayoutStepActorModel(SequenceDbActor source) {
		this.source = source;
		this.description = SequenceWriter.encode(source.description);
	}

	String get name {
		return this.source.name;
	}

	String get type {
		return this.source.type;
	}

	bool get wrap {
		return this.source.wrap;
	}

	String? get prevActor {
		return this.source.prevActor;
	}

	String? get nextActor {
		return this.source.nextActor;
	}
}
