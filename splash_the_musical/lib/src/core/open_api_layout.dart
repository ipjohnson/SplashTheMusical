// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenApiLayout extends DiagramLayout {
	late final LevelView view;
	List<LevelTrail>? played = null;
	int final_ = 0;

	OpenApiLayout(LevelView view) : super(view.frame.width, view.frame.height) {
		this.view = view;
	}

	LevelTrail get trail {
		return this.view.trail;
	}

	LevelFrame get frame {
		return this.view.frame;
	}
}
