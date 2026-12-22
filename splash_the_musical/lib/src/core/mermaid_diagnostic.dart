// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidDiagnostic {
	int severity = 0;
	late String message;
	int line = 0;
	int column = 0;
	String? code = null;
	int length = 0;

	MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(int Severity, String Message, int Line, int Column) {
		this.severity = Severity;
		this.message = Message;
		this.line = Line;
		this.column = Column;
	}

	MermaidDiagnostic();

	MermaidDiagnostic._copy(MermaidDiagnostic other) {
		this.severity = other.severity;
		this.message = other.message;
		this.line = other.line;
		this.column = other.column;
		this.code = other.code;
		this.length = other.length;
	}

	MermaidDiagnostic copy() {
		return MermaidDiagnostic._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MermaidDiagnostic && this.severity == other.severity && this.message == other.message && this.line == other.line && this.column == other.column && this.code == other.code && this.length == other.length;
	}

	@override
	int get hashCode => Object.hash(this.severity, this.message, this.line, this.column, this.code, this.length);

	String toString() {
		String severity = InvariantCase.toLowerInvariantString((this.severity == 0) ? "Error" : ((this.severity == 1) ? "Warning" : ((this.severity == 2) ? "Info" : NumberFormat.toDecimal(this.severity, 0))));
		String kind = (this.code == null) ? severity : "${severity} ${this.code!}";
		return (this.line > 0) ? "${this.line}:${this.column}: ${kind}: ${this.message}" : "${kind}: ${this.message}";
	}
}
