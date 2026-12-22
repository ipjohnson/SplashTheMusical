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
	SourceCursor _cursor = SourceCursor();
	bool _failed = false;
	YamlSpan _lastSpan = YamlSpan();

	YamlReader.ofCharSpanListIntIntIntCheckpointYamlSpansBool(Uint16List source_a, int source_o, int source_n, List<MermaidDiagnostic> diagnostics, int maxDepth, int firstLine, int firstColumn, Checkpoint checkpoint, YamlSpans? spans, bool plainText) {
		this._cursor = SourceCursor.ofCharSpan(source_a, source_o, source_n);
		this._diagnostics = diagnostics;
		this._maxDepth = maxDepth;
		this._firstLine = firstLine;
		this._firstColumn = firstColumn;
		this._checkpoint = checkpoint;
		this._spans = spans;
		this._plainText = plainText;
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
		this._cursor = other._cursor.copy();
		this._failed = other._failed;
		this._lastSpan = other._lastSpan;
	}

	YamlReader copy() {
		return YamlReader._copy(this);
	}

	static MermaidValue? read(Uint16List source_a, int source_o, int source_n, List<MermaidDiagnostic> diagnostics, ResourceLimits? limits, int firstLine, int firstColumn, Checkpoint checkpoint, YamlSpans? spans, bool plainText) {
		YamlReader reader = YamlReader.ofCharSpanListIntIntIntCheckpointYamlSpansBool(source_a, source_o, source_n, diagnostics, (limits ?? ResourceLimits.default_).maxRecursionDepth, firstLine, firstColumn, checkpoint, spans, plainText);
		return reader.readDocument();
	}

	int get current {
		return this._cursor.current;
	}

	int get indent {
		return this._cursor.column - 1;
	}

	MermaidValue? readDocument() {
		if (!this.skipBlankLines(true)) {
			return this._failed ? null : MermaidValue.null_;
		}
		if ((this.current == 37) && (this._cursor.column == 1)) {
			return this.fail("YAML directives are not supported.", this.restOfLine());
		}
		if (this.indentHoldsATab() && (this.isSequenceEntry() || this.isMappingEntry())) {
			return this.fail("Tabs cannot be used for indentation.", 0);
		}
		MermaidValue? value = this.parseBlockNode(-1, 0);
		if ((!this._failed) && (!this._cursor.isAtEnd)) {
			this.failUnexpected("Unexpected content after the document.");
		}
		if (this._spans != null) {
			this._spans!.root = this._lastSpan;
		}
		return this._failed ? null : value;
	}

	MermaidValue? parseBlockNode(int parentIndent, int depth) {
		if (this.isDocumentMarker()) {
			return this.fail("Document markers are not supported.", 3);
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
		while (true) {
			this.checkEntry();
			this._cursor.advance(1);
			MermaidValue? item = this.parseEntryValue(indent, false, true, depth + 1);
			if (item == null) {
				return null;
			}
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
		return this.recorded(MermaidValue.fromItems(items), spans, start);
	}

	MermaidValue? parseBlockMapping(int depth) {
		this.enter(depth + 1);
		int indent = this.indent;
		YamlSpan start = this.here(1);
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		List<YamlSpan>? spans = (this._spans == null) ? null : (<YamlSpan>[]);
		while (true) {
			this.checkEntry();
			(int, int) t20384_t = this.position();
			int line = t20384_t.$1;
			int column = t20384_t.$2;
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
			if (!dictionaryTryAdd(entries, key!, value!)) {
				return this.failAt(line, column, "Duplicate mapping key '${key!}'.", keyLength);
			}
			if (spans != null) {
				spans!.add(keySpan);
			}
			if (spans != null) {
				spans!.add(this._lastSpan);
			}
			if (this._cursor.isAtEnd || (this.indent < indent)) {
				break;
			}
			if (this.indent > indent) {
				return this.fail("Bad indentation of a mapping entry.", 0);
			}
			if (!this.isMappingEntry()) {
				return this.failUnexpected("Expected a mapping entry.");
			}
		}
		return this.recorded(MermaidValue.fromEntries(entries), spans, start);
	}

	MermaidValue? parseEntryValue(int parentIndent, bool sameIndentSequence, bool compact, int depth) {
		this._cursor.skipWhitespace();
		int t20385_p = 0;
		if (this._cursor.isAtEnd || ((((t20385_p = this.current) == 13) || (t20385_p == 10)) || (t20385_p == 35))) {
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

	MermaidValue? parseScalarLine(int parentIndent, int depth) {
		int t20386_p;
		if (((t20386_p = this.current) == 124) || (t20386_p == 62)) {
			return this.parseBlockScalar(parentIndent);
		}
		int t20390_p = this._cursor.remaining;
		Uint16List t20387_a = this._cursor.source_a;
		int t20388_o = t20390_p ~/ 67108864;
		int t20389_n = t20390_p % 67108864;
		if (YamlReader.isPlainStart(t20387_a, t20388_o, t20389_n, false)) {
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
				MermaidValue? t20395_c;
				if (this._failed) {
					t20395_c = null;
				} else {
					Uint16List t20392_a;
					int t20393_o;
					int t20394_n;
					if (folded == null) {
						t20392_a = first_a;
						t20393_o = first_o;
						t20394_n = first_n;
					} else {
						Uint16List t20391_a = chars(folded!.toString());
						t20392_a = t20391_a;
						t20393_o = 0;
						t20394_n = t20391_a.length;
					}
					t20395_c = this.plain(t20392_a, t20393_o, t20394_n);
				}
				return t20395_c;
			}
			folded = folded ?? ((StringBuffer()..write((String.fromCharCodes(first_a, first_o, first_o + first_n)) ?? "")));
			int emptyLines = this._cursor.line - nextLine;
			if (emptyLines == 0) {
				(folded!..writeCharCode(32));
			} else {
				StringBuilderAppend.append(folded!, 10, emptyLines);
			}
			(Uint16List, int, int) t20399_r = this.readPlainLine();
			Uint16List t20396_a = t20399_r.$1;
			int t20397_o = t20399_r.$2;
			int t20398_n = t20399_r.$3;
			(folded!..write((String.fromCharCodes(t20396_a, t20397_o, t20397_o + t20398_n)) ?? ""));
		}
	}

	(Uint16List, int, int) readPlainLine() {
		int t20403_p = this._cursor.remaining;
		Uint16List t20400_a = this._cursor.source_a;
		int t20401_o = t20403_p ~/ 67108864;
		int t20402_n = t20403_p % 67108864;
		int t20408_p = this._cursor.remaining;
		Uint16List t20405_a = this._cursor.source_a;
		int t20406_o = t20408_p ~/ 67108864;
		int t20407_n = t20408_p % 67108864;
		int t20404_s = YamlReader.plainLength(t20405_a, t20406_o, t20407_n, false);
		int t20409_p = CharSpan.trimEndCharSpanCharSpan(t20400_a, t20401_o, t20404_s, chars(" \t"), 0, 2);
		int t20410_o = t20409_p ~/ 67108864;
		int t20411_n = t20409_p % 67108864;
		Uint16List text_a = t20400_a;
		int text_o = t20410_o;
		int text_n = t20411_n;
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
		YamlSpan t20412_new = start.copy();
		t20412_new.length = (this._cursor.line == startLine) ? (this._cursor.position - startOffset) : 1;
		this._lastSpan = t20412_new;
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
		int t20416_p = this._cursor.remaining;
		Uint16List t20413_a = this._cursor.source_a;
		int t20414_o = t20416_p ~/ 67108864;
		int t20415_n = t20416_p % 67108864;
		if (!YamlReader.isPlainStart(t20413_a, t20414_o, t20415_n, flow)) {
			return this.fail("A plain scalar cannot start with '${String.fromCharCode(c)}'.", (CharSurrogate.isHighSurrogate(c) && CharSurrogate.isLowSurrogate(this._cursor.peek(1))) ? 2 : 1);
		}
		int t20420_p = this._cursor.remaining;
		Uint16List t20417_a = this._cursor.source_a;
		int t20418_o = t20420_p ~/ 67108864;
		int t20419_n = t20420_p % 67108864;
		int length = YamlReader.plainLength(t20417_a, t20418_o, t20419_n, flow);
		int t20424_p = this._cursor.remaining;
		Uint16List t20421_a = this._cursor.source_a;
		int t20422_o = t20424_p ~/ 67108864;
		int t20423_n = t20424_p % 67108864;
		int t20425_p = CharSpan.trimEndCharSpanCharSpan(t20421_a, t20422_o, length, chars(" \t"), 0, 2);
		int t20426_o = t20425_p ~/ 67108864;
		int t20427_n = t20425_p % 67108864;
		Uint16List text_a = t20421_a;
		int text_o = t20426_o;
		int text_n = t20427_n;
		MermaidValue value = this.plain(text_a, text_o, text_n);
		this._cursor.advance(text_n);
		return value;
	}

	MermaidValue? parseFlowCollection(int depth) {
		this.enter(depth + 1);
		(int, int) t20428_t = this.position();
		int line = t20428_t.$1;
		int column = t20428_t.$2;
		bool mapping = this.current == 123;
		int close = mapping ? 125 : 93;
		List<MermaidValue>? items = mapping ? null : (<MermaidValue>[]);
		Map<String, MermaidValue>? entries = mapping ? (<String, MermaidValue>{}) : null;
		List<YamlSpan>? spans = (this._spans == null) ? null : (<YamlSpan>[]);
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
			int t20432_p = this._cursor.remaining;
			Uint16List t20429_a = this._cursor.source_a;
			int t20430_o = t20432_p ~/ 67108864;
			int t20431_n = t20432_p % 67108864;
			bool plain = YamlReader.isPlainStart(t20429_a, t20430_o, t20431_n, true);
			if (entries != null) {
				(int, int) t20433_t = this.position();
				int keyLine = t20433_t.$1;
				int keyColumn = t20433_t.$2;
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
						int t20437_p = this._cursor.remaining;
						Uint16List t20434_a = this._cursor.source_a;
						int t20435_o = t20437_p ~/ 67108864;
						int t20436_n = t20437_p % 67108864;
						plain = YamlReader.isPlainStart(t20434_a, t20435_o, t20436_n, true);
						MermaidValue? parsed = this.parseInlineValue(depth + 1, true);
						if (parsed == null) {
							return null;
						}
						value = parsed!;
						valueSpan = this._lastSpan;
					}
				}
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
				int itemEnd = this._cursor.position;
				int t20438_p;
				while (((t20438_p = this.current) == 32) || (t20438_p == 9)) {
					this._cursor.advance(1);
				}
				int t20439_p = 0;
				if ((this.current == 58) && (((((t20439_p = this._cursor.peek(1)) == 44) || (t20439_p == 93)) || (t20439_p == 125)) || YamlReader.isSpaceOrEnd(this._cursor.peek(1)))) {
					int t20440_p;
					if (((t20440_p = value!.kind) == 4) || (t20440_p == 5)) {
						return this.fail("Complex mapping keys are not supported.", 0);
					}
					String t20445_c;
					if (plain) {
						int t20444_p = this._cursor.source;
						Uint16List t20441_a = this._cursor.source_a;
						int t20442_o = t20444_p ~/ 67108864;
						int t20443_n = t20444_p % 67108864;
						t20445_c = String.fromCharCodes(t20441_a, t20442_o + itemStart, (t20442_o + itemStart) + (itemEnd - itemStart));
					} else {
						t20445_c = value!.string;
					}
					String key = t20445_c;
					this._cursor.advance(1);
					this.skipFlowSpace();
					MermaidValue pairValue = MermaidValue.null_;
					YamlSpan pairSpan = this.here(0);
					plain = false;
					if (((this.current != 44) && (this.current != close)) && (!this._cursor.isAtEnd)) {
						int t20449_p = this._cursor.remaining;
						Uint16List t20446_a = this._cursor.source_a;
						int t20447_o = t20449_p ~/ 67108864;
						int t20448_n = t20449_p % 67108864;
						plain = YamlReader.isPlainStart(t20446_a, t20447_o, t20448_n, true);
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
				}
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
				int t20453_p = this._cursor.remaining;
				Uint16List t20450_a = this._cursor.source_a;
				int t20451_o = t20453_p ~/ 67108864;
				int t20452_n = t20453_p % 67108864;
				int t20458_p = this._cursor.remaining;
				Uint16List t20455_a = this._cursor.source_a;
				int t20456_o = t20458_p ~/ 67108864;
				int t20457_n = t20458_p % 67108864;
				int t20454_s = YamlReader.plainLength(t20455_a, t20456_o, t20457_n, true);
				int t20459_p = CharSpan.trimEndCharSpanCharSpan(t20450_a, t20451_o, t20454_s, chars(" \t"), 0, 2);
				int t20460_o = t20459_p ~/ 67108864;
				int t20461_n = t20459_p % 67108864;
				return this.fail("Plain scalars that continue on the next line are not supported.", t20461_n);
			}
			return this.fail("Expected ',' or '${String.fromCharCode(close)}'.", 1);
		}
		MermaidValue collection = (entries != null) ? MermaidValue.fromEntries(entries!) : MermaidValue.fromItems(items!);
		if (spans != null) {
			this._spans!.add(collection, spans!);
		}
		return collection;
	}

	String? readFlowKey() {
		int t20462_s = this.current;
		if (t20462_s == 34) {
			MermaidValue? doubleQuoted = this.readDoubleQuoted();
			return (doubleQuoted == null) ? null : doubleQuoted!.string;
		} else if (t20462_s == 39) {
			MermaidValue? singleQuoted = this.readSingleQuoted();
			return (singleQuoted == null) ? null : singleQuoted!.string;
		} else if (((t20462_s == 91) || (t20462_s == 123)) || ((t20462_s == 63) && YamlReader.isSpaceOrEnd(this._cursor.peek(1)))) {
			this.fail("Complex mapping keys are not supported.", 1);
			return null;
		} else if ((t20462_s == 58) && (!YamlReader.isPlainStart(this._cursor.source_a, this._cursor.remaining ~/ 67108864, this._cursor.remaining % 67108864, true))) {
			return "null";
		}
		int t20466_p = this._cursor.remaining;
		Uint16List t20463_a = this._cursor.source_a;
		int t20464_o = t20466_p ~/ 67108864;
		int t20465_n = t20466_p % 67108864;
		if (!YamlReader.isPlainStart(t20463_a, t20464_o, t20465_n, true)) {
			this.parseInlineValue(0, true);
			return null;
		}
		int t20470_p = this._cursor.remaining;
		Uint16List t20467_a = this._cursor.source_a;
		int t20468_o = t20470_p ~/ 67108864;
		int t20469_n = t20470_p % 67108864;
		int t20475_p = this._cursor.remaining;
		Uint16List t20472_a = this._cursor.source_a;
		int t20473_o = t20475_p ~/ 67108864;
		int t20474_n = t20475_p % 67108864;
		int t20471_s = YamlReader.plainLength(t20472_a, t20473_o, t20474_n, true);
		int t20476_p = CharSpan.trimEndCharSpanCharSpan(t20467_a, t20468_o, t20471_s, chars(" \t"), 0, 2);
		int t20477_o = t20476_p ~/ 67108864;
		int t20478_n = t20476_p % 67108864;
		Uint16List text_a = t20467_a;
		int text_o = t20477_o;
		int text_n = t20478_n;
		this._cursor.advance(text_n);
		return String.fromCharCodes(text_a, text_o, text_o + text_n);
	}

	String? readMappingKey() {
		String key;
		int t20479_s = this.current;
		if (t20479_s == 34) {
			MermaidValue? doubleQuoted = this.readDoubleQuoted();
			if (doubleQuoted == null) {
				return null;
			}
			key = doubleQuoted!.string;
		} else if (t20479_s == 39) {
			MermaidValue? singleQuoted = this.readSingleQuoted();
			if (singleQuoted == null) {
				return null;
			}
			key = singleQuoted!.string;
		} else {
			int t20483_p = this._cursor.remaining;
			Uint16List t20480_a = this._cursor.source_a;
			int t20481_o = t20483_p ~/ 67108864;
			int t20482_n = t20483_p % 67108864;
			int length = YamlReader.plainLength(t20480_a, t20481_o, t20482_n, false);
			int t20487_p = this._cursor.remaining;
			Uint16List t20484_a = this._cursor.source_a;
			int t20485_o = t20487_p ~/ 67108864;
			int t20486_n = t20487_p % 67108864;
			int t20488_p = CharSpan.trimEndCharSpanCharSpan(t20484_a, t20485_o, length, chars(" \t"), 0, 2);
			int t20489_o = t20488_p ~/ 67108864;
			int t20490_n = t20488_p % 67108864;
			key = String.fromCharCodes(t20484_a, t20489_o, t20489_o + t20490_n);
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
		int t20494_p = this._cursor.remaining;
		Uint16List t20491_a = this._cursor.source_a;
		int t20492_o = t20494_p ~/ 67108864;
		int t20493_n = t20494_p % 67108864;
		Uint16List rest_a = t20491_a;
		int rest_o = t20492_o + 1;
		int rest_n = t20493_n - 1;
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
				int t20495_p;
				for (; (i < text_n) && (((((t20495_p = text_a[text_o + i]) == 32) || (t20495_p == 9)) || (t20495_p == 13)) || (t20495_p == 10)); i++) {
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
				int t20496_p;
				while (((i + 1) < text_n) && (((t20496_p = text_a[text_o + (i + 1)]) == 32) || (t20496_p == 9))) {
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
		int t20497_p;
		if ((!((((((t20497_p = this.current) == 32) || (t20497_p == 9)) || (t20497_p == 13)) || (t20497_p == 10)) || (t20497_p == 35))) && (!this._cursor.isAtEnd)) {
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
			int t20498_p;
			bool moreIndented = ((t20498_p = line_a[line_o]) == 32) || (t20498_p == 9);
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
			bool t20503_b = !allowTab;
			if (t20503_b) {
				int t20502_p = this._cursor.source;
				Uint16List t20499_a = this._cursor.source_a;
				int t20500_o = t20502_p ~/ 67108864;
				int t20501_n = t20502_p % 67108864;
				t20503_b = CharSpan.containsCharSpanChar(t20499_a, t20500_o + lineStart, this._cursor.position - lineStart, 9);
			}
			if (t20503_b) {
				this.fail("Tabs cannot be used for indentation.", 0);
				return false;
			}
			return true;
		}
		return false;
	}

	bool indentHoldsATab() {
		int t20507_p = this._cursor.source;
		Uint16List t20504_a = this._cursor.source_a;
		int t20505_o = t20507_p ~/ 67108864;
		int t20506_n = t20507_p % 67108864;
		Uint16List before_a = t20504_a;
		int before_o = t20505_o;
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
		int t20512_p = 0;
		bool t20513_b = position == 0;
		if (!t20513_b) {
			int t20511_p = this._cursor.source;
			Uint16List t20508_a = this._cursor.source_a;
			int t20509_o = t20511_p ~/ 67108864;
			int t20510_n = t20511_p % 67108864;
			t20513_b = ((((t20512_p = t20508_a[t20509_o + (position - 1)]) == 32) || (t20512_p == 9)) || (t20512_p == 13)) || (t20512_p == 10);
		}
		return t20513_b;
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
		int t20514_s = rest_a[rest_o];
		if (t20514_s == 34) {
			end = YamlReader.doubleQuotedLength(rest_a, rest_o + 1, rest_n - 1, false, List<bool>.filled(1, false));
		} else if (t20514_s == 39) {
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
		(int, int) t20515_t = this.position();
		int line = t20515_t.$1;
		int column = t20515_t.$2;
		return YamlSpan.ofIntIntInt(line, column + this._spans!.columnShift, length);
	}

	YamlSpan keySpan(int line, int column, int start) {
		YamlSpan t20520_c;
		if (this._spans == null) {
			t20520_c = YamlSpan();
		} else {
			(Uint16List, int, int) t20519_r = this.keyText(start);
			Uint16List t20516_a = t20519_r.$1;
			int t20517_o = t20519_r.$2;
			int t20518_n = t20519_r.$3;
			t20520_c = YamlSpan.ofIntIntInt(line, column + this._spans!.columnShift, t20518_n);
		}
		return t20520_c;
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
		int t20524_p = this._cursor.source;
		Uint16List t20521_a = this._cursor.source_a;
		int t20522_o = t20524_p ~/ 67108864;
		int t20523_n = t20524_p % 67108864;
		Uint16List text_a = t20521_a;
		int text_o = t20522_o + start;
		int text_n = this._cursor.position - start;
		if ((text_n > 0) && (text_a[text_o + (text_n - 1)] == 58)) {
			int t20525_o = text_o;
			int t20526_n = text_n - 1;
			text_a = text_a;
			text_o = t20525_o;
			text_n = t20526_n;
		}
		int t20527_p = CharSpan.trimEndCharSpanCharSpan(text_a, text_o, text_n, chars(" \t"), 0, 2);
		int t20528_o = t20527_p ~/ 67108864;
		int t20529_n = t20527_p % 67108864;
		return (text_a, t20528_o, t20529_n);
	}

	int restOfLine() {
		int t20533_p = this._cursor.remaining;
		Uint16List t20530_a = this._cursor.source_a;
		int t20531_o = t20533_p ~/ 67108864;
		int t20532_n = t20533_p % 67108864;
		int t20534_s = this.onLine(2147483647);
		int t20535_p = CharSpan.trimEndCharSpanCharSpan(t20530_a, t20531_o, t20534_s, chars(" \t"), 0, 2);
		int t20536_o = t20535_p ~/ 67108864;
		int t20537_n = t20535_p % 67108864;
		return t20537_n;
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

	MermaidValue recorded(MermaidValue collection, List<YamlSpan>? spans, YamlSpan start) {
		if (spans != null) {
			this._spans!.add(collection, spans!);
		}
		this._lastSpan = start;
		return collection;
	}

	void checkEntry() {
		(int, int) t20538_t = this.position();
		int line = t20538_t.$1;
		int column = t20538_t.$2;
		this._checkpoint.check(line, column);
	}

	void enter(int depth) {
		if (depth > this._maxDepth) {
			(int, int) t20539_t = this.position();
			int line = t20539_t.$1;
			int column = t20539_t.$2;
			throw MermaidResourceLimitException("MaxRecursionDepth", depth, this._maxDepth, line, column);
		}
	}

	MermaidValue? failUnexpected(String message) {
		return this.isDocumentMarker() ? this.fail("Document markers are not supported.", 3) : this.fail(message, this.restOfLine());
	}

	MermaidValue? fail(String message, int length) {
		(int, int) t20540_t = this.position();
		int line = t20540_t.$1;
		int column = t20540_t.$2;
		return this.failAt(line, column, message, length);
	}

	MermaidValue? failAt(int line, int column, String message, int length) {
		if (!this._failed) {
			this._failed = true;
			MermaidDiagnostic t20541_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, message, line, column);
			t20541_new.length = length;
			this._diagnostics.add(t20541_new);
		}
		int t20545_p = this._cursor.source;
		Uint16List t20542_a = this._cursor.source_a;
		int t20543_o = t20545_p ~/ 67108864;
		int t20544_n = t20545_p % 67108864;
		this._cursor.advance(t20544_n - this._cursor.position);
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
		int t20546_s = rest_a[rest_o];
		if ((((((t20546_s == 32) || (t20546_s == 9)) || (t20546_s == 13)) || (t20546_s == 10)) || (((((t20546_s == 44) || (t20546_s == 91)) || (t20546_s == 93)) || (t20546_s == 123)) || (t20546_s == 125))) || (((((((((((t20546_s == 35) || (t20546_s == 38)) || (t20546_s == 42)) || (t20546_s == 33)) || (t20546_s == 124)) || (t20546_s == 62)) || (t20546_s == 39)) || (t20546_s == 34)) || (t20546_s == 37)) || (t20546_s == 64)) || (t20546_s == 96))) {
			return false;
		} else if (((t20546_s == 45) || (t20546_s == 63)) || (t20546_s == 58)) {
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
			int t20547_p = 0;
			bool stop = (c == 58) ? (YamlReader.isSpaceOrEnd(next) || (flow && YamlReader.isFlowIndicator(next))) : ((c == 35) ? ((at > 0) && (((t20547_p = rest_a[rest_o + (at - 1)]) == 32) || (t20547_p == 9))) : true);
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
			int t20548_s = rest_a[rest_o + at];
			if (t20548_s == 34) {
				return at;
			} else if (t20548_s == 92) {
				escaped[0] = true;
				if ((at + 1) >= rest_n) {
					return -1;
				}
				int t20549_p;
				if ((((t20549_p = rest_a[rest_o + (at + 1)]) == 13) || (t20549_p == 10)) && (!multiline)) {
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
		int t20550_p = 0;
		if ((!(digits_n == 0)) && (((t20550_p = digits_a[digits_o]) == 45) || (t20550_p == 43))) {
			negative = digits_a[digits_o] == 45;
			int t20551_o = digits_o + 1;
			int t20552_n = digits_n - 1;
			digits_a = digits_a;
			digits_o = t20551_o;
			digits_n = t20552_n;
		}
		if (digits_n == 0) {
			return false;
		}
		int radix = 10;
		int t20553_p = 0;
		if (((digits_n > 1) && (digits_a[digits_o] == 48)) && ((((t20553_p = digits_a[digits_o + 1]) == 98) || (t20553_p == 111)) || (t20553_p == 120))) {
			int t20554_s;
			radix = ((t20554_s = digits_a[digits_o + 1]) == 98) ? 2 : ((t20554_s == 111) ? 8 : 16);
			int t20555_o = digits_o + 2;
			int t20556_n = digits_n - 2;
			digits_a = digits_a;
			digits_o = t20555_o;
			digits_n = t20556_n;
		} else if (digits_a[digits_o] == 95) {
			return false;
		}
		if ((digits_n == 0) || (digits_a[digits_o + (digits_n - 1)] == 95)) {
			return false;
		}
		bool hasDigits = false;
		Uint16List t20557_a = digits_a;
		int t20558_o = digits_o;
		int t20559_n = digits_n;
		for (int t20560_i = 0; t20560_i < t20559_n; t20560_i++) {
			int c = t20557_a[t20558_o + t20560_i];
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
			int t20561_p;
			if (((t20561_p = text_a[text_o]) == 45) || (t20561_p == 43)) {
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
		int t20562_p = 0;
		if ((i < text_n) && (((t20562_p = text_a[text_o + i]) == 101) || (t20562_p == 69))) {
			i++;
			int t20563_p = 0;
			if ((i < text_n) && (((t20563_p = text_a[text_o + i]) == 45) || (t20563_p == 43))) {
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
		Uint16List t20566_a;
		int t20567_o;
		int t20568_n;
		if (text_n <= 128) {
			Uint16List t20564_a = Uint16List(text_n);
			t20566_a = t20564_a;
			t20567_o = 0;
			t20568_n = t20564_a.length;
		} else {
			Uint16List t20565_a = Uint16List(text_n);
			t20566_a = t20565_a;
			t20567_o = 0;
			t20568_n = t20565_a.length;
		}
		Uint16List buffer_a = t20566_a;
		int buffer_o = t20567_o;
		int buffer_n = t20568_n;
		int length = 0;
		Uint16List t20569_a = text_a;
		int t20570_o = text_o;
		int t20571_n = text_n;
		for (int t20572_i = 0; t20572_i < t20571_n; t20572_i++) {
			int c = t20569_a[t20570_o + t20572_i];
			{
				if (c != 95) {
					buffer_a[buffer_o + (length++)] = c;
				}
			}
		}
		return parse(buffer_a, buffer_o, length);
	}
}
