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
		int t11840_o = text_o;
		int t11841_n = text_n;
		this.text_a = text_a;
		this._text_o = t11840_o;
		this._text_n = t11841_n;
		int t11842_o = tokens_o;
		int t11843_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t11842_o;
		this._tokens_n = t11843_n;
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
			int t11848_p = text.asSpan();
			Uint16List t11845_a = text._items ?? emptyU16;
			int t11846_o = t11848_p ~/ 67108864;
			int t11847_n = t11848_p % 67108864;
			GanttLexer.lex(t11845_a, t11846_o, t11847_n, tokens);
			GanttDocument document = GanttDocument();
			int t11852_p = text.asSpan();
			Uint16List t11849_a = text._items ?? emptyU16;
			int t11850_o = t11852_p ~/ 67108864;
			int t11851_n = t11852_p % 67108864;
			int t11856_p = tokens.asSpan();
			List<GanttToken?> t11853_a = tokens._items ?? (const <GanttToken?>[]);
			int t11854_o = t11856_p ~/ 67108864;
			int t11855_n = t11856_p % 67108864;
			GanttParser parser = GanttParser.ofCharSpanGanttTokenSpanDiagramParseContextGanttDocument(t11849_a, t11850_o, t11851_n, t11853_a, t11854_o, t11855_n, context, document);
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
			int t11858_s = this.peek;
			if (t11858_s == 4) {
				this.take();
				continue;
			} else if (t11858_s == 1) {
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
		int t11859_s = token.kind;
		if (t11859_s == 6) {
			this._dateFormat = this.take();
			return true;
		} else if (t11859_s == 7) {
			this.take();
			this._document.inclusiveEndDates = true;
			return true;
		} else if (t11859_s == 8) {
			this.take();
			return this.scriptError("yy.TopAxis is not a function");
		} else if (t11859_s == 9) {
			this._axisFormat = this.take();
			return true;
		} else if (t11859_s == 10) {
			this._tickInterval = this.take();
			return true;
		} else if (t11859_s == 12) {
			int t11863_p = this.value(this.take(), "excludes");
			Uint16List t11860_a = this.text_a;
			int t11861_o = t11863_p ~/ 67108864;
			int t11862_n = t11863_p % 67108864;
			this._excludes.add(this.plain(t11860_a, t11861_o, t11862_n));
			return true;
		} else if (t11859_s == 11) {
			int t11867_p = this.value(this.take(), "includes");
			Uint16List t11864_a = this.text_a;
			int t11865_o = t11867_p ~/ 67108864;
			int t11866_n = t11867_p % 67108864;
			this._includes.add(this.plain(t11864_a, t11865_o, t11866_n));
			return true;
		} else if (t11859_s == 13) {
			this._todayMarker = this.take();
			return true;
		} else if (t11859_s == 14) {
			this._document.weekday = this.take().value;
			return true;
		} else if (t11859_s == 15) {
			this._document.weekendStart = this.take().value;
			return true;
		} else if (t11859_s == 17) {
			this._title = this.take();
			return true;
		} else if (t11859_s == 24) {
			this.take();
			if (this.peek != 25) {
				return this.fail("'acc_title_value'");
			}
			this._accTitle = this.take();
			return true;
		} else if (t11859_s == 26) {
			this.take();
			if (this.peek != 27) {
				return this.fail("'acc_descr_value'");
			}
			this._accDescr = this.take();
			return true;
		} else if (t11859_s == 28) {
			this._accDescr = this.take();
			return true;
		} else if (t11859_s == 19) {
			int t11871_p = this.value(this.take(), "section");
			Uint16List t11868_a = this.text_a;
			int t11869_o = t11871_p ~/ 67108864;
			int t11870_n = t11871_p % 67108864;
			this._statements.add(GanttSection(this.plain(t11868_a, t11869_o, t11870_n)));
			return true;
		} else if (t11859_s == 20) {
			{
				GanttToken name = this.take();
				if (this.peek != 21) {
					return this.fail("'taskData'");
				}
				GanttToken data = this.take();
				int t11875_p = data.text(this.text_a, this._text_o, this._text_n);
				Uint16List t11872_a = this.text_a;
				int t11873_o = t11875_p ~/ 67108864;
				int t11874_n = t11875_p % 67108864;
				if (!GanttParser.hasDataAfterTags(t11872_a, t11873_o, t11874_n)) {
					return this.scriptError("Cannot read properties of undefined (reading 'match')");
				}
				int t11879_p = name.text(this.text_a, this._text_o, this._text_n);
				Uint16List t11876_a = this.text_a;
				int t11877_o = t11879_p ~/ 67108864;
				int t11878_n = t11879_p % 67108864;
				String t11880_b = this.plain(t11876_a, t11877_o, t11878_n);
				int t11884_p = data.text(this.text_a, this._text_o, this._text_n);
				Uint16List t11881_a = this.text_a;
				int t11882_o = t11884_p ~/ 67108864;
				int t11883_n = t11884_p % 67108864;
				this._statements.add(GanttTask(t11880_b, this.plain(t11881_a, t11882_o, t11883_n)));
				return true;
			}
		} else if (t11859_s == 29) {
			return this.parseClick();
		} else {
			return this.fail(null);
		}
	}

	bool parseClick() {
		int t11888_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t11885_a = this.text_a;
		int t11886_o = t11888_p ~/ 67108864;
		int t11887_n = t11888_p % 67108864;
		String ids = this.plain(t11885_a, t11886_o, t11887_n);
		String? callback = null;
		String? arguments_ = null;
		String? href = null;
		if (this.peek == 30) {
			int t11892_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t11889_a = this.text_a;
			int t11890_o = t11892_p ~/ 67108864;
			int t11891_n = t11892_p % 67108864;
			callback = this.plain(t11889_a, t11890_o, t11891_n);
			if (this.peek == 31) {
				int t11896_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t11893_a = this.text_a;
				int t11894_o = t11896_p ~/ 67108864;
				int t11895_n = t11896_p % 67108864;
				arguments_ = this.plain(t11893_a, t11894_o, t11895_n);
			}
			if (this.peek == 32) {
				int t11900_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t11897_a = this.text_a;
				int t11898_o = t11900_p ~/ 67108864;
				int t11899_n = t11900_p % 67108864;
				href = this.plain(t11897_a, t11898_o, t11899_n);
			}
		} else if (this.peek == 32) {
			int t11904_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t11901_a = this.text_a;
			int t11902_o = t11904_p ~/ 67108864;
			int t11903_n = t11904_p % 67108864;
			href = this.plain(t11901_a, t11902_o, t11903_n);
			if (this.peek == 30) {
				int t11908_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t11905_a = this.text_a;
				int t11906_o = t11908_p ~/ 67108864;
				int t11907_n = t11908_p % 67108864;
				callback = this.plain(t11905_a, t11906_o, t11907_n);
				if (this.peek == 31) {
					int t11912_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t11909_a = this.text_a;
					int t11910_o = t11912_p ~/ 67108864;
					int t11911_n = t11912_p % 67108864;
					arguments_ = this.plain(t11909_a, t11910_o, t11911_n);
				}
			}
		} else {
			return this.fail("'callbackname', 'href'");
		}
		GanttClick t11913_new = GanttClick(ids);
		t11913_new.callback = callback;
		t11913_new.callbackArguments = arguments_;
		t11913_new.href = href;
		this._statements.add(t11913_new);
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
			List<String?> t11914_a = GanttParser.Tags;
			int t11915_o = 0;
			int t11916_n = GanttParser.Tags.length;
			for (int t11917_i = 0; t11917_i < t11916_n; t11917_i++) {
				String tag = t11914_a[t11915_o + t11917_i]!;
				{
					if (exhausted) {
						return false;
					}
					int comma = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 44);
					Uint16List item_a = rest_a;
					int item_o = rest_o;
					int item_n = (comma < 0) ? rest_n : comma;
					int t11921_p = StateLexer.trim(item_a, item_o, item_n);
					Uint16List t11918_a = item_a;
					int t11919_o = t11921_p ~/ 67108864;
					int t11920_n = t11921_p % 67108864;
					if (CharSpan.sequenceEqual(t11918_a, t11919_o, t11920_n, chars(tag), 0, tag.length)) {
						found = true;
						if (comma < 0) {
							exhausted = true;
						} else {
							int t11922_o = rest_o + (comma + 1);
							int t11923_n = rest_n - (comma + 1);
							rest_a = rest_a;
							rest_o = t11922_o;
							rest_n = t11923_n;
						}
					}
				}
			}
		}
		return true;
	}

	int value(GanttToken token, String keyword) {
		int t11927_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t11924_a = this.text_a;
		int t11925_o = t11927_p ~/ 67108864;
		int t11926_n = t11927_p % 67108864;
		return (t11925_o + (keyword.length + 1)) * 67108864 + (t11926_n - (keyword.length + 1));
	}

	void finish() {
		if (this._title.kind == 17) {
			int t11931_p = this.value(this._title, "title");
			Uint16List t11928_a = this.text_a;
			int t11929_o = t11931_p ~/ 67108864;
			int t11930_n = t11931_p % 67108864;
			this._document.diagramTitle = this.plain(t11928_a, t11929_o, t11930_n);
		}
		if (this._dateFormat.kind == 6) {
			int t11935_p = this.value(this._dateFormat, "dateFormat");
			Uint16List t11932_a = this.text_a;
			int t11933_o = t11935_p ~/ 67108864;
			int t11934_n = t11935_p % 67108864;
			this._document.dateFormat = this.plain(t11932_a, t11933_o, t11934_n);
		}
		if (this._axisFormat.kind == 9) {
			int t11939_p = this.value(this._axisFormat, "axisFormat");
			Uint16List t11936_a = this.text_a;
			int t11937_o = t11939_p ~/ 67108864;
			int t11938_n = t11939_p % 67108864;
			this._document.axisFormat = this.plain(t11936_a, t11937_o, t11938_n);
		}
		if (this._tickInterval.kind == 10) {
			int t11943_p = this.value(this._tickInterval, "tickInterval");
			Uint16List t11940_a = this.text_a;
			int t11941_o = t11943_p ~/ 67108864;
			int t11942_n = t11943_p % 67108864;
			this._document.tickInterval = this.plain(t11940_a, t11941_o, t11942_n);
		}
		if (this._todayMarker.kind == 13) {
			int t11947_p = this.value(this._todayMarker, "todayMarker");
			Uint16List t11944_a = this.text_a;
			int t11945_o = t11947_p ~/ 67108864;
			int t11946_n = t11947_p % 67108864;
			this._document.todayMarker = this.plain(t11944_a, t11945_o, t11946_n);
		}
		if (this._accTitle.kind == 25) {
			int t11951_p = this._accTitle.text(this.text_a, this._text_o, this._text_n);
			Uint16List t11948_a = this.text_a;
			int t11949_o = t11951_p ~/ 67108864;
			int t11950_n = t11951_p % 67108864;
			int t11955_p = StateLexer.trim(t11948_a, t11949_o, t11950_n);
			Uint16List t11952_a = t11948_a;
			int t11953_o = t11955_p ~/ 67108864;
			int t11954_n = t11955_p % 67108864;
			this._document.accessibilityTitle = this.plain(t11952_a, t11953_o, t11954_n);
		}
		int t11956_p;
		if (((t11956_p = this._accDescr.kind) == 27) || (t11956_p == 28)) {
			int t11960_p = this._accDescr.text(this.text_a, this._text_o, this._text_n);
			Uint16List t11957_a = this.text_a;
			int t11958_o = t11960_p ~/ 67108864;
			int t11959_n = t11960_p % 67108864;
			int t11964_p = StateLexer.trim(t11957_a, t11958_o, t11959_n);
			Uint16List t11961_a = t11957_a;
			int t11962_o = t11964_p ~/ 67108864;
			int t11963_n = t11964_p % 67108864;
			this._document.accessibilityDescription = this.plain(t11961_a, t11962_o, t11963_n);
		}
		List<String> t11965_l = this._document.excludes;
		int t11969_p = this._excludes.asSpan();
		List<String?> t11966_a = this._excludes._items ?? (const <String?>[]);
		int t11967_o = t11969_p ~/ 67108864;
		int t11968_n = t11969_p % 67108864;
		for (int t11970_i = 0; t11970_i < t11968_n; t11970_i++) {
			t11965_l.add(t11966_a[t11967_o + t11970_i]!);
		}
		List<String> t11971_l = this._document.includes;
		int t11975_p = this._includes.asSpan();
		List<String?> t11972_a = this._includes._items ?? (const <String?>[]);
		int t11973_o = t11975_p ~/ 67108864;
		int t11974_n = t11975_p % 67108864;
		for (int t11976_i = 0; t11976_i < t11974_n; t11976_i++) {
			t11971_l.add(t11972_a[t11973_o + t11976_i]!);
		}
		List<GanttStatement> t11977_l = this._document.statements;
		int t11981_p = this._statements.asSpan();
		List<GanttStatement?> t11978_a = this._statements._items ?? (const <GanttStatement?>[]);
		int t11979_o = t11981_p ~/ 67108864;
		int t11980_n = t11981_p % 67108864;
		for (int t11982_i = 0; t11982_i < t11980_n; t11982_i++) {
			t11977_l.add(t11978_a[t11979_o + t11982_i]!);
		}
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t11986_p = this._scratch.asSpan();
		Uint16List t11983_a = this._scratch._items ?? emptyU16;
		int t11984_o = t11986_p ~/ 67108864;
		int t11985_n = t11986_p % 67108864;
		return String.fromCharCodes(t11983_a, t11984_o, t11984_o + t11985_n);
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
		(int, int) t11987_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t11987_t.$1;
		String? error = null;
		if ((error = this._scriptError) != null) {
			int at = math.min(this.current.start, this._text_n);
			(int, int) t11989_t = TextPosition.of(this.text_a, this._text_o, this._text_n, at);
			int errorLine = t11989_t.$1;
			int errorColumn = t11989_t.$2;
			context.addErrorStringIntInt(error!, (errorLine + bodyLine) - 1, errorColumn);
			return;
		}
		GanttToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t11990_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t11990_t.$1;
		int column = t11990_t.$2;
		String? t11991_p;
		String message = "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t11991_p = this._expected) != null) && (t11991_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32]), <String?>["End", "Eof", "Skip", "OpenDirective", "Newline", "Gantt", "DateFormat", "InclusiveEndDates", "TopAxis", "AxisFormat", "TickInterval", "Includes", "Excludes", "TodayMarker", "Weekday", "Weekend", "Date", "Title", "AccDescription", "Section", "TaskText", "TaskData", "Colon", "Invalid", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "Click", "CallbackName", "CallbackArgs", "Href"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t11993_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t11993_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
