// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CssElement {
	late final CssDocument _document;
	final List<CssElement> _children = <CssElement>[];
	final List<(String, int, int)> _attributes = <(String, int, int)>[];
	final List<(int, int)> _classes = <(int, int)>[];
	int _idStart = -1;
	int _idLength = 0;
	int _valuesStart = 0;
	String name = "";
	CssElement? parent = null;
	int index = 0;
	int typeIndex = 0;
	ComputedStyle? style = null;
	bool ownsStyle = false;

	CssElement.ofStringCssElement(String name, CssElement? parent) {
		this.initOfCssDocument((parent == null) ? (CssDocument()) : parent!._document);
		this.start(name, parent);
	}

	CssElement.ofCssDocument(CssDocument document) {
		this.initOfCssDocument(document);
	}

	CssDocument get document {
		return this._document;
	}

	int get attributeCount {
		return this._attributes.length;
	}

	bool get hasId {
		return this._idStart >= 0;
	}

	(Uint16List, int, int) get id {
		Uint16List t20833_a;
		int t20834_o;
		int t20835_n;
		if (this._idStart >= 0) {
			int t20832_p = this._document.span(this._idStart, this._idLength);
			Uint16List t20829_a = this._document._chars;
			int t20830_o = t20832_p ~/ 67108864;
			int t20831_n = t20832_p % 67108864;
			t20833_a = t20829_a;
			t20834_o = t20830_o;
			t20835_n = t20831_n;
		} else {
			t20833_a = Uint16List.fromList([]);
			t20834_o = 0;
			t20835_n = 0;
		}
		return (t20833_a, t20834_o, t20835_n);
	}

	(Uint16List, int, int) get rootId {
		CssElement root = this;
		CssElement? parent = null;
		while ((parent = root.parent) != null) {
			root = parent!;
		}
		(Uint16List, int, int) t20840_r = root.id;
		Uint16List t20837_a = t20840_r.$1;
		int t20838_o = t20840_r.$2;
		int t20839_n = t20840_r.$3;
		return (t20837_a, t20838_o, t20839_n);
	}

	int get classCount {
		return this._classes.length;
	}

	CssElement? previousSibling(int steps) {
		CssElement? parent = null;
		return (((parent = this.parent) != null) && ((this.index - steps) >= 0)) ? parent!._children[this.index - steps] : null;
	}

	String attributeName(int index) {
		return this._attributes[index].$1;
	}

	(Uint16List, int, int) attributeValue(int index) {
		(String, int, int) t20842_t = this._attributes[index];
		int start = t20842_t.$2;
		int length = t20842_t.$3;
		int t20846_p = this._document.span(start, length);
		Uint16List t20843_a = this._document._chars;
		int t20844_o = t20846_p ~/ 67108864;
		int t20845_n = t20846_p % 67108864;
		return (t20843_a, t20844_o, t20845_n);
	}

	(int, int) attributeRange(int index) {
		return (this._attributes[index].$2, this._attributes[index].$3);
	}

	(Uint16List, int, int) class_(int index) {
		int t20850_p = this._document.span(this._classes[index].$1, this._classes[index].$2);
		Uint16List t20847_a = this._document._chars;
		int t20848_o = t20850_p ~/ 67108864;
		int t20849_n = t20850_p % 67108864;
		return (t20847_a, t20848_o, t20849_n);
	}

	bool hasClass(String name) {
		List<(int, int)> t20851_l = this._classes;
		int t20852_n = t20851_l.length;
		for (int t20853_i = 0; t20853_i < t20852_n; t20853_i++) {
			(int, int) t20854_e = t20851_l[t20853_i];
			int start = t20854_e.$1;
			int length = t20854_e.$2;
			{
				int t20858_p = this._document.span(start, length);
				Uint16List t20855_a = this._document._chars;
				int t20856_o = t20858_p ~/ 67108864;
				int t20857_n = t20858_p % 67108864;
				if (CharSpan.sequenceEqual(t20855_a, t20856_o, t20857_n, chars(name), 0, name.length)) {
					return true;
				}
			}
		}
		return false;
	}

	void add(String name, Uint16List value_a, int value_o, int value_n) {
		this._attributes.add((name, this._document.append(value_a, value_o, value_n), value_n));
	}

	bool tryAttribute(String name, List<Uint16List?> value_a, Int32List value_o, Int32List value_n) {
		List<(String, int, int)> t20859_l = this._attributes;
		int t20860_n = t20859_l.length;
		for (int t20861_i = 0; t20861_i < t20860_n; t20861_i++) {
			(String, int, int) t20862_e = t20859_l[t20861_i];
			String key = t20862_e.$1;
			int start = t20862_e.$2;
			int length = t20862_e.$3;
			{
				if (key! == name) {
					int t20866_p = this._document.span(start, length);
					Uint16List? t20863_a = this._document._chars;
					int t20864_o = t20866_p ~/ 67108864;
					int t20865_n = t20866_p % 67108864;
					value_a[0] = t20863_a;
					value_o[0] = t20864_o;
					value_n[0] = t20865_n;
					return true;
				}
			}
		}
		int t20867_o = 0;
		int t20868_n = 0;
		value_a[0] = emptyU16;
		value_o[0] = t20867_o;
		value_n[0] = t20868_n;
		return false;
	}

	bool hasAttribute(String name) {
		return this.tryAttribute(name, List<Uint16List?>.filled(1, null), Int32List(1), Int32List(1));
	}

	String? attributeText(String name) {
		List<Uint16List?> value_a = List<Uint16List?>.filled(1, null);
		Int32List value_o = Int32List(1);
		Int32List value_n = Int32List(1);
		return this.tryAttribute(name, value_a, value_o, value_n) ? (String.fromCharCodes(value_a[0]!, value_o[0], value_o[0] + value_n[0])) : null;
	}

	void complete() {
		List<(String, int, int)> t20869_l = this._attributes;
		int t20870_n = t20869_l.length;
		for (int t20871_i = 0; t20871_i < t20870_n; t20871_i++) {
			(String, int, int) t20872_e = t20869_l[t20871_i];
			String key = t20872_e.$1;
			int start = t20872_e.$2;
			int length = t20872_e.$3;
			{
				if (key! == "id") {
					int t20873_d = start;
					int t20874_d = length;
					this._idStart = t20873_d;
					this._idLength = t20874_d;
				} else if (key! == "class") {
					int text_p = this._document.span(start, length);
					Uint16List text_a = this._document._chars;
					int text_o = text_p ~/ 67108864;
					int text_n = text_p % 67108864;
					int at = 0;
					while (at < text_n) {
						int t20875_p;
						while ((at < text_n) && ((((((t20875_p = text_a[text_o + at]) == 32) || (t20875_p == 9)) || (t20875_p == 10)) || (t20875_p == 13)) || (t20875_p == 12))) {
							at++;
						}
						int from = at;
						int t20876_p;
						while ((at < text_n) && (!((((((t20876_p = text_a[text_o + at]) == 32) || (t20876_p == 9)) || (t20876_p == 10)) || (t20876_p == 13)) || (t20876_p == 12)))) {
							at++;
						}
						if (at > from) {
							this._classes.add((start + from, at - from));
						}
					}
				}
			}
		}
	}

	void end() {
		List<CssElement> t20877_l = this._children;
		int t20878_n = t20877_l.length;
		for (int t20879_i = 0; t20879_i < t20878_n; t20879_i++) {
			CssElement child = t20877_l[t20879_i];
			{
				this._document.freeCssElement(child);
			}
		}
		this._children.clear();
		this._document.truncate(this.valuesEnd());
		ComputedStyle? style = null;
		if (this.ownsStyle && ((style = this.style) != null)) {
			this._document.freeComputedStyle(style!);
		}
		this.style = null;
		this.ownsStyle = false;
	}

	void start(String name, CssElement? parent) {
		this.name = name;
		this.parent = parent;
		this.index = 0;
		this.typeIndex = 1;
		this.style = null;
		this.ownsStyle = false;
		this._attributes.clear();
		this._classes.clear();
		this._children.clear();
		this._idStart = -1;
		this._idLength = 0;
		this._valuesStart = this._document.length;
		if (parent == null) {
			return;
		}
		List<CssElement> siblings = parent!._children;
		this.index = siblings.length;
		for (int i = siblings.length - 1; i >= 0; i--) {
			if (siblings[i].name == name) {
				this.typeIndex = siblings[i].typeIndex + 1;
				break;
			}
		}
		siblings.add(this);
	}

	int valuesEnd() {
		int end = this._valuesStart;
		List<(String, int, int)> t20881_l = this._attributes;
		int t20882_n = t20881_l.length;
		for (int t20883_i = 0; t20883_i < t20882_n; t20883_i++) {
			(String, int, int) t20884_e = t20881_l[t20883_i];
			int start = t20884_e.$2;
			int length = t20884_e.$3;
			{
				end = math.max(end, start + length);
			}
		}
		return end;
	}

	void initOfCssDocument(CssDocument document) {
		this._document = document;
	}
}
