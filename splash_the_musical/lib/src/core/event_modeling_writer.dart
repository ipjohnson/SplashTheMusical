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
		List<String> t9214_l = document.entities;
		int t9215_n = t9214_l.length;
		for (int t9216_i = 0; t9216_i < t9215_n; t9216_i++) {
			String entity = t9214_l[t9216_i];
			{
				if (entity == null) {
					throw ArgumentError("ArgumentNullException: document");
				}
				(((((((body..write("    " ?? "")))..write("entity " ?? "")))..write(entity ?? "")))..writeCharCode(10));
			}
		}
		List<EventModelingFrame> t9217_l = document.frames;
		int t9218_n = t9217_l.length;
		for (int t9219_i = 0; t9219_i < t9218_n; t9219_i++) {
			EventModelingFrame frame = t9217_l[t9219_i];
			{
				EventModelingWriter.writeFrame(body, frame);
			}
		}
		List<EventModelingData> t9220_l = document.data;
		int t9221_n = t9220_l.length;
		for (int t9222_i = 0; t9222_i < t9221_n; t9222_i++) {
			EventModelingData data = t9220_l[t9222_i];
			{
				if (data == null) {
					throw ArgumentError("ArgumentNullException: document");
				}
				(((((body..write("    " ?? "")))..write("data " ?? "")))..write(data.name ?? ""));
				EventModelingWriter.writeBlock(body, data.dataType, data.block);
			}
		}
		List<EventModelingNote> t9223_l = document.notes;
		int t9224_n = t9223_l.length;
		for (int t9225_i = 0; t9225_i < t9224_n; t9225_i++) {
			EventModelingNote note = t9223_l[t9225_i];
			{
				if (note == null) {
					throw ArgumentError("ArgumentNullException: document");
				}
				(((((body..write("    " ?? "")))..write("note " ?? "")))..write(note.frame ?? ""));
				EventModelingWriter.writeBlock(body, note.dataType, note.block);
			}
		}
		List<EventModelingGwt> t9226_l = document.gwts;
		int t9227_n = t9226_l.length;
		for (int t9228_i = 0; t9228_i < t9227_n; t9228_i++) {
			EventModelingGwt gwt = t9226_l[t9228_i];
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
		List<String> t9229_l = frame.sourceFrames;
		int t9230_n = t9229_l.length;
		for (int t9231_i = 0; t9231_i < t9230_n; t9231_i++) {
			String source = t9229_l[t9231_i];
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
		int? t9233_p;
		if ((t9233_p = frame.dataType) != null) {
			(((((body..write(" `" ?? "")))..write(EventModelingLexer.dataTypeName(t9233_p!) ?? "")))..writeCharCode(96));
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
		List<EventModelingGwtStatement> t9235_l = statements;
		int t9236_n = t9235_l.length;
		for (int t9237_i = 0; t9237_i < t9236_n; t9237_i++) {
			EventModelingGwtStatement statement = t9235_l[t9237_i];
			{
				if (statement == null) {
					throw ArgumentError("ArgumentNullException: statements");
				}
				((((((((((((body..write("    " ?? "")))..write("    " ?? "")))..write("    " ?? "")))..write(EventModelingLexer.entityTypeName(statement.entityType) ?? "")))..writeCharCode(32))..write(statement.entity ?? "")))..writeCharCode(10));
			}
		}
	}

	static bool sameEventModelingDocumentEventModelingDocument(EventModelingDocument written, EventModelingDocument read) {
		return (((EventModelingWriter.sameListListFunc<String>(written.entities, read.entities, (String t9238_v, String t9239_v) => t9238_v == t9239_v) && EventModelingWriter.sameListListFunc<EventModelingFrame>(written.frames, read.frames, EventModelingWriter.sameEventModelingFrameEventModelingFrame)) && EventModelingWriter.sameListListFunc<EventModelingData>(written.data, read.data, (EventModelingData a, EventModelingData b) => ((a.name == b.name) && EventModelingWriter.sameDataType(a.dataType, b.dataType)) && (a.block == b.block))) && EventModelingWriter.sameListListFunc<EventModelingNote>(written.notes, read.notes, (EventModelingNote a, EventModelingNote b) => ((a.frame == b.frame) && EventModelingWriter.sameDataType(a.dataType, b.dataType)) && (a.block == b.block))) && EventModelingWriter.sameListListFunc<EventModelingGwt>(written.gwts, read.gwts, (EventModelingGwt a, EventModelingGwt b) => (((a.frame == b.frame) && EventModelingWriter.sameListListFunc<EventModelingGwtStatement>(a.given, b.given, EventModelingWriter.sameEventModelingGwtStatementEventModelingGwtStatement)) && EventModelingWriter.sameListListFunc<EventModelingGwtStatement>(a.when, b.when, EventModelingWriter.sameEventModelingGwtStatementEventModelingGwtStatement)) && EventModelingWriter.sameListListFunc<EventModelingGwtStatement>(a.then, b.then, EventModelingWriter.sameEventModelingGwtStatementEventModelingGwtStatement));
	}

	static bool sameEventModelingFrameEventModelingFrame(EventModelingFrame a, EventModelingFrame b) {
		return (((((((a.kind == b.kind) && (a.name == b.name)) && (a.entityType == b.entityType)) && (a.entityIdentifier == b.entityIdentifier)) && EventModelingWriter.sameListListFunc<String>(a.sourceFrames, b.sourceFrames, (String t9240_v, String t9241_v) => t9240_v == t9241_v)) && (a.dataReference == b.dataReference)) && EventModelingWriter.sameDataType(a.dataType, b.dataType)) && (a.dataInline == b.dataInline);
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
