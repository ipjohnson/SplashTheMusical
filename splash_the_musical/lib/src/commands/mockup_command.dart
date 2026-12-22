// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../commands.dart';

abstract final class MockupCommand {
	static const String NoCode = "Source";
	static const String LimitExceeded = "LimitExceeded";

	static int run(List<String> args, IStmHost host) {
		List<String?> error = List<String?>.filled(1, null);
		MockupCommandMockupOptions? options = null;
		if ((options = MockupCommandMockupOptions.parse(args, error)) == null) {
			return StmCommand.usageError(host, error[0]);
		}
		if (options!.mode == "--reference") {
			host.writeStdout(Mockup.reference);
			return 0;
		}
		String? t21914_p;
		bool fromStdin = ((t21914_p = options!.input) == null) || (t21914_p == "-");
		String source = fromStdin ? host.readStdin() : host.readText(options!.input!);
		String name = fromStdin ? "<stdin>" : options!.input!;
		List<String?> notMockup = List<String?>.filled(1, null);
		List<MermaidDiagnostic> problems = MockupCommand.check(source, host, notMockup);
		String? type = null;
		if ((type = notMockup[0]) != null) {
			host.writeStderr("stm: ${name} is ${type!} and not a mockup. A mockup's first line after its front matter is 'mockup'.\n");
			return 1;
		}
		if (options!.json) {
			host.writeStdout("${MockupCommand.problemsJson(problems)}\n");
		} else {
			List<MermaidDiagnostic> t21916_l = problems;
			int t21917_n = t21916_l.length;
			for (int t21918_i = 0; t21918_i < t21917_n; t21918_i++) {
				MermaidDiagnostic problem = t21916_l[t21918_i];
				{
					host.writeStdout("${MockupCommand.problemLine(name, problem)}\n");
				}
			}
		}
		List<MermaidDiagnostic> t21919_l = problems;
		int t21920_n = t21919_l.length;
		for (int t21921_i = 0; t21921_i < t21920_n; t21921_i++) {
			MermaidDiagnostic problem = t21919_l[t21921_i];
			{
				if (problem.severity == 0) {
					return 1;
				}
			}
		}
		return 0;
	}

	static List<MermaidDiagnostic> check(String source, IStmHost host, List<String?> notMockup) {
		List<MermaidDiagnostic> problems = <MermaidDiagnostic>[];
		Mermaid mermaid = Mermaid(null, <IDiagramModule>[Mockup.module], null, host.icons, null, null, null, null, null, null);
		try {
			List<MermaidDocument?> document = List<MermaidDocument?>.filled(1, null);
			List<List<MermaidDiagnostic>?> diagnostics = List<List<MermaidDiagnostic>?>.filled(1, null);
			if (mermaid.tryParse(chars(source), 0, source.length, document, diagnostics, null, CancellationToken())) {
				listAddRange(problems, diagnostics[0]!);
				if (document[0]!.diagramType != Mockup.module.diagramType) {
					notMockup[0] = "the diagram type '${document[0]!.diagramType}'";
					return problems;
				}
				RenderOptions t21923_new = RenderOptions();
				t21923_new.diagnostics = problems;
				mermaid.renderMermaidDocumentRenderOptionsCancellationToken(document[0]!, t21923_new, CancellationToken());
			} else {
				MockupCommand.limitCoded(mermaid, source, diagnostics[0]!, problems);
			}
		} catch (t21922_e) {
			if (t21922_e is MermaidResourceLimitException) {
				MermaidResourceLimitException e = t21922_e;
				MermaidDiagnostic t21924_new = e.diagnostics[0].copy();
				t21924_new.code = "LimitExceeded";
				problems.add(t21924_new);
			} else if (t21922_e is MermaidParseException) {
				MermaidParseException e = t21922_e;
				listAddRange(problems, e.diagnostics);
			} else {
				rethrow;
			}
		}
		return problems;
	}

	static void limitCoded(Mermaid mermaid, String source, List<MermaidDiagnostic> diagnostics, List<MermaidDiagnostic> problems) {
		MermaidDiagnostic? limit = null;
		try {
			mermaid.parseCharSpanParseOptionsCancellationToken(chars(source), 0, source.length, null, CancellationToken());
		} catch (t21925_e) {
			if (t21925_e is MermaidResourceLimitException) {
				MermaidResourceLimitException e = t21925_e;
				limit = e.diagnostics[0];
			} else if (t21925_e is MermaidParseException) {
			} else {
				rethrow;
			}
		}
		List<MermaidDiagnostic> t21926_l = diagnostics;
		int t21927_n = t21926_l.length;
		for (int t21928_i = 0; t21928_i < t21927_n; t21928_i++) {
			MermaidDiagnostic diagnostic = t21926_l[t21928_i];
			{
				MermaidDiagnostic t21929_c;
				if ((limit != null) && (diagnostic == limit!)) {
					MermaidDiagnostic t21930_new = diagnostic.copy();
					t21930_new.code = "LimitExceeded";
					t21929_c = t21930_new;
				} else {
					t21929_c = diagnostic;
				}
				problems.add(t21929_c);
			}
		}
	}

	static String problemLine(String name, MermaidDiagnostic problem) {
		String place = (problem.line > 0) ? "${name}:${problem.line}:${problem.column}" : name;
		return "${place}: ${MockupCommand.severityName(problem.severity)} ${problem.code ?? "Source"}: ${problem.message}";
	}

	static String problemsJson(List<MermaidDiagnostic> problems) {
		ArrayBufferWriter buffer = ArrayBufferWriter.ofInt(4096);
		Utf8JsonWriter json = Utf8JsonWriter.ofArrayBufferWriterJsonWriterOptions(buffer, AnimateCommand.JsonOptions);
		try {
			json.writeStartArray();
			List<MermaidDiagnostic> t21931_l = problems;
			int t21932_n = t21931_l.length;
			for (int t21933_i = 0; t21933_i < t21932_n; t21933_i++) {
				MermaidDiagnostic problem = t21931_l[t21933_i];
				{
					json.writeStartObject();
					json.writeString("code", problem.code ?? "Source");
					json.writeString("severity", MockupCommand.severityName(problem.severity));
					json.writeString("message", problem.message);
					json.writeNumberStringInt("line", problem.line);
					json.writeNumberStringInt("column", problem.column);
					json.writeEndObject();
				}
			}
			json.writeEndArray();
		} finally {
			json.dispose();
		}
		int t21938_p = buffer.writtenSpan;
		Int32List t21935_a = buffer.Buffer;
		int t21936_o = t21938_p ~/ 67108864;
		int t21937_n = t21938_p % 67108864;
		return Utf8Encoding.uTF8.getStringByteSpan(t21935_a, t21936_o, t21937_n);
	}

	static String severityName(int severity) {
		return (severity == 0) ? "error" : ((severity == 1) ? "warning" : "info");
	}
}
