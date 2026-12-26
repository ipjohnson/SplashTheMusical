// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class DataReader {

	static DataDocument? read(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		int at = DataReader.skipIgnored(source_a, source_o, source_n, context.bodyStart);
		Uint16List rest_a = source_a;
		int rest_o = source_o + at;
		int rest_n = source_n - at;
		int format;
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("json"), 0, 4)) {
			format = 0;
		} else if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("yaml"), 0, 4)) {
			format = 1;
		} else if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("toml"), 0, 4)) {
			format = 2;
		} else {
			(int, int) t8604_t = TextPosition.of(source_a, source_o, source_n, at);
			int line = t8604_t.$1;
			int column = t8604_t.$2;
			context.addErrorStringIntInt("A data document starts with a keyword line: json, yaml or toml.", line, column);
			return null;
		}
		int end = at + 4;
		int t8605_p;
		while ((end < source_n) && (((t8605_p = source_a[source_o + end]) == 32) || (t8605_p == 9))) {
			end++;
		}
		int t8606_p = 0;
		if ((end < source_n) && (!(((t8606_p = source_a[source_o + end]) == 13) || (t8606_p == 10)))) {
			(int, int) t8607_t = TextPosition.of(source_a, source_o, source_n, end);
			int line = t8607_t.$1;
			int column = t8607_t.$2;
			context.addErrorStringIntIntInt("The keyword line holds only '${DataDocument.keyword(format)}', and the document starts on the next line.", line, column, DiagramParseContext.tokenLength(source_a, source_o, source_n, end, 1));
			return null;
		}
		if (end < source_n) {
			end += (((source_a[source_o + end] == 13) && ((end + 1) < source_n)) && (source_a[source_o + (end + 1)] == 10)) ? 2 : 1;
		}
		int firstLine = TextPosition.of(source_a, source_o, source_n, end).$1;
		Uint16List text_a = source_a;
		int text_o = source_o + end;
		int text_n = source_n - end;
		DataTree? tree = DataReader.readTree(format, text_a, text_o, text_n, firstLine, context.limits, context.checkpoint, context.diagnosticList);
		DataDocument? t8608_c;
		if (tree == null) {
			t8608_c = null;
		} else {
			DataDocument t8609_new = DataDocument();
			t8609_new.format = format;
			t8609_new.text = DataReader.normalize(text_a, text_o, text_n);
			t8609_new.tree = tree!;
			t8608_c = t8609_new;
		}
		return t8608_c;
	}

	static DataTree? readTree(int format, Uint16List text_a, int text_o, int text_n, int firstLine, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> diagnostics) {
		return (format == 0) ? DataReader.readJson(text_a, text_o, text_n, firstLine, limits, checkpoint, diagnostics) : ((format == 1) ? DataReader.readYaml(text_a, text_o, text_n, firstLine, limits, checkpoint, diagnostics) : DataReader.readToml(text_a, text_o, text_n, firstLine, limits, checkpoint, diagnostics));
	}

	static int skipIgnored(Uint16List source_a, int source_o, int source_n, int at) {
		while (true) {
			while ((at < source_n) && PreambleParser.isSpace(source_a[source_o + at])) {
				at++;
			}
			if (!CharSpan.startsWithCharSpanCharSpan(source_a, source_o + at, source_n - at, chars("%%"), 0, 2)) {
				return at;
			}
			int directive = DirectiveReader.matchLength(source_a, source_o + at, source_n - at);
			if (directive > 0) {
				at += directive;
				continue;
			}
			int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(source_a, source_o + at, source_n - at, 13, 10);
			if (lineEnd < 0) {
				return source_n;
			}
			at += lineEnd + 1;
		}
	}

	static String normalize(Uint16List text_a, int text_o, int text_n) {
		if (text_n == 0) {
			return "";
		}
		int t8610_b = text_n + 1;
		StringBuffer builder = StringBuffer();
		for (int i = 0; i < text_n; i++) {
			int c = text_a[text_o + i];
			if (c == 13) {
				(builder..writeCharCode(10));
				if (((i + 1) < text_n) && (text_a[text_o + (i + 1)] == 10)) {
					i++;
				}
			} else {
				(builder..writeCharCode(c));
			}
		}
		if (builder.toString().codeUnitAt(builder.length - 1) != 10) {
			(builder..writeCharCode(10));
		}
		return builder.toString();
	}

	static DataTree? readJson(Uint16List text_a, int text_o, int text_n, int firstLine, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> diagnostics) {
		List<JsonProblem> problems = <JsonProblem>[];
		JsonNode? root = JsonReader.readCharSpanListResourceLimitsCheckpointIntInt(text_a, text_o, text_n, problems, limits, checkpoint, firstLine, 1);
		List<JsonProblem> t8611_l = problems;
		int t8612_n = t8611_l.length;
		for (int t8613_i = 0; t8613_i < t8612_n; t8613_i++) {
			JsonProblem problem = t8611_l[t8613_i];
			{
				int severity = (problem.kind == 0) ? 0 : 1;
				diagnostics.add(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(severity, problem.message, problem.line, problem.column));
			}
		}
		return (root == null) ? null : (DataTree(DataReader.fromJson(root!, checkpoint), <DataNode>[]));
	}

	static DataNode fromJson(JsonNode node, Checkpoint checkpoint) {
		int t8614_s = node.kind;
		if (t8614_s == 5) {
			{
				checkpoint.check(0, 0);
				List<DataEntry> entries = <DataEntry>[];
				List<JsonMember> t8615_l = node.members;
				int t8616_n = t8615_l.length;
				for (int t8617_i = 0; t8617_i < t8616_n; t8617_i++) {
					JsonMember member = t8615_l[t8617_i];
					{
						entries.add(DataEntry.ofStringDataNode(member.key, DataReader.fromJson(member.value, checkpoint)));
					}
				}
				return DataNode.map("object", entries);
			}
		} else if (t8614_s == 4) {
			{
				checkpoint.check(0, 0);
				List<DataEntry> items = <DataEntry>[];
				for (int i = 0; i < node.items.length; i++) {
					items.add(DataEntry.ofStringDataNode(DataReader.index(i), DataReader.fromJson(node.items[i], checkpoint)));
				}
				return DataNode.list("array", items);
			}
		} else if (t8614_s == 3) {
			return DataNode.scalar("string", node.text!, true);
		} else if (t8614_s == 2) {
			return DataNode.scalar("number", node.text!, false);
		} else if (t8614_s == 1) {
			return DataNode.scalar("boolean", node.boolean_ ? "true" : "false", false);
		} else {
			return DataNode.scalar("null", "null", false);
		}
	}

	static DataTree? readYaml(Uint16List text_a, int text_o, int text_n, int firstLine, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> diagnostics) {
		YamlAnchors anchors = YamlAnchors();
		List<MermaidValue>? documents = YamlReader.readDocuments(text_a, text_o, text_n, diagnostics, limits, firstLine, 1, checkpoint, null, false, anchors);
		if (documents == null) {
			return null;
		}
		DataReaderYamlMapping yaml = DataReaderYamlMapping(anchors, checkpoint);
		DataNode root;
		if (documents!.length == 1) {
			root = yaml.root(documents![0], 0);
		} else {
			List<DataEntry> entries = <DataEntry>[];
			for (int i = 0; i < documents!.length; i++) {
				entries.add(DataEntry.ofStringDataNode(DataReader.index(i), yaml.root(documents![i], i)));
			}
			root = DataNode.documents(entries);
		}
		return DataTree(root, yaml.definitions);
	}

	static String yamlNumber(double value) {
		return value.isNaN ? ".nan" : ((value == double.infinity) ? ".inf" : ((value == double.negativeInfinity) ? "-.inf" : JsNumber.toString_(value)));
	}

	static DataTree? readToml(Uint16List text_a, int text_o, int text_n, int firstLine, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> diagnostics) {
		TomlValue? root = TomlReader.read(text_a, text_o, text_n, diagnostics, limits, firstLine, 1, checkpoint);
		return (root == null) ? null : (DataTree(DataReader.fromToml(root!, checkpoint), <DataNode>[]));
	}

	static DataNode fromToml(TomlValue value, Checkpoint checkpoint) {
		int t8618_s = value.kind;
		if (t8618_s == 9) {
			{
				checkpoint.check(0, 0);
				int count = value.entries.length;
				List<DataEntry> entries = <DataEntry>[];
				for (int i = 0; i < count; i++) {
					(String, TomlValue) t8619_t = value.entryAt(i);
					String? key = t8619_t.$1;
					TomlValue? item = t8619_t.$2;
					entries.add(DataEntry.ofStringDataNode(key!, DataReader.fromToml(item!, checkpoint)));
				}
				return DataNode.map(value.typeName, entries);
			}
		} else if (t8618_s == 8) {
			{
				checkpoint.check(0, 0);
				List<DataEntry> items = <DataEntry>[];
				for (int i = 0; i < value.items.length; i++) {
					items.add(DataEntry.ofStringDataNode(DataReader.index(i), DataReader.fromToml(value.items[i], checkpoint)));
				}
				return DataNode.list(value.typeName, items);
			}
		} else if (t8618_s == 0) {
			return DataNode.scalar(value.typeName, value.text, true);
		} else if (t8618_s == 1) {
			return DataNode.scalar(value.typeName, value.integer.toString(), false);
		} else if (t8618_s == 2) {
			return DataNode.scalar(value.typeName, DataReader.tomlFloat(value.float_), false);
		} else if (t8618_s == 3) {
			return DataNode.scalar(value.typeName, value.boolean_ ? "true" : "false", false);
		} else {
			return DataNode.scalar(value.typeName, value.text, false);
		}
	}

	static String tomlFloat(double value) {
		if (value.isNaN) {
			return "nan";
		}
		if (value.isInfinite) {
			return (value > 0.0) ? "inf" : "-inf";
		}
		String text = JsNumber.toString_(value);
		return (CharSpan.indexOfAnyCharSpanCharChar(chars(text), 0, text.length, 46, 101) < 0) ? "${text}.0" : text;
	}

	static String index(int index) {
		return index.toString();
	}
}
