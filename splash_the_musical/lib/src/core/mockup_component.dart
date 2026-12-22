// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupComponent {
	late final String name;
	List<MockupProp> props = <MockupProp>[];
	List<String> slots = <String>[];
	MockupElement? root = null;
	int line = 0;
	int column = 0;

	MockupComponent(String name) {
		this.name = name;
	}

	static bool isName(String tag) {
		return (tag.length > 0) && (CharIsAscii.isAsciiLetterUpper(tag.codeUnitAt(0)) || tag.contains(String.fromCharCode(45)));
	}

	MockupProp? propNamed(String name) {
		List<MockupProp> t19324_l = this.props;
		int t19325_n = t19324_l.length;
		for (int t19326_i = 0; t19326_i < t19325_n; t19326_i++) {
			MockupProp prop = t19324_l[t19326_i];
			{
				if (prop.name == name) {
					return prop;
				}
			}
		}
		return null;
	}
}
