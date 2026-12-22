// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PacketParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<PacketToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late PacketDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _error = null;
	int _errorAt = 0;
	PooledList<PacketBlock> _blocks = PooledList<PacketBlock>();
	PooledChars _value = PooledChars();
	PooledChars _restored = PooledChars();

	PacketParser.ofCharSpanPacketTokenSpanDiagramParseContextPacketDocument(Uint16List text_a, int text_o, int text_n, List<PacketToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, PacketDocument document) {
		int t13270_o = text_o;
		int t13271_n = text_n;
		this.text_a = text_a;
		this._text_o = t13270_o;
		this._text_n = t13271_n;
		int t13272_o = tokens_o;
		int t13273_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t13272_o;
		this._tokens_n = t13273_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanResourceLimits(text_a, text_o, text_n, context.limits);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	PacketParser();

	PacketParser._copy(PacketParser other) {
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
		this._blocks = other._blocks.copy();
		this._value = other._value.copy();
		this._restored = other._restored.copy();
	}

	PacketParser copy() {
		return PacketParser._copy(this);
	}

	static PacketDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<PacketToken> tokens = PooledList<PacketToken>.ofInt(32);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t13278_p = text.asSpan();
			Uint16List t13275_a = text._items ?? emptyU16;
			int t13276_o = t13278_p ~/ 67108864;
			int t13277_n = t13278_p % 67108864;
			String? lexerError = PacketLexer.lex(t13275_a, t13276_o, t13277_n, 0, tokens);
			PacketDocument document = PacketDocument();
			int t13282_p = text.asSpan();
			Uint16List t13279_a = text._items ?? emptyU16;
			int t13280_o = t13282_p ~/ 67108864;
			int t13281_n = t13282_p % 67108864;
			int t13286_p = tokens.asSpan();
			List<PacketToken?> t13283_a = tokens._items ?? (const <PacketToken?>[]);
			int t13284_o = t13286_p ~/ 67108864;
			int t13285_n = t13286_p % 67108864;
			PacketParser parser = PacketParser.ofCharSpanPacketTokenSpanDiagramParseContextPacketDocument(t13279_a, t13280_o, t13281_n, t13283_a, t13284_o, t13285_n, context, document);
			try {
				bool parsed = parser.parsePacket();
				if ((lexerError != null) || (!parsed)) {
					parser.report(source_a, source_o, source_n, context, lexerError);
					return null;
				}
				int blocks_p = parser._blocks.asSpan();
				List<PacketBlock?> blocks_a = parser._blocks._items ?? (const <PacketBlock?>[]);
				int blocks_o = blocks_p ~/ 67108864;
				int blocks_n = blocks_p % 67108864;
				String? error = null;
				if ((error = PacketParser.blockError(blocks_a, blocks_o, blocks_n)) != null) {
					(int, int) t13289_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
					int line = t13289_t.$1;
					context.addErrorStringIntInt(error!, line, 1);
					return null;
				}
				List<PacketBlock> t13290_l = document.blocks;
				for (int t13291_i = 0; t13291_i < blocks_n; t13291_i++) {
					t13290_l.add(blocks_a[blocks_o + t13291_i]!);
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

	static String? blockError(List<PacketBlock?> blocks_a, int blocks_o, int blocks_n) {
		double lastBit = -1.0;
		List<PacketBlock?> t13292_a = blocks_a;
		int t13293_o = blocks_o;
		int t13294_n = blocks_n;
		for (int t13295_i = 0; t13295_i < t13294_n; t13295_i++) {
			PacketBlock block = t13292_a[t13293_o + t13295_i]!;
			{
				double? t13296_p;
				double? t13297_p = null;
				if ((((t13296_p = block.start) != null) && ((t13297_p = block.end) != null)) && (t13297_p! < t13296_p!)) {
					return "Packet block ${PacketParser.number(t13296_p!)} - ${PacketParser.number(t13297_p!)} is invalid. End must be greater than start.";
				}
				double start = block.start ?? (lastBit + 1.0);
				if (start != (lastBit + 1.0)) {
					return "Packet block ${PacketParser.number(start)} - ${PacketParser.number(block.end ?? start)} is not contiguous. It should start from ${PacketParser.number(lastBit + 1.0)}.";
				}
				double? t13298_p;
				if (((t13298_p = block.bits) != null) && (t13298_p! == 0.0)) {
					return "Packet block ${PacketParser.number(start)} is invalid. Cannot have a zero bit field.";
				}
				lastBit = block.end ?? ((start + (block.bits ?? 1.0)) - 1.0);
			}
		}
		return null;
	}

	static String number(double value) {
		return JsNumber.toString_(value);
	}

	void dispose() {
		this._blocks.dispose();
		this._value.dispose();
		this._restored.dispose();
	}

	PacketToken get current {
		return this.tokens_a[this._tokens_o + this._at]!;
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	PacketToken take() {
		PacketToken token = this.tokens_a[this._tokens_o + this._at]!;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parsePacket() {
		this.skipNewLines();
		int t13299_p;
		if (!(((t13299_p = this.peek) == 1) || (t13299_p == 0))) {
			return this.fail("Expecting: one of these possible Token sequences:\n  1. [packet]\n  2. [packet-beta]\nbut found:");
		}
		this.take();
		while (true) {
			int t13300_s = this.peek;
			if (t13300_s == 10) {
				this.take();
				continue;
			} else if (((t13300_s == 5) || (t13300_s == 6)) || (t13300_s == 7)) {
				if (!this.parseTitleOrAccessibility()) {
					return false;
				}
			} else if ((t13300_s == 8) || (t13300_s == 3)) {
				if (!this.parseBlock()) {
					return false;
				}
			} else if (t13300_s == 11) {
				return true;
			} else {
				return this.fail("Expecting token of type 'EOF' but found");
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
	}

	bool parseTitleOrAccessibility() {
		PacketToken token = this.take();
		Uint16List text_a = this.text_a;
		int text_o = this._text_o + token.start;
		int text_n = token.length;
		this._value.truncate(0);
		int t13301_s = token.kind;
		if (t13301_s == 5) {
			CommonTerminals.accDescrValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityDescription = this.store();
		} else if (t13301_s == 6) {
			CommonTerminals.accTitleValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityTitle = this.store();
		} else {
			CommonTerminals.titleValue(text_a, text_o, text_n, this._value);
			this._document.diagramTitle = this.store();
		}
		return this.parseEndOfLine();
	}

	bool parseBlock() {
		double? start = null;
		double? end = null;
		double? bits = null;
		PacketToken first = this.take();
		if (first.kind == 3) {
			if (this.peek != 8) {
				return this.fail("Expecting token of type 'INT' but found");
			}
			bits = this.int_(this.take());
		} else {
			start = this.int_(first);
			if (this.peek == 2) {
				this.take();
				if (this.peek != 8) {
					return this.fail("Expecting token of type 'INT' but found");
				}
				end = this.int_(this.take());
			}
		}
		if (this.peek != 4) {
			return this.fail("Expecting token of type ':' but found");
		}
		this.take();
		if (this.peek != 9) {
			return this.fail("Expecting token of type 'STRING' but found");
		}
		PacketToken label = this.take();
		if (!this.parseEndOfLine()) {
			return false;
		}
		this._value.truncate(0);
		CommonTerminals.stringValue(this.text_a, this._text_o + label.start, label.length, this._value);
		PacketBlock t13302_new = PacketBlock();
		t13302_new.start = start;
		t13302_new.end = end;
		t13302_new.bits = bits;
		t13302_new.label = this.store();
		this._blocks.add(t13302_new);
		this._guard.elements(this._blocks.count, this._cursor);
		return true;
	}

	double int_(PacketToken token) {
		return doubleParseSpan(this.text_a, this._text_o + token.start, token.length, 0);
	}

	bool parseEndOfLine() {
		if (this.peek == 11) {
			return true;
		}
		if (this.peek != 10) {
			return this.fail("Expecting token of type 'NEWLINE' but found");
		}
		this.skipNewLines();
		return true;
	}

	void skipNewLines() {
		while (this.peek == 10) {
			this.take();
		}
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
		int t13306_p = this._restored.asSpan();
		Uint16List t13303_a = this._restored._items ?? emptyU16;
		int t13304_o = t13306_p ~/ 67108864;
		int t13305_n = t13306_p % 67108864;
		return String.fromCharCodes(t13303_a, t13304_o, t13304_o + t13305_n);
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
			PacketToken token = this.tokens_a[this._tokens_o + this._errorAt]!;
			(int, int) t13307_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
			int line = t13307_t.$1;
			int column = t13307_t.$2;
			String image = (token.kind == 11) ? "EOF" : (String.fromCharCodes(this.text_a, this._text_o + token.start, (this._text_o + token.start) + token.length));
			parserError = "Parse error on line ${line}, column ${column}: ${this._error!} `${image}`.";
		}
		PacketToken refused = (this._error == null) ? (PacketToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, emptyI32, 0, 0);
	}
}
