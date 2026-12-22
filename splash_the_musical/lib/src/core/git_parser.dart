// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitParser {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late List<GitToken?> tokens_a;
	int _tokens_o = 0;
	int _tokens_n = 0;
	late GitDocument _document;
	ResourceGuard _guard = ResourceGuard();
	SourceCursor _cursor = SourceCursor();
	int _at = 0;
	String? _error = null;
	int _errorAt = 0;
	String? _dbError = null;
	GitDb _db = GitDb();
	PooledStringTable _names = PooledStringTable();
	PooledChars _value = PooledChars();
	PooledChars _restored = PooledChars();

	GitParser.ofCharSpanGitTokenSpanDiagramParseContextGitDocument(Uint16List text_a, int text_o, int text_n, List<GitToken?> tokens_a, int tokens_o, int tokens_n, DiagramParseContext context, GitDocument document) {
		int t12317_o = text_o;
		int t12318_n = text_n;
		this.text_a = text_a;
		this._text_o = t12317_o;
		this._text_n = t12318_n;
		int t12319_o = tokens_o;
		int t12320_n = tokens_n;
		this.tokens_a = tokens_a;
		this._tokens_o = t12319_o;
		this._tokens_n = t12320_n;
		this._document = document;
		this._guard = ResourceGuard.startCharSpanDiagramParseContext(text_a, text_o, text_n, context);
		this._cursor = SourceCursor.ofCharSpan(text_a, text_o, text_n);
		this._db = GitDb.start();
	}

	GitParser();

	GitParser._copy(GitParser other) {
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
		this._dbError = other._dbError;
		this._db = other._db.copy();
		this._names = other._names.copy();
		this._value = other._value.copy();
		this._restored = other._restored.copy();
	}

	GitParser copy() {
		return GitParser._copy(this);
	}

	static GitDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		Uint16List body_a = source_a;
		int body_o = source_o + context.bodyStart;
		int body_n = source_n - context.bodyStart;
		PooledChars text = PooledChars.ofInt(body_n + 16);
		PooledList<GitToken> tokens = PooledList<GitToken>.ofInt(32);
		try {
			FlowchartText.prepare(body_a, body_o, body_n, text, false, false);
			int t12325_p = text.asSpan();
			Uint16List t12322_a = text._items ?? emptyU16;
			int t12323_o = t12325_p ~/ 67108864;
			int t12324_n = t12325_p % 67108864;
			String? lexerError = GitLexer.lex(t12322_a, t12323_o, t12324_n, 0, tokens);
			GitDocument document = GitDocument();
			int t12329_p = text.asSpan();
			Uint16List t12326_a = text._items ?? emptyU16;
			int t12327_o = t12329_p ~/ 67108864;
			int t12328_n = t12329_p % 67108864;
			int t12333_p = tokens.asSpan();
			List<GitToken?> t12330_a = tokens._items ?? (const <GitToken?>[]);
			int t12331_o = t12333_p ~/ 67108864;
			int t12332_n = t12333_p % 67108864;
			GitParser parser = GitParser.ofCharSpanGitTokenSpanDiagramParseContextGitDocument(t12326_a, t12327_o, t12328_n, t12330_a, t12331_o, t12332_n, context, document);
			try {
				bool parsed = parser.parseGitGraph();
				if ((lexerError != null) || (!parsed)) {
					parser.report(source_a, source_o, source_n, context, lexerError);
					return null;
				}
				String? error = null;
				if ((error = parser._dbError) != null) {
					(int, int) t12336_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
					int line = t12336_t.$1;
					int column = t12336_t.$2;
					context.addErrorStringIntInt(error!, line, column);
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
		this._db.dispose();
		this._names.dispose();
		this._value.dispose();
		this._restored.dispose();
	}

	GitToken get current {
		return this.tokens_a[this._tokens_o + this._at]!;
	}

	int get peek {
		return this.tokens_a[this._tokens_o + this._at]!.kind;
	}

	GitToken take() {
		GitToken token = this.tokens_a[this._tokens_o + this._at]!;
		this._at = math.min(this._at + 1, this._tokens_n - 1);
		return token;
	}

	bool parseGitGraph() {
		this.skipNewLines();
		if (!this.parseHeader()) {
			return false;
		}
		while (true) {
			int t12337_s = this.peek;
			if (t12337_s == 26) {
				this.take();
				continue;
			} else if (((t12337_s == 21) || (t12337_s == 22)) || (t12337_s == 23)) {
				if (!this.parseTitleOrAccessibility()) {
					return false;
				}
			} else if ((((((t12337_s == 7) || (t12337_s == 8)) || (t12337_s == 12)) || (t12337_s == 2)) || (t12337_s == 9)) || (t12337_s == 0)) {
				GitStatement? statement = null;
				if ((statement = this.parseStatement()) == null) {
					return false;
				}
				this._document.statements.add(statement!);
				this._guard.elements(this._document.statements.length, this._cursor);
				if (this._dbError == null) {
					this._dbError = this._db.apply(statement!, this._document.statements.length - 1);
				}
			} else if (t12337_s == 28) {
				return true;
			} else {
				return this.fail("Expecting token of type 'EOF' but found");
			}
			this._cursor.advance(math.min(this.current.start, this._text_n) - this._cursor.position);
			this._guard.statement(this._cursor);
		}
	}

	bool parseHeader() {
		if (this.peek == 1) {
			this.take();
			return true;
		}
		if (this.peek != 3) {
			return this.fail("Expecting: one of these possible Token sequences:\n  1. [gitGraph]\n  2. [gitGraph, :]\n  3. [gitGraph:]\n  4. [gitGraph, LR, :]\n  5. [gitGraph, TB, :]\n  6. [gitGraph, BT, :]\nbut found:");
		}
		this.take();
		if (this.peek == 20) {
			this.take();
			return true;
		}
		int t12339_p;
		if ((((t12339_p = this.peek) == 17) || (t12339_p == 18)) || (t12339_p == 19)) {
			int direction = this.take().kind;
			this._document.direction = (direction == 18) ? 1 : ((direction == 19) ? 2 : 0);
			if (this.peek != 20) {
				return this.fail("Expecting token of type ':' but found");
			}
			this.take();
		}
		return true;
	}

	bool parseTitleOrAccessibility() {
		GitToken token = this.take();
		Uint16List text_a = this.text_a;
		int text_o = this._text_o + token.start;
		int text_n = token.length;
		this._value.truncate(0);
		int t12340_s = token.kind;
		if (t12340_s == 21) {
			CommonTerminals.accDescrValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityDescription = this.store();
		} else if (t12340_s == 22) {
			CommonTerminals.accTitleValue(text_a, text_o, text_n, this._value);
			this._document.accessibilityTitle = this.store();
		} else {
			CommonTerminals.titleValue(text_a, text_o, text_n, this._value);
			this._document.diagramTitle = this.store();
		}
		return this.parseEndOfLine();
	}

	GitStatement? parseStatement() {
		int keyword = this.take().kind;
		String? name = null;
		GitStatement? statement = (keyword == 7) ? this.parseCommit() : ((keyword == 8) ? this.parseBranch() : ((keyword == 12) ? this.parseMerge() : (((keyword == 2) || (keyword == 9)) ? (((name = this.parseName()) != null) ? (GitCheckout(name!)) : null) : this.parseCherryPick())));
		return ((statement != null) && this.parseEndOfLine()) ? statement! : null;
	}

	GitCommit? parseCommit() {
		GitCommit commit = GitCommit();
		while (true) {
			int t12342_s = this.peek;
			if (t12342_s == 16) {
				this.take();
				if ((commit.id = this.parseString(true)) == null) {
					return null;
				}
			} else if (t12342_s == 14) {
				this.take();
				if ((commit.message = this.parseString(false)) == null) {
					return null;
				}
			} else if (t12342_s == 25) {
				commit.message = this.parseString(false);
			} else if (t12342_s == 15) {
				this.take();
				String? tag = null;
				if ((tag = this.parseString(false)) == null) {
					return null;
				}
				commit.tags.add(tag!);
			} else if (t12342_s == 13) {
				this.take();
				int? t12344_p;
				if ((t12344_p = this.parseType()) == null) {
					return null;
				}
				commit.type = t12344_p!;
			} else {
				return commit;
			}
		}
	}

	GitBranch? parseBranch() {
		String? name = null;
		if ((name = this.parseName()) == null) {
			return null;
		}
		GitBranch branch = GitBranch(name!);
		if (this.peek == 11) {
			this.take();
			if (this.peek != 24) {
				this.fail("Expecting token of type 'INT' but found");
				return null;
			}
			GitToken order = this.take();
			branch.order = doubleParseSpan(this.text_a, this._text_o + order.start, order.length, 0);
		}
		return branch;
	}

	GitMerge? parseMerge() {
		String? name = null;
		if ((name = this.parseName()) == null) {
			return null;
		}
		GitMerge merge = GitMerge(name!);
		while (true) {
			int t12347_s = this.peek;
			if (t12347_s == 16) {
				this.take();
				if ((merge.id = this.parseString(true)) == null) {
					return null;
				}
			} else if (t12347_s == 15) {
				this.take();
				String? tag = null;
				if ((tag = this.parseString(false)) == null) {
					return null;
				}
				merge.tags.add(tag!);
			} else if (t12347_s == 13) {
				this.take();
				int? t12349_p;
				if ((t12349_p = this.parseType()) == null) {
					return null;
				}
				merge.type = t12349_p!;
			} else {
				return merge;
			}
		}
	}

	GitCherryPick? parseCherryPick() {
		GitCherryPick cherryPick = GitCherryPick();
		while (true) {
			int t12350_s = this.peek;
			if (t12350_s == 16) {
				this.take();
				if ((cherryPick.id = this.parseString(true)) == null) {
					return null;
				}
			} else if (t12350_s == 15) {
				this.take();
				String? tag = null;
				if ((tag = this.parseString(false)) == null) {
					return null;
				}
				cherryPick.tags.add(tag!);
			} else if (t12350_s == 6) {
				this.take();
				if ((cherryPick.parent = this.parseString(true)) == null) {
					return null;
				}
			} else {
				return cherryPick;
			}
		}
	}

	String? parseName() {
		if (this.peek == 27) {
			GitToken token = this.take();
			return this._names.getItem(this._names.getOrAddCharSpan(this.text_a, this._text_o + token.start, token.length));
		}
		if (this.peek == 25) {
			return this.parseString(true);
		}
		this.fail("Expecting: one of these possible Token sequences:\n  1. [REFERENCE]\n  2. [STRING]\nbut found:");
		return null;
	}

	String? parseString(bool name) {
		if (this.peek != 25) {
			this.fail("Expecting token of type 'STRING' but found");
			return null;
		}
		GitToken token = this.take();
		this._value.truncate(0);
		CommonTerminals.stringValue(this.text_a, this._text_o + token.start, token.length, this._value);
		if (!name) {
			return this.store();
		}
		int value_p = this._value.asSpan();
		Uint16List value_a = this._value._items ?? emptyU16;
		int value_o = value_p ~/ 67108864;
		int value_n = value_p % 67108864;
		if (FlowchartText.hasPlaceholder(value_a, value_o, value_n)) {
			this._restored.truncate(0);
			FlowchartText.restore(value_a, value_o, value_n, this._restored);
			int t12355_p = this._restored.asSpan();
			Uint16List t12352_a = this._restored._items ?? emptyU16;
			int t12353_o = t12355_p ~/ 67108864;
			int t12354_n = t12355_p % 67108864;
			value_a = t12352_a;
			value_o = t12353_o;
			value_n = t12354_n;
		}
		return this._names.getItem(this._names.getOrAddCharSpan(value_a, value_o, value_n));
	}

	int? parseType() {
		int t12356_s = this.peek;
		if (t12356_s == 10) {
			this.take();
			return 0;
		} else if (t12356_s == 5) {
			this.take();
			return 1;
		} else if (t12356_s == 4) {
			this.take();
			return 2;
		} else {
			this.fail("Expecting: one of these possible Token sequences:\n  1. [NORMAL]\n  2. [REVERSE]\n  3. [HIGHLIGHT]\nbut found:");
			return null;
		}
	}

	bool parseEndOfLine() {
		if (this.peek == 28) {
			return true;
		}
		if (this.peek != 26) {
			return this.fail("Expecting: one of these possible Token sequences:\n  1. [NEWLINE]\n  2. [EOF]\nbut found:");
		}
		this.skipNewLines();
		return true;
	}

	void skipNewLines() {
		while (this.peek == 26) {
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
		int t12360_p = this._restored.asSpan();
		Uint16List t12357_a = this._restored._items ?? emptyU16;
		int t12358_o = t12360_p ~/ 67108864;
		int t12359_n = t12360_p % 67108864;
		return String.fromCharCodes(t12357_a, t12358_o, t12358_o + t12359_n);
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
			GitToken token = this.tokens_a[this._tokens_o + this._errorAt]!;
			(int, int) t12361_t = TextPosition.of(this.text_a, this._text_o, this._text_n, token.start);
			int line = t12361_t.$1;
			int column = t12361_t.$2;
			String image = (token.kind == 28) ? "EOF" : (String.fromCharCodes(this.text_a, this._text_o + token.start, (this._text_o + token.start) + token.length));
			parserError = "Parse error on line ${line}, column ${column}: ${this._error!} `${image}`.";
		}
		GitToken refused = (this._error == null) ? (GitToken()) : this.tokens_a[this._tokens_o + this._errorAt]!;
		LangiumError.add(context, StringTrim.trimString("Parsing failed: ${lexerError ?? ""} ${parserError ?? ""}"), source_a, source_o, source_n, this.text_a, this._text_o, this._text_n, lexerError, (this._error == null) ? (-1) : refused.start, refused.length, emptyI32, 0, 0);
	}
}
