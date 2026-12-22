// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DirectiveJson {
	late Uint16List json_a;
	int _json_o = 0;
	int _json_n = 0;
	int _maxDepth = 0;
	int _line = 0;
	int _column = 0;
	int _at = 0;
	String? _error = null;

	DirectiveJson.ofCharSpanIntIntInt(Uint16List json_a, int json_o, int json_n, int maxDepth, int line, int column) {
		int t20229_o = json_o;
		int t20230_n = json_n;
		this.json_a = json_a;
		this._json_o = t20229_o;
		this._json_n = t20230_n;
		this._maxDepth = maxDepth;
		this._line = line;
		this._column = column;
	}

	DirectiveJson();

	DirectiveJson._copy(DirectiveJson other) {
		this.json_a = other.json_a;
		this._json_o = other._json_o;
		this._json_n = other._json_n;
		this._maxDepth = other._maxDepth;
		this._line = other._line;
		this._column = other._column;
		this._at = other._at;
		this._error = other._error;
	}

	DirectiveJson copy() {
		return DirectiveJson._copy(this);
	}

	static bool tryRead(Uint16List json_a, int json_o, int json_n, int maxDepth, int line, int column, List<MermaidValue?> value, List<String?> error) {
		DirectiveJson reader = DirectiveJson.ofCharSpanIntIntInt(json_a, json_o, json_n, maxDepth, line, column);
		value[0] = reader.readDocument();
		error[0] = reader._error;
		return value[0] != null;
	}

	MermaidValue? readDocument() {
		this.skipSpace();
		if (this._at == this._json_n) {
			return this.fail("a value");
		}
		MermaidValue? value = this.readValue(0);
		if (value == null) {
			return null;
		}
		this.skipSpace();
		return (this._at < this._json_n) ? this.fail("the end after the value") : value!;
	}

	MermaidValue? readValue(int depth) {
		int t20231_s = DirectiveJson.quote(this.json_a[this._json_o + this._at]);
		if (t20231_s == 123) {
			this.enter(depth + 1);
			return this.readObject(depth + 1);
		} else if (t20231_s == 91) {
			this.enter(depth + 1);
			return this.readArray(depth + 1);
		} else if (t20231_s == 34) {
			String? text = this.readString();
			return (text == null) ? null : MermaidValue.fromString(text!);
		} else if (t20231_s == 116) {
			return this.readLiteral("true") ? MermaidValue.true_ : null;
		} else if (t20231_s == 102) {
			return this.readLiteral("false") ? MermaidValue.false_ : null;
		} else if (t20231_s == 110) {
			return this.readLiteral("null") ? MermaidValue.null_ : null;
		} else if ((t20231_s == 45) || ((t20231_s >= 48) && (t20231_s <= 57))) {
			return this.readNumber();
		} else {
			return this.fail("a value");
		}
	}

	MermaidValue? readObject(int depth) {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		this._at++;
		this.skipSpace();
		if ((this._at < this._json_n) && (this.json_a[this._json_o + this._at] == 125)) {
			this._at++;
			return MermaidValue.fromEntries(entries);
		}
		while (true) {
			if ((this._at == this._json_n) || (DirectiveJson.quote(this.json_a[this._json_o + this._at]) != 34)) {
				return this.fail("'\"' to start a property name");
			}
			String? key = this.readString();
			if (key == null) {
				return null;
			}
			this.skipSpace();
			if ((this._at == this._json_n) || (this.json_a[this._json_o + this._at] != 58)) {
				return this.fail("':' after a property name");
			}
			this._at++;
			this.skipSpace();
			if (this._at == this._json_n) {
				return this.fail("a value");
			}
			MermaidValue? entry = this.readValue(depth);
			if (entry == null) {
				return null;
			}
			entries[key!] = entry!;
			this.skipSpace();
			if ((this._at < this._json_n) && (this.json_a[this._json_o + this._at] == 125)) {
				this._at++;
				return MermaidValue.fromEntries(entries);
			}
			if ((this._at == this._json_n) || (this.json_a[this._json_o + this._at] != 44)) {
				return this.fail("',' or '}' after a property's value");
			}
			this._at++;
			this.skipSpace();
		}
	}

	MermaidValue? readArray(int depth) {
		List<MermaidValue> items = <MermaidValue>[];
		this._at++;
		this.skipSpace();
		if ((this._at < this._json_n) && (this.json_a[this._json_o + this._at] == 93)) {
			this._at++;
			return MermaidValue.fromItems(items);
		}
		while (true) {
			if ((this._at == this._json_n) || (this.json_a[this._json_o + this._at] == 93)) {
				return this.fail("a value");
			}
			MermaidValue? item = this.readValue(depth);
			if (item == null) {
				return null;
			}
			items.add(item!);
			this.skipSpace();
			if ((this._at < this._json_n) && (this.json_a[this._json_o + this._at] == 93)) {
				this._at++;
				return MermaidValue.fromItems(items);
			}
			if ((this._at == this._json_n) || (this.json_a[this._json_o + this._at] != 44)) {
				return this.fail("',' or ']' after an item");
			}
			this._at++;
			this.skipSpace();
		}
	}

	String? readString() {
		int start = this._at + 1;
		for (int i = start; i < this._json_n; i++) {
			int c = this.json_a[this._json_o + i];
			if ((c == 34) || (c == 39)) {
				this._at = i + 1;
				return String.fromCharCodes(this.json_a, this._json_o + start, (this._json_o + start) + (i - start));
			}
			if ((c == 92) || ((c >= 55296) && (c <= 57343))) {
				return this.readEscapedString(start, i);
			}
			if (c < 32) {
				return this.controlCharacter(i);
			}
		}
		return this.unclosed();
	}

	String? readEscapedString(int start, int from) {
		StringBuffer text = StringBuffer();
		for (int j = start; j < from; j++) {
			(text..writeCharCode(this.json_a[this._json_o + j]));
		}
		int i = from;
		while (i < this._json_n) {
			int c = this.json_a[this._json_o + i];
			if ((c == 34) || (c == 39)) {
				this._at = i + 1;
				return text.toString();
			}
			if (c < 32) {
				return this.controlCharacter(i);
			}
			int t20232_p = 0;
			if ((((c >= 55296) && (c <= 56319)) && ((i + 1) < this._json_n)) && (((t20232_p = this.json_a[this._json_o + (i + 1)]) >= 56320) && (t20232_p <= 57343))) {
				((text..writeCharCode(c))..writeCharCode(this.json_a[this._json_o + (i + 1)]));
				i += 2;
				continue;
			}
			if ((c >= 55296) && (c <= 57343)) {
				(text..writeCharCode(65533));
				i++;
				continue;
			}
			if (c != 92) {
				(text..writeCharCode(c));
				i++;
				continue;
			}
			if ((i + 1) == this._json_n) {
				break;
			}
			int escape = DirectiveJson.quote(this.json_a[this._json_o + (i + 1)]);
			if (escape == 117) {
				int unit = this.hex(i + 2);
				if (unit < 0) {
					return this.failString("The escape at character ${i + 1} is not '\\u' and four hexadecimal digits.");
				}
				if ((unit >= 56320) && (unit <= 57343)) {
					return this.failString("The escape at character ${i + 1} is a low surrogate without a high surrogate before it.");
				}
				if ((unit >= 55296) && (unit <= 56319)) {
					int low = ((((i + 7) < this._json_n) && (this.json_a[this._json_o + (i + 6)] == 92)) && (this.json_a[this._json_o + (i + 7)] == 117)) ? this.hex(i + 8) : (-1);
					if ((low < 56320) || (low > 57343)) {
						return this.failString("The escape at character ${i + 1} is a high surrogate without a low surrogate escaped after it.");
					}
					((text..writeCharCode(unit & 0xFFFF))..writeCharCode(low & 0xFFFF));
					i += 12;
					continue;
				}
				(text..writeCharCode(unit & 0xFFFF));
				i += 6;
				continue;
			}
			int unescaped = (((escape == 34) || (escape == 92)) || (escape == 47)) ? escape : ((escape == 98) ? 8 : ((escape == 102) ? 12 : ((escape == 110) ? 10 : ((escape == 114) ? 13 : ((escape == 116) ? 9 : 0)))));
			if (unescaped == 0) {
				return this.failString("'\\${String.fromCharCode(this.json_a[this._json_o + (i + 1)])}' at character ${i + 1} is not an escape of JSON.");
			}
			(text..writeCharCode(unescaped));
			i += 2;
		}
		return this.unclosed();
	}

	int hex(int at) {
		if ((at + 4) > this._json_n) {
			return -1;
		}
		int unit = 0;
		for (int i = at; i < (at + 4); i++) {
			int c = this.json_a[this._json_o + i];
			int digit = ((c >= 48) && (c <= 57)) ? (c - 48) : (((c >= 97) && (c <= 102)) ? ((c - 97) + 10) : (((c >= 65) && (c <= 70)) ? ((c - 65) + 10) : (-1)));
			if (digit < 0) {
				return -1;
			}
			unit = (unit * 16) + digit;
		}
		return unit;
	}

	bool readLiteral(String literal) {
		if (!CharSpan.startsWithCharSpanCharSpan(this.json_a, this._json_o + this._at, this._json_n - this._at, chars(literal), 0, literal.length)) {
			this._error = "Expected '${literal}' at character ${this._at + 1}.";
			return false;
		}
		this._at += literal.length;
		return true;
	}

	MermaidValue? readNumber() {
		int start = this._at;
		int i = this._at;
		if (this.json_a[this._json_o + i] == 45) {
			i++;
		}
		bool valid = (i < this._json_n) && CharIsAscii.isAsciiDigit(this.json_a[this._json_o + i]);
		if (valid && (this.json_a[this._json_o + i] == 48)) {
			i++;
		} else {
			i = this.digits(i);
		}
		if ((valid && (i < this._json_n)) && (this.json_a[this._json_o + i] == 46)) {
			int fraction = this.digits(i + 1);
			valid = fraction > (i + 1);
			i = fraction;
		}
		int t20233_p = 0;
		if ((valid && (i < this._json_n)) && (((t20233_p = this.json_a[this._json_o + i]) == 101) || (t20233_p == 69))) {
			i++;
			int t20234_p = 0;
			if ((i < this._json_n) && (((t20234_p = this.json_a[this._json_o + i]) == 43) || (t20234_p == 45))) {
				i++;
			}
			int exponent = this.digits(i);
			valid = exponent > i;
			i = exponent;
		}
		if (!valid) {
			this._error = "The number at character ${start + 1} is not one of JSON.";
			return null;
		}
		this._at = i;
		return MermaidValue.fromNumber(doubleParseSpan(this.json_a, this._json_o + start, i - start, 167));
	}

	int digits(int at) {
		while ((at < this._json_n) && CharIsAscii.isAsciiDigit(this.json_a[this._json_o + at])) {
			at++;
		}
		return at;
	}

	void skipSpace() {
		int t20235_p;
		while ((this._at < this._json_n) && (((((t20235_p = this.json_a[this._json_o + this._at]) == 32) || (t20235_p == 9)) || (t20235_p == 10)) || (t20235_p == 13))) {
			this._at++;
		}
	}

	static int quote(int c) {
		return (c == 39) ? 34 : c;
	}

	void enter(int depth) {
		if (depth > this._maxDepth) {
			throw MermaidResourceLimitException("MaxRecursionDepth", depth, this._maxDepth, this._line, this._column);
		}
	}

	MermaidValue? fail(String expected) {
		this._error = (this._at == this._json_n) ? "Expected ${expected}, but the arguments end." : "Expected ${expected} at character ${this._at + 1}, not '${String.fromCharCode(this.json_a[this._json_o + this._at])}'.";
		return null;
	}

	String? failString(String error) {
		this._error = error;
		return null;
	}

	String? controlCharacter(int at) {
		return this.failString("The string has the control character ${String.fromCharCode(this.json_a[this._json_o + at])} at character ${at + 1}, which JSON escapes.");
	}

	String? unclosed() {
		return this.failString("The string at character ${this._at + 1} has no closing quote.");
	}
}
