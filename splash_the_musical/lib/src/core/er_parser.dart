// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<ErToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late ErDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	int _depth = 0;
	String? _expected = null;
	int _errorAt = 0;
	PooledStringTable _ids = PooledStringTable();
	PooledList<ErStatement> _statements = PooledList<ErStatement>();
	PooledChars _scratch = PooledChars();

	ErParser.ofCharSpanErTokenSpanDiagramParseContextErDocument(Uint16List text_a, int text_o, int text_n, List<ErToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, ErDocument document) {
		int t8796_o = text_o;
		int t8797_n = text_n;
		this.text_a = text_a;
		this._text_o = t8796_o;
		this._text_n = t8797_n;
		int t8798_o = tokens_o;
		int t8799_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t8798_o;
		this._tokens_n = t8799_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	ErParser();

	ErParser._copy(ErParser other) {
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

	ErParser copy() {
		return ErParser._copy(this);
	}

	static ErDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<ErToken> tokens = PooledList<ErToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t8804_p = text.asSpan();
			Uint16List t8801_a = text._items ?? emptyU16;
			int t8802_o = t8804_p ~/ 67108864;
			int t8803_n = t8804_p % 67108864;
			ErLexer.lex(t8801_a, t8802_o, t8803_n, tokens);
			ErDocument document = ErDocument();
			int t8808_p = text.asSpan();
			Uint16List t8805_a = text._items ?? emptyU16;
			int t8806_o = t8808_p ~/ 67108864;
			int t8807_n = t8808_p % 67108864;
			int t8812_p = tokens.asSpan();
			List<ErToken?> t8809_a = tokens._items ?? (const <ErToken?>[]);
			int t8810_o = t8812_p ~/ 67108864;
			int t8811_n = t8812_p % 67108864;
			ErParser parser = ErParser.ofCharSpanErTokenSpanDiagramParseContextErDocument(t8805_a, t8806_o, t8807_n, t8809_a, t8810_o, t8811_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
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

	void dispose() {
		this._ids.dispose();
		this._statements.dispose();
		this._scratch.dispose();
	}

	ErToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	ErToken take() {
		ErToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		if (this.peek != 6) {
			return this.fail("'ER_DIAGRAM'");
		}
		this.take();
		if (!this.parseDocument(false, this._document.statements)) {
			return false;
		}
		this.take();
		return (this.peek == 0) || this.fail("'EOF'");
	}

	bool parseDocument(bool inSubgraph, List<ErStatement> statements) {
		int frame = this._statements.count;
		while (true) {
			int t8814_s = this.peek;
			if (t8814_s == 3) {
				this.take();
				continue;
			} else if (((t8814_s == 2) && (!inSubgraph)) || ((t8814_s == 19) && inSubgraph)) {
				int t8818_p = this._statements.asSpan();
				List<ErStatement?> t8815_a = this._statements._items ?? (const <ErStatement?>[]);
				int t8816_o = t8818_p ~/ 67108864;
				int t8817_n = t8818_p % 67108864;
				int t8819_o = t8816_o + frame;
				int t8820_n = t8817_n - frame;
				for (int t8821_i = 0; t8821_i < t8820_n; t8821_i++) {
					statements.add(t8815_a[t8819_o + t8821_i]!);
				}
				this._statements.truncate(frame);
				return true;
			} else if (t8814_s == 2) {
				this.take();
				return this.fail("'END'");
			}
			if (!this.parseStatement()) {
				return false;
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
	}

	bool parseStatement() {
		ErToken token = this.current;
		int t8822_s = token.kind;
		if (((((t8822_s == 4) || (t8822_s == 25)) || (t8822_s == 24)) || (t8822_s == 22)) || (t8822_s == 23)) {
			return this.parseEntity();
		} else if (t8822_s == 32) {
			this.take();
			if (this.peek != 33) {
				return this.fail("'acc_title_value'");
			}
			int t8826_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8823_a = this.text_a;
			int t8824_o = t8826_p ~/ 67108864;
			int t8825_n = t8826_p % 67108864;
			int t8830_p = StateLexer.trim(t8823_a, t8824_o, t8825_n);
			Uint16List t8827_a = t8823_a;
			int t8828_o = t8830_p ~/ 67108864;
			int t8829_n = t8830_p % 67108864;
			this._document.accessibilityTitle = this.plainCharSpan(t8827_a, t8828_o, t8829_n);
			return true;
		} else if (t8822_s == 34) {
			this.take();
			if (this.peek != 35) {
				return this.fail("'acc_descr_value'");
			}
			int t8834_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8831_a = this.text_a;
			int t8832_o = t8834_p ~/ 67108864;
			int t8833_n = t8834_p % 67108864;
			int t8838_p = StateLexer.trim(t8831_a, t8832_o, t8833_n);
			Uint16List t8835_a = t8831_a;
			int t8836_o = t8838_p ~/ 67108864;
			int t8837_n = t8838_p % 67108864;
			this._document.accessibilityDescription = this.plainCharSpan(t8835_a, t8836_o, t8837_n);
			return true;
		} else if (t8822_s == 36) {
			int t8842_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8839_a = this.text_a;
			int t8840_o = t8842_p ~/ 67108864;
			int t8841_n = t8842_p % 67108864;
			int t8846_p = StateLexer.trim(t8839_a, t8840_o, t8841_n);
			Uint16List t8843_a = t8839_a;
			int t8844_o = t8846_p ~/ 67108864;
			int t8845_n = t8846_p % 67108864;
			this._document.accessibilityDescription = this.plainCharSpan(t8843_a, t8844_o, t8845_n);
			return true;
		} else if (t8822_s == 37) {
			this.take();
			int t8847_s;
			this._statements.add(ErDirection(((t8847_s = token.value) == 0) ? "TB" : ((t8847_s == 1) ? "BT" : ((t8847_s == 2) ? "RL" : "LR"))));
			return true;
		} else if ((t8822_s == 16) || (t8822_s == 15)) {
			{
				this.take();
				List<String>? ids = this.parseIdList();
				if (ids == null) {
					return false;
				}
				List<String>? styles = this.parseStyles();
				if (styles == null) {
					return false;
				}
				int t8848_p;
				if (!((((t8848_p = this.peek) == 30) || (t8848_p == 3)) || (t8848_p == 2))) {
					return this.fail("'SEMI', 'NEWLINE', 'EOF'");
				}
				this.take();
				this._statements.add((token.kind == 16) ? (ErClassDefinition(ids!, styles!)) : (ErStyle(ids!, styles!)));
				return true;
			}
		} else if (t8822_s == 17) {
			{
				this.take();
				List<String>? ids = this.parseIdList();
				if (ids == null) {
					return false;
				}
				List<String>? classes = this.parseIdList();
				if (classes == null) {
					return false;
				}
				this._statements.add(ErClassAssignment(ids!, classes!));
				return true;
			}
		} else if (t8822_s == 18) {
			return this.parseSubgraph();
		} else {
			return this.fail(null);
		}
	}

	bool parseEntity() {
		String name = this.name(this.take());
		List<String>? classes = null;
		if (this.peek == 13) {
			this.take();
			if (!this.current.isEntityName) {
				return this.fail("'ENTITY_NAME', 'UNICODE_TEXT', 'NUM', 'DECIMAL_NUM', 'ENTITY_ONE'");
			}
			String alias = this.name(this.take());
			if (this.peek != 14) {
				return this.fail("'SQE'");
			}
			this.take();
			ErEntity aliased = ErEntity(name);
			aliased.alias = alias;
			if (this.peek == 11) {
				this.take();
				if ((aliased.classes = this.parseIdList()) == null) {
					return false;
				}
			}
			this._statements.add(aliased);
			return (this.peek != 7) || this.parseAttributes(aliased);
		}
		if (this.peek == 11) {
			this.take();
			if ((classes = this.parseIdList()) == null) {
				return false;
			}
		}
		if (this.peek == 20) {
			return this.parseRelationship(name, classes);
		}
		ErEntity entity = ErEntity(name);
		entity.classes = classes;
		this._statements.add(entity);
		return (this.peek != 7) || this.parseAttributes(entity);
	}

	bool parseRelationship(String entityA, List<String>? classesA) {
		int cardinalityA = this.take().value;
		if (this.peek != 21) {
			return this.fail("'NON_IDENTIFYING', 'IDENTIFYING'");
		}
		bool identifying = this.take().value == 1;
		if (this.peek != 20) {
			return this.fail("'ZERO_OR_ONE', 'ZERO_OR_MORE', 'ONE_OR_MORE', 'ONLY_ONE', 'MD_PARENT'");
		}
		int cardinalityB = this.take().value;
		if (!this.current.isEntityName) {
			return this.fail("'ENTITY_NAME', 'UNICODE_TEXT', 'NUM', 'DECIMAL_NUM', 'ENTITY_ONE'");
		}
		String entityB = this.name(this.take());
		List<String>? classesB = null;
		if (this.peek == 11) {
			this.take();
			if ((classesB = this.parseIdList()) == null) {
				return false;
			}
		}
		if (this.peek != 12) {
			return this.fail((classesB == null) ? "'STYLE_SEPARATOR', 'COLON'" : "'COMMA', 'COLON'");
		}
		this.take();
		ErToken role = this.current;
		String text;
		int t8849_s = role.kind;
		if ((t8849_s == 5) || (t8849_s == 4)) {
			int t8853_p = role.text(this.text_a, this._text_o, this._text_n);
			Uint16List t8850_a = this.text_a;
			int t8851_o = t8853_p ~/ 67108864;
			int t8852_n = t8853_p % 67108864;
			int t8857_p = ErParser.unquote(t8850_a, t8851_o, t8852_n);
			Uint16List t8854_a = t8850_a;
			int t8855_o = t8857_p ~/ 67108864;
			int t8856_n = t8857_p % 67108864;
			text = this.plainCharSpan(t8854_a, t8855_o, t8856_n);
		} else if (t8849_s == 25) {
			int t8861_p = role.text(this.text_a, this._text_o, this._text_n);
			Uint16List t8858_a = this.text_a;
			int t8859_o = t8861_p ~/ 67108864;
			int t8860_n = t8861_p % 67108864;
			text = this.plainCharSpan(t8858_a, t8859_o, t8860_n);
		} else {
			return this.fail("'WORD', 'ENTITY_NAME', 'UNICODE_TEXT'");
		}
		this.take();
		ErRelationship t8862_new = ErRelationship(entityA, entityB, text);
		t8862_new.cardinalityA = cardinalityA;
		t8862_new.cardinalityB = cardinalityB;
		t8862_new.identifying = identifying;
		t8862_new.classesA = classesA;
		t8862_new.classesB = classesB;
		this._statements.add(t8862_new);
		return true;
	}

	bool parseAttributes(ErEntity entity) {
		this.take();
		List<ErAttribute> attributes = <ErAttribute>[];
		while (this.peek != 8) {
			if (this.peek != 27) {
				return this.fail((attributes.length == 0) ? "'ATTRIBUTE_WORD', 'BLOCK_STOP'" : "'ATTRIBUTE_WORD'");
			}
			int type_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List type_a = this.text_a;
			int type_o = type_p ~/ 67108864;
			int type_n = type_p % 67108864;
			bool optional = (this.peek == 31) && (this.text_a[this._text_o + this.current.start] == 63);
			if (optional) {
				this.take();
			}
			if (this.peek != 27) {
				return this.fail(optional ? "'ATTRIBUTE_WORD'" : "'ATTRIBUTE_WORD', '?'");
			}
			int name_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List name_a = this.text_a;
			int name_o = name_p ~/ 67108864;
			int name_n = name_p % 67108864;
			ErAttribute attribute = ErAttribute(optional ? this.plainCharSpanString(type_a, type_o, type_n, "?") : this.plainCharSpan(type_a, type_o, type_n), this.plainCharSpan(name_a, name_o, name_n));
			if (this.peek == 26) {
				int t8866_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8863_a = this.text_a;
				int t8864_o = t8866_p ~/ 67108864;
				int t8865_n = t8866_p % 67108864;
				attribute.keys.add(this.id(t8863_a, t8864_o, t8865_n));
				while ((this.peek == 31) && (this.text_a[this._text_o + this.current.start] == 44)) {
					this.take();
					if (this.peek != 26) {
						return this.fail("'ATTRIBUTE_KEY'");
					}
					int t8870_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t8867_a = this.text_a;
					int t8868_o = t8870_p ~/ 67108864;
					int t8869_n = t8870_p % 67108864;
					attribute.keys.add(this.id(t8867_a, t8868_o, t8869_n));
				}
			}
			if (this.peek == 28) {
				int t8874_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8871_a = this.text_a;
				int t8872_o = t8874_p ~/ 67108864;
				int t8873_n = t8874_p % 67108864;
				int t8878_p = ErParser.unquote(t8871_a, t8872_o, t8873_n);
				Uint16List t8875_a = t8871_a;
				int t8876_o = t8878_p ~/ 67108864;
				int t8877_n = t8878_p % 67108864;
				attribute.comment = this.plainCharSpan(t8875_a, t8876_o, t8877_n);
			}
			attributes.add(attribute);
			this._guard.statement(this._cursor);
		}
		this.take();
		entity.attributes = attributes;
		return true;
	}

	bool parseSubgraph() {
		this.take();
		if (!this.current.isEntityName) {
			return this.fail("'ENTITY_NAME', 'UNICODE_TEXT', 'NUM', 'DECIMAL_NUM', 'ENTITY_ONE'");
		}
		ErSubgraph subgraph = ErSubgraph(this.name(this.take()));
		if (this.peek == 13) {
			this.take();
			if (!this.current.isEntityName) {
				return this.fail("'ENTITY_NAME', 'UNICODE_TEXT', 'NUM', 'DECIMAL_NUM', 'ENTITY_ONE'");
			}
			this._scratch.truncate(0);
			bool first = true;
			while (this.current.isEntityName) {
				if (!first) {
					this._scratch.add(32);
				}
				first = false;
				ErToken name = this.take();
				int text_p = name.text(this.text_a, this._text_o, this._text_n);
				Uint16List text_a = this.text_a;
				int text_o = text_p ~/ 67108864;
				int text_n = text_p % 67108864;
				this._scratch.addRange(text_a, (name.kind == 4) ? (text_o + 1) : text_o, (name.kind == 4) ? ((text_n - 1) - 1) : text_n);
			}
			if (this.peek != 14) {
				return this.fail("'SQE'");
			}
			this.take();
			int t8882_p = this._scratch.asSpan();
			Uint16List t8879_a = this._scratch._items ?? emptyU16;
			int t8880_o = t8882_p ~/ 67108864;
			int t8881_n = t8882_p % 67108864;
			subgraph.title = ErParser.restored(String.fromCharCodes(t8879_a, t8880_o, t8880_o + t8881_n));
		}
		int t8883_p;
		if (!((((t8883_p = this.peek) == 30) || (t8883_p == 3)) || (t8883_p == 2))) {
			return this.fail("'SEMI', 'NEWLINE', 'EOF'");
		}
		this.take();
		this._statements.add(subgraph);
		this._depth++;
		this._guard.depth(this._depth, this._cursor);
		if (!this.parseDocument(true, subgraph.statements)) {
			return false;
		}
		this._depth--;
		this.take();
		return true;
	}

	List<String>? parseIdList() {
		int t8884_p;
		if (!(((t8884_p = this.peek) == 25) || (t8884_p == 29))) {
			this.fail("'UNICODE_TEXT', 'STYLE_TEXT'");
			return null;
		}
		int t8888_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t8885_a = this.text_a;
		int t8886_o = t8888_p ~/ 67108864;
		int t8887_n = t8888_p % 67108864;
		List<String> ids = <String>[this.id(t8885_a, t8886_o, t8887_n)];
		while (this.peek == 10) {
			this.take();
			int t8889_p;
			if (!(((t8889_p = this.peek) == 25) || (t8889_p == 29))) {
				this.fail("'UNICODE_TEXT', 'STYLE_TEXT'");
				return null;
			}
			int t8893_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8890_a = this.text_a;
			int t8891_o = t8893_p ~/ 67108864;
			int t8892_n = t8893_p % 67108864;
			ids.add(this.id(t8890_a, t8891_o, t8892_n));
		}
		return ids;
	}

	List<String>? parseStyles() {
		List<String> styles = <String>[];
		while (true) {
			if (!ErParser.isStyleComponent(this.peek)) {
				this.fail("'STYLE_TEXT', 'NUM', 'COLON', 'BRKT'");
				return null;
			}
			this._scratch.truncate(0);
			while (ErParser.isStyleComponent(this.peek)) {
				int t8897_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8894_a = this.text_a;
				int t8895_o = t8897_p ~/ 67108864;
				int t8896_n = t8897_p % 67108864;
				this._scratch.addRange(t8894_a, t8895_o, t8896_n);
			}
			int t8901_p = this._scratch.asSpan();
			Uint16List t8898_a = this._scratch._items ?? emptyU16;
			int t8899_o = t8901_p ~/ 67108864;
			int t8900_n = t8901_p % 67108864;
			styles.add(ErParser.restored(String.fromCharCodes(t8898_a, t8899_o, t8899_o + t8900_n)));
			if (this.peek != 10) {
				return styles;
			}
			this.take();
		}
	}

	static bool isStyleComponent(int kind) {
		return (((kind == 29) || (kind == 24)) || (kind == 12)) || (kind == 9);
	}

	String name(ErToken token) {
		int text_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List text_a = this.text_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		return this.id(text_a, (token.kind == 4) ? (text_o + 1) : text_o, (token.kind == 4) ? ((text_n - 1) - 1) : text_n);
	}

	static int unquote(Uint16List text_a, int text_o, int text_n) {
		return (((text_n >= 2) && (text_a[text_o] == 34)) ? (text_o + 1) : text_o) * 67108864 + (((text_n >= 2) && (text_a[text_o] == 34)) ? ((text_n - 1) - 1) : text_n);
	}

	String id(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return this._ids.getItem(this._ids.getOrAddCharSpan(text_a, text_o, text_n));
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t8905_p = this._scratch.asSpan();
		Uint16List t8902_a = this._scratch._items ?? emptyU16;
		int t8903_o = t8905_p ~/ 67108864;
		int t8904_n = t8905_p % 67108864;
		return this._ids.getItem(this._ids.getOrAddCharSpan(t8902_a, t8903_o, t8904_n));
	}

	String plainCharSpan(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t8909_p = this._scratch.asSpan();
		Uint16List t8906_a = this._scratch._items ?? emptyU16;
		int t8907_o = t8909_p ~/ 67108864;
		int t8908_n = t8909_p % 67108864;
		return String.fromCharCodes(t8906_a, t8907_o, t8907_o + t8908_n);
	}

	String plainCharSpanString(Uint16List text_a, int text_o, int text_n, String suffix) {
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		this._scratch.addRange(chars(suffix), 0, suffix.length);
		int t8913_p = this._scratch.asSpan();
		Uint16List t8910_a = this._scratch._items ?? emptyU16;
		int t8911_o = t8913_p ~/ 67108864;
		int t8912_n = t8913_p % 67108864;
		return String.fromCharCodes(t8910_a, t8911_o, t8911_o + t8912_n);
	}

	static String restored(String text) {
		if (!FlowchartText.hasPlaceholder(chars(text), 0, text.length)) {
			return text;
		}
		PooledChars output = PooledChars.ofInt(text.length);
		try {
			FlowchartText.restore(chars(text), 0, text.length, output);
			int t8918_p = output.asSpan();
			Uint16List t8915_a = output._items ?? emptyU16;
			int t8916_o = t8918_p ~/ 67108864;
			int t8917_n = t8918_p % 67108864;
			return String.fromCharCodes(t8915_a, t8916_o, t8916_o + t8917_n);
		} finally {
			output.dispose();
		}
	}

	bool fail(String? expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected ?? "";
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		ErToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t8919_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t8919_t.$1;
		int column = t8919_t.$2;
		(int, int) t8920_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t8920_t.$1;
		String? t8921_p = null;
		String message = (token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t8921_p = this._expected) != null) && (t8921_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37]), <String?>["End", "Error", "Eof", "Newline", "EntityName", "Word", "ErDiagram", "BlockStart", "BlockStop", "Brkt", "Comma", "StyleSeparator", "Colon", "Sqs", "Sqe", "Style", "ClassDef", "Class", "Subgraph", "EndKeyword", "Cardinality", "Identification", "DecimalNum", "EntityOne", "Num", "UnicodeText", "AttributeKey", "AttributeWord", "Comment", "StyleText", "Semi", "Char", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "Direction"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t8923_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t8923_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
