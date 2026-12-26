// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AgentflowParser {
	static const String Clickable = "clickable";
	static const int IdBufferLength = 128;
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<AgentflowToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late DiagramParseContext _context;
	late AgentflowDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _error = null;
	int _errorAt = 0;
	bool _expected = false;
	PooledStringTable _ids = PooledStringTable();
	PooledInts _nodeOf = PooledInts();
	PooledInts _edgeOf = PooledInts();
	PooledInts _flowOf = PooledInts();
	PooledInts _memberOf = PooledInts();
	PooledInts _seenIn = PooledInts();
	PooledList<bool> _global = PooledList<bool>();
	PooledInts _firstEdgeFrom = PooledInts();
	PooledInts _nextEdgeFrom = PooledInts();
	PooledInts _edgeEndIds = PooledInts();
	PooledList<AgentflowNode> _nodes = PooledList<AgentflowNode>();
	PooledList<AgentflowEdge> _edges = PooledList<AgentflowEdge>();
	PooledList<AgentflowFlow> _flows = PooledList<AgentflowFlow>();
	PooledList<AgentflowClass> _classes = PooledList<AgentflowClass>();
	PooledStringTable _classIds = PooledStringTable();
	PooledList<(String, String)> _tooltips = PooledList<(String, String)>();
	PooledList<String> _members = PooledList<String>();
	PooledInts _frames = PooledInts();
	PooledList<String?> _frameDirections = PooledList<String?>();
	PooledList<String> _statementIds = PooledList<String>();
	PooledInts _groups = PooledInts();
	PooledChars _scratch = PooledChars();
	int _flowCount = 0;
	int _stamp = 0;
	static const int MaxTextSize = 50000;

	AgentflowParser.ofCharSpanAgentflowTokenSpanDiagramParseContextAgentflowDocument(Uint16List text_a, int text_o, int text_n, List<AgentflowToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, AgentflowDocument document) {
		int t6218_o = text_o;
		int t6219_n = text_n;
		this.text_a = text_a;
		this._text_o = t6218_o;
		this._text_n = t6219_n;
		int t6220_o = tokens_o;
		int t6221_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t6220_o;
		this._tokens_n = t6221_n;
		this._context = context;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	AgentflowParser();

	AgentflowParser._copy(AgentflowParser other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this.tokens_a = other.tokens_a;
		this._tokens_o = other._tokens_o;
		this._tokens_n = other._tokens_n;
		this._context = other._context;
		this._document = other._document;
		this._guard = other._guard.copy();
		this._cursor = other._cursor.copy();
		this._at = other._at;
		this._error = other._error;
		this._errorAt = other._errorAt;
		this._expected = other._expected;
		this._ids = other._ids.copy();
		this._nodeOf = other._nodeOf.copy();
		this._edgeOf = other._edgeOf.copy();
		this._flowOf = other._flowOf.copy();
		this._memberOf = other._memberOf.copy();
		this._seenIn = other._seenIn.copy();
		this._global = other._global.copy();
		this._firstEdgeFrom = other._firstEdgeFrom.copy();
		this._nextEdgeFrom = other._nextEdgeFrom.copy();
		this._edgeEndIds = other._edgeEndIds.copy();
		this._nodes = other._nodes.copy();
		this._edges = other._edges.copy();
		this._flows = other._flows.copy();
		this._classes = other._classes.copy();
		this._classIds = other._classIds.copy();
		this._tooltips = other._tooltips.copy();
		this._members = other._members.copy();
		this._frames = other._frames.copy();
		this._frameDirections = other._frameDirections.copy();
		this._statementIds = other._statementIds.copy();
		this._groups = other._groups.copy();
		this._scratch = other._scratch.copy();
		this._flowCount = other._flowCount;
		this._stamp = other._stamp;
	}

	AgentflowParser copy() {
		return AgentflowParser._copy(this);
	}

	static AgentflowDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<AgentflowToken> tokens = PooledList<AgentflowToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, true, body_n <= 50000);
			int t6226_p = text.asSpan();
			Uint16List t6223_a = text._items ?? emptyU16;
			int t6224_o = t6226_p ~/ 67108864;
			int t6225_n = t6226_p % 67108864;
			int lexError = AgentflowLexer.lex(t6223_a, t6224_o, t6225_n, tokens);
			if (lexError >= 0) {
				tokens.add(AgentflowToken.ofAgentflowTokenKindIntInt(1, lexError, 0));
				tokens.add(AgentflowToken.ofAgentflowTokenKindIntInt(0, text.count, 0));
			}
			AgentflowDocument document = AgentflowDocument();
			int t6230_p = text.asSpan();
			Uint16List t6227_a = text._items ?? emptyU16;
			int t6228_o = t6230_p ~/ 67108864;
			int t6229_n = t6230_p % 67108864;
			int t6234_p = tokens.asSpan();
			List<AgentflowToken?> t6231_a = tokens._items ?? (const <AgentflowToken?>[]);
			int t6232_o = t6234_p ~/ 67108864;
			int t6233_n = t6234_p % 67108864;
			AgentflowParser parser = AgentflowParser.ofCharSpanAgentflowTokenSpanDiagramParseContextAgentflowDocument(t6227_a, t6228_o, t6229_n, t6231_a, t6232_o, t6233_n, context, document);
			try {
				if (parser.parseStart() && parser.finish()) {
					return document;
				}
				parser.report(source_a, source_o, source_n, context.bodyStart);
				return null;
			} finally {
				parser.dispose();
			}
		} finally {
			text.dispose();
			tokens.dispose();
		}
	}

	void dispose() {
		this._ids.dispose();
		this._nodeOf.dispose();
		this._edgeOf.dispose();
		this._flowOf.dispose();
		this._memberOf.dispose();
		this._seenIn.dispose();
		this._global.dispose();
		this._firstEdgeFrom.dispose();
		this._nextEdgeFrom.dispose();
		this._edgeEndIds.dispose();
		this._nodes.dispose();
		this._edges.dispose();
		this._flows.dispose();
		this._classes.dispose();
		this._classIds.dispose();
		this._tooltips.dispose();
		this._members.dispose();
		this._frames.dispose();
		this._frameDirections.dispose();
		this._statementIds.dispose();
		this._groups.dispose();
		this._scratch.dispose();
	}

	AgentflowToken get token {
		return this.tokens_a[this._tokens_o + this._at]!;
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	int textOf(AgentflowToken token) {
		int t6236_s = math.max(token.length, 0);
		return (this._text_o + token.start) * 67108864 + t6236_s;
	}

	bool parseStart() {
		int t6237_p;
		while ((((t6237_p = this.peek) == 81) || (t6237_p == 80)) || (t6237_p == 69)) {
			this._at++;
		}
		if (this.peek != 23) {
			return this.fail("'GRAPH'", null);
		}
		this._at++;
		if (this.peek == 29) {
			this._at++;
			this._document.direction = "TB";
		} else if (this.peek == 30) {
			int direction_p = this.textOf(this.token);
			Uint16List direction_a = this.text_a;
			int direction_o = direction_p ~/ 67108864;
			int direction_n = direction_p % 67108864;
			this._at++;
			int t6238_p;
			if ((((t6238_p = this.peek) == 42) || (t6238_p == 80)) || (t6238_p == 69)) {
				this._at++;
			} else if (this.peek == 81) {
				this.skipSpaces();
				if (this.peek != 80) {
					return this.fail("'NEWLINE'", null);
				}
				this._at++;
			} else {
				return this.fail("'SEMI', 'NEWLINE', 'SPACE', 'COMMENT'", null);
			}
			this._document.direction = AgentflowParser.normalizeDirection(direction_a, direction_o, direction_n);
		} else {
			return this.fail("'NODIR', 'DIR'", null);
		}
		if (!this.parseDocument(0)) {
			return false;
		}
		return (this.peek == 0) || this.fail("'EOF'", null);
	}

	bool parseDocument(int depth) {
		while (true) {
			int t6239_s = this.peek;
			if (t6239_s == 0) {
				return (depth == 0) || this.fail("'end'", null);
			} else if (t6239_s == 27) {
				return (depth > 0) || this.fail("a statement", null);
			} else if (t6239_s == 42) {
				this.addMember(";", depth);
				this._at++;
				continue;
			} else if ((((t6239_s == 80) || (t6239_s == 81)) || (t6239_s == 2)) || (t6239_s == 69)) {
				this._at++;
				continue;
			}
			if (!this.parseStatement(depth)) {
				return false;
			}
			this._cursor.advance(math.min(this.token.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
	}

	bool parseStatement(int depth) {
		int t6240_s = this.peek;
		if (t6240_s == 15) {
			return this.parseStyle() && this.separator();
		} else if (t6240_s == 17) {
			return this.parseLinkStyle() && this.separator();
		} else if (t6240_s == 19) {
			return this.parseClassDef() && this.separator();
		} else if (t6240_s == 20) {
			return this.parseClass() && this.separator();
		} else if (t6240_s == 22) {
			return this.parseClick() && this.separator();
		} else if (t6240_s == 24) {
			return this.parseFlow(depth);
		} else if (t6240_s == 26) {
			return this.parseGlobal(depth);
		} else if (t6240_s == 25) {
			return this.parseConnector(depth);
		} else if (((((t6240_s == 31) || (t6240_s == 32)) || (t6240_s == 33)) || (t6240_s == 34)) || (t6240_s == 35)) {
			if (depth > 0) {
				int t6241_s;
				this._frameDirections.setItem(this._frameDirections.count - 1, ((t6241_s = this.peek) == 31) ? "TB" : ((t6241_s == 32) ? "BT" : ((t6241_s == 33) ? "RL" : ((t6241_s == 34) ? "LR" : "TD"))));
			}
			this._at++;
			return true;
		} else if (t6240_s == 3) {
			this._at++;
			if (this.peek != 4) {
				return this.fail("'acc_title_value'", null);
			}
			int t6245_p = this.textOf(this.token);
			Uint16List t6242_a = this.text_a;
			int t6243_o = t6245_p ~/ 67108864;
			int t6244_n = t6245_p % 67108864;
			int t6249_p = AgentflowParser.trimJs(t6242_a, t6243_o, t6244_n);
			Uint16List t6246_a = t6242_a;
			int t6247_o = t6249_p ~/ 67108864;
			int t6248_n = t6249_p % 67108864;
			this._document.accessibilityTitle = this.makeString(t6246_a, t6247_o, t6248_n);
			this.addMember(this._document.accessibilityTitle!, depth);
			this._at++;
			return true;
		} else if (t6240_s == 5) {
			this._at++;
			if (this.peek != 6) {
				return this.fail("'acc_descr_value'", null);
			}
			int t6253_p = this.textOf(this.token);
			Uint16List t6250_a = this.text_a;
			int t6251_o = t6253_p ~/ 67108864;
			int t6252_n = t6253_p % 67108864;
			int t6257_p = AgentflowParser.trimJs(t6250_a, t6251_o, t6252_n);
			Uint16List t6254_a = t6250_a;
			int t6255_o = t6257_p ~/ 67108864;
			int t6256_n = t6257_p % 67108864;
			this._document.accessibilityDescription = this.makeString(t6254_a, t6255_o, t6256_n);
			this.addMember(this._document.accessibilityDescription!, depth);
			this._at++;
			return true;
		} else if (t6240_s == 7) {
			int t6261_p = this.textOf(this.token);
			Uint16List t6258_a = this.text_a;
			int t6259_o = t6261_p ~/ 67108864;
			int t6260_n = t6261_p % 67108864;
			int t6265_p = AgentflowParser.trimJs(t6258_a, t6259_o, t6260_n);
			Uint16List t6262_a = t6258_a;
			int t6263_o = t6265_p ~/ 67108864;
			int t6264_n = t6265_p % 67108864;
			this._document.accessibilityDescription = this.makeString(t6262_a, t6263_o, t6264_n);
			this.addMember(this._document.accessibilityDescription!, depth);
			this._at++;
			return true;
		} else {
			return this.parseVertexStatement(depth) && this.separator();
		}
	}

	bool separator() {
		int t6266_p;
		if (((((t6266_p = this.peek) == 80) || (t6266_p == 42)) || (t6266_p == 2)) || (t6266_p == 69)) {
			this._at++;
			return true;
		}
		return this.fail("'NEWLINE', 'SEMI', 'EOF', 'COMMENT'", null);
	}

	void skipSpaces() {
		while (this.peek == 81) {
			this._at++;
		}
	}

	static bool isShapeData(int kind) {
		return ((kind == 8) || (kind == 9)) || (kind == 10);
	}

	static bool isLinkStart(int kind) {
		return ((kind == 45) || (kind == 46)) || (kind == 36);
	}

	bool parseVertexStatement(int depth) {
		this._statementIds.truncate(0);
		this._groups.truncate(0);
		if (!this.parseNode()) {
			return false;
		}
		if (AgentflowParser.isShapeData(this.peek)) {
			if (!this.applyShapeData(this._statementIds.getItem(this._statementIds.count - 1), this.readShapeDataRange())) {
				return false;
			}
		} else {
			this.skipSpaces();
		}
		while (AgentflowParser.isLinkStart(this.peek)) {
			List<AgentflowParserLinkInfo> link = List<AgentflowParserLinkInfo>.generate(1, (_) => AgentflowParserLinkInfo(), growable: false);
			if (!this.parseLink(link)) {
				return false;
			}
			int previous = this._groups.getItem(this._groups.count - 1);
			if (!this.parseNode()) {
				return false;
			}
			bool shapeData = AgentflowParser.isShapeData(this.peek);
			if (shapeData && (!this.applyShapeData(this._statementIds.getItem(this._statementIds.count - 1), this.readShapeDataRange()))) {
				return false;
			}
			int current = this._groups.getItem(this._groups.count - 1);
			this.addLink(previous, current, this._statementIds.count, link[0].copy());
			if (!shapeData) {
				this.skipSpaces();
			}
		}
		if (depth > 0) {
			int end = this._statementIds.count;
			for (int group = this._groups.count - 1; group >= 0; group--) {
				int start = this._groups.getItem(group);
				for (int i = start; i < end; i++) {
					this.addMember(this._statementIds.getItem(i), depth);
				}
				end = start;
			}
		}
		return true;
	}

	bool parseNode() {
		this._groups.add(this._statementIds.count);
		List<String?> id = List<String?>.filled(1, null);
		if (!this.parseStyledVertex(id)) {
			return false;
		}
		this._statementIds.add(id[0]!);
		while (true) {
			int save = this._at;
			int shapeData_1 = -1;
			int shapeData_2 = -1;
			if (AgentflowParser.isShapeData(this.peek)) {
				(int, int) t6267_t = this.readShapeDataRange();
				shapeData_1 = t6267_t.$1;
				shapeData_2 = t6267_t.$2;
			}
			if (this.peek != 81) {
				this._at = save;
				return true;
			}
			this.skipSpaces();
			if (this.peek != 41) {
				this._at = save;
				return true;
			}
			this._at++;
			if (this.peek != 81) {
				return this.fail("'SPACE'", null);
			}
			this.skipSpaces();
			List<String?> next = List<String?>.filled(1, null);
			if (!this.parseStyledVertex(next)) {
				return false;
			}
			if ((shapeData_1 >= 0) && (!this.applyShapeData(this._statementIds.getItem(this._statementIds.count - 1), (shapeData_1, shapeData_2)))) {
				return false;
			}
			this._statementIds.add(next[0]!);
		}
	}

	bool parseStyledVertex(List<String?> id) {
		if (!this.parseVertex(id)) {
			return false;
		}
		if (this.peek == 39) {
			this._at++;
			List<String?> className = List<String?>.filled(1, null);
			if (!this.parseIdString(className)) {
				return false;
			}
			this.setClass(id[0]!, className[0]!);
		}
		return true;
	}

	bool parseVertex(List<String?> id) {
		if (!this.parseIdString(id)) {
			return false;
		}
		String shape;
		int close;
		int t6268_s = this.peek;
		if (t6268_s == 76) {
			shape = "square";
			close = 77;
		} else if (t6268_s == 59) {
			shape = "doublecircle";
			close = 60;
		} else if ((t6268_s == 74) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 74)) {
			this._at++;
			shape = "circle";
			close = 75;
		} else if (t6268_s == 74) {
			shape = "round";
			close = 75;
		} else if (t6268_s == 48) {
			shape = "ellipse";
			close = 49;
		} else if (t6268_s == 51) {
			shape = "stadium";
			close = 52;
		} else if (t6268_s == 53) {
			shape = "subroutine";
			close = 54;
		} else if (t6268_s == 57) {
			shape = "cylinder";
			close = 58;
		} else if ((t6268_s == 78) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 78)) {
			this._at++;
			shape = "hexagon";
			close = 79;
		} else if (t6268_s == 78) {
			shape = "diamond";
			close = 79;
		} else if (t6268_s == 56) {
			shape = "odd";
			close = 77;
		} else if (t6268_s == 61) {
			shape = "trapezoid";
			close = 62;
		} else if (t6268_s == 63) {
			shape = "inv_trapezoid";
			close = 64;
		} else if (t6268_s == 55) {
			this._at++;
			if (this.peek != 70) {
				return this.fail("'NODE_STRING'", null);
			}
			this._at++;
			if (this.peek != 40) {
				return this.fail("'COLON'", null);
			}
			this._at++;
			if (this.peek != 70) {
				return this.fail("'NODE_STRING'", null);
			}
			this._at++;
			if (this.peek != 73) {
				return this.fail("'PIPE'", null);
			}
			shape = "rect";
			close = 77;
		} else {
			this.addVertexString(id[0]!);
			return true;
		}
		this._at++;
		List<String?> label = List<String?>.filled(1, null);
		Int32List labelType = Int32List(1);
		if (!this.parseText(label, labelType)) {
			return false;
		}
		String t6269_p;
		if (((t6269_p = shape) == "trapezoid") || (t6269_p == "inv_trapezoid")) {
			if (this.peek == ((shape == "trapezoid") ? 64 : 62)) {
				(String, int) t6270_t = (shape == "trapezoid") ? ("lean_right", 64) : ("lean_left", 62);
				shape = t6270_t.$1;
				close = t6270_t.$2;
			}
		}
		if (this.peek != close) {
			return this.fail("'${AgentflowParser.name(close)}'", null);
		}
		this._at++;
		String t6271_p;
		if (((t6271_p = shape) == "circle") || (t6271_p == "hexagon")) {
			if (this.peek != close) {
				return this.fail("'${AgentflowParser.name(close)}'", null);
			}
			this._at++;
		}
		this.addVertexStringStringAgentflowLabelTypeString(id[0]!, label[0]!, labelType[0], shape);
		return true;
	}

	static bool isIdStringToken(int kind) {
		return ((((((((((kind == 37) || (kind == 70)) || (kind == 68)) || (kind == 71)) || (kind == 16)) || (kind == 43)) || (kind == 40)) || (kind == 41)) || (kind == 38)) || (kind == 44)) || (kind == 72);
	}

	static bool isAlphaNumToken(int kind) {
		return ((((((((((kind == 37) || (kind == 72)) || (kind == 70)) || (kind == 30)) || (kind == 68)) || (kind == 71)) || (kind == 43)) || (kind == 40)) || (kind == 41)) || (kind == 38)) || (kind == 44);
	}

	static bool isTextToken(int kind) {
		return (((kind == 50) || (kind == 65)) || (kind == 56)) || (kind == 72);
	}

	static bool isEdgeTextToken(int kind) {
		return (kind == 47) || (kind == 72);
	}

	static bool isTextNoTagsToken(int kind) {
		return ((((((((((((((((((((((kind == 37) || (kind == 70)) || (kind == 81)) || (kind == 71)) || (kind == 41)) || (kind == 72)) || (kind == 40)) || (kind == 44)) || (kind == 38)) || (kind == 15)) || (kind == 17)) || (kind == 19)) || (kind == 20)) || (kind == 22)) || (kind == 23)) || (kind == 30)) || (kind == 24)) || (kind == 25)) || (kind == 26)) || (kind == 27)) || (kind == 68)) || (kind == 66)) || (kind == 46);
	}

	bool parseIdString(List<String?> id) {
		id[0] = "";
		if (!AgentflowParser.isIdStringToken(this.peek)) {
			return this.fail("an id", null);
		}
		int start = this.token.start;
		while (AgentflowParser.isIdStringToken(this.peek)) {
			this._at++;
		}
		id[0] = this.internCharSpan(this.text_a, this._text_o + start, this.tokens_a[this._tokens_o + (this._at - 1)]!.end - start);
		return true;
	}

	bool parseAlphaNum(List<String?> value) {
		value[0] = "";
		if (!AgentflowParser.isAlphaNumToken(this.peek)) {
			return this.fail("'ALPHA_NUM'", null);
		}
		int start = this.token.start;
		while (AgentflowParser.isAlphaNumToken(this.peek)) {
			this._at++;
		}
		value[0] = String.fromCharCodes(this.text_a, this._text_o + start, (this._text_o + start) + (this.tokens_a[this._tokens_o + (this._at - 1)]!.end - start));
		return true;
	}

	bool readText(bool Function(int) allowed, int stringType, Int32List type) {
		this._scratch.truncate(0);
		int t6272_s = this.peek;
		if (t6272_s == 14) {
			type[0] = stringType;
		} else if (t6272_s == 13) {
			type[0] = 2;
		} else if (allowed(t6272_s)) {
			type[0] = 0;
		} else {
			type[0] = 0;
			return this.fail("text", null);
		}
		int t6276_p = this.textOf(this.token);
		Uint16List t6273_a = this.text_a;
		int t6274_o = t6276_p ~/ 67108864;
		int t6275_n = t6276_p % 67108864;
		this._scratch.addRange(t6273_a, t6274_o, t6275_n);
		this._at++;
		while (allowed(this.peek)) {
			int t6280_p = this.textOf(this.token);
			Uint16List t6277_a = this.text_a;
			int t6278_o = t6280_p ~/ 67108864;
			int t6279_n = t6280_p % 67108864;
			this._scratch.addRange(t6277_a, t6278_o, t6279_n);
			this._at++;
		}
		return true;
	}

	bool parseText(List<String?> text, Int32List type) {
		text[0] = "";
		if (!this.readText(AgentflowParser.isTextToken, 1, type)) {
			return false;
		}
		int t6284_p = this._scratch.asSpan();
		Uint16List t6281_a = this._scratch._items ?? emptyU16;
		int t6282_o = t6284_p ~/ 67108864;
		int t6283_n = t6284_p % 67108864;
		text[0] = this.label(t6281_a, t6282_o, t6283_n);
		return true;
	}

	bool parseLink(List<AgentflowParserLinkInfo> link) {
		link[0] = AgentflowParserLinkInfo();
		String? id = null;
		if (this.peek == 36) {
			int t6288_p = this.textOf(this.token);
			Uint16List t6285_a = this.text_a;
			int t6286_o = t6288_p ~/ 67108864;
			int t6287_n = t6288_p % 67108864;
			id = String.fromCharCodes(t6285_a, t6286_o, t6286_o + t6287_n);
			this._at++;
		}
		if (this.peek == 45) {
			int t6292_p = this.textOf(this.token);
			Uint16List t6289_a = this.text_a;
			int t6290_o = t6292_p ~/ 67108864;
			int t6291_n = t6292_p % 67108864;
			AgentflowParserLinkInfo t6293_new = AgentflowParser.destructLink(t6289_a, t6290_o, t6291_n).copy();
			t6293_new.id = id;
			link[0] = t6293_new;
			this._at++;
			if (this.peek == 73) {
				this._at++;
				List<String?> label = List<String?>.filled(1, null);
				Int32List type = Int32List(1);
				if (!this.parseText(label, type)) {
					return false;
				}
				if (this.peek != 73) {
					return this.fail("'PIPE'", null);
				}
				this._at++;
				AgentflowParserLinkInfo t6294_new = link[0].copy();
				t6294_new.label = label[0]!;
				t6294_new.labelType = type[0];
				link[0] = t6294_new;
				if (this.peek == 81) {
					this._at++;
				}
			}
			return true;
		}
		if (this.peek != 46) {
			return this.fail("'LINK', 'START_LINK'", null);
		}
		this._at++;
		Int32List edgeType = Int32List(1);
		if (!this.readText(AgentflowParser.isEdgeTextToken, 1, edgeType)) {
			return false;
		}
		int t6298_p = this._scratch.asSpan();
		Uint16List t6295_a = this._scratch._items ?? emptyU16;
		int t6296_o = t6298_p ~/ 67108864;
		int t6297_n = t6298_p % 67108864;
		String edgeLabel = this.label(t6295_a, t6296_o, t6297_n);
		if (this.peek != 45) {
			return this.fail("'LINK'", null);
		}
		int t6302_p = this.textOf(this.token);
		Uint16List t6299_a = this.text_a;
		int t6300_o = t6302_p ~/ 67108864;
		int t6301_n = t6302_p % 67108864;
		AgentflowParserLinkInfo t6303_new = AgentflowParser.destructLink(t6299_a, t6300_o, t6301_n).copy();
		t6303_new.id = id;
		t6303_new.label = edgeLabel;
		t6303_new.labelType = edgeType[0];
		link[0] = t6303_new;
		this._at++;
		return true;
	}

	static AgentflowParserLinkInfo destructLink(Uint16List link_a, int link_o, int link_n) {
		int text_p = AgentflowParser.trimJs(link_a, link_o, link_n);
		Uint16List text_a = link_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		int t6304_s;
		return ((t6304_s = text_a[text_o + (text_n - 1)]) == 62) ? (AgentflowParserLinkInfo.ofAgentflowEdgeKindIntStringStringAgentflowLabelType(0, text_n - 2, null, null, 0)) : ((t6304_s == 120) ? (AgentflowParserLinkInfo.ofAgentflowEdgeKindIntStringStringAgentflowLabelType(1, text_n - 2, null, null, 0)) : (AgentflowParserLinkInfo.ofAgentflowEdgeKindIntStringStringAgentflowLabelType(2, CharSpan.countCharSpanChar(text_a, text_o, text_n, 46), null, null, 0)));
	}

	(int, int) readShapeDataRange() {
		int start = this._at;
		while (AgentflowParser.isShapeData(this.peek)) {
			this._at++;
		}
		return (start, this._at);
	}

	bool parseStyle() {
		this._at++;
		if (this.peek != 81) {
			return this.fail("'SPACE'", null);
		}
		this._at++;
		List<String?> id = List<String?>.filled(1, null);
		if (!this.parseIdString(id)) {
			return false;
		}
		if (this.peek != 81) {
			return this.fail("'SPACE'", null);
		}
		this._at++;
		PooledList<String> styles = PooledList<String>.ofInt(4);
		try {
			if (!this.parseStyles(styles)) {
				return false;
			}
			int index = this.addVertexString(id[0]!);
			if (index >= 0) {
				int t6309_p = styles.asSpan();
				List<String?> t6306_a = styles._items ?? (const <String?>[]);
				int t6307_o = t6309_p ~/ 67108864;
				int t6308_n = t6309_p % 67108864;
				List<String?> t6310_a = t6306_a;
				int t6311_o = t6307_o;
				int t6312_n = t6308_n;
				for (int t6313_i = 0; t6313_i < t6312_n; t6313_i++) {
					String style = t6310_a[t6311_o + t6313_i]!;
					{
						this._nodes.getItem(index).styles.add(this.restored(style));
					}
				}
			}
			return true;
		} finally {
			styles.dispose();
		}
	}

	static bool isStyleComponent(int kind) {
		return (((((kind == 37) || (kind == 70)) || (kind == 40)) || (kind == 81)) || (kind == 38)) || (kind == 15);
	}

	bool parseStyles(PooledList<String> styles) {
		while (true) {
			if (!AgentflowParser.isStyleComponent(this.peek)) {
				return this.fail("a style", null);
			}
			int start = this.token.start;
			while (AgentflowParser.isStyleComponent(this.peek)) {
				this._at++;
			}
			styles.add(String.fromCharCodes(this.text_a, this._text_o + start, (this._text_o + start) + (this.tokens_a[this._tokens_o + (this._at - 1)]!.end - start)));
			if (this.peek != 43) {
				return true;
			}
			this._at++;
		}
	}

	bool parseLinkStyle() {
		this._at++;
		if (this.peek != 81) {
			return this.fail("'SPACE'", null);
		}
		this._at++;
		PooledInts positions = PooledInts.ofInt(4);
		PooledList<String> styles = PooledList<String>.ofInt(4);
		try {
			if (this.peek == 16) {
				positions.add(-1);
				this._at++;
			} else {
				while (true) {
					if (this.peek != 37) {
						return this.fail("'NUM'", null);
					}
					int t6318_p = this.textOf(this.token);
					Uint16List t6315_a = this.text_a;
					int t6316_o = t6318_p ~/ 67108864;
					int t6317_n = t6318_p % 67108864;
					positions.add(AgentflowParser.edgeIndex(t6315_a, t6316_o, t6317_n));
					this._at++;
					if (this.peek != 43) {
						break;
					}
					this._at++;
				}
			}
			if (this.peek != 81) {
				return this.fail("'SPACE'", null);
			}
			this._at++;
			if (this.peek == 18) {
				this._at++;
				if (this.peek != 81) {
					return this.fail("'SPACE'", null);
				}
				this._at++;
				List<String?> curve = List<String?>.filled(1, null);
				if (!this.parseAlphaNum(curve)) {
					return false;
				}
				int t6322_p = positions.asSpan();
				Int32List t6319_a = positions._items ?? emptyI32;
				int t6320_o = t6322_p ~/ 67108864;
				int t6321_n = t6322_p % 67108864;
				if (!this.updateInterpolate(t6319_a, t6320_o, t6321_n, curve[0]!)) {
					return false;
				}
				if (this.peek != 81) {
					return true;
				}
				this._at++;
			}
			bool t6331_b = this.parseStyles(styles);
			if (t6331_b) {
				int t6326_p = positions.asSpan();
				Int32List t6323_a = positions._items ?? emptyI32;
				int t6324_o = t6326_p ~/ 67108864;
				int t6325_n = t6326_p % 67108864;
				int t6330_p = styles.asSpan();
				List<String?> t6327_a = styles._items ?? (const <String?>[]);
				int t6328_o = t6330_p ~/ 67108864;
				int t6329_n = t6330_p % 67108864;
				t6331_b = this.updateEdgeStyles(t6323_a, t6324_o, t6325_n, t6327_a, t6328_o, t6329_n);
			}
			return t6331_b;
		} finally {
			positions.dispose();
			styles.dispose();
		}
	}

	bool parseClassDef() {
		this._at++;
		if (this.peek != 81) {
			return this.fail("'SPACE'", null);
		}
		this._at++;
		List<String?> ids = List<String?>.filled(1, null);
		if (!this.parseIdString(ids)) {
			return false;
		}
		if (this.peek != 81) {
			return this.fail("'SPACE'", null);
		}
		this._at++;
		PooledList<String> styles = PooledList<String>.ofInt(4);
		try {
			if (!this.parseStyles(styles)) {
				return false;
			}
			int t6336_p = styles.asSpan();
			List<String?> t6333_a = styles._items ?? (const <String?>[]);
			int t6334_o = t6336_p ~/ 67108864;
			int t6335_n = t6336_p % 67108864;
			this.addClass(ids[0]!, t6333_a, t6334_o, t6335_n);
			return true;
		} finally {
			styles.dispose();
		}
	}

	bool parseClass() {
		this._at++;
		if (this.peek != 81) {
			return this.fail("'SPACE'", null);
		}
		this._at++;
		List<String?> ids = List<String?>.filled(1, null);
		if (!this.parseIdString(ids)) {
			return false;
		}
		if (this.peek != 81) {
			return this.fail("'SPACE'", null);
		}
		this._at++;
		List<String?> className = List<String?>.filled(1, null);
		if (!this.parseIdString(className)) {
			return false;
		}
		this.setClass(ids[0]!, className[0]!);
		return true;
	}

	bool parseClick() {
		int ids_p = this.textOf(this.token);
		Uint16List ids_a = this.text_a;
		int ids_o = ids_p ~/ 67108864;
		int ids_n = ids_p % 67108864;
		this._at++;
		String? tooltip = null;
		int t6337_s = this.peek;
		if (t6337_s == 11) {
			this._at++;
			if (this.peek == 12) {
				this._at++;
			}
			if ((this.peek == 81) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 14)) {
				int t6341_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t6338_a = this.text_a;
				int t6339_o = t6341_p ~/ 67108864;
				int t6340_n = t6341_p % 67108864;
				tooltip = String.fromCharCodes(t6338_a, t6339_o, t6339_o + t6340_n);
				this._at += 2;
			}
			this.setClass(String.fromCharCodes(ids_a, ids_o, ids_o + ids_n), "clickable");
		} else if ((t6337_s == 21) || (t6337_s == 14)) {
			if (this.peek == 21) {
				this._at++;
				if (this.peek != 14) {
					return this.fail("'STR'", null);
				}
			}
			int t6345_p = this.textOf(this.token);
			Uint16List t6342_a = this.text_a;
			int t6343_o = t6345_p ~/ 67108864;
			int t6344_n = t6345_p % 67108864;
			String link = String.fromCharCodes(t6342_a, t6343_o, t6343_o + t6344_n);
			this._at++;
			String? target = null;
			if ((this.peek == 81) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 14)) {
				int t6349_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t6346_a = this.text_a;
				int t6347_o = t6349_p ~/ 67108864;
				int t6348_n = t6349_p % 67108864;
				tooltip = String.fromCharCodes(t6346_a, t6347_o, t6347_o + t6348_n);
				this._at += 2;
			}
			if ((this.peek == 81) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 28)) {
				int t6353_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t6350_a = this.text_a;
				int t6351_o = t6353_p ~/ 67108864;
				int t6352_n = t6353_p % 67108864;
				target = String.fromCharCodes(t6350_a, t6351_o, t6351_o + t6352_n);
				this._at += 2;
			}
			this.setLink(ids_a, ids_o, ids_n, link, target);
		} else {
			if (!this.parseAlphaNum(List<String?>.filled(1, null))) {
				return false;
			}
			if ((this.peek == 81) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 14)) {
				int t6357_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t6354_a = this.text_a;
				int t6355_o = t6357_p ~/ 67108864;
				int t6356_n = t6357_p % 67108864;
				tooltip = String.fromCharCodes(t6354_a, t6355_o, t6355_o + t6356_n);
				this._at += 2;
			}
			this.setClass(String.fromCharCodes(ids_a, ids_o, ids_o + ids_n), "clickable");
		}
		if (tooltip != null) {
			Uint16List t6358_a = ids_a;
			int t6359_o = ids_o;
			int t6360_n = ids_n;
			int t6361_c = 44;
			int t6362_s = 0;
			int t6363_e = CharSpan.splitEnd(t6358_a, t6359_o, t6360_n, t6362_s, t6361_c);
			for (; t6362_s <= t6360_n; t6362_s = t6363_e + 1, t6363_e = CharSpan.splitEnd(t6358_a, t6359_o, t6360_n, t6362_s, t6361_c)) {
				{
					this._tooltips.add((this.internCharSpan(ids_a, ids_o + t6362_s, t6363_e - t6362_s), tooltip!));
				}
			}
		}
		return true;
	}

	bool parseFlow(int depth) {
		this._at++;
		String? id = null;
		String title = "";
		Int32List titleType = Int32List(1);
		titleType[0] = 2;
		int shapeData_1 = -1;
		int shapeData_2 = -1;
		if (this.peek == 81) {
			this._at++;
			if (!this.readText(AgentflowParser.isTextNoTagsToken, 0, Int32List(1))) {
				return false;
			}
			int t6367_p = this._scratch.asSpan();
			Uint16List t6364_a = this._scratch._items ?? emptyU16;
			int t6365_o = t6367_p ~/ 67108864;
			int t6366_n = t6367_p % 67108864;
			int t6371_p = AgentflowParser.trimJs(t6364_a, t6365_o, t6366_n);
			Uint16List t6368_a = t6364_a;
			int t6369_o = t6371_p ~/ 67108864;
			int t6370_n = t6371_p % 67108864;
			id = this.makeString(t6368_a, t6369_o, t6370_n);
			titleType[0] = 0;
			if (this.peek == 76) {
				this._at++;
				if (!this.readText(AgentflowParser.isTextToken, 1, titleType)) {
					return false;
				}
				int t6375_p = this._scratch.asSpan();
				Uint16List t6372_a = this._scratch._items ?? emptyU16;
				int t6373_o = t6375_p ~/ 67108864;
				int t6374_n = t6375_p % 67108864;
				int t6379_p = AgentflowParser.trimJs(t6372_a, t6373_o, t6374_n);
				Uint16List t6376_a = t6372_a;
				int t6377_o = t6379_p ~/ 67108864;
				int t6378_n = t6379_p % 67108864;
				title = this.makeString(t6376_a, t6377_o, t6378_n);
				if (this.peek != 77) {
					return this.fail("'SQE'", null);
				}
				this._at++;
			}
			if (AgentflowParser.isShapeData(this.peek)) {
				(int, int) t6380_t = this.readShapeDataRange();
				shapeData_1 = t6380_t.$1;
				shapeData_2 = t6380_t.$2;
			}
		}
		if ((!this.separator()) || (!this.parseBlock(depth))) {
			return false;
		}
		int frame = this._frames.getItem(this._frames.count - 1);
		String? direction = this._frameDirections.getItem(this._frameDirections.count - 1);
		String flowId = this.addFlow(id, title, titleType[0], frame, direction);
		this.closeBlock();
		if ((shapeData_1 >= 0) && (!this.applyShapeData(flowId, (shapeData_1, shapeData_2)))) {
			return false;
		}
		this.addMember(flowId, depth);
		return true;
	}

	bool parseGlobal(int depth) {
		this._at++;
		if ((!this.separator()) || (!this.parseBlock(depth))) {
			return false;
		}
		int frame = this._frames.getItem(this._frames.count - 1);
		int t6384_p = this._members.asSpan();
		List<String?> t6381_a = this._members._items ?? (const <String?>[]);
		int t6382_o = t6384_p ~/ 67108864;
		int t6383_n = t6384_p % 67108864;
		List<String?> t6385_a = t6381_a;
		int t6386_o = t6382_o + frame;
		int t6387_n = t6383_n - frame;
		for (int t6388_i = 0; t6388_i < t6387_n; t6388_i++) {
			String member = t6385_a[t6386_o + t6388_i]!;
			{
				int index = this.idIndex(member);
				if (!this._global.getItem(index)) {
					this._global.setItem(index, true);
					this._document.globalNodes.add(this._ids.getItem(index));
				}
			}
		}
		int t6392_p = this._flows.asSpan();
		List<AgentflowFlow?> t6389_a = this._flows._items ?? (const <AgentflowFlow?>[]);
		int t6390_o = t6392_p ~/ 67108864;
		int t6391_n = t6392_p % 67108864;
		List<AgentflowFlow?> t6393_a = t6389_a;
		int t6394_o = t6390_o;
		int t6395_n = t6391_n;
		for (int t6396_i = 0; t6396_i < t6395_n; t6396_i++) {
			AgentflowFlow flow = t6393_a[t6394_o + t6396_i]!;
			{
				for (int i = flow.nodes.length - 1; i >= 0; i--) {
					if (this.lookupFlag(chars(flow.nodes[i]), 0, flow.nodes[i].length, this._global)) {
						flow.nodes.removeAt(i);
					}
				}
			}
		}
		this.closeBlock();
		return true;
	}

	bool parseBlock(int depth) {
		this._cursor.advance(math.min(this.token.start, this._text_n) - this._cursor.position);
		this._guard.depth(depth + 1, this._cursor);
		this._frames.add(this._members.count);
		this._frameDirections.add(null);
		if (!this.parseDocument(depth + 1)) {
			return false;
		}
		if (this.peek != 27) {
			return this.fail("'end'", null);
		}
		this._at++;
		return true;
	}

	void closeBlock() {
		this._members.truncate(this._frames.getItem(this._frames.count - 1));
		this._frames.truncate(this._frames.count - 1);
		this._frameDirections.truncate(this._frameDirections.count - 1);
	}

	bool parseConnector(int depth) {
		this._at++;
		if (this.peek != 81) {
			return this.fail("'SPACE'", null);
		}
		this._at++;
		if (!this.readText(AgentflowParser.isTextNoTagsToken, 0, Int32List(1))) {
			return false;
		}
		int t6400_p = this._scratch.asSpan();
		Uint16List t6397_a = this._scratch._items ?? emptyU16;
		int t6398_o = t6400_p ~/ 67108864;
		int t6399_n = t6400_p % 67108864;
		int t6404_p = AgentflowParser.trimJs(t6397_a, t6398_o, t6399_n);
		Uint16List t6401_a = t6397_a;
		int t6402_o = t6404_p ~/ 67108864;
		int t6403_n = t6404_p % 67108864;
		String id = this.makeString(t6401_a, t6402_o, t6403_n);
		String title = "";
		if (this.peek == 76) {
			this._at++;
			if (!this.readText(AgentflowParser.isTextToken, 1, Int32List(1))) {
				return false;
			}
			int t6408_p = this._scratch.asSpan();
			Uint16List t6405_a = this._scratch._items ?? emptyU16;
			int t6406_o = t6408_p ~/ 67108864;
			int t6407_n = t6408_p % 67108864;
			int t6412_p = AgentflowParser.trimJs(t6405_a, t6406_o, t6407_n);
			Uint16List t6409_a = t6405_a;
			int t6410_o = t6412_p ~/ 67108864;
			int t6411_n = t6412_p % 67108864;
			title = this.makeString(t6409_a, t6410_o, t6411_n);
			if (this.peek != 77) {
				return this.fail("'SQE'", null);
			}
			this._at++;
		}
		if (id.length > 0) {
			this.addConnector(this.internString(id), title);
		}
		if (AgentflowParser.isShapeData(this.peek) && (!this.applyShapeData(id, this.readShapeDataRange()))) {
			return false;
		}
		this.addMember(id, depth);
		return this.separator();
	}

	int idIndex(String id) {
		int index = this._ids.getOrAddString(id);
		while (this._nodeOf.count < this._ids.count) {
			this._nodeOf.add(-1);
			this._edgeOf.add(-1);
			this._flowOf.add(-1);
			this._memberOf.add(-1);
			this._seenIn.add(0);
			this._global.add(false);
			this._firstEdgeFrom.add(-1);
		}
		return index;
	}

	String internCharSpan(Uint16List id_a, int id_o, int id_n) {
		int index = this._ids.getOrAddCharSpan(id_a, id_o, id_n);
		this.idIndex(this._ids.getItem(index));
		return this._ids.getItem(index);
	}

	String internString(String id) {
		int index = this._ids.getOrAddString(id);
		this.idIndex(this._ids.getItem(index));
		return this._ids.getItem(index);
	}

	int lookupIndex(Uint16List id_a, int id_o, int id_n, PooledInts table) {
		Int32List index = Int32List(1);
		return this._ids.tryGetIndex(id_a, id_o, id_n, index) ? table.getItem(index[0]) : (-1);
	}

	bool lookupFlag(Uint16List id_a, int id_o, int id_n, PooledList<bool> table) {
		Int32List index = Int32List(1);
		return this._ids.tryGetIndex(id_a, id_o, id_n, index) && table.getItem(index[0]);
	}

	int addVertexString(String id) {
		if ((AgentflowParser.isBlank(chars(id), 0, id.length) || (id == "connectors")) || (this.lookupIndex(chars(id), 0, id.length, this._edgeOf) >= 0)) {
			return -1;
		}
		int index = this.idIndex(id);
		if (this._nodeOf.getItem(index) < 0) {
			this._nodeOf.setItem(index, this._nodes.count);
			this._nodes.add(AgentflowNode(this._ids.getItem(index)));
			this.checkElements();
		}
		return this._nodeOf.getItem(index);
	}

	void addVertexStringStringAgentflowLabelTypeString(String id, String label, int labelType, String shape) {
		int index = this.addVertexString(id);
		if (index < 0) {
			return;
		}
		AgentflowNode node = this._nodes.getItem(index);
		node.label = label;
		node.labelType = labelType;
		node.shape = shape;
	}

	void addConnector(String id, String title) {
		int index = this.idIndex(id);
		int existing = this._nodeOf.getItem(index);
		if ((existing >= 0) && this._nodes.getItem(existing).isConnector) {
			if (title.length > 0) {
				this._nodes.getItem(existing).label = title;
			}
			return;
		}
		AgentflowNode connector = AgentflowNode(id);
		connector.isConnector = true;
		connector.label = (title.length > 0) ? title : id;
		if (existing >= 0) {
			this._nodes.setItem(existing, connector);
		} else {
			this._nodeOf.setItem(index, this._nodes.count);
			this._nodes.add(connector);
			this.checkElements();
		}
	}

	bool applyShapeData(String id, (int, int) tokens) {
		if (AgentflowParser.isBlank(chars(id), 0, id.length)) {
			return true;
		}
		this._scratch.truncate(0);
		bool multiline = false;
		for (int i = tokens.$1; i < tokens.$2; i++) {
			AgentflowToken token = this.tokens_a[this._tokens_o + i]!;
			if (token.kind == 8) {
				continue;
			}
			int piece_p = this.textOf(token);
			Uint16List piece_a = this.text_a;
			int piece_o = piece_p ~/ 67108864;
			int piece_n = piece_p % 67108864;
			if (token.kind == 10) {
				this.appendWithBreaks(piece_a, piece_o, piece_n);
			} else {
				multiline |= CharSpan.containsCharSpanChar(piece_a, piece_o, piece_n, 10);
				this._scratch.addRange(piece_a, piece_o, piece_n);
			}
		}
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		if (!this.loadMetadata(multiline, value)) {
			return false;
		}
		value[0] = AgentflowParser.withoutPrototypeKeys(value[0]!);
		int t6413_p;
		bool truthy = (((t6413_p = value[0]!.kind) == 5) || (t6413_p == 4)) || PreambleParser.isTruthy(value[0]!);
		MermaidValue? shapeText = null;
		String? authored = ((value[0]!.kind == 5) && (((shapeText = value[0]!.getItem("shape")) != null) && (shapeText!.kind == 3))) ? shapeText!.string : null;
		int flow = this.lookupIndex(chars(id), 0, id.length, this._flowOf);
		if ((flow >= 0) && truthy) {
			this._flows.getItem(flow).metadata = AgentflowParser.merge(this._flows.getItem(flow).metadata, value[0]!);
			return true;
		}
		int existing = this.lookupIndex(chars(id), 0, id.length, this._nodeOf);
		if (((existing >= 0) && this._nodes.getItem(existing).isConnector) && truthy) {
			this._nodes.getItem(existing).metadata = AgentflowParser.merge(this._nodes.getItem(existing).metadata, value[0]!);
			return true;
		}
		if (id == "connectors") {
			return true;
		}
		int edge = this.lookupIndex(chars(id), 0, id.length, this._edgeOf);
		if (edge >= 0) {
			AgentflowEdge target = this._edges.getItem(edge);
			MermaidValue? curve = null;
			if (((value[0]!.kind == 5) && ((curve = value[0]!.getItem("curve")) != null)) && (curve!.kind != 0)) {
				target.interpolate = this.restored(PreambleParser.toJsString(curve!));
			}
			if (truthy) {
				target.metadata = AgentflowParser.merge(target.metadata, value[0]!);
			}
			return true;
		}
		int index = this.addVertexString(id);
		if ((index < 0) || (!truthy)) {
			return true;
		}
		AgentflowNode node = this._nodes.getItem(index);
		node.metadata = AgentflowParser.merge(node.metadata, value[0]!);
		if (value[0]!.kind != 5) {
			return true;
		}
		MermaidValue? shape = null;
		if (((shape = value[0]!.getItem("shape")) != null) && PreambleParser.isTruthy(shape!)) {
			if (authored == null) {
				return this.fail(null, "No such shape: ${PreambleParser.toJsString(shape!)}.");
			}
			if ((!(authored! == InvariantCase.toLowerInvariantString(authored!))) || authored!.contains(String.fromCharCode(95))) {
				return this.fail(null, "No such shape: ${authored!}. Shape names should be lowercase.");
			}
			String resolved = AgentflowShapes.resolve(authored!);
			if (!FlowchartShapes.isValid(chars(resolved), 0, resolved.length)) {
				return this.fail(null, "No such shape: ${resolved}.");
			}
			node.shape = resolved;
		}
		MermaidValue? label = null;
		if (((label = value[0]!.getItem("label")) != null) && PreambleParser.isTruthy(label!)) {
			node.label = this.restored(PreambleParser.toJsString(label!));
			MermaidValue? labelType = null;
			String t6421_s;
			node.labelType = (((labelType = value[0]!.getItem("labelType")) != null) && (labelType!.kind == 3)) ? (((t6421_s = labelType!.string) == "string") ? 1 : ((t6421_s == "text") ? 0 : 2)) : 2;
		}
		return true;
	}

	bool loadMetadata(bool multiline, List<MermaidValue?> value) {
		int data_p = this._scratch.asSpan();
		Uint16List data_a = this._scratch._items ?? emptyU16;
		int data_o = data_p ~/ 67108864;
		int data_n = data_p % 67108864;
		PooledChars yaml = PooledChars.ofInt(data_n + 4);
		try {
			if (multiline) {
				yaml.addRange(data_a, data_o, data_n);
				yaml.add(10);
			} else {
				yaml.addRange(chars("{\n"), 0, 2);
				yaml.addRange(data_a, data_o, data_n);
				yaml.addRange(chars("\n}"), 0, 2);
			}
			List<MermaidDiagnostic> diagnostics = <MermaidDiagnostic>[];
			int t6426_p = yaml.asSpan();
			Uint16List t6423_a = yaml._items ?? emptyU16;
			int t6424_o = t6426_p ~/ 67108864;
			int t6425_n = t6426_p % 67108864;
			if (this.tryReadYaml(t6423_a, t6424_o, t6425_n, diagnostics, value)) {
				return true;
			}
			if (multiline) {
				yaml.truncate(0);
				bool t6431_b = AgentflowMetadata.stripLineTrailingCommas(data_a, data_o, data_n, yaml);
				if (t6431_b) {
					int t6430_p = yaml.asSpan();
					Uint16List t6427_a = yaml._items ?? emptyU16;
					int t6428_o = t6430_p ~/ 67108864;
					int t6429_n = t6430_p % 67108864;
					t6431_b = this.tryReadYaml(t6427_a, t6428_o, t6429_n, <MermaidDiagnostic>[], value);
				}
				if (t6431_b) {
					return true;
				}
			}
			return this.fail(null, (diagnostics.length > 0) ? diagnostics[0].message : "The @{ } block is not valid YAML.");
		} finally {
			yaml.dispose();
		}
	}

	bool tryReadYaml(Uint16List yaml_a, int yaml_o, int yaml_n, List<MermaidDiagnostic> diagnostics, List<MermaidValue?> value) {
		value[0] = MermaidValue.fromEntries(<String, MermaidValue>{});
		if (AgentflowParser.isEmptyYaml(yaml_a, yaml_o, yaml_n)) {
			return true;
		}
		MermaidValue? read = YamlReader.read(yaml_a, yaml_o, yaml_n, diagnostics, this._context.limits, 1, 1, this._guard.checkpoint, null, false, null);
		if (read == null) {
			return false;
		}
		if (read!.kind != 0) {
			value[0] = read!;
		}
		return true;
	}

	void appendWithBreaks(Uint16List piece_a, int piece_o, int piece_n) {
		int at;
		while ((at = SpanIndexOf.indexOfCharSpanChar(piece_a, piece_o, piece_n, 10)) >= 0) {
			this._scratch.addRange(piece_a, piece_o, at);
			this._scratch.addRange(chars("<br/>"), 0, 5);
			int next = at + 1;
			while ((next < piece_n) && PreambleParser.isSpace(piece_a[piece_o + next])) {
				next++;
			}
			int t6432_o = piece_o + next;
			int t6433_n = piece_n - next;
			piece_a = piece_a;
			piece_o = t6432_o;
			piece_n = t6433_n;
		}
		this._scratch.addRange(piece_a, piece_o, piece_n);
	}

	static bool isEmptyYaml(Uint16List yaml_a, int yaml_o, int yaml_n) {
		Uint16List t6434_a = yaml_a;
		int t6435_o = yaml_o;
		int t6436_n = yaml_n;
		int t6437_c = 10;
		int t6438_s = 0;
		int t6439_e = CharSpan.splitEnd(t6434_a, t6435_o, t6436_n, t6438_s, t6437_c);
		for (; t6438_s <= t6436_n; t6438_s = t6439_e + 1, t6439_e = CharSpan.splitEnd(t6434_a, t6435_o, t6436_n, t6438_s, t6437_c)) {
			{
				int line_p = AgentflowParser.trimJs(yaml_a, yaml_o + t6438_s, t6439_e - t6438_s);
				Uint16List line_a = yaml_a;
				int line_o = line_p ~/ 67108864;
				int line_n = line_p % 67108864;
				if ((!(line_n == 0)) && (line_a[line_o] != 35)) {
					return false;
				}
			}
		}
		return true;
	}

	static MermaidValue withoutPrototypeKeys(MermaidValue value) {
		int t6440_s = value.kind;
		if (t6440_s == 5) {
			if (!AgentflowParser.holdsPrototypeKey(value)) {
				return value;
			}
			Map<String, MermaidValue> kept = <String, MermaidValue>{};
			for (final MapEntry(key: key, value: entry) in value.entries.entries) {
				{
					if (((!(key == "__proto__")) && (!(key == "constructor"))) && (!(key == "prototype"))) {
						kept[key] = AgentflowParser.withoutPrototypeKeys(entry);
					}
				}
			}
			return MermaidValue.fromEntries(kept);
		} else if (t6440_s == 4) {
			List<MermaidValue> items = <MermaidValue>[];
			bool any = false;
			List<MermaidValue> t6442_l = value.items;
			int t6443_n = t6442_l.length;
			for (int t6444_i = 0; t6444_i < t6443_n; t6444_i++) {
				MermaidValue item = t6442_l[t6444_i];
				{
					MermaidValue clean = AgentflowParser.withoutPrototypeKeys(item);
					any |= !(identical(clean, item));
					items.add(clean);
				}
			}
			return any ? MermaidValue.fromItems(items) : value;
		} else {
			return value;
		}
	}

	static bool holdsPrototypeKey(MermaidValue mapping) {
		for (final MapEntry(key: key, value: entry) in mapping.entries.entries) {
			{
				if ((((key == "__proto__") || (key == "constructor")) || (key == "prototype")) || (!(identical(AgentflowParser.withoutPrototypeKeys(entry), entry)))) {
					return true;
				}
			}
		}
		return false;
	}

	static MermaidValue merge(MermaidValue? existing, MermaidValue added) {
		if (added.kind != 5) {
			return existing ?? MermaidValue.fromEntries(<String, MermaidValue>{});
		}
		if (!((existing != null) && (existing!.kind == 5))) {
			return added;
		}
		Map<String, MermaidValue> merged = <String, MermaidValue>{};
		for (final MapEntry(key: key, value: entry) in existing!.entries.entries) {
			{
				merged[key] = entry;
			}
		}
		for (final MapEntry(key: key, value: entry) in added.entries.entries) {
			{
				merged[key] = entry;
			}
		}
		return MermaidValue.fromEntries(merged);
	}

	String restored(String text) {
		return FlowchartText.hasPlaceholder(chars(text), 0, text.length) ? this.makeString(chars(text), 0, text.length) : text;
	}

	void addLink(int startGroup, int endGroup, int endGroupEnd, AgentflowParserLinkInfo link) {
		String? id = link.id;
		if (id != null) {
			int at = id!.indexOf(String.fromCharCode(64));
			id = (at < 0) ? id! : "${id!.substring(0, 0 + at)}${id!.substring(at + 1)}";
		}
		String lastStart = this._statementIds.getItem(endGroup - 1);
		String firstEnd = this._statementIds.getItem(endGroup);
		for (int s = startGroup; s < endGroup; s++) {
			for (int e = endGroup; e < endGroupEnd; e++) {
				String start = this._statementIds.getItem(s);
				String end = this._statementIds.getItem(e);
				this.addSingleLink(start, end, link.copy(), ((start == lastStart) && (end == firstEnd)) ? id : null);
			}
		}
	}

	void addSingleLink(String start, String end, AgentflowParserLinkInfo link, String? id) {
		int startIndex = this.idIndex(start);
		int endIndex = this.idIndex(end);
		String edgeId;
		bool userDefined = false;
		if ((!((id ?? "").isEmpty)) && (this.lookupIndex(chars(id!), 0, id!.length, this._edgeOf) < 0)) {
			edgeId = this.internString(id!);
			userDefined = true;
		} else {
			int existing = 0;
			for (int edge = this._firstEdgeFrom.getItem(startIndex); edge >= 0; edge = this._nextEdgeFrom.getItem(edge)) {
				if (this._edgeEndIds.getItem(edge) == endIndex) {
					existing++;
				}
			}
			int counter = (existing == 0) ? 0 : (existing + 1);
			int buffer_n = 128;
			int buffer_o = stack.allocU16(buffer_n);
			Uint16List buffer_a = stack.u16;
			final buffer_ma = buffer_a;
			final buffer_mo = buffer_o;
			try {
				Int32List written = Int32List(1);
				edgeId = CharSpan.tryWrite(buffer_a, buffer_o, buffer_n, "L_${start}_${end}_${counter}", written) ? this.internCharSpan(buffer_a, buffer_o, written[0]) : this.internString("L_${start}_${end}_${counter}");
			} finally {
				stack.freeU16(buffer_ma, buffer_mo);
			}
		}
		AgentflowEdge agentflowEdge = AgentflowEdge(start, end, edgeId);
		agentflowEdge.isUserDefinedId = userDefined;
		agentflowEdge.kind = link.kind;
		agentflowEdge.length = math.min(link.length, 10);
		agentflowEdge.interpolate = this._document.defaultInterpolate;
		if (link.label != null) {
			agentflowEdge.label = link.label!;
			agentflowEdge.labelType = link.labelType;
		}
		int index = this._edges.count;
		this._edges.add(agentflowEdge);
		this._edgeEndIds.add(endIndex);
		this._nextEdgeFrom.add(this._firstEdgeFrom.getItem(startIndex));
		this._firstEdgeFrom.setItem(startIndex, index);
		int idIndex = this.idIndex(edgeId);
		if (this._edgeOf.getItem(idIndex) < 0) {
			this._edgeOf.setItem(idIndex, index);
		}
		this.checkElements();
	}

	static int edgeIndex(Uint16List text_a, int text_o, int text_n) {
		Int32List index = Int32List(1);
		return (((text_n == 1) || (text_a[text_o] != 48)) && IntParse.tryParseCharSpanIntOutInt(text_a, text_o, text_n, 0, index)) ? index[0] : (-2);
	}

	bool updateInterpolate(Int32List positions_a, int positions_o, int positions_n, String curve) {
		Int32List t6449_a = positions_a;
		int t6450_o = positions_o;
		int t6451_n = positions_n;
		for (int t6452_i = 0; t6452_i < t6451_n; t6452_i++) {
			int position = t6449_a[t6450_o + t6452_i];
			{
				if (position == (-1)) {
					this._document.defaultInterpolate = curve;
				} else if ((position < 0) || (position >= this._edges.count)) {
					return this.fail(null, "The index ${position} for linkStyle is out of bounds.");
				} else {
					this._edges.getItem(position).interpolate = curve;
				}
			}
		}
		return true;
	}

	bool updateEdgeStyles(Int32List positions_a, int positions_o, int positions_n, List<String?> styles_a, int styles_o, int styles_n) {
		Int32List t6453_a = positions_a;
		int t6454_o = positions_o;
		int t6455_n = positions_n;
		for (int t6456_i = 0; t6456_i < t6455_n; t6456_i++) {
			int position = t6453_a[t6454_o + t6456_i];
			{
				if (position == (-1)) {
					this._document.defaultEdgeStyles = <String>[];
					List<String?> t6457_a = styles_a;
					int t6458_o = styles_o;
					int t6459_n = styles_n;
					for (int t6460_i = 0; t6460_i < t6459_n; t6460_i++) {
						String style = t6457_a[t6458_o + t6460_i]!;
						{
							this._document.defaultEdgeStyles!.add(this.restored(style));
						}
					}
					continue;
				}
				if ((position < 0) || (position >= this._edges.count)) {
					return this.fail(null, "The index ${position} for linkStyle is out of bounds.");
				}
				List<String> edgeStyles = <String>[];
				bool hasFill = false;
				List<String?> t6461_a = styles_a;
				int t6462_o = styles_o;
				int t6463_n = styles_n;
				for (int t6464_i = 0; t6464_i < t6463_n; t6464_i++) {
					String style = t6461_a[t6462_o + t6464_i]!;
					{
						edgeStyles.add(this.restored(style));
						hasFill |= style.startsWith("fill");
					}
				}
				if ((!hasFill) && (styles_n > 0)) {
					edgeStyles.add("fill:none");
				}
				this._edges.getItem(position).styles = edgeStyles;
			}
		}
		return true;
	}

	void addClass(String ids, List<String?> styles_a, int styles_o, int styles_n) {
		PooledList<String> pieces = PooledList<String>.ofInt(styles_n + 2);
		try {
			this.splitClassStyles(styles_a, styles_o, styles_n, pieces);
			Uint16List t6466_a = chars(ids);
			int t6467_o = 0;
			int t6468_n = ids.length;
			int t6469_c = 44;
			int t6470_s = 0;
			int t6471_e = CharSpan.splitEnd(t6466_a, t6467_o, t6468_n, t6470_s, t6469_c);
			for (; t6470_s <= t6468_n; t6470_s = t6471_e + 1, t6471_e = CharSpan.splitEnd(t6466_a, t6467_o, t6468_n, t6470_s, t6469_c)) {
				{
					Uint16List classId_a = chars(ids);
					int classId_o = t6470_s;
					int classId_n = t6471_e - t6470_s;
					AgentflowClass target;
					Int32List index = Int32List(1);
					if (this._classIds.tryGetIndex(classId_a, classId_o, classId_n, index)) {
						target = this._classes.getItem(index[0]);
					} else {
						target = AgentflowClass(this._classIds.getItem(this._classIds.getOrAddCharSpan(classId_a, classId_o, classId_n)));
						this._classes.add(target);
					}
					List<String> t6472_l = target.styles;
					int t6476_p = pieces.asSpan();
					List<String?> t6473_a = pieces._items ?? (const <String?>[]);
					int t6474_o = t6476_p ~/ 67108864;
					int t6475_n = t6476_p % 67108864;
					for (int t6477_i = 0; t6477_i < t6475_n; t6477_i++) {
						t6472_l.add(t6473_a[t6474_o + t6477_i]!);
					}
				}
			}
		} finally {
			pieces.dispose();
		}
	}

	void splitClassStyles(List<String?> styles_a, int styles_o, int styles_n, PooledList<String> pieces) {
		String Mark = "\u00a7\u00a7\u00a7";
		PooledChars joined = PooledChars.ofInt(64);
		PooledChars escaped = PooledChars.ofInt(64);
		try {
			for (int i = 0; i < styles_n; i++) {
				if (i > 0) {
					joined.add(44);
				}
				joined.addRange(chars(styles_a[styles_o + i]!), 0, styles_a[styles_o + i]!.length);
			}
			int rest_p = joined.asSpan();
			Uint16List rest_a = joined._items ?? emptyU16;
			int rest_o = rest_p ~/ 67108864;
			int rest_n = rest_p % 67108864;
			int found;
			while ((found = CharSpan.indexOf(rest_a, rest_o, rest_n, chars("\\,"), 0, 2)) >= 0) {
				escaped.addRange(rest_a, rest_o, found);
				escaped.addRange(chars("\u00a7\u00a7\u00a7"), 0, 3);
				int t6479_o = rest_o + (found + 2);
				int t6480_n = rest_n - (found + 2);
				rest_a = rest_a;
				rest_o = t6479_o;
				rest_n = t6480_n;
			}
			escaped.addRange(rest_a, rest_o, rest_n);
			this._scratch.truncate(0);
			int text_p = escaped.asSpan();
			Uint16List text_a = escaped._items ?? emptyU16;
			int text_o = text_p ~/ 67108864;
			int text_n = text_p % 67108864;
			for (int at = 0; at < text_n; at++) {
				if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o + at, text_n - at, chars("\u00a7\u00a7\u00a7"), 0, 3)) {
					this._scratch.add(44);
					at += "\u00a7\u00a7\u00a7".length - 1;
				} else {
					int t6481_p;
					if (((t6481_p = text_a[text_o + at]) == 44) || (t6481_p == 59)) {
						int t6485_p = this._scratch.asSpan();
						Uint16List t6482_a = this._scratch._items ?? emptyU16;
						int t6483_o = t6485_p ~/ 67108864;
						int t6484_n = t6485_p % 67108864;
						pieces.add(this.makeString(t6482_a, t6483_o, t6484_n));
						this._scratch.truncate(0);
					} else {
						this._scratch.add(text_a[text_o + at]);
					}
				}
			}
			int t6489_p = this._scratch.asSpan();
			Uint16List t6486_a = this._scratch._items ?? emptyU16;
			int t6487_o = t6489_p ~/ 67108864;
			int t6488_n = t6489_p % 67108864;
			pieces.add(this.makeString(t6486_a, t6487_o, t6488_n));
		} finally {
			joined.dispose();
			escaped.dispose();
		}
	}

	void setClass(String ids, String className) {
		Uint16List t6490_a = chars(ids);
		int t6491_o = 0;
		int t6492_n = ids.length;
		int t6493_c = 44;
		int t6494_s = 0;
		int t6495_e = CharSpan.splitEnd(t6490_a, t6491_o, t6492_n, t6494_s, t6493_c);
		for (; t6494_s <= t6492_n; t6494_s = t6495_e + 1, t6495_e = CharSpan.splitEnd(t6490_a, t6491_o, t6492_n, t6494_s, t6493_c)) {
			{
				Uint16List id_a = chars(ids);
				int id_o = t6494_s;
				int id_n = t6495_e - t6494_s;
				int t6496_p;
				if ((t6496_p = this.lookupIndex(id_a, id_o, id_n, this._nodeOf)) >= 0) {
					this._nodes.getItem(t6496_p).classes.add(className);
				}
				int t6497_p;
				if ((t6497_p = this.lookupIndex(id_a, id_o, id_n, this._edgeOf)) >= 0) {
					this._edges.getItem(t6497_p).classes.add(className);
				}
				int t6498_p;
				if ((t6498_p = this.lookupIndex(id_a, id_o, id_n, this._flowOf)) >= 0) {
					this._flows.getItem(t6498_p).classes.add(className);
				}
			}
		}
	}

	void setLink(Uint16List ids_a, int ids_o, int ids_n, String link, String? target) {
		Uint16List t6499_a = ids_a;
		int t6500_o = ids_o;
		int t6501_n = ids_n;
		int t6502_c = 44;
		int t6503_s = 0;
		int t6504_e = CharSpan.splitEnd(t6499_a, t6500_o, t6501_n, t6503_s, t6502_c);
		for (; t6503_s <= t6501_n; t6503_s = t6504_e + 1, t6504_e = CharSpan.splitEnd(t6499_a, t6500_o, t6501_n, t6503_s, t6502_c)) {
			{
				int t6505_p;
				if ((t6505_p = this.lookupIndex(ids_a, ids_o + t6503_s, t6504_e - t6503_s, this._nodeOf)) >= 0) {
					this._nodes.getItem(t6505_p).link = link;
					this._nodes.getItem(t6505_p).linkTarget = target;
				}
			}
		}
		this.setClass(String.fromCharCodes(ids_a, ids_o, ids_o + ids_n), "clickable");
	}

	void addMember(String member, int depth) {
		if ((depth > 0) && (!AgentflowParser.isBlank(chars(member), 0, member.length))) {
			this._members.add(member);
		}
	}

	String addFlow(String? id, String title, int titleType, int frame, String? direction) {
		if (id == null) {
			int buffer_n = 128;
			int buffer_o = stack.allocU16(buffer_n);
			Uint16List buffer_a = stack.u16;
			final buffer_ma = buffer_a;
			final buffer_mo = buffer_o;
			try {
				Int32List written = Int32List(1);
				CharSpan.tryWrite(buffer_a, buffer_o, buffer_n, "subGraph${this._flowCount}", written);
				id = this.internCharSpan(buffer_a, buffer_o, written[0]);
			} finally {
				stack.freeU16(buffer_ma, buffer_mo);
			}
		} else {
			id = this.internString(id!);
		}
		this._flowCount++;
		int idIndex = this.idIndex(id!);
		int existing = this._flowOf.getItem(idIndex);
		AgentflowFlow flow;
		if (existing < 0) {
			AgentflowFlow t6506_new = AgentflowFlow(id!);
			t6506_new.title = title;
			t6506_new.labelType = titleType;
			t6506_new.direction = direction;
			flow = t6506_new;
		} else {
			flow = this._flows.getItem(existing);
			if (title.length > 0) {
				flow.title = title;
			}
			if (direction != null) {
				flow.direction = direction!;
			}
		}
		int target = (existing >= 0) ? existing : this._flows.count;
		this._stamp++;
		int t6510_p = this._members.asSpan();
		List<String?> t6507_a = this._members._items ?? (const <String?>[]);
		int t6508_o = t6510_p ~/ 67108864;
		int t6509_n = t6510_p % 67108864;
		List<String?> members_a = t6507_a;
		int members_o = t6508_o + frame;
		int members_n = t6509_n - frame;
		for (int i = 0; i < members_n; i++) {
			int member = this.idIndex(members_a[members_o + i]!);
			if (this._seenIn.getItem(member) == this._stamp) {
				continue;
			}
			this._seenIn.setItem(member, this._stamp);
			if (((this._memberOf.getItem(member) >= 0) || (member == idIndex)) || this._global.getItem(member)) {
				continue;
			}
			flow.nodes.add(this._ids.getItem(member));
		}
		List<String> t6511_l = flow.nodes;
		int t6512_n = t6511_l.length;
		for (int t6513_i = 0; t6513_i < t6512_n; t6513_i++) {
			String member = t6511_l[t6513_i];
			{
				int index = this.idIndex(member);
				if (this._memberOf.getItem(index) < 0) {
					this._memberOf.setItem(index, target);
				}
			}
		}
		if (existing < 0) {
			this._flows.add(flow);
			this._flowOf.setItem(idIndex, target);
		}
		return id!;
	}

	void checkElements() {
		this._cursor.advance(math.min(this.token.start, this._text_n) - this._cursor.position);
		this._guard.elements(this._nodes.count + this._edges.count, this._cursor);
	}

	bool finish() {
		int t6517_p = this._tooltips.asSpan();
		List<(String, String)?> t6514_a = this._tooltips._items ?? (List<(String, String)?>.empty());
		int t6515_o = t6517_p ~/ 67108864;
		int t6516_n = t6517_p % 67108864;
		List<(String, String)?> t6518_a = t6514_a;
		int t6519_o = t6515_o;
		int t6520_n = t6516_n;
		for (int t6521_i = 0; t6521_i < t6520_n; t6521_i++) {
			(String, String) tooltip = t6518_a[t6519_o + t6521_i]!;
			{
				int t6522_p;
				if ((t6522_p = this.lookupIndex(chars(tooltip.$1), 0, tooltip.$1.length, this._nodeOf)) >= 0) {
					this._nodes.getItem(t6522_p).tooltip = tooltip.$2;
				}
			}
		}
		List<AgentflowNode> t6523_l = this._document.nodes;
		int t6527_p = this._nodes.asSpan();
		List<AgentflowNode?> t6524_a = this._nodes._items ?? (const <AgentflowNode?>[]);
		int t6525_o = t6527_p ~/ 67108864;
		int t6526_n = t6527_p % 67108864;
		for (int t6528_i = 0; t6528_i < t6526_n; t6528_i++) {
			t6523_l.add(t6524_a[t6525_o + t6528_i]!);
		}
		List<AgentflowEdge> t6529_l = this._document.edges;
		int t6533_p = this._edges.asSpan();
		List<AgentflowEdge?> t6530_a = this._edges._items ?? (const <AgentflowEdge?>[]);
		int t6531_o = t6533_p ~/ 67108864;
		int t6532_n = t6533_p % 67108864;
		for (int t6534_i = 0; t6534_i < t6532_n; t6534_i++) {
			t6529_l.add(t6530_a[t6531_o + t6534_i]!);
		}
		List<AgentflowFlow> t6535_l = this._document.flows;
		int t6539_p = this._flows.asSpan();
		List<AgentflowFlow?> t6536_a = this._flows._items ?? (const <AgentflowFlow?>[]);
		int t6537_o = t6539_p ~/ 67108864;
		int t6538_n = t6539_p % 67108864;
		for (int t6540_i = 0; t6540_i < t6538_n; t6540_i++) {
			t6535_l.add(t6536_a[t6537_o + t6540_i]!);
		}
		List<AgentflowClass> t6541_l = this._document.classes;
		int t6545_p = this._classes.asSpan();
		List<AgentflowClass?> t6542_a = this._classes._items ?? (const <AgentflowClass?>[]);
		int t6543_o = t6545_p ~/ 67108864;
		int t6544_n = t6545_p % 67108864;
		for (int t6546_i = 0; t6546_i < t6544_n; t6546_i++) {
			t6541_l.add(t6542_a[t6543_o + t6546_i]!);
		}
		return true;
	}

	String label(Uint16List text_a, int text_o, int text_n) {
		int t6550_p = AgentflowParser.trimJs(text_a, text_o, text_n);
		Uint16List t6547_a = text_a;
		int t6548_o = t6550_p ~/ 67108864;
		int t6549_n = t6550_p % 67108864;
		text_a = t6547_a;
		text_o = t6548_o;
		text_n = t6549_n;
		if (((text_n >= 2) && (text_a[text_o] == 34)) && (text_a[text_o + (text_n - 1)] == 34)) {
			int t6551_o = text_o + 1;
			int t6552_n = (text_n - 1) - 1;
			text_a = text_a;
			text_o = t6551_o;
			text_n = t6552_n;
		}
		return this.makeString(text_a, text_o, text_n);
	}

	String makeString(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		PooledChars restored = PooledChars.ofInt(text_n);
		try {
			FlowchartText.restore(text_a, text_o, text_n, restored);
			int t6557_p = restored.asSpan();
			Uint16List t6554_a = restored._items ?? emptyU16;
			int t6555_o = t6557_p ~/ 67108864;
			int t6556_n = t6557_p % 67108864;
			return String.fromCharCodes(t6554_a, t6555_o, t6555_o + t6556_n);
		} finally {
			restored.dispose();
		}
	}

	static int trimJs(Uint16List text_a, int text_o, int text_n) {
		int start = 0;
		while ((start < text_n) && PreambleParser.isSpace(text_a[text_o + start])) {
			start++;
		}
		int end = text_n;
		while ((end > start) && PreambleParser.isSpace(text_a[text_o + (end - 1)])) {
			end--;
		}
		return (text_o + start) * 67108864 + (end - start);
	}

	static bool isBlank(Uint16List text_a, int text_o, int text_n) {
		int t6561_p = AgentflowParser.trimJs(text_a, text_o, text_n);
		Uint16List t6558_a = text_a;
		int t6559_o = t6561_p ~/ 67108864;
		int t6560_n = t6561_p % 67108864;
		return t6560_n == 0;
	}

	static String normalizeDirection(Uint16List direction_a, int direction_o, int direction_n) {
		int text_p = AgentflowParser.trimJs(direction_a, direction_o, direction_n);
		Uint16List text_a = direction_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		return (CharSpan.isText(text_a, text_o, text_n, "TB") || CharSpan.isText(text_a, text_o, text_n, "TD")) ? "TB" : (CharSpan.isText(text_a, text_o, text_n, "BT") ? "BT" : (CharSpan.isText(text_a, text_o, text_n, "LR") ? "LR" : (CharSpan.isText(text_a, text_o, text_n, "RL") ? "RL" : (CharSpan.isText(text_a, text_o, text_n, "<") ? "RL" : (CharSpan.isText(text_a, text_o, text_n, "^") ? "BT" : (CharSpan.isText(text_a, text_o, text_n, ">") ? "LR" : (CharSpan.isText(text_a, text_o, text_n, "v") ? "TB" : (String.fromCharCodes(text_a, text_o, text_o + text_n)))))))));
	}

	bool fail(String? expected, String? message) {
		if (this._error == null) {
			this._errorAt = this._at;
			this._error = message ?? expected;
			this._expected = message == null;
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, int bodyStart) {
		AgentflowToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t6562_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t6562_t.$1;
		int column = t6562_t.$2;
		(int, int) t6563_t = TextPosition.of(source_a, source_o, source_n, bodyStart);
		int bodyLine = t6563_t.$1;
		int sourceLine = (line + bodyLine) - 1;
		String message;
		if (token.kind == 1) {
			message = "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}";
		} else if (this._expected) {
			message = "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._error ?? ""}, got '${AgentflowParser.name(token.kind)}'";
		} else {
			message = this._error ?? "The agentflow diagram did not parse.";
		}
		this._context.addErrorStringIntIntInt(message, sourceLine, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t6564_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t6564_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}

	static String name(int kind) {
		return ((kind == 0) || (kind == 2)) ? "EOF" : ((((kind == 8) || (kind == 9)) || (kind == 10)) ? "SHAPE_DATA" : ((kind == 14) ? "STR" : ((kind == 13) ? "MD_STR" : ((kind == 23) ? "GRAPH" : ((kind == 24) ? "flow" : ((kind == 25) ? "connector" : ((kind == 26) ? "global" : ((kind == 27) ? "end" : ((kind == 45) ? "LINK" : ((kind == 46) ? "START_LINK" : ((kind == 69) ? "COMMENT" : ((kind == 50) ? "TEXT" : ((kind == 70) ? "NODE_STRING" : ((kind == 73) ? "PIPE" : ((kind == 74) ? "PS" : ((kind == 75) ? "PE" : ((kind == 76) ? "SQS" : ((kind == 77) ? "SQE" : ((kind == 78) ? "DIAMOND_START" : ((kind == 79) ? "DIAMOND_STOP" : ((kind == 52) ? "STADIUMEND" : ((kind == 54) ? "SUBROUTINEEND" : ((kind == 58) ? "CYLINDEREND" : ((kind == 60) ? "DOUBLECIRCLEEND" : ((kind == 62) ? "TRAPEND" : ((kind == 64) ? "INVTRAPEND" : ((kind == 49) ? "-)" : ((kind == 80) ? "NEWLINE" : ((kind == 81) ? "SPACE" : InvariantCase.toUpperInvariantString((kind == 0) ? "End" : ((kind == 1) ? "Error" : ((kind == 2) ? "Eof" : ((kind == 3) ? "AccTitle" : ((kind == 4) ? "AccTitleValue" : ((kind == 5) ? "AccDescr" : ((kind == 6) ? "AccDescrValue" : ((kind == 7) ? "AccDescrMultilineValue" : ((kind == 8) ? "ShapeDataStart" : ((kind == 9) ? "ShapeData" : ((kind == 10) ? "ShapeDataString" : ((kind == 11) ? "CallbackName" : ((kind == 12) ? "CallbackArgs" : ((kind == 13) ? "MdStr" : ((kind == 14) ? "Str" : ((kind == 15) ? "Style" : ((kind == 16) ? "Default" : ((kind == 17) ? "LinkStyle" : ((kind == 18) ? "Interpolate" : ((kind == 19) ? "ClassDef" : ((kind == 20) ? "Class" : ((kind == 21) ? "Href" : ((kind == 22) ? "Click" : ((kind == 23) ? "Graph" : ((kind == 24) ? "Flow" : ((kind == 25) ? "Connector" : ((kind == 26) ? "Global" : ((kind == 27) ? "EndKeyword" : ((kind == 28) ? "LinkTarget" : ((kind == 29) ? "NoDir" : ((kind == 30) ? "Dir" : ((kind == 31) ? "DirectionTb" : ((kind == 32) ? "DirectionBt" : ((kind == 33) ? "DirectionRl" : ((kind == 34) ? "DirectionLr" : ((kind == 35) ? "DirectionTd" : ((kind == 36) ? "LinkId" : ((kind == 37) ? "Num" : ((kind == 38) ? "Brkt" : ((kind == 39) ? "StyleSeparator" : ((kind == 40) ? "Colon" : ((kind == 41) ? "Amp" : ((kind == 42) ? "Semi" : ((kind == 43) ? "Comma" : ((kind == 44) ? "Mult" : ((kind == 45) ? "Link" : ((kind == 46) ? "StartLink" : ((kind == 47) ? "EdgeText" : ((kind == 48) ? "EllipseStart" : ((kind == 49) ? "EllipseEnd" : ((kind == 50) ? "Text" : ((kind == 51) ? "StadiumStart" : ((kind == 52) ? "StadiumEnd" : ((kind == 53) ? "SubroutineStart" : ((kind == 54) ? "SubroutineEnd" : ((kind == 55) ? "VertexWithPropsStart" : ((kind == 56) ? "TagEnd" : ((kind == 57) ? "CylinderStart" : ((kind == 58) ? "CylinderEnd" : ((kind == 59) ? "DoubleCircleStart" : ((kind == 60) ? "DoubleCircleEnd" : ((kind == 61) ? "TrapStart" : ((kind == 62) ? "TrapEnd" : ((kind == 63) ? "InvTrapStart" : ((kind == 64) ? "InvTrapEnd" : ((kind == 65) ? "TagStart" : ((kind == 66) ? "Up" : ((kind == 67) ? "Sep" : ((kind == 68) ? "Down" : ((kind == 69) ? "Comment" : ((kind == 70) ? "NodeString" : ((kind == 71) ? "Minus" : ((kind == 72) ? "UnicodeText" : ((kind == 73) ? "Pipe" : ((kind == 74) ? "Ps" : ((kind == 75) ? "Pe" : ((kind == 76) ? "Sqs" : ((kind == 77) ? "Sqe" : ((kind == 78) ? "DiamondStart" : ((kind == 79) ? "DiamondStop" : ((kind == 80) ? "NewLine" : ((kind == 81) ? "Space" : NumberFormat.toDecimal(kind, 0))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))));
	}
}
