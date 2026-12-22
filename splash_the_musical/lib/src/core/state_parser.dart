// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<StateToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late StateDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	int _depth = 0;
	String? _expected = null;
	int _errorAt = 0;
	PooledStringTable _ids = PooledStringTable();
	PooledList<StateStatement> _statements = PooledList<StateStatement>();
	PooledChars _scratch = PooledChars();

	StateParser.ofCharSpanStateTokenSpanDiagramParseContextStateDocument(Uint16List text_a, int text_o, int text_n, List<StateToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, StateDocument document) {
		int t15394_o = text_o;
		int t15395_n = text_n;
		this.text_a = text_a;
		this._text_o = t15394_o;
		this._text_n = t15395_n;
		int t15396_o = tokens_o;
		int t15397_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t15396_o;
		this._tokens_n = t15397_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	StateParser();

	StateParser._copy(StateParser other) {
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
		this._depth = other._depth;
		this._expected = other._expected;
		this._errorAt = other._errorAt;
		this._ids = other._ids.copy();
		this._statements = other._statements.copy();
		this._scratch = other._scratch.copy();
	}

	StateParser copy() {
		return StateParser._copy(this);
	}

	static StateDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<StateToken> tokens = PooledList<StateToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t15402_p = text.asSpan();
			Uint16List t15399_a = text._items ?? emptyU16;
			int t15400_o = t15402_p ~/ 67108864;
			int t15401_n = t15402_p % 67108864;
			StateLexer.lex(t15399_a, t15400_o, t15401_n, tokens);
			StateDocument document = StateDocument();
			int t15406_p = text.asSpan();
			Uint16List t15403_a = text._items ?? emptyU16;
			int t15404_o = t15406_p ~/ 67108864;
			int t15405_n = t15406_p % 67108864;
			int t15410_p = tokens.asSpan();
			List<StateToken?> t15407_a = tokens._items ?? (const <StateToken?>[]);
			int t15408_o = t15410_p ~/ 67108864;
			int t15409_n = t15410_p % 67108864;
			StateParser parser = StateParser.ofCharSpanStateTokenSpanDiagramParseContextStateDocument(t15403_a, t15404_o, t15405_n, t15407_a, t15408_o, t15409_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
			} finally {
				parser.dispose();
			}
			String? error = null;
			if (StateData.mayFail(document) && ((error = StateData.from(document, null).error) != null)) {
				(int, int) t15413_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
				int line = t15413_t.$1;
				int column = t15413_t.$2;
				context.addErrorStringIntInt(error!, line, column);
				return null;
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
		this._scratch.dispose();
	}

	StateToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	StateToken take() {
		StateToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		while (this.peek == 3) {
			this.take();
		}
		if (this.peek != 4) {
			return this.fail("'SPACE', 'NL', 'SD'");
		}
		int t15417_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t15414_a = this.text_a;
		int t15415_o = t15417_p ~/ 67108864;
		int t15416_n = t15417_p % 67108864;
		int t15421_p = StateLexer.trim(t15414_a, t15415_o, t15416_n);
		Uint16List t15418_a = t15414_a;
		int t15419_o = t15421_p ~/ 67108864;
		int t15420_n = t15421_p % 67108864;
		this._document.keyword = this.plain(t15418_a, t15419_o, t15420_n);
		return this.parseDocument(false, this._document.statements);
	}

	bool parseDocument(bool inStruct, List<StateStatement> statements) {
		int frame = this._statements.count;
		while (true) {
			int t15422_s = this.peek;
			if (t15422_s == 3) {
				this.take();
				continue;
			} else if (((t15422_s == 35) && inStruct) || ((t15422_s == 0) && (!inStruct))) {
				int t15426_p = this._statements.asSpan();
				List<StateStatement?> t15423_a = this._statements._items ?? (const <StateStatement?>[]);
				int t15424_o = t15426_p ~/ 67108864;
				int t15425_n = t15426_p % 67108864;
				int t15427_o = t15424_o + frame;
				int t15428_n = t15425_n - frame;
				for (int t15429_i = 0; t15429_i < t15428_n; t15429_i++) {
					statements.add(t15423_a[t15427_o + t15429_i]!);
				}
				this._statements.truncate(frame);
				return true;
			}
			if (!this.parseStatement()) {
				return false;
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
	}

	bool parseStatement() {
		StateToken token = this.current;
		int t15430_s = token.kind;
		if (t15430_s == 17) {
			{
				this.take();
				if (this.peek != 19) {
					return this.fail("'DEFAULT', 'CLASSDEF_ID'");
				}
				int t15434_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15431_a = this.text_a;
				int t15432_o = t15434_p ~/ 67108864;
				int t15433_n = t15434_p % 67108864;
				int t15438_p = StateLexer.trim(t15431_a, t15432_o, t15433_n);
				Uint16List t15435_a = t15431_a;
				int t15436_o = t15438_p ~/ 67108864;
				int t15437_n = t15438_p % 67108864;
				String name = this.id(t15435_a, t15436_o, t15437_n);
				if (this.peek != 20) {
					return this.fail("'CLASSDEF_STYLEOPTS'");
				}
				int t15442_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15439_a = this.text_a;
				int t15440_o = t15442_p ~/ 67108864;
				int t15441_n = t15442_p % 67108864;
				int t15446_p = StateLexer.trim(t15439_a, t15440_o, t15441_n);
				Uint16List t15443_a = t15439_a;
				int t15444_o = t15446_p ~/ 67108864;
				int t15445_n = t15446_p % 67108864;
				this._statements.add(StateClassDefinition(name, this.plain(t15443_a, t15444_o, t15445_n)));
				return true;
			}
		} else if (t15430_s == 24) {
			{
				this.take();
				if (this.peek != 25) {
					return this.fail("'STYLE_IDS'");
				}
				int t15450_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15447_a = this.text_a;
				int t15448_o = t15450_p ~/ 67108864;
				int t15449_n = t15450_p % 67108864;
				int t15454_p = StateLexer.trim(t15447_a, t15448_o, t15449_n);
				Uint16List t15451_a = t15447_a;
				int t15452_o = t15454_p ~/ 67108864;
				int t15453_n = t15454_p % 67108864;
				String ids = this.plain(t15451_a, t15452_o, t15453_n);
				if (this.peek != 26) {
					return this.fail("'STYLEDEF_STYLEOPTS'");
				}
				int t15458_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15455_a = this.text_a;
				int t15456_o = t15458_p ~/ 67108864;
				int t15457_n = t15458_p % 67108864;
				int t15462_p = StateLexer.trim(t15455_a, t15456_o, t15457_n);
				Uint16List t15459_a = t15455_a;
				int t15460_o = t15462_p ~/ 67108864;
				int t15461_n = t15462_p % 67108864;
				this._statements.add(StateStyle(ids, this.plain(t15459_a, t15460_o, t15461_n)));
				return true;
			}
		} else if (t15430_s == 21) {
			{
				this.take();
				if (this.peek != 22) {
					return this.fail("'CLASSENTITY_IDS'");
				}
				int t15466_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15463_a = this.text_a;
				int t15464_o = t15466_p ~/ 67108864;
				int t15465_n = t15466_p % 67108864;
				int t15470_p = StateLexer.trim(t15463_a, t15464_o, t15465_n);
				Uint16List t15467_a = t15463_a;
				int t15468_o = t15470_p ~/ 67108864;
				int t15469_n = t15470_p % 67108864;
				String ids = this.plain(t15467_a, t15468_o, t15469_n);
				if (this.peek != 23) {
					return this.fail("'STYLECLASS'");
				}
				int t15474_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15471_a = this.text_a;
				int t15472_o = t15474_p ~/ 67108864;
				int t15473_n = t15474_p % 67108864;
				int t15478_p = StateLexer.trim(t15471_a, t15472_o, t15473_n);
				Uint16List t15475_a = t15471_a;
				int t15476_o = t15478_p ~/ 67108864;
				int t15477_n = t15478_p % 67108864;
				this._statements.add(StateClassAssignment(ids, this.id(t15475_a, t15476_o, t15477_n)));
				return true;
			}
		} else if ((t15430_s == 32) || (t15430_s == 41)) {
			{
				StateRef? from = this.parseIdStatement();
				if (from == null) {
					return false;
				}
				if (this.peek == 43) {
					this.take();
					int t15479_p;
					if (!(((t15479_p = this.peek) == 32) || (t15479_p == 41))) {
						return this.fail("'ID', 'EDGE_STATE'");
					}
					StateRef? to = this.parseIdStatement();
					if (to == null) {
						return false;
					}
					StateTransition t15480_new = StateTransition(from!, to!);
					t15480_new.label = (this.peek == 42) ? this.description(this.take()) : null;
					this._statements.add(t15480_new);
					return true;
				}
				StateDeclaration t15481_new = StateDeclaration(from!);
				t15481_new.description = (this.peek == 42) ? this.description(this.take()) : null;
				this._statements.add(t15481_new);
				return true;
			}
		} else if (t15430_s == 40) {
			this.take();
			this._statements.add(StateHideEmptyDescription());
			return true;
		} else if (t15430_s == 10) {
			this.take();
			if (this.peek != 11) {
				return this.fail("'WIDTH'");
			}
			int t15485_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15482_a = this.text_a;
			int t15483_o = t15485_p ~/ 67108864;
			int t15484_n = t15485_p % 67108864;
			this._statements.add(StateScale(this.plain(t15482_a, t15483_o, t15484_n)));
			return true;
		} else if (t15430_s == 33) {
			{
				int t15489_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15486_a = this.text_a;
				int t15487_o = t15489_p ~/ 67108864;
				int t15488_n = t15489_p % 67108864;
				StateBlock block = StateBlock(this.id(t15486_a, t15487_o, t15488_n));
				this._statements.add(block);
				return this.parseBody(block);
			}
		} else if (t15430_s == 30) {
			{
				int t15493_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15490_a = this.text_a;
				int t15491_o = t15493_p ~/ 67108864;
				int t15492_n = t15493_p % 67108864;
				String description = this.plain(t15490_a, t15491_o, t15492_n);
				if (this.peek != 31) {
					return this.fail("'AS'");
				}
				this.take();
				if (this.peek != 32) {
					return this.fail("'ID'");
				}
				int t15497_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15494_a = this.text_a;
				int t15495_o = t15497_p ~/ 67108864;
				int t15496_n = t15497_p % 67108864;
				int t15501_p = StateLexer.trim(t15494_a, t15495_o, t15496_n);
				Uint16List t15498_a = t15494_a;
				int t15499_o = t15501_p ~/ 67108864;
				int t15500_n = t15501_p % 67108864;
				StateBlock block = StateBlock(this.id(t15498_a, t15499_o, t15500_n));
				block.description = description;
				this._statements.add(block);
				return this.parseBody(block);
			}
		} else if (((t15430_s == 27) || (t15430_s == 28)) || (t15430_s == 29)) {
			this.take();
			int t15505_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t15502_a = this.text_a;
			int t15503_o = t15505_p ~/ 67108864;
			int t15504_n = t15505_p % 67108864;
			StateBlock t15506_new = StateBlock(this.id(t15502_a, t15503_o, t15504_n));
			int t15507_s;
			t15506_new.kind = ((t15507_s = token.kind) == 27) ? 1 : ((t15507_s == 28) ? 2 : 3);
			this._statements.add(t15506_new);
			return true;
		} else if (t15430_s == 44) {
			this.take();
			this._statements.add(StateDivider());
			return true;
		} else if (t15430_s == 36) {
			return this.parseNote();
		} else if (t15430_s == 9) {
			this.take();
			int t15508_s;
			this._statements.add(StateDirection(((t15508_s = token.direction) == 0) ? "TB" : ((t15508_s == 1) ? "BT" : ((t15508_s == 2) ? "RL" : "LR"))));
			return true;
		} else if (t15430_s == 12) {
			this.take();
			if (this.peek != 13) {
				return this.fail("'acc_title_value'");
			}
			int t15512_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15509_a = this.text_a;
			int t15510_o = t15512_p ~/ 67108864;
			int t15511_n = t15512_p % 67108864;
			int t15516_p = StateLexer.trim(t15509_a, t15510_o, t15511_n);
			Uint16List t15513_a = t15509_a;
			int t15514_o = t15516_p ~/ 67108864;
			int t15515_n = t15516_p % 67108864;
			this._document.accessibilityTitle = this.plain(t15513_a, t15514_o, t15515_n);
			return true;
		} else if (t15430_s == 14) {
			this.take();
			if (this.peek != 15) {
				return this.fail("'acc_descr_value'");
			}
			int t15520_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15517_a = this.text_a;
			int t15518_o = t15520_p ~/ 67108864;
			int t15519_n = t15520_p % 67108864;
			int t15524_p = StateLexer.trim(t15517_a, t15518_o, t15519_n);
			Uint16List t15521_a = t15517_a;
			int t15522_o = t15524_p ~/ 67108864;
			int t15523_n = t15524_p % 67108864;
			this._document.accessibilityDescription = this.plain(t15521_a, t15522_o, t15523_n);
			return true;
		} else if (t15430_s == 16) {
			int t15528_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15525_a = this.text_a;
			int t15526_o = t15528_p ~/ 67108864;
			int t15527_n = t15528_p % 67108864;
			int t15532_p = StateLexer.trim(t15525_a, t15526_o, t15527_n);
			Uint16List t15529_a = t15525_a;
			int t15530_o = t15532_p ~/ 67108864;
			int t15531_n = t15532_p % 67108864;
			this._document.accessibilityDescription = this.plain(t15529_a, t15530_o, t15531_n);
			return true;
		} else if (t15430_s == 5) {
			return this.parseClick();
		} else {
			return this.fail(null);
		}
	}

	bool parseBody(StateBlock block) {
		if (this.peek != 34) {
			return true;
		}
		this.take();
		this._depth++;
		this._guard.depth(this._depth, this._cursor);
		List<StateStatement> statements = <StateStatement>[];
		if (!this.parseDocument(true, statements)) {
			return false;
		}
		this._depth--;
		this.take();
		block.statements = statements;
		return true;
	}

	StateRef? parseIdStatement() {
		int t15536_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t15533_a = this.text_a;
		int t15534_o = t15536_p ~/ 67108864;
		int t15535_n = t15536_p % 67108864;
		int t15540_p = StateLexer.trim(t15533_a, t15534_o, t15535_n);
		Uint16List t15537_a = t15533_a;
		int t15538_o = t15540_p ~/ 67108864;
		int t15539_n = t15540_p % 67108864;
		String id = this.id(t15537_a, t15538_o, t15539_n);
		StateRef state = StateRef(id);
		if (this.peek == 45) {
			this.take();
			if (this.peek != 32) {
				this.fail("'ID'");
				return null;
			}
			int t15544_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15541_a = this.text_a;
			int t15542_o = t15544_p ~/ 67108864;
			int t15543_n = t15544_p % 67108864;
			int t15548_p = StateLexer.trim(t15541_a, t15542_o, t15543_n);
			Uint16List t15545_a = t15541_a;
			int t15546_o = t15548_p ~/ 67108864;
			int t15547_n = t15548_p % 67108864;
			state.className = this.id(t15545_a, t15546_o, t15547_n);
		}
		return state;
	}

	bool parseNote() {
		this.take();
		int t15549_p;
		if (((t15549_p = this.peek) == 37) || (t15549_p == 38)) {
			int position = (this.take().kind == 37) ? 0 : 1;
			if (this.peek != 32) {
				return this.fail("'ID'");
			}
			int t15553_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15550_a = this.text_a;
			int t15551_o = t15553_p ~/ 67108864;
			int t15552_n = t15553_p % 67108864;
			int t15557_p = StateLexer.trim(t15550_a, t15551_o, t15552_n);
			Uint16List t15554_a = t15550_a;
			int t15555_o = t15557_p ~/ 67108864;
			int t15556_n = t15557_p % 67108864;
			String id = this.id(t15554_a, t15555_o, t15556_n);
			if (this.peek != 39) {
				return this.fail("'NOTE_TEXT'");
			}
			int t15561_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15558_a = this.text_a;
			int t15559_o = t15561_p ~/ 67108864;
			int t15560_n = t15561_p % 67108864;
			int t15565_p = StateLexer.trim(t15558_a, t15559_o, t15560_n);
			Uint16List t15562_a = t15558_a;
			int t15563_o = t15565_p ~/ 67108864;
			int t15564_n = t15565_p % 67108864;
			this._statements.add(StateNote(position, id, this.plain(t15562_a, t15563_o, t15564_n)));
			return true;
		}
		if (this.peek != 39) {
			return this.fail("'left_of', 'right_of', 'NOTE_TEXT'");
		}
		int t15569_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t15566_a = this.text_a;
		int t15567_o = t15569_p ~/ 67108864;
		int t15568_n = t15569_p % 67108864;
		int t15573_p = StateLexer.trim(t15566_a, t15567_o, t15568_n);
		Uint16List t15570_a = t15566_a;
		int t15571_o = t15573_p ~/ 67108864;
		int t15572_n = t15573_p % 67108864;
		String text = this.plain(t15570_a, t15571_o, t15572_n);
		if (this.peek != 31) {
			return this.fail("'AS'");
		}
		this.take();
		if (this.peek != 32) {
			return this.fail("'ID'");
		}
		int t15577_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t15574_a = this.text_a;
		int t15575_o = t15577_p ~/ 67108864;
		int t15576_n = t15577_p % 67108864;
		int t15581_p = StateLexer.trim(t15574_a, t15575_o, t15576_n);
		Uint16List t15578_a = t15574_a;
		int t15579_o = t15581_p ~/ 67108864;
		int t15580_n = t15581_p % 67108864;
		this._statements.add(StateFloatingNote(text, this.id(t15578_a, t15579_o, t15580_n)));
		return true;
	}

	bool parseClick() {
		this.take();
		int t15582_p;
		if (!(((t15582_p = this.peek) == 32) || (t15582_p == 41))) {
			return this.fail("'ID', 'EDGE_STATE'");
		}
		StateRef? state = this.parseIdStatement();
		if (state == null) {
			return false;
		}
		bool href = this.peek == 6;
		if (href) {
			this.take();
		}
		if (this.peek != 7) {
			return this.fail(href ? "'STRING'" : "'STRING', 'HREF'");
		}
		String first = this.unquote(this.take());
		String? tooltip = null;
		if (!href) {
			if (this.peek != 7) {
				return this.fail("'STRING'");
			}
			tooltip = this.unquote(this.take());
		}
		if (this.peek != 3) {
			return this.fail("'NL'");
		}
		this.take();
		StateClick t15583_new = StateClick(state!, first);
		t15583_new.tooltip = tooltip;
		this._statements.add(t15583_new);
		return true;
	}

	String description(StateToken token) {
		int text_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List text_a = this.text_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		Uint16List t15588_a;
		int t15589_o;
		int t15590_n;
		if ((text_n > 0) && (text_a[text_o] == 58)) {
			int t15587_p = StateLexer.trim(text_a, text_o + 1, text_n - 1);
			Uint16List t15584_a = text_a;
			int t15585_o = t15587_p ~/ 67108864;
			int t15586_n = t15587_p % 67108864;
			t15588_a = t15584_a;
			t15589_o = t15585_o;
			t15590_n = t15586_n;
		} else {
			t15588_a = text_a;
			t15589_o = text_o;
			t15590_n = text_n;
		}
		return this.plain(t15588_a, t15589_o, t15590_n);
	}

	String unquote(StateToken token) {
		int text_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List text_a = this.text_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		return this.plain(text_a, (text_n >= 2) ? (text_o + 1) : text_o, (text_n >= 2) ? ((text_n - 1) - 1) : text_n);
	}

	String id(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return this._ids.getItem(this._ids.getOrAddCharSpan(text_a, text_o, text_n));
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t15594_p = this._scratch.asSpan();
		Uint16List t15591_a = this._scratch._items ?? emptyU16;
		int t15592_o = t15594_p ~/ 67108864;
		int t15593_n = t15594_p % 67108864;
		return this._ids.getItem(this._ids.getOrAddCharSpan(t15591_a, t15592_o, t15593_n));
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t15598_p = this._scratch.asSpan();
		Uint16List t15595_a = this._scratch._items ?? emptyU16;
		int t15596_o = t15598_p ~/ 67108864;
		int t15597_n = t15598_p % 67108864;
		return String.fromCharCodes(t15595_a, t15596_o, t15596_o + t15597_n);
	}

	bool fail(String? expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected ?? "";
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		StateToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t15599_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t15599_t.$1;
		int column = t15599_t.$2;
		(int, int) t15600_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t15600_t.$1;
		int t15601_s;
		String? t15610_p = null;
		String t15612_c;
		if ((t15601_s = token.kind) == 1) {
			t15612_c = "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}";
		} else if (t15601_s == 2) {
			int t15605_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t15602_a = this.text_a;
			int t15603_o = t15605_p ~/ 67108864;
			int t15604_n = t15605_p % 67108864;
			int t15609_p = StateLexer.trim(t15602_a, t15603_o, t15604_n);
			Uint16List t15606_a = t15602_a;
			int t15607_o = t15609_p ~/ 67108864;
			int t15608_n = t15609_p % 67108864;
			t15612_c = "Error: State name must be a single word. Found: \"${String.fromCharCodes(t15606_a, t15607_o, t15607_o + t15608_n)}\"";
		} else {
			t15612_c = "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t15610_p = this._expected) != null) && (t15610_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46]), <String?>["End", "Error", "MultiWordState", "Nl", "Sd", "Click", "Href", "String", "Default", "Direction", "Scale", "Width", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "ClassDef", "DefaultClassDefId", "ClassDefId", "ClassDefStyleOpts", "Class", "ClassEntityIds", "StyleClass", "Style", "StyleIds", "StyleDefStyleOpts", "Fork", "Join", "Choice", "StateDescr", "As", "Id", "CompositState", "StructStart", "StructStop", "Note", "LeftOf", "RightOf", "NoteText", "HideEmpty", "EdgeState", "Descr", "Arrow", "Concurrent", "StyleSeparator", "Invalid"])}'";
		}
		String message = t15612_c;
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t15613_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t15613_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
