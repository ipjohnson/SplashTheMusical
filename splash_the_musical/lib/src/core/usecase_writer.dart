// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class UsecaseWriter {

	static void write(UsecaseDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		(output..write("usecase-beta\n" ?? ""));
		PreambleWriter.writeAccessibility(output, document, "");
		List<UsecaseStatement> t17041_l = document.statements;
		int t17042_n = t17041_l.length;
		for (int t17043_i = 0; t17043_i < t17042_n; t17043_i++) {
			UsecaseStatement statement = t17041_l[t17043_i];
			{
				UsecaseWriter.writeStatement(output, statement, "");
			}
		}
	}

	static void writeStatement(StringBuffer output, UsecaseStatement statement, String indent) {
		(output..write(indent ?? ""));
		UsecaseDirectionStatement? direction = null;
		UsecaseActorStatement? actors = null;
		UsecaseNodeStatement? node = null;
		UsecaseBoundaryStatement? boundary = null;
		UsecaseNoteStatement? note = null;
		UsecaseJsonStatement? json = null;
		UsecaseClassDefStatement? classDef = null;
		UsecaseClassStatement? classes = null;
		UsecaseStyleStatement? style = null;
		UsecaseMetadataStatement? metadata = null;
		UsecaseStatement t17044_s = statement;
		if ((direction = t17044_s is UsecaseDirectionStatement ? t17044_s as UsecaseDirectionStatement : null) != null) {
			(((output..write("direction " ?? "")))..write(UsecaseWriter.name(direction!.direction) ?? ""));
		} else if ((actors = t17044_s is UsecaseActorStatement ? t17044_s as UsecaseActorStatement : null) != null) {
			(output..write("actor " ?? ""));
			for (int i = 0; i < actors!.actors.length; i++) {
				if (i > 0) {
					(output..write(", " ?? ""));
				}
				UsecaseWriter.writeNode(output, actors!.actors[i]);
			}
			UsecaseWriter.writeRelation(output, actors!.relation);
		} else if ((node = t17044_s is UsecaseNodeStatement ? t17044_s as UsecaseNodeStatement : null) != null) {
			UsecaseWriter.writeNode(output, node!.node);
			UsecaseWriter.writeRelation(output, node!.relation);
		} else if ((boundary = t17044_s is UsecaseBoundaryStatement ? t17044_s as UsecaseBoundaryStatement : null) != null) {
			(output..write("systemBoundary " ?? ""));
			UsecaseWriter.writeNode(output, boundary!.boundary);
			(output..writeCharCode(10));
			List<UsecaseStatement> t17045_l = boundary!.children;
			int t17046_n = t17045_l.length;
			for (int t17047_i = 0; t17047_i < t17046_n; t17047_i++) {
				UsecaseStatement child = t17045_l[t17047_i];
				{
					UsecaseWriter.writeStatement(output, child, "${indent}  ");
				}
			}
			(((output..write(indent ?? "")))..write("end" ?? ""));
		} else if ((note = t17044_s is UsecaseNoteStatement ? t17044_s as UsecaseNoteStatement : null) != null) {
			(((((output..write("note for " ?? "")))..write(note!.target ?? "")))..writeCharCode(32));
			UsecaseWriter.writeText(output, note!.text);
		} else if ((json = t17044_s is UsecaseJsonStatement ? t17044_s as UsecaseJsonStatement : null) != null) {
			(((((((output..write("json " ?? "")))..write(json!.id ?? "")))..write(" @ " ?? "")))..write(json!.json ?? ""));
			UsecaseWriter.writeClasses(output, json!.classes);
		} else if ((classDef = t17044_s is UsecaseClassDefStatement ? t17044_s as UsecaseClassDefStatement : null) != null) {
			(output..write("classDef " ?? ""));
			UsecaseWriter.writeList(output, classDef!.names);
			(output..writeCharCode(32));
			UsecaseWriter.writeStyles(output, classDef!.styles);
		} else if ((classes = t17044_s is UsecaseClassStatement ? t17044_s as UsecaseClassStatement : null) != null) {
			(output..write("class " ?? ""));
			UsecaseWriter.writeList(output, classes!.targets);
			(output..writeCharCode(32));
			UsecaseWriter.writeList(output, classes!.classes);
		} else if ((style = t17044_s is UsecaseStyleStatement ? t17044_s as UsecaseStyleStatement : null) != null) {
			(((((output..write("style " ?? "")))..write(style!.target ?? "")))..writeCharCode(32));
			UsecaseWriter.writeStyles(output, style!.styles);
		} else if ((metadata = t17044_s is UsecaseMetadataStatement ? t17044_s as UsecaseMetadataStatement : null) != null) {
			String? id = null;
			if ((id = metadata!.id) != null) {
				(output..write(id! ?? ""));
			} else {
				UsecaseText? name = null;
				if ((name = metadata!.name) != null) {
					UsecaseWriter.writeText(output, name!);
				}
			}
			UsecaseWriter.writeMetadata(output, metadata!.properties);
		}
		(output..writeCharCode(10));
	}

	static void writeNode(StringBuffer output, UsecaseNode node) {
		String? id = null;
		if ((id = node.id) != null) {
			(output..write(id! ?? ""));
			UsecaseText? label = null;
			if ((label = node.label) != null) {
				(output..writeCharCode(node.square ? 91 : 40));
				UsecaseWriter.writeText(output, label!);
				(output..writeCharCode(node.square ? 93 : 41));
			}
		} else {
			UsecaseText? name = null;
			if ((name = node.label) != null) {
				UsecaseWriter.writeText(output, name!);
			}
		}
		List<UsecaseProperty>? metadata = null;
		if ((metadata = node.metadata) != null) {
			UsecaseWriter.writeMetadata(output, metadata!);
		}
		String? stereotype = null;
		if ((stereotype = node.stereotype) != null) {
			(((((output..write(" <<" ?? "")))..write(stereotype! ?? "")))..write(" >>" ?? ""));
		}
		UsecaseWriter.writeClasses(output, node.classes);
	}

	static void writeClasses(StringBuffer output, List<String> classes) {
		if (classes.length > 0) {
			(output..write(":::" ?? ""));
			UsecaseWriter.writeList(output, classes);
		}
	}

	static void writeRelation(StringBuffer output, UsecaseRelation? relation) {
		if (relation == null) {
			return;
		}
		(output..writeCharCode(32));
		String? id = null;
		if ((id = relation!.id) != null) {
			(((output..write(id! ?? "")))..write("@ " ?? ""));
		}
		String dashes = StringRepeat.repeat(45, math.max(1, relation!.length) + 1);
		UsecaseText? label = relation!.label;
		int t17056_s = relation!.type;
		if (t17056_s == 1) {
			(output..write("..>:include" ?? ""));
		} else if (t17056_s == 2) {
			(output..write("..>:extend" ?? ""));
		} else if (t17056_s == 3) {
			(output..write("--|>" ?? ""));
		} else {
			int t17057_s;
			(String, String) t17058_t = ((t17057_s = relation!.arrow) == 1) ? ("<--", dashes) : ((t17057_s == 2) ? ("--", dashes) : ((t17057_s == 3) ? ("--", "--o") : ((t17057_s == 4) ? ("--", "--x") : ((t17057_s == 5) ? ("o--", "--") : ((t17057_s == 6) ? ("x--", "--") : ("--", "${dashes}>"))))));
			String? head = t17058_t.$1;
			String? tail = t17058_t.$2;
			if (label == null) {
				int t17059_s;
				(output..write((((t17059_s = relation!.arrow) == 1) ? "<${dashes}" : (((t17059_s == 5) || (t17059_s == 6)) ? head! : tail!)) ?? ""));
			} else {
				(((output..write(head! ?? "")))..writeCharCode(32));
				UsecaseWriter.writeText(output, label!);
				((output..writeCharCode(32))..write(tail! ?? ""));
			}
		}
		(output..writeCharCode(32));
		UsecaseWriter.writeNode(output, relation!.target);
	}

	static void writeMetadata(StringBuffer output, List<UsecaseProperty> properties) {
		(output..write("@{" ?? ""));
		for (int i = 0; i < properties.length; i++) {
			(output..write(((i > 0) ? ", " : " ") ?? ""));
			UsecaseWriter.writeWord(output, properties[i].key);
			(output..write(": " ?? ""));
			bool? t17060_p;
			if ((t17060_p = properties[i].flag) != null) {
				(output..write((t17060_p! ? "true" : "false") ?? ""));
			} else {
				UsecaseWriter.writeWord(output, properties[i].value ?? "");
			}
		}
		(output..write(((properties.length > 0) ? " }" : "}") ?? ""));
	}

	static void writeWord(StringBuffer output, String text) {
		if (UsecaseWriter.isIdentifier(text)) {
			(output..write(text ?? ""));
		} else {
			UsecaseWriter.writeText(output, UsecaseText(text, false));
		}
	}

	static bool isIdentifier(String text) {
		if (text.length == 0) {
			return false;
		}
		String t17061_l = text;
		int t17062_n = t17061_l.length;
		for (int t17063_i = 0; t17063_i < t17062_n; t17063_i++) {
			int c = t17061_l.codeUnitAt(t17063_i);
			{
				if (!UsecaseLexer.isWordChar(c)) {
					return false;
				}
			}
		}
		return ((!(((((((((((((((((text == "actor") || (text == "systemBoundary")) || (text == "end")) || (text == "direction")) || (text == "TD")) || (text == "TB")) || (text == "BT")) || (text == "LR")) || (text == "RL")) || (text == "note")) || (text == "for")) || (text == "json")) || (text == "classDef")) || (text == "class")) || (text == "style")) || (text == "true")) || (text == "false"))) && (!StringIgnoreCase.equalsIgnoreCase(text, "include"))) && (!StringIgnoreCase.equalsIgnoreCase(text, "extend"));
	}

	static void writeText(StringBuffer output, UsecaseText text) {
		if (text.markdown) {
			(((((output..write("\"`" ?? "")))..write(text.text ?? "")))..write("`\"" ?? ""));
		} else {
			int quote = (text.text.contains(String.fromCharCode(34)) || text.text.startsWith(String.fromCharCode(96))) ? 39 : 34;
			((((output..writeCharCode(quote))..write(text.text ?? "")))..writeCharCode(quote));
		}
	}

	static void writeList(StringBuffer output, List<String> items) {
		for (int i = 0; i < items.length; i++) {
			if (i > 0) {
				(output..write(", " ?? ""));
			}
			(output..write(items[i] ?? ""));
		}
	}

	static void writeStyles(StringBuffer output, List<String> styles) {
		for (int i = 0; i < styles.length; i++) {
			if (i > 0) {
				(output..write(", " ?? ""));
			}
			(output..write(StringReplace.replaceStringStringString(styles[i], ",", "\\,") ?? ""));
		}
	}

	static String name(int direction) {
		return (direction == 0) ? "TD" : ((direction == 1) ? "TB" : ((direction == 2) ? "BT" : ((direction == 4) ? "RL" : "LR")));
	}
}
