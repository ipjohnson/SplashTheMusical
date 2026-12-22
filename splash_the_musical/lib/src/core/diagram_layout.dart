// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

base class DiagramLayout {
	double width = 0.0;
	double? height = null;
	SvgViewBox? viewBox = null;

	DiagramLayout(double width, double? height) {
		this.width = width;
		this.height = height;
	}

	List<StyleClass> get classes {
		return <StyleClass>[];
	}

	List<CssRule> get elementRules {
		return <CssRule>[];
	}
}
