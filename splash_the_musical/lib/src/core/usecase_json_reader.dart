// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseJsonReader {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	ResourceGuard _guard = ResourceGuard();
	bool _build = false;
	int _depth = 0;
	int at = 0;

	UsecaseJsonReader.ofCharSpanResourceGuardBool(Uint16List text_a, int text_o, int text_n, ResourceGuard guard, bool build) {
		int t16602_o = text_o;
		int t16603_n = text_n;
		this.text_a = text_a;
		this._text_o = t16602_o;
		this._text_n = t16603_n;
		this._guard = guard.copy();
		this._build = build;
	}

	UsecaseJsonReader();

	UsecaseJsonReader._copy(UsecaseJsonReader other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._guard = other._guard.copy();
		this._build = other._build;
		this._depth = other._depth;
		this.at = other.at;
	}

	UsecaseJsonReader copy() {
		return UsecaseJsonReader._copy(this);
	}

	bool readDocument(List<Object?> value) {
		this.skipSpace();
		if (!this.readValue(value)) {
			return false;
		}
		this.skipSpace();
		return this.at == this._text_n;
	}

	bool readValue(List<Object?> value) {
		value[0] = null;
		this.skipSpace();
		if (this.at >= this._text_n) {
			return false;
		}
		int t16604_s = this.text_a[this._text_o + this.at];
		if ((t16604_s == 123) || (t16604_s == 91)) {
			{
				this._depth++;
				SourceCursor cursor = SourceCursor.ofCharSpan(this.text_a, this._text_o, this._text_n);
				cursor.advance(this.at);
				this._guard.depth(this._depth, cursor);
				bool ok = (this.text_a[this._text_o + this.at] == 123) ? this.readObject(value) : this.readArray(value);
				this._depth--;
				return ok;
			}
		} else if (t16604_s == 34) {
			{
				List<String?> text = List<String?>.filled(1, null);
				bool ok = this.readString(text);
				value[0] = text[0];
				return ok;
			}
		} else if (t16604_s == 116) {
			value[0] = true;
			return this.literal("true");
		} else if (t16604_s == 102) {
			value[0] = false;
			return this.literal("false");
		} else if (t16604_s == 110) {
			return this.literal("null");
		} else if ((t16604_s == 45) || ((t16604_s >= 48) && (t16604_s <= 57))) {
			return this.readNumber(value);
		} else {
			return false;
		}
	}

	bool readObject(List<Object?> value) {
		this.at++;
		UsecaseJsonJsonObject? json = this._build ? (UsecaseJsonJsonObject()) : null;
		List<(String, Object?)>? members = (json == null) ? null : json!.members;
		value[0] = json;
		this.skipSpace();
		if ((this.at < this._text_n) && (this.text_a[this._text_o + this.at] == 125)) {
			this.at++;
			return true;
		}
		while (this.at < this._text_n) {
			List<String?> key = List<String?>.filled(1, null);
			if ((this.text_a[this._text_o + this.at] != 34) || (!this.readString(key))) {
				return false;
			}
			this.skipSpace();
			if ((this.at >= this._text_n) || (this.text_a[this._text_o + this.at] != 58)) {
				return false;
			}
			this.at++;
			List<Object?> member = List<Object?>.filled(1, null);
			if (!this.readValue(member)) {
				return false;
			}
			if (members != null) {
				members!.add((key[0]!, member[0]));
			}
			this.skipSpace();
			if ((this.at < this._text_n) && (this.text_a[this._text_o + this.at] == 125)) {
				this.at++;
				return true;
			}
			if ((this.at >= this._text_n) || (this.text_a[this._text_o + this.at] != 44)) {
				return false;
			}
			this.at++;
			this.skipSpace();
		}
		return false;
	}

	bool readArray(List<Object?> value) {
		this.at++;
		UsecaseJsonJsonArray? array = this._build ? (UsecaseJsonJsonArray()) : null;
		List<Object?>? items = (array == null) ? null : array!.items;
		value[0] = array;
		this.skipSpace();
		if ((this.at < this._text_n) && (this.text_a[this._text_o + this.at] == 93)) {
			this.at++;
			return true;
		}
		while (this.at < this._text_n) {
			List<Object?> item = List<Object?>.filled(1, null);
			if (!this.readValue(item)) {
				return false;
			}
			if (items != null) {
				items!.add(item[0]);
			}
			this.skipSpace();
			if ((this.at < this._text_n) && (this.text_a[this._text_o + this.at] == 93)) {
				this.at++;
				return true;
			}
			if ((this.at >= this._text_n) || (this.text_a[this._text_o + this.at] != 44)) {
				return false;
			}
			this.at++;
			this.skipSpace();
		}
		return false;
	}

	bool readString(List<String?> value) {
		value[0] = null;
		this.at++;
		StringBuffer? builder = this._build ? StringBuffer() : null;
		while (this.at < this._text_n) {
			int c = this.text_a[this._text_o + (this.at++)];
			if (c == 34) {
				value[0] = (builder == null) ? null : builder!.toString();
				return true;
			}
			if (c < 32) {
				this.at--;
				return false;
			}
			if (c != 92) {
				if (builder != null) {
					(builder!..writeCharCode(c));
				}
				continue;
			}
			if (this.at >= this._text_n) {
				return false;
			}
			int escape = this.text_a[this._text_o + (this.at++)];
			if (((escape == 34) || (escape == 92)) || (escape == 47)) {
				if (builder != null) {
					(builder!..writeCharCode(escape));
				}
			} else if (escape == 98) {
				if (builder != null) {
					(builder!..writeCharCode(8));
				}
			} else if (escape == 102) {
				if (builder != null) {
					(builder!..writeCharCode(12));
				}
			} else if (escape == 110) {
				if (builder != null) {
					(builder!..writeCharCode(10));
				}
			} else if (escape == 114) {
				if (builder != null) {
					(builder!..writeCharCode(13));
				}
			} else if (escape == 116) {
				if (builder != null) {
					(builder!..writeCharCode(9));
				}
			} else if (escape == 117) {
				if (((this.at + 4) > this._text_n) || SearchValues.containsAnyExcept(this.text_a, this._text_o + this.at, 4, UsecaseJson.HexDigits)) {
					return false;
				}
				if (builder != null) {
					(builder!..writeCharCode(IntParse.parseUShortCharSpanInt(this.text_a, this._text_o + this.at, 4, 512) & 0xFFFF));
				}
				this.at += 4;
			} else {
				this.at--;
				return false;
			}
		}
		return false;
	}

	bool literal(String literal) {
		if (!CharSpan.startsWithCharSpanCharSpan(this.text_a, this._text_o + this.at, this._text_n - this.at, chars(literal), 0, literal.length)) {
			return false;
		}
		this.at += literal.length;
		return true;
	}

	bool readNumber(List<Object?> value) {
		value[0] = null;
		int start = this.at;
		if (this.text_a[this._text_o + this.at] == 45) {
			this.at++;
		}
		if ((this.at < this._text_n) && (this.text_a[this._text_o + this.at] == 48)) {
			this.at++;
		} else {
			int t16605_p = 0;
			if ((this.at < this._text_n) && (((t16605_p = this.text_a[this._text_o + this.at]) >= 49) && (t16605_p <= 57))) {
				this.digits();
			} else {
				return false;
			}
		}
		if ((this.at < this._text_n) && (this.text_a[this._text_o + this.at] == 46)) {
			this.at++;
			if (!this.digits()) {
				return false;
			}
		}
		int t16606_p = 0;
		if ((this.at < this._text_n) && (((t16606_p = this.text_a[this._text_o + this.at]) == 101) || (t16606_p == 69))) {
			this.at++;
			int t16607_p = 0;
			if ((this.at < this._text_n) && (((t16607_p = this.text_a[this._text_o + this.at]) == 43) || (t16607_p == 45))) {
				this.at++;
			}
			if (!this.digits()) {
				return false;
			}
		}
		if (this._build) {
			value[0] = doubleParseSpan(this.text_a, this._text_o + start, this.at - start, 167);
		}
		return true;
	}

	bool digits() {
		int start = this.at;
		while ((this.at < this._text_n) && CharIsAscii.isAsciiDigit(this.text_a[this._text_o + this.at])) {
			this.at++;
		}
		return this.at > start;
	}

	void skipSpace() {
		int t16608_p;
		while ((this.at < this._text_n) && (((((t16608_p = this.text_a[this._text_o + this.at]) == 32) || (t16608_p == 9)) || (t16608_p == 10)) || (t16608_p == 13))) {
			this.at++;
		}
	}
}
