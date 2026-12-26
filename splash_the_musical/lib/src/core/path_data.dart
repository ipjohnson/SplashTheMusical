// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PathData {

	static String? transform(String data, Affine transform) {
		return transform.isIdentity ? data : PathData.absolute(data, transform);
	}

	static String? reverse(String data) {
		String? absolute = null;
		if ((absolute = PathData.absolute(data, Affine.identity)) == null) {
			return null;
		}
		Uint16List text_a = chars(absolute!);
		int text_o = 0;
		int text_n = text_a.length;
		List<(int, Float64List)> segments = <(int, Float64List)>[];
		Int32List at = Int32List(1);
		at[0] = 0;
		while (at[0] < text_n) {
			int command = text_a[text_o + (at[0]++)];
			int count = ((command == 77) || (command == 76)) ? 2 : ((command == 81) ? 4 : ((command == 67) ? 6 : ((command == 65) ? 7 : (-1))));
			if ((count < 0) || ((command == 77) != (segments.length == 0))) {
				return null;
			}
			Float64List numbers = Float64List(count);
			if (!((command == 65) ? PathData.readArc(text_a, text_o, text_n, at, numbers, 0, numbers.length) : PathData.read(text_a, text_o, text_n, at, numbers, 0, numbers.length))) {
				return null;
			}
			segments.add((command, numbers));
			at[0] = PathData.skip(text_a, text_o, text_n, at[0]);
		}
		if (segments.length == 0) {
			return null;
		}
		int t5751_b = absolute!.length;
		StringBuffer output = StringBuffer();
		Float64List end_a = segments[segments.length - 1].$2;
		int end_o = segments[segments.length - 1].$2.length - 2;
		int end_n = segments[segments.length - 1].$2.length - (segments[segments.length - 1].$2.length - 2);
		PathData.pair(output, 77, end_a[end_o], end_a[end_o + 1]);
		for (int i = segments.length - 1; i > 0; i--) {
			(int, Float64List) t5752_t = segments[i];
			int command = t5752_t.$1;
			Float64List? n = t5752_t.$2;
			Float64List start_a = segments[i - 1].$2;
			int start_o = segments[i - 1].$2.length - 2;
			int start_n = segments[i - 1].$2.length - (segments[i - 1].$2.length - 2);
			if (command == 76) {
				PathData.pair(output, 76, start_a[start_o], start_a[start_o + 1]);
			} else if (command == 81) {
				PathData.pair(output, 81, n![0], n![1]);
				PathData.pair(output, 44, start_a[start_o], start_a[start_o + 1]);
			} else if (command == 67) {
				PathData.pair(output, 67, n![2], n![3]);
				PathData.pair(output, 44, n![0], n![1]);
				PathData.pair(output, 44, start_a[start_o], start_a[start_o + 1]);
			} else {
				(output..writeCharCode(65));
				PathData.number(output, n![0]);
				(output..writeCharCode(44));
				PathData.number(output, n![1]);
				(output..writeCharCode(44));
				PathData.number(output, n![2]);
				((((output..writeCharCode(44))..writeCharCode((n![3] == 0.0) ? 48 : 49))..writeCharCode(44))..writeCharCode((n![4] == 0.0) ? 49 : 48));
				PathData.pair(output, 44, start_a[start_o], start_a[start_o + 1]);
			}
		}
		return output.toString();
	}

	static String? absolute(String data, Affine transform) {
		Uint16List text_a = chars(data);
		int text_o = 0;
		int text_n = text_a.length;
		int t5753_b = data.length + 32;
		StringBuffer output = StringBuffer();
		double x = 0.0;
		double y = 0.0;
		double startX = 0.0;
		double startY = 0.0;
		double controlX = 0.0;
		double controlY = 0.0;
		int command = 0;
		int previous = 0;
		Int32List at = Int32List(1);
		at[0] = 0;
		int n_n = 7;
		int n_o = stack.allocF64(n_n);
		Float64List n_a = stack.f64;
		final n_ma = n_a;
		final n_mo = n_o;
		try {
			while (true) {
				at[0] = PathData.skip(text_a, text_o, text_n, at[0]);
				if (at[0] >= text_n) {
					return output.toString();
				}
				if (CharIsAscii.isAsciiLetter(text_a[text_o + at[0]])) {
					command = text_a[text_o + (at[0]++)];
					int t5754_p;
					if (((t5754_p = command) == 90) || (t5754_p == 122)) {
						(output..writeCharCode(90));
						double t5755_d = startX;
						double t5756_d = startY;
						x = t5755_d;
						y = t5756_d;
						previous = 90;
						continue;
					}
				} else {
					int t5757_p;
					if ((((t5757_p = command) == 0) || (t5757_p == 90)) || (t5757_p == 122)) {
						return null;
					}
				}
				bool relative = CharIsAscii.isAsciiLetterLower(command);
				(double, double) t5758_t = relative ? (x, y) : (0.0, 0.0);
				double baseX = t5758_t.$1;
				double baseY = t5758_t.$2;
				int t5759_s = InvariantCase.toUpperInvariantChar(command);
				if (t5759_s == 77) {
					if (!PathData.read(text_a, text_o, text_n, at, n_a, n_o, 2)) {
						return null;
					}
					double t5760_d = n_a[n_o] + baseX;
					double t5761_d = n_a[n_o + 1] + baseY;
					x = t5760_d;
					y = t5761_d;
					double t5762_d = x;
					double t5763_d = y;
					startX = t5762_d;
					startY = t5763_d;
					PathData.point(output, 77, transform, x, y);
					command = relative ? 108 : 76;
					previous = 77;
				} else if (((t5759_s == 76) || (t5759_s == 72)) || (t5759_s == 86)) {
					int upper = InvariantCase.toUpperInvariantChar(command);
					int t5764_s = (upper == 76) ? 2 : 1;
					if (!PathData.read(text_a, text_o, text_n, at, n_a, n_o, t5764_s)) {
						return null;
					}
					(double, double) t5765_t = (upper == 76) ? (n_a[n_o] + baseX, n_a[n_o + 1] + baseY) : ((upper == 72) ? (n_a[n_o] + baseX, y) : (x, n_a[n_o] + (relative ? y : 0.0)));
					x = t5765_t.$1;
					y = t5765_t.$2;
					PathData.point(output, 76, transform, x, y);
					previous = 76;
				} else if ((t5759_s == 67) || (t5759_s == 83)) {
					bool smooth = InvariantCase.toUpperInvariantChar(command) == 83;
					int t5766_s = smooth ? 4 : 6;
					if (!PathData.read(text_a, text_o, text_n, at, n_a, n_o, t5766_s)) {
						return null;
					}
					double x1;
					double y1;
					if (smooth) {
						(double, double) t5768_t = (previous == 67) ? ((2.0 * x) - controlX, (2.0 * y) - controlY) : (x, y);
						x1 = t5768_t.$1;
						y1 = t5768_t.$2;
						n_a.setRange(n_o + 2, (n_o + 2) + 4, n_a, n_o);
					} else {
						double t5769_d = n_a[n_o] + baseX;
						double t5770_d = n_a[n_o + 1] + baseY;
						x1 = t5769_d;
						y1 = t5770_d;
					}
					double t5771_d = n_a[n_o + 2] + baseX;
					double t5772_d = n_a[n_o + 3] + baseY;
					controlX = t5771_d;
					controlY = t5772_d;
					double t5773_d = n_a[n_o + 4] + baseX;
					double t5774_d = n_a[n_o + 5] + baseY;
					x = t5773_d;
					y = t5774_d;
					PathData.point(output, 67, transform, x1, y1);
					PathData.point(output, 44, transform, controlX, controlY);
					PathData.point(output, 44, transform, x, y);
					previous = 67;
				} else if ((t5759_s == 81) || (t5759_s == 84)) {
					bool quadratic = InvariantCase.toUpperInvariantChar(command) == 84;
					int t5775_s = quadratic ? 2 : 4;
					if (!PathData.read(text_a, text_o, text_n, at, n_a, n_o, t5775_s)) {
						return null;
					}
					if (quadratic) {
						(double, double) t5777_t = (previous == 81) ? ((2.0 * x) - controlX, (2.0 * y) - controlY) : (x, y);
						controlX = t5777_t.$1;
						controlY = t5777_t.$2;
						double t5778_d = n_a[n_o] + baseX;
						double t5779_d = n_a[n_o + 1] + baseY;
						x = t5778_d;
						y = t5779_d;
					} else {
						double t5780_d = n_a[n_o] + baseX;
						double t5781_d = n_a[n_o + 1] + baseY;
						controlX = t5780_d;
						controlY = t5781_d;
						double t5782_d = n_a[n_o + 2] + baseX;
						double t5783_d = n_a[n_o + 3] + baseY;
						x = t5782_d;
						y = t5783_d;
					}
					PathData.point(output, 81, transform, controlX, controlY);
					PathData.point(output, 44, transform, x, y);
					previous = 81;
				} else if (t5759_s == 65) {
					if ((!transform.isSimilarity) || (!PathData.readArc(text_a, text_o, text_n, at, n_a, n_o, n_n))) {
						return null;
					}
					double scale = math.sqrt(transform.determinant.abs());
					double rotation = n_a[n_o + 2] + ((JsMath.atan2(transform.b, transform.a) * 180.0) / 3.141592653589793);
					double sweep = (transform.determinant < 0.0) ? (1.0 - n_a[n_o + 4]) : n_a[n_o + 4];
					double t5784_d = n_a[n_o + 5] + baseX;
					double t5785_d = n_a[n_o + 6] + baseY;
					x = t5784_d;
					y = t5785_d;
					(output..writeCharCode(65));
					PathData.number(output, n_a[n_o].abs() * scale);
					(output..writeCharCode(44));
					PathData.number(output, n_a[n_o + 1].abs() * scale);
					(output..writeCharCode(44));
					PathData.number(output, rotation);
					((((output..writeCharCode(44))..writeCharCode((n_a[n_o + 3] == 0.0) ? 48 : 49))..writeCharCode(44))..writeCharCode((sweep == 0.0) ? 48 : 49));
					PathData.point(output, 44, transform, x, y);
					previous = 65;
				} else {
					return null;
				}
			}
		} finally {
			stack.freeF64(n_ma, n_mo);
		}
	}

	static String? outline(String name, String? Function(String) attribute) {
		if (name == "path") {
			String? d = null;
			return (((d = attribute("d")) != null) && (d!.length > 0)) ? d! : null;
		} else if (name == "line") {
			{
				StringBuffer output = StringBuffer();
				PathData.pair(output, 77, PathData.coordinate(attribute, "x1"), PathData.coordinate(attribute, "y1"));
				PathData.pair(output, 76, PathData.coordinate(attribute, "x2"), PathData.coordinate(attribute, "y2"));
				return output.toString();
			}
		} else if (name == "rect") {
			return PathData.rect(attribute);
		} else if (name == "circle") {
			{
				double r = PathData.coordinate(attribute, "r");
				return PathData.ellipse(PathData.coordinate(attribute, "cx"), PathData.coordinate(attribute, "cy"), r, r);
			}
		} else if (name == "ellipse") {
			return PathData.ellipse(PathData.coordinate(attribute, "cx"), PathData.coordinate(attribute, "cy"), PathData.coordinate(attribute, "rx"), PathData.coordinate(attribute, "ry"));
		} else if ((name == "polygon") || (name == "polyline")) {
			{
				Uint16List points_a = chars(attribute("points") ?? "");
				int points_o = 0;
				int points_n = points_a.length;
				StringBuffer output = StringBuffer();
				Int32List at = Int32List(1);
				at[0] = 0;
				bool first = true;
				int pair_n = 2;
				int pair_o = stack.allocF64(pair_n);
				Float64List pair_a = stack.f64;
				final pair_ma = pair_a;
				final pair_mo = pair_o;
				try {
					while (PathData.skip(points_a, points_o, points_n, at[0]) < points_n) {
						if (!PathData.read(points_a, points_o, points_n, at, pair_a, pair_o, pair_n)) {
							return null;
						}
						PathData.pair(output, first ? 77 : 76, pair_a[pair_o], pair_a[pair_o + 1]);
						first = false;
					}
					if (first) {
						return null;
					}
					return (name == "polygon") ? (output..writeCharCode(90)).toString() : output.toString();
				} finally {
					stack.freeF64(pair_ma, pair_mo);
				}
			}
		} else {
			return null;
		}
	}

	static String? rect(String? Function(String) attribute) {
		double x = PathData.coordinate(attribute, "x");
		double y = PathData.coordinate(attribute, "y");
		double width = PathData.coordinate(attribute, "width");
		double height = PathData.coordinate(attribute, "height");
		if ((!(width > 0.0)) || (!(height > 0.0))) {
			return null;
		}
		double rx = (attribute("rx") == null) ? double.nan : PathData.coordinate(attribute, "rx");
		double ry = (attribute("ry") == null) ? double.nan : PathData.coordinate(attribute, "ry");
		rx = rx.isNaN ? (ry.isNaN ? 0.0 : ry) : rx;
		ry = ry.isNaN ? rx : ry;
		rx = math.min(math.max(rx, 0.0), width / 2.0);
		ry = math.min(math.max(ry, 0.0), height / 2.0);
		StringBuffer output = StringBuffer();
		if ((rx == 0.0) || (ry == 0.0)) {
			PathData.pair(output, 77, x, y);
			PathData.single(output, 72, x + width);
			PathData.single(output, 86, y + height);
			PathData.single(output, 72, x);
			return (output..writeCharCode(90)).toString();
		}
		PathData.pair(output, 77, x + rx, y);
		PathData.single(output, 72, (x + width) - rx);
		PathData.arc(output, rx, ry, x + width, y + ry);
		PathData.single(output, 86, (y + height) - ry);
		PathData.arc(output, rx, ry, (x + width) - rx, y + height);
		PathData.single(output, 72, x + rx);
		PathData.arc(output, rx, ry, x, (y + height) - ry);
		PathData.single(output, 86, y + ry);
		PathData.arc(output, rx, ry, x + rx, y);
		return (output..writeCharCode(90)).toString();
	}

	static String? ellipse(double cx, double cy, double rx, double ry) {
		if ((!(rx > 0.0)) || (!(ry > 0.0))) {
			return null;
		}
		StringBuffer output = StringBuffer();
		PathData.pair(output, 77, cx - rx, cy);
		PathData.arc(output, rx, ry, cx + rx, cy);
		PathData.arc(output, rx, ry, cx - rx, cy);
		return (output..writeCharCode(90)).toString();
	}

	static void arc(StringBuffer output, double rx, double ry, double x, double y) {
		(output..writeCharCode(65));
		PathData.number(output, rx);
		(output..writeCharCode(44));
		PathData.number(output, ry);
		(output..write(",0,0,1," ?? ""));
		PathData.number(output, x);
		(output..writeCharCode(44));
		PathData.number(output, y);
	}

	static double coordinate(String? Function(String) attribute, String name) {
		Uint16List t5788_a = chars(attribute(name) ?? "");
		int t5789_p = CharSpan.trimCharSpan(t5788_a, 0, t5788_a.length);
		int t5790_o = t5789_p ~/ 67108864;
		int t5791_n = t5789_p % 67108864;
		Uint16List text_a = t5788_a;
		int text_o = t5790_o;
		int text_n = t5791_n;
		if (CharSpan.endsWithCharSpanCharSpan(text_a, text_o, text_n, chars("px"), 0, 2)) {
			int t5792_o = text_o;
			int t5793_n = text_n - 2;
			text_a = text_a;
			text_o = t5792_o;
			text_n = t5793_n;
		}
		Int32List at = Int32List(1);
		at[0] = 0;
		Float64List value = Float64List(1);
		return (Affine.tryNumber(text_a, text_o, text_n, at, value) && (at[0] == text_n)) ? value[0] : 0.0;
	}

	static void point(StringBuffer output, int command, Affine transform, double x, double y) {
		(double, double) t5794_t = transform.apply(x, y);
		double px = t5794_t.$1;
		double py = t5794_t.$2;
		PathData.pair(output, command, px, py);
	}

	static void pair(StringBuffer output, int command, double x, double y) {
		(output..writeCharCode(command));
		PathData.number(output, x);
		(output..writeCharCode(44));
		PathData.number(output, y);
	}

	static void single(StringBuffer output, int command, double value) {
		(output..writeCharCode(command));
		PathData.number(output, value);
	}

	static void number(StringBuffer output, double value) {
		int buffer_n = 32;
		int buffer_o = stack.allocU16(buffer_n);
		Uint16List buffer_a = stack.u16;
		final buffer_ma = buffer_a;
		final buffer_mo = buffer_o;
		try {
			double rounded = MathRound.roundIn(value, 3, 1);
			int t5795_s = JsNumber.format((rounded == 0.0) ? 0.0 : rounded, buffer_a, buffer_o, buffer_n);
			(output..write((String.fromCharCodes(buffer_a, buffer_o, buffer_o + t5795_s)) ?? ""));
		} finally {
			stack.freeU16(buffer_ma, buffer_mo);
		}
	}

	static bool read(Uint16List text_a, int text_o, int text_n, Int32List at, Float64List numbers_a, int numbers_o, int numbers_n) {
		for (int i = 0; i < numbers_n; i++) {
			at[0] = PathData.skip(text_a, text_o, text_n, at[0]);
			int t5796_b = numbers_o + i;
			Float64List t5797_r = Float64List(1);
			t5797_r[0] = numbers_a[t5796_b];
			bool t5798_v;
			try {
				t5798_v = Affine.tryNumber(text_a, text_o, text_n, at, t5797_r);
			} finally {
				numbers_a[t5796_b] = t5797_r[0];
			}
			if (!t5798_v) {
				return false;
			}
		}
		return true;
	}

	static bool readArc(Uint16List text_a, int text_o, int text_n, Int32List at, Float64List numbers_a, int numbers_o, int numbers_n) {
		if (!PathData.read(text_a, text_o, text_n, at, numbers_a, numbers_o, 3)) {
			return false;
		}
		for (int i = 3; i < 5; i++) {
			at[0] = PathData.skip(text_a, text_o, text_n, at[0]);
			int t5800_p = 0;
			if ((at[0] >= text_n) || (!(((t5800_p = text_a[text_o + at[0]]) == 48) || (t5800_p == 49)))) {
				return false;
			}
			numbers_a[numbers_o + i] = (text_a[text_o + (at[0]++)] - 48).toDouble();
		}
		return PathData.read(text_a, text_o, text_n, at, numbers_a, numbers_o + 5, 7 - 5);
	}

	static int skip(Uint16List text_a, int text_o, int text_n, int at) {
		while ((at < text_n) && (CharIsWhiteSpace.isWhiteSpace(text_a[text_o + at]) || (text_a[text_o + at] == 44))) {
			at++;
		}
		return at;
	}
}
