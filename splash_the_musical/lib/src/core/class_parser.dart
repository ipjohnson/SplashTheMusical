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
		int t8046_o = text_o;
		int t8047_n = text_n;
		this.text_a = text_a;
		this._text_o = t8046_o;
		this._text_n = t8047_n;
		int t8048_o = source_o;
		int t8049_n = source_n;
		this.source_a = source_a;
		this._source_o = t8048_o;
		this._source_n = t8049_n;
		this._bodyStart = context.bodyStart;
		int t8050_o = tokens_o;
		int t8051_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t8050_o;
		this._tokens_n = t8051_n;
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
			int t8056_p = text.asSpan();
			Uint16List t8053_a = text._items ?? emptyU16;
			int t8054_o = t8056_p ~/ 67108864;
			int t8055_n = t8056_p % 67108864;
			ClassLexer.lex(t8053_a, t8054_o, t8055_n, tokens);
			ClassDocument document = ClassDocument();
			int t8060_p = text.asSpan();
			Uint16List t8057_a = text._items ?? emptyU16;
			int t8058_o = t8060_p ~/ 67108864;
			int t8059_n = t8060_p % 67108864;
			int t8064_p = tokens.asSpan();
			List<ClassToken?> t8061_a = tokens._items ?? (const <ClassToken?>[]);
			int t8062_o = t8064_p ~/ 67108864;
			int t8063_n = t8064_p % 67108864;
			ClassParser parser = ClassParser.ofCharSpanCharSpanClassTokenSpanDiagramParseContextClassDocument(source_a, source_o, source_n, t8057_a, t8058_o, t8059_n, t8061_a, t8062_o, t8063_n, context, document);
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
				(int, int) t8067_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
				int line = t8067_t.$1;
				int column = t8067_t.$2;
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
		int t8071_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t8068_a = this.text_a;
		int t8069_o = t8071_p ~/ 67108864;
		int t8070_n = t8071_p % 67108864;
		this._document.keyword = String.fromCharCodes(t8068_a, t8069_o, t8069_o + t8070_n);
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
		int t8072_s = token.kind;
		if ((((t8072_s == 53) || (t8072_s == 45)) || (t8072_s == 57)) || (t8072_s == 34)) {
			return this.parseNameStatement(statements);
		} else if (t8072_s == 17) {
			return this.parseNamespace(statements);
		} else if (t8072_s == 21) {
			return this.parseClass(statements);
		} else if (t8072_s == 30) {
			{
				this.take();
				if (!ClassParser.isAlphaNum(this.peek)) {
					return this.fail("'ALPHA'");
				}
				int t8076_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8073_a = this.text_a;
				int t8074_o = t8076_p ~/ 67108864;
				int t8075_n = t8076_p % 67108864;
				String annotation = this.plain(t8073_a, t8074_o, t8075_n);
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
		} else if (((t8072_s == 25) || (t8072_s == 26)) || (t8072_s == 27)) {
			return this.parseInteraction(statements);
		} else if (t8072_s == 15) {
			{
				this.take();
				if (this.peek != 53) {
					return this.fail("'ALPHA'");
				}
				int t8081_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8078_a = this.text_a;
				int t8079_o = t8081_p ~/ 67108864;
				int t8080_n = t8081_p % 67108864;
				String id = this.id(t8078_a, t8079_o, t8080_n);
				List<String> styles = <String>[];
				if (!this.parseStyles(styles)) {
					return false;
				}
				statements.add(ClassStyle(id, styles));
				return true;
			}
		} else if (t8072_s == 24) {
			{
				this.take();
				if (this.peek != 14) {
					return this.fail("'STR'");
				}
				int t8085_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8082_a = this.text_a;
				int t8083_o = t8085_p ~/ 67108864;
				int t8084_n = t8085_p % 67108864;
				String ids = this.plain(t8082_a, t8083_o, t8084_n);
				if (this.peek != 53) {
					return this.fail("'ALPHA'");
				}
				int t8089_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8086_a = this.text_a;
				int t8087_o = t8089_p ~/ 67108864;
				int t8088_n = t8089_p % 67108864;
				statements.add(ClassCssClass(ids, this.id(t8086_a, t8087_o, t8088_n)));
				return true;
			}
		} else if ((t8072_s == 28) || (t8072_s == 29)) {
			return this.parseNote(statements);
		} else if (t8072_s == 16) {
			{
				this.take();
				if (this.peek != 53) {
					return this.fail("'ALPHA'");
				}
				int t8093_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8090_a = this.text_a;
				int t8091_o = t8093_p ~/ 67108864;
				int t8092_n = t8093_p % 67108864;
				List<String> names = <String>[this.id(t8090_a, t8091_o, t8092_n)];
				while (this.peek == 49) {
					this.take();
					if (this.peek != 53) {
						return this.fail("'ALPHA'");
					}
					int t8097_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t8094_a = this.text_a;
					int t8095_o = t8097_p ~/ 67108864;
					int t8096_n = t8097_p % 67108864;
					names.add(this.id(t8094_a, t8095_o, t8096_n));
				}
				List<String> styles = <String>[];
				if (!this.parseStyles(styles)) {
					return false;
				}
				statements.add(ClassStyleDefinition(names, styles));
				return true;
			}
		} else if (t8072_s == 5) {
			this.take();
			int t8098_s;
			statements.add(ClassDirection(((t8098_s = token.direction) == 0) ? "TB" : ((t8098_s == 1) ? "BT" : ((t8098_s == 2) ? "RL" : "LR"))));
			return true;
		} else if (t8072_s == 6) {
			this.take();
			if (this.peek != 7) {
				return this.fail("'acc_title_value'");
			}
			int t8102_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8099_a = this.text_a;
			int t8100_o = t8102_p ~/ 67108864;
			int t8101_n = t8102_p % 67108864;
			int t8106_p = ClassLexer.trim(t8099_a, t8100_o, t8101_n);
			Uint16List t8103_a = t8099_a;
			int t8104_o = t8106_p ~/ 67108864;
			int t8105_n = t8106_p % 67108864;
			this._document.accessibilityTitle = this.plain(t8103_a, t8104_o, t8105_n);
			return true;
		} else if (t8072_s == 8) {
			this.take();
			if (this.peek != 9) {
				return this.fail("'acc_descr_value'");
			}
			int t8110_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8107_a = this.text_a;
			int t8108_o = t8110_p ~/ 67108864;
			int t8109_n = t8110_p % 67108864;
			int t8114_p = ClassLexer.trim(t8107_a, t8108_o, t8109_n);
			Uint16List t8111_a = t8107_a;
			int t8112_o = t8114_p ~/ 67108864;
			int t8113_n = t8114_p % 67108864;
			this._document.accessibilityDescription = this.plain(t8111_a, t8112_o, t8113_n);
			return true;
		} else if (t8072_s == 10) {
			int t8118_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8115_a = this.text_a;
			int t8116_o = t8118_p ~/ 67108864;
			int t8117_n = t8118_p % 67108864;
			int t8122_p = ClassLexer.trim(t8115_a, t8116_o, t8117_n);
			Uint16List t8119_a = t8115_a;
			int t8120_o = t8122_p ~/ 67108864;
			int t8121_n = t8122_p % 67108864;
			this._document.accessibilityDescription = this.plain(t8119_a, t8120_o, t8121_n);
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
			ClassMemberStatement t8124_new = ClassMemberStatement(from!);
			t8124_new.member = member;
			t8124_new.memberPosition = member.contains(String.fromCharCode(60)) ? this.position(member, 0, label.start) : null;
			statements.add(t8124_new);
			return true;
		}
		int t8125_p;
		if ((!((((t8125_p = this.peek) == 14) || (t8125_p == 41)) || (t8125_p == 42))) && (!ClassParser.isRelationType(this.peek))) {
			statements.add(ClassMemberStatement(from!));
			return true;
		}
		String? t8130_c;
		if (this.peek == 14) {
			int t8129_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8126_a = this.text_a;
			int t8127_o = t8129_p ~/ 67108864;
			int t8128_n = t8129_p % 67108864;
			t8130_c = this.plain(t8126_a, t8127_o, t8128_n);
		} else {
			t8130_c = null;
		}
		String? fromCardinality = t8130_c;
		int fromEnd = ClassParser.isRelationType(this.peek) ? ClassParser.end(this.take().kind) : 0;
		if (!ClassParser.isLineType(this.peek)) {
			return this.fail("'LINE', 'DOTTED_LINE'");
		}
		int line = (this.take().kind == 42) ? 1 : 0;
		int toEnd = ClassParser.isRelationType(this.peek) ? ClassParser.end(this.take().kind) : 0;
		String? t8135_c;
		if (this.peek == 14) {
			int t8134_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8131_a = this.text_a;
			int t8132_o = t8134_p ~/ 67108864;
			int t8133_n = t8134_p % 67108864;
			t8135_c = this.plain(t8131_a, t8132_o, t8133_n);
		} else {
			t8135_c = null;
		}
		String? toCardinality = t8135_c;
		String? to = null;
		if ((to = this.parseClassName()) == null) {
			return false;
		}
		ClassRelation t8137_new = ClassRelation(from!, to!);
		t8137_new.fromEnd = fromEnd;
		t8137_new.toEnd = toEnd;
		t8137_new.line = line;
		t8137_new.fromCardinality = fromCardinality;
		t8137_new.toCardinality = toCardinality;
		t8137_new.label = (this.peek == 43) ? this.cleanupLabel(this.take()) : null;
		statements.add(t8137_new);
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
			int t8140_s = this.peek;
			if (t8140_s == 21) {
				if (!this.parseClass(space.statements)) {
					return false;
				}
			} else if ((t8140_s == 28) || (t8140_s == 29)) {
				if (!this.parseNote(space.statements)) {
					return false;
				}
			} else if (t8140_s == 17) {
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
			int t8146_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8143_a = this.text_a;
			int t8144_o = t8146_p ~/ 67108864;
			int t8145_n = t8146_p % 67108864;
			definition.cssClass = this.plain(t8143_a, t8144_o, t8145_n);
			membersRequired = true;
		} else if (this.peek == 30) {
			this.take();
			if (!ClassParser.isAlphaNum(this.peek)) {
				return this.fail("'ALPHA'");
			}
			int t8150_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8147_a = this.text_a;
			int t8148_o = t8150_p ~/ 67108864;
			int t8149_n = t8150_p % 67108864;
			definition.annotation = this.plain(t8147_a, t8148_o, t8149_n);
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
				int t8154_p = token.text(this.text_a, this._text_o, this._text_n);
				Uint16List t8151_a = this.text_a;
				int t8152_o = t8154_p ~/ 67108864;
				int t8153_n = t8154_p % 67108864;
				int member_p = ClassLexer.trim(t8151_a, t8152_o, t8153_n);
				Uint16List member_a = t8151_a;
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
		int t8158_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t8155_a = this.text_a;
		int t8156_o = t8158_p ~/ 67108864;
		int t8157_n = t8158_p % 67108864;
		String label = this.plain(t8155_a, t8156_o, t8157_n);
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
		int t8162_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t8159_a = this.text_a;
		int t8160_o = t8162_p ~/ 67108864;
		int t8161_n = t8162_p % 67108864;
		ClassNote t8163_new = ClassNote(this.plain(t8159_a, t8160_o, t8161_n));
		t8163_new.className = name;
		statements.add(t8163_new);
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
			int t8168_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8165_a = this.text_a;
			int t8166_o = t8168_p ~/ 67108864;
			int t8167_n = t8168_p % 67108864;
			interaction = ClassInteraction(0, name!, this.plain(t8165_a, t8166_o, t8167_n));
			if (this.peek == 14) {
				int t8172_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8169_a = this.text_a;
				int t8170_o = t8172_p ~/ 67108864;
				int t8171_n = t8172_p % 67108864;
				interaction.tooltip = this.plain(t8169_a, t8170_o, t8171_n);
			}
		} else if (keyword == 26) {
			if (this.peek != 14) {
				return this.fail("'STR'");
			}
			int t8176_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8173_a = this.text_a;
			int t8174_o = t8176_p ~/ 67108864;
			int t8175_n = t8176_p % 67108864;
			interaction = ClassInteraction(1, name!, this.plain(t8173_a, t8174_o, t8175_n));
			this.linkTail(interaction);
		} else {
			if (this.peek == 12) {
				int t8180_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8177_a = this.text_a;
				int t8178_o = t8180_p ~/ 67108864;
				int t8179_n = t8180_p % 67108864;
				interaction = ClassInteraction(2, name!, this.plain(t8177_a, t8178_o, t8179_n));
				if (this.peek == 13) {
					int t8184_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t8181_a = this.text_a;
					int t8182_o = t8184_p ~/ 67108864;
					int t8183_n = t8184_p % 67108864;
					interaction.arguments_ = this.plain(t8181_a, t8182_o, t8183_n);
				}
				if (this.peek == 14) {
					int t8188_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t8185_a = this.text_a;
					int t8186_o = t8188_p ~/ 67108864;
					int t8187_n = t8188_p % 67108864;
					interaction.tooltip = this.plain(t8185_a, t8186_o, t8187_n);
				}
			} else {
				if (this.peek != 32) {
					return this.fail("'CALLBACK_NAME', 'HREF'");
				}
				this.take();
				if (this.peek != 14) {
					return this.fail("'STR'");
				}
				int t8192_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8189_a = this.text_a;
				int t8190_o = t8192_p ~/ 67108864;
				int t8191_n = t8192_p % 67108864;
				interaction = ClassInteraction(3, name!, this.plain(t8189_a, t8190_o, t8191_n));
				this.linkTail(interaction);
			}
		}
		statements.add(interaction);
		return true;
	}

	void linkTail(ClassInteraction interaction) {
		if (this.peek == 14) {
			int t8196_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8193_a = this.text_a;
			int t8194_o = t8196_p ~/ 67108864;
			int t8195_n = t8196_p % 67108864;
			interaction.tooltip = this.plain(t8193_a, t8194_o, t8195_n);
		}
		if (this.peek == 35) {
			int t8200_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8197_a = this.text_a;
			int t8198_o = t8200_p ~/ 67108864;
			int t8199_n = t8200_p % 67108864;
			interaction.linkTarget = this.id(t8197_a, t8198_o, t8199_n);
		}
	}

	bool parseStyles(List<String> styles) {
		while (true) {
			this._name.truncate(0);
			int start = this._at;
			int t8201_p;
			while ((((((((t8201_p = this.peek) == 53) || (t8201_p == 48)) || (t8201_p == 58)) || (t8201_p == 50)) || (t8201_p == 15)) || (t8201_p == 51)) || (t8201_p == 43)) {
				int t8205_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8202_a = this.text_a;
				int t8203_o = t8205_p ~/ 67108864;
				int t8204_n = t8205_p % 67108864;
				this._name.addRange(t8202_a, t8203_o, t8204_n);
			}
			if (this._at == start) {
				return this.fail("'ALPHA', 'COLON', 'SPACE', 'BRKT', 'STYLE', 'PCT', 'LABEL'");
			}
			int t8209_p = this._name.asSpan();
			Uint16List t8206_a = this._name._items ?? emptyU16;
			int t8207_o = t8209_p ~/ 67108864;
			int t8208_n = t8209_p % 67108864;
			styles.add(this.plain(t8206_a, t8207_o, t8208_n));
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
				int t8213_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t8210_a = this.text_a;
				int t8211_o = t8213_p ~/ 67108864;
				int t8212_n = t8213_p % 67108864;
				this._name.addRange(t8210_a, t8211_o, t8212_n);
				break;
			}
			if (!ClassParser.isAlphaNum(this.peek)) {
				this.fail("'ALPHA', 'BQUOTE_STR'");
				return null;
			}
			int t8217_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8214_a = this.text_a;
			int t8215_o = t8217_p ~/ 67108864;
			int t8216_n = t8217_p % 67108864;
			this._name.addRange(t8214_a, t8215_o, t8216_n);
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
			int t8221_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t8218_a = this.text_a;
			int t8219_o = t8221_p ~/ 67108864;
			int t8220_n = t8221_p % 67108864;
			this._name.addRange(t8218_a, t8219_o, t8220_n);
			this._name.add(126);
		}
		int t8225_p = this._name.asSpan();
		Uint16List t8222_a = this._name._items ?? emptyU16;
		int t8223_o = t8225_p ~/ 67108864;
		int t8224_n = t8225_p % 67108864;
		return this.id(t8222_a, t8223_o, t8224_n);
	}

	String cleanupLabel(ClassToken token) {
		int t8229_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t8226_a = this.text_a;
		int t8227_o = t8229_p ~/ 67108864;
		int t8228_n = t8229_p % 67108864;
		int t8233_p = ClassLexer.trim(t8226_a, t8227_o + 1, t8228_n - 1);
		Uint16List t8230_a = t8226_a;
		int t8231_o = t8233_p ~/ 67108864;
		int t8232_n = t8233_p % 67108864;
		return this.plain(t8230_a, t8231_o, t8232_n);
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
			int t8237_p = this._sourceCursor.remaining;
			Uint16List t8234_a = this._sourceCursor.source_a;
			int t8235_o = t8237_p ~/ 67108864;
			int t8236_n = t8237_p % 67108864;
			int lineBreak = CharSpan.indexOfAnyCharSpanCharChar(t8234_a, t8235_o, t8236_n, 13, 10);
			if (lineBreak < 0) {
				int t8241_p = this._sourceCursor.remaining;
				Uint16List t8238_a = this._sourceCursor.source_a;
				int t8239_o = t8241_p ~/ 67108864;
				int t8240_n = t8241_p % 67108864;
				this._sourceCursor.advance(t8240_n);
				break;
			}
			this._sourceCursor.advance(lineBreak);
			this._sourceCursor.skipLineBreak();
		}
		int t8245_p = this._sourceCursor.remaining;
		Uint16List t8242_a = this._sourceCursor.source_a;
		int t8243_o = t8245_p ~/ 67108864;
		int t8244_n = t8245_p % 67108864;
		int at = CharSpan.indexOf(t8242_a, t8243_o, t8244_n, chars(member), 0, member.length);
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
		int t8249_p = this._scratch.asSpan();
		Uint16List t8246_a = this._scratch._items ?? emptyU16;
		int t8247_o = t8249_p ~/ 67108864;
		int t8248_n = t8249_p % 67108864;
		return this._ids.getItem(this._ids.getOrAddCharSpan(t8246_a, t8247_o, t8248_n));
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t8253_p = this._scratch.asSpan();
		Uint16List t8250_a = this._scratch._items ?? emptyU16;
		int t8251_o = t8253_p ~/ 67108864;
		int t8252_n = t8253_p % 67108864;
		return String.fromCharCodes(t8250_a, t8251_o, t8251_o + t8252_n);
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
		(int, int) t8254_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t8254_t.$1;
		int column = t8254_t.$2;
		(int, int) t8255_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t8255_t.$1;
		String? t8256_p = null;
		String message = (token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t8256_p = this._expected) != null) && (t8256_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58]), <String?>["End", "Error", "Eof", "Newline", "ClassDiagram", "Direction", "AccTitle", "AccTitleValue", "AccDescr", "AccDescrValue", "AccDescrMultilineValue", "EdgeState", "CallbackName", "CallbackArgs", "Str", "Style", "ClassDef", "Namespace", "StructStart", "StructStop", "EofInStruct", "Class", "OpenInStruct", "Member", "CssClass", "Callback", "Link", "Click", "NoteFor", "Note", "AnnotationStart", "AnnotationEnd", "Href", "GenericType", "BquoteStr", "LinkTarget", "Extension", "Dependency", "Composition", "Aggregation", "Lollipop", "Line", "DottedLine", "Label", "StyleSeparator", "Minus", "Dot", "Plus", "Colon", "Comma", "Brkt", "Pct", "Equals", "Alpha", "Sqs", "Sqe", "Punctuation", "UnicodeText", "Space"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t8258_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t8258_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
