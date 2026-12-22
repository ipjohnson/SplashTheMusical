// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationProblem {
	int code = 0;
	int severity = 0;
	late String message;
	int line = 0;
	int column = 0;
	int length = 0;
	String? path = null;
	String? suggestion = null;

	AnimationProblem.ofAnimationProblemCodeDiagnosticSeverityStringIntIntIntStringString(int Code, int Severity, String Message, int Line, int Column, int Length, String? Path, String? Suggestion) {
		this.code = Code;
		this.severity = Severity;
		this.message = Message;
		this.line = Line;
		this.column = Column;
		this.length = Length;
		this.path = Path;
		this.suggestion = Suggestion;
	}

	AnimationProblem();

	AnimationProblem._copy(AnimationProblem other) {
		this.code = other.code;
		this.severity = other.severity;
		this.message = other.message;
		this.line = other.line;
		this.column = other.column;
		this.length = other.length;
		this.path = other.path;
		this.suggestion = other.suggestion;
	}

	AnimationProblem copy() {
		return AnimationProblem._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationProblem && this.code == other.code && this.severity == other.severity && this.message == other.message && this.line == other.line && this.column == other.column && this.length == other.length && this.path == other.path && this.suggestion == other.suggestion;
	}

	@override
	int get hashCode => Object.hash(this.code, this.severity, this.message, this.line, this.column, this.length, this.path, this.suggestion);

	String get codeName {
		return AnimationProblem.codeNameOf(this.code);
	}

	MermaidDiagnostic toDiagnostic() {
		MermaidDiagnostic t3400_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(this.severity, (this.suggestion == null) ? this.message : "${this.message} (did you mean '${this.suggestion!}'?)", this.line, this.column);
		t3400_new.code = this.codeName;
		return t3400_new;
	}

	static String codeNameOf(int code) {
		return (code == 1) ? "STM-A001" : ((code == 2) ? "STM-A002" : ((code == 3) ? "STM-A003" : ((code == 4) ? "STM-A004" : ((code == 5) ? "STM-A005" : ((code == 6) ? "STM-A006" : ((code == 7) ? "STM-A007" : ((code == 8) ? "STM-A008" : (throw ArgumentError("ArgumentOutOfRangeException: code")))))))));
	}
}
