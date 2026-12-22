// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GanttDayjs {
	static const String DefaultFormat = "YYYY-MM-DDTHH:mm:ssZ";
	static final List<String?> Weekdays = GanttDayjs.buildWeekdays();
	static final List<String?> Months = GanttDayjs.buildMonths();
	static final List<String?> Suffixes = GanttDayjs.buildSuffixes();

	static List<String?> buildWeekdays() {
		return <String?>["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
	}

	static List<String?> buildMonths() {
		return <String?>["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
	}

	static double parseStrict(String text, String format, double now) {
		double time = GanttDayjs.parseFormattedInput(text, format, now);
		return (text == GanttDayjs.format(time, format)) ? time : double.nan;
	}

	static String format(double time, String format) {
		if (time.isNaN) {
			return "Invalid Date";
		}
		String text = (format.length > 0) ? format : "YYYY-MM-DDTHH:mm:ssZ";
		return GanttDayjs.coreFormat(time, GanttDayjs.advancedFormat(time, text));
	}

	static double add(double time, double number, String unit) {
		return (unit == "M") ? GanttDayjs.setMonthOrYear(time, JsDate.month(time) + number, true) : ((unit == "y") ? GanttDayjs.setMonthOrYear(time, JsDate.year(time) + number, false) : ((unit == "d") ? JsDate.setDate(time, JsDate.date(time) + GanttDayjs.jsRound(number)) : ((unit == "w") ? JsDate.setDate(time, JsDate.date(time) + GanttDayjs.jsRound(7.0 * number)) : ((unit == "h") ? JsDate.timeClip(time + (number * 3600000.0)) : ((unit == "m") ? JsDate.timeClip(time + (number * 60000.0)) : ((unit == "s") ? JsDate.timeClip(time + (number * 1000.0)) : JsDate.timeClip(time + number)))))));
	}

	static double isoWeekday(double time) {
		double day = JsDate.weekDay(time);
		return (day == 0.0) ? 7.0 : day;
	}

	static double jsRound(double value) {
		return (value + 0.5).floorToDouble();
	}

	static double setMonthOrYear(double time, double value, bool month) {
		double first = JsDate.setDate(time, 1.0);
		first = month ? JsDate.setMonth(first, value) : JsDate.setFullYear(first, value);
		if (first.isNaN) {
			return double.nan;
		}
		double daysInMonth = JsDate.date(JsDate.local(JsDate.year(first), JsDate.month(first) + 1.0, 0.0, 0.0, 0.0, 0.0, 0.0));
		return JsDate.setDate(first, math.min(JsDate.date(time), daysInMonth));
	}

	static double parseFormattedInput(String input, String format, double now) {
		if ((format == "x") || (format == "X")) {
			return JsDate.timeClip((((format == "X") ? 1000 : 1).toDouble()) * JsDate.toNumber(chars(input), 0, input.length));
		}
		if (GanttDayjs.hasLocalizedToken(format)) {
			return double.nan;
		}
		List<GanttDayjsFormatToken> tokens = GanttDayjs.tokens(format);
		if (tokens.length == 0) {
			return double.nan;
		}
		GanttDayjsParsedTime parsed = GanttDayjsParsedTime();
		if (!parsed.read(tokens, input)) {
			return double.nan;
		}
		bool? t11610_p;
		if ((t11610_p = parsed.Afternoon) != null) {
			if (t11610_p!) {
				double? t11611_p;
				if (((t11611_p = parsed.Hours) != null) && (t11611_p! < 12.0)) {
					parsed.Hours = t11611_p! + 12.0;
				}
			} else {
				double? t11612_p;
				if (((t11612_p = parsed.Hours) != null) && (t11612_p! == 12.0)) {
					parsed.Hours = 0.0;
				}
			}
		}
		double year = parsed.Year ?? 0.0;
		double month = parsed.Month ?? 0.0;
		bool hasYear = GanttDayjs.truthy(parsed.Year);
		bool hasMonth = GanttDayjs.truthy(parsed.Month);
		double d = (parsed.DayIsText || GanttDayjs.truthy(parsed.Day)) ? parsed.Day! : (((!hasYear) && (!hasMonth)) ? JsDate.date(now) : 1.0);
		double y = hasYear ? year : JsDate.year(now);
		double m = 0.0;
		if (!(hasYear && (!hasMonth))) {
			m = (month > 0.0) ? (month - 1.0) : JsDate.month(now);
		}
		double h = GanttDayjs.truthy(parsed.Hours) ? parsed.Hours! : 0.0;
		double min = GanttDayjs.truthy(parsed.Minutes) ? parsed.Minutes! : 0.0;
		double s = GanttDayjs.truthy(parsed.Seconds) ? parsed.Seconds! : 0.0;
		double ms = GanttDayjs.truthy(parsed.Milliseconds) ? parsed.Milliseconds! : 0.0;
		double? t11613_p;
		if ((t11613_p = parsed.ZoneOffset) != null) {
			return JsDate.utc(y, m, d, h, min, s, ms + ((t11613_p! * 60.0) * 1000.0));
		}
		double date = JsDate.local(y, m, d, h, min, s, ms);
		return GanttDayjs.truthy(parsed.Week) ? double.nan : date;
	}

	static bool truthy(double? value) {
		return ((value != null) && (value! != 0.0)) && (!value!.isNaN);
	}

	static bool hasLocalizedToken(String format) {
		int at = 0;
		while (at < format.length) {
			int t11614_p = 0;
			if (((format.codeUnitAt(at) == 91) && ((identical(t11614_p = GanttDayjs.bracketEnd(format, at), t11614_p)) || true)) && (t11614_p > 0)) {
				at = t11614_p + 1;
				continue;
			}
			int t11615_p;
			if (((t11615_p = format.codeUnitAt(at)) == 76) || (t11615_p == 108)) {
				return true;
			}
			at++;
		}
		return false;
	}

	static int bracketEnd(String text, int at) {
		int close = SpanIndexOf.indexOfCharSpanChar(chars(text), at + 1, text.length - (at + 1), 93);
		return (close > 0) ? ((at + 1) + close) : (-1);
	}

	static List<GanttDayjsFormatToken> tokens(String format) {
		List<GanttDayjsFormatToken> tokens = <GanttDayjsFormatToken>[];
		int at = 0;
		while (at < format.length) {
			int c = format.codeUnitAt(at);
			if (c == 91) {
				Uint16List run_a = chars(format);
				int run_o = at + 1;
				int run_n = format.length - (at + 1);
				int nextOpen = SpanIndexOf.indexOfCharSpanChar(run_a, run_o, run_n, 91);
				if (nextOpen >= 0) {
					int t11616_o = run_o;
					int t11617_n = nextOpen;
					run_a = run_a;
					run_o = t11616_o;
					run_n = t11617_n;
				}
				int close = CharSpan.lastIndexOfCharSpanChar(run_a, run_o, run_n, 93);
				if (close >= 0) {
					int t11618_b = close + 2;
					String token = format.substring(at, at + t11618_b);
					Uint16List literal_a = chars(token);
					int literal_o = 1;
					int literal_n = token.length - 1;
					if ((literal_n > 0) && (literal_a[literal_o + (literal_n - 1)] == 93)) {
						int t11619_o = literal_o;
						int t11620_n = literal_n - 1;
						literal_a = literal_a;
						literal_o = t11619_o;
						literal_n = t11620_n;
					}
					tokens.add(GanttDayjsFormatToken.ofGanttDayjsTokenKindInt(0, literal_n));
					at += token.length;
					continue;
				}
			}
			if (GanttDayjs.isSeparator(c)) {
				int end = at;
				while ((end < format.length) && GanttDayjs.isSeparator(format.codeUnitAt(end))) {
					end++;
				}
				tokens.add(GanttDayjsFormatToken.ofGanttDayjsTokenKindInt(0, end - at));
				at = end;
				continue;
			}
			(int, int) t11621_t = GanttDayjs.tokenAt(format, at);
			int kind = t11621_t.$1;
			int length = t11621_t.$2;
			if (length > 0) {
				tokens.add(GanttDayjsFormatToken.ofGanttDayjsTokenKindInt(kind, length));
				at += length;
				continue;
			}
			at++;
		}
		return tokens;
	}

	static bool isSeparator(int c) {
		return ((((((((c == 45) || (c == 95)) || (c == 58)) || (c == 47)) || (c == 46)) || (c == 44)) || (c == 40)) || (c == 41)) || PreambleParser.isSpace(c);
	}

	static (int, int) tokenAt(String format, int at) {
		int run(int max) => GanttDayjs.runOf(chars(format), at, format.length - at, max);
		Uint16List rest_a = chars(format);
		int rest_o = at;
		int rest_n = format.length - at;
		int c = rest_a[rest_o];
		if (c == 65) {
			return (1, 1);
		} else if (c == 97) {
			return (2, 1);
		} else if (c == 81) {
			return (3, 1);
		} else if (c == 89) {
			return CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("YYYY"), 0, 4) ? (21, 4) : ((run(2) == 2) ? (20, 2) : (19, 1));
		} else if (c == 119) {
			return (run(2) == 2) ? (14, 2) : (13, 1);
		} else if (c == 77) {
			int monthRun = run(4);
			return (monthRun == 1) ? (15, 1) : ((monthRun == 2) ? (16, 2) : ((monthRun == 3) ? (17, 3) : (18, 4)));
		} else if (c == 68) {
			return CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("Do"), 0, 2) ? (12, 2) : ((run(2) == 2) ? (11, 2) : (10, 1));
		} else if ((c == 104) || (c == 72)) {
			return (9, run(2));
		} else if (c == 109) {
			return (8, run(2));
		} else if (c == 115) {
			return (7, run(2));
		} else if (c == 83) {
			int fractionRun = run(3);
			return (fractionRun == 1) ? (4, 1) : ((fractionRun == 2) ? (5, 2) : (6, 3));
		} else if (c == 122) {
			return (0, 1);
		} else if (c == 90) {
			return (22, run(2));
		} else {
			return (0, 0);
		}
	}

	static String ordinal(double n) {
		double v = n.remainder(100.0);
		double index = (v - 20.0).remainder(10.0);
		String suffix = ((index >= 0.0) && (index <= 3.0)) ? GanttDayjs.Suffixes[index.toInt()]! : (((v >= 0.0) && (v <= 3.0)) ? GanttDayjs.Suffixes[v.toInt()]! : GanttDayjs.Suffixes[0]!);
		return "${JsNumber.toString_(n)}${suffix}";
	}

	static List<String?> buildSuffixes() {
		return <String?>["th", "st", "nd", "rd"];
	}

	static String advancedFormat(double time, String format) {
		int t11627_b = format.length + 8;
		StringBuffer output = StringBuffer();
		int at = 0;
		while (at < format.length) {
			Uint16List rest_a = chars(format);
			int rest_o = at;
			int rest_n = format.length - at;
			int c = rest_a[rest_o];
			int t11628_p = 0;
			if (((c == 91) && ((identical(t11628_p = GanttDayjs.bracketEnd(format, at), t11628_p)) || true)) && (t11628_p > 0)) {
				StringBuilderMembers.append(output, format, at, (t11628_p - at) + 1);
				at = t11628_p + 1;
				continue;
			}
			if (c == 81) {
				(output..write(GanttDayjs.number(((JsDate.month(time) + 1.0) / 3.0).ceilToDouble()) ?? ""));
				at++;
				continue;
			} else if (c == 119) {
				throw GanttScriptException("_this.week is not a function");
			} else if (c == 87) {
				{
					int length = CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("WW"), 0, 2) ? 2 : 1;
					(output..write(GanttDayjs.pad(GanttDayjs.number(GanttDayjs.isoWeek(time)), length) ?? ""));
					at += length;
					continue;
				}
			} else if (c == 122) {
				throw GanttScriptException("_this.offsetName is not a function");
			} else if ((c == 103) && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("gggg"), 0, 4)) {
				throw GanttScriptException("_this.weekYear is not a function");
			} else if ((c == 71) && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("GGGG"), 0, 4)) {
				(output..write(GanttDayjs.number(GanttDayjs.isoWeekYear(time)) ?? ""));
				at += 4;
				continue;
			} else if ((c == 68) && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("Do"), 0, 2)) {
				((((output..writeCharCode(91))..write(GanttDayjs.ordinal(JsDate.date(time)) ?? "")))..writeCharCode(93));
				at += 2;
				continue;
			} else if (c == 88) {
				(output..write(GanttDayjs.number((time / 1000.0).floorToDouble()) ?? ""));
				at++;
				continue;
			} else if (c == 120) {
				(output..write(GanttDayjs.number(time) ?? ""));
				at++;
				continue;
			} else if (c == 107) {
				{
					int length = CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("kk"), 0, 2) ? 2 : 1;
					double hours = JsDate.hours(time);
					(output..write(GanttDayjs.pad(GanttDayjs.number((hours == 0.0) ? 24.0 : hours), length) ?? ""));
					at += length;
					continue;
				}
			} else {
				(output..writeCharCode(c));
				at++;
				continue;
			}
		}
		return output.toString();
	}

	static String coreFormat(double time, String format) {
		int t11629_b = format.length + 8;
		StringBuffer output = StringBuffer();
		int at = 0;
		while (at < format.length) {
			Uint16List rest_a = chars(format);
			int rest_o = at;
			int rest_n = format.length - at;
			int c = rest_a[rest_o];
			int t11630_p = 0;
			if (((c == 91) && ((identical(t11630_p = GanttDayjs.bracketEnd(format, at), t11630_p)) || true)) && (t11630_p > 0)) {
				StringBuilderMembers.append(output, format, at + 1, (t11630_p - at) - 1);
				at = t11630_p + 1;
				continue;
			}
			int from = at;
			int run(int max) => GanttDayjs.runOf(chars(format), from, format.length - from, max);
			int length = 0;
			String? text = null;
			if ((c == 89) && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("YYYY"), 0, 4)) {
				length = 4;
				text = GanttDayjs.pad(GanttDayjs.number(JsDate.year(time)), 4);
			} else if ((c == 89) && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("YY"), 0, 2)) {
				length = 2;
				String year = GanttDayjs.number(JsDate.year(time));
				text = (year.length > 2) ? year.substring(year.length - 2, year.length) : year;
			} else if (c == 77) {
				length = run(4);
				double month = JsDate.month(time);
				int t11631_s;
				text = ((t11631_s = length) == 1) ? GanttDayjs.number(month + 1.0) : ((t11631_s == 2) ? GanttDayjs.pad(GanttDayjs.number(month + 1.0), 2) : ((t11631_s == 3) ? GanttDayjs.Months[month.toInt()]!.substring(0, 3) : GanttDayjs.Months[month.toInt()]!));
			} else if (c == 68) {
				length = run(2);
				text = (length == 1) ? GanttDayjs.number(JsDate.date(time)) : GanttDayjs.pad(GanttDayjs.number(JsDate.date(time)), 2);
			} else if (c == 100) {
				length = run(4);
				int day = JsDate.weekDay(time).toInt();
				int t11632_s;
				text = ((t11632_s = length) == 1) ? GanttDayjs.number(day.toDouble()) : ((t11632_s == 2) ? GanttDayjs.Weekdays[day]!.substring(0, 2) : ((t11632_s == 3) ? GanttDayjs.Weekdays[day]!.substring(0, 3) : GanttDayjs.Weekdays[day]!));
			} else if (c == 72) {
				length = run(2);
				text = GanttDayjs.pad(GanttDayjs.number(JsDate.hours(time)), length);
			} else if (c == 104) {
				length = run(2);
				double hours = JsDate.hours(time).remainder(12.0);
				text = GanttDayjs.pad(GanttDayjs.number((hours == 0.0) ? 12.0 : hours), length);
			} else if ((c == 97) || (c == 65)) {
				length = 1;
				text = (JsDate.hours(time) < 12.0) ? ((c == 97) ? "am" : "AM") : ((c == 97) ? "pm" : "PM");
			} else if (c == 109) {
				length = run(2);
				text = GanttDayjs.pad(GanttDayjs.number(JsDate.minutes(time)), length);
			} else if (c == 115) {
				length = run(2);
				text = GanttDayjs.pad(GanttDayjs.number(JsDate.seconds(time)), length);
			} else if (c == 90) {
				length = run(2);
				text = (length == 1) ? "+00:00" : "+0000";
			} else if ((c == 83) && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("SSS"), 0, 3)) {
				length = 3;
				text = GanttDayjs.pad(GanttDayjs.number(JsDate.milliseconds(time)), 3);
			}
			if (text == null) {
				(output..writeCharCode(c));
				at++;
				continue;
			}
			(output..write(text! ?? ""));
			at += length;
		}
		return output.toString();
	}

	static String number(double value) {
		return JsNumber.toString_(value);
	}

	static int runOf(Uint16List text_a, int text_o, int text_n, int max) {
		int n = 0;
		while (((n < max) && (n < text_n)) && (text_a[text_o + n] == text_a[text_o])) {
			n++;
		}
		return n;
	}

	static String pad(String text, int length) {
		return (text.length >= length) ? text : "${StringRepeat.repeat(48, length - text.length)}${text}";
	}

	static double isoWeekYear(double time) {
		return JsDate.year(GanttDayjs.add(time, 4.0 - GanttDayjs.isoWeekday(time), "d"));
	}

	static double isoWeek(double time) {
		double thursday = GanttDayjs.add(time, 4.0 - GanttDayjs.isoWeekday(time), "d");
		double firstDay = JsDate.local(JsDate.year(thursday), 0.0, 1.0, 0.0, 0.0, 0.0, 0.0);
		double addDays = 4.0 - GanttDayjs.isoWeekday(firstDay);
		if (GanttDayjs.isoWeekday(firstDay) > 4.0) {
			addDays += 7.0;
		}
		double firstThursday = GanttDayjs.add(firstDay, addDays, "d");
		double weeks = (thursday - firstThursday) / 604800000.0;
		return ((weeks < 0.0) ? weeks.ceilToDouble() : weeks.floorToDouble()) + 1.0;
	}
}
