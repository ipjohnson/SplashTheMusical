// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<SequenceToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late SequenceDocument _document;
	late DiagramParseContext _context;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	int _depth = 0;
	String? _expected = null;
	int _errorAt = 0;
	PooledStringTable _ids = PooledStringTable();
	PooledList<SequenceStatement> _statements = PooledList<SequenceStatement>();
	PooledList<SequenceBlockSection> _sections = PooledList<SequenceBlockSection>();
	PooledChars _scratch = PooledChars();
	PooledInts _actorBox = PooledInts();
	PooledInts _activations = PooledInts();
	PooledList<String?> _boxTitles = PooledList<String?>();
	int _currentBox = 0;
	int _lastCreated = 0;
	int _lastDestroyed = 0;
	String? _dbError = null;

	SequenceParser.ofCharSpanSequenceTokenSpanDiagramParseContextSequenceDocument(Uint16List text_a, int text_o, int text_n, List<SequenceToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, SequenceDocument document) {
		int t14854_o = text_o;
		int t14855_n = text_n;
		this.text_a = text_a;
		this._text_o = t14854_o;
		this._text_n = t14855_n;
		int t14856_o = tokens_o;
		int t14857_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t14856_o;
		this._tokens_n = t14857_n;
		this._document = document;
		this._context = context;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
		this._currentBox = -1;
		this._lastCreated = -1;
		this._lastDestroyed = -1;
	}

	SequenceParser();

	SequenceParser._copy(SequenceParser other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this.tokens_a = other.tokens_a;
		this._tokens_o = other._tokens_o;
		this._tokens_n = other._tokens_n;
		this._document = other._document;
		this._context = other._context;
		this._guard = other._guard.copy();
		this._cursor = other._cursor.copy();
		this._at = other._at;
		this._depth = other._depth;
		this._expected = other._expected;
		this._errorAt = other._errorAt;
		this._ids = other._ids.copy();
		this._statements = other._statements.copy();
		this._sections = other._sections.copy();
		this._scratch = other._scratch.copy();
		this._actorBox = other._actorBox.copy();
		this._activations = other._activations.copy();
		this._boxTitles = other._boxTitles.copy();
		this._currentBox = other._currentBox;
		this._lastCreated = other._lastCreated;
		this._lastDestroyed = other._lastDestroyed;
		this._dbError = other._dbError;
	}

	SequenceParser copy() {
		return SequenceParser._copy(this);
	}

	static SequenceDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<SequenceToken> tokens = PooledList<SequenceToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t14862_p = text.asSpan();
			Uint16List t14859_a = text._items ?? emptyU16;
			int t14860_o = t14862_p ~/ 67108864;
			int t14861_n = t14862_p % 67108864;
			SequenceLexer.lex(t14859_a, t14860_o, t14861_n, tokens);
			SequenceDocument document = SequenceDocument();
			int t14866_p = text.asSpan();
			Uint16List t14863_a = text._items ?? emptyU16;
			int t14864_o = t14866_p ~/ 67108864;
			int t14865_n = t14866_p % 67108864;
			int t14870_p = tokens.asSpan();
			List<SequenceToken?> t14867_a = tokens._items ?? (const <SequenceToken?>[]);
			int t14868_o = t14870_p ~/ 67108864;
			int t14869_n = t14870_p % 67108864;
			SequenceParser parser = SequenceParser.ofCharSpanSequenceTokenSpanDiagramParseContextSequenceDocument(t14863_a, t14864_o, t14865_n, t14867_a, t14868_o, t14869_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				String? error = null;
				if ((error = parser._dbError) != null) {
					(int, int) t14873_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
					int bodyLine = t14873_t.$1;
					context.addErrorStringIntInt(error!, bodyLine, 1);
					return null;
				}
				List<SequenceStatement> t14874_l = document.statements;
				int t14878_p = parser._statements.asSpan();
				List<SequenceStatement?> t14875_a = parser._statements._items ?? (const <SequenceStatement?>[]);
				int t14876_o = t14878_p ~/ 67108864;
				int t14877_n = t14878_p % 67108864;
				for (int t14879_i = 0; t14879_i < t14877_n; t14879_i++) {
					t14874_l.add(t14875_a[t14876_o + t14879_i]!);
				}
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
		this._ids.dispose();
		this._statements.dispose();
		this._sections.dispose();
		this._scratch.dispose();
		this._actorBox.dispose();
		this._activations.dispose();
		this._boxTitles.dispose();
	}

	SequenceToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	int peekAt(int offset) {
		return this.tokens_a[this._tokens_o + math.min(this._at + offset, this._tokens_n - 1)]!.kind;
	}

	SequenceToken take() {
		SequenceToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		while (this.peek == 4) {
			this.take();
		}
		if (this.peek != 6) {
			return this.fail("'SD'");
		}
		this.take();
		if (!this.parseDocument()) {
			return false;
		}
		return (this.peek == 0) || this.fail(null);
	}

	bool parseDocument() {
		while (true) {
			int t14880_s = this.peek;
			if ((t14880_s == 4) || (t14880_s == 5)) {
				this.take();
				continue;
			} else if (((((((((((((((((((((((((((t14880_s == 7) || (t14880_s == 8)) || (t14880_s == 10)) || (t14880_s == 9)) || (t14880_s == 11)) || (t14880_s == 46)) || (t14880_s == 29)) || (t14880_s == 43)) || (t14880_s == 34)) || (t14880_s == 35)) || (t14880_s == 33)) || (t14880_s == 28)) || (t14880_s == 30)) || (t14880_s == 31)) || (t14880_s == 36)) || (t14880_s == 37)) || (t14880_s == 38)) || (t14880_s == 40)) || (t14880_s == 42)) || (t14880_s == 13)) || (t14880_s == 14)) || (t14880_s == 15)) || (t14880_s == 16)) || (t14880_s == 18)) || (t14880_s == 19)) || (t14880_s == 21)) || (t14880_s == 23)) {
				if (!this.parseStatement()) {
					return false;
				}
				this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
				this._guard.statement(this._cursor);
				continue;
			} else {
				return true;
			}
		}
	}

	bool parseStatement() {
		int t14881_s = this.peek;
		int t14883_p;
		if (((t14881_s == 7) || (t14881_s == 8)) || (t14881_s == 10)) {
			return this.parseParticipant(false);
		} else if (t14881_s == 9) {
			this.take();
			int t14882_p;
			return ((((t14882_p = this.peek) == 7) || (t14882_p == 8)) || (t14882_p == 10)) ? this.parseParticipant(true) : this.fail("'participant', 'participant_actor', 'destroy'");
		} else if (t14881_s == 11) {
			return this.parseBox();
		} else if ((t14881_s == 29) && (!(((t14883_p = this.peekAt(1)) == 51) || (t14883_p == 55)))) {
			return this.parseActorData(1);
		} else if ((t14881_s == 46) || (t14881_s == 29)) {
			return this.parseSignal();
		} else if (t14881_s == 43) {
			return this.parseAutonumber();
		} else if ((t14881_s == 34) || (t14881_s == 35)) {
			return this.parseActivation();
		} else if (t14881_s == 33) {
			return this.parseNote();
		} else if (t14881_s == 28) {
			return this.parseActorData(0);
		} else if (t14881_s == 30) {
			return this.parseActorData(2);
		} else if (t14881_s == 31) {
			return this.parseActorData(3);
		} else if ((t14881_s == 36) || (t14881_s == 37)) {
			{
				SequenceToken token = this.take();
				int t14887_p = token.text(this.text_a, this._text_o, this._text_n);
				Uint16List t14884_a = this.text_a;
				int t14885_o = t14887_p ~/ 67108864;
				int t14886_n = t14887_p % 67108864;
				int t14888_s = (token.kind == 36) ? 6 : 7;
				this._document.diagramTitle = this.plain(t14884_a, t14885_o + t14888_s, t14886_n - t14888_s);
				return true;
			}
		} else if (t14881_s == 38) {
			this.take();
			if (this.peek != 39) {
				return this.fail("'acc_title_value'");
			}
			int t14892_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t14889_a = this.text_a;
			int t14890_o = t14892_p ~/ 67108864;
			int t14891_n = t14892_p % 67108864;
			int t14896_p = StateLexer.trim(t14889_a, t14890_o, t14891_n);
			Uint16List t14893_a = t14889_a;
			int t14894_o = t14896_p ~/ 67108864;
			int t14895_n = t14896_p % 67108864;
			this._document.accessibilityTitle = this.plain(t14893_a, t14894_o, t14895_n);
			return true;
		} else if (t14881_s == 40) {
			this.take();
			if (this.peek != 41) {
				return this.fail("'acc_descr_value'");
			}
			int t14900_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t14897_a = this.text_a;
			int t14898_o = t14900_p ~/ 67108864;
			int t14899_n = t14900_p % 67108864;
			int t14904_p = StateLexer.trim(t14897_a, t14898_o, t14899_n);
			Uint16List t14901_a = t14897_a;
			int t14902_o = t14904_p ~/ 67108864;
			int t14903_n = t14904_p % 67108864;
			this._document.accessibilityDescription = this.plain(t14901_a, t14902_o, t14903_n);
			return true;
		} else if (t14881_s == 42) {
			int t14908_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t14905_a = this.text_a;
			int t14906_o = t14908_p ~/ 67108864;
			int t14907_n = t14908_p % 67108864;
			int t14912_p = StateLexer.trim(t14905_a, t14906_o, t14907_n);
			Uint16List t14909_a = t14905_a;
			int t14910_o = t14912_p ~/ 67108864;
			int t14911_n = t14912_p % 67108864;
			this._document.accessibilityDescription = this.plain(t14909_a, t14910_o, t14911_n);
			return true;
		} else if (t14881_s == 13) {
			return this.parseBlock(0, 0);
		} else if (t14881_s == 14) {
			return this.parseBlock(1, 0);
		} else if (t14881_s == 15) {
			return this.parseBlock(2, 0);
		} else if (t14881_s == 23) {
			return this.parseBlock(7, 0);
		} else if (t14881_s == 16) {
			return this.parseBlock(3, 17);
		} else if (t14881_s == 18) {
			return this.parseBlock(4, 20);
		} else if (t14881_s == 19) {
			return this.parseBlock(5, 20);
		} else if (t14881_s == 21) {
			return this.parseBlock(6, 22);
		} else {
			return this.fail(null);
		}
	}

	bool parseParticipant(bool created) {
		int keyword = this.take().kind;
		if (this.peek != 46) {
			return this.fail("'ACTOR'");
		}
		SequenceToken actor = this.take();
		int index = this.intern(actor);
		if (keyword == 10) {
			if (this.peek != 4) {
				return this.fail("'NEWLINE'");
			}
			this.take();
			if (created) {
				this.create(index);
				SequenceParticipant t14913_new = SequenceParticipant(this._ids.getItem(index), 0);
				t14913_new.created = true;
				this._statements.add(t14913_new);
			} else {
				this._lastDestroyed = index;
				this._statements.add(SequenceDestroy(this._ids.getItem(index)));
			}
			return true;
		}
		Uint16List metadata_a = Uint16List.fromList([]);
		int metadata_o = 0;
		int metadata_n = 0;
		bool hasMetadata = false;
		if (this.peek == 48) {
			this.take();
			if (this.peek != 49) {
				return this.fail("'CONFIG_CONTENT'");
			}
			int t14917_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t14914_a = this.text_a;
			int t14915_o = t14917_p ~/ 67108864;
			int t14916_n = t14917_p % 67108864;
			int t14921_p = StateLexer.trim(t14914_a, t14915_o, t14916_n);
			Uint16List t14918_a = t14914_a;
			int t14919_o = t14921_p ~/ 67108864;
			int t14920_n = t14921_p % 67108864;
			metadata_a = t14918_a;
			metadata_o = t14919_o;
			metadata_n = t14920_n;
			if (this.peek != 50) {
				return this.fail("'CONFIG_END'");
			}
			this.take();
			hasMetadata = true;
		}
		String? description = null;
		List<bool?> wrap = List<bool?>.filled(1, null);
		wrap[0] = null;
		if (this.peek == 12) {
			this.take();
			if (this.peek != 25) {
				return this.fail("'restOfLine'");
			}
			int t14925_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t14922_a = this.text_a;
			int t14923_o = t14925_p ~/ 67108864;
			int t14924_n = t14925_p % 67108864;
			int t14929_p = SequenceText.parseMessage(t14922_a, t14923_o, t14924_n, wrap);
			Uint16List t14926_a = t14922_a;
			int t14927_o = t14929_p ~/ 67108864;
			int t14928_n = t14929_p % 67108864;
			description = this.plain(t14926_a, t14927_o, t14928_n);
		}
		if (this.peek != 4) {
			return this.fail("'NEWLINE'");
		}
		this.take();
		if (hasMetadata) {
			this.checkMetadata(metadata_a, metadata_o, metadata_n);
		}
		if (created) {
			this.create(index);
		} else {
			this.addActor(index);
		}
		SequenceParticipant t14930_new = SequenceParticipant(this._ids.getItem(index), (keyword == 8) ? 1 : 0);
		t14930_new.created = created;
		t14930_new.description = description;
		t14930_new.wrap = wrap[0];
		t14930_new.metadata = hasMetadata ? this.plain(metadata_a, metadata_o, metadata_n) : null;
		this._statements.add(t14930_new);
		return true;
	}

	bool parseBox() {
		this.take();
		if (this.peek != 25) {
			return this.fail("'restOfLine'");
		}
		List<Uint16List?> colorText_a = List<Uint16List?>.filled(1, null);
		Int32List colorText_o = Int32List(1);
		Int32List colorText_n = Int32List(1);
		List<Uint16List?> titleText_a = List<Uint16List?>.filled(1, null);
		Int32List titleText_o = Int32List(1);
		Int32List titleText_n = Int32List(1);
		List<bool?> wrap = List<bool?>.filled(1, null);
		int t14934_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t14931_a = this.text_a;
		int t14932_o = t14934_p ~/ 67108864;
		int t14933_n = t14934_p % 67108864;
		SequenceBoxData.parse(t14931_a, t14932_o, t14933_n, colorText_a, colorText_o, colorText_n, titleText_a, titleText_o, titleText_n, wrap);
		String color = (colorText_n[0] == 0) ? "transparent" : this.plain(colorText_a[0]!, colorText_o[0], colorText_n[0]);
		String? title = (titleText_n[0] == 0) ? null : this.plain(titleText_a[0]!, titleText_o[0], titleText_n[0]);
		this._currentBox = this._boxTitles.count;
		this._boxTitles.add(title);
		int from = this._statements.count;
		while (true) {
			if (this.peek == 4) {
				this.take();
			} else {
				int t14935_p;
				if ((((t14935_p = this.peek) == 7) || (t14935_p == 8)) || (t14935_p == 10)) {
					if (!this.parseParticipant(false)) {
						return false;
					}
				} else {
					break;
				}
			}
		}
		if (this.peek != 24) {
			return this.fail("'end'");
		}
		this.take();
		this._currentBox = -1;
		SequenceBox t14936_new = SequenceBox();
		t14936_new.color = color;
		t14936_new.title = title;
		t14936_new.wrap = wrap[0];
		t14936_new.statements = this.statements(from);
		this._statements.add(t14936_new);
		return true;
	}

	bool parseSignal() {
		int from = this.intern(this.take());
		int modifier = 0;
		if (this.peek == 55) {
			this.take();
			modifier = 4;
		}
		if (this.peek != 51) {
			return this.fail((modifier == 0) ? "'SOLID_ARROW', 'DOTTED_ARROW', '()'" : "'SOLID_ARROW', 'DOTTED_ARROW'");
		}
		int arrow = this.take().value;
		int t14937_s = this.peek;
		if (t14937_s == 55) {
			this.take();
			modifier = (modifier == 0) ? 3 : 5;
		} else if ((t14937_s == 53) && (modifier == 0)) {
			this.take();
			modifier = 1;
		} else if ((t14937_s == 54) && (modifier == 0)) {
			this.take();
			modifier = 2;
		}
		int t14938_p;
		if (!(((t14938_p = this.peek) == 46) || (t14938_p == 29))) {
			return this.fail("'ACTOR'");
		}
		int to = this.intern(this.take());
		List<String?> text = List<String?>.filled(1, null);
		List<bool?> wrap = List<bool?>.filled(1, null);
		if (!this.readText(text, wrap)) {
			return false;
		}
		this.addActor(from);
		this.addActor(to);
		this.addMessage(from, to);
		if (modifier == 1) {
			this._activations.setItem(to, this._activations.getItem(to) + 1);
		} else if (modifier == 2) {
			this.deactivate(from);
		}
		SequenceMessage t14939_new = SequenceMessage(this._ids.getItem(from), this._ids.getItem(to), arrow);
		t14939_new.modifier = modifier;
		t14939_new.text = text[0]!;
		t14939_new.wrap = wrap[0];
		this._statements.add(t14939_new);
		return true;
	}

	bool readText(List<String?> text, List<bool?> wrap) {
		text[0] = "";
		wrap[0] = null;
		if (this.peek != 52) {
			return this.fail("'TXT'");
		}
		int token_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List token_a = this.text_a;
		int token_o = token_p ~/ 67108864;
		int token_n = token_p % 67108864;
		if (this.peek != 4) {
			return this.fail("'NEWLINE'");
		}
		this.take();
		int t14943_p = StateLexer.trimEnd(token_a, token_o, token_n);
		Uint16List t14940_a = token_a;
		int t14941_o = t14943_p ~/ 67108864;
		int t14942_n = t14943_p % 67108864;
		int message_p = SequenceText.parseMessage(t14940_a, t14941_o + 1, t14942_n - 1, wrap);
		Uint16List message_a = t14940_a;
		int message_o = message_p ~/ 67108864;
		int message_n = message_p % 67108864;
		text[0] = (message_n == 0) ? "" : this.plain(message_a, message_o, message_n);
		return true;
	}

	bool parseAutonumber() {
		this.take();
		double? start = null;
		double? step = null;
		bool visible = true;
		if (this.peek == 47) {
			start = this.number(this.take());
			if (this.peek == 47) {
				step = this.number(this.take());
			}
		} else if (this.peek == 44) {
			this.take();
			visible = false;
		}
		if (this.peek != 4) {
			return this.fail(((start == null) && visible) ? "'NUM', 'off', 'NEWLINE'" : "'NEWLINE'");
		}
		this.take();
		SequenceAutonumber t14944_new = SequenceAutonumber();
		t14944_new.start = start;
		t14944_new.step = step;
		t14944_new.visible = visible;
		this._statements.add(t14944_new);
		return true;
	}

	double number(SequenceToken token) {
		int t14948_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t14945_a = this.text_a;
		int t14946_o = t14948_p ~/ 67108864;
		int t14947_n = t14948_p % 67108864;
		return doubleParseSpan(t14945_a, t14946_o, t14947_n, 32);
	}

	bool parseActivation() {
		bool active = this.take().kind == 34;
		if (this.peek != 46) {
			return this.fail("'ACTOR'");
		}
		int index = this.intern(this.take());
		if (this.peek != 4) {
			return this.fail("'NEWLINE'");
		}
		this.take();
		if (active) {
			this._activations.setItem(index, this._activations.getItem(index) + 1);
		} else {
			this.deactivate(index);
		}
		this._statements.add(SequenceActivation(this._ids.getItem(index), active));
		return true;
	}

	bool parseNote() {
		this.take();
		int placement;
		int t14949_s = this.peek;
		if (t14949_s == 26) {
			placement = 0;
		} else if (t14949_s == 27) {
			placement = 1;
		} else if (t14949_s == 32) {
			placement = 2;
		} else {
			return this.fail("'left_of', 'right_of', 'over'");
		}
		this.take();
		int t14950_p;
		if (!(((t14950_p = this.peek) == 46) || (t14950_p == 29))) {
			return this.fail("'ACTOR'");
		}
		int first = this.intern(this.take());
		int second = -1;
		if ((placement == 2) && (this.peek == 45)) {
			this.take();
			int t14951_p;
			if (!(((t14951_p = this.peek) == 46) || (t14951_p == 29))) {
				return this.fail("'ACTOR'");
			}
			second = this.intern(this.take());
		}
		List<String?> text = List<String?>.filled(1, null);
		List<bool?> wrap = List<bool?>.filled(1, null);
		if (!this.readText(text, wrap)) {
			return false;
		}
		this.addActor(first);
		if (second >= 0) {
			this.addActor(second);
		}
		SequenceNote t14952_new = SequenceNote(placement, this._ids.getItem(first), (second >= 0) ? this._ids.getItem(second) : null);
		t14952_new.text = text[0]!;
		t14952_new.wrap = wrap[0];
		this._statements.add(t14952_new);
		return true;
	}

	bool parseActorData(int kind) {
		this.take();
		int t14953_p;
		if (!(((t14953_p = this.peek) == 46) || (t14953_p == 29))) {
			return this.fail("'ACTOR'");
		}
		int index = this.intern(this.take());
		List<String?> text = List<String?>.filled(1, null);
		if (!this.readText(text, List<bool?>.filled(1, null))) {
			return false;
		}
		this.addActor(index);
		this._statements.add(SequenceActorData(kind, this._ids.getItem(index), text[0]!));
		return true;
	}

	bool parseBlock(int kind, int separator) {
		this.take();
		if (this.peek != 25) {
			return this.fail("'restOfLine'");
		}
		List<bool?> wrap = List<bool?>.filled(1, null);
		int t14957_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t14954_a = this.text_a;
		int t14955_o = t14957_p ~/ 67108864;
		int t14956_n = t14957_p % 67108864;
		int t14961_p = SequenceText.parseMessage(t14954_a, t14955_o, t14956_n, wrap);
		Uint16List t14958_a = t14954_a;
		int t14959_o = t14961_p ~/ 67108864;
		int t14960_n = t14961_p % 67108864;
		String text = this.plain(t14958_a, t14959_o, t14960_n);
		this._depth++;
		this._guard.depth(this._depth, this._cursor);
		int from = this._statements.count;
		if (!this.parseDocument()) {
			return false;
		}
		List<SequenceStatement> statements = this.statements(from);
		int sectionsFrom = this._sections.count;
		while ((separator != 0) && (this.peek == separator)) {
			this.take();
			if (this.peek != 25) {
				return this.fail("'restOfLine'");
			}
			List<bool?> sectionWrap = List<bool?>.filled(1, null);
			int t14965_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t14962_a = this.text_a;
			int t14963_o = t14965_p ~/ 67108864;
			int t14964_n = t14965_p % 67108864;
			int t14969_p = SequenceText.parseMessage(t14962_a, t14963_o, t14964_n, sectionWrap);
			Uint16List t14966_a = t14962_a;
			int t14967_o = t14969_p ~/ 67108864;
			int t14968_n = t14969_p % 67108864;
			String sectionText = this.plain(t14966_a, t14967_o, t14968_n);
			int sectionFrom = this._statements.count;
			if (!this.parseDocument()) {
				return false;
			}
			SequenceBlockSection t14970_new = SequenceBlockSection();
			t14970_new.text = sectionText;
			t14970_new.wrap = sectionWrap[0];
			t14970_new.statements = this.statements(sectionFrom);
			this._sections.add(t14970_new);
		}
		if (this.peek != 24) {
			return this.fail("'end'");
		}
		this.take();
		this._depth--;
		SequenceBlock block;
		if (sectionsFrom == this._sections.count) {
			SequenceBlock t14971_new = SequenceBlock(kind);
			t14971_new.text = text;
			t14971_new.wrap = wrap[0];
			t14971_new.statements = statements;
			block = t14971_new;
		} else {
			SequenceBlock t14972_new = SequenceBlock(kind);
			t14972_new.text = text;
			t14972_new.wrap = wrap[0];
			t14972_new.statements = statements;
			t14972_new.sections = this.sections(sectionsFrom);
			block = t14972_new;
		}
		this._statements.add(block);
		return true;
	}

	List<SequenceStatement> statements(int from) {
		int t14976_p = this._statements.asSpan();
		List<SequenceStatement?> t14973_a = this._statements._items ?? (const <SequenceStatement?>[]);
		int t14974_o = t14976_p ~/ 67108864;
		int t14975_n = t14976_p % 67108864;
		List<SequenceStatement?> items_a = t14973_a;
		int items_o = t14974_o + from;
		int items_n = t14975_n - from;
		List<SequenceStatement> list = <SequenceStatement>[];
		for (int t14977_i = 0; t14977_i < items_n; t14977_i++) {
			list.add(items_a[items_o + t14977_i]!);
		}
		this._statements.truncate(from);
		return list;
	}

	List<SequenceBlockSection> sections(int from) {
		int t14981_p = this._sections.asSpan();
		List<SequenceBlockSection?> t14978_a = this._sections._items ?? (const <SequenceBlockSection?>[]);
		int t14979_o = t14981_p ~/ 67108864;
		int t14980_n = t14981_p % 67108864;
		List<SequenceBlockSection?> items_a = t14978_a;
		int items_o = t14979_o + from;
		int items_n = t14980_n - from;
		List<SequenceBlockSection> list = <SequenceBlockSection>[];
		for (int t14982_i = 0; t14982_i < items_n; t14982_i++) {
			list.add(items_a[items_o + t14982_i]!);
		}
		this._sections.truncate(from);
		return list;
	}

	void addActor(int index) {
		int box = this._actorBox.getItem(index);
		if (box == (-2147483648)) {
			this._actorBox.setItem(index, this._currentBox);
			return;
		}
		if (((this._currentBox >= 0) && (box >= 0)) && (box != this._currentBox)) {
			this._dbError = this._dbError ?? "A same participant should only be defined in one Box: ${this._ids.getItem(index)} can't be in '${this._boxTitles.getItem(box) ?? "undefined"}' and in '${this._boxTitles.getItem(this._currentBox) ?? "undefined"}' at the same time.";
		}
		if (box < 0) {
			this._actorBox.setItem(index, this._currentBox);
		}
	}

	void create(int index) {
		if (this._actorBox.getItem(index) != (-2147483648)) {
			this._dbError = this._dbError ?? "It is not possible to have actors with the same id, even if one is destroyed before the next is created. Use 'AS' aliases to simulate the behavior";
		}
		this._lastCreated = index;
		this.addActor(index);
	}

	void addMessage(int from, int to) {
		if (this._lastCreated >= 0) {
			if (to != this._lastCreated) {
				this._dbError = this._dbError ?? "The created participant undefined does not have an associated creating message after its declaration. Please check the sequence diagram.";
			} else {
				this._lastCreated = -1;
			}
		} else if (this._lastDestroyed >= 0) {
			if ((to != this._lastDestroyed) && (from != this._lastDestroyed)) {
				this._dbError = this._dbError ?? "The destroyed participant undefined does not have an associated destroying message after its declaration. Please check the sequence diagram.";
			} else {
				this._lastDestroyed = -1;
			}
		}
	}

	void deactivate(int index) {
		if (this._activations.getItem(index) < 1) {
			this._dbError = this._dbError ?? "Trying to inactivate an inactive participant (${this._ids.getItem(index)})";
		}
		this._activations.setItem(index, this._activations.getItem(index) - 1);
	}

	void checkMetadata(Uint16List metadata_a, int metadata_o, int metadata_n) {
		PooledChars yaml = PooledChars.ofInt(metadata_n + 4);
		try {
			if (CharSpan.containsCharSpanChar(metadata_a, metadata_o, metadata_n, 10)) {
				yaml.addRange(metadata_a, metadata_o, metadata_n);
				yaml.add(10);
			} else {
				yaml.addRange(chars("{\n"), 0, 2);
				yaml.addRange(metadata_a, metadata_o, metadata_n);
				yaml.addRange(chars("\n}"), 0, 2);
			}
			List<MermaidDiagnostic> diagnostics = <MermaidDiagnostic>[];
			int t14987_p = yaml.asSpan();
			Uint16List t14984_a = yaml._items ?? emptyU16;
			int t14985_o = t14987_p ~/ 67108864;
			int t14986_n = t14987_p % 67108864;
			if (YamlReader.read(t14984_a, t14985_o, t14986_n, diagnostics, this._context.limits, 1, 1, this._guard.checkpoint, null, false) == null) {
				this._dbError = this._dbError ?? ((diagnostics.length > 0) ? diagnostics[0].message : "The @{ } block is not valid YAML.");
			}
		} finally {
			yaml.dispose();
		}
	}

	int intern(SequenceToken token) {
		int text_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List text_a = this.text_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		int index;
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			index = this._ids.getOrAddCharSpan(text_a, text_o, text_n);
		} else {
			this._scratch.truncate(0);
			FlowchartText.restore(text_a, text_o, text_n, this._scratch);
			int t14991_p = this._scratch.asSpan();
			Uint16List t14988_a = this._scratch._items ?? emptyU16;
			int t14989_o = t14991_p ~/ 67108864;
			int t14990_n = t14991_p % 67108864;
			index = this._ids.getOrAddCharSpan(t14988_a, t14989_o, t14990_n);
		}
		while (this._actorBox.count < this._ids.count) {
			this._actorBox.add(-2147483648);
			this._activations.add(0);
		}
		return index;
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t14995_p = this._scratch.asSpan();
		Uint16List t14992_a = this._scratch._items ?? emptyU16;
		int t14993_o = t14995_p ~/ 67108864;
		int t14994_n = t14995_p % 67108864;
		return String.fromCharCodes(t14992_a, t14993_o, t14993_o + t14994_n);
	}

	bool fail(String? expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected ?? "";
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		SequenceToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t14996_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t14996_t.$1;
		int column = t14996_t.$2;
		(int, int) t14997_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t14997_t.$1;
		String? t14998_p = null;
		String message = (token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t14998_p = this._expected) != null) && (t14998_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55]), <String?>["End", "Error", "Skip", "AccDescrMultilineStart", "Newline", "Invalid", "Sd", "Participant", "ParticipantActor", "Create", "Destroy", "Box", "As", "Loop", "Rect", "Opt", "Alt", "Else", "Par", "ParOver", "And", "Critical", "Option", "Break", "EndKeyword", "RestOfLine", "LeftOf", "RightOf", "Links", "Link", "Properties", "Details", "Over", "Note", "Activate", "Deactivate", "Title", "LegacyTitle", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "Autonumber", "Off", "Comma", "Actor", "Num", "ConfigStart", "ConfigContent", "ConfigEnd", "Arrow", "Txt", "Plus", "Minus", "Central"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t15000_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t15000_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
