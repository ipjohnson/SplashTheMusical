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
		int t13577_o = text_o;
		int t13578_n = text_n;
		this.text_a = text_a;
		this._text_o = t13577_o;
		this._text_n = t13578_n;
		int t13579_o = tokens_o;
		int t13580_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t13579_o;
		this._tokens_n = t13580_n;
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
			int t13585_p = text.asSpan();
			Uint16List t13582_a = text._items ?? emptyU16;
			int t13583_o = t13585_p ~/ 67108864;
			int t13584_n = t13585_p % 67108864;
			QuadrantLexer.lex(t13582_a, t13583_o, t13584_n, tokens);
			QuadrantDocument document = QuadrantDocument();
			int t13589_p = text.asSpan();
			Uint16List t13586_a = text._items ?? emptyU16;
			int t13587_o = t13589_p ~/ 67108864;
			int t13588_n = t13589_p % 67108864;
			int t13593_p = tokens.asSpan();
			List<QuadrantToken?> t13590_a = tokens._items ?? (const <QuadrantToken?>[]);
			int t13591_o = t13593_p ~/ 67108864;
			int t13592_n = t13593_p % 67108864;
			QuadrantParser parser = QuadrantParser.ofCharSpanQuadrantTokenSpanDiagramParseContextQuadrantDocument(t13586_a, t13587_o, t13588_n, t13590_a, t13591_o, t13592_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				List<QuadrantStatement> t13595_l = document.statements;
				int t13599_p = parser._statements.asSpan();
				List<QuadrantStatement?> t13596_a = parser._statements._items ?? (const <QuadrantStatement?>[]);
				int t13597_o = t13599_p ~/ 67108864;
				int t13598_n = t13599_p % 67108864;
				for (int t13600_i = 0; t13600_i < t13598_n; t13600_i++) {
					t13595_l.add(t13596_a[t13597_o + t13600_i]!);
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
			int t13601_p;
			if (!((((t13601_p = this.peek) == 3) || (t13601_p == 4)) || (t13601_p == 2))) {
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
		int t13602_s = token.kind;
		if (((t13602_s == 3) || (t13602_s == 4)) || (t13602_s == 2)) {
			return true;
		} else if (t13602_s == 7) {
			this.take();
			if (this.peek != 8) {
				return this.fail("'title_value'");
			}
			int t13606_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13603_a = this.text_a;
			int t13604_o = t13606_p ~/ 67108864;
			int t13605_n = t13606_p % 67108864;
			int t13610_p = StateLexer.trim(t13603_a, t13604_o, t13605_n);
			Uint16List t13607_a = t13603_a;
			int t13608_o = t13610_p ~/ 67108864;
			int t13609_n = t13610_p % 67108864;
			this._document.diagramTitle = this.plain(t13607_a, t13608_o, t13609_n);
			return true;
		} else if (t13602_s == 9) {
			this.take();
			if (this.peek != 10) {
				return this.fail("'acc_title_value'");
			}
			int t13614_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13611_a = this.text_a;
			int t13612_o = t13614_p ~/ 67108864;
			int t13613_n = t13614_p % 67108864;
			int t13618_p = StateLexer.trim(t13611_a, t13612_o, t13613_n);
			Uint16List t13615_a = t13611_a;
			int t13616_o = t13618_p ~/ 67108864;
			int t13617_n = t13618_p % 67108864;
			this._document.accessibilityTitle = this.plain(t13615_a, t13616_o, t13617_n);
			return true;
		} else if (t13602_s == 11) {
			this.take();
			if (this.peek != 12) {
				return this.fail("'acc_descr_value'");
			}
			int t13622_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13619_a = this.text_a;
			int t13620_o = t13622_p ~/ 67108864;
			int t13621_n = t13622_p % 67108864;
			int t13626_p = StateLexer.trim(t13619_a, t13620_o, t13621_n);
			Uint16List t13623_a = t13619_a;
			int t13624_o = t13626_p ~/ 67108864;
			int t13625_n = t13626_p % 67108864;
			this._document.accessibilityDescription = this.plain(t13623_a, t13624_o, t13625_n);
			return true;
		} else if (t13602_s == 13) {
			int t13630_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13627_a = this.text_a;
			int t13628_o = t13630_p ~/ 67108864;
			int t13629_n = t13630_p % 67108864;
			int t13634_p = StateLexer.trim(t13627_a, t13628_o, t13629_n);
			Uint16List t13631_a = t13627_a;
			int t13632_o = t13634_p ~/ 67108864;
			int t13633_n = t13634_p % 67108864;
			this._document.accessibilityDescription = this.plain(t13631_a, t13632_o, t13633_n);
			return true;
		} else if ((t13602_s == 14) || (t13602_s == 15)) {
			return this.parseAxis((token.kind == 14) ? 0 : 1);
		} else if (t13602_s == 17) {
			this.take();
			List<String?> label = List<String?>.filled(1, null);
			if (!this.parseText(label)) {
				return false;
			}
			this._statements.add(QuadrantLabel(token.value, label[0]!));
			return true;
		} else if (t13602_s == 18) {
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
		QuadrantAxis t13635_new = QuadrantAxis(axis, start[0]!);
		t13635_new.arrow = true;
		t13635_new.end = end[0];
		this._statements.add(t13635_new);
		return true;
	}

	bool parsePoint() {
		List<String?> text = List<String?>.filled(1, null);
		if (!this.parseText(text)) {
			return false;
		}
		String? className = null;
		if (this.peek == 21) {
			int t13639_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13636_a = this.text_a;
			int t13637_o = t13639_p ~/ 67108864;
			int t13638_n = t13639_p % 67108864;
			className = this._strings.getItem(this._strings.getOrAddCharSpan(t13636_a, t13637_o, t13638_n));
		}
		if (this.peek != 22) {
			return this.fail((className == null) ? "'point_start', 'class_name'" : "'point_start'");
		}
		this.take();
		if (this.peek != 23) {
			return this.fail("'point_x'");
		}
		int t13643_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t13640_a = this.text_a;
		int t13641_o = t13643_p ~/ 67108864;
		int t13642_n = t13643_p % 67108864;
		String x = String.fromCharCodes(t13640_a, t13641_o, t13641_o + t13642_n);
		if (this.peek != 24) {
			return this.fail("'point_y'");
		}
		int t13647_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t13644_a = this.text_a;
		int t13645_o = t13647_p ~/ 67108864;
		int t13646_n = t13647_p % 67108864;
		String y = String.fromCharCodes(t13644_a, t13645_o, t13645_o + t13646_n);
		List<List<String>?> styles = List<List<String>?>.filled(1, null);
		styles[0] = null;
		if (this.current.isStyleComponent && (!this.parseStyles(styles))) {
			return false;
		}
		QuadrantPoint point;
		if (styles[0] == null) {
			QuadrantPoint t13648_new = QuadrantPoint(text[0]!, x, y);
			t13648_new.className = className;
			point = t13648_new;
		} else {
			QuadrantPoint t13649_new = QuadrantPoint(text[0]!, x, y);
			t13649_new.className = className;
			t13649_new.styles = styles[0]!;
			point = t13649_new;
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
		int t13654_p = this._styles.asSpan();
		List<String?> t13651_a = this._styles._items ?? (const <String?>[]);
		int t13652_o = t13654_p ~/ 67108864;
		int t13653_n = t13654_p % 67108864;
		List<String?> items_a = t13651_a;
		int items_o = t13652_o + count;
		int items_n = t13653_n - count;
		styles[0] = <String>[];
		for (int t13655_i = 0; t13655_i < items_n; t13655_i++) {
			styles[0]!.add(items_a[items_o + t13655_i]!);
		}
		this._styles.truncate(count);
		return true;
	}

	bool parseText(List<String?> text) {
		text[0] = "";
		QuadrantToken first = this.current;
		int t13656_p;
		if (((t13656_p = first.kind) == 19) || (t13656_p == 20)) {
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
		int t13657_p = 0;
		return token.isAlphaNum || (((t13657_p = token.kind) == 19) || (t13657_p == 20));
	}

	String joined(int from, int to) {
		(Uint16List, int, int) t13661_r = this.joinedSpan(from, to);
		Uint16List t13658_a = t13661_r.$1;
		int t13659_o = t13661_r.$2;
		int t13660_n = t13661_r.$3;
		return this.plain(t13658_a, t13659_o, t13660_n);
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
			int t13665_p = StateLexer.trim(this.text_a, this._text_o + start, end - start);
			Uint16List t13662_a = this.text_a;
			int t13663_o = t13665_p ~/ 67108864;
			int t13664_n = t13665_p % 67108864;
			return (t13662_a, t13663_o, t13664_n);
		}
		this._scratch.truncate(0);
		List<QuadrantToken?> t13666_a = tokens_a;
		int t13667_o = tokens_o;
		int t13668_n = tokens_n;
		for (int t13669_i = 0; t13669_i < t13668_n; t13669_i++) {
			QuadrantToken token = t13666_a[t13667_o + t13669_i]!;
			{
				int t13673_p = token.text(this.text_a, this._text_o, this._text_n);
				Uint16List t13670_a = this.text_a;
				int t13671_o = t13673_p ~/ 67108864;
				int t13672_n = t13673_p % 67108864;
				this._scratch.addRange(t13670_a, t13671_o, t13672_n);
			}
		}
		int t13677_p = this._scratch.asSpan();
		Uint16List t13674_a = this._scratch._items ?? emptyU16;
		int t13675_o = t13677_p ~/ 67108864;
		int t13676_n = t13677_p % 67108864;
		int t13681_p = StateLexer.trim(t13674_a, t13675_o, t13676_n);
		Uint16List t13678_a = t13674_a;
		int t13679_o = t13681_p ~/ 67108864;
		int t13680_n = t13681_p % 67108864;
		return (t13678_a, t13679_o, t13680_n);
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		PooledChars restored = PooledChars.ofInt(text_n);
		try {
			FlowchartText.restore(text_a, text_o, text_n, restored);
			int t13686_p = restored.asSpan();
			Uint16List t13683_a = restored._items ?? emptyU16;
			int t13684_o = t13686_p ~/ 67108864;
			int t13685_n = t13686_p % 67108864;
			return String.fromCharCodes(t13683_a, t13684_o, t13684_o + t13685_n);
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
		(int, int) t13687_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t13687_t.$1;
		int column = t13687_t.$2;
		(int, int) t13688_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t13688_t.$1;
		String? t13689_p;
		String message = this._styleError ?? ((token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t13689_p = this._expected) != null) && (t13689_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38]), <String?>["End", "Error", "Eof", "Newline", "Semi", "Space", "Quadrant", "Title", "TitleValue", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "XAxis", "YAxis", "AxisTextDelimiter", "QuadrantN", "ClassDef", "Str", "MdStr", "ClassName", "PointStart", "PointX", "PointY", "Alpha", "UnicodeText", "Colon", "Plus", "Comma", "EqualsSign", "Mult", "Brkt", "Underscore", "Dot", "Amp", "Minus", "Num", "Punctuation"])}'");
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t13691_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t13691_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
