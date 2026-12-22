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
		int t17863_o = text_o;
		int t17864_n = text_n;
		this.text_a = text_a;
		this._text_o = t17863_o;
		this._text_n = t17864_n;
		int t17865_o = tokens_o;
		int t17866_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t17865_o;
		this._tokens_n = t17866_n;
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
			int t17871_p = text.asSpan();
			Uint16List t17868_a = text._items ?? emptyU16;
			int t17869_o = t17871_p ~/ 67108864;
			int t17870_n = t17871_p % 67108864;
			XyChartLexer.lex(t17868_a, t17869_o, t17870_n, tokens);
			XyChartDocument document = XyChartDocument();
			int t17875_p = text.asSpan();
			Uint16List t17872_a = text._items ?? emptyU16;
			int t17873_o = t17875_p ~/ 67108864;
			int t17874_n = t17875_p % 67108864;
			int t17879_p = tokens.asSpan();
			List<XyChartToken?> t17876_a = tokens._items ?? (const <XyChartToken?>[]);
			int t17877_o = t17879_p ~/ 67108864;
			int t17878_n = t17879_p % 67108864;
			XyChartParser parser = XyChartParser.ofCharSpanXyChartTokenSpanDiagramParseContextXyChartDocument(t17872_a, t17873_o, t17874_n, t17876_a, t17877_o, t17878_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				List<XyChartStatement> t17881_l = document.statements;
				int t17885_p = parser._statements.asSpan();
				List<XyChartStatement?> t17882_a = parser._statements._items ?? (const <XyChartStatement?>[]);
				int t17883_o = t17885_p ~/ 67108864;
				int t17884_n = t17885_p % 67108864;
				for (int t17886_i = 0; t17886_i < t17884_n; t17886_i++) {
					t17881_l.add(t17882_a[t17883_o + t17886_i]!);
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
		int t17887_p;
		return (((t17887_p = this.peek) == 3) || (t17887_p == 4)) || (t17887_p == 2);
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
					int t17891_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t17888_a = this.text_a;
					int t17889_o = t17891_p ~/ 67108864;
					int t17890_n = t17891_p % 67108864;
					this._document.orientation = CharSpan.sequenceEqual(t17888_a, t17889_o, t17890_n, chars("horizontal"), 0, 10) ? 1 : 0;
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
		int t17892_s = this.peek;
		if (t17892_s == 7) {
			this.take();
			List<String?> title = List<String?>.filled(1, null);
			if (!this.parseText(title)) {
				return this.fail("'ALPHA', 'NUM', 'STR', 'MD_STR'");
			}
			this._document.diagramTitle = title[0]!;
			return true;
		} else if ((t17892_s == 13) || (t17892_s == 14)) {
			return this.parseAxis((this.take().kind == 13) ? 0 : 1);
		} else if ((t17892_s == 15) || (t17892_s == 16)) {
			return this.parsePlot((this.take().kind == 15) ? 0 : 1);
		} else if (t17892_s == 8) {
			this.take();
			if (this.peek != 9) {
				return this.fail("'acc_title_value'");
			}
			int t17896_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t17893_a = this.text_a;
			int t17894_o = t17896_p ~/ 67108864;
			int t17895_n = t17896_p % 67108864;
			int t17900_p = StateLexer.trim(t17893_a, t17894_o, t17895_n);
			Uint16List t17897_a = t17893_a;
			int t17898_o = t17900_p ~/ 67108864;
			int t17899_n = t17900_p % 67108864;
			this._document.accessibilityTitle = this.plain(t17897_a, t17898_o, t17899_n);
			return true;
		} else if (t17892_s == 10) {
			this.take();
			if (this.peek != 11) {
				return this.fail("'acc_descr_value'");
			}
			int t17904_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t17901_a = this.text_a;
			int t17902_o = t17904_p ~/ 67108864;
			int t17903_n = t17904_p % 67108864;
			int t17908_p = StateLexer.trim(t17901_a, t17902_o, t17903_n);
			Uint16List t17905_a = t17901_a;
			int t17906_o = t17908_p ~/ 67108864;
			int t17907_n = t17908_p % 67108864;
			this._document.accessibilityDescription = this.plain(t17905_a, t17906_o, t17907_n);
			return true;
		} else if (t17892_s == 12) {
			int t17912_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t17909_a = this.text_a;
			int t17910_o = t17912_p ~/ 67108864;
			int t17911_n = t17912_p % 67108864;
			int t17916_p = StateLexer.trim(t17909_a, t17910_o, t17911_n);
			Uint16List t17913_a = t17909_a;
			int t17914_o = t17916_p ~/ 67108864;
			int t17915_n = t17916_p % 67108864;
			this._document.accessibilityDescription = this.plain(t17913_a, t17914_o, t17915_n);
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
			int t17920_p = this._texts.asSpan();
			List<String?> t17917_a = this._texts._items ?? (const <String?>[]);
			int t17918_o = t17920_p ~/ 67108864;
			int t17919_n = t17920_p % 67108864;
			List<String?> categories_a = t17917_a;
			int categories_o = t17918_o + first;
			int categories_n = t17919_n - first;
			axis.categories = <String>[];
			List<String> t17921_l = axis.categories!;
			for (int t17922_i = 0; t17922_i < categories_n; t17922_i++) {
				t17921_l.add(categories_a[categories_o + t17922_i]!);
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
				int t17926_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t17923_a = this.text_a;
				int t17924_o = t17926_p ~/ 67108864;
				int t17925_n = t17926_p % 67108864;
				label = this.plain(t17923_a, t17924_o, t17925_n);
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
		int t17930_p = this._points.asSpan();
		List<XyChartPoint?> t17927_a = this._points._items ?? (const <XyChartPoint?>[]);
		int t17928_o = t17930_p ~/ 67108864;
		int t17929_n = t17930_p % 67108864;
		List<XyChartPoint?> points_a = t17927_a;
		int points_o = t17928_o + first;
		int points_n = t17929_n - first;
		List<XyChartPoint> list = <XyChartPoint>[];
		for (int t17931_i = 0; t17931_i < points_n; t17931_i++) {
			list.add(points_a[points_o + t17931_i]!);
		}
		this._points.truncate(first);
		this.count(1);
		XyChartPlot t17932_new = XyChartPlot(kind);
		t17932_new.title = titled ? title[0]! : null;
		t17932_new.points = list;
		this._statements.add(t17932_new);
		return true;
	}

	bool parseText(List<String?> text) {
		if (this.peek == 21) {
			int t17936_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t17933_a = this.text_a;
			int t17934_o = t17936_p ~/ 67108864;
			int t17935_n = t17936_p % 67108864;
			text[0] = this.plain(t17933_a, t17934_o, t17935_n);
			return true;
		}
		if (!this.current.isAlphaNum) {
			text[0] = "";
			return false;
		}
		XyChartToken token = this.take();
		if (!this.current.isAlphaNum) {
			int t17940_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t17937_a = this.text_a;
			int t17938_o = t17940_p ~/ 67108864;
			int t17939_n = t17940_p % 67108864;
			text[0] = String.fromCharCodes(t17937_a, t17938_o, t17938_o + t17939_n);
			return true;
		}
		this._scratch.truncate(0);
		int t17944_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t17941_a = this.text_a;
		int t17942_o = t17944_p ~/ 67108864;
		int t17943_n = t17944_p % 67108864;
		this._scratch.addRange(t17941_a, t17942_o, t17943_n);
		while (this.current.isAlphaNum) {
			int t17948_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t17945_a = this.text_a;
			int t17946_o = t17948_p ~/ 67108864;
			int t17947_n = t17948_p % 67108864;
			this._scratch.addRange(t17945_a, t17946_o, t17947_n);
		}
		int t17952_p = this._scratch.asSpan();
		Uint16List t17949_a = this._scratch._items ?? emptyU16;
		int t17950_o = t17952_p ~/ 67108864;
		int t17951_n = t17952_p % 67108864;
		text[0] = String.fromCharCodes(t17949_a, t17950_o, t17950_o + t17951_n);
		return true;
	}

	double number(XyChartToken token) {
		int t17956_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t17953_a = this.text_a;
		int t17954_o = t17956_p ~/ 67108864;
		int t17955_n = t17956_p % 67108864;
		return doubleParseSpan(t17953_a, t17954_o, t17955_n, 36);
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
		int t17960_p = this._scratch.asSpan();
		Uint16List t17957_a = this._scratch._items ?? emptyU16;
		int t17958_o = t17960_p ~/ 67108864;
		int t17959_n = t17960_p % 67108864;
		return String.fromCharCodes(t17957_a, t17958_o, t17958_o + t17959_n);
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
		(int, int) t17961_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t17961_t.$1;
		int column = t17961_t.$2;
		(int, int) t17962_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t17962_t.$1;
		String message = (token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._expected ?? ""}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33]), <String?>["End", "Error", "Eof", "Newline", "Semi", "XyChart", "ChartOrientation", "Title", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "XAxis", "YAxis", "Line", "Bar", "SquareBracesStart", "SquareBracesEnd", "ArrowDelimiter", "Number", "Str", "Comma", "Colon", "Alpha", "Num", "Plus", "EqualsSign", "Mult", "Brkt", "Underscore", "Dot", "Amp", "Minus"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t17963_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t17963_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
