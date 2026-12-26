// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<XyChartToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late XyChartDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _expected = null;
	int _errorAt = 0;
	int _elements = 0;
	bool _header = false;
	PooledList<XyChartStatement> _statements = PooledList<XyChartStatement>();
	PooledList<String> _texts = PooledList<String>();
	PooledList<XyChartPoint> _points = PooledList<XyChartPoint>();
	PooledChars _scratch = PooledChars();

	XyChartParser.ofCharSpanXyChartTokenSpanDiagramParseContextXyChartDocument(Uint16List text_a, int text_o, int text_n, List<XyChartToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, XyChartDocument document) {
		int t18030_o = text_o;
		int t18031_n = text_n;
		this.text_a = text_a;
		this._text_o = t18030_o;
		this._text_n = t18031_n;
		int t18032_o = tokens_o;
		int t18033_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t18032_o;
		this._tokens_n = t18033_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanResourceLimits(text_a, text_o, text_n, context.limits);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	XyChartParser();

	XyChartParser._copy(XyChartParser other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this.tokens_a = other.tokens_a;
		this._tokens_o = other._tokens_o;
		this._tokens_n = other._tokens_n;
		this._document = other._document;
		this._guard = other._guard.copy();
		this._cursor = other._cursor.copy();
		this._at = other._at;
		this._expected = other._expected;
		this._errorAt = other._errorAt;
		this._elements = other._elements;
		this._header = other._header;
		this._statements = other._statements.copy();
		this._texts = other._texts.copy();
		this._points = other._points.copy();
		this._scratch = other._scratch.copy();
	}

	XyChartParser copy() {
		return XyChartParser._copy(this);
	}

	static XyChartDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<XyChartToken> tokens = PooledList<XyChartToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t18038_p = text.asSpan();
			Uint16List t18035_a = text._items ?? emptyU16;
			int t18036_o = t18038_p ~/ 67108864;
			int t18037_n = t18038_p % 67108864;
			XyChartLexer.lex(t18035_a, t18036_o, t18037_n, tokens);
			XyChartDocument document = XyChartDocument();
			int t18042_p = text.asSpan();
			Uint16List t18039_a = text._items ?? emptyU16;
			int t18040_o = t18042_p ~/ 67108864;
			int t18041_n = t18042_p % 67108864;
			int t18046_p = tokens.asSpan();
			List<XyChartToken?> t18043_a = tokens._items ?? (const <XyChartToken?>[]);
			int t18044_o = t18046_p ~/ 67108864;
			int t18045_n = t18046_p % 67108864;
			XyChartParser parser = XyChartParser.ofCharSpanXyChartTokenSpanDiagramParseContextXyChartDocument(t18039_a, t18040_o, t18041_n, t18043_a, t18044_o, t18045_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				List<XyChartStatement> t18048_l = document.statements;
				int t18052_p = parser._statements.asSpan();
				List<XyChartStatement?> t18049_a = parser._statements._items ?? (const <XyChartStatement?>[]);
				int t18050_o = t18052_p ~/ 67108864;
				int t18051_n = t18052_p % 67108864;
				for (int t18053_i = 0; t18053_i < t18051_n; t18053_i++) {
					t18048_l.add(t18049_a[t18050_o + t18053_i]!);
				}
				return document;
			} finally {
				parser.dispose();
			}
		} finally {
			text.dispose();
			tokens.dispose();
		}
	}

	void dispose() {
		this._statements.dispose();
		this._texts.dispose();
		this._points.dispose();
		this._scratch.dispose();
	}

	XyChartToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	bool get atEol {
		int t18054_p;
		return (((t18054_p = this.peek) == 3) || (t18054_p == 4)) || (t18054_p == 2);
	}

	XyChartToken take() {
		XyChartToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		while (true) {
			if (this.atEol) {
				this.take();
			} else if (this.peek == 5) {
				XyChartToken header = this.take();
				if (!this._header) {
					this._header = true;
					this._document.beta = header.length == "xychart-beta".length;
				}
				if (this.peek == 6) {
					int t18058_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t18055_a = this.text_a;
					int t18056_o = t18058_p ~/ 67108864;
					int t18057_n = t18058_p % 67108864;
					this._document.orientation = CharSpan.sequenceEqual(t18055_a, t18056_o, t18057_n, chars("horizontal"), 0, 10) ? 1 : 0;
				}
			} else {
				break;
			}
		}
		while (this.peek != 0) {
			if (!this.parseStatement()) {
				return false;
			}
			while (this.atEol) {
				this.take();
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
		return true;
	}

	bool parseStatement() {
		int t18059_s = this.peek;
		if (t18059_s == 7) {
			this.take();
			List<String?> title = List<String?>.filled(1, null);
			if (!this.parseText(title)) {
				return this.fail("'ALPHA', 'NUM', 'STR', 'MD_STR'");
			}
			this._document.diagramTitle = title[0]!;
			return true;
		} else if ((t18059_s == 13) || (t18059_s == 14)) {
			return this.parseAxis((this.take().kind == 13) ? 0 : 1);
		} else if ((t18059_s == 15) || (t18059_s == 16)) {
			return this.parsePlot((this.take().kind == 15) ? 0 : 1);
		} else if (t18059_s == 8) {
			this.take();
			if (this.peek != 9) {
				return this.fail("'acc_title_value'");
			}
			int t18063_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t18060_a = this.text_a;
			int t18061_o = t18063_p ~/ 67108864;
			int t18062_n = t18063_p % 67108864;
			int t18067_p = StateLexer.trim(t18060_a, t18061_o, t18062_n);
			Uint16List t18064_a = t18060_a;
			int t18065_o = t18067_p ~/ 67108864;
			int t18066_n = t18067_p % 67108864;
			this._document.accessibilityTitle = this.plain(t18064_a, t18065_o, t18066_n);
			return true;
		} else if (t18059_s == 10) {
			this.take();
			if (this.peek != 11) {
				return this.fail("'acc_descr_value'");
			}
			int t18071_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t18068_a = this.text_a;
			int t18069_o = t18071_p ~/ 67108864;
			int t18070_n = t18071_p % 67108864;
			int t18075_p = StateLexer.trim(t18068_a, t18069_o, t18070_n);
			Uint16List t18072_a = t18068_a;
			int t18073_o = t18075_p ~/ 67108864;
			int t18074_n = t18075_p % 67108864;
			this._document.accessibilityDescription = this.plain(t18072_a, t18073_o, t18074_n);
			return true;
		} else if (t18059_s == 12) {
			int t18079_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t18076_a = this.text_a;
			int t18077_o = t18079_p ~/ 67108864;
			int t18078_n = t18079_p % 67108864;
			int t18083_p = StateLexer.trim(t18076_a, t18077_o, t18078_n);
			Uint16List t18080_a = t18076_a;
			int t18081_o = t18083_p ~/ 67108864;
			int t18082_n = t18083_p % 67108864;
			this._document.accessibilityDescription = this.plain(t18080_a, t18081_o, t18082_n);
			return true;
		} else {
			return this.fail("'title', 'X_AXIS', 'Y_AXIS', 'LINE', 'BAR', 'acc_title', 'acc_descr', 'acc_descr_multiline_value'");
		}
	}

	bool parseAxis(int kind) {
		XyChartAxis axis = XyChartAxis(kind);
		List<String?> title = List<String?>.filled(1, null);
		bool titled = this.parseText(title);
		if (titled) {
			axis.title = title[0]!;
		}
		if ((kind == 0) && (this.peek == 17)) {
			this.take();
			int first = this._texts.count;
			while (true) {
				List<String?> category = List<String?>.filled(1, null);
				if (!this.parseText(category)) {
					return this.fail("'ALPHA', 'NUM', 'STR', 'MD_STR'");
				}
				this._texts.add(category[0]!);
				this.count(1);
				if (this.peek == 22) {
					this.take();
					continue;
				}
				if (this.peek != 18) {
					return this.fail("'COMMA', 'SQUARE_BRACES_END'");
				}
				this.take();
				break;
			}
			int t18087_p = this._texts.asSpan();
			List<String?> t18084_a = this._texts._items ?? (const <String?>[]);
			int t18085_o = t18087_p ~/ 67108864;
			int t18086_n = t18087_p % 67108864;
			List<String?> categories_a = t18084_a;
			int categories_o = t18085_o + first;
			int categories_n = t18086_n - first;
			axis.categories = <String>[];
			List<String> t18088_l = axis.categories!;
			for (int t18089_i = 0; t18089_i < categories_n; t18089_i++) {
				t18088_l.add(categories_a[categories_o + t18089_i]!);
			}
			this._texts.truncate(first);
		} else if (this.peek == 20) {
			double min = this.number(this.take());
			if (this.peek != 19) {
				return this.fail("'ARROW_DELIMITER'");
			}
			this.take();
			if (this.peek != 20) {
				return this.fail("'NUMBER_WITH_DECIMAL'");
			}
			axis.range = XyChartRange.ofDoubleDouble(min, this.number(this.take()));
		} else if (!titled) {
			return this.fail((kind == 0) ? "'SQUARE_BRACES_START', 'NUMBER_WITH_DECIMAL', 'ALPHA', 'NUM', 'STR', 'MD_STR'" : "'NUMBER_WITH_DECIMAL', 'ALPHA', 'NUM', 'STR', 'MD_STR'");
		}
		this.count(1);
		this._statements.add(axis);
		return true;
	}

	bool parsePlot(int kind) {
		List<String?> title = List<String?>.filled(1, null);
		bool titled = this.parseText(title);
		if (this.peek != 17) {
			return this.fail("'SQUARE_BRACES_START'");
		}
		this.take();
		int first = this._points.count;
		while (true) {
			if (this.peek != 20) {
				return this.fail("'NUMBER_WITH_DECIMAL'");
			}
			double value = this.number(this.take());
			String? label = null;
			if (this.peek == 21) {
				int t18093_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t18090_a = this.text_a;
				int t18091_o = t18093_p ~/ 67108864;
				int t18092_n = t18093_p % 67108864;
				label = this.plain(t18090_a, t18091_o, t18092_n);
			}
			this._points.add(XyChartPoint.ofDoubleString(value, label));
			this.count(1);
			if (this.peek == 22) {
				this.take();
				continue;
			}
			if (this.peek != 18) {
				return this.fail("'COMMA', 'SQUARE_BRACES_END'");
			}
			this.take();
			break;
		}
		int t18097_p = this._points.asSpan();
		List<XyChartPoint?> t18094_a = this._points._items ?? (const <XyChartPoint?>[]);
		int t18095_o = t18097_p ~/ 67108864;
		int t18096_n = t18097_p % 67108864;
		List<XyChartPoint?> points_a = t18094_a;
		int points_o = t18095_o + first;
		int points_n = t18096_n - first;
		List<XyChartPoint> list = <XyChartPoint>[];
		for (int t18098_i = 0; t18098_i < points_n; t18098_i++) {
			list.add(points_a[points_o + t18098_i]!);
		}
		this._points.truncate(first);
		this.count(1);
		XyChartPlot t18099_new = XyChartPlot(kind);
		t18099_new.title = titled ? title[0]! : null;
		t18099_new.points = list;
		this._statements.add(t18099_new);
		return true;
	}

	bool parseText(List<String?> text) {
		if (this.peek == 21) {
			int t18103_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t18100_a = this.text_a;
			int t18101_o = t18103_p ~/ 67108864;
			int t18102_n = t18103_p % 67108864;
			text[0] = this.plain(t18100_a, t18101_o, t18102_n);
			return true;
		}
		if (!this.current.isAlphaNum) {
			text[0] = "";
			return false;
		}
		XyChartToken token = this.take();
		if (!this.current.isAlphaNum) {
			int t18107_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t18104_a = this.text_a;
			int t18105_o = t18107_p ~/ 67108864;
			int t18106_n = t18107_p % 67108864;
			text[0] = String.fromCharCodes(t18104_a, t18105_o, t18105_o + t18106_n);
			return true;
		}
		this._scratch.truncate(0);
		int t18111_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t18108_a = this.text_a;
		int t18109_o = t18111_p ~/ 67108864;
		int t18110_n = t18111_p % 67108864;
		this._scratch.addRange(t18108_a, t18109_o, t18110_n);
		while (this.current.isAlphaNum) {
			int t18115_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t18112_a = this.text_a;
			int t18113_o = t18115_p ~/ 67108864;
			int t18114_n = t18115_p % 67108864;
			this._scratch.addRange(t18112_a, t18113_o, t18114_n);
		}
		int t18119_p = this._scratch.asSpan();
		Uint16List t18116_a = this._scratch._items ?? emptyU16;
		int t18117_o = t18119_p ~/ 67108864;
		int t18118_n = t18119_p % 67108864;
		text[0] = String.fromCharCodes(t18116_a, t18117_o, t18117_o + t18118_n);
		return true;
	}

	double number(XyChartToken token) {
		int t18123_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t18120_a = this.text_a;
		int t18121_o = t18123_p ~/ 67108864;
		int t18122_n = t18123_p % 67108864;
		return doubleParseSpan(t18120_a, t18121_o, t18122_n, 36);
	}

	void count(int elements) {
		this._elements += elements;
		this._guard.elements(this._elements, this._cursor);
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t18127_p = this._scratch.asSpan();
		Uint16List t18124_a = this._scratch._items ?? emptyU16;
		int t18125_o = t18127_p ~/ 67108864;
		int t18126_n = t18127_p % 67108864;
		return String.fromCharCodes(t18124_a, t18125_o, t18125_o + t18126_n);
	}

	bool fail(String expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected;
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		XyChartToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t18128_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t18128_t.$1;
		int column = t18128_t.$2;
		(int, int) t18129_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t18129_t.$1;
		String message = (token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._expected ?? ""}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33]), <String?>["End", "Error", "Eof", "Newline", "Semi", "XyChart", "ChartOrientation", "Title", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "XAxis", "YAxis", "Line", "Bar", "SquareBracesStart", "SquareBracesEnd", "ArrowDelimiter", "Number", "Str", "Comma", "Colon", "Alpha", "Num", "Plus", "EqualsSign", "Mult", "Brkt", "Underscore", "Dot", "Amp", "Minus"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t18130_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t18130_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
