// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JsonReader {
	static final SearchValues HexDigits = SearchValues(chars("0123456789ABCDEFabcdef"), 0, 22);
	static final SearchValues StringStops = SearchValues(chars("\"\\\u0000\u0001\u0002\u0003\u0004\u0005\u0006\u0007\u0008\t\n\u000b\u000c\r\u000e\u000f\u0010\u0011\u0012\u0013\u0014\u0015\u0016\u0017\u0018\u0019\u001a\u001b\u001c\u001d\u001e\u001f"), 0, 34);
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	int _maxDepth = 0;
	Checkpoint _checkpoint = Checkpoint();
	int _firstLine = 0;
	int _firstColumn = 0;
	List<JsonProblem>? _problems = null;
	bool _build = false;
	int _at = 0;
	int _line = 0;
	int _lineStart = 0;
	int _depth = 0;
	JsonProblem _error = JsonProblem();

	JsonReader.ofCharSpanResourceGuardIntIntListBool(Uint16List text_a, int text_o, int text_n, ResourceGuard guard, int firstLine, int firstColumn, List<JsonProblem>? problems, bool build) {
		int t21113_o = text_o;
		int t21114_n = text_n;
		this.text_a = text_a;
		this._text_o = t21113_o;
		this._text_n = t21114_n;
		this._maxDepth = guard.limits.maxRecursionDepth;
		this._checkpoint = guard.checkpoint;
		this._firstLine = firstLine;
		this._firstColumn = firstColumn;
		this._problems = problems;
		this._build = build;
		this._line = 1;
	}

	JsonReader();

	JsonReader._copy(JsonReader other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._maxDepth = other._maxDepth;
		this._checkpoint = other._checkpoint;
		this._firstLine = other._firstLine;
		this._firstColumn = other._firstColumn;
		this._problems = other._problems;
		this._build = other._build;
		this._at = other._at;
		this._line = other._line;
		this._lineStart = other._lineStart;
		this._depth = other._depth;
		this._error = other._error;
	}

	JsonReader copy() {
		return JsonReader._copy(this);
	}

	static JsonNode? readCharSpanListResourceLimitsCheckpointIntInt(Uint16List source_a, int source_o, int source_n, List<JsonProblem> problems, ResourceLimits? limits, Checkpoint checkpoint, int firstLine, int firstColumn) {
		ResourceGuard guard = ResourceGuard.startCharSpanResourceLimitsCheckpoint(source_a, source_o, source_n, limits ?? ResourceLimits.default_, checkpoint);
		return JsonReader.readCharSpanListResourceGuardIntInt(source_a, source_o, source_n, problems, guard, firstLine, firstColumn);
	}

	static JsonNode? readCharSpanListResourceGuardIntInt(Uint16List source_a, int source_o, int source_n, List<JsonProblem> problems, ResourceGuard guard, int firstLine, int firstColumn) {
		JsonReader reader = JsonReader.ofCharSpanResourceGuardIntIntListBool(source_a, source_o, source_n, guard, firstLine, firstColumn, problems, true);
		List<JsonNode?> root = List<JsonNode?>.filled(1, null);
		if (reader.readDocument(root)) {
			return root[0];
		}
		problems.add(reader._error);
		return null;
	}

	static bool validate(Uint16List source_a, int source_o, int source_n, ResourceGuard guard, List<JsonProblem?> problem) {
		JsonReader reader = JsonReader.ofCharSpanResourceGuardIntIntListBool(source_a, source_o, source_n, guard, 1, 1, null, false);
		bool ok = reader.readDocument(List<JsonNode?>.filled(1, null));
		problem[0] = reader._error;
		return ok;
	}

	int get line {
		return (this._firstLine + this._line) - 1;
	}

	int get column {
		return (this._at - this._lineStart) + ((this._line == 1) ? this._firstColumn : 1);
	}

	bool readDocument(List<JsonNode?> root) {
		if (!this.readValue(root)) {
			return false;
		}
		this.skipSpace();
		return (this._at == this._text_n) || this.fail("Unexpected text after the value.");
	}

	bool readValue(List<JsonNode?> node) {
		node[0] = null;
		this.skipSpace();
		if (this._at >= this._text_n) {
			return this.fail("Expected a value, but the text ends.");
		}
		int start = this._at;
		int line = this.line;
		int column = this.column;
		int t21115_s = this.text_a[this._text_o + this._at];
		if ((t21115_s == 123) || (t21115_s == 91)) {
			{
				this._depth++;
				if (this._depth > this._maxDepth) {
					throw MermaidResourceLimitException("MaxRecursionDepth", this._depth, this._maxDepth, line, column);
				}
				bool ok = (this.text_a[this._text_o + this._at] == 123) ? this.readObject(start, line, column, node) : this.readArray(start, line, column, node);
				this._depth--;
				return ok;
			}
		} else if (t21115_s == 34) {
			{
				List<String?> text = List<String?>.filled(1, null);
				if (!this.readString(text)) {
					return false;
				}
				node[0] = this._build ? JsonNode.newString(text[0]!, line, column, start, this._at - start) : null;
				return true;
			}
		} else if (t21115_s == 116) {
			node[0] = this._build ? JsonNode.newBoolean(true, line, column, start) : null;
			return this.literal("true");
		} else if (t21115_s == 102) {
			node[0] = this._build ? JsonNode.newBoolean(false, line, column, start) : null;
			return this.literal("false");
		} else if (t21115_s == 110) {
			node[0] = this._build ? JsonNode.newNull(line, column, start) : null;
			return this.literal("null");
		} else if ((t21115_s == 45) || ((t21115_s >= 48) && (t21115_s <= 57))) {
			return this.readNumber(line, column, node);
		} else {
			return this.fail("Expected a value.");
		}
	}

	bool readObject(int start, int line, int column, List<JsonNode?> node) {
		node[0] = null;
		this._at++;
		List<JsonMember>? members = this._build ? (<JsonMember>[]) : null;
		Set<String>? keys = null;
		this.skipSpace();
		if ((this._at < this._text_n) && (this.text_a[this._text_o + this._at] == 125)) {
			this._at++;
			node[0] = (members == null) ? null : JsonNode.newObject(members!, line, column, start, this._at - start);
			return true;
		}
		while (this._at < this._text_n) {
			int keyOffset = this._at;
			int keyLine = this.line;
			int keyColumn = this.column;
			this._checkpoint.check(keyLine, keyColumn);
			if (this.text_a[this._text_o + this._at] != 34) {
				return this.fail("Expected a string key.");
			}
			List<String?> key = List<String?>.filled(1, null);
			if (!this.readString(key)) {
				return false;
			}
			this.skipSpace();
			if ((this._at >= this._text_n) || (this.text_a[this._text_o + this._at] != 58)) {
				return this.fail("Expected ':' after the key.");
			}
			this._at++;
			List<JsonNode?> value = List<JsonNode?>.filled(1, null);
			if (!this.readValue(value)) {
				return false;
			}
			if (members != null) {
				keys = this.add(members!, keys, JsonMember.ofStringIntIntIntJsonNode(key[0]!, keyOffset, keyLine, keyColumn, value[0]!));
			}
			this.skipSpace();
			if ((this._at < this._text_n) && (this.text_a[this._text_o + this._at] == 125)) {
				this._at++;
				node[0] = (members == null) ? null : JsonNode.newObject(members!, line, column, start, this._at - start);
				return true;
			}
			if ((this._at >= this._text_n) || (this.text_a[this._text_o + this._at] != 44)) {
				return this.fail("Expected ',' or '}'.");
			}
			this._at++;
			this.skipSpace();
		}
		return this.fail("The object is not closed.");
	}

	Set<String>? add(List<JsonMember> members, Set<String>? keys, JsonMember member) {
		bool repeats = false;
		if (keys != null) {
			repeats = !keys!.add(member.key);
		} else {
			for (int i = 0; (i < members.length) && (!repeats); i++) {
				repeats = members[i].key == member.key;
			}
		}
		if (repeats) {
			int first = 0;
			while (members[first].key != member.key) {
				first++;
			}
			String message = "The key \"${member.key}\" repeats the key at line ${members[first].line}, column ${members[first].column}.";
			if (this._problems != null) {
				this._problems!.add(JsonProblem.ofJsonProblemKindStringIntIntInt(1, message, member.offset, member.line, member.column));
			}
		}
		members.add(member);
		if ((keys == null) && (members.length == 8)) {
			keys = <String>{};
			List<JsonMember> t21116_l = members;
			int t21117_n = t21116_l.length;
			for (int t21118_i = 0; t21118_i < t21117_n; t21118_i++) {
				JsonMember each = t21116_l[t21118_i];
				{
					keys!.add(each.key);
				}
			}
		}
		return keys;
	}

	bool readArray(int start, int line, int column, List<JsonNode?> node) {
		node[0] = null;
		this._at++;
		List<JsonNode>? items = this._build ? (<JsonNode>[]) : null;
		this.skipSpace();
		if ((this._at < this._text_n) && (this.text_a[this._text_o + this._at] == 93)) {
			this._at++;
			node[0] = (items == null) ? null : JsonNode.newArray(items!, line, column, start, this._at - start);
			return true;
		}
		while (this._at < this._text_n) {
			this._checkpoint.check(this.line, this.column);
			List<JsonNode?> item = List<JsonNode?>.filled(1, null);
			if (!this.readValue(item)) {
				return false;
			}
			if (items != null) {
				items!.add(item[0]!);
			}
			this.skipSpace();
			if ((this._at < this._text_n) && (this.text_a[this._text_o + this._at] == 93)) {
				this._at++;
				node[0] = (items == null) ? null : JsonNode.newArray(items!, line, column, start, this._at - start);
				return true;
			}
			if ((this._at >= this._text_n) || (this.text_a[this._text_o + this._at] != 44)) {
				return this.fail("Expected ',' or ']'.");
			}
			this._at++;
			this.skipSpace();
		}
		return this.fail("The array is not closed.");
	}

	bool readString(List<String?> value) {
		value[0] = null;
		this._at++;
		StringBuffer? builder = null;
		int runStart = this._at;
		while (this._at < this._text_n) {
			int run = SearchValues.indexOfAny(this.text_a, this._text_o + this._at, this._text_n - this._at, JsonReader.StringStops);
			if (run < 0) {
				this._at = this._text_n;
				break;
			}
			this._at += run;
			int c = this.text_a[this._text_o + this._at];
			if (c == 34) {
				if (this._build) {
					value[0] = (builder == null) ? (String.fromCharCodes(this.text_a, this._text_o + runStart, (this._text_o + runStart) + (this._at - runStart))) : ((builder!..write((String.fromCharCodes(this.text_a, this._text_o + runStart, (this._text_o + runStart) + (this._at - runStart))) ?? ""))).toString();
				}
				this._at++;
				return true;
			}
			if (c < 32) {
				return this.fail("A control character in a string must be escaped.");
			}
			if (this._build) {
				builder = builder ?? StringBuffer();
				(builder!..write((String.fromCharCodes(this.text_a, this._text_o + runStart, (this._text_o + runStart) + (this._at - runStart))) ?? ""));
			}
			this._at++;
			if (this._at >= this._text_n) {
				return this.fail("The string is not closed.");
			}
			int escape = this.text_a[this._text_o + this._at];
			int unescaped;
			if (((escape == 34) || (escape == 92)) || (escape == 47)) {
				unescaped = escape;
			} else if (escape == 98) {
				unescaped = 8;
			} else if (escape == 102) {
				unescaped = 12;
			} else if (escape == 110) {
				unescaped = 10;
			} else if (escape == 114) {
				unescaped = 13;
			} else if (escape == 116) {
				unescaped = 9;
			} else if (escape == 117) {
				this._at++;
				if (((this._at + 4) > this._text_n) || SearchValues.containsAnyExcept(this.text_a, this._text_o + this._at, 4, JsonReader.HexDigits)) {
					return this.fail("\\u must be followed by four hex digits.");
				}
				unescaped = IntParse.parseUShortCharSpanInt(this.text_a, this._text_o + this._at, 4, 512) & 0xFFFF;
				this._at += 3;
			} else {
				return this.fail("Invalid escape.");
			}
			if (builder != null) {
				(builder!..writeCharCode(unescaped));
			}
			this._at++;
			runStart = this._at;
		}
		return this.fail("The string is not closed.");
	}

	bool literal(String literal) {
		if (!CharSpan.startsWithCharSpanCharSpan(this.text_a, this._text_o + this._at, this._text_n - this._at, chars(literal), 0, literal.length)) {
			return this.fail("Expected a value.");
		}
		this._at += literal.length;
		return true;
	}

	bool readNumber(int line, int column, List<JsonNode?> node) {
		node[0] = null;
		int start = this._at;
		if (this.text_a[this._text_o + this._at] == 45) {
			this._at++;
		}
		if ((this._at < this._text_n) && (this.text_a[this._text_o + this._at] == 48)) {
			this._at++;
		} else if (!this.digits()) {
			return this.fail("Expected a digit.");
		}
		if ((this._at < this._text_n) && (this.text_a[this._text_o + this._at] == 46)) {
			this._at++;
			if (!this.digits()) {
				return this.fail("Expected a digit.");
			}
		}
		int t21119_p = 0;
		if ((this._at < this._text_n) && (((t21119_p = this.text_a[this._text_o + this._at]) == 101) || (t21119_p == 69))) {
			this._at++;
			int t21120_p = 0;
			if ((this._at < this._text_n) && (((t21120_p = this.text_a[this._text_o + this._at]) == 43) || (t21120_p == 45))) {
				this._at++;
			}
			if (!this.digits()) {
				return this.fail("Expected a digit.");
			}
		}
		if (this._build) {
			Uint16List text_a = this.text_a;
			int text_o = this._text_o + start;
			int text_n = this._at - start;
			node[0] = JsonNode.newNumber(doubleParseSpan(text_a, text_o, text_n, 167), String.fromCharCodes(text_a, text_o, text_o + text_n), line, column, start);
		}
		return true;
	}

	bool digits() {
		int start = this._at;
		while ((this._at < this._text_n) && CharIsAscii.isAsciiDigit(this.text_a[this._text_o + this._at])) {
			this._at++;
		}
		return this._at > start;
	}

	void skipSpace() {
		while (this._at < this._text_n) {
			int t21121_s = this.text_a[this._text_o + this._at];
			if ((t21121_s == 32) || (t21121_s == 9)) {
				this._at++;
			} else if (t21121_s == 10) {
				this.newLine(this._at + 1);
			} else if (t21121_s == 13) {
				this.newLine((((this._at + 1) < this._text_n) && (this.text_a[this._text_o + (this._at + 1)] == 10)) ? (this._at + 2) : (this._at + 1));
			} else {
				return;
			}
		}
	}

	void newLine(int next) {
		this._at = next;
		this._line++;
		this._lineStart = next;
	}

	bool fail(String message) {
		this._error = JsonProblem.ofJsonProblemKindStringIntIntInt(0, message, this._at, this.line, this.column);
		return false;
	}
}
