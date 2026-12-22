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
		int t9213_o = text_o;
		int t9214_n = text_n;
		this.text_a = text_a;
		this._text_o = t9213_o;
		this._text_n = t9214_n;
		int t9215_o = tokens_o;
		int t9216_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t9215_o;
		this._tokens_n = t9216_n;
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
			int t9221_p = text.asSpan();
			Uint16List t9218_a = text._items ?? emptyU16;
			int t9219_o = t9221_p ~/ 67108864;
			int t9220_n = t9221_p % 67108864;
			String? lexerError = EventModelingLexer.lex(t9218_a, t9219_o, t9220_n, tokens);
			EventModelingDocument document = EventModelingDocument();
			int t9225_p = text.asSpan();
			Uint16List t9222_a = text._items ?? emptyU16;
			int t9223_o = t9225_p ~/ 67108864;
			int t9224_n = t9225_p % 67108864;
			int t9229_p = tokens.asSpan();
			List<EventModelingToken?> t9226_a = tokens._items ?? (const <EventModelingToken?>[]);
			int t9227_o = t9229_p ~/ 67108864;
			int t9228_n = t9229_p % 67108864;
			EventModelingParser parser = EventModelingParser.ofCharSpanEventModelingTokenSpanDiagramParseContextEventModelingDocument(t9222_a, t9223_o, t9224_n, t9226_a, t9227_o, t9228_n, context, document);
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
			int t9231_s;
			bool? parsed = (((t9231_s = this.peek) == 1) || (t9231_s == 2)) ? this.parseFrame() : ((t9231_s == 3) ? this.parseEntity() : ((t9231_s == 4) ? this.parseData() : ((t9231_s == 5) ? this.parseNote() : ((t9231_s == 6) ? this.parseGwt() : ((t9231_s == 21) ? null : this.fail("Expecting end of file but found"))))));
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
		int t9235_p = this.image(nameToken);
		Uint16List t9232_a = this.text_a;
		int t9233_o = t9235_p ~/ 67108864;
		int t9234_n = t9235_p % 67108864;
		String name = this.intern(t9232_a, t9233_o, t9234_n);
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
			int t9239_p = this.image(this.take());
			Uint16List t9236_a = this.text_a;
			int t9237_o = t9239_p ~/ 67108864;
			int t9238_n = t9239_p % 67108864;
			frame.sourceFrames.add(this.intern(t9236_a, t9237_o, t9238_n));
			this._guard.elements(++this._elements, this._cursor);
		}
		if (this.peek == 13) {
			this.take();
			if (this.peek != 17) {
				return this.fail("Expecting token of type 'EM_ID' but found");
			}
			int t9243_p = this.image(this.take());
			Uint16List t9240_a = this.text_a;
			int t9241_o = t9243_p ~/ 67108864;
			int t9242_n = t9243_p % 67108864;
			frame.dataReference = this.intern(t9240_a, t9241_o, t9242_n);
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
			int t9247_p = this.image(this.take());
			Uint16List t9244_a = this.text_a;
			int t9245_o = t9247_p ~/ 67108864;
			int t9246_n = t9247_p % 67108864;
			frame.dataInline = this.store(t9244_a, t9245_o, t9246_n);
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
		int t9251_p = this.image(this.take());
		Uint16List t9248_a = this.text_a;
		int t9249_o = t9251_p ~/ 67108864;
		int t9250_n = t9251_p % 67108864;
		String name = this.intern(t9248_a, t9249_o, t9250_n);
		List<int?> dataType = List<int?>.filled(1, null);
		List<String?> block = List<String?>.filled(1, null);
		if (!this.parseDataBlock(dataType, block)) {
			return false;
		}
		EventModelingData t9252_new = EventModelingData();
		t9252_new.name = name;
		t9252_new.dataType = dataType[0];
		t9252_new.block = block[0]!;
		this._document.data.add(t9252_new);
		this._guard.elements(++this._elements, this._cursor);
		return true;
	}

	bool parseNote() {
		this.take();
		if (this.peek != 18) {
			return this.fail("Expecting token of type 'EM_FID' but found");
		}
		int t9256_p = this.image(this.take());
		Uint16List t9253_a = this.text_a;
		int t9254_o = t9256_p ~/ 67108864;
		int t9255_n = t9256_p % 67108864;
		String frame = this.intern(t9253_a, t9254_o, t9255_n);
		List<int?> dataType = List<int?>.filled(1, null);
		List<String?> block = List<String?>.filled(1, null);
		if (!this.parseDataBlock(dataType, block)) {
			return false;
		}
		EventModelingNote t9257_new = EventModelingNote();
		t9257_new.frame = frame;
		t9257_new.dataType = dataType[0];
		t9257_new.block = block[0]!;
		this._document.notes.add(t9257_new);
		this._guard.elements(++this._elements, this._cursor);
		return true;
	}

	bool parseGwt() {
		this.take();
		if (this.peek != 18) {
			return this.fail("Expecting token of type 'EM_FID' but found");
		}
		EventModelingGwt gwt = EventModelingGwt();
		int t9261_p = this.image(this.take());
		Uint16List t9258_a = this.text_a;
		int t9259_o = t9261_p ~/ 67108864;
		int t9260_n = t9261_p % 67108864;
		gwt.frame = this.intern(t9258_a, t9259_o, t9260_n);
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
			EventModelingGwtStatement t9262_new = EventModelingGwtStatement();
			t9262_new.entityType = type[0];
			int t9266_p = this.image(this.take());
			Uint16List t9263_a = this.text_a;
			int t9264_o = t9266_p ~/ 67108864;
			int t9265_n = t9266_p % 67108864;
			t9262_new.entity = this.intern(t9263_a, t9264_o, t9265_n);
			statements.add(t9262_new);
			this._guard.elements(++this._elements, this._cursor);
		} while (this.peek == 10);
		return true;
	}

	bool parseEntityType(Int32List type) {
		if (this.peek != 10) {
			type[0] = 0;
			return this.fail("Expecting: one of these possible Token sequences:\n  1. [rmo]\n  2. [readmodel]\n  3. [ui]\n  4. [cmd]\n  5. [command]\n  6. [evt]\n  7. [event]\n  8. [pcr]\n  9. [processor]\nbut found:");
		}
		int t9270_p = this.image(this.take());
		Uint16List t9267_a = this.text_a;
		int t9268_o = t9270_p ~/ 67108864;
		int t9269_n = t9270_p % 67108864;
		type[0] = EventModelingLexer.entityType(t9267_a, t9268_o, t9269_n)!;
		return true;
	}

	bool parseDataType(Int32List type) {
		type[0] = 0;
		this.take();
		if (this.peek != 11) {
			return this.fail("Expecting: one of these possible Token sequences:\n  1. [json]\n  2. [jsobj]\n  3. [figma]\n  4. [salt]\n  5. [uri]\n  6. [md]\n  7. [html]\n  8. [text]\nbut found:");
		}
		int t9274_p = this.image(this.take());
		Uint16List t9271_a = this.text_a;
		int t9272_o = t9274_p ~/ 67108864;
		int t9273_n = t9274_p % 67108864;
		type[0] = EventModelingLexer.dataType(t9271_a, t9272_o, t9273_n)!;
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
		int t9275_s = CharSpan.lastIndexOfCharSpanChar(image_a, image_o, image_n, 125) + 1;
		block[0] = this.store(image_a, image_o, t9275_s);
		return true;
	}

	bool parseQualifiedName(List<String?> name) {
		name[0] = "";
		if (this.peek != 17) {
			return this.fail("Expecting token of type 'EM_ID' but found");
		}
		EventModelingToken first = this.take();
		if (this.peek != 16) {
			int t9279_p = this.image(first);
			Uint16List t9276_a = this.text_a;
			int t9277_o = t9279_p ~/ 67108864;
			int t9278_n = t9279_p % 67108864;
			name[0] = this.intern(t9276_a, t9277_o, t9278_n);
			return true;
		}
		this._value.truncate(0);
		int t9283_p = this.image(first);
		Uint16List t9280_a = this.text_a;
		int t9281_o = t9283_p ~/ 67108864;
		int t9282_n = t9283_p % 67108864;
		this._value.addRange(t9280_a, t9281_o, t9282_n);
		while (this.peek == 16) {
			this.take();
			if (this.peek != 17) {
				return this.fail("Expecting token of type 'EM_ID' but found");
			}
			this._value.add(46);
			int t9287_p = this.image(this.take());
			Uint16List t9284_a = this.text_a;
			int t9285_o = t9287_p ~/ 67108864;
			int t9286_n = t9287_p % 67108864;
			this._value.addRange(t9284_a, t9285_o, t9286_n);
		}
		int t9291_p = this._value.asSpan();
		Uint16List t9288_a = this._value._items ?? emptyU16;
		int t9289_o = t9291_p ~/ 67108864;
		int t9290_n = t9291_p % 67108864;
		name[0] = this.intern(t9288_a, t9289_o, t9290_n);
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
		int t9295_p = this._restored.asSpan();
		Uint16List t9292_a = this._restored._items ?? emptyU16;
		int t9293_o = t9295_p ~/ 67108864;
		int t9294_n = t9295_p % 67108864;
		return String.fromCharCodes(t9292_a, t9293_o, t9293_o + t9294_n);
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
				(int, int) t9296_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
				int line = t9296_t.$1;
				int column = t9296_t.$2;
				at = "line ${line}, column ${column}";
			}
			String t9305_c;
			if (this._error!.endsWith(String.fromCharCode(58))) {
				int t9300_p = this.image(token);
				Uint16List t9297_a = this.text_a;
				int t9298_o = t9300_p ~/ 67108864;
				int t9299_n = t9300_p % 67108864;
				t9305_c = " '${String.fromCharCodes(t9297_a, t9298_o, t9298_o + t9299_n)}'";
			} else {
				int t9304_p = this.image(token);
				Uint16List t9301_a = this.text_a;
				int t9302_o = t9304_p ~/ 67108864;
				int t9303_n = t9304_p % 67108864;
				t9305_c = " `${String.fromCharCodes(t9301_a, t9302_o, t9302_o + t9303_n)}`.";
			}
			String found = t9305_c;
			parserError = "Parse error on ${at}: ${this._error!}${found}";
		}
		EventModelingToken refused = (this._error == null) ? (EventModelingToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, emptyI32, 0, 0);
	}

	void reportDuplicate(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		(int, int) t9306_t = TextPosition.of(this.text_a, this._text_o, this._text_n, this._duplicate.start);
		int line = t9306_t.$1;
		int t9310_p = this.image(this._duplicate);
		Uint16List t9307_a = this.text_a;
		int t9308_o = t9310_p ~/ 67108864;
		int t9309_n = t9310_p % 67108864;
		String message = "Duplicate event modeling frame ID \"${String.fromCharCodes(t9307_a, t9308_o, t9308_o + t9309_n)}\" on line ${line}";
		LangiumError.add(context, message, source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, null, this._duplicate.start, this._duplicate.length, emptyI32, 0, 0);
	}
}
