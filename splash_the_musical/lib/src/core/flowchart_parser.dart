// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartParser {
	static const String Clickable = "clickable";
	static const int IdBufferLength = 128;
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<FlowchartToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late DiagramParseContext _context;
	late FlowchartDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _error = null;
	int _errorAt = 0;
	PooledStringTable _ids = PooledStringTable();
	PooledInts _nodeOf = PooledInts();
	PooledInts _edgeOf = PooledInts();
	PooledInts _subgraphOf = PooledInts();
	PooledInts _memberOf = PooledInts();
	PooledInts _seenIn = PooledInts();
	PooledInts _firstEdgeFrom = PooledInts();
	PooledInts _nextEdgeFrom = PooledInts();
	PooledInts _edgeStartIds = PooledInts();
	PooledInts _edgeEndIds = PooledInts();
	PooledList<FlowchartNode> _nodes = PooledList<FlowchartNode>();
	PooledList<FlowchartEdge> _edges = PooledList<FlowchartEdge>();
	PooledList<FlowchartSubgraph> _subgraphs = PooledList<FlowchartSubgraph>();
	PooledList<FlowchartClass> _classes = PooledList<FlowchartClass>();
	PooledStringTable _classIds = PooledStringTable();
	PooledList<(String, String)> _tooltips = PooledList<(String, String)>();
	PooledList<String> _members = PooledList<String>();
	PooledInts _frames = PooledInts();
	PooledList<String?> _frameDirections = PooledList<String?>();
	PooledList<String> _statementIds = PooledList<String>();
	PooledInts _groups = PooledInts();
	PooledChars _scratch = PooledChars();
	int _subgraphCount = 0;
	int _stamp = 0;
	bool _expected = false;

	FlowchartParser.ofCharSpanFlowchartTokenSpanDiagramParseContextFlowchartDocument(Uint16List text_a, int text_o, int text_n, List<FlowchartToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, FlowchartDocument document) {
		int t10458_o = text_o;
		int t10459_n = text_n;
		this.text_a = text_a;
		this._text_o = t10458_o;
		this._text_n = t10459_n;
		int t10460_o = tokens_o;
		int t10461_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t10460_o;
		this._tokens_n = t10461_n;
		this._context = context;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	FlowchartParser();

	FlowchartParser._copy(FlowchartParser other) {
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
		this._ids = other._ids.copy();
		this._nodeOf = other._nodeOf.copy();
		this._edgeOf = other._edgeOf.copy();
		this._subgraphOf = other._subgraphOf.copy();
		this._memberOf = other._memberOf.copy();
		this._seenIn = other._seenIn.copy();
		this._firstEdgeFrom = other._firstEdgeFrom.copy();
		this._nextEdgeFrom = other._nextEdgeFrom.copy();
		this._edgeStartIds = other._edgeStartIds.copy();
		this._edgeEndIds = other._edgeEndIds.copy();
		this._nodes = other._nodes.copy();
		this._edges = other._edges.copy();
		this._subgraphs = other._subgraphs.copy();
		this._classes = other._classes.copy();
		this._classIds = other._classIds.copy();
		this._tooltips = other._tooltips.copy();
		this._members = other._members.copy();
		this._frames = other._frames.copy();
		this._frameDirections = other._frameDirections.copy();
		this._statementIds = other._statementIds.copy();
		this._groups = other._groups.copy();
		this._scratch = other._scratch.copy();
		this._subgraphCount = other._subgraphCount;
		this._stamp = other._stamp;
		this._expected = other._expected;
	}

	FlowchartParser copy() {
		return FlowchartParser._copy(this);
	}

	static FlowchartDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<FlowchartToken> tokens = PooledList<FlowchartToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, true, false);
			int t10466_p = text.asSpan();
			Uint16List t10463_a = text._items ?? emptyU16;
			int t10464_o = t10466_p ~/ 67108864;
			int t10465_n = t10466_p % 67108864;
			int lexError = FlowchartLexer.lex(t10463_a, t10464_o, t10465_n, tokens);
			if (lexError >= 0) {
				tokens.add(FlowchartToken.ofFlowchartTokenKindIntInt(1, lexError, 0));
				tokens.add(FlowchartToken.ofFlowchartTokenKindIntInt(0, text.count, 0));
			}
			String t10467_p;
			FlowchartDocument document = FlowchartDocument.ofType((((t10467_p = context.diagramType) == "flowchart-elk") || (t10467_p == "swimlane")) ? context.diagramType : "flowchart-v2");
			int t10471_p = text.asSpan();
			Uint16List t10468_a = text._items ?? emptyU16;
			int t10469_o = t10471_p ~/ 67108864;
			int t10470_n = t10471_p % 67108864;
			int t10475_p = tokens.asSpan();
			List<FlowchartToken?> t10472_a = tokens._items ?? (const <FlowchartToken?>[]);
			int t10473_o = t10475_p ~/ 67108864;
			int t10474_n = t10475_p % 67108864;
			FlowchartParser parser = FlowchartParser.ofCharSpanFlowchartTokenSpanDiagramParseContextFlowchartDocument(t10468_a, t10469_o, t10470_n, t10472_a, t10473_o, t10474_n, context, document);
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
		this._subgraphOf.dispose();
		this._memberOf.dispose();
		this._seenIn.dispose();
		this._firstEdgeFrom.dispose();
		this._nextEdgeFrom.dispose();
		this._edgeStartIds.dispose();
		this._edgeEndIds.dispose();
		this._nodes.dispose();
		this._edges.dispose();
		this._subgraphs.dispose();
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

	FlowchartToken get token {
		return this.tokens_a[this._tokens_o + this._at]!;
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	int textOf(FlowchartToken token) {
		int t10477_s = math.max(token.length, 0);
		return (this._text_o + token.start) * 67108864 + t10477_s;
	}

	bool parseStart() {
		int t10478_p;
		while (((t10478_p = this.peek) == 78) || (t10478_p == 77)) {
			this._at++;
		}
		if (this.peek != 23) {
			return this.fail("'GRAPH'", null);
		}
		int t10482_p = this.textOf(this.token);
		Uint16List t10479_a = this.text_a;
		int t10480_o = t10482_p ~/ 67108864;
		int t10481_n = t10482_p % 67108864;
		this._document.keyword = String.fromCharCodes(t10479_a, t10480_o, t10480_o + t10481_n);
		this._at++;
		if (this.peek == 27) {
			this._at++;
			this._document.direction = "TB";
		} else if (this.peek == 28) {
			int direction_p = this.textOf(this.token);
			Uint16List direction_a = this.text_a;
			int direction_o = direction_p ~/ 67108864;
			int direction_n = direction_p % 67108864;
			this._at++;
			int t10483_p;
			if (((t10483_p = this.peek) == 40) || (t10483_p == 77)) {
				this._at++;
			} else if (this.peek == 78) {
				this.skipSpaces();
				if (this.peek != 77) {
					return this.fail("'NEWLINE'", null);
				}
				this._at++;
			} else {
				return this.fail("'SEMI', 'NEWLINE', 'SPACE'", null);
			}
			this._document.direction = FlowchartParser.normalizeDirection(direction_a, direction_o, direction_n);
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
			int t10484_s = this.peek;
			if (t10484_s == 0) {
				return (depth == 0) || this.fail("'end'", null);
			} else if (t10484_s == 25) {
				return (depth > 0) || this.fail("a statement", null);
			} else if (t10484_s == 40) {
				this.addMember(";", depth);
				this._at++;
				continue;
			} else if (((t10484_s == 77) || (t10484_s == 78)) || (t10484_s == 2)) {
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
		int t10485_s = this.peek;
		if (t10485_s == 15) {
			return this.parseStyle() && this.separator();
		} else if (t10485_s == 17) {
			return this.parseLinkStyle() && this.separator();
		} else if (t10485_s == 19) {
			return this.parseClassDef() && this.separator();
		} else if (t10485_s == 20) {
			return this.parseClass() && this.separator();
		} else if (t10485_s == 22) {
			return this.parseClick() && this.separator();
		} else if (t10485_s == 24) {
			return this.parseSubgraph(depth);
		} else if (((((t10485_s == 29) || (t10485_s == 30)) || (t10485_s == 31)) || (t10485_s == 32)) || (t10485_s == 33)) {
			if (depth > 0) {
				int t10486_s;
				this._frameDirections.setItem(this._frameDirections.count - 1, ((t10486_s = this.peek) == 29) ? "TB" : ((t10486_s == 30) ? "BT" : ((t10486_s == 31) ? "RL" : ((t10486_s == 32) ? "LR" : "TD"))));
			}
			this._at++;
			return true;
		} else if (t10485_s == 3) {
			this._at++;
			if (this.peek != 4) {
				return this.fail("'acc_title_value'", null);
			}
			int t10490_p = this.textOf(this.token);
			Uint16List t10487_a = this.text_a;
			int t10488_o = t10490_p ~/ 67108864;
			int t10489_n = t10490_p % 67108864;
			int t10494_p = FlowchartParser.trimJs(t10487_a, t10488_o, t10489_n);
			Uint16List t10491_a = t10487_a;
			int t10492_o = t10494_p ~/ 67108864;
			int t10493_n = t10494_p % 67108864;
			this._document.accessibilityTitle = this.makeString(t10491_a, t10492_o, t10493_n);
			this.addMember(this._document.accessibilityTitle!, depth);
			this._at++;
			return true;
		} else if (t10485_s == 5) {
			this._at++;
			if (this.peek != 6) {
				return this.fail("'acc_descr_value'", null);
			}
			int t10498_p = this.textOf(this.token);
			Uint16List t10495_a = this.text_a;
			int t10496_o = t10498_p ~/ 67108864;
			int t10497_n = t10498_p % 67108864;
			int t10502_p = FlowchartParser.trimJs(t10495_a, t10496_o, t10497_n);
			Uint16List t10499_a = t10495_a;
			int t10500_o = t10502_p ~/ 67108864;
			int t10501_n = t10502_p % 67108864;
			this._document.accessibilityDescription = this.makeString(t10499_a, t10500_o, t10501_n);
			this.addMember(this._document.accessibilityDescription!, depth);
			this._at++;
			return true;
		} else if (t10485_s == 7) {
			int t10506_p = this.textOf(this.token);
			Uint16List t10503_a = this.text_a;
			int t10504_o = t10506_p ~/ 67108864;
			int t10505_n = t10506_p % 67108864;
			int t10510_p = FlowchartParser.trimJs(t10503_a, t10504_o, t10505_n);
			Uint16List t10507_a = t10503_a;
			int t10508_o = t10510_p ~/ 67108864;
			int t10509_n = t10510_p % 67108864;
			this._document.accessibilityDescription = this.makeString(t10507_a, t10508_o, t10509_n);
			this.addMember(this._document.accessibilityDescription!, depth);
			this._at++;
			return true;
		} else {
			return this.parseVertexStatement(depth) && this.separator();
		}
	}

	bool separator() {
		int t10511_p;
		if ((((t10511_p = this.peek) == 77) || (t10511_p == 40)) || (t10511_p == 2)) {
			this._at++;
			return true;
		}
		return this.fail("'NEWLINE', 'SEMI', 'EOF'", null);
	}

	void skipSpaces() {
		while (this.peek == 78) {
			this._at++;
		}
	}

	static bool isShapeData(int kind) {
		return ((kind == 8) || (kind == 9)) || (kind == 10);
	}

	static bool isLinkStart(int kind) {
		return ((kind == 43) || (kind == 44)) || (kind == 34);
	}

	bool parseVertexStatement(int depth) {
		this._statementIds.truncate(0);
		this._groups.truncate(0);
		if (!this.parseNode()) {
			return false;
		}
		if (FlowchartParser.isShapeData(this.peek) && (!this.applyShapeData(this._statementIds.getItem(this._statementIds.count - 1), this.readShapeDataRange()))) {
			return false;
		}
		this.skipSpaces();
		while (FlowchartParser.isLinkStart(this.peek)) {
			List<FlowchartParserLinkInfo> link = List<FlowchartParserLinkInfo>.generate(1, (_) => FlowchartParserLinkInfo(), growable: false);
			if (!this.parseLink(link)) {
				return false;
			}
			int previous = this._groups.getItem(this._groups.count - 1);
			if (!this.parseNode()) {
				return false;
			}
			if (FlowchartParser.isShapeData(this.peek) && (!this.applyShapeData(this._statementIds.getItem(this._statementIds.count - 1), this.readShapeDataRange()))) {
				return false;
			}
			int current = this._groups.getItem(this._groups.count - 1);
			if (!this.addLink(previous, current, this._statementIds.count, link[0].copy())) {
				return false;
			}
			this.skipSpaces();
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
			if (FlowchartParser.isShapeData(this.peek)) {
				(int, int) t10512_t = this.readShapeDataRange();
				shapeData_1 = t10512_t.$1;
				shapeData_2 = t10512_t.$2;
			}
			if (this.peek != 78) {
				this._at = save;
				return true;
			}
			this.skipSpaces();
			if (this.peek != 39) {
				this._at = save;
				return true;
			}
			this._at++;
			if (this.peek != 78) {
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
		if (this.peek == 37) {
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
		(String, String)? property = null;
		int t10513_s = this.peek;
		if (t10513_s == 73) {
			shape = "square";
			close = 74;
		} else if (t10513_s == 57) {
			shape = "doublecircle";
			close = 58;
		} else if ((t10513_s == 71) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 71)) {
			this._at++;
			shape = "circle";
			close = 72;
		} else if (t10513_s == 71) {
			shape = "round";
			close = 72;
		} else if (t10513_s == 46) {
			shape = "ellipse";
			close = 47;
		} else if (t10513_s == 49) {
			shape = "stadium";
			close = 50;
		} else if (t10513_s == 51) {
			shape = "subroutine";
			close = 52;
		} else if (t10513_s == 55) {
			shape = "cylinder";
			close = 56;
		} else if ((t10513_s == 75) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 75)) {
			this._at++;
			shape = "hexagon";
			close = 76;
		} else if (t10513_s == 75) {
			shape = "diamond";
			close = 76;
		} else if (t10513_s == 54) {
			shape = "odd";
			close = 74;
		} else if (t10513_s == 59) {
			shape = "trapezoid";
			close = 60;
		} else if (t10513_s == 61) {
			shape = "inv_trapezoid";
			close = 62;
		} else if (t10513_s == 53) {
			this._at++;
			if (this.peek != 67) {
				return this.fail("'NODE_STRING'", null);
			}
			int t10517_p = this.textOf(this.token);
			Uint16List t10514_a = this.text_a;
			int t10515_o = t10517_p ~/ 67108864;
			int t10516_n = t10517_p % 67108864;
			String field = String.fromCharCodes(t10514_a, t10515_o, t10515_o + t10516_n);
			this._at++;
			if (this.peek != 38) {
				return this.fail("'COLON'", null);
			}
			this._at++;
			if (this.peek != 67) {
				return this.fail("'NODE_STRING'", null);
			}
			int t10521_p = this.textOf(this.token);
			Uint16List t10518_a = this.text_a;
			int t10519_o = t10521_p ~/ 67108864;
			int t10520_n = t10521_p % 67108864;
			property = (field, String.fromCharCodes(t10518_a, t10519_o, t10519_o + t10520_n));
			this._at++;
			if (this.peek != 70) {
				return this.fail("'PIPE'", null);
			}
			shape = "rect";
			close = 74;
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
		String t10522_p;
		if (((t10522_p = shape) == "trapezoid") || (t10522_p == "inv_trapezoid")) {
			if (this.peek == ((shape == "trapezoid") ? 62 : 60)) {
				(String, int) t10523_t = (shape == "trapezoid") ? ("lean_right", 62) : ("lean_left", 60);
				shape = t10523_t.$1;
				close = t10523_t.$2;
			}
		}
		if (this.peek != close) {
			return this.fail("'${FlowchartParser.name(close)}'", null);
		}
		this._at++;
		String t10524_p;
		if (((t10524_p = shape) == "circle") || (t10524_p == "hexagon")) {
			if (this.peek != close) {
				return this.fail("'${FlowchartParser.name(close)}'", null);
			}
			this._at++;
		}
		this.addVertexStringStringFlowchartLabelTypeStringNullableKeyValuePair(id[0]!, label[0]!, labelType[0], shape, property);
		return true;
	}

	static bool isIdStringToken(int kind) {
		return ((((((((((kind == 35) || (kind == 67)) || (kind == 66)) || (kind == 68)) || (kind == 16)) || (kind == 41)) || (kind == 38)) || (kind == 39)) || (kind == 36)) || (kind == 42)) || (kind == 69);
	}

	static bool isAlphaNumToken(int kind) {
		return ((((((((((kind == 35) || (kind == 69)) || (kind == 67)) || (kind == 28)) || (kind == 66)) || (kind == 68)) || (kind == 41)) || (kind == 38)) || (kind == 39)) || (kind == 36)) || (kind == 42);
	}

	static bool isTextToken(int kind) {
		return (((kind == 48) || (kind == 63)) || (kind == 54)) || (kind == 69);
	}

	static bool isEdgeTextToken(int kind) {
		return (kind == 45) || (kind == 69);
	}

	static bool isTextNoTagsToken(int kind) {
		return ((((((((((((((((((((kind == 35) || (kind == 67)) || (kind == 78)) || (kind == 68)) || (kind == 39)) || (kind == 69)) || (kind == 38)) || (kind == 42)) || (kind == 36)) || (kind == 15)) || (kind == 17)) || (kind == 19)) || (kind == 20)) || (kind == 22)) || (kind == 23)) || (kind == 28)) || (kind == 24)) || (kind == 25)) || (kind == 66)) || (kind == 64)) || (kind == 44);
	}

	bool parseIdString(List<String?> id) {
		id[0] = "";
		if (!FlowchartParser.isIdStringToken(this.peek)) {
			return this.fail("an id", null);
		}
		int start = this.token.start;
		while (FlowchartParser.isIdStringToken(this.peek)) {
			this._at++;
		}
		id[0] = this.internCharSpan(this.text_a, this._text_o + start, this.tokens_a[this._tokens_o + (this._at - 1)]!.end - start);
		return true;
	}

	bool parseAlphaNum(List<String?> value) {
		value[0] = "";
		if (!FlowchartParser.isAlphaNumToken(this.peek)) {
			return this.fail("'ALPHA_NUM'", null);
		}
		int start = this.token.start;
		while (FlowchartParser.isAlphaNumToken(this.peek)) {
			this._at++;
		}
		value[0] = String.fromCharCodes(this.text_a, this._text_o + start, (this._text_o + start) + (this.tokens_a[this._tokens_o + (this._at - 1)]!.end - start));
		return true;
	}

	bool readText(bool Function(int) allowed, int stringType, Int32List type) {
		this._scratch.truncate(0);
		int t10525_s = this.peek;
		if (t10525_s == 14) {
			type[0] = stringType;
		} else if (t10525_s == 13) {
			type[0] = 2;
		} else if (allowed(t10525_s)) {
			type[0] = 0;
		} else {
			type[0] = 0;
			return this.fail("text", null);
		}
		int t10529_p = this.textOf(this.token);
		Uint16List t10526_a = this.text_a;
		int t10527_o = t10529_p ~/ 67108864;
		int t10528_n = t10529_p % 67108864;
		this._scratch.addRange(t10526_a, t10527_o, t10528_n);
		this._at++;
		while (allowed(this.peek)) {
			int t10533_p = this.textOf(this.token);
			Uint16List t10530_a = this.text_a;
			int t10531_o = t10533_p ~/ 67108864;
			int t10532_n = t10533_p % 67108864;
			this._scratch.addRange(t10530_a, t10531_o, t10532_n);
			this._at++;
		}
		return true;
	}

	bool parseText(List<String?> text, Int32List type) {
		text[0] = "";
		if (!this.readText(FlowchartParser.isTextToken, 1, type)) {
			return false;
		}
		int t10537_p = this._scratch.asSpan();
		Uint16List t10534_a = this._scratch._items ?? emptyU16;
		int t10535_o = t10537_p ~/ 67108864;
		int t10536_n = t10537_p % 67108864;
		text[0] = this.label(t10534_a, t10535_o, t10536_n);
		return true;
	}

	bool parseLink(List<FlowchartParserLinkInfo> link) {
		link[0] = FlowchartParserLinkInfo();
		String? id = null;
		if (this.peek == 34) {
			int t10541_p = this.textOf(this.token);
			Uint16List t10538_a = this.text_a;
			int t10539_o = t10541_p ~/ 67108864;
			int t10540_n = t10541_p % 67108864;
			id = String.fromCharCodes(t10538_a, t10539_o, t10539_o + t10540_n);
			this._at++;
		}
		if (this.peek == 43) {
			int t10545_p = this.textOf(this.token);
			Uint16List t10542_a = this.text_a;
			int t10543_o = t10545_p ~/ 67108864;
			int t10544_n = t10545_p % 67108864;
			FlowchartParserLinkInfo t10546_new = FlowchartParser.destructLink(t10542_a, t10543_o, t10544_n, emptyU16, 0, 0).copy();
			t10546_new.id = id;
			link[0] = t10546_new;
			this._at++;
			if (this.peek == 70) {
				this._at++;
				List<String?> label = List<String?>.filled(1, null);
				Int32List type = Int32List(1);
				if (!this.parseText(label, type)) {
					return false;
				}
				if (this.peek != 70) {
					return this.fail("'PIPE'", null);
				}
				this._at++;
				FlowchartParserLinkInfo t10547_new = link[0].copy();
				t10547_new.label = label[0]!;
				t10547_new.labelType = type[0];
				link[0] = t10547_new;
				if (this.peek == 78) {
					this._at++;
				}
			}
			return true;
		}
		if (this.peek != 44) {
			return this.fail("'LINK', 'START_LINK'", null);
		}
		int start_p = this.textOf(this.token);
		Uint16List start_a = this.text_a;
		int start_o = start_p ~/ 67108864;
		int start_n = start_p % 67108864;
		this._at++;
		Int32List edgeType = Int32List(1);
		if (!this.readText(FlowchartParser.isEdgeTextToken, 1, edgeType)) {
			return false;
		}
		int t10551_p = this._scratch.asSpan();
		Uint16List t10548_a = this._scratch._items ?? emptyU16;
		int t10549_o = t10551_p ~/ 67108864;
		int t10550_n = t10551_p % 67108864;
		String edgeLabel = this.label(t10548_a, t10549_o, t10550_n);
		if (this.peek != 43) {
			return this.fail("'LINK'", null);
		}
		int t10555_p = this.textOf(this.token);
		Uint16List t10552_a = this.text_a;
		int t10553_o = t10555_p ~/ 67108864;
		int t10554_n = t10555_p % 67108864;
		FlowchartParserLinkInfo t10556_new = FlowchartParser.destructLink(t10552_a, t10553_o, t10554_n, start_a, start_o, start_n).copy();
		t10556_new.id = id;
		t10556_new.label = edgeLabel;
		t10556_new.labelType = edgeType[0];
		link[0] = t10556_new;
		this._at++;
		return true;
	}

	(int, int) readShapeDataRange() {
		int start = this._at;
		while (FlowchartParser.isShapeData(this.peek)) {
			this._at++;
		}
		return (start, this._at);
	}

	bool parseStyle() {
		this._at++;
		if (this.peek != 78) {
			return this.fail("'SPACE'", null);
		}
		this._at++;
		List<String?> id = List<String?>.filled(1, null);
		if (!this.parseIdString(id)) {
			return false;
		}
		if (this.peek != 78) {
			return this.fail("'SPACE'", null);
		}
		this._at++;
		PooledList<String> styles = PooledList<String>.ofInt(4);
		try {
			if (!this.parseStyles(styles)) {
				return false;
			}
			int t10561_p = styles.asSpan();
			List<String?> t10558_a = styles._items ?? (const <String?>[]);
			int t10559_o = t10561_p ~/ 67108864;
			int t10560_n = t10561_p % 67108864;
			this.addVertexStyles(id[0]!, t10558_a, t10559_o, t10560_n);
			return true;
		} finally {
			styles.dispose();
		}
	}

	static bool isStyleComponent(int kind) {
		return (((((kind == 35) || (kind == 67)) || (kind == 38)) || (kind == 78)) || (kind == 36)) || (kind == 15);
	}

	bool parseStyles(PooledList<String> styles) {
		while (true) {
			if (!FlowchartParser.isStyleComponent(this.peek)) {
				return this.fail("a style", null);
			}
			int start = this.token.start;
			while (FlowchartParser.isStyleComponent(this.peek)) {
				this._at++;
			}
			styles.add(String.fromCharCodes(this.text_a, this._text_o + start, (this._text_o + start) + (this.tokens_a[this._tokens_o + (this._at - 1)]!.end - start)));
			if (this.peek != 41) {
				return true;
			}
			this._at++;
		}
	}

	bool parseLinkStyle() {
		this._at++;
		if (this.peek != 78) {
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
					if (this.peek != 35) {
						return this.fail("'NUM'", null);
					}
					int t10566_p = this.textOf(this.token);
					Uint16List t10563_a = this.text_a;
					int t10564_o = t10566_p ~/ 67108864;
					int t10565_n = t10566_p % 67108864;
					positions.add(FlowchartParser.edgeIndex(t10563_a, t10564_o, t10565_n));
					this._at++;
					if (this.peek != 41) {
						break;
					}
					this._at++;
				}
			}
			if (this.peek != 78) {
				return this.fail("'SPACE'", null);
			}
			this._at++;
			if (this.peek == 18) {
				this._at++;
				if (this.peek != 78) {
					return this.fail("'SPACE'", null);
				}
				this._at++;
				List<String?> curve = List<String?>.filled(1, null);
				if (!this.parseAlphaNum(curve)) {
					return false;
				}
				int t10570_p = positions.asSpan();
				Int32List t10567_a = positions._items ?? emptyI32;
				int t10568_o = t10570_p ~/ 67108864;
				int t10569_n = t10570_p % 67108864;
				if (!this.updateInterpolate(t10567_a, t10568_o, t10569_n, curve[0]!)) {
					return false;
				}
				if (this.peek != 78) {
					return true;
				}
				this._at++;
			}
			bool t10579_b = this.parseStyles(styles);
			if (t10579_b) {
				int t10574_p = positions.asSpan();
				Int32List t10571_a = positions._items ?? emptyI32;
				int t10572_o = t10574_p ~/ 67108864;
				int t10573_n = t10574_p % 67108864;
				int t10578_p = styles.asSpan();
				List<String?> t10575_a = styles._items ?? (const <String?>[]);
				int t10576_o = t10578_p ~/ 67108864;
				int t10577_n = t10578_p % 67108864;
				t10579_b = this.updateEdgeStyles(t10571_a, t10572_o, t10573_n, t10575_a, t10576_o, t10577_n);
			}
			return t10579_b;
		} finally {
			positions.dispose();
			styles.dispose();
		}
	}

	bool parseClassDef() {
		this._at++;
		if (this.peek != 78) {
			return this.fail("'SPACE'", null);
		}
		this._at++;
		List<String?> ids = List<String?>.filled(1, null);
		if (!this.parseIdString(ids)) {
			return false;
		}
		if (this.peek != 78) {
			return this.fail("'SPACE'", null);
		}
		this._at++;
		PooledList<String> styles = PooledList<String>.ofInt(4);
		try {
			if (!this.parseStyles(styles)) {
				return false;
			}
			int t10584_p = styles.asSpan();
			List<String?> t10581_a = styles._items ?? (const <String?>[]);
			int t10582_o = t10584_p ~/ 67108864;
			int t10583_n = t10584_p % 67108864;
			this.addClass(ids[0]!, t10581_a, t10582_o, t10583_n);
			return true;
		} finally {
			styles.dispose();
		}
	}

	bool parseClass() {
		this._at++;
		if (this.peek != 78) {
			return this.fail("'SPACE'", null);
		}
		this._at++;
		List<String?> ids = List<String?>.filled(1, null);
		if (!this.parseIdString(ids)) {
			return false;
		}
		if (this.peek != 78) {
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
		int t10585_s = this.peek;
		if (t10585_s == 11) {
			int t10589_p = this.textOf(this.token);
			Uint16List t10586_a = this.text_a;
			int t10587_o = t10589_p ~/ 67108864;
			int t10588_n = t10589_p % 67108864;
			String callback = String.fromCharCodes(t10586_a, t10587_o, t10587_o + t10588_n);
			this._at++;
			String? arguments_ = null;
			if (this.peek == 12) {
				int t10593_p = this.textOf(this.token);
				Uint16List t10590_a = this.text_a;
				int t10591_o = t10593_p ~/ 67108864;
				int t10592_n = t10593_p % 67108864;
				arguments_ = String.fromCharCodes(t10590_a, t10591_o, t10591_o + t10592_n);
				this._at++;
			}
			if ((this.peek == 78) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 14)) {
				int t10597_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t10594_a = this.text_a;
				int t10595_o = t10597_p ~/ 67108864;
				int t10596_n = t10597_p % 67108864;
				tooltip = String.fromCharCodes(t10594_a, t10595_o, t10595_o + t10596_n);
				this._at += 2;
			}
			this.setClickEvent(ids_a, ids_o, ids_n, callback, arguments_);
		} else if ((t10585_s == 21) || (t10585_s == 14)) {
			if (this.peek == 21) {
				this._at++;
				if (this.peek != 14) {
					return this.fail("'STR'", null);
				}
			}
			int t10601_p = this.textOf(this.token);
			Uint16List t10598_a = this.text_a;
			int t10599_o = t10601_p ~/ 67108864;
			int t10600_n = t10601_p % 67108864;
			String link = String.fromCharCodes(t10598_a, t10599_o, t10599_o + t10600_n);
			this._at++;
			String? target = null;
			if ((this.peek == 78) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 14)) {
				int t10605_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t10602_a = this.text_a;
				int t10603_o = t10605_p ~/ 67108864;
				int t10604_n = t10605_p % 67108864;
				tooltip = String.fromCharCodes(t10602_a, t10603_o, t10603_o + t10604_n);
				this._at += 2;
			}
			if ((this.peek == 78) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 26)) {
				int t10609_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t10606_a = this.text_a;
				int t10607_o = t10609_p ~/ 67108864;
				int t10608_n = t10609_p % 67108864;
				target = String.fromCharCodes(t10606_a, t10607_o, t10607_o + t10608_n);
				this._at += 2;
			}
			this.setLink(ids_a, ids_o, ids_n, link, target);
		} else {
			List<String?> function_ = List<String?>.filled(1, null);
			if (!this.parseAlphaNum(function_)) {
				return false;
			}
			if ((this.peek == 78) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 14)) {
				int t10613_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t10610_a = this.text_a;
				int t10611_o = t10613_p ~/ 67108864;
				int t10612_n = t10613_p % 67108864;
				tooltip = String.fromCharCodes(t10610_a, t10611_o, t10611_o + t10612_n);
				this._at += 2;
			}
			this.setClickEvent(ids_a, ids_o, ids_n, function_[0]!, null);
		}
		if (tooltip != null) {
			Uint16List t10614_a = ids_a;
			int t10615_o = ids_o;
			int t10616_n = ids_n;
			int t10617_c = 44;
			int t10618_s = 0;
			int t10619_e = CharSpan.splitEnd(t10614_a, t10615_o, t10616_n, t10618_s, t10617_c);
			for (; t10618_s <= t10616_n; t10618_s = t10619_e + 1, t10619_e = CharSpan.splitEnd(t10614_a, t10615_o, t10616_n, t10618_s, t10617_c)) {
				{
					this._tooltips.add((this.internCharSpan(ids_a, ids_o + t10618_s, t10619_e - t10618_s), tooltip!));
				}
			}
		}
		return true;
	}

	bool parseSubgraph(int depth) {
		this._at++;
		String? id;
		String title;
		Int32List titleType = Int32List(1);
		if (this.peek == 78) {
			this._at++;
			Int32List idType = Int32List(1);
			if (!this.readText(FlowchartParser.isTextNoTagsToken, 0, idType)) {
				return false;
			}
			int idText_p = this._scratch.asSpan();
			Uint16List idText_a = this._scratch._items ?? emptyU16;
			int idText_o = idText_p ~/ 67108864;
			int idText_n = idText_p % 67108864;
			if (this.peek == 73) {
				int t10623_p = FlowchartParser.trimJs(idText_a, idText_o, idText_n);
				Uint16List t10620_a = idText_a;
				int t10621_o = t10623_p ~/ 67108864;
				int t10622_n = t10623_p % 67108864;
				id = this.makeString(t10620_a, t10621_o, t10622_n);
				this._at++;
				if (!this.readText(FlowchartParser.isTextToken, 1, titleType)) {
					return false;
				}
				int t10627_p = this._scratch.asSpan();
				Uint16List t10624_a = this._scratch._items ?? emptyU16;
				int t10625_o = t10627_p ~/ 67108864;
				int t10626_n = t10627_p % 67108864;
				int t10631_p = FlowchartParser.trimJs(t10624_a, t10625_o, t10626_n);
				Uint16List t10628_a = t10624_a;
				int t10629_o = t10631_p ~/ 67108864;
				int t10630_n = t10631_p % 67108864;
				title = this.makeString(t10628_a, t10629_o, t10630_n);
				if (this.peek != 74) {
					return this.fail("'SQE'", null);
				}
				this._at++;
			} else {
				titleType[0] = idType[0];
				String? t10636_c;
				if (FlowchartParser.containsJsSpace(idText_a, idText_o, idText_n)) {
					t10636_c = null;
				} else {
					int t10635_p = FlowchartParser.trimJs(idText_a, idText_o, idText_n);
					Uint16List t10632_a = idText_a;
					int t10633_o = t10635_p ~/ 67108864;
					int t10634_n = t10635_p % 67108864;
					t10636_c = this.makeString(t10632_a, t10633_o, t10634_n);
				}
				id = t10636_c;
				int t10640_p = FlowchartParser.trimJs(idText_a, idText_o, idText_n);
				Uint16List t10637_a = idText_a;
				int t10638_o = t10640_p ~/ 67108864;
				int t10639_n = t10640_p % 67108864;
				title = this.makeString(t10637_a, t10638_o, t10639_n);
			}
		} else {
			int t10641_p;
			if (!((((t10641_p = this.peek) == 77) || (t10641_p == 40)) || (t10641_p == 2))) {
				return this.fail("'SPACE', 'NEWLINE', 'SEMI', 'EOF'", null);
			}
			return this.fail(null, "Cannot read properties of undefined (reading 'text')");
		}
		if (!this.separator()) {
			return false;
		}
		this._cursor.advance(math.min(this.token.start, this._text_n) - this._cursor.position);
		this._guard.depth(depth + 1, this._cursor);
		this._frames.add(this._members.count);
		this._frameDirections.add(null);
		if (!this.parseDocument(depth + 1)) {
			return false;
		}
		if (this.peek != 25) {
			return this.fail("'end'", null);
		}
		this._at++;
		int frame = this._frames.getItem(this._frames.count - 1);
		String? direction = this._frameDirections.getItem(this._frameDirections.count - 1);
		String subgraphId = this.addSubgraph(id, title, titleType[0], frame, direction);
		this._members.truncate(frame);
		this._frames.truncate(this._frames.count - 1);
		this._frameDirections.truncate(this._frameDirections.count - 1);
		this.addMember(subgraphId, depth);
		return true;
	}

	static FlowchartParserLinkInfo destructLink(Uint16List end_a, int end_o, int end_n, Uint16List start_a, int start_o, int start_n) {
		FlowchartParserLinkInfo info = FlowchartParser.destructEndLink(end_a, end_o, end_n);
		if (start_n == 0) {
			return info;
		}
		int startText_p = FlowchartParser.trimJs(start_a, start_o, start_n);
		Uint16List startText_a = start_a;
		int startText_o = startText_p ~/ 67108864;
		int startText_n = startText_p % 67108864;
		int t10642_s;
		int startType = ((t10642_s = startText_a[startText_o]) == 60) ? 1 : ((t10642_s == 120) ? 3 : ((t10642_s == 111) ? 2 : 0));
		int startStroke = CharSpan.containsCharSpanChar(startText_a, startText_o, startText_n, 46) ? 2 : (CharSpan.containsCharSpanChar(startText_a, startText_o, startText_n, 61) ? 1 : 0);
		if (startStroke != info.stroke) {
			return FlowchartParserLinkInfo.ofFlowchartEdgeTypeFlowchartStrokeNullableIntStringStringFlowchartLabelType(7, 4, null, null, null, 0);
		}
		if (startType == 0) {
			return info;
		}
		if (startType != info.type) {
			return FlowchartParserLinkInfo.ofFlowchartEdgeTypeFlowchartStrokeNullableIntStringStringFlowchartLabelType(7, 4, null, null, null, 0);
		}
		FlowchartParserLinkInfo t10643_new = info.copy();
		t10643_new.type = (startType == 1) ? 4 : ((startType == 3) ? 6 : 5);
		return t10643_new;
	}

	static FlowchartParserLinkInfo destructEndLink(Uint16List link_a, int link_o, int link_n) {
		int text_p = FlowchartParser.trimJs(link_a, link_o, link_n);
		Uint16List text_a = link_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		Uint16List line_a = text_a;
		int line_o = text_o;
		int line_n = text_n - 1;
		int type = 0;
		int t10644_s = text_a[text_o + (text_n - 1)];
		if (t10644_s == 120) {
			type = 3;
			if (text_a[text_o] == 120) {
				type = 6;
				int t10645_o = line_o + 1;
				int t10646_n = line_n - 1;
				line_a = line_a;
				line_o = t10645_o;
				line_n = t10646_n;
			}
		} else if (t10644_s == 62) {
			type = 1;
			if (text_a[text_o] == 60) {
				type = 4;
				int t10647_o = line_o + 1;
				int t10648_n = line_n - 1;
				line_a = line_a;
				line_o = t10647_o;
				line_n = t10648_n;
			}
		} else if (t10644_s == 111) {
			type = 2;
			if (text_a[text_o] == 111) {
				type = 5;
				int t10649_o = line_o + 1;
				int t10650_n = line_n - 1;
				line_a = line_a;
				line_o = t10649_o;
				line_n = t10650_n;
			}
		}
		int stroke = 0;
		int length = line_n - 1;
		if ((!(line_n == 0)) && (line_a[line_o] == 61)) {
			stroke = 1;
		}
		if ((!(line_n == 0)) && (line_a[line_o] == 126)) {
			stroke = 3;
		}
		int dots = CharSpan.countCharSpanChar(line_a, line_o, line_n, 46);
		if (dots > 0) {
			stroke = 2;
			length = dots;
		}
		return FlowchartParserLinkInfo.ofFlowchartEdgeTypeFlowchartStrokeNullableIntStringStringFlowchartLabelType(type, stroke, length, null, null, 0);
	}

	int idIndex(String id) {
		int index = this._ids.getOrAddString(id);
		while (this._nodeOf.count < this._ids.count) {
			this._nodeOf.add(-1);
			this._edgeOf.add(-1);
			this._subgraphOf.add(-1);
			this._memberOf.add(-1);
			this._seenIn.add(0);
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

	int lookup(Uint16List id_a, int id_o, int id_n, PooledInts table) {
		Int32List index = Int32List(1);
		return this._ids.tryGetIndex(id_a, id_o, id_n, index) ? table.getItem(index[0]) : (-1);
	}

	int addVertexString(String id) {
		if (FlowchartParser.isBlank(chars(id), 0, id.length) || (this.lookup(chars(id), 0, id.length, this._edgeOf) >= 0)) {
			return -1;
		}
		int index = this.idIndex(id);
		if (this._nodeOf.getItem(index) < 0) {
			this._nodeOf.setItem(index, this._nodes.count);
			this._nodes.add(FlowchartNode(id));
			this.checkElements();
		}
		return this._nodeOf.getItem(index);
	}

	void addVertexStringStringFlowchartLabelTypeStringNullableKeyValuePair(String id, String label, int labelType, String shape, (String, String)? property) {
		int index = this.addVertexString(id);
		if (index < 0) {
			return;
		}
		FlowchartNode node = this._nodes.getItem(index);
		node.label = label;
		node.labelType = labelType;
		node.shape = shape;
		if (property != null) {
			node.property = property!;
		}
	}

	void addVertexStyles(String id, List<String?> styles_a, int styles_o, int styles_n) {
		int index = this.addVertexString(id);
		if (index >= 0) {
			List<String?> t10651_a = styles_a;
			int t10652_o = styles_o;
			int t10653_n = styles_n;
			for (int t10654_i = 0; t10654_i < t10653_n; t10654_i++) {
				String style = t10651_a[t10652_o + t10654_i]!;
				{
					this._nodes.getItem(index).styles.add(this.restored(style));
				}
			}
		}
	}

	bool applyShapeData(String id, (int, int) tokens) {
		if (FlowchartParser.isBlank(chars(id), 0, id.length)) {
			return true;
		}
		this._scratch.truncate(0);
		bool multiline = false;
		for (int i = tokens.$1; i < tokens.$2; i++) {
			FlowchartToken token = this.tokens_a[this._tokens_o + i]!;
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
		int data_p = this._scratch.asSpan();
		Uint16List data_a = this._scratch._items ?? emptyU16;
		int data_o = data_p ~/ 67108864;
		int data_n = data_p % 67108864;
		PooledChars yaml = PooledChars.ofInt(data_n + 4);
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		try {
			if (multiline) {
				yaml.addRange(data_a, data_o, data_n);
				yaml.add(10);
			} else {
				yaml.addRange(chars("{\n"), 0, 2);
				yaml.addRange(data_a, data_o, data_n);
				yaml.addRange(chars("\n}"), 0, 2);
			}
			int t10659_p = yaml.asSpan();
			Uint16List t10656_a = yaml._items ?? emptyU16;
			int t10657_o = t10659_p ~/ 67108864;
			int t10658_n = t10659_p % 67108864;
			if (!this.readYaml(t10656_a, t10657_o, t10658_n, value)) {
				return false;
			}
		} finally {
			yaml.dispose();
		}
		value[0] = FlowchartParser.withoutInternalKeys(value[0]);
		int subgraph = this.lookup(chars(id), 0, id.length, this._subgraphOf);
		if (((subgraph >= 0) && (value[0] != null)) && FlowchartParser.isTruthyDocument(value[0]!)) {
			if ((value[0]!.kind == 5) && (value[0]!.entries.length > 0)) {
				FlowchartSubgraph target = this._subgraphs.getItem(subgraph);
				target.metadata = FlowchartParser.merge(target.metadata, value[0]!);
			}
			return true;
		}
		int edge = this.lookup(chars(id), 0, id.length, this._edgeOf);
		if (edge >= 0) {
			this.applyEdgeData(this._edges.getItem(edge), value[0]);
			return true;
		}
		int index = this.addVertexString(id);
		if ((index < 0) || (value[0] == null)) {
			return true;
		}
		if (value[0]!.kind == 0) {
			return this.fail(null, "Cannot read properties of null (reading 'shape')");
		}
		return (value[0]!.kind != 5) || this.applyNodeData(this._nodes.getItem(index), id, value[0]!);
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
			int t10660_o = piece_o + next;
			int t10661_n = piece_n - next;
			piece_a = piece_a;
			piece_o = t10660_o;
			piece_n = t10661_n;
		}
		this._scratch.addRange(piece_a, piece_o, piece_n);
	}

	bool readYaml(Uint16List yaml_a, int yaml_o, int yaml_n, List<MermaidValue?> value) {
		value[0] = null;
		if (FlowchartParser.isEmptyYaml(yaml_a, yaml_o, yaml_n)) {
			return true;
		}
		List<MermaidDiagnostic> diagnostics = <MermaidDiagnostic>[];
		value[0] = YamlReader.read(yaml_a, yaml_o, yaml_n, diagnostics, this._context.limits, 1, 1, this._guard.checkpoint, null, false, null);
		if (value[0] == null) {
			String message = (diagnostics.length > 0) ? diagnostics[0].message : "The @{ } block is not valid YAML.";
			return this.fail(null, message);
		}
		return true;
	}

	static bool isEmptyYaml(Uint16List yaml_a, int yaml_o, int yaml_n) {
		Uint16List t10662_a = yaml_a;
		int t10663_o = yaml_o;
		int t10664_n = yaml_n;
		int t10665_c = 10;
		int t10666_s = 0;
		int t10667_e = CharSpan.splitEnd(t10662_a, t10663_o, t10664_n, t10666_s, t10665_c);
		for (; t10666_s <= t10664_n; t10666_s = t10667_e + 1, t10667_e = CharSpan.splitEnd(t10662_a, t10663_o, t10664_n, t10666_s, t10665_c)) {
			{
				int line_p = FlowchartParser.trimJs(yaml_a, yaml_o + t10666_s, t10667_e - t10666_s);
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

	static MermaidValue? withoutInternalKeys(MermaidValue? value) {
		if ((!((value != null) && (value!.kind == 5))) || (((value!.getItem("laneRole") == null) && (value!.getItem("laneIndex") == null)) && (value!.getItem("drawnExtent") == null))) {
			return value;
		}
		Map<String, MermaidValue> kept = <String, MermaidValue>{};
		for (final MapEntry(key: key, value: entry) in value!.entries.entries) {
			{
				if (((!(key == "laneRole")) && (!(key == "laneIndex"))) && (!(key == "drawnExtent"))) {
					dictionaryAdd(kept, key, entry);
				}
			}
		}
		return MermaidValue.fromEntries(kept);
	}

	static bool isTruthyDocument(MermaidValue value) {
		int t10670_p;
		return (((t10670_p = value.kind) == 5) || (t10670_p == 4)) || PreambleParser.isTruthy(value);
	}

	static MermaidValue merge(MermaidValue? existing, MermaidValue added) {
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

	String dataString(MermaidValue value) {
		return this.restored(PreambleParser.toJsString(value));
	}

	String restored(String text) {
		return FlowchartText.hasPlaceholder(chars(text), 0, text.length) ? this.makeString(chars(text), 0, text.length) : text;
	}

	void applyEdgeData(FlowchartEdge edge, MermaidValue? data) {
		if (!((data != null) && (data!.kind == 5))) {
			return;
		}
		MermaidValue? animate = null;
		if ((animate = data!.getItem("animate")) != null) {
			edge.animate = PreambleParser.isTruthy(animate!);
		}
		MermaidValue? animation = null;
		if ((animation = data!.getItem("animation")) != null) {
			edge.animation = PreambleParser.isTruthy(animation!) ? this.dataString(animation!) : null;
		}
		MermaidValue? curve = null;
		if ((curve = data!.getItem("curve")) != null) {
			edge.interpolate = this.dataString(curve!);
			edge.dataCurve = edge.interpolate!;
			edge.curveSource = 1;
		}
		MermaidValue? step = null;
		if ((((((step = data!.getItem("step")) != null) && (step!.kind == 2)) && (step!.number > 0.0)) && (step!.number == step!.number.floorToDouble())) && (step!.number <= 2147483647.0)) {
			edge.step = step!.number.toInt();
		}
	}

	bool applyNodeData(FlowchartNode node, String id, MermaidValue data) {
		MermaidValue? shapeValue = null;
		if (((shapeValue = data.getItem("shape")) != null) && PreambleParser.isTruthy(shapeValue!)) {
			if (shapeValue!.kind != 3) {
				return this.fail(null, "doc.shape.toLowerCase is not a function");
			}
			String shape = shapeValue!.string;
			if ((!(shape == InvariantCase.toLowerInvariantString(shape))) || shape.contains(String.fromCharCode(95))) {
				return this.fail(null, "No such shape: ${shape}. Shape names should be lowercase.");
			}
			if (!FlowchartShapes.isValid(chars(shape), 0, shape.length)) {
				return this.fail(null, "No such shape: ${shape}.");
			}
			node.shape = shape;
		}
		MermaidValue? label = data.getItem("label");
		if ((label != null) && PreambleParser.isTruthy(label!)) {
			node.label = this.dataString(label!);
			MermaidValue? labelType = null;
			String t10683_s;
			node.labelType = (((labelType = data.getItem("labelType")) != null) && (labelType!.kind == 3)) ? (((t10683_s = labelType!.string) == "string") ? 1 : ((t10683_s == "text") ? 0 : 2)) : 2;
		}
		bool t10689_b = (label != null) && (label!.kind == 3);
		if (t10689_b) {
			int t10688_p = FlowchartParser.trimJs(chars(label!.string), 0, label!.string.length);
			Uint16List t10685_a = chars(label!.string);
			int t10686_o = t10688_p ~/ 67108864;
			int t10687_n = t10688_p % 67108864;
			t10689_b = !(t10687_n == 0);
		}
		bool hasLabel = t10689_b;
		MermaidValue? icon = null;
		if (((icon = data.getItem("icon")) != null) && PreambleParser.isTruthy(icon!)) {
			node.icon = this.dataString(icon!);
			if ((!hasLabel) && (node.label == id)) {
				node.label = "";
			}
		}
		MermaidValue? form = null;
		if (((form = data.getItem("form")) != null) && PreambleParser.isTruthy(form!)) {
			node.form = this.dataString(form!);
		}
		MermaidValue? position = null;
		if (((position = data.getItem("pos")) != null) && PreambleParser.isTruthy(position!)) {
			node.labelPosition = this.dataString(position!);
		}
		MermaidValue? image = null;
		if (((image = data.getItem("img")) != null) && PreambleParser.isTruthy(image!)) {
			node.image = this.dataString(image!);
			if ((!hasLabel) && (node.label == id)) {
				node.label = "";
			}
		}
		MermaidValue? constraint = null;
		if (((constraint = data.getItem("constraint")) != null) && PreambleParser.isTruthy(constraint!)) {
			node.constraint = this.dataString(constraint!);
		}
		MermaidValue? width = null;
		if (((width = data.getItem("w")) != null) && PreambleParser.isTruthy(width!)) {
			node.assetWidth = FlowchartParser.jsNumberOf(width!);
		}
		MermaidValue? height = null;
		if (((height = data.getItem("h")) != null) && PreambleParser.isTruthy(height!)) {
			node.assetHeight = FlowchartParser.jsNumberOf(height!);
		}
		return true;
	}

	static double jsNumberOf(MermaidValue value) {
		Float64List number = Float64List(1);
		int t10697_s;
		return ((t10697_s = value.kind) == 2) ? value.number : ((t10697_s == 1) ? ((value.boolean_ ? 1 : 0).toDouble()) : ((t10697_s == 3) ? ((doubleTryParse(StringTrim.trimString(value.string), 167, number)) ? number[0] : double.nan) : double.nan));
	}

	bool addLink(int startGroup, int endGroup, int endGroupEnd, FlowchartParserLinkInfo link) {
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
		return true;
	}

	void addSingleLink(String start, String end, FlowchartParserLinkInfo link, String? id) {
		int startIndex = this.idIndex(start);
		int endIndex = this.idIndex(end);
		String edgeId;
		bool userDefined = false;
		if ((!((id ?? "").isEmpty)) && (this.lookup(chars(id!), 0, id!.length, this._edgeOf) < 0)) {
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
		FlowchartEdge flowEdge = FlowchartEdge(start, end, edgeId);
		flowEdge.isUserDefinedId = userDefined;
		flowEdge.type = link.type;
		flowEdge.stroke = link.stroke;
		int? t10698_p;
		flowEdge.length = ((t10698_p = link.length) != null) ? math.min(t10698_p!, 10) : null;
		flowEdge.interpolate = this._document.defaultInterpolate;
		flowEdge.curveSource = (this._document.defaultInterpolate == null) ? 0 : 3;
		if (link.label != null) {
			flowEdge.label = link.label!;
			flowEdge.labelType = link.labelType;
		}
		int index = this._edges.count;
		this._edges.add(flowEdge);
		this._edgeStartIds.add(startIndex);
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
		Int32List t10699_a = positions_a;
		int t10700_o = positions_o;
		int t10701_n = positions_n;
		for (int t10702_i = 0; t10702_i < t10701_n; t10702_i++) {
			int position = t10699_a[t10700_o + t10702_i];
			{
				if (position == (-1)) {
					this._document.defaultInterpolate = curve;
				} else if ((position < 0) || (position >= this._edges.count)) {
					return this.fail(null, "Cannot set properties of undefined (setting 'interpolate')");
				} else {
					this._edges.getItem(position).interpolate = curve;
					this._edges.getItem(position).curveSource = 2;
				}
			}
		}
		return true;
	}

	bool updateEdgeStyles(Int32List positions_a, int positions_o, int positions_n, List<String?> styles_a, int styles_o, int styles_n) {
		Int32List t10703_a = positions_a;
		int t10704_o = positions_o;
		int t10705_n = positions_n;
		for (int t10706_i = 0; t10706_i < t10705_n; t10706_i++) {
			int position = t10703_a[t10704_o + t10706_i];
			{
				if (position == (-1)) {
					this._document.defaultEdgeStyles = <String>[];
					List<String?> t10707_a = styles_a;
					int t10708_o = styles_o;
					int t10709_n = styles_n;
					for (int t10710_i = 0; t10710_i < t10709_n; t10710_i++) {
						String style = t10707_a[t10708_o + t10710_i]!;
						{
							this._document.defaultEdgeStyles!.add(this.restored(style));
						}
					}
					continue;
				}
				if ((position < 0) || (position >= this._edges.count)) {
					return this.fail(null, "Cannot set properties of undefined (setting 'style')");
				}
				List<String> edgeStyles = <String>[];
				bool hasFill = false;
				List<String?> t10711_a = styles_a;
				int t10712_o = styles_o;
				int t10713_n = styles_n;
				for (int t10714_i = 0; t10714_i < t10713_n; t10714_i++) {
					String style = t10711_a[t10712_o + t10714_i]!;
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
			Uint16List t10716_a = chars(ids);
			int t10717_o = 0;
			int t10718_n = ids.length;
			int t10719_c = 44;
			int t10720_s = 0;
			int t10721_e = CharSpan.splitEnd(t10716_a, t10717_o, t10718_n, t10720_s, t10719_c);
			for (; t10720_s <= t10718_n; t10720_s = t10721_e + 1, t10721_e = CharSpan.splitEnd(t10716_a, t10717_o, t10718_n, t10720_s, t10719_c)) {
				{
					Uint16List classId_a = chars(ids);
					int classId_o = t10720_s;
					int classId_n = t10721_e - t10720_s;
					FlowchartClass target;
					Int32List index = Int32List(1);
					if (this._classIds.tryGetIndex(classId_a, classId_o, classId_n, index)) {
						target = this._classes.getItem(index[0]);
					} else {
						target = FlowchartClass(this._classIds.getItem(this._classIds.getOrAddCharSpan(classId_a, classId_o, classId_n)));
						this._classes.add(target);
					}
					int t10725_p = pieces.asSpan();
					List<String?> t10722_a = pieces._items ?? (const <String?>[]);
					int t10723_o = t10725_p ~/ 67108864;
					int t10724_n = t10725_p % 67108864;
					List<String?> t10726_a = t10722_a;
					int t10727_o = t10723_o;
					int t10728_n = t10724_n;
					for (int t10729_i = 0; t10729_i < t10728_n; t10729_i++) {
						String style = t10726_a[t10727_o + t10729_i]!;
						{
							if (style.contains("color")) {
								int fill = style.indexOf("fill");
								target.textStyles.add((fill < 0) ? style : "${style.substring(0, 0 + fill)}bgFill${style.substring(fill + 4)}");
							}
							target.styles.add(style);
						}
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
				int t10731_o = rest_o + (found + 2);
				int t10732_n = rest_n - (found + 2);
				rest_a = rest_a;
				rest_o = t10731_o;
				rest_n = t10732_n;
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
					int t10733_p;
					if (((t10733_p = text_a[text_o + at]) == 44) || (t10733_p == 59)) {
						int t10737_p = this._scratch.asSpan();
						Uint16List t10734_a = this._scratch._items ?? emptyU16;
						int t10735_o = t10737_p ~/ 67108864;
						int t10736_n = t10737_p % 67108864;
						pieces.add(this.makeString(t10734_a, t10735_o, t10736_n));
						this._scratch.truncate(0);
					} else {
						this._scratch.add(text_a[text_o + at]);
					}
				}
			}
			int t10741_p = this._scratch.asSpan();
			Uint16List t10738_a = this._scratch._items ?? emptyU16;
			int t10739_o = t10741_p ~/ 67108864;
			int t10740_n = t10741_p % 67108864;
			pieces.add(this.makeString(t10738_a, t10739_o, t10740_n));
		} finally {
			joined.dispose();
			escaped.dispose();
		}
	}

	void setClass(String ids, String className) {
		Uint16List t10742_a = chars(ids);
		int t10743_o = 0;
		int t10744_n = ids.length;
		int t10745_c = 44;
		int t10746_s = 0;
		int t10747_e = CharSpan.splitEnd(t10742_a, t10743_o, t10744_n, t10746_s, t10745_c);
		for (; t10746_s <= t10744_n; t10746_s = t10747_e + 1, t10747_e = CharSpan.splitEnd(t10742_a, t10743_o, t10744_n, t10746_s, t10745_c)) {
			{
				Uint16List id_a = chars(ids);
				int id_o = t10746_s;
				int id_n = t10747_e - t10746_s;
				int t10748_p;
				if ((t10748_p = this.lookup(id_a, id_o, id_n, this._nodeOf)) >= 0) {
					this._nodes.getItem(t10748_p).classes.add(className);
				}
				int t10749_p;
				if ((t10749_p = this.lookup(id_a, id_o, id_n, this._edgeOf)) >= 0) {
					this._edges.getItem(t10749_p).classes.add(className);
				}
				int t10750_p;
				if ((t10750_p = this.lookup(id_a, id_o, id_n, this._subgraphOf)) >= 0) {
					this._subgraphs.getItem(t10750_p).classes.add(className);
				}
			}
		}
	}

	void setClickEvent(Uint16List ids_a, int ids_o, int ids_n, String callback, String? arguments_) {
		Uint16List t10751_a = ids_a;
		int t10752_o = ids_o;
		int t10753_n = ids_n;
		int t10754_c = 44;
		int t10755_s = 0;
		int t10756_e = CharSpan.splitEnd(t10751_a, t10752_o, t10753_n, t10755_s, t10754_c);
		for (; t10755_s <= t10753_n; t10755_s = t10756_e + 1, t10756_e = CharSpan.splitEnd(t10751_a, t10752_o, t10753_n, t10755_s, t10754_c)) {
			{
				int t10757_p;
				if ((t10757_p = this.lookup(ids_a, ids_o + t10755_s, t10756_e - t10755_s, this._nodeOf)) >= 0) {
					this._nodes.getItem(t10757_p).callback = callback;
					this._nodes.getItem(t10757_p).callbackArguments = arguments_;
				}
			}
		}
		this.setClass(String.fromCharCodes(ids_a, ids_o, ids_o + ids_n), "clickable");
	}

	void setLink(Uint16List ids_a, int ids_o, int ids_n, String link, String? target) {
		Uint16List t10758_a = ids_a;
		int t10759_o = ids_o;
		int t10760_n = ids_n;
		int t10761_c = 44;
		int t10762_s = 0;
		int t10763_e = CharSpan.splitEnd(t10758_a, t10759_o, t10760_n, t10762_s, t10761_c);
		for (; t10762_s <= t10760_n; t10762_s = t10763_e + 1, t10763_e = CharSpan.splitEnd(t10758_a, t10759_o, t10760_n, t10762_s, t10761_c)) {
			{
				int t10764_p;
				if ((t10764_p = this.lookup(ids_a, ids_o + t10762_s, t10763_e - t10762_s, this._nodeOf)) >= 0) {
					this._nodes.getItem(t10764_p).link = link;
					this._nodes.getItem(t10764_p).linkTarget = target;
				}
			}
		}
		this.setClass(String.fromCharCodes(ids_a, ids_o, ids_o + ids_n), "clickable");
	}

	void addMember(String member, int depth) {
		if ((depth > 0) && (!FlowchartParser.isBlank(chars(member), 0, member.length))) {
			this._members.add(member);
		}
	}

	String addSubgraph(String? id, String title, int titleType, int frame, String? direction) {
		if (id == null) {
			int buffer_n = 128;
			int buffer_o = stack.allocU16(buffer_n);
			Uint16List buffer_a = stack.u16;
			final buffer_ma = buffer_a;
			final buffer_mo = buffer_o;
			try {
				Int32List written = Int32List(1);
				CharSpan.tryWrite(buffer_a, buffer_o, buffer_n, "subGraph${this._subgraphCount}", written);
				id = this.internCharSpan(buffer_a, buffer_o, written[0]);
			} finally {
				stack.freeU16(buffer_ma, buffer_mo);
			}
		}
		this._subgraphCount++;
		int idIndex = this.idIndex(id!);
		int existing = this._subgraphOf.getItem(idIndex);
		FlowchartSubgraph subgraph;
		if (existing >= 0) {
			subgraph = this._subgraphs.getItem(existing);
		} else {
			FlowchartSubgraph t10765_new = FlowchartSubgraph(id!, title);
			t10765_new.labelType = titleType;
			t10765_new.direction = direction;
			subgraph = t10765_new;
		}
		int target = (existing >= 0) ? existing : this._subgraphs.count;
		this._stamp++;
		int t10769_p = this._members.asSpan();
		List<String?> t10766_a = this._members._items ?? (const <String?>[]);
		int t10767_o = t10769_p ~/ 67108864;
		int t10768_n = t10769_p % 67108864;
		List<String?> members_a = t10766_a;
		int members_o = t10767_o + frame;
		int members_n = t10768_n - frame;
		bool dropped = false;
		for (int i = 0; i < members_n; i++) {
			int member = this.idIndex(members_a[members_o + i]!);
			members_a[members_o + i] = this._ids.getItem(member);
			if (this._seenIn.getItem(member) == this._stamp) {
				continue;
			}
			this._seenIn.setItem(member, this._stamp);
			if ((this._memberOf.getItem(member) >= 0) || (member == idIndex)) {
				dropped |= ((this._memberOf.getItem(member) >= 0) && (this._memberOf.getItem(member) != target)) && (member != idIndex);
				continue;
			}
			subgraph.nodes.add(this._ids.getItem(member));
		}
		if (dropped) {
			this.recordDroppedMembers(members_a, members_o, members_n, id!, idIndex, target);
		}
		List<String> t10770_l = subgraph.nodes;
		int t10771_n = t10770_l.length;
		for (int t10772_i = 0; t10772_i < t10771_n; t10772_i++) {
			String member = t10770_l[t10772_i];
			{
				int index = this.idIndex(member);
				if (this._memberOf.getItem(index) < 0) {
					this._memberOf.setItem(index, target);
				}
			}
		}
		if (existing < 0) {
			this._subgraphs.add(subgraph);
			this._subgraphOf.setItem(idIndex, target);
		}
		return id!;
	}

	void recordDroppedMembers(List<String?> members_a, int members_o, int members_n, String id, int idIndex, int target) {
		for (int i = 0; i < members_n; i++) {
			int member = this.idIndex(members_a[members_o + i]!);
			int owner = this._memberOf.getItem(member);
			if (((((owner < 0) || (owner == target)) || (member == idIndex)) || (SpanIndexOf.indexOfStringSpanString(members_a, members_o, i, members_a[members_o + i]!) >= 0)) || this.isNestedInListing(owner)) {
				continue;
			}
			this._document.droppedSubgraphMembers.add(FlowchartDroppedMember(members_a[members_o + i]!, this._subgraphs.getItem(owner).id, id));
		}
	}

	bool isNestedInListing(int subgraph) {
		for (int steps = 0; (subgraph >= 0) && (steps <= this._subgraphs.count); steps++) {
			int index = this.idIndex(this._subgraphs.getItem(subgraph).id);
			if (this._seenIn.getItem(index) == this._stamp) {
				return true;
			}
			subgraph = this._memberOf.getItem(index);
		}
		return false;
	}

	void checkElements() {
		this._cursor.advance(math.min(this.token.start, this._text_n) - this._cursor.position);
		this._guard.elements(this._nodes.count + this._edges.count, this._cursor);
	}

	bool finish() {
		int t10776_p = this._tooltips.asSpan();
		List<(String, String)?> t10773_a = this._tooltips._items ?? (List<(String, String)?>.empty());
		int t10774_o = t10776_p ~/ 67108864;
		int t10775_n = t10776_p % 67108864;
		List<(String, String)?> t10777_a = t10773_a;
		int t10778_o = t10774_o;
		int t10779_n = t10775_n;
		for (int t10780_i = 0; t10780_i < t10779_n; t10780_i++) {
			(String, String) entry = t10777_a[t10778_o + t10780_i]!;
			{
				String id = entry.$1;
				String tooltip = entry.$2;
				int t10781_p;
				if ((t10781_p = this.lookup(chars(id), 0, id.length, this._nodeOf)) >= 0) {
					this._nodes.getItem(t10781_p).tooltip = tooltip;
				}
			}
		}
		int t10785_p = this._nodes.asSpan();
		List<FlowchartNode?> t10782_a = this._nodes._items ?? (const <FlowchartNode?>[]);
		int t10783_o = t10785_p ~/ 67108864;
		int t10784_n = t10785_p % 67108864;
		List<FlowchartNode?> t10786_a = t10782_a;
		int t10787_o = t10783_o;
		int t10788_n = t10784_n;
		for (int t10789_i = 0; t10789_i < t10788_n; t10789_i++) {
			FlowchartNode node = t10786_a[t10787_o + t10789_i]!;
			{
				if ((((node.shape == "ellipse") && (node.icon == null)) && (node.image == null)) && (this.lookup(chars(node.id), 0, node.id.length, this._subgraphOf) < 0)) {
					return this.fail(null, "No such shape: ellipse. Please check your syntax.");
				}
			}
		}
		List<FlowchartNode> t10790_l = this._document.nodes;
		int t10794_p = this._nodes.asSpan();
		List<FlowchartNode?> t10791_a = this._nodes._items ?? (const <FlowchartNode?>[]);
		int t10792_o = t10794_p ~/ 67108864;
		int t10793_n = t10794_p % 67108864;
		for (int t10795_i = 0; t10795_i < t10793_n; t10795_i++) {
			t10790_l.add(t10791_a[t10792_o + t10795_i]!);
		}
		List<FlowchartEdge> t10796_l = this._document.edges;
		int t10800_p = this._edges.asSpan();
		List<FlowchartEdge?> t10797_a = this._edges._items ?? (const <FlowchartEdge?>[]);
		int t10798_o = t10800_p ~/ 67108864;
		int t10799_n = t10800_p % 67108864;
		for (int t10801_i = 0; t10801_i < t10799_n; t10801_i++) {
			t10796_l.add(t10797_a[t10798_o + t10801_i]!);
		}
		List<FlowchartSubgraph> t10802_l = this._document.subgraphs;
		int t10806_p = this._subgraphs.asSpan();
		List<FlowchartSubgraph?> t10803_a = this._subgraphs._items ?? (const <FlowchartSubgraph?>[]);
		int t10804_o = t10806_p ~/ 67108864;
		int t10805_n = t10806_p % 67108864;
		for (int t10807_i = 0; t10807_i < t10805_n; t10807_i++) {
			t10802_l.add(t10803_a[t10804_o + t10807_i]!);
		}
		List<FlowchartClass> t10808_l = this._document.classes;
		int t10812_p = this._classes.asSpan();
		List<FlowchartClass?> t10809_a = this._classes._items ?? (const <FlowchartClass?>[]);
		int t10810_o = t10812_p ~/ 67108864;
		int t10811_n = t10812_p % 67108864;
		for (int t10813_i = 0; t10813_i < t10811_n; t10813_i++) {
			t10808_l.add(t10809_a[t10810_o + t10813_i]!);
		}
		return true;
	}

	String label(Uint16List text_a, int text_o, int text_n) {
		int t10817_p = FlowchartParser.trimJs(text_a, text_o, text_n);
		Uint16List t10814_a = text_a;
		int t10815_o = t10817_p ~/ 67108864;
		int t10816_n = t10817_p % 67108864;
		text_a = t10814_a;
		text_o = t10815_o;
		text_n = t10816_n;
		if (((text_n >= 2) && (text_a[text_o] == 34)) && (text_a[text_o + (text_n - 1)] == 34)) {
			int t10818_o = text_o + 1;
			int t10819_n = (text_n - 1) - 1;
			text_a = text_a;
			text_o = t10818_o;
			text_n = t10819_n;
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
			int t10824_p = restored.asSpan();
			Uint16List t10821_a = restored._items ?? emptyU16;
			int t10822_o = t10824_p ~/ 67108864;
			int t10823_n = t10824_p % 67108864;
			return String.fromCharCodes(t10821_a, t10822_o, t10822_o + t10823_n);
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
		int t10828_p = FlowchartParser.trimJs(text_a, text_o, text_n);
		Uint16List t10825_a = text_a;
		int t10826_o = t10828_p ~/ 67108864;
		int t10827_n = t10828_p % 67108864;
		return t10827_n == 0;
	}

	static bool containsJsSpace(Uint16List text_a, int text_o, int text_n) {
		Uint16List t10829_a = text_a;
		int t10830_o = text_o;
		int t10831_n = text_n;
		for (int t10832_i = 0; t10832_i < t10831_n; t10832_i++) {
			int c = t10829_a[t10830_o + t10832_i];
			{
				if (PreambleParser.isSpace(c)) {
					return true;
				}
			}
		}
		return false;
	}

	static String normalizeDirection(Uint16List direction_a, int direction_o, int direction_n) {
		int text_p = FlowchartParser.trimJs(direction_a, direction_o, direction_n);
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
		FlowchartToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t10833_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t10833_t.$1;
		int column = t10833_t.$2;
		(int, int) t10834_t = TextPosition.of(source_a, source_o, source_n, bodyStart);
		int bodyLine = t10834_t.$1;
		int sourceLine = (line + bodyLine) - 1;
		String message;
		if (token.kind == 1) {
			message = "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}";
		} else if (this._expected) {
			message = "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._error ?? ""}, got '${FlowchartParser.name(token.kind)}'";
		} else {
			message = this._error ?? "The flowchart did not parse.";
		}
		this._context.addErrorStringIntIntInt(message, sourceLine, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t10835_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t10835_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}

	static String name(int kind) {
		return (kind == 0) ? "EOF" : ((kind == 2) ? "EOF" : ((kind == 3) ? "acc_title" : ((kind == 4) ? "acc_title_value" : ((kind == 5) ? "acc_descr" : ((kind == 6) ? "acc_descr_value" : ((kind == 7) ? "acc_descr_multiline_value" : ((((kind == 8) || (kind == 9)) || (kind == 10)) ? "SHAPE_DATA" : ((kind == 11) ? "CALLBACKNAME" : ((kind == 12) ? "CALLBACKARGS" : ((kind == 13) ? "MD_STR" : ((kind == 14) ? "STR" : ((kind == 15) ? "STYLE" : ((kind == 16) ? "DEFAULT" : ((kind == 17) ? "LINKSTYLE" : ((kind == 18) ? "INTERPOLATE" : ((kind == 19) ? "CLASSDEF" : ((kind == 20) ? "CLASS" : ((kind == 21) ? "HREF" : ((kind == 22) ? "CLICK" : ((kind == 23) ? "GRAPH" : ((kind == 24) ? "subgraph" : ((kind == 25) ? "end" : ((kind == 26) ? "LINK_TARGET" : ((kind == 27) ? "NODIR" : ((kind == 28) ? "DIR" : ((kind == 29) ? "direction_tb" : ((kind == 30) ? "direction_bt" : ((kind == 31) ? "direction_rl" : ((kind == 32) ? "direction_lr" : ((kind == 33) ? "direction_td" : ((kind == 34) ? "LINK_ID" : ((kind == 35) ? "NUM" : ((kind == 36) ? "BRKT" : ((kind == 37) ? "STYLE_SEPARATOR" : ((kind == 38) ? "COLON" : ((kind == 39) ? "AMP" : ((kind == 40) ? "SEMI" : ((kind == 41) ? "COMMA" : ((kind == 42) ? "MULT" : ((kind == 43) ? "LINK" : ((kind == 44) ? "START_LINK" : ((kind == 45) ? "EDGE_TEXT" : ((kind == 46) ? "(-" : ((kind == 47) ? "-)" : ((kind == 48) ? "TEXT" : ((kind == 49) ? "STADIUMSTART" : ((kind == 50) ? "STADIUMEND" : ((kind == 51) ? "SUBROUTINESTART" : ((kind == 52) ? "SUBROUTINEEND" : ((kind == 53) ? "VERTEX_WITH_PROPS_START" : ((kind == 54) ? "TAGEND" : ((kind == 55) ? "CYLINDERSTART" : ((kind == 56) ? "CYLINDEREND" : ((kind == 57) ? "DOUBLECIRCLESTART" : ((kind == 58) ? "DOUBLECIRCLEEND" : ((kind == 59) ? "TRAPSTART" : ((kind == 60) ? "TRAPEND" : ((kind == 61) ? "INVTRAPSTART" : ((kind == 62) ? "INVTRAPEND" : ((kind == 63) ? "TAGSTART" : ((kind == 64) ? "UP" : ((kind == 65) ? "SEP" : ((kind == 66) ? "DOWN" : ((kind == 67) ? "NODE_STRING" : ((kind == 68) ? "MINUS" : ((kind == 69) ? "UNICODE_TEXT" : ((kind == 70) ? "PIPE" : ((kind == 71) ? "PS" : ((kind == 72) ? "PE" : ((kind == 73) ? "SQS" : ((kind == 74) ? "SQE" : ((kind == 75) ? "DIAMOND_START" : ((kind == 76) ? "DIAMOND_STOP" : ((kind == 77) ? "NEWLINE" : "SPACE"))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))));
	}
}
