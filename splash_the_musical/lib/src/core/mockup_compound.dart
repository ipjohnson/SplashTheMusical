// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupCompound {
	String? tag = null;
	String? id = null;
	final List<String> classes = <String>[];
	bool root = false;
	bool scope = false;
	bool firstChild = false;
	bool lastChild = false;
	int nth = 0;
	final List<MockupCompound> not = <MockupCompound>[];
	final List<(String, String?)> attributes = <(String, String?)>[];
	bool child = false;
	String? moment = null;

	bool matches(MockupNode node, MockupNode? scope) {
		if (((((this.moment != null) || ((this.tag != null) && (this.tag! != node.tag))) || ((this.id != null) && (this.id! != node.id))) || (this.root && (node.parent != null))) || (this.scope && (!(identical(node, scope))))) {
			return false;
		}
		List<String> t20725_l = this.classes;
		int t20726_n = t20725_l.length;
		for (int t20727_i = 0; t20727_i < t20726_n; t20727_i++) {
			String name = t20725_l[t20727_i];
			{
				if (!node.classes.contains(name)) {
					return false;
				}
			}
		}
		List<(String, String?)> t20728_l = this.attributes;
		int t20729_n = t20728_l.length;
		for (int t20730_i = 0; t20730_i < t20729_n; t20730_i++) {
			(String, String?) t20731_e = t20728_l[t20730_i];
			String name = t20731_e.$1;
			String? value = t20731_e.$2;
			{
				String? type = null;
				bool holds = (name! == "checked") ? ((node.element != null) && node.element!.checked_) : (((type = (node.element == null) ? null : node.element!.type) != null) && (type! == value));
				if (!holds) {
					return false;
				}
			}
		}
		if ((((this.firstChild && (node.index != 0)) || (this.lastChild && (node.index != (node.siblings - 1)))) || ((this.nth == 1) && ((node.index.remainder(2)) != 0))) || ((this.nth == 2) && ((node.index.remainder(2)) != 1))) {
			return false;
		}
		List<MockupCompound> t20733_l = this.not;
		int t20734_n = t20733_l.length;
		for (int t20735_i = 0; t20735_i < t20734_n; t20735_i++) {
			MockupCompound not = t20733_l[t20735_i];
			{
				if (not.matches(node, scope)) {
					return false;
				}
			}
		}
		return true;
	}
}
