// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GanttWriter {

	static void write(GanttDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		int start = output.length;
		(output..write("gantt\n" ?? ""));
		GanttWriter.setting(output, "title", document.diagramTitle);
		GanttWriter.setting(output, "dateFormat", document.dateFormat);
		GanttWriter.setting(output, "axisFormat", document.axisFormat);
		GanttWriter.setting(output, "tickInterval", document.tickInterval);
		GanttWriter.setting(output, "todayMarker", document.todayMarker);
		if (document.inclusiveEndDates) {
			(output..write("  inclusiveEndDates\n" ?? ""));
		}
		int? t11946_p;
		if ((t11946_p = document.weekday) != null) {
			(((((output..write("  weekday " ?? "")))..write(GanttWriter.dayName(t11946_p!) ?? "")))..writeCharCode(10));
		}
		int? t11947_p;
		if ((t11947_p = document.weekendStart) != null) {
			if (!((t11947_p! == 5) || (t11947_p! == 6))) {
				throw ArgumentError("ArgumentException");
			}
			(((((output..write("  weekend " ?? "")))..write(GanttWriter.dayName(t11947_p!) ?? "")))..writeCharCode(10));
		}
		List<String> t11948_l = document.excludes;
		int t11949_n = t11948_l.length;
		for (int t11950_i = 0; t11950_i < t11949_n; t11950_i++) {
			String excludes = t11948_l[t11950_i];
			{
				GanttWriter.setting(output, "excludes", excludes);
			}
		}
		List<String> t11951_l = document.includes;
		int t11952_n = t11951_l.length;
		for (int t11953_i = 0; t11953_i < t11952_n; t11953_i++) {
			String includes = t11951_l[t11953_i];
			{
				GanttWriter.setting(output, "includes", includes);
			}
		}
		PreambleWriter.writeAccessibility(output, document, "  ");
		List<GanttStatement> t11954_l = document.statements;
		int t11955_n = t11954_l.length;
		for (int t11956_i = 0; t11956_i < t11955_n; t11956_i++) {
			GanttStatement statement = t11954_l[t11956_i];
			{
				GanttWriter.writeStatement(statement, output);
			}
		}
		GanttWriter.check(document, StringBuilderMembers.substring(output, start, output.length - start));
	}

	static void setting(StringBuffer output, String keyword, String? value) {
		if (value != null) {
			((((((((output..write("  " ?? "")))..write(keyword ?? "")))..writeCharCode(32))..write(value! ?? "")))..writeCharCode(10));
		}
	}

	static void writeStatement(GanttStatement statement, StringBuffer output) {
		(output..write("  " ?? ""));
		GanttSection? section = null;
		GanttTask? task = null;
		GanttClick? click = null;
		GanttStatement t11957_s = statement;
		if ((section = t11957_s is GanttSection ? t11957_s as GanttSection : null) != null) {
			(((output..write("section " ?? "")))..write(section!.name ?? ""));
		} else if ((task = t11957_s is GanttTask ? t11957_s as GanttTask : null) != null) {
			((((output..write(task!.name ?? "")))..writeCharCode(58))..write(task!.data ?? ""));
		} else if ((click = t11957_s is GanttClick ? t11957_s as GanttClick : null) != null) {
			(((output..write("click " ?? "")))..write(click!.ids ?? ""));
			String? callback = null;
			if ((callback = click!.callback) != null) {
				((((((((output..write(" call " ?? "")))..write(callback! ?? "")))..writeCharCode(40))..write(click!.callbackArguments ?? "")))..writeCharCode(41));
			}
			String? href = null;
			if ((href = click!.href) != null) {
				(((((output..write(" href \"" ?? "")))..write(href! ?? "")))..writeCharCode(34));
			}
		} else {
			throw ArgumentError("ArgumentException");
		}
		(output..writeCharCode(10));
	}

	static String dayName(int day) {
		return (day == 1) ? "monday" : ((day == 2) ? "tuesday" : ((day == 3) ? "wednesday" : ((day == 4) ? "thursday" : ((day == 5) ? "friday" : ((day == 6) ? "saturday" : ((day == 0) ? "sunday" : (throw ArgumentError("ArgumentOutOfRangeException: day"))))))));
	}

	static void check(GanttDocument document, String text) {
		DiagramParseContext context = DiagramParseContext.ofStringIntResourceLimitsListCancellationToken("gantt", 0, ResourceLimits.unlimited, <MermaidDiagnostic>[], CancellationToken());
		GanttDocument? read = GanttParser.parse(chars(text), 0, text.length, context);
		if (read == null) {
			String error = (context.diagnostics.length > 0) ? context.diagnostics[0].message : "";
			throw ArgumentError("ArgumentException");
		}
		String? difference = null;
		if ((difference = GanttWriter.difference(document, read!)) != null) {
			throw ArgumentError("ArgumentException");
		}
	}

	static String? difference(GanttDocument document, GanttDocument read) {
		if (!GanttWriter.sameStringString(document.diagramTitle, read.diagramTitle)) {
			return "the title ${document.diagramTitle ?? ""} reads as ${read.diagramTitle ?? ""}";
		}
		if ((((!GanttWriter.sameStringString(document.dateFormat, read.dateFormat)) || (!GanttWriter.sameStringString(document.axisFormat, read.axisFormat))) || (!GanttWriter.sameStringString(document.tickInterval, read.tickInterval))) || (!GanttWriter.sameStringString(document.todayMarker, read.todayMarker))) {
			return "a setting reads as another value";
		}
		if ((!GanttWriter.sameStringString(document.accessibilityTitle, read.accessibilityTitle)) || (!GanttWriter.sameStringString(document.accessibilityDescription, read.accessibilityDescription))) {
			return "the accessibility text reads as other text";
		}
		if ((!GanttWriter.sameListList(document.excludes, read.excludes)) || (!GanttWriter.sameListList(document.includes, read.includes))) {
			return "an excludes or includes statement reads as another";
		}
		if (document.statements.length != read.statements.length) {
			return "its ${document.statements.length} statements read as ${read.statements.length}";
		}
		for (int i = 0; i < document.statements.length; i++) {
			GanttStatement left = document.statements[i];
			GanttStatement right = read.statements[i];
			bool same = false;
			GanttSection? sectionA = null;
			GanttSection? sectionB = null;
			if (((sectionA = left is GanttSection ? left as GanttSection : null) != null) && ((sectionB = right is GanttSection ? right as GanttSection : null) != null)) {
				same = sectionA!.name == sectionB!.name;
			} else {
				GanttTask? taskA = null;
				GanttTask? taskB = null;
				if (((taskA = left is GanttTask ? left as GanttTask : null) != null) && ((taskB = right is GanttTask ? right as GanttTask : null) != null)) {
					same = (taskA!.name == taskB!.name) && (taskA!.data == taskB!.data);
				} else {
					GanttClick? clickA = null;
					GanttClick? clickB = null;
					if (((clickA = left is GanttClick ? left as GanttClick : null) != null) && ((clickB = right is GanttClick ? right as GanttClick : null) != null)) {
						same = (((clickA!.ids == clickB!.ids) && (clickA!.callback == clickB!.callback)) && (clickA!.callbackArguments == clickB!.callbackArguments)) && (clickA!.href == clickB!.href);
					}
				}
			}
			if (!same) {
				return "statement ${i + 1} reads as another";
			}
		}
		return null;
	}

	static bool sameStringString(String? a, String? b) {
		return a == b;
	}

	static bool sameListList(List<String> a, List<String> b) {
		if (a.length != b.length) {
			return false;
		}
		for (int i = 0; i < a.length; i++) {
			if (!GanttWriter.sameStringString(a[i], b[i])) {
				return false;
			}
		}
		return true;
	}
}
