// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupCompound {
	String? tag = null;
	String? id = null;
	final List<String> classes = <String>[];
	bool root = false;
	bool firstChild = false;
	bool lastChild = false;
	int nth = 0;
	final List<MockupCompound> not = <MockupCompound>[];
	final List<(String, String?)> attributes = <(String, String?)>[];
	bool child = false;
	String? moment = null;

	bool matches(MockupNode node) {
		if ((((this.moment != null) || ((this.tag != null) && (this.tag! != node.tag))) || ((this.id != null) && (this.id! != node.id))) || (this.root && (node.parent != null))) {
			return false;
		}
		List<String> t20014_l = this.classes;
		int t20015_n = t20014_l.length;
		for (int t20016_i = 0; t20016_i < t20015_n; t20016_i++) {
			String name = t20014_l[t20016_i];
			{
				if (!node.classes.contains(name)) {
					return false;
				}
			}
		}
		List<(String, String?)> t20017_l = this.attributes;
		int t20018_n = t20017_l.length;
		for (int t20019_i = 0; t20019_i < t20018_n; t20019_i++) {
			(String, String?) t20020_e = t20017_l[t20019_i];
			String name = t20020_e.$1;
			String? value = t20020_e.$2;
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
		List<MockupCompound> t20022_l = this.not;
		int t20023_n = t20022_l.length;
		for (int t20024_i = 0; t20024_i < t20023_n; t20024_i++) {
			MockupCompound not = t20022_l[t20024_i];
			{
				if (not.matches(node)) {
					return false;
				}
			}
		}
		return true;
	}
}
