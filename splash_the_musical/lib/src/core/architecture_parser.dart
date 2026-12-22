// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ArchitectureParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<ArchitectureToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late ArchitectureDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _error = null;
	int _errorAt = 0;
	PooledStringTable _ids = PooledStringTable();
	PooledList<ArchitectureGroup> _groups = PooledList<ArchitectureGroup>();
	PooledList<ArchitectureService> _services = PooledList<ArchitectureService>();
	PooledList<ArchitectureJunction> _junctions = PooledList<ArchitectureJunction>();
	PooledList<ArchitectureEdge> _edges = PooledList<ArchitectureEdge>();
	PooledList<ArchitectureAlignment> _alignments = PooledList<ArchitectureAlignment>();
	PooledList<String> _members = PooledList<String>();
	PooledChars _value = PooledChars();
	PooledChars _restored = PooledChars();

	ArchitectureParser.ofCharSpanArchitectureTokenSpanDiagramParseContextArchitectureDocument(Uint16List text_a, int text_o, int text_n, List<ArchitectureToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, ArchitectureDocument document) {
		int t6859_o = text_o;
		int t6860_n = text_n;
		this.text_a = text_a;
		this._text_o = t6859_o;
		this._text_n = t6860_n;
		int t6861_o = tokens_o;
		int t6862_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t6861_o;
		this._tokens_n = t6862_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
	}

	ArchitectureParser();

	ArchitectureParser._copy(ArchitectureParser other) {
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
		this._ids = other._ids.copy();
		this._groups = other._groups.copy();
		this._services = other._services.copy();
		this._junctions = other._junctions.copy();
		this._edges = other._edges.copy();
		this._alignments = other._alignments.copy();
		this._members = other._members.copy();
		this._value = other._value.copy();
		this._restored = other._restored.copy();
	}

	ArchitectureParser copy() {
		return ArchitectureParser._copy(this);
	}

	static ArchitectureDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<ArchitectureToken> tokens = PooledList<ArchitectureToken>.ofInt(64);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t6867_p = text.asSpan();
			Uint16List t6864_a = text._items ?? emptyU16;
			int t6865_o = t6867_p ~/ 67108864;
			int t6866_n = t6867_p % 67108864;
			String? lexerError = ArchitectureLexer.lex(t6864_a, t6865_o, t6866_n, 0, tokens);
			ArchitectureDocument document = ArchitectureDocument();
			int t6871_p = text.asSpan();
			Uint16List t6868_a = text._items ?? emptyU16;
			int t6869_o = t6871_p ~/ 67108864;
			int t6870_n = t6871_p % 67108864;
			int t6875_p = tokens.asSpan();
			List<ArchitectureToken?> t6872_a = tokens._items ?? (const <ArchitectureToken?>[]);
			int t6873_o = t6875_p ~/ 67108864;
			int t6874_n = t6875_p % 67108864;
			ArchitectureParser parser = ArchitectureParser.ofCharSpanArchitectureTokenSpanDiagramParseContextArchitectureDocument(t6868_a, t6869_o, t6870_n, t6872_a, t6873_o, t6874_n, context, document);
			try {
				bool parsed = parser.parseArchitecture();
				if ((lexerError != null) || (!parsed)) {
					parser.report(source_a, source_o, source_n, context, lexerError);
					return null;
				}
				String? dbError = null;
				if ((dbError = parser.dbError()) != null) {
					(int, int) t6878_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
					int line = t6878_t.$1;
					context.addErrorStringIntInt(dbError!, line, 1);
					return null;
				}
				List<ArchitectureGroup> t6879_l = document.groups;
				int t6883_p = parser._groups.asSpan();
				List<ArchitectureGroup?> t6880_a = parser._groups._items ?? (const <ArchitectureGroup?>[]);
				int t6881_o = t6883_p ~/ 67108864;
				int t6882_n = t6883_p % 67108864;
				for (int t6884_i = 0; t6884_i < t6882_n; t6884_i++) {
					t6879_l.add(t6880_a[t6881_o + t6884_i]!);
				}
				List<ArchitectureService> t6885_l = document.services;
				int t6889_p = parser._services.asSpan();
				List<ArchitectureService?> t6886_a = parser._services._items ?? (const <ArchitectureService?>[]);
				int t6887_o = t6889_p ~/ 67108864;
				int t6888_n = t6889_p % 67108864;
				for (int t6890_i = 0; t6890_i < t6888_n; t6890_i++) {
					t6885_l.add(t6886_a[t6887_o + t6890_i]!);
				}
				List<ArchitectureJunction> t6891_l = document.junctions;
				int t6895_p = parser._junctions.asSpan();
				List<ArchitectureJunction?> t6892_a = parser._junctions._items ?? (const <ArchitectureJunction?>[]);
				int t6893_o = t6895_p ~/ 67108864;
				int t6894_n = t6895_p % 67108864;
				for (int t6896_i = 0; t6896_i < t6894_n; t6896_i++) {
					t6891_l.add(t6892_a[t6893_o + t6896_i]!);
				}
				List<ArchitectureEdge> t6897_l = document.edges;
				int t6901_p = parser._edges.asSpan();
				List<ArchitectureEdge?> t6898_a = parser._edges._items ?? (const <ArchitectureEdge?>[]);
				int t6899_o = t6901_p ~/ 67108864;
				int t6900_n = t6901_p % 67108864;
				for (int t6902_i = 0; t6902_i < t6900_n; t6902_i++) {
					t6897_l.add(t6898_a[t6899_o + t6902_i]!);
				}
				List<ArchitectureAlignment> t6903_l = document.alignments;
				int t6907_p = parser._alignments.asSpan();
				List<ArchitectureAlignment?> t6904_a = parser._alignments._items ?? (const <ArchitectureAlignment?>[]);
				int t6905_o = t6907_p ~/ 67108864;
				int t6906_n = t6907_p % 67108864;
				for (int t6908_i = 0; t6908_i < t6906_n; t6908_i++) {
					t6903_l.add(t6904_a[t6905_o + t6908_i]!);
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
		this._groups.dispose();
		this._services.dispose();
		this._junctions.dispose();
		this._edges.dispose();
		this._alignments.dispose();
		this._members.dispose();
		this._value.dispose();
		this._restored.dispose();
	}

	ArchitectureToken get current {
		return this.tokens_a[this._tokens_o + this._at]!;
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	ArchitectureToken take() {
		ArchitectureToken token = this.tokens_a[this._tokens_o + this._at]!;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseArchitecture() {
		this.skipNewLines();
		if (this.peek != 0) {
			return this.fail("Expecting token of type 'architecture-beta' but found");
		}
		this.take();
		while (true) {
			int t6909_s;
			bool parsed = ((t6909_s = this.peek) == 19) ? this.skip() : ((((t6909_s == 14) || (t6909_s == 15)) || (t6909_s == 16)) ? this.parseTitleOrAccessibility() : ((t6909_s == 4) ? this.parseGroup() : ((t6909_s == 2) ? this.parseService() : ((t6909_s == 1) ? this.parseJunction() : ((t6909_s == 18) ? this.parseEdge() : ((t6909_s == 5) ? this.parseAlignment() : ((t6909_s == 22) ? true : this.fail("Expecting token of type 'EOF' but found"))))))));
			if ((!parsed) || (this.peek == 22)) {
				return parsed;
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
		ArchitectureToken token = this.take();
		Uint16List text_a = this.text_a;
		int text_o = this._text_o + token.start;
		int text_n = token.length;
		this._value.truncate(0);
		int t6910_s = token.kind;
		if (t6910_s == 14) {
			CommonTerminals.accDescrValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityDescription = this.store();
		} else if (t6910_s == 15) {
			CommonTerminals.accTitleValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityTitle = this.store();
		} else {
			CommonTerminals.titleValue(text_a, text_o, text_n, this._value);
			this._document.diagramTitle = this.store();
		}
		return this.parseEndOfLine();
	}

	bool parseGroup() {
		this.take();
		List<String?> id = List<String?>.filled(1, null);
		if (!this.takeId(id)) {
			return false;
		}
		ArchitectureGroup group = ArchitectureGroup(id[0]!);
		if (this.peek == 20) {
			group.icon = this.iconValue(this.take());
		}
		if (this.peek == 21) {
			group.title = this.titleValue(this.take());
		}
		List<String?> parent = List<String?>.filled(1, null);
		if ((!this.parseParent(parent)) || (!this.parseEndOfLine())) {
			return false;
		}
		group.parent = parent[0];
		this._groups.add(group);
		this._guard.elements((this._groups.count + this._services.count) + this._junctions.count, this._cursor);
		return true;
	}

	bool parseService() {
		this.take();
		List<String?> id = List<String?>.filled(1, null);
		if (!this.takeId(id)) {
			return false;
		}
		ArchitectureService service = ArchitectureService(id[0]!);
		if (this.peek == 17) {
			ArchitectureToken token = this.take();
			this._value.truncate(0);
			CommonTerminals.stringValue(this.text_a, this._text_o + token.start, token.length, this._value);
			service.iconText = this.store();
		} else if (this.peek == 20) {
			service.icon = this.iconValue(this.take());
		}
		if (this.peek == 21) {
			service.title = this.titleValue(this.take());
		}
		List<String?> parent = List<String?>.filled(1, null);
		if ((!this.parseParent(parent)) || (!this.parseEndOfLine())) {
			return false;
		}
		service.parent = parent[0];
		this._services.add(service);
		this._guard.elements((this._groups.count + this._services.count) + this._junctions.count, this._cursor);
		return true;
	}

	bool parseJunction() {
		this.take();
		List<String?> id = List<String?>.filled(1, null);
		List<String?> parent = List<String?>.filled(1, null);
		if (((!this.takeId(id)) || (!this.parseParent(parent))) || (!this.parseEndOfLine())) {
			return false;
		}
		ArchitectureJunction t6911_new = ArchitectureJunction(id[0]!);
		t6911_new.parent = parent[0];
		this._junctions.add(t6911_new);
		this._guard.elements((this._groups.count + this._services.count) + this._junctions.count, this._cursor);
		return true;
	}

	bool parseEdge() {
		List<String?> lhsId = List<String?>.filled(1, null);
		this.takeId(lhsId);
		bool lhsGroup = this.takeIf(12);
		Int32List lhsDir = Int32List(1);
		if ((!this.expect(9, "':'")) || (!this.takeDirection(lhsDir))) {
			return false;
		}
		bool lhsInto = this.takeIf(13);
		String? title = null;
		if (this.peek == 10) {
			this.take();
			if (this.peek != 21) {
				return this.fail("Expecting token of type 'ARCH_TITLE' but found");
			}
			title = this.titleValue(this.take());
			if (!this.expect(10, "'-'")) {
				return false;
			}
		} else if (!this.expect(7, "'--'")) {
			return false;
		}
		bool rhsInto = this.takeIf(13);
		Int32List rhsDir = Int32List(1);
		List<String?> rhsId = List<String?>.filled(1, null);
		if (((!this.takeDirection(rhsDir)) || (!this.expect(9, "':'"))) || (!this.takeId(rhsId))) {
			return false;
		}
		bool rhsGroup = this.takeIf(12);
		if (!this.parseEndOfLine()) {
			return false;
		}
		ArchitectureEdge t6912_new = ArchitectureEdge(lhsId[0]!, lhsDir[0], rhsId[0]!, rhsDir[0]);
		t6912_new.lhsInto = lhsInto;
		t6912_new.lhsGroup = lhsGroup;
		t6912_new.rhsInto = rhsInto;
		t6912_new.rhsGroup = rhsGroup;
		t6912_new.title = title;
		this._edges.add(t6912_new);
		this._guard.elements(this._edges.count, this._cursor);
		return true;
	}

	bool parseAlignment() {
		this.take();
		int direction;
		if (this.peek == 6) {
			direction = 0;
		} else if (this.peek == 3) {
			direction = 1;
		} else {
			return this.fail("Expecting: one of these possible Token sequences: 'row' or 'column' but found");
		}
		this.take();
		this._members.truncate(0);
		while (this.peek == 18) {
			List<String?> member = List<String?>.filled(1, null);
			this.takeId(member);
			this._members.add(member[0]!);
		}
		if (this._members.count < 2) {
			return this.fail("Expecting token of type 'ID' but found");
		}
		if (!this.parseEndOfLine()) {
			return false;
		}
		ArchitectureAlignment alignment = ArchitectureAlignment(direction);
		List<String> t6913_l = alignment.members;
		int t6917_p = this._members.asSpan();
		List<String?> t6914_a = this._members._items ?? (const <String?>[]);
		int t6915_o = t6917_p ~/ 67108864;
		int t6916_n = t6917_p % 67108864;
		for (int t6918_i = 0; t6918_i < t6916_n; t6918_i++) {
			t6913_l.add(t6914_a[t6915_o + t6918_i]!);
		}
		this._alignments.add(alignment);
		this._guard.elements(this._alignments.count, this._cursor);
		return true;
	}

	bool parseParent(List<String?> parent) {
		parent[0] = null;
		if (!this.takeIf(8)) {
			return true;
		}
		List<String?> id = List<String?>.filled(1, null);
		if (!this.takeId(id)) {
			return false;
		}
		parent[0] = id[0]!;
		return true;
	}

	bool takeId(List<String?> id) {
		if (this.peek != 18) {
			id[0] = "";
			return this.fail("Expecting token of type 'ID' but found");
		}
		ArchitectureToken token = this.take();
		id[0] = this._ids.getItem(this._ids.getOrAddCharSpan(this.text_a, this._text_o + token.start, token.length));
		return true;
	}

	bool takeDirection(Int32List direction) {
		direction[0] = 0;
		if (this.peek != 11) {
			return this.fail("Expecting token of type 'ARROW_DIRECTION' but found");
		}
		int letter = this.text_a[this._text_o + this.take().start];
		direction[0] = (letter == 76) ? 0 : ((letter == 82) ? 1 : ((letter == 84) ? 2 : 3));
		return true;
	}

	bool takeIf(int kind) {
		if (this.peek != kind) {
			return false;
		}
		this.take();
		return true;
	}

	bool expect(int kind, String name) {
		return this.takeIf(kind) || this.fail("Expecting token of type ${name} but found");
	}

	bool parseEndOfLine() {
		if (this.peek == 22) {
			return true;
		}
		if (this.peek != 19) {
			return this.fail("Expecting token of type 'NEWLINE' but found");
		}
		this.skipNewLines();
		return true;
	}

	void skipNewLines() {
		while (this.peek == 19) {
			this.take();
		}
	}

	String iconValue(ArchitectureToken token) {
		return this._ids.getItem(this._ids.getOrAddCharSpan(this.text_a, this._text_o + (token.start + 1), token.length - 2));
	}

	String titleValue(ArchitectureToken token) {
		this._value.truncate(0);
		ArchitectureParser.readTitle(this.text_a, this._text_o + token.start, token.length, this._value);
		return this.store();
	}

	static void readTitle(Uint16List token_a, int token_o, int token_n, PooledChars output) {
		int title_p = ArchitectureParser.trim(token_a, token_o + 1, (token_n - 1) - 1);
		Uint16List title_a = token_a;
		int title_o = title_p ~/ 67108864;
		int title_n = title_p % 67108864;
		int t6919_p = 0;
		if (((title_n == 0) || (!(((t6919_p = title_a[title_o]) == 34) || (t6919_p == 39)))) || (title_a[title_o + (title_n - 1)] != title_a[title_o])) {
			output.addRange(title_a, title_o, title_n);
			return;
		}
		int start = output.count;
		Uint16List inner_a = (title_n > 1) ? title_a : (Uint16List.fromList([]));
		int inner_o = (title_n > 1) ? (title_o + 1) : 0;
		int inner_n = (title_n > 1) ? ((title_n - 1) - 1) : 0;
		for (int i = 0; i < inner_n; i++) {
			int t6920_p = 0;
			if (((inner_a[inner_o + i] == 92) && ((i + 1) < inner_n)) && (((t6920_p = inner_a[inner_o + (i + 1)]) == 34) || (t6920_p == 39))) {
				i++;
			}
			output.add(inner_a[inner_o + i]);
		}
		int t6924_p = output.asSpan();
		Uint16List t6921_a = output._items ?? emptyU16;
		int t6922_o = t6924_p ~/ 67108864;
		int t6923_n = t6924_p % 67108864;
		Uint16List unescaped_a = t6921_a;
		int unescaped_o = t6922_o + start;
		int unescaped_n = t6923_n - start;
		int trimmed_p = ArchitectureParser.trim(unescaped_a, unescaped_o, unescaped_n);
		Uint16List trimmed_a = unescaped_a;
		int trimmed_o = trimmed_p ~/ 67108864;
		int trimmed_n = trimmed_p % 67108864;
		if (trimmed_n != unescaped_n) {
			unescaped_a.setRange(unescaped_o, unescaped_o + trimmed_n, trimmed_a, trimmed_o);
			output.truncate(start + trimmed_n);
		}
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

	String? dbError() {
		int count = this._ids.count;
		PooledBytes registered = PooledBytes.ofInt(count);
		PooledInts parents = PooledInts.ofInt(count);
		PooledList<bool> seen = PooledList<bool>.ofInt(count);
		try {
			for (int i = 0; i < count; i++) {
				registered.add(0);
				parents.add(-1);
				seen.add(false);
			}
			int t6929_p = this._groups.asSpan();
			List<ArchitectureGroup?> t6926_a = this._groups._items ?? (const <ArchitectureGroup?>[]);
			int t6927_o = t6929_p ~/ 67108864;
			int t6928_n = t6929_p % 67108864;
			List<ArchitectureGroup?> t6930_a = t6926_a;
			int t6931_o = t6927_o;
			int t6932_n = t6928_n;
			for (int t6933_i = 0; t6933_i < t6932_n; t6933_i++) {
				ArchitectureGroup group = t6930_a[t6931_o + t6933_i]!;
				{
					String? error = null;
					int t6937_p = registered.asSpan();
					Int32List t6934_a = registered._items ?? emptyI32;
					int t6935_o = t6937_p ~/ 67108864;
					int t6936_n = t6937_p % 67108864;
					int t6941_p = parents.asSpan();
					Int32List t6938_a = parents._items ?? emptyI32;
					int t6939_o = t6941_p ~/ 67108864;
					int t6940_n = t6941_p % 67108864;
					if ((error = this.addError("group", group.id, group.parent, 1, t6934_a, t6935_o, t6936_n, t6938_a, t6939_o, t6940_n)) != null) {
						return error!;
					}
				}
			}
			int t6946_p = this._services.asSpan();
			List<ArchitectureService?> t6943_a = this._services._items ?? (const <ArchitectureService?>[]);
			int t6944_o = t6946_p ~/ 67108864;
			int t6945_n = t6946_p % 67108864;
			List<ArchitectureService?> t6947_a = t6943_a;
			int t6948_o = t6944_o;
			int t6949_n = t6945_n;
			for (int t6950_i = 0; t6950_i < t6949_n; t6950_i++) {
				ArchitectureService service = t6947_a[t6948_o + t6950_i]!;
				{
					String? error = null;
					int t6954_p = registered.asSpan();
					Int32List t6951_a = registered._items ?? emptyI32;
					int t6952_o = t6954_p ~/ 67108864;
					int t6953_n = t6954_p % 67108864;
					int t6958_p = parents.asSpan();
					Int32List t6955_a = parents._items ?? emptyI32;
					int t6956_o = t6958_p ~/ 67108864;
					int t6957_n = t6958_p % 67108864;
					if ((error = this.addError("service", service.id, service.parent, 2, t6951_a, t6952_o, t6953_n, t6955_a, t6956_o, t6957_n)) != null) {
						return error!;
					}
				}
			}
			int t6963_p = this._junctions.asSpan();
			List<ArchitectureJunction?> t6960_a = this._junctions._items ?? (const <ArchitectureJunction?>[]);
			int t6961_o = t6963_p ~/ 67108864;
			int t6962_n = t6963_p % 67108864;
			List<ArchitectureJunction?> t6964_a = t6960_a;
			int t6965_o = t6961_o;
			int t6966_n = t6962_n;
			for (int t6967_i = 0; t6967_i < t6966_n; t6967_i++) {
				ArchitectureJunction junction = t6964_a[t6965_o + t6967_i]!;
				{
					String? error = null;
					int t6971_p = registered.asSpan();
					Int32List t6968_a = registered._items ?? emptyI32;
					int t6969_o = t6971_p ~/ 67108864;
					int t6970_n = t6971_p % 67108864;
					int t6975_p = parents.asSpan();
					Int32List t6972_a = parents._items ?? emptyI32;
					int t6973_o = t6975_p ~/ 67108864;
					int t6974_n = t6975_p % 67108864;
					if ((error = this.addError("junction", junction.id, junction.parent, 2, t6968_a, t6969_o, t6970_n, t6972_a, t6973_o, t6974_n)) != null) {
						return error!;
					}
				}
			}
			int t6980_p = this._edges.asSpan();
			List<ArchitectureEdge?> t6977_a = this._edges._items ?? (const <ArchitectureEdge?>[]);
			int t6978_o = t6980_p ~/ 67108864;
			int t6979_n = t6980_p % 67108864;
			List<ArchitectureEdge?> t6981_a = t6977_a;
			int t6982_o = t6978_o;
			int t6983_n = t6979_n;
			for (int t6984_i = 0; t6984_i < t6983_n; t6984_i++) {
				ArchitectureEdge edge = t6981_a[t6982_o + t6984_i]!;
				{
					String? error = null;
					int t6988_p = registered.asSpan();
					Int32List t6985_a = registered._items ?? emptyI32;
					int t6986_o = t6988_p ~/ 67108864;
					int t6987_n = t6988_p % 67108864;
					int t6992_p = parents.asSpan();
					Int32List t6989_a = parents._items ?? emptyI32;
					int t6990_o = t6992_p ~/ 67108864;
					int t6991_n = t6992_p % 67108864;
					if ((error = this.edgeError(edge, t6985_a, t6986_o, t6987_n, t6989_a, t6990_o, t6991_n)) != null) {
						return error!;
					}
				}
			}
			int t6997_p = this._alignments.asSpan();
			List<ArchitectureAlignment?> t6994_a = this._alignments._items ?? (const <ArchitectureAlignment?>[]);
			int t6995_o = t6997_p ~/ 67108864;
			int t6996_n = t6997_p % 67108864;
			List<ArchitectureAlignment?> t6998_a = t6994_a;
			int t6999_o = t6995_o;
			int t7000_n = t6996_n;
			for (int t7001_i = 0; t7001_i < t7000_n; t7001_i++) {
				ArchitectureAlignment alignment = t6998_a[t6999_o + t7001_i]!;
				{
					String direction = (alignment.direction == 0) ? "row" : "column";
					for (int flag = 0; flag < seen.count; flag++) {
						seen.setItem(flag, false);
					}
					List<String> t7002_l = alignment.members;
					int t7003_n = t7002_l.length;
					for (int t7004_i = 0; t7004_i < t7003_n; t7004_i++) {
						String member = t7002_l[t7004_i];
						{
							int index = this.indexOf(member);
							if (registered.getItem(index) != 2) {
								return "align ${direction} references [${member}], which is not a service or junction";
							}
							if (seen.getItem(index)) {
								return "align ${direction} lists [${member}] more than once";
							}
							seen.setItem(index, true);
						}
					}
				}
			}
			return null;
		} finally {
			registered.dispose();
			parents.dispose();
			seen.dispose();
		}
	}

	int indexOf(String id) {
		Int32List index = Int32List(1);
		this._ids.tryGetIndex(chars(id), 0, id.length, index);
		return index[0];
	}

	String? addError(String kind, String id, String? parent, int registeredAs, Int32List registered_a, int registered_o, int registered_n, Int32List parents_a, int parents_o, int parents_n) {
		int index = this.indexOf(id);
		if (registered_a[registered_o + index] != 0) {
			return "The ${kind} id [${id}] is already in use by another ${(registered_a[registered_o + index] == 1) ? "group" : "node"}";
		}
		if (parent != null) {
			if (id == parent!) {
				return "The ${kind} [${id}] cannot be placed within itself";
			}
			int parentIndex = this.indexOf(parent!);
			if (registered_a[registered_o + parentIndex] == 0) {
				return "The ${kind} [${id}]'s parent does not exist. Please make sure the parent is created before this ${kind}";
			}
			if (registered_a[registered_o + parentIndex] == 2) {
				return "The ${kind} [${id}]'s parent is not a group";
			}
			parents_a[parents_o + index] = parentIndex;
		}
		registered_a[registered_o + index] = registeredAs;
		return null;
	}

	String? edgeError(ArchitectureEdge edge, Int32List registered_a, int registered_o, int registered_n, Int32List parents_a, int parents_o, int parents_n) {
		int lhs = this.indexOf(edge.lhsId);
		int rhs = this.indexOf(edge.rhsId);
		if (registered_a[registered_o + lhs] == 0) {
			return "The left-hand id [${edge.lhsId}] does not yet exist. Please create the service/group before declaring an edge to it.";
		}
		if (registered_a[registered_o + rhs] == 0) {
			return "The right-hand id [${edge.rhsId}] does not yet exist. Please create the service/group before declaring an edge to it.";
		}
		if ((registered_a[registered_o + lhs] == 1) || (registered_a[registered_o + rhs] == 1)) {
			return "Cannot read properties of undefined (reading 'in')";
		}
		bool sameGroup = (parents_a[parents_o + lhs] >= 0) && (parents_a[parents_o + lhs] == parents_a[parents_o + rhs]);
		if (edge.lhsGroup && sameGroup) {
			return "The left-hand id [${edge.lhsId}] is modified to traverse the group boundary, but the edge does not pass through two groups.";
		}
		if (edge.rhsGroup && sameGroup) {
			return "The right-hand id [${edge.rhsId}] is modified to traverse the group boundary, but the edge does not pass through two groups.";
		}
		return null;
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
		int t7008_p = this._restored.asSpan();
		Uint16List t7005_a = this._restored._items ?? emptyU16;
		int t7006_o = t7008_p ~/ 67108864;
		int t7007_n = t7008_p % 67108864;
		return String.fromCharCodes(t7005_a, t7006_o, t7006_o + t7007_n);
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
			ArchitectureToken token = this.tokens_a[this._tokens_o + this._errorAt]!;
			(int, int) t7009_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
			int line = t7009_t.$1;
			int column = t7009_t.$2;
			String image = (token.kind == 22) ? "EOF" : (String.fromCharCodes(this.text_a, this._text_o + token.start, (this._text_o + token.start) + token.length));
			parserError = "Parse error on line ${line}, column ${column}: ${this._error!} `${image}`.";
		}
		ArchitectureToken refused = (this._error == null) ? (ArchitectureToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, emptyI32, 0, 0);
	}
}
