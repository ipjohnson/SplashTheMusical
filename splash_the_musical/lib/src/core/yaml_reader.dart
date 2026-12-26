// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class YamlReader {
	static final SearchValues BlockPlainStops = SearchValues(chars(":#\r\n"), 0, 4);
	static final SearchValues FlowPlainStops = SearchValues(chars(":#\r\n,[]{}"), 0, 9);
	static final SearchValues DoubleQuotedStops = SearchValues(chars("\"\\\r\n"), 0, 4);
	static final SearchValues SingleQuotedStops = SearchValues(chars("'\r\n"), 0, 3);
	static final SearchValues LineBreaks = SearchValues(chars("\r\n"), 0, 2);
	late List<MermaidDiagnostic> _diagnostics;
	int _maxDepth = 0;
	int _firstLine = 0;
	int _firstColumn = 0;
	Checkpoint _checkpoint = Checkpoint();
	YamlSpans? _spans = null;
	bool _plainText = false;
	YamlAnchors? _anchors = null;
	bool _documents = false;
	int _maxElements = 0;
	SourceCursor _cursor = SourceCursor();
	bool _failed = false;
	YamlSpan _lastSpan = YamlSpan();
	Map<String, YamlAnchor>? _names = null;
	YamlMark? _lastMark = null;
	int _document = 0;
	int _deepest = 0;
	int _nodes = 0;
	int _repeated = 0;

	YamlReader.ofCharSpanListResourceLimitsIntIntCheckpointYamlSpansBoolYamlAnchorsBool(Uint16List source_a, int source_o, int source_n, List<MermaidDiagnostic> diagnostics, ResourceLimits limits, int firstLine, int firstColumn, Checkpoint checkpoint, YamlSpans? spans, bool plainText, YamlAnchors? anchors, bool documents) {
		this._cursor = SourceCursor.ofCharSpan(source_a, source_o, source_n);
		this._diagnostics = diagnostics;
		this._maxDepth = limits.maxRecursionDepth;
		this._maxElements = limits.maxElements;
		this._firstLine = firstLine;
		this._firstColumn = firstColumn;
		this._checkpoint = checkpoint;
		this._spans = spans;
		this._plainText = plainText;
		this._anchors = anchors;
		this._documents = documents;
	}

	YamlReader();

	YamlReader._copy(YamlReader other) {
		this._diagnostics = other._diagnostics;
		this._maxDepth = other._maxDepth;
		this._firstLine = other._firstLine;
		this._firstColumn = other._firstColumn;
		this._checkpoint = other._checkpoint;
		this._spans = other._spans;
		this._plainText = other._plainText;
		this._anchors = other._anchors;
		this._documents = other._documents;
		this._maxElements = other._maxElements;
		this._cursor = other._cursor.copy();
		this._failed = other._failed;
		this._lastSpan = other._lastSpan;
		this._names = other._names;
		this._lastMark = other._lastMark;
		this._document = other._document;
		this._deepest = other._deepest;
		this._nodes = other._nodes;
		this._repeated = other._repeated;
	}

	YamlReader copy() {
		return YamlReader._copy(this);
	}

	static MermaidValue? read(Uint16List source_a, int source_o, int source_n, List<MermaidDiagnostic> diagnostics, ResourceLimits? limits, int firstLine, int firstColumn, Checkpoint checkpoint, YamlSpans? spans, bool plainText, YamlAnchors? anchors) {
		YamlReader reader = YamlReader.ofCharSpanListResourceLimitsIntIntCheckpointYamlSpansBoolYamlAnchorsBool(source_a, source_o, source_n, diagnostics, limits ?? ResourceLimits.default_, firstLine, firstColumn, checkpoint, spans, plainText, anchors, false);
		return reader.readDocument();
	}

	static List<MermaidValue>? readDocuments(Uint16List source_a, int source_o, int source_n, List<MermaidDiagnostic> diagnostics, ResourceLimits? limits, int firstLine, int firstColumn, Checkpoint checkpoint, YamlSpans? spans, bool plainText, YamlAnchors? anchors) {
		YamlReader reader = YamlReader.ofCharSpanListResourceLimitsIntIntCheckpointYamlSpansBoolYamlAnchorsBool(source_a, source_o, source_n, diagnostics, limits ?? ResourceLimits.default_, firstLine, firstColumn, checkpoint, spans, plainText, anchors, true);
		return reader.readStream();
	}

	int get current {
		return this._cursor.current;
	}

	int get indent {
		return this._cursor.column - 1;
	}

	MermaidValue? readDocument() {
		this.startDocument();
		if (!this.skipBlankLines(true)) {
			return this._failed ? null : MermaidValue.null_;
		}
		MermaidValue? value = this.parseBareDocument();
		if ((!this._failed) && (!this._cursor.isAtEnd)) {
			this.failUnexpected("Unexpected content after the document.");
		}
		if (this._spans != null) {
			this._spans!.root = this._lastSpan;
		}
		return this._failed ? null : value;
	}

	List<MermaidValue>? readStream() {
		List<MermaidValue> documents = <MermaidValue>[];
		while (this.skipBlankLines(true)) {
			this.checkEntry();
			MermaidValue? value;
			if (this.isDocumentMarker() && (this.current == 46)) {
				this._cursor.advance(3);
				if (!this.finishLine()) {
					return null;
				}
				continue;
			}
			this.startDocument();
			if (this.isDocumentMarker()) {
				this._cursor.advance(3);
				value = this.parseExplicitDocument();
			} else {
				value = this.parseBareDocument();
			}
			if (value == null) {
				return null;
			}
			documents.add(value!);
			if (this._spans != null) {
				this._spans!.addDocument(this._lastSpan);
			}
			if (this._cursor.isAtEnd) {
				break;
			}
			if (!this.isDocumentMarker()) {
				this.failUnexpected("Unexpected content after the document.");
				return null;
			}
			if (this.current == 46) {
				this._cursor.advance(3);
				if (!this.finishLine()) {
					return null;
				}
			}
		}
		return this._failed ? null : documents;
	}

	void startDocument() {
		if (this._documents && (this._spans != null)) {
			this._lastSpan = this.here(0);
		}
		if (this._anchors == null) {
			return;
		}
		if (this._names == null) {
			this._names = <String, YamlAnchor>{};
		} else {
			this._names!.clear();
			this._document++;
		}
		this._lastMark = null;
	}

	MermaidValue? parseBareDocument() {
		if ((this.current == 37) && (this._cursor.column == 1)) {
			return this.fail("YAML directives are not supported.", this.restOfLine());
		}
		if (this.indentHoldsATab() && (this.isSequenceEntry() || this.isMappingEntry())) {
			return this.fail("Tabs cannot be used for indentation.", 0);
		}
		MermaidValue? value = this.parseBlockNode(-1, 0);
		this._lastMark = null;
		return value;
	}

	MermaidValue? parseExplicitDocument() {
		this._cursor.skipWhitespace();
		MermaidValue? value;
		int t21311_p = 0;
		if (this._cursor.isAtEnd || ((((t21311_p = this.current) == 13) || (t21311_p == 10)) || (t21311_p == 35))) {
			this._lastSpan = this.here(0);
			if (!this.finishLine()) {
				return null;
			}
			if (!this.skipBlankLines(true)) {
				return this._failed ? null : MermaidValue.null_;
			}
			return this.isDocumentMarker() ? MermaidValue.null_ : this.parseBareDocument();
		}
		if ((this._anchors != null) && (this.current == 38)) {
			value = this.parseAnchoredBlock(-1, false, 0);
		} else if ((this._anchors != null) && (this.current == 42)) {
			value = this.parseBlockAlias(0);
		} else if (this.isSequenceEntry() || this.isMappingEntry()) {
			return this.fail("A block collection cannot start on the line of '---'.", this.isSequenceEntry() ? 1 : this.restOfLine());
		} else {
			value = this.parseScalarLine(-1, 0);
		}
		this._lastMark = null;
		return value;
	}

	MermaidValue? parseBlockNode(int parentIndent, int depth) {
		if (this.isDocumentMarker()) {
			if (this._documents) {
				this._lastSpan = this.here(0);
				return MermaidValue.null_;
			}
			return this.fail("Document markers are not supported.", 3);
		}
		if ((this._anchors != null) && (this.current == 38)) {
			return this.parseAnchoredBlock(parentIndent, false, depth);
		}
		if ((this._anchors != null) && (this.current == 42)) {
			return this.parseBlockAlias(depth);
		}
		if (this.isSequenceEntry()) {
			return this.parseBlockSequence(depth);
		}
		if (this.isMappingEntry()) {
			return this.parseBlockMapping(depth);
		}
		return this.parseScalarLine(parentIndent, depth);
	}

	MermaidValue? parseBlockSequence(int depth) {
		this.enter(depth + 1);
		int indent = this.indent;
		YamlSpan start = this.here(1);
		List<MermaidValue> items = <MermaidValue>[];
		List<YamlSpan>? spans = (this._spans == null) ? null : (<YamlSpan>[]);
		List<YamlMark>? marks = null;
		while (true) {
			this.checkEntry();
			this._cursor.advance(1);
			MermaidValue? item = this.parseEntryValue(indent, false, true, depth + 1);
			if (item == null) {
				return null;
			}
			marks = this.keep(marks, items.length);
			items.add(item!);
			if (spans != null) {
				spans!.add(this._lastSpan);
			}
			if (this._cursor.isAtEnd || (this.indent < indent)) {
				break;
			}
			if (this.indent > indent) {
				return this.fail("Bad indentation of a sequence entry.", 0);
			}
			if (!this.isSequenceEntry()) {
				break;
			}
		}
		return this.recorded(MermaidValue.fromItems(items), spans, marks, start);
	}

	MermaidValue? parseBlockMapping(int depth) {
		this.enter(depth + 1);
		int indent = this.indent;
		YamlSpan start = this.here(1);
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		List<YamlSpan>? spans = (this._spans == null) ? null : (<YamlSpan>[]);
		List<YamlMark>? marks = null;
		while (true) {
			this.checkEntry();
			(int, int) t21312_t = this.position();
			int line = t21312_t.$1;
			int column = t21312_t.$2;
			int keyStart = this._cursor.position;
			String? key = this.readMappingKey();
			if (key == null) {
				return null;
			}
			int keyLength = this.keyLength(keyStart);
			YamlSpan keySpan = this.keySpan(line, column, keyStart);
			MermaidValue? value = this.parseEntryValue(indent, true, false, depth + 1);
			if (value == null) {
				return null;
			}
			marks = this.keep(marks, entries.length);
			if (!dictionaryTryAdd(entries, key!, value!)) {
				return this.failAt(line, column, "Duplicate mapping key '${key!}'.", keyLength);
			}
			if (spans != null) {
				spans!.add(keySpan);
			}
			if (spans != null) {
				spans!.add(this._lastSpan);
			}
			if ((this._cursor.isAtEnd || (this.indent < indent)) || (this._documents && this.isDocumentMarker())) {
				break;
			}
			if (this.indent > indent) {
				return this.fail("Bad indentation of a mapping entry.", 0);
			}
			if (!this.isMappingEntry()) {
				int t21313_p = 0;
				return ((this._anchors != null) && (((t21313_p = this.current) == 38) || (t21313_p == 42))) ? this.failKeyMark() : this.failUnexpected("Expected a mapping entry.");
			}
		}
		return this.recorded(MermaidValue.fromEntries(entries), spans, marks, start);
	}

	MermaidValue? parseEntryValue(int parentIndent, bool sameIndentSequence, bool compact, int depth) {
		this._cursor.skipWhitespace();
		if ((this._anchors != null) && (this.current == 38)) {
			return this.parseAnchoredBlock(parentIndent, sameIndentSequence, depth);
		}
		if ((this._anchors != null) && (this.current == 42)) {
			return this.parseBlockAlias(depth);
		}
		int t21314_p = 0;
		if (this._cursor.isAtEnd || ((((t21314_p = this.current) == 13) || (t21314_p == 10)) || (t21314_p == 35))) {
			this._lastSpan = this.here(0);
			if (!this.finishLine()) {
				return null;
			}
			if (!this.skipBlankLines(false)) {
				return this._failed ? null : MermaidValue.null_;
			}
			if ((this.indent > parentIndent) || ((sameIndentSequence && (this.indent == parentIndent)) && this.isSequenceEntry())) {
				return this.parseBlockNode(parentIndent, depth);
			}
			return MermaidValue.null_;
		}
		if (this.isSequenceEntry()) {
			return compact ? this.parseBlockSequence(depth) : this.fail("A block sequence cannot start on the line of its key.", 1);
		}
		if (compact && this.isMappingEntry()) {
			return this.parseBlockMapping(depth);
		}
		return this.parseScalarLine(parentIndent, depth);
	}

	MermaidValue? parseAnchoredBlock(int parentIndent, bool sameIndentSequence, int depth) {
		YamlAnchor? anchor = this.readAnchor();
		if (anchor == null) {
			return null;
		}
		this._cursor.skipWhitespace();
		if (this.failMarkAfterAnchor()) {
			return null;
		}
		int t21315_p = 0;
		bool below = this._cursor.isAtEnd || ((((t21315_p = this.current) == 13) || (t21315_p == 10)) || (t21315_p == 35));
		if ((!below) && this.isSequenceEntry()) {
			return this.fail("A block sequence cannot start on the line of its anchor.", 1);
		}
		if ((!below) && this.isMappingEntry()) {
			return this.failAt(anchor!.span.line, anchor!.span.column, "Anchors on mapping keys are not supported.", anchor!.span.length);
		}
		(int, int) t21316_t = this.open(anchor!, depth);
		int nodes = t21316_t.$1;
		int deepest = t21316_t.$2;
		MermaidValue? value = below ? this.parseEntryValue(parentIndent, sameIndentSequence, false, depth) : this.parseScalarLine(parentIndent, depth);
		if (value == null) {
			return null;
		}
		if (this._lastMark != null) {
			return this.failAt(this._lastMark!.span.line, this._lastMark!.span.column, (this._lastMark! is YamlAlias) ? "An alias cannot have an anchor." : "A node cannot have two anchors.", this._lastMark!.span.length);
		}
		return this.close(anchor!, value!, nodes, deepest, depth);
	}

	MermaidValue? parseAnchoredInline(int depth, bool flow) {
		YamlAnchor? anchor = this.readAnchor();
		if (anchor == null) {
			return null;
		}
		if (flow) {
			this.skipFlowSpace();
		} else {
			this._cursor.skipWhitespace();
		}
		if (this.failMarkAfterAnchor()) {
			return null;
		}
		(int, int) t21318_t = this.open(anchor!, depth);
		int nodes = t21318_t.$1;
		int deepest = t21318_t.$2;
		MermaidValue? value = MermaidValue.null_;
		int t21319_p = 0;
		if ((!this._cursor.isAtEnd) && (!(((((((t21319_p = this.current) == 44) || (t21319_p == 93)) || (t21319_p == 125)) || (t21319_p == 13)) || (t21319_p == 10)) || (t21319_p == 35)))) {
			value = this.parseInlineNode(depth, flow);
			if (value == null) {
				return null;
			}
		}
		return this.close(anchor!, value!, nodes, deepest, depth);
	}

	bool failMarkAfterAnchor() {
		int t21320_s = this.current;
		if (t21320_s == 38) {
			this.fail("A node cannot have two anchors.", this.nameLength());
			return true;
		} else if (t21320_s == 42) {
			this.fail("An alias cannot have an anchor.", this.nameLength());
			return true;
		} else {
			return false;
		}
	}

	YamlAnchor? readAnchor() {
		(int, int) t21321_t = this.position();
		int line = t21321_t.$1;
		int column = t21321_t.$2;
		int length = this.nameLength();
		if (length == 1) {
			this.fail("An anchor needs a name.", 1);
			return null;
		}
		int t21325_p = this._cursor.remaining;
		Uint16List t21322_a = this._cursor.source_a;
		int t21323_o = t21325_p ~/ 67108864;
		int t21324_n = t21325_p % 67108864;
		YamlAnchor anchor = YamlAnchor(String.fromCharCodes(t21322_a, t21323_o + 1, (t21323_o + 1) + (length - 1)), this._document, YamlSpan.ofIntIntInt(line, column, length));
		this._cursor.advance(length);
		this._anchors!.addYamlAnchor(anchor);
		return anchor;
	}

	(int, int) open(YamlAnchor anchor, int depth) {
		this._names![anchor.name] = anchor;
		int saved_1 = this._nodes;
		int saved_2 = this._deepest;
		this._deepest = depth;
		return (saved_1, saved_2);
	}

	MermaidValue close(YamlAnchor anchor, MermaidValue value, int nodes, int deepest, int depth) {
		anchor.node = value;
		anchor.size = (this._nodes - nodes) + 1;
		anchor.height = this._deepest - depth;
		this._deepest = math.max(deepest, this._deepest);
		this._names![anchor.name] = anchor;
		this._lastMark = anchor;
		return value;
	}

	MermaidValue? parseBlockAlias(int depth) {
		YamlAlias? alias = this.readAlias(depth);
		if (alias == null) {
			return null;
		}
		this._cursor.skipWhitespace();
		if ((this.current == 58) && YamlReader.isSpaceOrEnd(this._cursor.peek(1))) {
			return this.failAt(alias!.span.line, alias!.span.column, "Aliases as mapping keys are not supported.", alias!.span.length);
		}
		if (!this.finishLine()) {
			return null;
		}
		return (this.skipBlankLines(false) || (!this._failed)) ? alias!.anchor.node : null;
	}

	YamlAlias? readAlias(int depth) {
		(int, int) t21326_t = this.position();
		int line = t21326_t.$1;
		int column = t21326_t.$2;
		int length = this.nameLength();
		YamlSpan span = this.here(length);
		if (length == 1) {
			this.fail("An alias needs a name.", 1);
			return null;
		}
		int t21330_p = this._cursor.remaining;
		Uint16List t21327_a = this._cursor.source_a;
		int t21328_o = t21330_p ~/ 67108864;
		int t21329_n = t21330_p % 67108864;
		String name = String.fromCharCodes(t21327_a, t21328_o + 1, (t21328_o + 1) + (length - 1));
		List<YamlAnchor?> anchor = List<YamlAnchor?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, YamlAnchor>(this._names!, name, anchor, null))) {
			this.fail("No anchor '&${name}' comes before the alias '*${name}'.", length);
			return null;
		}
		if (anchor[0]!.node == null) {
			this.fail("The alias '*${name}' is inside the node of its own anchor '&${name}'.", length);
			return null;
		}
		if (anchor[0]!.height > 0) {
			this.enter(depth + anchor[0]!.height);
		}
		this._repeated += anchor[0]!.size;
		this._nodes += anchor[0]!.size - 1;
		if (this._repeated > (this._maxElements)) {
			throw MermaidResourceLimitException("MaxElements", this._repeated, this._maxElements, line, column);
		}
		this._cursor.advance(length);
		YamlAlias alias = YamlAlias(anchor[0]!, YamlSpan.ofIntIntInt(line, column, length));
		this._anchors!.addYamlAlias(alias);
		this._lastSpan = span;
		this._lastMark = alias;
		return alias;
	}

	List<YamlMark>? keep(List<YamlMark>? marks, int index) {
		this._nodes++;
		if (this._lastMark == null) {
			return marks;
		}
		this._lastMark!.index = index;
		marks = marks ?? (<YamlMark>[]);
		marks!.add(this._lastMark!);
		this._lastMark = null;
		return marks!;
	}

	MermaidValue? failKeyMark() {
		return this.fail((this.current == 38) ? "Anchors on mapping keys are not supported." : "Aliases as mapping keys are not supported.", this.nameLength());
	}

	MermaidValue? parseScalarLine(int parentIndent, int depth) {
		int t21331_p;
		if (((t21331_p = this.current) == 124) || (t21331_p == 62)) {
			return this.parseBlockScalar(parentIndent);
		}
		int t21335_p = this._cursor.remaining;
		Uint16List t21332_a = this._cursor.source_a;
		int t21333_o = t21335_p ~/ 67108864;
		int t21334_n = t21335_p % 67108864;
		if (YamlReader.isPlainStart(t21332_a, t21333_o, t21334_n, false)) {
			return this.parsePlainLines(parentIndent);
		}
		MermaidValue? value = this.parseInlineValue(depth, false);
		if ((value == null) || (!this.finishLine())) {
			return null;
		}
		return (this.skipBlankLines(false) || (!this._failed)) ? value! : null;
	}

	MermaidValue? parsePlainLines(int parentIndent) {
		YamlSpan start = this.here(0);
		(Uint16List, int, int) first_r = this.readPlainLine();
		Uint16List first_a = first_r.$1;
		int first_o = first_r.$2;
		int first_n = first_r.$3;
		YamlSpan span = start.copy();
		span.length = first_n;
		StringBuffer? folded = null;
		while (true) {
			this._cursor.skipWhitespace();
			bool comment = this.current == 35;
			if (!this.finishLine()) {
				return null;
			}
			int nextLine = this._cursor.line;
			if (((((!this.skipBlankLines(false)) || comment) || (this.indent <= parentIndent)) || this.isMappingEntry()) || this.isDocumentMarker()) {
				this._lastSpan = span;
				MermaidValue? t21340_c;
				if (this._failed) {
					t21340_c = null;
				} else {
					Uint16List t21337_a;
					int t21338_o;
					int t21339_n;
					if (folded == null) {
						t21337_a = first_a;
						t21338_o = first_o;
						t21339_n = first_n;
					} else {
						Uint16List t21336_a = chars(folded!.toString());
						t21337_a = t21336_a;
						t21338_o = 0;
						t21339_n = t21336_a.length;
					}
					t21340_c = this.plain(t21337_a, t21338_o, t21339_n);
				}
				return t21340_c;
			}
			folded = folded ?? ((StringBuffer()..write((String.fromCharCodes(first_a, first_o, first_o + first_n)) ?? "")));
			int emptyLines = this._cursor.line - nextLine;
			if (emptyLines == 0) {
				(folded!..writeCharCode(32));
			} else {
				StringBuilderAppend.append(folded!, 10, emptyLines);
			}
			(Uint16List, int, int) t21344_r = this.readPlainLine();
			Uint16List t21341_a = t21344_r.$1;
			int t21342_o = t21344_r.$2;
			int t21343_n = t21344_r.$3;
			(folded!..write((String.fromCharCodes(t21341_a, t21342_o, t21342_o + t21343_n)) ?? ""));
		}
	}

	(Uint16List, int, int) readPlainLine() {
		int t21348_p = this._cursor.remaining;
		Uint16List t21345_a = this._cursor.source_a;
		int t21346_o = t21348_p ~/ 67108864;
		int t21347_n = t21348_p % 67108864;
		int t21353_p = this._cursor.remaining;
		Uint16List t21350_a = this._cursor.source_a;
		int t21351_o = t21353_p ~/ 67108864;
		int t21352_n = t21353_p % 67108864;
		int t21349_s = YamlReader.plainLength(t21350_a, t21351_o, t21352_n, false);
		int t21354_p = CharSpan.trimEndCharSpanCharSpan(t21345_a, t21346_o, t21349_s, chars(" \t"), 0, 2);
		int t21355_o = t21354_p ~/ 67108864;
		int t21356_n = t21354_p % 67108864;
		Uint16List text_a = t21345_a;
		int text_o = t21355_o;
		int text_n = t21356_n;
		this._cursor.advance(text_n);
		return (text_a, text_o, text_n);
	}

	MermaidValue? parseInlineValue(int depth, bool flow) {
		if (this._spans == null) {
			return this.parseInlineNode(depth, flow);
		}
		YamlSpan start = this.here(0);
		int startLine = this._cursor.line;
		int startOffset = this._cursor.position;
		MermaidValue? value = this.parseInlineNode(depth, flow);
		YamlSpan t21357_new = start.copy();
		t21357_new.length = (this._cursor.line == startLine) ? (this._cursor.position - startOffset) : 1;
		this._lastSpan = t21357_new;
		return value;
	}

	MermaidValue? parseInlineNode(int depth, bool flow) {
		int c = this.current;
		if ((c == 91) || (c == 123)) {
			return this.parseFlowCollection(depth);
		} else if (c == 34) {
			return this.readDoubleQuoted();
		} else if (c == 39) {
			return this.readSingleQuoted();
		} else if ((c == 38) && (this._anchors != null)) {
			return this.parseAnchoredInline(depth, flow);
		} else if ((c == 42) && (this._anchors != null)) {
			YamlAlias? t21358_b = this.readAlias(depth);
			return (t21358_b == null) ? null : t21358_b!.anchor.node;
		} else if (c == 38) {
			return this.fail("Anchors are not supported.", this.nameLength());
		} else if ((c == 42) && CharSpan.startsWithCharSpanCharSpan(this._cursor.source_a, this._cursor.remaining ~/ 67108864, this._cursor.remaining % 67108864, chars("*]"), 0, 2)) {
			return this.fail("Aliases are not supported. A value that starts with [*], such as a state diagram's route, is quoted: write \"[*] -> Idle\".", this.nameLength());
		} else if (c == 42) {
			return this.fail("Aliases are not supported.", this.nameLength());
		} else if (c == 33) {
			return this.fail("Tags are not supported.", this.nameLength());
		} else if ((c == 63) && YamlReader.isSpaceOrEnd(this._cursor.peek(1))) {
			return this.fail("Complex mapping keys are not supported.", 1);
		}
		int t21362_p = this._cursor.remaining;
		Uint16List t21359_a = this._cursor.source_a;
		int t21360_o = t21362_p ~/ 67108864;
		int t21361_n = t21362_p % 67108864;
		if (!YamlReader.isPlainStart(t21359_a, t21360_o, t21361_n, flow)) {
			return this.fail("A plain scalar cannot start with '${String.fromCharCode(c)}'.", (CharSurrogate.isHighSurrogate(c) && CharSurrogate.isLowSurrogate(this._cursor.peek(1))) ? 2 : 1);
		}
		int t21366_p = this._cursor.remaining;
		Uint16List t21363_a = this._cursor.source_a;
		int t21364_o = t21366_p ~/ 67108864;
		int t21365_n = t21366_p % 67108864;
		int length = YamlReader.plainLength(t21363_a, t21364_o, t21365_n, flow);
		int t21370_p = this._cursor.remaining;
		Uint16List t21367_a = this._cursor.source_a;
		int t21368_o = t21370_p ~/ 67108864;
		int t21369_n = t21370_p % 67108864;
		int t21371_p = CharSpan.trimEndCharSpanCharSpan(t21367_a, t21368_o, length, chars(" \t"), 0, 2);
		int t21372_o = t21371_p ~/ 67108864;
		int t21373_n = t21371_p % 67108864;
		Uint16List text_a = t21367_a;
		int text_o = t21372_o;
		int text_n = t21373_n;
		MermaidValue value = this.plain(text_a, text_o, text_n);
		this._cursor.advance(text_n);
		return value;
	}

	MermaidValue? parseFlowCollection(int depth) {
		this.enter(depth + 1);
		(int, int) t21374_t = this.position();
		int line = t21374_t.$1;
		int column = t21374_t.$2;
		bool mapping = this.current == 123;
		int close = mapping ? 125 : 93;
		List<MermaidValue>? items = mapping ? null : (<MermaidValue>[]);
		Map<String, MermaidValue>? entries = mapping ? (<String, MermaidValue>{}) : null;
		List<YamlSpan>? spans = (this._spans == null) ? null : (<YamlSpan>[]);
		List<YamlMark>? marks = null;
		this._cursor.advance(1);
		while (true) {
			this.checkEntry();
			this.skipFlowSpace();
			if (this._cursor.isAtEnd) {
				return this.failAt(line, column, "The flow collection has no closing '${String.fromCharCode(close)}'.", 1);
			}
			if (this.current == close) {
				this._cursor.advance(1);
				break;
			}
			int t21378_p = this._cursor.remaining;
			Uint16List t21375_a = this._cursor.source_a;
			int t21376_o = t21378_p ~/ 67108864;
			int t21377_n = t21378_p % 67108864;
			bool plain = YamlReader.isPlainStart(t21375_a, t21376_o, t21377_n, true);
			if (entries != null) {
				(int, int) t21379_t = this.position();
				int keyLine = t21379_t.$1;
				int keyColumn = t21379_t.$2;
				int keyStart = this._cursor.position;
				String? key = this.readFlowKey();
				if (key == null) {
					return null;
				}
				int keyLength = this.keyLength(keyStart);
				YamlSpan keySpan = this.keySpan(keyLine, keyColumn, keyStart);
				this.skipFlowSpace();
				MermaidValue value = MermaidValue.null_;
				YamlSpan valueSpan = this.here(0);
				plain = false;
				if (this.current == 58) {
					this._cursor.advance(1);
					this.skipFlowSpace();
					if (((this.current != 44) && (this.current != close)) && (!this._cursor.isAtEnd)) {
						int t21383_p = this._cursor.remaining;
						Uint16List t21380_a = this._cursor.source_a;
						int t21381_o = t21383_p ~/ 67108864;
						int t21382_n = t21383_p % 67108864;
						plain = YamlReader.isPlainStart(t21380_a, t21381_o, t21382_n, true);
						MermaidValue? parsed = this.parseInlineValue(depth + 1, true);
						if (parsed == null) {
							return null;
						}
						value = parsed!;
						valueSpan = this._lastSpan;
					}
				}
				marks = this.keep(marks, entries!.length);
				if (!dictionaryTryAdd(entries!, key!, value)) {
					return this.failAt(keyLine, keyColumn, "Duplicate mapping key '${key!}'.", keyLength);
				}
				if (spans != null) {
					spans!.add(keySpan);
				}
				if (spans != null) {
					spans!.add(valueSpan);
				}
			} else {
				int itemStart = this._cursor.position;
				MermaidValue? value = this.parseInlineValue(depth + 1, true);
				if (value == null) {
					return null;
				}
				YamlSpan itemSpan = this._lastSpan;
				YamlMark? itemMark = this._lastMark;
				this._lastMark = null;
				int itemEnd = this._cursor.position;
				int t21384_p;
				while (((t21384_p = this.current) == 32) || (t21384_p == 9)) {
					this._cursor.advance(1);
				}
				int t21385_p = 0;
				if ((this.current == 58) && (((((t21385_p = this._cursor.peek(1)) == 44) || (t21385_p == 93)) || (t21385_p == 125)) || YamlReader.isSpaceOrEnd(this._cursor.peek(1)))) {
					int t21386_p;
					if (((t21386_p = value!.kind) == 4) || (t21386_p == 5)) {
						return this.fail("Complex mapping keys are not supported.", 0);
					}
					if (itemMark != null) {
						return this.failAt(itemMark!.span.line, itemMark!.span.column, (itemMark! is YamlAlias) ? "Aliases as mapping keys are not supported." : "Anchors on mapping keys are not supported.", itemMark!.span.length);
					}
					String t21391_c;
					if (plain) {
						int t21390_p = this._cursor.source;
						Uint16List t21387_a = this._cursor.source_a;
						int t21388_o = t21390_p ~/ 67108864;
						int t21389_n = t21390_p % 67108864;
						t21391_c = String.fromCharCodes(t21387_a, t21388_o + itemStart, (t21388_o + itemStart) + (itemEnd - itemStart));
					} else {
						t21391_c = value!.string;
					}
					String key = t21391_c;
					this._cursor.advance(1);
					this.skipFlowSpace();
					MermaidValue pairValue = MermaidValue.null_;
					YamlSpan pairSpan = this.here(0);
					plain = false;
					if (((this.current != 44) && (this.current != close)) && (!this._cursor.isAtEnd)) {
						int t21395_p = this._cursor.remaining;
						Uint16List t21392_a = this._cursor.source_a;
						int t21393_o = t21395_p ~/ 67108864;
						int t21394_n = t21395_p % 67108864;
						plain = YamlReader.isPlainStart(t21392_a, t21393_o, t21394_n, true);
						MermaidValue? parsed = this.parseInlineValue(depth + 1, true);
						if (parsed == null) {
							return null;
						}
						pairValue = parsed!;
						pairSpan = this._lastSpan;
					}
					Map<String, MermaidValue> pair = <String, MermaidValue>{};
					pair[key] = pairValue;
					value = MermaidValue.fromEntries(pair);
					if (this._spans != null) {
						this._spans!.add(value!, <YamlSpan>[itemSpan, pairSpan]);
					}
					List<YamlMark>? pairMarks = this.keep(null, 0);
					if (pairMarks != null) {
						this._anchors!.addMermaidValueList(value!, pairMarks!);
					}
				}
				this._lastMark = itemMark;
				marks = this.keep(marks, items!.length);
				items!.add(value!);
				if (spans != null) {
					spans!.add(itemSpan);
				}
			}
			int lineBefore = this._cursor.line;
			this.skipFlowSpace();
			if (this.current == 44) {
				this._cursor.advance(1);
				continue;
			}
			if ((this.current == close) || this._cursor.isAtEnd) {
				continue;
			}
			if (plain && (this._cursor.line > lineBefore)) {
				int t21399_p = this._cursor.remaining;
				Uint16List t21396_a = this._cursor.source_a;
				int t21397_o = t21399_p ~/ 67108864;
				int t21398_n = t21399_p % 67108864;
				int t21404_p = this._cursor.remaining;
				Uint16List t21401_a = this._cursor.source_a;
				int t21402_o = t21404_p ~/ 67108864;
				int t21403_n = t21404_p % 67108864;
				int t21400_s = YamlReader.plainLength(t21401_a, t21402_o, t21403_n, true);
				int t21405_p = CharSpan.trimEndCharSpanCharSpan(t21396_a, t21397_o, t21400_s, chars(" \t"), 0, 2);
				int t21406_o = t21405_p ~/ 67108864;
				int t21407_n = t21405_p % 67108864;
				return this.fail("Plain scalars that continue on the next line are not supported.", t21407_n);
			}
			return this.fail("Expected ',' or '${String.fromCharCode(close)}'.", 1);
		}
		MermaidValue collection = (entries != null) ? MermaidValue.fromEntries(entries!) : MermaidValue.fromItems(items!);
		if (spans != null) {
			this._spans!.add(collection, spans!);
		}
		if (marks != null) {
			this._anchors!.addMermaidValueList(collection, marks!);
		}
		return collection;
	}

	String? readFlowKey() {
		int t21408_s = this.current;
		if (t21408_s == 34) {
			MermaidValue? doubleQuoted = this.readDoubleQuoted();
			return (doubleQuoted == null) ? null : doubleQuoted!.string;
		} else if (t21408_s == 39) {
			MermaidValue? singleQuoted = this.readSingleQuoted();
			return (singleQuoted == null) ? null : singleQuoted!.string;
		} else if (((t21408_s == 91) || (t21408_s == 123)) || ((t21408_s == 63) && YamlReader.isSpaceOrEnd(this._cursor.peek(1)))) {
			this.fail("Complex mapping keys are not supported.", 1);
			return null;
		} else if ((t21408_s == 58) && (!YamlReader.isPlainStart(this._cursor.source_a, this._cursor.remaining ~/ 67108864, this._cursor.remaining % 67108864, true))) {
			return "null";
		} else if (((t21408_s == 38) || (t21408_s == 42)) && (this._anchors != null)) {
			this.failKeyMark();
			return null;
		}
		int t21412_p = this._cursor.remaining;
		Uint16List t21409_a = this._cursor.source_a;
		int t21410_o = t21412_p ~/ 67108864;
		int t21411_n = t21412_p % 67108864;
		if (!YamlReader.isPlainStart(t21409_a, t21410_o, t21411_n, true)) {
			this.parseInlineValue(0, true);
			return null;
		}
		int t21416_p = this._cursor.remaining;
		Uint16List t21413_a = this._cursor.source_a;
		int t21414_o = t21416_p ~/ 67108864;
		int t21415_n = t21416_p % 67108864;
		int t21421_p = this._cursor.remaining;
		Uint16List t21418_a = this._cursor.source_a;
		int t21419_o = t21421_p ~/ 67108864;
		int t21420_n = t21421_p % 67108864;
		int t21417_s = YamlReader.plainLength(t21418_a, t21419_o, t21420_n, true);
		int t21422_p = CharSpan.trimEndCharSpanCharSpan(t21413_a, t21414_o, t21417_s, chars(" \t"), 0, 2);
		int t21423_o = t21422_p ~/ 67108864;
		int t21424_n = t21422_p % 67108864;
		Uint16List text_a = t21413_a;
		int text_o = t21423_o;
		int text_n = t21424_n;
		this._cursor.advance(text_n);
		return String.fromCharCodes(text_a, text_o, text_o + text_n);
	}

	String? readMappingKey() {
		String key;
		int t21425_s = this.current;
		if (t21425_s == 34) {
			MermaidValue? doubleQuoted = this.readDoubleQuoted();
			if (doubleQuoted == null) {
				return null;
			}
			key = doubleQuoted!.string;
		} else if (t21425_s == 39) {
			MermaidValue? singleQuoted = this.readSingleQuoted();
			if (singleQuoted == null) {
				return null;
			}
			key = singleQuoted!.string;
		} else {
			int t21429_p = this._cursor.remaining;
			Uint16List t21426_a = this._cursor.source_a;
			int t21427_o = t21429_p ~/ 67108864;
			int t21428_n = t21429_p % 67108864;
			int length = YamlReader.plainLength(t21426_a, t21427_o, t21428_n, false);
			int t21433_p = this._cursor.remaining;
			Uint16List t21430_a = this._cursor.source_a;
			int t21431_o = t21433_p ~/ 67108864;
			int t21432_n = t21433_p % 67108864;
			int t21434_p = CharSpan.trimEndCharSpanCharSpan(t21430_a, t21431_o, length, chars(" \t"), 0, 2);
			int t21435_o = t21434_p ~/ 67108864;
			int t21436_n = t21434_p % 67108864;
			key = String.fromCharCodes(t21430_a, t21435_o, t21435_o + t21436_n);
			this._cursor.advance(length);
		}
		this._cursor.skipWhitespace();
		this._cursor.advance(1);
		return key;
	}

	MermaidValue? readDoubleQuoted() {
		return this.readQuoted(true);
	}

	MermaidValue? readSingleQuoted() {
		return this.readQuoted(false);
	}

	MermaidValue? readQuoted(bool doubleQuoted) {
		int t21440_p = this._cursor.remaining;
		Uint16List t21437_a = this._cursor.source_a;
		int t21438_o = t21440_p ~/ 67108864;
		int t21439_n = t21440_p % 67108864;
		Uint16List rest_a = t21437_a;
		int rest_o = t21438_o + 1;
		int rest_n = t21439_n - 1;
		List<bool> escaped = List<bool>.filled(1, false);
		int length = doubleQuoted ? YamlReader.doubleQuotedLength(rest_a, rest_o, rest_n, true, escaped) : YamlReader.singleQuotedLength(rest_a, rest_o, rest_n, true, escaped);
		if (length < 0) {
			return this.fail("The quoted scalar has no closing quote.", this.restOfLine());
		}
		Uint16List text_a = rest_a;
		int text_o = rest_o;
		int text_n = length;
		String value;
		if (escaped[0] || CharSpan.containsAnyCharSpanCharChar(text_a, text_o, text_n, 13, 10)) {
			String? decoded = this.decode(text_a, text_o, text_n, doubleQuoted);
			if (decoded == null) {
				return null;
			}
			value = decoded!;
		} else {
			value = String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._cursor.advance(length + 2);
		return MermaidValue.fromString(value);
	}

	String? decode(Uint16List text_a, int text_o, int text_n, bool doubleQuoted) {
		StringBuffer builder = StringBuffer();
		int kept = 0;
		for (int i = 0; i < text_n; i++) {
			int c = text_a[text_o + i];
			if ((c == 13) || (c == 10)) {
				StringBuilderMembers.setLength(builder, kept);
				int breaks = 0;
				int t21441_p;
				for (; (i < text_n) && (((((t21441_p = text_a[text_o + i]) == 32) || (t21441_p == 9)) || (t21441_p == 13)) || (t21441_p == 10)); i++) {
					if ((text_a[text_o + i] == 10) || ((text_a[text_o + i] == 13) && (((i + 1) >= text_n) || (text_a[text_o + (i + 1)] != 10)))) {
						breaks++;
					}
				}
				i--;
				if (breaks == 1) {
					(builder..writeCharCode(32));
				} else {
					StringBuilderAppend.append(builder, 10, breaks - 1);
				}
				kept = builder.length;
				continue;
			}
			if ((!doubleQuoted) || (c != 92)) {
				(builder..writeCharCode(c));
				if ((!doubleQuoted) && (c == 39)) {
					i++;
				}
				if (!((c == 32) || (c == 9))) {
					kept = builder.length;
				}
				continue;
			}
			int escape = text_a[text_o + (++i)];
			if ((escape == 13) || (escape == 10)) {
				if (((escape == 13) && ((i + 1) < text_n)) && (text_a[text_o + (i + 1)] == 10)) {
					i++;
				}
				int t21442_p;
				while (((i + 1) < text_n) && (((t21442_p = text_a[text_o + (i + 1)]) == 32) || (t21442_p == 9))) {
					i++;
				}
				kept = builder.length;
				continue;
			}
			int simple = (escape == 48) ? 0 : ((escape == 97) ? 7 : ((escape == 98) ? 8 : (((escape == 116) || (escape == 9)) ? 9 : ((escape == 110) ? 10 : ((escape == 118) ? 11 : ((escape == 102) ? 12 : ((escape == 114) ? 13 : ((escape == 101) ? 27 : (((((escape == 32) || (escape == 34)) || (escape == 47)) || (escape == 92)) ? escape : ((escape == 78) ? 133 : ((escape == 95) ? 160 : ((escape == 76) ? 8232 : ((escape == 80) ? 8233 : 65535)))))))))))));
			if (simple != 65535) {
				(builder..writeCharCode(simple));
				kept = builder.length;
				continue;
			}
			if (((escape == 120) || (escape == 117)) || (escape == 85)) {
				int digits = (escape == 120) ? 2 : ((escape == 117) ? 4 : 8);
				Int32List code = Int32List(1);
				if ((((i + digits) >= text_n) || (!IntParse.tryParseCharSpanIntOutInt(text_a, text_o + (i + 1), digits, 512, code))) || (!Rune.isValid(code[0]))) {
					this.fail("The escape sequence '\\${String.fromCharCode(escape)}' needs ${digits} hexadecimal digits of a valid character.", this.onLine(text_n + 2));
					return null;
				}
				(builder..write((Rune.ofInt(code[0])).toUtf16String() ?? ""));
				kept = builder.length;
				i += digits;
			} else {
				this.fail("Unknown escape sequence '\\${String.fromCharCode(escape)}'.", this.onLine(text_n + 2));
				return null;
			}
		}
		return builder.toString();
	}

	MermaidValue? parseBlockScalar(int parentIndent) {
		this._lastSpan = this.here(1);
		bool literal = this.current == 124;
		this._cursor.advance(1);
		int chomping = 0;
		for (int i = 0; i < 2; i++) {
			int c = this.current;
			if (((c == 45) || (c == 43)) && (chomping == 0)) {
				chomping = (c == 45) ? (-1) : 1;
				this._cursor.advance(1);
			} else if (CharIsAscii.isAsciiDigit(c)) {
				return this.fail("Indentation indicators on block scalars are not supported.", 1);
			}
		}
		int t21443_p;
		if ((!((((((t21443_p = this.current) == 32) || (t21443_p == 9)) || (t21443_p == 13)) || (t21443_p == 10)) || (t21443_p == 35))) && (!this._cursor.isAtEnd)) {
			return this.fail("Unexpected '${String.fromCharCode(this.current)}' in a block scalar header.", 1);
		}
		if (!this.finishLine()) {
			return null;
		}
		StringBuffer text = StringBuffer();
		int contentIndent = -1;
		int emptyLines = 0;
		bool hasContent = false;
		bool previousMoreIndented = false;
		int leadingIndent = 0;
		while (!this._cursor.isAtEnd) {
			int rest_p = this._cursor.remaining;
			Uint16List rest_a = this._cursor.source_a;
			int rest_o = rest_p ~/ 67108864;
			int rest_n = rest_p % 67108864;
			int lineEnd = SearchValues.indexOfAny(rest_a, rest_o, rest_n, YamlReader.LineBreaks);
			if (lineEnd < 0) {
				lineEnd = rest_n;
			}
			int spaces = CharSpan.indexOfAnyExceptCharSpanChar(rest_a, rest_o, lineEnd, 32);
			if (spaces < 0) {
				leadingIndent = math.max(leadingIndent, lineEnd);
				emptyLines++;
				this._cursor.advance(lineEnd);
				this._cursor.skipLineBreak();
				continue;
			}
			if (contentIndent < 0) {
				if (((parentIndent < 0) && (spaces == 0)) && (leadingIndent == 0)) {
					return this.fail("Missing indentation for block scalar.", 0);
				}
				if (spaces <= parentIndent) {
					break;
				}
				contentIndent = spaces;
			} else if (spaces < contentIndent) {
				break;
			}
			Uint16List line_a = rest_a;
			int line_o = rest_o + contentIndent;
			int line_n = lineEnd - contentIndent;
			int t21444_p;
			bool moreIndented = ((t21444_p = line_a[line_o]) == 32) || (t21444_p == 9);
			if (!hasContent) {
				StringBuilderAppend.append(text, 10, emptyLines);
			} else if ((literal || previousMoreIndented) || moreIndented) {
				StringBuilderAppend.append(text, 10, emptyLines + 1);
			} else if (emptyLines == 0) {
				(text..writeCharCode(32));
			} else {
				StringBuilderAppend.append(text, 10, emptyLines);
			}
			(text..write((String.fromCharCodes(line_a, line_o, line_o + line_n)) ?? ""));
			hasContent = true;
			previousMoreIndented = moreIndented;
			emptyLines = 0;
			this._cursor.advance(lineEnd);
			this._cursor.skipLineBreak();
		}
		if (((!hasContent) && (parentIndent < 0)) && (leadingIndent == 0)) {
			return this.fail("Missing indentation for block scalar.", 0);
		}
		if (hasContent && (chomping >= 0)) {
			(text..writeCharCode(10));
		}
		if (chomping > 0) {
			StringBuilderAppend.append(text, 10, emptyLines);
		}
		MermaidValue value = MermaidValue.fromString(text.toString());
		this.skipBlankLines(false);
		return this._failed ? null : value;
	}

	bool finishLine() {
		this._cursor.skipWhitespace();
		if ((this.current == 35) && this.isAfterSpace()) {
			this._cursor.readToEndOfLine(5);
		}
		if (this._cursor.isAtEnd || this._cursor.skipLineBreak()) {
			return true;
		}
		if (this.current == 58) {
			this.fail("A mapping value is not allowed here.", 1);
		} else {
			this.failUnexpected("Unexpected content after the value.");
		}
		return false;
	}

	bool skipBlankLines(bool allowTab) {
		while (!this._cursor.isAtEnd) {
			int lineStart = this._cursor.position;
			this._cursor.skipWhitespace();
			if (this.current == 35) {
				this._cursor.readToEndOfLine(5);
			}
			if (this._cursor.skipLineBreak()) {
				continue;
			}
			if (this._cursor.isAtEnd) {
				return false;
			}
			bool t21449_b = !allowTab;
			if (t21449_b) {
				int t21448_p = this._cursor.source;
				Uint16List t21445_a = this._cursor.source_a;
				int t21446_o = t21448_p ~/ 67108864;
				int t21447_n = t21448_p % 67108864;
				t21449_b = CharSpan.containsCharSpanChar(t21445_a, t21446_o + lineStart, this._cursor.position - lineStart, 9);
			}
			if (t21449_b) {
				this.fail("Tabs cannot be used for indentation.", 0);
				return false;
			}
			return true;
		}
		return false;
	}

	bool indentHoldsATab() {
		int t21453_p = this._cursor.source;
		Uint16List t21450_a = this._cursor.source_a;
		int t21451_o = t21453_p ~/ 67108864;
		int t21452_n = t21453_p % 67108864;
		Uint16List before_a = t21450_a;
		int before_o = t21451_o;
		int before_n = this._cursor.position;
		int lineStart = SearchValues.lastIndexOfAny(before_a, before_o, before_n, YamlReader.LineBreaks) + 1;
		return CharSpan.containsCharSpanChar(before_a, before_o + lineStart, before_n - lineStart, 9);
	}

	void skipFlowSpace() {
		while (true) {
			this._cursor.skipWhitespaceAndLineBreaks();
			if ((this.current != 35) || (!this.isAfterSpace())) {
				return;
			}
			this._cursor.readToEndOfLine(5);
		}
	}

	bool isAfterSpace() {
		int position = this._cursor.position;
		int t21458_p = 0;
		bool t21459_b = position == 0;
		if (!t21459_b) {
			int t21457_p = this._cursor.source;
			Uint16List t21454_a = this._cursor.source_a;
			int t21455_o = t21457_p ~/ 67108864;
			int t21456_n = t21457_p % 67108864;
			t21459_b = ((((t21458_p = t21454_a[t21455_o + (position - 1)]) == 32) || (t21458_p == 9)) || (t21458_p == 13)) || (t21458_p == 10);
		}
		return t21459_b;
	}

	bool isSequenceEntry() {
		return (this.current == 45) && YamlReader.isSpaceOrEnd(this._cursor.peek(1));
	}

	bool isDocumentMarker() {
		int rest_p = this._cursor.remaining;
		Uint16List rest_a = this._cursor.source_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		return ((this._cursor.column == 1) && (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("---"), 0, 3) || CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("..."), 0, 3))) && YamlReader.isSpaceOrEnd(this._cursor.peek(3));
	}

	bool isMappingEntry() {
		int rest_p = this._cursor.remaining;
		Uint16List rest_a = this._cursor.source_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			return false;
		}
		int end;
		int t21460_s = rest_a[rest_o];
		if (t21460_s == 34) {
			end = YamlReader.doubleQuotedLength(rest_a, rest_o + 1, rest_n - 1, false, List<bool>.filled(1, false));
		} else if (t21460_s == 39) {
			end = YamlReader.singleQuotedLength(rest_a, rest_o + 1, rest_n - 1, false, List<bool>.filled(1, false));
		} else {
			if (!YamlReader.isPlainStart(rest_a, rest_o, rest_n, false)) {
				return false;
			}
			end = YamlReader.plainLength(rest_a, rest_o, rest_n, false);
			return (end < rest_n) && (rest_a[rest_o + end] == 58);
		}
		if (end < 0) {
			return false;
		}
		Uint16List after_a = rest_a;
		int after_o = rest_o + (end + 2);
		int after_n = rest_n - (end + 2);
		int colon = CharSpan.indexOfAnyExceptCharSpanCharSpan(after_a, after_o, after_n, chars(" \t"), 0, 2);
		return ((colon >= 0) && (after_a[after_o + colon] == 58)) && (((colon + 1) == after_n) || YamlReader.isSpaceOrEnd(after_a[after_o + (colon + 1)]));
	}

	(int, int) position() {
		return ((this._cursor.line + this._firstLine) - 1, (this._cursor.line == 1) ? ((this._cursor.column + this._firstColumn) - 1) : this._cursor.column);
	}

	YamlSpan here(int length) {
		if (this._spans == null) {
			return YamlSpan();
		}
		(int, int) t21461_t = this.position();
		int line = t21461_t.$1;
		int column = t21461_t.$2;
		return YamlSpan.ofIntIntInt(line, column + this._spans!.columnShift, length);
	}

	YamlSpan keySpan(int line, int column, int start) {
		YamlSpan t21466_c;
		if (this._spans == null) {
			t21466_c = YamlSpan();
		} else {
			(Uint16List, int, int) t21465_r = this.keyText(start);
			Uint16List t21462_a = t21465_r.$1;
			int t21463_o = t21465_r.$2;
			int t21464_n = t21465_r.$3;
			t21466_c = YamlSpan.ofIntIntInt(line, column + this._spans!.columnShift, t21464_n);
		}
		return t21466_c;
	}

	int keyLength(int start) {
		(Uint16List, int, int) text_r = this.keyText(start);
		Uint16List text_a = text_r.$1;
		int text_o = text_r.$2;
		int text_n = text_r.$3;
		int lineEnd = SearchValues.indexOfAny(text_a, text_o, text_n, YamlReader.LineBreaks);
		return (lineEnd < 0) ? text_n : lineEnd;
	}

	(Uint16List, int, int) keyText(int start) {
		int t21470_p = this._cursor.source;
		Uint16List t21467_a = this._cursor.source_a;
		int t21468_o = t21470_p ~/ 67108864;
		int t21469_n = t21470_p % 67108864;
		Uint16List text_a = t21467_a;
		int text_o = t21468_o + start;
		int text_n = this._cursor.position - start;
		if ((text_n > 0) && (text_a[text_o + (text_n - 1)] == 58)) {
			int t21471_o = text_o;
			int t21472_n = text_n - 1;
			text_a = text_a;
			text_o = t21471_o;
			text_n = t21472_n;
		}
		int t21473_p = CharSpan.trimEndCharSpanCharSpan(text_a, text_o, text_n, chars(" \t"), 0, 2);
		int t21474_o = t21473_p ~/ 67108864;
		int t21475_n = t21473_p % 67108864;
		return (text_a, t21474_o, t21475_n);
	}

	int restOfLine() {
		int t21479_p = this._cursor.remaining;
		Uint16List t21476_a = this._cursor.source_a;
		int t21477_o = t21479_p ~/ 67108864;
		int t21478_n = t21479_p % 67108864;
		int t21480_s = this.onLine(2147483647);
		int t21481_p = CharSpan.trimEndCharSpanCharSpan(t21476_a, t21477_o, t21480_s, chars(" \t"), 0, 2);
		int t21482_o = t21481_p ~/ 67108864;
		int t21483_n = t21481_p % 67108864;
		return t21483_n;
	}

	int onLine(int length) {
		int rest_p = this._cursor.remaining;
		Uint16List rest_a = this._cursor.source_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int lineEnd = SearchValues.indexOfAny(rest_a, rest_o, rest_n, YamlReader.LineBreaks);
		return math.min(length, (lineEnd < 0) ? rest_n : lineEnd);
	}

	int nameLength() {
		int rest_p = this._cursor.remaining;
		Uint16List rest_a = this._cursor.source_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int length = 1;
		while (((length < rest_n) && (!YamlReader.isSpaceOrEnd(rest_a[rest_o + length]))) && (!YamlReader.isFlowIndicator(rest_a[rest_o + length]))) {
			length++;
		}
		return length;
	}

	MermaidValue recorded(MermaidValue collection, List<YamlSpan>? spans, List<YamlMark>? marks, YamlSpan start) {
		if (spans != null) {
			this._spans!.add(collection, spans!);
		}
		if (marks != null) {
			this._anchors!.addMermaidValueList(collection, marks!);
		}
		this._lastSpan = start;
		return collection;
	}

	void checkEntry() {
		(int, int) t21484_t = this.position();
		int line = t21484_t.$1;
		int column = t21484_t.$2;
		this._checkpoint.check(line, column);
	}

	void enter(int depth) {
		if (depth > this._maxDepth) {
			(int, int) t21485_t = this.position();
			int line = t21485_t.$1;
			int column = t21485_t.$2;
			throw MermaidResourceLimitException("MaxRecursionDepth", depth, this._maxDepth, line, column);
		}
		this._deepest = math.max(this._deepest, depth);
	}

	MermaidValue? failUnexpected(String message) {
		return this.isDocumentMarker() ? this.fail("Document markers are not supported.", 3) : this.fail(message, this.restOfLine());
	}

	MermaidValue? fail(String message, int length) {
		(int, int) t21486_t = this.position();
		int line = t21486_t.$1;
		int column = t21486_t.$2;
		return this.failAt(line, column, message, length);
	}

	MermaidValue? failAt(int line, int column, String message, int length) {
		if (!this._failed) {
			this._failed = true;
			MermaidDiagnostic t21487_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, message, line, column);
			t21487_new.length = length;
			this._diagnostics.add(t21487_new);
		}
		int t21491_p = this._cursor.source;
		Uint16List t21488_a = this._cursor.source_a;
		int t21489_o = t21491_p ~/ 67108864;
		int t21490_n = t21491_p % 67108864;
		this._cursor.advance(t21490_n - this._cursor.position);
		return null;
	}

	static bool isSpaceOrEnd(int c) {
		return ((((c == 32) || (c == 9)) || (c == 13)) || (c == 10)) || (c == 0);
	}

	static bool isFlowIndicator(int c) {
		return ((((c == 44) || (c == 91)) || (c == 93)) || (c == 123)) || (c == 125);
	}

	static bool isPlainStart(Uint16List rest_a, int rest_o, int rest_n, bool flow) {
		if (rest_n == 0) {
			return false;
		}
		int t21492_s = rest_a[rest_o];
		if ((((((t21492_s == 32) || (t21492_s == 9)) || (t21492_s == 13)) || (t21492_s == 10)) || (((((t21492_s == 44) || (t21492_s == 91)) || (t21492_s == 93)) || (t21492_s == 123)) || (t21492_s == 125))) || (((((((((((t21492_s == 35) || (t21492_s == 38)) || (t21492_s == 42)) || (t21492_s == 33)) || (t21492_s == 124)) || (t21492_s == 62)) || (t21492_s == 39)) || (t21492_s == 34)) || (t21492_s == 37)) || (t21492_s == 64)) || (t21492_s == 96))) {
			return false;
		} else if (((t21492_s == 45) || (t21492_s == 63)) || (t21492_s == 58)) {
			int next = (rest_n > 1) ? rest_a[rest_o + 1] : 0;
			return (!YamlReader.isSpaceOrEnd(next)) && (!(flow && YamlReader.isFlowIndicator(next)));
		} else {
			return true;
		}
	}

	static int plainLength(Uint16List rest_a, int rest_o, int rest_n, bool flow) {
		SearchValues stops = flow ? YamlReader.FlowPlainStops : YamlReader.BlockPlainStops;
		int offset = 0;
		while (true) {
			int found = SearchValues.indexOfAny(rest_a, rest_o + offset, rest_n - offset, stops);
			if (found < 0) {
				return rest_n;
			}
			int at = offset + found;
			int c = rest_a[rest_o + at];
			int next = ((at + 1) < rest_n) ? rest_a[rest_o + (at + 1)] : 0;
			int t21493_p = 0;
			bool stop = (c == 58) ? (YamlReader.isSpaceOrEnd(next) || (flow && YamlReader.isFlowIndicator(next))) : ((c == 35) ? ((at > 0) && (((t21493_p = rest_a[rest_o + (at - 1)]) == 32) || (t21493_p == 9))) : true);
			if (stop) {
				return at;
			}
			offset = at + 1;
		}
	}

	static int doubleQuotedLength(Uint16List rest_a, int rest_o, int rest_n, bool multiline, List<bool> escaped) {
		escaped[0] = false;
		int offset = 0;
		while (true) {
			int found = SearchValues.indexOfAny(rest_a, rest_o + offset, rest_n - offset, YamlReader.DoubleQuotedStops);
			if (found < 0) {
				return -1;
			}
			int at = offset + found;
			int t21494_s = rest_a[rest_o + at];
			if (t21494_s == 34) {
				return at;
			} else if (t21494_s == 92) {
				escaped[0] = true;
				if ((at + 1) >= rest_n) {
					return -1;
				}
				int t21495_p;
				if ((((t21495_p = rest_a[rest_o + (at + 1)]) == 13) || (t21495_p == 10)) && (!multiline)) {
					return -2;
				}
				offset = at + 2;
			} else {
				if (!multiline) {
					return -2;
				}
				offset = at + 1;
			}
		}
	}

	static int singleQuotedLength(Uint16List rest_a, int rest_o, int rest_n, bool multiline, List<bool> escaped) {
		escaped[0] = false;
		int offset = 0;
		while (true) {
			int found = SearchValues.indexOfAny(rest_a, rest_o + offset, rest_n - offset, YamlReader.SingleQuotedStops);
			if (found < 0) {
				return -1;
			}
			int at = offset + found;
			if (rest_a[rest_o + at] != 39) {
				if (!multiline) {
					return -2;
				}
				offset = at + 1;
				continue;
			}
			if (((at + 1) < rest_n) && (rest_a[rest_o + (at + 1)] == 39)) {
				escaped[0] = true;
				offset = at + 2;
				continue;
			}
			return at;
		}
	}

	MermaidValue plain(Uint16List text_a, int text_o, int text_n) {
		return (this._plainText && (text_n > 0)) ? MermaidValue.fromString(String.fromCharCodes(text_a, text_o, text_o + text_n)) : YamlReader.resolvePlain(text_a, text_o, text_n);
	}

	static MermaidValue resolvePlain(Uint16List text_a, int text_o, int text_n) {
		if ((((CharSpan.isText(text_a, text_o, text_n, "") || CharSpan.isText(text_a, text_o, text_n, "~")) || CharSpan.isText(text_a, text_o, text_n, "null")) || CharSpan.isText(text_a, text_o, text_n, "Null")) || CharSpan.isText(text_a, text_o, text_n, "NULL")) {
			return MermaidValue.null_;
		} else if ((CharSpan.isText(text_a, text_o, text_n, "true") || CharSpan.isText(text_a, text_o, text_n, "True")) || CharSpan.isText(text_a, text_o, text_n, "TRUE")) {
			return MermaidValue.true_;
		} else if ((CharSpan.isText(text_a, text_o, text_n, "false") || CharSpan.isText(text_a, text_o, text_n, "False")) || CharSpan.isText(text_a, text_o, text_n, "FALSE")) {
			return MermaidValue.false_;
		} else if (((((CharSpan.isText(text_a, text_o, text_n, ".inf") || CharSpan.isText(text_a, text_o, text_n, ".Inf")) || CharSpan.isText(text_a, text_o, text_n, ".INF")) || CharSpan.isText(text_a, text_o, text_n, "+.inf")) || CharSpan.isText(text_a, text_o, text_n, "+.Inf")) || CharSpan.isText(text_a, text_o, text_n, "+.INF")) {
			return MermaidValue.fromNumber(double.infinity);
		} else if ((CharSpan.isText(text_a, text_o, text_n, "-.inf") || CharSpan.isText(text_a, text_o, text_n, "-.Inf")) || CharSpan.isText(text_a, text_o, text_n, "-.INF")) {
			return MermaidValue.fromNumber(double.negativeInfinity);
		} else if ((CharSpan.isText(text_a, text_o, text_n, ".nan") || CharSpan.isText(text_a, text_o, text_n, ".NaN")) || CharSpan.isText(text_a, text_o, text_n, ".NAN")) {
			return MermaidValue.fromNumber(double.nan);
		}
		Float64List number = Float64List(1);
		return (YamlReader.tryParseInteger(text_a, text_o, text_n, number) || YamlReader.tryParseFloat(text_a, text_o, text_n, number)) ? MermaidValue.fromNumber(number[0]) : MermaidValue.fromString(String.fromCharCodes(text_a, text_o, text_o + text_n));
	}

	static bool tryParseInteger(Uint16List text_a, int text_o, int text_n, Float64List value) {
		value[0] = 0.0;
		bool negative = false;
		Uint16List digits_a = text_a;
		int digits_o = text_o;
		int digits_n = text_n;
		int t21496_p = 0;
		if ((!(digits_n == 0)) && (((t21496_p = digits_a[digits_o]) == 45) || (t21496_p == 43))) {
			negative = digits_a[digits_o] == 45;
			int t21497_o = digits_o + 1;
			int t21498_n = digits_n - 1;
			digits_a = digits_a;
			digits_o = t21497_o;
			digits_n = t21498_n;
		}
		if (digits_n == 0) {
			return false;
		}
		int radix = 10;
		int t21499_p = 0;
		if (((digits_n > 1) && (digits_a[digits_o] == 48)) && ((((t21499_p = digits_a[digits_o + 1]) == 98) || (t21499_p == 111)) || (t21499_p == 120))) {
			int t21500_s;
			radix = ((t21500_s = digits_a[digits_o + 1]) == 98) ? 2 : ((t21500_s == 111) ? 8 : 16);
			int t21501_o = digits_o + 2;
			int t21502_n = digits_n - 2;
			digits_a = digits_a;
			digits_o = t21501_o;
			digits_n = t21502_n;
		} else if (digits_a[digits_o] == 95) {
			return false;
		}
		if ((digits_n == 0) || (digits_a[digits_o + (digits_n - 1)] == 95)) {
			return false;
		}
		bool hasDigits = false;
		Uint16List t21503_a = digits_a;
		int t21504_o = digits_o;
		int t21505_n = digits_n;
		for (int t21506_i = 0; t21506_i < t21505_n; t21506_i++) {
			int c = t21503_a[t21504_o + t21506_i];
			{
				if (c == 95) {
					continue;
				}
				int digit = CharIsAscii.isAsciiDigit(c) ? (c - 48) : (CharIsAscii.isAsciiHexDigit(c) ? (((c | 32) - 97) + 10) : 99);
				if (digit >= radix) {
					return false;
				}
				value[0] = (value[0] * (radix.toDouble())) + (digit.toDouble());
				hasDigits = true;
			}
		}
		if (!hasDigits) {
			return false;
		}
		if (radix == 10) {
			value[0] = YamlReader.parseDouble(digits_a, digits_o, digits_n);
		}
		value[0] = negative ? (-value[0]) : value[0];
		return true;
	}

	static bool tryParseFloat(Uint16List text_a, int text_o, int text_n, Float64List value) {
		value[0] = 0.0;
		if ((text_n == 0) || (text_a[text_o + (text_n - 1)] == 95)) {
			return false;
		}
		int i = 0;
		if (text_a[text_o] == 46) {
			i = YamlReader.skipDigits(text_a, text_o, text_n, 1, true);
			if (i == 1) {
				return false;
			}
		} else {
			int t21507_p;
			if (((t21507_p = text_a[text_o]) == 45) || (t21507_p == 43)) {
				i++;
			}
			if ((i >= text_n) || (!CharIsAscii.isAsciiDigit(text_a[text_o + i]))) {
				return false;
			}
			i = YamlReader.skipDigits(text_a, text_o, text_n, i + 1, true);
			if ((i < text_n) && (text_a[text_o + i] == 46)) {
				i = YamlReader.skipDigits(text_a, text_o, text_n, i + 1, true);
			}
		}
		int t21508_p = 0;
		if ((i < text_n) && (((t21508_p = text_a[text_o + i]) == 101) || (t21508_p == 69))) {
			i++;
			int t21509_p = 0;
			if ((i < text_n) && (((t21509_p = text_a[text_o + i]) == 45) || (t21509_p == 43))) {
				i++;
			}
			int exponent = i;
			i = YamlReader.skipDigits(text_a, text_o, text_n, i, false);
			if (i == exponent) {
				return false;
			}
		}
		if (i != text_n) {
			return false;
		}
		value[0] = YamlReader.parseDouble(text_a, text_o, text_n);
		return true;
	}

	static int skipDigits(Uint16List text_a, int text_o, int text_n, int start, bool underscores) {
		int i = start;
		while ((i < text_n) && (CharIsAscii.isAsciiDigit(text_a[text_o + i]) || (underscores && (text_a[text_o + i] == 95)))) {
			i++;
		}
		return i;
	}

	static double parseDouble(Uint16List text_a, int text_o, int text_n) {
		double parse(Uint16List digits_a, int digits_o, int digits_n) {
			Float64List value = Float64List(1);
			return (doubleTryParseSpan(digits_a, digits_o, digits_n, 167, value)) ? value[0] : double.nan;
		}
		if (!CharSpan.containsCharSpanChar(text_a, text_o, text_n, 95)) {
			return parse(text_a, text_o, text_n);
		}
		Uint16List t21512_a;
		int t21513_o;
		int t21514_n;
		if (text_n <= 128) {
			Uint16List t21510_a = Uint16List(text_n);
			t21512_a = t21510_a;
			t21513_o = 0;
			t21514_n = t21510_a.length;
		} else {
			Uint16List t21511_a = Uint16List(text_n);
			t21512_a = t21511_a;
			t21513_o = 0;
			t21514_n = t21511_a.length;
		}
		Uint16List buffer_a = t21512_a;
		int buffer_o = t21513_o;
		int buffer_n = t21514_n;
		int length = 0;
		Uint16List t21515_a = text_a;
		int t21516_o = text_o;
		int t21517_n = text_n;
		for (int t21518_i = 0; t21518_i < t21517_n; t21518_i++) {
			int c = t21515_a[t21516_o + t21518_i];
			{
				if (c != 95) {
					buffer_a[buffer_o + (length++)] = c;
				}
			}
		}
		return parse(buffer_a, buffer_o, length);
	}
}
