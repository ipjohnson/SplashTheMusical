// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<QuadrantToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late QuadrantDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _expected = null;
	int _errorAt = 0;
	String? _styleError = null;
	PooledStringTable _strings = PooledStringTable();
	PooledList<QuadrantStatement> _statements = PooledList<QuadrantStatement>();
	PooledList<String> _styles = PooledList<String>();
	PooledChars _scratch = PooledChars();

	QuadrantParser.ofCharSpanQuadrantTokenSpanDiagramParseContextQuadrantDocument(Uint16List text_a, int text_o, int text_n, List<QuadrantToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, QuadrantDocument document) {
		int t13746_o = text_o;
		int t13747_n = text_n;
		this.text_a = text_a;
		this._text_o = t13746_o;
		this._text_n = t13747_n;
		int t13748_o = tokens_o;
		int t13749_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t13748_o;
		this._tokens_n = t13749_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	QuadrantParser();

	QuadrantParser._copy(QuadrantParser other) {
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
		this._styleError = other._styleError;
		this._strings = other._strings.copy();
		this._statements = other._statements.copy();
		this._styles = other._styles.copy();
		this._scratch = other._scratch.copy();
	}

	QuadrantParser copy() {
		return QuadrantParser._copy(this);
	}

	static QuadrantDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<QuadrantToken> tokens = PooledList<QuadrantToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t13754_p = text.asSpan();
			Uint16List t13751_a = text._items ?? emptyU16;
			int t13752_o = t13754_p ~/ 67108864;
			int t13753_n = t13754_p % 67108864;
			QuadrantLexer.lex(t13751_a, t13752_o, t13753_n, tokens);
			QuadrantDocument document = QuadrantDocument();
			int t13758_p = text.asSpan();
			Uint16List t13755_a = text._items ?? emptyU16;
			int t13756_o = t13758_p ~/ 67108864;
			int t13757_n = t13758_p % 67108864;
			int t13762_p = tokens.asSpan();
			List<QuadrantToken?> t13759_a = tokens._items ?? (const <QuadrantToken?>[]);
			int t13760_o = t13762_p ~/ 67108864;
			int t13761_n = t13762_p % 67108864;
			QuadrantParser parser = QuadrantParser.ofCharSpanQuadrantTokenSpanDiagramParseContextQuadrantDocument(t13755_a, t13756_o, t13757_n, t13759_a, t13760_o, t13761_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				List<QuadrantStatement> t13764_l = document.statements;
				int t13768_p = parser._statements.asSpan();
				List<QuadrantStatement?> t13765_a = parser._statements._items ?? (const <QuadrantStatement?>[]);
				int t13766_o = t13768_p ~/ 67108864;
				int t13767_n = t13768_p % 67108864;
				for (int t13769_i = 0; t13769_i < t13767_n; t13769_i++) {
					t13764_l.add(t13765_a[t13766_o + t13769_i]!);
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
		this._strings.dispose();
		this._statements.dispose();
		this._styles.dispose();
		this._scratch.dispose();
	}

	QuadrantToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	QuadrantToken take() {
		QuadrantToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		if (this.peek != 6) {
			return this.fail("'QUADRANT'");
		}
		this.take();
		while (this.peek != 0) {
			if (!this.parseStatement()) {
				return false;
			}
			int t13770_p;
			if (!((((t13770_p = this.peek) == 3) || (t13770_p == 4)) || (t13770_p == 2))) {
				return this.fail("'NEWLINE', 'SEMI', 'EOF'");
			}
			this.take();
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
		return true;
	}

	bool parseStatement() {
		while (this.peek == 5) {
			this.take();
		}
		QuadrantToken token = this.current;
		int t13771_s = token.kind;
		if (((t13771_s == 3) || (t13771_s == 4)) || (t13771_s == 2)) {
			return true;
		} else if (t13771_s == 7) {
			this.take();
			if (this.peek != 8) {
				return this.fail("'title_value'");
			}
			int t13775_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13772_a = this.text_a;
			int t13773_o = t13775_p ~/ 67108864;
			int t13774_n = t13775_p % 67108864;
			int t13779_p = StateLexer.trim(t13772_a, t13773_o, t13774_n);
			Uint16List t13776_a = t13772_a;
			int t13777_o = t13779_p ~/ 67108864;
			int t13778_n = t13779_p % 67108864;
			this._document.diagramTitle = this.plain(t13776_a, t13777_o, t13778_n);
			return true;
		} else if (t13771_s == 9) {
			this.take();
			if (this.peek != 10) {
				return this.fail("'acc_title_value'");
			}
			int t13783_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13780_a = this.text_a;
			int t13781_o = t13783_p ~/ 67108864;
			int t13782_n = t13783_p % 67108864;
			int t13787_p = StateLexer.trim(t13780_a, t13781_o, t13782_n);
			Uint16List t13784_a = t13780_a;
			int t13785_o = t13787_p ~/ 67108864;
			int t13786_n = t13787_p % 67108864;
			this._document.accessibilityTitle = this.plain(t13784_a, t13785_o, t13786_n);
			return true;
		} else if (t13771_s == 11) {
			this.take();
			if (this.peek != 12) {
				return this.fail("'acc_descr_value'");
			}
			int t13791_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13788_a = this.text_a;
			int t13789_o = t13791_p ~/ 67108864;
			int t13790_n = t13791_p % 67108864;
			int t13795_p = StateLexer.trim(t13788_a, t13789_o, t13790_n);
			Uint16List t13792_a = t13788_a;
			int t13793_o = t13795_p ~/ 67108864;
			int t13794_n = t13795_p % 67108864;
			this._document.accessibilityDescription = this.plain(t13792_a, t13793_o, t13794_n);
			return true;
		} else if (t13771_s == 13) {
			int t13799_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13796_a = this.text_a;
			int t13797_o = t13799_p ~/ 67108864;
			int t13798_n = t13799_p % 67108864;
			int t13803_p = StateLexer.trim(t13796_a, t13797_o, t13798_n);
			Uint16List t13800_a = t13796_a;
			int t13801_o = t13803_p ~/ 67108864;
			int t13802_n = t13803_p % 67108864;
			this._document.accessibilityDescription = this.plain(t13800_a, t13801_o, t13802_n);
			return true;
		} else if ((t13771_s == 14) || (t13771_s == 15)) {
			return this.parseAxis((token.kind == 14) ? 0 : 1);
		} else if (t13771_s == 17) {
			this.take();
			List<String?> label = List<String?>.filled(1, null);
			if (!this.parseText(label)) {
				return false;
			}
			this._statements.add(QuadrantLabel(token.value, label[0]!));
			return true;
		} else if (t13771_s == 18) {
			return this.parseClassDef();
		} else {
			return QuadrantParser.startsText(token) ? this.parsePoint() : this.fail("a statement");
		}
	}

	bool parseAxis(int axis) {
		this.take();
		List<String?> start = List<String?>.filled(1, null);
		if (!this.parseText(start)) {
			return false;
		}
		if (this.peek != 16) {
			this._statements.add(QuadrantAxis(axis, start[0]!));
			return true;
		}
		this.take();
		List<String?> end = List<String?>.filled(1, null);
		end[0] = null;
		if (QuadrantParser.startsText(this.current) && (!this.parseText(end))) {
			return false;
		}
		QuadrantAxis t13804_new = QuadrantAxis(axis, start[0]!);
		t13804_new.arrow = true;
		t13804_new.end = end[0];
		this._statements.add(t13804_new);
		return true;
	}

	bool parsePoint() {
		List<String?> text = List<String?>.filled(1, null);
		if (!this.parseText(text)) {
			return false;
		}
		String? className = null;
		if (this.peek == 21) {
			int t13808_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13805_a = this.text_a;
			int t13806_o = t13808_p ~/ 67108864;
			int t13807_n = t13808_p % 67108864;
			className = this._strings.getItem(this._strings.getOrAddCharSpan(t13805_a, t13806_o, t13807_n));
		}
		if (this.peek != 22) {
			return this.fail((className == null) ? "'point_start', 'class_name'" : "'point_start'");
		}
		this.take();
		if (this.peek != 23) {
			return this.fail("'point_x'");
		}
		int t13812_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t13809_a = this.text_a;
		int t13810_o = t13812_p ~/ 67108864;
		int t13811_n = t13812_p % 67108864;
		String x = String.fromCharCodes(t13809_a, t13810_o, t13810_o + t13811_n);
		if (this.peek != 24) {
			return this.fail("'point_y'");
		}
		int t13816_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t13813_a = this.text_a;
		int t13814_o = t13816_p ~/ 67108864;
		int t13815_n = t13816_p % 67108864;
		String y = String.fromCharCodes(t13813_a, t13814_o, t13814_o + t13815_n);
		List<List<String>?> styles = List<List<String>?>.filled(1, null);
		styles[0] = null;
		if (this.current.isStyleComponent && (!this.parseStyles(styles))) {
			return false;
		}
		QuadrantPoint point;
		if (styles[0] == null) {
			QuadrantPoint t13817_new = QuadrantPoint(text[0]!, x, y);
			t13817_new.className = className;
			point = t13817_new;
		} else {
			QuadrantPoint t13818_new = QuadrantPoint(text[0]!, x, y);
			t13818_new.className = className;
			t13818_new.styles = styles[0]!;
			point = t13818_new;
		}
		this._statements.add(point);
		return true;
	}

	bool parseClassDef() {
		this.take();
		if (this.peek != 5) {
			return this.fail("'SPACE'");
		}
		this.take();
		if (!this.current.isIdStringToken) {
			return this.fail("an id");
		}
		int from = this._at;
		while (this.current.isIdStringToken) {
			this.take();
		}
		String name = this.joined(from, this._at);
		if (this.peek != 5) {
			return this.fail("'SPACE'");
		}
		this.take();
		if (!this.current.isStyleComponent) {
			return this.fail("a style");
		}
		List<List<String>?> styles = List<List<String>?>.filled(1, null);
		if (!this.parseStyles(styles)) {
			return false;
		}
		this._statements.add(QuadrantClassDef(name, styles[0]!));
		return true;
	}

	bool parseStyles(List<List<String>?> styles) {
		styles[0] = null;
		int count = this._styles.count;
		while (true) {
			if (!this.current.isStyleComponent) {
				this._styles.truncate(count);
				return this.fail("a style");
			}
			int from = this._at;
			while (this.current.isStyleComponent) {
				this.take();
			}
			(Uint16List, int, int) style_r = this.joinedSpan(from, this._at);
			Uint16List style_a = style_r.$1;
			int style_o = style_r.$2;
			int style_n = style_r.$3;
			String? error = null;
			if ((error = QuadrantDb.styleError(style_a, style_o, style_n)) != null) {
				this._styleError = error!;
				this._styles.truncate(count);
				return this.fail(null);
			}
			this._styles.add(this._strings.getItem(this._strings.getOrAddCharSpan(style_a, style_o, style_n)));
			if (this.peek != 29) {
				break;
			}
			this.take();
		}
		int t13823_p = this._styles.asSpan();
		List<String?> t13820_a = this._styles._items ?? (const <String?>[]);
		int t13821_o = t13823_p ~/ 67108864;
		int t13822_n = t13823_p % 67108864;
		List<String?> items_a = t13820_a;
		int items_o = t13821_o + count;
		int items_n = t13822_n - count;
		styles[0] = <String>[];
		for (int t13824_i = 0; t13824_i < items_n; t13824_i++) {
			styles[0]!.add(items_a[items_o + t13824_i]!);
		}
		this._styles.truncate(count);
		return true;
	}

	bool parseText(List<String?> text) {
		text[0] = "";
		QuadrantToken first = this.current;
		int t13825_p;
		if (((t13825_p = first.kind) == 19) || (t13825_p == 20)) {
			this.take();
		} else if (first.isAlphaNum) {
			this.take();
		} else {
			return this.fail("a text");
		}
		int from = this._at - 1;
		while (this.current.isTextPart) {
			this.take();
		}
		text[0] = this.joined(from, this._at);
		return true;
	}

	static bool startsText(QuadrantToken token) {
		int t13826_p = 0;
		return token.isAlphaNum || (((t13826_p = token.kind) == 19) || (t13826_p == 20));
	}

	String joined(int from, int to) {
		(Uint16List, int, int) t13830_r = this.joinedSpan(from, to);
		Uint16List t13827_a = t13830_r.$1;
		int t13828_o = t13830_r.$2;
		int t13829_n = t13830_r.$3;
		return this.plain(t13827_a, t13828_o, t13829_n);
	}

	(Uint16List, int, int) joinedSpan(int from, int to) {
		List<QuadrantToken?> tokens_a = this.tokens_a;
		int tokens_o = this._tokens_o + from;
		int tokens_n = to - from;
		int start = tokens_a[tokens_o]!.start;
		int end = tokens_a[tokens_o + (tokens_n - 1)]!.start + tokens_a[tokens_o + (tokens_n - 1)]!.length;
		bool contiguous = true;
		for (int i = 1; (i < tokens_n) && contiguous; i++) {
			contiguous = tokens_a[tokens_o + i]!.start == (tokens_a[tokens_o + (i - 1)]!.start + tokens_a[tokens_o + (i - 1)]!.length);
		}
		if (contiguous) {
			int t13834_p = StateLexer.trim(this.text_a, this._text_o + start, end - start);
			Uint16List t13831_a = this.text_a;
			int t13832_o = t13834_p ~/ 67108864;
			int t13833_n = t13834_p % 67108864;
			return (t13831_a, t13832_o, t13833_n);
		}
		this._scratch.truncate(0);
		List<QuadrantToken?> t13835_a = tokens_a;
		int t13836_o = tokens_o;
		int t13837_n = tokens_n;
		for (int t13838_i = 0; t13838_i < t13837_n; t13838_i++) {
			QuadrantToken token = t13835_a[t13836_o + t13838_i]!;
			{
				int t13842_p = token.text(this.text_a, this._text_o, this._text_n);
				Uint16List t13839_a = this.text_a;
				int t13840_o = t13842_p ~/ 67108864;
				int t13841_n = t13842_p % 67108864;
				this._scratch.addRange(t13839_a, t13840_o, t13841_n);
			}
		}
		int t13846_p = this._scratch.asSpan();
		Uint16List t13843_a = this._scratch._items ?? emptyU16;
		int t13844_o = t13846_p ~/ 67108864;
		int t13845_n = t13846_p % 67108864;
		int t13850_p = StateLexer.trim(t13843_a, t13844_o, t13845_n);
		Uint16List t13847_a = t13843_a;
		int t13848_o = t13850_p ~/ 67108864;
		int t13849_n = t13850_p % 67108864;
		return (t13847_a, t13848_o, t13849_n);
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		PooledChars restored = PooledChars.ofInt(text_n);
		try {
			FlowchartText.restore(text_a, text_o, text_n, restored);
			int t13855_p = restored.asSpan();
			Uint16List t13852_a = restored._items ?? emptyU16;
			int t13853_o = t13855_p ~/ 67108864;
			int t13854_n = t13855_p % 67108864;
			return String.fromCharCodes(t13852_a, t13853_o, t13853_o + t13854_n);
		} finally {
			restored.dispose();
		}
	}

	bool fail(String? expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected ?? "";
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		QuadrantToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t13856_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t13856_t.$1;
		int column = t13856_t.$2;
		(int, int) t13857_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t13857_t.$1;
		String? t13858_p;
		String message = this._styleError ?? ((token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t13858_p = this._expected) != null) && (t13858_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38]), <String?>["End", "Error", "Eof", "Newline", "Semi", "Space", "Quadrant", "Title", "TitleValue", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "XAxis", "YAxis", "AxisTextDelimiter", "QuadrantN", "ClassDef", "Str", "MdStr", "ClassName", "PointStart", "PointX", "PointY", "Alpha", "UnicodeText", "Colon", "Plus", "Comma", "EqualsSign", "Mult", "Brkt", "Underscore", "Dot", "Amp", "Minus", "Num", "Punctuation"])}'");
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t13860_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t13860_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
