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
		int t18475_o = text_o;
		int t18476_n = text_n;
		this.text_a = text_a;
		this._text_o = t18475_o;
		this._text_n = t18476_n;
		int t18477_o = all_o;
		int t18478_n = all_n;
		this.all_a = all_a;
		this._all_o = t18477_o;
		this._all_n = t18478_n;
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
			int t18483_p = text.asSpan();
			Uint16List t18480_a = text._items ?? emptyU16;
			int t18481_o = t18483_p ~/ 67108864;
			int t18482_n = t18483_p % 67108864;
			int zen_p = ZenUmlParser.afterKeyword(t18480_a, t18481_o, t18482_n);
			Uint16List zen_a = t18480_a;
			int zen_o = zen_p ~/ 67108864;
			int zen_n = zen_p % 67108864;
			ZenUmlLexer.lex(zen_a, zen_o, zen_n, tokens);
			ZenUmlDocument document = ZenUmlDocument();
			int t18487_p = tokens.asSpan();
			List<ZenUmlToken?> t18484_a = tokens._items ?? (const <ZenUmlToken?>[]);
			int t18485_o = t18487_p ~/ 67108864;
			int t18486_n = t18487_p % 67108864;
			ZenUmlParser parser = ZenUmlParser.ofCharSpanZenUmlTokenSpanDiagramParseContextZenUmlDocument(zen_a, zen_o, zen_n, t18484_a, t18485_o, t18486_n, context, document);
			try {
				parser.parseProg();
				ZenUmlToken? t18489_p;
				if ((t18489_p = parser._emptyName) != null) {
					int t18493_p = text.asSpan();
					Uint16List t18490_a = text._items ?? emptyU16;
					int t18491_o = t18493_p ~/ 67108864;
					int t18492_n = t18493_p % 67108864;
					int at = (t18492_n - zen_n) + t18489_p!.start;
					int t18497_p = text.asSpan();
					Uint16List t18494_a = text._items ?? emptyU16;
					int t18495_o = t18497_p ~/ 67108864;
					int t18496_n = t18497_p % 67108864;
					(int, int) t18498_t = TextPosition.of(t18494_a, t18495_o, t18496_n, at);
					int line = t18498_t.$1;
					int column = t18498_t.$2;
					(int, int) t18499_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
					int bodyLine = t18499_t.$1;
					int t18503_p = text.asSpan();
					Uint16List t18500_a = text._items ?? emptyU16;
					int t18501_o = t18503_p ~/ 67108864;
					int t18502_n = t18503_p % 67108864;
					context.addErrorStringIntIntInt("Participant name is required", (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(t18500_a, t18501_o, t18502_n, at, t18489_p!.length));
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
		bool t18504_t = CharSpan.startsWithCharSpanCharSpan(text_a, text_o + at, text_n - at, chars("zenuml"), 0, 6);
		return (t18504_t ? (text_o + (at + "zenuml".length)) : text_o) * 67108864 + (t18504_t ? (text_n - (at + "zenuml".length)) : text_n);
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
			String t18513_c;
			if (this.peek == 6) {
				int t18508_p = this.slice(this.take());
				Uint16List t18505_a = this.text_a;
				int t18506_o = t18508_p ~/ 67108864;
				int t18507_n = t18508_p % 67108864;
				int t18512_p = ZenUmlText.trim(t18505_a, t18506_o, t18507_n);
				Uint16List t18509_a = t18505_a;
				int t18510_o = t18512_p ~/ 67108864;
				int t18511_n = t18512_p % 67108864;
				t18513_c = ZenUmlParser.raw(t18509_a, t18510_o, t18511_n);
			} else {
				t18513_c = "";
			}
			this._document.diagramTitle = t18513_c;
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
		List<ZenUmlDeclaration> t18515_l = this._document.declarations;
		int t18519_p = this._declarations.asSpan();
		List<ZenUmlDeclaration?> t18516_a = this._declarations._items ?? (const <ZenUmlDeclaration?>[]);
		int t18517_o = t18519_p ~/ 67108864;
		int t18518_n = t18519_p % 67108864;
		for (int t18520_i = 0; t18520_i < t18518_n; t18520_i++) {
			t18515_l.add(t18516_a[t18517_o + t18520_i]!);
		}
		List<ZenUmlStatement> t18521_l = this._document.statements;
		int t18525_p = this._statements.asSpan();
		List<ZenUmlStatement?> t18522_a = this._statements._items ?? (const <ZenUmlStatement?>[]);
		int t18523_o = t18525_p ~/ 67108864;
		int t18524_n = t18525_p % 67108864;
		for (int t18526_i = 0; t18526_i < t18524_n; t18526_i++) {
			t18521_l.add(t18522_a[t18523_o + t18526_i]!);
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
		int t18527_p;
		while (!((t18527_p = ZenUmlParser.headStep(states, this.peekAt(at), inGroup)) == 0)) {
			nameStarts = ZenUmlParser.isName(this.peekAt(at)) && ((states & (-16641)) != 0);
			states = t18527_p;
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
				int t18528_p;
				if ((t18528_p = this.participantLength(false)) > 0) {
					this._declarations.add(this.parseParticipant(t18528_p));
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
			ZenUmlGroup t18529_new = ZenUmlGroup();
			t18529_new.name = name;
			return t18529_new;
		}
		this.take();
		int mark = this._participants.count;
		int t18530_p;
		while ((t18530_p = this.participantLength(true)) > 0) {
			this._participants.add(this.parseParticipant(t18530_p));
		}
		if (this.peek == 39) {
			this.take();
		}
		List<ZenUmlParticipant> participants = ZenUmlParser.listFrom<ZenUmlParticipant>(this._participants, mark);
		ZenUmlGroup t18531_new = ZenUmlGroup();
		t18531_new.name = name;
		t18531_new.participants = participants;
		return t18531_new;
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
			int t18532_p;
			if (((t18532_p = this.peekAt(at)) == 12) || (t18532_p == 22)) {
				at++;
			}
			stereotypeOnly = at;
		} else if (this.peekAt(at) == 23) {
			at++;
			int t18533_p;
			if (((t18533_p = this.peekAt(at)) == 12) || (t18533_p == 22)) {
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
		int t18534_p = 0;
		if ((this._at < end) && (((t18534_p = this.peek) == 11) || (t18534_p == 23))) {
			this.take();
			stereotype = ((this._at < end) && ZenUmlParser.isName(this.peek)) ? this.name(this.take()) : "";
			int t18535_p = 0;
			if ((this._at < end) && (((t18535_p = this.peek) == 12) || (t18535_p == 22))) {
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
				int t18539_p = this.slice(this.take());
				Uint16List t18536_a = this.text_a;
				int t18537_o = t18539_p ~/ 67108864;
				int t18538_n = t18539_p % 67108864;
				width = ZenUmlParser.raw(t18536_a, t18537_o, t18538_n);
			}
			if ((this._at < end) && (this.peek == 54)) {
				this.take();
				if ((this._at < end) && ZenUmlParser.isName(this.peek)) {
					label = this.name(this.take());
				}
			}
			if ((this._at < end) && (this.peek == 15)) {
				int t18543_p = this.slice(this.take());
				Uint16List t18540_a = this.text_a;
				int t18541_o = t18543_p ~/ 67108864;
				int t18542_n = t18543_p % 67108864;
				color = ZenUmlParser.raw(t18540_a, t18541_o, t18542_n);
			}
		}
		ZenUmlParticipant t18544_new = ZenUmlParticipant(name);
		t18544_new.type = type;
		t18544_new.stereotype = stereotype;
		t18544_new.emoji = emoji;
		t18544_new.width = width;
		t18544_new.label = label;
		t18544_new.color = color;
		return t18544_new;
	}

	ZenUmlStatement? parseStatement() {
		ZenUmlToken start = this.tokenAt(0);
		this._cursor.advance(math.min(start.start, this._text_n) - this._cursor.position);
		this._guard.statement(this._cursor);
		String? comment = this.comment();
		int t18545_p = 0;
		if ((this._depth > 0) && (!((t18545_p = this.failsAtEnd()) == 0))) {
			this.recover(t18545_p);
			if (t18545_p == 1) {
				return null;
			}
			ZenUmlMessage t18546_new = ZenUmlMessage();
			t18546_new.comment = comment;
			return t18546_new;
		}
		this._errorAt = -1;
		this._errorDecisions = 0;
		int t18547_s = this.peek;
		if (t18547_s == 43) {
			return this.parseAlt(comment);
		} else if ((((t18547_s == 48) || (t18547_s == 50)) || (t18547_s == 51)) || (t18547_s == 45)) {
			int taken = this.take().kind;
			int kind = (taken == 48) ? 2 : ((taken == 50) ? 1 : ((taken == 51) ? 3 : 0));
			bool parenthesized = this.peek == 36;
			String? condition = parenthesized ? this.parExpr() : null;
			List<ZenUmlStatement>? statements = (parenthesized && (kind != 0)) ? this.blockIfAny() : this.optionalBlock();
			ZenUmlFragment t18548_new = ZenUmlFragment(kind);
			t18548_new.comment = comment;
			t18548_new.condition = condition;
			t18548_new.statements = statements;
			return t18548_new;
		} else if (t18547_s == 52) {
			this.take();
			String? atom = null;
			bool hasAtom = this.peek == 36;
			if (hasAtom) {
				this.take();
				if (ZenUmlParser.isAtom(this.peek)) {
					int t18552_p = this.slice(this.take());
					Uint16List t18549_a = this.text_a;
					int t18550_o = t18552_p ~/ 67108864;
					int t18551_n = t18552_p % 67108864;
					atom = ZenUmlParser.raw(t18549_a, t18550_o, t18551_n);
				}
				if (this.peek == 37) {
					this.take();
				}
			}
			ZenUmlFragment t18553_new = ZenUmlFragment(4);
			t18553_new.comment = comment;
			t18553_new.condition = atom;
			t18553_new.statements = hasAtom ? this.blockIfAny() : this.optionalBlock();
			return t18553_new;
		} else if (t18547_s == 38) {
			ZenUmlFragment t18554_new = ZenUmlFragment(4);
			t18554_new.comment = comment;
			t18554_new.statements = this.block();
			return t18554_new;
		} else if (t18547_s == 53) {
			return this.parseRef(comment);
		} else if (t18547_s == 55) {
			return this.parseTry(comment);
		} else if (t18547_s == 46) {
			this.take();
			int t18555_p;
			String? expression = ((t18555_p = this.expressionEnd(0)) > 0) ? this.rawTokens(t18555_p) : null;
			if (this.peek == 33) {
				this.take();
			}
			ZenUmlReturn t18556_new = ZenUmlReturn();
			t18556_new.comment = comment;
			t18556_new.expression = expression;
			return t18556_new;
		} else if (t18547_s == 60) {
			this.take();
			ZenUmlAsyncMessage? asyncReply = this.parseAsync(comment, true);
			if (asyncReply != null) {
				return asyncReply!;
			}
			ZenUmlReturn t18557_new = ZenUmlReturn();
			t18557_new.comment = comment;
			return t18557_new;
		} else if (t18547_s == 72) {
			int divider_p = this.slice(this.take());
			Uint16List divider_a = this.text_a;
			int divider_o = divider_p ~/ 67108864;
			int divider_n = divider_p % 67108864;
			int equals = CharSpan.indexOf(divider_a, divider_o, divider_n, chars("=="), 0, 2);
			ZenUmlDivider t18558_new = ZenUmlDivider(ZenUmlParser.raw(divider_a, divider_o + equals, divider_n - equals));
			t18558_new.comment = comment;
			return t18558_new;
		} else if ((t18547_s == 47) && (this.peekAt(1) != 35)) {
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
				int t18562_p = this.slice(this.all_a[this._all_o + i]!);
				Uint16List t18559_a = this.text_a;
				int t18560_o = t18562_p ~/ 67108864;
				int t18561_n = t18562_p % 67108864;
				this._scratch.addRange(t18559_a, t18560_o + 2, t18561_n - 2);
				found = true;
			}
		}
		String? t18567_c;
		if (found) {
			int t18566_p = this._scratch.asSpan();
			Uint16List t18563_a = this._scratch._items ?? emptyU16;
			int t18564_o = t18566_p ~/ 67108864;
			int t18565_n = t18566_p % 67108864;
			t18567_c = ZenUmlParser.raw(t18563_a, t18564_o, t18565_n);
		} else {
			t18567_c = null;
		}
		return t18567_c;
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
			ZenUmlBranch t18568_new = ZenUmlBranch();
			t18568_new.condition = elseIfCondition;
			t18568_new.statements = this.optionalBlock();
			this._branches.add(t18568_new);
		}
		ZenUmlBranch? otherwise = null;
		if (this.peek == 44) {
			this.take();
			ZenUmlBranch t18569_new = ZenUmlBranch();
			t18569_new.statements = this.optionalBlock();
			otherwise = t18569_new;
		}
		ZenUmlAlt t18570_new = ZenUmlAlt();
		t18570_new.comment = comment;
		t18570_new.condition = condition;
		t18570_new.statements = statements;
		t18570_new.elseIfs = ZenUmlParser.listFrom<ZenUmlBranch>(this._branches, mark);
		t18570_new.else_ = otherwise;
		return t18570_new;
	}

	ZenUmlTry parseTry(String? comment) {
		this.take();
		List<ZenUmlStatement> statements = this.blockIfAny() ?? (<ZenUmlStatement>[]);
		int mark = this._branches.count;
		while (this.peek == 56) {
			this.take();
			String? parameters = (this.peek == 36) ? this.invocation() : null;
			ZenUmlBranch t18571_new = ZenUmlBranch();
			t18571_new.condition = parameters;
			t18571_new.statements = this.blockIfAny() ?? (<ZenUmlStatement>[]);
			this._branches.add(t18571_new);
		}
		List<ZenUmlStatement>? finally_ = null;
		if (this.peek == 57) {
			this.take();
			finally_ = this.blockIfAny() ?? (<ZenUmlStatement>[]);
		}
		ZenUmlTry t18572_new = ZenUmlTry();
		t18572_new.comment = comment;
		t18572_new.statements = statements;
		t18572_new.catches = ZenUmlParser.listFrom<ZenUmlBranch>(this._branches, mark);
		t18572_new.finally_ = finally_;
		return t18572_new;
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
		ZenUmlRef t18573_new = ZenUmlRef(text!);
		t18573_new.comment = comment;
		return t18573_new;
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
		ZenUmlCreation t18574_new = ZenUmlCreation();
		t18574_new.comment = comment;
		t18574_new.assignment = assignment;
		t18574_new.constructor_ = constructor_;
		t18574_new.parameters = parameters;
		t18574_new.statements = this.terminator();
		return t18574_new;
	}

	ZenUmlStatement? parseNameLed(String? comment) {
		ZenUmlAssignment? assignment = null;
		if ((assignment = this.assignment()) != null) {
			if (this.peek == 47) {
				return this.parseCreation(comment, assignment!);
			}
			int t18576_p = 0;
			if (((this._depth > 0) && ((t18576_p = this.afterAssignmentEnd()) > 0)) && (this.peekAt(t18576_p) == 0)) {
				this.recover(4);
				ZenUmlMessage t18577_new = ZenUmlMessage();
				t18577_new.comment = comment;
				t18577_new.assignment = assignment!;
				return t18577_new;
			}
			String? from = null;
			String? fromEmoji = null;
			String? to = null;
			String? toEmoji = null;
			String? signature = null;
			int first = this.endpoint(0);
			if ((first > 0) && (this.peekAt(first) == 62)) {
				(String, String?) t18578_t = this.takeEndpoint(first);
				to = t18578_t.$1;
				toEmoji = t18578_t.$2;
				this.take();
				signature = this.func();
			} else {
				int t18579_p = 0;
				if ((((first > 0) && (this.peekAt(first) == 14)) && ((t18579_p = this.endpoint(first + 1)) > 0)) && (this.peekAt((first + 1) + t18579_p) == 62)) {
					(String, String?) t18580_t = this.takeEndpoint(first);
					from = t18580_t.$1;
					fromEmoji = t18580_t.$2;
					this.take();
					(String, String?) t18581_t = this.takeEndpoint(t18579_p);
					to = t18581_t.$1;
					toEmoji = t18581_t.$2;
					this.take();
					signature = this.func();
				} else {
					int t18582_p = 0;
					if ((first > 0) && (!(((((t18582_p = this.peekAt(first)) == 14) || (t18582_p == 27)) || (t18582_p == 8)) || (t18582_p == 13)))) {
						signature = this.func();
					}
				}
			}
			ZenUmlMessage t18583_new = ZenUmlMessage();
			t18583_new.comment = comment;
			t18583_new.assignment = assignment!;
			t18583_new.from = from;
			t18583_new.fromEmoji = fromEmoji;
			t18583_new.to = to;
			t18583_new.toEmoji = toEmoji;
			t18583_new.signature = signature;
			t18583_new.statements = this.terminator();
			return t18583_new;
		}
		int length = this.endpoint(0);
		if (length == 0) {
			this.take();
			return null;
		}
		int t18584_s = this.peekAt(length);
		int t18587_p;
		if (t18584_s == 62) {
			(String, String?) t18585_t = this.takeEndpoint(length);
			String? to = t18585_t.$1;
			String? toEmoji = t18585_t.$2;
			this.take();
			ZenUmlMessage t18586_new = ZenUmlMessage();
			t18586_new.comment = comment;
			t18586_new.to = to!;
			t18586_new.toEmoji = toEmoji;
			t18586_new.signature = this.func();
			t18586_new.statements = this.terminator();
			return t18586_new;
		} else if ((t18584_s == 14) && (((t18587_p = this.endpoint(length + 1)) > 0) && (this.peekAt((length + 1) + t18587_p) == 62))) {
			(String, String?) t18588_t = this.takeEndpoint(length);
			String? from = t18588_t.$1;
			String? fromEmoji = t18588_t.$2;
			this.take();
			(String, String?) t18589_t = this.takeEndpoint(t18587_p);
			String? receiver = t18589_t.$1;
			String? receiverEmoji = t18589_t.$2;
			this.take();
			int t18590_p = 0;
			bool omitted = ((((this._depth > 0) && (length == 1)) && (t18587_p == 1)) && ((t18590_p = this.funcEnd(0)) > 0)) && (this.peekAt(t18590_p) == 0);
			ZenUmlMessage t18591_new = ZenUmlMessage();
			t18591_new.comment = comment;
			t18591_new.from = from!;
			t18591_new.fromEmoji = fromEmoji;
			t18591_new.to = receiver!;
			t18591_new.toEmoji = receiverEmoji;
			t18591_new.signature = omitted ? null : this.func();
			t18591_new.statements = this.terminator();
			return t18591_new;
		} else if (((t18584_s == 14) || (t18584_s == 27)) || (t18584_s == 8)) {
			return this.parseAsync(comment, false);
		} else if (t18584_s == 13) {
			(String, String?) t18592_t = this.takeEndpoint(length);
			String? sender = t18592_t.$1;
			String? senderEmoji = t18592_t.$2;
			this.take();
			String? target = null;
			String? targetEmoji = null;
			int t18593_p;
			if ((t18593_p = this.endpoint(0)) > 0) {
				(String, String?) t18594_t = this.takeEndpoint(t18593_p);
				target = t18594_t.$1;
				targetEmoji = t18594_t.$2;
			}
			String? content = this.content();
			if (sender!.length == 0) {
				return null;
			}
			ZenUmlReturnMessage t18595_new = ZenUmlReturnMessage(sender!);
			t18595_new.comment = comment;
			t18595_new.fromEmoji = senderEmoji;
			t18595_new.to = target;
			t18595_new.toEmoji = targetEmoji;
			t18595_new.content = content;
			return t18595_new;
		} else {
			ZenUmlMessage t18596_new = ZenUmlMessage();
			t18596_new.comment = comment;
			t18596_new.signature = this.func();
			t18596_new.statements = this.terminator();
			return t18596_new;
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
			(String, String?) t18597_t = this.takeEndpoint(length);
			to = t18597_t.$1;
			toEmoji = t18597_t.$2;
		} else {
			int t18598_p;
			if (((t18598_p = this.peekAt(length)) == 14) || (t18598_p == 27)) {
				(String, String?) t18599_t = this.takeEndpoint(length);
				from = t18599_t.$1;
				fromEmoji = t18599_t.$2;
				int arrow = this.take().kind;
				int t18600_p;
				if ((t18600_p = this.endpoint(0)) > 0) {
					(String, String?) t18601_t = this.takeEndpoint(t18600_p);
					to = t18601_t.$1;
					toEmoji = t18601_t.$2;
				} else {
					to = null;
					toEmoji = null;
				}
				if (((arrow == 27) || (to == null)) || (this.peek != 8)) {
					ZenUmlAsyncMessage t18602_new = ZenUmlAsyncMessage();
					t18602_new.comment = comment;
					t18602_new.from = from!;
					t18602_new.fromEmoji = fromEmoji;
					t18602_new.to = to;
					t18602_new.toEmoji = toEmoji;
					t18602_new.reply = reply;
					return t18602_new;
				}
			} else {
				return null;
			}
		}
		ZenUmlAsyncMessage t18603_new = ZenUmlAsyncMessage();
		t18603_new.comment = comment;
		t18603_new.from = from;
		t18603_new.fromEmoji = fromEmoji;
		t18603_new.to = to!;
		t18603_new.toEmoji = toEmoji;
		t18603_new.content = this.content();
		t18603_new.reply = reply;
		return t18603_new;
	}

	String? content() {
		if (this.peek != 8) {
			return null;
		}
		this.take();
		String t18608_c;
		if (this.peek == 9) {
			int t18607_p = this.slice(this.take());
			Uint16List t18604_a = this.text_a;
			int t18605_o = t18607_p ~/ 67108864;
			int t18606_n = t18607_p % 67108864;
			t18608_c = ZenUmlParser.raw(t18604_a, t18605_o, t18606_n);
		} else {
			t18608_c = "";
		}
		String content = t18608_c;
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
				String? t18613_c;
				if (offset == 1) {
					int t18612_p = this.slice(this.take());
					Uint16List t18609_a = this.text_a;
					int t18610_o = t18612_p ~/ 67108864;
					int t18611_n = t18612_p % 67108864;
					t18613_c = ZenUmlParser.raw(t18609_a, t18610_o, t18611_n);
				} else {
					t18613_c = null;
				}
				String? type = t18613_c;
				String text = this.rawTokens(assignee);
				this.take();
				ZenUmlAssignment t18614_new = ZenUmlAssignment(text);
				t18614_new.type = type;
				return t18614_new;
			}
		}
		return null;
	}

	int assigneeLength(int offset) {
		int kind = this.peekAt(offset);
		if (((kind == 63) || (kind == 68)) && (this.peekAt(offset + 1) == 34)) {
			int length = 1;
			int t18615_p;
			while ((this.peekAt(offset + length) == 34) && (((t18615_p = this.peekAt((offset + length) + 1)) == 63) || (t18615_p == 68))) {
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
		int t18619_p = this._unclosed.asSpan();
		Int32List t18616_a = this._unclosed._items ?? emptyI32;
		int t18617_o = t18619_p ~/ 67108864;
		int t18618_n = t18619_p % 67108864;
		return ArrayBinarySearch.searchSpanIntSpanInt(t18616_a, t18617_o, t18618_n, this._at + offset) >= 0;
	}

	int failsAtEnd() {
		if (this.endpoint(0) != 1) {
			return 0;
		}
		if (this.peekAt(1) == 62) {
			int t18620_p;
			return (((t18620_p = this.funcEnd(2)) > 2) && (this.peekAt(t18620_p) == 0)) ? 2 : 0;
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
		int t18621_p = 0;
		if (((this.peekAt(first) == 14) && ((t18621_p = this.endpoint(first + 1)) > 0)) && (this.peekAt((first + 1) + t18621_p) == 62)) {
			return this.funcEnd((first + 2) + t18621_p);
		}
		int t18622_p;
		return (((((t18622_p = this.peekAt(first)) == 14) || (t18622_p == 27)) || (t18622_p == 8)) || (t18622_p == 13)) ? 0 : this.funcEnd(0);
	}

	int funcEnd(int offset) {
		int at = offset;
		int t18623_p;
		while ((t18623_p = this.endpoint(at)) > 0) {
			at += t18623_p;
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
		int t18624_p;
		while ((!ZenUmlParser.startsStatement(this.peek)) && (!(((t18624_p = this.peek) == 39) || (t18624_p == 0)))) {
			this.take();
		}
	}

	List<ZenUmlStatement> block() {
		this.take();
		this._depth++;
		this._guard.depth(this._depth, this._cursor);
		int mark = this._statements.count;
		int t18625_p;
		while (!(((t18625_p = this.peek) == 39) || (t18625_p == 0))) {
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
			int t18627_p;
			while (((t18627_p = this.peekAt(at)) == 27) || (t18627_p == 32)) {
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
				int t18628_p;
				if (((t18628_p = this.assigneeLength(at)) > 0) && (this.peekAt(at + t18628_p) == 35)) {
					at += t18628_p + 1;
					continue;
				} else {
					int t18629_p;
					if ((t18629_p = this.endpoint(at)) > 0) {
						at += t18629_p;
						while (true) {
							if (this.peekAt(at) == 36) {
								at = this.balancedInt(at);
							} else {
								int t18630_p = 0;
								if ((this.peekAt(at) == 62) && ((t18630_p = this.endpoint(at + 1)) > 0)) {
									at += 1 + t18630_p;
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
			int t18631_p;
			if ((((((((((((((t18631_p = this.peekAt(at)) == 28) || (t18631_p == 29)) || (t18631_p == 30)) || (t18631_p == 26)) || (t18631_p == 27)) || (t18631_p == 25)) || (t18631_p == 24)) || (t18631_p == 23)) || (t18631_p == 22)) || (t18631_p == 20)) || (t18631_p == 21)) || (t18631_p == 19)) || (t18631_p == 18)) {
				at++;
				continue;
			}
			int t18632_p;
			return (((((t18632_p = this.peekAt(at)) == 14) || (t18632_p == 8)) || (t18632_p == 13)) || (t18632_p == 62)) ? 0 : at;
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
		int t18633_p;
		if (((t18633_p = token.kind) == 63) || (t18633_p == 68)) {
			return this.intern(text_a, text_o, text_n);
		}
		PooledChars formatted = PooledChars.ofInt(text_n);
		try {
			ZenUmlText.formatCharSpanPooledChars(text_a, text_o, text_n, formatted);
			int t18638_p = formatted.asSpan();
			Uint16List t18635_a = formatted._items ?? emptyU16;
			int t18636_o = t18638_p ~/ 67108864;
			int t18637_n = t18638_p % 67108864;
			return this.intern(t18635_a, t18636_o, t18637_n);
		} finally {
			formatted.dispose();
		}
	}

	String intern(Uint16List text_a, int text_o, int text_n) {
		if (FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			PooledChars restored = PooledChars.ofInt(text_n);
			try {
				FlowchartText.restore(text_a, text_o, text_n, restored);
				int t18643_p = restored.asSpan();
				Uint16List t18640_a = restored._items ?? emptyU16;
				int t18641_o = t18643_p ~/ 67108864;
				int t18642_n = t18643_p % 67108864;
				return this._names.getItem(this._names.getOrAddCharSpan(t18640_a, t18641_o, t18642_n));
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
			int t18648_p = restored.asSpan();
			Uint16List t18645_a = restored._items ?? emptyU16;
			int t18646_o = t18648_p ~/ 67108864;
			int t18647_n = t18648_p % 67108864;
			return String.fromCharCodes(t18645_a, t18646_o, t18646_o + t18647_n);
		} finally {
			restored.dispose();
		}
	}

	static List<T> listFrom<T>(PooledList<T> stack_, int mark) {
		int t18652_p = stack_.asSpan();
		List<T?> t18649_a = stack_._items ?? List<T?>.empty();
		int t18650_o = t18652_p ~/ 67108864;
		int t18651_n = t18652_p % 67108864;
		List<T?> items_a = t18649_a;
		int items_o = t18650_o + mark;
		int items_n = t18651_n - mark;
		List<T> list = <T>[];
		for (int t18653_i = 0; t18653_i < items_n; t18653_i++) {
			list.add((items_a[items_o + t18653_i] as T));
		}
		stack_.truncate(mark);
		return list;
	}
}
