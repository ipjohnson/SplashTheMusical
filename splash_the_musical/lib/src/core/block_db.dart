// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BlockDb {
	final Map<String, BlockDbBlock> _blocks = <String, BlockDbBlock>{};
	final Map<String, int> _edgeCount = <String, int>{};
	BlockDbBlock? _undefined = null;
	int _generated = 0;
	int _nextColorIndex = 0;
	late final BlockDbBlock root;
	final List<BlockDbBlock> edges = <BlockDbBlock>[];
	final Map<String, BlockDbClass> classes = <String, BlockDbClass>{};

	BlockDb() {
		BlockDbBlock t7179_new = BlockDbBlock();
		t7179_new.id = "root";
		t7179_new.type = "composite";
		t7179_new.children = <BlockDbBlock>[];
		t7179_new.columns = -1;
		this.root = t7179_new;
		this._blocks["root"] = this.root;
	}

	List<BlockDbBlock> get blocks {
		return this.root.children ?? (<BlockDbBlock>[]);
	}

	static BlockDb from(BlockDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		BlockDb db = BlockDb();
		List<BlockDbBlock> items = db.items(document.statements);
		db.root.children = items;
		db.populate(items, db.root);
		return db;
	}

	BlockDbBlock? block(String? id) {
		return (id == null) ? this._undefined : (this._blocks[id!]);
	}

	static BlockStyle? findUndefinedStyleBlockStatementSpan(List<BlockStatement?> statements_a, int statements_o, int statements_n) {
		PooledList<CharMemory> defined = PooledList<CharMemory>.ofInt(16);
		try {
			defined.add(CharMemory.ofString("root"));
			return BlockDb.findUndefinedStyleBlockStatementSpanPooledList(statements_a, statements_o, statements_n, defined);
		} finally {
			defined.dispose();
		}
	}

	static BlockStyle? findUndefinedStyleBlockStatementSpanPooledList(List<BlockStatement?> statements_a, int statements_o, int statements_n, PooledList<CharMemory> defined) {
		List<BlockStatement?> t7181_a = statements_a;
		int t7182_o = statements_o;
		int t7183_n = statements_n;
		for (int t7184_i = 0; t7184_i < t7183_n; t7184_i++) {
			BlockStatement statement = t7181_a[t7182_o + t7184_i]!;
			{
				BlockNode? node = null;
				BlockEdge? edge = null;
				BlockComposite? composite = null;
				BlockClassAssignment? assignment = null;
				BlockStyle? style = null;
				BlockStatement t7185_s = statement;
				if ((node = t7185_s is BlockNode ? t7185_s as BlockNode : null) != null) {
					defined.add(CharMemory.ofString(node!.id));
				} else if (((edge = t7185_s is BlockEdge ? t7185_s as BlockEdge : null) != null) && (edge!.nodes.length > 0)) {
					if (edge!.nodes.length == 2) {
						defined.add(CharMemory.ofString(edge!.nodes[0].id));
					}
					defined.add(CharMemory.ofString(edge!.nodes[edge!.nodes.length - 1].id));
				} else if ((composite = t7185_s is BlockComposite ? t7185_s as BlockComposite : null) != null) {
					BlockNode? header = null;
					BlockStatement? t7186_p;
					if ((header = ((t7186_p = composite!.header) is BlockNode) ? (t7186_p as BlockNode?) : null) != null) {
						defined.add(CharMemory.ofString(header!.id));
					}
					BlockStyle? found = null;
					if ((found = BlockDb.findUndefinedStyleBlockStatementSpanPooledList(List<BlockStatement?>.of(composite!.statements, growable: false), 0, composite!.statements.length, defined)) != null) {
						return found!;
					}
				} else if ((assignment = t7185_s is BlockClassAssignment ? t7185_s as BlockClassAssignment : null) != null) {
					List<String> t7188_l = assignment!.ids;
					int t7189_n = t7188_l.length;
					for (int t7190_i = 0; t7190_i < t7189_n; t7190_i++) {
						String id = t7188_l[t7190_i];
						{
							int t7194_p = defined.asSpan();
							List<CharMemory?> t7191_a = defined._items ?? (const <CharMemory?>[]);
							int t7192_o = t7194_p ~/ 67108864;
							int t7193_n = t7194_p % 67108864;
							if (!BlockDb.isDefined(t7191_a, t7192_o, t7193_n, id)) {
								defined.add(BlockDb.trimmed(id).memoryOf(id));
							}
						}
					}
				} else if (((style = t7185_s is BlockStyle ? t7185_s as BlockStyle : null) != null) && (BlockDb.hasStyles(style!.styles) && (!BlockDb.isDefined(defined._items ?? (const <CharMemory?>[]), defined.asSpan() ~/ 67108864, defined.asSpan() % 67108864, style!.id)))) {
					return style!;
				}
			}
		}
		return null;
	}

	static Range trimmed(String text) {
		int trimmed_p = StateLexer.trim(chars(text), 0, text.length);
		Uint16List trimmed_a = chars(text);
		int trimmed_o = trimmed_p ~/ 67108864;
		int trimmed_n = trimmed_p % 67108864;
		int start = (trimmed_n == 0) ? 0 : CharSpan.indexOf(chars(text), 0, text.length, trimmed_a, trimmed_o, trimmed_n);
		return Range.ofIndexIndex(Index.ofIntBool(start, false), Index.ofIntBool(start + trimmed_n, false));
	}

	static bool isDefined(List<CharMemory?> defined_a, int defined_o, int defined_n, String id) {
		List<CharMemory?> t7195_a = defined_a;
		int t7196_o = defined_o;
		int t7197_n = defined_n;
		for (int t7198_i = 0; t7198_i < t7197_n; t7198_i++) {
			CharMemory name = t7195_a[t7196_o + t7198_i]!;
			{
				int t7202_p = name.span;
				Uint16List t7199_a = name.Chars;
				int t7200_o = t7202_p ~/ 67108864;
				int t7201_n = t7202_p % 67108864;
				if (CharSpan.sequenceEqual(t7199_a, t7200_o, t7201_n, chars(id), 0, id.length)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool hasStyles(List<String> styles) {
		return (styles.length > 1) || ((styles.length == 1) && (styles[0].length > 0));
	}

	List<BlockDbBlock> items(List<BlockStatement> statements) {
		List<BlockDbBlock> items = <BlockDbBlock>[];
		List<BlockStatement> t7203_l = statements;
		int t7204_n = t7203_l.length;
		for (int t7205_i = 0; t7205_i < t7204_n; t7205_i++) {
			BlockStatement statement = t7203_l[t7205_i];
			{
				BlockNode? node = null;
				BlockEdge? edge = null;
				BlockComposite? composite = null;
				BlockColumns? columns = null;
				BlockSpace? space = null;
				BlockClassDefinition? definition = null;
				BlockClassAssignment? assignment = null;
				BlockStyle? style = null;
				BlockStatement t7206_s = statement;
				if ((node = t7206_s is BlockNode ? t7206_s as BlockNode : null) != null) {
					items.add(BlockDb.node(node!, node!.width));
				} else if ((edge = t7206_s is BlockEdge ? t7206_s as BlockEdge : null) != null) {
					BlockDb.addEdge(edge!, items);
				} else if ((composite = t7206_s is BlockComposite ? t7206_s as BlockComposite : null) != null) {
					BlockDbBlock block;
					BlockNode? header = null;
					BlockStatement? t7207_p;
					if ((header = ((t7207_p = composite!.header) is BlockNode) ? (t7207_p as BlockNode?) : null) != null) {
						block = BlockDb.node(header!, header!.width);
					} else if (composite!.header is BlockEdge) {
						block = BlockDbBlock();
					} else {
						BlockDbBlock t7209_new = BlockDbBlock();
						t7209_new.id = this.generateId();
						t7209_new.label = "";
						block = t7209_new;
					}
					block.type = "composite";
					block.children = this.items(composite!.statements);
					items.add(block);
				} else if ((columns = t7206_s is BlockColumns ? t7206_s as BlockColumns : null) != null) {
					BlockDbBlock t7210_new = BlockDbBlock();
					t7210_new.type = "column-setting";
					t7210_new.columns = columns!.columns ?? (-1);
					items.add(t7210_new);
				} else if ((space = t7206_s is BlockSpace ? t7206_s as BlockSpace : null) != null) {
					BlockDbBlock t7211_new = BlockDbBlock();
					t7211_new.id = this.generateId();
					t7211_new.type = "space";
					t7211_new.label = "";
					t7211_new.width = space!.width;
					t7211_new.children = <BlockDbBlock>[];
					items.add(t7211_new);
				} else if ((definition = t7206_s is BlockClassDefinition ? t7206_s as BlockClassDefinition : null) != null) {
					BlockDbBlock t7212_new = BlockDbBlock();
					t7212_new.type = "classDef";
					t7212_new.id = definition!.name;
					t7212_new.css = StringJoin.joinCharIEnumerable(44, definition!.styles);
					items.add(t7212_new);
				} else if ((assignment = t7206_s is BlockClassAssignment ? t7206_s as BlockClassAssignment : null) != null) {
					BlockDbBlock t7213_new = BlockDbBlock();
					t7213_new.type = "applyClass";
					t7213_new.id = StringJoin.joinCharIEnumerable(44, assignment!.ids);
					t7213_new.styleClass = assignment!.className;
					items.add(t7213_new);
				} else if ((style = t7206_s is BlockStyle ? t7206_s as BlockStyle : null) != null) {
					BlockDbBlock t7214_new = BlockDbBlock();
					t7214_new.type = "applyStyles";
					t7214_new.id = style!.id;
					t7214_new.stylesStr = StringJoin.joinCharIEnumerable(44, style!.styles);
					items.add(t7214_new);
				}
			}
		}
		return items;
	}

	static void addEdge(BlockEdge edge, List<BlockDbBlock> items) {
		if ((edge.nodes.length < 2) || (edge.links.length == 0)) {
			return;
		}
		BlockDbBlock first = (edge.nodes.length == 2) ? BlockDb.node(edge.nodes[0], null) : (BlockDbBlock());
		BlockNode last = edge.nodes[edge.nodes.length - 1];
		BlockLink link = edge.links[edge.links.length - 1];
		items.add(first);
		BlockDbBlock t7215_new = BlockDbBlock();
		t7215_new.id = "${first.id ?? "undefined"}-${last.id}";
		t7215_new.start = first.id;
		t7215_new.end = last.id;
		t7215_new.label = link.label ?? "";
		t7215_new.type = "edge";
		t7215_new.thickness = (link.stroke == 1) ? "thick" : "normal";
		t7215_new.pattern = (link.stroke == 2) ? "dotted" : "solid";
		t7215_new.directions = last.directions;
		int t7216_s;
		t7215_new.arrowTypeEnd = ((t7216_s = link.end) == 3) ? "arrow_cross" : ((t7216_s == 2) ? "arrow_circle" : ((t7216_s == 1) ? "arrow_point" : ""));
		int t7217_s;
		t7215_new.arrowTypeStart = ((t7217_s = link.start) == 3) ? "arrow_cross" : ((t7217_s == 2) ? "arrow_circle" : ((t7217_s == 1) ? "arrow_point" : "arrow_open"));
		items.add(t7215_new);
		items.add(BlockDb.node(last, null));
	}

	static BlockDbBlock node(BlockNode node, int? width) {
		BlockDbBlock t7218_new = BlockDbBlock();
		t7218_new.id = node.id;
		t7218_new.label = node.label;
		t7218_new.type = BlockDb.typeName(node.shape);
		t7218_new.directions = node.directions;
		t7218_new.widthInColumns = width;
		return t7218_new;
	}

	static String typeName(int shape) {
		return (shape == 1) ? "square" : ((shape == 2) ? "round" : ((shape == 3) ? "circle" : ((shape == 4) ? "rect_left_inv_arrow" : ((shape == 5) ? "diamond" : ((shape == 6) ? "hexagon" : ((shape == 7) ? "stadium" : ((shape == 8) ? "subroutine" : ((shape == 9) ? "cylinder" : ((shape == 10) ? "doublecircle" : ((shape == 11) ? "lean_right" : ((shape == 12) ? "lean_left" : ((shape == 13) ? "trapezoid" : ((shape == 14) ? "inv_trapezoid" : ((shape == 15) ? "block_arrow" : "na"))))))))))))));
	}

	String generateId() {
		this._generated++;
		return "id-stm${this._generated}-${this._generated}";
	}

	void set(String? id, BlockDbBlock block) {
		if (id == null) {
			this._undefined = block;
		} else {
			this._blocks[id!] = block;
		}
	}

	void populate(List<BlockDbBlock> blocks, BlockDbBlock parent) {
		List<BlockDbBlock> children = <BlockDbBlock>[];
		List<BlockDbBlock> t7219_l = blocks;
		int t7220_n = t7219_l.length;
		for (int t7221_i = 0; t7221_i < t7220_n; t7221_i++) {
			BlockDbBlock block = t7219_l[t7221_i];
			{
				String? t7222_s = block.type;
				if (t7222_s == "classDef") {
					this.addStyleClass(block.id!, block.css);
					continue;
				} else if (t7222_s == "applyClass") {
					this.setCssClass(block.id!, block.styleClass ?? "");
					continue;
				} else if (t7222_s == "applyStyles") {
					BlockDbBlock? styled = null;
					if ((!((block.stylesStr ?? "").isEmpty)) && ((styled = this.block(block.id)) != null)) {
						styled!.styles = <String>[...block.stylesStr!.split(String.fromCharCode(44)).cast<String>()];
					}
					continue;
				} else if (t7222_s == "column-setting") {
					parent.columns = block.columns ?? (-1);
					continue;
				} else if (t7222_s == "edge") {
					{
						int count = (dictionaryGetValueOrDefault<String, int>(this._edgeCount, block.id!, 0)) + 1;
						this._edgeCount[block.id!] = count;
						block.id = "${count}-${block.id ?? ""}";
						this.edges.add(block);
						continue;
					}
				}
				if ((block.label ?? "").isEmpty) {
					block.label = (block.type == "composite") ? "" : block.id;
				}
				BlockDbBlock? existing = this.block(block.id);
				if (existing == null) {
					if (block.type == "composite") {
						block.colorIndex = this._nextColorIndex++;
					}
					this.set(block.id, block);
				} else {
					if (block.type != "na") {
						existing!.type = block.type;
					}
					if (block.label != block.id) {
						existing!.label = block.label;
					}
				}
				if (block.children != null) {
					this.populate(block.children!, block);
				}
				if (block.type == "space") {
					int width = block.width ?? 1;
					for (int j = 0; j < width; j++) {
						BlockDbBlock copy = block.clone();
						copy.id = "${copy.id ?? ""}-${j}";
						this.set(copy.id!, copy);
						children.add(copy);
					}
				} else if (existing == null) {
					children.add(block);
				}
			}
		}
		parent.children = children;
	}

	void addStyleClass(String id, String? styleAttributes) {
		List<BlockDbClass?> found = List<BlockDbClass?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, BlockDbClass>(this.classes, id, found, null))) {
			found[0] = BlockDbClass(id, <String>[], <String>[]);
			this.classes[id] = found[0]!;
		}
		if (styleAttributes == null) {
			return;
		}
		List<String?> t7224_a = styleAttributes!.split(String.fromCharCode(44));
		int t7225_o = 0;
		int t7226_n = t7224_a.length;
		for (int t7227_i = 0; t7227_i < t7226_n; t7227_i++) {
			String attribute = t7224_a[t7225_o + t7227_i]!;
			{
				int semicolon = attribute.indexOf(String.fromCharCode(59));
				Uint16List t7228_a = chars((semicolon < 0) ? attribute : StringRemove.removeStringIntInt(attribute, semicolon, 1));
				int t7232_p = StateLexer.trim(t7228_a, 0, t7228_a.length);
				Uint16List t7229_a = t7228_a;
				int t7230_o = t7232_p ~/ 67108864;
				int t7231_n = t7232_p % 67108864;
				String fixedAttribute = String.fromCharCodes(t7229_a, t7230_o, t7230_o + t7231_n);
				if (attribute.contains("color")) {
					found[0]!.textStyles.add(BlockDb.replaceFirst(BlockDb.replaceFirst(fixedAttribute, "fill", "bgFill"), "color", "fill"));
				}
				found[0]!.styles.add(fixedAttribute);
			}
		}
	}

	static String replaceFirst(String text, String value, String replacement) {
		int at = text.indexOf(value);
		return (at < 0) ? text : "${text.substring(0, 0 + at)}${replacement}${text.substring(at + value.length)}";
	}

	void setCssClass(String itemIds, String className) {
		List<String?> t7233_a = itemIds.split(String.fromCharCode(44));
		int t7234_o = 0;
		int t7235_n = t7233_a.length;
		for (int t7236_i = 0; t7236_i < t7235_n; t7236_i++) {
			String id = t7233_a[t7234_o + t7236_i]!;
			{
				BlockDbBlock? found = this.block(id);
				if (found == null) {
					int t7240_p = StateLexer.trim(chars(id), 0, id.length);
					Uint16List t7237_a = chars(id);
					int t7238_o = t7240_p ~/ 67108864;
					int t7239_n = t7240_p % 67108864;
					String trimmed = String.fromCharCodes(t7237_a, t7238_o, t7238_o + t7239_n);
					BlockDbBlock t7241_new = BlockDbBlock();
					t7241_new.id = trimmed;
					t7241_new.type = "na";
					t7241_new.children = <BlockDbBlock>[];
					found = t7241_new;
					this._blocks[trimmed] = found!;
				}
				(found!.classes = found!.classes ?? (<String>[])).add(className);
			}
		}
	}
}
