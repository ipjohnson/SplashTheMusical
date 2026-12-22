// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupCssReader {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	MockupTextPlace _place = MockupTextPlace();
	late void Function(MermaidDiagnostic) _report;
	int _at = 0;

	MockupCssReader.ofCharSpanMockupTextPlaceAction(Uint16List text_a, int text_o, int text_n, MockupTextPlace place, void Function(MermaidDiagnostic) report) {
		int t19278_o = text_o;
		int t19279_n = text_n;
		this.text_a = text_a;
		this._text_o = t19278_o;
		this._text_n = t19279_n;
		this._place = place;
		this._report = report;
	}

	MockupCssReader();

	MockupCssReader._copy(MockupCssReader other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._place = other._place;
		this._report = other._report;
		this._at = other._at;
	}

	MockupCssReader copy() {
		return MockupCssReader._copy(this);
	}

	static void readRules(Uint16List text_a, int text_o, int text_n, MockupTextPlace place, List<MockupRule> rules, void Function(MermaidDiagnostic) report) {
		MockupCssReader reader = MockupCssReader.ofCharSpanMockupTextPlaceAction(text_a, text_o, text_n, place, report);
		reader.rules(rules);
	}

	static void readDeclarations(Uint16List text_a, int text_o, int text_n, MockupTextPlace place, List<MockupDeclaration> declarations, void Function(MermaidDiagnostic) report) {
		MockupCssReader reader = MockupCssReader.ofCharSpanMockupTextPlaceAction(text_a, text_o, text_n, place, report);
		reader.declarations(declarations, false);
	}

	void rules(List<MockupRule> rules) {
		while (true) {
			this.skipSpace();
			if (this._at >= this._text_n) {
				return;
			}
			int start = this._at;
			if (this.text_a[this._text_o + this._at] == 64) {
				int word = CharSpan.indexOfAnyCharSpanCharSpan(this.text_a, this._text_o + start, this._text_n - start, chars(" \t\n{;"), 0, 5);
				this.problem("UnknownSelector", "At-rules such as @media and @import are not supported. A stylesheet holds only rules.", start, (word < 0) ? (this._text_n - start) : word);
				return;
			}
			int open = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + this._at, this._text_n - this._at, 123);
			if (open < 0) {
				this.problem("UnknownSelector", "A rule is a selector and its declarations in braces, such as '.card { padding: 8px }'.", start, 0);
				return;
			}
			(int, int) t19280_t = this._place.at(this.text_a, this._text_o, this._text_n, start);
			int line = t19280_t.$1;
			int column = t19280_t.$2;
			MockupRule rule = MockupRule();
			rule.line = line;
			rule.column = column;
			this.readSelectors(this.text_a, this._text_o + start, open, start, rule.selectors);
			this._at = (start + open) + 1;
			this.declarations(rule.declarations, true);
			rules.add(rule);
		}
	}

	void readSelectors(Uint16List list_a, int list_o, int list_n, int offset, List<MockupSelector> into) {
		int start = 0;
		int depth = 0;
		for (int i = 0; i <= list_n; i++) {
			if ((i < list_n) && (list_a[list_o + i] == 40)) {
				depth++;
			} else if ((i < list_n) && (list_a[list_o + i] == 41)) {
				depth--;
			} else if ((i == list_n) || ((list_a[list_o + i] == 44) && (depth == 0))) {
				Uint16List one_a = list_a;
				int one_o = list_o + start;
				int one_n = i - start;
				int t19281_p = CharSpan.trimStartCharSpan(one_a, one_o, one_n);
				int t19282_o = t19281_p ~/ 67108864;
				int t19283_n = t19281_p % 67108864;
				int lead = one_n - t19283_n;
				List<MockupSelector?> selector = List<MockupSelector?>.filled(1, null);
				List<String?> error = List<String?>.filled(1, null);
				int t19284_p = CharSpan.trimCharSpan(one_a, one_o, one_n);
				int t19285_o = t19284_p ~/ 67108864;
				int t19286_n = t19284_p % 67108864;
				if (MockupSelector.tryParse(one_a, t19285_o, t19286_n, selector, error)) {
					int t19287_p = CharSpan.trimCharSpan(one_a, one_o, one_n);
					int t19288_o = t19287_p ~/ 67108864;
					int t19289_n = t19287_p % 67108864;
					selector[0]!.text = String.fromCharCodes(one_a, t19288_o, t19288_o + t19289_n);
					(int, int) t19290_t = this._place.at(this.text_a, this._text_o, this._text_n, (offset + start) + lead);
					int line = t19290_t.$1;
					int column = t19290_t.$2;
					selector[0]!.line = line;
					selector[0]!.column = column;
					into.add(selector[0]!);
				} else {
					int t19291_p = CharSpan.trimCharSpan(one_a, one_o, one_n);
					int t19292_o = t19291_p ~/ 67108864;
					int t19293_n = t19291_p % 67108864;
					this.problem("UnknownSelector", error[0]!, (offset + start) + lead, t19293_n);
				}
				start = i + 1;
			}
		}
	}

	void declarations(List<MockupDeclaration> into, bool inRule) {
		while (true) {
			this.skipSpace();
			if (this._at >= this._text_n) {
				if (inRule) {
					this.problem("UnknownSelector", "A rule ends with '}'.", this._text_n, 0);
				}
				return;
			}
			if (this.text_a[this._text_o + this._at] == 125) {
				this._at++;
				if (!inRule) {
					this.problem("InvalidValue", "A style attribute holds declarations only, such as 'padding: 8px; color: red'.", this._at - 1, 1);
				}
				return;
			}
			if (this.text_a[this._text_o + this._at] == 59) {
				this._at++;
				continue;
			}
			int start = this._at;
			int end = CharSpan.indexOfAnyCharSpanCharChar(this.text_a, this._text_o + this._at, this._text_n - this._at, 59, 125);
			Uint16List declaration_a = this.text_a;
			int declaration_o = this._text_o + this._at;
			int declaration_n = (end < 0) ? (this._text_n - this._at) : end;
			this._at = (end < 0) ? this._text_n : (this._at + end);
			int colon = SpanIndexOf.indexOfCharSpanChar(declaration_a, declaration_o, declaration_n, 58);
			if (colon < 0) {
				int t19294_p = CharSpan.trimCharSpan(declaration_a, declaration_o, declaration_n);
				int t19295_o = t19294_p ~/ 67108864;
				int t19296_n = t19294_p % 67108864;
				String t19297_b = "'${String.fromCharCodes(declaration_a, t19295_o, t19295_o + t19296_n)}' is not a declaration. A declaration is a property, a colon and a value, such as 'padding: 8px'.";
				int t19298_p = CharSpan.trimEndCharSpan(declaration_a, declaration_o, declaration_n);
				int t19299_o = t19298_p ~/ 67108864;
				int t19300_n = t19298_p % 67108864;
				this.problem("InvalidValue", t19297_b, start, t19300_n);
				continue;
			}
			int t19301_p = CharSpan.trimCharSpan(declaration_a, declaration_o, colon);
			int t19302_o = t19301_p ~/ 67108864;
			int t19303_n = t19301_p % 67108864;
			String property = String.fromCharCodes(declaration_a, t19302_o, t19302_o + t19303_n);
			Uint16List valueText_a = declaration_a;
			int valueText_o = declaration_o + (colon + 1);
			int valueText_n = declaration_n - (colon + 1);
			int t19304_p = CharSpan.trimStartCharSpan(valueText_a, valueText_o, valueText_n);
			int t19305_o = t19304_p ~/ 67108864;
			int t19306_n = t19304_p % 67108864;
			int valueStart = ((start + colon) + 1) + (valueText_n - t19306_n);
			String value = StringTrim.trimString(MockupCssReader.stripComments(valueText_a, valueText_o, valueText_n));
			if (StringIgnoreCase.endsWithIgnoreCase(value, "!important")) {
				int t19307_p = CharSpan.trimCharSpan(valueText_a, valueText_o, valueText_n);
				int t19308_o = t19307_p ~/ 67108864;
				int t19309_n = t19307_p % 67108864;
				this.problem("InvalidValue", "'!important' is not supported. A rule wins by its selector's specificity or by coming later.", valueStart, t19309_n);
				continue;
			}
			(int, int) t19310_t = this._place.at(this.text_a, this._text_o, this._text_n, start);
			int line = t19310_t.$1;
			int column = t19310_t.$2;
			int t19311_p = CharSpan.trimEndCharSpan(declaration_a, declaration_o, declaration_n);
			int t19312_o = t19311_p ~/ 67108864;
			int t19313_n = t19311_p % 67108864;
			MockupDeclaration read = MockupDeclaration(property, value, line, column, t19313_n);
			MermaidDiagnostic? t19314_p;
			if ((t19314_p = MockupProperties.check(read)) != null) {
				this._report(t19314_p!);
				continue;
			}
			into.add(read);
		}
	}

	static String stripComments(Uint16List text_a, int text_o, int text_n) {
		int open = CharSpan.indexOf(text_a, text_o, text_n, chars("/*"), 0, 2);
		if (open < 0) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		StringBuffer builder = StringBuffer();
		while (open >= 0) {
			(builder..write((String.fromCharCodes(text_a, text_o, text_o + open)) ?? ""));
			int close = CharSpan.indexOf(text_a, text_o + open, text_n - open, chars("*/"), 0, 2);
			int t19315_o = (close < 0) ? 0 : (text_o + ((open + close) + 2));
			int t19316_n = (close < 0) ? 0 : (text_n - ((open + close) + 2));
			text_a = (close < 0) ? (Uint16List.fromList([])) : text_a;
			text_o = t19315_o;
			text_n = t19316_n;
			open = CharSpan.indexOf(text_a, text_o, text_n, chars("/*"), 0, 2);
		}
		return ((builder..write((String.fromCharCodes(text_a, text_o, text_o + text_n)) ?? ""))).toString();
	}

	void skipSpace() {
		while (this._at < this._text_n) {
			if (CssText.isWhitespace(this.text_a[this._text_o + this._at])) {
				this._at++;
			} else if (CharSpan.startsWithCharSpanCharSpan(this.text_a, this._text_o + this._at, this._text_n - this._at, chars("/*"), 0, 2)) {
				int close = CharSpan.indexOf(this.text_a, this._text_o + this._at, this._text_n - this._at, chars("*/"), 0, 2);
				this._at = (close < 0) ? this._text_n : ((this._at + close) + 2);
			} else {
				return;
			}
		}
	}

	void problem(String code, String message, int offset, int length) {
		(int, int) t19317_t = this._place.at(this.text_a, this._text_o, this._text_n, offset);
		int line = t19317_t.$1;
		int column = t19317_t.$2;
		this._report(MockupProblems.error(code, message, line, column, length));
	}
}
