// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class JourneyWriter {

	static void write(JourneyDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		int start = output.length;
		(output..write("journey\n" ?? ""));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			(((((((output..write("    " ?? "")))..write("title " ?? "")))..write(title! ?? "")))..writeCharCode(10));
		}
		PreambleWriter.writeAccessibility(output, document, "    ");
		List<JourneyStatement> t12907_l = document.statements;
		int t12908_n = t12907_l.length;
		for (int t12909_i = 0; t12909_i < t12908_n; t12909_i++) {
			JourneyStatement statement = t12907_l[t12909_i];
			{
				(output..write("    " ?? ""));
				JourneySection? section = null;
				JourneyTask? task = null;
				JourneyStatement t12910_s = statement;
				if ((section = t12910_s is JourneySection ? t12910_s as JourneySection : null) != null) {
					(((output..write("section " ?? "")))..write(section!.name ?? ""));
				} else if ((task = t12910_s is JourneyTask ? t12910_s as JourneyTask : null) != null) {
					(((((output..write(task!.name ?? "")))..write(": " ?? "")))..write(task!.score ?? ""));
					if (task!.people.length > 0) {
						StringBuilderMembers.appendJoinStringBuilderStringIEnumerable((output..write(": " ?? "")), ", ", task!.people);
					}
				} else {
					throw ArgumentError("ArgumentException");
				}
				(output..writeCharCode(10));
			}
		}
		JourneyWriter.check(document, StringBuilderMembers.substring(output, start, output.length - start));
	}

	static void check(JourneyDocument document, String text) {
		DiagramParseContext context = DiagramParseContext.ofStringIntResourceLimitsListCancellationToken("journey", 0, ResourceLimits.unlimited, <MermaidDiagnostic>[], CancellationToken());
		JourneyDocument? read = JourneyParser.parse(chars(text), 0, text.length, context);
		if (read == null) {
			String error = (context.diagnostics.length > 0) ? context.diagnostics[0].message : "";
			throw ArgumentError("ArgumentException");
		}
		String? difference = null;
		if ((difference = JourneyWriter.difference(document, read!)) != null) {
			throw ArgumentError("ArgumentException");
		}
	}

	static String? difference(JourneyDocument document, JourneyDocument read) {
		if (!JourneyWriter.same(document.diagramTitle, read.diagramTitle)) {
			return "the title ${document.diagramTitle ?? ""} reads as ${read.diagramTitle ?? ""}";
		}
		if ((!JourneyWriter.same(document.accessibilityTitle, read.accessibilityTitle)) || (!JourneyWriter.same(document.accessibilityDescription, read.accessibilityDescription))) {
			return "the accessibility text reads as other text";
		}
		if (document.statements.length != read.statements.length) {
			return "its ${document.statements.length} statements read as ${read.statements.length}";
		}
		for (int i = 0; i < document.statements.length; i++) {
			JourneyStatement written = document.statements[i];
			JourneyStatement readBack = read.statements[i];
			bool same = false;
			JourneySection? writtenSection = null;
			JourneySection? readSection = null;
			if (((writtenSection = written is JourneySection ? written as JourneySection : null) != null) && ((readSection = readBack is JourneySection ? readBack as JourneySection : null) != null)) {
				same = writtenSection!.name == readSection!.name;
			} else {
				JourneyTask? writtenTask = null;
				JourneyTask? readTask = null;
				if (((writtenTask = written is JourneyTask ? written as JourneyTask : null) != null) && ((readTask = readBack is JourneyTask ? readBack as JourneyTask : null) != null)) {
					same = ((writtenTask!.name == readTask!.name) && (writtenTask!.score == readTask!.score)) && JourneyWriter.samePeople(writtenTask!.people, readTask!.people);
				}
			}
			if (!same) {
				return "statement ${i + 1} reads as another";
			}
		}
		return null;
	}

	static bool same(String? a, String? b) {
		return a == b;
	}

	static bool samePeople(List<String> a, List<String> b) {
		if (a.length != b.length) {
			return false;
		}
		for (int i = 0; i < a.length; i++) {
			if (!JourneyWriter.same(a[i], b[i])) {
				return false;
			}
		}
		return true;
	}
}
