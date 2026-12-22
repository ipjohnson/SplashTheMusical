// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupRun {
	String? text = null;
	MockupElement? element = null;

	MockupRun(String? Text, MockupElement? Element) {
		this.text = Text;
		this.element = Element;
	}

	MockupRun._copy(MockupRun other) {
		this.text = other.text;
		this.element = other.element;
	}

	MockupRun copy() {
		return MockupRun._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupRun && this.text == other.text && this.element == other.element;
	}

	@override
	int get hashCode => Object.hash(this.text, this.element);

	static bool isRunTag(String tag) {
		return (((((((((((tag == "span") || (tag == "strong")) || (tag == "b")) || (tag == "em")) || (tag == "i")) || (tag == "u")) || (tag == "s")) || (tag == "mark")) || (tag == "a")) || (tag == "small")) || (tag == "code")) || (tag == "kbd");
	}

	bool get isBreak {
		return ((this.element == null) ? null : this.element!.tag) == "br";
	}

	static bool spaced(MockupRun previous, MockupRun next) {
		int t19328_p = 0;
		return (MockupRun.last(previous) != 40) && (!((((((((t19328_p = MockupRun.first(next)) == 46) || (t19328_p == 44)) || (t19328_p == 59)) || (t19328_p == 58)) || (t19328_p == 33)) || (t19328_p == 63)) || (t19328_p == 41)));
	}

	static int first(MockupRun run) {
		MockupElement? element = null;
		if ((element = run.element) == null) {
			Uint16List t19330_a = chars(run.text ?? "");
			int t19331_p = CharSpan.trimStartCharSpan(t19330_a, 0, (run.text ?? "").length);
			int t19332_o = t19331_p ~/ 67108864;
			int t19333_n = t19331_p % 67108864;
			Uint16List text_a = t19330_a;
			int text_o = t19332_o;
			int text_n = t19333_n;
			return (text_n == 0) ? 0 : text_a[text_o];
		}
		List<MockupRun>? runs = null;
		if ((runs = element!.runs) != null) {
			List<MockupRun> t19335_l = runs!;
			int t19336_n = t19335_l.length;
			for (int t19337_i = 0; t19337_i < t19336_n; t19337_i++) {
				MockupRun inner = t19335_l[t19337_i];
				{
					int t19338_p;
					if (!((t19338_p = MockupRun.first(inner)) == 0)) {
						return t19338_p;
					}
				}
			}
			return 0;
		}
		return MockupRun.first(MockupRun(element!.text, null));
	}

	static int last(MockupRun run) {
		MockupElement? element = null;
		if ((element = run.element) == null) {
			Uint16List t19340_a = chars(run.text ?? "");
			int t19341_p = CharSpan.trimEndCharSpan(t19340_a, 0, (run.text ?? "").length);
			int t19342_o = t19341_p ~/ 67108864;
			int t19343_n = t19341_p % 67108864;
			Uint16List text_a = t19340_a;
			int text_o = t19342_o;
			int text_n = t19343_n;
			return (text_n == 0) ? 0 : text_a[text_o + (text_n - 1)];
		}
		List<MockupRun>? runs = null;
		if ((runs = element!.runs) != null) {
			for (int i = runs!.length - 1; i >= 0; i--) {
				int t19345_p;
				if (!((t19345_p = MockupRun.last(runs![i])) == 0)) {
					return t19345_p;
				}
			}
			return 0;
		}
		return MockupRun.last(MockupRun(element!.text, null));
	}
}
