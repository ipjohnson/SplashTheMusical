// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../commands.dart';

abstract final class DataFiles {

	static String? keywordLine(String path, String text) {
		String? keyword = DataFiles.keywordOf(path);
		return (((keyword == null) || DataFiles.startsWithKeyword(text)) || OpenApiDetector.isSpec(chars(text), 0, text.length, false)) ? null : "${keyword!}\n";
	}

	static MermaidDiagnostic inFile(MermaidDiagnostic problem) {
		MermaidDiagnostic t22859_c;
		if ((problem.line > 1) && (problem.file == null)) {
			MermaidDiagnostic t22860_new = problem.copy();
			t22860_new.line = problem.line - 1;
			t22859_c = t22860_new;
		} else {
			t22859_c = problem;
		}
		return t22859_c;
	}

	static String withoutKeywordLine(String written) {
		int end = written.indexOf(String.fromCharCode(10));
		return (end < 0) ? "" : written.substring(end + 1);
	}

	static String? keywordOf(String path) {
		if (StringIgnoreCase.endsWithIgnoreCase(path, ".json")) {
			return "json";
		}
		if (StringIgnoreCase.endsWithIgnoreCase(path, ".yaml") || StringIgnoreCase.endsWithIgnoreCase(path, ".yml")) {
			return "yaml";
		}
		return StringIgnoreCase.endsWithIgnoreCase(path, ".toml") ? "toml" : null;
	}

	static bool startsWithKeyword(String text) {
		int start = 0;
		int t22861_p;
		while ((start < text.length) && (((((t22861_p = text.codeUnitAt(start)) == 32) || (t22861_p == 9)) || (t22861_p == 13)) || (t22861_p == 10))) {
			start++;
		}
		int end = start;
		int t22862_p;
		while ((end < text.length) && (!(((t22862_p = text.codeUnitAt(end)) == 13) || (t22862_p == 10)))) {
			end++;
		}
		int t22863_b = end - start;
		String line = StringTrim.trimEndString(text.substring(start, start + t22863_b));
		return ((line == "json") || (line == "yaml")) || (line == "toml");
	}
}
