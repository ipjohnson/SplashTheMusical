// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TomlReader {
	static final SearchValues BareKeyChars = SearchValues(chars("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_-"), 0, 64);
	static final SearchValues BareValueChars = SearchValues(chars("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_+-.:"), 0, 67);
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;
	late List<MermaidDiagnostic> _diagnostics;
	int _maxDepth = 0;
	int _firstLine = 0;
	int _firstColumn = 0;
	Checkpoint _checkpoint = Checkpoint();
	int _position = 0;
	int _line = 0;
	int _lineStart = 0;

	TomlReader.ofCharSpanListIntIntIntCheckpoint(Uint16List source_a, int source_o, int source_n, List<MermaidDiagnostic> diagnostics, int maxDepth, int firstLine, int firstColumn, Checkpoint checkpoint) {
		int t21257_o = source_o;
		int t21258_n = source_n;
		this.source_a = source_a;
		this._source_o = t21257_o;
		this._source_n = t21258_n;
		this._diagnostics = diagnostics;
		this._maxDepth = maxDepth;
		this._firstLine = firstLine;
		this._firstColumn = firstColumn;
		this._checkpoint = checkpoint;
		this._line = 1;
	}

	TomlReader();

	TomlReader._copy(TomlReader other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
		this._diagnostics = other._diagnostics;
		this._maxDepth = other._maxDepth;
		this._firstLine = other._firstLine;
		this._firstColumn = other._firstColumn;
		this._checkpoint = other._checkpoint;
		this._position = other._position;
		this._line = other._line;
		this._lineStart = other._lineStart;
	}

	TomlReader copy() {
		return TomlReader._copy(this);
	}

	static TomlValue? read(Uint16List source_a, int source_o, int source_n, List<MermaidDiagnostic> diagnostics, ResourceLimits? limits, int firstLine, int firstColumn, Checkpoint checkpoint) {
		TomlReader reader = TomlReader.ofCharSpanListIntIntIntCheckpoint(source_a, source_o, source_n, diagnostics, (limits ?? ResourceLimits.default_).maxRecursionDepth, firstLine, firstColumn, checkpoint);
		return reader.readDocument();
	}

	bool get isAtEnd {
		return this._position >= this._source_n;
	}

	int get current {
		return this.peek(0);
	}

	bool get atNewline {
		int t21259_p = 0;
		return (this._position < this._source_n) && (((t21259_p = this.source_a[this._source_o + this._position]) == 13) || (t21259_p == 10));
	}

	int peek(int offset) {
		int index = this._position + offset;
		return ((index.toUnsigned(32)) < (this._source_n.toUnsigned(32))) ? this.source_a[this._source_o + index] : 0;
	}

	TomlValue? readDocument() {
		if (this.current == 65279) {
			this._position = 1;
			this._lineStart = 1;
		}
		TomlValue root = TomlValue.newTable(0, this._firstLine, this._firstColumn);
		TomlValue table = root;
		Int32List depth = Int32List(1);
		depth[0] = 0;
		while (true) {
			this.skipWhitespace();
			if (this.isAtEnd) {
				return root;
			}
			int c = this.current;
			if (c == 91) {
				this.checkEntry();
				TomlValue? header = this.readHeader(root, depth);
				if ((header == null) || (!this.endLine("Only a comment may follow a table header on its line."))) {
					return null;
				}
				table = header!;
				continue;
			}
			if (!(((c == 35) || (c == 13)) || (c == 10))) {
				this.checkEntry();
				if (!this.readKeyValue(table, depth[0])) {
					return null;
				}
			}
			if (!this.endLine("Only a comment may follow a value on its line.")) {
				return null;
			}
		}
	}

	TomlValue? readHeader(TomlValue root, Int32List depth) {
		(int, int) t21260_t = this.position();
		int line = t21260_t.$1;
		int column = t21260_t.$2;
		bool isArray = this.peek(1) == 91;
		this._position += isArray ? 2 : 1;
		this.skipWhitespace();
		int nameStart = this._position;
		TomlValue parent = root;
		depth[0] = 0;
		while (true) {
			(int, int) t21261_t = this.position();
			int keyLine = t21261_t.$1;
			int keyColumn = t21261_t.$2;
			int keyStart = this._position;
			String? key = this.readKey();
			if (key == null) {
				return null;
			}
			int keyLength = this._position - keyStart;
			int nameEnd = this._position;
			depth[0]++;
			this.enter(depth[0]);
			this.skipWhitespace();
			if (this.current == 46) {
				this._position++;
				this.skipWhitespace();
				TomlValue? next = this.headerParent(parent, key!, keyLine, keyColumn, keyLength, depth);
				if (next == null) {
					return null;
				}
				parent = next!;
				continue;
			}
			if ((this.current != 93) || (isArray && (this.peek(1) != 93))) {
				if (isArray && (this.current == 93)) {
					this._position++;
				}
				this.fail(isArray ? "Expected ']]' to close the header of the array of tables, but found ${this.describe()}." : "Expected ']' to close the table header, but found ${this.describe()}.", (this.atNewline || this.isAtEnd) ? 0 : 1);
				return null;
			}
			this._position += isArray ? 2 : 1;
			String name = String.fromCharCodes(this.source_a, this._source_o + nameStart, (this._source_o + nameStart) + (nameEnd - nameStart));
			return isArray ? this.addArrayTable(parent, key!, name, line, column, keyLine, keyColumn, keyLength, depth) : this.defineTable(parent, key!, name, line, column, keyLine, keyColumn, keyLength);
		}
	}

	TomlValue? headerParent(TomlValue parent, String key, int line, int column, int keyLength, Int32List depth) {
		TomlValue? existing = parent.getItem(key);
		if (existing == null) {
			TomlValue table = TomlValue.newTable(1, line, column);
			parent.tryAdd(key, table, line, column);
			return table;
		}
		if ((existing!.kind == 9) && (existing!.origin != 4)) {
			return existing!;
		}
		if ((existing!.kind == 8) && existing!.isArrayOfTables) {
			depth[0]++;
			this.enter(depth[0]);
			return existing!.items[existing!.items.length - 1];
		}
		String message = (existing!.kind == 9) ? "The inline table '${key}' on line ${existing!.keyLine} cannot be extended." : ((existing!.kind == 8) ? "The array '${key}' on line ${existing!.keyLine} is not an array of tables, so a header cannot add a table to it." : "The value of '${key}' on line ${existing!.keyLine} is not a table, so a header cannot add a table to it.");
		this.failAt(line, column, message, keyLength);
		return null;
	}

	TomlValue? defineTable(TomlValue parent, String key, String name, int line, int column, int keyLine, int keyColumn, int keyLength) {
		TomlValue? existing = parent.getItem(key);
		if (existing == null) {
			TomlValue table = TomlValue.newTable(2, line, column);
			parent.tryAdd(key, table, keyLine, keyColumn);
			return table;
		}
		if ((existing!.kind == 9) && (existing!.origin == 1)) {
			existing!.defineByHeader(line, column, keyLine, keyColumn);
			return existing!;
		}
		String message = ((existing!.kind == 9) && (existing!.origin == 2)) ? "The table '${name}' is already defined on line ${existing!.line}." : (((existing!.kind == 9) && (existing!.origin == 3)) ? "The table '${name}' was made by dotted keys on line ${existing!.keyLine}, so a header cannot define it again." : (existing!.isArrayOfTables ? "'${name}' is an array of tables from line ${existing!.keyLine}, so '[${name}]' cannot define it as a table." : "The key '${key}' is already defined on line ${existing!.keyLine}."));
		this.failAt(keyLine, keyColumn, message, keyLength);
		return null;
	}

	TomlValue? addArrayTable(TomlValue parent, String key, String name, int line, int column, int keyLine, int keyColumn, int keyLength, Int32List depth) {
		TomlValue? array = parent.getItem(key);
		if (array == null) {
			array = TomlValue.newArray(line, column);
			array!.isArrayOfTables = true;
			parent.tryAdd(key, array!, keyLine, keyColumn);
		} else if (!array!.isArrayOfTables) {
			String message = (array!.kind == 8) ? "The array '${name}' on line ${array!.keyLine} is not an array of tables, so '[[${name}]]' cannot add to it." : (((array!.kind == 9) && (array!.origin != 4)) ? "'${name}' is a table from line ${array!.keyLine}, so '[[${name}]]' cannot make it an array of tables." : "The key '${key}' is already defined on line ${array!.keyLine}.");
			this.failAt(keyLine, keyColumn, message, keyLength);
			return null;
		}
		depth[0]++;
		this.enter(depth[0]);
		TomlValue table = TomlValue.newTable(2, line, column);
		array!.add(table);
		return table;
	}

	bool readKeyValue(TomlValue table, int depth) {
		TomlValue target = table;
		int parts = 0;
		while (true) {
			(int, int) t21262_t = this.position();
			int line = t21262_t.$1;
			int column = t21262_t.$2;
			int keyStart = this._position;
			String? key = this.readKey();
			if (key == null) {
				return false;
			}
			int keyLength = this._position - keyStart;
			this.skipWhitespace();
			if (this.current == 46) {
				this._position++;
				this.skipWhitespace();
				parts++;
				this.enter(depth + parts);
				TomlValue? next = this.dottedTable(target, key!, line, column, keyLength);
				if (next == null) {
					return false;
				}
				target = next!;
				continue;
			}
			if (this.current != 61) {
				this.fail("Expected '=' after the key, but found ${this.describe()}.", (this.atNewline || this.isAtEnd) ? 0 : 1);
				return false;
			}
			this._position++;
			this.skipWhitespace();
			TomlValue? value = this.readValue(depth + parts);
			if (value == null) {
				return false;
			}
			if (!target.tryAdd(key!, value!, line, column)) {
				this.failAt(line, column, "The key '${key!}' is already defined on line ${target.getItem(key!)!.keyLine}.", keyLength);
				return false;
			}
			return true;
		}
	}

	TomlValue? dottedTable(TomlValue parent, String key, int line, int column, int keyLength) {
		TomlValue? existing = parent.getItem(key);
		if (existing == null) {
			TomlValue table = TomlValue.newTable(3, line, column);
			parent.tryAdd(key, table, line, column);
			return table;
		}
		if ((existing!.kind == 9) && (existing!.origin == 3)) {
			return existing!;
		}
		String message = (existing!.kind != 9) ? "The value of '${key}' on line ${existing!.keyLine} is not a table, so a dotted key cannot add to it." : ((existing!.origin == 4) ? "The inline table '${key}' on line ${existing!.keyLine} cannot be extended." : "The table '${key}' was made by a header on line ${existing!.keyLine}, so a dotted key cannot add to it.");
		this.failAt(line, column, message, keyLength);
		return null;
	}

	String? readKey() {
		int c = this.current;
		if ((c == 34) || (c == 39)) {
			if ((this.peek(1) == c) && (this.peek(2) == c)) {
				this.fail("A multi-line string cannot be a key.", 3);
				return null;
			}
			return (c == 34) ? this.readBasicString() : this.readLiteralString();
		}
		int length = SearchValues.indexOfAnyExcept(this.source_a, this._source_o + this._position, this._source_n - this._position, TomlReader.BareKeyChars);
		if (length < 0) {
			length = this._source_n - this._position;
		}
		if (length == 0) {
			this.fail("Expected a key, but found ${this.describe()}.", (this.atNewline || this.isAtEnd) ? 0 : 1);
			return null;
		}
		String key = String.fromCharCodes(this.source_a, this._source_o + this._position, (this._source_o + this._position) + length);
		this._position += length;
		return key;
	}

	TomlValue? readValue(int depth) {
		(int, int) t21263_t = this.position();
		int line = t21263_t.$1;
		int column = t21263_t.$2;
		String? text;
		int t21264_s = this.current;
		if (t21264_s == 34) {
			text = ((this.peek(1) == 34) && (this.peek(2) == 34)) ? this.readMultilineString(34) : this.readBasicString();
			return (text == null) ? null : TomlValue.fromString(text!, line, column);
		} else if (t21264_s == 39) {
			text = ((this.peek(1) == 39) && (this.peek(2) == 39)) ? this.readMultilineString(39) : this.readLiteralString();
			return (text == null) ? null : TomlValue.fromString(text!, line, column);
		} else if (t21264_s == 91) {
			return this.readArray(line, column, depth);
		} else if (t21264_s == 123) {
			return this.readInlineTable(line, column, depth);
		} else {
			return this.readBareValue(line, column);
		}
	}

	TomlValue? readArray(int line, int column, int depth) {
		this.enter(depth + 1);
		TomlValue array = TomlValue.newArray(line, column);
		this._position++;
		while (true) {
			if (!this.skipArraySpace()) {
				return null;
			}
			if (this.current == 93) {
				this._position++;
				return array;
			}
			if (this.isAtEnd) {
				this.failAt(line, column, "The array has no closing ']'.", 1);
				return null;
			}
			this.checkEntry();
			TomlValue? item = this.readValue(depth + 1);
			if (item == null) {
				return null;
			}
			array.add(item!);
			if (!this.skipArraySpace()) {
				return null;
			}
			if (this.current == 44) {
				this._position++;
				continue;
			}
			if (this.current == 93) {
				this._position++;
				return array;
			}
			if (this.isAtEnd) {
				this.failAt(line, column, "The array has no closing ']'.", 1);
				return null;
			}
			this.fail("Expected ',' or ']' after an item of the array, but found ${this.describe()}.", 1);
			return null;
		}
	}

	bool skipArraySpace() {
		while (true) {
			this.skipWhitespace();
			if (this.current == 35) {
				if (!this.skipComment()) {
					return false;
				}
			} else if (this.atNewline) {
				if (!this.skipNewline()) {
					return false;
				}
			} else {
				return true;
			}
		}
	}

	TomlValue? readInlineTable(int line, int column, int depth) {
		this.enter(depth + 1);
		TomlValue table = TomlValue.newTable(4, line, column);
		this._position++;
		this.skipWhitespace();
		if (this.current == 125) {
			this._position++;
			return table;
		}
		while (true) {
			if ((this.isAtEnd || this.atNewline) || (this.current == 35)) {
				this.failAt(line, column, "An inline table must close on the line where its last value ends.", 1);
				return null;
			}
			this.checkEntry();
			if (!this.readKeyValue(table, depth + 1)) {
				return null;
			}
			this.skipWhitespace();
			if (this.current == 44) {
				this._position++;
				this.skipWhitespace();
				if (this.current == 125) {
					this.fail("An inline table cannot have a trailing comma.", 1);
					return null;
				}
				continue;
			}
			if (this.current == 125) {
				this._position++;
				return table;
			}
			if ((this.isAtEnd || this.atNewline) || (this.current == 35)) {
				this.failAt(line, column, "An inline table must close on the line where its last value ends.", 1);
				return null;
			}
			this.fail("Expected ',' or '}' after a value of the inline table, but found ${this.describe()}.", 1);
			return null;
		}
	}

	String? readBasicString() {
		int start = this._position;
		this._position++;
		int runStart = this._position;
		StringBuffer? builder = null;
		while (true) {
			if (this.isAtEnd || this.atNewline) {
				this.failUnclosed(start, "The string has no closing '\"' on its line.");
				return null;
			}
			int c = this.source_a[this._source_o + this._position];
			if (c == 34) {
				Uint16List run_a = this.source_a;
				int run_o = this._source_o + runStart;
				int run_n = this._position - runStart;
				this._position++;
				return (builder == null) ? (String.fromCharCodes(run_a, run_o, run_o + run_n)) : ((builder!..write((String.fromCharCodes(run_a, run_o, run_o + run_n)) ?? ""))).toString();
			}
			if (c == 92) {
				builder = builder ?? StringBuffer();
				(builder!..write((String.fromCharCodes(this.source_a, this._source_o + runStart, (this._source_o + runStart) + (this._position - runStart))) ?? ""));
				if (!this.readEscape(builder!)) {
					return null;
				}
				runStart = this._position;
				continue;
			}
			if (TomlReader.isControl(c)) {
				this.failControl(c, "A basic string", true);
				return null;
			}
			this._position++;
		}
	}

	String? readLiteralString() {
		int start = this._position;
		this._position++;
		while (true) {
			if (this.isAtEnd || this.atNewline) {
				this.failUnclosed(start, "The literal string has no closing \"'\" on its line.");
				return null;
			}
			int c = this.source_a[this._source_o + this._position];
			if (c == 39) {
				String text = String.fromCharCodes(this.source_a, this._source_o + (start + 1), (this._source_o + (start + 1)) + (this._position - (start + 1)));
				this._position++;
				return text;
			}
			if (TomlReader.isControl(c)) {
				this.failControl(c, "A literal string", false);
				return null;
			}
			this._position++;
		}
	}

	String? readMultilineString(int quote) {
		(int, int) t21265_t = this.position();
		int line = t21265_t.$1;
		int column = t21265_t.$2;
		bool basic = quote == 34;
		this._position += 3;
		if (this.atNewline && (!this.skipNewline())) {
			return null;
		}
		StringBuffer builder = StringBuffer();
		int runStart = this._position;
		while (true) {
			if (this.isAtEnd) {
				this.failAt(line, column, basic ? "The multi-line string has no closing '\"\"\"'." : "The multi-line literal string has no closing \"'''\".", 3);
				return null;
			}
			int c = this.source_a[this._source_o + this._position];
			if (c == quote) {
				int quotes = 1;
				while (this.peek(quotes) == quote) {
					quotes++;
				}
				if (quotes < 3) {
					this._position += quotes;
				} else if (quotes > 5) {
					this.fail("A multi-line string cannot hold three quotes in a row, and at most two may come before its closing quotes.", quotes);
					return null;
				} else {
					(builder..write((String.fromCharCodes(this.source_a, this._source_o + runStart, (this._source_o + runStart) + (((this._position + quotes) - 3) - runStart))) ?? ""));
					this._position += quotes;
					return builder.toString();
				}
			} else if ((c == 13) || (c == 10)) {
				(builder..write((String.fromCharCodes(this.source_a, this._source_o + runStart, (this._source_o + runStart) + (this._position - runStart))) ?? ""));
				if (!this.skipNewline()) {
					return null;
				}
				(builder..writeCharCode(10));
				runStart = this._position;
			} else if ((c == 92) && basic) {
				(builder..write((String.fromCharCodes(this.source_a, this._source_o + runStart, (this._source_o + runStart) + (this._position - runStart))) ?? ""));
				if (this.isLineEndingBackslash()) {
					if (!this.skipLineEndingBackslash()) {
						return null;
					}
				} else if (!this.readEscape(builder)) {
					return null;
				}
				runStart = this._position;
			} else if (TomlReader.isControl(c)) {
				this.failControl(c, basic ? "A multi-line string" : "A multi-line literal string", basic);
				return null;
			} else {
				this._position++;
			}
		}
	}

	bool isLineEndingBackslash() {
		int offset = 1;
		int t21266_p;
		while (((t21266_p = this.peek(offset)) == 32) || (t21266_p == 9)) {
			offset++;
		}
		int t21267_p;
		return ((t21267_p = this.peek(offset)) == 13) || (t21267_p == 10);
	}

	bool skipLineEndingBackslash() {
		this._position++;
		while (true) {
			int t21268_p;
			if (((t21268_p = this.current) == 32) || (t21268_p == 9)) {
				this._position++;
			} else if (this.atNewline) {
				if (!this.skipNewline()) {
					return false;
				}
			} else {
				return true;
			}
		}
	}

	bool readEscape(StringBuffer builder) {
		int c = this.peek(1);
		int simple = (c == 98) ? 8 : ((c == 116) ? 9 : ((c == 110) ? 10 : ((c == 102) ? 12 : ((c == 114) ? 13 : ((c == 34) ? 34 : ((c == 92) ? 92 : 0))))));
		if (simple != 0) {
			(builder..writeCharCode(simple));
			this._position += 2;
			return true;
		}
		if ((c == 117) || (c == 85)) {
			return this.readCodePoint(builder, (c == 117) ? 4 : 8);
		}
		if (((this._position + 1) >= this._source_n) || ((c == 13) || (c == 10))) {
			this.fail("A backslash must start an escape, such as \\n, \\\" or \\u00E9.", 1);
		} else {
			this.fail("'\\${String.fromCharCode(c)}' is not an escape of TOML. The escapes are \\b, \\t, \\n, \\f, \\r, \\\", \\\\, \\uXXXX and \\UXXXXXXXX.", 2);
		}
		return false;
	}

	bool readCodePoint(StringBuffer builder, int digits) {
		int code = 0;
		for (int i = 0; i < digits; i++) {
			int digit = TomlReader.digitValue(this.peek(2 + i));
			if (digit >= 16) {
				this.fail("'\\${String.fromCharCode(this.peek(1))}' needs ${digits} hexadecimal digits.", 2 + i);
				return false;
			}
			code = (code * 16) + (digit);
		}
		if ((code > 1114111) || ((code >= 55296) && (code <= 57343))) {
			this.fail("'${String.fromCharCodes(this.source_a, this._source_o + this._position, (this._source_o + this._position) + (2 + digits))}' is not a Unicode scalar value.", 2 + digits);
			return false;
		}
		if (code < 65536) {
			(builder..writeCharCode((code.toSigned(32)) & 0xFFFF));
		} else {
			int offset = (code.toSigned(32)) - 65536;
			(builder..writeCharCode((55296 + (offset >> 10)) & 0xFFFF));
			(builder..writeCharCode((56320 + (offset & 1023)) & 0xFFFF));
		}
		this._position += 2 + digits;
		return true;
	}

	TomlValue? readBareValue(int line, int column) {
		int start = this._position;
		int length = this.bareValueLength(start);
		if (length == 0) {
			this.fail("Expected a value, but found ${this.describe()}.", (this.atNewline || this.isAtEnd) ? 0 : 1);
			return null;
		}
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + start;
		int text_n = length;
		if (CharSpan.isText(text_a, text_o, text_n, "true")) {
			this._position += length;
			return TomlValue.fromBoolean(true, line, column);
		} else if (CharSpan.isText(text_a, text_o, text_n, "false")) {
			this._position += length;
			return TomlValue.fromBoolean(false, line, column);
		}
		if (TomlReader.isDateStart(text_a, text_o, text_n)) {
			bool t21270_b = (length == 10) && (this.peek(10) == 32);
			if (t21270_b) {
				int t21269_s = math.min(start + 11, this._source_n);
				t21270_b = TomlReader.isTimeStart(this.source_a, this._source_o + t21269_s, this._source_n - t21269_s);
			}
			if (t21270_b) {
				length = 11 + this.bareValueLength(start + 11);
			}
			return this.readDateTime(start, length, line, column);
		}
		if (TomlReader.isTimeStart(text_a, text_o, text_n)) {
			return this.readDateTime(start, length, line, column);
		}
		List<bool> isFloat = List<bool>.filled(1, false);
		List<int> integer = List<int>.filled(1, 0);
		Float64List number = Float64List(1);
		List<String?> problem = List<String?>.filled(1, null);
		if (!TomlReader.tryParseNumber(text_a, text_o, text_n, isFloat, integer, number, problem)) {
			this.fail(problem[0]!, length);
			return null;
		}
		this._position += length;
		return isFloat[0] ? TomlValue.fromFloat(number[0], line, column) : TomlValue.fromInteger(integer[0], line, column);
	}

	TomlValue? readDateTime(int start, int length, int line, int column) {
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + start;
		int text_n = length;
		Int32List kind = Int32List(1);
		List<TomlDateTime?> value = List<TomlDateTime?>.filled(1, null);
		List<String?> problem = List<String?>.filled(1, null);
		if (!TomlReader.tryParseDateTime(text_a, text_o, text_n, kind, value, problem)) {
			this.fail(problem[0] ?? "'${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is not a date or a time. TOML writes them as 1979-05-27, 07:32:00 or 1979-05-27T07:32:00Z.", length);
			return null;
		}
		this._position += length;
		return TomlValue.fromDateTime(kind[0], value[0]!, String.fromCharCodes(text_a, text_o, text_o + text_n), line, column);
	}

	int bareValueLength(int start) {
		int length = SearchValues.indexOfAnyExcept(this.source_a, this._source_o + start, this._source_n - start, TomlReader.BareValueChars);
		return (length < 0) ? (this._source_n - start) : length;
	}

	bool endLine(String message) {
		this.skipWhitespace();
		if ((this.current == 35) && (!this.skipComment())) {
			return false;
		}
		if (this.isAtEnd) {
			return true;
		}
		if (this.atNewline) {
			return this.skipNewline();
		}
		this.fail(message, this.restOfLine());
		return false;
	}

	bool skipComment() {
		this._position++;
		while ((!this.isAtEnd) && (!this.atNewline)) {
			int c = this.source_a[this._source_o + this._position];
			if (TomlReader.isControl(c)) {
				this.failControl(c, "A comment", false);
				return false;
			}
			this._position++;
		}
		return true;
	}

	bool skipNewline() {
		if (this.current == 13) {
			if (this.peek(1) != 10) {
				this.fail("A carriage return must be followed by a line feed.", 1);
				return false;
			}
			this._position++;
		}
		this._position++;
		this._line++;
		this._lineStart = this._position;
		return true;
	}

	void skipWhitespace() {
		int t21271_p;
		while (((t21271_p = this.current) == 32) || (t21271_p == 9)) {
			this._position++;
		}
	}

	(int, int) position() {
		return this.positionOf(this._position);
	}

	(int, int) positionOf(int offset) {
		int column = (offset - this._lineStart) + 1;
		return ((this._line + this._firstLine) - 1, (this._line == 1) ? ((column + this._firstColumn) - 1) : column);
	}

	int restOfLine() {
		Uint16List rest_a = this.source_a;
		int rest_o = this._source_o + this._position;
		int rest_n = this._source_n - this._position;
		int end = CharSpan.indexOfAnyCharSpanCharChar(rest_a, rest_o, rest_n, 13, 10);
		int t21273_p = CharSpan.trimEndCharSpanCharSpan(rest_a, rest_o, (end < 0) ? rest_n : end, chars(" \t"), 0, 2);
		int t21274_o = t21273_p ~/ 67108864;
		int t21275_n = t21273_p % 67108864;
		return t21275_n;
	}

	String describe() {
		return this.isAtEnd ? "the end of the document" : (this.atNewline ? "the end of the line" : "'${String.fromCharCode(this.current)}'");
	}

	void checkEntry() {
		(int, int) t21276_t = this.position();
		int line = t21276_t.$1;
		int column = t21276_t.$2;
		this._checkpoint.check(line, column);
	}

	void enter(int depth) {
		if (depth > this._maxDepth) {
			(int, int) t21277_t = this.position();
			int line = t21277_t.$1;
			int column = t21277_t.$2;
			throw MermaidResourceLimitException("MaxRecursionDepth", depth, this._maxDepth, line, column);
		}
	}

	void failUnclosed(int start, String message) {
		(int, int) t21278_t = this.positionOf(start);
		int line = t21278_t.$1;
		int column = t21278_t.$2;
		this.failAt(line, column, message, this._position - start);
	}

	void failControl(int c, String what, bool escapes) {
		String digits = ((((StringBuffer()..writeCharCode("0123456789ABCDEF".codeUnitAt((c >> 12) & 15)))..writeCharCode("0123456789ABCDEF".codeUnitAt((c >> 8) & 15)))..writeCharCode("0123456789ABCDEF".codeUnitAt((c >> 4) & 15)))..writeCharCode("0123456789ABCDEF".codeUnitAt(c & 15))).toString();
		this.fail(escapes ? "${what} cannot hold the control character U+${digits}. Write it as \\u${digits}." : "${what} cannot hold the control character U+${digits}.", 1);
	}

	void fail(String message, int length) {
		(int, int) t21279_t = this.position();
		int line = t21279_t.$1;
		int column = t21279_t.$2;
		this.failAt(line, column, message, length);
	}

	void failAt(int line, int column, String message, int length) {
		MermaidDiagnostic t21280_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, message, line, column);
		t21280_new.length = length;
		this._diagnostics.add(t21280_new);
	}

	static bool isControl(int c) {
		return ((c < 32) && (c != 9)) || (c == 127);
	}

	static int digitValue(int c) {
		return ((c >= 48) && (c <= 57)) ? (c - 48) : (((c >= 97) && (c <= 102)) ? ((c - 97) + 10) : (((c >= 65) && (c <= 70)) ? ((c - 65) + 10) : 99));
	}

	static bool isDigits(Uint16List text_a, int text_o, int text_n, int start, int count) {
		if ((start + count) > text_n) {
			return false;
		}
		for (int i = start; i < (start + count); i++) {
			if (!CharIsAscii.isAsciiDigit(text_a[text_o + i])) {
				return false;
			}
		}
		return true;
	}

	static int number(Uint16List text_a, int text_o, int text_n, int start, int count) {
		int value = 0;
		for (int i = start; i < (start + count); i++) {
			value = (value * 10) + (text_a[text_o + i] - 48);
		}
		return value;
	}

	static bool isDateStart(Uint16List text_a, int text_o, int text_n) {
		return ((text_n > 4) && TomlReader.isDigits(text_a, text_o, text_n, 0, 4)) && (text_a[text_o + 4] == 45);
	}

	static bool isTimeStart(Uint16List text_a, int text_o, int text_n) {
		return ((text_n > 2) && TomlReader.isDigits(text_a, text_o, text_n, 0, 2)) && (text_a[text_o + 2] == 58);
	}

	static bool tryParseDateTime(Uint16List text_a, int text_o, int text_n, Int32List kind, List<TomlDateTime?> value, List<String?> problem) {
		kind[0] = 6;
		value[0] = TomlDateTime();
		problem[0] = null;
		int year = 0;
		int month = 0;
		int day = 0;
		bool hasDate = TomlReader.isDateStart(text_a, text_o, text_n);
		int i = 0;
		if (hasDate) {
			if ((((text_n < 10) || (!TomlReader.isDigits(text_a, text_o, text_n, 5, 2))) || (text_a[text_o + 7] != 45)) || (!TomlReader.isDigits(text_a, text_o, text_n, 8, 2))) {
				return false;
			}
			year = TomlReader.number(text_a, text_o, text_n, 0, 4);
			month = TomlReader.number(text_a, text_o, text_n, 5, 2);
			day = TomlReader.number(text_a, text_o, text_n, 8, 2);
			if ((month < 1) || (month > 12)) {
				problem[0] = "The month of '${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is not from 01 to 12.";
				return false;
			}
			if ((day < 1) || (day > TomlReader.daysInMonth(year, month))) {
				problem[0] = "The day of '${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is not in its month.";
				return false;
			}
			if (text_n == 10) {
				value[0] = TomlDateTime.ofIntIntIntIntIntIntIntInt(year, month, day, 0, 0, 0, 0, 0);
				return true;
			}
			int t21281_p;
			if (!((((t21281_p = text_a[text_o + 10]) == 84) || (t21281_p == 116)) || (t21281_p == 32))) {
				return false;
			}
			i = 11;
		}
		if (((((((!TomlReader.isDigits(text_a, text_o, text_n, i, 2)) || ((i + 2) >= text_n)) || (text_a[text_o + (i + 2)] != 58)) || (!TomlReader.isDigits(text_a, text_o, text_n, i + 3, 2))) || ((i + 5) >= text_n)) || (text_a[text_o + (i + 5)] != 58)) || (!TomlReader.isDigits(text_a, text_o, text_n, i + 6, 2))) {
			return false;
		}
		int hour = TomlReader.number(text_a, text_o, text_n, i, 2);
		int minute = TomlReader.number(text_a, text_o, text_n, i + 3, 2);
		int second = TomlReader.number(text_a, text_o, text_n, i + 6, 2);
		if (((hour > 23) || (minute > 59)) || (second > 60)) {
			problem[0] = "The time of '${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is out of range.";
			return false;
		}
		i += 8;
		int nanosecond = 0;
		if ((i < text_n) && (text_a[text_o + i] == 46)) {
			int digitsStart = ++i;
			while ((i < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + i])) {
				if ((i - digitsStart) < 9) {
					nanosecond = (nanosecond * 10) + (text_a[text_o + i] - 48);
				}
				i++;
			}
			if (i == digitsStart) {
				return false;
			}
			for (int d = math.min(i - digitsStart, 9); d < 9; d++) {
				nanosecond *= 10;
			}
		}
		if (i == text_n) {
			kind[0] = hasDate ? 5 : 7;
			value[0] = TomlDateTime.ofIntIntIntIntIntIntIntInt(year, month, day, hour, minute, second, nanosecond, 0);
			return true;
		}
		if (!hasDate) {
			problem[0] = "The local time '${String.fromCharCodes(text_a, text_o, text_o + text_n)}' cannot have an offset or anything else after it.";
			return false;
		}
		int offset = 0;
		int t21282_p;
		if (((t21282_p = text_a[text_o + i]) == 90) || (t21282_p == 122)) {
			i++;
		} else {
			int t21283_p;
			if (((t21283_p = text_a[text_o + i]) == 43) || (t21283_p == 45)) {
				if ((((!TomlReader.isDigits(text_a, text_o, text_n, i + 1, 2)) || ((i + 3) >= text_n)) || (text_a[text_o + (i + 3)] != 58)) || (!TomlReader.isDigits(text_a, text_o, text_n, i + 4, 2))) {
					return false;
				}
				int hours = TomlReader.number(text_a, text_o, text_n, i + 1, 2);
				int minutes = TomlReader.number(text_a, text_o, text_n, i + 4, 2);
				if ((hours > 23) || (minutes > 59)) {
					problem[0] = "The offset of '${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is out of range.";
					return false;
				}
				offset = ((text_a[text_o + i] == 45) ? (-1) : 1) * ((hours * 60) + minutes);
				i += 6;
			}
		}
		if (i != text_n) {
			return false;
		}
		kind[0] = 4;
		value[0] = TomlDateTime.ofIntIntIntIntIntIntIntInt(year, month, day, hour, minute, second, nanosecond, offset);
		return true;
	}

	static int daysInMonth(int year, int month) {
		return (month == 2) ? ((((year.remainder(4)) == 0) && (((year.remainder(100)) != 0) || ((year.remainder(400)) == 0))) ? 29 : 28) : (((((month == 4) || (month == 6)) || (month == 9)) || (month == 11)) ? 30 : 31);
	}

	static bool tryParseNumber(Uint16List text_a, int text_o, int text_n, List<bool> isFloat, List<int> integer, Float64List number, List<String?> problem) {
		isFloat[0] = false;
		integer[0] = 0;
		number[0] = 0.0;
		problem[0] = "";
		if (CharSpan.isText(text_a, text_o, text_n, "inf") || CharSpan.isText(text_a, text_o, text_n, "+inf")) {
			isFloat[0] = true;
			number[0] = double.infinity;
			return true;
		} else if (CharSpan.isText(text_a, text_o, text_n, "-inf")) {
			isFloat[0] = true;
			number[0] = double.negativeInfinity;
			return true;
		} else if ((CharSpan.isText(text_a, text_o, text_n, "nan") || CharSpan.isText(text_a, text_o, text_n, "+nan")) || CharSpan.isText(text_a, text_o, text_n, "-nan")) {
			isFloat[0] = true;
			number[0] = double.nan;
			return true;
		}
		int i = 0;
		bool negative = false;
		int t21284_p;
		if (((t21284_p = text_a[text_o]) == 43) || (t21284_p == 45)) {
			negative = text_a[text_o] == 45;
			i = 1;
		}
		if ((i < text_n) && (!CharIsAscii.isAsciiDigit(text_a[text_o + i]))) {
			problem[0] = (text_a[text_o + i] == 46) ? "The float '${String.fromCharCodes(text_a, text_o, text_o + text_n)}' needs a digit before its '.'." : (CharIsAscii.isAsciiLetter(text_a[text_o]) ? "'${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is not a value. A string needs quotes, and the booleans are true and false." : "'${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is not a number.");
			return false;
		}
		if (i == text_n) {
			problem[0] = "'${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is not a number.";
			return false;
		}
		int t21285_p = 0;
		if (((text_a[text_o + i] == 48) && ((i + 1) < text_n)) && ((((t21285_p = text_a[text_o + (i + 1)]) == 120) || (t21285_p == 111)) || (t21285_p == 98))) {
			if (i > 0) {
				problem[0] = "The integer '${String.fromCharCodes(text_a, text_o, text_o + text_n)}' cannot have a sign, because it is hexadecimal, octal or binary.";
				return false;
			}
			int t21286_s;
			int radix = ((t21286_s = text_a[text_o + 1]) == 120) ? 16 : ((t21286_s == 111) ? 8 : 2);
			return TomlReader.tryParseRadix(text_a, text_o, text_n, radix, integer, problem);
		}
		List<bool> badUnderscore = List<bool>.filled(1, false);
		int end = TomlReader.scanDigits(text_a, text_o, text_n, i, 10, badUnderscore);
		if (badUnderscore[0]) {
			problem[0] = TomlReader.underscoreProblem(text_a, text_o, text_n);
			return false;
		}
		if ((text_a[text_o + i] == 48) && ((end - i) > 1)) {
			problem[0] = "The number '${String.fromCharCodes(text_a, text_o, text_o + text_n)}' cannot have leading zeros.";
			return false;
		}
		if (end == text_n) {
			return TomlReader.tryParseDecimal(text_a, text_o, text_n, i, negative, integer, problem);
		}
		if (text_a[text_o + end] == 46) {
			int fraction = end + 1;
			end = TomlReader.scanDigits(text_a, text_o, text_n, fraction, 10, badUnderscore);
			if (end == fraction) {
				problem[0] = "The float '${String.fromCharCodes(text_a, text_o, text_o + text_n)}' needs a digit after its '.'.";
				return false;
			}
		}
		int t21287_p = 0;
		if (((!badUnderscore[0]) && (end < text_n)) && (((t21287_p = text_a[text_o + end]) == 101) || (t21287_p == 69))) {
			int exponent = end + 1;
			int t21288_p = 0;
			if ((exponent < text_n) && (((t21288_p = text_a[text_o + exponent]) == 43) || (t21288_p == 45))) {
				exponent++;
			}
			end = TomlReader.scanDigits(text_a, text_o, text_n, exponent, 10, badUnderscore);
			if ((end == exponent) && (!badUnderscore[0])) {
				problem[0] = "The exponent of '${String.fromCharCodes(text_a, text_o, text_o + text_n)}' has no digits.";
				return false;
			}
		}
		if (badUnderscore[0]) {
			problem[0] = TomlReader.underscoreProblem(text_a, text_o, text_n);
			return false;
		}
		if (end != text_n) {
			problem[0] = "'${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is not a number.";
			return false;
		}
		isFloat[0] = true;
		number[0] = TomlReader.parseDouble(text_a, text_o, text_n);
		return true;
	}

	static String underscoreProblem(Uint16List text_a, int text_o, int text_n) {
		return "An underscore in the number '${String.fromCharCodes(text_a, text_o, text_o + text_n)}' must have a digit on each side.";
	}

	static int scanDigits(Uint16List text_a, int text_o, int text_n, int start, int radix, List<bool> badUnderscore) {
		badUnderscore[0] = false;
		if ((start >= text_n) || (TomlReader.digitValue(text_a[text_o + start]) >= radix)) {
			badUnderscore[0] = (start < text_n) && (text_a[text_o + start] == 95);
			return start;
		}
		int i = start + 1;
		while (i < text_n) {
			if (text_a[text_o + i] == 95) {
				if (((i + 1) >= text_n) || (TomlReader.digitValue(text_a[text_o + (i + 1)]) >= radix)) {
					badUnderscore[0] = true;
					return i;
				}
				i += 2;
			} else if (TomlReader.digitValue(text_a[text_o + i]) < radix) {
				i++;
			} else {
				break;
			}
		}
		return i;
	}

	static bool tryParseDecimal(Uint16List text_a, int text_o, int text_n, int start, bool negative, List<int> integer, List<String?> problem) {
		integer[0] = 0;
		problem[0] = "";
		int value = 0;
		for (int i = start; i < text_n; i++) {
			if (text_a[text_o + i] == 95) {
				continue;
			}
			int digit = text_a[text_o + i] - 48;
			if (value < (((-9223372036854775807 - 1) + (digit)) ~/ 10)) {
				problem[0] = TomlReader.outOfRange(text_a, text_o, text_n);
				return false;
			}
			value = (value * 10) - (digit);
		}
		if (!negative) {
			if (value == (-9223372036854775807 - 1)) {
				problem[0] = TomlReader.outOfRange(text_a, text_o, text_n);
				return false;
			}
			value = -value;
		}
		integer[0] = value;
		return true;
	}

	static bool tryParseRadix(Uint16List text_a, int text_o, int text_n, int radix, List<int> integer, List<String?> problem) {
		integer[0] = 0;
		problem[0] = "";
		List<bool> badUnderscore = List<bool>.filled(1, false);
		int end = TomlReader.scanDigits(text_a, text_o, text_n, 2, radix, badUnderscore);
		if (badUnderscore[0]) {
			problem[0] = TomlReader.underscoreProblem(text_a, text_o, text_n);
			return false;
		}
		if ((end == 2) || (end != text_n)) {
			String name = (radix == 16) ? "a hexadecimal" : ((radix == 8) ? "an octal" : "a binary");
			problem[0] = "'${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is not ${name} integer.";
			return false;
		}
		int value = 0;
		for (int i = 2; i < text_n; i++) {
			if (text_a[text_o + i] == 95) {
				continue;
			}
			int digit = TomlReader.digitValue(text_a[text_o + i]);
			if (value > ((9223372036854775807 - (digit)) ~/ (radix))) {
				problem[0] = TomlReader.outOfRange(text_a, text_o, text_n);
				return false;
			}
			value = (value * (radix)) + (digit);
		}
		integer[0] = value;
		return true;
	}

	static String outOfRange(Uint16List text_a, int text_o, int text_n) {
		return "The integer '${String.fromCharCodes(text_a, text_o, text_o + text_n)}' is outside the range of a 64-bit signed integer.";
	}

	static double parseDouble(Uint16List text_a, int text_o, int text_n) {
		Uint16List t21291_a;
		int t21292_o;
		int t21293_n;
		if (text_n <= 128) {
			Uint16List t21289_a = Uint16List(text_n);
			t21291_a = t21289_a;
			t21292_o = 0;
			t21293_n = t21289_a.length;
		} else {
			Uint16List t21290_a = Uint16List(text_n);
			t21291_a = t21290_a;
			t21292_o = 0;
			t21293_n = t21290_a.length;
		}
		Uint16List buffer_a = t21291_a;
		int buffer_o = t21292_o;
		int buffer_n = t21293_n;
		int length = 0;
		Uint16List t21294_a = text_a;
		int t21295_o = text_o;
		int t21296_n = text_n;
		for (int t21297_i = 0; t21297_i < t21296_n; t21297_i++) {
			int c = t21294_a[t21295_o + t21297_i];
			{
				if (c != 95) {
					buffer_a[buffer_o + (length++)] = c;
				}
			}
		}
		return doubleParseSpan(buffer_a, buffer_o, length, 167);
	}
}
