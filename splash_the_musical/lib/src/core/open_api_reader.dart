// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class OpenApiReader {
	static final List<String?> Methods = OpenApiReader.buildMethods();

	static List<String?> buildMethods() {
		return <String?>["get", "put", "post", "delete", "options", "head", "patch", "trace"];
	}

	static OpenApiDocument? read(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		ResourceGuard guard = ResourceGuard.startCharSpanDiagramParseContext(source_a, source_o, source_n, context);
		int start = math.min(context.bodyStart, source_n);
		Uint16List text_a = source_a;
		int text_o = source_o + start;
		int text_n = source_n - start;
		(int, int) t13248_t = TextPosition.of(source_a, source_o, source_n, start);
		int line = t13248_t.$1;
		int column = t13248_t.$2;
		YamlSpans spans = YamlSpans(0);
		int errors = OpenApiReader.countErrors(context.diagnosticList);
		int format = OpenApiReader.isJson(text_a, text_o, text_n) ? 1 : 0;
		MermaidValue? root = (format == 1) ? OpenApiReader.readJson(text_a, text_o, text_n, context, guard, line, column, spans) : OpenApiReader.readYaml(text_a, text_o, text_n, context, line, column, spans);
		if (root == null) {
			return null;
		}
		OpenApiReaderChecker reader = OpenApiReaderChecker(context, spans, root!);
		if (root!.kind != 5) {
			reader.error("An OpenAPI spec is a mapping of keys, such as openapi, info and paths, at its top.", spans.root);
			return null;
		}
		String? version = reader.version(root!);
		MermaidValue? info = OpenApiSpec.get(root!, "info");
		reader.paths(root!);
		reader.references(root!, 0);
		if ((version == null) || (OpenApiReader.countErrors(context.diagnosticList) > errors)) {
			return null;
		}
		OpenApiDocument t13249_new = OpenApiDocument();
		t13249_new.spec = String.fromCharCodes(text_a, text_o, text_o + text_n);
		t13249_new.format = format;
		t13249_new.version = version!;
		t13249_new.apiTitle = OpenApiSpec.text(OpenApiSpec.get(info, "title"));
		t13249_new.apiVersion = OpenApiSpec.text(OpenApiSpec.get(info, "version"));
		t13249_new.root = root!;
		return t13249_new;
	}

	static int countErrors(List<MermaidDiagnostic> diagnostics) {
		int count = 0;
		List<MermaidDiagnostic> t13250_l = diagnostics;
		int t13251_n = t13250_l.length;
		for (int t13252_i = 0; t13252_i < t13251_n; t13252_i++) {
			MermaidDiagnostic diagnostic = t13250_l[t13252_i];
			{
				if (diagnostic.severity == 0) {
					count++;
				}
			}
		}
		return count;
	}

	static bool isJson(Uint16List text_a, int text_o, int text_n) {
		int at = 0;
		int t13253_p;
		while ((at < text_n) && ((((((t13253_p = text_a[text_o + at]) == 32) || (t13253_p == 9)) || (t13253_p == 13)) || (t13253_p == 10)) || (t13253_p == 65279))) {
			at++;
		}
		return (at < text_n) && (text_a[text_o + at] == 123);
	}

	static MermaidValue? readYaml(Uint16List text_a, int text_o, int text_n, DiagramParseContext context, int line, int column, YamlSpans spans) {
		List<MermaidValue>? documents = YamlReader.readDocuments(text_a, text_o, text_n, context.diagnosticList, context.limits, line, column, context.checkpoint, spans, false, YamlAnchors());
		if (documents == null) {
			return null;
		}
		if (documents!.length != 1) {
			YamlSpan second = (spans.documents.length > 1) ? spans.documents[1] : (YamlSpan.ofIntIntInt(line, column, 0));
			context.addErrorStringIntInt("An OpenAPI spec is one YAML document, and this text holds ${documents!.length}.", second.line, second.column);
			return null;
		}
		if (spans.documents.length > 0) {
			spans.root = spans.documents[0];
		}
		return documents![0];
	}

	static MermaidValue? readJson(Uint16List text_a, int text_o, int text_n, DiagramParseContext context, ResourceGuard guard, int line, int column, YamlSpans spans) {
		List<JsonProblem> problems = <JsonProblem>[];
		JsonNode? node = JsonReader.readCharSpanListResourceGuardIntInt(text_a, text_o, text_n, problems, guard, line, column);
		List<JsonProblem> t13254_l = problems;
		int t13255_n = t13254_l.length;
		for (int t13256_i = 0; t13256_i < t13255_n; t13256_i++) {
			JsonProblem problem = t13254_l[t13256_i];
			{
				int severity = (problem.kind == 0) ? 0 : 1;
				context.add(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(severity, problem.message, problem.line, problem.column));
			}
		}
		if (node == null) {
			return null;
		}
		spans.root = OpenApiReader.span(node!);
		return OpenApiReader.convert(node!, spans);
	}

	static YamlSpan span(JsonNode node) {
		return YamlSpan.ofIntIntInt(node.line, node.column, node.length);
	}

	static MermaidValue convert(JsonNode node, YamlSpans spans) {
		int t13257_s = node.kind;
		if (t13257_s == 5) {
			{
				Map<String, MermaidValue> entries = <String, MermaidValue>{};
				List<YamlSpan> places = <YamlSpan>[];
				List<JsonMember> t13258_l = node.members;
				int t13259_n = t13258_l.length;
				for (int t13260_i = 0; t13260_i < t13259_n; t13260_i++) {
					JsonMember member = t13258_l[t13260_i];
					{
						MermaidValue value = OpenApiReader.convert(member.value, spans);
						int index = orderedDictionaryIndexOf<String, MermaidValue>(entries, member.key);
						if (index >= 0) {
							entries[member.key] = value;
							places[(2 * index) + 1] = OpenApiReader.span(member.value);
							continue;
						}
						dictionaryAdd(entries, member.key, value);
						places.add(YamlSpan.ofIntIntInt(member.line, member.column, member.key.length + 2));
						places.add(OpenApiReader.span(member.value));
					}
				}
				MermaidValue mapping = MermaidValue.fromEntries(entries);
				spans.add(mapping, places);
				return mapping;
			}
		} else if (t13257_s == 4) {
			{
				List<MermaidValue> items = <MermaidValue>[];
				List<YamlSpan> places = <YamlSpan>[];
				List<JsonNode> t13261_l = node.items;
				int t13262_n = t13261_l.length;
				for (int t13263_i = 0; t13263_i < t13262_n; t13263_i++) {
					JsonNode item = t13261_l[t13263_i];
					{
						items.add(OpenApiReader.convert(item, spans));
						places.add(OpenApiReader.span(item));
					}
				}
				MermaidValue sequence = MermaidValue.fromItems(items);
				spans.add(sequence, places);
				return sequence;
			}
		} else if (t13257_s == 3) {
			return MermaidValue.fromString(node.text!);
		} else if (t13257_s == 2) {
			return MermaidValue.fromNumber(node.number);
		} else if (t13257_s == 1) {
			return MermaidValue.fromBoolean(node.boolean_);
		} else {
			return MermaidValue.null_;
		}
	}
}
