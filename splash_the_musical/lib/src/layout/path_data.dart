// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PathData {
	static const String Commands = "aAcChHlLmMqQsStTvVzZ";

	static List<PathSegment> parse(String d) {
		List<PathSegment> segments = <PathSegment>[];
		List<PathDataToken> tokens = PathData.tokenize(d) ?? (throw RoughPathException("roughjs cannot read the path data: it holds a character path-data-parser does not tokenize."));
		int mode = 0;
		int index = 0;
		PathDataToken token = tokens[index];
		while (!token.isEnd) {
			int paramsCount;
			if (mode == 0) {
				int t1296_p;
				if (((t1296_p = token.command) == 77) || (t1296_p == 109)) {
					index++;
					paramsCount = 2;
					mode = token.command;
				} else {
					return PathData.parse("M0,0${d}");
				}
			} else if (token.isNumber) {
				paramsCount = PathData.paramsCount(mode);
				if (paramsCount == 0) {
					throw RoughPathException("path-data-parser never ends on the number after '${String.fromCharCode(mode)}'.");
				}
			} else {
				index++;
				mode = token.command;
				paramsCount = PathData.paramsCount(mode);
			}
			if ((index + paramsCount) >= tokens.length) {
				throw RoughPathException("Path data ended short");
			}
			Float64List data = Float64List(paramsCount);
			for (int i = 0; i < paramsCount; i++) {
				PathDataToken numberToken = tokens[index + i];
				if (!numberToken.isNumber) {
					throw RoughPathException("Param not a number: ${String.fromCharCode(mode)},${numberToken.text}");
				}
				data[i] = numberToken.number;
			}
			segments.add(PathSegment.ofCharDoubleArray(mode, data));
			index += paramsCount;
			token = tokens[index];
			if (mode == 77) {
				mode = 76;
			}
			if (mode == 109) {
				mode = 108;
			}
		}
		return segments;
	}

	static List<PathSegment> absolutize(List<PathSegment> segments) {
		double cx = 0.0;
		double cy = 0.0;
		double subx = 0.0;
		double suby = 0.0;
		List<PathSegment> output = <PathSegment>[];
		List<PathSegment> t1297_l = segments;
		int t1298_n = t1297_l.length;
		for (int t1299_i = 0; t1299_i < t1298_n; t1299_i++) {
			PathSegment t1300_e = t1297_l[t1299_i];
			int key = t1300_e.key;
			Float64List? data = t1300_e.data;
			{
				if (key == 77) {
					output.add(PathSegment.ofCharDoubleArray(77, data!.sublist(0)));
					double t1301_d = data![0];
					double t1302_d = data![1];
					cx = t1301_d;
					cy = t1302_d;
					double t1303_d = data![0];
					double t1304_d = data![1];
					subx = t1303_d;
					suby = t1304_d;
				} else if (key == 109) {
					cx += data![0];
					cy += data![1];
					output.add(PathSegment.ofCharDoubleArray(77, Float64List.fromList([cx, cy])));
					subx = cx;
					suby = cy;
				} else if (key == 76) {
					output.add(PathSegment.ofCharDoubleArray(76, data!.sublist(0)));
					double t1305_d = data![0];
					double t1306_d = data![1];
					cx = t1305_d;
					cy = t1306_d;
				} else if (key == 108) {
					cx += data![0];
					cy += data![1];
					output.add(PathSegment.ofCharDoubleArray(76, Float64List.fromList([cx, cy])));
				} else if (key == 67) {
					output.add(PathSegment.ofCharDoubleArray(67, data!.sublist(0)));
					cx = data![4];
					cy = data![5];
				} else if (key == 99) {
					Float64List newData = PathData.relative(data!, cx, cy);
					output.add(PathSegment.ofCharDoubleArray(67, newData));
					cx = newData[4];
					cy = newData[5];
				} else if (key == 81) {
					output.add(PathSegment.ofCharDoubleArray(81, data!.sublist(0)));
					cx = data![2];
					cy = data![3];
				} else if (key == 113) {
					Float64List newData = PathData.relative(data!, cx, cy);
					output.add(PathSegment.ofCharDoubleArray(81, newData));
					cx = newData[2];
					cy = newData[3];
				} else if (key == 65) {
					output.add(PathSegment.ofCharDoubleArray(65, data!.sublist(0)));
					cx = data![5];
					cy = data![6];
				} else if (key == 97) {
					cx += data![5];
					cy += data![6];
					output.add(PathSegment.ofCharDoubleArray(65, Float64List.fromList([data![0], data![1], data![2], data![3], data![4], cx, cy])));
				} else if (key == 72) {
					output.add(PathSegment.ofCharDoubleArray(72, data!.sublist(0)));
					cx = data![0];
				} else if (key == 104) {
					cx += data![0];
					output.add(PathSegment.ofCharDoubleArray(72, Float64List.fromList([cx])));
				} else if (key == 86) {
					output.add(PathSegment.ofCharDoubleArray(86, data!.sublist(0)));
					cy = data![0];
				} else if (key == 118) {
					cy += data![0];
					output.add(PathSegment.ofCharDoubleArray(86, Float64List.fromList([cy])));
				} else if (key == 83) {
					output.add(PathSegment.ofCharDoubleArray(83, data!.sublist(0)));
					cx = data![2];
					cy = data![3];
				} else if (key == 115) {
					Float64List newData = PathData.relative(data!, cx, cy);
					output.add(PathSegment.ofCharDoubleArray(83, newData));
					cx = newData[2];
					cy = newData[3];
				} else if (key == 84) {
					output.add(PathSegment.ofCharDoubleArray(84, data!.sublist(0)));
					cx = data![0];
					cy = data![1];
				} else if (key == 116) {
					cx += data![0];
					cy += data![1];
					output.add(PathSegment.ofCharDoubleArray(84, Float64List.fromList([cx, cy])));
				} else if ((key == 90) || (key == 122)) {
					output.add(PathSegment.ofCharDoubleArray(90, Float64List.fromList([])));
					cx = subx;
					cy = suby;
				}
			}
		}
		return output;
	}

	static List<PathSegment> normalize(List<PathSegment> segments, bool nodeMath) {
		List<PathSegment> output = <PathSegment>[];
		int lastType = 0;
		double cx = 0.0;
		double cy = 0.0;
		double subx = 0.0;
		double suby = 0.0;
		double lcx = 0.0;
		double lcy = 0.0;
		List<PathSegment> t1307_l = segments;
		int t1308_n = t1307_l.length;
		for (int t1309_i = 0; t1309_i < t1308_n; t1309_i++) {
			PathSegment t1310_e = t1307_l[t1309_i];
			int key = t1310_e.key;
			Float64List? data = t1310_e.data;
			{
				if (key == 77) {
					output.add(PathSegment.ofCharDoubleArray(77, data!.sublist(0)));
					double t1311_d = data![0];
					double t1312_d = data![1];
					cx = t1311_d;
					cy = t1312_d;
					double t1313_d = data![0];
					double t1314_d = data![1];
					subx = t1313_d;
					suby = t1314_d;
				} else if (key == 67) {
					output.add(PathSegment.ofCharDoubleArray(67, data!.sublist(0)));
					cx = data![4];
					cy = data![5];
					lcx = data![2];
					lcy = data![3];
				} else if (key == 76) {
					output.add(PathSegment.ofCharDoubleArray(76, data!.sublist(0)));
					double t1315_d = data![0];
					double t1316_d = data![1];
					cx = t1315_d;
					cy = t1316_d;
				} else if (key == 72) {
					cx = data![0];
					output.add(PathSegment.ofCharDoubleArray(76, Float64List.fromList([cx, cy])));
				} else if (key == 86) {
					cy = data![0];
					output.add(PathSegment.ofCharDoubleArray(76, Float64List.fromList([cx, cy])));
				} else if (key == 83) {
					double cx1;
					double cy1;
					int t1317_p;
					if (((t1317_p = lastType) == 67) || (t1317_p == 83)) {
						cx1 = cx + (cx - lcx);
						cy1 = cy + (cy - lcy);
					} else {
						cx1 = cx;
						cy1 = cy;
					}
					output.add(PathSegment.ofCharDoubleArray(67, Float64List.fromList([cx1, cy1, data![0], data![1], data![2], data![3]])));
					lcx = data![0];
					lcy = data![1];
					cx = data![2];
					cy = data![3];
				} else if (key == 84) {
					double x = data![0];
					double y = data![1];
					double x1;
					double y1;
					int t1318_p;
					if (((t1318_p = lastType) == 81) || (t1318_p == 84)) {
						x1 = cx + (cx - lcx);
						y1 = cy + (cy - lcy);
					} else {
						x1 = cx;
						y1 = cy;
					}
					output.add(PathSegment.ofCharDoubleArray(67, PathData.quadraticAsCubic(cx, cy, x1, y1, x, y)));
					lcx = x1;
					lcy = y1;
					cx = x;
					cy = y;
				} else if (key == 81) {
					double x1 = data![0];
					double y1 = data![1];
					double x = data![2];
					double y = data![3];
					output.add(PathSegment.ofCharDoubleArray(67, PathData.quadraticAsCubic(cx, cy, x1, y1, x, y)));
					lcx = x1;
					lcy = y1;
					cx = x;
					cy = y;
				} else if (key == 65) {
					double r1 = data![0].abs();
					double r2 = data![1].abs();
					double angle = data![2];
					double largeArcFlag = data![3];
					double sweepFlag = data![4];
					double x = data![5];
					double y = data![6];
					if ((r1 == 0.0) || (r2 == 0.0)) {
						output.add(PathSegment.ofCharDoubleArray(67, Float64List.fromList([cx, cy, x, y, x, y])));
						cx = x;
						cy = y;
					} else if ((cx != x) || (cy != y)) {
						List<Float64List> t1319_l = PathData.arcToCubicCurves(cx, cy, x, y, r1, r2, angle, largeArcFlag, sweepFlag, nodeMath);
						int t1320_n = t1319_l.length;
						for (int t1321_i = 0; t1321_i < t1320_n; t1321_i++) {
							Float64List curve = t1319_l[t1321_i];
							{
								output.add(PathSegment.ofCharDoubleArray(67, curve));
							}
						}
						cx = x;
						cy = y;
					}
				} else if (key == 90) {
					output.add(PathSegment.ofCharDoubleArray(90, Float64List.fromList([])));
					cx = subx;
					cy = suby;
				}
				lastType = key;
			}
		}
		return output;
	}

	static Float64List relative(Float64List data, double cx, double cy) {
		Float64List newData = Float64List(data.length);
		for (int i = 0; i < data.length; i++) {
			newData[i] = data[i] + (((i.remainder(2)) != 0) ? cy : cx);
		}
		return newData;
	}

	static Float64List quadraticAsCubic(double cx, double cy, double x1, double y1, double x, double y) {
		return Float64List.fromList([cx + ((2.0 * (x1 - cx)) / 3.0), cy + ((2.0 * (y1 - cy)) / 3.0), x + ((2.0 * (x1 - x)) / 3.0), y + ((2.0 * (y1 - y)) / 3.0), x, y]);
	}

	static (double, double) rotate(double x, double y, double angleRad, bool nodeMath) {
		return ((x * FillMath.cos(angleRad, nodeMath)) - (y * FillMath.sin(angleRad, nodeMath)), (x * FillMath.sin(angleRad, nodeMath)) + (y * FillMath.cos(angleRad, nodeMath)));
	}

	static bool truthy(double value) {
		return (value != 0.0) && (!value.isNaN);
	}

	static List<Float64List> arcToCubicCurves(double x1, double y1, double x2, double y2, double r1, double r2, double angle, double largeArcFlag, double sweepFlag, bool nodeMath) {
		double angleRad = (3.141592653589793 * angle) / 180.0;
		(double, double) t1322_t = PathData.rotate(x1, y1, -angleRad, nodeMath);
		x1 = t1322_t.$1;
		y1 = t1322_t.$2;
		(double, double) t1323_t = PathData.rotate(x2, y2, -angleRad, nodeMath);
		x2 = t1323_t.$1;
		y2 = t1323_t.$2;
		double x = (x1 - x2) / 2.0;
		double y = (y1 - y2) / 2.0;
		double h = ((x * x) / (r1 * r1)) + ((y * y) / (r2 * r2));
		if (h > 1.0) {
			h = math.sqrt(h);
			r1 = h * r1;
			r2 = h * r2;
		}
		int sign = (largeArcFlag == sweepFlag) ? (-1) : 1;
		double r1Pow = r1 * r1;
		double r2Pow = r2 * r2;
		double left = ((r1Pow * r2Pow) - ((r1Pow * y) * y)) - ((r2Pow * x) * x);
		double right = ((r1Pow * y) * y) + ((r2Pow * x) * x);
		double k = (sign.toDouble()) * math.sqrt((left / right).abs());
		double cx = (((k * r1) * y) / r2) + ((x1 + x2) / 2.0);
		double cy = (((k * (-r2)) * x) / r1) + ((y1 + y2) / 2.0);
		double f1 = JsMath.asin(PathData.toFixed9((y1 - cy) / r2));
		double f2 = JsMath.asin(PathData.toFixed9((y2 - cy) / r2));
		if (x1 < cx) {
			f1 = 3.141592653589793 - f1;
		}
		if (x2 < cx) {
			f2 = 3.141592653589793 - f2;
		}
		if (f1 < 0.0) {
			f1 = 6.283185307179586 + f1;
		}
		if (f2 < 0.0) {
			f2 = 6.283185307179586 + f2;
		}
		if (PathData.truthy(sweepFlag) && (f1 > f2)) {
			f1 -= 6.283185307179586;
		}
		if ((!PathData.truthy(sweepFlag)) && (f2 > f1)) {
			f2 -= 6.283185307179586;
		}
		List<(double, double)> points = <(double, double)>[];
		PathData.arcPoints(x1, y1, x2, y2, r1, r2, sweepFlag, f1, f2, cx, cy, nodeMath, points);
		List<Float64List> curves = <Float64List>[];
		for (int i = 0; i < points.length; i += 3) {
			(double, double) t1324_t = PathData.rotate(points[i].$1, points[i].$2, angleRad, nodeMath);
			double a_1 = t1324_t.$1;
			double a_2 = t1324_t.$2;
			(double, double) t1325_t = PathData.rotate(points[i + 1].$1, points[i + 1].$2, angleRad, nodeMath);
			double b_1 = t1325_t.$1;
			double b_2 = t1325_t.$2;
			(double, double) t1326_t = PathData.rotate(points[i + 2].$1, points[i + 2].$2, angleRad, nodeMath);
			double c_1 = t1326_t.$1;
			double c_2 = t1326_t.$2;
			curves.add(Float64List.fromList([a_1, a_2, b_1, b_2, c_1, c_2]));
		}
		return curves;
	}

	static void arcPoints(double x1, double y1, double x2, double y2, double r1, double r2, double sweepFlag, double f1, double f2, double cx, double cy, bool nodeMath, List<(double, double)> points) {
		List<(double, double)> rest = <(double, double)>[];
		double df = f2 - f1;
		if (df.abs() > 2.0943951023931953) {
			double f2Old = f2;
			double x2Old = x2;
			double y2Old = y2;
			f2 = (PathData.truthy(sweepFlag) && (f2 > f1)) ? (f1 + 2.0943951023931953) : (f1 + (-2.0943951023931953));
			x2 = cx + (r1 * FillMath.cos(f2, nodeMath));
			y2 = cy + (r2 * FillMath.sin(f2, nodeMath));
			PathData.arcPoints(x2, y2, x2Old, y2Old, r1, r2, sweepFlag, f2, f2Old, cx, cy, nodeMath, rest);
		}
		df = f2 - f1;
		double c1 = FillMath.cos(f1, nodeMath);
		double s1 = FillMath.sin(f1, nodeMath);
		double c2 = FillMath.cos(f2, nodeMath);
		double s2 = FillMath.sin(f2, nodeMath);
		double t = JsMath.tan(df / 4.0);
		double hx = (1.3333333333333333 * r1) * t;
		double hy = (1.3333333333333333 * r2) * t;
		double m2X = x1 + (hx * s1);
		double m2Y = y1 - (hy * c1);
		points.add(((2.0 * x1) - m2X, (2.0 * y1) - m2Y));
		points.add((x2 + (hx * s2), y2 - (hy * c2)));
		points.add((x2, y2));
		listAddRange(points, rest);
	}

	static double toFixed9(double value) {
		if ((!value.isFinite) || (value.abs() >= 1E+21)) {
			return value;
		}
		int text_n = 123;
		int text_o = stack.allocU16(text_n);
		Uint16List text_a = stack.u16;
		final text_ma = text_a;
		final text_mo = text_o;
		try {
			int length = JsNumber.formatFixed(value, 9, text_a, text_o, text_n);
			return doubleParseSpan(text_a, text_o, length, 167);
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}

	static int paramsCount(int command) {
		return ((command == 65) || (command == 97)) ? 7 : (((command == 67) || (command == 99)) ? 6 : (((((command == 72) || (command == 104)) || (command == 86)) || (command == 118)) ? 1 : (((((((command == 76) || (command == 108)) || (command == 77)) || (command == 109)) || (command == 84)) || (command == 116)) ? 2 : (((((command == 81) || (command == 113)) || (command == 83)) || (command == 115)) ? 4 : 0))));
	}

	static List<PathDataToken>? tokenize(String d) {
		List<PathDataToken> tokens = <PathDataToken>[];
		int i = 0;
		while (i < d.length) {
			int c = d.codeUnitAt(i);
			if (((((c == 32) || (c == 9)) || (c == 13)) || (c == 10)) || (c == 44)) {
				i++;
			} else if ("aAcChHlLmMqQsStTvVzZ".contains(String.fromCharCode(c))) {
				tokens.add(PathDataToken.forCommand(c));
				i++;
			} else {
				int t1327_p;
				if ((t1327_p = PathData.numberLength(d, i)) > 0) {
					String text = d.substring(i, i + t1327_p);
					tokens.add(PathDataToken.forNumber(doubleParse(text, 167), text));
					i += t1327_p;
				} else {
					return null;
				}
			}
		}
		tokens.add(PathDataToken.End);
		return tokens;
	}

	static int numberLength(String d, int start) {
		int i = start;
		int t1328_p = 0;
		if ((i < d.length) && (((t1328_p = d.codeUnitAt(i)) == 45) || (t1328_p == 43))) {
			i++;
		}
		int integerDigits = PathData.digits(d, i);
		if (integerDigits > 0) {
			i += integerDigits;
			if ((i < d.length) && (d.codeUnitAt(i) == 46)) {
				i++;
				i += PathData.digits(d, i);
			}
		} else {
			int t1329_p = 0;
			if (((i < d.length) && (d.codeUnitAt(i) == 46)) && ((t1329_p = PathData.digits(d, i + 1)) > 0)) {
				i += 1 + t1329_p;
			} else {
				return 0;
			}
		}
		int t1330_p = 0;
		if ((i < d.length) && (((t1330_p = d.codeUnitAt(i)) == 101) || (t1330_p == 69))) {
			int e = i + 1;
			int t1331_p = 0;
			if ((e < d.length) && (((t1331_p = d.codeUnitAt(e)) == 45) || (t1331_p == 43))) {
				e++;
			}
			int t1332_p;
			if ((t1332_p = PathData.digits(d, e)) > 0) {
				i = e + t1332_p;
			}
		}
		return i - start;
	}

	static int digits(String d, int start) {
		int i = start;
		while ((i < d.length) && CharIsAscii.isAsciiDigit(d.codeUnitAt(i))) {
			i++;
		}
		return i - start;
	}
}
