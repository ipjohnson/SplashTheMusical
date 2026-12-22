// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class RoughLightPath {
	static const int CharsPerOp = 40;
	static const int MinCharsPerStroke = 8;
	static const int CommandLength = 199;
	static const double MaxRounded = 10000000000000.0;

	static bool straight(RoughDrawable drawable, RoughOpSet drawing) {
		return (drawing.type == 2) && (drawable.options.fillStyle != "dots");
	}

	static String format(RoughOpSet drawing, bool straight) {
		Uint16List buffer = Uint16List(math.max(64, drawing.ops.length * 40));
		Int32List written = Int32List(1);
		while (!RoughLightPath.tryFormat(drawing, straight, buffer, 0, buffer.length, LayoutCheck.none, RoughStrokeBudget.none, written)) {
			buffer = Uint16List(buffer.length * 2);
		}
		return String.fromCharCodes(buffer, 0, written[0]);
	}

	static bool tryFormat(RoughOpSet drawing, bool straight, Uint16List destination_a, int destination_o, int destination_n, LayoutCheck check, RoughStrokeBudget budget, Int32List written) {
		int absolute_n = 199;
		int absolute_o = stack.allocU16(absolute_n);
		Uint16List absolute_a = stack.u16;
		final absolute_ma = absolute_a;
		final absolute_mo = absolute_o;
		try {
			int relative_n = 199;
			int relative_o = stack.allocU16(relative_n);
			Uint16List relative_a = stack.u16;
			final relative_ma = relative_a;
			final relative_mo = relative_o;
			try {
				List<int> t1349_a = List<int>.filled(6, 0);
				List<int> numbers_a = t1349_a;
				int numbers_o = 0;
				int numbers_n = t1349_a.length;
				RoughLightPathPathState state = RoughLightPathPathState();
				List<RoughOp> ops = drawing.ops;
				for (int i = 0; i < ops.length; i++) {
					check.tick();
					budget.path(state.Length);
					RoughOp item = ops[i];
					if (((((straight && (item.kind == 0)) && ((i + 1) < ops.length)) && (ops[i + 1].kind == 1)) && state.Known) && RoughLightPath.nearer(ops[i + 1], item, state.copy())) {
						check.tick();
						RoughOp end = ops[++i];
						if ((!RoughLightPath.write(RoughOp.move(end.x, end.y), false, destination_a, destination_o, destination_n, state, absolute_a, absolute_o, absolute_n, relative_a, relative_o, relative_n, numbers_a, numbers_o, numbers_n)) || (!RoughLightPath.write(RoughOp.lineTo(item.x, item.y), false, destination_a, destination_o, destination_n, state, absolute_a, absolute_o, absolute_n, relative_a, relative_o, relative_n, numbers_a, numbers_o, numbers_n))) {
							written[0] = state.Length;
							return false;
						}
						continue;
					}
					if (!RoughLightPath.write(item, (item.kind == 1) && (!straight), destination_a, destination_o, destination_n, state, absolute_a, absolute_o, absolute_n, relative_a, relative_o, relative_n, numbers_a, numbers_o, numbers_n)) {
						written[0] = state.Length;
						return false;
					}
				}
				written[0] = state.Length;
				return true;
			} finally {
				stack.freeU16(relative_ma, relative_mo);
			}
		} finally {
			stack.freeU16(absolute_ma, absolute_mo);
		}
	}

	static bool nearer(RoughOp end, RoughOp start, RoughLightPathPathState state) {
		double x = (state.X.toDouble()) / 100.0;
		double y = (state.Y.toDouble()) / 100.0;
		return (((end.x - x) * (end.x - x)) + ((end.y - y) * (end.y - y))) < (((start.x - x) * (start.x - x)) + ((start.y - y) * (start.y - y)));
	}

	static bool write(RoughOp item, bool curve, Uint16List destination_a, int destination_o, int destination_n, RoughLightPathPathState state, Uint16List absolute_a, int absolute_o, int absolute_n, Uint16List relative_a, int relative_o, int relative_n, List<int> numbers_a, int numbers_o, int numbers_n) {
		int count = curve ? 6 : 2;
		int t1350_s;
		int letter = ((t1350_s = item.kind) == 0) ? 77 : (curve ? 67 : 76);
		bool t1381_c;
		if (curve) {
			List<int> t1351_r = List<int>.filled(1, 0);
			t1351_r[0] = numbers_a[numbers_o];
			bool t1352_v;
			try {
				t1352_v = RoughLightPath.hundredths(item.x1, t1351_r);
			} finally {
				numbers_a[numbers_o] = t1351_r[0];
			}
			int t1354_b = numbers_o + 1;
			List<int> t1355_r = List<int>.filled(1, 0);
			t1355_r[0] = numbers_a[t1354_b];
			bool t1356_v;
			try {
				t1356_v = RoughLightPath.hundredths(item.y1, t1355_r);
			} finally {
				numbers_a[t1354_b] = t1355_r[0];
			}
			int t1358_b = numbers_o + 2;
			List<int> t1359_r = List<int>.filled(1, 0);
			t1359_r[0] = numbers_a[t1358_b];
			bool t1360_v;
			try {
				t1360_v = RoughLightPath.hundredths(item.x2, t1359_r);
			} finally {
				numbers_a[t1358_b] = t1359_r[0];
			}
			int t1362_b = numbers_o + 3;
			List<int> t1363_r = List<int>.filled(1, 0);
			t1363_r[0] = numbers_a[t1362_b];
			bool t1364_v;
			try {
				t1364_v = RoughLightPath.hundredths(item.y2, t1363_r);
			} finally {
				numbers_a[t1362_b] = t1363_r[0];
			}
			int t1366_b = numbers_o + 4;
			List<int> t1367_r = List<int>.filled(1, 0);
			t1367_r[0] = numbers_a[t1366_b];
			bool t1368_v;
			try {
				t1368_v = RoughLightPath.hundredths(item.x, t1367_r);
			} finally {
				numbers_a[t1366_b] = t1367_r[0];
			}
			int t1370_b = numbers_o + 5;
			List<int> t1371_r = List<int>.filled(1, 0);
			t1371_r[0] = numbers_a[t1370_b];
			bool t1372_v;
			try {
				t1372_v = RoughLightPath.hundredths(item.y, t1371_r);
			} finally {
				numbers_a[t1370_b] = t1371_r[0];
			}
			t1381_c = ((((t1352_v & t1356_v) & t1360_v) & t1364_v) & t1368_v) & t1372_v;
		} else {
			List<int> t1374_r = List<int>.filled(1, 0);
			t1374_r[0] = numbers_a[numbers_o];
			bool t1375_v;
			try {
				t1375_v = RoughLightPath.hundredths(item.x, t1374_r);
			} finally {
				numbers_a[numbers_o] = t1374_r[0];
			}
			int t1377_b = numbers_o + 1;
			List<int> t1378_r = List<int>.filled(1, 0);
			t1378_r[0] = numbers_a[t1377_b];
			bool t1379_v;
			try {
				t1379_v = RoughLightPath.hundredths(item.y, t1378_r);
			} finally {
				numbers_a[t1377_b] = t1378_r[0];
			}
			t1381_c = t1375_v & t1379_v;
		}
		bool rounded = t1381_c;
		Uint16List command_a = emptyU16;
		int command_o = 0;
		int command_n = 0;
		if (!rounded) {
			int t1382_s = RoughLightPath.unrounded(item, curve, letter, absolute_a, absolute_o, absolute_n);
			int t1383_o = absolute_o;
			int t1384_n = t1382_s;
			command_a = absolute_a;
			command_o = t1383_o;
			command_n = t1384_n;
			state.Known = false;
		} else {
			int absoluteLength = RoughLightPath.command(letter, numbers_a, numbers_o, count, 0, 0, absolute_a, absolute_o, absolute_n);
			int t1385_o = absolute_o;
			int t1386_n = absoluteLength;
			command_a = absolute_a;
			command_o = t1385_o;
			command_n = t1386_n;
			if (state.Known) {
				int relativeLength = RoughLightPath.command(InvariantCase.toLowerInvariantChar(letter), numbers_a, numbers_o, count, state.X, state.Y, relative_a, relative_o, relative_n);
				if (relativeLength < absoluteLength) {
					int t1387_o = relative_o;
					int t1388_n = relativeLength;
					command_a = relative_a;
					command_o = t1387_o;
					command_n = t1388_n;
				}
			}
			state.X = numbers_a[numbers_o + (count - 2)];
			state.Y = numbers_a[numbers_o + (count - 1)];
			state.Known = true;
		}
		if (!SpanTryCopyTo.tryCopyToCharSpanCharSpan(command_a, command_o, command_n, destination_a, destination_o + state.Length, destination_n - state.Length)) {
			return false;
		}
		state.Length += command_n;
		return true;
	}

	static bool hundredths(double value, List<int> hundredths) {
		if ((!value.isFinite) || (value.abs() >= 10000000000000.0)) {
			hundredths[0] = 0;
			return false;
		}
		hundredths[0] = MathRound.roundIn(value * 100.0, 0, 1).toInt();
		return true;
	}

	static int command(int letter, List<int> numbers_a, int numbers_o, int numbers_n, int x, int y, Uint16List text_a, int text_o, int text_n) {
		text_a[text_o] = letter;
		int length = 1;
		for (int i = 0; i < numbers_n; i++) {
			int value = numbers_a[numbers_o + i] - (((i.remainder(2)) == 0) ? x : y);
			if ((i > 0) && (value >= 0)) {
				text_a[text_o + (length++)] = 32;
			}
			length += RoughLightPath.number(value, text_a, text_o + length, text_n - length);
		}
		return length;
	}

	static int number(int hundredths, Uint16List text_a, int text_o, int text_n) {
		int length = 0;
		if (hundredths < 0) {
			text_a[text_o + (length++)] = 45;
			hundredths = -hundredths;
		}
		int whole = hundredths ~/ 100;
		int fraction = (hundredths.remainder(100)).toSigned(32);
		length += JsNumber.formatWhole(whole.toDouble(), text_a, text_o + length, text_n - length);
		if (fraction != 0) {
			text_a[text_o + (length++)] = 46;
			text_a[text_o + (length++)] = (48 + (fraction ~/ 10)) & 0xFFFF;
			if ((fraction.remainder(10)) != 0) {
				text_a[text_o + (length++)] = (48 + (fraction.remainder(10))) & 0xFFFF;
			}
		}
		return length;
	}

	static int unrounded(RoughOp item, bool curve, int letter, Uint16List text_a, int text_o, int text_n) {
		text_a[text_o] = letter;
		int length = 1;
		int count = curve ? 6 : 2;
		for (int i = 0; i < count; i++) {
			double value = curve ? item.getItem(i) : item.getItem(i + ((item.kind == 1) ? 4 : 0));
			if (i > 0) {
				text_a[text_o + (length++)] = 32;
			}
			length += JsNumber.format(value, text_a, text_o + length, text_n - length);
		}
		return length;
	}
}
