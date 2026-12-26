// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MockupProblems {
	static const String Yaml = "Yaml";
	static const String Html = "Html";
	static const String UnknownKey = "UnknownKey";
	static const String UnknownTag = "UnknownTag";
	static const String UnknownAttribute = "UnknownAttribute";
	static const String UnknownSelector = "UnknownSelector";
	static const String UnknownProperty = "UnknownProperty";
	static const String UnknownPreset = "UnknownPreset";
	static const String UnknownState = "UnknownState";
	static const String UnknownIcon = "UnknownIcon";
	static const String UnknownSet = "UnknownSet";
	static const String UnknownField = "UnknownField";
	static const String UnknownComponent = "UnknownComponent";
	static const String UnknownLibrary = "UnknownLibrary";
	static const String Shadowed = "Shadowed";
	static const String UnknownProp = "UnknownProp";
	static const String UnknownSlot = "UnknownSlot";
	static const String MissingProp = "MissingProp";
	static const String InvalidValue = "InvalidValue";
	static const String InvalidElement = "InvalidElement";
	static const String DuplicateId = "DuplicateId";
	static const String Approximated = "Approximated";
	static const String TextCut = "TextCut";
	static const String OffCanvas = "OffCanvas";
	static const String UnmatchedRule = "UnmatchedRule";
	static const String LowContrast = "LowContrast";
	static const String HiddenTarget = "HiddenTarget";

	static MermaidDiagnostic error(String code, String message, int line, int column, int length, String? file) {
		MermaidDiagnostic t20446_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, message, line, column);
		t20446_new.code = code;
		t20446_new.length = length;
		t20446_new.file = file;
		return t20446_new;
	}

	static MermaidDiagnostic warning(String code, String message, int line, int column, int length, String? file) {
		MermaidDiagnostic t20447_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, message, line, column);
		t20447_new.code = code;
		t20447_new.length = length;
		t20447_new.file = file;
		return t20447_new;
	}

	static MermaidDiagnostic inFile(MermaidDiagnostic diagnostic, String? file) {
		MermaidDiagnostic t20448_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(diagnostic.severity, diagnostic.message, diagnostic.line, diagnostic.column);
		t20448_new.code = diagnostic.code;
		t20448_new.length = diagnostic.length;
		t20448_new.file = file;
		return t20448_new;
	}

	static String list(List<String?> names_a, int names_o, int names_n, String conjunction) {
		StringBuffer builder = StringBuffer();
		for (int i = 0; i < names_n; i++) {
			(((builder..write(((i == 0) ? "" : ((i == (names_n - 1)) ? " ${conjunction} " : ", ")) ?? "")))..write(names_a[names_o + i]! ?? ""));
		}
		return builder.toString();
	}
}
