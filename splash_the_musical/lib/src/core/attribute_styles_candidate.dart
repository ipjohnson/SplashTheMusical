// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AttributeStylesCandidate {
	late CompiledSelector selector;
	late CssStyleRule rule;
	int order = 0;

	AttributeStylesCandidate.ofCompiledSelectorCssStyleRuleInt(CompiledSelector Selector, CssStyleRule Rule, int Order) {
		this.selector = Selector;
		this.rule = Rule;
		this.order = Order;
	}

	AttributeStylesCandidate();

	AttributeStylesCandidate._copy(AttributeStylesCandidate other) {
		this.selector = other.selector;
		this.rule = other.rule;
		this.order = other.order;
	}

	AttributeStylesCandidate copy() {
		return AttributeStylesCandidate._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AttributeStylesCandidate && this.selector == other.selector && this.rule == other.rule && this.order == other.order;
	}

	@override
	int get hashCode => Object.hash(this.selector, this.rule, this.order);
}
