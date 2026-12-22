// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class SourceScan {
	static final List<String?> ShapeOpeners = SourceScan.buildShapeOpeners();
	static final List<String?> ShapeClosers = SourceScan.buildShapeClosers();
	int _flow = 0;
	bool _elements = false;
	bool _components = false;
	bool _animation = false;
	late final String _text;
	final List<SourceSpan> _spans = <SourceSpan>[];
	int _end = 0;

	SourceScan(String text) {
		this._text = text;
	}

	void css(int at, int end) {
		bool inRule = false;
		bool inAttribute = false;
		bool afterEquals = false;
		int parens = 0;
		while (at < end) {
			int c = this._text.codeUnitAt(at);
			if ((c == 10) || SourceScan.isSpace(c)) {
				at++;
				continue;
			}
			if ((c == 47) && (this.at(at + 1) == 42)) {
				at = this.cssComment(at, end);
				continue;
			}
			if (inRule) {
				if (c == 125) {
					this.add(13, at, at + 1);
					inRule = false;
					at++;
				} else {
					at = this.declarations(at, end, false);
				}
				continue;
			}
			if ((c == 34) || (c == 39)) {
				int close = this.stringEnd(at, end, true);
				this.add(10, at, close);
				at = close;
				continue;
			}
			if (((c == 46) || (c == 35)) && SourceScan.isNameChar(this.at(at + 1))) {
				int nameEnd = this.nameEnd(at + 1, end);
				this.add((c == 46) ? 7 : 6, at, nameEnd);
				at = nameEnd;
				continue;
			}
			if ((c == 58) || (c == 64)) {
				int nameStart = at + 1;
				while ((c == 58) && (this.at(nameStart) == 58)) {
					nameStart++;
				}
				int nameEnd = this.nameEnd(nameStart, end);
				this.add(5, at, nameEnd);
				at = (nameEnd > (at + 1)) ? nameEnd : (at + 1);
				continue;
			}
			if (SourceScan.isNameChar(c)) {
				int nameEnd = this.nameEnd(at, end);
				this.add(inAttribute ? (afterEquals ? 9 : 8) : ((parens > 0) ? 9 : 5), at, nameEnd);
				at = nameEnd;
				continue;
			}
			if (c == 123) {
				this.add(13, at, at + 1);
				inRule = true;
				inAttribute = false;
				parens = 0;
			} else if (c == 91) {
				this.add(13, at, at + 1);
				inAttribute = true;
				afterEquals = false;
			} else if (c == 93) {
				this.add(13, at, at + 1);
				inAttribute = false;
			} else if (c == 40) {
				this.add(13, at, at + 1);
				parens++;
			} else if (c == 41) {
				this.add(13, at, at + 1);
				parens = (parens > 0) ? (parens - 1) : 0;
			} else if ((c == 44) || (c == 125)) {
				this.add(13, at, at + 1);
			} else if (c == 61) {
				this.add(12, at, at + 1);
				afterEquals = true;
			} else if ((((c == 62) || (c == 43)) || (c == 126)) || (c == 42)) {
				this.add(12, at, at + 1);
			}
			at++;
		}
	}

	static List<String?> buildShapeOpeners() {
		return <String?>["(((", "((", "([", "[[", "[(", "[/", "[\\", "{{", "(-", "(", "[", "{", ">"];
	}

	static List<String?> buildShapeClosers() {
		return <String?>[")))", "))", "])", "]]", ")]", "/]", "\\]", "}}", "-)", ")", "]", "}", "]"];
	}

	void flowchart(int at, SourceTable table) {
		int end = this._text.length;
		bool statement = true;
		while (at < end) {
			int c = this._text.codeUnitAt(at);
			if (c == 10) {
				statement = true;
				at++;
				continue;
			}
			if (SourceScan.isSpace(c)) {
				at++;
				continue;
			}
			if (this.isPercent(at)) {
				at = this.percent(at);
				continue;
			}
			if (c == 59) {
				this.add(13, at, at + 1);
				statement = true;
				at++;
				continue;
			}
			bool first = statement;
			statement = false;
			if (c == 34) {
				int close = this.stringEnd(at, end, false);
				this.add(10, at, close);
				at = close;
				continue;
			}
			if (this.matches(at, "@{")) {
				this.add(12, at, at + 2);
				at = this.shapeBlock(at + 2, end);
				continue;
			}
			if (this.matches(at, ":::")) {
				this.add(12, at, at + 3);
				int nameEnd = this.nameEnd(at + 3, end);
				this.add(7, at + 3, nameEnd);
				at = nameEnd;
				continue;
			}
			int link = this.flowLink(at);
			if (link > 0) {
				this.add(12, at, at + link);
				at += link;
				continue;
			}
			Uint16List line = Uint16List(1);
			link = this.flowStartLink(at, line);
			if (link > 0) {
				this.add(12, at, at + link);
				at = this.edgeText(at + link, line[0]);
				continue;
			}
			if (c == 124) {
				at = this.pipeLabel(at);
				continue;
			}
			if (c == 38) {
				this.add(12, at, at + 1);
				at++;
				continue;
			}
			if (c == 44) {
				this.add(13, at, at + 1);
				at++;
				continue;
			}
			int shape = this.shapeOpener(at);
			if (shape >= 0) {
				at = this.shapeLabel(at, shape);
				continue;
			}
			if (SourceScan.isWordChar(c)) {
				int wordEnd = this.wordEnd(at, end);
				int after = first ? this.flowStatement(at, wordEnd, table) : (-1);
				if (after >= 0) {
					at = after;
					continue;
				}
				int t21993_p = 0;
				if (((this.at(wordEnd) == 64) && ((wordEnd + 1) < end)) && ((!((t21993_p = this._text.codeUnitAt(wordEnd + 1)) == 123)) && (!(t21993_p == 34)))) {
					this.add(6, at, wordEnd);
					this.add(12, wordEnd, wordEnd + 1);
					at = wordEnd + 1;
					continue;
				}
				this.add(this.isDigits(at, wordEnd) ? 11 : (this.isOneOf(at, wordEnd, table.keywords) ? 5 : 6), at, wordEnd);
				at = wordEnd;
				continue;
			}
			at++;
		}
	}

	int flowStatement(int at, int wordEnd, SourceTable table) {
		int length = wordEnd - at;
		int kind = ((length == 5) && this.matches(at, "style")) ? 1 : (((length == 8) && this.matches(at, "classDef")) ? 2 : (((length == 9) && this.matches(at, "linkStyle")) ? 3 : (((length == 5) && this.matches(at, "class")) ? 4 : (((length == 5) && this.matches(at, "click")) ? 5 : (((length == 8) && this.matches(at, "subgraph")) ? 6 : (((length == 8) && (this.matches(at, "accTitle") || this.matches(at, "accDescr"))) ? 7 : 0))))));
		if (kind == 0) {
			return -1;
		}
		this.add(5, at, wordEnd);
		if (kind == 7) {
			return this.accessibility(wordEnd);
		}
		int end = this.statementEnd(wordEnd);
		if (kind == 1) {
			this.declarations(this.targets(wordEnd, end, 6, table), end, true);
		} else if (kind == 2) {
			this.declarations(this.targets(wordEnd, end, 7, table), end, true);
		} else if (kind == 3) {
			this.linkStyle(this.skipSpaces(this.targets(wordEnd, end, 11, table), end), end);
		} else if (kind == 4) {
			this.targets(this.targets(wordEnd, end, 6, table), end, 7, table);
		} else {
			this.statementRest(wordEnd, end, kind == 6, table);
		}
		return end;
	}

	void linkStyle(int at, int end) {
		int curve = this.wordEnd(at, end);
		if (((curve - at) == 11) && this.matches(at, "interpolate")) {
			this.add(5, at, curve);
			at = this.skipSpaces(curve, end);
			curve = this.wordEnd(at, end);
			this.add(9, at, curve);
			at = curve;
		}
		this.declarations(at, end, true);
	}

	int statementEnd(int at) {
		while (at < this._text.length) {
			int c = this._text.codeUnitAt(at);
			if (((c == 59) || (c == 10)) || this.isPercent(at)) {
				return at;
			}
			at = (c == 34) ? this.stringEnd(at, this.lineEnd(at), false) : (at + 1);
		}
		return at;
	}

	int targets(int at, int end, int kind, SourceTable table) {
		while (true) {
			int p = this.skipSpaces(at, end);
			int wordEnd = this.wordEnd(p, end);
			if (wordEnd == p) {
				return at;
			}
			this.add(this.isOneOf(p, wordEnd, table.keywords) ? 5 : kind, p, wordEnd);
			at = wordEnd;
			if (this.at(at) != 44) {
				return at;
			}
			this.add(13, at, at + 1);
			at++;
		}
	}

	void statementRest(int at, int end, bool subgraph, SourceTable table) {
		at = this.skipSpaces(at, end);
		int idEnd = this.wordEnd(at, end);
		this.add(6, at, idEnd);
		at = idEnd;
		while (at < end) {
			int c = this._text.codeUnitAt(at);
			if (SourceScan.isSpace(c)) {
				at++;
				continue;
			}
			if (c == 34) {
				int close = this.stringEnd(at, end, false);
				this.add(10, at, close);
				at = close;
				continue;
			}
			int shape = subgraph ? this.shapeOpener(at) : (-1);
			if (shape >= 0) {
				at = this.shapeLabel(at, shape);
				continue;
			}
			if (((c == 40) || (c == 41)) || (c == 44)) {
				this.add(13, at, at + 1);
				at++;
				continue;
			}
			int wordEnd = this.wordEnd(at, end);
			if (wordEnd == at) {
				at++;
				continue;
			}
			this.add(this.isOneOf(at, wordEnd, table.keywords) ? 5 : 9, at, wordEnd);
			at = wordEnd;
		}
	}

	int accessibility(int at) {
		int lineEnd = this.lineEnd(at);
		int p = this.skipSpaces(at, lineEnd);
		if (this.at(p) == 58) {
			this.add(13, p, p + 1);
			this.addTrimmed(9, p + 1, lineEnd);
			return lineEnd;
		}
		if (this.at(p) != 123) {
			return p;
		}
		this.add(13, p, p + 1);
		int line = p + 1;
		while (line < this._text.length) {
			lineEnd = this.lineEnd(line);
			for (int i = line; i < lineEnd; i++) {
				if (this._text.codeUnitAt(i) == 125) {
					this.addTrimmed(9, line, i);
					this.add(13, i, i + 1);
					return i + 1;
				}
			}
			this.addTrimmed(9, line, lineEnd);
			line = lineEnd + 1;
		}
		return this._text.length;
	}

	int flowLink(int at) {
		int length = this.prefixedLink(at, 45);
		if (length == 0) {
			length = this.prefixedLink(at, 61);
		}
		if (length == 0) {
			length = this.prefixedLink(at, 46);
		}
		if (length == 0) {
			int tildes = at;
			while (this.at(tildes) == 126) {
				tildes++;
			}
			length = ((tildes - at) >= 3) ? (tildes - at) : 0;
		}
		return length;
	}

	int prefixedLink(int at, int line) {
		int t21994_p;
		if ((((t21994_p = this.at(at)) == 120) || (t21994_p == 111)) || (t21994_p == 60)) {
			int length = this.linkBody(at + 1, line);
			if (length > 0) {
				return length + 1;
			}
		}
		return this.linkBody(at, line);
	}

	int linkBody(int at, int line) {
		if (line == 46) {
			int dots = ((this.at(at) == 45) && (this.at(at + 1) == 46)) ? (at + 1) : at;
			int dotsEnd = dots;
			while (this.at(dotsEnd) == 46) {
				dotsEnd++;
			}
			if ((dotsEnd == dots) || (this.at(dotsEnd) != 45)) {
				return 0;
			}
			dotsEnd++;
			int t21995_p;
			if ((((t21995_p = this.at(dotsEnd)) == 120) || (t21995_p == 111)) || (t21995_p == 62)) {
				dotsEnd++;
			}
			return dotsEnd - at;
		}
		int end = at;
		while (this.at(end) == line) {
			end++;
		}
		int run = end - at;
		int t21996_p = 0;
		if ((run >= 2) && ((((t21996_p = this.at(end)) == 120) || (t21996_p == 111)) || (t21996_p == 62))) {
			return run + 1;
		}
		return (run >= 3) ? run : 0;
	}

	int flowStartLink(int at, Uint16List line) {
		int t21997_p;
		int prefix = ((((t21997_p = this.at(at)) == 120) || (t21997_p == 111)) || (t21997_p == 60)) ? 1 : 0;
		String forms = "-=.";
		for (int i = 0; i < forms.length; i++) {
			int each = forms.codeUnitAt(i);
			int first = (each == 46) ? 45 : each;
			for (int p = prefix; p >= 0; p--) {
				if ((this.at(at + p) == first) && (this.at((at + p) + 1) == each)) {
					line[0] = each;
					return p + 2;
				}
			}
		}
		line[0] = 45;
		return 0;
	}

	int edgeText(int at, int line) {
		int lineEnd = this.lineEnd(at);
		int textStart = at;
		int p = at;
		while (p < lineEnd) {
			if (this._text.codeUnitAt(p) == 34) {
				this.addTrimmed(9, textStart, p);
				int close = this.stringEnd(p, lineEnd, false);
				this.add(10, p, close);
				p = close;
				textStart = close;
				continue;
			}
			int link = this.prefixedLink(p, line);
			if (link > 0) {
				this.addTrimmed(9, textStart, p);
				this.add(12, p, p + link);
				return p + link;
			}
			p++;
		}
		this.addTrimmed(9, textStart, lineEnd);
		return lineEnd;
	}

	int pipeLabel(int at) {
		this.add(13, at, at + 1);
		int p = this.label(at + 1, this.lineEnd(at), "|", "");
		if (this.at(p) == 124) {
			this.add(13, p, p + 1);
			return p + 1;
		}
		return p;
	}

	int shapeOpener(int at) {
		for (int i = 0; i < SourceScan.ShapeOpeners.length; i++) {
			if (this.matches(at, SourceScan.ShapeOpeners[i]!)) {
				return ((SourceScan.ShapeOpeners[i]! != ">") || SourceScan.isWordChar(this.at(at - 1))) ? i : (-1);
			}
		}
		return -1;
	}

	int shapeLabel(int at, int shape) {
		String? opener = SourceScan.ShapeOpeners[shape];
		String? closer = SourceScan.ShapeClosers[shape];
		String other = (opener! == "[/") ? "\\]" : ((opener! == "[\\") ? "/]" : "");
		this.add(13, at, at + opener!.length);
		int p = this.label(at + opener!.length, this.lineEnd(at), closer!, other);
		if (this.matches(p, closer!)) {
			this.add(13, p, p + closer!.length);
			return p + closer!.length;
		}
		if ((other.length > 0) && this.matches(p, other)) {
			this.add(13, p, p + other.length);
			return p + other.length;
		}
		return p;
	}

	int label(int at, int lineEnd, String closer, String other) {
		int textStart = at;
		int p = at;
		while (((p < lineEnd) && (!this.matches(p, closer))) && ((other.length == 0) || (!this.matches(p, other)))) {
			if (this._text.codeUnitAt(p) == 34) {
				this.addTrimmed(9, textStart, p);
				int close = this.stringEnd(p, this._text.length, false);
				this.add(10, p, close);
				if (close > lineEnd) {
					lineEnd = this.lineEnd(close);
				}
				p = close;
				textStart = close;
				continue;
			}
			p++;
		}
		this.addTrimmed(9, textStart, p);
		return p;
	}

	int shapeBlock(int at, int end) {
		bool inValue = false;
		while (at < end) {
			int c = this._text.codeUnitAt(at);
			if (c == 10) {
				inValue = false;
				at++;
				continue;
			}
			if (SourceScan.isSpace(c)) {
				at++;
				continue;
			}
			if (c == 125) {
				this.add(13, at, at + 1);
				return at + 1;
			}
			if (c == 44) {
				this.add(13, at, at + 1);
				inValue = false;
				at++;
				continue;
			}
			if ((c == 34) || (c == 39)) {
				int close = this.stringEnd(at, end, true);
				this.add(10, at, close);
				at = close;
				continue;
			}
			int runEnd = at;
			int t21998_p;
			while (((runEnd < end) && (((!((t21998_p = this._text.codeUnitAt(runEnd)) == 44)) && (!(t21998_p == 125))) && (!(t21998_p == 10)))) && (inValue || (this._text.codeUnitAt(runEnd) != 58))) {
				runEnd++;
			}
			if ((!inValue) && (this.at(runEnd) == 58)) {
				this.addTrimmed(8, at, runEnd);
				this.add(13, runEnd, runEnd + 1);
				inValue = true;
				at = runEnd + 1;
				continue;
			}
			int valueEnd = this.trimEnd(at, runEnd);
			this.add(this.isNumeric(at, valueEnd) ? 11 : 9, at, valueEnd);
			at = runEnd;
		}
		return at;
	}

	int frontMatter() {
		int indent = 0;
		int t21999_p;
		while ((indent < this._text.length) && (((t21999_p = this._text.codeUnitAt(indent)) == 32) || (t21999_p == 9))) {
			indent++;
		}
		int after = this.skipSpaces(indent + 3, this._text.length);
		if ((!this.matches(indent, "---")) || (this.at(after) != 10)) {
			return 0;
		}
		this.add(13, indent, indent + 3);
		int line = after + 1;
		while (line < this._text.length) {
			int lineEnd = this.lineEnd(line);
			int fence = line;
			int t22000_p;
			while ((fence < lineEnd) && (((t22000_p = this._text.codeUnitAt(fence)) == 32) || (t22000_p == 9))) {
				fence++;
			}
			if ((((fence - line) == indent) && this.matches(fence, "---")) && (this.skipSpaces(fence + 3, lineEnd) == lineEnd)) {
				this.yaml(after + 1, line, true);
				this.add(13, fence, fence + 3);
				return lineEnd;
			}
			line = lineEnd + 1;
		}
		this.yaml(after + 1, this._text.length, true);
		return this._text.length;
	}

	void mockup(int at) {
		int lineEnd = this.lineEnd(at);
		this.lines(at, lineEnd, SourceTables.Fallback);
		this.yaml(lineEnd + 1, this._text.length, false);
	}

	void yaml(int start, int end, bool frontMatter) {
		this._flow = 0;
		this._elements = false;
		this._components = false;
		this._animation = false;
		int line = start;
		while (line < end) {
			int lineEnd = math.min(this.lineEnd(line), end);
			if (this._flow > 0) {
				this._flow = this.flow(line, lineEnd, this._flow, frontMatter);
				line = lineEnd + 1;
				continue;
			}
			int at = line;
			while ((at < lineEnd) && (this._text.codeUnitAt(at) == 32)) {
				at++;
			}
			int indent = at - line;
			at = this.skipSpaces(at, lineEnd);
			if (at >= lineEnd) {
				line = lineEnd + 1;
				continue;
			}
			if ((!frontMatter) && this.isPercent(at)) {
				int after = this.percent(at);
				line = ((after > lineEnd) ? math.min(this.lineEnd(after), end) : lineEnd) + 1;
				continue;
			}
			bool dashed = false;
			while (((at < lineEnd) && (this._text.codeUnitAt(at) == 45)) && (((at + 1) >= lineEnd) || SourceScan.isSpace(this._text.codeUnitAt(at + 1)))) {
				this.add(13, at, at + 1);
				at = this.skipSpaces(at + 1, lineEnd);
				dashed = true;
			}
			bool style = false;
			int colon = (at < lineEnd) ? this.keyColon(at, lineEnd) : (-1);
			if (colon >= 0) {
				int keyEnd = this.trimEnd(at, colon);
				this.key(at, keyEnd, indent, dashed, frontMatter);
				style = ((!frontMatter) && ((keyEnd - at) == 5)) && this.matches(at, "style");
				this.add(13, colon, colon + 1);
				at = this.skipSpaces(colon + 1, lineEnd);
			}
			line = this.value(at, lineEnd, end, indent, frontMatter, style);
		}
	}

	int keyColon(int at, int lineEnd) {
		int c = this._text.codeUnitAt(at);
		if (((((c == 123) || (c == 91)) || (c == 124)) || (c == 62)) || (c == 35)) {
			return -1;
		}
		int i = at;
		if ((c == 34) || (c == 39)) {
			i = this.skipSpaces(this.stringEnd(at, lineEnd, true), lineEnd);
			return ((this.at(i) == 58) && (((i + 1) >= lineEnd) || SourceScan.isSpace(this._text.codeUnitAt(i + 1)))) ? i : (-1);
		}
		for (; i < lineEnd; i++) {
			if (((this._text.codeUnitAt(i) == 35) && (i > at)) && SourceScan.isSpace(this._text.codeUnitAt(i - 1))) {
				return -1;
			}
			if ((this._text.codeUnitAt(i) == 58) && (((i + 1) >= lineEnd) || SourceScan.isSpace(this._text.codeUnitAt(i + 1)))) {
				return i;
			}
		}
		return -1;
	}

	void key(int at, int keyEnd, int indent, bool dashed, bool frontMatter) {
		if (frontMatter) {
			if ((indent == 0) && (!dashed)) {
				this._animation = ((keyEnd - at) == 9) && this.matches(at, "animation");
				this.add(0, at, keyEnd);
			} else {
				this.add(this.frontMatterKey(at, keyEnd), at, keyEnd);
			}
		} else if ((indent == 0) && (!dashed)) {
			bool bodyKey = this.isOneOf(at, keyEnd, SourceTables.MockupBodyKeys);
			this.add(bodyKey ? 5 : 8, at, keyEnd);
			this._components = ((keyEnd - at) == 10) && this.matches(at, "components");
			this._elements = this._components || (((keyEnd - at) == 4) && this.matches(at, "body"));
		} else if ((dashed && this._elements) || ((this._components && (!dashed)) && this.isComponentName(at, keyEnd))) {
			this.selector(at, keyEnd);
		} else {
			this.add(8, at, keyEnd);
		}
	}

	int frontMatterKey(int at, int keyEnd) {
		return (this._animation && this.isOneOf(at, keyEnd, SourceTables.AnimationKeys)) ? 5 : 0;
	}

	int frontMatterValue(int at, int valueEnd) {
		return (this._animation && this.isOneOf(at, valueEnd, SourceTables.AnimationValues)) ? 5 : 1;
	}

	bool isComponentName(int at, int end) {
		int t22001_p;
		if (((t22001_p = this._text.codeUnitAt(at)) >= 65) && (t22001_p <= 90)) {
			return true;
		}
		for (int i = at; i < end; i++) {
			if (this._text.codeUnitAt(i) == 45) {
				return true;
			}
		}
		return false;
	}

	void selector(int at, int end) {
		int t22002_p;
		if ((!((t22002_p = this._text.codeUnitAt(at)) == 46)) && (!(t22002_p == 35))) {
			int tagEnd = this.nameEnd(at, end);
			this.add(5, at, tagEnd);
			at = tagEnd;
		}
		while (at < end) {
			int c = this._text.codeUnitAt(at);
			if ((!(c == 46)) && (!(c == 35))) {
				this.add(9, at, end);
				return;
			}
			int nameEnd = this.nameEnd(at + 1, end);
			this.add((c == 46) ? 7 : 6, at, nameEnd);
			at = nameEnd;
		}
	}

	int value(int at, int lineEnd, int end, int indent, bool frontMatter, bool style) {
		if (at >= lineEnd) {
			return lineEnd + 1;
		}
		int c = this._text.codeUnitAt(at);
		if (c == 35) {
			this.add(3, at, this.trimEnd(at, lineEnd));
			return lineEnd + 1;
		}
		if ((c == 124) || (c == 62)) {
			int indicatorEnd = at + 1;
			while ((indicatorEnd < lineEnd) && SourceScan.contains("+-0123456789", this._text.codeUnitAt(indicatorEnd))) {
				indicatorEnd++;
			}
			this.add(13, at, indicatorEnd);
			this.trailing(indicatorEnd, lineEnd);
			return this.blockScalar(lineEnd + 1, end, indent, frontMatter, style);
		}
		if ((c == 123) || (c == 91)) {
			this._flow = this.flow(at, lineEnd, 0, frontMatter);
			return lineEnd + 1;
		}
		if ((c == 34) || (c == 39)) {
			int close = this.stringEnd(at, end, true);
			this.add(frontMatter ? 1 : 10, at, close);
			int closeLineEnd = math.min(this.lineEnd(close), end);
			this.trailing(close, closeLineEnd);
			return closeLineEnd + 1;
		}
		int valueEnd = lineEnd;
		for (int i = at + 1; i < lineEnd; i++) {
			if ((this._text.codeUnitAt(i) == 35) && SourceScan.isSpace(this._text.codeUnitAt(i - 1))) {
				valueEnd = i;
				break;
			}
		}
		int trimmed = this.trimEnd(at, valueEnd);
		this.add(frontMatter ? this.frontMatterValue(at, trimmed) : (this.isNumeric(at, trimmed) ? 11 : 9), at, trimmed);
		this.trailing(valueEnd, lineEnd);
		return lineEnd + 1;
	}

	void trailing(int at, int lineEnd) {
		at = this.skipSpaces(at, lineEnd);
		if ((this.at(at) == 35) && (at < lineEnd)) {
			this.add(3, at, this.trimEnd(at, lineEnd));
		}
	}

	int blockScalar(int line, int end, int indent, bool frontMatter, bool style) {
		int blockStart = line;
		int blockEnd = line;
		while (line < end) {
			int lineEnd = math.min(this.lineEnd(line), end);
			int at = line;
			while ((at < lineEnd) && (this._text.codeUnitAt(at) == 32)) {
				at++;
			}
			if ((this.skipSpaces(at, lineEnd) < lineEnd) && ((at - line) <= indent)) {
				break;
			}
			if (!style) {
				this.addTrimmed(frontMatter ? 1 : 9, at, lineEnd);
			}
			blockEnd = lineEnd;
			line = lineEnd + 1;
		}
		if (style) {
			this.css(blockStart, blockEnd);
		}
		return line;
	}

	int flow(int at, int lineEnd, int depth, bool frontMatter) {
		int p = at;
		while (p < lineEnd) {
			int c = this._text.codeUnitAt(p);
			if (SourceScan.isSpace(c)) {
				p++;
				continue;
			}
			if ((c == 35) && ((p == at) || SourceScan.isSpace(this._text.codeUnitAt(p - 1)))) {
				this.add(3, p, this.trimEnd(p, lineEnd));
				return depth;
			}
			if ((((((c == 123) || (c == 91)) || (c == 125)) || (c == 93)) || (c == 44)) || (c == 58)) {
				this.add(13, p, p + 1);
				depth += ((c == 123) || (c == 91)) ? 1 : (((c == 125) || (c == 93)) ? (-1) : 0);
				depth = (depth < 0) ? 0 : depth;
				p++;
				continue;
			}
			if ((c == 34) || (c == 39)) {
				int close = this.stringEnd(p, lineEnd, true);
				int colon = this.skipSpaces(close, lineEnd);
				bool isKey = (colon < lineEnd) && (this._text.codeUnitAt(colon) == 58);
				this.add(isKey ? (frontMatter ? 0 : 8) : (frontMatter ? 1 : 10), p, close);
				p = close;
				continue;
			}
			int runEnd = p + 1;
			while (runEnd < lineEnd) {
				int r = this._text.codeUnitAt(runEnd);
				if ((SourceScan.contains(",{}[]", r) || ((r == 58) && ((((runEnd + 1) >= lineEnd) || SourceScan.isSpace(this._text.codeUnitAt(runEnd + 1))) || SourceScan.contains(",{}[]", this._text.codeUnitAt(runEnd + 1))))) || ((r == 35) && SourceScan.isSpace(this._text.codeUnitAt(runEnd - 1)))) {
					break;
				}
				runEnd++;
			}
			int valueEnd = this.trimEnd(p, runEnd);
			bool key = (runEnd < lineEnd) && (this._text.codeUnitAt(runEnd) == 58);
			int kind = key ? (frontMatter ? this.frontMatterKey(p, valueEnd) : 8) : (frontMatter ? this.frontMatterValue(p, valueEnd) : (this.isNumeric(p, valueEnd) ? 11 : 9));
			this.add(kind, p, valueEnd);
			p = runEnd;
		}
		return depth;
	}

	List<SourceSpan> get spans {
		return this._spans;
	}

	int get length {
		return this._text.length;
	}

	void add(int kind, int start, int end) {
		if (start < this._end) {
			start = this._end;
		}
		if (end > this._text.length) {
			end = this._text.length;
		}
		if (end <= start) {
			return;
		}
		this._spans.add(SourceSpan(kind, start, end - start));
		this._end = end;
	}

	int at(int at) {
		return ((at >= 0) && (at < this._text.length)) ? this._text.codeUnitAt(at) : 0;
	}

	static bool isSpace(int c) {
		return ((((c == 32) || (c == 9)) || (c == 13)) || (c == 12)) || (c == 11);
	}

	static bool isWordChar(int c) {
		return (CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95)) || (c >= 128);
	}

	static bool isNameChar(int c) {
		return SourceScan.isWordChar(c) || (c == 45);
	}

	static bool contains(String set, int c) {
		for (int i = 0; i < set.length; i++) {
			if (set.codeUnitAt(i) == c) {
				return true;
			}
		}
		return false;
	}

	bool matches(int at, String word) {
		if ((at < 0) || ((at + word.length) > this._text.length)) {
			return false;
		}
		for (int i = 0; i < word.length; i++) {
			if (this._text.codeUnitAt(at + i) != word.codeUnitAt(i)) {
				return false;
			}
		}
		return true;
	}

	static bool isAny(String text, int start, int length, List<String?> words) {
		List<String?> t22003_a = words;
		int t22004_o = 0;
		int t22005_n = words.length;
		for (int t22006_i = 0; t22006_i < t22005_n; t22006_i++) {
			String word = t22003_a[t22004_o + t22006_i]!;
			{
				if (word.length != length) {
					continue;
				}
				bool same = true;
				for (int i = 0; (i < length) && same; i++) {
					same = text.codeUnitAt(start + i) == word.codeUnitAt(i);
				}
				if (same) {
					return true;
				}
			}
		}
		return false;
	}

	bool isOneOf(int start, int end, List<String?> words) {
		return SourceScan.isAny(this._text, start, end - start, words);
	}

	int lineEnd(int at) {
		while ((at < this._text.length) && (this._text.codeUnitAt(at) != 10)) {
			at++;
		}
		return at;
	}

	int skipSpaces(int at, int end) {
		while ((at < end) && SourceScan.isSpace(this._text.codeUnitAt(at))) {
			at++;
		}
		return at;
	}

	int trimEnd(int start, int end) {
		while ((end > start) && SourceScan.isSpace(this._text.codeUnitAt(end - 1))) {
			end--;
		}
		return end;
	}

	void addTrimmed(int kind, int start, int end) {
		start = this.skipSpaces(start, end);
		this.add(kind, start, this.trimEnd(start, end));
	}

	int wordEnd(int at, int end) {
		while (at < end) {
			int c = this._text.codeUnitAt(at);
			if ((SourceScan.isWordChar(c) || (((((c == 45) && ((at + 1) < end)) && SourceScan.isWordChar(this._text.codeUnitAt(at + 1))) && (at > 0)) && SourceScan.isWordChar(this._text.codeUnitAt(at - 1)))) || (((((c == 46) && ((at + 1) < end)) && CharIsAscii.isAsciiDigit(this._text.codeUnitAt(at + 1))) && (at > 0)) && CharIsAscii.isAsciiDigit(this._text.codeUnitAt(at - 1)))) {
				at++;
			} else {
				break;
			}
		}
		return at;
	}

	int nameEnd(int at, int end) {
		while ((at < end) && SourceScan.isNameChar(this._text.codeUnitAt(at))) {
			at++;
		}
		return at;
	}

	bool isDigits(int start, int end) {
		bool dot = false;
		for (int i = start; i < end; i++) {
			int c = this._text.codeUnitAt(i);
			if ((((c == 46) && (!dot)) && (i > start)) && ((i + 1) < end)) {
				dot = true;
			} else if (!CharIsAscii.isAsciiDigit(c)) {
				return false;
			}
		}
		return end > start;
	}

	bool isNumeric(int start, int end) {
		int at = start;
		int t22007_p = 0;
		if ((at < end) && (((t22007_p = this._text.codeUnitAt(at)) == 45) || (t22007_p == 43))) {
			at++;
		}
		int digits = 0;
		while ((at < end) && CharIsAscii.isAsciiDigit(this._text.codeUnitAt(at))) {
			at++;
			digits++;
		}
		if ((at < end) && (this._text.codeUnitAt(at) == 46)) {
			at++;
			while ((at < end) && CharIsAscii.isAsciiDigit(this._text.codeUnitAt(at))) {
				at++;
				digits++;
			}
		}
		if (digits == 0) {
			return false;
		}
		while ((at < end) && (CharIsAscii.isAsciiLetter(this._text.codeUnitAt(at)) || (this._text.codeUnitAt(at) == 37))) {
			at++;
		}
		return at == end;
	}

	int stringEnd(int at, int limit, bool escapes) {
		int quote = this._text.codeUnitAt(at);
		for (int i = at + 1; i < limit; i++) {
			int c = this._text.codeUnitAt(i);
			if ((escapes && (quote == 34)) && (c == 92)) {
				i++;
			} else if (c == quote) {
				if (((escapes && (quote == 39)) && ((i + 1) < limit)) && (this._text.codeUnitAt(i + 1) == 39)) {
					i++;
				} else {
					return i + 1;
				}
			}
		}
		return math.min(this.trimEnd(at, this.lineEnd(at)), limit);
	}

	int percent(int at) {
		int lineEnd = this.lineEnd(at);
		if (this.at(at + 2) == 123) {
			for (int i = at + 3; (i + 2) < this._text.length; i++) {
				if (((this._text.codeUnitAt(i) == 125) && (this._text.codeUnitAt(i + 1) == 37)) && (this._text.codeUnitAt(i + 2) == 37)) {
					this.add(2, at, i + 3);
					return i + 3;
				}
			}
			this.add(2, at, this.trimEnd(at, lineEnd));
			return lineEnd;
		}
		this.add(3, at, this.trimEnd(at, lineEnd));
		return lineEnd;
	}

	bool isPercent(int at) {
		return (this.at(at) == 37) && (this.at(at + 1) == 37);
	}

	void lines(int at, int end, SourceTable table) {
		while (at < end) {
			int c = this._text.codeUnitAt(at);
			if ((c == 10) || SourceScan.isSpace(c)) {
				at++;
				continue;
			}
			if (this.isPercent(at)) {
				at = this.percent(at);
				continue;
			}
			int comment = this.blockCommentEnd(at, end, table.blockComments);
			if (comment > at) {
				this.add(3, at, comment);
				at = comment;
				continue;
			}
			if (this.operatorLength(at, table.lineComments) > 0) {
				int lineEnd = math.min(this.lineEnd(at), end);
				this.add(3, at, this.trimEnd(at, lineEnd));
				at = lineEnd;
				continue;
			}
			if (SourceScan.contains(table.quotes, c)) {
				int close = this.stringEnd(at, end, false);
				this.add(10, at, close);
				at = close;
				continue;
			}
			int op = this.operatorLength(at, table.operators);
			if (op > 0) {
				this.add(12, at, at + op);
				at += op;
				continue;
			}
			if ((c == 58) && table.colonText) {
				this.add(13, at, at + 1);
				at = this.label(at + 1, math.min(this.lineEnd(at), end), "\n", "");
				continue;
			}
			int number = this.numberEnd(at, end);
			if (number > at) {
				this.add(11, at, number);
				at = number;
				continue;
			}
			if (SourceScan.isWordChar(c)) {
				int wordEnd = this.wordEnd(at, end);
				if (this.isKeyword(at, wordEnd, table.keywords, table.ignoreCase)) {
					this.add(5, at, wordEnd);
					if (this.isKeyword(at, wordEnd, table.textKeywords, table.ignoreCase)) {
						at = this.textRest(wordEnd, end);
						continue;
					}
				} else if (table.wordsAreIds) {
					this.add(6, at, wordEnd);
				}
				at = wordEnd;
				continue;
			}
			if (SourceScan.contains(table.punctuation, c)) {
				this.add(13, at, at + 1);
			}
			at++;
		}
	}

	int blockCommentEnd(int at, int end, List<String?> pairs) {
		for (int i = 0; (i + 1) < pairs.length; i += 2) {
			if (!this.matches(at, pairs[i]!)) {
				continue;
			}
			for (int p = at + pairs[i]!.length; p < end; p++) {
				if (this.matches(p, pairs[i + 1]!)) {
					return math.min(p + pairs[i + 1]!.length, end);
				}
			}
			return end;
		}
		return at;
	}

	int numberEnd(int at, int end) {
		int p = at;
		while ((p < end) && (CharIsAscii.isAsciiDigit(this._text.codeUnitAt(p)) || ((((this._text.codeUnitAt(p) == 46) && (p > at)) && ((p + 1) < end)) && CharIsAscii.isAsciiDigit(this._text.codeUnitAt(p + 1))))) {
			p++;
		}
		return ((p > at) && ((p >= end) || (!SourceScan.isWordChar(this._text.codeUnitAt(p))))) ? p : at;
	}

	bool isKeyword(int start, int end, List<String?> words, bool ignoreCase) {
		return ignoreCase ? SourceScan.isAnyIgnoreCase(this._text, start, end - start, words) : this.isOneOf(start, end, words);
	}

	static bool isAnyIgnoreCase(String text, int start, int length, List<String?> words) {
		List<String?> t22008_a = words;
		int t22009_o = 0;
		int t22010_n = words.length;
		for (int t22011_i = 0; t22011_i < t22010_n; t22011_i++) {
			String word = t22008_a[t22009_o + t22011_i]!;
			{
				if (word.length != length) {
					continue;
				}
				bool same = true;
				for (int i = 0; (i < length) && same; i++) {
					same = SourceScan.lower(text.codeUnitAt(start + i)) == SourceScan.lower(word.codeUnitAt(i));
				}
				if (same) {
					return true;
				}
			}
		}
		return false;
	}

	static bool startsWith(String text, int start, String word, bool ignoreCase) {
		if ((start + word.length) > text.length) {
			return false;
		}
		for (int i = 0; i < word.length; i++) {
			if (ignoreCase ? (SourceScan.lower(text.codeUnitAt(start + i)) != SourceScan.lower(word.codeUnitAt(i))) : (text.codeUnitAt(start + i) != word.codeUnitAt(i))) {
				return false;
			}
		}
		return true;
	}

	static int lower(int c) {
		return CharIsAscii.isAsciiLetterUpper(c) ? ((c + 32) & 0xFFFF) : c;
	}

	int textRest(int at, int end) {
		int lineEnd = math.min(this.lineEnd(at), end);
		int p = this.skipSpaces(at, lineEnd);
		if ((this.at(p) == 123) && this.matches(at - 8, "accDescr")) {
			return this.accessibility(at);
		}
		if (this.at(p) == 58) {
			this.add(13, p, p + 1);
			p++;
		}
		return this.label(p, lineEnd, "\n", "");
	}

	int operatorLength(int at, List<String?> operators) {
		List<String?> t22012_a = operators;
		int t22013_o = 0;
		int t22014_n = operators.length;
		for (int t22015_i = 0; t22015_i < t22014_n; t22015_i++) {
			String op = t22012_a[t22013_o + t22015_i]!;
			{
				if (this.matches(at, op)) {
					return op.length;
				}
			}
		}
		return 0;
	}

	int declarations(int at, int end, bool commaSeparates) {
		bool inValue = false;
		while (at < end) {
			int c = this._text.codeUnitAt(at);
			if ((c == 10) || SourceScan.isSpace(c)) {
				at++;
				continue;
			}
			if (c == 125) {
				return at;
			}
			if ((c == 59) || ((c == 44) && commaSeparates)) {
				this.add(13, at, at + 1);
				inValue = false;
				at++;
				continue;
			}
			if ((c == 47) && (this.at(at + 1) == 42)) {
				at = this.cssComment(at, end);
				continue;
			}
			if ((c == 34) || (c == 39)) {
				int close = this.stringEnd(at, end, true);
				this.add(10, at, close);
				at = close;
				continue;
			}
			if (!inValue) {
				int nameEnd = this.nameEnd(at, end);
				int colon = this.skipSpaces(nameEnd, end);
				if ((nameEnd > at) && (this.at(colon) == 58)) {
					this.add(8, at, nameEnd);
					this.add(13, colon, colon + 1);
					inValue = true;
					at = colon + 1;
					continue;
				}
			}
			if (((((c == 40) || (c == 41)) || (c == 44)) || (c == 47)) || (c == 58)) {
				this.add(13, at, at + 1);
				at++;
				continue;
			}
			int runEnd = at + 1;
			while (((runEnd < end) && (!SourceScan.isSpace(this._text.codeUnitAt(runEnd)))) && (!SourceScan.contains("\n;}(),/\"'", this._text.codeUnitAt(runEnd)))) {
				runEnd++;
			}
			this.add((c == 33) ? 5 : (this.isNumeric(at, runEnd) ? 11 : 9), at, runEnd);
			at = runEnd;
		}
		return at;
	}

	int cssComment(int at, int end) {
		int close = end;
		for (int i = at + 2; (i + 1) < end; i++) {
			if ((this._text.codeUnitAt(i) == 42) && (this._text.codeUnitAt(i + 1) == 47)) {
				close = i + 2;
				break;
			}
		}
		this.add(3, at, close);
		return close;
	}
}
