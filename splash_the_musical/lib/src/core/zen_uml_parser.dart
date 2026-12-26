// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<ZenUmlToken?> all_a;
	int _all_o = 0;
	int _all_n = 0;
	PooledInts _visible = PooledInts();
	late ZenUmlDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	int _depth = 0;
	ZenUmlToken? _emptyName = null;
	PooledInts _unclosed = PooledInts();
	int _errorAt = 0;
	int _errorDecisions = 0;
	PooledStringTable _names = PooledStringTable();
	PooledChars _scratch = PooledChars();
	PooledList<ZenUmlStatement> _statements = PooledList<ZenUmlStatement>();
	PooledList<ZenUmlBranch> _branches = PooledList<ZenUmlBranch>();
	PooledList<ZenUmlParticipant> _participants = PooledList<ZenUmlParticipant>();
	PooledList<ZenUmlDeclaration> _declarations = PooledList<ZenUmlDeclaration>();

	ZenUmlParser.ofCharSpanZenUmlTokenSpanDiagramParseContextZenUmlDocument(Uint16List text_a, int text_o, int text_n, List<ZenUmlToken?> all_a, int all_o, int all_n, DiagramParseContext context, ZenUmlDocument document) {
		int t18642_o = text_o;
		int t18643_n = text_n;
		this.text_a = text_a;
		this._text_o = t18642_o;
		this._text_n = t18643_n;
		int t18644_o = all_o;
		int t18645_n = all_n;
		this.all_a = all_a;
		this._all_o = t18644_o;
		this._all_n = t18645_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
		this._visible = PooledInts.ofInt(all_n);
		this._unclosed = PooledInts.ofInt(4);
		this._errorAt = -1;
		for (int i = 0; i < all_n; i++) {
			if (all_a[all_o + i]!.isVisible) {
				if (all_a[all_o + i]!.kind == 38) {
					this._unclosed.add(this._visible.count);
				} else if ((all_a[all_o + i]!.kind == 39) && (this._unclosed.count > 0)) {
					this._unclosed.truncate(this._unclosed.count - 1);
				}
				this._visible.add(i);
			}
		}
	}

	ZenUmlParser();

	ZenUmlParser._copy(ZenUmlParser other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this.all_a = other.all_a;
		this._all_o = other._all_o;
		this._all_n = other._all_n;
		this._visible = other._visible.copy();
		this._document = other._document;
		this._guard = other._guard.copy();
		this._cursor = other._cursor.copy();
		this._at = other._at;
		this._depth = other._depth;
		this._emptyName = other._emptyName;
		this._unclosed = other._unclosed.copy();
		this._errorAt = other._errorAt;
		this._errorDecisions = other._errorDecisions;
		this._names = other._names.copy();
		this._scratch = other._scratch.copy();
		this._statements = other._statements.copy();
		this._branches = other._branches.copy();
		this._participants = other._participants.copy();
		this._declarations = other._declarations.copy();
	}

	ZenUmlParser copy() {
		return ZenUmlParser._copy(this);
	}

	static ZenUmlDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<ZenUmlToken> tokens = PooledList<ZenUmlToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t18650_p = text.asSpan();
			Uint16List t18647_a = text._items ?? emptyU16;
			int t18648_o = t18650_p ~/ 67108864;
			int t18649_n = t18650_p % 67108864;
			int zen_p = ZenUmlParser.afterKeyword(t18647_a, t18648_o, t18649_n);
			Uint16List zen_a = t18647_a;
			int zen_o = zen_p ~/ 67108864;
			int zen_n = zen_p % 67108864;
			ZenUmlLexer.lex(zen_a, zen_o, zen_n, tokens);
			ZenUmlDocument document = ZenUmlDocument();
			int t18654_p = tokens.asSpan();
			List<ZenUmlToken?> t18651_a = tokens._items ?? (const <ZenUmlToken?>[]);
			int t18652_o = t18654_p ~/ 67108864;
			int t18653_n = t18654_p % 67108864;
			ZenUmlParser parser = ZenUmlParser.ofCharSpanZenUmlTokenSpanDiagramParseContextZenUmlDocument(zen_a, zen_o, zen_n, t18651_a, t18652_o, t18653_n, context, document);
			try {
				parser.parseProg();
				ZenUmlToken? t18656_p;
				if ((t18656_p = parser._emptyName) != null) {
					int t18660_p = text.asSpan();
					Uint16List t18657_a = text._items ?? emptyU16;
					int t18658_o = t18660_p ~/ 67108864;
					int t18659_n = t18660_p % 67108864;
					int at = (t18659_n - zen_n) + t18656_p!.start;
					int t18664_p = text.asSpan();
					Uint16List t18661_a = text._items ?? emptyU16;
					int t18662_o = t18664_p ~/ 67108864;
					int t18663_n = t18664_p % 67108864;
					(int, int) t18665_t = TextPosition.of(t18661_a, t18662_o, t18663_n, at);
					int line = t18665_t.$1;
					int column = t18665_t.$2;
					(int, int) t18666_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
					int bodyLine = t18666_t.$1;
					int t18670_p = text.asSpan();
					Uint16List t18667_a = text._items ?? emptyU16;
					int t18668_o = t18670_p ~/ 67108864;
					int t18669_n = t18670_p % 67108864;
					context.addErrorStringIntIntInt("Participant name is required", (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(t18667_a, t18668_o, t18669_n, at, t18656_p!.length));
					return null;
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

	static int afterKeyword(Uint16List text_a, int text_o, int text_n) {
		int at = 0;
		while ((at < text_n) && PreambleParser.isSpace(text_a[text_o + at])) {
			at++;
		}
		bool t18671_t = CharSpan.startsWithCharSpanCharSpan(text_a, text_o + at, text_n - at, chars("zenuml"), 0, 6);
		return (t18671_t ? (text_o + (at + "zenuml".length)) : text_o) * 67108864 + (t18671_t ? (text_n - (at + "zenuml".length)) : text_n);
	}

	void dispose() {
		this._visible.dispose();
		this._unclosed.dispose();
		this._names.dispose();
		this._scratch.dispose();
		this._statements.dispose();
		this._branches.dispose();
		this._participants.dispose();
		this._declarations.dispose();
	}

	ZenUmlToken tokenAt(int offset) {
		return this.all_a[this._all_o + this._visible.getItem(math.min(this._at + offset, this._visible.count - 1))]!;
	}

	int get peek {
		return this.tokenAt(0).kind;
	}

	int peekAt(int offset) {
		return this.tokenAt(offset).kind;
	}

	ZenUmlToken take() {
		ZenUmlToken token = this.tokenAt(0);
		if (token.kind != 0) {
			this._at++;
		}
		return token;
	}

	void parseProg() {
		if (!ZenUmlParser.startsProg(this.peek)) {
			if (!ZenUmlParser.startsProg(this.peekAt(1))) {
				return;
			}
			this.take();
		}
		if (!this.predicts()) {
			return;
		}
		if (this.peek == 5) {
			this.take();
			String t18680_c;
			if (this.peek == 6) {
				int t18675_p = this.slice(this.take());
				Uint16List t18672_a = this.text_a;
				int t18673_o = t18675_p ~/ 67108864;
				int t18674_n = t18675_p % 67108864;
				int t18679_p = ZenUmlText.trim(t18672_a, t18673_o, t18674_n);
				Uint16List t18676_a = t18672_a;
				int t18677_o = t18679_p ~/ 67108864;
				int t18678_n = t18679_p % 67108864;
				t18680_c = ZenUmlParser.raw(t18676_a, t18677_o, t18678_n);
			} else {
				t18680_c = "";
			}
			this._document.diagramTitle = t18680_c;
			if (this.peek == 7) {
				this.take();
			}
		}
		this.parseHead();
		while (this.peek != 0) {
			ZenUmlStatement? statement = null;
			if ((statement = this.parseStatement()) != null) {
				this._statements.add(statement!);
			}
		}
		List<ZenUmlDeclaration> t18682_l = this._document.declarations;
		int t18686_p = this._declarations.asSpan();
		List<ZenUmlDeclaration?> t18683_a = this._declarations._items ?? (const <ZenUmlDeclaration?>[]);
		int t18684_o = t18686_p ~/ 67108864;
		int t18685_n = t18686_p % 67108864;
		for (int t18687_i = 0; t18687_i < t18685_n; t18687_i++) {
			t18682_l.add(t18683_a[t18684_o + t18687_i]!);
		}
		List<ZenUmlStatement> t18688_l = this._document.statements;
		int t18692_p = this._statements.asSpan();
		List<ZenUmlStatement?> t18689_a = this._statements._items ?? (const <ZenUmlStatement?>[]);
		int t18690_o = t18692_p ~/ 67108864;
		int t18691_n = t18692_p % 67108864;
		for (int t18693_i = 0; t18693_i < t18691_n; t18693_i++) {
			t18688_l.add(t18689_a[t18690_o + t18693_i]!);
		}
	}

	bool predicts() {
		int at = 0;
		if (this.peekAt(at) == 5) {
			at++;
			if (this.peekAt(at) == 6) {
				at++;
			}
			if (this.peekAt(at) == 7) {
				at++;
			}
		}
		int states = 1;
		List<bool> inGroup = List<bool>.filled(1, false);
		inGroup[0] = false;
		bool nameStarts = false;
		int t18694_p;
		while (!((t18694_p = ZenUmlParser.headStep(states, this.peekAt(at), inGroup)) == 0)) {
			nameStarts = ZenUmlParser.isName(this.peekAt(at)) && ((states & (-16641)) != 0);
			states = t18694_p;
			at++;
		}
		int kind = this.peekAt(at);
		bool whole = (states & (-50945)) != 0;
		if ((kind == 0) || ZenUmlParser.startsStatement(kind)) {
			return whole;
		}
		return nameStarts && (((((((((kind == 62) || (kind == 36)) || (kind == 35)) || (kind == 34)) || (kind == 14)) || (kind == 27)) || (kind == 8)) || (kind == 13)) || (kind == 33));
	}

	static int headStep(int states, int kind, List<bool> inGroup) {
		int next = 0;
		if ((states & 2) != 0) {
			next |= (kind == 64) ? 4 : ((kind == 54) ? 8 : 0);
		}
		if (((states & 4) != 0) && (kind == 54)) {
			next |= 8;
		}
		if (((states & 30) != 0) && (kind == 15)) {
			next |= 1;
		}
		if (((states & 8) != 0) && ZenUmlParser.isName(kind)) {
			next |= 16;
		}
		if (((states & 32) != 0) && ZenUmlParser.isName(kind)) {
			next |= 64;
		}
		if (((states & 224) != 0) && ((kind == 22) || (kind == 12))) {
			next |= 1;
		}
		if (((states & 256) != 0) && ZenUmlParser.isName(kind)) {
			next |= 512;
		}
		if (((states & 512) != 0) && (kind == 17)) {
			next |= 1024;
		}
		if (((states & 1024) != 0) && ZenUmlParser.isName(kind)) {
			next |= 2;
		}
		if (((states & 2048) != 0) && ZenUmlParser.isName(kind)) {
			next |= 4096;
		}
		bool opensGroup = ((states & 6144) != 0) && (kind == 38);
		bool closesGroup = (inGroup[0] && ((((states & (-50945)) & (-8193)) & (-65537)) != 0)) && (kind == 39);
		if (opensGroup || closesGroup) {
			next |= 1;
		}
		if (((states & 8192) != 0) && (kind == 36)) {
			next |= 16384;
		}
		if (((states & 16384) != 0) && ZenUmlParser.isName(kind)) {
			next |= 32768;
		}
		if (((states & 49152) != 0) && (kind == 37)) {
			next |= 65536;
		}
		if ((states & 6399) != 0) {
			next |= (kind == 49) ? 2048 : ((kind == 59) ? 8192 : ((kind == 61) ? 1 : ((kind == 11) ? 32 : ((kind == 23) ? 128 : ((kind == 16) ? 256 : (ZenUmlParser.isName(kind) ? 2 : 0))))));
		}
		if (opensGroup) {
			inGroup[0] = true;
		} else if (closesGroup || ((kind == 49) || (kind == 59))) {
			inGroup[0] = false;
		}
		return next;
	}

	static bool startsStatement(int kind) {
		return (((((((((((((((((((((kind == 16) || (kind == 38)) || (kind == 40)) || (kind == 41)) || (kind == 42)) || (kind == 43)) || (kind == 45)) || (kind == 46)) || (kind == 47)) || (kind == 48)) || (kind == 50)) || (kind == 51)) || (kind == 52)) || (kind == 53)) || (kind == 55)) || (kind == 60)) || (kind == 64)) || (kind == 65)) || (kind == 66)) || (kind == 67)) || (kind == 72)) || ZenUmlParser.isName(kind);
	}

	static bool startsProg(int kind) {
		return (((((((kind == 0) || (kind == 5)) || (kind == 11)) || (kind == 23)) || (kind == 49)) || (kind == 59)) || (kind == 61)) || ZenUmlParser.startsStatement(kind);
	}

	void parseHead() {
		while (true) {
			if (this.peek == 49) {
				this._declarations.add(this.parseGroup());
			} else if (this.peek == 59) {
				this.take();
				String? name = null;
				if (this.peek == 36) {
					this.take();
					if (ZenUmlParser.isName(this.peek)) {
						name = this.participant(this.take());
					}
					if (this.peek == 37) {
						this.take();
					}
				}
				ZenUmlStarter starter = ZenUmlStarter();
				starter.name = name;
				this._document.starter = starter;
				return;
			} else {
				int t18695_p;
				if ((t18695_p = this.participantLength(false)) > 0) {
					this._declarations.add(this.parseParticipant(t18695_p));
				} else {
					return;
				}
			}
		}
	}

	ZenUmlGroup parseGroup() {
		this.take();
		String? name = null;
		if (ZenUmlParser.isName(this.peek) && ((this.peekAt(1) == 38) || ZenUmlParser.followsParticipant(this.peekAt(1)))) {
			name = this.name(this.take());
		}
		if (this.peek != 38) {
			ZenUmlGroup t18696_new = ZenUmlGroup();
			t18696_new.name = name;
			return t18696_new;
		}
		this.take();
		int mark = this._participants.count;
		int t18697_p;
		while ((t18697_p = this.participantLength(true)) > 0) {
			this._participants.add(this.parseParticipant(t18697_p));
		}
		if (this.peek == 39) {
			this.take();
		}
		List<ZenUmlParticipant> participants = ZenUmlParser.listFrom<ZenUmlParticipant>(this._participants, mark);
		ZenUmlGroup t18698_new = ZenUmlGroup();
		t18698_new.name = name;
		t18698_new.participants = participants;
		return t18698_new;
	}

	int participantLength(bool inGroup) {
		int at = 0;
		int typeOnly = 0;
		if (this.peekAt(at) == 61) {
			at++;
			typeOnly = at;
		}
		int stereotypeOnly = 0;
		if (this.peekAt(at) == 11) {
			at++;
			if (ZenUmlParser.isName(this.peekAt(at))) {
				at++;
			}
			int t18699_p;
			if (((t18699_p = this.peekAt(at)) == 12) || (t18699_p == 22)) {
				at++;
			}
			stereotypeOnly = at;
		} else if (this.peekAt(at) == 23) {
			at++;
			int t18700_p;
			if (((t18700_p = this.peekAt(at)) == 12) || (t18700_p == 22)) {
				at++;
			}
			stereotypeOnly = at;
		}
		int emoji = 0;
		if (((this.peekAt(at) == 16) && ZenUmlParser.isName(this.peekAt(at + 1))) && (this.peekAt(at + 2) == 17)) {
			emoji = 3;
		}
		if (ZenUmlParser.isName(this.peekAt(at + emoji))) {
			int end = (at + emoji) + 1;
			int ends_n = 5;
			int ends_o = stack.allocI32(ends_n);
			Int32List ends_a = stack.i32;
			final ends_ma = ends_a;
			final ends_mo = ends_o;
			try {
				int count = 0;
				ends_a[ends_o + (count++)] = end;
				if (this.peekAt(end) == 64) {
					ends_a[ends_o + (count++)] = ++end;
				}
				if (this.peekAt(end) == 54) {
					ends_a[ends_o + (count++)] = ++end;
					if (ZenUmlParser.isName(this.peekAt(end))) {
						ends_a[ends_o + (count++)] = ++end;
					}
				}
				if (this.peekAt(end) == 15) {
					ends_a[ends_o + (count++)] = ++end;
				}
				for (int i = count - 1; i >= 0; i--) {
					if (inGroup || ZenUmlParser.followsParticipant(this.peekAt(ends_a[ends_o + i]))) {
						return ends_a[ends_o + i];
					}
				}
			} finally {
				stack.freeI32(ends_ma, ends_mo);
			}
		}
		if (emoji > 0) {
			return 0;
		}
		return (typeOnly > 0) ? typeOnly : stereotypeOnly;
	}

	static bool followsParticipant(int kind) {
		return ((((((((((((((((((((kind == 0) || (kind == 49)) || (kind == 59)) || (kind == 61)) || (kind == 11)) || (kind == 23)) || (kind == 16)) || (kind == 43)) || (kind == 48)) || (kind == 50)) || (kind == 51)) || (kind == 52)) || (kind == 38)) || (kind == 53)) || (kind == 45)) || (kind == 47)) || (kind == 46)) || (kind == 60)) || (kind == 72)) || (kind == 55)) || ZenUmlParser.isName(kind);
	}

	ZenUmlParticipant parseParticipant(int length) {
		int end = this._at + length;
		String? type = null;
		if (this.peek == 61) {
			int annotation_p = this.slice(this.take());
			Uint16List annotation_a = this.text_a;
			int annotation_o = annotation_p ~/ 67108864;
			int annotation_n = annotation_p % 67108864;
			type = this.intern(annotation_a, annotation_o + 1, annotation_n - 1);
		}
		String? stereotype = null;
		int t18701_p = 0;
		if ((this._at < end) && (((t18701_p = this.peek) == 11) || (t18701_p == 23))) {
			this.take();
			stereotype = ((this._at < end) && ZenUmlParser.isName(this.peek)) ? this.name(this.take()) : "";
			int t18702_p = 0;
			if ((this._at < end) && (((t18702_p = this.peek) == 12) || (t18702_p == 22))) {
				this.take();
			}
		}
		String? emoji = null;
		if ((this._at < end) && (this.peek == 16)) {
			this.take();
			emoji = this.name(this.take());
			this.take();
		}
		String? name = null;
		String? width = null;
		String? label = null;
		String? color = null;
		if (this._at < end) {
			name = this.name(this.take());
			if ((this._at < end) && (this.peek == 64)) {
				int t18706_p = this.slice(this.take());
				Uint16List t18703_a = this.text_a;
				int t18704_o = t18706_p ~/ 67108864;
				int t18705_n = t18706_p % 67108864;
				width = ZenUmlParser.raw(t18703_a, t18704_o, t18705_n);
			}
			if ((this._at < end) && (this.peek == 54)) {
				this.take();
				if ((this._at < end) && ZenUmlParser.isName(this.peek)) {
					label = this.name(this.take());
				}
			}
			if ((this._at < end) && (this.peek == 15)) {
				int t18710_p = this.slice(this.take());
				Uint16List t18707_a = this.text_a;
				int t18708_o = t18710_p ~/ 67108864;
				int t18709_n = t18710_p % 67108864;
				color = ZenUmlParser.raw(t18707_a, t18708_o, t18709_n);
			}
		}
		ZenUmlParticipant t18711_new = ZenUmlParticipant(name);
		t18711_new.type = type;
		t18711_new.stereotype = stereotype;
		t18711_new.emoji = emoji;
		t18711_new.width = width;
		t18711_new.label = label;
		t18711_new.color = color;
		return t18711_new;
	}

	ZenUmlStatement? parseStatement() {
		ZenUmlToken start = this.tokenAt(0);
		this._cursor.advance(math.min(start.start, this._text_n) - this._cursor.position);
		this._guard.statement(this._cursor);
		String? comment = this.comment();
		int t18712_p = 0;
		if ((this._depth > 0) && (!((t18712_p = this.failsAtEnd()) == 0))) {
			this.recover(t18712_p);
			if (t18712_p == 1) {
				return null;
			}
			ZenUmlMessage t18713_new = ZenUmlMessage();
			t18713_new.comment = comment;
			return t18713_new;
		}
		this._errorAt = -1;
		this._errorDecisions = 0;
		int t18714_s = this.peek;
		if (t18714_s == 43) {
			return this.parseAlt(comment);
		} else if ((((t18714_s == 48) || (t18714_s == 50)) || (t18714_s == 51)) || (t18714_s == 45)) {
			int taken = this.take().kind;
			int kind = (taken == 48) ? 2 : ((taken == 50) ? 1 : ((taken == 51) ? 3 : 0));
			bool parenthesized = this.peek == 36;
			String? condition = parenthesized ? this.parExpr() : null;
			List<ZenUmlStatement>? statements = (parenthesized && (kind != 0)) ? this.blockIfAny() : this.optionalBlock();
			ZenUmlFragment t18715_new = ZenUmlFragment(kind);
			t18715_new.comment = comment;
			t18715_new.condition = condition;
			t18715_new.statements = statements;
			return t18715_new;
		} else if (t18714_s == 52) {
			this.take();
			String? atom = null;
			bool hasAtom = this.peek == 36;
			if (hasAtom) {
				this.take();
				if (ZenUmlParser.isAtom(this.peek)) {
					int t18719_p = this.slice(this.take());
					Uint16List t18716_a = this.text_a;
					int t18717_o = t18719_p ~/ 67108864;
					int t18718_n = t18719_p % 67108864;
					atom = ZenUmlParser.raw(t18716_a, t18717_o, t18718_n);
				}
				if (this.peek == 37) {
					this.take();
				}
			}
			ZenUmlFragment t18720_new = ZenUmlFragment(4);
			t18720_new.comment = comment;
			t18720_new.condition = atom;
			t18720_new.statements = hasAtom ? this.blockIfAny() : this.optionalBlock();
			return t18720_new;
		} else if (t18714_s == 38) {
			ZenUmlFragment t18721_new = ZenUmlFragment(4);
			t18721_new.comment = comment;
			t18721_new.statements = this.block();
			return t18721_new;
		} else if (t18714_s == 53) {
			return this.parseRef(comment);
		} else if (t18714_s == 55) {
			return this.parseTry(comment);
		} else if (t18714_s == 46) {
			this.take();
			int t18722_p;
			String? expression = ((t18722_p = this.expressionEnd(0)) > 0) ? this.rawTokens(t18722_p) : null;
			if (this.peek == 33) {
				this.take();
			}
			ZenUmlReturn t18723_new = ZenUmlReturn();
			t18723_new.comment = comment;
			t18723_new.expression = expression;
			return t18723_new;
		} else if (t18714_s == 60) {
			this.take();
			ZenUmlAsyncMessage? asyncReply = this.parseAsync(comment, true);
			if (asyncReply != null) {
				return asyncReply!;
			}
			ZenUmlReturn t18724_new = ZenUmlReturn();
			t18724_new.comment = comment;
			return t18724_new;
		} else if (t18714_s == 72) {
			int divider_p = this.slice(this.take());
			Uint16List divider_a = this.text_a;
			int divider_o = divider_p ~/ 67108864;
			int divider_n = divider_p % 67108864;
			int equals = CharSpan.indexOf(divider_a, divider_o, divider_n, chars("=="), 0, 2);
			ZenUmlDivider t18725_new = ZenUmlDivider(ZenUmlParser.raw(divider_a, divider_o + equals, divider_n - equals));
			t18725_new.comment = comment;
			return t18725_new;
		} else if ((t18714_s == 47) && (this.peekAt(1) != 35)) {
			return this.parseCreation(comment, null);
		} else {
			return this.parseNameLed(comment);
		}
	}

	String? comment() {
		int index = this._visible.getItem(math.min(this._at, this._visible.count - 1));
		int first = index;
		while ((first > 0) && (!this.all_a[this._all_o + (first - 1)]!.isVisible)) {
			first--;
		}
		this._scratch.truncate(0);
		bool found = false;
		for (int i = first; i < index; i++) {
			if (this.all_a[this._all_o + i]!.kind == 4) {
				if (found) {
					this._scratch.add(10);
				}
				int t18729_p = this.slice(this.all_a[this._all_o + i]!);
				Uint16List t18726_a = this.text_a;
				int t18727_o = t18729_p ~/ 67108864;
				int t18728_n = t18729_p % 67108864;
				this._scratch.addRange(t18726_a, t18727_o + 2, t18728_n - 2);
				found = true;
			}
		}
		String? t18734_c;
		if (found) {
			int t18733_p = this._scratch.asSpan();
			Uint16List t18730_a = this._scratch._items ?? emptyU16;
			int t18731_o = t18733_p ~/ 67108864;
			int t18732_n = t18733_p % 67108864;
			t18734_c = ZenUmlParser.raw(t18730_a, t18731_o, t18732_n);
		} else {
			t18734_c = null;
		}
		return t18734_c;
	}

	ZenUmlAlt parseAlt(String? comment) {
		this.take();
		String? condition = (this.peek == 36) ? this.parExpr() : null;
		List<ZenUmlStatement>? statements = this.optionalBlock();
		int mark = this._branches.count;
		while ((this.peek == 44) && (this.peekAt(1) == 43)) {
			if (this.elseIfFails()) {
				this.take();
				break;
			}
			this.take();
			this.take();
			String? elseIfCondition = (this.peek == 36) ? this.parExpr() : null;
			ZenUmlBranch t18735_new = ZenUmlBranch();
			t18735_new.condition = elseIfCondition;
			t18735_new.statements = this.optionalBlock();
			this._branches.add(t18735_new);
		}
		ZenUmlBranch? otherwise = null;
		if (this.peek == 44) {
			this.take();
			ZenUmlBranch t18736_new = ZenUmlBranch();
			t18736_new.statements = this.optionalBlock();
			otherwise = t18736_new;
		}
		ZenUmlAlt t18737_new = ZenUmlAlt();
		t18737_new.comment = comment;
		t18737_new.condition = condition;
		t18737_new.statements = statements;
		t18737_new.elseIfs = ZenUmlParser.listFrom<ZenUmlBranch>(this._branches, mark);
		t18737_new.else_ = otherwise;
		return t18737_new;
	}

	ZenUmlTry parseTry(String? comment) {
		this.take();
		List<ZenUmlStatement> statements = this.blockIfAny() ?? (<ZenUmlStatement>[]);
		int mark = this._branches.count;
		while (this.peek == 56) {
			this.take();
			String? parameters = (this.peek == 36) ? this.invocation() : null;
			ZenUmlBranch t18738_new = ZenUmlBranch();
			t18738_new.condition = parameters;
			t18738_new.statements = this.blockIfAny() ?? (<ZenUmlStatement>[]);
			this._branches.add(t18738_new);
		}
		List<ZenUmlStatement>? finally_ = null;
		if (this.peek == 57) {
			this.take();
			finally_ = this.blockIfAny() ?? (<ZenUmlStatement>[]);
		}
		ZenUmlTry t18739_new = ZenUmlTry();
		t18739_new.comment = comment;
		t18739_new.statements = statements;
		t18739_new.catches = ZenUmlParser.listFrom<ZenUmlBranch>(this._branches, mark);
		t18739_new.finally_ = finally_;
		return t18739_new;
	}

	ZenUmlStatement? parseRef(String? comment) {
		this.take();
		if (this.peek != 36) {
			return null;
		}
		String? text = this.invocation();
		if (this.peek == 33) {
			this.take();
		}
		if ((text ?? "").isEmpty) {
			return null;
		}
		ZenUmlRef t18740_new = ZenUmlRef(text!);
		t18740_new.comment = comment;
		return t18740_new;
	}

	ZenUmlCreation parseCreation(String? comment, ZenUmlAssignment? assignment) {
		this.take();
		String? constructor_ = null;
		String? parameters = null;
		if (ZenUmlParser.isName(this.peek)) {
			constructor_ = this.name(this.take());
			if (this.peek == 36) {
				parameters = this.invocation() ?? "";
			}
		}
		ZenUmlCreation t18741_new = ZenUmlCreation();
		t18741_new.comment = comment;
		t18741_new.assignment = assignment;
		t18741_new.constructor_ = constructor_;
		t18741_new.parameters = parameters;
		t18741_new.statements = this.terminator();
		return t18741_new;
	}

	ZenUmlStatement? parseNameLed(String? comment) {
		ZenUmlAssignment? assignment = null;
		if ((assignment = this.assignment()) != null) {
			if (this.peek == 47) {
				return this.parseCreation(comment, assignment!);
			}
			int t18743_p = 0;
			if (((this._depth > 0) && ((t18743_p = this.afterAssignmentEnd()) > 0)) && (this.peekAt(t18743_p) == 0)) {
				this.recover(4);
				ZenUmlMessage t18744_new = ZenUmlMessage();
				t18744_new.comment = comment;
				t18744_new.assignment = assignment!;
				return t18744_new;
			}
			String? from = null;
			String? fromEmoji = null;
			String? to = null;
			String? toEmoji = null;
			String? signature = null;
			int first = this.endpoint(0);
			if ((first > 0) && (this.peekAt(first) == 62)) {
				(String, String?) t18745_t = this.takeEndpoint(first);
				to = t18745_t.$1;
				toEmoji = t18745_t.$2;
				this.take();
				signature = this.func();
			} else {
				int t18746_p = 0;
				if ((((first > 0) && (this.peekAt(first) == 14)) && ((t18746_p = this.endpoint(first + 1)) > 0)) && (this.peekAt((first + 1) + t18746_p) == 62)) {
					(String, String?) t18747_t = this.takeEndpoint(first);
					from = t18747_t.$1;
					fromEmoji = t18747_t.$2;
					this.take();
					(String, String?) t18748_t = this.takeEndpoint(t18746_p);
					to = t18748_t.$1;
					toEmoji = t18748_t.$2;
					this.take();
					signature = this.func();
				} else {
					int t18749_p = 0;
					if ((first > 0) && (!(((((t18749_p = this.peekAt(first)) == 14) || (t18749_p == 27)) || (t18749_p == 8)) || (t18749_p == 13)))) {
						signature = this.func();
					}
				}
			}
			ZenUmlMessage t18750_new = ZenUmlMessage();
			t18750_new.comment = comment;
			t18750_new.assignment = assignment!;
			t18750_new.from = from;
			t18750_new.fromEmoji = fromEmoji;
			t18750_new.to = to;
			t18750_new.toEmoji = toEmoji;
			t18750_new.signature = signature;
			t18750_new.statements = this.terminator();
			return t18750_new;
		}
		int length = this.endpoint(0);
		if (length == 0) {
			this.take();
			return null;
		}
		int t18751_s = this.peekAt(length);
		int t18754_p;
		if (t18751_s == 62) {
			(String, String?) t18752_t = this.takeEndpoint(length);
			String? to = t18752_t.$1;
			String? toEmoji = t18752_t.$2;
			this.take();
			ZenUmlMessage t18753_new = ZenUmlMessage();
			t18753_new.comment = comment;
			t18753_new.to = to!;
			t18753_new.toEmoji = toEmoji;
			t18753_new.signature = this.func();
			t18753_new.statements = this.terminator();
			return t18753_new;
		} else if ((t18751_s == 14) && (((t18754_p = this.endpoint(length + 1)) > 0) && (this.peekAt((length + 1) + t18754_p) == 62))) {
			(String, String?) t18755_t = this.takeEndpoint(length);
			String? from = t18755_t.$1;
			String? fromEmoji = t18755_t.$2;
			this.take();
			(String, String?) t18756_t = this.takeEndpoint(t18754_p);
			String? receiver = t18756_t.$1;
			String? receiverEmoji = t18756_t.$2;
			this.take();
			int t18757_p = 0;
			bool omitted = ((((this._depth > 0) && (length == 1)) && (t18754_p == 1)) && ((t18757_p = this.funcEnd(0)) > 0)) && (this.peekAt(t18757_p) == 0);
			ZenUmlMessage t18758_new = ZenUmlMessage();
			t18758_new.comment = comment;
			t18758_new.from = from!;
			t18758_new.fromEmoji = fromEmoji;
			t18758_new.to = receiver!;
			t18758_new.toEmoji = receiverEmoji;
			t18758_new.signature = omitted ? null : this.func();
			t18758_new.statements = this.terminator();
			return t18758_new;
		} else if (((t18751_s == 14) || (t18751_s == 27)) || (t18751_s == 8)) {
			return this.parseAsync(comment, false);
		} else if (t18751_s == 13) {
			(String, String?) t18759_t = this.takeEndpoint(length);
			String? sender = t18759_t.$1;
			String? senderEmoji = t18759_t.$2;
			this.take();
			String? target = null;
			String? targetEmoji = null;
			int t18760_p;
			if ((t18760_p = this.endpoint(0)) > 0) {
				(String, String?) t18761_t = this.takeEndpoint(t18760_p);
				target = t18761_t.$1;
				targetEmoji = t18761_t.$2;
			}
			String? content = this.content();
			if (sender!.length == 0) {
				return null;
			}
			ZenUmlReturnMessage t18762_new = ZenUmlReturnMessage(sender!);
			t18762_new.comment = comment;
			t18762_new.fromEmoji = senderEmoji;
			t18762_new.to = target;
			t18762_new.toEmoji = targetEmoji;
			t18762_new.content = content;
			return t18762_new;
		} else {
			ZenUmlMessage t18763_new = ZenUmlMessage();
			t18763_new.comment = comment;
			t18763_new.signature = this.func();
			t18763_new.statements = this.terminator();
			return t18763_new;
		}
	}

	ZenUmlAsyncMessage? parseAsync(String? comment, bool reply) {
		int length = this.endpoint(0);
		if (length == 0) {
			return null;
		}
		String? from = null;
		String? fromEmoji = null;
		String? to;
		String? toEmoji;
		if (this.peekAt(length) == 8) {
			(String, String?) t18764_t = this.takeEndpoint(length);
			to = t18764_t.$1;
			toEmoji = t18764_t.$2;
		} else {
			int t18765_p;
			if (((t18765_p = this.peekAt(length)) == 14) || (t18765_p == 27)) {
				(String, String?) t18766_t = this.takeEndpoint(length);
				from = t18766_t.$1;
				fromEmoji = t18766_t.$2;
				int arrow = this.take().kind;
				int t18767_p;
				if ((t18767_p = this.endpoint(0)) > 0) {
					(String, String?) t18768_t = this.takeEndpoint(t18767_p);
					to = t18768_t.$1;
					toEmoji = t18768_t.$2;
				} else {
					to = null;
					toEmoji = null;
				}
				if (((arrow == 27) || (to == null)) || (this.peek != 8)) {
					ZenUmlAsyncMessage t18769_new = ZenUmlAsyncMessage();
					t18769_new.comment = comment;
					t18769_new.from = from!;
					t18769_new.fromEmoji = fromEmoji;
					t18769_new.to = to;
					t18769_new.toEmoji = toEmoji;
					t18769_new.reply = reply;
					return t18769_new;
				}
			} else {
				return null;
			}
		}
		ZenUmlAsyncMessage t18770_new = ZenUmlAsyncMessage();
		t18770_new.comment = comment;
		t18770_new.from = from;
		t18770_new.fromEmoji = fromEmoji;
		t18770_new.to = to!;
		t18770_new.toEmoji = toEmoji;
		t18770_new.content = this.content();
		t18770_new.reply = reply;
		return t18770_new;
	}

	String? content() {
		if (this.peek != 8) {
			return null;
		}
		this.take();
		String t18775_c;
		if (this.peek == 9) {
			int t18774_p = this.slice(this.take());
			Uint16List t18771_a = this.text_a;
			int t18772_o = t18774_p ~/ 67108864;
			int t18773_n = t18774_p % 67108864;
			t18775_c = ZenUmlParser.raw(t18771_a, t18772_o, t18773_n);
		} else {
			t18775_c = "";
		}
		String content = t18775_c;
		if (this.peek == 10) {
			this.take();
		}
		return content;
	}

	ZenUmlAssignment? assignment() {
		int typed = ZenUmlParser.isName(this.peek) ? 1 : 0;
		for (int offset = typed; offset >= 0; offset--) {
			int assignee = this.assigneeLength(offset);
			if ((assignee > 0) && (this.peekAt(offset + assignee) == 35)) {
				String? t18780_c;
				if (offset == 1) {
					int t18779_p = this.slice(this.take());
					Uint16List t18776_a = this.text_a;
					int t18777_o = t18779_p ~/ 67108864;
					int t18778_n = t18779_p % 67108864;
					t18780_c = ZenUmlParser.raw(t18776_a, t18777_o, t18778_n);
				} else {
					t18780_c = null;
				}
				String? type = t18780_c;
				String text = this.rawTokens(assignee);
				this.take();
				ZenUmlAssignment t18781_new = ZenUmlAssignment(text);
				t18781_new.type = type;
				return t18781_new;
			}
		}
		return null;
	}

	int assigneeLength(int offset) {
		int kind = this.peekAt(offset);
		if (((kind == 63) || (kind == 68)) && (this.peekAt(offset + 1) == 34)) {
			int length = 1;
			int t18782_p;
			while ((this.peekAt(offset + length) == 34) && (((t18782_p = this.peekAt((offset + length) + 1)) == 63) || (t18782_p == 68))) {
				length += 2;
			}
			return length;
		}
		return (ZenUmlParser.isAtom(kind) || (kind == 47)) ? 1 : 0;
	}

	int endpoint(int offset) {
		if ((((this.peekAt(offset) == 16) && ZenUmlParser.isName(this.peekAt(offset + 1))) && (this.peekAt(offset + 2) == 17)) && ZenUmlParser.isName(this.peekAt(offset + 3))) {
			return 4;
		}
		return ZenUmlParser.isName(this.peekAt(offset)) ? 1 : 0;
	}

	(String, String?) takeEndpoint(int length) {
		String? emoji = null;
		if (length == 4) {
			this.take();
			emoji = this.name(this.take());
			this.take();
		}
		return (this.participant(this.take()), emoji);
	}

	String participant(ZenUmlToken token) {
		String name = this.name(token);
		if ((name.length == 0) && (this._emptyName == null)) {
			this._emptyName = token;
		}
		return name;
	}

	String? func() {
		if (this.endpoint(0) == 0) {
			return null;
		}
		int start = this._at;
		this.signature();
		while ((this.peek == 62) && (this.endpoint(1) > 0)) {
			this.take();
			this.signature();
		}
		return this.rawFrom(start);
	}

	void signature() {
		int length = this.endpoint(0);
		for (int i = 0; i < length; i++) {
			this.take();
		}
		if (this.peek == 36) {
			this._at = this.balancedInt(0) + this._at;
		}
	}

	List<ZenUmlStatement>? terminator() {
		if (this.peek == 33) {
			this.take();
			return null;
		}
		return this.optionalBlock();
	}

	List<ZenUmlStatement>? optionalBlock() {
		return ((this.peek == 38) && (!this.unclosed(0))) ? this.block() : null;
	}

	List<ZenUmlStatement>? blockIfAny() {
		return (this.peek == 38) ? this.block() : null;
	}

	bool unclosed(int offset) {
		int t18786_p = this._unclosed.asSpan();
		Int32List t18783_a = this._unclosed._items ?? emptyI32;
		int t18784_o = t18786_p ~/ 67108864;
		int t18785_n = t18786_p % 67108864;
		return ArrayBinarySearch.searchSpanIntSpanInt(t18783_a, t18784_o, t18785_n, this._at + offset) >= 0;
	}

	int failsAtEnd() {
		if (this.endpoint(0) != 1) {
			return 0;
		}
		if (this.peekAt(1) == 62) {
			int t18787_p;
			return (((t18787_p = this.funcEnd(2)) > 2) && (this.peekAt(t18787_p) == 0)) ? 2 : 0;
		}
		if (((this.peekAt(1) == 14) && (this.endpoint(2) == 1)) && (this.peekAt(3) == 62)) {
			return ((this.peekAt(4) == 0) || ((this.endpoint(4) == 1) && (this.peekAt(5) == 0))) ? 1 : 0;
		}
		return 0;
	}

	int afterAssignmentEnd() {
		int first = this.endpoint(0);
		if (first == 0) {
			return 0;
		}
		if (this.peekAt(first) == 62) {
			return this.funcEnd(first + 1);
		}
		int t18788_p = 0;
		if (((this.peekAt(first) == 14) && ((t18788_p = this.endpoint(first + 1)) > 0)) && (this.peekAt((first + 1) + t18788_p) == 62)) {
			return this.funcEnd((first + 2) + t18788_p);
		}
		int t18789_p;
		return (((((t18789_p = this.peekAt(first)) == 14) || (t18789_p == 27)) || (t18789_p == 8)) || (t18789_p == 13)) ? 0 : this.funcEnd(0);
	}

	int funcEnd(int offset) {
		int at = offset;
		int t18790_p;
		while ((t18790_p = this.endpoint(at)) > 0) {
			at += t18790_p;
			if (this.peekAt(at) == 36) {
				List<bool> closed = List<bool>.filled(1, false);
				at = this.balancedIntOutBool(at, closed);
				if (!closed[0]) {
					return -1;
				}
			}
			if ((this.peekAt(at) != 62) || (this.endpoint(at + 1) == 0)) {
				break;
			}
			at++;
		}
		return at;
	}

	bool elseIfFails() {
		if (this.peekAt(2) != 36) {
			return false;
		}
		int end = this.balancedInt(2);
		return (this.peekAt(end) == 38) ? this.unclosed(end) : ((this._depth > 0) && (this.peekAt(end) == 0));
	}

	void recover(int decision) {
		if ((this._errorAt == this._at) && ((this._errorDecisions & decision) != 0)) {
			this.take();
		}
		this._errorAt = this._at;
		this._errorDecisions |= decision;
		int t18791_p;
		while ((!ZenUmlParser.startsStatement(this.peek)) && (!(((t18791_p = this.peek) == 39) || (t18791_p == 0)))) {
			this.take();
		}
	}

	List<ZenUmlStatement> block() {
		this.take();
		this._depth++;
		this._guard.depth(this._depth, this._cursor);
		int mark = this._statements.count;
		int t18792_p;
		while (!(((t18792_p = this.peek) == 39) || (t18792_p == 0))) {
			ZenUmlStatement? statement = null;
			if ((statement = this.parseStatement()) != null) {
				this._statements.add(statement!);
			}
		}
		if (this.peek == 39) {
			this.take();
		}
		this._depth--;
		return ZenUmlParser.listFrom<ZenUmlStatement>(this._statements, mark);
	}

	String? parExpr() {
		List<bool> closed = List<bool>.filled(1, false);
		int length = this.balancedIntOutBool(0, closed);
		int inner = closed[0] ? (length - 2) : (length - 1);
		this.take();
		String? condition = (inner > 0) ? this.rawTokens(inner) : null;
		if (closed[0]) {
			this.take();
		}
		return condition;
	}

	String? invocation() {
		return this.parExpr() ?? "";
	}

	int balancedInt(int offset) {
		return this.balancedIntOutBool(offset, List<bool>.filled(1, false));
	}

	int balancedIntOutBool(int offset, List<bool> closed) {
		int depth = 0;
		int at = offset;
		closed[0] = false;
		while (true) {
			int kind = this.peekAt(at);
			if (((((kind == 0) || (kind == 38)) || (kind == 39)) || (kind == 8)) || (kind == 72)) {
				return at;
			}
			at++;
			if (kind == 36) {
				depth++;
			} else if ((kind == 37) && ((--depth) == 0)) {
				closed[0] = true;
				return at;
			}
		}
	}

	int expressionEnd(int offset) {
		int at = offset;
		while (true) {
			int t18794_p;
			while (((t18794_p = this.peekAt(at)) == 27) || (t18794_p == 32)) {
				at++;
			}
			int kind = this.peekAt(at);
			if (kind == 36) {
				at = this.balancedInt(at);
			} else if (kind == 47) {
				at++;
				if (ZenUmlParser.isName(this.peekAt(at))) {
					at++;
					if (this.peekAt(at) == 36) {
						at = this.balancedInt(at);
					}
				}
			} else {
				int t18795_p;
				if (((t18795_p = this.assigneeLength(at)) > 0) && (this.peekAt(at + t18795_p) == 35)) {
					at += t18795_p + 1;
					continue;
				} else {
					int t18796_p;
					if ((t18796_p = this.endpoint(at)) > 0) {
						at += t18796_p;
						while (true) {
							if (this.peekAt(at) == 36) {
								at = this.balancedInt(at);
							} else {
								int t18797_p = 0;
								if ((this.peekAt(at) == 62) && ((t18797_p = this.endpoint(at + 1)) > 0)) {
									at += 1 + t18797_p;
								} else {
									break;
								}
							}
						}
					} else if (ZenUmlParser.isAtom(kind)) {
						at++;
					} else {
						return 0;
					}
				}
			}
			int t18798_p;
			if ((((((((((((((t18798_p = this.peekAt(at)) == 28) || (t18798_p == 29)) || (t18798_p == 30)) || (t18798_p == 26)) || (t18798_p == 27)) || (t18798_p == 25)) || (t18798_p == 24)) || (t18798_p == 23)) || (t18798_p == 22)) || (t18798_p == 20)) || (t18798_p == 21)) || (t18798_p == 19)) || (t18798_p == 18)) {
				at++;
				continue;
			}
			int t18799_p;
			return (((((t18799_p = this.peekAt(at)) == 14) || (t18799_p == 8)) || (t18799_p == 13)) || (t18799_p == 62)) ? 0 : at;
		}
	}

	static bool isName(int kind) {
		return (((kind == 63) || (kind == 68)) || (kind == 69)) || (kind == 70);
	}

	static bool isAtom(int kind) {
		return ((((((((((kind == 64) || (kind == 65)) || (kind == 67)) || (kind == 66)) || (kind == 40)) || (kind == 41)) || (kind == 63)) || (kind == 68)) || (kind == 69)) || (kind == 70)) || (kind == 42);
	}

	int slice(ZenUmlToken token) {
		return (this._text_o + token.start) * 67108864 + token.length;
	}

	String rawTokens(int count) {
		int start = this._at;
		this._at += count;
		return this.rawFrom(start);
	}

	String rawFrom(int start) {
		int first = this.all_a[this._all_o + this._visible.getItem(start)]!.start;
		int last = this.all_a[this._all_o + this._visible.getItem(this._at - 1)]!.end;
		return ZenUmlParser.raw(this.text_a, this._text_o + first, last - first);
	}

	String name(ZenUmlToken token) {
		int text_p = this.slice(token);
		Uint16List text_a = this.text_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		int t18800_p;
		if (((t18800_p = token.kind) == 63) || (t18800_p == 68)) {
			return this.intern(text_a, text_o, text_n);
		}
		PooledChars formatted = PooledChars.ofInt(text_n);
		try {
			ZenUmlText.formatCharSpanPooledChars(text_a, text_o, text_n, formatted);
			int t18805_p = formatted.asSpan();
			Uint16List t18802_a = formatted._items ?? emptyU16;
			int t18803_o = t18805_p ~/ 67108864;
			int t18804_n = t18805_p % 67108864;
			return this.intern(t18802_a, t18803_o, t18804_n);
		} finally {
			formatted.dispose();
		}
	}

	String intern(Uint16List text_a, int text_o, int text_n) {
		if (FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			PooledChars restored = PooledChars.ofInt(text_n);
			try {
				FlowchartText.restore(text_a, text_o, text_n, restored);
				int t18810_p = restored.asSpan();
				Uint16List t18807_a = restored._items ?? emptyU16;
				int t18808_o = t18810_p ~/ 67108864;
				int t18809_n = t18810_p % 67108864;
				return this._names.getItem(this._names.getOrAddCharSpan(t18807_a, t18808_o, t18809_n));
			} finally {
				restored.dispose();
			}
		}
		return this._names.getItem(this._names.getOrAddCharSpan(text_a, text_o, text_n));
	}

	static String raw(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		PooledChars restored = PooledChars.ofInt(text_n);
		try {
			FlowchartText.restore(text_a, text_o, text_n, restored);
			int t18815_p = restored.asSpan();
			Uint16List t18812_a = restored._items ?? emptyU16;
			int t18813_o = t18815_p ~/ 67108864;
			int t18814_n = t18815_p % 67108864;
			return String.fromCharCodes(t18812_a, t18813_o, t18813_o + t18814_n);
		} finally {
			restored.dispose();
		}
	}

	static List<T> listFrom<T>(PooledList<T> stack_, int mark) {
		int t18819_p = stack_.asSpan();
		List<T?> t18816_a = stack_._items ?? List<T?>.empty();
		int t18817_o = t18819_p ~/ 67108864;
		int t18818_n = t18819_p % 67108864;
		List<T?> items_a = t18816_a;
		int items_o = t18817_o + mark;
		int items_n = t18818_n - mark;
		List<T> list = <T>[];
		for (int t18820_i = 0; t18820_i < items_n; t18820_i++) {
			list.add((items_a[items_o + t18820_i] as T));
		}
		stack_.truncate(mark);
		return list;
	}
}
