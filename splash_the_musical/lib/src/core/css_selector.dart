// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CssSelector {
	static const String SvgId = "\u0001";
	static final CssSelector root = CssSelector.ofString("");
	late String text;

	CssSelector.ofString(String text) {
		this.text = text;
	}

	CssSelector();

	CssSelector._copy(CssSelector other) {
		this.text = other.text;
	}

	CssSelector copy() {
		return CssSelector._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CssSelector && this.text == other.text;
	}

	@override
	int get hashCode => this.text.hashCode;

	bool get isRoot {
		return this.text.length == 0;
	}

	static CssSelector parse(String selector) {
		if (selector == null) {
			throw ArgumentError("ArgumentNullException: selector");
		}
		return CssSelector.isAllowed(chars(selector), 0, selector.length) ? (CssSelector.ofString(CssSelector.normalize(selector))) : (throw ArgumentError("ArgumentException"));
	}

	static bool tryClass(String className, String element, List<CssSelector?> selector) {
		if (className == null) {
			throw ArgumentError("ArgumentNullException: className");
		}
		if (element == null) {
			throw ArgumentError("ArgumentNullException: element");
		}
		if ((!CssText.isIdentifier(chars(className), 0, className.length)) || (!CssSelector.isAllowed(chars(element), 0, element.length))) {
			selector[0] = CssSelector();
			return false;
		}
		selector[0] = CssSelector.ofString(CssSelector.normalize(".${className} ${element}"));
		return true;
	}

	static String normalize(String selector) {
		int t20951_b = selector.length;
		StringBuffer builder = StringBuffer();
		CssText.appendStylis(builder, chars(selector), 0, selector.length);
		return builder.toString();
	}

	static bool isAllowed(Uint16List selector_a, int selector_o, int selector_n) {
		bool anything = false;
		for (int i = 0; i < selector_n; i++) {
			int c = selector_a[selector_o + i];
			if (c == 91) {
				int end = SpanIndexOf.indexOfCharSpanChar(selector_a, selector_o + i, selector_n - i, 93);
				if ((end < 0) || (!CssSelector.isAttribute(selector_a, selector_o + (i + 1), end - 1))) {
					return false;
				}
				i += end;
				anything = true;
			} else if (c == 40) {
				int end = SpanIndexOf.indexOfCharSpanChar(selector_a, selector_o + i, selector_n - i, 41);
				if ((end < 0) || (!CssSelector.isPseudoArgument(selector_a, selector_o, i, selector_a, selector_o + (i + 1), end - 1))) {
					return false;
				}
				i += end;
			} else if (CssText.isNameChar(c) || ((((c == 46) || (c == 35)) || (c == 42)) || (c == 58))) {
				anything = true;
			} else if (((c == "\u0001".codeUnitAt(0)) && (i > 0)) && (selector_a[selector_o + (i - 1)] == 35)) {
				anything = true;
			} else if ((!CssText.isWhitespace(c)) && (!(((c == 62) || (c == 43)) || (c == 126)))) {
				return false;
			}
		}
		return anything;
	}

	static bool isPseudoArgument(Uint16List before_a, int before_o, int before_n, Uint16List argument_a, int argument_o, int argument_n) {
		if (argument_n == 0) {
			return false;
		}
		if (CharSpan.endsWithCharSpanCharSpan(before_a, before_o, before_n, chars(":not"), 0, 4)) {
			Uint16List t20952_a = argument_a;
			int t20953_o = argument_o;
			int t20954_n = argument_n;
			for (int t20955_i = 0; t20955_i < t20954_n; t20955_i++) {
				int c = t20952_a[t20953_o + t20955_i];
				{
					if ((!CssText.isNameChar(c)) && (!((c == 46) || (c == 35)))) {
						return false;
					}
				}
			}
			return true;
		}
		if (CharSpan.endsWithCharSpanCharSpan(before_a, before_o, before_n, chars(":nth-of-type"), 0, 12)) {
			Uint16List t20956_a = argument_a;
			int t20957_o = argument_o;
			int t20958_n = argument_n;
			for (int t20959_i = 0; t20959_i < t20958_n; t20959_i++) {
				int c = t20956_a[t20957_o + t20959_i];
				{
					if ((!CharIsAscii.isAsciiDigit(c)) && (!(((c == 110) || (c == 43)) || (c == 45)))) {
						return false;
					}
				}
			}
			return true;
		}
		return false;
	}

	static bool isAttribute(Uint16List attribute_a, int attribute_o, int attribute_n) {
		int equals = SpanIndexOf.indexOfCharSpanChar(attribute_a, attribute_o, attribute_n, 61);
		if (equals < 0) {
			return CssText.isIdentifier(attribute_a, attribute_o, attribute_n);
		}
		Uint16List value_a = attribute_a;
		int value_o = attribute_o + (equals + 1);
		int value_n = attribute_n - (equals + 1);
		Uint16List name_a = attribute_a;
		int name_o = attribute_o;
		int name_n = equals;
		if (CharSpan.endsWithCharSpanChar(name_a, name_o, name_n, 36)) {
			int t20960_o = name_o;
			int t20961_n = name_n - 1;
			name_a = name_a;
			name_o = t20960_o;
			name_n = t20961_n;
		}
		if ((((!CssText.isIdentifier(name_a, name_o, name_n)) || (value_n < 2)) || (value_a[value_o] != 34)) || (value_a[value_o + (value_n - 1)] != 34)) {
			return false;
		}
		Uint16List t20962_a = value_a;
		int t20963_o = value_o + 1;
		int t20964_n = (value_n - 1) - 1;
		for (int t20965_i = 0; t20965_i < t20964_n; t20965_i++) {
			int c = t20962_a[t20963_o + t20965_i];
			{
				if ((!CssText.isNameChar(c)) && (c != 32)) {
					return false;
				}
			}
		}
		return true;
	}
}
