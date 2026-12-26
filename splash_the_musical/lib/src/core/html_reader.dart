// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class HtmlReader {
	static final SearchValues Space = SearchValues(chars(" \t\n\r\u000c"), 0, 5);
	static final SearchValues TagNameStops = SearchValues(chars(" \t\n\r\u000c/>"), 0, 7);
	static final SearchValues AttributeNameStops = SearchValues(chars(" \t\n\r\u000c/>="), 0, 8);
	static final SearchValues UnquotedValueStops = SearchValues(chars(" \t\n\r\u000c>"), 0, 6);
	static const int KnownNameLimit = 10;
	late List<MermaidDiagnostic> _diagnostics;
	int _maxDepth = 0;
	int _firstLine = 0;
	int _firstColumn = 0;
	int _indent = 0;
	Checkpoint _checkpoint = Checkpoint();
	SourceCursor _cursor = SourceCursor();
	PooledList<HtmlElement> _open = PooledList<HtmlElement>();
	PooledChars _text = PooledChars();
	PooledChars _decoded = PooledChars();
	int _textStart = 0;
	int _textEnd = 0;
	int _textLine = 0;
	int _textColumn = 0;

	HtmlReader.ofCharSpanListIntIntIntIntCheckpoint(Uint16List source_a, int source_o, int source_n, List<MermaidDiagnostic> diagnostics, int maxDepth, int firstLine, int firstColumn, int indent, Checkpoint checkpoint) {
		this._cursor = SourceCursor.ofCharSpan(source_a, source_o, source_n);
		this._diagnostics = diagnostics;
		this._maxDepth = maxDepth;
		this._firstLine = firstLine;
		this._firstColumn = firstColumn;
		this._indent = indent;
		this._checkpoint = checkpoint;
		this._open = PooledList<HtmlElement>.ofInt(16);
		this._text = PooledChars.ofInt(0);
		this._decoded = PooledChars.ofInt(0);
		this._textStart = -1;
	}

	HtmlReader();

	HtmlReader._copy(HtmlReader other) {
		this._diagnostics = other._diagnostics;
		this._maxDepth = other._maxDepth;
		this._firstLine = other._firstLine;
		this._firstColumn = other._firstColumn;
		this._indent = other._indent;
		this._checkpoint = other._checkpoint;
		this._cursor = other._cursor.copy();
		this._open = other._open.copy();
		this._text = other._text.copy();
		this._decoded = other._decoded.copy();
		this._textStart = other._textStart;
		this._textEnd = other._textEnd;
		this._textLine = other._textLine;
		this._textColumn = other._textColumn;
	}

	HtmlReader copy() {
		return HtmlReader._copy(this);
	}

	static List<HtmlNode> read(Uint16List source_a, int source_o, int source_n, List<MermaidDiagnostic> diagnostics, ResourceLimits? limits, int firstLine, int firstColumn, int indent, Checkpoint checkpoint) {
		HtmlReader reader = HtmlReader.ofCharSpanListIntIntIntIntCheckpoint(source_a, source_o, source_n, diagnostics, (limits ?? ResourceLimits.default_).maxRecursionDepth, firstLine, firstColumn, indent, checkpoint);
		try {
			return reader.readAll();
		} finally {
			reader._open.dispose();
			reader._text.dispose();
			reader._decoded.dispose();
		}
	}

	List<HtmlNode> readAll() {
		HtmlElement root = HtmlElement("", this._firstLine, this._firstColumn, 0);
		this._open.add(root);
		while (!this._cursor.isAtEnd) {
			int t21013_p = this._cursor.remaining;
			Uint16List t21010_a = this._cursor.source_a;
			int t21011_o = t21013_p ~/ 67108864;
			int t21012_n = t21013_p % 67108864;
			int lt = SpanIndexOf.indexOfCharSpanChar(t21010_a, t21011_o, t21012_n, 60);
			if (lt != 0) {
				int t21018_c;
				if (lt < 0) {
					int t21017_p = this._cursor.remaining;
					Uint16List t21014_a = this._cursor.source_a;
					int t21015_o = t21017_p ~/ 67108864;
					int t21016_n = t21017_p % 67108864;
					t21018_c = t21016_n;
				} else {
					t21018_c = lt;
				}
				this.addText(t21018_c);
				continue;
			}
			this.readMarkup();
		}
		this.flushText();
		for (int i = this._open.count - 1; i > 0; i--) {
			this.reportUnclosed(this._open.getItem(i));
		}
		return root.children;
	}

	void readMarkup() {
		int next = this._cursor.peek(1);
		if (HtmlReader.isAsciiLetter(next)) {
			this.readStartTag();
		} else if ((next == 47) && HtmlReader.isAsciiLetter(this._cursor.peek(2))) {
			this.readEndTag();
		} else {
			bool t21023_b = next == 33;
			if (t21023_b) {
				int t21022_p = this._cursor.remaining;
				Uint16List t21019_a = this._cursor.source_a;
				int t21020_o = t21022_p ~/ 67108864;
				int t21021_n = t21022_p % 67108864;
				t21023_b = CharSpan.startsWithCharSpanCharSpan(t21019_a, t21020_o, t21021_n, chars("<!--"), 0, 4);
			}
			if (t21023_b) {
				this.readComment();
			} else if (((next == 33) || (next == 63)) || (next == 47)) {
				this.skipToClosingBracket();
			} else {
				this.addText(1);
			}
		}
	}

	void readStartTag() {
		(int, int) t21024_t = this.here();
		int line = t21024_t.$1;
		int column = t21024_t.$2;
		this._checkpoint.check(line, column);
		int start = this._cursor.position;
		this._cursor.advance(1);
		(Uint16List, int, int) name_r = this.readName(HtmlReader.TagNameStops);
		Uint16List name_a = name_r.$1;
		int name_o = name_r.$2;
		int name_n = name_r.$3;
		HtmlElement element = HtmlElement(String.fromCharCodes(name_a, name_o, name_o + name_n), line, column, 0);
		bool selfClosing = false;
		while (true) {
			this.skipSpace();
			if (this._cursor.isAtEnd) {
				this.report(0, "The tag '<${element.name}' has no closing '>'.", line, column, name_n + 1);
				return;
			}
			int c = this._cursor.current;
			if (c == 62) {
				this._cursor.advance(1);
				break;
			}
			if (c == 47) {
				this._cursor.advance(1);
				if (this._cursor.current == 62) {
					this._cursor.advance(1);
					selfClosing = true;
					break;
				}
				continue;
			}
			if (!this.readAttribute(element)) {
				return;
			}
		}
		element.length = this._cursor.position - start;
		this.flushText();
		int buffer_n = 10;
		int buffer_o = stack.allocU16(buffer_n);
		Uint16List buffer_a = stack.u16;
		final buffer_ma = buffer_a;
		final buffer_mo = buffer_o;
		try {
			int lower_p = HtmlReader.lower(name_a, name_o, name_n, buffer_a, buffer_o, buffer_n);
			Uint16List lower_a = buffer_a;
			int lower_o = lower_p ~/ 67108864;
			int lower_n = lower_p % 67108864;
			this.closeImplied(lower_a, lower_o, lower_n);
			this._open.getItem(this._open.count - 1).children.add(element);
			if (selfClosing || HtmlReader.isVoid(lower_a, lower_o, lower_n)) {
				return;
			}
			if (this._open.count > this._maxDepth) {
				throw MermaidResourceLimitException("MaxRecursionDepth", this._open.count, this._maxDepth, line, column);
			}
			this._open.add(element);
			if (HtmlReader.skipsLeadingNewline(lower_a, lower_o, lower_n)) {
				this._cursor.skipLineBreak();
			}
			int kind = HtmlReader.textKind(lower_a, lower_o, lower_n);
			if (kind != 0) {
				this.readRawText(element, name_a, name_o, name_n, kind == 2);
			}
		} finally {
			stack.freeU16(buffer_ma, buffer_mo);
		}
	}

	bool readAttribute(HtmlElement element) {
		(int, int) t21025_t = this.here();
		int line = t21025_t.$1;
		int column = t21025_t.$2;
		this._cursor.advance(1);
		int rest_p = this._cursor.remaining;
		Uint16List rest_a = this._cursor.source_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int nameEnd = SearchValues.indexOfAny(rest_a, rest_o, rest_n, HtmlReader.AttributeNameStops);
		this._cursor.advance((nameEnd < 0) ? rest_n : nameEnd);
		int nameLength = 1 + ((nameEnd < 0) ? rest_n : nameEnd);
		int t21029_p = this._cursor.source;
		Uint16List t21026_a = this._cursor.source_a;
		int t21027_o = t21029_p ~/ 67108864;
		int t21028_n = t21029_p % 67108864;
		String name = String.fromCharCodes(t21026_a, t21027_o + (this._cursor.position - nameLength), (t21027_o + (this._cursor.position - nameLength)) + nameLength);
		(int, int) t21030_t = this.here();
		int valueLine = t21030_t.$1;
		int valueColumn = t21030_t.$2;
		this.skipSpace();
		String value;
		int valueLength = 0;
		bool hasValue = this._cursor.current == 61;
		if (hasValue) {
			this._cursor.advance(1);
			this.skipSpace();
			int quote = this._cursor.current;
			if ((quote == 34) || (quote == 39)) {
				(int, int) t21031_t = this.here();
				int quoteLine = t21031_t.$1;
				int quoteColumn = t21031_t.$2;
				this._cursor.advance(1);
				(int, int) t21032_t = this.here();
				valueLine = t21032_t.$1;
				valueColumn = t21032_t.$2;
				int t21036_p = this._cursor.remaining;
				Uint16List t21033_a = this._cursor.source_a;
				int t21034_o = t21036_p ~/ 67108864;
				int t21035_n = t21036_p % 67108864;
				valueLength = SpanIndexOf.indexOfCharSpanChar(t21033_a, t21034_o, t21035_n, quote);
				if (valueLength < 0) {
					this.report(0, "The value of '${name}' has no closing quote.", quoteLine, quoteColumn, 1);
					int t21040_p = this._cursor.remaining;
					Uint16List t21037_a = this._cursor.source_a;
					int t21038_o = t21040_p ~/ 67108864;
					int t21039_n = t21040_p % 67108864;
					this._cursor.advance(t21039_n);
					return false;
				}
				int t21044_p = this._cursor.remaining;
				Uint16List t21041_a = this._cursor.source_a;
				int t21042_o = t21044_p ~/ 67108864;
				int t21043_n = t21044_p % 67108864;
				value = EntityCodes.decodeHtmlCharSpan(t21041_a, t21042_o, valueLength);
				this._cursor.advance(valueLength + 1);
			} else {
				(int, int) t21045_t = this.here();
				valueLine = t21045_t.$1;
				valueColumn = t21045_t.$2;
				int t21049_p = this._cursor.remaining;
				Uint16List t21046_a = this._cursor.source_a;
				int t21047_o = t21049_p ~/ 67108864;
				int t21048_n = t21049_p % 67108864;
				valueLength = SearchValues.indexOfAny(t21046_a, t21047_o, t21048_n, HtmlReader.UnquotedValueStops);
				if (valueLength < 0) {
					int t21053_p = this._cursor.remaining;
					Uint16List t21050_a = this._cursor.source_a;
					int t21051_o = t21053_p ~/ 67108864;
					int t21052_n = t21053_p % 67108864;
					valueLength = t21052_n;
				}
				int t21057_p = this._cursor.remaining;
				Uint16List t21054_a = this._cursor.source_a;
				int t21055_o = t21057_p ~/ 67108864;
				int t21056_n = t21057_p % 67108864;
				value = EntityCodes.decodeHtmlCharSpan(t21054_a, t21055_o, valueLength);
				this._cursor.advance(valueLength);
			}
		} else {
			value = "";
		}
		if (element.attribute(name) != null) {
			this.report(1, "The attribute '${name}' is repeated on '<${element.name}>'. The first one is kept.", line, column, name.length);
			return true;
		}
		HtmlAttribute t21058_new = HtmlAttribute(name, value, line, column, valueLine, valueColumn);
		t21058_new.hasValue = hasValue;
		t21058_new.valueLength = valueLength;
		element.attributes.add(t21058_new);
		return true;
	}

	void readEndTag() {
		(int, int) t21059_t = this.here();
		int line = t21059_t.$1;
		int column = t21059_t.$2;
		this._checkpoint.check(line, column);
		int start = this._cursor.position;
		this._cursor.advance(2);
		(Uint16List, int, int) name_r = this.readName(HtmlReader.TagNameStops);
		Uint16List name_a = name_r.$1;
		int name_o = name_r.$2;
		int name_n = name_r.$3;
		int t21063_p = this._cursor.remaining;
		Uint16List t21060_a = this._cursor.source_a;
		int t21061_o = t21063_p ~/ 67108864;
		int t21062_n = t21063_p % 67108864;
		int close = SpanIndexOf.indexOfCharSpanChar(t21060_a, t21061_o, t21062_n, 62);
		if (close < 0) {
			this.report(0, "The end tag '</${String.fromCharCodes(name_a, name_o, name_o + name_n)}' has no closing '>'.", line, column, this._cursor.position - start);
			int t21067_p = this._cursor.remaining;
			Uint16List t21064_a = this._cursor.source_a;
			int t21065_o = t21067_p ~/ 67108864;
			int t21066_n = t21067_p % 67108864;
			this._cursor.advance(t21066_n);
			return;
		}
		this._cursor.advance(close + 1);
		int buffer_n = 10;
		int buffer_o = stack.allocU16(buffer_n);
		Uint16List buffer_a = stack.u16;
		final buffer_ma = buffer_a;
		final buffer_mo = buffer_o;
		try {
			int lower_p = HtmlReader.lower(name_a, name_o, name_n, buffer_a, buffer_o, buffer_n);
			Uint16List lower_a = buffer_a;
			int lower_o = lower_p ~/ 67108864;
			int lower_n = lower_p % 67108864;
			int match = this._open.count - 1;
			while ((match > 0) && (!CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars(this._open.getItem(match).name), 0, this._open.getItem(match).name.length))) {
				match--;
			}
			if (match == 0) {
				if (!HtmlReader.isVoid(lower_a, lower_o, lower_n)) {
					this.report(0, "The end tag '</${String.fromCharCodes(name_a, name_o, name_o + name_n)}>' closes no open element.", line, column, this._cursor.position - start);
				}
				return;
			}
			this.flushText();
			for (int i = this._open.count - 1; i > match; i--) {
				this.reportUnclosed(this._open.getItem(i));
			}
			this._open.truncate(match);
		} finally {
			stack.freeU16(buffer_ma, buffer_mo);
		}
	}

	void readComment() {
		(int, int) t21068_t = this.here();
		int line = t21068_t.$1;
		int column = t21068_t.$2;
		int rest_p = this._cursor.remaining;
		Uint16List rest_a = this._cursor.source_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int end;
		if ((rest_n > 4) && (rest_a[rest_o + 4] == 62)) {
			end = 5;
		} else if (((rest_n > 5) && (rest_a[rest_o + 4] == 45)) && (rest_a[rest_o + 5] == 62)) {
			end = 6;
		} else {
			int found = CharSpan.indexOf(rest_a, rest_o + 4, rest_n - 4, chars("-->"), 0, 3);
			end = (found < 0) ? (-1) : (found + 7);
		}
		if (end < 0) {
			this.report(0, "The comment has no closing '-->'.", line, column, 4);
			end = rest_n;
		}
		this._cursor.advance(end);
	}

	void skipToClosingBracket() {
		(int, int) t21069_t = this.here();
		int line = t21069_t.$1;
		int column = t21069_t.$2;
		int t21073_p = this._cursor.remaining;
		Uint16List t21070_a = this._cursor.source_a;
		int t21071_o = t21073_p ~/ 67108864;
		int t21072_n = t21073_p % 67108864;
		int close = SpanIndexOf.indexOfCharSpanChar(t21070_a, t21071_o, t21072_n, 62);
		if (close < 0) {
			int t21077_p = this._cursor.remaining;
			Uint16List t21074_a = this._cursor.source_a;
			int t21075_o = t21077_p ~/ 67108864;
			int t21076_n = t21077_p % 67108864;
			this.report(0, "'${String.fromCharCodes(t21074_a, t21075_o, t21075_o + 2)}' has no closing '>'.", line, column, 2);
			int t21081_p = this._cursor.remaining;
			Uint16List t21078_a = this._cursor.source_a;
			int t21079_o = t21081_p ~/ 67108864;
			int t21080_n = t21081_p % 67108864;
			close = t21080_n - 1;
		}
		this._cursor.advance(close + 1);
	}

	void readRawText(HtmlElement element, Uint16List name_a, int name_o, int name_n, bool decode) {
		int rest_p = this._cursor.remaining;
		Uint16List rest_a = this._cursor.source_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int end = rest_n;
		int from = 0;
		int lt;
		while ((lt = CharSpan.indexOf(rest_a, rest_o + from, rest_n - from, chars("</"), 0, 2)) >= 0) {
			int at = from + lt;
			Uint16List after_a = rest_a;
			int after_o = rest_o + (at + 2);
			int after_n = rest_n - (at + 2);
			if (((after_n >= name_n) && CharSpan.sequenceEqualIgnoreCase(after_a, after_o, name_n, name_a, name_o, name_n)) && ((after_n == name_n) || HtmlReader.TagNameStops.contains(after_a[after_o + name_n]))) {
				end = at;
				break;
			}
			from = at + 2;
		}
		if (end == 0) {
			return;
		}
		(int, int) t21082_t = this.here();
		int line = t21082_t.$1;
		int column = t21082_t.$2;
		Uint16List text_a = rest_a;
		int text_o = rest_o;
		int text_n = end;
		element.children.add(HtmlText(decode ? EntityCodes.decodeHtmlCharSpan(text_a, text_o, text_n) : (String.fromCharCodes(text_a, text_o, text_o + text_n)), line, column, end));
		this._cursor.advance(end);
	}

	void addText(int length) {
		if (this._textStart < 0) {
			(int, int) t21083_t = this.here();
			this._textLine = t21083_t.$1;
			this._textColumn = t21083_t.$2;
			this._textStart = this._cursor.position;
		}
		int t21087_p = this._cursor.remaining;
		Uint16List t21084_a = this._cursor.source_a;
		int t21085_o = t21087_p ~/ 67108864;
		int t21086_n = t21087_p % 67108864;
		this._text.addRange(t21084_a, t21085_o, length);
		this._cursor.advance(length);
		this._textEnd = this._cursor.position;
	}

	void flushText() {
		if (this._textStart < 0) {
			return;
		}
		int raw_p = this._text.asSpan();
		Uint16List raw_a = this._text._items ?? emptyU16;
		int raw_o = raw_p ~/ 67108864;
		int raw_n = raw_p % 67108864;
		String text;
		if (CharSpan.containsCharSpanChar(raw_a, raw_o, raw_n, 38)) {
			this._decoded.truncate(0);
			this._decoded.addRange(raw_a, raw_o, raw_n);
			int t21091_p = this._decoded.asSpan();
			Uint16List t21088_a = this._decoded._items ?? emptyU16;
			int t21089_o = t21091_p ~/ 67108864;
			int t21090_n = t21091_p % 67108864;
			int t21096_p = this._decoded.asSpan();
			Uint16List t21093_a = this._decoded._items ?? emptyU16;
			int t21094_o = t21096_p ~/ 67108864;
			int t21095_n = t21096_p % 67108864;
			int t21092_s = EntityCodes.decodeHtmlCharSpanCharSpan(raw_a, raw_o, raw_n, t21093_a, t21094_o, t21095_n);
			text = String.fromCharCodes(t21088_a, t21089_o, t21089_o + t21092_s);
		} else {
			text = String.fromCharCodes(raw_a, raw_o, raw_o + raw_n);
		}
		this._open.getItem(this._open.count - 1).children.add(HtmlText(text, this._textLine, this._textColumn, this._textEnd - this._textStart));
		this._text.truncate(0);
		this._textStart = -1;
	}

	void closeImplied(Uint16List start_a, int start_o, int start_n) {
		int buffer_n = 10;
		int buffer_o = stack.allocU16(buffer_n);
		Uint16List buffer_a = stack.u16;
		final buffer_ma = buffer_a;
		final buffer_mo = buffer_o;
		try {
			while (this._open.count > 1) {
				int open_p = HtmlReader.lower(chars(this._open.getItem(this._open.count - 1).name), 0, this._open.getItem(this._open.count - 1).name.length, buffer_a, buffer_o, buffer_n);
				Uint16List open_a = buffer_a;
				int open_o = open_p ~/ 67108864;
				int open_n = open_p % 67108864;
				if (!HtmlReader.endsBefore(open_a, open_o, open_n, start_a, start_o, start_n)) {
					return;
				}
				this._open.truncate(this._open.count - 1);
			}
		} finally {
			stack.freeU16(buffer_ma, buffer_mo);
		}
	}

	void reportUnclosed(HtmlElement element) {
		int buffer_n = 10;
		int buffer_o = stack.allocU16(buffer_n);
		Uint16List buffer_a = stack.u16;
		final buffer_ma = buffer_a;
		final buffer_mo = buffer_o;
		try {
			int name_p = HtmlReader.lower(chars(element.name), 0, element.name.length, buffer_a, buffer_o, buffer_n);
			Uint16List name_a = buffer_a;
			int name_o = name_p ~/ 67108864;
			int name_n = name_p % 67108864;
			if (!HtmlReader.hasOptionalEnd(name_a, name_o, name_n)) {
				this.report(0, "'<${element.name}>' has no end tag '</${element.name}>'.", element.line, element.column, element.length);
			}
		} finally {
			stack.freeU16(buffer_ma, buffer_mo);
		}
	}

	(Uint16List, int, int) readName(SearchValues stops) {
		int rest_p = this._cursor.remaining;
		Uint16List rest_a = this._cursor.source_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int length = SearchValues.indexOfAny(rest_a, rest_o, rest_n, stops);
		if (length < 0) {
			length = rest_n;
		}
		this._cursor.advance(length);
		return (rest_a, rest_o, length);
	}

	void skipSpace() {
		int t21100_p = this._cursor.remaining;
		Uint16List t21097_a = this._cursor.source_a;
		int t21098_o = t21100_p ~/ 67108864;
		int t21099_n = t21100_p % 67108864;
		int found = SearchValues.indexOfAnyExcept(t21097_a, t21098_o, t21099_n, HtmlReader.Space);
		int t21105_c;
		if (found < 0) {
			int t21104_p = this._cursor.remaining;
			Uint16List t21101_a = this._cursor.source_a;
			int t21102_o = t21104_p ~/ 67108864;
			int t21103_n = t21104_p % 67108864;
			t21105_c = t21103_n;
		} else {
			t21105_c = found;
		}
		this._cursor.advance(t21105_c);
	}

	(int, int) here() {
		return (this._cursor.line == 1) ? (this._firstLine, (this._firstColumn + this._cursor.column) - 1) : ((this._firstLine + this._cursor.line) - 1, this._indent + this._cursor.column);
	}

	void report(int severity, String message, int line, int column, int length) {
		MermaidDiagnostic t21107_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(severity, message, line, column);
		t21107_new.length = length;
		this._diagnostics.add(t21107_new);
	}

	static bool isAsciiLetter(int c) {
		return ((c >= 97) && (c <= 122)) || ((c >= 65) && (c <= 90));
	}

	static int lower(Uint16List name_a, int name_o, int name_n, Uint16List buffer_a, int buffer_o, int buffer_n) {
		if (name_n > buffer_n) {
			return 0;
		}
		for (int i = 0; i < name_n; i++) {
			int c = name_a[name_o + i];
			buffer_a[buffer_o + i] = ((c >= 65) && (c <= 90)) ? ((c + 32) & 0xFFFF) : c;
		}
		return buffer_o * 67108864 + name_n;
	}

	static bool isVoid(Uint16List name_a, int name_o, int name_n) {
		return (((((((((((((CharSpan.isText(name_a, name_o, name_n, "area") || CharSpan.isText(name_a, name_o, name_n, "base")) || CharSpan.isText(name_a, name_o, name_n, "br")) || CharSpan.isText(name_a, name_o, name_n, "col")) || CharSpan.isText(name_a, name_o, name_n, "embed")) || CharSpan.isText(name_a, name_o, name_n, "hr")) || CharSpan.isText(name_a, name_o, name_n, "img")) || CharSpan.isText(name_a, name_o, name_n, "input")) || CharSpan.isText(name_a, name_o, name_n, "link")) || CharSpan.isText(name_a, name_o, name_n, "meta")) || CharSpan.isText(name_a, name_o, name_n, "param")) || CharSpan.isText(name_a, name_o, name_n, "source")) || CharSpan.isText(name_a, name_o, name_n, "track")) || CharSpan.isText(name_a, name_o, name_n, "wbr")) ? true : false;
	}

	static int textKind(Uint16List name_a, int name_o, int name_n) {
		return (CharSpan.isText(name_a, name_o, name_n, "script") || CharSpan.isText(name_a, name_o, name_n, "style")) ? 1 : ((CharSpan.isText(name_a, name_o, name_n, "textarea") || CharSpan.isText(name_a, name_o, name_n, "title")) ? 2 : 0);
	}

	static bool skipsLeadingNewline(Uint16List name_a, int name_o, int name_n) {
		return ((CharSpan.isText(name_a, name_o, name_n, "pre") || CharSpan.isText(name_a, name_o, name_n, "textarea")) || CharSpan.isText(name_a, name_o, name_n, "listing")) ? true : false;
	}

	static bool hasOptionalEnd(Uint16List name_a, int name_o, int name_n) {
		return ((((((((((((((((((CharSpan.isText(name_a, name_o, name_n, "html") || CharSpan.isText(name_a, name_o, name_n, "head")) || CharSpan.isText(name_a, name_o, name_n, "body")) || CharSpan.isText(name_a, name_o, name_n, "p")) || CharSpan.isText(name_a, name_o, name_n, "li")) || CharSpan.isText(name_a, name_o, name_n, "dt")) || CharSpan.isText(name_a, name_o, name_n, "dd")) || CharSpan.isText(name_a, name_o, name_n, "option")) || CharSpan.isText(name_a, name_o, name_n, "optgroup")) || CharSpan.isText(name_a, name_o, name_n, "td")) || CharSpan.isText(name_a, name_o, name_n, "th")) || CharSpan.isText(name_a, name_o, name_n, "tr")) || CharSpan.isText(name_a, name_o, name_n, "thead")) || CharSpan.isText(name_a, name_o, name_n, "tbody")) || CharSpan.isText(name_a, name_o, name_n, "tfoot")) || CharSpan.isText(name_a, name_o, name_n, "colgroup")) || CharSpan.isText(name_a, name_o, name_n, "caption")) || CharSpan.isText(name_a, name_o, name_n, "rt")) || CharSpan.isText(name_a, name_o, name_n, "rp")) ? true : false;
	}

	static bool endsBefore(Uint16List open_a, int open_o, int open_n, Uint16List start_a, int start_o, int start_n) {
		return CharSpan.isText(open_a, open_o, open_n, "p") ? HtmlReader.closesP(start_a, start_o, start_n) : (CharSpan.isText(open_a, open_o, open_n, "li") ? (CharSpan.isText(start_a, start_o, start_n, "li") ? true : false) : ((CharSpan.isText(open_a, open_o, open_n, "dt") || CharSpan.isText(open_a, open_o, open_n, "dd")) ? ((CharSpan.isText(start_a, start_o, start_n, "dt") || CharSpan.isText(start_a, start_o, start_n, "dd")) ? true : false) : (CharSpan.isText(open_a, open_o, open_n, "option") ? ((CharSpan.isText(start_a, start_o, start_n, "option") || CharSpan.isText(start_a, start_o, start_n, "optgroup")) ? true : false) : (CharSpan.isText(open_a, open_o, open_n, "optgroup") ? (CharSpan.isText(start_a, start_o, start_n, "optgroup") ? true : false) : ((CharSpan.isText(open_a, open_o, open_n, "td") || CharSpan.isText(open_a, open_o, open_n, "th")) ? ((((((CharSpan.isText(start_a, start_o, start_n, "td") || CharSpan.isText(start_a, start_o, start_n, "th")) || CharSpan.isText(start_a, start_o, start_n, "tr")) || CharSpan.isText(start_a, start_o, start_n, "thead")) || CharSpan.isText(start_a, start_o, start_n, "tbody")) || CharSpan.isText(start_a, start_o, start_n, "tfoot")) ? true : false) : (CharSpan.isText(open_a, open_o, open_n, "tr") ? ((((CharSpan.isText(start_a, start_o, start_n, "tr") || CharSpan.isText(start_a, start_o, start_n, "thead")) || CharSpan.isText(start_a, start_o, start_n, "tbody")) || CharSpan.isText(start_a, start_o, start_n, "tfoot")) ? true : false) : (((CharSpan.isText(open_a, open_o, open_n, "thead") || CharSpan.isText(open_a, open_o, open_n, "tbody")) || CharSpan.isText(open_a, open_o, open_n, "tfoot")) ? (((CharSpan.isText(start_a, start_o, start_n, "thead") || CharSpan.isText(start_a, start_o, start_n, "tbody")) || CharSpan.isText(start_a, start_o, start_n, "tfoot")) ? true : false) : (CharSpan.isText(open_a, open_o, open_n, "head") ? (CharSpan.isText(start_a, start_o, start_n, "body") ? true : false) : ((CharSpan.isText(open_a, open_o, open_n, "rt") || CharSpan.isText(open_a, open_o, open_n, "rp")) ? ((CharSpan.isText(start_a, start_o, start_n, "rt") || CharSpan.isText(start_a, start_o, start_n, "rp")) ? true : false) : false)))))))));
	}

	static bool closesP(Uint16List start_a, int start_o, int start_n) {
		return ((((((((((((((((((((((((((((((((((((CharSpan.isText(start_a, start_o, start_n, "address") || CharSpan.isText(start_a, start_o, start_n, "article")) || CharSpan.isText(start_a, start_o, start_n, "aside")) || CharSpan.isText(start_a, start_o, start_n, "blockquote")) || CharSpan.isText(start_a, start_o, start_n, "details")) || CharSpan.isText(start_a, start_o, start_n, "dialog")) || CharSpan.isText(start_a, start_o, start_n, "div")) || CharSpan.isText(start_a, start_o, start_n, "dl")) || CharSpan.isText(start_a, start_o, start_n, "fieldset")) || CharSpan.isText(start_a, start_o, start_n, "figcaption")) || CharSpan.isText(start_a, start_o, start_n, "figure")) || CharSpan.isText(start_a, start_o, start_n, "footer")) || CharSpan.isText(start_a, start_o, start_n, "form")) || CharSpan.isText(start_a, start_o, start_n, "h1")) || CharSpan.isText(start_a, start_o, start_n, "h2")) || CharSpan.isText(start_a, start_o, start_n, "h3")) || CharSpan.isText(start_a, start_o, start_n, "h4")) || CharSpan.isText(start_a, start_o, start_n, "h5")) || CharSpan.isText(start_a, start_o, start_n, "h6")) || CharSpan.isText(start_a, start_o, start_n, "header")) || CharSpan.isText(start_a, start_o, start_n, "hgroup")) || CharSpan.isText(start_a, start_o, start_n, "hr")) || CharSpan.isText(start_a, start_o, start_n, "main")) || CharSpan.isText(start_a, start_o, start_n, "menu")) || CharSpan.isText(start_a, start_o, start_n, "nav")) || CharSpan.isText(start_a, start_o, start_n, "ol")) || CharSpan.isText(start_a, start_o, start_n, "p")) || CharSpan.isText(start_a, start_o, start_n, "pre")) || CharSpan.isText(start_a, start_o, start_n, "section")) || CharSpan.isText(start_a, start_o, start_n, "table")) || CharSpan.isText(start_a, start_o, start_n, "ul")) || CharSpan.isText(start_a, start_o, start_n, "li")) || CharSpan.isText(start_a, start_o, start_n, "dt")) || CharSpan.isText(start_a, start_o, start_n, "dd")) || CharSpan.isText(start_a, start_o, start_n, "td")) || CharSpan.isText(start_a, start_o, start_n, "th")) || CharSpan.isText(start_a, start_o, start_n, "tr")) ? true : false;
	}
}
