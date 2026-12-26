// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MindmapParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<MindmapToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _expected = null;
	String? _message = null;
	int _errorAt = 0;
	PooledList<MindmapParserPending> _nodes = PooledList<MindmapParserPending>();
	PooledInts _path = PooledInts();
	PooledChars _scratch = PooledChars();
	int _baseLevel = 0;

	MindmapParser.ofCharSpanMindmapTokenSpanDiagramParseContext(Uint16List text_a, int text_o, int text_n, List<MindmapToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context) {
		int t13052_o = text_o;
		int t13053_n = text_n;
		this.text_a = text_a;
		this._text_o = t13052_o;
		this._text_n = t13053_n;
		int t13054_o = tokens_o;
		int t13055_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t13054_o;
		this._tokens_n = t13055_n;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	MindmapParser();

	MindmapParser._copy(MindmapParser other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this.tokens_a = other.tokens_a;
		this._tokens_o = other._tokens_o;
		this._tokens_n = other._tokens_n;
		this._guard = other._guard.copy();
		this._cursor = other._cursor.copy();
		this._at = other._at;
		this._expected = other._expected;
		this._message = other._message;
		this._errorAt = other._errorAt;
		this._nodes = other._nodes.copy();
		this._path = other._path.copy();
		this._scratch = other._scratch.copy();
		this._baseLevel = other._baseLevel;
	}

	MindmapParser copy() {
		return MindmapParser._copy(this);
	}

	static MindmapDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<MindmapToken> tokens = PooledList<MindmapToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t13060_p = text.asSpan();
			Uint16List t13057_a = text._items ?? emptyU16;
			int t13058_o = t13060_p ~/ 67108864;
			int t13059_n = t13060_p % 67108864;
			MindmapLexer.lex(t13057_a, t13058_o, t13059_n, tokens);
			int t13064_p = text.asSpan();
			Uint16List t13061_a = text._items ?? emptyU16;
			int t13062_o = t13064_p ~/ 67108864;
			int t13063_n = t13064_p % 67108864;
			int t13068_p = tokens.asSpan();
			List<MindmapToken?> t13065_a = tokens._items ?? (const <MindmapToken?>[]);
			int t13066_o = t13068_p ~/ 67108864;
			int t13067_n = t13068_p % 67108864;
			MindmapParser parser = MindmapParser.ofCharSpanMindmapTokenSpanDiagramParseContext(t13061_a, t13062_o, t13063_n, t13065_a, t13066_o, t13067_n, context);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				MindmapDocument t13070_new = MindmapDocument();
				t13070_new.root = parser.tree();
				return t13070_new;
			} finally {
				parser.dispose();
			}
		} finally {
			text.dispose();
			tokens.dispose();
		}
	}

	void dispose() {
		this._nodes.dispose();
		this._path.dispose();
		this._scratch.dispose();
	}

	MindmapToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	MindmapToken take() {
		MindmapToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		if (this.peek == 4) {
			int t13071_p;
			while (((t13071_p = this.peek) == 4) || (t13071_p == 5)) {
				this.take();
			}
		}
		if (this.peek != 3) {
			return this.fail("'SPACELINE', 'MINDMAP'");
		}
		this.take();
		if (this.peek == 5) {
			this.take();
		}
		do {
			if (!this.parseStatement()) {
				return false;
			}
			int t13072_p;
			if (!((((t13072_p = this.peek) == 5) || (t13072_p == 2)) || (t13072_p == 4))) {
				return this.fail("'SPACELINE', 'NL', 'EOF'");
			}
			this.take();
			int t13073_p;
			while (((t13073_p = this.peek) == 5) || (t13073_p == 2)) {
				this.take();
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		} while (this.peek != 0);
		return true;
	}

	bool parseStatement() {
		int t13074_s = this.peek;
		if (t13074_s == 6) {
			int level = this.take().length;
			int t13075_s;
			return (((t13075_s = this.peek) == 12) || (t13075_s == 9)) ? this.parseNode(level) : (((t13075_s == 7) || (t13075_s == 8)) ? this.decorate() : ((((t13075_s == 5) || (t13075_s == 2)) || (t13075_s == 4)) ? true : this.fail("'SPACELINE', 'NL', 'EOF', 'ICON', 'CLASS', 'NODE_DSTART', 'NODE_ID'")));
		} else if (t13074_s == 4) {
			this.take();
			return true;
		} else if ((t13074_s == 12) || (t13074_s == 9)) {
			return this.parseNode(0);
		} else if ((t13074_s == 7) || (t13074_s == 8)) {
			return this.decorate();
		} else {
			return this.fail("'SPACELIST', 'SPACELINE', 'ICON', 'CLASS', 'NODE_DSTART', 'NODE_ID'");
		}
	}

	bool parseNode(int level) {
		int statement = this._at;
		String? id = null;
		if (this.peek == 12) {
			int t13079_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13076_a = this.text_a;
			int t13077_o = t13079_p ~/ 67108864;
			int t13078_n = t13079_p % 67108864;
			id = this.plain(t13076_a, t13077_o, t13078_n);
			if (this.peek != 9) {
				return this.addNode(statement, level, id!, id!, 0);
			}
		}
		int start = this.take().value;
		if (this.peek != 10) {
			return this.fail("'NODE_DESCR'");
		}
		int t13083_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t13080_a = this.text_a;
		int t13081_o = t13083_p ~/ 67108864;
		int t13082_n = t13083_p % 67108864;
		String label = this.plain(t13080_a, t13081_o, t13082_n);
		if (this.peek != 11) {
			return this.fail("'NODE_DEND'");
		}
		bool close = this.take().value == 1;
		int shape = (start == 7) ? 2 : ((start == 6) ? (close ? 1 : 4) : ((start == 4) ? 3 : ((start == 3) ? 4 : ((start == 2) ? 5 : ((start == 5) ? 6 : 0)))));
		return this.addNode(statement, level, id ?? label, label, shape);
	}

	bool addNode(int statement, int level, String id, String label, int shape) {
		int parent = -1;
		if (this._nodes.count == 0) {
			this._baseLevel = level;
			level = 0;
		} else {
			level -= this._baseLevel;
			while ((this._path.count > 0) && (this._nodes.getItem(this._path.getItem(this._path.count - 1)).Level >= level)) {
				this._path.truncate(this._path.count - 1);
			}
			if (this._path.count == 0) {
				this._errorAt = statement;
				this._message = "There can be only one root. No parent could be found for (\"${label}\")";
				return false;
			}
			parent = this._path.getItem(this._path.count - 1);
			this._nodes.getItem(parent).Children++;
		}
		MindmapParserPending t13084_new = MindmapParserPending();
		t13084_new.Id = id;
		t13084_new.Label = label;
		t13084_new.Shape = shape;
		t13084_new.Level = level;
		t13084_new.Parent = parent;
		this._nodes.add(t13084_new.copy());
		this._path.add(this._nodes.count - 1);
		this._guard.elements(this._nodes.count, this._cursor);
		this._guard.depth(this._path.count, this._cursor);
		return true;
	}

	bool decorate() {
		int statement = this._at;
		MindmapToken token = this.take();
		if (this._nodes.count == 0) {
			this._errorAt = statement;
			this._message = (token.kind == 7) ? "Cannot set properties of undefined (setting 'icon')" : "Cannot set properties of undefined (setting 'class')";
			return false;
		}
		MindmapParserPending node = this._nodes.getItem(this._nodes.count - 1);
		if (token.kind == 7) {
			int t13088_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t13085_a = this.text_a;
			int t13086_o = t13088_p ~/ 67108864;
			int t13087_n = t13088_p % 67108864;
			node.Icon = this.plain(t13085_a, t13086_o, t13087_n);
		} else {
			int t13092_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t13089_a = this.text_a;
			int t13090_o = t13092_p ~/ 67108864;
			int t13091_n = t13092_p % 67108864;
			node.Class = this.plain(t13089_a, t13090_o, t13091_n);
		}
		return true;
	}

	MindmapNode? tree() {
		if (this._nodes.count == 0) {
			return null;
		}
		PooledList<MindmapNode> made = PooledList<MindmapNode>.ofInt(this._nodes.count);
		try {
			for (int i = 0; i < this._nodes.count; i++) {
				MindmapParserPending pending = this._nodes.getItem(i);
				MindmapNode node = MindmapNode(pending.Label, pending.Shape, pending.Id);
				node.level = pending.Level;
				node.icon = pending.Icon;
				node.class_ = pending.Class;
				if (pending.Children > 0) {
					ListMembers.setCapacity<MindmapNode>(node.children, pending.Children);
				}
				if (pending.Parent >= 0) {
					made.getItem(pending.Parent).children.add(node);
				}
				made.add(node);
			}
			return made.getItem(0);
		} finally {
			made.dispose();
		}
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t13097_p = this._scratch.asSpan();
		Uint16List t13094_a = this._scratch._items ?? emptyU16;
		int t13095_o = t13097_p ~/ 67108864;
		int t13096_n = t13097_p % 67108864;
		return String.fromCharCodes(t13094_a, t13095_o, t13095_o + t13096_n);
	}

	bool fail(String expected) {
		if ((this._expected == null) && (this._message == null)) {
			this._errorAt = this._at;
			this._expected = expected;
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		MindmapToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t13098_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t13098_t.$1;
		int column = t13098_t.$2;
		(int, int) t13099_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t13099_t.$1;
		String message = (this._message != null) ? this._message! : ((token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._expected ?? ""}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12]), <String?>["End", "Error", "Eof", "Mindmap", "SpaceLine", "Newline", "SpaceList", "Icon", "Class", "NodeStart", "NodeDescription", "NodeEnd", "NodeId"])}'");
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, (token.kind == 1) ? 1 : token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t13100_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t13100_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
