// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<JourneyToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late JourneyDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _expected = null;
	int _errorAt = 0;
	PooledStringTable _strings = PooledStringTable();
	PooledList<JourneyStatement> _statements = PooledList<JourneyStatement>();
	PooledList<String> _people = PooledList<String>();
	PooledChars _scratch = PooledChars();
	JourneyToken _title = JourneyToken();
	JourneyToken _accTitle = JourneyToken();
	JourneyToken _accDescr = JourneyToken();

	JourneyParser.ofCharSpanJourneyTokenSpanDiagramParseContextJourneyDocument(Uint16List text_a, int text_o, int text_n, List<JourneyToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, JourneyDocument document) {
		int t12674_o = text_o;
		int t12675_n = text_n;
		this.text_a = text_a;
		this._text_o = t12674_o;
		this._text_n = t12675_n;
		int t12676_o = tokens_o;
		int t12677_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t12676_o;
		this._tokens_n = t12677_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	JourneyParser();

	JourneyParser._copy(JourneyParser other) {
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
		this._strings = other._strings.copy();
		this._statements = other._statements.copy();
		this._people = other._people.copy();
		this._scratch = other._scratch.copy();
		this._title = other._title;
		this._accTitle = other._accTitle;
		this._accDescr = other._accDescr;
	}

	JourneyParser copy() {
		return JourneyParser._copy(this);
	}

	static JourneyDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<JourneyToken> tokens = PooledList<JourneyToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t12682_p = text.asSpan();
			Uint16List t12679_a = text._items ?? emptyU16;
			int t12680_o = t12682_p ~/ 67108864;
			int t12681_n = t12682_p % 67108864;
			JourneyLexer.lex(t12679_a, t12680_o, t12681_n, tokens);
			JourneyDocument document = JourneyDocument();
			int t12686_p = text.asSpan();
			Uint16List t12683_a = text._items ?? emptyU16;
			int t12684_o = t12686_p ~/ 67108864;
			int t12685_n = t12686_p % 67108864;
			int t12690_p = tokens.asSpan();
			List<JourneyToken?> t12687_a = tokens._items ?? (const <JourneyToken?>[]);
			int t12688_o = t12690_p ~/ 67108864;
			int t12689_n = t12690_p % 67108864;
			JourneyParser parser = JourneyParser.ofCharSpanJourneyTokenSpanDiagramParseContextJourneyDocument(t12683_a, t12684_o, t12685_n, t12687_a, t12688_o, t12689_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				parser.finish();
			} finally {
				parser.dispose();
			}
			return document;
		} finally {
			text.dispose();
			tokens.dispose();
		}
	}

	void dispose() {
		this._strings.dispose();
		this._statements.dispose();
		this._people.dispose();
		this._scratch.dispose();
	}

	JourneyToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	JourneyToken take() {
		JourneyToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		if (this.peek != 4) {
			return this.fail("'journey'");
		}
		this.take();
		while (true) {
			int t12692_s = this.peek;
			if (t12692_s == 3) {
				this.take();
				continue;
			} else if (t12692_s == 1) {
				this.take();
				return (this.peek == 0) || this.fail("\$end");
			} else {
				if (!this.parseStatement()) {
					return false;
				}
				this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
				this._guard.statement(this._cursor);
				continue;
			}
		}
	}

	bool parseStatement() {
		int t12693_s = this.peek;
		if (t12693_s == 5) {
			this._title = this.take();
			return true;
		} else if (t12693_s == 6) {
			this.take();
			if (this.peek != 7) {
				return this.fail("'acc_title_value'");
			}
			this._accTitle = this.take();
			return true;
		} else if (t12693_s == 8) {
			this.take();
			if (this.peek != 9) {
				return this.fail("'acc_descr_value'");
			}
			this._accDescr = this.take();
			return true;
		} else if (t12693_s == 10) {
			this._accDescr = this.take();
			return true;
		} else if (t12693_s == 11) {
			int t12697_p = this.value(this.take(), "section");
			Uint16List t12694_a = this.text_a;
			int t12695_o = t12697_p ~/ 67108864;
			int t12696_n = t12697_p % 67108864;
			this._statements.add(JourneySection(this.plain(t12694_a, t12695_o, t12696_n)));
			return true;
		} else if (t12693_s == 12) {
			{
				JourneyToken name = this.take();
				if (this.peek != 13) {
					return this.fail("'taskData'");
				}
				this.addTask(name, this.take());
				return true;
			}
		} else {
			return this.fail(null);
		}
	}

	void addTask(JourneyToken name, JourneyToken data) {
		int rest_p = data.text(this.text_a, this._text_o, this._text_n);
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int colon = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 58);
		int t12701_p = name.text(this.text_a, this._text_o, this._text_n);
		Uint16List t12698_a = this.text_a;
		int t12699_o = t12701_p ~/ 67108864;
		int t12700_n = t12701_p % 67108864;
		String t12702_b = this.plain(t12698_a, t12699_o, t12700_n);
		int t12706_p = StateLexer.trim(rest_a, rest_o, (colon < 0) ? rest_n : colon);
		Uint16List t12703_a = rest_a;
		int t12704_o = t12706_p ~/ 67108864;
		int t12705_n = t12706_p % 67108864;
		JourneyTask task = JourneyTask(t12702_b, this.intern(t12703_a, t12704_o, t12705_n));
		if (colon >= 0) {
			int t12707_o = rest_o + (colon + 1);
			int t12708_n = rest_n - (colon + 1);
			rest_a = rest_a;
			rest_o = t12707_o;
			rest_n = t12708_n;
			int end = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 58);
			if (end >= 0) {
				int t12709_o = rest_o;
				int t12710_n = end;
				rest_a = rest_a;
				rest_o = t12709_o;
				rest_n = t12710_n;
			}
			this._people.truncate(0);
			while (true) {
				int comma = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 44);
				int t12714_p = StateLexer.trim(rest_a, rest_o, (comma < 0) ? rest_n : comma);
				Uint16List t12711_a = rest_a;
				int t12712_o = t12714_p ~/ 67108864;
				int t12713_n = t12714_p % 67108864;
				this._people.add(this.intern(t12711_a, t12712_o, t12713_n));
				if (comma < 0) {
					break;
				}
				int t12715_o = rest_o + (comma + 1);
				int t12716_n = rest_n - (comma + 1);
				rest_a = rest_a;
				rest_o = t12715_o;
				rest_n = t12716_n;
			}
			List<String> t12717_l = task.people;
			int t12721_p = this._people.asSpan();
			List<String?> t12718_a = this._people._items ?? (const <String?>[]);
			int t12719_o = t12721_p ~/ 67108864;
			int t12720_n = t12721_p % 67108864;
			for (int t12722_i = 0; t12722_i < t12720_n; t12722_i++) {
				t12717_l.add(t12718_a[t12719_o + t12722_i]!);
			}
		}
		this._statements.add(task);
	}

	int value(JourneyToken token, String keyword) {
		int t12726_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t12723_a = this.text_a;
		int t12724_o = t12726_p ~/ 67108864;
		int t12725_n = t12726_p % 67108864;
		return (t12724_o + (keyword.length + 1)) * 67108864 + (t12725_n - (keyword.length + 1));
	}

	void finish() {
		if (this._title.kind == 5) {
			int t12730_p = this.value(this._title, "title");
			Uint16List t12727_a = this.text_a;
			int t12728_o = t12730_p ~/ 67108864;
			int t12729_n = t12730_p % 67108864;
			this._document.diagramTitle = this.plain(t12727_a, t12728_o, t12729_n);
		}
		if (this._accTitle.kind == 7) {
			int t12734_p = this._accTitle.text(this.text_a, this._text_o, this._text_n);
			Uint16List t12731_a = this.text_a;
			int t12732_o = t12734_p ~/ 67108864;
			int t12733_n = t12734_p % 67108864;
			int t12738_p = StateLexer.trim(t12731_a, t12732_o, t12733_n);
			Uint16List t12735_a = t12731_a;
			int t12736_o = t12738_p ~/ 67108864;
			int t12737_n = t12738_p % 67108864;
			this._document.accessibilityTitle = this.plain(t12735_a, t12736_o, t12737_n);
		}
		int t12739_p;
		if (((t12739_p = this._accDescr.kind) == 9) || (t12739_p == 10)) {
			int t12743_p = this._accDescr.text(this.text_a, this._text_o, this._text_n);
			Uint16List t12740_a = this.text_a;
			int t12741_o = t12743_p ~/ 67108864;
			int t12742_n = t12743_p % 67108864;
			int t12747_p = StateLexer.trim(t12740_a, t12741_o, t12742_n);
			Uint16List t12744_a = t12740_a;
			int t12745_o = t12747_p ~/ 67108864;
			int t12746_n = t12747_p % 67108864;
			this._document.accessibilityDescription = this.plain(t12744_a, t12745_o, t12746_n);
		}
		List<JourneyStatement> t12748_l = this._document.statements;
		int t12752_p = this._statements.asSpan();
		List<JourneyStatement?> t12749_a = this._statements._items ?? (const <JourneyStatement?>[]);
		int t12750_o = t12752_p ~/ 67108864;
		int t12751_n = t12752_p % 67108864;
		for (int t12753_i = 0; t12753_i < t12751_n; t12753_i++) {
			t12748_l.add(t12749_a[t12750_o + t12753_i]!);
		}
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t12757_p = this._scratch.asSpan();
		Uint16List t12754_a = this._scratch._items ?? emptyU16;
		int t12755_o = t12757_p ~/ 67108864;
		int t12756_n = t12757_p % 67108864;
		return String.fromCharCodes(t12754_a, t12755_o, t12755_o + t12756_n);
	}

	String intern(Uint16List text_a, int text_o, int text_n) {
		if (FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			this._scratch.truncate(0);
			FlowchartText.restore(text_a, text_o, text_n, this._scratch);
			int t12761_p = this._scratch.asSpan();
			Uint16List t12758_a = this._scratch._items ?? emptyU16;
			int t12759_o = t12761_p ~/ 67108864;
			int t12760_n = t12761_p % 67108864;
			text_a = t12758_a;
			text_o = t12759_o;
			text_n = t12760_n;
		}
		return this._strings.getItem(this._strings.getOrAddCharSpan(text_a, text_o, text_n));
	}

	bool fail(String? expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected ?? "";
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		(int, int) t12762_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t12762_t.$1;
		JourneyToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t12763_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t12763_t.$1;
		int column = t12763_t.$2;
		String? t12764_p;
		String message = "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t12764_p = this._expected) != null) && (t12764_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15]), <String?>["End", "Eof", "Skip", "Newline", "Journey", "Title", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "Section", "TaskName", "TaskData", "Colon", "Invalid"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t12766_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t12766_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
