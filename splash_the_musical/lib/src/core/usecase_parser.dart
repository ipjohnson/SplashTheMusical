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
		int t17016_o = text_o;
		int t17017_n = text_n;
		this.text_a = text_a;
		this._text_o = t17016_o;
		this._text_n = t17017_n;
		int t17018_o = tokens_o;
		int t17019_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t17018_o;
		this._tokens_n = t17019_n;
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
			int t17024_p = text.asSpan();
			Uint16List t17021_a = text._items ?? emptyU16;
			int t17022_o = t17024_p ~/ 67108864;
			int t17023_n = t17024_p % 67108864;
			int unmatched = UsecaseLexer.lex(t17021_a, t17022_o, t17023_n, tokens);
			if (unmatched >= 0) {
				int t17028_p = text.asSpan();
				Uint16List t17025_a = text._items ?? emptyU16;
				int t17026_o = t17028_p ~/ 67108864;
				int t17027_n = t17028_p % 67108864;
				(int, int) t17029_t = TextPosition.of(t17025_a, t17026_o, t17027_n, unmatched);
				int line = t17029_t.$1;
				int column = t17029_t.$2;
				context.addErrorStringIntIntInt("Error lexing usecase diagram: unexpected character: ->${String.fromCharCode(text.getItem(unmatched))}<- at offset: ${unmatched}", (line + UsecaseParser.bodyLine(source_a, source_o, source_n, context)) - 1, column, 1);
				return null;
			}
			UsecaseDocument document = UsecaseDocument();
			int t17033_p = text.asSpan();
			Uint16List t17030_a = text._items ?? emptyU16;
			int t17031_o = t17033_p ~/ 67108864;
			int t17032_n = t17033_p % 67108864;
			int t17037_p = tokens.asSpan();
			List<UsecaseToken?> t17034_a = tokens._items ?? (const <UsecaseToken?>[]);
			int t17035_o = t17037_p ~/ 67108864;
			int t17036_n = t17037_p % 67108864;
			UsecaseParser parser = UsecaseParser.ofCharSpanUsecaseTokenSpanDiagramParseContextUsecaseDocument(t17030_a, t17031_o, t17032_n, t17034_a, t17035_o, t17036_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				List<UsecaseStatement> t17039_l = document.statements;
				int t17043_p = parser._statements.asSpan();
				List<UsecaseStatement?> t17040_a = parser._statements._items ?? (const <UsecaseStatement?>[]);
				int t17041_o = t17043_p ~/ 67108864;
				int t17042_n = t17043_p % 67108864;
				for (int t17044_i = 0; t17044_i < t17042_n; t17044_i++) {
					t17039_l.add(t17040_a[t17041_o + t17044_i]!);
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
		int t17046_s = this.peek;
		if (t17046_s == 1) {
			this.take();
			return true;
		} else if (t17046_s == 4) {
			this.take();
			return this.lineEnd();
		} else {
			return this.parseStatement();
		}
	}

	bool parseStatement() {
		int t17047_s = this.peek;
		if (t17047_s == 6) {
			{
				int line_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List line_a = this.text_a;
				int line_o = line_p ~/ 67108864;
				int line_n = line_p % 67108864;
				int t17048_s = SpanIndexOf.indexOfCharSpanChar(line_a, line_o, line_n, 58) + 1;
				int t17052_p = UsecaseParser.trim(line_a, line_o + t17048_s, line_n - t17048_s);
				Uint16List t17049_a = line_a;
				int t17050_o = t17052_p ~/ 67108864;
				int t17051_n = t17052_p % 67108864;
				this._document.accessibilityTitle = this.plain(t17049_a, t17050_o, t17051_n);
				return this.lineEnd();
			}
		} else if (t17047_s == 7) {
			{
				int line_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List line_a = this.text_a;
				int line_o = line_p ~/ 67108864;
				int line_n = line_p % 67108864;
				int t17053_s = SpanIndexOf.indexOfCharSpanChar(line_a, line_o, line_n, 58) + 1;
				int t17057_p = UsecaseParser.trim(line_a, line_o + t17053_s, line_n - t17053_s);
				Uint16List t17054_a = line_a;
				int t17055_o = t17057_p ~/ 67108864;
				int t17056_n = t17057_p % 67108864;
				this._document.accessibilityDescription = this.plain(t17054_a, t17055_o, t17056_n);
				return this.lineEnd();
			}
		} else if (t17047_s == 5) {
			{
				int block_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List block_a = this.text_a;
				int block_o = block_p ~/ 67108864;
				int block_n = block_p % 67108864;
				int t17058_s = SpanIndexOf.indexOfCharSpanChar(block_a, block_o, block_n, 123) + 1;
				int t17059_s = CharSpan.lastIndexOfCharSpanChar(block_a, block_o, block_n, 125);
				int t17063_p = UsecaseParser.trim(block_a, block_o + t17058_s, t17059_s - t17058_s);
				Uint16List t17060_a = block_a;
				int t17061_o = t17063_p ~/ 67108864;
				int t17062_n = t17063_p % 67108864;
				this._document.accessibilityDescription = this.plain(t17060_a, t17061_o, t17062_n);
				return this.lineEnd();
			}
		} else if (t17047_s == 13) {
			return this.parseDirection();
		} else if (t17047_s == 10) {
			return this.parseActorStatement();
		} else if (t17047_s == 11) {
			return this.parseBoundary();
		} else if (t17047_s == 19) {
			return this.parseNote();
		} else if (t17047_s == 8) {
			return this.parseJson();
		} else if (t17047_s == 22) {
			return this.parseClassDef();
		} else if (t17047_s == 23) {
			return this.parseClass();
		} else if (t17047_s == 24) {
			return this.parseStyle();
		} else if ((((t17047_s == 53) || (t17047_s == 51)) || (t17047_s == 2)) && (this.ahead(1).kind == 40)) {
			return this.parseMetadataStatement();
		} else if ((t17047_s == 53) && UsecaseParser.isPlantUmlKeyword(this.text_a, this.current.text(this.text_a, this._text_o, this._text_n) ~/ 67108864, this.current.text(this.text_a, this._text_o, this._text_n) % 67108864)) {
			return this.fail("a statement");
		} else if (((t17047_s == 53) || (t17047_s == 51)) || (t17047_s == 2)) {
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
		int t17064_s = this.peek;
		if (t17064_s == 14) {
			direction = 0;
		} else if (t17064_s == 15) {
			direction = 1;
		} else if (t17064_s == 16) {
			direction = 2;
		} else if (t17064_s == 17) {
			direction = 3;
		} else if (t17064_s == 18) {
			direction = 4;
		} else {
			return this.fail("TD, TB, BT, LR or RL");
		}
		this.take();
		UsecaseDirectionStatement t17065_new = UsecaseDirectionStatement();
		t17065_new.direction = direction;
		this._statements.add(t17065_new);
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
		List<UsecaseNode> t17066_l = statement.actors;
		int t17070_p = this._actors.asSpan();
		List<UsecaseNode?> t17067_a = this._actors._items ?? (const <UsecaseNode?>[]);
		int t17068_o = t17070_p ~/ 67108864;
		int t17069_n = t17070_p % 67108864;
		for (int t17071_i = 0; t17071_i < t17069_n; t17071_i++) {
			t17066_l.add(t17067_a[t17068_o + t17071_i]!);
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
			int t17072_p;
			if (((t17072_p = this.peek) == 51) || (t17072_p == 2)) {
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
			int t17073_p;
			if (((t17073_p = this.peek) == 46) || (t17073_p == 44)) {
				bool square = this.take().kind == 44;
				List<UsecaseText?> label = List<UsecaseText?>.filled(1, null);
				if ((!this.parseLabel(label)) || (!this.expect(square ? 45 : 47, square ? "RBRACKET" : "RPAREN", List<UsecaseToken?>.filled(1, null)))) {
					return false;
				}
				node[0]!.label = label[0]!;
				node[0]!.square = square;
			}
		} else {
			int t17074_p;
			if (((t17074_p = this.peek) == 51) || (t17074_p == 2)) {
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
			int t17078_p = text[0]!.text(this.text_a, this._text_o, this._text_n);
			Uint16List t17075_a = this.text_a;
			int t17076_o = t17078_p ~/ 67108864;
			int t17077_n = t17078_p % 67108864;
			int t17082_p = UsecaseParser.trim(t17075_a, t17076_o, t17077_n);
			Uint16List t17079_a = t17075_a;
			int t17080_o = t17082_p ~/ 67108864;
			int t17081_n = t17082_p % 67108864;
			node.stereotype = this.plain(t17079_a, t17080_o, t17081_n);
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
		int t17086_p = this._names.asSpan();
		List<String?> t17083_a = this._names._items ?? (const <String?>[]);
		int t17084_o = t17086_p ~/ 67108864;
		int t17085_n = t17086_p % 67108864;
		for (int t17087_i = 0; t17087_i < t17085_n; t17087_i++) {
			classes.add(t17083_a[t17084_o + t17087_i]!);
		}
		return true;
	}

	bool parseLabel(List<UsecaseText?> label) {
		label[0] = null;
		int t17088_p;
		if (((t17088_p = this.peek) == 51) || (t17088_p == 2)) {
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
		UsecaseNodeStatement t17089_new = UsecaseNodeStatement();
		t17089_new.node = node[0]!;
		t17089_new.relation = relation[0];
		this._statements.add(t17089_new);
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
		int t17090_s = this.peek;
		if (t17090_s == 30) {
			this.take();
			if (!this.expect(49, "COLON", List<UsecaseToken?>.filled(1, null))) {
				return false;
			}
			int t17091_p;
			if ((!((t17091_p = this.peek) == 25)) && (!(t17091_p == 26))) {
				return this.fail("INCLUDE or EXTEND");
			}
			type = (this.take().kind == 25) ? 1 : 2;
		} else if (t17090_s == 29) {
			this.take();
			type = 3;
		} else if (t17090_s == 33) {
			length = this.minlen(this.take());
		} else if (t17090_s == 34) {
			this.take();
			arrow = 1;
			int t17095_p = token[0]!.text(this.text_a, this._text_o, this._text_n);
			Uint16List t17092_a = this.text_a;
			int t17093_o = t17095_p ~/ 67108864;
			int t17094_n = t17095_p % 67108864;
			if (CharSpan.isText(t17092_a, t17093_o, t17094_n, "<--") && this.hasLabeledRight(39, 39, 39, 39)) {
				if ((!this.parseLabel(label)) || (!this.expect(39, "MARKERLESS_SOLID", token))) {
					return false;
				}
			}
			length = this.minlen(token[0]!);
		} else if (t17090_s == 39) {
			this.take();
			arrow = 2;
			int t17099_p = token[0]!.text(this.text_a, this._text_o, this._text_n);
			Uint16List t17096_a = this.text_a;
			int t17097_o = t17099_p ~/ 67108864;
			int t17098_n = t17099_p % 67108864;
			if (CharSpan.isText(t17096_a, t17097_o, t17098_n, "--") && this.hasLabeledRight(33, 39, 35, 37)) {
				if (!this.parseLabel(label)) {
					return false;
				}
				int t17100_p;
				if ((((!((t17100_p = this.peek) == 33)) && (!(t17100_p == 39))) && (!(t17100_p == 35))) && (!(t17100_p == 37))) {
					return this.fail("FORWARD_SOLID, MARKERLESS_SOLID, FORWARD_CIRCLE or FORWARD_CROSS");
				}
				token[0] = this.take();
				int t17101_s;
				arrow = ((t17101_s = token[0]!.kind) == 33) ? 0 : ((t17101_s == 35) ? 3 : ((t17101_s == 37) ? 4 : 2));
			}
			int t17102_p;
			length = (((t17102_p = arrow) == 0) || (t17102_p == 2)) ? this.minlen(token[0]!) : 1;
		} else if (t17090_s == 35) {
			this.take();
			arrow = 3;
		} else if (t17090_s == 37) {
			this.take();
			arrow = 4;
		} else if ((t17090_s == 36) || (t17090_s == 38)) {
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
		UsecaseRelation t17103_new = UsecaseRelation();
		t17103_new.id = id;
		t17103_new.type = type;
		t17103_new.arrow = arrow;
		t17103_new.label = label[0];
		t17103_new.length = length;
		t17103_new.target = target[0]!;
		relation[0] = t17103_new;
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
		int t17107_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t17104_a = this.text_a;
		int t17105_o = t17107_p ~/ 67108864;
		int t17106_n = t17107_p % 67108864;
		return math.max(1, CharSpan.countCharSpanChar(t17104_a, t17105_o, t17106_n, 45) - 1);
	}

	bool parseMetadata() {
		this.take();
		this.skipLines();
		this._properties.truncate(0);
		int t17108_p;
		if (((t17108_p = this.peek) == 53) || (t17108_p == 51)) {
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
			int t17112_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t17109_a = this.text_a;
			int t17110_o = t17112_p ~/ 67108864;
			int t17111_n = t17112_p % 67108864;
			key = this.plain(t17109_a, t17110_o + 1, (t17111_n - 1) - 1);
		} else {
			return this.fail("IDENTIFIER or PLAIN_STRING");
		}
		if (!this.expect(49, "COLON", List<UsecaseToken?>.filled(1, null))) {
			return false;
		}
		int t17113_s;
		UsecaseProperty? t17118_c;
		if ((t17113_s = this.peek) == 53) {
			t17118_c = UsecaseProperty.ofStringString(key, this.idUsecaseToken(this.current));
		} else if (t17113_s == 51) {
			int t17117_p = this.current.text(this.text_a, this._text_o, this._text_n);
			Uint16List t17114_a = this.text_a;
			int t17115_o = t17117_p ~/ 67108864;
			int t17116_n = t17117_p % 67108864;
			t17118_c = UsecaseProperty.ofStringString(key, this.plain(t17114_a, t17115_o + 1, (t17116_n - 1) - 1));
		} else if (t17113_s == 27) {
			t17118_c = UsecaseProperty.ofStringBool(key, true);
		} else if (t17113_s == 28) {
			t17118_c = UsecaseProperty.ofStringBool(key, false);
		} else {
			t17118_c = null;
		}
		UsecaseProperty? value = t17118_c;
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
				List<UsecaseNode> t17119_l = actors.actors;
				int t17123_p = this._actors.asSpan();
				List<UsecaseNode?> t17120_a = this._actors._items ?? (const <UsecaseNode?>[]);
				int t17121_o = t17123_p ~/ 67108864;
				int t17122_n = t17123_p % 67108864;
				for (int t17124_i = 0; t17124_i < t17122_n; t17124_i++) {
					t17119_l.add(t17120_a[t17121_o + t17124_i]!);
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
				UsecaseNodeStatement t17125_new = UsecaseNodeStatement();
				t17125_new.node = node[0]!;
				this._children.add(t17125_new);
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
		List<UsecaseStatement> t17126_l = statement.children;
		int t17130_p = this._children.asSpan();
		List<UsecaseStatement?> t17127_a = this._children._items ?? (const <UsecaseStatement?>[]);
		int t17128_o = t17130_p ~/ 67108864;
		int t17129_n = t17130_p % 67108864;
		for (int t17131_i = 0; t17131_i < t17129_n; t17131_i++) {
			t17126_l.add(t17127_a[t17128_o + t17131_i]!);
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
		List<UsecaseProperty> t17132_l = statement.properties;
		int t17136_p = this._properties.asSpan();
		List<UsecaseProperty?> t17133_a = this._properties._items ?? (const <UsecaseProperty?>[]);
		int t17134_o = t17136_p ~/ 67108864;
		int t17135_n = t17136_p % 67108864;
		for (int t17137_i = 0; t17137_i < t17135_n; t17137_i++) {
			t17132_l.add(t17133_a[t17134_o + t17137_i]!);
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
		UsecaseNoteStatement t17138_new = UsecaseNoteStatement();
		t17138_new.target = this.idUsecaseToken(target[0]!);
		t17138_new.text = label[0]!;
		this._statements.add(t17138_new);
		return this.lineEnd();
	}

	bool parseJson() {
		int start_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List start_a = this.text_a;
		int start_o = start_p ~/ 67108864;
		int start_n = start_p % 67108864;
		int idStart = 4;
		int t17139_p;
		while (((t17139_p = start_a[start_o + idStart]) == 32) || (t17139_p == 9)) {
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
		int t17144_p = this._names.asSpan();
		List<String?> t17141_a = this._names._items ?? (const <String?>[]);
		int t17142_o = t17144_p ~/ 67108864;
		int t17143_n = t17144_p % 67108864;
		for (int t17145_i = 0; t17145_i < t17143_n; t17145_i++) {
			ids.add(t17141_a[t17142_o + t17145_i]!);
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
		int t17149_p = this._names.asSpan();
		List<String?> t17146_a = this._names._items ?? (const <String?>[]);
		int t17147_o = t17149_p ~/ 67108864;
		int t17148_n = t17149_p % 67108864;
		for (int t17150_i = 0; t17150_i < t17148_n; t17150_i++) {
			styles.add(t17146_a[t17147_o + t17150_i]!);
		}
		return true;
	}

	static bool isStyleComponent(UsecaseToken token) {
		int t17151_p = 0;
		return token.isWord || (((((((((((((((((((t17151_p = token.kind) == 51) || (t17151_p == 54)) || (t17151_p == 50)) || (t17151_p == 52)) || (t17151_p == 55)) || (t17151_p == 56)) || (t17151_p == 57)) || (t17151_p == 58)) || (t17151_p == 59)) || (t17151_p == 49)) || (t17151_p == 46)) || (t17151_p == 47)) || (t17151_p == 44)) || (t17151_p == 45)) || (t17151_p == 42)) || (t17151_p == 43)) || (t17151_p == 41)) || (t17151_p == 39));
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
			int t17152_o = text_o + (at + 2);
			int t17153_n = text_n - (at + 2);
			text_a = text_a;
			text_o = t17152_o;
			text_n = t17153_n;
		}
		this._scratch.addRange(text_a, text_o, text_n);
		int t17157_p = this._scratch.asSpan();
		Uint16List t17154_a = this._scratch._items ?? emptyU16;
		int t17155_o = t17157_p ~/ 67108864;
		int t17156_n = t17157_p % 67108864;
		return String.fromCharCodes(t17154_a, t17155_o, t17155_o + t17156_n);
	}

	String idUsecaseToken(UsecaseToken token) {
		int t17161_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t17158_a = this.text_a;
		int t17159_o = t17161_p ~/ 67108864;
		int t17160_n = t17161_p % 67108864;
		return this.idCharSpan(t17158_a, t17159_o, t17160_n);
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
		int t17165_p = this._scratch.asSpan();
		Uint16List t17162_a = this._scratch._items ?? emptyU16;
		int t17163_o = t17165_p ~/ 67108864;
		int t17164_n = t17165_p % 67108864;
		return String.fromCharCodes(t17162_a, t17163_o, t17163_o + t17164_n);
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
		(int, int) t17166_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t17166_t.$1;
		int column = t17166_t.$2;
		String t17171_c;
		if (token.kind == 0) {
			t17171_c = "EOF";
		} else {
			int t17170_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t17167_a = this.text_a;
			int t17168_o = t17170_p ~/ 67108864;
			int t17169_n = t17170_p % 67108864;
			t17171_c = String.fromCharCodes(t17167_a, t17168_o, t17168_o + t17169_n);
		}
		String found = t17171_c;
		context.addErrorStringIntIntInt("Error parsing usecase diagram: Expecting ${this._expected ?? ""} but found '${found}'", (line + UsecaseParser.bodyLine(source_a, source_o, source_n, context)) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}
}
