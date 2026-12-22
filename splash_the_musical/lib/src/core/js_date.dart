// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class JsDate {
	static const double MsPerDay = 86400000.0;
	static const double MaxTime = 8640000000000000.0;
	static const int None = -2147483648;

	static double local(double year, double month, double date, double hours, double minutes, double seconds, double ms) {
		if (!year.isNaN) {
			double whole = year.truncateToDouble();
			if ((whole >= 0.0) && (whole <= 99.0)) {
				year = 1900.0 + whole;
			}
		}
		return JsDate.timeClip(JsDate.makeDate(JsDate.makeDay(year, month, date), JsDate.makeTime(hours, minutes, seconds, ms)));
	}

	static double utc(double year, double month, double date, double hours, double minutes, double seconds, double ms) {
		return JsDate.local(year, month, date, hours, minutes, seconds, ms);
	}

	static double timeClip(double time) {
		return ((!time.isFinite) || (time.abs() > 8640000000000000.0)) ? double.nan : (time.truncateToDouble() + 0.0);
	}

	static double makeTime(double hours, double minutes, double seconds, double ms) {
		if ((((!hours.isFinite) || (!minutes.isFinite)) || (!seconds.isFinite)) || (!ms.isFinite)) {
			return double.nan;
		}
		return (((hours.truncateToDouble() * 3600000.0) + (minutes.truncateToDouble() * 60000.0)) + (seconds.truncateToDouble() * 1000.0)) + ms.truncateToDouble();
	}

	static double makeDay(double year, double month, double date) {
		if (((!year.isFinite) || (!month.isFinite)) || (!date.isFinite)) {
			return double.nan;
		}
		double y = year.truncateToDouble();
		double m = month.truncateToDouble();
		double ym = y + (m / 12.0).floorToDouble();
		if (ym.abs() > 400000.0) {
			return double.nan;
		}
		double mn = m - ((m / 12.0).floorToDouble() * 12.0);
		return ((JsDate.daysFromCivil(ym.toInt(), (mn.toInt()) + 1, 1).toDouble()) + date.truncateToDouble()) - 1.0;
	}

	static double makeDate(double day, double time) {
		return ((!day.isFinite) || (!time.isFinite)) ? double.nan : ((day * 86400000.0) + time);
	}

	static double day(double time) {
		return (time / 86400000.0).floorToDouble();
	}

	static double timeWithinDay(double time) {
		return time - (JsDate.day(time) * 86400000.0);
	}

	static double year(double time) {
		return time.isNaN ? double.nan : (JsDate.civilFromDays(JsDate.day(time).toInt()).$1.toDouble());
	}

	static double month(double time) {
		return time.isNaN ? double.nan : ((JsDate.civilFromDays(JsDate.day(time).toInt()).$2 - 1).toDouble());
	}

	static double date(double time) {
		return time.isNaN ? double.nan : (JsDate.civilFromDays(JsDate.day(time).toInt()).$3.toDouble());
	}

	static double weekDay(double time) {
		if (time.isNaN) {
			return double.nan;
		}
		double day = (JsDate.day(time) + 4.0).remainder(7.0);
		return (day < 0.0) ? (day + 7.0) : day;
	}

	static double hours(double time) {
		return time.isNaN ? double.nan : (JsDate.timeWithinDay(time) / 3600000.0).floorToDouble();
	}

	static double minutes(double time) {
		return time.isNaN ? double.nan : ((JsDate.timeWithinDay(time) / 60000.0).floorToDouble().remainder(60.0));
	}

	static double seconds(double time) {
		return time.isNaN ? double.nan : ((JsDate.timeWithinDay(time) / 1000.0).floorToDouble().remainder(60.0));
	}

	static double milliseconds(double time) {
		return time.isNaN ? double.nan : (JsDate.timeWithinDay(time).remainder(1000.0));
	}

	static double setDate(double time, double date) {
		return time.isNaN ? double.nan : JsDate.timeClip(JsDate.makeDate(JsDate.makeDay(JsDate.year(time), JsDate.month(time), date), JsDate.timeWithinDay(time)));
	}

	static double setMonth(double time, double month) {
		return time.isNaN ? double.nan : JsDate.timeClip(JsDate.makeDate(JsDate.makeDay(JsDate.year(time), month, JsDate.date(time)), JsDate.timeWithinDay(time)));
	}

	static double setFullYear(double time, double year) {
		if (time.isNaN) {
			time = 0.0;
		}
		return JsDate.timeClip(JsDate.makeDate(JsDate.makeDay(year, JsDate.month(time), JsDate.date(time)), JsDate.timeWithinDay(time)));
	}

	static String yearText(double time) {
		return JsNumber.toString_(JsDate.year(time));
	}

	static double toNumber(Uint16List text_a, int text_o, int text_n) {
		int start = 0;
		int end = text_n;
		while ((start < end) && PreambleParser.isSpace(text_a[text_o + start])) {
			start++;
		}
		while ((end > start) && PreambleParser.isSpace(text_a[text_o + (end - 1)])) {
			end--;
		}
		int t18870_o = text_o + start;
		int t18871_n = end - start;
		text_a = text_a;
		text_o = t18870_o;
		text_n = t18871_n;
		if (text_n == 0) {
			return 0.0;
		}
		int t18872_p = 0;
		if (((text_n > 2) && (text_a[text_o] == 48)) && ((((t18872_p = text_a[text_o + 1] | 32) == 120) || (t18872_p == 111)) || (t18872_p == 98))) {
			int t18873_s;
			int radix = ((t18873_s = text_a[text_o + 1] | 32) == 120) ? 16 : ((t18873_s == 111) ? 8 : 2);
			double value = 0.0;
			Uint16List t18874_a = text_a;
			int t18875_o = text_o + 2;
			int t18876_n = text_n - 2;
			for (int t18877_i = 0; t18877_i < t18876_n; t18877_i++) {
				int c = t18874_a[t18875_o + t18877_i];
				{
					int digit = CharIsAscii.isAsciiDigit(c) ? (c - 48) : (CharIsAscii.isAsciiLetter(c) ? (((c | 32) - 97) + 10) : 99);
					if (digit >= radix) {
						return double.nan;
					}
					value = (value * (radix.toDouble())) + (digit.toDouble());
				}
			}
			return value;
		}
		double sign = 1.0;
		Uint16List body_a = text_a;
		int body_o = text_o;
		int body_n = text_n;
		int t18878_p;
		if (((t18878_p = body_a[body_o]) == 43) || (t18878_p == 45)) {
			sign = ((body_a[body_o] == 45) ? (-1) : 1).toDouble();
			int t18879_o = body_o + 1;
			int t18880_n = body_n - 1;
			body_a = body_a;
			body_o = t18879_o;
			body_n = t18880_n;
		}
		if (CharSpan.sequenceEqual(body_a, body_o, body_n, chars("Infinity"), 0, 8)) {
			return sign * double.infinity;
		}
		Float64List number = Float64List(1);
		return (JsDate.isDecimalLiteral(body_a, body_o, body_n) && (doubleTryParseSpan(body_a, body_o, body_n, 160, number))) ? (sign * number[0]) : double.nan;
	}

	static bool isDecimalLiteral(Uint16List text_a, int text_o, int text_n) {
		int at = 0;
		int digits = 0;
		while ((at < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + at])) {
			at++;
			digits++;
		}
		if ((at < text_n) && (text_a[text_o + at] == 46)) {
			at++;
			while ((at < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + at])) {
				at++;
				digits++;
			}
		}
		if (digits == 0) {
			return false;
		}
		if ((at < text_n) && ((text_a[text_o + at] | 32) == 101)) {
			at++;
			int t18881_p = 0;
			if ((at < text_n) && (((t18881_p = text_a[text_o + at]) == 43) || (t18881_p == 45))) {
				at++;
			}
			int exponent = at;
			while ((at < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + at])) {
				at++;
			}
			if (at == exponent) {
				return false;
			}
		}
		return at == text_n;
	}

	static double parse(Uint16List text_a, int text_o, int text_n) {
		return (JsDateDateStringParser.ofCharSpan(text_a, text_o, text_n)).parse();
	}

	static int daysFromCivil(int year, int month, int day) {
		year -= (month <= 2) ? 1 : 0;
		int era = ((year >= 0) ? year : (year - 399)) ~/ 400;
		int yearOfEra = year - (era * 400);
		int dayOfYear = ((((153 * (month + ((month > 2) ? (-3) : 9))) + 2) ~/ 5) + day) - 1;
		int dayOfEra = (((yearOfEra * 365) + (yearOfEra ~/ 4)) - (yearOfEra ~/ 100)) + (dayOfYear);
		return ((era * 146097) + dayOfEra) - 719468;
	}

	static (int, int, int) civilFromDays(int days) {
		days += 719468;
		int era = ((days >= 0) ? days : (days - 146096)) ~/ 146097;
		int dayOfEra = days - (era * 146097);
		int yearOfEra = (((dayOfEra - (dayOfEra ~/ 1460)) + (dayOfEra ~/ 36524)) - (dayOfEra ~/ 146096)) ~/ 365;
		int year = yearOfEra + (era * 400);
		int dayOfYear = dayOfEra - (((365 * yearOfEra) + (yearOfEra ~/ 4)) - (yearOfEra ~/ 100));
		int monthPart = ((5 * dayOfYear) + 2) ~/ 153;
		int date = ((dayOfYear - (((153 * monthPart) + 2) ~/ 5)) + 1).toSigned(32);
		int month = ((monthPart < 10) ? (monthPart + 3) : (monthPart - 9)).toSigned(32);
		return (year + ((month <= 2) ? 1 : 0), month, date);
	}
}
