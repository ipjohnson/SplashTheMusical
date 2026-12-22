// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ResolvedAttributes {
	late CssDocument document;
	final List<(String, int, int)> _items = <(String, int, int)>[];

	ResolvedAttributes(CssDocument document) {
		this.document = document;
	}

	int get count {
		return this._items.length;
	}

	String name(int index) {
		return this._items[index].$1;
	}

	(Uint16List, int, int) value(int index) {
		int t21101_p = this.document.span(this._items[index].$2, this._items[index].$3);
		Uint16List t21098_a = this.document._chars;
		int t21099_o = t21101_p ~/ 67108864;
		int t21100_n = t21101_p % 67108864;
		return (t21098_a, t21099_o, t21100_n);
	}

	void clear() {
		this._items.clear();
	}

	void addStringCharSpan(String name, Uint16List value_a, int value_o, int value_n) {
		this._items.add((name, this.document.append(value_a, value_o, value_n), value_n));
	}

	void addStringTupleIntInt(String name, (int, int) range) {
		this._items.add((name, range.$1, range.$2));
	}

	void addNumber(String name, double value) {
		int start = this.document.length;
		this._items.add((name, this.document.appendNumber(value), this.document.length - start));
	}

	void addTranslate(double x, double y) {
		int text_n = 76;
		int text_o = stack.allocU16(text_n);
		Uint16List text_a = stack.u16;
		final text_ma = text_a;
		final text_mo = text_o;
		try {
			text_a.setRange(text_o, text_o + 10, chars("translate("), 0);
			int at = 10;
			at += JsNumber.format(x, text_a, text_o + at, text_n - at);
			text_a[text_o + (at++)] = 44;
			at += JsNumber.format(y, text_a, text_o + at, text_n - at);
			text_a[text_o + (at++)] = 41;
			this.addStringCharSpan("transform", text_a, text_o, at);
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}

	bool tryGet(String name, List<Uint16List?> value_a, Int32List value_o, Int32List value_n) {
		List<(String, int, int)> t21102_l = this._items;
		int t21103_n = t21102_l.length;
		for (int t21104_i = 0; t21104_i < t21103_n; t21104_i++) {
			(String, int, int) t21105_e = t21102_l[t21104_i];
			String key = t21105_e.$1;
			int start = t21105_e.$2;
			int length = t21105_e.$3;
			{
				if (key! == name) {
					int t21109_p = this.document.span(start, length);
					Uint16List? t21106_a = this.document._chars;
					int t21107_o = t21109_p ~/ 67108864;
					int t21108_n = t21109_p % 67108864;
					value_a[0] = t21106_a;
					value_o[0] = t21107_o;
					value_n[0] = t21108_n;
					return true;
				}
			}
		}
		int t21110_o = 0;
		int t21111_n = 0;
		value_a[0] = emptyU16;
		value_o[0] = t21110_o;
		value_n[0] = t21111_n;
		return false;
	}

	(double, double, double, double)? viewBox() {
		List<Uint16List?> box_a = List<Uint16List?>.filled(1, null);
		Int32List box_o = Int32List(1);
		Int32List box_n = Int32List(1);
		if (!this.tryGet("viewBox", box_a, box_o, box_n)) {
			return null;
		}
		int numbers_n = 4;
		int numbers_o = stack.allocF64(numbers_n);
		Float64List numbers_a = stack.f64;
		final numbers_ma = numbers_a;
		final numbers_mo = numbers_o;
		try {
			Int32List at = Int32List(1);
			at[0] = 0;
			for (int count = 0; count < 4; count++) {
				ResolvedAttributes.skipSeparators(box_a[0]!, box_o[0], box_n[0], at);
				int t21112_b = numbers_o + count;
				Float64List t21113_r = Float64List(1);
				t21113_r[0] = numbers_a[t21112_b];
				bool t21114_v;
				try {
					t21114_v = Affine.tryNumber(box_a[0]!, box_o[0], box_n[0], at, t21113_r);
				} finally {
					numbers_a[t21112_b] = t21113_r[0];
				}
				if (!t21114_v) {
					return null;
				}
			}
			return (numbers_a[numbers_o], numbers_a[numbers_o + 1], numbers_a[numbers_o + 2], numbers_a[numbers_o + 3]);
		} finally {
			stack.freeF64(numbers_ma, numbers_mo);
		}
	}

	void sizeToViewBox() {
		int index = this.indexOf("viewBox");
		if (index < 0) {
			return;
		}
		(String, int, int) t21116_t = this._items[index];
		int start = t21116_t.$2;
		int length = t21116_t.$3;
		int box_p = this.document.span(start, length);
		Uint16List box_a = this.document._chars;
		int box_o = box_p ~/ 67108864;
		int box_n = box_p % 67108864;
		Int32List at = Int32List(1);
		at[0] = 0;
		int starts_n = 4;
		int starts_o = stack.allocI32(starts_n);
		Int32List starts_a = stack.i32;
		final starts_ma = starts_a;
		final starts_mo = starts_o;
		try {
			int ends_n = 4;
			int ends_o = stack.allocI32(ends_n);
			Int32List ends_a = stack.i32;
			final ends_ma = ends_a;
			final ends_mo = ends_o;
			try {
				for (int count = 0; count < 4; count++) {
					ResolvedAttributes.skipSeparators(box_a, box_o, box_n, at);
					starts_a[starts_o + count] = at[0];
					Float64List number = Float64List(1);
					if ((!Affine.tryNumber(box_a, box_o, box_n, at, number)) || ((count >= 2) && (number[0] < 0.0))) {
						return;
					}
					ends_a[ends_o + count] = at[0];
				}
				this.set("width", start + starts_a[starts_o + 2], ends_a[ends_o + 2] - starts_a[starts_o + 2]);
				this.set("height", start + starts_a[starts_o + 3], ends_a[ends_o + 3] - starts_a[starts_o + 3]);
			} finally {
				stack.freeI32(ends_ma, ends_mo);
			}
		} finally {
			stack.freeI32(starts_ma, starts_mo);
		}
	}

	void remove(String first, String second, String third) {
		for (int i = this._items.length - 1; i >= 0; i--) {
			if (((this._items[i].$1 == first) || (this._items[i].$1 == second)) || (this._items[i].$1 == third)) {
				this._items.removeAt(i);
			}
		}
	}

	int indexOf(String name) {
		for (int i = 0; i < this._items.length; i++) {
			if (this._items[i].$1 == name) {
				return i;
			}
		}
		return -1;
	}

	void set(String name, int start, int length) {
		int index = this.indexOf(name);
		if (index >= 0) {
			this._items[index] = (name, start, length);
		} else {
			this._items.insert(this.indexOf("viewBox"), (name, start, length));
		}
	}

	static void skipSeparators(Uint16List text_a, int text_o, int text_n, Int32List at) {
		while ((at[0] < text_n) && (CharIsWhiteSpace.isWhiteSpace(text_a[text_o + at[0]]) || (text_a[text_o + at[0]] == 44))) {
			at[0]++;
		}
	}
}
