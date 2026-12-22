// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<WardleyToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late WardleyDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	int _elements = 0;
	String? _error = null;
	int _errorAt = 0;
	PooledChars _value = PooledChars();
	PooledChars _restored = PooledChars();

	WardleyParser.ofCharSpanWardleyTokenSpanDiagramParseContextWardleyDocument(Uint16List text_a, int text_o, int text_n, List<WardleyToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, WardleyDocument document) {
		int t17563_o = text_o;
		int t17564_n = text_n;
		this.text_a = text_a;
		this._text_o = t17563_o;
		this._text_n = t17564_n;
		int t17565_o = tokens_o;
		int t17566_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t17565_o;
		this._tokens_n = t17566_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanResourceLimits(text_a, text_o, text_n, context.limits);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	WardleyParser();

	WardleyParser._copy(WardleyParser other) {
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
		this._value = other._value.copy();
		this._restored = other._restored.copy();
	}

	WardleyParser copy() {
		return WardleyParser._copy(this);
	}

	static WardleyDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<WardleyToken> tokens = PooledList<WardleyToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t17571_p = text.asSpan();
			Uint16List t17568_a = text._items ?? emptyU16;
			int t17569_o = t17571_p ~/ 67108864;
			int t17570_n = t17571_p % 67108864;
			String? lexerError = WardleyLexer.lex(t17568_a, t17569_o, t17570_n, tokens);
			WardleyDocument document = WardleyDocument();
			int t17575_p = text.asSpan();
			Uint16List t17572_a = text._items ?? emptyU16;
			int t17573_o = t17575_p ~/ 67108864;
			int t17574_n = t17575_p % 67108864;
			int t17579_p = tokens.asSpan();
			List<WardleyToken?> t17576_a = tokens._items ?? (const <WardleyToken?>[]);
			int t17577_o = t17579_p ~/ 67108864;
			int t17578_n = t17579_p % 67108864;
			WardleyParser parser = WardleyParser.ofCharSpanWardleyTokenSpanDiagramParseContextWardleyDocument(t17572_a, t17573_o, t17574_n, t17576_a, t17577_o, t17578_n, context, document);
			try {
				bool parsed = parser.parseWardley();
				if ((lexerError != null) || (!parsed)) {
					parser.report(source_a, source_o, source_n, context, lexerError);
					return null;
				}
			} finally {
				parser.dispose();
			}
			String? error = null;
			if ((error = WardleyParser.populateError(document)) != null) {
				(int, int) t17582_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
				int line = t17582_t.$1;
				context.addErrorStringIntInt(error!, line, 1);
				return null;
			}
			return document;
		} finally {
			text.dispose();
			tokens.dispose();
		}
	}

	static String? populateError(WardleyDocument document) {
		List<WardleyAnchor> t17583_l = document.anchors;
		int t17584_n = t17583_l.length;
		for (int t17585_i = 0; t17585_i < t17584_n; t17585_i++) {
			WardleyAnchor anchor = t17583_l[t17585_i];
			{
				String? error = null;
				if ((error = WardleyParser.coordinatesError(anchor.visibility, anchor.evolution, 0, anchor.name, 0.0)) != null) {
					return error!;
				}
			}
		}
		List<WardleyComponent> t17587_l = document.components;
		int t17588_n = t17587_l.length;
		for (int t17589_i = 0; t17589_i < t17588_n; t17589_i++) {
			WardleyComponent component = t17587_l[t17589_i];
			{
				String? error = null;
				if ((error = WardleyParser.coordinatesError(component.visibility, component.evolution, 1, component.name, 0.0)) != null) {
					return error!;
				}
			}
		}
		List<WardleyNote> t17591_l = document.notes;
		int t17592_n = t17591_l.length;
		for (int t17593_i = 0; t17593_i < t17592_n; t17593_i++) {
			WardleyNote note = t17591_l[t17593_i];
			{
				String? error = null;
				if ((error = WardleyParser.coordinatesError(note.visibility, note.evolution, 2, note.text, 0.0)) != null) {
					return error!;
				}
			}
		}
		PooledStringTable ids = PooledStringTable();
		try {
			List<WardleyAnchor> t17596_l = document.anchors;
			int t17597_n = t17596_l.length;
			for (int t17598_i = 0; t17598_i < t17597_n; t17598_i++) {
				WardleyAnchor anchor = t17596_l[t17598_i];
				{
					ids.getOrAddString(anchor.name);
				}
			}
			List<WardleyComponent> t17599_l = document.components;
			int t17600_n = t17599_l.length;
			for (int t17601_i = 0; t17601_i < t17600_n; t17601_i++) {
				WardleyComponent component = t17599_l[t17601_i];
				{
					ids.getOrAddString(component.name);
				}
			}
			List<WardleyPipeline> pipelines = document.pipelines;
			for (int i = 0; i < pipelines.length; i++) {
				WardleyPipeline pipeline = pipelines[i];
				if (!WardleyParser.isNode(ids, pipelines, i, pipeline.parent)) {
					return "Pipeline \"${pipeline.parent}\" must reference an existing component with coordinates.";
				}
				List<WardleyPipelineComponent> t17602_l = pipeline.components;
				int t17603_n = t17602_l.length;
				for (int t17604_i = 0; t17604_i < t17603_n; t17604_i++) {
					WardleyPipelineComponent component = t17602_l[t17604_i];
					{
						if (!WardleyParser.inRange(component.evolution)) {
							return WardleyParser.message(3, component.name, 0.0, " evolution", component.evolution);
						}
					}
				}
			}
			List<WardleyEvolve> t17605_l = document.evolves;
			int t17606_n = t17605_l.length;
			for (int t17607_i = 0; t17607_i < t17606_n; t17607_i++) {
				WardleyEvolve evolve = t17605_l[t17607_i];
				{
					if ((!WardleyParser.inRange(evolve.target)) && WardleyParser.isNode(ids, pipelines, pipelines.length, evolve.component)) {
						return WardleyParser.message(4, evolve.component, 0.0, "", evolve.target);
					}
				}
			}
		} finally {
			ids.dispose();
		}
		String? boxError = null;
		WardleyPosition? t17608_p;
		if (((t17608_p = document.annotationsBox) != null) && ((boxError = WardleyParser.coordinatesError(t17608_p!.visibility, t17608_p!.evolution, 5, "", 0.0)) != null)) {
			return boxError!;
		}
		List<WardleyAnnotation> t17610_l = document.annotations;
		int t17611_n = t17610_l.length;
		for (int t17612_i = 0; t17612_i < t17611_n; t17612_i++) {
			WardleyAnnotation annotation = t17610_l[t17612_i];
			{
				String? error = null;
				if ((error = WardleyParser.coordinatesError(annotation.visibility, annotation.evolution, 6, "", annotation.number)) != null) {
					return error!;
				}
			}
		}
		List<WardleyAccelerator> t17614_l = document.accelerators;
		int t17615_n = t17614_l.length;
		for (int t17616_i = 0; t17616_i < t17615_n; t17616_i++) {
			WardleyAccelerator accelerator = t17614_l[t17616_i];
			{
				String? error = null;
				if ((error = WardleyParser.coordinatesError(accelerator.visibility, accelerator.evolution, 7, accelerator.name, 0.0)) != null) {
					return error!;
				}
			}
		}
		List<WardleyAccelerator> t17618_l = document.deaccelerators;
		int t17619_n = t17618_l.length;
		for (int t17620_i = 0; t17620_i < t17619_n; t17620_i++) {
			WardleyAccelerator deaccelerator = t17618_l[t17620_i];
			{
				String? error = null;
				if ((error = WardleyParser.coordinatesError(deaccelerator.visibility, deaccelerator.evolution, 8, deaccelerator.name, 0.0)) != null) {
					return error!;
				}
			}
		}
		return null;
	}

	static bool isNode(PooledStringTable ids, List<WardleyPipeline> pipelines, int pipelineCount, String id) {
		if (ids.tryGetIndex(chars(id), 0, id.length, Int32List(1))) {
			return true;
		}
		for (int i = 0; i < pipelineCount; i++) {
			String parent = pipelines[i].parent;
			if (((id.length > parent.length) && id.startsWith(parent)) && (id.codeUnitAt(parent.length) == 95)) {
				Uint16List name_a = chars(id);
				int name_o = parent.length + 1;
				int name_n = id.length - (parent.length + 1);
				List<WardleyPipelineComponent> t17622_l = pipelines[i].components;
				int t17623_n = t17622_l.length;
				for (int t17624_i = 0; t17624_i < t17623_n; t17624_i++) {
					WardleyPipelineComponent component = t17622_l[t17624_i];
					{
						if (CharSpan.sequenceEqual(name_a, name_o, name_n, chars(component.name), 0, component.name.length)) {
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	static String? coordinatesError(double visibility, double evolution, int subject, String name, double number) {
		return (!WardleyParser.inRange(evolution)) ? WardleyParser.message(subject, name, number, " evolution", evolution) : ((!WardleyParser.inRange(visibility)) ? WardleyParser.message(subject, name, number, " visibility", visibility) : null);
	}

	static bool inRange(double value) {
		double t17625_p;
		return !(((t17625_p = (value <= 1.0) ? (value * 100.0) : value) < 0.0) || (t17625_p > 100.0));
	}

	static String message(int subject, String name, double number, String field, double value) {
		String context = (subject == 0) ? "Anchor \"${name}\"" : ((subject == 1) ? "Component \"${name}\"" : ((subject == 2) ? "Note \"${name}\"" : ((subject == 3) ? "Pipeline component \"${name}\"" : ((subject == 4) ? "Evolve target for \"${name}\"" : ((subject == 5) ? "Annotations box" : ((subject == 6) ? "Annotation ${JsNumber.toString_(number)}" : ((subject == 7) ? "Accelerator \"${name}\"" : "Deaccelerator \"${name}\"")))))));
		return "${context}${field} must be between 0-1 (decimal) or 0-100 (percentage). Received: ${JsNumber.toString_(value)}";
	}

	void dispose() {
		this._value.dispose();
		this._restored.dispose();
	}

	WardleyToken get current {
		return this.tokens_a[this._tokens_o + this._at]!;
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	int peekAt(int ahead) {
		return this.tokens_a[this._tokens_o + math.min(this._at + ahead, this._tokens_n - 1)]!.kind;
	}

	WardleyToken take() {
		WardleyToken token = this.tokens_a[this._tokens_o + this._at]!;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseWardley() {
		this.skipNewLines();
		if (this.peek != 16) {
			return this.fail("Expecting token of type 'KW_WARDLEY' but found");
		}
		this.take();
		while (true) {
			int t17626_s;
			bool? parsed = ((t17626_s = this.peek) == 37) ? this.skip() : ((((t17626_s == 31) || (t17626_s == 32)) || (t17626_s == 33)) ? this.parseTitleOrAccessibility() : ((t17626_s == 17) ? this.parseSize() : ((t17626_s == 18) ? this.parseEvolution() : ((t17626_s == 19) ? this.parseAnchor() : ((t17626_s == 20) ? this.parseComponent() : ((((t17626_s == 35) || (t17626_s == 36)) || (t17626_s == 30)) ? this.parseLink() : ((t17626_s == 23) ? this.parseEvolve() : ((t17626_s == 24) ? this.parsePipeline() : ((t17626_s == 25) ? this.parseNote() : ((t17626_s == 26) ? this.parseAnnotations() : ((t17626_s == 27) ? this.parseAnnotation() : (((t17626_s == 28) || (t17626_s == 29)) ? this.parseAccelerator() : ((t17626_s == 38) ? null : this.fail("Expecting token of type 'EOF' but found"))))))))))))));
			if (parsed == null) {
				return true;
			}
			if (!parsed!) {
				return false;
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
	}

	bool skip() {
		this.take();
		return true;
	}

	bool parseTitleOrAccessibility() {
		WardleyToken token = this.take();
		Uint16List text_a = this.text_a;
		int text_o = this._text_o + token.start;
		int text_n = token.length;
		this._value.truncate(0);
		int t17627_s = token.kind;
		if (t17627_s == 31) {
			CommonTerminals.accDescrValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityDescription = this.store();
		} else if (t17627_s == 32) {
			CommonTerminals.accTitleValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityTitle = this.store();
		} else {
			CommonTerminals.titleValue(text_a, text_o, text_n, this._value);
			this._document.diagramTitle = this.store();
		}
		return this.parseEndOfLine();
	}

	bool parseSize() {
		this.take();
		if ((!this.expect(0, "'['")) || (!this.expect(34, "'INT'"))) {
			return false;
		}
		double width = this.int_(this.tokens_a[this._tokens_o + (this._at - 1)]!);
		if ((!this.expect(1, "','")) || (!this.expect(34, "'INT'"))) {
			return false;
		}
		double height = this.int_(this.tokens_a[this._tokens_o + (this._at - 1)]!);
		if ((!this.expect(2, "']'")) || (!this.parseEndOfLine())) {
			return false;
		}
		this._document.size = WardleySize.ofDoubleDouble(width, height);
		return true;
	}

	bool parseEvolution() {
		this.take();
		List<WardleyStage> stages = this._document.stages;
		stages.clear();
		if (!this.parseStage(stages)) {
			return false;
		}
		if (this.peek != 11) {
			return this.fail("Expecting token of type 'ARROW' but found");
		}
		while (this.peek == 11) {
			this.take();
			if (!this.parseStage(stages)) {
				return false;
			}
		}
		if (!this.parseEndOfLine()) {
			return false;
		}
		this.counted(stages.length);
		return true;
	}

	bool parseStage(List<WardleyStage> stages) {
		if (!this.nameValue()) {
			return false;
		}
		WardleyStage stage = WardleyStage(this.store());
		stages.add(stage);
		if (this.peek == 3) {
			this.take();
			if (!this.expect(10, "'WARDLEY_NUMBER'")) {
				return false;
			}
			stage.boundary = this.decimal(this.tokens_a[this._tokens_o + (this._at - 1)]!);
		}
		if (this.peek != 4) {
			return true;
		}
		this.take();
		if (!this.nameValue()) {
			return false;
		}
		stage.secondName = this.store();
		return true;
	}

	bool parseAnchor() {
		this.take();
		if (!this.nameValue()) {
			return false;
		}
		String name = this.store();
		List<WardleyPosition?> position = List<WardleyPosition?>.filled(1, null);
		if ((!this.parsePosition(position)) || (!this.parseEndOfLine())) {
			return false;
		}
		this._document.anchors.add(WardleyAnchor(name, position[0]!.visibility, position[0]!.evolution));
		this.counted(1);
		return true;
	}

	bool parseComponent() {
		this.take();
		if (!this.nameValue()) {
			return false;
		}
		String name = this.store();
		List<WardleyPosition?> position = List<WardleyPosition?>.filled(1, null);
		if (!this.parsePosition(position)) {
			return false;
		}
		WardleyComponent component = WardleyComponent(name, position[0]!.visibility, position[0]!.evolution);
		if (this.peek == 21) {
			WardleyOffset? t17628_p;
			if ((t17628_p = this.parseLabel()) == null) {
				return false;
			}
			component.label = t17628_p!;
		}
		if ((this.peek == 5) && (this.peekAt(1) == 15)) {
			this.take();
			component.strategy = this.strategy(this.take());
			if (!this.expect(6, "')'")) {
				return false;
			}
		}
		if (this.peek == 22) {
			this.take();
			component.inertia = true;
		} else if ((this.peek == 5) && (this.peekAt(1) == 22)) {
			this.take();
			this.take();
			component.inertia = true;
			if (!this.expect(6, "')'")) {
				return false;
			}
		}
		if (!this.parseEndOfLine()) {
			return false;
		}
		this._document.components.add(component);
		this.counted(1);
		return true;
	}

	WardleyOffset? parseLabel() {
		this.take();
		double? t17629_p = null;
		double? t17630_p = null;
		if (((((!this.expect(0, "'['")) || ((t17629_p = this.signedInt()) == null)) || (!this.expect(1, "','"))) || ((t17630_p = this.signedInt()) == null)) || (!this.expect(2, "']'"))) {
			return null;
		}
		return WardleyOffset.ofDoubleDouble(t17629_p!, t17630_p!);
	}

	double? signedInt() {
		bool negative = false;
		if (this.peek == 7) {
			this.take();
			negative = true;
		}
		if (!this.expect(34, "'INT'")) {
			return null;
		}
		double value = this.int_(this.tokens_a[this._tokens_o + (this._at - 1)]!);
		return negative ? ((-1.0) * value) : value;
	}

	bool parseLink() {
		this.nameValue();
		WardleyLink link = WardleyLink(this.store(), "");
		if (this.peek == 12) {
			link.fromPort = this.port(this.take());
		}
		int t17631_p;
		if (((t17631_p = this.peek) == 13) || (t17631_p == 11)) {
			this.setArrow(link, this.take());
		}
		if (!this.nameValue()) {
			return false;
		}
		link.to = this.store();
		if (this.peek == 12) {
			link.toPort = this.port(this.take());
		}
		if (this.peek == 14) {
			WardleyToken token = this.take();
			this._value.truncate(0);
			int t17635_p = WardleyParser.trim(this.text_a, this._text_o + (token.start + 1), token.length - 1);
			Uint16List t17632_a = this.text_a;
			int t17633_o = t17635_p ~/ 67108864;
			int t17634_n = t17635_p % 67108864;
			this._value.addRange(t17632_a, t17633_o, t17634_n);
			link.label = this.store();
		}
		if (!this.parseEndOfLine()) {
			return false;
		}
		this._document.links.add(link);
		this.counted(1);
		return true;
	}

	void setArrow(WardleyLink link, WardleyToken token) {
		Uint16List text_a = this.text_a;
		int text_o = this._text_o + token.start;
		int text_n = token.length;
		if (CharSpan.isText(text_a, text_o, text_n, "->")) {
			link.arrow = 0;
			return;
		} else if (CharSpan.isText(text_a, text_o, text_n, "-->")) {
			link.arrow = 1;
			return;
		} else if (CharSpan.isText(text_a, text_o, text_n, "-.->")) {
			link.arrow = 2;
			return;
		} else if (CharSpan.isText(text_a, text_o, text_n, ">")) {
			link.arrow = 3;
			return;
		}
		int close = CharSpan.lastIndexOfCharSpanChar(text_a, text_o, text_n, 39);
		this._value.truncate(0);
		this._value.addRange(text_a, text_o + 2, close - 2);
		link.arrow = 4;
		link.arrowLabel = this.store();
		Uint16List flow_a = text_a;
		int flow_o = text_o + (close + 1);
		int flow_n = text_n - (close + 1);
		link.arrowFlow = CharSpan.isText(flow_a, flow_o, flow_n, "<>") ? 2 : (CharSpan.isText(flow_a, flow_o, flow_n, "<") ? 1 : 0);
	}

	int port(WardleyToken token) {
		Uint16List port_a = this.text_a;
		int port_o = this._text_o + token.start;
		int port_n = token.length;
		return CharSpan.isText(port_a, port_o, port_n, "+<>") ? 2 : (CharSpan.isText(port_a, port_o, port_n, "+<") ? 1 : 0);
	}

	bool parseEvolve() {
		this.take();
		if (!this.nameValue()) {
			return false;
		}
		String name = this.store();
		if (!this.expect(10, "'WARDLEY_NUMBER'")) {
			return false;
		}
		double target = this.decimal(this.tokens_a[this._tokens_o + (this._at - 1)]!);
		if (!this.parseEndOfLine()) {
			return false;
		}
		this._document.evolves.add(WardleyEvolve(name, target));
		this.counted(1);
		return true;
	}

	bool parsePipeline() {
		this.take();
		if (!this.nameValue()) {
			return false;
		}
		WardleyPipeline pipeline = WardleyPipeline(this.store());
		if ((!this.expect(8, "'{'")) || (!this.expect(37, "'NEWLINE'"))) {
			return false;
		}
		this.skipNewLines();
		do {
			if ((!this.expect(20, "'KW_COMPONENT'")) || (!this.nameValue())) {
				return false;
			}
			String name = this.store();
			if ((!this.expect(0, "'['")) || (!this.expect(10, "'WARDLEY_NUMBER'"))) {
				return false;
			}
			WardleyPipelineComponent component = WardleyPipelineComponent(name, this.decimal(this.tokens_a[this._tokens_o + (this._at - 1)]!));
			if (!this.expect(2, "']'")) {
				return false;
			}
			if (this.peek == 21) {
				WardleyOffset? t17636_p;
				if ((t17636_p = this.parseLabel()) == null) {
					return false;
				}
				component.label = t17636_p!;
			}
			if (!this.parseEndOfLine()) {
				return false;
			}
			pipeline.components.add(component);
			this.counted(1);
		} while (this.peek == 20);
		if ((!this.expect(9, "'}'")) || (!this.parseEndOfLine())) {
			return false;
		}
		this._document.pipelines.add(pipeline);
		this.counted(1);
		return true;
	}

	bool parseNote() {
		this.take();
		if (!this.expect(35, "'STRING'")) {
			return false;
		}
		String text = this.stringValue(this.tokens_a[this._tokens_o + (this._at - 1)]!);
		List<WardleyPosition?> position = List<WardleyPosition?>.filled(1, null);
		if ((!this.parsePosition(position)) || (!this.parseEndOfLine())) {
			return false;
		}
		this._document.notes.add(WardleyNote(text, position[0]!.visibility, position[0]!.evolution));
		this.counted(1);
		return true;
	}

	bool parseAnnotations() {
		this.take();
		double? t17637_p = null;
		double? t17638_p = null;
		if ((((((!this.expect(0, "'['")) || ((t17637_p = this.coordinate()) == null)) || (!this.expect(1, "','"))) || ((t17638_p = this.coordinate()) == null)) || (!this.expect(2, "']'"))) || (!this.parseEndOfLine())) {
			return false;
		}
		this._document.annotationsBox = this._document.annotationsBox ?? (WardleyPosition.ofDoubleDouble(t17637_p!, t17638_p!));
		return true;
	}

	bool parseAnnotation() {
		this.take();
		if (!this.expect(34, "'INT'")) {
			return false;
		}
		double number = this.int_(this.tokens_a[this._tokens_o + (this._at - 1)]!);
		double? t17639_p = null;
		double? t17640_p = null;
		if (((((((!this.expect(1, "','")) || (!this.expect(0, "'['"))) || ((t17639_p = this.coordinate()) == null)) || (!this.expect(1, "','"))) || ((t17640_p = this.coordinate()) == null)) || (!this.expect(2, "']'"))) || (!this.expect(35, "'STRING'"))) {
			return false;
		}
		String text = this.stringValue(this.tokens_a[this._tokens_o + (this._at - 1)]!);
		if (!this.parseEndOfLine()) {
			return false;
		}
		this._document.annotations.add(WardleyAnnotation(number, t17639_p!, t17640_p!, text));
		this.counted(1);
		return true;
	}

	double? coordinate() {
		if (this.peek == 10) {
			return this.decimal(this.take());
		}
		if (this.peek == 34) {
			return this.int_(this.take());
		}
		this.fail("Expecting: one of these possible Token sequences:\n  1. [WARDLEY_NUMBER]\n  2. [INT]\nbut found:");
		return null;
	}

	bool parseAccelerator() {
		bool deaccelerator = this.take().kind == 29;
		if (!this.nameValue()) {
			return false;
		}
		String name = this.store();
		List<WardleyPosition?> position = List<WardleyPosition?>.filled(1, null);
		if ((!this.parsePosition(position)) || (!this.parseEndOfLine())) {
			return false;
		}
		(deaccelerator ? this._document.deaccelerators : this._document.accelerators).add(WardleyAccelerator(name, position[0]!.visibility, position[0]!.evolution));
		this.counted(1);
		return true;
	}

	bool parsePosition(List<WardleyPosition?> position) {
		position[0] = WardleyPosition();
		if ((!this.expect(0, "'['")) || (!this.expect(10, "'WARDLEY_NUMBER'"))) {
			return false;
		}
		double visibility = this.decimal(this.tokens_a[this._tokens_o + (this._at - 1)]!);
		if ((!this.expect(1, "','")) || (!this.expect(10, "'WARDLEY_NUMBER'"))) {
			return false;
		}
		double evolution = this.decimal(this.tokens_a[this._tokens_o + (this._at - 1)]!);
		if (!this.expect(2, "']'")) {
			return false;
		}
		position[0] = WardleyPosition.ofDoubleDouble(visibility, evolution);
		return true;
	}

	bool nameValue() {
		int t17641_p;
		if (!((((t17641_p = this.peek) == 35) || (t17641_p == 36)) || (t17641_p == 30))) {
			return this.fail("Expecting: one of these possible Token sequences:\n  1. [STRING]\n  2. [ID]\n  3. [NAME_WITH_SPACES]\nbut found:");
		}
		WardleyToken token = this.take();
		Uint16List text_a = this.text_a;
		int text_o = this._text_o + token.start;
		int text_n = token.length;
		this._value.truncate(0);
		if (token.kind == 35) {
			CommonTerminals.stringValue(text_a, text_o, text_n, this._value);
		} else {
			this._value.addRange(text_a, text_o, text_n);
		}
		return true;
	}

	String stringValue(WardleyToken token) {
		this._value.truncate(0);
		CommonTerminals.stringValue(this.text_a, this._text_o + token.start, token.length, this._value);
		return this.store();
	}

	int strategy(WardleyToken token) {
		int t17642_s;
		return ((t17642_s = this.text_a[this._text_o + token.start]) == 111) ? 2 : ((t17642_s == 109) ? 3 : ((token.length == "buy".length) ? 1 : 0));
	}

	double int_(WardleyToken token) {
		return doubleParseSpan(this.text_a, this._text_o + token.start, token.length, 0);
	}

	double decimal(WardleyToken token) {
		return doubleParseSpan(this.text_a, this._text_o + token.start, token.length, 32);
	}

	static int trim(Uint16List text_a, int text_o, int text_n) {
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

	void counted(int count) {
		this._elements += count;
		this._guard.elements(this._elements, this._cursor);
	}

	bool expect(int kind, String name) {
		if (this.peek != kind) {
			return this.fail("Expecting token of type ${name} but found");
		}
		this.take();
		return true;
	}

	bool parseEndOfLine() {
		if (this.peek == 38) {
			return true;
		}
		if (this.peek != 37) {
			return this.fail("Expecting: one of these possible Token sequences:\n  1. [NEWLINE]\n  2. [EOF]\nbut found:");
		}
		this.skipNewLines();
		return true;
	}

	void skipNewLines() {
		while (this.peek == 37) {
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
		int t17646_p = this._restored.asSpan();
		Uint16List t17643_a = this._restored._items ?? emptyU16;
		int t17644_o = t17646_p ~/ 67108864;
		int t17645_n = t17646_p % 67108864;
		return String.fromCharCodes(t17643_a, t17644_o, t17644_o + t17645_n);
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
			WardleyToken token = this.tokens_a[this._tokens_o + this._errorAt]!;
			(int, int) t17647_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
			int line = t17647_t.$1;
			int column = t17647_t.$2;
			String image = (token.kind == 38) ? "EOF" : (String.fromCharCodes(this.text_a, this._text_o + token.start, (this._text_o + token.start) + token.length));
			parserError = "Parse error on line ${line}, column ${column}: ${this._error!} `${image}`.";
		}
		WardleyToken refused = (this._error == null) ? (WardleyToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, emptyI32, 0, 0);
	}
}
