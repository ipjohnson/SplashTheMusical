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
		int t10587_o = text_o;
		int t10588_n = text_n;
		this.text_a = text_a;
		this._text_o = t10587_o;
		this._text_n = t10588_n;
		int t10589_o = tokens_o;
		int t10590_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t10589_o;
		this._tokens_n = t10590_n;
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
			int t10595_p = text.asSpan();
			Uint16List t10592_a = text._items ?? emptyU16;
			int t10593_o = t10595_p ~/ 67108864;
			int t10594_n = t10595_p % 67108864;
			int lexError = FlowchartLexer.lex(t10592_a, t10593_o, t10594_n, tokens);
			if (lexError >= 0) {
				tokens.add(FlowchartToken.ofFlowchartTokenKindIntInt(1, lexError, 0));
				tokens.add(FlowchartToken.ofFlowchartTokenKindIntInt(0, text.count, 0));
			}
			String t10596_p;
			FlowchartDocument document = FlowchartDocument.ofString((((t10596_p = context.diagramType) == "flowchart-elk") || (t10596_p == "swimlane")) ? context.diagramType : "flowchart-v2");
			int t10600_p = text.asSpan();
			Uint16List t10597_a = text._items ?? emptyU16;
			int t10598_o = t10600_p ~/ 67108864;
			int t10599_n = t10600_p % 67108864;
			int t10604_p = tokens.asSpan();
			List<FlowchartToken?> t10601_a = tokens._items ?? (const <FlowchartToken?>[]);
			int t10602_o = t10604_p ~/ 67108864;
			int t10603_n = t10604_p % 67108864;
			FlowchartParser parser = FlowchartParser.ofCharSpanFlowchartTokenSpanDiagramParseContextFlowchartDocument(t10597_a, t10598_o, t10599_n, t10601_a, t10602_o, t10603_n, context, document);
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
		int t10606_s = math.max(token.length, 0);
		return (this._text_o + token.start) * 67108864 + t10606_s;
	}

	bool parseStart() {
		int t10607_p;
		while (((t10607_p = this.peek) == 78) || (t10607_p == 77)) {
			this._at++;
		}
		if (this.peek != 23) {
			return this.fail("'GRAPH'", null);
		}
		int t10611_p = this.textOf(this.token);
		Uint16List t10608_a = this.text_a;
		int t10609_o = t10611_p ~/ 67108864;
		int t10610_n = t10611_p % 67108864;
		this._document.keyword = String.fromCharCodes(t10608_a, t10609_o, t10609_o + t10610_n);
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
			int t10612_p;
			if (((t10612_p = this.peek) == 40) || (t10612_p == 77)) {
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
			int t10613_s = this.peek;
			if (t10613_s == 0) {
				return (depth == 0) || this.fail("'end'", null);
			} else if (t10613_s == 25) {
				return (depth > 0) || this.fail("a statement", null);
			} else if (t10613_s == 40) {
				this.addMember(";", depth);
				this._at++;
				continue;
			} else if (((t10613_s == 77) || (t10613_s == 78)) || (t10613_s == 2)) {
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
		int t10614_s = this.peek;
		if (t10614_s == 15) {
			return this.parseStyle() && this.separator();
		} else if (t10614_s == 17) {
			return this.parseLinkStyle() && this.separator();
		} else if (t10614_s == 19) {
			return this.parseClassDef() && this.separator();
		} else if (t10614_s == 20) {
			return this.parseClass() && this.separator();
		} else if (t10614_s == 22) {
			return this.parseClick() && this.separator();
		} else if (t10614_s == 24) {
			return this.parseSubgraph(depth);
		} else if (((((t10614_s == 29) || (t10614_s == 30)) || (t10614_s == 31)) || (t10614_s == 32)) || (t10614_s == 33)) {
			if (depth > 0) {
				int t10615_s;
				this._frameDirections.setItem(this._frameDirections.count - 1, ((t10615_s = this.peek) == 29) ? "TB" : ((t10615_s == 30) ? "BT" : ((t10615_s == 31) ? "RL" : ((t10615_s == 32) ? "LR" : "TD"))));
			}
			this._at++;
			return true;
		} else if (t10614_s == 3) {
			this._at++;
			if (this.peek != 4) {
				return this.fail("'acc_title_value'", null);
			}
			int t10619_p = this.textOf(this.token);
			Uint16List t10616_a = this.text_a;
			int t10617_o = t10619_p ~/ 67108864;
			int t10618_n = t10619_p % 67108864;
			int t10623_p = FlowchartParser.trimJs(t10616_a, t10617_o, t10618_n);
			Uint16List t10620_a = t10616_a;
			int t10621_o = t10623_p ~/ 67108864;
			int t10622_n = t10623_p % 67108864;
			this._document.accessibilityTitle = this.makeString(t10620_a, t10621_o, t10622_n);
			this.addMember(this._document.accessibilityTitle!, depth);
			this._at++;
			return true;
		} else if (t10614_s == 5) {
			this._at++;
			if (this.peek != 6) {
				return this.fail("'acc_descr_value'", null);
			}
			int t10627_p = this.textOf(this.token);
			Uint16List t10624_a = this.text_a;
			int t10625_o = t10627_p ~/ 67108864;
			int t10626_n = t10627_p % 67108864;
			int t10631_p = FlowchartParser.trimJs(t10624_a, t10625_o, t10626_n);
			Uint16List t10628_a = t10624_a;
			int t10629_o = t10631_p ~/ 67108864;
			int t10630_n = t10631_p % 67108864;
			this._document.accessibilityDescription = this.makeString(t10628_a, t10629_o, t10630_n);
			this.addMember(this._document.accessibilityDescription!, depth);
			this._at++;
			return true;
		} else if (t10614_s == 7) {
			int t10635_p = this.textOf(this.token);
			Uint16List t10632_a = this.text_a;
			int t10633_o = t10635_p ~/ 67108864;
			int t10634_n = t10635_p % 67108864;
			int t10639_p = FlowchartParser.trimJs(t10632_a, t10633_o, t10634_n);
			Uint16List t10636_a = t10632_a;
			int t10637_o = t10639_p ~/ 67108864;
			int t10638_n = t10639_p % 67108864;
			this._document.accessibilityDescription = this.makeString(t10636_a, t10637_o, t10638_n);
			this.addMember(this._document.accessibilityDescription!, depth);
			this._at++;
			return true;
		} else {
			return this.parseVertexStatement(depth) && this.separator();
		}
	}

	bool separator() {
		int t10640_p;
		if ((((t10640_p = this.peek) == 77) || (t10640_p == 40)) || (t10640_p == 2)) {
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
				(int, int) t10641_t = this.readShapeDataRange();
				shapeData_1 = t10641_t.$1;
				shapeData_2 = t10641_t.$2;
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
		int t10642_s = this.peek;
		if (t10642_s == 73) {
			shape = "square";
			close = 74;
		} else if (t10642_s == 57) {
			shape = "doublecircle";
			close = 58;
		} else if ((t10642_s == 71) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 71)) {
			this._at++;
			shape = "circle";
			close = 72;
		} else if (t10642_s == 71) {
			shape = "round";
			close = 72;
		} else if (t10642_s == 46) {
			shape = "ellipse";
			close = 47;
		} else if (t10642_s == 49) {
			shape = "stadium";
			close = 50;
		} else if (t10642_s == 51) {
			shape = "subroutine";
			close = 52;
		} else if (t10642_s == 55) {
			shape = "cylinder";
			close = 56;
		} else if ((t10642_s == 75) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 75)) {
			this._at++;
			shape = "hexagon";
			close = 76;
		} else if (t10642_s == 75) {
			shape = "diamond";
			close = 76;
		} else if (t10642_s == 54) {
			shape = "odd";
			close = 74;
		} else if (t10642_s == 59) {
			shape = "trapezoid";
			close = 60;
		} else if (t10642_s == 61) {
			shape = "inv_trapezoid";
			close = 62;
		} else if (t10642_s == 53) {
			this._at++;
			if (this.peek != 67) {
				return this.fail("'NODE_STRING'", null);
			}
			int t10646_p = this.textOf(this.token);
			Uint16List t10643_a = this.text_a;
			int t10644_o = t10646_p ~/ 67108864;
			int t10645_n = t10646_p % 67108864;
			String field = String.fromCharCodes(t10643_a, t10644_o, t10644_o + t10645_n);
			this._at++;
			if (this.peek != 38) {
				return this.fail("'COLON'", null);
			}
			this._at++;
			if (this.peek != 67) {
				return this.fail("'NODE_STRING'", null);
			}
			int t10650_p = this.textOf(this.token);
			Uint16List t10647_a = this.text_a;
			int t10648_o = t10650_p ~/ 67108864;
			int t10649_n = t10650_p % 67108864;
			property = (field, String.fromCharCodes(t10647_a, t10648_o, t10648_o + t10649_n));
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
		String t10651_p;
		if (((t10651_p = shape) == "trapezoid") || (t10651_p == "inv_trapezoid")) {
			if (this.peek == ((shape == "trapezoid") ? 62 : 60)) {
				(String, int) t10652_t = (shape == "trapezoid") ? ("lean_right", 62) : ("lean_left", 60);
				shape = t10652_t.$1;
				close = t10652_t.$2;
			}
		}
		if (this.peek != close) {
			return this.fail("'${FlowchartParser.name(close)}'", null);
		}
		this._at++;
		String t10653_p;
		if (((t10653_p = shape) == "circle") || (t10653_p == "hexagon")) {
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
		int t10654_s = this.peek;
		if (t10654_s == 14) {
			type[0] = stringType;
		} else if (t10654_s == 13) {
			type[0] = 2;
		} else if (allowed(t10654_s)) {
			type[0] = 0;
		} else {
			type[0] = 0;
			return this.fail("text", null);
		}
		int t10658_p = this.textOf(this.token);
		Uint16List t10655_a = this.text_a;
		int t10656_o = t10658_p ~/ 67108864;
		int t10657_n = t10658_p % 67108864;
		this._scratch.addRange(t10655_a, t10656_o, t10657_n);
		this._at++;
		while (allowed(this.peek)) {
			int t10662_p = this.textOf(this.token);
			Uint16List t10659_a = this.text_a;
			int t10660_o = t10662_p ~/ 67108864;
			int t10661_n = t10662_p % 67108864;
			this._scratch.addRange(t10659_a, t10660_o, t10661_n);
			this._at++;
		}
		return true;
	}

	bool parseText(List<String?> text, Int32List type) {
		text[0] = "";
		if (!this.readText(FlowchartParser.isTextToken, 1, type)) {
			return false;
		}
		int t10666_p = this._scratch.asSpan();
		Uint16List t10663_a = this._scratch._items ?? emptyU16;
		int t10664_o = t10666_p ~/ 67108864;
		int t10665_n = t10666_p % 67108864;
		text[0] = this.label(t10663_a, t10664_o, t10665_n);
		return true;
	}

	bool parseLink(List<FlowchartParserLinkInfo> link) {
		link[0] = FlowchartParserLinkInfo();
		String? id = null;
		if (this.peek == 34) {
			int t10670_p = this.textOf(this.token);
			Uint16List t10667_a = this.text_a;
			int t10668_o = t10670_p ~/ 67108864;
			int t10669_n = t10670_p % 67108864;
			id = String.fromCharCodes(t10667_a, t10668_o, t10668_o + t10669_n);
			this._at++;
		}
		if (this.peek == 43) {
			int t10674_p = this.textOf(this.token);
			Uint16List t10671_a = this.text_a;
			int t10672_o = t10674_p ~/ 67108864;
			int t10673_n = t10674_p % 67108864;
			FlowchartParserLinkInfo t10675_new = FlowchartParser.destructLink(t10671_a, t10672_o, t10673_n, emptyU16, 0, 0).copy();
			t10675_new.id = id;
			link[0] = t10675_new;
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
				FlowchartParserLinkInfo t10676_new = link[0].copy();
				t10676_new.label = label[0]!;
				t10676_new.labelType = type[0];
				link[0] = t10676_new;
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
		int t10680_p = this._scratch.asSpan();
		Uint16List t10677_a = this._scratch._items ?? emptyU16;
		int t10678_o = t10680_p ~/ 67108864;
		int t10679_n = t10680_p % 67108864;
		String edgeLabel = this.label(t10677_a, t10678_o, t10679_n);
		if (this.peek != 43) {
			return this.fail("'LINK'", null);
		}
		int t10684_p = this.textOf(this.token);
		Uint16List t10681_a = this.text_a;
		int t10682_o = t10684_p ~/ 67108864;
		int t10683_n = t10684_p % 67108864;
		FlowchartParserLinkInfo t10685_new = FlowchartParser.destructLink(t10681_a, t10682_o, t10683_n, start_a, start_o, start_n).copy();
		t10685_new.id = id;
		t10685_new.label = edgeLabel;
		t10685_new.labelType = edgeType[0];
		link[0] = t10685_new;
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
			int t10690_p = styles.asSpan();
			List<String?> t10687_a = styles._items ?? (const <String?>[]);
			int t10688_o = t10690_p ~/ 67108864;
			int t10689_n = t10690_p % 67108864;
			this.addVertexStyles(id[0]!, t10687_a, t10688_o, t10689_n);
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
					int t10695_p = this.textOf(this.token);
					Uint16List t10692_a = this.text_a;
					int t10693_o = t10695_p ~/ 67108864;
					int t10694_n = t10695_p % 67108864;
					positions.add(FlowchartParser.edgeIndex(t10692_a, t10693_o, t10694_n));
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
				int t10699_p = positions.asSpan();
				Int32List t10696_a = positions._items ?? emptyI32;
				int t10697_o = t10699_p ~/ 67108864;
				int t10698_n = t10699_p % 67108864;
				if (!this.updateInterpolate(t10696_a, t10697_o, t10698_n, curve[0]!)) {
					return false;
				}
				if (this.peek != 78) {
					return true;
				}
				this._at++;
			}
			bool t10708_b = this.parseStyles(styles);
			if (t10708_b) {
				int t10703_p = positions.asSpan();
				Int32List t10700_a = positions._items ?? emptyI32;
				int t10701_o = t10703_p ~/ 67108864;
				int t10702_n = t10703_p % 67108864;
				int t10707_p = styles.asSpan();
				List<String?> t10704_a = styles._items ?? (const <String?>[]);
				int t10705_o = t10707_p ~/ 67108864;
				int t10706_n = t10707_p % 67108864;
				t10708_b = this.updateEdgeStyles(t10700_a, t10701_o, t10702_n, t10704_a, t10705_o, t10706_n);
			}
			return t10708_b;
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
			int t10713_p = styles.asSpan();
			List<String?> t10710_a = styles._items ?? (const <String?>[]);
			int t10711_o = t10713_p ~/ 67108864;
			int t10712_n = t10713_p % 67108864;
			this.addClass(ids[0]!, t10710_a, t10711_o, t10712_n);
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
		int t10714_s = this.peek;
		if (t10714_s == 11) {
			int t10718_p = this.textOf(this.token);
			Uint16List t10715_a = this.text_a;
			int t10716_o = t10718_p ~/ 67108864;
			int t10717_n = t10718_p % 67108864;
			String callback = String.fromCharCodes(t10715_a, t10716_o, t10716_o + t10717_n);
			this._at++;
			String? arguments_ = null;
			if (this.peek == 12) {
				int t10722_p = this.textOf(this.token);
				Uint16List t10719_a = this.text_a;
				int t10720_o = t10722_p ~/ 67108864;
				int t10721_n = t10722_p % 67108864;
				arguments_ = String.fromCharCodes(t10719_a, t10720_o, t10720_o + t10721_n);
				this._at++;
			}
			if ((this.peek == 78) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 14)) {
				int t10726_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t10723_a = this.text_a;
				int t10724_o = t10726_p ~/ 67108864;
				int t10725_n = t10726_p % 67108864;
				tooltip = String.fromCharCodes(t10723_a, t10724_o, t10724_o + t10725_n);
				this._at += 2;
			}
			this.setClickEvent(ids_a, ids_o, ids_n, callback, arguments_);
		} else if ((t10714_s == 21) || (t10714_s == 14)) {
			if (this.peek == 21) {
				this._at++;
				if (this.peek != 14) {
					return this.fail("'STR'", null);
				}
			}
			int t10730_p = this.textOf(this.token);
			Uint16List t10727_a = this.text_a;
			int t10728_o = t10730_p ~/ 67108864;
			int t10729_n = t10730_p % 67108864;
			String link = String.fromCharCodes(t10727_a, t10728_o, t10728_o + t10729_n);
			this._at++;
			String? target = null;
			if ((this.peek == 78) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 14)) {
				int t10734_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t10731_a = this.text_a;
				int t10732_o = t10734_p ~/ 67108864;
				int t10733_n = t10734_p % 67108864;
				tooltip = String.fromCharCodes(t10731_a, t10732_o, t10732_o + t10733_n);
				this._at += 2;
			}
			if ((this.peek == 78) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 26)) {
				int t10738_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t10735_a = this.text_a;
				int t10736_o = t10738_p ~/ 67108864;
				int t10737_n = t10738_p % 67108864;
				target = String.fromCharCodes(t10735_a, t10736_o, t10736_o + t10737_n);
				this._at += 2;
			}
			this.setLink(ids_a, ids_o, ids_n, link, target);
		} else {
			List<String?> function_ = List<String?>.filled(1, null);
			if (!this.parseAlphaNum(function_)) {
				return false;
			}
			if ((this.peek == 78) && (this.tokens_a[this._tokens_o + (this._at + 1)]!.kind == 14)) {
				int t10742_p = this.textOf(this.tokens_a[this._tokens_o + (this._at + 1)]!);
				Uint16List t10739_a = this.text_a;
				int t10740_o = t10742_p ~/ 67108864;
				int t10741_n = t10742_p % 67108864;
				tooltip = String.fromCharCodes(t10739_a, t10740_o, t10740_o + t10741_n);
				this._at += 2;
			}
			this.setClickEvent(ids_a, ids_o, ids_n, function_[0]!, null);
		}
		if (tooltip != null) {
			Uint16List t10743_a = ids_a;
			int t10744_o = ids_o;
			int t10745_n = ids_n;
			int t10746_c = 44;
			int t10747_s = 0;
			int t10748_e = CharSpan.splitEnd(t10743_a, t10744_o, t10745_n, t10747_s, t10746_c);
			for (; t10747_s <= t10745_n; t10747_s = t10748_e + 1, t10748_e = CharSpan.splitEnd(t10743_a, t10744_o, t10745_n, t10747_s, t10746_c)) {
				{
					this._tooltips.add((this.internCharSpan(ids_a, ids_o + t10747_s, t10748_e - t10747_s), tooltip!));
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
				int t10752_p = FlowchartParser.trimJs(idText_a, idText_o, idText_n);
				Uint16List t10749_a = idText_a;
				int t10750_o = t10752_p ~/ 67108864;
				int t10751_n = t10752_p % 67108864;
				id = this.makeString(t10749_a, t10750_o, t10751_n);
				this._at++;
				if (!this.readText(FlowchartParser.isTextToken, 1, titleType)) {
					return false;
				}
				int t10756_p = this._scratch.asSpan();
				Uint16List t10753_a = this._scratch._items ?? emptyU16;
				int t10754_o = t10756_p ~/ 67108864;
				int t10755_n = t10756_p % 67108864;
				int t10760_p = FlowchartParser.trimJs(t10753_a, t10754_o, t10755_n);
				Uint16List t10757_a = t10753_a;
				int t10758_o = t10760_p ~/ 67108864;
				int t10759_n = t10760_p % 67108864;
				title = this.makeString(t10757_a, t10758_o, t10759_n);
				if (this.peek != 74) {
					return this.fail("'SQE'", null);
				}
				this._at++;
			} else {
				titleType[0] = idType[0];
				String? t10765_c;
				if (FlowchartParser.containsJsSpace(idText_a, idText_o, idText_n)) {
					t10765_c = null;
				} else {
					int t10764_p = FlowchartParser.trimJs(idText_a, idText_o, idText_n);
					Uint16List t10761_a = idText_a;
					int t10762_o = t10764_p ~/ 67108864;
					int t10763_n = t10764_p % 67108864;
					t10765_c = this.makeString(t10761_a, t10762_o, t10763_n);
				}
				id = t10765_c;
				int t10769_p = FlowchartParser.trimJs(idText_a, idText_o, idText_n);
				Uint16List t10766_a = idText_a;
				int t10767_o = t10769_p ~/ 67108864;
				int t10768_n = t10769_p % 67108864;
				title = this.makeString(t10766_a, t10767_o, t10768_n);
			}
		} else {
			int t10770_p;
			if (!((((t10770_p = this.peek) == 77) || (t10770_p == 40)) || (t10770_p == 2))) {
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
		int t10771_s;
		int startType = ((t10771_s = startText_a[startText_o]) == 60) ? 1 : ((t10771_s == 120) ? 3 : ((t10771_s == 111) ? 2 : 0));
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
		FlowchartParserLinkInfo t10772_new = info.copy();
		t10772_new.type = (startType == 1) ? 4 : ((startType == 3) ? 6 : 5);
		return t10772_new;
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
		int t10773_s = text_a[text_o + (text_n - 1)];
		if (t10773_s == 120) {
			type = 3;
			if (text_a[text_o] == 120) {
				type = 6;
				int t10774_o = line_o + 1;
				int t10775_n = line_n - 1;
				line_a = line_a;
				line_o = t10774_o;
				line_n = t10775_n;
			}
		} else if (t10773_s == 62) {
			type = 1;
			if (text_a[text_o] == 60) {
				type = 4;
				int t10776_o = line_o + 1;
				int t10777_n = line_n - 1;
				line_a = line_a;
				line_o = t10776_o;
				line_n = t10777_n;
			}
		} else if (t10773_s == 111) {
			type = 2;
			if (text_a[text_o] == 111) {
				type = 5;
				int t10778_o = line_o + 1;
				int t10779_n = line_n - 1;
				line_a = line_a;
				line_o = t10778_o;
				line_n = t10779_n;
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
			List<String?> t10780_a = styles_a;
			int t10781_o = styles_o;
			int t10782_n = styles_n;
			for (int t10783_i = 0; t10783_i < t10782_n; t10783_i++) {
				String style = t10780_a[t10781_o + t10783_i]!;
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
			int t10788_p = yaml.asSpan();
			Uint16List t10785_a = yaml._items ?? emptyU16;
			int t10786_o = t10788_p ~/ 67108864;
			int t10787_n = t10788_p % 67108864;
			if (!this.readYaml(t10785_a, t10786_o, t10787_n, value)) {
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
			int t10789_o = piece_o + next;
			int t10790_n = piece_n - next;
			piece_a = piece_a;
			piece_o = t10789_o;
			piece_n = t10790_n;
		}
		this._scratch.addRange(piece_a, piece_o, piece_n);
	}

	bool readYaml(Uint16List yaml_a, int yaml_o, int yaml_n, List<MermaidValue?> value) {
		value[0] = null;
		if (FlowchartParser.isEmptyYaml(yaml_a, yaml_o, yaml_n)) {
			return true;
		}
		List<MermaidDiagnostic> diagnostics = <MermaidDiagnostic>[];
		value[0] = YamlReader.read(yaml_a, yaml_o, yaml_n, diagnostics, this._context.limits, 1, 1, this._guard.checkpoint, null, false);
		if (value[0] == null) {
			String message = (diagnostics.length > 0) ? diagnostics[0].message : "The @{ } block is not valid YAML.";
			return this.fail(null, message);
		}
		return true;
	}

	static bool isEmptyYaml(Uint16List yaml_a, int yaml_o, int yaml_n) {
		Uint16List t10791_a = yaml_a;
		int t10792_o = yaml_o;
		int t10793_n = yaml_n;
		int t10794_c = 10;
		int t10795_s = 0;
		int t10796_e = CharSpan.splitEnd(t10791_a, t10792_o, t10793_n, t10795_s, t10794_c);
		for (; t10795_s <= t10793_n; t10795_s = t10796_e + 1, t10796_e = CharSpan.splitEnd(t10791_a, t10792_o, t10793_n, t10795_s, t10794_c)) {
			{
				int line_p = FlowchartParser.trimJs(yaml_a, yaml_o + t10795_s, t10796_e - t10795_s);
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
		int t10799_p;
		return (((t10799_p = value.kind) == 5) || (t10799_p == 4)) || PreambleParser.isTruthy(value);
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
			String t10812_s;
			node.labelType = (((labelType = data.getItem("labelType")) != null) && (labelType!.kind == 3)) ? (((t10812_s = labelType!.string) == "string") ? 1 : ((t10812_s == "text") ? 0 : 2)) : 2;
		}
		bool t10818_b = (label != null) && (label!.kind == 3);
		if (t10818_b) {
			int t10817_p = FlowchartParser.trimJs(chars(label!.string), 0, label!.string.length);
			Uint16List t10814_a = chars(label!.string);
			int t10815_o = t10817_p ~/ 67108864;
			int t10816_n = t10817_p % 67108864;
			t10818_b = !(t10816_n == 0);
		}
		bool hasLabel = t10818_b;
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
		int t10826_s;
		return ((t10826_s = value.kind) == 2) ? value.number : ((t10826_s == 1) ? ((value.boolean_ ? 1 : 0).toDouble()) : ((t10826_s == 3) ? ((doubleTryParse(StringTrim.trimString(value.string), 167, number)) ? number[0] : double.nan) : double.nan));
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
		int? t10827_p;
		flowEdge.length = ((t10827_p = link.length) != null) ? math.min(t10827_p!, 10) : null;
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
		Int32List t10828_a = positions_a;
		int t10829_o = positions_o;
		int t10830_n = positions_n;
		for (int t10831_i = 0; t10831_i < t10830_n; t10831_i++) {
			int position = t10828_a[t10829_o + t10831_i];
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
		Int32List t10832_a = positions_a;
		int t10833_o = positions_o;
		int t10834_n = positions_n;
		for (int t10835_i = 0; t10835_i < t10834_n; t10835_i++) {
			int position = t10832_a[t10833_o + t10835_i];
			{
				if (position == (-1)) {
					this._document.defaultEdgeStyles = <String>[];
					List<String?> t10836_a = styles_a;
					int t10837_o = styles_o;
					int t10838_n = styles_n;
					for (int t10839_i = 0; t10839_i < t10838_n; t10839_i++) {
						String style = t10836_a[t10837_o + t10839_i]!;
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
				List<String?> t10840_a = styles_a;
				int t10841_o = styles_o;
				int t10842_n = styles_n;
				for (int t10843_i = 0; t10843_i < t10842_n; t10843_i++) {
					String style = t10840_a[t10841_o + t10843_i]!;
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
			Uint16List t10845_a = chars(ids);
			int t10846_o = 0;
			int t10847_n = ids.length;
			int t10848_c = 44;
			int t10849_s = 0;
			int t10850_e = CharSpan.splitEnd(t10845_a, t10846_o, t10847_n, t10849_s, t10848_c);
			for (; t10849_s <= t10847_n; t10849_s = t10850_e + 1, t10850_e = CharSpan.splitEnd(t10845_a, t10846_o, t10847_n, t10849_s, t10848_c)) {
				{
					Uint16List classId_a = chars(ids);
					int classId_o = t10849_s;
					int classId_n = t10850_e - t10849_s;
					FlowchartClass target;
					Int32List index = Int32List(1);
					if (this._classIds.tryGetIndex(classId_a, classId_o, classId_n, index)) {
						target = this._classes.getItem(index[0]);
					} else {
						target = FlowchartClass(this._classIds.getItem(this._classIds.getOrAddCharSpan(classId_a, classId_o, classId_n)));
						this._classes.add(target);
					}
					int t10854_p = pieces.asSpan();
					List<String?> t10851_a = pieces._items ?? (const <String?>[]);
					int t10852_o = t10854_p ~/ 67108864;
					int t10853_n = t10854_p % 67108864;
					List<String?> t10855_a = t10851_a;
					int t10856_o = t10852_o;
					int t10857_n = t10853_n;
					for (int t10858_i = 0; t10858_i < t10857_n; t10858_i++) {
						String style = t10855_a[t10856_o + t10858_i]!;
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
				int t10860_o = rest_o + (found + 2);
				int t10861_n = rest_n - (found + 2);
				rest_a = rest_a;
				rest_o = t10860_o;
				rest_n = t10861_n;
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
					int t10862_p;
					if (((t10862_p = text_a[text_o + at]) == 44) || (t10862_p == 59)) {
						int t10866_p = this._scratch.asSpan();
						Uint16List t10863_a = this._scratch._items ?? emptyU16;
						int t10864_o = t10866_p ~/ 67108864;
						int t10865_n = t10866_p % 67108864;
						pieces.add(this.makeString(t10863_a, t10864_o, t10865_n));
						this._scratch.truncate(0);
					} else {
						this._scratch.add(text_a[text_o + at]);
					}
				}
			}
			int t10870_p = this._scratch.asSpan();
			Uint16List t10867_a = this._scratch._items ?? emptyU16;
			int t10868_o = t10870_p ~/ 67108864;
			int t10869_n = t10870_p % 67108864;
			pieces.add(this.makeString(t10867_a, t10868_o, t10869_n));
		} finally {
			joined.dispose();
			escaped.dispose();
		}
	}

	void setClass(String ids, String className) {
		Uint16List t10871_a = chars(ids);
		int t10872_o = 0;
		int t10873_n = ids.length;
		int t10874_c = 44;
		int t10875_s = 0;
		int t10876_e = CharSpan.splitEnd(t10871_a, t10872_o, t10873_n, t10875_s, t10874_c);
		for (; t10875_s <= t10873_n; t10875_s = t10876_e + 1, t10876_e = CharSpan.splitEnd(t10871_a, t10872_o, t10873_n, t10875_s, t10874_c)) {
			{
				Uint16List id_a = chars(ids);
				int id_o = t10875_s;
				int id_n = t10876_e - t10875_s;
				int t10877_p;
				if ((t10877_p = this.lookup(id_a, id_o, id_n, this._nodeOf)) >= 0) {
					this._nodes.getItem(t10877_p).classes.add(className);
				}
				int t10878_p;
				if ((t10878_p = this.lookup(id_a, id_o, id_n, this._edgeOf)) >= 0) {
					this._edges.getItem(t10878_p).classes.add(className);
				}
				int t10879_p;
				if ((t10879_p = this.lookup(id_a, id_o, id_n, this._subgraphOf)) >= 0) {
					this._subgraphs.getItem(t10879_p).classes.add(className);
				}
			}
		}
	}

	void setClickEvent(Uint16List ids_a, int ids_o, int ids_n, String callback, String? arguments_) {
		Uint16List t10880_a = ids_a;
		int t10881_o = ids_o;
		int t10882_n = ids_n;
		int t10883_c = 44;
		int t10884_s = 0;
		int t10885_e = CharSpan.splitEnd(t10880_a, t10881_o, t10882_n, t10884_s, t10883_c);
		for (; t10884_s <= t10882_n; t10884_s = t10885_e + 1, t10885_e = CharSpan.splitEnd(t10880_a, t10881_o, t10882_n, t10884_s, t10883_c)) {
			{
				int t10886_p;
				if ((t10886_p = this.lookup(ids_a, ids_o + t10884_s, t10885_e - t10884_s, this._nodeOf)) >= 0) {
					this._nodes.getItem(t10886_p).callback = callback;
					this._nodes.getItem(t10886_p).callbackArguments = arguments_;
				}
			}
		}
		this.setClass(String.fromCharCodes(ids_a, ids_o, ids_o + ids_n), "clickable");
	}

	void setLink(Uint16List ids_a, int ids_o, int ids_n, String link, String? target) {
		Uint16List t10887_a = ids_a;
		int t10888_o = ids_o;
		int t10889_n = ids_n;
		int t10890_c = 44;
		int t10891_s = 0;
		int t10892_e = CharSpan.splitEnd(t10887_a, t10888_o, t10889_n, t10891_s, t10890_c);
		for (; t10891_s <= t10889_n; t10891_s = t10892_e + 1, t10892_e = CharSpan.splitEnd(t10887_a, t10888_o, t10889_n, t10891_s, t10890_c)) {
			{
				int t10893_p;
				if ((t10893_p = this.lookup(ids_a, ids_o + t10891_s, t10892_e - t10891_s, this._nodeOf)) >= 0) {
					this._nodes.getItem(t10893_p).link = link;
					this._nodes.getItem(t10893_p).linkTarget = target;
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
			FlowchartSubgraph t10894_new = FlowchartSubgraph(id!, title);
			t10894_new.labelType = titleType;
			t10894_new.direction = direction;
			subgraph = t10894_new;
		}
		int target = (existing >= 0) ? existing : this._subgraphs.count;
		this._stamp++;
		int t10898_p = this._members.asSpan();
		List<String?> t10895_a = this._members._items ?? (const <String?>[]);
		int t10896_o = t10898_p ~/ 67108864;
		int t10897_n = t10898_p % 67108864;
		List<String?> members_a = t10895_a;
		int members_o = t10896_o + frame;
		int members_n = t10897_n - frame;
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
		List<String> t10899_l = subgraph.nodes;
		int t10900_n = t10899_l.length;
		for (int t10901_i = 0; t10901_i < t10900_n; t10901_i++) {
			String member = t10899_l[t10901_i];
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
		int t10905_p = this._tooltips.asSpan();
		List<(String, String)?> t10902_a = this._tooltips._items ?? (List<(String, String)?>.empty());
		int t10903_o = t10905_p ~/ 67108864;
		int t10904_n = t10905_p % 67108864;
		List<(String, String)?> t10906_a = t10902_a;
		int t10907_o = t10903_o;
		int t10908_n = t10904_n;
		for (int t10909_i = 0; t10909_i < t10908_n; t10909_i++) {
			(String, String) entry = t10906_a[t10907_o + t10909_i]!;
			{
				String id = entry.$1;
				String tooltip = entry.$2;
				int t10910_p;
				if ((t10910_p = this.lookup(chars(id), 0, id.length, this._nodeOf)) >= 0) {
					this._nodes.getItem(t10910_p).tooltip = tooltip;
				}
			}
		}
		int t10914_p = this._nodes.asSpan();
		List<FlowchartNode?> t10911_a = this._nodes._items ?? (const <FlowchartNode?>[]);
		int t10912_o = t10914_p ~/ 67108864;
		int t10913_n = t10914_p % 67108864;
		List<FlowchartNode?> t10915_a = t10911_a;
		int t10916_o = t10912_o;
		int t10917_n = t10913_n;
		for (int t10918_i = 0; t10918_i < t10917_n; t10918_i++) {
			FlowchartNode node = t10915_a[t10916_o + t10918_i]!;
			{
				if ((((node.shape == "ellipse") && (node.icon == null)) && (node.image == null)) && (this.lookup(chars(node.id), 0, node.id.length, this._subgraphOf) < 0)) {
					return this.fail(null, "No such shape: ellipse. Please check your syntax.");
				}
			}
		}
		List<FlowchartNode> t10919_l = this._document.nodes;
		int t10923_p = this._nodes.asSpan();
		List<FlowchartNode?> t10920_a = this._nodes._items ?? (const <FlowchartNode?>[]);
		int t10921_o = t10923_p ~/ 67108864;
		int t10922_n = t10923_p % 67108864;
		for (int t10924_i = 0; t10924_i < t10922_n; t10924_i++) {
			t10919_l.add(t10920_a[t10921_o + t10924_i]!);
		}
		List<FlowchartEdge> t10925_l = this._document.edges;
		int t10929_p = this._edges.asSpan();
		List<FlowchartEdge?> t10926_a = this._edges._items ?? (const <FlowchartEdge?>[]);
		int t10927_o = t10929_p ~/ 67108864;
		int t10928_n = t10929_p % 67108864;
		for (int t10930_i = 0; t10930_i < t10928_n; t10930_i++) {
			t10925_l.add(t10926_a[t10927_o + t10930_i]!);
		}
		List<FlowchartSubgraph> t10931_l = this._document.subgraphs;
		int t10935_p = this._subgraphs.asSpan();
		List<FlowchartSubgraph?> t10932_a = this._subgraphs._items ?? (const <FlowchartSubgraph?>[]);
		int t10933_o = t10935_p ~/ 67108864;
		int t10934_n = t10935_p % 67108864;
		for (int t10936_i = 0; t10936_i < t10934_n; t10936_i++) {
			t10931_l.add(t10932_a[t10933_o + t10936_i]!);
		}
		List<FlowchartClass> t10937_l = this._document.classes;
		int t10941_p = this._classes.asSpan();
		List<FlowchartClass?> t10938_a = this._classes._items ?? (const <FlowchartClass?>[]);
		int t10939_o = t10941_p ~/ 67108864;
		int t10940_n = t10941_p % 67108864;
		for (int t10942_i = 0; t10942_i < t10940_n; t10942_i++) {
			t10937_l.add(t10938_a[t10939_o + t10942_i]!);
		}
		return true;
	}

	String label(Uint16List text_a, int text_o, int text_n) {
		int t10946_p = FlowchartParser.trimJs(text_a, text_o, text_n);
		Uint16List t10943_a = text_a;
		int t10944_o = t10946_p ~/ 67108864;
		int t10945_n = t10946_p % 67108864;
		text_a = t10943_a;
		text_o = t10944_o;
		text_n = t10945_n;
		if (((text_n >= 2) && (text_a[text_o] == 34)) && (text_a[text_o + (text_n - 1)] == 34)) {
			int t10947_o = text_o + 1;
			int t10948_n = (text_n - 1) - 1;
			text_a = text_a;
			text_o = t10947_o;
			text_n = t10948_n;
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
			int t10953_p = restored.asSpan();
			Uint16List t10950_a = restored._items ?? emptyU16;
			int t10951_o = t10953_p ~/ 67108864;
			int t10952_n = t10953_p % 67108864;
			return String.fromCharCodes(t10950_a, t10951_o, t10951_o + t10952_n);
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
		int t10957_p = FlowchartParser.trimJs(text_a, text_o, text_n);
		Uint16List t10954_a = text_a;
		int t10955_o = t10957_p ~/ 67108864;
		int t10956_n = t10957_p % 67108864;
		return t10956_n == 0;
	}

	static bool containsJsSpace(Uint16List text_a, int text_o, int text_n) {
		Uint16List t10958_a = text_a;
		int t10959_o = text_o;
		int t10960_n = text_n;
		for (int t10961_i = 0; t10961_i < t10960_n; t10961_i++) {
			int c = t10958_a[t10959_o + t10961_i];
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
		(int, int) t10962_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t10962_t.$1;
		int column = t10962_t.$2;
		(int, int) t10963_t = TextPosition.of(source_a, source_o, source_n, bodyStart);
		int bodyLine = t10963_t.$1;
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
		int t10964_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t10964_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}

	static String name(int kind) {
		return (kind == 0) ? "EOF" : ((kind == 2) ? "EOF" : ((kind == 3) ? "acc_title" : ((kind == 4) ? "acc_title_value" : ((kind == 5) ? "acc_descr" : ((kind == 6) ? "acc_descr_value" : ((kind == 7) ? "acc_descr_multiline_value" : ((((kind == 8) || (kind == 9)) || (kind == 10)) ? "SHAPE_DATA" : ((kind == 11) ? "CALLBACKNAME" : ((kind == 12) ? "CALLBACKARGS" : ((kind == 13) ? "MD_STR" : ((kind == 14) ? "STR" : ((kind == 15) ? "STYLE" : ((kind == 16) ? "DEFAULT" : ((kind == 17) ? "LINKSTYLE" : ((kind == 18) ? "INTERPOLATE" : ((kind == 19) ? "CLASSDEF" : ((kind == 20) ? "CLASS" : ((kind == 21) ? "HREF" : ((kind == 22) ? "CLICK" : ((kind == 23) ? "GRAPH" : ((kind == 24) ? "subgraph" : ((kind == 25) ? "end" : ((kind == 26) ? "LINK_TARGET" : ((kind == 27) ? "NODIR" : ((kind == 28) ? "DIR" : ((kind == 29) ? "direction_tb" : ((kind == 30) ? "direction_bt" : ((kind == 31) ? "direction_rl" : ((kind == 32) ? "direction_lr" : ((kind == 33) ? "direction_td" : ((kind == 34) ? "LINK_ID" : ((kind == 35) ? "NUM" : ((kind == 36) ? "BRKT" : ((kind == 37) ? "STYLE_SEPARATOR" : ((kind == 38) ? "COLON" : ((kind == 39) ? "AMP" : ((kind == 40) ? "SEMI" : ((kind == 41) ? "COMMA" : ((kind == 42) ? "MULT" : ((kind == 43) ? "LINK" : ((kind == 44) ? "START_LINK" : ((kind == 45) ? "EDGE_TEXT" : ((kind == 46) ? "(-" : ((kind == 47) ? "-)" : ((kind == 48) ? "TEXT" : ((kind == 49) ? "STADIUMSTART" : ((kind == 50) ? "STADIUMEND" : ((kind == 51) ? "SUBROUTINESTART" : ((kind == 52) ? "SUBROUTINEEND" : ((kind == 53) ? "VERTEX_WITH_PROPS_START" : ((kind == 54) ? "TAGEND" : ((kind == 55) ? "CYLINDERSTART" : ((kind == 56) ? "CYLINDEREND" : ((kind == 57) ? "DOUBLECIRCLESTART" : ((kind == 58) ? "DOUBLECIRCLEEND" : ((kind == 59) ? "TRAPSTART" : ((kind == 60) ? "TRAPEND" : ((kind == 61) ? "INVTRAPSTART" : ((kind == 62) ? "INVTRAPEND" : ((kind == 63) ? "TAGSTART" : ((kind == 64) ? "UP" : ((kind == 65) ? "SEP" : ((kind == 66) ? "DOWN" : ((kind == 67) ? "NODE_STRING" : ((kind == 68) ? "MINUS" : ((kind == 69) ? "UNICODE_TEXT" : ((kind == 70) ? "PIPE" : ((kind == 71) ? "PS" : ((kind == 72) ? "PE" : ((kind == 73) ? "SQS" : ((kind == 74) ? "SQE" : ((kind == 75) ? "DIAMOND_START" : ((kind == 76) ? "DIAMOND_STOP" : ((kind == 77) ? "NEWLINE" : "SPACE"))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))));
	}
}
