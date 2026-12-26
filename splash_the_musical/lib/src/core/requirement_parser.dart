// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RequirementParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<RequirementToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late RequirementDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _expected = null;
	int _errorAt = 0;
	PooledStringTable _ids = PooledStringTable();
	PooledList<RequirementStatement> _statements = PooledList<RequirementStatement>();
	PooledList<String> _list = PooledList<String>();
	PooledChars _scratch = PooledChars();

	RequirementParser.ofCharSpanRequirementTokenSpanDiagramParseContextRequirementDocument(Uint16List text_a, int text_o, int text_n, List<RequirementToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, RequirementDocument document) {
		int t14434_o = text_o;
		int t14435_n = text_n;
		this.text_a = text_a;
		this._text_o = t14434_o;
		this._text_n = t14435_n;
		int t14436_o = tokens_o;
		int t14437_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t14436_o;
		this._tokens_n = t14437_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	RequirementParser();

	RequirementParser._copy(RequirementParser other) {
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
		this._ids = other._ids.copy();
		this._statements = other._statements.copy();
		this._list = other._list.copy();
		this._scratch = other._scratch.copy();
	}

	RequirementParser copy() {
		return RequirementParser._copy(this);
	}

	static RequirementDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<RequirementToken> tokens = PooledList<RequirementToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t14442_p = text.asSpan();
			Uint16List t14439_a = text._items ?? emptyU16;
			int t14440_o = t14442_p ~/ 67108864;
			int t14441_n = t14442_p % 67108864;
			RequirementLexer.lex(t14439_a, t14440_o, t14441_n, tokens);
			RequirementDocument document = RequirementDocument();
			int t14446_p = text.asSpan();
			Uint16List t14443_a = text._items ?? emptyU16;
			int t14444_o = t14446_p ~/ 67108864;
			int t14445_n = t14446_p % 67108864;
			int t14450_p = tokens.asSpan();
			List<RequirementToken?> t14447_a = tokens._items ?? (const <RequirementToken?>[]);
			int t14448_o = t14450_p ~/ 67108864;
			int t14449_n = t14450_p % 67108864;
			RequirementParser parser = RequirementParser.ofCharSpanRequirementTokenSpanDiagramParseContextRequirementDocument(t14443_a, t14444_o, t14445_n, t14447_a, t14448_o, t14449_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				if (!parser.everyRelationshipEndIsDefined()) {
					(int, int) t14452_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
					int bodyLine = t14452_t.$1;
					context.addErrorStringIntInt("org.eclipse.elk.graph.json.JsonImportException: Id must be a string or an integer: 'null'.", bodyLine, 1);
					return null;
				}
				List<RequirementStatement> t14453_l = document.statements;
				int t14457_p = parser._statements.asSpan();
				List<RequirementStatement?> t14454_a = parser._statements._items ?? (const <RequirementStatement?>[]);
				int t14455_o = t14457_p ~/ 67108864;
				int t14456_n = t14457_p % 67108864;
				for (int t14458_i = 0; t14458_i < t14456_n; t14458_i++) {
					t14453_l.add(t14454_a[t14455_o + t14458_i]!);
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
		this._list.dispose();
		this._scratch.dispose();
	}

	RequirementToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	RequirementToken take() {
		RequirementToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		int t14459_p;
		while ((((t14459_p = this.peek) == 5) || (t14459_p == 7)) || (t14459_p == 9)) {
			if (!this.parseDirective()) {
				return false;
			}
			if (this.peek == 3) {
				this.take();
			}
		}
		if (this.peek != 11) {
			return this.fail("'RD'");
		}
		this.take();
		if (this.peek != 3) {
			return this.fail("'NEWLINE'");
		}
		this.take();
		while (this.peek != 2) {
			if (!this.parseStatement()) {
				return false;
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
		this.take();
		return (this.peek == 0) || this.fail("'\$end'");
	}

	bool parseStatement() {
		RequirementToken token = this.current;
		int t14460_s = token.kind;
		if (t14460_s == 3) {
			this.take();
			return true;
		} else if (t14460_s == 20) {
			return this.parseRequirement();
		} else if (t14460_s == 23) {
			return this.parseElement();
		} else if ((t14460_s == 34) || (t14460_s == 33)) {
			return this.parseIdStatement();
		} else if (((t14460_s == 5) || (t14460_s == 7)) || (t14460_s == 9)) {
			return this.parseDirective();
		} else if (t14460_s == 10) {
			this.take();
			int t14461_s;
			this._statements.add(RequirementDirection(((t14461_s = token.value) == 0) ? "TB" : ((t14461_s == 1) ? "BT" : ((t14461_s == 2) ? "RL" : "LR"))));
			return true;
		} else if ((t14460_s == 27) || (t14460_s == 28)) {
			return this.parseStyle();
		} else if (t14460_s == 29) {
			return this.parseClass();
		} else {
			return this.fail(null);
		}
	}

	bool parseDirective() {
		RequirementToken token = this.take();
		int t14462_s = token.kind;
		if (t14462_s == 5) {
			if (this.peek != 6) {
				return this.fail("'acc_title_value'");
			}
			int t14466_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t14463_a = this.text_a;
			int t14464_o = t14466_p ~/ 67108864;
			int t14465_n = t14466_p % 67108864;
			int t14470_p = StateLexer.trim(t14463_a, t14464_o, t14465_n);
			Uint16List t14467_a = t14463_a;
			int t14468_o = t14470_p ~/ 67108864;
			int t14469_n = t14470_p % 67108864;
			this._document.accessibilityTitle = this.plain(t14467_a, t14468_o, t14469_n);
			return true;
		} else if (t14462_s == 7) {
			if (this.peek != 8) {
				return this.fail("'acc_descr_value'");
			}
			int t14474_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t14471_a = this.text_a;
			int t14472_o = t14474_p ~/ 67108864;
			int t14473_n = t14474_p % 67108864;
			int t14478_p = StateLexer.trim(t14471_a, t14472_o, t14473_n);
			Uint16List t14475_a = t14471_a;
			int t14476_o = t14478_p ~/ 67108864;
			int t14477_n = t14478_p % 67108864;
			this._document.accessibilityDescription = this.plain(t14475_a, t14476_o, t14477_n);
			return true;
		} else {
			int t14482_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t14479_a = this.text_a;
			int t14480_o = t14482_p ~/ 67108864;
			int t14481_n = t14482_p % 67108864;
			int t14486_p = StateLexer.trim(t14479_a, t14480_o, t14481_n);
			Uint16List t14483_a = t14479_a;
			int t14484_o = t14486_p ~/ 67108864;
			int t14485_n = t14486_p % 67108864;
			this._document.accessibilityDescription = this.plain(t14483_a, t14484_o, t14485_n);
			return true;
		}
	}

	bool parseRequirement() {
		int kind = this.take().value;
		if (!this.current.isString) {
			return this.fail("'unqString', 'qString'");
		}
		String name = this.id(this.take());
		List<List<String>?> classes = List<List<String>?>.filled(1, null);
		if (!this.parseBodyStart(classes)) {
			return false;
		}
		String? id = null;
		String? text = null;
		int? risk = null;
		int? verifyMethod = null;
		while (true) {
			RequirementToken field = this.take();
			int t14487_s = field.kind;
			if (t14487_s == 13) {
				RequirementDefinition t14488_new = RequirementDefinition(name, kind);
				t14488_new.id = id;
				t14488_new.text = text;
				t14488_new.risk = risk;
				t14488_new.verifyMethod = verifyMethod;
				t14488_new.classes = classes[0];
				this._statements.add(t14488_new);
				return true;
			} else if (t14487_s == 3) {
				continue;
			} else if ((t14487_s == 16) || (t14487_s == 17)) {
				if ((!this.colon()) || (!this.current.isString)) {
					return this.fail("'unqString', 'qString'");
				}
				RequirementToken value = this.take();
				if (field.kind == 16) {
					if (id == null) {
						int t14492_p = value.text(this.text_a, this._text_o, this._text_n);
						Uint16List t14489_a = this.text_a;
						int t14490_o = t14492_p ~/ 67108864;
						int t14491_n = t14492_p % 67108864;
						id = id ?? this.plain(t14489_a, t14490_o, t14491_n);
					}
				} else {
					if (text == null) {
						int t14496_p = value.text(this.text_a, this._text_o, this._text_n);
						Uint16List t14493_a = this.text_a;
						int t14494_o = t14496_p ~/ 67108864;
						int t14495_n = t14496_p % 67108864;
						text = text ?? this.plain(t14493_a, t14494_o, t14495_n);
					}
				}
			} else if (t14487_s == 18) {
				if ((!this.colon()) || (this.peek != 21)) {
					return this.fail("'LOW_RISK', 'MED_RISK', 'HIGH_RISK'");
				}
				int level = this.take().value;
				risk = risk ?? level;
			} else if (t14487_s == 19) {
				if ((!this.colon()) || (this.peek != 22)) {
					return this.fail("'VERIFY_ANALYSIS', 'VERIFY_DEMONSTRATION', 'VERIFY_INSPECTION', 'VERIFY_TEST'");
				}
				int method = this.take().value;
				verifyMethod = verifyMethod ?? method;
			} else {
				this._at--;
				return this.fail("'NEWLINE', 'STRUCT_STOP', 'ID', 'TEXT', 'RISK', 'VERIFYMTHD'");
			}
			if (this.peek != 3) {
				return this.fail("'NEWLINE'");
			}
			this.take();
		}
	}

	bool parseElement() {
		this.take();
		if (!this.current.isString) {
			return this.fail("'unqString', 'qString'");
		}
		String name = this.id(this.take());
		List<List<String>?> classes = List<List<String>?>.filled(1, null);
		if (!this.parseBodyStart(classes)) {
			return false;
		}
		String? type = null;
		String? docRef = null;
		while (true) {
			RequirementToken field = this.take();
			int t14497_s = field.kind;
			if (t14497_s == 13) {
				RequirementElement t14498_new = RequirementElement(name);
				t14498_new.type = type;
				t14498_new.docRef = docRef;
				t14498_new.classes = classes[0];
				this._statements.add(t14498_new);
				return true;
			} else if (t14497_s == 3) {
				continue;
			} else if ((t14497_s == 25) || (t14497_s == 26)) {
				if ((!this.colon()) || (!this.current.isString)) {
					return this.fail("'unqString', 'qString'");
				}
				RequirementToken value = this.take();
				if (field.kind == 25) {
					if (type == null) {
						int t14502_p = value.text(this.text_a, this._text_o, this._text_n);
						Uint16List t14499_a = this.text_a;
						int t14500_o = t14502_p ~/ 67108864;
						int t14501_n = t14502_p % 67108864;
						type = type ?? this.plain(t14499_a, t14500_o, t14501_n);
					}
				} else {
					if (docRef == null) {
						int t14506_p = value.text(this.text_a, this._text_o, this._text_n);
						Uint16List t14503_a = this.text_a;
						int t14504_o = t14506_p ~/ 67108864;
						int t14505_n = t14506_p % 67108864;
						docRef = docRef ?? this.plain(t14503_a, t14504_o, t14505_n);
					}
				}
			} else {
				this._at--;
				return this.fail("'NEWLINE', 'STRUCT_STOP', 'TYPE', 'DOCREF'");
			}
			if (this.peek != 3) {
				return this.fail("'NEWLINE'");
			}
			this.take();
		}
	}

	bool parseBodyStart(List<List<String>?> classes) {
		classes[0] = null;
		if (this.peek == 14) {
			this.take();
			List<List<String>?> list = List<List<String>?>.filled(1, null);
			if (!this.parseIdList(list)) {
				return false;
			}
			classes[0] = list[0]!;
		}
		if (this.peek != 12) {
			return this.fail("'STRUCT_START'");
		}
		this.take();
		return (this.peek == 3) ? (this.take().kind == 3) : this.fail("'NEWLINE'");
	}

	bool colon() {
		if (this.peek != 15) {
			return false;
		}
		this.take();
		return true;
	}

	bool parseIdStatement() {
		RequirementToken first = this.take();
		int t14507_s = this.peek;
		if ((t14507_s == 32) || (t14507_s == 30)) {
			{
				bool left = this.take().kind == 30;
				if (this.peek != 24) {
					return this.fail("'CONTAINS', 'COPIES', 'DERIVES', 'SATISFIES', 'VERIFIES', 'REFINES', 'TRACES'");
				}
				int type = this.take().value;
				if (this.peek != (left ? 32 : 31)) {
					return this.fail(left ? "'LINE'" : "'END_ARROW_R'");
				}
				this.take();
				if (!this.current.isString) {
					return this.fail("'unqString', 'qString'");
				}
				RequirementToken second = this.take();
				String a = this.id(first);
				String b = this.id(second);
				this._statements.add(left ? (RequirementRelationship(b, a, type)) : (RequirementRelationship(a, b, type)));
				return true;
			}
		} else if (t14507_s == 14) {
			{
				this.take();
				String id = this.id(first);
				List<List<String>?> classes = List<List<String>?>.filled(1, null);
				if (!this.parseIdList(classes)) {
					return false;
				}
				List<String> ids = <String>[];
				ids.add(id);
				this._statements.add(RequirementClassAssignment(ids, classes[0]!));
				return true;
			}
		} else {
			return this.fail("'END_ARROW_L', 'LINE', 'STYLE_SEPARATOR'");
		}
	}

	bool parseStyle() {
		bool isStyle = this.take().kind == 27;
		List<List<String>?> ids = List<List<String>?>.filled(1, null);
		if (!this.parseIdList(ids)) {
			return false;
		}
		int from = this._list.count;
		while (true) {
			this._scratch.truncate(0);
			int t14508_p;
			while ((((((t14508_p = this.peek) == 35) || (t14508_p == 37)) || (t14508_p == 41)) || (t14508_p == 40)) || (t14508_p == 38)) {
				int t14512_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t14509_a = this.text_a;
				int t14510_o = t14512_p ~/ 67108864;
				int t14511_n = t14512_p % 67108864;
				this._scratch.addRange(t14509_a, t14510_o, t14511_n);
			}
			if (this._scratch.count == 0) {
				return this.fail("'ALPHA', 'COLON', 'BRKT', 'MINUS', 'SEMICOLON'");
			}
			int t14516_p = this._scratch.asSpan();
			Uint16List t14513_a = this._scratch._items ?? emptyU16;
			int t14514_o = t14516_p ~/ 67108864;
			int t14515_n = t14516_p % 67108864;
			this._list.add(String.fromCharCodes(t14513_a, t14514_o, t14514_o + t14515_n));
			if (this.peek != 36) {
				break;
			}
			this.take();
		}
		List<String> styles = this.list(from);
		this._statements.add(isStyle ? (RequirementStyle(ids[0]!, styles)) : (RequirementClassDefinition(ids[0]!, styles)));
		return true;
	}

	bool parseClass() {
		this.take();
		List<List<String>?> ids = List<List<String>?>.filled(1, null);
		List<List<String>?> classes = List<List<String>?>.filled(1, null);
		if ((!this.parseIdList(ids)) || (!this.parseIdList(classes))) {
			return false;
		}
		this._statements.add(RequirementClassAssignment(ids[0]!, classes[0]!));
		return true;
	}

	bool parseIdList(List<List<String>?> ids) {
		ids[0] = null;
		int from = this._list.count;
		while (true) {
			int t14517_p;
			if (!((((t14517_p = this.peek) == 35) || (t14517_p == 34)) || (t14517_p == 33))) {
				this._list.truncate(from);
				return this.fail("'ALPHA', 'unqString', 'qString'");
			}
			this._list.add(this.id(this.take()));
			if (this.peek != 36) {
				break;
			}
			this.take();
		}
		ids[0] = this.list(from);
		return true;
	}

	List<String> list(int from) {
		int t14521_p = this._list.asSpan();
		List<String?> t14518_a = this._list._items ?? (const <String?>[]);
		int t14519_o = t14521_p ~/ 67108864;
		int t14520_n = t14521_p % 67108864;
		List<String?> items_a = t14518_a;
		int items_o = t14519_o + from;
		int items_n = t14520_n - from;
		List<String> list = <String>[];
		for (int t14522_i = 0; t14522_i < items_n; t14522_i++) {
			list.add(items_a[items_o + t14522_i]!);
		}
		this._list.truncate(from);
		return list;
	}

	String id(RequirementToken token) {
		int text_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List text_a = this.text_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return this._ids.getItem(this._ids.getOrAddCharSpan(text_a, text_o, text_n));
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t14526_p = this._scratch.asSpan();
		Uint16List t14523_a = this._scratch._items ?? emptyU16;
		int t14524_o = t14526_p ~/ 67108864;
		int t14525_n = t14526_p % 67108864;
		return this._ids.getItem(this._ids.getOrAddCharSpan(t14523_a, t14524_o, t14525_n));
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t14530_p = this._scratch.asSpan();
		Uint16List t14527_a = this._scratch._items ?? emptyU16;
		int t14528_o = t14530_p ~/ 67108864;
		int t14529_n = t14530_p % 67108864;
		return String.fromCharCodes(t14527_a, t14528_o, t14528_o + t14529_n);
	}

	bool everyRelationshipEndIsDefined() {
		int statements_p = this._statements.asSpan();
		List<RequirementStatement?> statements_a = this._statements._items ?? (const <RequirementStatement?>[]);
		int statements_o = statements_p ~/ 67108864;
		int statements_n = statements_p % 67108864;
		List<RequirementStatement?> t14531_a = statements_a;
		int t14532_o = statements_o;
		int t14533_n = statements_n;
		for (int t14534_i = 0; t14534_i < t14533_n; t14534_i++) {
			RequirementStatement statement = t14531_a[t14532_o + t14534_i]!;
			{
				RequirementRelationship? relationship = null;
				if (((relationship = statement is RequirementRelationship ? statement as RequirementRelationship : null) != null) && ((!RequirementParser.isDefined(statements_a, statements_o, statements_n, relationship!.source)) || (!RequirementParser.isDefined(statements_a, statements_o, statements_n, relationship!.target)))) {
					return false;
				}
			}
		}
		return true;
	}

	static bool isDefined(List<RequirementStatement?> statements_a, int statements_o, int statements_n, String name) {
		List<RequirementStatement?> t14535_a = statements_a;
		int t14536_o = statements_o;
		int t14537_n = statements_n;
		for (int t14538_i = 0; t14538_i < t14537_n; t14538_i++) {
			RequirementStatement statement = t14535_a[t14536_o + t14538_i]!;
			{
				RequirementDefinition? definition = null;
				RequirementElement? element = null;
				if ((((definition = statement is RequirementDefinition ? statement as RequirementDefinition : null) != null) && (definition!.name == name)) || (((element = statement is RequirementElement ? statement as RequirementElement : null) != null) && (element!.name == name))) {
					return true;
				}
			}
		}
		return false;
	}

	bool fail(String? expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected ?? "";
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		RequirementToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t14539_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t14539_t.$1;
		int column = t14539_t.$2;
		(int, int) t14540_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t14540_t.$1;
		String? t14541_p = null;
		String message = (token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t14541_p = this._expected) != null) && (t14541_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41]), <String?>["End", "Error", "Eof", "Newline", "Title", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "Direction", "Rd", "StructStart", "StructStop", "StyleSeparator", "ColonSep", "Id", "Text", "Risk", "VerifyMethod", "RequirementType", "RiskLevel", "VerifyType", "Element", "Relationship", "Type", "DocRef", "Style", "ClassDef", "Class", "EndArrowL", "EndArrowR", "Line", "QString", "UnqString", "Alpha", "Comma", "Colon", "Semicolon", "Percent", "Minus", "Brkt"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t14543_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t14543_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
