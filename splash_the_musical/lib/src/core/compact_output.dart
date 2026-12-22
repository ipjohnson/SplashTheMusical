// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CompactOutput {
	static const int Decimals = 2;
	static const int RoughDecimals = 3;
	static const int PlacementDecimals = 3;
	static const int FactorDecimals = 6;
	static final Set<String> RoundedAttributes = <String>{"x", "y", "x1", "y1", "x2", "y2", "cx", "cy", "r", "rx", "ry", "width", "height", "d", "points", "viewBox", "transform", "refX", "refY", "markerWidth", "markerHeight", "dx", "dy", "stroke-width"};
	static const int StackLength = 16;
	final List<CompactOutputRemovable> _removables = <CompactOutputRemovable>[];
	final Set<String> _referenced = <String>{};
	final List<(int, int)> _dropped = <(int, int)>[];
	List<bool> _drop = List<bool>.of([], growable: false);
	Int32List _start = Int32List(16);
	Int32List _from = Int32List(16);
	List<bool> _kept = List<bool>.filled(16, false);
	List<bool> _tracked = List<bool>.filled(16, false);
	Int32List _kind = Int32List(16);
	List<String?> _id = List<String?>.filled(16, null);
	Uint16List _chars = Uint16List(256);
	final PooledBufferWriter held = PooledBufferWriter(4096);
	PooledBufferWriter? _output = null;
	final Map<String, int> markerClips = <String, int>{};

	PooledBufferWriter get output {
		return this._output!;
	}

	set output(PooledBufferWriter value) {
		this._output = value;
	}

	int get retainedBytes {
		return (((this.held.capacity) + ((this._chars.length) * 2)) + ((this._start.length) * 24)) + (this._drop.length);
	}

	void begin() {
		this.held.reset();
		this._removables.clear();
		this._referenced.clear();
		this.markerClips.clear();
		this._id.fillRange(0, this._id.length, null);
	}

	void release() {
		this.begin();
		this._output = null;
	}

	void open(int depth, String name, bool tracked) {
		if (depth == this._start.length) {
			int length = depth * 2;
			if (length < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._start.length != length) {
				Int32List t20652_resized = Int32List(length);
				t20652_resized.setRange(0, (length < this._start.length) ? length : this._start.length, this._start, 0);
				this._start = t20652_resized;
			}
			if (length < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._from.length != length) {
				Int32List t20653_resized = Int32List(length);
				t20653_resized.setRange(0, (length < this._from.length) ? length : this._from.length, this._from, 0);
				this._from = t20653_resized;
			}
			if (length < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._kept.length != length) {
				List<bool> t20654_resized = List<bool>.filled(length, false);
				t20654_resized.setRange(0, (length < this._kept.length) ? length : this._kept.length, this._kept, 0);
				this._kept = t20654_resized;
			}
			if (length < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._tracked.length != length) {
				List<bool> t20655_resized = List<bool>.filled(length, false);
				t20655_resized.setRange(0, (length < this._tracked.length) ? length : this._tracked.length, this._tracked, 0);
				this._tracked = t20655_resized;
			}
			if (length < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._kind.length != length) {
				Int32List t20656_resized = Int32List(length);
				t20656_resized.setRange(0, (length < this._kind.length) ? length : this._kind.length, this._kind, 0);
				this._kind = t20656_resized;
			}
			if (length < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._id.length != length) {
				List<String?> t20657_resized = List<String?>.filled(length, null);
				t20657_resized.setRange(0, (length < this._id.length) ? length : this._id.length, this._id, 0);
				this._id = t20657_resized;
			}
		}
		int t20661_p = this.held.writtenSpan;
		Int32List t20658_a = this.held._buffer;
		int t20659_o = t20661_p ~/ 67108864;
		int t20660_n = t20661_p % 67108864;
		this._start[depth] = t20660_n;
		this._from[depth] = this._removables.length;
		this._kept[depth] = false;
		this._tracked[depth] = tracked;
		this._id[depth] = null;
		this._kind[depth] = (depth == 0) ? 0 : (((name == "g") || (name == "defs")) ? 1 : (((((((name == "marker") || (name == "filter")) || (name == "linearGradient")) || (name == "radialGradient")) || (name == "clipPath")) || (name == "mask")) ? 2 : 0));
	}

	void setId(int depth, Uint16List id_a, int id_o, int id_n) {
		this._id[depth] = String.fromCharCodes(id_a, id_o, id_o + id_n);
	}

	void keep(int depth) {
		if (depth >= 0) {
			this._kept[depth] = true;
		}
	}

	void close(int depth) {
		if (!this._tracked[depth]) {
			return;
		}
		int kind = this._kind[depth];
		if ((kind == 2) || ((kind == 1) && (!this._kept[depth]))) {
			int t20665_p = this.held.writtenSpan;
			Int32List t20662_a = this.held._buffer;
			int t20663_o = t20665_p ~/ 67108864;
			int t20664_n = t20665_p % 67108864;
			this._removables.add(CompactOutputRemovable.ofIntIntStringIntBool(this._start[depth], t20664_n, this._id[depth], this._from[depth], kind == 2));
			return;
		}
		this.keep(depth - 1);
	}

	void finish() {
		PooledBufferWriter output = this.output;
		int bytes_p = this.held.writtenSpan;
		Int32List bytes_a = this.held._buffer;
		int bytes_o = bytes_p ~/ 67108864;
		int bytes_n = bytes_p % 67108864;
		if (this._removables.length == 0) {
			output.write(bytes_a, bytes_o, bytes_n);
			this.held.reset();
			return;
		}
		this.readReferences(bytes_a, bytes_o, bytes_n);
		if (this._drop.length < this._removables.length) {
			this._drop = List<bool>.filled(math.max(this._removables.length, this._drop.length * 2), false);
		}
		this._dropped.clear();
		for (int i = 0; i < this._removables.length; i++) {
			CompactOutputRemovable removable = this._removables[i];
			bool drop = (removable.id == null) || (!this.isNamed(removable.id!));
			for (int j = removable.from; (drop && (!removable.definition)) && (j < i); j++) {
				drop = this._drop[j];
			}
			this._drop[i] = drop;
			if (drop) {
				this._dropped.add((removable.start, removable.end));
			}
		}
		this._dropped.sort(((int, int) t20666_a, (int, int) t20667_b) {
			int t20668_c = (t20666_a.$1 < t20667_b.$1) ? (-1) : ((t20666_a.$1 > t20667_b.$1) ? 1 : 0);
			if (t20668_c != 0) {
				return t20668_c;
			}
			return (t20666_a.$2 < t20667_b.$2) ? (-1) : ((t20666_a.$2 > t20667_b.$2) ? 1 : 0);
		});
		int at = 0;
		List<(int, int)> t20669_l = this._dropped;
		int t20670_n = t20669_l.length;
		for (int t20671_i = 0; t20671_i < t20670_n; t20671_i++) {
			(int, int) t20672_e = t20669_l[t20671_i];
			int start = t20672_e.$1;
			int end = t20672_e.$2;
			{
				if (start < at) {
					continue;
				}
				output.write(bytes_a, bytes_o + at, start - at);
				at = end;
			}
		}
		output.write(bytes_a, bytes_o + at, bytes_n - at);
		this.held.reset();
		this._removables.clear();
		this._referenced.clear();
	}

	(Uint16List, int, int) value(String name, Uint16List value_a, int value_o, int value_n, bool root) {
		Uint16List t20684_a;
		int t20685_o;
		int t20686_n;
		if (name == "class") {
			(Uint16List, int, int) t20676_r = this.classes(value_a, value_o, value_n);
			Uint16List t20673_a = t20676_r.$1;
			int t20674_o = t20676_r.$2;
			int t20675_n = t20676_r.$3;
			t20684_a = t20673_a;
			t20685_o = t20674_o;
			t20686_n = t20675_n;
		} else {
			Uint16List t20681_a;
			int t20682_o;
			int t20683_n;
			if (CompactOutput.RoundedAttributes.contains(name)) {
				(Uint16List, int, int) t20680_r = this.round(value_a, value_o, value_n, name == "transform", CompactOutput.decimalsOf(name, value_a, value_o, value_n, root));
				Uint16List t20677_a = t20680_r.$1;
				int t20678_o = t20680_r.$2;
				int t20679_n = t20680_r.$3;
				t20681_a = t20677_a;
				t20682_o = t20678_o;
				t20683_n = t20679_n;
			} else {
				t20681_a = value_a;
				t20682_o = value_o;
				t20683_n = value_n;
			}
			t20684_a = t20681_a;
			t20685_o = t20682_o;
			t20686_n = t20683_n;
		}
		return (t20684_a, t20685_o, t20686_n);
	}

	static int decimalsOf(String name, Uint16List value_a, int value_o, int value_n, bool root) {
		return (((((name == "transform") || (name == "viewBox")) || (name == "y")) || (name == "dy")) || (root && ((name == "width") || (name == "height")))) ? 3 : (((name == "d") && CharSpan.containsCharSpanCharSpan(value_a, value_o, value_n, chars(", "), 0, 2)) ? 3 : 2);
	}

	bool isNamed(String id) {
		return (this._referenced.contains(id) || CharSpan.containsAnyCharSpanCharSpan(chars(id), 0, id.length, chars("&<>\"'\\()"), 0, 8)) || (!Ascii.isValidCharSpan(chars(id), 0, id.length));
	}

	void readReferences(Int32List bytes_a, int bytes_o, int bytes_n) {
		void read(Int32List bytes_a, int bytes_o, int bytes_n, Int32List start_a, int start_o, int start_n, int end) {
			Int32List rest_a = bytes_a;
			int rest_o = bytes_o;
			int rest_n = bytes_n;
			for (int at = SpanSequence.indexOf(rest_a, rest_o, rest_n, start_a, start_o, start_n); at >= 0; at = SpanSequence.indexOf(rest_a, rest_o, rest_n, start_a, start_o, start_n)) {
				int t20687_o = rest_o + (at + start_n);
				int t20688_n = rest_n - (at + start_n);
				rest_a = rest_a;
				rest_o = t20687_o;
				rest_n = t20688_n;
				int length = SpanIndexOf.indexOfIntSpanInt(rest_a, rest_o, rest_n, end);
				if (length < 0) {
					return;
				}
				this._referenced.add(Utf8Encoding.uTF8.getStringByteSpan(rest_a, rest_o, length));
				int t20689_o = rest_o + length;
				int t20690_n = rest_n - length;
				rest_a = rest_a;
				rest_o = t20689_o;
				rest_n = t20690_n;
			}
		}
		this._referenced.clear();
		read(bytes_a, bytes_o, bytes_n, Int32List.fromList([117, 114, 108, 40, 35]), 0, 5, 41);
		read(bytes_a, bytes_o, bytes_n, Int32List.fromList([104, 114, 101, 102, 61, 34, 35]), 0, 7, 34);
	}

	(Uint16List, int, int) round(Uint16List value_a, int value_o, int value_n, bool transform, int decimals) {
		if (!CharSpan.containsAnyCharSpanCharCharChar(value_a, value_o, value_n, 46, 101, 69)) {
			return (value_a, value_o, value_n);
		}
		int chars__p = this.chars_(value_n * 2);
		Uint16List chars__a = this._chars;
		int chars__o = chars__p ~/ 67108864;
		int chars__n = chars__p % 67108864;
		int at = 0;
		bool factor = false;
		int text_n = 32;
		int text_o = stack.allocU16(text_n);
		Uint16List text_a = stack.u16;
		final text_ma = text_a;
		final text_mo = text_o;
		try {
			for (int i = 0; i < value_n; ) {
				int c = value_a[value_o + i];
				if (transform && CharIsAscii.isAsciiLetter(c)) {
					int word = i;
					while ((i < value_n) && CharIsAscii.isAsciiLetter(value_a[value_o + i])) {
						chars__a[chars__o + (at++)] = value_a[value_o + (i++)];
					}
					factor = ((CharSpan.isText(value_a, value_o + word, i - word, "scale") || CharSpan.isText(value_a, value_o + word, i - word, "matrix")) || CharSpan.isText(value_a, value_o + word, i - word, "skewX")) || CharSpan.isText(value_a, value_o + word, i - word, "skewY");
					continue;
				}
				if (!CompactOutput.isNumberStart(value_a, value_o, value_n, i)) {
					chars__a[chars__o + (at++)] = c;
					i++;
					continue;
				}
				int end = CompactOutput.numberEnd(value_a, value_o, value_n, i);
				Uint16List token_a = value_a;
				int token_o = value_o + i;
				int token_n = end - i;
				Float64List number = Float64List(1);
				if (((!CharSpan.containsAnyCharSpanCharCharChar(token_a, token_o, token_n, 46, 101, 69)) || (!(doubleTryParseSpan(token_a, token_o, token_n, 167, number)))) || (!number[0].isFinite)) {
					chars__a.setRange(chars__o + at, (chars__o + at) + token_n, token_a, token_o);
					at += token_n;
					i = end;
					continue;
				}
				int length = JsNumber.format(MathRound.roundIn(number[0], factor ? 6 : decimals, 1), text_a, text_o, text_n);
				Uint16List written_a = text_a;
				int written_o = text_o;
				int written_n = length;
				int t20691_p;
				if ((((((t20691_p = token_a[token_o]) == 45) || (t20691_p == 43)) && (written_a[written_o] != 45)) && (at > 0)) && (CharIsAscii.isAsciiDigit(chars__a[chars__o + (at - 1)]) || (chars__a[chars__o + (at - 1)] == 46))) {
					chars__a[chars__o + (at++)] = 32;
				}
				chars__a.setRange(chars__o + at, (chars__o + at) + written_n, written_a, written_o);
				at += length;
				if (((end < value_n) && (value_a[value_o + end] == 46)) && (!CharSpan.containsAnyCharSpanCharChar(written_a, written_o, written_n, 46, 101))) {
					chars__a[chars__o + (at++)] = 32;
				}
				i = end;
			}
			return (chars__a, chars__o, at);
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}

	static bool isNumberStart(Uint16List value_a, int value_o, int value_n, int i) {
		int c = value_a[value_o + i];
		int t20692_p;
		if (((t20692_p = c) == 45) || (t20692_p == 43)) {
			i++;
			if (i == value_n) {
				return false;
			}
			c = value_a[value_o + i];
		}
		return CharIsAscii.isAsciiDigit(c) || (((c == 46) && ((i + 1) < value_n)) && CharIsAscii.isAsciiDigit(value_a[value_o + (i + 1)]));
	}

	static int numberEnd(Uint16List value_a, int value_o, int value_n, int start) {
		int i = start;
		int t20693_p;
		if (((t20693_p = value_a[value_o + i]) == 45) || (t20693_p == 43)) {
			i++;
		}
		while ((i < value_n) && CharIsAscii.isAsciiDigit(value_a[value_o + i])) {
			i++;
		}
		if ((i < value_n) && (value_a[value_o + i] == 46)) {
			i++;
			while ((i < value_n) && CharIsAscii.isAsciiDigit(value_a[value_o + i])) {
				i++;
			}
		}
		int t20694_p = 0;
		if ((i < value_n) && (((t20694_p = value_a[value_o + i]) == 101) || (t20694_p == 69))) {
			int exponent = i + 1;
			int t20695_p = 0;
			if ((exponent < value_n) && (((t20695_p = value_a[value_o + exponent]) == 45) || (t20695_p == 43))) {
				exponent++;
			}
			if ((exponent < value_n) && CharIsAscii.isAsciiDigit(value_a[value_o + exponent])) {
				i = exponent;
				while ((i < value_n) && CharIsAscii.isAsciiDigit(value_a[value_o + i])) {
					i++;
				}
			}
		}
		return i;
	}

	(Uint16List, int, int) classes(Uint16List value_a, int value_o, int value_n) {
		bool contains(Uint16List names_a, int names_o, int names_n, Uint16List name_a, int name_o, int name_n) {
			Uint16List t20696_a = names_a;
			int t20697_o = names_o;
			int t20698_n = names_n;
			int t20699_c = 32;
			int t20700_s = 0;
			int t20701_e = CharSpan.splitEnd(t20696_a, t20697_o, t20698_n, t20700_s, t20699_c);
			for (; t20700_s <= t20698_n; t20700_s = t20701_e + 1, t20701_e = CharSpan.splitEnd(t20696_a, t20697_o, t20698_n, t20700_s, t20699_c)) {
				{
					if (CharSpan.sequenceEqual(names_a, names_o + t20700_s, t20701_e - t20700_s, name_a, name_o, name_n)) {
						return true;
					}
				}
			}
			return false;
		}
		int chars__p = this.chars_(value_n);
		Uint16List chars__a = this._chars;
		int chars__o = chars__p ~/ 67108864;
		int chars__n = chars__p % 67108864;
		int at = 0;
		Uint16List t20702_a = value_a;
		int t20703_o = value_o;
		int t20704_n = value_n;
		Uint16List t20705_a = chars(" \t\n\r\u000c");
		int t20706_o = 0;
		int t20707_n = 5;
		int t20708_s = 0;
		int t20709_e = CharSpan.splitAnyEnd(t20702_a, t20703_o, t20704_n, t20708_s, t20705_a, t20706_o, t20707_n);
		for (; t20708_s <= t20704_n; t20708_s = t20709_e + 1, t20709_e = CharSpan.splitAnyEnd(t20702_a, t20703_o, t20704_n, t20708_s, t20705_a, t20706_o, t20707_n)) {
			{
				Uint16List name_a = value_a;
				int name_o = value_o + t20708_s;
				int name_n = t20709_e - t20708_s;
				if ((name_n == 0) || contains(chars__a, chars__o, at, name_a, name_o, name_n)) {
					continue;
				}
				if (at > 0) {
					chars__a[chars__o + (at++)] = 32;
				}
				chars__a.setRange(chars__o + at, (chars__o + at) + name_n, name_a, name_o);
				at += name_n;
			}
		}
		return ((at == value_n) ? value_a : chars__a, (at == value_n) ? value_o : chars__o, (at == value_n) ? value_n : at);
	}

	int chars_(int length) {
		if (this._chars.length < length) {
			this._chars = Uint16List(math.max(length, this._chars.length * 2));
		}
		return 0 * 67108864 + this._chars.length;
	}
}
