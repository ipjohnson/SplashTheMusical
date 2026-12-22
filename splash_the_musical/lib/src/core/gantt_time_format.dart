// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GanttTimeFormat {
	static final List<String?> Days = GanttTimeFormat.buildDays();
	static final List<String?> ShortDays = GanttTimeFormat.buildShortDays();
	static final List<String?> Months = GanttTimeFormat.buildMonths();
	static final List<String?> ShortMonths = GanttTimeFormat.buildShortMonths();

	static List<String?> buildDays() {
		return <String?>["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
	}

	static List<String?> buildShortDays() {
		return <String?>["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];
	}

	static List<String?> buildMonths() {
		return <String?>["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
	}

	static List<String?> buildShortMonths() {
		return <String?>["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
	}

	static String format(String specifier, double date) {
		if (specifier == null) {
			throw ArgumentError("ArgumentNullException: specifier");
		}
		StringBuffer output = StringBuffer();
		GanttTimeFormat.append(output, specifier, date);
		return output.toString();
	}

	static void append(StringBuffer output, String specifier, double date) {
		int n = specifier.length;
		int j = 0;
		for (int i = 0; i < n; i++) {
			if (specifier.codeUnitAt(i) != 37) {
				continue;
			}
			StringBuilderMembers.append(output, specifier, j, i - j);
			int c = ((++i) < n) ? specifier.codeUnitAt(i) : 0;
			String pad;
			int t12051_p;
			if ((((t12051_p = c) == 45) || (t12051_p == 95)) || (t12051_p == 48)) {
				int t12052_s;
				pad = ((t12052_s = c) == 45) ? "" : ((t12052_s == 95) ? " " : "0");
				c = ((++i) < n) ? specifier.codeUnitAt(i) : 0;
			} else {
				pad = (c == 101) ? " " : "0";
			}
			if ((!GanttTimeFormat.directive(output, c, pad, date)) && (c != 0)) {
				(output..writeCharCode(c));
			}
			j = i + 1;
		}
		if (j < n) {
			StringBuilderMembers.append(output, specifier, j, n - j);
		}
	}

	static bool directive(StringBuffer output, int c, String pad, double d) {
		if (c == 97) {
			(output..write(GanttTimeFormat.name(GanttTimeFormat.ShortDays, JsDate.weekDay(d)) ?? ""));
		} else if (c == 65) {
			(output..write(GanttTimeFormat.name(GanttTimeFormat.Days, JsDate.weekDay(d)) ?? ""));
		} else if (c == 98) {
			(output..write(GanttTimeFormat.name(GanttTimeFormat.ShortMonths, JsDate.month(d)) ?? ""));
		} else if (c == 66) {
			(output..write(GanttTimeFormat.name(GanttTimeFormat.Months, JsDate.month(d)) ?? ""));
		} else if (c == 99) {
			GanttTimeFormat.append(output, "%x, %X", d);
		} else if ((c == 100) || (c == 101)) {
			(output..write(GanttTimeFormat.pad(JsDate.date(d), pad, 2) ?? ""));
		} else if (c == 102) {
			(((output..write(GanttTimeFormat.pad(JsDate.milliseconds(d), pad, 3) ?? "")))..write("000" ?? ""));
		} else if (c == 103) {
			(output..write(GanttTimeFormat.pad(JsDate.year(GanttTimeFormat.iso(d)).remainder(100.0), pad, 2) ?? ""));
		} else if (c == 71) {
			(output..write(GanttTimeFormat.pad(JsDate.year(GanttTimeFormat.iso(d)).remainder(10000.0), pad, 4) ?? ""));
		} else if (c == 72) {
			(output..write(GanttTimeFormat.pad(JsDate.hours(d), pad, 2) ?? ""));
		} else if (c == 73) {
			(output..write(GanttTimeFormat.pad(GanttTimeFormat.hour12(d), pad, 2) ?? ""));
		} else if (c == 106) {
			(output..write(GanttTimeFormat.pad(1.0 + GanttTimeInterval.dayInterval.count(GanttTimeInterval.year.floor(d), d), pad, 3) ?? ""));
		} else if (c == 76) {
			(output..write(GanttTimeFormat.pad(JsDate.milliseconds(d), pad, 3) ?? ""));
		} else if (c == 109) {
			(output..write(GanttTimeFormat.pad(JsDate.month(d) + 1.0, pad, 2) ?? ""));
		} else if (c == 77) {
			(output..write(GanttTimeFormat.pad(JsDate.minutes(d), pad, 2) ?? ""));
		} else if (c == 112) {
			(output..write(((JsDate.hours(d) >= 12.0) ? "PM" : "AM") ?? ""));
		} else if (c == 113) {
			(output..write(JsNumber.toString_(d.isNaN ? 1.0 : (1.0 + (JsDate.month(d) / 3.0).truncateToDouble())) ?? ""));
		} else if (c == 81) {
			(output..write(JsNumber.toString_(d) ?? ""));
		} else if (c == 115) {
			(output..write(JsNumber.toString_((d / 1000.0).floorToDouble()) ?? ""));
		} else if (c == 83) {
			(output..write(GanttTimeFormat.pad(JsDate.seconds(d), pad, 2) ?? ""));
		} else if (c == 117) {
			(output..write(JsNumber.toString_((JsDate.weekDay(d) == 0.0) ? 7.0 : JsDate.weekDay(d)) ?? ""));
		} else if (c == 85) {
			(output..write(GanttTimeFormat.pad(GanttTimeInterval.weekStartingOn(0).count(GanttTimeInterval.year.floor(d) - 1.0, d), pad, 2) ?? ""));
		} else if (c == 86) {
			double iso = GanttTimeFormat.iso(d);
			double yearStart = GanttTimeInterval.year.floor(iso);
			(output..write(GanttTimeFormat.pad(GanttTimeInterval.weekStartingOn(4).count(yearStart, iso) + (((JsDate.weekDay(yearStart) == 4.0) ? 1 : 0).toDouble()), pad, 2) ?? ""));
		} else if (c == 119) {
			(output..write(JsNumber.toString_(JsDate.weekDay(d)) ?? ""));
		} else if (c == 87) {
			(output..write(GanttTimeFormat.pad(GanttTimeInterval.weekStartingOn(1).count(GanttTimeInterval.year.floor(d) - 1.0, d), pad, 2) ?? ""));
		} else if (c == 120) {
			GanttTimeFormat.append(output, "%-m/%-d/%Y", d);
		} else if (c == 88) {
			GanttTimeFormat.append(output, "%-I:%M:%S %p", d);
		} else if (c == 121) {
			(output..write(GanttTimeFormat.pad(JsDate.year(d).remainder(100.0), pad, 2) ?? ""));
		} else if (c == 89) {
			(output..write(GanttTimeFormat.pad(JsDate.year(d).remainder(10000.0), pad, 4) ?? ""));
		} else if (c == 90) {
			(output..write("+0000" ?? ""));
		} else if (c == 37) {
			(output..writeCharCode(37));
		} else {
			return false;
		}
		return true;
	}

	static String name(List<String?> names, double index) {
		return index.isNaN ? "undefined" : names[index.toInt()]!;
	}

	static double hour12(double d) {
		double hours = JsDate.hours(d).remainder(12.0);
		return ((hours == 0.0) || hours.isNaN) ? 12.0 : hours;
	}

	static double iso(double d) {
		double day = JsDate.weekDay(d);
		GanttTimeInterval thursday = GanttTimeInterval.weekStartingOn(4);
		return ((day >= 4.0) || (day == 0.0)) ? thursday.floor(d) : thursday.ceil(d);
	}

	static String pad(double value, String fill, int width) {
		String sign = (value < 0.0) ? "-" : "";
		String text = JsNumber.toString_((sign.length > 0) ? (-value) : value);
		if (text.length >= width) {
			return "${sign}${text}";
		}
		StringBuffer padding = StringBuffer(sign ?? "");
		for (int i = text.length; i < width; i++) {
			(padding..write(fill ?? ""));
		}
		return ((padding..write(text ?? ""))).toString();
	}
}
