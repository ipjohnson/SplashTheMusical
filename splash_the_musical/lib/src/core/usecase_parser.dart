// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<UsecaseToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late UsecaseDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _expected = null;
	int _errorAt = 0;
	int _elements = 0;
	PooledStringTable _ids = PooledStringTable();
	PooledList<UsecaseStatement> _statements = PooledList<UsecaseStatement>();
	PooledList<UsecaseStatement> _children = PooledList<UsecaseStatement>();
	PooledList<UsecaseNode> _actors = PooledList<UsecaseNode>();
	PooledList<UsecaseProperty> _properties = PooledList<UsecaseProperty>();
	PooledList<String> _names = PooledList<String>();
	PooledChars _scratch = PooledChars();

	UsecaseParser.ofCharSpanUsecaseTokenSpanDiagramParseContextUsecaseDocument(Uint16List text_a, int text_o, int text_n, List<UsecaseToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, UsecaseDocument document) {
		int t16849_o = text_o;
		int t16850_n = text_n;
		this.text_a = text_a;
		this._text_o = t16849_o;
		this._text_n = t16850_n;
		int t16851_o = tokens_o;
		int t16852_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t16851_o;
		this._tokens_n = t16852_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	UsecaseParser();

	UsecaseParser._copy(UsecaseParser other) {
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
		this._elements = other._elements;
		this._ids = other._ids.copy();
		this._statements = other._statements.copy();
		this._children = other._children.copy();
		this._actors = other._actors.copy();
		this._properties = other._properties.copy();
		this._names = other._names.copy();
		this._scratch = other._scratch.copy();
	}

	UsecaseParser copy() {
		return UsecaseParser._copy(this);
	}

	static UsecaseDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<UsecaseToken> tokens = PooledList<UsecaseToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t16857_p = text.asSpan();
			Uint16List t16854_a = text._items ?? emptyU16;
			int t16855_o = t16857_p ~/ 67108864;
			int t16856_n = t16857_p % 67108864;
			int unmatched = UsecaseLexer.lex(t16854_a, t16855_o, t16856_n, tokens);
			if (unmatched >= 0) {
				int t16861_p = text.asSpan();
				Uint16List t16858_a = text._items ?? emptyU16;
				int t16859_o = t16861_p ~/ 67108864;
				int t16860_n = t16861_p % 67108864;
				(int, int) t16862_t = TextPosition.of(t16858_a, t16859_o, t16860_n, unmatched);
				int line = t16862_t.$1;
				int column = t16862_t.$2;
				context.addErrorStringIntIntInt("Error lexing usecase diagram: unexpected character: ->${String.fromCharCode(text.getItem(unmatched))}<- at offset: ${unmatched}", (line + UsecaseParser.bodyLine(source_a, source_o, source_n, context)) - 1, column, 1);
				return null;
			}
			UsecaseDocument document = UsecaseDocument();
			int t16866_p = text.asSpan();
			Uint16List t16863_a = text._items ?? emptyU16;
			int t16864_o = t16866_p ~/ 67108864;
			int t16865_n = t16866_p % 67108864;
			int t16870_p = tokens.asSpan();
			List<UsecaseToken?> t16867_a = tokens._items ?? (const <UsecaseToken?>[]);
			int t16868_o = t16870_p ~/ 67108864;
			int t16869_n = t16870_p % 67108864;
			UsecaseParser parser = UsecaseParser.ofCharSpanUsecaseTokenSpanDiagramParseContextUsecaseDocument(t16863_a, t16864_o, t16865_n, t16867_a, t16868_o, t16869_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				List<UsecaseStatement> t16872_l = document.statements;
				int t16876_p = parser._statements.asSpan();
				List<UsecaseStatement?> t16873_a = parser._statements._items ?? (const <UsecaseStatement?>[]);
				int t16874_o = t16876_p ~/ 67108864;
				int t16875_n = t16876_p % 67108864;
				for (int t16877_i = 0; t16877_i < t16875_n; t16877_i++) {
					t16872_l.add(t16873_a[t16874_o + t16877_i]!);
				}
			} finally {
				parser.dispose();
			}
			String? problem = null;
			if ((problem = UsecaseModelBuilder.check(document)) != null) {
				context.addErrorStringIntInt(problem!, UsecaseParser.bodyLine(source_a, source_o, source_n, context), 1);
				return null;
			}
			return document;
		} finally {
			text.dispose();
			tokens.dispose();
		}
	}

	static int bodyLine(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		return TextPosition.of(source_a, source_o, source_n, context.bodyStart).$1;
	}

	void dispose() {
		this._ids.dispose();
		this._statements.dispose();
		this._children.dispose();
		this._actors.dispose();
		this._properties.dispose();
		this._names.dispose();
		this._scratch.dispose();
	}

	UsecaseToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	UsecaseToken ahead(int ahead) {
		return this.tokens_a[this._tokens_o + math.min(this._at + ahead, this._tokens_n - 1)]!;
	}

	UsecaseToken take() {
		UsecaseToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool expect(int kind, String name, List<UsecaseToken?> token) {
		token[0] = this.current;
		if (this.peek != kind) {
			return this.fail(name);
		}
		this.take();
		return true;
	}

	bool lineEnd() {
		if (this.peek == 1) {
			this.take();
			return true;
		}
		return (this.peek == 0) || this.fail("NEWLINE or EOF");
	}

	bool parseStart() {
		if ((!this.expect(9, "USECASE", List<UsecaseToken?>.filled(1, null))) || (!this.lineEnd())) {
			return false;
		}
		while (UsecaseParser.startsLine(this.peek)) {
			if (!this.parseLine()) {
				return false;
			}
			this.statement();
		}
		return (this.peek == 0) || this.fail("EOF");
	}

	void statement() {
		this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
		this._guard.statement(this._cursor);
	}

	static bool startsLine(int kind) {
		return (((((((((((((((kind == 1) || (kind == 4)) || (kind == 6)) || (kind == 7)) || (kind == 5)) || (kind == 13)) || (kind == 10)) || (kind == 11)) || (kind == 19)) || (kind == 8)) || (kind == 22)) || (kind == 23)) || (kind == 24)) || (kind == 53)) || (kind == 51)) || (kind == 2);
	}

	static bool startsRelationTail(int kind) {
		return (((((((((kind == 53) || (kind == 30)) || (kind == 29)) || (kind == 33)) || (kind == 34)) || (kind == 39)) || (kind == 35)) || (kind == 36)) || (kind == 37)) || (kind == 38);
	}

	static bool isName(int kind) {
		return ((kind == 53) || (kind == 51)) || (kind == 2);
	}

	bool parseLine() {
		int t16879_s = this.peek;
		if (t16879_s == 1) {
			this.take();
			return true;
		} else if (t16879_s == 4) {
			this.take();
			return this.lineEnd();
		} else {
			return this.parseStatement();
		}
	}

	bool parseStatement() {
		int t16880_s = this.peek;
		if (t16880_s == 6) {
			{
				int line_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List line_a = this.text_a;
				int line_o = line_p ~/ 67108864;
				int line_n = line_p % 67108864;
				int t16881_s = SpanIndexOf.indexOfCharSpanChar(line_a, line_o, line_n, 58) + 1;
				int t16885_p = UsecaseParser.trim(line_a, line_o + t16881_s, line_n - t16881_s);
				Uint16List t16882_a = line_a;
				int t16883_o = t16885_p ~/ 67108864;
				int t16884_n = t16885_p % 67108864;
				this._document.accessibilityTitle = this.plain(t16882_a, t16883_o, t16884_n);
				return this.lineEnd();
			}
		} else if (t16880_s == 7) {
			{
				int line_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List line_a = this.text_a;
				int line_o = line_p ~/ 67108864;
				int line_n = line_p % 67108864;
				int t16886_s = SpanIndexOf.indexOfCharSpanChar(line_a, line_o, line_n, 58) + 1;
				int t16890_p = UsecaseParser.trim(line_a, line_o + t16886_s, line_n - t16886_s);
				Uint16List t16887_a = line_a;
				int t16888_o = t16890_p ~/ 67108864;
				int t16889_n = t16890_p % 67108864;
				this._document.accessibilityDescription = this.plain(t16887_a, t16888_o, t16889_n);
				return this.lineEnd();
			}
		} else if (t16880_s == 5) {
			{
				int block_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List block_a = this.text_a;
				int block_o = block_p ~/ 67108864;
				int block_n = block_p % 67108864;
				int t16891_s = SpanIndexOf.indexOfCharSpanChar(block_a, block_o, block_n, 123) + 1;
				int t16892_s = CharSpan.lastIndexOfCharSpanChar(block_a, block_o, block_n, 125);
				int t16896_p = UsecaseParser.trim(block_a, block_o + t16891_s, t16892_s - t16891_s);
				Uint16List t16893_a = block_a;
				int t16894_o = t16896_p ~/ 67108864;
				int t16895_n = t16896_p % 67108864;
				this._document.accessibilityDescription = this.plain(t16893_a, t16894_o, t16895_n);
				return this.lineEnd();
			}
		} else if (t16880_s == 13) {
			return this.parseDirection();
		} else if (t16880_s == 10) {
			return this.parseActorStatement();
		} else if (t16880_s == 11) {
			return this.parseBoundary();
		} else if (t16880_s == 19) {
			return this.parseNote();
		} else if (t16880_s == 8) {
			return this.parseJson();
		} else if (t16880_s == 22) {
			return this.parseClassDef();
		} else if (t16880_s == 23) {
			return this.parseClass();
		} else if (t16880_s == 24) {
			return this.parseStyle();
		} else if ((((t16880_s == 53) || (t16880_s == 51)) || (t16880_s == 2)) && (this.ahead(1).kind == 40)) {
			return this.parseMetadataStatement();
		} else if ((t16880_s == 53) && UsecaseParser.isPlantUmlKeyword(this.text_a, this.current.text(this.text_a, this._text_o, this._text_n) ~/ 67108864, this.current.text(this.text_a, this._text_o, this._text_n) % 67108864)) {
			return this.fail("a statement");
		} else if (((t16880_s == 53) || (t16880_s == 51)) || (t16880_s == 2)) {
			return this.parseEntityStatement();
		} else {
			return this.fail("a statement");
		}
	}

	static bool isPlantUmlKeyword(Uint16List word_a, int word_o, int word_n) {
		return (((CharSpan.sequenceEqualIgnoreCase(word_a, word_o, word_n, chars("allowmixing"), 0, 11) || CharSpan.sequenceEqualIgnoreCase(word_a, word_o, word_n, chars("newpage"), 0, 7)) || CharSpan.sequenceEqualIgnoreCase(word_a, word_o, word_n, chars("package"), 0, 7)) || CharSpan.sequenceEqualIgnoreCase(word_a, word_o, word_n, chars("rectangle"), 0, 9)) || CharSpan.sequenceEqualIgnoreCase(word_a, word_o, word_n, chars("skinparam"), 0, 9);
	}

	bool parseDirection() {
		this.take();
		int direction;
		int t16897_s = this.peek;
		if (t16897_s == 14) {
			direction = 0;
		} else if (t16897_s == 15) {
			direction = 1;
		} else if (t16897_s == 16) {
			direction = 2;
		} else if (t16897_s == 17) {
			direction = 3;
		} else if (t16897_s == 18) {
			direction = 4;
		} else {
			return this.fail("TD, TB, BT, LR or RL");
		}
		this.take();
		UsecaseDirectionStatement t16898_new = UsecaseDirectionStatement();
		t16898_new.direction = direction;
		this._statements.add(t16898_new);
		return this.lineEnd();
	}

	bool parseActorStatement() {
		this.take();
		this._actors.truncate(0);
		if (!this.parseActorItem()) {
			return false;
		}
		List<UsecaseRelation?> relation = List<UsecaseRelation?>.filled(1, null);
		relation[0] = null;
		if (this.peek == 48) {
			while (this.peek == 48) {
				this.take();
				if (!this.parseActorItem()) {
					return false;
				}
			}
		} else if (UsecaseParser.startsRelationTail(this.peek) && (!this.parseRelationTail(relation))) {
			return false;
		}
		UsecaseActorStatement statement = UsecaseActorStatement();
		statement.relation = relation[0];
		List<UsecaseNode> t16899_l = statement.actors;
		int t16903_p = this._actors.asSpan();
		List<UsecaseNode?> t16900_a = this._actors._items ?? (const <UsecaseNode?>[]);
		int t16901_o = t16903_p ~/ 67108864;
		int t16902_n = t16903_p % 67108864;
		for (int t16904_i = 0; t16904_i < t16902_n; t16904_i++) {
			t16899_l.add(t16900_a[t16901_o + t16904_i]!);
		}
		this._statements.add(statement);
		return this.lineEnd();
	}

	bool parseActorItem() {
		UsecaseNode node = UsecaseNode();
		this.count();
		if (this.peek == 53) {
			node.id = this.idUsecaseToken(this.take());
			if (this.peek == 46) {
				this.take();
				List<UsecaseText?> label = List<UsecaseText?>.filled(1, null);
				if ((!this.parseLabel(label)) || (!this.expect(47, "RPAREN", List<UsecaseToken?>.filled(1, null)))) {
					return false;
				}
				node.label = label[0]!;
			}
		} else {
			int t16905_p;
			if (((t16905_p = this.peek) == 51) || (t16905_p == 2)) {
				node.label = this.stringText(this.take());
			} else {
				return this.fail("IDENTIFIER, PLAIN_STRING or MARKDOWN_STRING");
			}
		}
		if (!this.parseSuffixes(node, true)) {
			return false;
		}
		this._actors.add(node);
		return true;
	}

	bool parseEntityName(List<UsecaseNode?> node, bool boundary) {
		node[0] = UsecaseNode();
		this.count();
		if (this.peek == 53) {
			node[0]!.id = this.idUsecaseToken(this.take());
			int t16906_p;
			if (((t16906_p = this.peek) == 46) || (t16906_p == 44)) {
				bool square = this.take().kind == 44;
				List<UsecaseText?> label = List<UsecaseText?>.filled(1, null);
				if ((!this.parseLabel(label)) || (!this.expect(square ? 45 : 47, square ? "RBRACKET" : "RPAREN", List<UsecaseToken?>.filled(1, null)))) {
					return false;
				}
				node[0]!.label = label[0]!;
				node[0]!.square = square;
			}
		} else {
			int t16907_p;
			if (((t16907_p = this.peek) == 51) || (t16907_p == 2)) {
				node[0]!.label = this.stringText(this.take());
			} else {
				return this.fail("IDENTIFIER, PLAIN_STRING or MARKDOWN_STRING");
			}
		}
		return boundary || this.parseSuffixes(node[0]!, true);
	}

	bool parseSuffixes(UsecaseNode node, bool stereotype) {
		if (this.peek == 40) {
			if (!this.parseMetadata()) {
				return false;
			}
			node.metadata = this._properties.toList();
		}
		if (stereotype && (this.peek == 31)) {
			this.take();
			List<UsecaseToken?> text = List<UsecaseToken?>.filled(1, null);
			if ((!this.expect(65, "STEREOTYPE_TEXT", text)) || (!this.expect(64, "STEREOTYPE_END", List<UsecaseToken?>.filled(1, null)))) {
				return false;
			}
			int t16911_p = text[0]!.text(this.text_a, this._text_o, this._text_n);
			Uint16List t16908_a = this.text_a;
			int t16909_o = t16911_p ~/ 67108864;
			int t16910_n = t16911_p % 67108864;
			int t16915_p = UsecaseParser.trim(t16908_a, t16909_o, t16910_n);
			Uint16List t16912_a = t16908_a;
			int t16913_o = t16915_p ~/ 67108864;
			int t16914_n = t16915_p % 67108864;
			node.stereotype = this.plain(t16912_a, t16913_o, t16914_n);
		}
		return (this.peek != 32) || this.parseClassSuffix(node.classes);
	}

	bool parseClassSuffix(List<String> classes) {
		this.take();
		this._names.truncate(0);
		List<UsecaseToken?> first = List<UsecaseToken?>.filled(1, null);
		if (!this.expect(53, "IDENTIFIER", first)) {
			return false;
		}
		this._names.add(this.idUsecaseToken(first[0]!));
		while (this.peek == 48) {
			this.take();
			List<UsecaseToken?> next = List<UsecaseToken?>.filled(1, null);
			if (!this.expect(53, "IDENTIFIER", next)) {
				return false;
			}
			this._names.add(this.idUsecaseToken(next[0]!));
		}
		int t16919_p = this._names.asSpan();
		List<String?> t16916_a = this._names._items ?? (const <String?>[]);
		int t16917_o = t16919_p ~/ 67108864;
		int t16918_n = t16919_p % 67108864;
		for (int t16920_i = 0; t16920_i < t16918_n; t16920_i++) {
			classes.add(t16916_a[t16917_o + t16920_i]!);
		}
		return true;
	}

	bool parseLabel(List<UsecaseText?> label) {
		label[0] = null;
		int t16921_p;
		if (((t16921_p = this.peek) == 51) || (t16921_p == 2)) {
			label[0] = this.stringText(this.take());
			return true;
		}
		if (!this.current.isLabelText) {
			return this.fail("PLAIN_STRING, MARKDOWN_STRING or LABEL_TEXT");
		}
		int start = this.current.start;
		int end = start;
		while (this.current.isLabelText) {
			end = this.take().end;
		}
		label[0] = UsecaseText(this.plain(this.text_a, this._text_o + start, end - start), false);
		return true;
	}

	UsecaseText stringText(UsecaseToken token) {
		int text_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List text_a = this.text_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		return (token.kind == 2) ? (UsecaseText(this.plain(text_a, text_o + 2, (text_n - 2) - 2), true)) : (UsecaseText(this.plain(text_a, text_o + 1, (text_n - 1) - 1), false));
	}

	bool parseEntityStatement() {
		List<UsecaseNode?> node = List<UsecaseNode?>.filled(1, null);
		if (!this.parseEntityName(node, false)) {
			return false;
		}
		List<UsecaseRelation?> relation = List<UsecaseRelation?>.filled(1, null);
		relation[0] = null;
		if (UsecaseParser.startsRelationTail(this.peek) && (!this.parseRelationTail(relation))) {
			return false;
		}
		UsecaseNodeStatement t16922_new = UsecaseNodeStatement();
		t16922_new.node = node[0]!;
		t16922_new.relation = relation[0];
		this._statements.add(t16922_new);
		return this.lineEnd();
	}

	bool parseRelationTail(List<UsecaseRelation?> relation) {
		relation[0] = null;
		String? id = null;
		if ((this.peek == 53) && (this.ahead(1).kind == 41)) {
			id = this.idUsecaseToken(this.take());
			this.take();
		}
		int type = 0;
		int arrow = 0;
		List<UsecaseText?> label = List<UsecaseText?>.filled(1, null);
		label[0] = null;
		int length = 1;
		List<UsecaseToken?> token = List<UsecaseToken?>.filled(1, null);
		token[0] = this.current;
		int t16923_s = this.peek;
		if (t16923_s == 30) {
			this.take();
			if (!this.expect(49, "COLON", List<UsecaseToken?>.filled(1, null))) {
				return false;
			}
			int t16924_p;
			if ((!((t16924_p = this.peek) == 25)) && (!(t16924_p == 26))) {
				return this.fail("INCLUDE or EXTEND");
			}
			type = (this.take().kind == 25) ? 1 : 2;
		} else if (t16923_s == 29) {
			this.take();
			type = 3;
		} else if (t16923_s == 33) {
			length = this.minlen(this.take());
		} else if (t16923_s == 34) {
			this.take();
			arrow = 1;
			int t16928_p = token[0]!.text(this.text_a, this._text_o, this._text_n);
			Uint16List t16925_a = this.text_a;
			int t16926_o = t16928_p ~/ 67108864;
			int t16927_n = t16928_p % 67108864;
			if (CharSpan.isText(t16925_a, t16926_o, t16927_n, "<--") && this.hasLabeledRight(39, 39, 39, 39)) {
				if ((!this.parseLabel(label)) || (!this.expect(39, "MARKERLESS_SOLID", token))) {
					return false;
				}
			}
			length = this.minlen(token[0]!);
		} else if (t16923_s == 39) {
			this.take();
			arrow = 2;
			int t16932_p = token[0]!.text(this.text_a, this._text_o, this._text_n);
			Uint16List t16929_a = this.text_a;
			int t16930_o = t16932_p ~/ 67108864;
			int t16931_n = t16932_p % 67108864;
			if (CharSpan.isText(t16929_a, t16930_o, t16931_n, "--") && this.hasLabeledRight(33, 39, 35, 37)) {
				if (!this.parseLabel(label)) {
					return false;
				}
				int t16933_p;
				if ((((!((t16933_p = this.peek) == 33)) && (!(t16933_p == 39))) && (!(t16933_p == 35))) && (!(t16933_p == 37))) {
					return this.fail("FORWARD_SOLID, MARKERLESS_SOLID, FORWARD_CIRCLE or FORWARD_CROSS");
				}
				token[0] = this.take();
				int t16934_s;
				arrow = ((t16934_s = token[0]!.kind) == 33) ? 0 : ((t16934_s == 35) ? 3 : ((t16934_s == 37) ? 4 : 2));
			}
			int t16935_p;
			length = (((t16935_p = arrow) == 0) || (t16935_p == 2)) ? this.minlen(token[0]!) : 1;
		} else if (t16923_s == 35) {
			this.take();
			arrow = 3;
		} else if (t16923_s == 37) {
			this.take();
			arrow = 4;
		} else if ((t16923_s == 36) || (t16923_s == 38)) {
			arrow = (this.take().kind == 36) ? 5 : 6;
			if (this.hasLabeledRight(39, 39, 39, 39) && ((!this.parseLabel(label)) || (!this.expect(39, "MARKERLESS_SOLID", List<UsecaseToken?>.filled(1, null))))) {
				return false;
			}
		} else {
			return this.fail("an arrow");
		}
		List<UsecaseNode?> target = List<UsecaseNode?>.filled(1, null);
		if (!this.parseEntityName(target, false)) {
			return false;
		}
		UsecaseRelation t16936_new = UsecaseRelation();
		t16936_new.id = id;
		t16936_new.type = type;
		t16936_new.arrow = arrow;
		t16936_new.label = label[0];
		t16936_new.length = length;
		t16936_new.target = target[0]!;
		relation[0] = t16936_new;
		return true;
	}

	bool hasLabeledRight(int first, int second, int third, int fourth) {
		if (!this.current.isLabel) {
			return false;
		}
		for (int ahead = 1; ; ahead++) {
			UsecaseToken token = this.ahead(ahead);
			if ((((token.kind == first) || (token.kind == second)) || (token.kind == third)) || (token.kind == fourth)) {
				return true;
			}
			if (!token.isLabel) {
				return false;
			}
		}
	}

	int minlen(UsecaseToken token) {
		int t16940_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t16937_a = this.text_a;
		int t16938_o = t16940_p ~/ 67108864;
		int t16939_n = t16940_p % 67108864;
		return math.max(1, CharSpan.countCharSpanChar(t16937_a, t16938_o, t16939_n, 45) - 1);
	}

	bool parseMetadata() {
		this.take();
		this.skipLines();
		this._properties.truncate(0);
		int t16941_p;
		if (((t16941_p = this.peek) == 53) || (t16941_p == 51)) {
			if (!this.parseProperty()) {
				return false;
			}
			while (this.startsSeparator()) {
				if (this.take().kind == 48) {
					this.skipLines();
				} else {
					this.skipLines();
					if (this.peek == 48) {
						this.take();
					}
					this.skipLines();
				}
				if (!this.parseProperty()) {
					return false;
				}
			}
			if (this.peek == 48) {
				this.take();
			}
			this.skipLines();
		}
		return this.expect(43, "RBRACE", List<UsecaseToken?>.filled(1, null));
	}

	void skipLines() {
		while (this.peek == 1) {
			this.take();
		}
	}

	bool startsSeparator() {
		int first = this.peek;
		int second = this.ahead(1).kind;
		int third = this.ahead(2).kind;
		bool startsProperty = (second == 53) || (second == 51);
		return (first == 48) ? (startsProperty || ((second == 1) && (((third == 1) || (third == 53)) || (third == 51)))) : ((first == 1) ? ((startsProperty || (second == 48)) || ((second == 1) && ((((third == 1) || (third == 48)) || (third == 53)) || (third == 51)))) : false);
	}

	bool parseProperty() {
		String key;
		if (this.peek == 53) {
			key = this.idUsecaseToken(this.take());
		} else if (this.peek == 51) {
			int t16945_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t16942_a = this.text_a;
			int t16943_o = t16945_p ~/ 67108864;
			int t16944_n = t16945_p % 67108864;
			key = this.plain(t16942_a, t16943_o + 1, (t16944_n - 1) - 1);
		} else {
			return this.fail("IDENTIFIER or PLAIN_STRING");
		}
		if (!this.expect(49, "COLON", List<UsecaseToken?>.filled(1, null))) {
			return false;
		}
		int t16946_s;
		UsecaseProperty? t16951_c;
		if ((t16946_s = this.peek) == 53) {
			t16951_c = UsecaseProperty.ofStringString(key, this.idUsecaseToken(this.current));
		} else if (t16946_s == 51) {
			int t16950_p = this.current.text(this.text_a, this._text_o, this._text_n);
			Uint16List t16947_a = this.text_a;
			int t16948_o = t16950_p ~/ 67108864;
			int t16949_n = t16950_p % 67108864;
			t16951_c = UsecaseProperty.ofStringString(key, this.plain(t16947_a, t16948_o + 1, (t16949_n - 1) - 1));
		} else if (t16946_s == 27) {
			t16951_c = UsecaseProperty.ofStringBool(key, true);
		} else if (t16946_s == 28) {
			t16951_c = UsecaseProperty.ofStringBool(key, false);
		} else {
			t16951_c = null;
		}
		UsecaseProperty? value = t16951_c;
		if (value == null) {
			return this.fail("IDENTIFIER, PLAIN_STRING, TRUE or FALSE");
		}
		this.take();
		this._properties.add(value!);
		return true;
	}

	bool parseBoundary() {
		this.take();
		List<UsecaseNode?> boundary = List<UsecaseNode?>.filled(1, null);
		if (((!this.parseEntityName(boundary, true)) || (!this.parseSuffixes(boundary[0]!, false))) || (!this.lineEnd())) {
			return false;
		}
		this._children.truncate(0);
		while (true) {
			if (this.peek == 1) {
				this.take();
			} else if (this.peek == 4) {
				this.take();
				if (!this.lineEnd()) {
					return false;
				}
			} else if (this.peek == 10) {
				this.take();
				this._actors.truncate(0);
				if (!this.parseActorItem()) {
					return false;
				}
				while (this.peek == 48) {
					this.take();
					if (!this.parseActorItem()) {
						return false;
					}
				}
				UsecaseActorStatement actors = UsecaseActorStatement();
				List<UsecaseNode> t16952_l = actors.actors;
				int t16956_p = this._actors.asSpan();
				List<UsecaseNode?> t16953_a = this._actors._items ?? (const <UsecaseNode?>[]);
				int t16954_o = t16956_p ~/ 67108864;
				int t16955_n = t16956_p % 67108864;
				for (int t16957_i = 0; t16957_i < t16955_n; t16957_i++) {
					t16952_l.add(t16953_a[t16954_o + t16957_i]!);
				}
				this._children.add(actors);
				if (!this.lineEnd()) {
					return false;
				}
			} else if (UsecaseParser.isName(this.peek)) {
				List<UsecaseNode?> node = List<UsecaseNode?>.filled(1, null);
				if (!this.parseEntityName(node, false)) {
					return false;
				}
				UsecaseNodeStatement t16958_new = UsecaseNodeStatement();
				t16958_new.node = node[0]!;
				this._children.add(t16958_new);
				if (!this.lineEnd()) {
					return false;
				}
			} else {
				break;
			}
			this.statement();
		}
		if (!this.expect(12, "END", List<UsecaseToken?>.filled(1, null))) {
			return false;
		}
		UsecaseBoundaryStatement statement = UsecaseBoundaryStatement();
		statement.boundary = boundary[0]!;
		List<UsecaseStatement> t16959_l = statement.children;
		int t16963_p = this._children.asSpan();
		List<UsecaseStatement?> t16960_a = this._children._items ?? (const <UsecaseStatement?>[]);
		int t16961_o = t16963_p ~/ 67108864;
		int t16962_n = t16963_p % 67108864;
		for (int t16964_i = 0; t16964_i < t16962_n; t16964_i++) {
			t16959_l.add(t16960_a[t16961_o + t16964_i]!);
		}
		this._statements.add(statement);
		return this.lineEnd();
	}

	bool parseMetadataStatement() {
		UsecaseToken target = this.take();
		UsecaseMetadataStatement statement = UsecaseMetadataStatement();
		if (target.kind == 53) {
			statement.id = this.idUsecaseToken(target);
		} else {
			statement.name = this.stringText(target);
		}
		if (!this.parseMetadata()) {
			return false;
		}
		List<UsecaseProperty> t16965_l = statement.properties;
		int t16969_p = this._properties.asSpan();
		List<UsecaseProperty?> t16966_a = this._properties._items ?? (const <UsecaseProperty?>[]);
		int t16967_o = t16969_p ~/ 67108864;
		int t16968_n = t16969_p % 67108864;
		for (int t16970_i = 0; t16970_i < t16968_n; t16970_i++) {
			t16965_l.add(t16966_a[t16967_o + t16970_i]!);
		}
		this._statements.add(statement);
		return this.lineEnd();
	}

	bool parseNote() {
		this.take();
		List<UsecaseToken?> target = List<UsecaseToken?>.filled(1, null);
		List<UsecaseText?> label = List<UsecaseText?>.filled(1, null);
		if (((!this.expect(20, "FOR", List<UsecaseToken?>.filled(1, null))) || (!this.expect(53, "IDENTIFIER", target))) || (!this.parseLabel(label))) {
			return false;
		}
		UsecaseNoteStatement t16971_new = UsecaseNoteStatement();
		t16971_new.target = this.idUsecaseToken(target[0]!);
		t16971_new.text = label[0]!;
		this._statements.add(t16971_new);
		return this.lineEnd();
	}

	bool parseJson() {
		int start_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List start_a = this.text_a;
		int start_o = start_p ~/ 67108864;
		int start_n = start_p % 67108864;
		int idStart = 4;
		int t16972_p;
		while (((t16972_p = start_a[start_o + idStart]) == 32) || (t16972_p == 9)) {
			idStart++;
		}
		int idEnd = idStart;
		while (UsecaseLexer.isWordChar(start_a[start_o + idEnd])) {
			idEnd++;
		}
		List<UsecaseToken?> literal = List<UsecaseToken?>.filled(1, null);
		if (!this.expect(62, "JSON_OBJECT_LITERAL", literal)) {
			return false;
		}
		int json_p = literal[0]!.text(this.text_a, this._text_o, this._text_n);
		Uint16List json_a = this.text_a;
		int json_o = json_p ~/ 67108864;
		int json_n = json_p % 67108864;
		String? problem = null;
		if ((problem = UsecaseJson.check(json_a, json_o, json_n, this._guard)) != null) {
			this._errorAt = this._at - 1;
			this._expected = problem!;
			return false;
		}
		UsecaseJsonStatement statement = UsecaseJsonStatement();
		statement.id = this.idCharSpan(start_a, start_o + idStart, idEnd - idStart);
		statement.json = this.plain(json_a, json_o, json_n);
		this.count();
		if ((this.peek == 32) && (!this.parseClassSuffix(statement.classes))) {
			return false;
		}
		this._statements.add(statement);
		return this.lineEnd();
	}

	bool parseClassDef() {
		this.take();
		UsecaseClassDefStatement statement = UsecaseClassDefStatement();
		if ((!this.parseIdList(statement.names)) || (!this.parseStyles(statement.styles))) {
			return false;
		}
		this._statements.add(statement);
		return this.lineEnd();
	}

	bool parseClass() {
		this.take();
		UsecaseClassStatement statement = UsecaseClassStatement();
		if ((!this.parseIdList(statement.targets)) || (!this.parseIdList(statement.classes))) {
			return false;
		}
		this._statements.add(statement);
		return this.lineEnd();
	}

	bool parseIdList(List<String> ids) {
		this._names.truncate(0);
		List<UsecaseToken?> first = List<UsecaseToken?>.filled(1, null);
		if (!this.expect(53, "IDENTIFIER", first)) {
			return false;
		}
		this._names.add(this.idUsecaseToken(first[0]!));
		while (this.peek == 48) {
			this.take();
			List<UsecaseToken?> next = List<UsecaseToken?>.filled(1, null);
			if (!this.expect(53, "IDENTIFIER", next)) {
				return false;
			}
			this._names.add(this.idUsecaseToken(next[0]!));
		}
		int t16977_p = this._names.asSpan();
		List<String?> t16974_a = this._names._items ?? (const <String?>[]);
		int t16975_o = t16977_p ~/ 67108864;
		int t16976_n = t16977_p % 67108864;
		for (int t16978_i = 0; t16978_i < t16976_n; t16978_i++) {
			ids.add(t16974_a[t16975_o + t16978_i]!);
		}
		return true;
	}

	bool parseStyle() {
		this.take();
		List<UsecaseToken?> target = List<UsecaseToken?>.filled(1, null);
		if (!this.expect(53, "IDENTIFIER", target)) {
			return false;
		}
		UsecaseStyleStatement statement = UsecaseStyleStatement();
		statement.target = this.idUsecaseToken(target[0]!);
		if (!this.parseStyles(statement.styles)) {
			return false;
		}
		this._statements.add(statement);
		return this.lineEnd();
	}

	bool parseStyles(List<String> styles) {
		this._names.truncate(0);
		do {
			if (this._names.count > 0) {
				this.take();
			}
			int start = this.current.start;
			if (this.current.isWord || (this.peek == 52)) {
				this.take();
			} else if (this.peek == 39) {
				this.take();
				if (!this.current.isWord) {
					return this.fail("Word");
				}
				this.take();
			} else {
				return this.fail("Word, CSS_IDENTIFIER or MARKERLESS_SOLID");
			}
			if (!this.expect(49, "COLON", List<UsecaseToken?>.filled(1, null))) {
				return false;
			}
			if (!UsecaseParser.isStyleComponent(this.current)) {
				return this.fail("a style value");
			}
			int end = start;
			while (UsecaseParser.isStyleComponent(this.current)) {
				end = this.take().end;
			}
			this._names.add(this.styleText(this.text_a, this._text_o + start, end - start));
		} while (this.peek == 48);
		int t16982_p = this._names.asSpan();
		List<String?> t16979_a = this._names._items ?? (const <String?>[]);
		int t16980_o = t16982_p ~/ 67108864;
		int t16981_n = t16982_p % 67108864;
		for (int t16983_i = 0; t16983_i < t16981_n; t16983_i++) {
			styles.add(t16979_a[t16980_o + t16983_i]!);
		}
		return true;
	}

	static bool isStyleComponent(UsecaseToken token) {
		int t16984_p = 0;
		return token.isWord || (((((((((((((((((((t16984_p = token.kind) == 51) || (t16984_p == 54)) || (t16984_p == 50)) || (t16984_p == 52)) || (t16984_p == 55)) || (t16984_p == 56)) || (t16984_p == 57)) || (t16984_p == 58)) || (t16984_p == 59)) || (t16984_p == 49)) || (t16984_p == 46)) || (t16984_p == 47)) || (t16984_p == 44)) || (t16984_p == 45)) || (t16984_p == 42)) || (t16984_p == 43)) || (t16984_p == 41)) || (t16984_p == 39));
	}

	String styleText(Uint16List text_a, int text_o, int text_n) {
		if (CharSpan.indexOf(text_a, text_o, text_n, chars("\\,"), 0, 2) < 0) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		int at;
		while ((at = CharSpan.indexOf(text_a, text_o, text_n, chars("\\,"), 0, 2)) >= 0) {
			this._scratch.addRange(text_a, text_o, at);
			this._scratch.add(44);
			int t16985_o = text_o + (at + 2);
			int t16986_n = text_n - (at + 2);
			text_a = text_a;
			text_o = t16985_o;
			text_n = t16986_n;
		}
		this._scratch.addRange(text_a, text_o, text_n);
		int t16990_p = this._scratch.asSpan();
		Uint16List t16987_a = this._scratch._items ?? emptyU16;
		int t16988_o = t16990_p ~/ 67108864;
		int t16989_n = t16990_p % 67108864;
		return String.fromCharCodes(t16987_a, t16988_o, t16988_o + t16989_n);
	}

	String idUsecaseToken(UsecaseToken token) {
		int t16994_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t16991_a = this.text_a;
		int t16992_o = t16994_p ~/ 67108864;
		int t16993_n = t16994_p % 67108864;
		return this.idCharSpan(t16991_a, t16992_o, t16993_n);
	}

	String idCharSpan(Uint16List id_a, int id_o, int id_n) {
		return this._ids.getItem(this._ids.getOrAddCharSpan(id_a, id_o, id_n));
	}

	void count() {
		this._elements++;
		this._guard.elements(this._elements, this._cursor);
	}

	static int trim(Uint16List text_a, int text_o, int text_n) {
		int start = 0;
		int end = text_n;
		while ((start < end) && PreambleParser.isSpace(text_a[text_o + start])) {
			start++;
		}
		while ((end > start) && PreambleParser.isSpace(text_a[text_o + (end - 1)])) {
			end--;
		}
		return (text_o + start) * 67108864 + (end - start);
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t16998_p = this._scratch.asSpan();
		Uint16List t16995_a = this._scratch._items ?? emptyU16;
		int t16996_o = t16998_p ~/ 67108864;
		int t16997_n = t16998_p % 67108864;
		return String.fromCharCodes(t16995_a, t16996_o, t16996_o + t16997_n);
	}

	bool fail(String expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected;
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		UsecaseToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t16999_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t16999_t.$1;
		int column = t16999_t.$2;
		String t17004_c;
		if (token.kind == 0) {
			t17004_c = "EOF";
		} else {
			int t17003_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t17000_a = this.text_a;
			int t17001_o = t17003_p ~/ 67108864;
			int t17002_n = t17003_p % 67108864;
			t17004_c = String.fromCharCodes(t17000_a, t17001_o, t17001_o + t17002_n);
		}
		String found = t17004_c;
		context.addErrorStringIntIntInt("Error parsing usecase diagram: Expecting ${this._expected ?? ""} but found '${found}'", (line + UsecaseParser.bodyLine(source_a, source_o, source_n, context)) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}
}
