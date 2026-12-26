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
		Uint16List t21779_a;
		int t21780_o;
		int t21781_n;
		if (this._idStart >= 0) {
			int t21778_p = this._document.span(this._idStart, this._idLength);
			Uint16List t21775_a = this._document._chars;
			int t21776_o = t21778_p ~/ 67108864;
			int t21777_n = t21778_p % 67108864;
			t21779_a = t21775_a;
			t21780_o = t21776_o;
			t21781_n = t21777_n;
		} else {
			t21779_a = Uint16List.fromList([]);
			t21780_o = 0;
			t21781_n = 0;
		}
		return (t21779_a, t21780_o, t21781_n);
	}

	(Uint16List, int, int) get rootId {
		CssElement root = this;
		CssElement? parent = null;
		while ((parent = root.parent) != null) {
			root = parent!;
		}
		(Uint16List, int, int) t21786_r = root.id;
		Uint16List t21783_a = t21786_r.$1;
		int t21784_o = t21786_r.$2;
		int t21785_n = t21786_r.$3;
		return (t21783_a, t21784_o, t21785_n);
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
		(String, int, int) t21788_t = this._attributes[index];
		int start = t21788_t.$2;
		int length = t21788_t.$3;
		int t21792_p = this._document.span(start, length);
		Uint16List t21789_a = this._document._chars;
		int t21790_o = t21792_p ~/ 67108864;
		int t21791_n = t21792_p % 67108864;
		return (t21789_a, t21790_o, t21791_n);
	}

	(int, int) attributeRange(int index) {
		return (this._attributes[index].$2, this._attributes[index].$3);
	}

	(Uint16List, int, int) class_(int index) {
		int t21796_p = this._document.span(this._classes[index].$1, this._classes[index].$2);
		Uint16List t21793_a = this._document._chars;
		int t21794_o = t21796_p ~/ 67108864;
		int t21795_n = t21796_p % 67108864;
		return (t21793_a, t21794_o, t21795_n);
	}

	bool hasClass(String name) {
		List<(int, int)> t21797_l = this._classes;
		int t21798_n = t21797_l.length;
		for (int t21799_i = 0; t21799_i < t21798_n; t21799_i++) {
			(int, int) t21800_e = t21797_l[t21799_i];
			int start = t21800_e.$1;
			int length = t21800_e.$2;
			{
				int t21804_p = this._document.span(start, length);
				Uint16List t21801_a = this._document._chars;
				int t21802_o = t21804_p ~/ 67108864;
				int t21803_n = t21804_p % 67108864;
				if (CharSpan.sequenceEqual(t21801_a, t21802_o, t21803_n, chars(name), 0, name.length)) {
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
		List<(String, int, int)> t21805_l = this._attributes;
		int t21806_n = t21805_l.length;
		for (int t21807_i = 0; t21807_i < t21806_n; t21807_i++) {
			(String, int, int) t21808_e = t21805_l[t21807_i];
			String key = t21808_e.$1;
			int start = t21808_e.$2;
			int length = t21808_e.$3;
			{
				if (key! == name) {
					int t21812_p = this._document.span(start, length);
					Uint16List? t21809_a = this._document._chars;
					int t21810_o = t21812_p ~/ 67108864;
					int t21811_n = t21812_p % 67108864;
					value_a[0] = t21809_a;
					value_o[0] = t21810_o;
					value_n[0] = t21811_n;
					return true;
				}
			}
		}
		int t21813_o = 0;
		int t21814_n = 0;
		value_a[0] = emptyU16;
		value_o[0] = t21813_o;
		value_n[0] = t21814_n;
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
		List<(String, int, int)> t21815_l = this._attributes;
		int t21816_n = t21815_l.length;
		for (int t21817_i = 0; t21817_i < t21816_n; t21817_i++) {
			(String, int, int) t21818_e = t21815_l[t21817_i];
			String key = t21818_e.$1;
			int start = t21818_e.$2;
			int length = t21818_e.$3;
			{
				if (key! == "id") {
					int t21819_d = start;
					int t21820_d = length;
					this._idStart = t21819_d;
					this._idLength = t21820_d;
				} else if (key! == "class") {
					int text_p = this._document.span(start, length);
					Uint16List text_a = this._document._chars;
					int text_o = text_p ~/ 67108864;
					int text_n = text_p % 67108864;
					int at = 0;
					while (at < text_n) {
						int t21821_p;
						while ((at < text_n) && ((((((t21821_p = text_a[text_o + at]) == 32) || (t21821_p == 9)) || (t21821_p == 10)) || (t21821_p == 13)) || (t21821_p == 12))) {
							at++;
						}
						int from = at;
						int t21822_p;
						while ((at < text_n) && (!((((((t21822_p = text_a[text_o + at]) == 32) || (t21822_p == 9)) || (t21822_p == 10)) || (t21822_p == 13)) || (t21822_p == 12)))) {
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
		List<CssElement> t21823_l = this._children;
		int t21824_n = t21823_l.length;
		for (int t21825_i = 0; t21825_i < t21824_n; t21825_i++) {
			CssElement child = t21823_l[t21825_i];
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
		List<(String, int, int)> t21827_l = this._attributes;
		int t21828_n = t21827_l.length;
		for (int t21829_i = 0; t21829_i < t21828_n; t21829_i++) {
			(String, int, int) t21830_e = t21827_l[t21829_i];
			int start = t21830_e.$2;
			int length = t21830_e.$3;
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
