// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ClassWriter {

	static void write(ClassDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		(((output..write(document.keyword ?? "")))..writeCharCode(10));
		PreambleWriter.writeAccessibility(output, document, "  ");
		ClassWriter.writeStatements(document.statements, output, 1, false);
	}

	static void writeStatements(List<ClassStatement> statements, StringBuffer output, int depth, bool inNamespace) {
		List<ClassStatement> t8336_l = statements;
		int t8337_n = t8336_l.length;
		for (int t8338_i = 0; t8338_i < t8337_n; t8338_i++) {
			ClassStatement statement = t8336_l[t8338_i];
			{
				ClassWriter.indent(output, depth);
				ClassDefinition? definition = null;
				ClassNote? note = null;
				ClassNamespace? space = null;
				ClassRelation? relation = null;
				ClassMemberStatement? member = null;
				ClassAnnotation? annotation = null;
				ClassInteraction? interaction = null;
				ClassStyle? style = null;
				ClassStyleDefinition? definition_2 = null;
				ClassCssClass? cssClass = null;
				ClassDirection? direction = null;
				ClassStatement t8339_s = statement;
				if ((definition = t8339_s is ClassDefinition ? t8339_s as ClassDefinition : null) != null) {
					ClassWriter.writeDefinition(definition!, output, depth);
				} else if ((note = t8339_s is ClassNote ? t8339_s as ClassNote : null) != null) {
					(output..write("note " ?? ""));
					String? noteClass = null;
					if ((noteClass = note!.className) != null) {
						(output..write("for " ?? ""));
						ClassWriter.writeName(noteClass!, output, true);
						(output..writeCharCode(32));
					}
					ClassWriter.writeQuoted(note!.text, output);
				} else if ((space = t8339_s is ClassNamespace ? t8339_s as ClassNamespace : null) != null) {
					(output..write("namespace " ?? ""));
					ClassWriter.writeName(space!.name, output, false);
					String? label = null;
					if ((label = space!.label) != null) {
						(output..writeCharCode(91));
						ClassWriter.writeQuoted(label!, output);
						(output..writeCharCode(93));
					}
					(output..write(" {\n" ?? ""));
					ClassWriter.writeStatements(space!.statements, output, depth + 1, true);
					ClassWriter.indent(output, depth);
					(output..writeCharCode(125));
				} else if (((relation = t8339_s is ClassRelation ? t8339_s as ClassRelation : null) != null) && (!inNamespace)) {
					ClassWriter.writeRelation(relation!, output);
				} else if (((member = t8339_s is ClassMemberStatement ? t8339_s as ClassMemberStatement : null) != null) && (!inNamespace)) {
					ClassWriter.writeName(member!.className, output, true);
					String? text = null;
					if ((text = member!.member) != null) {
						(output..write(" : " ?? ""));
						ClassWriter.writeLabel(text!, output);
					}
				} else if (((annotation = t8339_s is ClassAnnotation ? t8339_s as ClassAnnotation : null) != null) && (!inNamespace)) {
					(((((output..write("<<" ?? "")))..write(ClassWriter.alphaNum(annotation!.annotation, "annotation") ?? "")))..write(">> " ?? ""));
					ClassWriter.writeName(annotation!.className, output, true);
				} else if (((interaction = t8339_s is ClassInteraction ? t8339_s as ClassInteraction : null) != null) && (!inNamespace)) {
					ClassWriter.writeInteraction(interaction!, output);
				} else if (((style = t8339_s is ClassStyle ? t8339_s as ClassStyle : null) != null) && (!inNamespace)) {
					(((((output..write("style " ?? "")))..write(ClassWriter.alpha(style!.id, "style id") ?? "")))..writeCharCode(32));
					ClassWriter.writeStyles(style!.styles, output);
				} else if (((definition_2 = t8339_s is ClassStyleDefinition ? t8339_s as ClassStyleDefinition : null) != null) && (!inNamespace)) {
					(output..write("classDef " ?? ""));
					for (int i = 0; i < definition_2!.names.length; i++) {
						(((output..write(((i > 0) ? "," : "") ?? "")))..write(ClassWriter.alpha(definition_2!.names[i], "classDef name") ?? ""));
					}
					(output..writeCharCode(32));
					ClassWriter.writeStyles(definition_2!.styles, output);
				} else if (((cssClass = t8339_s is ClassCssClass ? t8339_s as ClassCssClass : null) != null) && (!inNamespace)) {
					(output..write("cssClass " ?? ""));
					ClassWriter.writeQuoted(cssClass!.ids, output);
					((output..writeCharCode(32))..write(ClassWriter.alpha(cssClass!.className, "cssClass class") ?? ""));
				} else if (((direction = t8339_s is ClassDirection ? t8339_s as ClassDirection : null) != null) && (!inNamespace)) {
					(((output..write("direction " ?? "")))..write(direction!.direction ?? ""));
				} else {
					throw ArgumentError("ArgumentException");
				}
				(output..writeCharCode(10));
			}
		}
	}

	static void writeDefinition(ClassDefinition definition, StringBuffer output, int depth) {
		if ((definition.cssClass != null) && (definition.annotation != null)) {
			throw ArgumentError("ArgumentException");
		}
		(output..write("class " ?? ""));
		ClassWriter.writeName(definition.name, output, true);
		String? label = null;
		if ((label = definition.label) != null) {
			(output..writeCharCode(91));
			ClassWriter.writeQuoted(label!, output);
			(output..writeCharCode(93));
		}
		String? cssClass = null;
		if ((cssClass = definition.cssClass) != null) {
			(((output..write(":::" ?? "")))..write(ClassWriter.alphaNum(cssClass!, "css class") ?? ""));
		}
		String? annotation = null;
		if ((annotation = definition.annotation) != null) {
			(((((output..write(" <<" ?? "")))..write(ClassWriter.alphaNum(annotation!, "annotation") ?? "")))..write(">>" ?? ""));
		}
		List<String>? members = null;
		if ((members = definition.members) == null) {
			return;
		}
		(output..write(" {\n" ?? ""));
		List<String> t8347_l = members!;
		int t8348_n = t8347_l.length;
		for (int t8349_i = 0; t8349_i < t8348_n; t8349_i++) {
			String member = t8347_l[t8349_i];
			{
				if (CharSpan.indexOfAnyCharSpanCharCharChar(chars(member), 0, member.length, 123, 125, 10) >= 0) {
					throw ArgumentError("ArgumentException");
				}
				ClassWriter.indent(output, depth + 1);
				(((output..write(member ?? "")))..writeCharCode(10));
			}
		}
		if ((members!.length == 0) && (definition.cssClass != null)) {
			ClassWriter.indent(output, depth + 1);
			(output..writeCharCode(10));
		}
		ClassWriter.indent(output, depth);
		(output..writeCharCode(125));
	}

	static void writeRelation(ClassRelation relation, StringBuffer output) {
		ClassWriter.writeName(relation.from, output, true);
		(output..writeCharCode(32));
		String? from = null;
		if ((from = relation.fromCardinality) != null) {
			ClassWriter.writeQuoted(from!, output);
			(output..writeCharCode(32));
		}
		int t8351_s;
		(output..write((((t8351_s = relation.fromEnd) == 1) ? "o" : ((t8351_s == 2) ? "<|" : ((t8351_s == 3) ? "*" : ((t8351_s == 4) ? "<" : ((t8351_s == 5) ? "()" : ""))))) ?? ""));
		(output..write(((relation.line == 1) ? ".." : "--") ?? ""));
		int t8352_s;
		(output..write((((t8352_s = relation.toEnd) == 1) ? "o" : ((t8352_s == 2) ? "|>" : ((t8352_s == 3) ? "*" : ((t8352_s == 4) ? ">" : ((t8352_s == 5) ? "()" : ""))))) ?? ""));
		(output..writeCharCode(32));
		String? to = null;
		if ((to = relation.toCardinality) != null) {
			ClassWriter.writeQuoted(to!, output);
			(output..writeCharCode(32));
		}
		ClassWriter.writeName(relation.to, output, true);
		String? label = null;
		if ((label = relation.label) != null) {
			(output..write(" : " ?? ""));
			ClassWriter.writeLabel(label!, output);
		}
	}

	static void writeInteraction(ClassInteraction interaction, StringBuffer output) {
		int t8355_s = interaction.kind;
		if (t8355_s == 0) {
			(output..write("callback " ?? ""));
			ClassWriter.writeName(interaction.className, output, true);
			(output..writeCharCode(32));
			ClassWriter.writeQuoted(interaction.target, output);
			ClassWriter.writeTooltip(interaction, output);
		} else if (t8355_s == 1) {
			(output..write("link " ?? ""));
			ClassWriter.writeName(interaction.className, output, true);
			(output..writeCharCode(32));
			ClassWriter.writeQuoted(interaction.target, output);
			ClassWriter.writeTooltip(interaction, output);
			ClassWriter.writeLinkTarget(interaction, output);
		} else if (t8355_s == 2) {
			if ((((interaction.target.length == 0) || ClassLexer.isSpace(interaction.target.codeUnitAt(0))) || interaction.target.contains(String.fromCharCode(40))) || ((interaction.arguments_ != null) && interaction.arguments_!.contains(String.fromCharCode(41)))) {
				throw ArgumentError("ArgumentException");
			}
			(output..write("click " ?? ""));
			ClassWriter.writeName(interaction.className, output, true);
			((((((((output..write(" call " ?? "")))..write(interaction.target ?? "")))..writeCharCode(40))..write(interaction.arguments_ ?? "")))..writeCharCode(41));
			ClassWriter.writeTooltip(interaction, output);
		} else {
			(output..write("click " ?? ""));
			ClassWriter.writeName(interaction.className, output, true);
			(output..write(" href " ?? ""));
			ClassWriter.writeQuoted(interaction.target, output);
			ClassWriter.writeTooltip(interaction, output);
			ClassWriter.writeLinkTarget(interaction, output);
		}
	}

	static void writeTooltip(ClassInteraction interaction, StringBuffer output) {
		String? tooltip = null;
		if ((tooltip = interaction.tooltip) != null) {
			(output..writeCharCode(32));
			ClassWriter.writeQuoted(tooltip!, output);
		}
	}

	static void writeLinkTarget(ClassInteraction interaction, StringBuffer output) {
		String? target = null;
		if ((target = interaction.linkTarget) != null) {
			if (!((((target! == "_self") || (target! == "_blank")) || (target! == "_parent")) || (target! == "_top"))) {
				throw ArgumentError("ArgumentException");
			}
			((output..writeCharCode(32))..write(target! ?? ""));
		}
	}

	static void writeStyles(List<String> styles, StringBuffer output) {
		if (styles.length == 0) {
			throw ArgumentError("ArgumentException: A style statement needs a style.");
		}
		for (int i = 0; i < styles.length; i++) {
			(((output..write(((i > 0) ? "," : "") ?? "")))..write(styles[i] ?? ""));
		}
	}

	static void writeName(String name, StringBuffer output, bool generic) {
		if ((generic && (name.length > 2)) && (name.codeUnitAt(name.length - 1) == 126)) {
			int open = name.lastIndexOf(String.fromCharCode(126), name.length - 2);
			if ((((open > 0) && (open < (name.length - 2))) && ClassWriter.isGenericType(name.substring(open + 1, name.length - 1))) && ClassWriter.tryWriteBase(name.substring(0, open), output)) {
				(output..write(name.substring(open) ?? ""));
				return;
			}
		}
		if (!ClassWriter.tryWriteBase(name, output)) {
			throw ArgumentError("ArgumentException");
		}
	}

	static bool tryWriteBase(String name, StringBuffer output) {
		if (ClassLexer.readsAsName(name)) {
			(output..write(name ?? ""));
			return true;
		}
		int t8358_p = 0;
		if ((((name.length == 0) || name.contains(String.fromCharCode(96))) || (((t8358_p = name.codeUnitAt(0)) == 34) || (t8358_p == 126))) || ClassWriter.startsWithKeyword(name)) {
			return false;
		}
		((((output..writeCharCode(96))..write(name ?? "")))..writeCharCode(96));
		return true;
	}

	static bool isGenericType(String type) {
		return (((type.length > 0) && (!type.contains(String.fromCharCode(126)))) && (type.codeUnitAt(0) != 34)) && (!ClassWriter.startsWithKeyword(type));
	}

	static bool startsWithKeyword(String text) {
		if (text.startsWith("<<") || text.startsWith(">>")) {
			return true;
		}
		List<String?> t8359_a = <String?>["cssClass", "callback", "link", "click", "note", "href"];
		int t8360_o = 0;
		int t8361_n = 6;
		for (int t8362_i = 0; t8362_i < t8361_n; t8362_i++) {
			String keyword = t8359_a[t8360_o + t8362_i]!;
			{
				if (text.startsWith(keyword) && ((text.length == keyword.length) || (!ClassLexer.isWordChar(text.codeUnitAt(keyword.length))))) {
					return true;
				}
			}
		}
		return false;
	}

	static String alphaNum(String text, String what) {
		return ClassLexer.readsAsAlphaNum(text) ? text : (throw ArgumentError("ArgumentException"));
	}

	static String alpha(String text, String what) {
		return ClassLexer.readsAsAlpha(text) ? text : (throw ArgumentError("ArgumentException"));
	}

	static void writeQuoted(String text, StringBuffer output) {
		(output..writeCharCode(34));
		if (text.length == 0) {
			(output..writeCharCode(32));
		}
		String t8363_l = text;
		int t8364_n = t8363_l.length;
		for (int t8365_i = 0; t8365_i < t8364_n; t8365_i++) {
			int c = t8363_l.codeUnitAt(t8365_i);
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

	static void writeLabel(String text, StringBuffer output) {
		String t8366_l = text;
		int t8367_n = t8366_l.length;
		for (int t8368_i = 0; t8368_i < t8367_n; t8368_i++) {
			int c = t8366_l.codeUnitAt(t8368_i);
			{
				if (c == 58) {
					(output..write("#58;" ?? ""));
				} else if (c == 59) {
					(output..write("#59;" ?? ""));
				} else if ((c == 10) || (c == 13)) {
					(output..writeCharCode(32));
				} else {
					(output..writeCharCode(c));
				}
			}
		}
	}

	static void indent(StringBuffer output, int depth) {
		StringBuilderAppend.append(output, 32, depth * 2);
	}
}
