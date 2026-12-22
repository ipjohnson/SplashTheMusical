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
		int t8930_o = text_o;
		int t8931_n = text_n;
		this.text_a = text_a;
		this._text_o = t8930_o;
		this._text_n = t8931_n;
		int t8932_o = tokens_o;
		int t8933_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t8932_o;
		this._tokens_n = t8933_n;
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
			int t8938_p = text.asSpan();
			Uint16List t8935_a = text._items ?? emptyU16;
			int t8936_o = t8938_p ~/ 67108864;
			int t8937_n = t8938_p % 67108864;
			ErLexer.lex(t8935_a, t8936_o, t8937_n, tokens);
			ErDocument document = ErDocument();
			int t8942_p = text.asSpan();
			Uint16List t8939_a = text._items ?? emptyU16;
			int t8940_o = t8942_p ~/ 67108864;
			int t8941_n = t8942_p % 67108864;
			int t8946_p = tokens.asSpan();
			List<ErToken?> t8943_a = tokens._items ?? (const <ErToken?>[]);
			int t8944_o = t8946_p ~/ 67108864;
			int t8945_n = t8946_p % 67108864;
			ErParser parser = ErParser.ofCharSpanErTokenSpanDiagramParseContextErDocument(t8939_a, t8940_o, t8941_n, t8943_a, t8944_o, t8945_n, context, document);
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
			int t8948_s = this.peek;
			if (t8948_s == 3) {
				this.take();
				continue;
			} else if (((t8948_s == 2) && (!inSubgraph)) || ((t8948_s == 19) && inSubgraph)) {
				int t8952_p = this._statements.asSpan();
				List<ErStatement?> t8949_a = this._statements._items ?? (const <ErStatement?>[]);
				int t8950_o = t8952_p ~/ 67108864;
				int t8951_n = t8952_p % 67108864;
				int t8953_o = t8950_o + frame;
				int t8954_n = t8951_n - frame;
				for (int t8955_i = 0; t8955_i < t8954_n; t8955_i++) {
					statements.add(t8949_a[t8953_o + t8955_i]!);
				}
				this._statements.truncate(frame);
				return true;
			} else if (t8948_s == 2) {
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
		int t8956_s = token.kind;
		if (((((t8956_s == 4) || (t8956_s == 25)) || (t8956_s == 24)) || (t8956_s == 22)) || (t8956_s == 23)) {
			return this.parseEntity();
		} else if (t8956_s == 32) {
			this.take();
			if (this.peek != 33) {
				return this.fail("'acc_title_value'");
			}
			int t8960_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8957_a = this.text_a;
			int t8958_o = t8960_p ~/ 67108864;
			int t8959_n = t8960_p % 67108864;
			int t8964_p = StateLexer.trim(t8957_a, t8958_o, t8959_n);
			Uint16List t8961_a = t8957_a;
			int t8962_o = t8964_p ~/ 67108864;
			int t8963_n = t8964_p % 67108864;
			this._document.accessibilityTitle = this.plainCharSpan(t8961_a, t8962_o, t8963_n);
			return true;
		} else if (t8956_s == 34) {
			this.take();
			if (this.peek != 35) {
				return this.fail("'acc_descr_value'");
			}
			int t8968_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8965_a = this.text_a;
			int t8966_o = t8968_p ~/ 67108864;
			int t8967_n = t8968_p % 67108864;
			int t8972_p = StateLexer.trim(t8965_a, t8966_o, t8967_n);
			Uint16List t8969_a = t8965_a;
			int t8970_o = t8972_p ~/ 67108864;
			int t8971_n = t8972_p % 67108864;
			this._document.accessibilityDescription = this.plainCharSpan(t8969_a, t8970_o, t8971_n);
			return true;
		} else if (t8956_s == 36) {
			int t8976_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8973_a = this.text_a;
			int t8974_o = t8976_p ~/ 67108864;
			int t8975_n = t8976_p % 67108864;
			int t8980_p = StateLexer.trim(t8973_a, t8974_o, t8975_n);
			Uint16List t8977_a = t8973_a;
			int t8978_o = t8980_p ~/ 67108864;
			int t8979_n = t8980_p % 67108864;
			this._document.accessibilityDescription = this.plainCharSpan(t8977_a, t8978_o, t8979_n);
			return true;
		} else if (t8956_s == 37) {
			this.take();
			int t8981_s;
			this._statements.add(ErDirection(((t8981_s = token.value) == 0) ? "TB" : ((t8981_s == 1) ? "BT" : ((t8981_s == 2) ? "RL" : "LR"))));
			return true;
		} else if ((t8956_s == 16) || (t8956_s == 15)) {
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
				int t8982_p;
				if (!((((t8982_p = this.peek) == 30) || (t8982_p == 3)) || (t8982_p == 2))) {
					return this.fail("'SEMI', 'NEWLINE', 'EOF'");
				}
				this.take();
				this._statements.add((token.kind == 16) ? (ErClassDefinition(ids!, styles!)) : (ErStyle(ids!, styles!)));
				return true;
			}
		} else if (t8956_s == 17) {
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
		} else if (t8956_s == 18) {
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
		int t8983_s = role.kind;
		if ((t8983_s == 5) || (t8983_s == 4)) {
			int t8987_p = role.text(this.text_a, this._text_o, this._text_n);
			Uint16List t8984_a = this.text_a;
			int t8985_o = t8987_p ~/ 67108864;
			int t8986_n = t8987_p % 67108864;
			int t8991_p = ErParser.unquote(t8984_a, t8985_o, t8986_n);
			Uint16List t8988_a = t8984_a;
			int t8989_o = t8991_p ~/ 67108864;
			int t8990_n = t8991_p % 67108864;
			text = this.plainCharSpan(t8988_a, t8989_o, t8990_n);
		} else if (t8983_s == 25) {
			int t8995_p = role.text(this.text_a, this._text_o, this._text_n);
			Uint16List t8992_a = this.text_a;
			int t8993_o = t8995_p ~/ 67108864;
			int t8994_n = t8995_p % 67108864;
			text = this.plainCharSpan(t8992_a, t8993_o, t8994_n);
		} else {
			return this.fail("'WORD', 'ENTITY_NAME', 'UNICODE_TEXT'");
		}
		this.take();
		ErRelationship t8996_new = ErRelationship(entityA, entityB, text);
		t8996_new.cardinalityA = cardinalityA;
		t8996_new.cardinalityB = cardinalityB;
		t8996_new.identifying = identifying;
		t8996_new.classesA = classesA;
		t8996_new.classesB = classesB;
		this._statements.add(t8996_new);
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
				int t9000_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8997_a = this.text_a;
				int t8998_o = t9000_p ~/ 67108864;
				int t8999_n = t9000_p % 67108864;
				attribute.keys.add(this.id(t8997_a, t8998_o, t8999_n));
				while ((this.peek == 31) && (this.text_a[this._text_o + this.current.start] == 44)) {
					this.take();
					if (this.peek != 26) {
						return this.fail("'ATTRIBUTE_KEY'");
					}
					int t9004_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t9001_a = this.text_a;
					int t9002_o = t9004_p ~/ 67108864;
					int t9003_n = t9004_p % 67108864;
					attribute.keys.add(this.id(t9001_a, t9002_o, t9003_n));
				}
			}
			if (this.peek == 28) {
				int t9008_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t9005_a = this.text_a;
				int t9006_o = t9008_p ~/ 67108864;
				int t9007_n = t9008_p % 67108864;
				int t9012_p = ErParser.unquote(t9005_a, t9006_o, t9007_n);
				Uint16List t9009_a = t9005_a;
				int t9010_o = t9012_p ~/ 67108864;
				int t9011_n = t9012_p % 67108864;
				attribute.comment = this.plainCharSpan(t9009_a, t9010_o, t9011_n);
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
			int t9016_p = this._scratch.asSpan();
			Uint16List t9013_a = this._scratch._items ?? emptyU16;
			int t9014_o = t9016_p ~/ 67108864;
			int t9015_n = t9016_p % 67108864;
			subgraph.title = ErParser.restored(String.fromCharCodes(t9013_a, t9014_o, t9014_o + t9015_n));
		}
		int t9017_p;
		if (!((((t9017_p = this.peek) == 30) || (t9017_p == 3)) || (t9017_p == 2))) {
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
		int t9018_p;
		if (!(((t9018_p = this.peek) == 25) || (t9018_p == 29))) {
			this.fail("'UNICODE_TEXT', 'STYLE_TEXT'");
			return null;
		}
		int t9022_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t9019_a = this.text_a;
		int t9020_o = t9022_p ~/ 67108864;
		int t9021_n = t9022_p % 67108864;
		List<String> ids = <String>[this.id(t9019_a, t9020_o, t9021_n)];
		while (this.peek == 10) {
			this.take();
			int t9023_p;
			if (!(((t9023_p = this.peek) == 25) || (t9023_p == 29))) {
				this.fail("'UNICODE_TEXT', 'STYLE_TEXT'");
				return null;
			}
			int t9027_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t9024_a = this.text_a;
			int t9025_o = t9027_p ~/ 67108864;
			int t9026_n = t9027_p % 67108864;
			ids.add(this.id(t9024_a, t9025_o, t9026_n));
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
				int t9031_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t9028_a = this.text_a;
				int t9029_o = t9031_p ~/ 67108864;
				int t9030_n = t9031_p % 67108864;
				this._scratch.addRange(t9028_a, t9029_o, t9030_n);
			}
			int t9035_p = this._scratch.asSpan();
			Uint16List t9032_a = this._scratch._items ?? emptyU16;
			int t9033_o = t9035_p ~/ 67108864;
			int t9034_n = t9035_p % 67108864;
			styles.add(ErParser.restored(String.fromCharCodes(t9032_a, t9033_o, t9033_o + t9034_n)));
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
		int t9039_p = this._scratch.asSpan();
		Uint16List t9036_a = this._scratch._items ?? emptyU16;
		int t9037_o = t9039_p ~/ 67108864;
		int t9038_n = t9039_p % 67108864;
		return this._ids.getItem(this._ids.getOrAddCharSpan(t9036_a, t9037_o, t9038_n));
	}

	String plainCharSpan(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t9043_p = this._scratch.asSpan();
		Uint16List t9040_a = this._scratch._items ?? emptyU16;
		int t9041_o = t9043_p ~/ 67108864;
		int t9042_n = t9043_p % 67108864;
		return String.fromCharCodes(t9040_a, t9041_o, t9041_o + t9042_n);
	}

	String plainCharSpanString(Uint16List text_a, int text_o, int text_n, String suffix) {
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		this._scratch.addRange(chars(suffix), 0, suffix.length);
		int t9047_p = this._scratch.asSpan();
		Uint16List t9044_a = this._scratch._items ?? emptyU16;
		int t9045_o = t9047_p ~/ 67108864;
		int t9046_n = t9047_p % 67108864;
		return String.fromCharCodes(t9044_a, t9045_o, t9045_o + t9046_n);
	}

	static String restored(String text) {
		if (!FlowchartText.hasPlaceholder(chars(text), 0, text.length)) {
			return text;
		}
		PooledChars output = PooledChars.ofInt(text.length);
		try {
			FlowchartText.restore(chars(text), 0, text.length, output);
			int t9052_p = output.asSpan();
			Uint16List t9049_a = output._items ?? emptyU16;
			int t9050_o = t9052_p ~/ 67108864;
			int t9051_n = t9052_p % 67108864;
			return String.fromCharCodes(t9049_a, t9050_o, t9050_o + t9051_n);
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
		(int, int) t9053_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t9053_t.$1;
		int column = t9053_t.$2;
		(int, int) t9054_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t9054_t.$1;
		String? t9055_p = null;
		String message = (token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t9055_p = this._expected) != null) && (t9055_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37]), <String?>["End", "Error", "Eof", "Newline", "EntityName", "Word", "ErDiagram", "BlockStart", "BlockStop", "Brkt", "Comma", "StyleSeparator", "Colon", "Sqs", "Sqe", "Style", "ClassDef", "Class", "Subgraph", "EndKeyword", "Cardinality", "Identification", "DecimalNum", "EntityOne", "Num", "UnicodeText", "AttributeKey", "AttributeWord", "Comment", "StyleText", "Semi", "Char", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "Direction"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t9057_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t9057_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
