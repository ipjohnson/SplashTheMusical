// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DataLayout extends DiagramLayout {
	late final LevelView view;

	DataLayout(LevelView view) : super(view.frame.width, view.frame.height) {
		this.view = view;
		this.viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, view.frame.width, view.frame.height);
	}

	LevelTrail get trail {
		return this.view.trail;
	}

	String get focus {
		return this.trail.focus();
	}

	List<String> get crumbs {
		return this.trail.crumbs();
	}
}
