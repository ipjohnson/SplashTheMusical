// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class HtmlElement extends HtmlNode {
	late final String name;
	final List<HtmlAttribute> attributes = <HtmlAttribute>[];
	final List<HtmlNode> children = <HtmlNode>[];

	HtmlElement(String name, int line, int column, int length) : super(line, column, length) {
		this.name = name;
	}

	bool is_(String name) {
		return StringIgnoreCase.equalsIgnoreCase(this.name, name);
	}

	HtmlAttribute? attribute(String name) {
		List<HtmlAttribute> t21006_l = this.attributes;
		int t21007_n = t21006_l.length;
		for (int t21008_i = 0; t21008_i < t21007_n; t21008_i++) {
			HtmlAttribute attribute = t21006_l[t21008_i];
			{
				if (StringIgnoreCase.equalsIgnoreCase(attribute.name, name)) {
					return attribute;
				}
			}
		}
		return null;
	}
}
