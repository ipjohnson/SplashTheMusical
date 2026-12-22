// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceLayoutStepBoxModel {
	late final SequenceDbBox source;
	String? name = null;
	double margin = 0.0;
	double textMaxHeight = 0.0;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;

	SequenceLayoutStepBoxModel(SequenceDbBox source) {
		this.source = source;
		this.name = (source.name == null) ? null : SequenceWriter.encode(source.name!);
	}

	bool get wrap {
		return this.source.wrap;
	}

	List<String> get actorKeys {
		return this.source.actorKeys;
	}
}
