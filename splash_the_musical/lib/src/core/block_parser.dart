// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BlockParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<BlockToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _expected = null;
	int _errorAt = 0;
	int _elements = 0;
	PooledStringTable _ids = PooledStringTable();
	PooledList<BlockStatement> _statements = PooledList<BlockStatement>();
	PooledList<BlockNode> _nodes = PooledList<BlockNode>();
	PooledList<BlockLink> _links = PooledList<BlockLink>();
	PooledList<String> _list = PooledList<String>();
	PooledChars _scratch = PooledChars();

	BlockParser.ofCharSpanBlockTokenSpanDiagramParseContext(Uint16List text_a, int text_o, int text_n, List<BlockToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context) {
		int t7296_o = text_o;
		int t7297_n = text_n;
		this.text_a = text_a;
		this._text_o = t7296_o;
		this._text_n = t7297_n;
		int t7298_o = tokens_o;
		int t7299_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t7298_o;
		this._tokens_n = t7299_n;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	BlockParser();

	BlockParser._copy(BlockParser other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this.tokens_a = other.tokens_a;
		this._tokens_o = other._tokens_o;
		this._tokens_n = other._tokens_n;
		this._guard = other._guard.copy();
		this._cursor = other._cursor.copy();
		this._at = other._at;
		this._expected = other._expected;
		this._errorAt = other._errorAt;
		this._elements = other._elements;
		this._ids = other._ids.copy();
		this._statements = other._statements.copy();
		this._nodes = other._nodes.copy();
		this._links = other._links.copy();
		this._list = other._list.copy();
		this._scratch = other._scratch.copy();
	}

	BlockParser copy() {
		return BlockParser._copy(this);
	}

	static BlockDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<BlockToken> tokens = PooledList<BlockToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t7304_p = text.asSpan();
			Uint16List t7301_a = text._items ?? emptyU16;
			int t7302_o = t7304_p ~/ 67108864;
			int t7303_n = t7304_p % 67108864;
			BlockLexer.lex(t7301_a, t7302_o, t7303_n, tokens);
			int t7308_p = text.asSpan();
			Uint16List t7305_a = text._items ?? emptyU16;
			int t7306_o = t7308_p ~/ 67108864;
			int t7307_n = t7308_p % 67108864;
			int t7312_p = tokens.asSpan();
			List<BlockToken?> t7309_a = tokens._items ?? (const <BlockToken?>[]);
			int t7310_o = t7312_p ~/ 67108864;
			int t7311_n = t7312_p % 67108864;
			BlockParser parser = BlockParser.ofCharSpanBlockTokenSpanDiagramParseContext(t7305_a, t7306_o, t7307_n, t7309_a, t7310_o, t7311_n, context);
			try {
				if (!parser.parseStart()) {
					parser.report(source_a, source_o, source_n, context);
					return null;
				}
				int statements_p = parser._statements.asSpan();
				List<BlockStatement?> statements_a = parser._statements._items ?? (const <BlockStatement?>[]);
				int statements_o = statements_p ~/ 67108864;
				int statements_n = statements_p % 67108864;
				if (BlockDb.findUndefinedStyleBlockStatementSpan(statements_a, statements_o, statements_n) != null) {
					(int, int) t7314_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
					int bodyLine = t7314_t.$1;
					context.addErrorStringIntInt("Cannot set properties of undefined (setting 'styles')", bodyLine, 1);
					return null;
				}
				BlockDocument document = BlockDocument();
				List<BlockStatement> t7315_l = document.statements;
				for (int t7316_i = 0; t7316_i < statements_n; t7316_i++) {
					t7315_l.add(statements_a[statements_o + t7316_i]!);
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
		this._ids.dispose();
		this._statements.dispose();
		this._nodes.dispose();
		this._links.dispose();
		this._list.dispose();
		this._scratch.dispose();
	}

	BlockToken get current {
		return this.tokens_a[this._tokens_o + math.min(this._at, this._tokens_n - 1)]!;
	}

	int get peek {
		return this.current.kind;
	}

	BlockToken take() {
		BlockToken token = this.current;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseStart() {
		if (this.peek != 4) {
			return this.fail("'BLOCK_DIAGRAM_KEY'");
		}
		this.take();
		if (!this.parseDocument(3, 0)) {
			return false;
		}
		this.take();
		return (this.peek == 0) || this.fail("'\$end'");
	}

	bool parseDocument(int end, int depth) {
		this._guard.depth(depth, this._cursor);
		int count = 0;
		while ((this.peek != end) || (count == 0)) {
			if (!this.parseStatement(depth)) {
				return false;
			}
			count++;
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
		return true;
	}

	bool parseStatement(int depth) {
		BlockToken token = this.current;
		int t7317_s = token.kind;
		if (t7317_s == 10) {
			List<BlockStatement?> statement = List<BlockStatement?>.filled(1, null);
			if (!this.parseNodeStatement(statement)) {
				return false;
			}
			this._statements.add(statement[0]!);
			return true;
		} else if (t7317_s == 6) {
			this.take();
			int t7321_p = token.text(this.text_a, this._text_o, this._text_n);
			Uint16List t7318_a = this.text_a;
			int t7319_o = t7321_p ~/ 67108864;
			int t7320_n = t7321_p % 67108864;
			this._statements.add(BlockColumns(BlockParser.number(t7318_a, t7319_o, t7320_n)));
			return true;
		} else if (t7317_s == 7) {
			this.take();
			this._statements.add(BlockColumns(null));
			return true;
		} else if (t7317_s == 8) {
			this.take();
			this.count(1);
			int t7326_c;
			if (token.length == 0) {
				t7326_c = 1;
			} else {
				int t7325_p = token.text(this.text_a, this._text_o, this._text_n);
				Uint16List t7322_a = this.text_a;
				int t7323_o = t7325_p ~/ 67108864;
				int t7324_n = t7325_p % 67108864;
				t7326_c = BlockParser.number(t7322_a, t7323_o, t7324_n);
			}
			this._statements.add(BlockSpace(t7326_c));
			return true;
		} else if ((t7317_s == 5) || (t7317_s == 4)) {
			return this.parseComposite(depth);
		} else if (t7317_s == 21) {
			return this.parseClassDefinition();
		} else if (t7317_s == 24) {
			return this.parseClassAssignment();
		} else if (t7317_s == 27) {
			return this.parseStyle();
		} else {
			return this.fail("'SPACE_BLOCK', 'BLOCK_DIAGRAM_KEY', 'id-block', 'COLUMNS', 'classDef', 'class', 'style', 'NODE_ID'");
		}
	}

	bool parseComposite(int depth) {
		List<BlockStatement?> header = List<BlockStatement?>.filled(1, null);
		header[0] = null;
		if (this.take().kind == 5) {
			if (this.peek != 10) {
				return this.fail("'NODE_ID'");
			}
			if (!this.parseNodeStatement(header)) {
				return false;
			}
		}
		this.count(1);
		int from = this._statements.count;
		if (!this.parseDocument(9, depth + 1)) {
			return false;
		}
		this.take();
		int t7330_p = this._statements.asSpan();
		List<BlockStatement?> t7327_a = this._statements._items ?? (const <BlockStatement?>[]);
		int t7328_o = t7330_p ~/ 67108864;
		int t7329_n = t7330_p % 67108864;
		List<BlockStatement?> children_a = t7327_a;
		int children_o = t7328_o + from;
		int children_n = t7329_n - from;
		List<BlockStatement> list = <BlockStatement>[];
		for (int t7331_i = 0; t7331_i < children_n; t7331_i++) {
			list.add(children_a[children_o + t7331_i]!);
		}
		this._statements.truncate(from);
		BlockComposite t7332_new = BlockComposite(list);
		t7332_new.header = header[0];
		this._statements.add(t7332_new);
		return true;
	}

	bool parseNodeStatement(List<BlockStatement?> statement) {
		statement[0] = null;
		List<BlockNode?> first = List<BlockNode?>.filled(1, null);
		if (!this.parseNode(first)) {
			return false;
		}
		if (this.peek == 20) {
			int t7336_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t7333_a = this.text_a;
			int t7334_o = t7336_p ~/ 67108864;
			int t7335_n = t7336_p % 67108864;
			first[0]!.width = BlockParser.number(t7333_a, t7334_o, t7335_n);
		}
		int t7337_p;
		if (!(((t7337_p = this.peek) == 17) || (t7337_p == 18))) {
			statement[0] = first[0]!;
			return true;
		}
		int nodesFrom = this._nodes.count;
		int linksFrom = this._links.count;
		this._nodes.add(first[0]!);
		int t7338_p;
		while (((t7338_p = this.peek) == 17) || (t7338_p == 18)) {
			List<BlockLink?> link = List<BlockLink?>.filled(1, null);
			if (!this.parseLink(link)) {
				return false;
			}
			if (this.peek != 10) {
				return this.fail("'NODE_ID'");
			}
			List<BlockNode?> node = List<BlockNode?>.filled(1, null);
			if (!this.parseNode(node)) {
				return false;
			}
			this._links.add(link[0]!);
			this._nodes.add(node[0]!);
			this.count(1);
		}
		List<BlockNode> nodes = <BlockNode>[];
		int t7342_p = this._nodes.asSpan();
		List<BlockNode?> t7339_a = this._nodes._items ?? (const <BlockNode?>[]);
		int t7340_o = t7342_p ~/ 67108864;
		int t7341_n = t7342_p % 67108864;
		int t7343_o = t7340_o + nodesFrom;
		int t7344_n = t7341_n - nodesFrom;
		for (int t7345_i = 0; t7345_i < t7344_n; t7345_i++) {
			nodes.add(t7339_a[t7343_o + t7345_i]!);
		}
		List<BlockLink> links = <BlockLink>[];
		int t7349_p = this._links.asSpan();
		List<BlockLink?> t7346_a = this._links._items ?? (const <BlockLink?>[]);
		int t7347_o = t7349_p ~/ 67108864;
		int t7348_n = t7349_p % 67108864;
		int t7350_o = t7347_o + linksFrom;
		int t7351_n = t7348_n - linksFrom;
		for (int t7352_i = 0; t7352_i < t7351_n; t7352_i++) {
			links.add(t7346_a[t7350_o + t7352_i]!);
		}
		this._nodes.truncate(nodesFrom);
		this._links.truncate(linksFrom);
		statement[0] = BlockEdge.ofListList(nodes, links);
		return true;
	}

	bool parseNode(List<BlockNode?> node) {
		node[0] = null;
		int t7356_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t7353_a = this.text_a;
		int t7354_o = t7356_p ~/ 67108864;
		int t7355_n = t7356_p % 67108864;
		String id = this.id(t7353_a, t7354_o, t7355_n);
		this.count(1);
		int t7357_s = this.peek;
		if (t7357_s == 11) {
			{
				int start_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List start_a = this.text_a;
				int start_o = start_p ~/ 67108864;
				int start_n = start_p % 67108864;
				if (this.peek != 16) {
					return this.fail("'STR'");
				}
				int t7361_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t7358_a = this.text_a;
				int t7359_o = t7361_p ~/ 67108864;
				int t7360_n = t7361_p % 67108864;
				String label = this.plain(t7358_a, t7359_o, t7360_n);
				if (this.peek != 12) {
					return this.fail("'NODE_DEND'");
				}
				BlockNode t7362_new = BlockNode(id);
				t7362_new.label = label;
				int t7366_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t7363_a = this.text_a;
				int t7364_o = t7366_p ~/ 67108864;
				int t7365_n = t7366_p % 67108864;
				t7362_new.shape = BlockParser.shapeOf(start_a, start_o, start_n, t7363_a, t7364_o, t7365_n);
				node[0] = t7362_new;
				return true;
			}
		} else if (t7357_s == 13) {
			{
				this.take();
				if (this.peek != 16) {
					return this.fail("'STR'");
				}
				int t7370_p = this.take().text(this.text_a, this._text_o, this._text_n);
				Uint16List t7367_a = this.text_a;
				int t7368_o = t7370_p ~/ 67108864;
				int t7369_n = t7370_p % 67108864;
				String label = this.plain(t7367_a, t7368_o, t7369_n);
				if (this.peek != 15) {
					return this.fail("'DIR'");
				}
				int from = this._list.count;
				while (this.peek == 15) {
					int t7374_p = this.take().text(this.text_a, this._text_o, this._text_n);
					Uint16List t7371_a = this.text_a;
					int t7372_o = t7374_p ~/ 67108864;
					int t7373_n = t7374_p % 67108864;
					this._list.add(this.direction(t7371_a, t7372_o, t7373_n));
				}
				if (this.peek != 14) {
					this._list.truncate(from);
					return this.fail("'DIR', 'BLOCK_ARROW_END'");
				}
				this.take();
				BlockNode t7375_new = BlockNode(id);
				t7375_new.label = label;
				t7375_new.shape = 15;
				t7375_new.directions = this.list(from);
				node[0] = t7375_new;
				return true;
			}
		} else {
			node[0] = BlockNode(id);
			return true;
		}
	}

	bool parseLink(List<BlockLink?> link) {
		link[0] = null;
		String? label = null;
		BlockToken token = this.take();
		if (token.kind == 18) {
			if (this.peek != 19) {
				return this.fail("'LINK_LABEL'");
			}
			this.take();
			if (this.peek != 16) {
				return this.fail("'STR'");
			}
			int t7379_p = this.take().text(this.text_a, this._text_o, this._text_n);
			Uint16List t7376_a = this.text_a;
			int t7377_o = t7379_p ~/ 67108864;
			int t7378_n = t7379_p % 67108864;
			label = this.plain(t7376_a, t7377_o, t7378_n);
			if (this.peek != 17) {
				return this.fail("'LINK'");
			}
			token = this.take();
		}
		int text_p = token.text(this.text_a, this._text_o, this._text_n);
		Uint16List text_a = this.text_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		int trimmed_p = StateLexer.trim(text_a, text_o, text_n);
		Uint16List trimmed_a = text_a;
		int trimmed_o = trimmed_p ~/ 67108864;
		int trimmed_n = trimmed_p % 67108864;
		BlockLink t7380_new = BlockLink();
		t7380_new.label = label;
		int t7381_s;
		t7380_new.start = ((t7381_s = trimmed_a[trimmed_o]) == 120) ? 3 : ((t7381_s == 111) ? 2 : ((t7381_s == 60) ? 1 : 0));
		int t7382_s;
		t7380_new.end = ((t7382_s = trimmed_a[trimmed_o + (trimmed_n - 1)]) == 120) ? 3 : ((t7382_s == 111) ? 2 : ((t7382_s == 62) ? 1 : 0));
		t7380_new.stroke = CharSpan.containsCharSpanCharSpan(text_a, text_o, text_n, chars("=="), 0, 2) ? 1 : (CharSpan.containsCharSpanCharSpan(text_a, text_o, text_n, chars(".-"), 0, 2) ? 2 : 0);
		link[0] = t7380_new;
		return true;
	}

	bool parseClassDefinition() {
		this.take();
		if (this.peek != 22) {
			return this.fail("'CLASSDEF_ID', 'DEFAULT'");
		}
		int t7386_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t7383_a = this.text_a;
		int t7384_o = t7386_p ~/ 67108864;
		int t7385_n = t7386_p % 67108864;
		int t7390_p = StateLexer.trim(t7383_a, t7384_o, t7385_n);
		Uint16List t7387_a = t7383_a;
		int t7388_o = t7390_p ~/ 67108864;
		int t7389_n = t7390_p % 67108864;
		String name = this.id(t7387_a, t7388_o, t7389_n);
		if (this.peek != 23) {
			return this.fail("'CLASSDEF_STYLEOPTS'");
		}
		int t7394_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t7391_a = this.text_a;
		int t7392_o = t7394_p ~/ 67108864;
		int t7393_n = t7394_p % 67108864;
		this._statements.add(BlockClassDefinition(name, this.styles(t7391_a, t7392_o, t7393_n)));
		return true;
	}

	bool parseClassAssignment() {
		this.take();
		if (this.peek != 25) {
			return this.fail("'CLASSENTITY_IDS'");
		}
		int ids_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List ids_a = this.text_a;
		int ids_o = ids_p ~/ 67108864;
		int ids_n = ids_p % 67108864;
		if (this.peek != 26) {
			return this.fail("'STYLECLASS'");
		}
		int from = this._list.count;
		Uint16List t7395_a = ids_a;
		int t7396_o = ids_o;
		int t7397_n = ids_n;
		int t7398_c = 44;
		int t7399_s = 0;
		int t7400_e = CharSpan.splitEnd(t7395_a, t7396_o, t7397_n, t7399_s, t7398_c);
		for (; t7399_s <= t7397_n; t7399_s = t7400_e + 1, t7400_e = CharSpan.splitEnd(t7395_a, t7396_o, t7397_n, t7399_s, t7398_c)) {
			{
				this._list.add(this.id(ids_a, ids_o + t7399_s, t7400_e - t7399_s));
			}
		}
		List<String> list = this.list(from);
		int t7404_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t7401_a = this.text_a;
		int t7402_o = t7404_p ~/ 67108864;
		int t7403_n = t7404_p % 67108864;
		int t7408_p = StateLexer.trim(t7401_a, t7402_o, t7403_n);
		Uint16List t7405_a = t7401_a;
		int t7406_o = t7408_p ~/ 67108864;
		int t7407_n = t7408_p % 67108864;
		this._statements.add(BlockClassAssignment(list, this.plain(t7405_a, t7406_o, t7407_n)));
		return true;
	}

	bool parseStyle() {
		this.take();
		if (this.peek != 28) {
			return this.fail("'STYLE_ENTITY_IDS'");
		}
		int t7412_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t7409_a = this.text_a;
		int t7410_o = t7412_p ~/ 67108864;
		int t7411_n = t7412_p % 67108864;
		String id = this.id(t7409_a, t7410_o, t7411_n);
		if (this.peek != 29) {
			return this.fail("'STYLE_DEFINITION_DATA'");
		}
		int t7416_p = this.take().text(this.text_a, this._text_o, this._text_n);
		Uint16List t7413_a = this.text_a;
		int t7414_o = t7416_p ~/ 67108864;
		int t7415_n = t7416_p % 67108864;
		this._statements.add(BlockStyle(id, this.styles(t7413_a, t7414_o, t7415_n)));
		return true;
	}

	List<String> styles(Uint16List text_a, int text_o, int text_n) {
		int trimmed_p = StateLexer.trim(text_a, text_o, text_n);
		Uint16List trimmed_a = text_a;
		int trimmed_o = trimmed_p ~/ 67108864;
		int trimmed_n = trimmed_p % 67108864;
		int from = this._list.count;
		Uint16List t7417_a = trimmed_a;
		int t7418_o = trimmed_o;
		int t7419_n = trimmed_n;
		int t7420_c = 44;
		int t7421_s = 0;
		int t7422_e = CharSpan.splitEnd(t7417_a, t7418_o, t7419_n, t7421_s, t7420_c);
		for (; t7421_s <= t7419_n; t7421_s = t7422_e + 1, t7422_e = CharSpan.splitEnd(t7417_a, t7418_o, t7419_n, t7421_s, t7420_c)) {
			{
				this._list.add(this.plain(trimmed_a, trimmed_o + t7421_s, t7422_e - t7421_s));
			}
		}
		return this.list(from);
	}

	static int shapeOf(Uint16List start_a, int start_o, int start_n, Uint16List end_a, int end_o, int end_n) {
		return (CharSpan.isText(start_a, start_o, start_n, "[") && CharSpan.isText(end_a, end_o, end_n, "]")) ? 1 : ((CharSpan.isText(start_a, start_o, start_n, "(") && CharSpan.isText(end_a, end_o, end_n, ")")) ? 2 : ((CharSpan.isText(start_a, start_o, start_n, "((") && CharSpan.isText(end_a, end_o, end_n, "))")) ? 3 : ((CharSpan.isText(start_a, start_o, start_n, ">") && CharSpan.isText(end_a, end_o, end_n, "]")) ? 4 : ((CharSpan.isText(start_a, start_o, start_n, "{") && CharSpan.isText(end_a, end_o, end_n, "}")) ? 5 : ((CharSpan.isText(start_a, start_o, start_n, "{{") && CharSpan.isText(end_a, end_o, end_n, "}}")) ? 6 : ((CharSpan.isText(start_a, start_o, start_n, "([") && CharSpan.isText(end_a, end_o, end_n, "])")) ? 7 : ((CharSpan.isText(start_a, start_o, start_n, "[[") && CharSpan.isText(end_a, end_o, end_n, "]]")) ? 8 : ((CharSpan.isText(start_a, start_o, start_n, "[(") && CharSpan.isText(end_a, end_o, end_n, ")]")) ? 9 : ((CharSpan.isText(start_a, start_o, start_n, "(((") && CharSpan.isText(end_a, end_o, end_n, ")))")) ? 10 : ((CharSpan.isText(start_a, start_o, start_n, "[/") && CharSpan.isText(end_a, end_o, end_n, "/]")) ? 11 : ((CharSpan.isText(start_a, start_o, start_n, "[\\") && CharSpan.isText(end_a, end_o, end_n, "\\]")) ? 12 : ((CharSpan.isText(start_a, start_o, start_n, "[/") && CharSpan.isText(end_a, end_o, end_n, "\\]")) ? 13 : ((CharSpan.isText(start_a, start_o, start_n, "[\\") && CharSpan.isText(end_a, end_o, end_n, "/]")) ? 14 : 0)))))))))))));
	}

	String direction(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.isText(text_a, text_o, text_n, "right") ? "right" : (CharSpan.isText(text_a, text_o, text_n, "left") ? "left" : (CharSpan.isText(text_a, text_o, text_n, "x") ? "x" : (CharSpan.isText(text_a, text_o, text_n, "y") ? "y" : (CharSpan.isText(text_a, text_o, text_n, "up") ? "up" : (CharSpan.isText(text_a, text_o, text_n, "down") ? "down" : (String.fromCharCodes(text_a, text_o, text_o + text_n)))))));
	}

	static int number(Uint16List digits_a, int digits_o, int digits_n) {
		Int32List value = Int32List(1);
		return IntParse.tryParseCharSpanIntOutInt(digits_a, digits_o, digits_n, 0, value) ? value[0] : 2147483647;
	}

	void count(int count) {
		this._elements += count;
		this._guard.elements(this._elements, this._cursor);
	}

	List<String> list(int from) {
		int t7426_p = this._list.asSpan();
		List<String?> t7423_a = this._list._items ?? (const <String?>[]);
		int t7424_o = t7426_p ~/ 67108864;
		int t7425_n = t7426_p % 67108864;
		List<String?> items_a = t7423_a;
		int items_o = t7424_o + from;
		int items_n = t7425_n - from;
		List<String> list = <String>[];
		for (int t7427_i = 0; t7427_i < items_n; t7427_i++) {
			list.add(items_a[items_o + t7427_i]!);
		}
		this._list.truncate(from);
		return list;
	}

	String id(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return this._ids.getItem(this._ids.getOrAddCharSpan(text_a, text_o, text_n));
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t7431_p = this._scratch.asSpan();
		Uint16List t7428_a = this._scratch._items ?? emptyU16;
		int t7429_o = t7431_p ~/ 67108864;
		int t7430_n = t7431_p % 67108864;
		return this._ids.getItem(this._ids.getOrAddCharSpan(t7428_a, t7429_o, t7430_n));
	}

	String plain(Uint16List text_a, int text_o, int text_n) {
		if (!FlowchartText.hasPlaceholder(text_a, text_o, text_n)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		this._scratch.truncate(0);
		FlowchartText.restore(text_a, text_o, text_n, this._scratch);
		int t7435_p = this._scratch.asSpan();
		Uint16List t7432_a = this._scratch._items ?? emptyU16;
		int t7433_o = t7435_p ~/ 67108864;
		int t7434_n = t7435_p % 67108864;
		return String.fromCharCodes(t7432_a, t7433_o, t7433_o + t7434_n);
	}

	bool fail(String? expected) {
		if (this._expected == null) {
			this._errorAt = this._at;
			this._expected = expected ?? "";
		}
		return false;
	}

	void report(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		BlockToken token = this.tokens_a[this._tokens_o + math.min(this._errorAt, this._tokens_n - 1)]!;
		int offset = math.min(token.start, this._text_n);
		(int, int) t7436_t = TextPosition.of(this.text_a, this._text_o, this._text_n, offset);
		int line = t7436_t.$1;
		int column = t7436_t.$2;
		(int, int) t7437_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
		int bodyLine = t7437_t.$1;
		String? t7438_p = null;
		String message = (token.kind == 1) ? "Lexical error on line ${line}. Unrecognized text.\n${this.excerpt(offset)}" : "Parse error on line ${line}:\n${this.excerpt(offset)}\nExpecting ${(((t7438_p = this._expected) != null) && (t7438_p!.length > 0)) ? this._expected! : "a statement"}, got '${EnumText.name(token.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29]), <String?>["End", "Error", "Unread", "Eof", "BlockDiagramKey", "IdBlock", "Columns", "ColumnsAuto", "SpaceBlock", "EndKeyword", "NodeId", "NodeDstart", "NodeDend", "BlockArrowStart", "BlockArrowEnd", "Dir", "Str", "Link", "StartLink", "LinkLabel", "Size", "ClassDef", "ClassDefId", "ClassDefStyleOpts", "Class", "ClassEntityIds", "StyleClass", "Style", "StyleEntityIds", "StyleDefinitionData"])}'";
		context.addErrorStringIntIntInt(message, (line + bodyLine) - 1, column, DiagramParseContext.tokenLength(this.text_a, this._text_o, this._text_n, offset, token.length));
	}

	String excerpt(int offset) {
		int lineStart = CharSpan.lastIndexOfCharSpanChar(this.text_a, this._text_o, offset, 10) + 1;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + offset, this._text_n - offset, 10);
		int t7440_s = (lineEnd < 0) ? this._text_n : (offset + lineEnd);
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + lineStart;
		int line_n = t7440_s - lineStart;
		return "${String.fromCharCodes(line_a, line_o, line_o + line_n)}\n${StringRepeat.repeat(45, offset - lineStart)}^";
	}
}
