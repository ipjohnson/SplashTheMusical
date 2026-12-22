// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SvgMarkupReader {
	late final String _s;
	bool _preserveWhitespace = false;
	final List<(String, String)> _bindings = <(String, String)>[("xml", "http://www.w3.org/XML/1998/namespace")];
	int _i = 0;

	SvgMarkupReader(String source, bool preserveWhitespace) {
		this._s = source;
		this._preserveWhitespace = preserveWhitespace;
	}

	MarkupDocument readDocument() {
		this.checkCharacters();
		bool hasDeclaration = false;
		if ((this.startsWith("<?xml") && (this._s.length > 5)) && SvgMarkupReader.isWhitespace(this._s.codeUnitAt(5))) {
			this.readDeclaration();
			hasDeclaration = true;
		}
		List<MarkupNode> nodes = <MarkupNode>[];
		MarkupNode? root = null;
		while (true) {
			this.skipWhitespace();
			if (this._i >= this._s.length) {
				break;
			}
			if (this.startsWith("<!--")) {
				nodes.add(this.readComment());
			} else if (this.startsWith("<?")) {
				nodes.add(this.readProcessingInstruction());
			} else if ((((root == null) && (this._s.codeUnitAt(this._i) == 60)) && (!this.startsWith("<!"))) && (!this.startsWith("</"))) {
				root = this.readElement();
				nodes.add(root!);
			} else {
				throw SvgMarkupMarkupException();
			}
		}
		return (root == null) ? (throw SvgMarkupMarkupException()) : (MarkupDocument(hasDeclaration, nodes, root!));
	}

	void checkCharacters() {
		for (int i = 0; i < this._s.length; i++) {
			int c = this._s.codeUnitAt(i);
			if (CharSurrogate.isHighSurrogate(c)) {
				if (((i + 1) >= this._s.length) || (!CharSurrogate.isLowSurrogate(this._s.codeUnitAt(i + 1)))) {
					throw SvgMarkupMarkupException();
				}
				i++;
			} else if (!SvgMarkupReader.isChar(c)) {
				throw SvgMarkupMarkupException();
			}
		}
	}

	static bool isChar(int c) {
		return ((((c == 9) || (c == 10)) || (c == 13)) || ((c >= 32) && (c <= 55295))) || ((c >= 57344) && (c <= 65533));
	}

	static bool isWhitespace(int c) {
		return (((c == 32) || (c == 9)) || (c == 13)) || (c == 10);
	}

	bool startsWith(String text) {
		return CharSpan.startsWithCharSpanCharSpan(chars(this._s), this._i, this._s.length - this._i, chars(text), 0, text.length);
	}

	bool skipWhitespace() {
		int start = this._i;
		while ((this._i < this._s.length) && SvgMarkupReader.isWhitespace(this._s.codeUnitAt(this._i))) {
			this._i++;
		}
		return this._i > start;
	}

	void expect(String text) {
		if (!this.startsWith(text)) {
			throw SvgMarkupMarkupException();
		}
		this._i += text.length;
	}

	void readDeclaration() {
		this._i = 5;
		this.skipWhitespace();
		if (this.readPseudoAttribute("version") != "1.0") {
			throw SvgMarkupMarkupException();
		}
		bool space = this.skipWhitespace();
		if (space && this.startsWith("encoding")) {
			String encoding = this.readPseudoAttribute("encoding");
			if (!(StringIgnoreCase.equalsIgnoreCase(encoding, "utf-8") || StringIgnoreCase.equalsIgnoreCase(encoding, "utf-16"))) {
				throw SvgMarkupMarkupException();
			}
			space = this.skipWhitespace();
		}
		if (space && this.startsWith("standalone")) {
			String t21314_p;
			if (!(((t21314_p = this.readPseudoAttribute("standalone")) == "yes") || (t21314_p == "no"))) {
				throw SvgMarkupMarkupException();
			}
			this.skipWhitespace();
		}
		this.expect("?>");
	}

	String readPseudoAttribute(String name) {
		this.expect(name);
		this.skipWhitespace();
		this.expect("=");
		this.skipWhitespace();
		int t21315_p = 0;
		if ((this._i >= this._s.length) || (!(((t21315_p = this._s.codeUnitAt(this._i)) == 34) || (t21315_p == 39)))) {
			throw SvgMarkupMarkupException();
		}
		int quote = this._s.codeUnitAt(this._i++);
		int end = this._s.indexOf(String.fromCharCode(quote), this._i);
		if (end < 0) {
			throw SvgMarkupMarkupException();
		}
		String value = this._s.substring(this._i, end);
		this._i = end + 1;
		return value;
	}

	MarkupNode readComment() {
		this._i += 4;
		int end = this._s.indexOf("--", this._i);
		if (((end < 0) || ((end + 2) >= this._s.length)) || (this._s.codeUnitAt(end + 2) != 62)) {
			throw SvgMarkupMarkupException();
		}
		MarkupNode node = MarkupNode.leaf(3, SvgMarkupReader.normalize(chars(this._s), this._i, end - this._i));
		this._i = end + 3;
		return node;
	}

	MarkupNode readProcessingInstruction() {
		this._i += 2;
		String target = this.readName(false);
		if (StringIgnoreCase.equalsIgnoreCase(target, "xml")) {
			throw SvgMarkupMarkupException();
		}
		if ((!this.startsWith("?>")) && (!this.skipWhitespace())) {
			throw SvgMarkupMarkupException();
		}
		int end = this._s.indexOf("?>", this._i);
		if (end < 0) {
			throw SvgMarkupMarkupException();
		}
		this._i = end + 2;
		return MarkupNode.leaf(4, target);
	}

	static bool isNameStart(int c) {
		return (((c >= 97) && (c <= 122)) || ((c >= 65) && (c <= 90))) || (c == 95);
	}

	static bool isNameChar(int c) {
		return SvgMarkupReader.isNameStart(c) || ((((c >= 48) && (c <= 57)) || (c == 45)) || (c == 46));
	}

	String readName(bool allowColon) {
		int start = this._i;
		this.readNcName();
		if ((allowColon && (this._i < this._s.length)) && (this._s.codeUnitAt(this._i) == 58)) {
			this._i++;
			this.readNcName();
		}
		return this._s.substring(start, this._i);
	}

	void readNcName() {
		if ((this._i >= this._s.length) || (!SvgMarkupReader.isNameStart(this._s.codeUnitAt(this._i)))) {
			throw SvgMarkupMarkupException();
		}
		while ((this._i < this._s.length) && SvgMarkupReader.isNameChar(this._s.codeUnitAt(this._i))) {
			this._i++;
		}
	}

	static (String, String) split(String name) {
		int colon = name.indexOf(String.fromCharCode(58));
		return (colon < 0) ? ("", name) : (name.substring(0, colon), name.substring(colon + 1, name.length));
	}

	String lookup(String prefix) {
		for (int i = this._bindings.length - 1; i >= 0; i--) {
			if (this._bindings[i].$1 == prefix) {
				return this._bindings[i].$2;
			}
		}
		return (prefix.length == 0) ? "" : (throw SvgMarkupMarkupException());
	}

	MarkupNode readElement() {
		Stack<(MarkupNode, String, int)> open = Stack<(MarkupNode, String, int)>();
		(MarkupNode, String, int, bool) t21317_t = this.readStartTag();
		MarkupNode? root = t21317_t.$1;
		String? rootName = t21317_t.$2;
		int rootBindings = t21317_t.$3;
		bool rootEmpty = t21317_t.$4;
		if (rootEmpty) {
			ListMembers.removeRange<(String, String)>(this._bindings, rootBindings, this._bindings.length - rootBindings);
			return root!;
		}
		open.push((root!, rootName!, rootBindings));
		while (open.count > 0) {
			(MarkupNode, String, int) t21318_t = open.peek();
			MarkupNode? parent = t21318_t.$1;
			String? parentName = t21318_t.$2;
			int parentBindings = t21318_t.$3;
			if (this._i >= this._s.length) {
				throw SvgMarkupMarkupException();
			}
			if (this.startsWith("</")) {
				this._i += 2;
				if (this.readName(true) != parentName!) {
					throw SvgMarkupMarkupException();
				}
				this.skipWhitespace();
				this.expect(">");
				ListMembers.removeRange<(String, String)>(this._bindings, parentBindings, this._bindings.length - parentBindings);
				open.pop();
			} else if (this.startsWith("<!--")) {
				parent!.add(this.readComment());
			} else if (this.startsWith("<![CDATA[")) {
				this._i += 9;
				int end = this._s.indexOf("]]>", this._i);
				if (end < 0) {
					throw SvgMarkupMarkupException();
				}
				parent!.add(MarkupNode.leaf(2, SvgMarkupReader.normalize(chars(this._s), this._i, end - this._i)));
				this._i = end + 3;
			} else if (this.startsWith("<?")) {
				parent!.add(this.readProcessingInstruction());
			} else if (this.startsWith("<!")) {
				throw SvgMarkupMarkupException();
			} else if (this._s.codeUnitAt(this._i) == 60) {
				(MarkupNode, String, int, bool) t21319_t = this.readStartTag();
				MarkupNode? child = t21319_t.$1;
				String? name = t21319_t.$2;
				int bindings = t21319_t.$3;
				bool empty = t21319_t.$4;
				parent!.add(child!);
				if (empty) {
					ListMembers.removeRange<(String, String)>(this._bindings, bindings, this._bindings.length - bindings);
				} else {
					open.push((child!, name!, bindings));
				}
			} else {
				String text = this.readText();
				if (this._preserveWhitespace || (!((StringTrim.trimStringCharSpan(text, Uint16List.fromList([32, 9, 13, 10]), 0, 4) ?? "").isEmpty))) {
					parent!.add(MarkupNode.leaf(1, text));
				}
			}
		}
		return root!;
	}

	(MarkupNode, String, int, bool) readStartTag() {
		this._i++;
		String name = this.readName(true);
		List<SvgMarkupRawAttribute> raw = <SvgMarkupRawAttribute>[];
		bool empty;
		while (true) {
			bool space = this.skipWhitespace();
			if (this.startsWith("/>")) {
				this._i += 2;
				empty = true;
				break;
			}
			if (this.startsWith(">")) {
				this._i++;
				empty = false;
				break;
			}
			if (!space) {
				throw SvgMarkupMarkupException();
			}
			String attributeName = this.readName(true);
			this.skipWhitespace();
			this.expect("=");
			this.skipWhitespace();
			(String, String) t21320_t = SvgMarkupReader.split(attributeName);
			String? prefix = t21320_t.$1;
			String? local = t21320_t.$2;
			List<SvgMarkupRawAttribute> t21321_l = raw;
			int t21322_n = t21321_l.length;
			for (int t21323_i = 0; t21323_i < t21322_n; t21323_i++) {
				SvgMarkupRawAttribute other = t21321_l[t21323_i];
				{
					if ((other.prefix == prefix!) && (other.localName == local!)) {
						throw SvgMarkupMarkupException();
					}
				}
			}
			raw.add(SvgMarkupRawAttribute.ofStringStringString(prefix!, local!, this.readAttributeValue()));
		}
		int bindings = this._bindings.length;
		List<SvgMarkupRawAttribute> t21324_l = raw;
		int t21325_n = t21324_l.length;
		for (int t21326_i = 0; t21326_i < t21325_n; t21326_i++) {
			SvgMarkupRawAttribute attribute = t21324_l[t21326_i];
			{
				if ((attribute.prefix.length == 0) && (attribute.localName == "xmlns")) {
					String t21327_p;
					if (((t21327_p = attribute.value) == "http://www.w3.org/XML/1998/namespace") || (t21327_p == "http://www.w3.org/2000/xmlns/")) {
						throw SvgMarkupMarkupException();
					}
					this._bindings.add(("", attribute.value));
				} else if (attribute.prefix == "xmlns") {
					String t21328_s;
					String t21329_p;
					bool valid = ((t21328_s = attribute.localName) == "xmlns") ? false : ((t21328_s == "xml") ? (attribute.value == "http://www.w3.org/XML/1998/namespace") : ((attribute.value.length > 0) && (!(((t21329_p = attribute.value) == "http://www.w3.org/XML/1998/namespace") || (t21329_p == "http://www.w3.org/2000/xmlns/")))));
					if (!valid) {
						throw SvgMarkupMarkupException();
					}
					this._bindings.add((attribute.localName, attribute.value));
				}
			}
		}
		(String, String) t21330_t = SvgMarkupReader.split(name);
		String? elementPrefix = t21330_t.$1;
		String? elementLocal = t21330_t.$2;
		if (elementPrefix! == "xmlns") {
			throw SvgMarkupMarkupException();
		}
		MarkupNode node = MarkupNode.element(elementLocal!, this.lookup(elementPrefix!));
		List<SvgMarkupRawAttribute> t21331_l = raw;
		int t21332_n = t21331_l.length;
		for (int t21333_i = 0; t21333_i < t21332_n; t21333_i++) {
			SvgMarkupRawAttribute attribute = t21331_l[t21333_i];
			{
				MarkupAttribute resolved;
				if ((attribute.prefix.length == 0) && (attribute.localName == "xmlns")) {
					resolved = MarkupAttribute("", "xmlns", "http://www.w3.org/2000/xmlns/", attribute.value, true);
				} else if (attribute.prefix == "xmlns") {
					resolved = MarkupAttribute("xmlns", attribute.localName, "http://www.w3.org/2000/xmlns/", attribute.value, true);
				} else {
					String namespaceName = (attribute.prefix.length == 0) ? "" : this.lookup(attribute.prefix);
					List<MarkupAttribute> t21334_l = node.attributes;
					int t21335_n = t21334_l.length;
					for (int t21336_i = 0; t21336_i < t21335_n; t21336_i++) {
						MarkupAttribute other = t21334_l[t21336_i];
						{
							if (((!other.isNamespaceDeclaration) && (other.namespaceName == namespaceName)) && (other.localName == attribute.localName)) {
								throw SvgMarkupMarkupException();
							}
						}
					}
					resolved = MarkupAttribute(attribute.prefix, attribute.localName, namespaceName, attribute.value, false);
				}
				node.attributes.add(resolved);
			}
		}
		return (node, name, bindings, empty);
	}

	String readAttributeValue() {
		int t21337_p = 0;
		if ((this._i >= this._s.length) || (!(((t21337_p = this._s.codeUnitAt(this._i)) == 34) || (t21337_p == 39)))) {
			throw SvgMarkupMarkupException();
		}
		int quote = this._s.codeUnitAt(this._i++);
		StringBuffer builder = StringBuffer();
		while (true) {
			if (this._i >= this._s.length) {
				throw SvgMarkupMarkupException();
			}
			int c = this._s.codeUnitAt(this._i);
			if (c == quote) {
				this._i++;
				return builder.toString();
			}
			if (c == 60) {
				throw SvgMarkupMarkupException();
			} else if (c == 38) {
				this.readReference(builder);
			} else if (c == 13) {
				(builder..writeCharCode(32));
				this._i += (((this._i + 1) < this._s.length) && (this._s.codeUnitAt(this._i + 1) == 10)) ? 2 : 1;
			} else if ((c == 9) || (c == 10)) {
				(builder..writeCharCode(32));
				this._i++;
			} else {
				(builder..writeCharCode(c));
				this._i++;
			}
		}
	}

	String readText() {
		StringBuffer builder = StringBuffer();
		while ((this._i < this._s.length) && (this._s.codeUnitAt(this._i) != 60)) {
			int c = this._s.codeUnitAt(this._i);
			if (c == 38) {
				this.readReference(builder);
			} else if (c == 13) {
				(builder..writeCharCode(10));
				this._i += (((this._i + 1) < this._s.length) && (this._s.codeUnitAt(this._i + 1) == 10)) ? 2 : 1;
			} else if ((((c == 62) && (this._i >= 2)) && (this._s.codeUnitAt(this._i - 1) == 93)) && (this._s.codeUnitAt(this._i - 2) == 93)) {
				throw SvgMarkupMarkupException();
			} else {
				(builder..writeCharCode(c));
				this._i++;
			}
		}
		return builder.toString();
	}

	void readReference(StringBuffer builder) {
		int end = this._s.indexOf(String.fromCharCode(59), this._i);
		if (end < 0) {
			throw SvgMarkupMarkupException();
		}
		Uint16List name_a = chars(this._s);
		int name_o = this._i + 1;
		int name_n = (end - this._i) - 1;
		this._i = end + 1;
		if (CharSpan.isText(name_a, name_o, name_n, "lt")) {
			(builder..writeCharCode(60));
			return;
		} else if (CharSpan.isText(name_a, name_o, name_n, "gt")) {
			(builder..writeCharCode(62));
			return;
		} else if (CharSpan.isText(name_a, name_o, name_n, "amp")) {
			(builder..writeCharCode(38));
			return;
		} else if (CharSpan.isText(name_a, name_o, name_n, "apos")) {
			(builder..writeCharCode(39));
			return;
		} else if (CharSpan.isText(name_a, name_o, name_n, "quot")) {
			(builder..writeCharCode(34));
			return;
		}
		if ((name_n < 2) || (name_a[name_o] != 35)) {
			throw SvgMarkupMarkupException();
		}
		bool hex = name_a[name_o + 1] == 120;
		Uint16List digits_a = name_a;
		int digits_o = hex ? (name_o + 2) : (name_o + 1);
		int digits_n = hex ? (name_n - 2) : (name_n - 1);
		int t21338_p;
		if (((t21338_p = digits_n) == 0) || (t21338_p > 8)) {
			throw SvgMarkupMarkupException();
		}
		int code = 0;
		Uint16List t21339_a = digits_a;
		int t21340_o = digits_o;
		int t21341_n = digits_n;
		for (int t21342_i = 0; t21342_i < t21341_n; t21342_i++) {
			int d = t21339_a[t21340_o + t21342_i];
			{
				int value = ((d >= 48) && (d <= 57)) ? (d - 48) : ((((d >= 97) && (d <= 102)) && hex) ? ((d - 97) + 10) : ((((d >= 65) && (d <= 70)) && hex) ? ((d - 65) + 10) : (throw SvgMarkupMarkupException())));
				code = (code * (hex ? 16 : 10)) + value;
			}
		}
		if (code > 65535) {
			if (code > 1114111) {
				throw SvgMarkupMarkupException();
			}
			(builder..write(CharSurrogate.convertFromUtf32(code) ?? ""));
		} else if (SvgMarkupReader.isChar(code & 0xFFFF) && (!CharSurrogate.isSurrogate(code & 0xFFFF))) {
			(builder..writeCharCode(code & 0xFFFF));
		} else {
			throw SvgMarkupMarkupException();
		}
	}

	static String normalize(Uint16List text_a, int text_o, int text_n) {
		if (!CharSpan.containsCharSpanChar(text_a, text_o, text_n, 13)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		StringBuffer builder = StringBuffer();
		for (int i = 0; i < text_n; i++) {
			if (text_a[text_o + i] == 13) {
				(builder..writeCharCode(10));
				if (((i + 1) < text_n) && (text_a[text_o + (i + 1)] == 10)) {
					i++;
				}
			} else {
				(builder..writeCharCode(text_a[text_o + i]));
			}
		}
		return builder.toString();
	}
}
