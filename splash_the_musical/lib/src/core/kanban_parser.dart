// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class KanbanParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<KanbanToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late DiagramParseContext _context;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _expected = null;
	int _errorAt = 0;
	String? _dbError = null;
	PooledStringTable _strings = PooledStringTable();
	PooledList<KanbanNode> _nodes = PooledList<KanbanNode>();
	PooledChars _scratch = PooledChars();

	KanbanParser.ofCharSpanKanbanTokenSpanDiagramParseContext(Uint16List text_a, int text_o, int text_n, List<KanbanToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context) {
		int t12988_o = text_o;
		int t12989_n = text_n;
		this.text_a = text_a;
		this._text_o = t12988_o;
		this._text_n = t12989_n;
		int t12990_o = tokens_o;
		int t12991_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t12990_o;
		this._tokens_n = t12991_n;
		this._context = context;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	KanbanParser();

	KanbanParser._copy(KanbanParser other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this.tokens_a = other.tokens_a;
		this._tokens_o = other._tokens_o;
		this._tokens_n = other._tokens_n;
		this._context = other._context;
		this._guard = other._guard.copy();
		this._cursor = other._cursor.copy();
		this._at = other._at;
		this._expected = other._expected;
		this._errorAt = other._errorAt;
		this._dbError = other._dbError;
		this._strings = other._strings.copy();
		this._nodes = other._nodes.copy();
		this._scratch = other._scratch.copy();
	}

	KanbanParser copy() {
		return KanbanParser._copy(this);
	}

	static KanbanDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<KanbanToken> tokens = PooledList<KanbanToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t12996_p = text.asSpan();
			Uint16List t12993_a = text._items ?? emptyU16;
			int t12994_o = t12996_p ~/ 67108864;
			int t12995_n = t12996_p % 67108864;
			KanbanLexer.lex(t12993_a, t12994_o, t12995_n, tokens);
			int t13000_p = text.asSpan();
			Uint16List t12997_a = text._items ?? emptyU16;
			int t12998_o = t13000_p ~/ 67108864;
			int t12999_n = t13000_p % 67108864;
			int t13004_p = tokens.asSpan();
			List<KanbanToken?> t13001_a = tokens._items ?? (const <KanbanToken?>[]);
			int t13002_o = t13004_p ~/ 67108864;
			int t13003_n = t13004_p % 67108864;
			KanbanParser parser = KanbanParser.ofCharSpanKanbanTokenSpanDiagramParseContext(t12997_a, t12998_o, t12999_n, t13001_a, t13002_o, t13003_n, context);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				KanbanDocument document = KanbanDocument();
				List<KanbanNode> t13006_l = document.nodes;
				int t13010_p = parser._nodes.asSpan();
				List<KanbanNode?> t13007_a = parser._nodes._items ?? (const <KanbanNode?>[]);
				int t13008_o = t13010_p ~/ 67108864;
				int t13009_n = t13010_p % 67108864;
				for (int t13011_i = 0; t13011_i < t13009_n; t13011_i++) {
					t13006_l.add(t13007_a[t13008_o + t13011_i]!);
				}
				return document;
			} finally {
				parser.dispose();
			}
		} finally {
			text.dispose();
			tokens.dispose();
		}
	}

	void dispose() {
		this._strings.dispose();
		this._nodes.dispose();
		this._scratch.dispose();
	}

	KanbanToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	KanbanToken take() {
		KanbanToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		if (this.peek != 5) {
			return this.fail("'KANBAN'");
		}
		this.take();
		if (this.peek == 4) {
			this.take();
		}
		do {
			if (!this.parseStatement()) {
				return false;
			}
			int t13012_p;
			if (!((((t13012_p = this.peek) == 3) || (t13012_p == 4)) || (t13012_p == 2))) {
				return this.fail("'SPACELINE', 'NL', 'EOF'");
			}
			this.take();
			int t13013_p;
			while (((t13013_p = this.peek) == 4) || (t13013_p == 2)) {
				this.take();
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		} while (this.peek != 0);
		return true;
	}

	bool parseStatement() {
		int t13014_s = this.peek;
		if (t13014_s == 3) {
			this.take();
			return true;
		} else if (t13014_s == 6) {
			int level = this.take().length;
			int t13015_s;
			return (((t13015_s = this.peek) == 7) || (t13015_s == 8)) ? this.decorate() : (((t13015_s == 9) || (t13015_s == 12)) ? this.parseNode(level) : ((((t13015_s == 3) || (t13015_s == 4)) || (t13015_s == 2)) ? true : this.fail("'SPACELINE', 'NL', 'EOF', 'ICON', 'CLASS', 'NODE_DSTART', 'NODE_ID'")));
		} else if ((t13014_s == 7) || (t13014_s == 8)) {
			return this.decorate();
		} else if ((t13014_s == 9) || (t13014_s == 12)) {
			return this.parseNode(0);
		} else {
			return this.fail("'SPACELINE', 'SPACELIST', 'ICON', 'CLASS', 'NODE_DSTART', 'NODE_ID'");
		}
	}

	bool decorate() {
		KanbanToken token = this.take();
		bool icon = token.kind == 7;
		if (this._nodes.count == 0) {
			return this.failDb(token, icon ? "Cannot set properties of undefined (setting 'icon')" : "Cannot set properties of undefined (setting 'cssClasses')");
		}
		int t13019_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List t13016_a = this.text_a;
		int t13017_o = t13019_p ~/ 67108864;
		int t13018_n = t13019_p % 67108864;
		String text = KanbanParser.plain(t13016_a, t13017_o, t13018_n);
		if (icon) {
			this._nodes.getItem(this._nodes.count - 1).icon = text;
		} else {
			this._nodes.getItem(this._nodes.count - 1).cssClasses = text;
		}
		return true;
	}

	bool parseNode(int level) {
		KanbanToken first = this.current;
		String? id = null;
		String? description = null;
		int shape = 0;
		if (this.peek == 12) {
			int t13023_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13020_a = this.text_a;
			int t13021_o = t13023_p ~/ 67108864;
			int t13022_n = t13023_p % 67108864;
			id = this.id(t13020_a, t13021_o, t13022_n);
		}
		if (this.peek == 9) {
			KanbanToken start = this.take();
			if (this.peek != 10) {
				return this.fail("'NODE_DESCR'");
			}
			int t13027_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13024_a = this.text_a;
			int t13025_o = t13027_p ~/ 67108864;
			int t13026_n = t13027_p % 67108864;
			description = KanbanParser.plain(t13024_a, t13025_o, t13026_n);
			if (this.peek != 11) {
				return this.fail("'NODE_DEND'");
			}
			int t13031_p = start.text(this.text_a, this._text_o, this._text_n);
			Uint16List t13028_a = this.text_a;
			int t13029_o = t13031_p ~/ 67108864;
			int t13030_n = t13031_p % 67108864;
			int t13035_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t13032_a = this.text_a;
			int t13033_o = t13035_p ~/ 67108864;
			int t13034_n = t13035_p % 67108864;
			shape = KanbanParser.shapeOf(t13028_a, t13029_o, t13030_n, t13032_a, t13033_o, t13034_n);
		}
		List<KanbanMetadata?> metadata = List<KanbanMetadata?>.filled(1, null);
		metadata[0] = null;
		if (this.peek == 13) {
			int dataStart = this._at;
			int t13036_p;
			while ((((t13036_p = this.peek) == 13) || (t13036_p == 14)) || (t13036_p == 15)) {
				this.take();
			}
			if (!this.readMetadata(dataStart, this._at, first, metadata)) {
				return false;
			}
		}
		if ((this._nodes.count > 0) && (this._nodes.getItem(this._nodes.count - 1).indent < this._nodes.getItem(0).indent)) {
			return this.failDb(first, "Items without section detected, found section (\"${KanbanData.addedLabel(this._nodes.getItem(this._nodes.count - 1))}\")");
		}
		KanbanNode t13037_new = KanbanNode(level, id, description);
		t13037_new.shape = shape;
		t13037_new.metadata = metadata[0];
		this._nodes.add(t13037_new);
		this._guard.elements(this._nodes.count, this._cursor);
		return true;
	}

	static int shapeOf(Uint16List start_a, int start_o, int start_n, Uint16List end_a, int end_o, int end_n) {
		return CharSpan.isText(start_a, start_o, start_n, "[") ? 2 : (CharSpan.isText(start_a, start_o, start_n, "(") ? (CharSpan.isText(end_a, end_o, end_n, ")") ? 1 : 4) : (CharSpan.isText(start_a, start_o, start_n, "((") ? 3 : (CharSpan.isText(start_a, start_o, start_n, ")") ? 4 : (CharSpan.isText(start_a, start_o, start_n, "))") ? 5 : (CharSpan.isText(start_a, start_o, start_n, "{{") ? 6 : 0)))));
	}

	bool readMetadata(int start, int end, KanbanToken node, List<KanbanMetadata?> metadata) {
		metadata[0] = null;
		this._scratch.truncate(0);
		bool multiline = false;
		for (int i = start; i < end; i++) {
			KanbanToken token = this.tokens_a[this._tokens_o + i]!;
			int piece_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List piece_a = this.text_a;
			int piece_o = piece_p ~/ 67108864;
			int piece_n = piece_p % 67108864;
			if (token.kind == 15) {
				this.appendWithBreaks(piece_a, piece_o, piece_n);
			} else if (token.kind == 14) {
				multiline |= CharSpan.containsCharSpanChar(piece_a, piece_o, piece_n, 10);
				this._scratch.addRange(piece_a, piece_o, piece_n);
			}
		}
		int data_p = this._scratch.asSpan();
		Uint16List data_a = this._scratch._items ?? emptyU16;
		int data_o = data_p ~/ 67108864;
		int data_n = data_p % 67108864;
		PooledChars yaml = PooledChars.ofInt(data_n + 4);
		MermaidValue? value;
		try {
			if (multiline) {
				yaml.addRange(data_a, data_o, data_n);
				yaml.add(10);
			} else {
				yaml.addRange(chars("{\n"), 0, 2);
				yaml.addRange(data_a, data_o, data_n);
				yaml.addRange(chars("\n}"), 0, 2);
			}
			bool t13043_b = multiline;
			if (t13043_b) {
				int t13042_p = yaml.asSpan();
				Uint16List t13039_a = yaml._items ?? emptyU16;
				int t13040_o = t13042_p ~/ 67108864;
				int t13041_n = t13042_p % 67108864;
				t13043_b = KanbanParser.isEmptyYaml(t13039_a, t13040_o, t13041_n);
			}
			if (t13043_b) {
				return this.failDb(node, "Cannot read properties of undefined (reading 'shape')");
			}
			List<MermaidDiagnostic> diagnostics = <MermaidDiagnostic>[];
			int t13047_p = yaml.asSpan();
			Uint16List t13044_a = yaml._items ?? emptyU16;
			int t13045_o = t13047_p ~/ 67108864;
			int t13046_n = t13047_p % 67108864;
			value = YamlReader.read(t13044_a, t13045_o, t13046_n, diagnostics, this._context.limits, 1, 1, this._guard.checkpoint, null, false);
			if (value == null) {
				return this.failDb(node, (diagnostics.length > 0) ? diagnostics[0].message : "The @{ } block is not valid YAML.");
			}
		} finally {
			yaml.dispose();
		}
		if (value!.kind == 0) {
			return this.failDb(node, "Cannot read properties of null (reading 'shape')");
		}
		if (value!.kind != 5) {
			metadata[0] = KanbanMetadata();
			return true;
		}
		MermaidValue? shape = null;
		if (((shape = value!.getItem("shape")) != null) && PreambleParser.isTruthy(shape!)) {
			if (shape!.kind != 3) {
				return this.failDb(node, "doc.shape.toLowerCase is not a function");
			}
			String name = shape!.string;
			if ((!(name == InvariantCase.toLowerInvariantString(name))) || name.contains(String.fromCharCode(95))) {
				return this.failDb(node, "No such shape: ${name}. Shape names should be lowercase.");
			}
		}
		KanbanMetadata t13049_new = KanbanMetadata();
		t13049_new.label = KanbanParser.key(value!, "label");
		t13049_new.icon = KanbanParser.key(value!, "icon");
		t13049_new.assigned = KanbanParser.key(value!, "assigned");
		t13049_new.ticket = KanbanParser.key(value!, "ticket");
		t13049_new.priority = KanbanParser.key(value!, "priority");
		metadata[0] = t13049_new;
		return true;
	}

	static String? key(MermaidValue data, String key) {
		MermaidValue? value = null;
		if (((value = data.getItem(key)) == null) || (!PreambleParser.isTruthy(value!))) {
			return null;
		}
		String text = PreambleParser.toJsString(value!);
		return FlowchartText.hasPlaceholder(chars(text), 0, text.length) ? KanbanParser.restored(chars(text), 0, text.length) : text;
	}

	static bool isEmptyYaml(Uint16List yaml_a, int yaml_o, int yaml_n) {
		Uint16List t13051_a = yaml_a;
		int t13052_o = yaml_o;
		int t13053_n = yaml_n;
		int t13054_c = 10;
		int t13055_s = 0;
		int t13056_e = CharSpan.splitEnd(t13051_a, t13052_o, t13053_n, t13055_s, t13054_c);
		for (; t13055_s <= t13053_n; t13055_s = t13056_e + 1, t13056_e = CharSpan.splitEnd(t13051_a, t13052_o, t13053_n, t13055_s, t13054_c)) {
			{
				Uint16List line_a = yaml_a;
				int line_o = yaml_o + t13055_s;
				int line_n = t13056_e - t13055_s;
				int start = 0;
				while ((start < line_n) && PreambleParser.isSpace(line_a[line_o + start])) {
					start++;
				}
				if ((start < line_n) && (line_a[line_o + start] != 35)) {
					return false;
				}
			}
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
			int t13057_o = piece_o + next;
			int t13058_n = piece_n - next;
			piece_a = piece_a;
			piece_o = t13057_o;
			piece_n = t13058_n;
		}
		this._scratch.addRange(piece_a, piece_o, piece_n);
	}

	String id(Uint16List text_a, int text_o, int text_n) {
		return FlowchartText.hasPlaceholder(text_a, text_o, text_n) ? this._strings.getItem(this._strings.getOrAddString(KanbanParser.restored(text_a, text_o, text_n))) : this._strings.getItem(this._strings.getOrAddCharSpan(text_a, text_o, text_n));
	}

	static String plain(Uint16List text_a, int text_o, int text_n) {
		return FlowchartText.hasPlaceholder(text_a, text_o, text_n) ? KanbanParser.restored(text_a, text_o, text_n) : (String.fromCharCodes(text_a, text_o, text_o + text_n));
	}

	static String restored(Uint16List text_a, int text_o, int text_n) {
		PooledChars restored = PooledChars.ofInt(text_n);
		try {
			FlowchartText.restore(text_a, text_o, text_n, restored);
			int t13063_p = restored.asSpan();
			Uint16List t13060_a = restored._items ?? emptyU16;
			int t13061_o = t13063_p ~/ 67108864;
			int t13062_n = t13063_p % 67108864;
			return String.fromCharCodes(t13060_a, t13061_o, t13061_o + t13062_n);
		} finally {
			restored.dispose();
		}
	}

	bool fail(String expected) {
		if ((this._expected == null) && (this._dbError == null)) {
			this._errorAt = this._at;
			this._expected = expected;
		}
		return false;
	}

	bool failDb(KanbanToken at, String message) {
		if ((this._expected == null) && (this._dbError == null)) {
			this._errorAt = this._at;
			for (int i = 0; i < this._tokens_n; i++) {
				if (this.tokens_a[this._tokens_o + i]! == at) {
					this._errorAt = i;
					break;
				}
			}
			this._dbError = message;
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		KanbanToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t13064_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t13064_t.$1;
		int column = t13064_t.$2;
		(int, int) t13065_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t13065_t.$1;
		String message = this._dbError ?? ((token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._expected ?? ""}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15]), <String?>["End", "Error", "Eof", "SpaceLine", "Newline", "Kanban", "SpaceList", "Icon", "Class", "NodeStart", "NodeDescription", "NodeEnd", "NodeId", "ShapeDataStart", "ShapeData", "ShapeDataString"])}'");
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t13066_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t13066_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
