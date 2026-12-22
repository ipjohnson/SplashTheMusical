// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupUseScope {
	late final MockupComponent component;
	late final MockupRow props;
	late final MockupElement use;
	MockupUseScope? outer = null;

	MockupUseScope(MockupComponent component, MockupRow props, MockupElement use, MockupUseScope? outer) {
		this.component = component;
		this.props = props;
		this.use = use;
		this.outer = outer;
	}
}
