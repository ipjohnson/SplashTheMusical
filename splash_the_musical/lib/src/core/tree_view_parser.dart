// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreeViewParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<TreeViewToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late TreeViewDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _error = null;
	int _errorAt = 0;
	int _nodeCount = 0;
	PooledList<TreeViewParserOpenNode> _open = PooledList<TreeViewParserOpenNode>();
	PooledChars _value = PooledChars();
	PooledChars _restored = PooledChars();

	TreeViewParser.ofCharSpanTreeViewTokenSpanDiagramParseContextTreeViewDocument(Uint16List text_a, int text_o, int text_n, List<TreeViewToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, TreeViewDocument document) {
		int t16069_o = text_o;
		int t16070_n = text_n;
		this.text_a = text_a;
		this._text_o = t16069_o;
		this._text_n = t16070_n;
		int t16071_o = tokens_o;
		int t16072_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t16071_o;
		this._tokens_n = t16072_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanResourceLimits(text_a, text_o, text_n, context.limits);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	TreeViewParser();

	TreeViewParser._copy(TreeViewParser other) {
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
		this._error = other._error;
		this._errorAt = other._errorAt;
		this._nodeCount = other._nodeCount;
		this._open = other._open.copy();
		this._value = other._value.copy();
		this._restored = other._restored.copy();
	}

	TreeViewParser copy() {
		return TreeViewParser._copy(this);
	}

	static TreeViewDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars prepared = PooledChars.ofInt(body_n + 16);
		PooledChars converted = PooledChars.ofInt(0);
		PooledInts lines = PooledInts.ofInt(0);
		PooledList<TreeViewToken> tokens = PooledList<TreeViewToken>.ofInt(32);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, prepared, false, false);
			int text_p = prepared.asSpan();
			Uint16List text_a = prepared._items ?? emptyU16;
			int text_o = text_p ~/ 67108864;
			int text_n = text_p % 67108864;
			List<String?> boxError = List<String?>.filled(1, null);
			if (TreeViewBoxDrawing.convert(text_a, text_o, text_n, converted, lines, boxError)) {
				if (boxError[0] != null) {
					(int, int) t16074_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
					int bodyLine = t16074_t.$1;
					int bodyColumn = t16074_t.$2;
					context.addErrorStringIntInt(boxError[0]!, bodyLine, bodyColumn);
					return null;
				}
				int t16078_p = converted.asSpan();
				Uint16List t16075_a = converted._items ?? emptyU16;
				int t16076_o = t16078_p ~/ 67108864;
				int t16077_n = t16078_p % 67108864;
				text_a = t16075_a;
				text_o = t16076_o;
				text_n = t16077_n;
			}
			String? lexerError = TreeViewLexer.lex(text_a, text_o, text_n, tokens);
			TreeViewDocument document = TreeViewDocument();
			int t16082_p = tokens.asSpan();
			List<TreeViewToken?> t16079_a = tokens._items ?? (const <TreeViewToken?>[]);
			int t16080_o = t16082_p ~/ 67108864;
			int t16081_n = t16082_p % 67108864;
			TreeViewParser parser = TreeViewParser.ofCharSpanTreeViewTokenSpanDiagramParseContextTreeViewDocument(text_a, text_o, text_n, t16079_a, t16080_o, t16081_n, context, document);
			try {
				if ((!parser.parseTreeView()) || (lexerError != null)) {
					int t16087_p = lines.asSpan();
					Int32List t16084_a = lines._items ?? emptyI32;
					int t16085_o = t16087_p ~/ 67108864;
					int t16086_n = t16087_p % 67108864;
					parser.report(source_a, source_o, source_n, context, lexerError, t16084_a, t16085_o, t16086_n);
					return null;
				}
				return document;
			} finally {
				parser.dispose();
			}
		} finally {
			prepared.dispose();
			converted.dispose();
			lines.dispose();
			tokens.dispose();
		}
	}

	void dispose() {
		this._open.dispose();
		this._value.dispose();
		this._restored.dispose();
	}

	TreeViewToken get current {
		return this.tokens_a[this._tokens_o + this._at]!;
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	TreeViewToken take() {
		TreeViewToken token = this.tokens_a[this._tokens_o + this._at]!;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseTreeView() {
		if (this.peek != 0) {
			return this.fail("Expecting token of type 'treeView-beta' but found");
		}
		this.take();
		int t16088_p;
		while ((((t16088_p = this.peek) == 1) || (t16088_p == 2)) || (t16088_p == 3)) {
			this.parseTitleOrAccessibility();
		}
		while (true) {
			int t16089_s = this.peek;
			if (((t16089_s == 7) || (t16089_s == 8)) || (t16089_s == 9)) {
				if (!this.parseNode()) {
					return false;
				}
			} else if (t16089_s == 10) {
				return true;
			} else {
				return this.fail("Expecting end of file but found");
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
	}

	void parseTitleOrAccessibility() {
		TreeViewToken token = this.take();
		Uint16List text_a = this.text_a;
		int text_o = this._text_o + token.start;
		int text_n = token.length;
		this._value.truncate(0);
		int t16090_s = token.kind;
		if (t16090_s == 1) {
			CommonTerminals.accDescrValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityDescription = this.store();
		} else if (t16090_s == 2) {
			CommonTerminals.accTitleValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityTitle = this.store();
		} else {
			CommonTerminals.titleValue(text_a, text_o, text_n, this._value);
			this._document.diagramTitle = this.store();
		}
	}

	bool parseNode() {
		int level = (this.peek == 7) ? this.take().length : 0;
		int t16091_p;
		if (!(((t16091_p = this.peek) == 8) || (t16091_p == 9))) {
			return this.fail("Expecting: one of these possible Token sequences:\n  1. [QUOTED_NAME]\n  2. [BARE_NAME]\nbut found");
		}
		TreeViewToken nameToken = this.take();
		TreeViewToken? classToken = null;
		TreeViewToken? iconToken = null;
		TreeViewToken? descToken = null;
		while (true) {
			int t16092_s = this.peek;
			if (t16092_s == 4) {
				classToken = this.take();
				continue;
			} else if (t16092_s == 5) {
				iconToken = this.take();
				continue;
			} else if (t16092_s == 6) {
				descToken = this.take();
				continue;
			}
			break;
		}
		Uint16List name_a = this.text_a;
		int name_o = this._text_o + nameToken.start;
		int name_n = nameToken.length;
		Uint16List t16096_a;
		int t16097_o;
		int t16098_n;
		if (nameToken.kind == 8) {
			t16096_a = name_a;
			t16097_o = name_o + 1;
			t16098_n = (name_n - 1) - 1;
		} else {
			int t16093_p = CharSpan.trimEndCharSpanCharSpan(name_a, name_o, name_n, chars(" \t"), 0, 2);
			int t16094_o = t16093_p ~/ 67108864;
			int t16095_n = t16093_p % 67108864;
			t16096_a = name_a;
			t16097_o = t16094_o;
			t16098_n = t16095_n;
		}
		int t16099_o = t16097_o;
		int t16100_n = t16098_n;
		name_a = t16096_a;
		name_o = t16099_o;
		name_n = t16100_n;
		int nodeType = 0;
		if (CharSpan.endsWithCharSpanChar(name_a, name_o, name_n, 47)) {
			nodeType = 1;
			int t16101_o = name_o;
			int t16102_n = name_n - 1;
			name_a = name_a;
			name_o = t16101_o;
			name_n = t16102_n;
		}
		TreeViewNode node = TreeViewNode(this.storeCharSpan(name_a, name_o, name_n), nodeType);
		TreeViewToken? t16103_p;
		if ((t16103_p = classToken) != null) {
			int annotation_p = this.annotation(t16103_p!);
			Uint16List annotation_a = this.text_a;
			int annotation_o = annotation_p ~/ 67108864;
			int annotation_n = annotation_p % 67108864;
			int t16104_s = 3 + TreeViewLexer.indent(annotation_a, annotation_o + 3, annotation_n - 3);
			node.cssClass = this.storeCharSpan(annotation_a, annotation_o + t16104_s, annotation_n - t16104_s);
		}
		TreeViewToken? t16105_p;
		if ((t16105_p = iconToken) != null) {
			int t16109_p = this.annotation(t16105_p!);
			Uint16List t16106_a = this.text_a;
			int t16107_o = t16109_p ~/ 67108864;
			int t16108_n = t16109_p % 67108864;
			Uint16List icon_a = t16106_a;
			int icon_o = t16107_o + 5;
			int icon_n = (t16108_n - 1) - 5;
			node.icon = (icon_n == 0) ? "none" : this.storeCharSpan(icon_a, icon_o, icon_n);
		}
		TreeViewToken? t16110_p;
		if ((t16110_p = descToken) != null) {
			int t16114_p = this.annotation(t16110_p!);
			Uint16List t16111_a = this.text_a;
			int t16112_o = t16114_p ~/ 67108864;
			int t16113_n = t16114_p % 67108864;
			int description_p = TreeViewParser.trim(t16111_a, t16112_o + 2, t16113_n - 2);
			Uint16List description_a = t16111_a;
			int description_o = description_p ~/ 67108864;
			int description_n = description_p % 67108864;
			if (!(description_n == 0)) {
				node.description = this.storeCharSpan(description_a, description_o, description_n);
			}
		}
		this.add(node, level);
		return true;
	}

	int annotation(TreeViewToken token) {
		Uint16List text_a = this.text_a;
		int text_o = this._text_o + token.start;
		int text_n = token.length;
		int t16115_s = TreeViewLexer.indent(text_a, text_o, text_n);
		return (text_o + t16115_s) * 67108864 + (text_n - t16115_s);
	}

	void add(TreeViewNode node, int level) {
		while ((this._open.count > 0) && (level <= this._open.getItem(this._open.count - 1).level)) {
			this._open.truncate(this._open.count - 1);
		}
		((this._open.count == 0) ? this._document.nodes : this._open.getItem(this._open.count - 1).node.children).add(node);
		this._open.add(TreeViewParserOpenNode.ofTreeViewNodeInt(node, level));
		this._guard.elements(++this._nodeCount, this._cursor);
		this._guard.depth(this._open.count, this._cursor);
	}

	static int trim(Uint16List text_a, int text_o, int text_n) {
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

	String store() {
		int value_p = this._value.asSpan();
		Uint16List value_a = this._value._items ?? emptyU16;
		int value_o = value_p ~/ 67108864;
		int value_n = value_p % 67108864;
		if (!FlowchartText.hasPlaceholder(value_a, value_o, value_n)) {
			return String.fromCharCodes(value_a, value_o, value_o + value_n);
		}
		this._restored.truncate(0);
		FlowchartText.restore(value_a, value_o, value_n, this._restored);
		int t16119_p = this._restored.asSpan();
		Uint16List t16116_a = this._restored._items ?? emptyU16;
		int t16117_o = t16119_p ~/ 67108864;
		int t16118_n = t16119_p % 67108864;
		return String.fromCharCodes(t16116_a, t16117_o, t16117_o + t16118_n);
	}

	String storeCharSpan(Uint16List text_a, int text_o, int text_n) {
		this._value.truncate(0);
		this._value.addRange(text_a, text_o, text_n);
		return this.store();
	}

	bool fail(String message) {
		if (this._error == null) {
			this._error = message;
			this._errorAt = this._at;
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context, String? lexerError, Int32List lines_a, int lines_o, int lines_n) {
		String? parserError = null;
		if (this._error != null) {
			TreeViewToken token = this.tokens_a[this._tokens_o + this._errorAt]!;
			(int, int) t16120_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
			int line = t16120_t.$1;
			int column = t16120_t.$2;
			String image = (token.kind == 10) ? "EOF" : (String.fromCharCodes(this.text_a, this._text_o + token.start, (this._text_o + token.start) + token.length));
			parserError = "Parse error on line ${TreeViewParser.original(line, lines_a, lines_o, lines_n)}, column ${column}: ${this._error!} `${image}`.";
		}
		(int, int)? t16121_p = null;
		if (((lexerError != null) && (lines_n > 0)) && ((t16121_p = LangiumError.skipped(lexerError!)) != null)) {
			(int, int) t16122_t = TextPosition.of(this.text_a, this._text_o, this._text_n, t16121_p!.$1);
			int line = t16122_t.$1;
			lexerError = StringReplace.replaceStringStringString(lexerError!, "line ${line},", "line ${TreeViewParser.original(line, lines_a, lines_o, lines_n)},");
		}
		TreeViewToken refused = (this._error == null) ? (TreeViewToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, lines_a, lines_o, lines_n);
	}

	static int original(int line, Int32List lines_a, int lines_o, int lines_n) {
		return ((line >= 1) && (line <= lines_n)) ? lines_a[lines_o + (line - 1)] : line;
	}
}
