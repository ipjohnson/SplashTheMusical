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
		if (options!.mode == "--components") {
			MockupRegistry? registry = null;
			if ((registry = options!.files.build(host, null)) == null) {
				return 1;
			}
			host.writeStdout(options!.json ? "${MockupCommand.componentsJson(registry!.components)}\n" : MockupCommand.componentsText(registry!.components));
			return 0;
		}
		String? t22866_p;
		bool fromStdin = ((t22866_p = options!.input) == null) || (t22866_p == "-");
		String source = fromStdin ? host.readStdin() : host.readText(options!.input!);
		String name = fromStdin ? "<stdin>" : options!.input!;
		if (options!.mode == "--from-html") {
			return MockupCommand.fromHtml(source, name, options!.width, host);
		}
		List<MermaidDiagnostic> problems = <MermaidDiagnostic>[];
		MockupRegistry? built = options!.files.build(host, problems);
		List<String?> notMockup = List<String?>.filled(1, null);
		if (built != null) {
			MockupCommand.check(source, host, built!, problems, notMockup);
		}
		String? type = null;
		if ((type = notMockup[0]) != null) {
			host.writeStderr("stm: ${name} is ${type!} and not a mockup. A mockup's first line after its front matter is 'mockup'.\n");
			return 1;
		}
		if (options!.json) {
			host.writeStdout("${MockupCommand.problemsJson(problems, options!.files)}\n");
		} else {
			List<MermaidDiagnostic> t22868_l = problems;
			int t22869_n = t22868_l.length;
			for (int t22870_i = 0; t22870_i < t22869_n; t22870_i++) {
				MermaidDiagnostic problem = t22868_l[t22870_i];
				{
					String? file = null;
					host.writeStdout("${MockupCommand.problemLine(((file = problem.file) != null) ? options!.files.pathOf(file!) : name, problem)}\n");
				}
			}
		}
		List<MermaidDiagnostic> t22872_l = problems;
		int t22873_n = t22872_l.length;
		for (int t22874_i = 0; t22874_i < t22873_n; t22874_i++) {
			MermaidDiagnostic problem = t22872_l[t22874_i];
			{
				if (problem.severity == 0) {
					return 1;
				}
			}
		}
		return 0;
	}

	static int fromHtml(String html, String name, double width, IStmHost host) {
		List<MermaidDiagnostic> diagnostics = <MermaidDiagnostic>[];
		String? mockup;
		try {
			mockup = Mockup.fromHtml(html, diagnostics, width);
		} catch (t22875_e) {
			if (t22875_e is MermaidResourceLimitException) {
				MermaidResourceLimitException e = t22875_e;
				MermaidDiagnostic t22876_new = e.diagnostics[0].copy();
				t22876_new.code = "LimitExceeded";
				diagnostics.add(t22876_new);
				mockup = null;
			} else {
				rethrow;
			}
		}
		bool failed = mockup == null;
		List<MermaidDiagnostic> t22877_l = diagnostics;
		int t22878_n = t22877_l.length;
		for (int t22879_i = 0; t22879_i < t22878_n; t22879_i++) {
			MermaidDiagnostic diagnostic = t22877_l[t22879_i];
			{
				host.writeStderr("${MockupCommand.problemLine(name, diagnostic)}\n");
				failed |= diagnostic.severity == 0;
			}
		}
		if (mockup != null) {
			host.writeStdout(mockup!);
		}
		return failed ? 1 : 0;
	}

	static void check(String source, IStmHost host, MockupRegistry registry, List<MermaidDiagnostic> problems, List<String?> notMockup) {
		Mermaid mermaid = Mermaid(null, <IDiagramModule>[Mockup.moduleWith(registry)], null, host.icons, null, null, null, null, null, null);
		try {
			List<MermaidDocument?> document = List<MermaidDocument?>.filled(1, null);
			List<List<MermaidDiagnostic>?> diagnostics = List<List<MermaidDiagnostic>?>.filled(1, null);
			if (mermaid.tryParse(chars(source), 0, source.length, document, diagnostics, null, CancellationToken())) {
				listAddRange(problems, diagnostics[0]!);
				if (document[0]!.diagramType != Mockup.module.diagramType) {
					notMockup[0] = "the diagram type '${document[0]!.diagramType}'";
					return;
				}
				RenderOptions t22881_new = RenderOptions();
				t22881_new.diagnostics = problems;
				mermaid.renderMermaidDocumentRenderOptionsCancellationToken(document[0]!, t22881_new, CancellationToken());
			} else {
				MockupCommand.limitCoded(mermaid, source, diagnostics[0]!, problems);
			}
		} catch (t22880_e) {
			if (t22880_e is MermaidResourceLimitException) {
				MermaidResourceLimitException e = t22880_e;
				MermaidDiagnostic t22882_new = e.diagnostics[0].copy();
				t22882_new.code = "LimitExceeded";
				problems.add(t22882_new);
			} else if (t22880_e is MermaidParseException) {
				MermaidParseException e = t22880_e;
				listAddRange(problems, e.diagnostics);
			} else {
				rethrow;
			}
		}
	}

	static void limitCoded(Mermaid mermaid, String source, List<MermaidDiagnostic> diagnostics, List<MermaidDiagnostic> problems) {
		MermaidDiagnostic? limit = null;
		try {
			mermaid.parseCharSpanParseOptionsCancellationToken(chars(source), 0, source.length, null, CancellationToken());
		} catch (t22883_e) {
			if (t22883_e is MermaidResourceLimitException) {
				MermaidResourceLimitException e = t22883_e;
				limit = e.diagnostics[0];
			} else if (t22883_e is MermaidParseException) {
			} else {
				rethrow;
			}
		}
		List<MermaidDiagnostic> t22884_l = diagnostics;
		int t22885_n = t22884_l.length;
		for (int t22886_i = 0; t22886_i < t22885_n; t22886_i++) {
			MermaidDiagnostic diagnostic = t22884_l[t22886_i];
			{
				MermaidDiagnostic t22887_c;
				if ((limit != null) && (diagnostic == limit!)) {
					MermaidDiagnostic t22888_new = diagnostic.copy();
					t22888_new.code = "LimitExceeded";
					t22887_c = t22888_new;
				} else {
					t22887_c = diagnostic;
				}
				problems.add(t22887_c);
			}
		}
	}

	static String problemLine(String name, MermaidDiagnostic problem) {
		String place = (problem.line > 0) ? "${name}:${problem.line}:${problem.column}" : name;
		return "${place}: ${MockupCommand.severityName(problem.severity)} ${problem.code ?? "Source"}: ${problem.message}";
	}

	static String problemsJson(List<MermaidDiagnostic> problems, MockupFileOptions files) {
		ArrayBufferWriter buffer = ArrayBufferWriter.ofInt(4096);
		Utf8JsonWriter json = Utf8JsonWriter.ofArrayBufferWriterJsonWriterOptions(buffer, AnimateCommand.JsonOptions);
		try {
			json.writeStartArray();
			List<MermaidDiagnostic> t22889_l = problems;
			int t22890_n = t22889_l.length;
			for (int t22891_i = 0; t22891_i < t22890_n; t22891_i++) {
				MermaidDiagnostic problem = t22889_l[t22891_i];
				{
					json.writeStartObject();
					json.writeString("code", problem.code ?? "Source");
					json.writeString("severity", MockupCommand.severityName(problem.severity));
					json.writeString("message", problem.message);
					json.writeNumberStringInt("line", problem.line);
					json.writeNumberStringInt("column", problem.column);
					String? file = null;
					if ((file = problem.file) != null) {
						json.writeString("file", files.pathOf(file!));
					}
					json.writeEndObject();
				}
			}
			json.writeEndArray();
		} finally {
			json.dispose();
		}
		int t22897_p = buffer.writtenSpan;
		Int32List t22894_a = buffer.Buffer;
		int t22895_o = t22897_p ~/ 67108864;
		int t22896_n = t22897_p % 67108864;
		return Utf8Encoding.uTF8.getStringByteSpan(t22894_a, t22895_o, t22896_n);
	}

	static String componentsText(List<MockupComponentInfo> components) {
		StringBuffer text = StringBuffer();
		List<MockupComponentInfo> t22898_l = components;
		int t22899_n = t22898_l.length;
		for (int t22900_i = 0; t22900_i < t22899_n; t22900_i++) {
			MockupComponentInfo component = t22898_l[t22900_i];
			{
				if (text.length > 0) {
					(text..writeCharCode(10));
				}
				(((((((text..write(component.name ?? "")))..write(", library " ?? "")))..write(component.library_ ?? "")))..writeCharCode(10));
				List<MockupPropInfo> t22901_l = component.props;
				int t22902_n = t22901_l.length;
				for (int t22903_i = 0; t22903_i < t22902_n; t22903_i++) {
					MockupPropInfo prop = t22901_l[t22903_i];
					{
						(((text..write("  prop " ?? "")))..write(prop.name ?? ""));
						String? value = null;
						if ((value = prop.default_) != null) {
							(((((text..write(" = \"" ?? "")))..write(value! ?? "")))..write("\"\n" ?? ""));
						} else {
							(text..write(", required\n" ?? ""));
						}
					}
				}
				List<String> t22905_l = component.slots;
				int t22906_n = t22905_l.length;
				for (int t22907_i = 0; t22907_i < t22906_n; t22907_i++) {
					String slot = t22905_l[t22907_i];
					{
						if (slot.length > 0) {
							(((((text..write("  slot " ?? "")))..write(slot ?? "")))..writeCharCode(10));
						}
					}
				}
				if (MockupCommand.takesChildren(component)) {
					(text..write("  takes children\n" ?? ""));
				}
			}
		}
		return text.toString();
	}

	static String componentsJson(List<MockupComponentInfo> components) {
		ArrayBufferWriter buffer = ArrayBufferWriter.ofInt(4096);
		Utf8JsonWriter json = Utf8JsonWriter.ofArrayBufferWriterJsonWriterOptions(buffer, AnimateCommand.JsonOptions);
		try {
			json.writeStartArray();
			List<MockupComponentInfo> t22908_l = components;
			int t22909_n = t22908_l.length;
			for (int t22910_i = 0; t22910_i < t22909_n; t22910_i++) {
				MockupComponentInfo component = t22908_l[t22910_i];
				{
					json.writeStartObject();
					json.writeString("name", component.name);
					json.writeString("library", component.library_);
					json.writeStartArrayString("props");
					List<MockupPropInfo> t22911_l = component.props;
					int t22912_n = t22911_l.length;
					for (int t22913_i = 0; t22913_i < t22912_n; t22913_i++) {
						MockupPropInfo prop = t22911_l[t22913_i];
						{
							json.writeStartObject();
							json.writeString("name", prop.name);
							String? value = null;
							if ((value = prop.default_) != null) {
								json.writeString("default", value!);
							} else {
								json.writeNull("default");
							}
							json.writeEndObject();
						}
					}
					json.writeEndArray();
					json.writeStartArrayString("slots");
					List<String> t22915_l = component.slots;
					int t22916_n = t22915_l.length;
					for (int t22917_i = 0; t22917_i < t22916_n; t22917_i++) {
						String slot = t22915_l[t22917_i];
						{
							if (slot.length > 0) {
								json.writeStringValue(slot);
							}
						}
					}
					json.writeEndArray();
					json.writeBoolean("children", MockupCommand.takesChildren(component));
					json.writeEndObject();
				}
			}
			json.writeEndArray();
		} finally {
			json.dispose();
		}
		int t22922_p = buffer.writtenSpan;
		Int32List t22919_a = buffer.Buffer;
		int t22920_o = t22922_p ~/ 67108864;
		int t22921_n = t22922_p % 67108864;
		return Utf8Encoding.uTF8.getStringByteSpan(t22919_a, t22920_o, t22921_n);
	}

	static bool takesChildren(MockupComponentInfo component) {
		List<String> t22923_l = component.slots;
		int t22924_n = t22923_l.length;
		for (int t22925_i = 0; t22925_i < t22924_n; t22925_i++) {
			String slot = t22923_l[t22925_i];
			{
				if (slot.length == 0) {
					return true;
				}
			}
		}
		return false;
	}

	static String severityName(int severity) {
		return (severity == 0) ? "error" : ((severity == 1) ? "warning" : "info");
	}
}
