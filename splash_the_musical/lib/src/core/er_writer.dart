// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ErWriter {

	static void write(ErDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		(output..write("erDiagram\n" ?? ""));
		PreambleWriter.writeAccessibility(output, document, "  ");
		List<(int, int)> initial = <(int, int)>[];
		ErWriter.writeStatements(document.statements, output, 1, initial);
		ErWriter.checkDirections(output, initial);
	}

	static void writeStatements(List<ErStatement> statements, StringBuffer output, int depth, List<(int, int)> initial) {
		List<ErStatement> t8949_l = statements;
		int t8950_n = t8949_l.length;
		for (int t8951_i = 0; t8951_i < t8950_n; t8951_i++) {
			ErStatement statement = t8949_l[t8951_i];
			{
				ErWriter.indent(output, depth);
				int start = output.length;
				ErEntity? entity = null;
				ErRelationship? relationship = null;
				ErClassDefinition? definition = null;
				ErStyle? style = null;
				ErClassAssignment? assignment = null;
				ErDirection? direction = null;
				ErSubgraph? subgraph = null;
				ErStatement t8952_s = statement;
				if ((entity = t8952_s is ErEntity ? t8952_s as ErEntity : null) != null) {
					ErWriter.writeEntity(entity!, output, depth, initial);
				} else if ((relationship = t8952_s is ErRelationship ? t8952_s as ErRelationship : null) != null) {
					ErWriter.writeName(relationship!.entityA, output);
					ErWriter.writeClasses(relationship!.classesA, output);
					((((output..writeCharCode(32))..write(ErWriter.cardinalityA(relationship!.cardinalityA) ?? "")))..write((relationship!.identifying ? "--" : "..") ?? ""));
					ErWriter.writeEntityB(relationship!, output);
					ErWriter.writeClasses(relationship!.classesB, output);
					(output..write(" : " ?? ""));
					ErWriter.writeQuoted(relationship!.role, output);
					ErWriter.record(statement, start, output.length, initial);
				} else if ((definition = t8952_s is ErClassDefinition ? t8952_s as ErClassDefinition : null) != null) {
					(output..write("classDef " ?? ""));
					ErWriter.writeStyleIds(definition!.names, output);
					(output..writeCharCode(32));
					ErWriter.writeStyles(definition!.styles, output);
				} else if ((style = t8952_s is ErStyle ? t8952_s as ErStyle : null) != null) {
					(output..write("style " ?? ""));
					ErWriter.writeStyleIds(style!.ids, output);
					(output..writeCharCode(32));
					ErWriter.writeStyles(style!.styles, output);
				} else if ((assignment = t8952_s is ErClassAssignment ? t8952_s as ErClassAssignment : null) != null) {
					(output..write("class " ?? ""));
					ErWriter.writeIds(assignment!.ids, output);
					(output..writeCharCode(32));
					ErWriter.writeIds(assignment!.classes, output);
					ErWriter.record(statement, start, output.length, initial);
				} else if ((direction = t8952_s is ErDirection ? t8952_s as ErDirection : null) != null) {
					String t8953_p;
					if (!(((((t8953_p = direction!.direction) == "TB") || (t8953_p == "BT")) || (t8953_p == "RL")) || (t8953_p == "LR"))) {
						throw ArgumentError("ArgumentException");
					}
					(((output..write("direction " ?? "")))..write(direction!.direction ?? ""));
				} else if ((subgraph = t8952_s is ErSubgraph ? t8952_s as ErSubgraph : null) != null) {
					(output..write("subgraph " ?? ""));
					ErWriter.writeName(subgraph!.id, output);
					String? title = null;
					if ((title = subgraph!.title) != null) {
						ErWriter.checkText(title!, "subgraph title");
						if (!ErLexer.isQuotedEntityName(chars(title!), 0, title!.length)) {
							throw ArgumentError("ArgumentException");
						}
						(((((output..write(" [\"" ?? "")))..write(title! ?? "")))..write("\"]" ?? ""));
					}
					ErWriter.record(statement, start, output.length, initial);
					(output..writeCharCode(10));
					ErWriter.writeStatements(subgraph!.statements, output, depth + 1, initial);
					ErWriter.indent(output, depth);
					(output..write("end" ?? ""));
				} else {
					throw ArgumentError("ArgumentException");
				}
				(output..writeCharCode(10));
			}
		}
	}

	static void writeEntity(ErEntity entity, StringBuffer output, int depth, List<(int, int)> initial) {
		int start = output.length;
		ErWriter.writeName(entity.name, output);
		String? alias = null;
		if ((alias = entity.alias) != null) {
			(output..writeCharCode(91));
			ErWriter.writeName(alias!, output);
			(output..writeCharCode(93));
		}
		ErWriter.writeClasses(entity.classes, output);
		ErWriter.record(entity, start, output.length, initial);
		List<ErAttribute>? attributes = null;
		if ((attributes = entity.attributes) == null) {
			return;
		}
		(output..write(" {\n" ?? ""));
		List<ErAttribute> t8957_l = attributes!;
		int t8958_n = t8957_l.length;
		for (int t8959_i = 0; t8959_i < t8958_n; t8959_i++) {
			ErAttribute attribute = t8957_l[t8959_i];
			{
				bool separate = (attribute.type.contains(String.fromCharCode(126)) || attribute.name.contains(String.fromCharCode(126))) || ((attribute.comment == null) ? false : attribute.comment!.contains(String.fromCharCode(126)));
				ErWriter.indent(output, depth + 1);
				bool optional = (attribute.type.length > 1) && (attribute.type.codeUnitAt(attribute.type.length - 1) == 63);
				ErWriter.writeAttributeWord(optional ? attribute.type.substring(0, attribute.type.length - 1) : attribute.type, output);
				if (optional) {
					(output..writeCharCode(63));
				}
				ErWriter.separate(output, separate, depth);
				ErWriter.writeAttributeWord(attribute.name, output);
				if (attribute.keys.length > 0) {
					ErWriter.separate(output, separate, depth);
					for (int i = 0; i < attribute.keys.length; i++) {
						String key = attribute.keys[i];
						if (!ErLexer.isAttributeKey(chars(key), 0, key.length)) {
							throw ArgumentError("ArgumentException");
						}
						(((output..write(((i > 0) ? ", " : "") ?? "")))..write(key ?? ""));
					}
				}
				String? comment = null;
				if ((comment = attribute.comment) != null) {
					ErWriter.separate(output, separate, depth);
					ErWriter.writeQuoted(comment!, output);
				}
				(output..writeCharCode(10));
			}
		}
		ErWriter.indent(output, depth);
		(output..writeCharCode(125));
	}

	static void separate(StringBuffer output, bool newLine, int depth) {
		if (newLine) {
			(output..writeCharCode(10));
			ErWriter.indent(output, depth + 2);
		} else {
			(output..writeCharCode(32));
		}
	}

	static void writeAttributeWord(String text, StringBuffer output) {
		ErWriter.checkText(text, "attribute word");
		if (text.contains(String.fromCharCode(34))) {
			throw ArgumentError("ArgumentException");
		}
		if (ErLexer.isBareAttributeWord(chars(text), 0, text.length) || (ErLexer.isTildeWord(chars(text), 0, text.length) && (!text.startsWith("%%")))) {
			(output..write(text ?? ""));
			return;
		}
		if (((text.length == 0) || text.contains(String.fromCharCode(96))) || ErLexer.startsTildeWord(chars(text), 0, text.length)) {
			throw ArgumentError("ArgumentException");
		}
		((((output..writeCharCode(96))..write(text ?? "")))..writeCharCode(96));
	}

	static void writeEntityB(ErRelationship relationship, StringBuffer output) {
		if (relationship.cardinalityB == 4) {
			(output..writeCharCode(117));
			ErWriter.writeName(relationship.entityB, output);
			return;
		}
		int t8961_s;
		(output..write((((t8961_s = relationship.cardinalityB) == 0) ? "|| " : ((t8961_s == 1) ? "o| " : ((t8961_s == 2) ? "|{ " : "o{ "))) ?? ""));
		ErWriter.writeName(relationship.entityB, output);
	}

	static String cardinalityA(int cardinality) {
		return (cardinality == 0) ? "||" : ((cardinality == 1) ? "|o" : ((cardinality == 2) ? "}|" : ((cardinality == 3) ? "}o" : "u")));
	}

	static void writeClasses(List<String>? classes, StringBuffer output) {
		if (classes != null) {
			(output..write(":::" ?? ""));
			ErWriter.writeIds(classes!, output);
		}
	}

	static void writeIds(List<String> ids, StringBuffer output) {
		if (ids.length == 0) {
			throw ArgumentError("ArgumentException: An id list needs an id.");
		}
		for (int i = 0; i < ids.length; i++) {
			String id = ids[i];
			if (((!ErLexer.isBareEntityName(chars(id), 0, id.length)) || StringIgnoreCase.equalsIgnoreCase(id, "accTitle")) || StringIgnoreCase.equalsIgnoreCase(id, "accDescr")) {
				throw ArgumentError("ArgumentException");
			}
			(((output..write(((i > 0) ? "," : "") ?? "")))..write(id ?? ""));
		}
	}

	static void writeStyleIds(List<String> ids, StringBuffer output) {
		if (ids.length == 0) {
			throw ArgumentError("ArgumentException: An id list needs an id.");
		}
		for (int i = 0; i < ids.length; i++) {
			if (!ErLexer.isStyleText(chars(ids[i]), 0, ids[i].length)) {
				throw ArgumentError("ArgumentException");
			}
			(((output..write(((i > 0) ? "," : "") ?? "")))..write(ids[i] ?? ""));
		}
	}

	static void writeStyles(List<String> styles, StringBuffer output) {
		if (styles.length == 0) {
			throw ArgumentError("ArgumentException: A style statement needs a style.");
		}
		for (int i = 0; i < styles.length; i++) {
			if (!ErLexer.isStyle(chars(styles[i]), 0, styles[i].length)) {
				throw ArgumentError("ArgumentException");
			}
			(((output..write(((i > 0) ? "," : "") ?? "")))..write(styles[i] ?? ""));
		}
	}

	static void writeQuoted(String text, StringBuffer output) {
		ErWriter.checkText(text, "label");
		(output..writeCharCode(34));
		String t8962_l = text;
		int t8963_n = t8962_l.length;
		for (int t8964_i = 0; t8964_i < t8963_n; t8964_i++) {
			int c = t8962_l.codeUnitAt(t8964_i);
			{
				if (c == 34) {
					(output..write("#quot;" ?? ""));
				} else {
					(output..writeCharCode(c));
				}
			}
		}
		(output..writeCharCode(34));
	}

	static void checkText(String text, String what) {
		if ((((text.contains(String.fromCharCode(13)) || text.contains("%%{")) || text.contains("\ufb02\u00b0")) || text.contains("\u00b6\u00df")) || ErWriter.startsCommentLine(text)) {
			throw ArgumentError("ArgumentException");
		}
	}

	static bool startsCommentLine(String text) {
		for (int at = CharSpan.indexOfAnyCharSpanCharCharChar(chars(text), 0, text.length, 10, 8232, 8233); (at >= 0) && (at < text.length); ) {
			Uint16List rest_a = chars(text);
			int rest_o = at + 1;
			int rest_n = text.length - (at + 1);
			int space = 0;
			while ((space < rest_n) && PreambleParser.isSpace(rest_a[rest_o + space])) {
				space++;
			}
			if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o + space, rest_n - space, chars("%%"), 0, 2)) {
				return true;
			}
			int next = CharSpan.indexOfAnyCharSpanCharCharChar(rest_a, rest_o, rest_n, 10, 8232, 8233);
			at = (next < 0) ? (-1) : ((at + 1) + next);
		}
		return false;
	}

	static void record(ErStatement statement, int start, int end, List<(int, int)> initial) {
		ErEntity? entity = null;
		ErRelationship? relationship = null;
		ErClassAssignment? assignment = null;
		ErSubgraph? subgraph = null;
		bool mentions = ((entity = statement is ErEntity ? statement as ErEntity : null) != null) ? ((ErWriter.mentionsString(entity!.name) || ErWriter.mentionsString(entity!.alias)) || ErWriter.mentionsList(entity!.classes)) : (((relationship = statement is ErRelationship ? statement as ErRelationship : null) != null) ? ((((ErWriter.mentionsString(relationship!.entityA) || ErWriter.mentionsString(relationship!.entityB)) || ErWriter.mentionsString(relationship!.role)) || ErWriter.mentionsList(relationship!.classesA)) || ErWriter.mentionsList(relationship!.classesB)) : (((assignment = statement is ErClassAssignment ? statement as ErClassAssignment : null) != null) ? (ErWriter.mentionsList(assignment!.ids) || ErWriter.mentionsList(assignment!.classes)) : (((subgraph = statement is ErSubgraph ? statement as ErSubgraph : null) != null) ? (ErWriter.mentionsString(subgraph!.id) || ErWriter.mentionsString(subgraph!.title)) : false)));
		if (mentions) {
			initial.add((start, end));
		}
	}

	static bool mentionsString(String? text) {
		return (text != null) && StringIgnoreCase.containsIgnoreCase(text!, "direction");
	}

	static bool mentionsList(List<String>? texts) {
		return (texts != null) && texts!.any(ErWriter.mentionsString);
	}

	static void checkDirections(StringBuffer output, List<(int, int)> initial) {
		if (initial.length == 0) {
			return;
		}
		String text = output.toString();
		List<(int, int)> t8965_l = initial;
		int t8966_n = t8965_l.length;
		for (int t8967_i = 0; t8967_i < t8966_n; t8967_i++) {
			(int, int) t8968_e = t8965_l[t8967_i];
			int start = t8968_e.$1;
			int end = t8968_e.$2;
			{
				for (int at = start; (at + 9) <= end; at++) {
					if (!CharSpan.sequenceEqualIgnoreCase(chars(text), at, 9, chars("direction"), 0, 9)) {
						continue;
					}
					int after = at + 9;
					int space = after;
					while ((space < text.length) && PreambleParser.isSpace(text.codeUnitAt(space))) {
						space++;
					}
					Uint16List next_a = chars(text);
					int next_o = space;
					int next_n = text.length - space;
					if (((space > after) && (next_n >= 2)) && (((CharSpan.startsWithIgnoreCase(next_a, next_o, next_n, chars("TB"), 0, 2) || CharSpan.startsWithIgnoreCase(next_a, next_o, next_n, chars("BT"), 0, 2)) || CharSpan.startsWithIgnoreCase(next_a, next_o, next_n, chars("RL"), 0, 2)) || CharSpan.startsWithIgnoreCase(next_a, next_o, next_n, chars("LR"), 0, 2))) {
						throw ArgumentError("ArgumentException");
					}
				}
			}
		}
	}

	static void writeName(String name, StringBuffer output) {
		ErWriter.checkText(name, "name");
		if ((ErLexer.isBareEntityName(chars(name), 0, name.length) && (!StringIgnoreCase.startsWithIgnoreCase(name, "accTitle"))) && (!StringIgnoreCase.startsWithIgnoreCase(name, "accDescr"))) {
			(output..write(name ?? ""));
			return;
		}
		if (!ErLexer.isQuotedEntityName(chars(name), 0, name.length)) {
			throw ArgumentError("ArgumentException");
		}
		((((output..writeCharCode(34))..write(name ?? "")))..writeCharCode(34));
	}

	static void indent(StringBuffer output, int depth) {
		StringBuilderAppend.append(output, 32, depth * 2);
	}
}
