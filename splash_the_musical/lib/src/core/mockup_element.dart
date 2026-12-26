// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupElement {
	late String tag;
	String? file = null;
	String? id = null;
	List<String> classes = <String>[];
	String? text = null;
	List<MockupRun>? runs = null;
	List<MockupElement> children = <MockupElement>[];
	List<MockupDeclaration> style = <MockupDeclaration>[];
	String? styleText = null;
	List<String>? in_ = null;
	String? each = null;
	String? if_ = null;
	List<MockupRawAttribute>? raw = null;
	YamlSpan eachAt = YamlSpan();
	YamlSpan ifAt = YamlSpan();
	String? slot = null;
	YamlSpan slotAt = YamlSpan();
	List<MockupComponent>? components = null;
	List<MockupRawAttribute>? props = null;
	int? columnSpan = null;
	String? value = null;
	String? placeholder = null;
	String? type = null;
	static final List<String?> InputTypes = MockupElement.buildInputTypes();
	bool checked_ = false;
	bool selected = false;
	String? max = null;
	bool open = false;
	String? name = null;
	String? alt = null;
	String? href = null;
	int line = 0;
	int column = 0;

	bool get isUse {
		return MockupComponent.isName(this.tag);
	}

	static List<String?> buildInputTypes() {
		return <String?>["text", "password", "email", "search", "url", "tel", "number", "date", "checkbox", "radio"];
	}

	static bool isInputType(String type) {
		return ArrayIndexOf.indexOfStringArrayString(MockupElement.InputTypes, type) >= 0;
	}

	bool get isToggle {
		String? t19555_p = null;
		return (this.tag == "input") && (((t19555_p = this.type) == "checkbox") || (t19555_p == "radio"));
	}

	bool get drawsPart {
		String t19556_p;
		return (((((((t19556_p = this.tag) == "input") || (t19556_p == "select")) || (t19556_p == "textarea")) || (t19556_p == "progress")) || (t19556_p == "img")) || (t19556_p == "icon")) || (t19556_p == "hr");
	}

	bool get showsValue {
		return (!((this.value ?? "").isEmpty)) || ((this.tag == "select") && (this.children.length > 0));
	}

	bool get holdsNothing {
		return this.drawsPart && (this.tag != "select");
	}

	double get filled {
		Float64List value = Float64List(1);
		if (!MockupElement.tryNumber(this.value, value)) {
			return 0.0;
		}
		Float64List written = Float64List(1);
		double max = MockupElement.tryNumber(this.max, written) ? written[0] : 1.0;
		return MathClamp.clampDoubleDoubleDouble(value[0] / max, 0.0, 1.0);
	}

	static bool tryNumber(String? text, Float64List number) {
		number[0] = 0.0;
		return (((text != null) && (text!.length > 0)) && (doubleTryParse(text!, 32, number))) && number[0].isFinite;
	}
}
