// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class EventModelingWriter {

	static void write(EventModelingDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		if ((document.accessibilityTitle != null) || (document.accessibilityDescription != null)) {
			throw ArgumentError("ArgumentException: mermaid.js reads no accessibility title or description in an event modeling diagram.");
		}
		StringBuffer body = StringBuffer();
		(body..write("eventmodeling\n" ?? ""));
		List<String> t9348_l = document.entities;
		int t9349_n = t9348_l.length;
		for (int t9350_i = 0; t9350_i < t9349_n; t9350_i++) {
			String entity = t9348_l[t9350_i];
			{
				if (entity == null) {
					throw ArgumentError("ArgumentNullException: document");
				}
				(((((((body..write("    " ?? "")))..write("entity " ?? "")))..write(entity ?? "")))..writeCharCode(10));
			}
		}
		List<EventModelingFrame> t9351_l = document.frames;
		int t9352_n = t9351_l.length;
		for (int t9353_i = 0; t9353_i < t9352_n; t9353_i++) {
			EventModelingFrame frame = t9351_l[t9353_i];
			{
				EventModelingWriter.writeFrame(body, frame);
			}
		}
		List<EventModelingData> t9354_l = document.data;
		int t9355_n = t9354_l.length;
		for (int t9356_i = 0; t9356_i < t9355_n; t9356_i++) {
			EventModelingData data = t9354_l[t9356_i];
			{
				if (data == null) {
					throw ArgumentError("ArgumentNullException: document");
				}
				(((((body..write("    " ?? "")))..write("data " ?? "")))..write(data.name ?? ""));
				EventModelingWriter.writeBlock(body, data.dataType, data.block);
			}
		}
		List<EventModelingNote> t9357_l = document.notes;
		int t9358_n = t9357_l.length;
		for (int t9359_i = 0; t9359_i < t9358_n; t9359_i++) {
			EventModelingNote note = t9357_l[t9359_i];
			{
				if (note == null) {
					throw ArgumentError("ArgumentNullException: document");
				}
				(((((body..write("    " ?? "")))..write("note " ?? "")))..write(note.frame ?? ""));
				EventModelingWriter.writeBlock(body, note.dataType, note.block);
			}
		}
		List<EventModelingGwt> t9360_l = document.gwts;
		int t9361_n = t9360_l.length;
		for (int t9362_i = 0; t9362_i < t9361_n; t9362_i++) {
			EventModelingGwt gwt = t9360_l[t9362_i];
			{
				if (gwt == null) {
					throw ArgumentError("ArgumentNullException: document");
				}
				(((((((body..write("    " ?? "")))..write("gwt " ?? "")))..write(gwt.frame ?? "")))..writeCharCode(10));
				EventModelingWriter.writeGwtStatements(body, "given", gwt.given);
				if (gwt.when.length > 0) {
					EventModelingWriter.writeGwtStatements(body, "when", gwt.when);
				}
				EventModelingWriter.writeGwtStatements(body, "then", gwt.then);
			}
		}
		String written = body.toString();
		List<MermaidDiagnostic> diagnostics = <MermaidDiagnostic>[];
		EventModelingDocument? read = EventModelingParser.parse(chars(written), 0, written.length, DiagramParseContext.ofStringIntResourceLimitsListCancellationToken("eventmodeling", 0, ResourceLimits.unlimited, diagnostics, CancellationToken()));
		if ((read == null) || (!EventModelingWriter.sameEventModelingDocumentEventModelingDocument(document, read!))) {
			String reason = (diagnostics.length > 0) ? " ${diagnostics[0].message}" : "";
			throw ArgumentError("ArgumentException");
		}
		(output..write(written ?? ""));
	}

	static void writeFrame(StringBuffer body, EventModelingFrame frame) {
		if (frame == null) {
			throw ArgumentError("ArgumentNullException: frame");
		}
		(((((((((((body..write("    " ?? "")))..write(((frame.kind == 1) ? "rf " : "tf ") ?? "")))..write(frame.name ?? "")))..writeCharCode(32))..write(EventModelingLexer.entityTypeName(frame.entityType) ?? "")))..writeCharCode(32))..write(frame.entityIdentifier ?? ""));
		List<String> t9363_l = frame.sourceFrames;
		int t9364_n = t9363_l.length;
		for (int t9365_i = 0; t9365_i < t9364_n; t9365_i++) {
			String source = t9363_l[t9365_i];
			{
				if (source == null) {
					throw ArgumentError("ArgumentNullException: frame");
				}
				(((body..write(" ->> " ?? "")))..write(source ?? ""));
			}
		}
		String? reference = null;
		if ((reference = frame.dataReference) != null) {
			(((((body..write(" [[" ?? "")))..write(reference! ?? "")))..write("]]" ?? ""));
		}
		int? t9367_p;
		if ((t9367_p = frame.dataType) != null) {
			(((((body..write(" `" ?? "")))..write(EventModelingLexer.dataTypeName(t9367_p!) ?? "")))..writeCharCode(96));
		}
		String? inline = null;
		if ((inline = frame.dataInline) != null) {
			((body..writeCharCode(32))..write(inline! ?? ""));
		}
		(body..writeCharCode(10));
	}

	static void writeBlock(StringBuffer body, int? type, String block) {
		if (block == null) {
			throw ArgumentError("ArgumentNullException: block");
		}
		if (type != null) {
			(((((body..write(" `" ?? "")))..write(EventModelingLexer.dataTypeName(type!) ?? "")))..writeCharCode(96));
		}
		((((body..writeCharCode(32))..write(block ?? "")))..writeCharCode(10));
	}

	static void writeGwtStatements(StringBuffer body, String keyword, List<EventModelingGwtStatement> statements) {
		(((((((body..write("    " ?? "")))..write("    " ?? "")))..write(keyword ?? "")))..writeCharCode(10));
		List<EventModelingGwtStatement> t9369_l = statements;
		int t9370_n = t9369_l.length;
		for (int t9371_i = 0; t9371_i < t9370_n; t9371_i++) {
			EventModelingGwtStatement statement = t9369_l[t9371_i];
			{
				if (statement == null) {
					throw ArgumentError("ArgumentNullException: statements");
				}
				((((((((((((body..write("    " ?? "")))..write("    " ?? "")))..write("    " ?? "")))..write(EventModelingLexer.entityTypeName(statement.entityType) ?? "")))..writeCharCode(32))..write(statement.entity ?? "")))..writeCharCode(10));
			}
		}
	}

	static bool sameEventModelingDocumentEventModelingDocument(EventModelingDocument written, EventModelingDocument read) {
		return (((EventModelingWriter.sameListListFunc<String>(written.entities, read.entities, (String t9372_v, String t9373_v) => t9372_v == t9373_v) && EventModelingWriter.sameListListFunc<EventModelingFrame>(written.frames, read.frames, EventModelingWriter.sameEventModelingFrameEventModelingFrame)) && EventModelingWriter.sameListListFunc<EventModelingData>(written.data, read.data, (EventModelingData a, EventModelingData b) => ((a.name == b.name) && EventModelingWriter.sameDataType(a.dataType, b.dataType)) && (a.block == b.block))) && EventModelingWriter.sameListListFunc<EventModelingNote>(written.notes, read.notes, (EventModelingNote a, EventModelingNote b) => ((a.frame == b.frame) && EventModelingWriter.sameDataType(a.dataType, b.dataType)) && (a.block == b.block))) && EventModelingWriter.sameListListFunc<EventModelingGwt>(written.gwts, read.gwts, (EventModelingGwt a, EventModelingGwt b) => (((a.frame == b.frame) && EventModelingWriter.sameListListFunc<EventModelingGwtStatement>(a.given, b.given, EventModelingWriter.sameEventModelingGwtStatementEventModelingGwtStatement)) && EventModelingWriter.sameListListFunc<EventModelingGwtStatement>(a.when, b.when, EventModelingWriter.sameEventModelingGwtStatementEventModelingGwtStatement)) && EventModelingWriter.sameListListFunc<EventModelingGwtStatement>(a.then, b.then, EventModelingWriter.sameEventModelingGwtStatementEventModelingGwtStatement));
	}

	static bool sameEventModelingFrameEventModelingFrame(EventModelingFrame a, EventModelingFrame b) {
		return (((((((a.kind == b.kind) && (a.name == b.name)) && (a.entityType == b.entityType)) && (a.entityIdentifier == b.entityIdentifier)) && EventModelingWriter.sameListListFunc<String>(a.sourceFrames, b.sourceFrames, (String t9374_v, String t9375_v) => t9374_v == t9375_v)) && (a.dataReference == b.dataReference)) && EventModelingWriter.sameDataType(a.dataType, b.dataType)) && (a.dataInline == b.dataInline);
	}

	static bool sameDataType(int? a, int? b) {
		return (a != null) ? ((b != null) && (a! == b!)) : (!(b != null));
	}

	static bool sameEventModelingGwtStatementEventModelingGwtStatement(EventModelingGwtStatement a, EventModelingGwtStatement b) {
		return (a.entityType == b.entityType) && (a.entity == b.entity);
	}

	static bool sameListListFunc<T>(List<T> a, List<T> b, bool Function(T, T) same) {
		if (a.length != b.length) {
			return false;
		}
		for (int i = 0; i < a.length; i++) {
			if (!same(a[i], b[i])) {
				return false;
			}
		}
		return true;
	}
}
