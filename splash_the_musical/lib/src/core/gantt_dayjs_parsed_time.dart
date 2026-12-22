// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttDayjsParsedTime {
	double? Year = null;
	double? Month = null;
	double? Day = null;
	bool DayIsText = false;
	double? Hours = null;
	double? Minutes = null;
	double? Seconds = null;
	double? Milliseconds = null;
	double? Week = null;
	bool? Afternoon = null;
	double? ZoneOffset = null;

	bool read(List<GanttDayjsFormatToken> tokens, String input) {
		int start = 0;
		List<GanttDayjsFormatToken> t11633_l = tokens;
		int t11634_n = t11633_l.length;
		for (int t11635_i = 0; t11635_i < t11634_n; t11635_i++) {
			GanttDayjsFormatToken token = t11633_l[t11635_i];
			{
				if (token.kind == 0) {
					start += token.length;
					continue;
				}
				Uint16List part__a = (start < input.length) ? chars(input) : (Uint16List.fromList([]));
				int part__o = (start < input.length) ? start : 0;
				int part__n = (start < input.length) ? (input.length - start) : 0;
				(int, int) t11636_t = GanttDayjsParsedTime.match(token.kind, part__a, part__o, part__n);
				int at = t11636_t.$1;
				int length = t11636_t.$2;
				if (at < 0) {
					return false;
				}
				String value = String.fromCharCodes(part__a, part__o + at, (part__o + at) + length);
				if (!this.apply(token.kind, value)) {
					return false;
				}
				int first = input.indexOf(value);
				input = "${input.substring(0, 0 + first)}${input.substring(first + value.length)}";
			}
		}
		return true;
	}

	bool apply(int kind, String value) {
		if (kind == 1) {
			this.Afternoon = value == "PM";
		} else if (kind == 2) {
			this.Afternoon = value == "pm";
		} else if (kind == 3) {
			this.Month = ((GanttDayjsParsedTime.number(value) - 1.0) * 3.0) + 1.0;
		} else if (kind == 4) {
			this.Milliseconds = GanttDayjsParsedTime.number(value) * 100.0;
		} else if (kind == 5) {
			this.Milliseconds = GanttDayjsParsedTime.number(value) * 10.0;
		} else if (kind == 6) {
			this.Milliseconds = GanttDayjsParsedTime.number(value);
		} else if (kind == 7) {
			this.Seconds = GanttDayjsParsedTime.number(value);
		} else if (kind == 8) {
			this.Minutes = GanttDayjsParsedTime.number(value);
		} else if (kind == 9) {
			this.Hours = GanttDayjsParsedTime.number(value);
		} else if ((kind == 10) || (kind == 11)) {
			this.Day = GanttDayjsParsedTime.number(value);
			this.DayIsText = false;
		} else if (kind == 12) {
			String digits = GanttDayjsParsedTime.digitRun(value);
			if (digits.length == 0) {
				return false;
			}
			this.Day = GanttDayjsParsedTime.number(digits);
			this.DayIsText = true;
			for (int i = 1; i <= 31; i++) {
				if (GanttDayjs.ordinal(i.toDouble()) == value) {
					this.Day = i.toDouble();
					this.DayIsText = false;
				}
			}
		} else if ((kind == 13) || (kind == 14)) {
			this.Week = GanttDayjsParsedTime.number(value);
		} else if ((kind == 15) || (kind == 16)) {
			this.Month = GanttDayjsParsedTime.number(value);
		} else if ((kind == 17) || (kind == 18)) {
			int index = -1;
			for (int i = 0; i < GanttDayjs.Months.length; i++) {
				if ((kind == 17) ? CharSpan.sequenceEqual(chars(GanttDayjs.Months[i]!), 0, 3, chars(value), 0, value.length) : (GanttDayjs.Months[i]! == value)) {
					index = i;
					break;
				}
			}
			if (index < 0) {
				return false;
			}
			this.Month = (index + 1).toDouble();
		} else if (kind == 19) {
			this.Year = GanttDayjsParsedTime.number(value);
		} else if (kind == 20) {
			double two = GanttDayjsParsedTime.number(value);
			this.Year = two + (((two > 68.0) ? 1900 : 2000).toDouble());
		} else if (kind == 21) {
			this.Year = GanttDayjsParsedTime.number(value);
		} else if (kind == 22) {
			this.ZoneOffset = GanttDayjsParsedTime.offsetFromString(value);
		}
		return true;
	}

	static double number(String value) {
		return JsDate.toNumber(chars(value), 0, value.length);
	}

	static String digitRun(String value) {
		int start = 0;
		while ((start < value.length) && (!CharIsAscii.isAsciiDigit(value.codeUnitAt(start)))) {
			start++;
		}
		int end = start;
		while ((end < value.length) && CharIsAscii.isAsciiDigit(value.codeUnitAt(end))) {
			end++;
		}
		return value.substring(start, end);
	}

	static double offsetFromString(String text) {
		if ((text.length == 0) || (text == "Z")) {
			return 0.0;
		}
		double hours = JsDate.toNumber(chars(text), 1, 2);
		double minutes = (text.length >= 5) ? JsDate.toNumber(chars(text), text.length - 2, 2) : 0.0;
		double total = (hours * 60.0) + minutes;
		return (total == 0.0) ? 0.0 : ((text.codeUnitAt(0) == 43) ? (-total) : total);
	}

	static (int, int) match(int kind, Uint16List part__a, int part__o, int part__n) {
		if ((kind == 3) || (kind == 4)) {
			return GanttDayjsParsedTime.digits(part__a, part__o, part__n, 1, 1);
		} else if (((((kind == 5) || (kind == 11)) || (kind == 14)) || (kind == 16)) || (kind == 20)) {
			return GanttDayjsParsedTime.digits(part__a, part__o, part__n, 2, 2);
		} else if (kind == 6) {
			return GanttDayjsParsedTime.digits(part__a, part__o, part__n, 3, 3);
		} else if (kind == 21) {
			return GanttDayjsParsedTime.digits(part__a, part__o, part__n, 4, 4);
		} else if ((((((kind == 7) || (kind == 8)) || (kind == 9)) || (kind == 10)) || (kind == 13)) || (kind == 15)) {
			return GanttDayjsParsedTime.digits(part__a, part__o, part__n, 1, 2);
		} else if (kind == 19) {
			for (int i = 0; i < part__n; i++) {
				int t11642_p;
				int digitsAt = (((((t11642_p = part__a[part__o + i]) == 43) || (t11642_p == 45)) && ((i + 1) < part__n)) && CharIsAscii.isAsciiDigit(part__a[part__o + (i + 1)])) ? (i + 1) : (CharIsAscii.isAsciiDigit(part__a[part__o + i]) ? i : (-1));
				if (digitsAt >= 0) {
					int end = digitsAt;
					while ((end < part__n) && CharIsAscii.isAsciiDigit(part__a[part__o + end])) {
						end++;
					}
					return (i, end - i);
				}
			}
			return (-1, 0);
		} else if (kind == 22) {
			for (int i = 0; i < part__n; i++) {
				int t11643_p;
				if ((((((t11643_p = part__a[part__o + i]) == 43) || (t11643_p == 45)) && ((i + 2) < part__n)) && CharIsAscii.isAsciiDigit(part__a[part__o + (i + 1)])) && CharIsAscii.isAsciiDigit(part__a[part__o + (i + 2)])) {
					int end = i + 3;
					if ((end < part__n) && (part__a[part__o + end] == 58)) {
						end++;
					}
					if ((((end + 1) < part__n) && CharIsAscii.isAsciiDigit(part__a[part__o + end])) && CharIsAscii.isAsciiDigit(part__a[part__o + (end + 1)])) {
						end += 2;
					}
					return (i, end - i);
				}
				if (part__a[part__o + i] == 90) {
					return (i, 1);
				}
			}
			return (-1, 0);
		} else {
			for (int i = 0; i < part__n; i++) {
				int end = i;
				while ((end < part__n) && CharIsAscii.isAsciiDigit(part__a[part__o + end])) {
					end++;
				}
				int wordStart = end;
				while ((end < part__n) && GanttDayjsParsedTime.isWordChar(part__a[part__o + end])) {
					end++;
				}
				if (end > wordStart) {
					return (i, end - i);
				}
			}
			return (-1, 0);
		}
	}

	static bool isWordChar(int c) {
		return ((!CharIsAscii.isAsciiDigit(c)) && (!(((((((c == 45) || (c == 95)) || (c == 58)) || (c == 47)) || (c == 44)) || (c == 40)) || (c == 41)))) && (!PreambleParser.isSpace(c));
	}

	static (int, int) digits(Uint16List part__a, int part__o, int part__n, int min, int max) {
		for (int i = 0; i < part__n; i++) {
			int length = 0;
			while (((length < max) && ((i + length) < part__n)) && CharIsAscii.isAsciiDigit(part__a[part__o + (i + length)])) {
				length++;
			}
			if (length >= min) {
				return (i, length);
			}
		}
		return (-1, 0);
	}
}
