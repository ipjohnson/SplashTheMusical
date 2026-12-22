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
		int t6166_o = text_o;
		int t6167_n = text_n;
		this.text_a = text_a;
		this._text_o = t6166_o;
		this._text_n = t6167_n;
		int t6168_o = tokens_o;
		int t6169_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t6168_o;
		this._tokens_n = t6169_n;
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
			int t6174_p = text.asSpan();
			Uint16List t6171_a = text._items ?? emptyU16;
			int t6172_o = t6174_p ~/ 67108864;
			int t6173_n = t6174_p % 67108864;
			int lexError = AgentflowLexer.lex(t6171_a, t6172_o, t6173_n, tokens);
			if (lexError >= 0) {
				tokens.add(AgentflowToken.ofAgentflowTokenKindIntInt(1, lexError, 0));
				tokens.add(AgentflowToken.ofAgentflowTokenKindIntInt(0, text.count, 0));
			}
			AgentflowDocument document = AgentflowDocument();
			int t6178_p = text.asSpan();
			Uint16List t6175_a = text._items ?? emptyU16;
			int t6176_o = t6178_p ~/ 67108864;
			int t6177_n = t6178_p % 67108864;
			int t6182_p = tokens.asSpan();
			List<AgentflowToken?> t6179_a = tokens._items ?? (const <AgentflowToken?>[]);
			int t6180_o = t6182_p ~/ 67108864;
			int t6181_n = t6182_p % 67108864;
			AgentflowParser parser = AgentflowParser.ofCharSpanAgentflowTokenSpanDiagramParseContextAgentflowDocument(t6175_a, t6176_o, t6177_n, t6179_a, t6180_o, t6181_n, context, document);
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
		int t6184_s = math.max(token.length, 0);
		return (this._text_o + token.start) * 67108864 + t6184_s;
	}

	bool parseStart() {
		int t6185_p;
		while ((((t6185_p = this.peek) == 81) || (t6185_p == 80)) || (t6185_p == 69)) {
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
			int t6186_p;
			if ((((t6186_p = this.peek) == 42) || (t6186_p == 80)) || (t6186_p == 69)) {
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
			int t6187_s = this.peek;
			if (t6187_s == 0) {
				return (depth == 0) || this.fail("'end'", null);
			} else if (t6187_s == 27) {
				return (depth > 0) || this.fail("a statement", null);
			} else if (t6187_s == 42) {
				this.addMember(";", depth);
				this._at++;
				continue;
			} else if ((((t6187_s == 80) || (t6187_s == 81)) || (t6187_s == 2)) || (t6187_s == 69)) {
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
		int t6188_s = this.peek;
		if (t6188_s == 15) {
			return this.parseStyle() && this.separator();
		} else if (t6188_s == 17) {
			return this.parseLinkStyle() && this.separator();
		} else if (t6188_s == 19) {
			return this.parseClassDef() && this.separator();
		} else if (t6188_s == 20) {
			return this.parseClass() && this.separator();
		} else if (t6188_s == 22) {
			return this.parseClick() && this.separator();
		} else if (t6188_s == 24) {
			return this.parseFlow(depth);
		} else if (t6188_s == 26) {
			return this.parseGlobal(depth);
		} else if (t6188_s == 25) {
			return this.parseConnector(depth);
		} else if (((((t6188_s == 31) || (t6188_s == 32)) || (t6188_s == 33)) || (t6188_s == 34)) || (t6188_s == 35)) {
			if (depth > 0) {
				int t6189_s;
				this._frameDirections.setItem(this._frameDirections.count - 1, ((t6189_s = this.peek) == 31) ? "TB" : ((t6189_s == 32) ? "BT" : ((t6189_s == 33) ? "RL" : ((t6189_s == 34) ? "LR" : "TD"))));
			}
			this._at++;
			return true;
		} else if (t6188_s == 3) {
			this._at++;
			if (this.peek != 4) {
				return this.fail("'acc_title_value'", null);
			}
			int t6193_p = this.textOf(this.token);
			Uint16List t6190_a = this.text_a;
			int t6191_o = t6193_p ~/ 67108864;
			int t6192_n = t6193_p % 67108864;
			int t6197_p = AgentflowParser.trimJs(t6190_a, t6191_o, t6192_n);
			Uint16List t6194_a = t6190_a;
			int t6195_o = t6197_p ~/ 67108864;
			int t6196_n = t6197_p % 67108864;
			this._document.accessibilityTitle = this.makeString(t6194_a, t6195_o, t6196_n);
			this.addMember(this._document.accessibilityTitle!, depth);
			this._at++;
			return true;
		} else if (t6188_s == 5) {
			this._at++;
			if (this.peek != 6) {
				return this.fail("'acc_descr_value'", null);
			}
			int t6201_p = this.textOf(this.token);
			Uint16List t6198_a = this.text_a;
			int t6199_o = t6201_p ~/ 67108864;
			int t6200_n = t6201_p % 67108864;
			int t6205_p = AgentflowParser.trimJs(t6198_a, t6199_o, t6200_n);
			Uint16List t6202_a = t6198_a;
			int t6203_o = t6205_p ~/ 67108864;
			int t6204_n = t6205_p % 67108864;
			this._document.accessibilityDescription = this.makeString(t6202_a, t6203_o, t6204_n);
			this.addMember(this._document.accessibilityDescription!, depth);
			this._at++;
			return true;
		} else if (t6188_s == 7) {
			int t6209_p = this.textOf(this.token);
			Uint16List t6206_a = this.text_a;
			int t6207_o = t6209_p ~/ 67108864;
			int t6208_n = t6209_p % 67108864;
			int t6213_p = AgentflowParser.trimJs(t6206_a, t6207_o, t6208_n);
			Uint16List t6210_a = t6206_a;
			int t6211_o = t6213_p ~/ 67108864;
			int t6212_n = t6213_p % 67108864;
			this._document.accessibilityDescription = this.makeString(t6210_a, t6211_o, t6212_n);
			this.addMember(this._document.accessibilityDescription!, depth);
			this._at++;
			return true;
		} else {
			return this.parseVertexStatement(depth) && this.separator();
		}
	}

	bool separator() {
		int t6214_p;
		if (((((t6214_p = this.peek) == 80) || (t6214_p == 42)) || (t6214_p == 2)) || (t6214_p == 69)) {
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
				(int, int) t6215_t = this.readShapeDataRange();
				shapeData_1 = t6215_t.$1;
				shapeData_2 = t6215_t.$2;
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
		int t6216_s = this.peek;
		if (t6216_s == 76) {
			shape = "square";
			close = 77;
		} else if (t6216_s == 59) {
			shape = "doublecircle";
			close = 60;
		} else if ((t6216_s == 74) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 74)) {
			this._at++;
			shape = "circle";
			close = 75;
		} else if (t6216_s == 74) {
			shape = "round";
			close = 75;
		} else if (t6216_s == 48) {
			shape = "ellipse";
			close = 49;
		} else if (t6216_s == 51) {
			shape = "stadium";
			close = 52;
		} else if (t6216_s == 53) {
			shape = "subroutine";
			close = 54;
		} else if (t6216_s == 57) {
			shape = "cylinder";
			close = 58;
		} else if ((t6216_s == 78) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 78)) {
			this._at++;
			shape = "hexagon";
			close = 79;
		} else if (t6216_s == 78) {
			shape = "diamond";
			close = 79;
		} else if (t6216_s == 56) {
			shape = "odd";
			close = 77;
		} else if (t6216_s == 61) {
			shape = "trapezoid";
			close = 62;
		} else if (t6216_s == 63) {
			shape = "inv_trapezoid";
			close = 64;
		} else if (t6216_s == 55) {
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
		String t6217_p;
		if (((t6217_p = shape) == "trapezoid") || (t6217_p == "inv_trapezoid")) {
			if (this.peek == ((shape == "trapezoid") ? 64 : 62)) {
				(String, int) t6218_t = (shape == "trapezoid") ? ("lean_right", 64) : ("lean_left", 62);
				shape = t6218_t.$1;
				close = t6218_t.$2;
			}
		}
		if (this.peek != close) {
			return this.fail("'${AgentflowParser.name(close)}'", null);
		}
		this._at++;
		String t6219_p;
		if (((t6219_p = shape) == "circle") || (t6219_p == "hexagon")) {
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
		int t6220_s = this.peek;
		if (t6220_s == 14) {
			type[0] = stringType;
		} else if (t6220_s == 13) {
			type[0] = 2;
		} else if (allowed(t6220_s)) {
			type[0] = 0;
		} else {
			type[0] = 0;
			return this.fail("text", null);
		}
		int t6224_p = this.textOf(this.token);
		Uint16List t6221_a = this.text_a;
		int t6222_o = t6224_p ~/ 67108864;
		int t6223_n = t6224_p % 67108864;
		this._scratch.addRange(t6221_a, t6222_o, t6223_n);
		this._at++;
		while (allowed(this.peek)) {
			int t6228_p = this.textOf(this.token);
			Uint16List t6225_a = this.text_a;
			int t6226_o = t6228_p ~/ 67108864;
			int t6227_n = t6228_p % 67108864;
			this._scratch.addRange(t6225_a, t6226_o, t6227_n);
			this._at++;
		}
		return true;
	}

	bool parseText(List<String?> text, Int32List type) {
		text[0] = "";
		if (!this.readText(AgentflowParser.isTextToken, 1, type)) {
			return false;
		}
		int t6232_p = this._scratch.asSpan();
		Uint16List t6229_a = this._scratch._items ?? emptyU16;
		int t6230_o = t6232_p ~/ 67108864;
		int t6231_n = t6232_p % 67108864;
		text[0] = this.label(t6229_a, t6230_o, t6231_n);
		return true;
	}

	bool parseLink(List<AgentflowParserLinkInfo> link) {
		link[0] = AgentflowParserLinkInfo();
		String? id = null;
		if (this.peek == 36) {
			int t6236_p = this.textOf(this.token);
			Uint16List t6233_a = this.text_a;
			int t6234_o = t6236_p ~/ 67108864;
			int t6235_n = t6236_p % 67108864;
			id = String.fromCharCodes(t6233_a, t6234_o, t6234_o + t6235_n);
			this._at++;
		}
		if (this.peek == 45) {
			int t6240_p = this.textOf(this.token);
			Uint16List t6237_a = this.text_a;
			int t6238_o = t6240_p ~/ 67108864;
			int t6239_n = t6240_p % 67108864;
			AgentflowParserLinkInfo t6241_new = AgentflowParser.destructLink(t6237_a, t6238_o, t6239_n).copy();
			t6241_new.id = id;
			link[0] = t6241_new;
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
				AgentflowParserLinkInfo t6242_new = link[0].copy();
				t6242_new.label = label[0]!;
				t6242_new.labelType = type[0];
				link[0] = t6242_new;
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
		int t6246_p = this._scratch.asSpan();
		Uint16List t6243_a = this._scratch._items ?? emptyU16;
		int t6244_o = t6246_p ~/ 67108864;
		int t6245_n = t6246_p % 67108864;
		String edgeLabel = this.label(t6243_a, t6244_o, t6245_n);
		if (this.peek != 45) {
			return this.fail("'LINK'", null);
		}
		int t6250_p = this.textOf(this.token);
		Uint16List t6247_a = this.text_a;
		int t6248_o = t6250_p ~/ 67108864;
		int t6249_n = t6250_p % 67108864;
		AgentflowParserLinkInfo t6251_new = AgentflowParser.destructLink(t6247_a, t6248_o, t6249_n).copy();
		t6251_new.id = id;
		t6251_new.label = edgeLabel;
		t6251_new.labelType = edgeType[0];
		link[0] = t6251_new;
		this._at++;
		return true;
	}

	static AgentflowParserLinkInfo destructLink(Uint16List link_a, int link_o, int link_n) {
		int text_p = AgentflowParser.trimJs(link_a, link_o, link_n);
		Uint16List text_a = link_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		int t6252_s;
		return ((t6252_s = text_a[text_o + (text_n - 1)]) == 62) ? (AgentflowParserLinkInfo.ofAgentflowEdgeKindIntStringStringAgentflowLabelType(0, text_n - 2, null, null, 0)) : ((t6252_s == 120) ? (AgentflowParserLinkInfo.ofAgentflowEdgeKindIntStringStringAgentflowLabelType(1, text_n - 2, null, null, 0)) : (AgentflowParserLinkInfo.ofAgentflowEdgeKindIntStringStringAgentflowLabelType(2, CharSpan.countCharSpanChar(text_a, text_o, text_n, 46), null, null, 0)));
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
				int t6257_p = styles.asSpan();
				List<String?> t6254_a = styles._items ?? (const <String?>[]);
				int t6255_o = t6257_p ~/ 67108864;
				int t6256_n = t6257_p % 67108864;
				List<String?> t6258_a = t6254_a;
				int t6259_o = t6255_o;
				int t6260_n = t6256_n;
				for (int t6261_i = 0; t6261_i < t6260_n; t6261_i++) {
					String style = t6258_a[t6259_o + t6261_i]!;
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
					int t6266_p = this.textOf(this.token);
					Uint16List t6263_a = this.text_a;
					int t6264_o = t6266_p ~/ 67108864;
					int t6265_n = t6266_p % 67108864;
					positions.add(AgentflowParser.edgeIndex(t6263_a, t6264_o, t6265_n));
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
				int t6270_p = positions.asSpan();
				Int32List t6267_a = positions._items ?? emptyI32;
				int t6268_o = t6270_p ~/ 67108864;
				int t6269_n = t6270_p % 67108864;
				if (!this.updateInterpolate(t6267_a, t6268_o, t6269_n, curve[0]!)) {
					return false;
				}
				if (this.peek != 81) {
					return true;
				}
				this._at++;
			}
			bool t6279_b = this.parseStyles(styles);
			if (t6279_b) {
				int t6274_p = positions.asSpan();
				Int32List t6271_a = positions._items ?? emptyI32;
				int t6272_o = t6274_p ~/ 67108864;
				int t6273_n = t6274_p % 67108864;
				int t6278_p = styles.asSpan();
				List<String?> t6275_a = styles._items ?? (const <String?>[]);
				int t6276_o = t6278_p ~/ 67108864;
				int t6277_n = t6278_p % 67108864;
				t6279_b = this.updateEdgeStyles(t6271_a, t6272_o, t6273_n, t6275_a, t6276_o, t6277_n);
			}
			return t6279_b;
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
			int t6284_p = styles.asSpan();
			List<String?> t6281_a = styles._items ?? (const <String?>[]);
			int t6282_o = t6284_p ~/ 67108864;
			int t6283_n = t6284_p % 67108864;
			this.addClass(ids[0]!, t6281_a, t6282_o, t6283_n);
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
		int t6285_s = this.peek;
		if (t6285_s == 11) {
			this._at++;
			if (this.peek == 12) {
				this._at++;
			}
			if ((this.peek == 81) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 14)) {
				int t6289_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t6286_a = this.text_a;
				int t6287_o = t6289_p ~/ 67108864;
				int t6288_n = t6289_p % 67108864;
				tooltip = String.fromCharCodes(t6286_a, t6287_o, t6287_o + t6288_n);
				this._at += 2;
			}
			this.setClass(String.fromCharCodes(ids_a, ids_o, ids_o + ids_n), "clickable");
		} else if ((t6285_s == 21) || (t6285_s == 14)) {
			if (this.peek == 21) {
				this._at++;
				if (this.peek != 14) {
					return this.fail("'STR'", null);
				}
			}
			int t6293_p = this.textOf(this.token);
			Uint16List t6290_a = this.text_a;
			int t6291_o = t6293_p ~/ 67108864;
			int t6292_n = t6293_p % 67108864;
			String link = String.fromCharCodes(t6290_a, t6291_o, t6291_o + t6292_n);
			this._at++;
			String? target = null;
			if ((this.peek == 81) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 14)) {
				int t6297_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t6294_a = this.text_a;
				int t6295_o = t6297_p ~/ 67108864;
				int t6296_n = t6297_p % 67108864;
				tooltip = String.fromCharCodes(t6294_a, t6295_o, t6295_o + t6296_n);
				this._at += 2;
			}
			if ((this.peek == 81) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 28)) {
				int t6301_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t6298_a = this.text_a;
				int t6299_o = t6301_p ~/ 67108864;
				int t6300_n = t6301_p % 67108864;
				target = String.fromCharCodes(t6298_a, t6299_o, t6299_o + t6300_n);
				this._at += 2;
			}
			this.setLink(ids_a, ids_o, ids_n, link, target);
		} else {
			if (!this.parseAlphaNum(List<String?>.filled(1, null))) {
				return false;
			}
			if ((this.peek == 81) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 14)) {
				int t6305_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t6302_a = this.text_a;
				int t6303_o = t6305_p ~/ 67108864;
				int t6304_n = t6305_p % 67108864;
				tooltip = String.fromCharCodes(t6302_a, t6303_o, t6303_o + t6304_n);
				this._at += 2;
			}
			this.setClass(String.fromCharCodes(ids_a, ids_o, ids_o + ids_n), "clickable");
		}
		if (tooltip != null) {
			Uint16List t6306_a = ids_a;
			int t6307_o = ids_o;
			int t6308_n = ids_n;
			int t6309_c = 44;
			int t6310_s = 0;
			int t6311_e = CharSpan.splitEnd(t6306_a, t6307_o, t6308_n, t6310_s, t6309_c);
			for (; t6310_s <= t6308_n; t6310_s = t6311_e + 1, t6311_e = CharSpan.splitEnd(t6306_a, t6307_o, t6308_n, t6310_s, t6309_c)) {
				{
					this._tooltips.add((this.internCharSpan(ids_a, ids_o + t6310_s, t6311_e - t6310_s), tooltip!));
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
			int t6315_p = this._scratch.asSpan();
			Uint16List t6312_a = this._scratch._items ?? emptyU16;
			int t6313_o = t6315_p ~/ 67108864;
			int t6314_n = t6315_p % 67108864;
			int t6319_p = AgentflowParser.trimJs(t6312_a, t6313_o, t6314_n);
			Uint16List t6316_a = t6312_a;
			int t6317_o = t6319_p ~/ 67108864;
			int t6318_n = t6319_p % 67108864;
			id = this.makeString(t6316_a, t6317_o, t6318_n);
			titleType[0] = 0;
			if (this.peek == 76) {
				this._at++;
				if (!this.readText(AgentflowParser.isTextToken, 1, titleType)) {
					return false;
				}
				int t6323_p = this._scratch.asSpan();
				Uint16List t6320_a = this._scratch._items ?? emptyU16;
				int t6321_o = t6323_p ~/ 67108864;
				int t6322_n = t6323_p % 67108864;
				int t6327_p = AgentflowParser.trimJs(t6320_a, t6321_o, t6322_n);
				Uint16List t6324_a = t6320_a;
				int t6325_o = t6327_p ~/ 67108864;
				int t6326_n = t6327_p % 67108864;
				title = this.makeString(t6324_a, t6325_o, t6326_n);
				if (this.peek != 77) {
					return this.fail("'SQE'", null);
				}
				this._at++;
			}
			if (AgentflowParser.isShapeData(this.peek)) {
				(int, int) t6328_t = this.readShapeDataRange();
				shapeData_1 = t6328_t.$1;
				shapeData_2 = t6328_t.$2;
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
		int t6332_p = this._members.asSpan();
		List<String?> t6329_a = this._members._items ?? (const <String?>[]);
		int t6330_o = t6332_p ~/ 67108864;
		int t6331_n = t6332_p % 67108864;
		List<String?> t6333_a = t6329_a;
		int t6334_o = t6330_o + frame;
		int t6335_n = t6331_n - frame;
		for (int t6336_i = 0; t6336_i < t6335_n; t6336_i++) {
			String member = t6333_a[t6334_o + t6336_i]!;
			{
				int index = this.idIndex(member);
				if (!this._global.getItem(index)) {
					this._global.setItem(index, true);
					this._document.globalNodes.add(this._ids.getItem(index));
				}
			}
		}
		int t6340_p = this._flows.asSpan();
		List<AgentflowFlow?> t6337_a = this._flows._items ?? (const <AgentflowFlow?>[]);
		int t6338_o = t6340_p ~/ 67108864;
		int t6339_n = t6340_p % 67108864;
		List<AgentflowFlow?> t6341_a = t6337_a;
		int t6342_o = t6338_o;
		int t6343_n = t6339_n;
		for (int t6344_i = 0; t6344_i < t6343_n; t6344_i++) {
			AgentflowFlow flow = t6341_a[t6342_o + t6344_i]!;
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
		int t6348_p = this._scratch.asSpan();
		Uint16List t6345_a = this._scratch._items ?? emptyU16;
		int t6346_o = t6348_p ~/ 67108864;
		int t6347_n = t6348_p % 67108864;
		int t6352_p = AgentflowParser.trimJs(t6345_a, t6346_o, t6347_n);
		Uint16List t6349_a = t6345_a;
		int t6350_o = t6352_p ~/ 67108864;
		int t6351_n = t6352_p % 67108864;
		String id = this.makeString(t6349_a, t6350_o, t6351_n);
		String title = "";
		if (this.peek == 76) {
			this._at++;
			if (!this.readText(AgentflowParser.isTextToken, 1, Int32List(1))) {
				return false;
			}
			int t6356_p = this._scratch.asSpan();
			Uint16List t6353_a = this._scratch._items ?? emptyU16;
			int t6354_o = t6356_p ~/ 67108864;
			int t6355_n = t6356_p % 67108864;
			int t6360_p = AgentflowParser.trimJs(t6353_a, t6354_o, t6355_n);
			Uint16List t6357_a = t6353_a;
			int t6358_o = t6360_p ~/ 67108864;
			int t6359_n = t6360_p % 67108864;
			title = this.makeString(t6357_a, t6358_o, t6359_n);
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
		int t6361_p;
		bool truthy = (((t6361_p = value[0]!.kind) == 5) || (t6361_p == 4)) || PreambleParser.isTruthy(value[0]!);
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
			String t6369_s;
			node.labelType = (((labelType = value[0]!.getItem("labelType")) != null) && (labelType!.kind == 3)) ? (((t6369_s = labelType!.string) == "string") ? 1 : ((t6369_s == "text") ? 0 : 2)) : 2;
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
			int t6374_p = yaml.asSpan();
			Uint16List t6371_a = yaml._items ?? emptyU16;
			int t6372_o = t6374_p ~/ 67108864;
			int t6373_n = t6374_p % 67108864;
			if (this.tryReadYaml(t6371_a, t6372_o, t6373_n, diagnostics, value)) {
				return true;
			}
			if (multiline) {
				yaml.truncate(0);
				bool t6379_b = AgentflowMetadata.stripLineTrailingCommas(data_a, data_o, data_n, yaml);
				if (t6379_b) {
					int t6378_p = yaml.asSpan();
					Uint16List t6375_a = yaml._items ?? emptyU16;
					int t6376_o = t6378_p ~/ 67108864;
					int t6377_n = t6378_p % 67108864;
					t6379_b = this.tryReadYaml(t6375_a, t6376_o, t6377_n, <MermaidDiagnostic>[], value);
				}
				if (t6379_b) {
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
		MermaidValue? read = YamlReader.read(yaml_a, yaml_o, yaml_n, diagnostics, this._context.limits, 1, 1, this._guard.checkpoint, null, false);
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
			int t6380_o = piece_o + next;
			int t6381_n = piece_n - next;
			piece_a = piece_a;
			piece_o = t6380_o;
			piece_n = t6381_n;
		}
		this._scratch.addRange(piece_a, piece_o, piece_n);
	}

	static bool isEmptyYaml(Uint16List yaml_a, int yaml_o, int yaml_n) {
		Uint16List t6382_a = yaml_a;
		int t6383_o = yaml_o;
		int t6384_n = yaml_n;
		int t6385_c = 10;
		int t6386_s = 0;
		int t6387_e = CharSpan.splitEnd(t6382_a, t6383_o, t6384_n, t6386_s, t6385_c);
		for (; t6386_s <= t6384_n; t6386_s = t6387_e + 1, t6387_e = CharSpan.splitEnd(t6382_a, t6383_o, t6384_n, t6386_s, t6385_c)) {
			{
				int line_p = AgentflowParser.trimJs(yaml_a, yaml_o + t6386_s, t6387_e - t6386_s);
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
		int t6388_s = value.kind;
		if (t6388_s == 5) {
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
		} else if (t6388_s == 4) {
			List<MermaidValue> items = <MermaidValue>[];
			bool any = false;
			List<MermaidValue> t6390_l = value.items;
			int t6391_n = t6390_l.length;
			for (int t6392_i = 0; t6392_i < t6391_n; t6392_i++) {
				MermaidValue item = t6390_l[t6392_i];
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
		Int32List t6397_a = positions_a;
		int t6398_o = positions_o;
		int t6399_n = positions_n;
		for (int t6400_i = 0; t6400_i < t6399_n; t6400_i++) {
			int position = t6397_a[t6398_o + t6400_i];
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
		Int32List t6401_a = positions_a;
		int t6402_o = positions_o;
		int t6403_n = positions_n;
		for (int t6404_i = 0; t6404_i < t6403_n; t6404_i++) {
			int position = t6401_a[t6402_o + t6404_i];
			{
				if (position == (-1)) {
					this._document.defaultEdgeStyles = <String>[];
					List<String?> t6405_a = styles_a;
					int t6406_o = styles_o;
					int t6407_n = styles_n;
					for (int t6408_i = 0; t6408_i < t6407_n; t6408_i++) {
						String style = t6405_a[t6406_o + t6408_i]!;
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
				List<String?> t6409_a = styles_a;
				int t6410_o = styles_o;
				int t6411_n = styles_n;
				for (int t6412_i = 0; t6412_i < t6411_n; t6412_i++) {
					String style = t6409_a[t6410_o + t6412_i]!;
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
			Uint16List t6414_a = chars(ids);
			int t6415_o = 0;
			int t6416_n = ids.length;
			int t6417_c = 44;
			int t6418_s = 0;
			int t6419_e = CharSpan.splitEnd(t6414_a, t6415_o, t6416_n, t6418_s, t6417_c);
			for (; t6418_s <= t6416_n; t6418_s = t6419_e + 1, t6419_e = CharSpan.splitEnd(t6414_a, t6415_o, t6416_n, t6418_s, t6417_c)) {
				{
					Uint16List classId_a = chars(ids);
					int classId_o = t6418_s;
					int classId_n = t6419_e - t6418_s;
					AgentflowClass target;
					Int32List index = Int32List(1);
					if (this._classIds.tryGetIndex(classId_a, classId_o, classId_n, index)) {
						target = this._classes.getItem(index[0]);
					} else {
						target = AgentflowClass(this._classIds.getItem(this._classIds.getOrAddCharSpan(classId_a, classId_o, classId_n)));
						this._classes.add(target);
					}
					List<String> t6420_l = target.styles;
					int t6424_p = pieces.asSpan();
					List<String?> t6421_a = pieces._items ?? (const <String?>[]);
					int t6422_o = t6424_p ~/ 67108864;
					int t6423_n = t6424_p % 67108864;
					for (int t6425_i = 0; t6425_i < t6423_n; t6425_i++) {
						t6420_l.add(t6421_a[t6422_o + t6425_i]!);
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
				int t6427_o = rest_o + (found + 2);
				int t6428_n = rest_n - (found + 2);
				rest_a = rest_a;
				rest_o = t6427_o;
				rest_n = t6428_n;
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
					int t6429_p;
					if (((t6429_p = text_a[text_o + at]) == 44) || (t6429_p == 59)) {
						int t6433_p = this._scratch.asSpan();
						Uint16List t6430_a = this._scratch._items ?? emptyU16;
						int t6431_o = t6433_p ~/ 67108864;
						int t6432_n = t6433_p % 67108864;
						pieces.add(this.makeString(t6430_a, t6431_o, t6432_n));
						this._scratch.truncate(0);
					} else {
						this._scratch.add(text_a[text_o + at]);
					}
				}
			}
			int t6437_p = this._scratch.asSpan();
			Uint16List t6434_a = this._scratch._items ?? emptyU16;
			int t6435_o = t6437_p ~/ 67108864;
			int t6436_n = t6437_p % 67108864;
			pieces.add(this.makeString(t6434_a, t6435_o, t6436_n));
		} finally {
			joined.dispose();
			escaped.dispose();
		}
	}

	void setClass(String ids, String className) {
		Uint16List t6438_a = chars(ids);
		int t6439_o = 0;
		int t6440_n = ids.length;
		int t6441_c = 44;
		int t6442_s = 0;
		int t6443_e = CharSpan.splitEnd(t6438_a, t6439_o, t6440_n, t6442_s, t6441_c);
		for (; t6442_s <= t6440_n; t6442_s = t6443_e + 1, t6443_e = CharSpan.splitEnd(t6438_a, t6439_o, t6440_n, t6442_s, t6441_c)) {
			{
				Uint16List id_a = chars(ids);
				int id_o = t6442_s;
				int id_n = t6443_e - t6442_s;
				int t6444_p;
				if ((t6444_p = this.lookupIndex(id_a, id_o, id_n, this._nodeOf)) >= 0) {
					this._nodes.getItem(t6444_p).classes.add(className);
				}
				int t6445_p;
				if ((t6445_p = this.lookupIndex(id_a, id_o, id_n, this._edgeOf)) >= 0) {
					this._edges.getItem(t6445_p).classes.add(className);
				}
				int t6446_p;
				if ((t6446_p = this.lookupIndex(id_a, id_o, id_n, this._flowOf)) >= 0) {
					this._flows.getItem(t6446_p).classes.add(className);
				}
			}
		}
	}

	void setLink(Uint16List ids_a, int ids_o, int ids_n, String link, String? target) {
		Uint16List t6447_a = ids_a;
		int t6448_o = ids_o;
		int t6449_n = ids_n;
		int t6450_c = 44;
		int t6451_s = 0;
		int t6452_e = CharSpan.splitEnd(t6447_a, t6448_o, t6449_n, t6451_s, t6450_c);
		for (; t6451_s <= t6449_n; t6451_s = t6452_e + 1, t6452_e = CharSpan.splitEnd(t6447_a, t6448_o, t6449_n, t6451_s, t6450_c)) {
			{
				int t6453_p;
				if ((t6453_p = this.lookupIndex(ids_a, ids_o + t6451_s, t6452_e - t6451_s, this._nodeOf)) >= 0) {
					this._nodes.getItem(t6453_p).link = link;
					this._nodes.getItem(t6453_p).linkTarget = target;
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
			AgentflowFlow t6454_new = AgentflowFlow(id!);
			t6454_new.title = title;
			t6454_new.labelType = titleType;
			t6454_new.direction = direction;
			flow = t6454_new;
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
		int t6458_p = this._members.asSpan();
		List<String?> t6455_a = this._members._items ?? (const <String?>[]);
		int t6456_o = t6458_p ~/ 67108864;
		int t6457_n = t6458_p % 67108864;
		List<String?> members_a = t6455_a;
		int members_o = t6456_o + frame;
		int members_n = t6457_n - frame;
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
		List<String> t6459_l = flow.nodes;
		int t6460_n = t6459_l.length;
		for (int t6461_i = 0; t6461_i < t6460_n; t6461_i++) {
			String member = t6459_l[t6461_i];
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
		int t6465_p = this._tooltips.asSpan();
		List<(String, String)?> t6462_a = this._tooltips._items ?? (List<(String, String)?>.empty());
		int t6463_o = t6465_p ~/ 67108864;
		int t6464_n = t6465_p % 67108864;
		List<(String, String)?> t6466_a = t6462_a;
		int t6467_o = t6463_o;
		int t6468_n = t6464_n;
		for (int t6469_i = 0; t6469_i < t6468_n; t6469_i++) {
			(String, String) tooltip = t6466_a[t6467_o + t6469_i]!;
			{
				int t6470_p;
				if ((t6470_p = this.lookupIndex(chars(tooltip.$1), 0, tooltip.$1.length, this._nodeOf)) >= 0) {
					this._nodes.getItem(t6470_p).tooltip = tooltip.$2;
				}
			}
		}
		List<AgentflowNode> t6471_l = this._document.nodes;
		int t6475_p = this._nodes.asSpan();
		List<AgentflowNode?> t6472_a = this._nodes._items ?? (const <AgentflowNode?>[]);
		int t6473_o = t6475_p ~/ 67108864;
		int t6474_n = t6475_p % 67108864;
		for (int t6476_i = 0; t6476_i < t6474_n; t6476_i++) {
			t6471_l.add(t6472_a[t6473_o + t6476_i]!);
		}
		List<AgentflowEdge> t6477_l = this._document.edges;
		int t6481_p = this._edges.asSpan();
		List<AgentflowEdge?> t6478_a = this._edges._items ?? (const <AgentflowEdge?>[]);
		int t6479_o = t6481_p ~/ 67108864;
		int t6480_n = t6481_p % 67108864;
		for (int t6482_i = 0; t6482_i < t6480_n; t6482_i++) {
			t6477_l.add(t6478_a[t6479_o + t6482_i]!);
		}
		List<AgentflowFlow> t6483_l = this._document.flows;
		int t6487_p = this._flows.asSpan();
		List<AgentflowFlow?> t6484_a = this._flows._items ?? (const <AgentflowFlow?>[]);
		int t6485_o = t6487_p ~/ 67108864;
		int t6486_n = t6487_p % 67108864;
		for (int t6488_i = 0; t6488_i < t6486_n; t6488_i++) {
			t6483_l.add(t6484_a[t6485_o + t6488_i]!);
		}
		List<AgentflowClass> t6489_l = this._document.classes;
		int t6493_p = this._classes.asSpan();
		List<AgentflowClass?> t6490_a = this._classes._items ?? (const <AgentflowClass?>[]);
		int t6491_o = t6493_p ~/ 67108864;
		int t6492_n = t6493_p % 67108864;
		for (int t6494_i = 0; t6494_i < t6492_n; t6494_i++) {
			t6489_l.add(t6490_a[t6491_o + t6494_i]!);
		}
		return true;
	}

	String label(Uint16List text_a, int text_o, int text_n) {
		int t6498_p = AgentflowParser.trimJs(text_a, text_o, text_n);
		Uint16List t6495_a = text_a;
		int t6496_o = t6498_p ~/ 67108864;
		int t6497_n = t6498_p % 67108864;
		text_a = t6495_a;
		text_o = t6496_o;
		text_n = t6497_n;
		if (((text_n >= 2) && (text_a[text_o] == 34)) && (text_a[text_o + (text_n - 1)] == 34)) {
			int t6499_o = text_o + 1;
			int t6500_n = (text_n - 1) - 1;
			text_a = text_a;
			text_o = t6499_o;
			text_n = t6500_n;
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
			int t6505_p = restored.asSpan();
			Uint16List t6502_a = restored._items ?? emptyU16;
			int t6503_o = t6505_p ~/ 67108864;
			int t6504_n = t6505_p % 67108864;
			return String.fromCharCodes(t6502_a, t6503_o, t6503_o + t6504_n);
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
		int t6509_p = AgentflowParser.trimJs(text_a, text_o, text_n);
		Uint16List t6506_a = text_a;
		int t6507_o = t6509_p ~/ 67108864;
		int t6508_n = t6509_p % 67108864;
		return t6508_n == 0;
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
		(int, int) t6510_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t6510_t.$1;
		int column = t6510_t.$2;
		(int, int) t6511_t = TextPosition.of(source_a, source_o, source_n, bodyStart);
		int bodyLine = t6511_t.$1;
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
		int t6512_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t6512_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}

	static String name(int kind) {
		return ((kind == 0) || (kind == 2)) ? "EOF" : ((((kind == 8) || (kind == 9)) || (kind == 10)) ? "SHAPE_DATA" : ((kind == 14) ? "STR" : ((kind == 13) ? "MD_STR" : ((kind == 23) ? "GRAPH" : ((kind == 24) ? "flow" : ((kind == 25) ? "connector" : ((kind == 26) ? "global" : ((kind == 27) ? "end" : ((kind == 45) ? "LINK" : ((kind == 46) ? "START_LINK" : ((kind == 69) ? "COMMENT" : ((kind == 50) ? "TEXT" : ((kind == 70) ? "NODE_STRING" : ((kind == 73) ? "PIPE" : ((kind == 74) ? "PS" : ((kind == 75) ? "PE" : ((kind == 76) ? "SQS" : ((kind == 77) ? "SQE" : ((kind == 78) ? "DIAMOND_START" : ((kind == 79) ? "DIAMOND_STOP" : ((kind == 52) ? "STADIUMEND" : ((kind == 54) ? "SUBROUTINEEND" : ((kind == 58) ? "CYLINDEREND" : ((kind == 60) ? "DOUBLECIRCLEEND" : ((kind == 62) ? "TRAPEND" : ((kind == 64) ? "INVTRAPEND" : ((kind == 49) ? "-)" : ((kind == 80) ? "NEWLINE" : ((kind == 81) ? "SPACE" : InvariantCase.toUpperInvariantString((kind == 0) ? "End" : ((kind == 1) ? "Error" : ((kind == 2) ? "Eof" : ((kind == 3) ? "AccTitle" : ((kind == 4) ? "AccTitleValue" : ((kind == 5) ? "AccDescr" : ((kind == 6) ? "AccDescrValue" : ((kind == 7) ? "AccDescrMultilineValue" : ((kind == 8) ? "ShapeDataStart" : ((kind == 9) ? "ShapeData" : ((kind == 10) ? "ShapeDataString" : ((kind == 11) ? "CallbackName" : ((kind == 12) ? "CallbackArgs" : ((kind == 13) ? "MdStr" : ((kind == 14) ? "Str" : ((kind == 15) ? "Style" : ((kind == 16) ? "Default" : ((kind == 17) ? "LinkStyle" : ((kind == 18) ? "Interpolate" : ((kind == 19) ? "ClassDef" : ((kind == 20) ? "Class" : ((kind == 21) ? "Href" : ((kind == 22) ? "Click" : ((kind == 23) ? "Graph" : ((kind == 24) ? "Flow" : ((kind == 25) ? "Connector" : ((kind == 26) ? "Global" : ((kind == 27) ? "EndKeyword" : ((kind == 28) ? "LinkTarget" : ((kind == 29) ? "NoDir" : ((kind == 30) ? "Dir" : ((kind == 31) ? "DirectionTb" : ((kind == 32) ? "DirectionBt" : ((kind == 33) ? "DirectionRl" : ((kind == 34) ? "DirectionLr" : ((kind == 35) ? "DirectionTd" : ((kind == 36) ? "LinkId" : ((kind == 37) ? "Num" : ((kind == 38) ? "Brkt" : ((kind == 39) ? "StyleSeparator" : ((kind == 40) ? "Colon" : ((kind == 41) ? "Amp" : ((kind == 42) ? "Semi" : ((kind == 43) ? "Comma" : ((kind == 44) ? "Mult" : ((kind == 45) ? "Link" : ((kind == 46) ? "StartLink" : ((kind == 47) ? "EdgeText" : ((kind == 48) ? "EllipseStart" : ((kind == 49) ? "EllipseEnd" : ((kind == 50) ? "Text" : ((kind == 51) ? "StadiumStart" : ((kind == 52) ? "StadiumEnd" : ((kind == 53) ? "SubroutineStart" : ((kind == 54) ? "SubroutineEnd" : ((kind == 55) ? "VertexWithPropsStart" : ((kind == 56) ? "TagEnd" : ((kind == 57) ? "CylinderStart" : ((kind == 58) ? "CylinderEnd" : ((kind == 59) ? "DoubleCircleStart" : ((kind == 60) ? "DoubleCircleEnd" : ((kind == 61) ? "TrapStart" : ((kind == 62) ? "TrapEnd" : ((kind == 63) ? "InvTrapStart" : ((kind == 64) ? "InvTrapEnd" : ((kind == 65) ? "TagStart" : ((kind == 66) ? "Up" : ((kind == 67) ? "Sep" : ((kind == 68) ? "Down" : ((kind == 69) ? "Comment" : ((kind == 70) ? "NodeString" : ((kind == 71) ? "Minus" : ((kind == 72) ? "UnicodeText" : ((kind == 73) ? "Pipe" : ((kind == 74) ? "Ps" : ((kind == 75) ? "Pe" : ((kind == 76) ? "Sqs" : ((kind == 77) ? "Sqe" : ((kind == 78) ? "DiamondStart" : ((kind == 79) ? "DiamondStop" : ((kind == 80) ? "NewLine" : ((kind == 81) ? "Space" : NumberFormat.toDecimal(kind, 0))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))));
	}
}
