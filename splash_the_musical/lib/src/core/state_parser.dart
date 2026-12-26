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
		int t15563_o = text_o;
		int t15564_n = text_n;
		this.text_a = text_a;
		this._text_o = t15563_o;
		this._text_n = t15564_n;
		int t15565_o = tokens_o;
		int t15566_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t15565_o;
		this._tokens_n = t15566_n;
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
			int t15571_p = text.asSpan();
			Uint16List t15568_a = text._items ?? emptyU16;
			int t15569_o = t15571_p ~/ 67108864;
			int t15570_n = t15571_p % 67108864;
			StateLexer.lex(t15568_a, t15569_o, t15570_n, tokens);
			StateDocument document = StateDocument();
			int t15575_p = text.asSpan();
			Uint16List t15572_a = text._items ?? emptyU16;
			int t15573_o = t15575_p ~/ 67108864;
			int t15574_n = t15575_p % 67108864;
			int t15579_p = tokens.asSpan();
			List<StateToken?> t15576_a = tokens._items ?? (const <StateToken?>[]);
			int t15577_o = t15579_p ~/ 67108864;
			int t15578_n = t15579_p % 67108864;
			StateParser parser = StateParser.ofCharSpanStateTokenSpanDiagramParseContextStateDocument(t15572_a, t15573_o, t15574_n, t15576_a, t15577_o, t15578_n, context, document);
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
				(int, int) t15582_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
				int line = t15582_t.$1;
				int column = t15582_t.$2;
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
		int t15586_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t15583_a = this.text_a;
		int t15584_o = t15586_p ~/ 67108864;
		int t15585_n = t15586_p % 67108864;
		int t15590_p = StateLexer.trim(t15583_a, t15584_o, t15585_n);
		Uint16List t15587_a = t15583_a;
		int t15588_o = t15590_p ~/ 67108864;
		int t15589_n = t15590_p % 67108864;
		this._document.keyword = this.plain(t15587_a, t15588_o, t15589_n);
		return this.parseDocument(false, this._document.statements);
	}

	bool parseDocument(bool inStruct, List<StateStatement> statements) {
		int frame = this._statements.count;
		while (true) {
			int t15591_s = this.peek;
			if (t15591_s == 3) {
				this.take();
				continue;
			} else if (((t15591_s == 35) && inStruct) || ((t15591_s == 0) && (!inStruct))) {
				int t15595_p = this._statements.asSpan();
				List<StateStatement?> t15592_a = this._statements._items ?? (const <StateStatement?>[]);
				int t15593_o = t15595_p ~/ 67108864;
				int t15594_n = t15595_p % 67108864;
				int t15596_o = t15593_o + frame;
				int t15597_n = t15594_n - frame;
				for (int t15598_i = 0; t15598_i < t15597_n; t15598_i++) {
					statements.add(t15592_a[t15596_o + t15598_i]!);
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
		int t15599_s = token.kind;
		if (t15599_s == 17) {
			{
				this.take();
				if (this.peek != 19) {
					return this.fail("'DEFAULT', 'CLASSDEF_ID'");
				}
				int t15603_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15600_a = this.text_a;
				int t15601_o = t15603_p ~/ 67108864;
				int t15602_n = t15603_p % 67108864;
				int t15607_p = StateLexer.trim(t15600_a, t15601_o, t15602_n);
				Uint16List t15604_a = t15600_a;
				int t15605_o = t15607_p ~/ 67108864;
				int t15606_n = t15607_p % 67108864;
				String name = this.id(t15604_a, t15605_o, t15606_n);
				if (this.peek != 20) {
					return this.fail("'CLASSDEF_STYLEOPTS'");
				}
				int t15611_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15608_a = this.text_a;
				int t15609_o = t15611_p ~/ 67108864;
				int t15610_n = t15611_p % 67108864;
				int t15615_p = StateLexer.trim(t15608_a, t15609_o, t15610_n);
				Uint16List t15612_a = t15608_a;
				int t15613_o = t15615_p ~/ 67108864;
				int t15614_n = t15615_p % 67108864;
				this._statements.add(StateClassDefinition(name, this.plain(t15612_a, t15613_o, t15614_n)));
				return true;
			}
		} else if (t15599_s == 24) {
			{
				this.take();
				if (this.peek != 25) {
					return this.fail("'STYLE_IDS'");
				}
				int t15619_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15616_a = this.text_a;
				int t15617_o = t15619_p ~/ 67108864;
				int t15618_n = t15619_p % 67108864;
				int t15623_p = StateLexer.trim(t15616_a, t15617_o, t15618_n);
				Uint16List t15620_a = t15616_a;
				int t15621_o = t15623_p ~/ 67108864;
				int t15622_n = t15623_p % 67108864;
				String ids = this.plain(t15620_a, t15621_o, t15622_n);
				if (this.peek != 26) {
					return this.fail("'STYLEDEF_STYLEOPTS'");
				}
				int t15627_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15624_a = this.text_a;
				int t15625_o = t15627_p ~/ 67108864;
				int t15626_n = t15627_p % 67108864;
				int t15631_p = StateLexer.trim(t15624_a, t15625_o, t15626_n);
				Uint16List t15628_a = t15624_a;
				int t15629_o = t15631_p ~/ 67108864;
				int t15630_n = t15631_p % 67108864;
				this._statements.add(StateStyle(ids, this.plain(t15628_a, t15629_o, t15630_n)));
				return true;
			}
		} else if (t15599_s == 21) {
			{
				this.take();
				if (this.peek != 22) {
					return this.fail("'CLASSENTITY_IDS'");
				}
				int t15635_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15632_a = this.text_a;
				int t15633_o = t15635_p ~/ 67108864;
				int t15634_n = t15635_p % 67108864;
				int t15639_p = StateLexer.trim(t15632_a, t15633_o, t15634_n);
				Uint16List t15636_a = t15632_a;
				int t15637_o = t15639_p ~/ 67108864;
				int t15638_n = t15639_p % 67108864;
				String ids = this.plain(t15636_a, t15637_o, t15638_n);
				if (this.peek != 23) {
					return this.fail("'STYLECLASS'");
				}
				int t15643_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15640_a = this.text_a;
				int t15641_o = t15643_p ~/ 67108864;
				int t15642_n = t15643_p % 67108864;
				int t15647_p = StateLexer.trim(t15640_a, t15641_o, t15642_n);
				Uint16List t15644_a = t15640_a;
				int t15645_o = t15647_p ~/ 67108864;
				int t15646_n = t15647_p % 67108864;
				this._statements.add(StateClassAssignment(ids, this.id(t15644_a, t15645_o, t15646_n)));
				return true;
			}
		} else if ((t15599_s == 32) || (t15599_s == 41)) {
			{
				StateRef? from = this.parseIdStatement();
				if (from == null) {
					return false;
				}
				if (this.peek == 43) {
					this.take();
					int t15648_p;
					if (!(((t15648_p = this.peek) == 32) || (t15648_p == 41))) {
						return this.fail("'ID', 'EDGE_STATE'");
					}
					StateRef? to = this.parseIdStatement();
					if (to == null) {
						return false;
					}
					StateTransition t15649_new = StateTransition(from!, to!);
					t15649_new.label = (this.peek == 42) ? this.description(this.take()) : null;
					this._statements.add(t15649_new);
					return true;
				}
				StateDeclaration t15650_new = StateDeclaration(from!);
				t15650_new.description = (this.peek == 42) ? this.description(this.take()) : null;
				this._statements.add(t15650_new);
				return true;
			}
		} else if (t15599_s == 40) {
			this.take();
			this._statements.add(StateHideEmptyDescription());
			return true;
		} else if (t15599_s == 10) {
			this.take();
			if (this.peek != 11) {
				return this.fail("'WIDTH'");
			}
			int t15654_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15651_a = this.text_a;
			int t15652_o = t15654_p ~/ 67108864;
			int t15653_n = t15654_p % 67108864;
			this._statements.add(StateScale(this.plain(t15651_a, t15652_o, t15653_n)));
			return true;
		} else if (t15599_s == 33) {
			{
				int t15658_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15655_a = this.text_a;
				int t15656_o = t15658_p ~/ 67108864;
				int t15657_n = t15658_p % 67108864;
				StateBlock block = StateBlock(this.id(t15655_a, t15656_o, t15657_n));
				this._statements.add(block);
				return this.parseBody(block);
			}
		} else if (t15599_s == 30) {
			{
				int t15662_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15659_a = this.text_a;
				int t15660_o = t15662_p ~/ 67108864;
				int t15661_n = t15662_p % 67108864;
				String description = this.plain(t15659_a, t15660_o, t15661_n);
				if (this.peek != 31) {
					return this.fail("'AS'");
				}
				this.take();
				if (this.peek != 32) {
					return this.fail("'ID'");
				}
				int t15666_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t15663_a = this.text_a;
				int t15664_o = t15666_p ~/ 67108864;
				int t15665_n = t15666_p % 67108864;
				int t15670_p = StateLexer.trim(t15663_a, t15664_o, t15665_n);
				Uint16List t15667_a = t15663_a;
				int t15668_o = t15670_p ~/ 67108864;
				int t15669_n = t15670_p % 67108864;
				StateBlock block = StateBlock(this.id(t15667_a, t15668_o, t15669_n));
				block.description = description;
				this._statements.add(block);
				return this.parseBody(block);
			}
		} else if (((t15599_s == 27) || (t15599_s == 28)) || (t15599_s == 29)) {
			this.take();
			int t15674_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t15671_a = this.text_a;
			int t15672_o = t15674_p ~/ 67108864;
			int t15673_n = t15674_p % 67108864;
			StateBlock t15675_new = StateBlock(this.id(t15671_a, t15672_o, t15673_n));
			int t15676_s;
			t15675_new.kind = ((t15676_s = token.kind) == 27) ? 1 : ((t15676_s == 28) ? 2 : 3);
			this._statements.add(t15675_new);
			return true;
		} else if (t15599_s == 44) {
			this.take();
			this._statements.add(StateDivider());
			return true;
		} else if (t15599_s == 36) {
			return this.parseNote();
		} else if (t15599_s == 9) {
			this.take();
			int t15677_s;
			this._statements.add(StateDirection(((t15677_s = token.direction) == 0) ? "TB" : ((t15677_s == 1) ? "BT" : ((t15677_s == 2) ? "RL" : "LR"))));
			return true;
		} else if (t15599_s == 12) {
			this.take();
			if (this.peek != 13) {
				return this.fail("'acc_title_value'");
			}
			int t15681_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15678_a = this.text_a;
			int t15679_o = t15681_p ~/ 67108864;
			int t15680_n = t15681_p % 67108864;
			int t15685_p = StateLexer.trim(t15678_a, t15679_o, t15680_n);
			Uint16List t15682_a = t15678_a;
			int t15683_o = t15685_p ~/ 67108864;
			int t15684_n = t15685_p % 67108864;
			this._document.accessibilityTitle = this.plain(t15682_a, t15683_o, t15684_n);
			return true;
		} else if (t15599_s == 14) {
			this.take();
			if (this.peek != 15) {
				return this.fail("'acc_descr_value'");
			}
			int t15689_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15686_a = this.text_a;
			int t15687_o = t15689_p ~/ 67108864;
			int t15688_n = t15689_p % 67108864;
			int t15693_p = StateLexer.trim(t15686_a, t15687_o, t15688_n);
			Uint16List t15690_a = t15686_a;
			int t15691_o = t15693_p ~/ 67108864;
			int t15692_n = t15693_p % 67108864;
			this._document.accessibilityDescription = this.plain(t15690_a, t15691_o, t15692_n);
			return true;
		} else if (t15599_s == 16) {
			int t15697_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15694_a = this.text_a;
			int t15695_o = t15697_p ~/ 67108864;
			int t15696_n = t15697_p % 67108864;
			int t15701_p = StateLexer.trim(t15694_a, t15695_o, t15696_n);
			Uint16List t15698_a = t15694_a;
			int t15699_o = t15701_p ~/ 67108864;
			int t15700_n = t15701_p % 67108864;
			this._document.accessibilityDescription = this.plain(t15698_a, t15699_o, t15700_n);
			return true;
		} else if (t15599_s == 5) {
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
		int t15705_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t15702_a = this.text_a;
		int t15703_o = t15705_p ~/ 67108864;
		int t15704_n = t15705_p % 67108864;
		int t15709_p = StateLexer.trim(t15702_a, t15703_o, t15704_n);
		Uint16List t15706_a = t15702_a;
		int t15707_o = t15709_p ~/ 67108864;
		int t15708_n = t15709_p % 67108864;
		String id = this.id(t15706_a, t15707_o, t15708_n);
		StateRef state = StateRef(id);
		if (this.peek == 45) {
			this.take();
			if (this.peek != 32) {
				this.fail("'ID'");
				return null;
			}
			int t15713_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15710_a = this.text_a;
			int t15711_o = t15713_p ~/ 67108864;
			int t15712_n = t15713_p % 67108864;
			int t15717_p = StateLexer.trim(t15710_a, t15711_o, t15712_n);
			Uint16List t15714_a = t15710_a;
			int t15715_o = t15717_p ~/ 67108864;
			int t15716_n = t15717_p % 67108864;
			state.className = this.id(t15714_a, t15715_o, t15716_n);
		}
		return state;
	}

	bool parseNote() {
		this.take();
		int t15718_p;
		if (((t15718_p = this.peek) == 37) || (t15718_p == 38)) {
			int position = (this.take().kind == 37) ? 0 : 1;
			if (this.peek != 32) {
				return this.fail("'ID'");
			}
			int t15722_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15719_a = this.text_a;
			int t15720_o = t15722_p ~/ 67108864;
			int t15721_n = t15722_p % 67108864;
			int t15726_p = StateLexer.trim(t15719_a, t15720_o, t15721_n);
			Uint16List t15723_a = t15719_a;
			int t15724_o = t15726_p ~/ 67108864;
			int t15725_n = t15726_p % 67108864;
			String id = this.id(t15723_a, t15724_o, t15725_n);
			if (this.peek != 39) {
				return this.fail("'NOTE_TEXT'");
			}
			int t15730_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t15727_a = this.text_a;
			int t15728_o = t15730_p ~/ 67108864;
			int t15729_n = t15730_p % 67108864;
			int t15734_p = StateLexer.trim(t15727_a, t15728_o, t15729_n);
			Uint16List t15731_a = t15727_a;
			int t15732_o = t15734_p ~/ 67108864;
			int t15733_n = t15734_p % 67108864;
			this._statements.add(StateNote(position, id, this.plain(t15731_a, t15732_o, t15733_n)));
			return true;
		}
		if (this.peek != 39) {
			return this.fail("'left_of', 'right_of', 'NOTE_TEXT'");
		}
		int t15738_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t15735_a = this.text_a;
		int t15736_o = t15738_p ~/ 67108864;
		int t15737_n = t15738_p % 67108864;
		int t15742_p = StateLexer.trim(t15735_a, t15736_o, t15737_n);
		Uint16List t15739_a = t15735_a;
		int t15740_o = t15742_p ~/ 67108864;
		int t15741_n = t15742_p % 67108864;
		String text = this.plain(t15739_a, t15740_o, t15741_n);
		if (this.peek != 31) {
			return this.fail("'AS'");
		}
		this.take();
		if (this.peek != 32) {
			return this.fail("'ID'");
		}
		int t15746_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t15743_a = this.text_a;
		int t15744_o = t15746_p ~/ 67108864;
		int t15745_n = t15746_p % 67108864;
		int t15750_p = StateLexer.trim(t15743_a, t15744_o, t15745_n);
		Uint16List t15747_a = t15743_a;
		int t15748_o = t15750_p ~/ 67108864;
		int t15749_n = t15750_p % 67108864;
		this._statements.add(StateFloatingNote(text, this.id(t15747_a, t15748_o, t15749_n)));
		return true;
	}

	bool parseClick() {
		this.take();
		int t15751_p;
		if (!(((t15751_p = this.peek) == 32) || (t15751_p == 41))) {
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
		StateClick t15752_new = StateClick(state!, first);
		t15752_new.tooltip = tooltip;
		this._statements.add(t15752_new);
		return true;
	}

	String description(StateToken token) {
		int text_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List text_a = this.text_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		Uint16List t15757_a;
		int t15758_o;
		int t15759_n;
		if ((text_n > 0) && (text_a[text_o] == 58)) {
			int t15756_p = StateLexer.trim(text_a, text_o + 1, text_n - 1);
			Uint16List t15753_a = text_a;
			int t15754_o = t15756_p ~/ 67108864;
			int t15755_n = t15756_p % 67108864;
			t15757_a = t15753_a;
			t15758_o = t15754_o;
			t15759_n = t15755_n;
		} else {
			t15757_a = text_a;
			t15758_o = text_o;
			t15759_n = text_n;
		}
		return this.plain(t15757_a, t15758_o, t15759_n);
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
		int t15763_p = this._scratch.asSpan();
		Uint16List t15760_a = this._scratch._items ?? emptyU16;
		int t15761_o = t15763_p ~/ 67108864;
		int t15762_n = t15763_p % 67108864;
		return this._ids.getItem(this._ids.getOrAddCharSpan(t15760_a, t15761_o, t15762_n));
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t15767_p = this._scratch.asSpan();
		Uint16List t15764_a = this._scratch._items ?? emptyU16;
		int t15765_o = t15767_p ~/ 67108864;
		int t15766_n = t15767_p % 67108864;
		return String.fromCharCodes(t15764_a, t15765_o, t15765_o + t15766_n);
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
		(int, int) t15768_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t15768_t.$1;
		int column = t15768_t.$2;
		(int, int) t15769_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t15769_t.$1;
		int t15770_s;
		String? t15779_p = null;
		String t15781_c;
		if ((t15770_s = token.kind) == 1) {
			t15781_c = "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}";
		} else if (t15770_s == 2) {
			int t15774_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t15771_a = this.text_a;
			int t15772_o = t15774_p ~/ 67108864;
			int t15773_n = t15774_p % 67108864;
			int t15778_p = StateLexer.trim(t15771_a, t15772_o, t15773_n);
			Uint16List t15775_a = t15771_a;
			int t15776_o = t15778_p ~/ 67108864;
			int t15777_n = t15778_p % 67108864;
			t15781_c = "Error: State name must be a single word. Found: \"${String.fromCharCodes(t15775_a, t15776_o, t15776_o + t15777_n)}\"";
		} else {
			t15781_c = "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t15779_p = this._expected) != null) && (t15779_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46]), <String?>["End", "Error", "MultiWordState", "Nl", "Sd", "Click", "Href", "String", "Default", "Direction", "Scale", "Width", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "ClassDef", "DefaultClassDefId", "ClassDefId", "ClassDefStyleOpts", "Class", "ClassEntityIds", "StyleClass", "Style", "StyleIds", "StyleDefStyleOpts", "Fork", "Join", "Choice", "StateDescr", "As", "Id", "CompositState", "StructStart", "StructStop", "Note", "LeftOf", "RightOf", "NoteText", "HideEmpty", "EdgeState", "Descr", "Arrow", "Concurrent", "StyleSeparator", "Invalid"])}'";
		}
		String message = t15781_c;
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t15782_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t15782_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
