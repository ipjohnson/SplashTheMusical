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
		BlockDbBlock t7127_new = BlockDbBlock();
		t7127_new.id = "root";
		t7127_new.type = "composite";
		t7127_new.children = <BlockDbBlock>[];
		t7127_new.columns = -1;
		this.root = t7127_new;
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
		List<BlockStatement?> t7129_a = statements_a;
		int t7130_o = statements_o;
		int t7131_n = statements_n;
		for (int t7132_i = 0; t7132_i < t7131_n; t7132_i++) {
			BlockStatement statement = t7129_a[t7130_o + t7132_i]!;
			{
				BlockNode? node = null;
				BlockEdge? edge = null;
				BlockComposite? composite = null;
				BlockClassAssignment? assignment = null;
				BlockStyle? style = null;
				BlockStatement t7133_s = statement;
				if ((node = t7133_s is BlockNode ? t7133_s as BlockNode : null) != null) {
					defined.add(CharMemory.ofString(node!.id));
				} else if (((edge = t7133_s is BlockEdge ? t7133_s as BlockEdge : null) != null) && (edge!.nodes.length > 0)) {
					if (edge!.nodes.length == 2) {
						defined.add(CharMemory.ofString(edge!.nodes[0].id));
					}
					defined.add(CharMemory.ofString(edge!.nodes[edge!.nodes.length - 1].id));
				} else if ((composite = t7133_s is BlockComposite ? t7133_s as BlockComposite : null) != null) {
					BlockNode? header = null;
					BlockStatement? t7134_p;
					if ((header = ((t7134_p = composite!.header) is BlockNode) ? (t7134_p as BlockNode?) : null) != null) {
						defined.add(CharMemory.ofString(header!.id));
					}
					BlockStyle? found = null;
					if ((found = BlockDb.findUndefinedStyleBlockStatementSpanPooledList(List<BlockStatement?>.of(composite!.statements, growable: false), 0, composite!.statements.length, defined)) != null) {
						return found!;
					}
				} else if ((assignment = t7133_s is BlockClassAssignment ? t7133_s as BlockClassAssignment : null) != null) {
					List<String> t7136_l = assignment!.ids;
					int t7137_n = t7136_l.length;
					for (int t7138_i = 0; t7138_i < t7137_n; t7138_i++) {
						String id = t7136_l[t7138_i];
						{
							int t7142_p = defined.asSpan();
							List<CharMemory?> t7139_a = defined._items ?? (const <CharMemory?>[]);
							int t7140_o = t7142_p ~/ 67108864;
							int t7141_n = t7142_p % 67108864;
							if (!BlockDb.isDefined(t7139_a, t7140_o, t7141_n, id)) {
								defined.add(BlockDb.trimmed(id).memoryOf(id));
							}
						}
					}
				} else if (((style = t7133_s is BlockStyle ? t7133_s as BlockStyle : null) != null) && (BlockDb.hasStyles(style!.styles) && (!BlockDb.isDefined(defined._items ?? (const <CharMemory?>[]), defined.asSpan() ~/ 67108864, defined.asSpan() % 67108864, style!.id)))) {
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
		List<CharMemory?> t7143_a = defined_a;
		int t7144_o = defined_o;
		int t7145_n = defined_n;
		for (int t7146_i = 0; t7146_i < t7145_n; t7146_i++) {
			CharMemory name = t7143_a[t7144_o + t7146_i]!;
			{
				int t7150_p = name.span;
				Uint16List t7147_a = name.Chars;
				int t7148_o = t7150_p ~/ 67108864;
				int t7149_n = t7150_p % 67108864;
				if (CharSpan.sequenceEqual(t7147_a, t7148_o, t7149_n, chars(id), 0, id.length)) {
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
		List<BlockStatement> t7151_l = statements;
		int t7152_n = t7151_l.length;
		for (int t7153_i = 0; t7153_i < t7152_n; t7153_i++) {
			BlockStatement statement = t7151_l[t7153_i];
			{
				BlockNode? node = null;
				BlockEdge? edge = null;
				BlockComposite? composite = null;
				BlockColumns? columns = null;
				BlockSpace? space = null;
				BlockClassDefinition? definition = null;
				BlockClassAssignment? assignment = null;
				BlockStyle? style = null;
				BlockStatement t7154_s = statement;
				if ((node = t7154_s is BlockNode ? t7154_s as BlockNode : null) != null) {
					items.add(BlockDb.node(node!, node!.width));
				} else if ((edge = t7154_s is BlockEdge ? t7154_s as BlockEdge : null) != null) {
					BlockDb.addEdge(edge!, items);
				} else if ((composite = t7154_s is BlockComposite ? t7154_s as BlockComposite : null) != null) {
					BlockDbBlock block;
					BlockNode? header = null;
					BlockStatement? t7155_p;
					if ((header = ((t7155_p = composite!.header) is BlockNode) ? (t7155_p as BlockNode?) : null) != null) {
						block = BlockDb.node(header!, header!.width);
					} else if (composite!.header is BlockEdge) {
						block = BlockDbBlock();
					} else {
						BlockDbBlock t7157_new = BlockDbBlock();
						t7157_new.id = this.generateId();
						t7157_new.label = "";
						block = t7157_new;
					}
					block.type = "composite";
					block.children = this.items(composite!.statements);
					items.add(block);
				} else if ((columns = t7154_s is BlockColumns ? t7154_s as BlockColumns : null) != null) {
					BlockDbBlock t7158_new = BlockDbBlock();
					t7158_new.type = "column-setting";
					t7158_new.columns = columns!.columns ?? (-1);
					items.add(t7158_new);
				} else if ((space = t7154_s is BlockSpace ? t7154_s as BlockSpace : null) != null) {
					BlockDbBlock t7159_new = BlockDbBlock();
					t7159_new.id = this.generateId();
					t7159_new.type = "space";
					t7159_new.label = "";
					t7159_new.width = space!.width;
					t7159_new.children = <BlockDbBlock>[];
					items.add(t7159_new);
				} else if ((definition = t7154_s is BlockClassDefinition ? t7154_s as BlockClassDefinition : null) != null) {
					BlockDbBlock t7160_new = BlockDbBlock();
					t7160_new.type = "classDef";
					t7160_new.id = definition!.name;
					t7160_new.css = StringJoin.joinCharIEnumerable(44, definition!.styles);
					items.add(t7160_new);
				} else if ((assignment = t7154_s is BlockClassAssignment ? t7154_s as BlockClassAssignment : null) != null) {
					BlockDbBlock t7161_new = BlockDbBlock();
					t7161_new.type = "applyClass";
					t7161_new.id = StringJoin.joinCharIEnumerable(44, assignment!.ids);
					t7161_new.styleClass = assignment!.className;
					items.add(t7161_new);
				} else if ((style = t7154_s is BlockStyle ? t7154_s as BlockStyle : null) != null) {
					BlockDbBlock t7162_new = BlockDbBlock();
					t7162_new.type = "applyStyles";
					t7162_new.id = style!.id;
					t7162_new.stylesStr = StringJoin.joinCharIEnumerable(44, style!.styles);
					items.add(t7162_new);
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
		BlockDbBlock t7163_new = BlockDbBlock();
		t7163_new.id = "${first.id ?? "undefined"}-${last.id}";
		t7163_new.start = first.id;
		t7163_new.end = last.id;
		t7163_new.label = link.label ?? "";
		t7163_new.type = "edge";
		t7163_new.thickness = (link.stroke == 1) ? "thick" : "normal";
		t7163_new.pattern = (link.stroke == 2) ? "dotted" : "solid";
		t7163_new.directions = last.directions;
		int t7164_s;
		t7163_new.arrowTypeEnd = ((t7164_s = link.end) == 3) ? "arrow_cross" : ((t7164_s == 2) ? "arrow_circle" : ((t7164_s == 1) ? "arrow_point" : ""));
		int t7165_s;
		t7163_new.arrowTypeStart = ((t7165_s = link.start) == 3) ? "arrow_cross" : ((t7165_s == 2) ? "arrow_circle" : ((t7165_s == 1) ? "arrow_point" : "arrow_open"));
		items.add(t7163_new);
		items.add(BlockDb.node(last, null));
	}

	static BlockDbBlock node(BlockNode node, int? width) {
		BlockDbBlock t7166_new = BlockDbBlock();
		t7166_new.id = node.id;
		t7166_new.label = node.label;
		t7166_new.type = BlockDb.typeName(node.shape);
		t7166_new.directions = node.directions;
		t7166_new.widthInColumns = width;
		return t7166_new;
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
		List<BlockDbBlock> t7167_l = blocks;
		int t7168_n = t7167_l.length;
		for (int t7169_i = 0; t7169_i < t7168_n; t7169_i++) {
			BlockDbBlock block = t7167_l[t7169_i];
			{
				String? t7170_s = block.type;
				if (t7170_s == "classDef") {
					this.addStyleClass(block.id!, block.css);
					continue;
				} else if (t7170_s == "applyClass") {
					this.setCssClass(block.id!, block.styleClass ?? "");
					continue;
				} else if (t7170_s == "applyStyles") {
					BlockDbBlock? styled = null;
					if ((!((block.stylesStr ?? "").isEmpty)) && ((styled = this.block(block.id)) != null)) {
						styled!.styles = <String>[...block.stylesStr!.split(String.fromCharCode(44)).cast<String>()];
					}
					continue;
				} else if (t7170_s == "column-setting") {
					parent.columns = block.columns ?? (-1);
					continue;
				} else if (t7170_s == "edge") {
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
		List<String?> t7172_a = styleAttributes!.split(String.fromCharCode(44));
		int t7173_o = 0;
		int t7174_n = t7172_a.length;
		for (int t7175_i = 0; t7175_i < t7174_n; t7175_i++) {
			String attribute = t7172_a[t7173_o + t7175_i]!;
			{
				int semicolon = attribute.indexOf(String.fromCharCode(59));
				Uint16List t7176_a = chars((semicolon < 0) ? attribute : StringRemove.removeStringIntInt(attribute, semicolon, 1));
				int t7180_p = StateLexer.trim(t7176_a, 0, t7176_a.length);
				Uint16List t7177_a = t7176_a;
				int t7178_o = t7180_p ~/ 67108864;
				int t7179_n = t7180_p % 67108864;
				String fixedAttribute = String.fromCharCodes(t7177_a, t7178_o, t7178_o + t7179_n);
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
		List<String?> t7181_a = itemIds.split(String.fromCharCode(44));
		int t7182_o = 0;
		int t7183_n = t7181_a.length;
		for (int t7184_i = 0; t7184_i < t7183_n; t7184_i++) {
			String id = t7181_a[t7182_o + t7184_i]!;
			{
				BlockDbBlock? found = this.block(id);
				if (found == null) {
					int t7188_p = StateLexer.trim(chars(id), 0, id.length);
					Uint16List t7185_a = chars(id);
					int t7186_o = t7188_p ~/ 67108864;
					int t7187_n = t7188_p % 67108864;
					String trimmed = String.fromCharCodes(t7185_a, t7186_o, t7186_o + t7187_n);
					BlockDbBlock t7189_new = BlockDbBlock();
					t7189_new.id = trimmed;
					t7189_new.type = "na";
					t7189_new.children = <BlockDbBlock>[];
					found = t7189_new;
					this._blocks[trimmed] = found!;
				}
				(found!.classes = found!.classes ?? (<String>[])).add(className);
			}
		}
	}
}
