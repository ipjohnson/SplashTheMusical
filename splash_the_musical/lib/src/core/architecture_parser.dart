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
		int t6911_o = text_o;
		int t6912_n = text_n;
		this.text_a = text_a;
		this._text_o = t6911_o;
		this._text_n = t6912_n;
		int t6913_o = tokens_o;
		int t6914_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t6913_o;
		this._tokens_n = t6914_n;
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
			int t6919_p = text.asSpan();
			Uint16List t6916_a = text._items ?? emptyU16;
			int t6917_o = t6919_p ~/ 67108864;
			int t6918_n = t6919_p % 67108864;
			String? lexerError = ArchitectureLexer.lex(t6916_a, t6917_o, t6918_n, 0, tokens);
			ArchitectureDocument document = ArchitectureDocument();
			int t6923_p = text.asSpan();
			Uint16List t6920_a = text._items ?? emptyU16;
			int t6921_o = t6923_p ~/ 67108864;
			int t6922_n = t6923_p % 67108864;
			int t6927_p = tokens.asSpan();
			List<ArchitectureToken?> t6924_a = tokens._items ?? (const <ArchitectureToken?>[]);
			int t6925_o = t6927_p ~/ 67108864;
			int t6926_n = t6927_p % 67108864;
			ArchitectureParser parser = ArchitectureParser.ofCharSpanArchitectureTokenSpanDiagramParseContextArchitectureDocument(t6920_a, t6921_o, t6922_n, t6924_a, t6925_o, t6926_n, context, document);
			try {
				bool parsed = parser.parseArchitecture();
				if ((lexerError != null) || (!parsed)) {
					parser.report(source_a, source_o, source_n, context, lexerError);
					return null;
				}
				String? dbError = null;
				if ((dbError = parser.dbError()) != null) {
					(int, int) t6930_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
					int line = t6930_t.$1;
					context.addErrorStringIntInt(dbError!, line, 1);
					return null;
				}
				List<ArchitectureGroup> t6931_l = document.groups;
				int t6935_p = parser._groups.asSpan();
				List<ArchitectureGroup?> t6932_a = parser._groups._items ?? (const <ArchitectureGroup?>[]);
				int t6933_o = t6935_p ~/ 67108864;
				int t6934_n = t6935_p % 67108864;
				for (int t6936_i = 0; t6936_i < t6934_n; t6936_i++) {
					t6931_l.add(t6932_a[t6933_o + t6936_i]!);
				}
				List<ArchitectureService> t6937_l = document.services;
				int t6941_p = parser._services.asSpan();
				List<ArchitectureService?> t6938_a = parser._services._items ?? (const <ArchitectureService?>[]);
				int t6939_o = t6941_p ~/ 67108864;
				int t6940_n = t6941_p % 67108864;
				for (int t6942_i = 0; t6942_i < t6940_n; t6942_i++) {
					t6937_l.add(t6938_a[t6939_o + t6942_i]!);
				}
				List<ArchitectureJunction> t6943_l = document.junctions;
				int t6947_p = parser._junctions.asSpan();
				List<ArchitectureJunction?> t6944_a = parser._junctions._items ?? (const <ArchitectureJunction?>[]);
				int t6945_o = t6947_p ~/ 67108864;
				int t6946_n = t6947_p % 67108864;
				for (int t6948_i = 0; t6948_i < t6946_n; t6948_i++) {
					t6943_l.add(t6944_a[t6945_o + t6948_i]!);
				}
				List<ArchitectureEdge> t6949_l = document.edges;
				int t6953_p = parser._edges.asSpan();
				List<ArchitectureEdge?> t6950_a = parser._edges._items ?? (const <ArchitectureEdge?>[]);
				int t6951_o = t6953_p ~/ 67108864;
				int t6952_n = t6953_p % 67108864;
				for (int t6954_i = 0; t6954_i < t6952_n; t6954_i++) {
					t6949_l.add(t6950_a[t6951_o + t6954_i]!);
				}
				List<ArchitectureAlignment> t6955_l = document.alignments;
				int t6959_p = parser._alignments.asSpan();
				List<ArchitectureAlignment?> t6956_a = parser._alignments._items ?? (const <ArchitectureAlignment?>[]);
				int t6957_o = t6959_p ~/ 67108864;
				int t6958_n = t6959_p % 67108864;
				for (int t6960_i = 0; t6960_i < t6958_n; t6960_i++) {
					t6955_l.add(t6956_a[t6957_o + t6960_i]!);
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
			int t6961_s;
			bool parsed = ((t6961_s = this.peek) == 19) ? this.skip() : ((((t6961_s == 14) || (t6961_s == 15)) || (t6961_s == 16)) ? this.parseTitleOrAccessibility() : ((t6961_s == 4) ? this.parseGroup() : ((t6961_s == 2) ? this.parseService() : ((t6961_s == 1) ? this.parseJunction() : ((t6961_s == 18) ? this.parseEdge() : ((t6961_s == 5) ? this.parseAlignment() : ((t6961_s == 22) ? true : this.fail("Expecting token of type 'EOF' but found"))))))));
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
		int t6962_s = token.kind;
		if (t6962_s == 14) {
			CommonTerminals.accDescrValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityDescription = this.store();
		} else if (t6962_s == 15) {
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
		ArchitectureJunction t6963_new = ArchitectureJunction(id[0]!);
		t6963_new.parent = parent[0];
		this._junctions.add(t6963_new);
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
		ArchitectureEdge t6964_new = ArchitectureEdge(lhsId[0]!, lhsDir[0], rhsId[0]!, rhsDir[0]);
		t6964_new.lhsInto = lhsInto;
		t6964_new.lhsGroup = lhsGroup;
		t6964_new.rhsInto = rhsInto;
		t6964_new.rhsGroup = rhsGroup;
		t6964_new.title = title;
		this._edges.add(t6964_new);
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
		List<String> t6965_l = alignment.members;
		int t6969_p = this._members.asSpan();
		List<String?> t6966_a = this._members._items ?? (const <String?>[]);
		int t6967_o = t6969_p ~/ 67108864;
		int t6968_n = t6969_p % 67108864;
		for (int t6970_i = 0; t6970_i < t6968_n; t6970_i++) {
			t6965_l.add(t6966_a[t6967_o + t6970_i]!);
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
		int t6971_p = 0;
		if (((title_n == 0) || (!(((t6971_p = title_a[title_o]) == 34) || (t6971_p == 39)))) || (title_a[title_o + (title_n - 1)] != title_a[title_o])) {
			output.addRange(title_a, title_o, title_n);
			return;
		}
		int start = output.count;
		Uint16List inner_a = (title_n > 1) ? title_a : (Uint16List.fromList([]));
		int inner_o = (title_n > 1) ? (title_o + 1) : 0;
		int inner_n = (title_n > 1) ? ((title_n - 1) - 1) : 0;
		for (int i = 0; i < inner_n; i++) {
			int t6972_p = 0;
			if (((inner_a[inner_o + i] == 92) && ((i + 1) < inner_n)) && (((t6972_p = inner_a[inner_o + (i + 1)]) == 34) || (t6972_p == 39))) {
				i++;
			}
			output.add(inner_a[inner_o + i]);
		}
		int t6976_p = output.asSpan();
		Uint16List t6973_a = output._items ?? emptyU16;
		int t6974_o = t6976_p ~/ 67108864;
		int t6975_n = t6976_p % 67108864;
		Uint16List unescaped_a = t6973_a;
		int unescaped_o = t6974_o + start;
		int unescaped_n = t6975_n - start;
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
			int t6981_p = this._groups.asSpan();
			List<ArchitectureGroup?> t6978_a = this._groups._items ?? (const <ArchitectureGroup?>[]);
			int t6979_o = t6981_p ~/ 67108864;
			int t6980_n = t6981_p % 67108864;
			List<ArchitectureGroup?> t6982_a = t6978_a;
			int t6983_o = t6979_o;
			int t6984_n = t6980_n;
			for (int t6985_i = 0; t6985_i < t6984_n; t6985_i++) {
				ArchitectureGroup group = t6982_a[t6983_o + t6985_i]!;
				{
					String? error = null;
					int t6989_p = registered.asSpan();
					Int32List t6986_a = registered._items ?? emptyI32;
					int t6987_o = t6989_p ~/ 67108864;
					int t6988_n = t6989_p % 67108864;
					int t6993_p = parents.asSpan();
					Int32List t6990_a = parents._items ?? emptyI32;
					int t6991_o = t6993_p ~/ 67108864;
					int t6992_n = t6993_p % 67108864;
					if ((error = this.addError("group", group.id, group.parent, 1, t6986_a, t6987_o, t6988_n, t6990_a, t6991_o, t6992_n)) != null) {
						return error!;
					}
				}
			}
			int t6998_p = this._services.asSpan();
			List<ArchitectureService?> t6995_a = this._services._items ?? (const <ArchitectureService?>[]);
			int t6996_o = t6998_p ~/ 67108864;
			int t6997_n = t6998_p % 67108864;
			List<ArchitectureService?> t6999_a = t6995_a;
			int t7000_o = t6996_o;
			int t7001_n = t6997_n;
			for (int t7002_i = 0; t7002_i < t7001_n; t7002_i++) {
				ArchitectureService service = t6999_a[t7000_o + t7002_i]!;
				{
					String? error = null;
					int t7006_p = registered.asSpan();
					Int32List t7003_a = registered._items ?? emptyI32;
					int t7004_o = t7006_p ~/ 67108864;
					int t7005_n = t7006_p % 67108864;
					int t7010_p = parents.asSpan();
					Int32List t7007_a = parents._items ?? emptyI32;
					int t7008_o = t7010_p ~/ 67108864;
					int t7009_n = t7010_p % 67108864;
					if ((error = this.addError("service", service.id, service.parent, 2, t7003_a, t7004_o, t7005_n, t7007_a, t7008_o, t7009_n)) != null) {
						return error!;
					}
				}
			}
			int t7015_p = this._junctions.asSpan();
			List<ArchitectureJunction?> t7012_a = this._junctions._items ?? (const <ArchitectureJunction?>[]);
			int t7013_o = t7015_p ~/ 67108864;
			int t7014_n = t7015_p % 67108864;
			List<ArchitectureJunction?> t7016_a = t7012_a;
			int t7017_o = t7013_o;
			int t7018_n = t7014_n;
			for (int t7019_i = 0; t7019_i < t7018_n; t7019_i++) {
				ArchitectureJunction junction = t7016_a[t7017_o + t7019_i]!;
				{
					String? error = null;
					int t7023_p = registered.asSpan();
					Int32List t7020_a = registered._items ?? emptyI32;
					int t7021_o = t7023_p ~/ 67108864;
					int t7022_n = t7023_p % 67108864;
					int t7027_p = parents.asSpan();
					Int32List t7024_a = parents._items ?? emptyI32;
					int t7025_o = t7027_p ~/ 67108864;
					int t7026_n = t7027_p % 67108864;
					if ((error = this.addError("junction", junction.id, junction.parent, 2, t7020_a, t7021_o, t7022_n, t7024_a, t7025_o, t7026_n)) != null) {
						return error!;
					}
				}
			}
			int t7032_p = this._edges.asSpan();
			List<ArchitectureEdge?> t7029_a = this._edges._items ?? (const <ArchitectureEdge?>[]);
			int t7030_o = t7032_p ~/ 67108864;
			int t7031_n = t7032_p % 67108864;
			List<ArchitectureEdge?> t7033_a = t7029_a;
			int t7034_o = t7030_o;
			int t7035_n = t7031_n;
			for (int t7036_i = 0; t7036_i < t7035_n; t7036_i++) {
				ArchitectureEdge edge = t7033_a[t7034_o + t7036_i]!;
				{
					String? error = null;
					int t7040_p = registered.asSpan();
					Int32List t7037_a = registered._items ?? emptyI32;
					int t7038_o = t7040_p ~/ 67108864;
					int t7039_n = t7040_p % 67108864;
					int t7044_p = parents.asSpan();
					Int32List t7041_a = parents._items ?? emptyI32;
					int t7042_o = t7044_p ~/ 67108864;
					int t7043_n = t7044_p % 67108864;
					if ((error = this.edgeError(edge, t7037_a, t7038_o, t7039_n, t7041_a, t7042_o, t7043_n)) != null) {
						return error!;
					}
				}
			}
			int t7049_p = this._alignments.asSpan();
			List<ArchitectureAlignment?> t7046_a = this._alignments._items ?? (const <ArchitectureAlignment?>[]);
			int t7047_o = t7049_p ~/ 67108864;
			int t7048_n = t7049_p % 67108864;
			List<ArchitectureAlignment?> t7050_a = t7046_a;
			int t7051_o = t7047_o;
			int t7052_n = t7048_n;
			for (int t7053_i = 0; t7053_i < t7052_n; t7053_i++) {
				ArchitectureAlignment alignment = t7050_a[t7051_o + t7053_i]!;
				{
					String direction = (alignment.direction == 0) ? "row" : "column";
					for (int flag = 0; flag < seen.count; flag++) {
						seen.setItem(flag, false);
					}
					List<String> t7054_l = alignment.members;
					int t7055_n = t7054_l.length;
					for (int t7056_i = 0; t7056_i < t7055_n; t7056_i++) {
						String member = t7054_l[t7056_i];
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
		int t7060_p = this._restored.asSpan();
		Uint16List t7057_a = this._restored._items ?? emptyU16;
		int t7058_o = t7060_p ~/ 67108864;
		int t7059_n = t7060_p % 67108864;
		return String.fromCharCodes(t7057_a, t7058_o, t7058_o + t7059_n);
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
			(int, int) t7061_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
			int line = t7061_t.$1;
			int column = t7061_t.$2;
			String image = (token.kind == 22) ? "EOF" : (String.fromCharCodes(this.text_a, this._text_o + token.start, (this._text_o + token.start) + token.length));
			parserError = "Parse error on line ${line}, column ${column}: ${this._error!} `${image}`.";
		}
		ArchitectureToken refused = (this._error == null) ? (ArchitectureToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, emptyI32, 0, 0);
	}
}
