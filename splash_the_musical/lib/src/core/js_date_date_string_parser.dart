// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JsDateDateStringParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	int _at = 0;
	JsDateDateToken _next = JsDateDateToken();
	int _dayCount = 0;
	int _day0 = 0;
	int _day1 = 0;
	int _day2 = 0;
	int _namedMonth = 0;
	bool _isoDate = false;
	int _timeCount = 0;
	int _time0 = 0;
	int _time1 = 0;
	int _time2 = 0;
	int _time3 = 0;
	int _hourOffset = 0;
	int _tzSign = 0;
	int _tzHour = 0;
	int _tzMinute = 0;

	JsDateDateStringParser.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t18883_o = text_o;
		int t18884_n = text_n;
		this.text_a = text_a;
		this._text_o = t18883_o;
		this._text_n = t18884_n;
		this._namedMonth = -2147483648;
		this._hourOffset = -2147483648;
		this._tzSign = -2147483648;
		this._tzHour = -2147483648;
		this._tzMinute = -2147483648;
		this._next = JsDateDateToken();
		this._next = this.scan();
	}

	JsDateDateStringParser();

	JsDateDateStringParser._copy(JsDateDateStringParser other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._at = other._at;
		this._next = other._next;
		this._dayCount = other._dayCount;
		this._day0 = other._day0;
		this._day1 = other._day1;
		this._day2 = other._day2;
		this._namedMonth = other._namedMonth;
		this._isoDate = other._isoDate;
		this._timeCount = other._timeCount;
		this._time0 = other._time0;
		this._time1 = other._time1;
		this._time2 = other._time2;
		this._time3 = other._time3;
		this._hourOffset = other._hourOffset;
		this._tzSign = other._tzSign;
		this._tzHour = other._tzHour;
		this._tzMinute = other._tzMinute;
	}

	JsDateDateStringParser copy() {
		return JsDateDateStringParser._copy(this);
	}

	JsDateDateToken get peek {
		return this._next;
	}

	JsDateDateToken next() {
		JsDateDateToken token = this._next;
		this._next = this.scan();
		return token;
	}

	bool skipSymbol(int symbol) {
		if (this._next.isSymbol(symbol)) {
			this.next();
			return true;
		}
		return false;
	}

	JsDateDateToken scan() {
		int start = this._at;
		if (this._at >= this._text_n) {
			return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(0, 0, 0, 0, 0);
		}
		int c = this.text_a[this._text_o + this._at];
		if (CharIsAscii.isAsciiDigit(c)) {
			while ((this._at < this._text_n) && (this.text_a[this._text_o + this._at] == 48)) {
				this._at++;
			}
			int value = 0;
			int digits = 0;
			while ((this._at < this._text_n) && CharIsAscii.isAsciiDigit(this.text_a[this._text_o + this._at])) {
				if (digits < 9) {
					value = (value * 10) + (this.text_a[this._text_o + this._at] - 48);
				}
				digits++;
				this._at++;
			}
			return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(2, value, this._at - start, 0, 0);
		}
		if (((((c == 58) || (c == 45)) || (c == 43)) || (c == 46)) || (c == 41)) {
			this._at++;
			return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(3, 0, 0, c, 0);
		}
		if ((c >= 65) && (!PreambleParser.isSpace(c))) {
			int prefix_n = 3;
			int prefix_o = stack.allocU16(prefix_n);
			Uint16List prefix_a = stack.u16;
			final prefix_ma = prefix_a;
			final prefix_mo = prefix_o;
			try {
				int length = 0;
				while (((this._at < this._text_n) && (this.text_a[this._text_o + this._at] >= 65)) && (!PreambleParser.isSpace(this.text_a[this._text_o + this._at]))) {
					if (length < 3) {
						prefix_a[prefix_o + length] = (this.text_a[this._text_o + this._at] | 32) & 0xFFFF;
					}
					length++;
					this._at++;
				}
				(int, int) t18885_t = JsDateDateStringParser.keyword(prefix_a, prefix_o, prefix_n, length);
				int kind = t18885_t.$1;
				int value = t18885_t.$2;
				return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(5, value, length, 0, kind);
			} finally {
				stack.freeU16(prefix_ma, prefix_mo);
			}
		}
		if (PreambleParser.isSpace(c)) {
			while ((this._at < this._text_n) && PreambleParser.isSpace(this.text_a[this._text_o + this._at])) {
				this._at++;
			}
			return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(4, 0, this._at - start, 0, 0);
		}
		if (c == 40) {
			int depth = 0;
			do {
				if (this.text_a[this._text_o + this._at] == 41) {
					depth--;
				} else if (this.text_a[this._text_o + this._at] == 40) {
					depth++;
				}
				this._at++;
			} while ((depth > 0) && (this._at < this._text_n));
			return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(6, 0, 0, 0, 0);
		}
		this._at++;
		return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(6, 0, 0, 0, 0);
	}

	static (int, int) keyword(Uint16List prefix_a, int prefix_o, int prefix_n, int length) {
		int t18886_s = math.min(length, 3);
		Uint16List word_a = prefix_a;
		int word_o = prefix_o;
		int word_n = t18886_s;
		if (length >= 3) {
			int month = CharSpan.isText(word_a, word_o, word_n, "jan") ? 1 : (CharSpan.isText(word_a, word_o, word_n, "feb") ? 2 : (CharSpan.isText(word_a, word_o, word_n, "mar") ? 3 : (CharSpan.isText(word_a, word_o, word_n, "apr") ? 4 : (CharSpan.isText(word_a, word_o, word_n, "may") ? 5 : (CharSpan.isText(word_a, word_o, word_n, "jun") ? 6 : (CharSpan.isText(word_a, word_o, word_n, "jul") ? 7 : (CharSpan.isText(word_a, word_o, word_n, "aug") ? 8 : (CharSpan.isText(word_a, word_o, word_n, "sep") ? 9 : (CharSpan.isText(word_a, word_o, word_n, "oct") ? 10 : (CharSpan.isText(word_a, word_o, word_n, "nov") ? 11 : (CharSpan.isText(word_a, word_o, word_n, "dec") ? 12 : 0)))))))))));
			if (month > 0) {
				return (1, month);
			}
		}
		if (length > 3) {
			return (0, 0);
		}
		return CharSpan.isText(word_a, word_o, word_n, "am") ? (2, 0) : (CharSpan.isText(word_a, word_o, word_n, "pm") ? (2, 12) : ((((CharSpan.isText(word_a, word_o, word_n, "ut") || CharSpan.isText(word_a, word_o, word_n, "utc")) || CharSpan.isText(word_a, word_o, word_n, "z")) || CharSpan.isText(word_a, word_o, word_n, "gmt")) ? (3, 0) : (CharSpan.isText(word_a, word_o, word_n, "cdt") ? (3, -5) : (CharSpan.isText(word_a, word_o, word_n, "cst") ? (3, -6) : (CharSpan.isText(word_a, word_o, word_n, "edt") ? (3, -4) : (CharSpan.isText(word_a, word_o, word_n, "est") ? (3, -5) : (CharSpan.isText(word_a, word_o, word_n, "mdt") ? (3, -6) : (CharSpan.isText(word_a, word_o, word_n, "mst") ? (3, -7) : (CharSpan.isText(word_a, word_o, word_n, "pdt") ? (3, -7) : (CharSpan.isText(word_a, word_o, word_n, "pst") ? (3, -8) : (CharSpan.isText(word_a, word_o, word_n, "t") ? (4, 0) : (0, 0))))))))))));
	}

	double parse() {
		JsDateDateToken token = this.parseEs5DateTime();
		if (token.kind == 1) {
			return double.nan;
		}
		bool hasReadNumber = this._dayCount > 0;
		for (; !token.isEndOfInput; token = this.next()) {
			if (token.isNumber) {
				hasReadNumber = true;
				int n = token.value;
				if (this.skipSymbol(58)) {
					if (this.skipSymbol(58)) {
						if (this._timeCount > 0) {
							return double.nan;
						}
						this.addTime(n);
						this.addTime(0);
					} else {
						if (!this.addTime(n)) {
							return double.nan;
						}
						if (this.peek.isSymbol(46)) {
							this.next();
						}
					}
				} else if (this.skipSymbol(46) && this.timeIsExpecting(n)) {
					this.addTime(n);
					if (!this.peek.isNumber) {
						return double.nan;
					}
					int ms = JsDateDateStringParser.readMilliseconds(this.next());
					if (ms < 0) {
						return double.nan;
					}
					this.addFinalTime(ms);
				} else if (this.timeZoneIsExpecting(n)) {
					this._tzMinute = n;
				} else if (this.timeIsExpecting(n)) {
					this.addFinalTime(n);
					JsDateDateToken peek = this.peek;
					if ((((!peek.isEndOfInput) && (peek.kind != 4)) && (!peek.isKeywordZ)) && (!peek.isAsciiSign)) {
						return double.nan;
					}
				} else {
					if (!this.addDay(n)) {
						return double.nan;
					}
					this.skipSymbol(45);
				}
			} else if (token.kind == 5) {
				if ((token.keyword == 2) && (this._timeCount > 0)) {
					this._hourOffset = token.value;
				} else if (token.keyword == 1) {
					this._namedMonth = token.value;
					this.skipSymbol(45);
				} else if ((token.keyword == 3) && hasReadNumber) {
					this.setTimeZone(token.value);
				} else {
					if (hasReadNumber || this.peek.isNumber) {
						return double.nan;
					}
				}
			} else if (token.isAsciiSign && (((this._tzHour == 0) && (this._tzMinute == 0)) || (this._timeCount > 0))) {
				this._tzSign = (token.symbol == 45) ? (-1) : 1;
				int n = 0;
				int length = 0;
				if (this.peek.isNumber) {
					JsDateDateToken number = this.next();
					length = number.length;
					n = number.value;
				}
				hasReadNumber = true;
				if (this.peek.isSymbol(58)) {
					this._tzHour = n;
					this._tzMinute = -2147483648;
				} else {
					int t18888_p;
					if (((t18888_p = length) == 1) || (t18888_p == 2)) {
						this._tzHour = n;
						this._tzMinute = 0;
					} else {
						int t18889_p;
						if (((t18889_p = length) == 3) || (t18889_p == 4)) {
							this._tzHour = n ~/ 100;
							this._tzMinute = n.remainder(100);
						} else {
							return double.nan;
						}
					}
				}
			} else if ((token.isAsciiSign || token.isSymbol(41)) && hasReadNumber) {
				return double.nan;
			}
		}
		Float64List year = Float64List(1);
		Float64List month = Float64List(1);
		Float64List day = Float64List(1);
		Float64List hour = Float64List(1);
		Float64List minute = Float64List(1);
		Float64List second = Float64List(1);
		Float64List millisecond = Float64List(1);
		Float64List offset = Float64List(1);
		if (((!this.writeDay(year, month, day)) || (!this.writeTime(hour, minute, second, millisecond))) || (!this.writeTimeZone(offset))) {
			return double.nan;
		}
		double date = JsDate.makeDate(JsDate.makeDay(year[0], month[0], day[0]), JsDate.makeTime(hour[0], minute[0], second[0], millisecond[0]));
		if (!offset[0].isNaN) {
			date -= offset[0] * 1000.0;
		}
		return JsDate.timeClip(date);
	}

	JsDateDateToken parseEs5DateTime() {
		if (this.peek.isAsciiSign) {
			JsDateDateToken sign = this.next();
			if (!this.peek.isFixedLengthNumber(6)) {
				return sign;
			}
			int year = this.next().value;
			if ((sign.symbol == 45) && (year == 0)) {
				return sign;
			}
			this.addDay((sign.symbol == 45) ? (-year) : year);
		} else if (this.peek.isFixedLengthNumber(4)) {
			this.addDay(this.next().value);
		} else {
			return this.next();
		}
		if (this.skipSymbol(45)) {
			if ((!this.peek.isFixedLengthNumber(2)) || (!JsDateDateStringParser.isMonth(this.peek.value))) {
				return this.next();
			}
			this.addDay(this.next().value);
			if (this.skipSymbol(45)) {
				if ((!this.peek.isFixedLengthNumber(2)) || (!JsDateDateStringParser.isDay(this.peek.value))) {
					return this.next();
				}
				this.addDay(this.next().value);
			}
		}
		if (!((this.peek.kind == 5) && (this.peek.keyword == 4))) {
			if (!this.peek.isEndOfInput) {
				return this.next();
			}
		} else {
			this.next();
			int t18890_p = 0;
			if ((!this.peek.isFixedLengthNumber(2)) || (((t18890_p = this.peek.value) < 0) || (t18890_p > 24))) {
				return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(1, 0, 0, 0, 0);
			}
			bool hourIs24 = this.peek.value == 24;
			this.addTime(this.next().value);
			if (!this.skipSymbol(58)) {
				return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(1, 0, 0, 0, 0);
			}
			if (((!this.peek.isFixedLengthNumber(2)) || (!JsDateDateStringParser.isMinute(this.peek.value))) || (hourIs24 && (this.peek.value > 0))) {
				return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(1, 0, 0, 0, 0);
			}
			this.addTime(this.next().value);
			if (this.skipSymbol(58)) {
				if (((!this.peek.isFixedLengthNumber(2)) || (!JsDateDateStringParser.isSecond(this.peek.value))) || (hourIs24 && (this.peek.value > 0))) {
					return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(1, 0, 0, 0, 0);
				}
				this.addTime(this.next().value);
				if (this.skipSymbol(46)) {
					if ((!this.peek.isNumber) || (hourIs24 && (this.peek.value > 0))) {
						return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(1, 0, 0, 0, 0);
					}
					this.addTime(JsDateDateStringParser.readMilliseconds(this.next()));
				}
			}
			if (this.peek.isKeywordZ) {
				this.next();
				this.setTimeZone(0);
			} else if (this.peek.isAsciiSign) {
				this._tzSign = (this.next().symbol == 43) ? 1 : (-1);
				if (this.peek.isFixedLengthNumber(4)) {
					int hourMinute = this.next().value;
					if ((!JsDateDateStringParser.isHour(hourMinute ~/ 100)) || (!JsDateDateStringParser.isMinute(hourMinute.remainder(100)))) {
						return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(1, 0, 0, 0, 0);
					}
					this._tzHour = hourMinute ~/ 100;
					this._tzMinute = hourMinute.remainder(100);
				} else {
					if ((!this.peek.isFixedLengthNumber(2)) || (!JsDateDateStringParser.isHour(this.peek.value))) {
						return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(1, 0, 0, 0, 0);
					}
					this._tzHour = this.next().value;
					if (!this.skipSymbol(58)) {
						return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(1, 0, 0, 0, 0);
					}
					if ((!this.peek.isFixedLengthNumber(2)) || (!JsDateDateStringParser.isMinute(this.peek.value))) {
						return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(1, 0, 0, 0, 0);
					}
					this._tzMinute = this.next().value;
				}
			}
			if (!this.peek.isEndOfInput) {
				return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(1, 0, 0, 0, 0);
			}
		}
		if ((this._tzSign == (-2147483648)) && (this._timeCount == 0)) {
			this.setTimeZone(0);
		}
		this._isoDate = true;
		return JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(0, 0, 0, 0, 0);
	}

	static int readMilliseconds(JsDateDateToken number) {
		int length = number.length;
		int value = number.value;
		if (length == 1) {
			return value * 100;
		}
		if (length == 2) {
			return value * 10;
		}
		if (length > 9) {
			length = 9;
		}
		while (length > 3) {
			value = value ~/ 10;
			length--;
		}
		return value;
	}

	bool addDay(int n) {
		int t18891_s = this._dayCount;
		if (t18891_s == 0) {
			this._day0 = n;
		} else if (t18891_s == 1) {
			this._day1 = n;
		} else if (t18891_s == 2) {
			this._day2 = n;
		} else {
			return false;
		}
		this._dayCount++;
		return true;
	}

	bool addTime(int n) {
		int t18892_s = this._timeCount;
		if (t18892_s == 0) {
			this._time0 = n;
		} else if (t18892_s == 1) {
			this._time1 = n;
		} else if (t18892_s == 2) {
			this._time2 = n;
		} else if (t18892_s == 3) {
			this._time3 = n;
		} else {
			return false;
		}
		this._timeCount++;
		return true;
	}

	bool addFinalTime(int n) {
		if (!this.addTime(n)) {
			return false;
		}
		while (this._timeCount < 4) {
			this.addTime(0);
		}
		return true;
	}

	bool timeIsExpecting(int n) {
		return (((this._timeCount == 1) && JsDateDateStringParser.isMinute(n)) || ((this._timeCount == 2) && JsDateDateStringParser.isSecond(n))) || ((this._timeCount == 3) && JsDateDateStringParser.isMillisecond(n));
	}

	bool timeZoneIsExpecting(int n) {
		return ((this._tzHour != (-2147483648)) && (this._tzMinute == (-2147483648))) && JsDateDateStringParser.isMinute(n);
	}

	void setTimeZone(int offsetInHours) {
		this._tzSign = (offsetInHours < 0) ? (-1) : 1;
		this._tzHour = offsetInHours * this._tzSign;
		this._tzMinute = 0;
	}

	bool writeDay(Float64List year, Float64List month, Float64List day) {
		year[0] = 0.0;
		month[0] = 0.0;
		day[0] = 0.0;
		if (this._dayCount < 1) {
			return false;
		}
		while (this._dayCount < 3) {
			this.addDay(1);
		}
		int y;
		int m;
		int d;
		if (this._namedMonth == (-2147483648)) {
			if (this._isoDate || (!JsDateDateStringParser.isDay(this._day0))) {
				int t18893_d = this._day0;
				int t18894_d = this._day1;
				int t18895_d = this._day2;
				y = t18893_d;
				m = t18894_d;
				d = t18895_d;
			} else {
				int t18896_d = this._day2;
				int t18897_d = this._day0;
				int t18898_d = this._day1;
				y = t18896_d;
				m = t18897_d;
				d = t18898_d;
			}
		} else {
			m = this._namedMonth;
			(int, int) t18899_t = JsDateDateStringParser.isDay(this._day0) ? (this._day1, this._day0) : (this._day0, this._day1);
			y = t18899_t.$1;
			d = t18899_t.$2;
		}
		if (!this._isoDate) {
			int t18900_p;
			if (((t18900_p = y) >= 0) && (t18900_p <= 49)) {
				y += 2000;
			} else {
				int t18901_p;
				if (((t18901_p = y) >= 50) && (t18901_p <= 99)) {
					y += 1900;
				}
			}
		}
		if ((!JsDateDateStringParser.isMonth(m)) || (!JsDateDateStringParser.isDay(d))) {
			return false;
		}
		year[0] = y.toDouble();
		month[0] = (m - 1).toDouble();
		day[0] = d.toDouble();
		return true;
	}

	bool writeTime(Float64List hour, Float64List minute, Float64List second, Float64List millisecond) {
		while (this._timeCount < 4) {
			this.addTime(0);
		}
		int h = this._time0;
		hour[0] = 0.0;
		minute[0] = this._time1.toDouble();
		second[0] = this._time2.toDouble();
		millisecond[0] = this._time3.toDouble();
		if (this._hourOffset != (-2147483648)) {
			int t18902_p;
			if (((t18902_p = h) < 0) || (t18902_p > 12)) {
				return false;
			}
			h = h.remainder(12);
			h += this._hourOffset;
		}
		if ((((!JsDateDateStringParser.isHour(h)) || (!JsDateDateStringParser.isMinute(this._time1))) || (!JsDateDateStringParser.isSecond(this._time2))) || (!JsDateDateStringParser.isMillisecond(this._time3))) {
			if ((((h != 24) || (this._time1 != 0)) || (this._time2 != 0)) || (this._time3 != 0)) {
				return false;
			}
		}
		hour[0] = h.toDouble();
		return true;
	}

	bool writeTimeZone(Float64List offset) {
		if (this._tzSign == (-2147483648)) {
			offset[0] = double.nan;
			return true;
		}
		int hour = (this._tzHour == (-2147483648)) ? 0 : this._tzHour;
		int minute = (this._tzMinute == (-2147483648)) ? 0 : this._tzMinute;
		int total = ((hour) * 3600) + ((minute) * 60);
		if (total > 1073741823) {
			offset[0] = 0.0;
			return false;
		}
		offset[0] = ((this._tzSign < 0) ? (-total) : total).toDouble();
		return true;
	}

	static bool isMonth(int n) {
		return (n >= 1) && (n <= 12);
	}

	static bool isDay(int n) {
		return (n >= 1) && (n <= 31);
	}

	static bool isHour(int n) {
		return (n >= 0) && (n <= 23);
	}

	static bool isMinute(int n) {
		return (n >= 0) && (n <= 59);
	}

	static bool isSecond(int n) {
		return (n >= 0) && (n <= 59);
	}

	static bool isMillisecond(int n) {
		return (n >= 0) && (n <= 999);
	}
}
