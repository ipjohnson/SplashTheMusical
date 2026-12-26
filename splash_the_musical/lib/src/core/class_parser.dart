// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;
	int _bodyStart = 0;
	late List<ClassToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late ClassDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	SourceCursor _sourceCursor = SourceCursor();
	int _bodyLine = 0;
	int _at = 0;
	int _depth = 0;
	String? _expected = null;
	int _errorAt = 0;
	PooledStringTable _ids = PooledStringTable();
	PooledChars _scratch = PooledChars();
	PooledChars _name = PooledChars();

	ClassParser.ofCharSpanCharSpanClassTokenSpanDiagramParseContextClassDocument(Uint16List source_a, int source_o, int source_n, Uint16List text_a, int text_o, int text_n, List<ClassToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, ClassDocument document) {
		int t8098_o = text_o;
		int t8099_n = text_n;
		this.text_a = text_a;
		this._text_o = t8098_o;
		this._text_n = t8099_n;
		int t8100_o = source_o;
		int t8101_n = source_n;
		this.source_a = source_a;
		this._source_o = t8100_o;
		this._source_n = t8101_n;
		this._bodyStart = context.bodyStart;
		int t8102_o = tokens_o;
		int t8103_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t8102_o;
		this._tokens_n = t8103_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	ClassParser();

	ClassParser._copy(ClassParser other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
		this._bodyStart = other._bodyStart;
		this.tokens_a = other.tokens_a;
		this._tokens_o = other._tokens_o;
		this._tokens_n = other._tokens_n;
		this._document = other._document;
		this._guard = other._guard.copy();
		this._cursor = other._cursor.copy();
		this._sourceCursor = other._sourceCursor.copy();
		this._bodyLine = other._bodyLine;
		this._at = other._at;
		this._depth = other._depth;
		this._expected = other._expected;
		this._errorAt = other._errorAt;
		this._ids = other._ids.copy();
		this._scratch = other._scratch.copy();
		this._name = other._name.copy();
	}

	ClassParser copy() {
		return ClassParser._copy(this);
	}

	static ClassDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<ClassToken> tokens = PooledList<ClassToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t8108_p = text.asSpan();
			Uint16List t8105_a = text._items ?? emptyU16;
			int t8106_o = t8108_p ~/ 67108864;
			int t8107_n = t8108_p % 67108864;
			ClassLexer.lex(t8105_a, t8106_o, t8107_n, tokens);
			ClassDocument document = ClassDocument();
			int t8112_p = text.asSpan();
			Uint16List t8109_a = text._items ?? emptyU16;
			int t8110_o = t8112_p ~/ 67108864;
			int t8111_n = t8112_p % 67108864;
			int t8116_p = tokens.asSpan();
			List<ClassToken?> t8113_a = tokens._items ?? (const <ClassToken?>[]);
			int t8114_o = t8116_p ~/ 67108864;
			int t8115_n = t8116_p % 67108864;
			ClassParser parser = ClassParser.ofCharSpanCharSpanClassTokenSpanDiagramParseContextClassDocument(source_a, source_o, source_n, t8109_a, t8110_o, t8111_n, t8113_a, t8114_o, t8115_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
			} finally {
				parser.dispose();
			}
			String? error = null;
			if (ClassData.mayFail(document) && ((error = ClassData.from(document, null).error) != null)) {
				(int, int) t8119_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
				int line = t8119_t.$1;
				int column = t8119_t.$2;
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
		this._scratch.dispose();
		this._name.dispose();
	}

	ClassToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	ClassToken take() {
		ClassToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	static bool isAlphaNum(int kind) {
		return ((kind == 53) || (kind == 45)) || (kind == 57);
	}

	static bool isRelationType(int kind) {
		return ((((kind == 39) || (kind == 36)) || (kind == 38)) || (kind == 37)) || (kind == 40);
	}

	static bool isLineType(int kind) {
		return (kind == 41) || (kind == 42);
	}

	bool parseStart() {
		if (this.peek != 4) {
			return this.fail("'CLASS_DIAGRAM'");
		}
		int t8123_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t8120_a = this.text_a;
		int t8121_o = t8123_p ~/ 67108864;
		int t8122_n = t8123_p % 67108864;
		this._document.keyword = String.fromCharCodes(t8120_a, t8121_o, t8121_o + t8122_n);
		if (this.peek != 3) {
			return this.fail("'NEWLINE'");
		}
		this.take();
		if (!this.parseStatements(this._document.statements)) {
			return false;
		}
		if (this.peek != 2) {
			return this.fail("'NEWLINE', 'EOF'");
		}
		this.take();
		return (this.peek == 0) || this.fail("end of input");
	}

	bool parseStatements(List<ClassStatement> statements) {
		while (true) {
			if (!this.parseStatement(statements)) {
				return false;
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
			if (this.peek != 3) {
				return true;
			}
			this.take();
			if (this.peek == 2) {
				return true;
			}
		}
	}

	bool parseStatement(List<ClassStatement> statements) {
		ClassToken token = this.current;
		int t8124_s = token.kind;
		if ((((t8124_s == 53) || (t8124_s == 45)) || (t8124_s == 57)) || (t8124_s == 34)) {
			return this.parseNameStatement(statements);
		} else if (t8124_s == 17) {
			return this.parseNamespace(statements);
		} else if (t8124_s == 21) {
			return this.parseClass(statements);
		} else if (t8124_s == 30) {
			{
				this.take();
				if (!ClassParser.isAlphaNum(this.peek)) {
					return this.fail("'ALPHA'");
				}
				int t8128_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8125_a = this.text_a;
				int t8126_o = t8128_p ~/ 67108864;
				int t8127_n = t8128_p % 67108864;
				String annotation = this.plain(t8125_a, t8126_o, t8127_n);
				if (this.peek != 31) {
					return this.fail("'ANNOTATION_END'");
				}
				this.take();
				String? name = null;
				if ((name = this.parseClassName()) == null) {
					return false;
				}
				statements.add(ClassAnnotation(annotation, name!));
				return true;
			}
		} else if (((t8124_s == 25) || (t8124_s == 26)) || (t8124_s == 27)) {
			return this.parseInteraction(statements);
		} else if (t8124_s == 15) {
			{
				this.take();
				if (this.peek != 53) {
					return this.fail("'ALPHA'");
				}
				int t8133_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8130_a = this.text_a;
				int t8131_o = t8133_p ~/ 67108864;
				int t8132_n = t8133_p % 67108864;
				String id = this.id(t8130_a, t8131_o, t8132_n);
				List<String> styles = <String>[];
				if (!this.parseStyles(styles)) {
					return false;
				}
				statements.add(ClassStyle(id, styles));
				return true;
			}
		} else if (t8124_s == 24) {
			{
				this.take();
				if (this.peek != 14) {
					return this.fail("'STR'");
				}
				int t8137_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8134_a = this.text_a;
				int t8135_o = t8137_p ~/ 67108864;
				int t8136_n = t8137_p % 67108864;
				String ids = this.plain(t8134_a, t8135_o, t8136_n);
				if (this.peek != 53) {
					return this.fail("'ALPHA'");
				}
				int t8141_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8138_a = this.text_a;
				int t8139_o = t8141_p ~/ 67108864;
				int t8140_n = t8141_p % 67108864;
				statements.add(ClassCssClass(ids, this.id(t8138_a, t8139_o, t8140_n)));
				return true;
			}
		} else if ((t8124_s == 28) || (t8124_s == 29)) {
			return this.parseNote(statements);
		} else if (t8124_s == 16) {
			{
				this.take();
				if (this.peek != 53) {
					return this.fail("'ALPHA'");
				}
				int t8145_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8142_a = this.text_a;
				int t8143_o = t8145_p ~/ 67108864;
				int t8144_n = t8145_p % 67108864;
				List<String> names = <String>[this.id(t8142_a, t8143_o, t8144_n)];
				while (this.peek == 49) {
					this.take();
					if (this.peek != 53) {
						return this.fail("'ALPHA'");
					}
					int t8149_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t8146_a = this.text_a;
					int t8147_o = t8149_p ~/ 67108864;
					int t8148_n = t8149_p % 67108864;
					names.add(this.id(t8146_a, t8147_o, t8148_n));
				}
				List<String> styles = <String>[];
				if (!this.parseStyles(styles)) {
					return false;
				}
				statements.add(ClassStyleDefinition(names, styles));
				return true;
			}
		} else if (t8124_s == 5) {
			this.take();
			int t8150_s;
			statements.add(ClassDirection(((t8150_s = token.direction) == 0) ? "TB" : ((t8150_s == 1) ? "BT" : ((t8150_s == 2) ? "RL" : "LR"))));
			return true;
		} else if (t8124_s == 6) {
			this.take();
			if (this.peek != 7) {
				return this.fail("'acc_title_value'");
			}
			int t8154_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8151_a = this.text_a;
			int t8152_o = t8154_p ~/ 67108864;
			int t8153_n = t8154_p % 67108864;
			int t8158_p = ClassLexer.trim(t8151_a, t8152_o, t8153_n);
			Uint16List t8155_a = t8151_a;
			int t8156_o = t8158_p ~/ 67108864;
			int t8157_n = t8158_p % 67108864;
			this._document.accessibilityTitle = this.plain(t8155_a, t8156_o, t8157_n);
			return true;
		} else if (t8124_s == 8) {
			this.take();
			if (this.peek != 9) {
				return this.fail("'acc_descr_value'");
			}
			int t8162_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8159_a = this.text_a;
			int t8160_o = t8162_p ~/ 67108864;
			int t8161_n = t8162_p % 67108864;
			int t8166_p = ClassLexer.trim(t8159_a, t8160_o, t8161_n);
			Uint16List t8163_a = t8159_a;
			int t8164_o = t8166_p ~/ 67108864;
			int t8165_n = t8166_p % 67108864;
			this._document.accessibilityDescription = this.plain(t8163_a, t8164_o, t8165_n);
			return true;
		} else if (t8124_s == 10) {
			int t8170_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8167_a = this.text_a;
			int t8168_o = t8170_p ~/ 67108864;
			int t8169_n = t8170_p % 67108864;
			int t8174_p = ClassLexer.trim(t8167_a, t8168_o, t8169_n);
			Uint16List t8171_a = t8167_a;
			int t8172_o = t8174_p ~/ 67108864;
			int t8173_n = t8174_p % 67108864;
			this._document.accessibilityDescription = this.plain(t8171_a, t8172_o, t8173_n);
			return true;
		} else {
			return this.fail(null);
		}
	}

	bool parseNameStatement(List<ClassStatement> statements) {
		String? from = null;
		if ((from = this.parseClassName()) == null) {
			return false;
		}
		if (this.peek == 43) {
			ClassToken label = this.take();
			String member = this.cleanupLabel(label);
			ClassMemberStatement t8176_new = ClassMemberStatement(from!);
			t8176_new.member = member;
			t8176_new.memberPosition = member.contains(String.fromCharCode(60)) ? this.position(member, 0, label.start) : null;
			statements.add(t8176_new);
			return true;
		}
		int t8177_p;
		if ((!((((t8177_p = this.peek) == 14) || (t8177_p == 41)) || (t8177_p == 42))) && (!ClassParser.isRelationType(this.peek))) {
			statements.add(ClassMemberStatement(from!));
			return true;
		}
		String? t8182_c;
		if (this.peek == 14) {
			int t8181_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8178_a = this.text_a;
			int t8179_o = t8181_p ~/ 67108864;
			int t8180_n = t8181_p % 67108864;
			t8182_c = this.plain(t8178_a, t8179_o, t8180_n);
		} else {
			t8182_c = null;
		}
		String? fromCardinality = t8182_c;
		int fromEnd = ClassParser.isRelationType(this.peek) ? ClassParser.end(this.take().kind) : 0;
		if (!ClassParser.isLineType(this.peek)) {
			return this.fail("'LINE', 'DOTTED_LINE'");
		}
		int line = (this.take().kind == 42) ? 1 : 0;
		int toEnd = ClassParser.isRelationType(this.peek) ? ClassParser.end(this.take().kind) : 0;
		String? t8187_c;
		if (this.peek == 14) {
			int t8186_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8183_a = this.text_a;
			int t8184_o = t8186_p ~/ 67108864;
			int t8185_n = t8186_p % 67108864;
			t8187_c = this.plain(t8183_a, t8184_o, t8185_n);
		} else {
			t8187_c = null;
		}
		String? toCardinality = t8187_c;
		String? to = null;
		if ((to = this.parseClassName()) == null) {
			return false;
		}
		ClassRelation t8189_new = ClassRelation(from!, to!);
		t8189_new.fromEnd = fromEnd;
		t8189_new.toEnd = toEnd;
		t8189_new.line = line;
		t8189_new.fromCardinality = fromCardinality;
		t8189_new.toCardinality = toCardinality;
		t8189_new.label = (this.peek == 43) ? this.cleanupLabel(this.take()) : null;
		statements.add(t8189_new);
		return true;
	}

	static int end(int kind) {
		return (kind == 39) ? 1 : ((kind == 36) ? 2 : ((kind == 38) ? 3 : ((kind == 37) ? 4 : 5)));
	}

	bool parseNamespace(List<ClassStatement> statements) {
		this.take();
		String? name = null;
		if ((name = this.parseName(false)) == null) {
			return false;
		}
		ClassNamespace space = ClassNamespace(name!);
		if (this.peek == 54) {
			String? label = null;
			if ((label = this.parseClassLabel()) == null) {
				return false;
			}
			space.label = label!;
		}
		if (this.peek != 18) {
			return this.fail("'STRUCT_START'");
		}
		this.take();
		if (this.peek == 3) {
			this.take();
		}
		this._depth++;
		this._guard.depth(this._depth, this._cursor);
		while (true) {
			int t8192_s = this.peek;
			if (t8192_s == 21) {
				if (!this.parseClass(space.statements)) {
					return false;
				}
			} else if ((t8192_s == 28) || (t8192_s == 29)) {
				if (!this.parseNote(space.statements)) {
					return false;
				}
			} else if (t8192_s == 17) {
				if (!this.parseNamespace(space.statements)) {
					return false;
				}
			} else {
				return this.fail("'CLASS', 'NOTE', 'NAMESPACE'");
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
			if (this.peek != 3) {
				break;
			}
			this.take();
			if (this.peek == 19) {
				break;
			}
		}
		if (this.peek != 19) {
			return this.fail("'STRUCT_STOP'");
		}
		this.take();
		this._depth--;
		statements.add(space);
		return true;
	}

	bool parseClass(List<ClassStatement> statements) {
		this.take();
		String? name = null;
		if ((name = this.parseClassName()) == null) {
			return false;
		}
		ClassDefinition definition = ClassDefinition(name!);
		if (this.peek == 54) {
			String? label = null;
			if ((label = this.parseClassLabel()) == null) {
				return false;
			}
			definition.label = label!;
		}
		bool membersRequired = false;
		if (this.peek == 44) {
			this.take();
			if (!ClassParser.isAlphaNum(this.peek)) {
				return this.fail("'ALPHA'");
			}
			int t8198_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8195_a = this.text_a;
			int t8196_o = t8198_p ~/ 67108864;
			int t8197_n = t8198_p % 67108864;
			definition.cssClass = this.plain(t8195_a, t8196_o, t8197_n);
			membersRequired = true;
		} else if (this.peek == 30) {
			this.take();
			if (!ClassParser.isAlphaNum(this.peek)) {
				return this.fail("'ALPHA'");
			}
			int t8202_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8199_a = this.text_a;
			int t8200_o = t8202_p ~/ 67108864;
			int t8201_n = t8202_p % 67108864;
			definition.annotation = this.plain(t8199_a, t8200_o, t8201_n);
			if (this.peek != 31) {
				return this.fail("'ANNOTATION_END'");
			}
			this.take();
		}
		if (this.peek == 18) {
			this.take();
			List<String> members = <String>[];
			int start = this._at;
			while (this.peek == 23) {
				ClassToken token = this.take();
				int t8206_p = token.text(this.text_a, this._text_o, this._text_n);
				Uint16List t8203_a = this.text_a;
				int t8204_o = t8206_p ~/ 67108864;
				int t8205_n = t8206_p % 67108864;
				int member_p = ClassLexer.trim(t8203_a, t8204_o, t8205_n);
				Uint16List member_a = t8203_a;
				int member_o = member_p ~/ 67108864;
				int member_n = member_p % 67108864;
				if (member_n > 0) {
					String text = this.plain(member_a, member_o, member_n);
					members.add(text);
					if (text.contains(String.fromCharCode(60))) {
						(definition.memberPositions = definition.memberPositions ?? (<ClassMemberPosition>[])).add(this.position(text, members.length - 1, token.start));
					}
				}
			}
			if (membersRequired && (this._at == start)) {
				return this.fail("'MEMBER'");
			}
			if (this.peek != 19) {
				return this.fail("'STRUCT_STOP', 'MEMBER'");
			}
			this.take();
			definition.members = members;
		}
		statements.add(definition);
		return true;
	}

	String? parseClassLabel() {
		this.take();
		if (this.peek != 14) {
			this.fail("'STR'");
			return null;
		}
		int t8210_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t8207_a = this.text_a;
		int t8208_o = t8210_p ~/ 67108864;
		int t8209_n = t8210_p % 67108864;
		String label = this.plain(t8207_a, t8208_o, t8209_n);
		if (this.peek != 55) {
			this.fail("'SQE'");
			return null;
		}
		this.take();
		return label;
	}

	bool parseNote(List<ClassStatement> statements) {
		String? name = null;
		if ((this.take().kind == 28) && ((name = this.parseClassName()) == null)) {
			return false;
		}
		if (this.peek != 14) {
			return this.fail("'STR'");
		}
		int t8214_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t8211_a = this.text_a;
		int t8212_o = t8214_p ~/ 67108864;
		int t8213_n = t8214_p % 67108864;
		ClassNote t8215_new = ClassNote(this.plain(t8211_a, t8212_o, t8213_n));
		t8215_new.className = name;
		statements.add(t8215_new);
		return true;
	}

	bool parseInteraction(List<ClassStatement> statements) {
		int keyword = this.take().kind;
		String? name = null;
		if ((name = this.parseClassName()) == null) {
			return false;
		}
		ClassInteraction interaction;
		if (keyword == 25) {
			if (this.peek != 14) {
				return this.fail("'STR'");
			}
			int t8220_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8217_a = this.text_a;
			int t8218_o = t8220_p ~/ 67108864;
			int t8219_n = t8220_p % 67108864;
			interaction = ClassInteraction(0, name!, this.plain(t8217_a, t8218_o, t8219_n));
			if (this.peek == 14) {
				int t8224_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8221_a = this.text_a;
				int t8222_o = t8224_p ~/ 67108864;
				int t8223_n = t8224_p % 67108864;
				interaction.tooltip = this.plain(t8221_a, t8222_o, t8223_n);
			}
		} else if (keyword == 26) {
			if (this.peek != 14) {
				return this.fail("'STR'");
			}
			int t8228_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8225_a = this.text_a;
			int t8226_o = t8228_p ~/ 67108864;
			int t8227_n = t8228_p % 67108864;
			interaction = ClassInteraction(1, name!, this.plain(t8225_a, t8226_o, t8227_n));
			this.linkTail(interaction);
		} else {
			if (this.peek == 12) {
				int t8232_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8229_a = this.text_a;
				int t8230_o = t8232_p ~/ 67108864;
				int t8231_n = t8232_p % 67108864;
				interaction = ClassInteraction(2, name!, this.plain(t8229_a, t8230_o, t8231_n));
				if (this.peek == 13) {
					int t8236_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t8233_a = this.text_a;
					int t8234_o = t8236_p ~/ 67108864;
					int t8235_n = t8236_p % 67108864;
					interaction.arguments_ = this.plain(t8233_a, t8234_o, t8235_n);
				}
				if (this.peek == 14) {
					int t8240_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t8237_a = this.text_a;
					int t8238_o = t8240_p ~/ 67108864;
					int t8239_n = t8240_p % 67108864;
					interaction.tooltip = this.plain(t8237_a, t8238_o, t8239_n);
				}
			} else {
				if (this.peek != 32) {
					return this.fail("'CALLBACK_NAME', 'HREF'");
				}
				this.take();
				if (this.peek != 14) {
					return this.fail("'STR'");
				}
				int t8244_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8241_a = this.text_a;
				int t8242_o = t8244_p ~/ 67108864;
				int t8243_n = t8244_p % 67108864;
				interaction = ClassInteraction(3, name!, this.plain(t8241_a, t8242_o, t8243_n));
				this.linkTail(interaction);
			}
		}
		statements.add(interaction);
		return true;
	}

	void linkTail(ClassInteraction interaction) {
		if (this.peek == 14) {
			int t8248_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8245_a = this.text_a;
			int t8246_o = t8248_p ~/ 67108864;
			int t8247_n = t8248_p % 67108864;
			interaction.tooltip = this.plain(t8245_a, t8246_o, t8247_n);
		}
		if (this.peek == 35) {
			int t8252_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8249_a = this.text_a;
			int t8250_o = t8252_p ~/ 67108864;
			int t8251_n = t8252_p % 67108864;
			interaction.linkTarget = this.id(t8249_a, t8250_o, t8251_n);
		}
	}

	bool parseStyles(List<String> styles) {
		while (true) {
			this._name.truncate(0);
			int start = this._at;
			int t8253_p;
			while ((((((((t8253_p = this.peek) == 53) || (t8253_p == 48)) || (t8253_p == 58)) || (t8253_p == 50)) || (t8253_p == 15)) || (t8253_p == 51)) || (t8253_p == 43)) {
				int t8257_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8254_a = this.text_a;
				int t8255_o = t8257_p ~/ 67108864;
				int t8256_n = t8257_p % 67108864;
				this._name.addRange(t8254_a, t8255_o, t8256_n);
			}
			if (this._at == start) {
				return this.fail("'ALPHA', 'COLON', 'SPACE', 'BRKT', 'STYLE', 'PCT', 'LABEL'");
			}
			int t8261_p = this._name.asSpan();
			Uint16List t8258_a = this._name._items ?? emptyU16;
			int t8259_o = t8261_p ~/ 67108864;
			int t8260_n = t8261_p % 67108864;
			styles.add(this.plain(t8258_a, t8259_o, t8260_n));
			if (this.peek != 49) {
				return true;
			}
			this.take();
		}
	}

	String? parseClassName() {
		return this.parseName(true);
	}

	String? parseName(bool generic) {
		this._name.truncate(0);
		while (true) {
			if (this.peek == 34) {
				int t8265_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8262_a = this.text_a;
				int t8263_o = t8265_p ~/ 67108864;
				int t8264_n = t8265_p % 67108864;
				this._name.addRange(t8262_a, t8263_o, t8264_n);
				break;
			}
			if (!ClassParser.isAlphaNum(this.peek)) {
				this.fail("'ALPHA', 'BQUOTE_STR'");
				return null;
			}
			int t8269_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8266_a = this.text_a;
			int t8267_o = t8269_p ~/ 67108864;
			int t8268_n = t8269_p % 67108864;
			this._name.addRange(t8266_a, t8267_o, t8268_n);
			if (this.peek == 46) {
				this.take();
				this._name.add(46);
				continue;
			}
			if ((!ClassParser.isAlphaNum(this.peek)) && (this.peek != 34)) {
				break;
			}
		}
		if (generic && (this.peek == 33)) {
			this._name.add(126);
			int t8273_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8270_a = this.text_a;
			int t8271_o = t8273_p ~/ 67108864;
			int t8272_n = t8273_p % 67108864;
			this._name.addRange(t8270_a, t8271_o, t8272_n);
			this._name.add(126);
		}
		int t8277_p = this._name.asSpan();
		Uint16List t8274_a = this._name._items ?? emptyU16;
		int t8275_o = t8277_p ~/ 67108864;
		int t8276_n = t8277_p % 67108864;
		return this.id(t8274_a, t8275_o, t8276_n);
	}

	String cleanupLabel(ClassToken token) {
		int t8281_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t8278_a = this.text_a;
		int t8279_o = t8281_p ~/ 67108864;
		int t8280_n = t8281_p % 67108864;
		int t8285_p = ClassLexer.trim(t8278_a, t8279_o + 1, t8280_n - 1);
		Uint16List t8282_a = t8278_a;
		int t8283_o = t8285_p ~/ 67108864;
		int t8284_n = t8285_p % 67108864;
		return this.plain(t8282_a, t8283_o, t8284_n);
	}

	ClassMemberPosition position(String member, int index, int offset) {
		this._cursor.advance(math.min(offset, this._text_n) - this._cursor.position);
		if (this._bodyLine == 0) {
			this._sourceCursor = SourceCursor.ofCharSpan(this.source_a, this._source_o, this._source_n);
			this._sourceCursor.advance(this._bodyStart);
			this._bodyLine = this._sourceCursor.line;
		}
		int line = (this._cursor.line + this._bodyLine) - 1;
		while ((this._sourceCursor.line < line) && (!this._sourceCursor.isAtEnd)) {
			int t8289_p = this._sourceCursor.remaining;
			Uint16List t8286_a = this._sourceCursor.source_a;
			int t8287_o = t8289_p ~/ 67108864;
			int t8288_n = t8289_p % 67108864;
			int lineBreak = CharSpan.indexOfAnyCharSpanCharChar(t8286_a, t8287_o, t8288_n, 13, 10);
			if (lineBreak < 0) {
				int t8293_p = this._sourceCursor.remaining;
				Uint16List t8290_a = this._sourceCursor.source_a;
				int t8291_o = t8293_p ~/ 67108864;
				int t8292_n = t8293_p % 67108864;
				this._sourceCursor.advance(t8292_n);
				break;
			}
			this._sourceCursor.advance(lineBreak);
			this._sourceCursor.skipLineBreak();
		}
		int t8297_p = this._sourceCursor.remaining;
		Uint16List t8294_a = this._sourceCursor.source_a;
		int t8295_o = t8297_p ~/ 67108864;
		int t8296_n = t8297_p % 67108864;
		int at = CharSpan.indexOf(t8294_a, t8295_o, t8296_n, chars(member), 0, member.length);
		if (at < 0) {
			return ClassMemberPosition.ofStringIntIntInt(member, index, line, this._cursor.column);
		}
		this._sourceCursor.advance(at);
		ClassMemberPosition position = ClassMemberPosition.ofStringIntIntInt(member, index, this._sourceCursor.line, this._sourceCursor.column);
		this._sourceCursor.advance(member.length);
		return position;
	}

	String id(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return this._ids.getItem(this._ids.getOrAddCharSpan(text_a, text_o, text_n));
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t8301_p = this._scratch.asSpan();
		Uint16List t8298_a = this._scratch._items ?? emptyU16;
		int t8299_o = t8301_p ~/ 67108864;
		int t8300_n = t8301_p % 67108864;
		return this._ids.getItem(this._ids.getOrAddCharSpan(t8298_a, t8299_o, t8300_n));
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t8305_p = this._scratch.asSpan();
		Uint16List t8302_a = this._scratch._items ?? emptyU16;
		int t8303_o = t8305_p ~/ 67108864;
		int t8304_n = t8305_p % 67108864;
		return String.fromCharCodes(t8302_a, t8303_o, t8303_o + t8304_n);
	}

	bool fail(String? expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected ?? "";
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		ClassToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t8306_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t8306_t.$1;
		int column = t8306_t.$2;
		(int, int) t8307_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t8307_t.$1;
		String? t8308_p = null;
		String message = (token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t8308_p = this._expected) != null) && (t8308_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58]), <String?>["End", "Error", "Eof", "Newline", "ClassDiagram", "Direction", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "EdgeState", "CallbackName", "CallbackArgs", "Str", "Style", "ClassDef", "Namespace", "StructStart", "StructStop", "EofInStruct", "Class", "OpenInStruct", "Member", "CssClass", "Callback", "Link", "Click", "NoteFor", "Note", "AnnotationStart", "AnnotationEnd", "Href", "GenericType", "BquoteStr", "LinkTarget", "Extension", "Dependency", "Composition", "Aggregation", "Lollipop", "Line", "DottedLine", "Label", "StyleSeparator", "Minus", "Dot", "Plus", "Colon", "Comma", "Brkt", "Pct", "Equals", "Alpha", "Sqs", "Sqe", "Punctuation", "UnicodeText", "Space"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t8310_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t8310_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
