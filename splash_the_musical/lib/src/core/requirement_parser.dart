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
		int t14265_o = text_o;
		int t14266_n = text_n;
		this.text_a = text_a;
		this._text_o = t14265_o;
		this._text_n = t14266_n;
		int t14267_o = tokens_o;
		int t14268_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t14267_o;
		this._tokens_n = t14268_n;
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
			int t14273_p = text.asSpan();
			Uint16List t14270_a = text._items ?? emptyU16;
			int t14271_o = t14273_p ~/ 67108864;
			int t14272_n = t14273_p % 67108864;
			RequirementLexer.lex(t14270_a, t14271_o, t14272_n, tokens);
			RequirementDocument document = RequirementDocument();
			int t14277_p = text.asSpan();
			Uint16List t14274_a = text._items ?? emptyU16;
			int t14275_o = t14277_p ~/ 67108864;
			int t14276_n = t14277_p % 67108864;
			int t14281_p = tokens.asSpan();
			List<RequirementToken?> t14278_a = tokens._items ?? (const <RequirementToken?>[]);
			int t14279_o = t14281_p ~/ 67108864;
			int t14280_n = t14281_p % 67108864;
			RequirementParser parser = RequirementParser.ofCharSpanRequirementTokenSpanDiagramParseContextRequirementDocument(t14274_a, t14275_o, t14276_n, t14278_a, t14279_o, t14280_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				if (!parser.everyRelationshipEndIsDefined()) {
					(int, int) t14283_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
					int bodyLine = t14283_t.$1;
					context.addErrorStringIntInt("org.eclipse.elk.graph.json.JsonImportException: Id must be a string or an integer: 'null'.", bodyLine, 1);
					return null;
				}
				List<RequirementStatement> t14284_l = document.statements;
				int t14288_p = parser._statements.asSpan();
				List<RequirementStatement?> t14285_a = parser._statements._items ?? (const <RequirementStatement?>[]);
				int t14286_o = t14288_p ~/ 67108864;
				int t14287_n = t14288_p % 67108864;
				for (int t14289_i = 0; t14289_i < t14287_n; t14289_i++) {
					t14284_l.add(t14285_a[t14286_o + t14289_i]!);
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
		int t14290_p;
		while ((((t14290_p = this.peek) == 5) || (t14290_p == 7)) || (t14290_p == 9)) {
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
		int t14291_s = token.kind;
		if (t14291_s == 3) {
			this.take();
			return true;
		} else if (t14291_s == 20) {
			return this.parseRequirement();
		} else if (t14291_s == 23) {
			return this.parseElement();
		} else if ((t14291_s == 34) || (t14291_s == 33)) {
			return this.parseIdStatement();
		} else if (((t14291_s == 5) || (t14291_s == 7)) || (t14291_s == 9)) {
			return this.parseDirective();
		} else if (t14291_s == 10) {
			this.take();
			int t14292_s;
			this._statements.add(RequirementDirection(((t14292_s = token.value) == 0) ? "TB" : ((t14292_s == 1) ? "BT" : ((t14292_s == 2) ? "RL" : "LR"))));
			return true;
		} else if ((t14291_s == 27) || (t14291_s == 28)) {
			return this.parseStyle();
		} else if (t14291_s == 29) {
			return this.parseClass();
		} else {
			return this.fail(null);
		}
	}

	bool parseDirective() {
		RequirementToken token = this.take();
		int t14293_s = token.kind;
		if (t14293_s == 5) {
			if (this.peek != 6) {
				return this.fail("'acc_title_value'");
			}
			int t14297_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t14294_a = this.text_a;
			int t14295_o = t14297_p ~/ 67108864;
			int t14296_n = t14297_p % 67108864;
			int t14301_p = StateLexer.trim(t14294_a, t14295_o, t14296_n);
			Uint16List t14298_a = t14294_a;
			int t14299_o = t14301_p ~/ 67108864;
			int t14300_n = t14301_p % 67108864;
			this._document.accessibilityTitle = this.plain(t14298_a, t14299_o, t14300_n);
			return true;
		} else if (t14293_s == 7) {
			if (this.peek != 8) {
				return this.fail("'acc_descr_value'");
			}
			int t14305_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t14302_a = this.text_a;
			int t14303_o = t14305_p ~/ 67108864;
			int t14304_n = t14305_p % 67108864;
			int t14309_p = StateLexer.trim(t14302_a, t14303_o, t14304_n);
			Uint16List t14306_a = t14302_a;
			int t14307_o = t14309_p ~/ 67108864;
			int t14308_n = t14309_p % 67108864;
			this._document.accessibilityDescription = this.plain(t14306_a, t14307_o, t14308_n);
			return true;
		} else {
			int t14313_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t14310_a = this.text_a;
			int t14311_o = t14313_p ~/ 67108864;
			int t14312_n = t14313_p % 67108864;
			int t14317_p = StateLexer.trim(t14310_a, t14311_o, t14312_n);
			Uint16List t14314_a = t14310_a;
			int t14315_o = t14317_p ~/ 67108864;
			int t14316_n = t14317_p % 67108864;
			this._document.accessibilityDescription = this.plain(t14314_a, t14315_o, t14316_n);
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
			int t14318_s = field.kind;
			if (t14318_s == 13) {
				RequirementDefinition t14319_new = RequirementDefinition(name, kind);
				t14319_new.id = id;
				t14319_new.text = text;
				t14319_new.risk = risk;
				t14319_new.verifyMethod = verifyMethod;
				t14319_new.classes = classes[0];
				this._statements.add(t14319_new);
				return true;
			} else if (t14318_s == 3) {
				continue;
			} else if ((t14318_s == 16) || (t14318_s == 17)) {
				if ((!this.colon()) || (!this.current.isString)) {
					return this.fail("'unqString', 'qString'");
				}
				RequirementToken value = this.take();
				if (field.kind == 16) {
					if (id == null) {
						int t14323_p = value.text(this.text_a, this._text_o, this._text_n);
						Uint16List t14320_a = this.text_a;
						int t14321_o = t14323_p ~/ 67108864;
						int t14322_n = t14323_p % 67108864;
						id = id ?? this.plain(t14320_a, t14321_o, t14322_n);
					}
				} else {
					if (text == null) {
						int t14327_p = value.text(this.text_a, this._text_o, this._text_n);
						Uint16List t14324_a = this.text_a;
						int t14325_o = t14327_p ~/ 67108864;
						int t14326_n = t14327_p % 67108864;
						text = text ?? this.plain(t14324_a, t14325_o, t14326_n);
					}
				}
			} else if (t14318_s == 18) {
				if ((!this.colon()) || (this.peek != 21)) {
					return this.fail("'LOW_RISK', 'MED_RISK', 'HIGH_RISK'");
				}
				int level = this.take().value;
				risk = risk ?? level;
			} else if (t14318_s == 19) {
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
			int t14328_s = field.kind;
			if (t14328_s == 13) {
				RequirementElement t14329_new = RequirementElement(name);
				t14329_new.type = type;
				t14329_new.docRef = docRef;
				t14329_new.classes = classes[0];
				this._statements.add(t14329_new);
				return true;
			} else if (t14328_s == 3) {
				continue;
			} else if ((t14328_s == 25) || (t14328_s == 26)) {
				if ((!this.colon()) || (!this.current.isString)) {
					return this.fail("'unqString', 'qString'");
				}
				RequirementToken value = this.take();
				if (field.kind == 25) {
					if (type == null) {
						int t14333_p = value.text(this.text_a, this._text_o, this._text_n);
						Uint16List t14330_a = this.text_a;
						int t14331_o = t14333_p ~/ 67108864;
						int t14332_n = t14333_p % 67108864;
						type = type ?? this.plain(t14330_a, t14331_o, t14332_n);
					}
				} else {
					if (docRef == null) {
						int t14337_p = value.text(this.text_a, this._text_o, this._text_n);
						Uint16List t14334_a = this.text_a;
						int t14335_o = t14337_p ~/ 67108864;
						int t14336_n = t14337_p % 67108864;
						docRef = docRef ?? this.plain(t14334_a, t14335_o, t14336_n);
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
		int t14338_s = this.peek;
		if ((t14338_s == 32) || (t14338_s == 30)) {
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
		} else if (t14338_s == 14) {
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
			int t14339_p;
			while ((((((t14339_p = this.peek) == 35) || (t14339_p == 37)) || (t14339_p == 41)) || (t14339_p == 40)) || (t14339_p == 38)) {
				int t14343_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t14340_a = this.text_a;
				int t14341_o = t14343_p ~/ 67108864;
				int t14342_n = t14343_p % 67108864;
				this._scratch.addRange(t14340_a, t14341_o, t14342_n);
			}
			if (this._scratch.count == 0) {
				return this.fail("'ALPHA', 'COLON', 'BRKT', 'MINUS', 'SEMICOLON'");
			}
			int t14347_p = this._scratch.asSpan();
			Uint16List t14344_a = this._scratch._items ?? emptyU16;
			int t14345_o = t14347_p ~/ 67108864;
			int t14346_n = t14347_p % 67108864;
			this._list.add(String.fromCharCodes(t14344_a, t14345_o, t14345_o + t14346_n));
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
			int t14348_p;
			if (!((((t14348_p = this.peek) == 35) || (t14348_p == 34)) || (t14348_p == 33))) {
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
		int t14352_p = this._list.asSpan();
		List<String?> t14349_a = this._list._items ?? (const <String?>[]);
		int t14350_o = t14352_p ~/ 67108864;
		int t14351_n = t14352_p % 67108864;
		List<String?> items_a = t14349_a;
		int items_o = t14350_o + from;
		int items_n = t14351_n - from;
		List<String> list = <String>[];
		for (int t14353_i = 0; t14353_i < items_n; t14353_i++) {
			list.add(items_a[items_o + t14353_i]!);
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
		int t14357_p = this._scratch.asSpan();
		Uint16List t14354_a = this._scratch._items ?? emptyU16;
		int t14355_o = t14357_p ~/ 67108864;
		int t14356_n = t14357_p % 67108864;
		return this._ids.getItem(this._ids.getOrAddCharSpan(t14354_a, t14355_o, t14356_n));
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t14361_p = this._scratch.asSpan();
		Uint16List t14358_a = this._scratch._items ?? emptyU16;
		int t14359_o = t14361_p ~/ 67108864;
		int t14360_n = t14361_p % 67108864;
		return String.fromCharCodes(t14358_a, t14359_o, t14359_o + t14360_n);
	}

	bool everyRelationshipEndIsDefined() {
		int statements_p = this._statements.asSpan();
		List<RequirementStatement?> statements_a = this._statements._items ?? (const <RequirementStatement?>[]);
		int statements_o = statements_p ~/ 67108864;
		int statements_n = statements_p % 67108864;
		List<RequirementStatement?> t14362_a = statements_a;
		int t14363_o = statements_o;
		int t14364_n = statements_n;
		for (int t14365_i = 0; t14365_i < t14364_n; t14365_i++) {
			RequirementStatement statement = t14362_a[t14363_o + t14365_i]!;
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
		List<RequirementStatement?> t14366_a = statements_a;
		int t14367_o = statements_o;
		int t14368_n = statements_n;
		for (int t14369_i = 0; t14369_i < t14368_n; t14369_i++) {
			RequirementStatement statement = t14366_a[t14367_o + t14369_i]!;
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
		(int, int) t14370_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t14370_t.$1;
		int column = t14370_t.$2;
		(int, int) t14371_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t14371_t.$1;
		String? t14372_p = null;
		String message = (token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t14372_p = this._expected) != null) && (t14372_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41]), <String?>["End", "Error", "Eof", "Newline", "Title", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "Direction", "Rd", "StructStart", "StructStop", "StyleSeparator", "ColonSep", "Id", "Text", "Risk", "VerifyMethod", "RequirementType", "RiskLevel", "VerifyType", "Element", "Relationship", "Type", "DocRef", "Style", "ClassDef", "Class", "EndArrowL", "EndArrowR", "Line", "QString", "UnqString", "Alpha", "Comma", "Colon", "Semicolon", "Percent", "Minus", "Brkt"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t14374_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t14374_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
