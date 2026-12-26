// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class VennParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late VennDocument _document;
	VennLexer _lexer = VennLexer();
	VennToken _token = VennToken();
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	String? _expected = null;
	String? _actionError = null;
	VennToken _errorAt = VennToken();
	PooledStringTable _strings = PooledStringTable();
	PooledList<bool> _known = PooledList<bool>();
	PooledInts _ids = PooledInts();
	PooledList<VennSubset> _subsets = PooledList<VennSubset>();
	PooledList<VennText> _texts = PooledList<VennText>();
	PooledList<VennStyle> _styles = PooledList<VennStyle>();
	PooledList<VennStyleProperty> _properties = PooledList<VennStyleProperty>();
	PooledChars _value = PooledChars();
	PooledChars _restored = PooledChars();
	List<String>? _currentSets = null;

	VennParser.ofCharSpanDiagramParseContextVennDocument(Uint16List text_a, int text_o, int text_n, DiagramParseContext context, VennDocument document) {
		int t17384_o = text_o;
		int t17385_n = text_n;
		this.text_a = text_a;
		this._text_o = t17384_o;
		this._text_n = t17385_n;
		this._document = document;
		this._lexer = VennLexer.ofCharSpan(text_a, text_o, text_n);
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	VennParser();

	VennParser._copy(VennParser other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._document = other._document;
		this._lexer = other._lexer.copy();
		this._token = other._token;
		this._guard = other._guard.copy();
		this._cursor = other._cursor.copy();
		this._expected = other._expected;
		this._actionError = other._actionError;
		this._errorAt = other._errorAt;
		this._strings = other._strings.copy();
		this._known = other._known.copy();
		this._ids = other._ids.copy();
		this._subsets = other._subsets.copy();
		this._texts = other._texts.copy();
		this._styles = other._styles.copy();
		this._properties = other._properties.copy();
		this._value = other._value.copy();
		this._restored = other._restored.copy();
		this._currentSets = other._currentSets;
	}

	VennParser copy() {
		return VennParser._copy(this);
	}

	static VennDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			VennDocument document = VennDocument();
			int t17390_p = text.asSpan();
			Uint16List t17387_a = text._items ?? emptyU16;
			int t17388_o = t17390_p ~/ 67108864;
			int t17389_n = t17390_p % 67108864;
			VennParser parser = VennParser.ofCharSpanDiagramParseContextVennDocument(t17387_a, t17388_o, t17389_n, context, document);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				List<VennSubset> t17392_l = document.subsets;
				int t17396_p = parser._subsets.asSpan();
				List<VennSubset?> t17393_a = parser._subsets._items ?? (const <VennSubset?>[]);
				int t17394_o = t17396_p ~/ 67108864;
				int t17395_n = t17396_p % 67108864;
				for (int t17397_i = 0; t17397_i < t17395_n; t17397_i++) {
					t17392_l.add(t17393_a[t17394_o + t17397_i]!);
				}
				List<VennText> t17398_l = document.texts;
				int t17402_p = parser._texts.asSpan();
				List<VennText?> t17399_a = parser._texts._items ?? (const <VennText?>[]);
				int t17400_o = t17402_p ~/ 67108864;
				int t17401_n = t17402_p % 67108864;
				for (int t17403_i = 0; t17403_i < t17401_n; t17403_i++) {
					t17398_l.add(t17399_a[t17400_o + t17403_i]!);
				}
				List<VennStyle> t17404_l = document.styles;
				int t17408_p = parser._styles.asSpan();
				List<VennStyle?> t17405_a = parser._styles._items ?? (const <VennStyle?>[]);
				int t17406_o = t17408_p ~/ 67108864;
				int t17407_n = t17408_p % 67108864;
				for (int t17409_i = 0; t17409_i < t17407_n; t17409_i++) {
					t17404_l.add(t17405_a[t17406_o + t17409_i]!);
				}
				return document;
			} finally {
				parser.dispose();
			}
		} finally {
			text.dispose();
		}
	}

	void dispose() {
		this._strings.dispose();
		this._known.dispose();
		this._ids.dispose();
		this._subsets.dispose();
		this._texts.dispose();
		this._styles.dispose();
		this._properties.dispose();
		this._value.dispose();
		this._restored.dispose();
	}

	int get peek {
		return this._token.kind;
	}

	VennToken take() {
		VennToken token = this._token;
		int t17410_p;
		if (!(((t17410_p = token.kind) == 1) || (t17410_p == 0))) {
			this._token = this._lexer.next();
		}
		return token;
	}

	bool parseStart() {
		this._token = this._lexer.next();
		while (this.peek == 2) {
			this.take();
		}
		if (this.peek != 4) {
			return this.fail("'VENN'");
		}
		this.take();
		while (true) {
			int t17411_s;
			bool parsed = ((t17411_s = this.peek) == 2) ? this.skip() : ((t17411_s == 1) ? true : ((t17411_s == 3) ? this.parseTitle() : ((t17411_s == 5) ? this.parseSet() : ((t17411_s == 6) ? this.parseUnion() : ((t17411_s == 7) ? this.parseText() : ((t17411_s == 8) ? this.parseIndentText() : ((t17411_s == 9) ? this.parseStyle() : this.fail("'NEWLINE', 'TITLE', 'SET', 'UNION', 'TEXT', 'INDENT_TEXT', 'STYLE', 'EOF'"))))))));
			if (!parsed) {
				return false;
			}
			if (this.peek == 1) {
				return true;
			}
			this._cursor.advance(math.min(this._token.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
	}

	bool skip() {
		this.take();
		return true;
	}

	bool parseTitle() {
		VennToken token = this.take();
		this._document.diagramTitle = this.store(this.text_a, this._text_o + (token.start + 6), token.length - 6);
		return true;
	}

	bool parseSet() {
		this.take();
		this._ids.truncate(0);
		if (!this.parseIdentifier()) {
			return false;
		}
		List<String?> label = List<String?>.filled(1, null);
		List<double?> size = List<double?>.filled(1, null);
		if (!this.parseLabelAndSize(label, size)) {
			return false;
		}
		int id = this._ids.getItem(0);
		while (this._known.count <= id) {
			this._known.add(false);
		}
		this._known.setItem(id, true);
		this.addSubset(label[0], size[0]);
		return true;
	}

	bool parseUnion() {
		this.take();
		this._ids.truncate(0);
		List<String?> label = List<String?>.filled(1, null);
		List<double?> size = List<double?>.filled(1, null);
		if ((!this.parseIdentifierList()) || (!this.parseLabelAndSize(label, size))) {
			return false;
		}
		if (this._ids.count < 2) {
			return this.failAction("union requires multiple identifiers");
		}
		String? unknown = null;
		int t17415_p = this._ids.asSpan();
		Int32List t17412_a = this._ids._items ?? emptyI32;
		int t17413_o = t17415_p ~/ 67108864;
		int t17414_n = t17415_p % 67108864;
		Int32List t17416_a = t17412_a;
		int t17417_o = t17413_o;
		int t17418_n = t17414_n;
		for (int t17419_i = 0; t17419_i < t17418_n; t17419_i++) {
			int id = t17416_a[t17417_o + t17419_i];
			{
				if ((id >= this._known.count) || (!this._known.getItem(id))) {
					unknown = (unknown == null) ? this._strings.getItem(id) : "${unknown!}, ${this._strings.getItem(id)}";
				}
			}
		}
		if (unknown != null) {
			return this.failAction("unknown set identifier: ${unknown!}");
		}
		this.addSubset(label[0], size[0]);
		return true;
	}

	void addSubset(String? label, double? size) {
		List<String> sets = this.sets();
		this._subsets.add(VennSubset(sets, label, size));
		this._currentSets = sets;
		this._lexer.indentMode = true;
		this._guard.elements(this._subsets.count + this._texts.count, this._cursor);
	}

	bool parseLabelAndSize(List<String?> label, List<double?> size) {
		label[0] = (this.peek == 10) ? this.label(this.take()) : null;
		size[0] = null;
		if (this.peek != 18) {
			return true;
		}
		this.take();
		if (this.peek != 11) {
			return this.fail("'NUMERIC'");
		}
		VennToken number = this.take();
		int t17423_p = number.text(this.text_a, this._text_o, this._text_n);
		Uint16List t17420_a = this.text_a;
		int t17421_o = t17423_p ~/ 67108864;
		int t17422_n = t17423_p % 67108864;
		size[0] = doubleParseSpan(t17420_a, t17421_o, t17422_n, 36);
		return true;
	}

	bool parseText() {
		this.take();
		this._ids.truncate(0);
		if (!this.parseIdentifierList()) {
			return false;
		}
		List<String> sets = this.sets();
		return this.parseTextTail(sets);
	}

	bool parseIndentText() {
		this.take();
		List<String> current = this._currentSets!;
		List<String> sets = <String>[];
		listAddRange(sets, current);
		return this.parseTextTail(sets);
	}

	bool parseTextTail(List<String> sets) {
		int t17424_p;
		if (!((((t17424_p = this.peek) == 15) || (t17424_p == 16)) || (t17424_p == 11))) {
			return this.fail("'IDENTIFIER', 'STRING', 'NUMERIC'");
		}
		VennToken token = this.take();
		String id = this._strings.getItem(this.intern(token));
		String? label = ((token.kind != 11) && (this.peek == 10)) ? this.label(this.take()) : null;
		this._texts.add(VennText(sets, id, label));
		this._guard.elements(this._subsets.count + this._texts.count, this._cursor);
		return true;
	}

	bool parseStyle() {
		this.take();
		this._ids.truncate(0);
		if (!this.parseIdentifierList()) {
			return false;
		}
		List<String> targets = this.sets();
		this._properties.truncate(0);
		while (true) {
			if (this.peek != 15) {
				return this.fail("'IDENTIFIER'");
			}
			String name = this._strings.getItem(this.intern(this.take()));
			if (this.peek != 18) {
				return this.fail("'COLON'");
			}
			this.take();
			String value;
			if (this.peek == 16) {
				int t17428_p = this.unquoted(this.take());
				Uint16List t17425_a = this.text_a;
				int t17426_o = t17428_p ~/ 67108864;
				int t17427_n = t17428_p % 67108864;
				value = this.store(t17425_a, t17426_o, t17427_n);
			} else if (this._token.isValueToken) {
				this._value.truncate(0);
				while (this._token.isValueToken) {
					if (this._value.count > 0) {
						this._value.add(32);
					}
					int t17432_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t17429_a = this.text_a;
					int t17430_o = t17432_p ~/ 67108864;
					int t17431_n = t17432_p % 67108864;
					this._value.addRange(t17429_a, t17430_o, t17431_n);
				}
				int t17436_p = this._value.asSpan();
				Uint16List t17433_a = this._value._items ?? emptyU16;
				int t17434_o = t17436_p ~/ 67108864;
				int t17435_n = t17436_p % 67108864;
				value = String.fromCharCodes(t17433_a, t17434_o, t17434_o + t17435_n);
			} else {
				return this.fail("'STRING', 'IDENTIFIER', 'NUMERIC', 'HEXCOLOR', 'RGBCOLOR', 'RGBACOLOR'");
			}
			this._properties.add(VennStyleProperty(name, value));
			if (this.peek != 17) {
				break;
			}
			this.take();
		}
		List<VennStyleProperty> properties = <VennStyleProperty>[];
		int t17440_p = this._properties.asSpan();
		List<VennStyleProperty?> t17437_a = this._properties._items ?? (const <VennStyleProperty?>[]);
		int t17438_o = t17440_p ~/ 67108864;
		int t17439_n = t17440_p % 67108864;
		for (int t17441_i = 0; t17441_i < t17439_n; t17441_i++) {
			properties.add(t17437_a[t17438_o + t17441_i]!);
		}
		this._styles.add(VennStyle(targets, properties));
		return true;
	}

	bool parseIdentifierList() {
		while (true) {
			if (!this.parseIdentifier()) {
				return false;
			}
			if (this.peek != 17) {
				return true;
			}
			this.take();
		}
	}

	bool parseIdentifier() {
		int t17442_p;
		if (!(((t17442_p = this.peek) == 15) || (t17442_p == 16))) {
			return this.fail("'IDENTIFIER', 'STRING'");
		}
		this._ids.add(this.intern(this.take()));
		return true;
	}

	List<String> sets() {
		int ids_p = this._ids.asSpan();
		Int32List ids_a = this._ids._items ?? emptyI32;
		int ids_o = ids_p ~/ 67108864;
		int ids_n = ids_p % 67108864;
		List<String> sets = <String>[];
		Int32List t17443_a = ids_a;
		int t17444_o = ids_o;
		int t17445_n = ids_n;
		for (int t17446_i = 0; t17446_i < t17445_n; t17446_i++) {
			int id = t17443_a[t17444_o + t17446_i];
			{
				sets.add(this._strings.getItem(id));
			}
		}
		return sets;
	}

	int intern(VennToken token) {
		Uint16List t17455_a;
		int t17456_o;
		int t17457_n;
		if (token.kind == 16) {
			int t17450_p = this.unquoted(token);
			Uint16List t17447_a = this.text_a;
			int t17448_o = t17450_p ~/ 67108864;
			int t17449_n = t17450_p % 67108864;
			t17455_a = t17447_a;
			t17456_o = t17448_o;
			t17457_n = t17449_n;
		} else {
			int t17454_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t17451_a = this.text_a;
			int t17452_o = t17454_p ~/ 67108864;
			int t17453_n = t17454_p % 67108864;
			t17455_a = t17451_a;
			t17456_o = t17452_o;
			t17457_n = t17453_n;
		}
		Uint16List text_a = t17455_a;
		int text_o = t17456_o;
		int text_n = t17457_n;
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return this._strings.getOrAddCharSpan(text_a, text_o, text_n);
		}
		this._restored.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._restored);
		int t17461_p = this._restored.asSpan();
		Uint16List t17458_a = this._restored._items ?? emptyU16;
		int t17459_o = t17461_p ~/ 67108864;
		int t17460_n = t17461_p % 67108864;
		return this._strings.getOrAddCharSpan(t17458_a, t17459_o, t17460_n);
	}

	String? label(VennToken token) {
		int text_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List text_a = this.text_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		Uint16List t17466_a;
		int t17467_o;
		int t17468_n;
		if (text_a[text_o + 1] == 34) {
			t17466_a = text_a;
			t17467_o = text_o + 2;
			t17468_n = (text_n - 2) - 2;
		} else {
			int t17465_p = VennParser.jsTrim(text_a, text_o + 1, (text_n - 1) - 1);
			Uint16List t17462_a = text_a;
			int t17463_o = t17465_p ~/ 67108864;
			int t17464_n = t17465_p % 67108864;
			t17466_a = t17462_a;
			t17467_o = t17463_o;
			t17468_n = t17464_n;
		}
		Uint16List raw_a = t17466_a;
		int raw_o = t17467_o;
		int raw_n = t17468_n;
		String? t17473_c;
		if (raw_n == 0) {
			t17473_c = null;
		} else {
			int t17472_p = VennParser.jsTrim(raw_a, raw_o, raw_n);
			Uint16List t17469_a = raw_a;
			int t17470_o = t17472_p ~/ 67108864;
			int t17471_n = t17472_p % 67108864;
			t17473_c = this.store(t17469_a, t17470_o, t17471_n);
		}
		return t17473_c;
	}

	int unquoted(VennToken token) {
		return (this._text_o + (token.start + 1)) * 67108864 + (token.length - 2);
	}

	String store(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._restored.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._restored);
		int t17477_p = this._restored.asSpan();
		Uint16List t17474_a = this._restored._items ?? emptyU16;
		int t17475_o = t17477_p ~/ 67108864;
		int t17476_n = t17477_p % 67108864;
		return String.fromCharCodes(t17474_a, t17475_o, t17475_o + t17476_n);
	}

	static int jsTrim(Uint16List text_a, int text_o, int text_n) {
		int start = 0;
		int end = text_n;
		while ((start < end) && PreambleParser.isSpace(text_a[text_o + start])) {
			start++;
		}
		while ((end > start) && PreambleParser.isSpace(text_a[text_o + (end - 1)])) {
			end--;
		}
		return (text_o + start) * 67108864 + (end - start);
	}

	bool fail(String expected) {
		this._expected = this._expected ?? expected;
		this._errorAt = this._token;
		return false;
	}

	bool failAction(String message) {
		this._actionError = message;
		this._errorAt = this._token;
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		int offset = math.min(this._errorAt.start, this._text_n);
		(int, int) t17478_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t17478_t.$1;
		int column = t17478_t.$2;
		(int, int) t17479_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t17479_t.$1;
		String message = this._actionError ?? ((this._errorAt.kind == 0) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${this._expected ?? ""}, got '${VennParser.tokenName(this._errorAt.kind)}'");
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, this._errorAt.length));
	}

	static String tokenName(int kind) {
		return (kind == 1) ? "EOF" : ((kind == 2) ? "NEWLINE" : ((kind == 8) ? "INDENT_TEXT" : ((kind == 10) ? "BRACKET_LABEL" : ((kind == 12) ? "HEXCOLOR" : ((kind == 13) ? "RGBACOLOR" : ((kind == 14) ? "RGBCOLOR" : InvariantCase.toUpperInvariantString((kind == 0) ? "Error" : ((kind == 1) ? "Eof" : ((kind == 2) ? "Newline" : ((kind == 3) ? "Title" : ((kind == 4) ? "Venn" : ((kind == 5) ? "Set" : ((kind == 6) ? "Union" : ((kind == 7) ? "Text" : ((kind == 8) ? "IndentText" : ((kind == 9) ? "Style" : ((kind == 10) ? "BracketLabel" : ((kind == 11) ? "Numeric" : ((kind == 12) ? "HexColor" : ((kind == 13) ? "RgbaColor" : ((kind == 14) ? "RgbColor" : ((kind == 15) ? "Identifier" : ((kind == 16) ? "String" : ((kind == 17) ? "Comma" : ((kind == 18) ? "Colon" : NumberFormat.toDecimal(kind, 0))))))))))))))))))))))))));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t17480_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t17480_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
