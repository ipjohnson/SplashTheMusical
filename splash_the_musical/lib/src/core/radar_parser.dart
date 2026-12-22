// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RadarParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<RadarToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late RadarDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _error = null;
	int _errorAt = 0;
	PooledList<RadarAxis> _axes = PooledList<RadarAxis>();
	PooledList<RadarCurve> _curves = PooledList<RadarCurve>();
	PooledList<RadarEntry> _entries = PooledList<RadarEntry>();
	PooledStringTable _names = PooledStringTable();
	PooledChars _value = PooledChars();
	PooledChars _restored = PooledChars();

	RadarParser.ofCharSpanRadarTokenSpanDiagramParseContextRadarDocument(Uint16List text_a, int text_o, int text_n, List<RadarToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, RadarDocument document) {
		int t13777_o = text_o;
		int t13778_n = text_n;
		this.text_a = text_a;
		this._text_o = t13777_o;
		this._text_n = t13778_n;
		int t13779_o = tokens_o;
		int t13780_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t13779_o;
		this._tokens_n = t13780_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanResourceLimits(text_a, text_o, text_n, context.limits);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	RadarParser();

	RadarParser._copy(RadarParser other) {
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
		this._axes = other._axes.copy();
		this._curves = other._curves.copy();
		this._entries = other._entries.copy();
		this._names = other._names.copy();
		this._value = other._value.copy();
		this._restored = other._restored.copy();
	}

	RadarParser copy() {
		return RadarParser._copy(this);
	}

	static RadarDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<RadarToken> tokens = PooledList<RadarToken>.ofInt(32);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t13785_p = text.asSpan();
			Uint16List t13782_a = text._items ?? emptyU16;
			int t13783_o = t13785_p ~/ 67108864;
			int t13784_n = t13785_p % 67108864;
			String? lexerError = RadarLexer.lex(t13782_a, t13783_o, t13784_n, 0, tokens);
			RadarDocument document = RadarDocument();
			int t13789_p = text.asSpan();
			Uint16List t13786_a = text._items ?? emptyU16;
			int t13787_o = t13789_p ~/ 67108864;
			int t13788_n = t13789_p % 67108864;
			int t13793_p = tokens.asSpan();
			List<RadarToken?> t13790_a = tokens._items ?? (const <RadarToken?>[]);
			int t13791_o = t13793_p ~/ 67108864;
			int t13792_n = t13793_p % 67108864;
			RadarParser parser = RadarParser.ofCharSpanRadarTokenSpanDiagramParseContextRadarDocument(t13786_a, t13787_o, t13788_n, t13790_a, t13791_o, t13792_n, context, document);
			try {
				bool parsed = parser.parseRadar();
				if ((lexerError != null) || (!parsed)) {
					parser.report(source_a, source_o, source_n, context, lexerError);
					return null;
				}
				int axes_p = parser._axes.asSpan();
				List<RadarAxis?> axes_a = parser._axes._items ?? (const <RadarAxis?>[]);
				int axes_o = axes_p ~/ 67108864;
				int axes_n = axes_p % 67108864;
				int curves_p = parser._curves.asSpan();
				List<RadarCurve?> curves_a = parser._curves._items ?? (const <RadarCurve?>[]);
				int curves_o = curves_p ~/ 67108864;
				int curves_n = curves_p % 67108864;
				String? entriesError = null;
				if ((entriesError = RadarParser.entriesError(axes_a, axes_o, axes_n, curves_a, curves_o, curves_n)) != null) {
					(int, int) t13796_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
					int line = t13796_t.$1;
					context.addErrorStringIntInt(entriesError!, line, 1);
					return null;
				}
				List<RadarAxis> t13797_l = document.axes;
				for (int t13798_i = 0; t13798_i < axes_n; t13798_i++) {
					t13797_l.add(axes_a[axes_o + t13798_i]!);
				}
				List<RadarCurve> t13799_l = document.curves;
				for (int t13800_i = 0; t13800_i < curves_n; t13800_i++) {
					t13799_l.add(curves_a[curves_o + t13800_i]!);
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

	static String? entriesError(List<RadarAxis?> axes_a, int axes_o, int axes_n, List<RadarCurve?> curves_a, int curves_o, int curves_n) {
		List<RadarCurve?> t13801_a = curves_a;
		int t13802_o = curves_o;
		int t13803_n = curves_n;
		for (int t13804_i = 0; t13804_i < t13803_n; t13804_i++) {
			RadarCurve curve = t13801_a[t13802_o + t13804_i]!;
			{
				if ((curve.entries.length == 0) || (curve.entries[0].axis == null)) {
					continue;
				}
				if (axes_n == 0) {
					return "Axes must be populated before curves for reference entries";
				}
				List<RadarAxis?> t13805_a = axes_a;
				int t13806_o = axes_o;
				int t13807_n = axes_n;
				for (int t13808_i = 0; t13808_i < t13807_n; t13808_i++) {
					RadarAxis axis = t13805_a[t13806_o + t13808_i]!;
					{
						if (!RadarParser.names(curve.entries, axis.name)) {
							return "Missing entry for axis ${axis.label ?? axis.name}";
						}
					}
				}
			}
		}
		return null;
	}

	static bool names(List<RadarEntry> entries, String axis) {
		List<RadarEntry> t13809_l = entries;
		int t13810_n = t13809_l.length;
		for (int t13811_i = 0; t13811_i < t13810_n; t13811_i++) {
			RadarEntry entry = t13809_l[t13811_i];
			{
				if (entry.axis == axis) {
					return true;
				}
			}
		}
		return false;
	}

	void dispose() {
		this._axes.dispose();
		this._curves.dispose();
		this._entries.dispose();
		this._names.dispose();
		this._value.dispose();
		this._restored.dispose();
	}

	RadarToken get current {
		return this.tokens_a[this._tokens_o + this._at]!;
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	RadarToken take() {
		RadarToken token = this.tokens_a[this._tokens_o + this._at]!;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseRadar() {
		this.skipNewLines();
		int t13812_s = this.peek;
		if (t13812_s == 0) {
			this.take();
		} else if (t13812_s == 1) {
			this.take();
			if (this.peek == 9) {
				this.take();
			}
		} else {
			return this.fail("Expecting token of type 'radar-beta' but found");
		}
		while (true) {
			int t13813_s = this.peek;
			if (t13813_s == 23) {
				this.take();
				continue;
			} else if (((t13813_s == 17) || (t13813_s == 18)) || (t13813_s == 19)) {
				if (!this.parseTitleOrAccessibility()) {
					return false;
				}
			} else if (t13813_s == 6) {
				this.take();
				do {
					if (!this.parseAxis()) {
						return false;
					}
				} while (this.takeComma());
			} else if (t13813_s == 4) {
				this.take();
				do {
					if (!this.parseCurve()) {
						return false;
					}
				} while (this.takeComma());
			} else if (((((t13813_s == 2) || (t13813_s == 5)) || (t13813_s == 7)) || (t13813_s == 8)) || (t13813_s == 3)) {
				do {
					if (!this.parseOption()) {
						return false;
					}
				} while (this.takeComma());
			} else if (t13813_s == 24) {
				return true;
			} else {
				return this.fail("Expecting token of type 'EOF' but found");
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
	}

	bool takeComma() {
		if (this.peek != 10) {
			return false;
		}
		this.take();
		return true;
	}

	bool parseTitleOrAccessibility() {
		RadarToken token = this.take();
		Uint16List text_a = this.text_a;
		int text_o = this._text_o + token.start;
		int text_n = token.length;
		this._value.truncate(0);
		int t13814_s = token.kind;
		if (t13814_s == 17) {
			CommonTerminals.accDescrValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityDescription = this.store();
		} else if (t13814_s == 18) {
			CommonTerminals.accTitleValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityTitle = this.store();
		} else {
			CommonTerminals.titleValue(text_a, text_o, text_n, this._value);
			this._document.diagramTitle = this.store();
		}
		return this.parseEndOfLine();
	}

	bool parseAxis() {
		if (this.peek != 22) {
			return this.fail("Expecting token of type 'ID' but found");
		}
		String name = this.name(this.take());
		List<String?> label = List<String?>.filled(1, null);
		if (!this.parseLabel(label)) {
			return false;
		}
		this._axes.add(RadarAxis(name, label[0]));
		this._guard.elements(this._axes.count + this._curves.count, this._cursor);
		return true;
	}

	bool parseCurve() {
		if (this.peek != 22) {
			return this.fail("Expecting token of type 'ID' but found");
		}
		String name = this.name(this.take());
		List<String?> label = List<String?>.filled(1, null);
		if (!this.parseLabel(label)) {
			return false;
		}
		if (this.peek != 13) {
			return this.fail("Expecting token of type '{' but found");
		}
		this.take();
		this._entries.truncate(0);
		if (!this.parseEntries()) {
			return false;
		}
		if (this.peek != 14) {
			return this.fail("Expecting token of type '}' but found");
		}
		this.take();
		RadarCurve curve = RadarCurve(name, label[0]);
		List<RadarEntry> t13815_l = curve.entries;
		int t13819_p = this._entries.asSpan();
		List<RadarEntry?> t13816_a = this._entries._items ?? (const <RadarEntry?>[]);
		int t13817_o = t13819_p ~/ 67108864;
		int t13818_n = t13819_p % 67108864;
		for (int t13820_i = 0; t13820_i < t13818_n; t13820_i++) {
			t13815_l.add(t13816_a[t13817_o + t13820_i]!);
		}
		this._curves.add(curve);
		this._guard.elements(this._axes.count + this._curves.count, this._cursor);
		return true;
	}

	bool parseEntries() {
		this.skipNewLines();
		bool detailed = this.peek == 22;
		if ((!detailed) && (this.peek != 20)) {
			return this.fail("Expecting: one of these possible Token sequences:\n  1. [NUMBER]\n  2. [ID]\nbut found:");
		}
		do {
			this.skipNewLines();
			String? axis = null;
			if (detailed) {
				if (this.peek != 22) {
					return this.fail("Expecting token of type 'ID' but found");
				}
				axis = this.name(this.take());
				if (this.peek == 9) {
					this.take();
				}
			}
			if (this.peek != 20) {
				return this.fail("Expecting token of type 'NUMBER' but found");
			}
			this._entries.add(RadarEntry(axis, this.number(this.take())));
		} while (this.takeComma());
		this.skipNewLines();
		return true;
	}

	bool parseLabel(List<String?> label) {
		label[0] = null;
		if (this.peek != 11) {
			return true;
		}
		this.take();
		if (this.peek != 21) {
			return this.fail("Expecting token of type 'STRING' but found");
		}
		RadarToken token = this.take();
		if (this.peek != 12) {
			return this.fail("Expecting token of type ']' but found");
		}
		this.take();
		this._value.truncate(0);
		CommonTerminals.stringValue(this.text_a, this._text_o + token.start, token.length, this._value);
		label[0] = this.store();
		return true;
	}

	bool parseOption() {
		RadarToken option = this.take();
		int t13821_s;
		int expected = ((t13821_s = option.kind) == 2) ? 16 : ((t13821_s == 3) ? 15 : 20);
		if (this.peek != expected) {
			return this.fail((expected == 16) ? "Expecting token of type 'BOOLEAN' but found" : ((expected == 15) ? "Expecting token of type 'GRATICULE' but found" : "Expecting token of type 'NUMBER' but found"));
		}
		RadarToken value = this.take();
		int t13822_s = option.kind;
		if (t13822_s == 2) {
			this._document.showLegend = this.text_a[this._text_o + value.start] == 116;
		} else if (t13822_s == 3) {
			this._document.graticule = (this.text_a[this._text_o + value.start] == 99) ? 0 : 1;
		} else if (t13822_s == 5) {
			this._document.ticks = this.number(value);
		} else if (t13822_s == 7) {
			this._document.max = this.number(value);
		} else {
			this._document.min = this.number(value);
		}
		return true;
	}

	bool parseEndOfLine() {
		if (this.peek == 24) {
			return true;
		}
		if (this.peek != 23) {
			return this.fail("Expecting token of type 'NEWLINE' but found");
		}
		this.skipNewLines();
		return true;
	}

	void skipNewLines() {
		while (this.peek == 23) {
			this.take();
		}
	}

	String name(RadarToken token) {
		return this._names.getItem(this._names.getOrAddCharSpan(this.text_a, this._text_o + token.start, token.length));
	}

	double number(RadarToken token) {
		return doubleParseSpan(this.text_a, this._text_o + token.start, token.length, 32);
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
		int t13826_p = this._restored.asSpan();
		Uint16List t13823_a = this._restored._items ?? emptyU16;
		int t13824_o = t13826_p ~/ 67108864;
		int t13825_n = t13826_p % 67108864;
		return String.fromCharCodes(t13823_a, t13824_o, t13824_o + t13825_n);
	}

	bool fail(String message) {
		if (this._error == null) {
			this._error = message;
			this._errorAt = this._at;
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context, String? lexerError) {
		String? parserError = null;
		if (this._error != null) {
			RadarToken token = this.tokens_a[this._tokens_o + this._errorAt]!;
			(int, int) t13827_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
			int line = t13827_t.$1;
			int column = t13827_t.$2;
			String image = (token.kind == 24) ? "EOF" : (String.fromCharCodes(this.text_a, this._text_o + token.start, (this._text_o + token.start) + token.length));
			parserError = "Parse error on line ${line}, column ${column}: ${this._error!} `${image}`.";
		}
		RadarToken refused = (this._error == null) ? (RadarToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, emptyI32, 0, 0);
	}
}
