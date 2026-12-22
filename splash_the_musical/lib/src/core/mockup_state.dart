// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupState {
	late String name;
	late String slug;

	MockupState(String Name, String Slug) {
		this.name = Name;
		this.slug = Slug;
	}

	MockupState._copy(MockupState other) {
		this.name = other.name;
		this.slug = other.slug;
	}

	MockupState copy() {
		return MockupState._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupState && this.name == other.name && this.slug == other.slug;
	}

	@override
	int get hashCode => Object.hash(this.name, this.slug);

	String get class_ {
		return "state-${this.slug}";
	}

	String get frameId {
		return "state:${this.slug}";
	}

	static String slugOf(String name) {
		StringBuffer slug = StringBuffer();
		String t19318_l = StringTrim.trimString(name);
		int t19319_n = t19318_l.length;
		for (int t19320_i = 0; t19320_i < t19319_n; t19320_i++) {
			int c = t19318_l.codeUnitAt(t19320_i);
			{
				if (CharCategory.isLetterOrDigit(c)) {
					(slug..writeCharCode(InvariantCase.toLowerInvariantChar(c)));
				} else if ((slug.length > 0) && (slug.toString().codeUnitAt(slug.length - 1) != 45)) {
					(slug..writeCharCode(45));
				}
			}
		}
		return StringTrim.trimEndStringChar(slug.toString(), 45);
	}
}
