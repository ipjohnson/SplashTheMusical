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
		int t15023_o = text_o;
		int t15024_n = text_n;
		this.text_a = text_a;
		this._text_o = t15023_o;
		this._text_n = t15024_n;
		int t15025_o = tokens_o;
		int t15026_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t15025_o;
		this._tokens_n = t15026_n;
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
			int t15031_p = text.asSpan();
			Uint16List t15028_a = text._items ?? emptyU16;
			int t15029_o = t15031_p ~/ 67108864;
			int t15030_n = t15031_p % 67108864;
			SequenceLexer.lex(t15028_a, t15029_o, t15030_n, tokens);
			SequenceDocument document = SequenceDocument();
			int t15035_p = text.asSpan();
			Uint16List t15032_a = text._items ?? emptyU16;
			int t15033_o = t15035_p ~/ 67108864;
			int t15034_n = t15035_p % 67108864;
			int t15039_p = tokens.asSpan();
			List<SequenceToken?> t15036_a = tokens._items ?? (const <SequenceToken?>[]);
			int t15037_o = t15039_p ~/ 67108864;
			int t15038_n = t15039_p % 67108864;
			SequenceParser parser = SequenceParser.ofCharSpanSequenceTokenSpanDiagramParseContextSequenceDocument(t15032_a, t15033_o, t15034_n, t15036_a, t15037_o, t15038_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				String? error = null;
				if ((error = parser._dbError) != null) {
					(int, int) t15042_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
					int bodyLine = t15042_t.$1;
					context.addErrorStringIntInt(error!, bodyLine, 1);
					return null;
				}
				List<SequenceStatement> t15043_l = document.statements;
				int t15047_p = parser._statements.asSpan();
				List<SequenceStatement?> t15044_a = parser._statements._items ?? (const <SequenceStatement?>[]);
				int t15045_o = t15047_p ~/ 67108864;
				int t15046_n = t15047_p % 67108864;
				for (int t15048_i = 0; t15048_i < t15046_n; t15048_i++) {
					t15043_l.add(t15044_a[t15045_o + t15048_i]!);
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
			int t15049_s = this.peek;
			if ((t15049_s == 4) || (t15049_s == 5)) {
				this.take();
				continue;
			} else if (((((((((((((((((((((((((((t15049_s == 7) || (t15049_s == 8)) || (t15049_s == 10)) || (t15049_s == 9)) || (t15049_s == 11)) || (t15049_s == 46)) || (t15049_s == 29)) || (t15049_s == 43)) || (t15049_s == 34)) || (t15049_s == 35)) || (t15049_s == 33)) || (t15049_s == 28)) || (t15049_s == 30)) || (t15049_s == 31)) || (t15049_s == 36)) || (t15049_s == 37)) || (t15049_s == 38)) || (t15049_s == 40)) || (t15049_s == 42)) || (t15049_s == 13)) || (t15049_s == 14)) || (t15049_s == 15)) || (t15049_s == 16)) || (t15049_s == 18)) || (t15049_s == 19)) || (t15049_s == 21)) || (t15049_s == 23)) {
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
		int t15050_s = this.peek;
		int t15052_p;
		if (((t15050_s == 7) || (t15050_s == 8)) || (t15050_s == 10)) {
			return this.parseParticipant(false);
		} else if (t15050_s == 9) {
			this.take();
			int t15051_p;
			return ((((t15051_p = this.peek) == 7) || (t15051_p == 8)) || (t15051_p == 10)) ? this.parseParticipant(true) : this.fail("'participant', 'participant_actor', 'destroy'");
		} else if (t15050_s == 11) {
			return this.parseBox();
		} else if ((t15050_s == 29) && (!(((t15052_p = this.peekAt(1)) == 51) || (t15052_p == 55)))) {
			return this.parseActorData(1);
		} else if ((t15050_s == 46) || (t15050_s == 29)) {
			return this.parseSignal();
		} else if (t15050_s == 43) {
			return this.parseAutonumber();
		} else if ((t15050_s == 34) || (t15050_s == 35)) {
			return this.parseActivation();
		} else if (t15050_s == 33) {
			return this.parseNote();
		} else if (t15050_s == 28) {
			return this.parseActorData(0);
		} else if (t15050_s == 30) {
			return this.parseActorData(2);
		} else if (t15050_s == 31) {
			return this.parseActorData(3);
		} else if ((t15050_s == 36) || (t15050_s == 37)) {
			{
				SequenceToken token = this.take();
				int t15056_p = token.text(this.text_a, this._text_o, this._text_n);
				Uint16List t15053_a = this.text_a;
				int t15054_o = t15056_p ~/ 67108864;
				int t15055_n = t15056_p % 67108864;
				int t15057_s = (token.kind == 36) ? 6 : 7;
				this._document.diagramTitle = this.plain(t15053_a, t15054_o + t15057_s, t15055_n - t15057_s);
				return true;
			}
		} else if (t15050_s == 38) {
			this.take();
			if (this.peek != 39) {
				return this.fail("'acc_title_value'");
			}
			int t15061_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15058_a = this.text_a;
			int t15059_o = t15061_p ~/ 67108864;
			int t15060_n = t15061_p % 67108864;
			int t15065_p = StateLexer.trim(t15058_a, t15059_o, t15060_n);
			Uint16List t15062_a = t15058_a;
			int t15063_o = t15065_p ~/ 67108864;
			int t15064_n = t15065_p % 67108864;
			this._document.accessibilityTitle = this.plain(t15062_a, t15063_o, t15064_n);
			return true;
		} else if (t15050_s == 40) {
			this.take();
			if (this.peek != 41) {
				return this.fail("'acc_descr_value'");
			}
			int t15069_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15066_a = this.text_a;
			int t15067_o = t15069_p ~/ 67108864;
			int t15068_n = t15069_p % 67108864;
			int t15073_p = StateLexer.trim(t15066_a, t15067_o, t15068_n);
			Uint16List t15070_a = t15066_a;
			int t15071_o = t15073_p ~/ 67108864;
			int t15072_n = t15073_p % 67108864;
			this._document.accessibilityDescription = this.plain(t15070_a, t15071_o, t15072_n);
			return true;
		} else if (t15050_s == 42) {
			int t15077_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15074_a = this.text_a;
			int t15075_o = t15077_p ~/ 67108864;
			int t15076_n = t15077_p % 67108864;
			int t15081_p = StateLexer.trim(t15074_a, t15075_o, t15076_n);
			Uint16List t15078_a = t15074_a;
			int t15079_o = t15081_p ~/ 67108864;
			int t15080_n = t15081_p % 67108864;
			this._document.accessibilityDescription = this.plain(t15078_a, t15079_o, t15080_n);
			return true;
		} else if (t15050_s == 13) {
			return this.parseBlock(0, 0);
		} else if (t15050_s == 14) {
			return this.parseBlock(1, 0);
		} else if (t15050_s == 15) {
			return this.parseBlock(2, 0);
		} else if (t15050_s == 23) {
			return this.parseBlock(7, 0);
		} else if (t15050_s == 16) {
			return this.parseBlock(3, 17);
		} else if (t15050_s == 18) {
			return this.parseBlock(4, 20);
		} else if (t15050_s == 19) {
			return this.parseBlock(5, 20);
		} else if (t15050_s == 21) {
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
				SequenceParticipant t15082_new = SequenceParticipant(this._ids.getItem(index), 0);
				t15082_new.created = true;
				this._statements.add(t15082_new);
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
			int t15086_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15083_a = this.text_a;
			int t15084_o = t15086_p ~/ 67108864;
			int t15085_n = t15086_p % 67108864;
			int t15090_p = StateLexer.trim(t15083_a, t15084_o, t15085_n);
			Uint16List t15087_a = t15083_a;
			int t15088_o = t15090_p ~/ 67108864;
			int t15089_n = t15090_p % 67108864;
			metadata_a = t15087_a;
			metadata_o = t15088_o;
			metadata_n = t15089_n;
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
			int t15094_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15091_a = this.text_a;
			int t15092_o = t15094_p ~/ 67108864;
			int t15093_n = t15094_p % 67108864;
			int t15098_p = SequenceText.parseMessage(t15091_a, t15092_o, t15093_n, wrap);
			Uint16List t15095_a = t15091_a;
			int t15096_o = t15098_p ~/ 67108864;
			int t15097_n = t15098_p % 67108864;
			description = this.plain(t15095_a, t15096_o, t15097_n);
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
		SequenceParticipant t15099_new = SequenceParticipant(this._ids.getItem(index), (keyword == 8) ? 1 : 0);
		t15099_new.created = created;
		t15099_new.description = description;
		t15099_new.wrap = wrap[0];
		t15099_new.metadata = hasMetadata ? this.plain(metadata_a, metadata_o, metadata_n) : null;
		this._statements.add(t15099_new);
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
		int t15103_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t15100_a = this.text_a;
		int t15101_o = t15103_p ~/ 67108864;
		int t15102_n = t15103_p % 67108864;
		SequenceBoxData.parse(t15100_a, t15101_o, t15102_n, colorText_a, colorText_o, colorText_n, titleText_a, titleText_o, titleText_n, wrap);
		String color = (colorText_n[0] == 0) ? "transparent" : this.plain(colorText_a[0]!, colorText_o[0], colorText_n[0]);
		String? title = (titleText_n[0] == 0) ? null : this.plain(titleText_a[0]!, titleText_o[0], titleText_n[0]);
		this._currentBox = this._boxTitles.count;
		this._boxTitles.add(title);
		int from = this._statements.count;
		while (true) {
			if (this.peek == 4) {
				this.take();
			} else {
				int t15104_p;
				if ((((t15104_p = this.peek) == 7) || (t15104_p == 8)) || (t15104_p == 10)) {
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
		SequenceBox t15105_new = SequenceBox();
		t15105_new.color = color;
		t15105_new.title = title;
		t15105_new.wrap = wrap[0];
		t15105_new.statements = this.statements(from);
		this._statements.add(t15105_new);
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
		int t15106_s = this.peek;
		if (t15106_s == 55) {
			this.take();
			modifier = (modifier == 0) ? 3 : 5;
		} else if ((t15106_s == 53) && (modifier == 0)) {
			this.take();
			modifier = 1;
		} else if ((t15106_s == 54) && (modifier == 0)) {
			this.take();
			modifier = 2;
		}
		int t15107_p;
		if (!(((t15107_p = this.peek) == 46) || (t15107_p == 29))) {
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
		SequenceMessage t15108_new = SequenceMessage(this._ids.getItem(from), this._ids.getItem(to), arrow);
		t15108_new.modifier = modifier;
		t15108_new.text = text[0]!;
		t15108_new.wrap = wrap[0];
		this._statements.add(t15108_new);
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
		int t15112_p = StateLexer.trimEnd(token_a, token_o, token_n);
		Uint16List t15109_a = token_a;
		int t15110_o = t15112_p ~/ 67108864;
		int t15111_n = t15112_p % 67108864;
		int message_p = SequenceText.parseMessage(t15109_a, t15110_o + 1, t15111_n - 1, wrap);
		Uint16List message_a = t15109_a;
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
		SequenceAutonumber t15113_new = SequenceAutonumber();
		t15113_new.start = start;
		t15113_new.step = step;
		t15113_new.visible = visible;
		this._statements.add(t15113_new);
		return true;
	}

	double number(SequenceToken token) {
		int t15117_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t15114_a = this.text_a;
		int t15115_o = t15117_p ~/ 67108864;
		int t15116_n = t15117_p % 67108864;
		return doubleParseSpan(t15114_a, t15115_o, t15116_n, 32);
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
		int t15118_s = this.peek;
		if (t15118_s == 26) {
			placement = 0;
		} else if (t15118_s == 27) {
			placement = 1;
		} else if (t15118_s == 32) {
			placement = 2;
		} else {
			return this.fail("'left_of', 'right_of', 'over'");
		}
		this.take();
		int t15119_p;
		if (!(((t15119_p = this.peek) == 46) || (t15119_p == 29))) {
			return this.fail("'ACTOR'");
		}
		int first = this.intern(this.take());
		int second = -1;
		if ((placement == 2) && (this.peek == 45)) {
			this.take();
			int t15120_p;
			if (!(((t15120_p = this.peek) == 46) || (t15120_p == 29))) {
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
		SequenceNote t15121_new = SequenceNote(placement, this._ids.getItem(first), (second >= 0) ? this._ids.getItem(second) : null);
		t15121_new.text = text[0]!;
		t15121_new.wrap = wrap[0];
		this._statements.add(t15121_new);
		return true;
	}

	bool parseActorData(int kind) {
		this.take();
		int t15122_p;
		if (!(((t15122_p = this.peek) == 46) || (t15122_p == 29))) {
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
		int t15126_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t15123_a = this.text_a;
		int t15124_o = t15126_p ~/ 67108864;
		int t15125_n = t15126_p % 67108864;
		int t15130_p = SequenceText.parseMessage(t15123_a, t15124_o, t15125_n, wrap);
		Uint16List t15127_a = t15123_a;
		int t15128_o = t15130_p ~/ 67108864;
		int t15129_n = t15130_p % 67108864;
		String text = this.plain(t15127_a, t15128_o, t15129_n);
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
			int t15134_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15131_a = this.text_a;
			int t15132_o = t15134_p ~/ 67108864;
			int t15133_n = t15134_p % 67108864;
			int t15138_p = SequenceText.parseMessage(t15131_a, t15132_o, t15133_n, sectionWrap);
			Uint16List t15135_a = t15131_a;
			int t15136_o = t15138_p ~/ 67108864;
			int t15137_n = t15138_p % 67108864;
			String sectionText = this.plain(t15135_a, t15136_o, t15137_n);
			int sectionFrom = this._statements.count;
			if (!this.parseDocument()) {
				return false;
			}
			SequenceBlockSection t15139_new = SequenceBlockSection();
			t15139_new.text = sectionText;
			t15139_new.wrap = sectionWrap[0];
			t15139_new.statements = this.statements(sectionFrom);
			this._sections.add(t15139_new);
		}
		if (this.peek != 24) {
			return this.fail("'end'");
		}
		this.take();
		this._depth--;
		SequenceBlock block;
		if (sectionsFrom == this._sections.count) {
			SequenceBlock t15140_new = SequenceBlock(kind);
			t15140_new.text = text;
			t15140_new.wrap = wrap[0];
			t15140_new.statements = statements;
			block = t15140_new;
		} else {
			SequenceBlock t15141_new = SequenceBlock(kind);
			t15141_new.text = text;
			t15141_new.wrap = wrap[0];
			t15141_new.statements = statements;
			t15141_new.sections = this.sections(sectionsFrom);
			block = t15141_new;
		}
		this._statements.add(block);
		return true;
	}

	List<SequenceStatement> statements(int from) {
		int t15145_p = this._statements.asSpan();
		List<SequenceStatement?> t15142_a = this._statements._items ?? (const <SequenceStatement?>[]);
		int t15143_o = t15145_p ~/ 67108864;
		int t15144_n = t15145_p % 67108864;
		List<SequenceStatement?> items_a = t15142_a;
		int items_o = t15143_o + from;
		int items_n = t15144_n - from;
		List<SequenceStatement> list = <SequenceStatement>[];
		for (int t15146_i = 0; t15146_i < items_n; t15146_i++) {
			list.add(items_a[items_o + t15146_i]!);
		}
		this._statements.truncate(from);
		return list;
	}

	List<SequenceBlockSection> sections(int from) {
		int t15150_p = this._sections.asSpan();
		List<SequenceBlockSection?> t15147_a = this._sections._items ?? (const <SequenceBlockSection?>[]);
		int t15148_o = t15150_p ~/ 67108864;
		int t15149_n = t15150_p % 67108864;
		List<SequenceBlockSection?> items_a = t15147_a;
		int items_o = t15148_o + from;
		int items_n = t15149_n - from;
		List<SequenceBlockSection> list = <SequenceBlockSection>[];
		for (int t15151_i = 0; t15151_i < items_n; t15151_i++) {
			list.add(items_a[items_o + t15151_i]!);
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
			int t15156_p = yaml.asSpan();
			Uint16List t15153_a = yaml._items ?? emptyU16;
			int t15154_o = t15156_p ~/ 67108864;
			int t15155_n = t15156_p % 67108864;
			if (YamlReader.read(t15153_a, t15154_o, t15155_n, diagnostics, this._context.limits, 1, 1, this._guard.checkpoint, null, false, null) == null) {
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
			int t15160_p = this._scratch.asSpan();
			Uint16List t15157_a = this._scratch._items ?? emptyU16;
			int t15158_o = t15160_p ~/ 67108864;
			int t15159_n = t15160_p % 67108864;
			index = this._ids.getOrAddCharSpan(t15157_a, t15158_o, t15159_n);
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
		int t15164_p = this._scratch.asSpan();
		Uint16List t15161_a = this._scratch._items ?? emptyU16;
		int t15162_o = t15164_p ~/ 67108864;
		int t15163_n = t15164_p % 67108864;
		return String.fromCharCodes(t15161_a, t15162_o, t15162_o + t15163_n);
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
		(int, int) t15165_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t15165_t.$1;
		int column = t15165_t.$2;
		(int, int) t15166_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t15166_t.$1;
		String? t15167_p = null;
		String message = (token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t15167_p = this._expected) != null) && (t15167_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55]), <String?>["End", "Error", "Skip", "AccDescrMultilineStart", "Newline", "Invalid", "Sd", "Participant", "ParticipantActor", "Create", "Destroy", "Box", "As", "Loop", "Rect", "Opt", "Alt", "Else", "Par", "ParOver", "And", "Critical", "Option", "Break", "EndKeyword", "RestOfLine", "LeftOf", "RightOf", "Links", "Link", "Properties", "Details", "Over", "Note", "Activate", "Deactivate", "Title", "LegacyTitle", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "Autonumber", "Off", "Comma", "Actor", "Num", "ConfigStart", "ConfigContent", "ConfigEnd", "Arrow", "Txt", "Plus", "Minus", "Central"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t15169_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t15169_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
