// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttParser {
	static final List<String?> Tags = GanttParser.buildTags();
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<GanttToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late GanttDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _expected = null;
	int _errorAt = 0;
	String? _scriptError = null;
	PooledList<GanttStatement> _statements = PooledList<GanttStatement>();
	PooledList<String> _excludes = PooledList<String>();
	PooledList<String> _includes = PooledList<String>();
	PooledChars _scratch = PooledChars();
	GanttToken _title = GanttToken();
	GanttToken _dateFormat = GanttToken();
	GanttToken _axisFormat = GanttToken();
	GanttToken _tickInterval = GanttToken();
	GanttToken _todayMarker = GanttToken();
	GanttToken _accTitle = GanttToken();
	GanttToken _accDescr = GanttToken();

	GanttParser.ofCharSpanGanttTokenSpanDiagramParseContextGanttDocument(Uint16List text_a, int text_o, int text_n, List<GanttToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, GanttDocument document) {
		int t11733_o = text_o;
		int t11734_n = text_n;
		this.text_a = text_a;
		this._text_o = t11733_o;
		this._text_n = t11734_n;
		int t11735_o = tokens_o;
		int t11736_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t11735_o;
		this._tokens_n = t11736_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	GanttParser();

	GanttParser._copy(GanttParser other) {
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
		this._scriptError = other._scriptError;
		this._statements = other._statements.copy();
		this._excludes = other._excludes.copy();
		this._includes = other._includes.copy();
		this._scratch = other._scratch.copy();
		this._title = other._title;
		this._dateFormat = other._dateFormat;
		this._axisFormat = other._axisFormat;
		this._tickInterval = other._tickInterval;
		this._todayMarker = other._todayMarker;
		this._accTitle = other._accTitle;
		this._accDescr = other._accDescr;
	}

	GanttParser copy() {
		return GanttParser._copy(this);
	}

	static List<String?> buildTags() {
		return <String?>["active", "done", "crit", "milestone", "vert"];
	}

	static GanttDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<GanttToken> tokens = PooledList<GanttToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t11741_p = text.asSpan();
			Uint16List t11738_a = text._items ?? emptyU16;
			int t11739_o = t11741_p ~/ 67108864;
			int t11740_n = t11741_p % 67108864;
			GanttLexer.lex(t11738_a, t11739_o, t11740_n, tokens);
			GanttDocument document = GanttDocument();
			int t11745_p = text.asSpan();
			Uint16List t11742_a = text._items ?? emptyU16;
			int t11743_o = t11745_p ~/ 67108864;
			int t11744_n = t11745_p % 67108864;
			int t11749_p = tokens.asSpan();
			List<GanttToken?> t11746_a = tokens._items ?? (const <GanttToken?>[]);
			int t11747_o = t11749_p ~/ 67108864;
			int t11748_n = t11749_p % 67108864;
			GanttParser parser = GanttParser.ofCharSpanGanttTokenSpanDiagramParseContextGanttDocument(t11742_a, t11743_o, t11744_n, t11746_a, t11747_o, t11748_n, context, document);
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
		this._statements.dispose();
		this._excludes.dispose();
		this._includes.dispose();
		this._scratch.dispose();
	}

	GanttToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	GanttToken take() {
		GanttToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		if (this.peek != 5) {
			return this.fail("'gantt'");
		}
		this.take();
		while (true) {
			int t11751_s = this.peek;
			if (t11751_s == 4) {
				this.take();
				continue;
			} else if (t11751_s == 1) {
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
		GanttToken token = this.current;
		int t11752_s = token.kind;
		if (t11752_s == 6) {
			this._dateFormat = this.take();
			return true;
		} else if (t11752_s == 7) {
			this.take();
			this._document.inclusiveEndDates = true;
			return true;
		} else if (t11752_s == 8) {
			this.take();
			return this.scriptError("yy.TopAxis is not a function");
		} else if (t11752_s == 9) {
			this._axisFormat = this.take();
			return true;
		} else if (t11752_s == 10) {
			this._tickInterval = this.take();
			return true;
		} else if (t11752_s == 12) {
			int t11756_p = this.value(this.take(), "excludes");
			Uint16List t11753_a = this.text_a;
			int t11754_o = t11756_p ~/ 67108864;
			int t11755_n = t11756_p % 67108864;
			this._excludes.add(this.plain(t11753_a, t11754_o, t11755_n));
			return true;
		} else if (t11752_s == 11) {
			int t11760_p = this.value(this.take(), "includes");
			Uint16List t11757_a = this.text_a;
			int t11758_o = t11760_p ~/ 67108864;
			int t11759_n = t11760_p % 67108864;
			this._includes.add(this.plain(t11757_a, t11758_o, t11759_n));
			return true;
		} else if (t11752_s == 13) {
			this._todayMarker = this.take();
			return true;
		} else if (t11752_s == 14) {
			this._document.weekday = this.take().value;
			return true;
		} else if (t11752_s == 15) {
			this._document.weekendStart = this.take().value;
			return true;
		} else if (t11752_s == 17) {
			this._title = this.take();
			return true;
		} else if (t11752_s == 24) {
			this.take();
			if (this.peek != 25) {
				return this.fail("'acc_title_value'");
			}
			this._accTitle = this.take();
			return true;
		} else if (t11752_s == 26) {
			this.take();
			if (this.peek != 27) {
				return this.fail("'acc_descr_value'");
			}
			this._accDescr = this.take();
			return true;
		} else if (t11752_s == 28) {
			this._accDescr = this.take();
			return true;
		} else if (t11752_s == 19) {
			int t11764_p = this.value(this.take(), "section");
			Uint16List t11761_a = this.text_a;
			int t11762_o = t11764_p ~/ 67108864;
			int t11763_n = t11764_p % 67108864;
			this._statements.add(GanttSection(this.plain(t11761_a, t11762_o, t11763_n)));
			return true;
		} else if (t11752_s == 20) {
			{
				GanttToken name = this.take();
				if (this.peek != 21) {
					return this.fail("'taskData'");
				}
				GanttToken data = this.take();
				int t11768_p = data.text(this.text_a, this._text_o, this._text_n);
				Uint16List t11765_a = this.text_a;
				int t11766_o = t11768_p ~/ 67108864;
				int t11767_n = t11768_p % 67108864;
				if (!GanttParser.hasDataAfterTags(t11765_a, t11766_o, t11767_n)) {
					return this.scriptError("Cannot read properties of undefined (reading 'match')");
				}
				int t11772_p = name.text(this.text_a, this._text_o, this._text_n);
				Uint16List t11769_a = this.text_a;
				int t11770_o = t11772_p ~/ 67108864;
				int t11771_n = t11772_p % 67108864;
				String t11773_b = this.plain(t11769_a, t11770_o, t11771_n);
				int t11777_p = data.text(this.text_a, this._text_o, this._text_n);
				Uint16List t11774_a = this.text_a;
				int t11775_o = t11777_p ~/ 67108864;
				int t11776_n = t11777_p % 67108864;
				this._statements.add(GanttTask(t11773_b, this.plain(t11774_a, t11775_o, t11776_n)));
				return true;
			}
		} else if (t11752_s == 29) {
			return this.parseClick();
		} else {
			return this.fail(null);
		}
	}

	bool parseClick() {
		int t11781_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t11778_a = this.text_a;
		int t11779_o = t11781_p ~/ 67108864;
		int t11780_n = t11781_p % 67108864;
		String ids = this.plain(t11778_a, t11779_o, t11780_n);
		String? callback = null;
		String? arguments_ = null;
		String? href = null;
		if (this.peek == 30) {
			int t11785_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t11782_a = this.text_a;
			int t11783_o = t11785_p ~/ 67108864;
			int t11784_n = t11785_p % 67108864;
			callback = this.plain(t11782_a, t11783_o, t11784_n);
			if (this.peek == 31) {
				int t11789_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t11786_a = this.text_a;
				int t11787_o = t11789_p ~/ 67108864;
				int t11788_n = t11789_p % 67108864;
				arguments_ = this.plain(t11786_a, t11787_o, t11788_n);
			}
			if (this.peek == 32) {
				int t11793_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t11790_a = this.text_a;
				int t11791_o = t11793_p ~/ 67108864;
				int t11792_n = t11793_p % 67108864;
				href = this.plain(t11790_a, t11791_o, t11792_n);
			}
		} else if (this.peek == 32) {
			int t11797_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t11794_a = this.text_a;
			int t11795_o = t11797_p ~/ 67108864;
			int t11796_n = t11797_p % 67108864;
			href = this.plain(t11794_a, t11795_o, t11796_n);
			if (this.peek == 30) {
				int t11801_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t11798_a = this.text_a;
				int t11799_o = t11801_p ~/ 67108864;
				int t11800_n = t11801_p % 67108864;
				callback = this.plain(t11798_a, t11799_o, t11800_n);
				if (this.peek == 31) {
					int t11805_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t11802_a = this.text_a;
					int t11803_o = t11805_p ~/ 67108864;
					int t11804_n = t11805_p % 67108864;
					arguments_ = this.plain(t11802_a, t11803_o, t11804_n);
				}
			}
		} else {
			return this.fail("'callbackname', 'href'");
		}
		GanttClick t11806_new = GanttClick(ids);
		t11806_new.callback = callback;
		t11806_new.callbackArguments = arguments_;
		t11806_new.href = href;
		this._statements.add(t11806_new);
		return true;
	}

	static bool hasDataAfterTags(Uint16List data_a, int data_o, int data_n) {
		Uint16List rest_a = data_a;
		int rest_o = data_o;
		int rest_n = data_n;
		bool exhausted = false;
		bool found = true;
		while (found) {
			found = false;
			List<String?> t11807_a = GanttParser.Tags;
			int t11808_o = 0;
			int t11809_n = GanttParser.Tags.length;
			for (int t11810_i = 0; t11810_i < t11809_n; t11810_i++) {
				String tag = t11807_a[t11808_o + t11810_i]!;
				{
					if (exhausted) {
						return false;
					}
					int comma = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 44);
					Uint16List item_a = rest_a;
					int item_o = rest_o;
					int item_n = (comma < 0) ? rest_n : comma;
					int t11814_p = StateLexer.trim(item_a, item_o, item_n);
					Uint16List t11811_a = item_a;
					int t11812_o = t11814_p ~/ 67108864;
					int t11813_n = t11814_p % 67108864;
					if (CharSpan.sequenceEqual(t11811_a, t11812_o, t11813_n, chars(tag), 0, tag.length)) {
						found = true;
						if (comma < 0) {
							exhausted = true;
						} else {
							int t11815_o = rest_o + (comma + 1);
							int t11816_n = rest_n - (comma + 1);
							rest_a = rest_a;
							rest_o = t11815_o;
							rest_n = t11816_n;
						}
					}
				}
			}
		}
		return true;
	}

	int value(GanttToken token, String keyword) {
		int t11820_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t11817_a = this.text_a;
		int t11818_o = t11820_p ~/ 67108864;
		int t11819_n = t11820_p % 67108864;
		return (t11818_o + (keyword.length + 1)) * 67108864 + (t11819_n - (keyword.length + 1));
	}

	void finish() {
		if (this._title.kind == 17) {
			int t11824_p = this.value(this._title, "title");
			Uint16List t11821_a = this.text_a;
			int t11822_o = t11824_p ~/ 67108864;
			int t11823_n = t11824_p % 67108864;
			this._document.diagramTitle = this.plain(t11821_a, t11822_o, t11823_n);
		}
		if (this._dateFormat.kind == 6) {
			int t11828_p = this.value(this._dateFormat, "dateFormat");
			Uint16List t11825_a = this.text_a;
			int t11826_o = t11828_p ~/ 67108864;
			int t11827_n = t11828_p % 67108864;
			this._document.dateFormat = this.plain(t11825_a, t11826_o, t11827_n);
		}
		if (this._axisFormat.kind == 9) {
			int t11832_p = this.value(this._axisFormat, "axisFormat");
			Uint16List t11829_a = this.text_a;
			int t11830_o = t11832_p ~/ 67108864;
			int t11831_n = t11832_p % 67108864;
			this._document.axisFormat = this.plain(t11829_a, t11830_o, t11831_n);
		}
		if (this._tickInterval.kind == 10) {
			int t11836_p = this.value(this._tickInterval, "tickInterval");
			Uint16List t11833_a = this.text_a;
			int t11834_o = t11836_p ~/ 67108864;
			int t11835_n = t11836_p % 67108864;
			this._document.tickInterval = this.plain(t11833_a, t11834_o, t11835_n);
		}
		if (this._todayMarker.kind == 13) {
			int t11840_p = this.value(this._todayMarker, "todayMarker");
			Uint16List t11837_a = this.text_a;
			int t11838_o = t11840_p ~/ 67108864;
			int t11839_n = t11840_p % 67108864;
			this._document.todayMarker = this.plain(t11837_a, t11838_o, t11839_n);
		}
		if (this._accTitle.kind == 25) {
			int t11844_p = this._accTitle.text(this.text_a, this._text_o, this._text_n);
			Uint16List t11841_a = this.text_a;
			int t11842_o = t11844_p ~/ 67108864;
			int t11843_n = t11844_p % 67108864;
			int t11848_p = StateLexer.trim(t11841_a, t11842_o, t11843_n);
			Uint16List t11845_a = t11841_a;
			int t11846_o = t11848_p ~/ 67108864;
			int t11847_n = t11848_p % 67108864;
			this._document.accessibilityTitle = this.plain(t11845_a, t11846_o, t11847_n);
		}
		int t11849_p;
		if (((t11849_p = this._accDescr.kind) == 27) || (t11849_p == 28)) {
			int t11853_p = this._accDescr.text(this.text_a, this._text_o, this._text_n);
			Uint16List t11850_a = this.text_a;
			int t11851_o = t11853_p ~/ 67108864;
			int t11852_n = t11853_p % 67108864;
			int t11857_p = StateLexer.trim(t11850_a, t11851_o, t11852_n);
			Uint16List t11854_a = t11850_a;
			int t11855_o = t11857_p ~/ 67108864;
			int t11856_n = t11857_p % 67108864;
			this._document.accessibilityDescription = this.plain(t11854_a, t11855_o, t11856_n);
		}
		List<String> t11858_l = this._document.excludes;
		int t11862_p = this._excludes.asSpan();
		List<String?> t11859_a = this._excludes._items ?? (const <String?>[]);
		int t11860_o = t11862_p ~/ 67108864;
		int t11861_n = t11862_p % 67108864;
		for (int t11863_i = 0; t11863_i < t11861_n; t11863_i++) {
			t11858_l.add(t11859_a[t11860_o + t11863_i]!);
		}
		List<String> t11864_l = this._document.includes;
		int t11868_p = this._includes.asSpan();
		List<String?> t11865_a = this._includes._items ?? (const <String?>[]);
		int t11866_o = t11868_p ~/ 67108864;
		int t11867_n = t11868_p % 67108864;
		for (int t11869_i = 0; t11869_i < t11867_n; t11869_i++) {
			t11864_l.add(t11865_a[t11866_o + t11869_i]!);
		}
		List<GanttStatement> t11870_l = this._document.statements;
		int t11874_p = this._statements.asSpan();
		List<GanttStatement?> t11871_a = this._statements._items ?? (const <GanttStatement?>[]);
		int t11872_o = t11874_p ~/ 67108864;
		int t11873_n = t11874_p % 67108864;
		for (int t11875_i = 0; t11875_i < t11873_n; t11875_i++) {
			t11870_l.add(t11871_a[t11872_o + t11875_i]!);
		}
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t11879_p = this._scratch.asSpan();
		Uint16List t11876_a = this._scratch._items ?? emptyU16;
		int t11877_o = t11879_p ~/ 67108864;
		int t11878_n = t11879_p % 67108864;
		return String.fromCharCodes(t11876_a, t11877_o, t11877_o + t11878_n);
	}

	bool fail(String? expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected ?? "";
		}
		return false;
	}

	bool scriptError(String message) {
		this._scriptError = message;
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		(int, int) t11880_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t11880_t.$1;
		String? error = null;
		if ((error = this._scriptError) != null) {
			int at = math.min(this.current.start, this._text_n);
			(int, int) t11882_t = TextPosition.of(this.text_a, this._text_o, this._text_n, at);
			int errorLine = t11882_t.$1;
			int errorColumn = t11882_t.$2;
			context.addErrorStringIntInt(error!, (errorLine + bodyLine) - 1, errorColumn);
			return;
		}
		GanttToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t11883_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t11883_t.$1;
		int column = t11883_t.$2;
		String? t11884_p;
		String message = "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t11884_p = this._expected) != null) && (t11884_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32]), <String?>["End", "Eof", "Skip", "OpenDirective", "Newline", "Gantt", "DateFormat", "InclusiveEndDates", "TopAxis", "AxisFormat", "TickInterval", "Includes", "Excludes", "TodayMarker", "Weekday", "Weekend", "Date", "Title", "AccDescription", "Section", "TaskText", "TaskData", "Colon", "Invalid", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "Click", "CallbackName", "CallbackArgs", "Href"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t11886_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t11886_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
