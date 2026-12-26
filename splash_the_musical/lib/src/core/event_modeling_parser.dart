// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EventModelingParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<EventModelingToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late EventModelingDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	int _elements = 0;
	String? _error = null;
	int _errorAt = 0;
	EventModelingToken _duplicate = EventModelingToken();
	PooledChars _value = PooledChars();
	PooledChars _restored = PooledChars();
	PooledStringTable _ids = PooledStringTable();
	PooledStringTable _frames = PooledStringTable();

	EventModelingParser.ofCharSpanEventModelingTokenSpanDiagramParseContextEventModelingDocument(Uint16List text_a, int text_o, int text_n, List<EventModelingToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, EventModelingDocument document) {
		int t9079_o = text_o;
		int t9080_n = text_n;
		this.text_a = text_a;
		this._text_o = t9079_o;
		this._text_n = t9080_n;
		int t9081_o = tokens_o;
		int t9082_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t9081_o;
		this._tokens_n = t9082_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	EventModelingParser();

	EventModelingParser._copy(EventModelingParser other) {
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
		this._elements = other._elements;
		this._error = other._error;
		this._errorAt = other._errorAt;
		this._duplicate = other._duplicate;
		this._value = other._value.copy();
		this._restored = other._restored.copy();
		this._ids = other._ids.copy();
		this._frames = other._frames.copy();
	}

	EventModelingParser copy() {
		return EventModelingParser._copy(this);
	}

	static EventModelingDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<EventModelingToken> tokens = PooledList<EventModelingToken>.ofInt(32);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, body_n <= 50000);
			int t9087_p = text.asSpan();
			Uint16List t9084_a = text._items ?? emptyU16;
			int t9085_o = t9087_p ~/ 67108864;
			int t9086_n = t9087_p % 67108864;
			String? lexerError = EventModelingLexer.lex(t9084_a, t9085_o, t9086_n, tokens);
			EventModelingDocument document = EventModelingDocument();
			int t9091_p = text.asSpan();
			Uint16List t9088_a = text._items ?? emptyU16;
			int t9089_o = t9091_p ~/ 67108864;
			int t9090_n = t9091_p % 67108864;
			int t9095_p = tokens.asSpan();
			List<EventModelingToken?> t9092_a = tokens._items ?? (const <EventModelingToken?>[]);
			int t9093_o = t9095_p ~/ 67108864;
			int t9094_n = t9095_p % 67108864;
			EventModelingParser parser = EventModelingParser.ofCharSpanEventModelingTokenSpanDiagramParseContextEventModelingDocument(t9088_a, t9089_o, t9090_n, t9092_a, t9093_o, t9094_n, context, document);
			try {
				if ((!parser.parseModel()) || (lexerError != null)) {
					parser.report(source_a, source_o, source_n, context, lexerError);
					return null;
				}
				if (parser._duplicate.length > 0) {
					parser.reportDuplicate(source_a, source_o, source_n, context);
					return null;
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
		this._value.dispose();
		this._restored.dispose();
		this._ids.dispose();
		this._frames.dispose();
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	EventModelingToken take() {
		EventModelingToken token = this.tokens_a[this._tokens_o + this._at]!;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	int image(EventModelingToken token) {
		return (this._text_o + token.start) * 67108864 + token.length;
	}

	bool parseModel() {
		if (this.peek != 0) {
			return this.fail("Expecting keyword 'eventmodeling' but found");
		}
		this.take();
		while (true) {
			int t9097_s;
			bool? parsed = (((t9097_s = this.peek) == 1) || (t9097_s == 2)) ? this.parseFrame() : ((t9097_s == 3) ? this.parseEntity() : ((t9097_s == 4) ? this.parseData() : ((t9097_s == 5) ? this.parseNote() : ((t9097_s == 6) ? this.parseGwt() : ((t9097_s == 21) ? null : this.fail("Expecting end of file but found"))))));
			if (!((parsed != null) && (parsed! == true))) {
				return parsed == null;
			}
			this._cursor.advance(math.min(this.tokens_a[this._tokens_o + this._at]!.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
	}

	bool parseFrame() {
		int kind = (this.take().kind == 2) ? 1 : 0;
		if (this.peek != 18) {
			return this.fail("Expecting token of type 'EM_FID' but found");
		}
		EventModelingToken nameToken = this.take();
		int t9101_p = this.image(nameToken);
		Uint16List t9098_a = this.text_a;
		int t9099_o = t9101_p ~/ 67108864;
		int t9100_n = t9101_p % 67108864;
		String name = this.intern(t9098_a, t9099_o, t9100_n);
		Int32List type = Int32List(1);
		List<String?> identifier = List<String?>.filled(1, null);
		if ((!this.parseEntityType(type)) || (!this.parseQualifiedName(identifier))) {
			return false;
		}
		EventModelingFrame frame = EventModelingFrame();
		frame.kind = kind;
		frame.name = name;
		frame.entityType = type[0];
		frame.entityIdentifier = identifier[0]!;
		while (this.peek == 12) {
			this.take();
			if (this.peek != 18) {
				return this.fail("Expecting token of type 'EM_FID' but found");
			}
			int t9105_p = this.image(this.take());
			Uint16List t9102_a = this.text_a;
			int t9103_o = t9105_p ~/ 67108864;
			int t9104_n = t9105_p % 67108864;
			frame.sourceFrames.add(this.intern(t9102_a, t9103_o, t9104_n));
			this._guard.elements(++this._elements, this._cursor);
		}
		if (this.peek == 13) {
			this.take();
			if (this.peek != 17) {
				return this.fail("Expecting token of type 'EM_ID' but found");
			}
			int t9109_p = this.image(this.take());
			Uint16List t9106_a = this.text_a;
			int t9107_o = t9109_p ~/ 67108864;
			int t9108_n = t9109_p % 67108864;
			frame.dataReference = this.intern(t9106_a, t9107_o, t9108_n);
			if (this.peek != 14) {
				return this.fail("Expecting keyword ']]' but found");
			}
			this.take();
		}
		if (this.peek == 15) {
			Int32List dataType = Int32List(1);
			if (!this.parseDataType(dataType)) {
				return false;
			}
			frame.dataType = dataType[0];
			if (this.peek != 19) {
				return this.fail("Expecting token of type 'EM_DATA_INLINE' but found");
			}
		}
		if (this.peek == 19) {
			int t9113_p = this.image(this.take());
			Uint16List t9110_a = this.text_a;
			int t9111_o = t9113_p ~/ 67108864;
			int t9112_n = t9113_p % 67108864;
			frame.dataInline = this.store(t9110_a, t9111_o, t9112_n);
		}
		if (this._duplicate.length == 0) {
			if (this._frames.tryGetIndex(chars(name), 0, name.length, Int32List(1))) {
				this._duplicate = nameToken;
			} else {
				this._frames.getOrAddString(name);
			}
		}
		this._document.frames.add(frame);
		this._guard.elements(++this._elements, this._cursor);
		return true;
	}

	bool parseEntity() {
		this.take();
		List<String?> name = List<String?>.filled(1, null);
		if (!this.parseQualifiedName(name)) {
			return false;
		}
		this._document.entities.add(name[0]!);
		this._guard.elements(++this._elements, this._cursor);
		return true;
	}

	bool parseData() {
		this.take();
		if (this.peek != 17) {
			return this.fail("Expecting token of type 'EM_ID' but found");
		}
		int t9117_p = this.image(this.take());
		Uint16List t9114_a = this.text_a;
		int t9115_o = t9117_p ~/ 67108864;
		int t9116_n = t9117_p % 67108864;
		String name = this.intern(t9114_a, t9115_o, t9116_n);
		List<int?> dataType = List<int?>.filled(1, null);
		List<String?> block = List<String?>.filled(1, null);
		if (!this.parseDataBlock(dataType, block)) {
			return false;
		}
		EventModelingData t9118_new = EventModelingData();
		t9118_new.name = name;
		t9118_new.dataType = dataType[0];
		t9118_new.block = block[0]!;
		this._document.data.add(t9118_new);
		this._guard.elements(++this._elements, this._cursor);
		return true;
	}

	bool parseNote() {
		this.take();
		if (this.peek != 18) {
			return this.fail("Expecting token of type 'EM_FID' but found");
		}
		int t9122_p = this.image(this.take());
		Uint16List t9119_a = this.text_a;
		int t9120_o = t9122_p ~/ 67108864;
		int t9121_n = t9122_p % 67108864;
		String frame = this.intern(t9119_a, t9120_o, t9121_n);
		List<int?> dataType = List<int?>.filled(1, null);
		List<String?> block = List<String?>.filled(1, null);
		if (!this.parseDataBlock(dataType, block)) {
			return false;
		}
		EventModelingNote t9123_new = EventModelingNote();
		t9123_new.frame = frame;
		t9123_new.dataType = dataType[0];
		t9123_new.block = block[0]!;
		this._document.notes.add(t9123_new);
		this._guard.elements(++this._elements, this._cursor);
		return true;
	}

	bool parseGwt() {
		this.take();
		if (this.peek != 18) {
			return this.fail("Expecting token of type 'EM_FID' but found");
		}
		EventModelingGwt gwt = EventModelingGwt();
		int t9127_p = this.image(this.take());
		Uint16List t9124_a = this.text_a;
		int t9125_o = t9127_p ~/ 67108864;
		int t9126_n = t9127_p % 67108864;
		gwt.frame = this.intern(t9124_a, t9125_o, t9126_n);
		if (this.peek != 7) {
			return this.fail("Expecting keyword 'given' but found");
		}
		this.take();
		if (!this.parseGwtStatements(gwt.given)) {
			return false;
		}
		if (this.peek == 8) {
			this.take();
			if (!this.parseGwtStatements(gwt.when)) {
				return false;
			}
		}
		if (this.peek != 9) {
			return this.fail("Expecting keyword 'then' but found");
		}
		this.take();
		if (!this.parseGwtStatements(gwt.then)) {
			return false;
		}
		this._document.gwts.add(gwt);
		this._guard.elements(++this._elements, this._cursor);
		return true;
	}

	bool parseGwtStatements(List<EventModelingGwtStatement> statements) {
		do {
			Int32List type = Int32List(1);
			if (!this.parseEntityType(type)) {
				return false;
			}
			if (this.peek != 17) {
				return this.fail("Expecting token of type 'EM_ID' but found");
			}
			EventModelingGwtStatement t9128_new = EventModelingGwtStatement();
			t9128_new.entityType = type[0];
			int t9132_p = this.image(this.take());
			Uint16List t9129_a = this.text_a;
			int t9130_o = t9132_p ~/ 67108864;
			int t9131_n = t9132_p % 67108864;
			t9128_new.entity = this.intern(t9129_a, t9130_o, t9131_n);
			statements.add(t9128_new);
			this._guard.elements(++this._elements, this._cursor);
		} while (this.peek == 10);
		return true;
	}

	bool parseEntityType(Int32List type) {
		if (this.peek != 10) {
			type[0] = 0;
			return this.fail("Expecting: one of these possible Token sequences:\n  1. [rmo]\n  2. [readmodel]\n  3. [ui]\n  4. [cmd]\n  5. [command]\n  6. [evt]\n  7. [event]\n  8. [pcr]\n  9. [processor]\nbut found:");
		}
		int t9136_p = this.image(this.take());
		Uint16List t9133_a = this.text_a;
		int t9134_o = t9136_p ~/ 67108864;
		int t9135_n = t9136_p % 67108864;
		type[0] = EventModelingLexer.entityType(t9133_a, t9134_o, t9135_n)!;
		return true;
	}

	bool parseDataType(Int32List type) {
		type[0] = 0;
		this.take();
		if (this.peek != 11) {
			return this.fail("Expecting: one of these possible Token sequences:\n  1. [json]\n  2. [jsobj]\n  3. [figma]\n  4. [salt]\n  5. [uri]\n  6. [md]\n  7. [html]\n  8. [text]\nbut found:");
		}
		int t9140_p = this.image(this.take());
		Uint16List t9137_a = this.text_a;
		int t9138_o = t9140_p ~/ 67108864;
		int t9139_n = t9140_p % 67108864;
		type[0] = EventModelingLexer.dataType(t9137_a, t9138_o, t9139_n)!;
		if (this.peek != 15) {
			return this.fail("Expecting keyword '`' but found");
		}
		this.take();
		return true;
	}

	bool parseDataBlock(List<int?> dataType, List<String?> block) {
		dataType[0] = null;
		block[0] = "";
		if (this.peek == 15) {
			Int32List type = Int32List(1);
			if (!this.parseDataType(type)) {
				return false;
			}
			dataType[0] = type[0];
		}
		if (this.peek != 20) {
			return this.fail("Expecting token of type 'EM_DATA_BLOCK' but found");
		}
		int image_p = this.image(this.take());
		Uint16List image_a = this.text_a;
		int image_o = image_p ~/ 67108864;
		int image_n = image_p % 67108864;
		int t9141_s = CharSpan.lastIndexOfCharSpanChar(image_a, image_o, image_n, 125) + 1;
		block[0] = this.store(image_a, image_o, t9141_s);
		return true;
	}

	bool parseQualifiedName(List<String?> name) {
		name[0] = "";
		if (this.peek != 17) {
			return this.fail("Expecting token of type 'EM_ID' but found");
		}
		EventModelingToken first = this.take();
		if (this.peek != 16) {
			int t9145_p = this.image(first);
			Uint16List t9142_a = this.text_a;
			int t9143_o = t9145_p ~/ 67108864;
			int t9144_n = t9145_p % 67108864;
			name[0] = this.intern(t9142_a, t9143_o, t9144_n);
			return true;
		}
		this._value.truncate(0);
		int t9149_p = this.image(first);
		Uint16List t9146_a = this.text_a;
		int t9147_o = t9149_p ~/ 67108864;
		int t9148_n = t9149_p % 67108864;
		this._value.addRange(t9146_a, t9147_o, t9148_n);
		while (this.peek == 16) {
			this.take();
			if (this.peek != 17) {
				return this.fail("Expecting token of type 'EM_ID' but found");
			}
			this._value.add(46);
			int t9153_p = this.image(this.take());
			Uint16List t9150_a = this.text_a;
			int t9151_o = t9153_p ~/ 67108864;
			int t9152_n = t9153_p % 67108864;
			this._value.addRange(t9150_a, t9151_o, t9152_n);
		}
		int t9157_p = this._value.asSpan();
		Uint16List t9154_a = this._value._items ?? emptyU16;
		int t9155_o = t9157_p ~/ 67108864;
		int t9156_n = t9157_p % 67108864;
		name[0] = this.intern(t9154_a, t9155_o, t9156_n);
		return true;
	}

	String intern(Uint16List id_a, int id_o, int id_n) {
		return this._ids.getItem(this._ids.getOrAddCharSpan(id_a, id_o, id_n));
	}

	String store(Uint16List value_a, int value_o, int value_n) {
		if (!FlowchartText.hasPlaceholder(value_a, value_o, value_n)) {
			return String.fromCharCodes(value_a, value_o, value_o + value_n);
		}
		this._restored.truncate(0);
		FlowchartText.restore(value_a, value_o, value_n, this._restored);
		int t9161_p = this._restored.asSpan();
		Uint16List t9158_a = this._restored._items ?? emptyU16;
		int t9159_o = t9161_p ~/ 67108864;
		int t9160_n = t9161_p % 67108864;
		return String.fromCharCodes(t9158_a, t9159_o, t9159_o + t9160_n);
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
			EventModelingToken token = this.tokens_a[this._tokens_o + this._errorAt]!;
			String at = "line ?, column ?";
			if (token.kind != 21) {
				(int, int) t9162_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
				int line = t9162_t.$1;
				int column = t9162_t.$2;
				at = "line ${line}, column ${column}";
			}
			String t9171_c;
			if (this._error!.endsWith(String.fromCharCode(58))) {
				int t9166_p = this.image(token);
				Uint16List t9163_a = this.text_a;
				int t9164_o = t9166_p ~/ 67108864;
				int t9165_n = t9166_p % 67108864;
				t9171_c = " '${String.fromCharCodes(t9163_a, t9164_o, t9164_o + t9165_n)}'";
			} else {
				int t9170_p = this.image(token);
				Uint16List t9167_a = this.text_a;
				int t9168_o = t9170_p ~/ 67108864;
				int t9169_n = t9170_p % 67108864;
				t9171_c = " `${String.fromCharCodes(t9167_a, t9168_o, t9168_o + t9169_n)}`.";
			}
			String found = t9171_c;
			parserError = "Parse error on ${at}: ${this._error!}${found}";
		}
		EventModelingToken refused = (this._error == null) ? (EventModelingToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, emptyI32, 0, 0);
	}

	void reportDuplicate(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		(int, int) t9172_t = TextPosition.of(this.text_a, this._text_o, this._text_n, this._duplicate.start);
		int line = t9172_t.$1;
		int t9176_p = this.image(this._duplicate);
		Uint16List t9173_a = this.text_a;
		int t9174_o = t9176_p ~/ 67108864;
		int t9175_n = t9176_p % 67108864;
		String message = "Duplicate event modeling frame ID \"${String.fromCharCodes(t9173_a, t9174_o, t9174_o + t9175_n)}\" on line ${line}";
		LangiumError.add(context, message, source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, null, this._duplicate.start, this._duplicate.length, emptyI32, 0, 0);
	}
}
