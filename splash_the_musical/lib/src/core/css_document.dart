// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CssDocument {
	final Stack<CssElement> _freeElements = Stack<CssElement>();
	final Stack<ComputedStyle> _freeStyles = Stack<ComputedStyle>();
	Uint16List _chars = Uint16List(1024);
	int length = 0;

	int get retainedBytes {
		return (((this._chars.length) * 2) + ((this._freeElements.count) * 160)) + ((this._freeStyles.count) * 200);
	}

	int append(Uint16List text_a, int text_o, int text_n) {
		int start = this.length;
		int room_p = this.room(text_n);
		Uint16List room_a = this._chars;
		int room_o = room_p ~/ 67108864;
		int room_n = room_p % 67108864;
		Int32List offset = Int32List(1);
		if ((!CharSpan.overlapsCharArrayIntIntCharArrayIntIntOutInt(text_a, text_o, text_n, room_a, room_o, room_n, offset)) || (offset[0] != 0)) {
			room_a.setRange(room_o, room_o + text_n, text_a, text_o);
		}
		this.length += text_n;
		return start;
	}

	int room(int length) {
		if ((this.length + length) > this._chars.length) {
			int t20826_b = math.max(this._chars.length * 2, this.length + length);
			if (t20826_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._chars.length != t20826_b) {
				Uint16List t20827_resized = Uint16List(t20826_b);
				t20827_resized.setRange(0, (t20826_b < this._chars.length) ? t20826_b : this._chars.length, this._chars, 0);
				this._chars = t20827_resized;
			}
		}
		return this.length * 67108864 + (this._chars.length - this.length);
	}

	int appendNumber(double value) {
		int text_n = 32;
		int text_o = stack.allocU16(text_n);
		Uint16List text_a = stack.u16;
		final text_ma = text_a;
		final text_mo = text_o;
		try {
			int t20828_s = JsNumber.format(value, text_a, text_o, text_n);
			return this.append(text_a, text_o, t20828_s);
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}

	int span(int start, int length) {
		return start * 67108864 + length;
	}

	void truncate(int length) {
		this.length = length;
	}

	CssElement element(String name, CssElement? parent) {
		List<CssElement?> free = List<CssElement?>.filled(1, null);
		CssElement element = this._freeElements.tryPop(free, null) ? free[0]! : (CssElement.ofCssDocument(this));
		element.start(name, parent);
		return element;
	}

	ComputedStyle copy(ComputedStyle style) {
		List<ComputedStyle?> free = List<ComputedStyle?>.filled(1, null);
		ComputedStyle copy = this._freeStyles.tryPop(free, null) ? free[0]! : (ComputedStyle());
		copy.copyFrom(style);
		return copy;
	}

	void freeCssElement(CssElement element) {
		this._freeElements.push(element);
	}

	void freeComputedStyle(ComputedStyle style) {
		this._freeStyles.push(style);
	}

	void clear() {
		this.length = 0;
		if (this._chars.length > 65536) {
			this._chars = Uint16List(1024);
		}
	}
}
