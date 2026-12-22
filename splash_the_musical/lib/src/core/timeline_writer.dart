// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TimelineWriter {

	static void write(TimelineDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		int start = output.length;
		int? t15956_s;
		(output..write((((t15956_s = document.direction) == null) ? "timeline\n" : (((t15956_s != null) && (t15956_s! == 0)) ? "timeline LR\n" : (((t15956_s != null) && (t15956_s! == 1)) ? "timeline TD\n" : (throw ArgumentError("ArgumentException"))))) ?? ""));
		PreambleWriter.writeAccessibility(output, document, "    ");
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			(((((((output..write("    " ?? "")))..write("title " ?? "")))..write(title! ?? "")))..writeCharCode(10));
		}
		List<TimelinePeriod> t15958_l = document.periods;
		int t15959_n = t15958_l.length;
		for (int t15960_i = 0; t15960_i < t15959_n; t15960_i++) {
			TimelinePeriod period = t15958_l[t15960_i];
			{
				TimelineWriter.writePeriod(period, "    ", output);
			}
		}
		List<TimelineSection> t15961_l = document.sections;
		int t15962_n = t15961_l.length;
		for (int t15963_i = 0; t15963_i < t15962_n; t15963_i++) {
			TimelineSection section = t15961_l[t15963_i];
			{
				(((((((output..write("    " ?? "")))..write("section " ?? "")))..write(section.text ?? "")))..writeCharCode(10));
				List<TimelinePeriod> t15964_l = section.periods;
				int t15965_n = t15964_l.length;
				for (int t15966_i = 0; t15966_i < t15965_n; t15966_i++) {
					TimelinePeriod period = t15964_l[t15966_i];
					{
						TimelineWriter.writePeriod(period, "        ", output);
					}
				}
			}
		}
		TimelineWriter.check(document, StringBuilderMembers.substring(output, start, output.length - start));
	}

	static void writePeriod(TimelinePeriod period, String indent, StringBuffer output) {
		(((output..write(indent ?? "")))..write(period.text ?? ""));
		List<String> t15967_l = period.events;
		int t15968_n = t15967_l.length;
		for (int t15969_i = 0; t15969_i < t15968_n; t15969_i++) {
			String text = t15967_l[t15969_i];
			{
				(((output..write(": " ?? "")))..write(text ?? ""));
			}
		}
		(output..writeCharCode(10));
	}

	static void check(TimelineDocument document, String text) {
		DiagramParseContext context = DiagramParseContext.ofStringIntResourceLimitsListCancellationToken("timeline", 0, ResourceLimits.unlimited, <MermaidDiagnostic>[], CancellationToken());
		TimelineDocument? read = TimelineParser.parse(chars(text), 0, text.length, context);
		if (read == null) {
			String error = (context.diagnostics.length > 0) ? context.diagnostics[0].message : "";
			throw ArgumentError("ArgumentException");
		}
		String? difference = null;
		if ((difference = TimelineWriter.differenceTimelineDocumentTimelineDocument(document, read!)) != null) {
			throw ArgumentError("ArgumentException");
		}
	}

	static String? differenceTimelineDocumentTimelineDocument(TimelineDocument document, TimelineDocument read) {
		if (!TimelineWriter.same(document.diagramTitle, read.diagramTitle)) {
			return "the title ${document.diagramTitle ?? ""} reads as ${read.diagramTitle ?? ""}";
		}
		if ((!TimelineWriter.same(document.accessibilityTitle, read.accessibilityTitle)) || (!TimelineWriter.same(document.accessibilityDescription, read.accessibilityDescription))) {
			return "the accessibility text reads as other text";
		}
		String? periods = null;
		if ((periods = TimelineWriter.differenceListList(document.periods, read.periods)) != null) {
			return periods!;
		}
		if (document.sections.length != read.sections.length) {
			return "its ${document.sections.length} sections read as ${read.sections.length}";
		}
		for (int i = 0; i < document.sections.length; i++) {
			if (!TimelineWriter.same(document.sections[i].text, read.sections[i].text)) {
				return "the section ${document.sections[i].text} reads as ${read.sections[i].text}";
			}
			String? sectionPeriods = null;
			if ((sectionPeriods = TimelineWriter.differenceListList(document.sections[i].periods, read.sections[i].periods)) != null) {
				return sectionPeriods!;
			}
		}
		return null;
	}

	static String? differenceListList(List<TimelinePeriod> periods, List<TimelinePeriod> read) {
		if (periods.length != read.length) {
			return "its ${periods.length} periods read as ${read.length}";
		}
		for (int i = 0; i < periods.length; i++) {
			if (!TimelineWriter.same(periods[i].text, read[i].text)) {
				return "the period ${periods[i].text} reads as ${read[i].text}";
			}
			if (!TimelineWriter.sameEvents(periods[i].events, read[i].events)) {
				return "the events of the period ${periods[i].text} read as other events";
			}
		}
		return null;
	}

	static bool same(String? a, String? b) {
		return a == b;
	}

	static bool sameEvents(List<String> a, List<String> b) {
		if (a.length != b.length) {
			return false;
		}
		for (int i = 0; i < a.length; i++) {
			if (!TimelineWriter.same(a[i], b[i])) {
				return false;
			}
		}
		return true;
	}
}
