// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SvgMarkup {
	static const String XmlNamespace = "http://www.w3.org/XML/1998/namespace";
	static const String XmlnsNamespace = "http://www.w3.org/2000/xmlns/";

	static MarkupDocument? parse(String source, bool preserveWhitespace) {
		if (source == null) {
			throw ArgumentError("ArgumentNullException: source");
		}
		try {
			return (SvgMarkupReader(source, preserveWhitespace)).readDocument();
		} catch (t22248_e) {
			if (t22248_e is SvgMarkupMarkupException) {
				return null;
			} else {
				rethrow;
			}
		}
	}

	static String write(MarkupDocument document) {
		StringBuffer builder = StringBuffer();
		bool usesXLink = document.root.descendantsAndSelf().any((MarkupNode e) => e.attributes.any((MarkupAttribute a) => (!a.isNamespaceDeclaration) && (a.namespaceName == "http://www.w3.org/1999/xlink")));
		bool declaresXLink = document.root.attributes.any((MarkupAttribute a) => ((a.isNamespaceDeclaration && (a.prefix == "xmlns")) && (a.localName == "xlink")) && (a.value == "http://www.w3.org/1999/xlink"));
		List<MarkupNode> t22249_l = document.nodes;
		int t22250_n = t22249_l.length;
		for (int t22251_i = 0; t22251_i < t22250_n; t22251_i++) {
			MarkupNode node = t22249_l[t22251_i];
			{
				if (node.kind == 3) {
					(((((builder..write("<!--" ?? "")))..write(node.value ?? "")))..write("-->" ?? ""));
				} else if (node.kind == 0) {
					SvgMarkup.writeElement(builder, node, usesXLink && (!declaresXLink));
				}
			}
		}
		return builder.toString();
	}

	static void writeElement(StringBuffer builder, MarkupNode root, bool declareXLink) {
		Stack<(MarkupNode, bool)> stack_ = Stack<(MarkupNode, bool)>();
		stack_.push((root, false));
		while (stack_.count > 0) {
			(MarkupNode, bool) t22252_t = stack_.pop();
			MarkupNode? node = t22252_t.$1;
			bool end = t22252_t.$2;
			if (end) {
				(((((builder..write("</" ?? "")))..write(node!.localName ?? "")))..writeCharCode(62));
				continue;
			}
			int t22253_s = node!.kind;
			if ((t22253_s == 1) || (t22253_s == 2)) {
				SvgMarkup.appendEscaped(builder, node!.value, false);
				continue;
			} else if (t22253_s == 3) {
				(((((builder..write("<!--" ?? "")))..write(node!.value ?? "")))..write("-->" ?? ""));
				continue;
			} else if (t22253_s == 4) {
				continue;
			}
			((builder..writeCharCode(60))..write(node!.localName ?? ""));
			List<MarkupAttribute> t22254_l = node!.attributes;
			int t22255_n = t22254_l.length;
			for (int t22256_i = 0; t22256_i < t22255_n; t22256_i++) {
				MarkupAttribute attribute = t22254_l[t22256_i];
				{
					(builder..writeCharCode(32));
					if (attribute.isNamespaceDeclaration) {
						(builder..write(((attribute.prefix.length == 0) ? "xmlns" : "xmlns:${attribute.localName}") ?? ""));
					} else {
						(((builder..write(((attribute.namespaceName == "http://www.w3.org/1999/xlink") ? "xlink:" : "") ?? "")))..write(attribute.localName ?? ""));
					}
					(builder..write("=\"" ?? ""));
					SvgMarkup.appendEscaped(builder, attribute.value, true);
					(builder..writeCharCode(34));
				}
			}
			if ((identical(node!, root)) && declareXLink) {
				(((((builder..write(" xmlns:xlink=\"" ?? "")))..write("http://www.w3.org/1999/xlink" ?? "")))..writeCharCode(34));
			}
			if (node!.children.length == 0) {
				(builder..write("/>" ?? ""));
				continue;
			}
			(builder..writeCharCode(62));
			stack_.push((node!, true));
			for (int i = node!.children.length - 1; i >= 0; i--) {
				stack_.push((node!.children[i], false));
			}
		}
	}

	static void appendEscaped(StringBuffer builder, String value, bool attribute) {
		String t22257_l = value;
		int t22258_n = t22257_l.length;
		for (int t22259_i = 0; t22259_i < t22258_n; t22259_i++) {
			int c = t22257_l.codeUnitAt(t22259_i);
			{
				if (c == 38) {
					(builder..write("&amp;" ?? ""));
				} else if (c == 60) {
					(builder..write("&lt;" ?? ""));
				} else if (c == 62) {
					(builder..write("&gt;" ?? ""));
				} else if (c == 13) {
					(builder..write("&#xD;" ?? ""));
				} else if ((c == 34) && attribute) {
					(builder..write("&quot;" ?? ""));
				} else if ((c == 10) && attribute) {
					(builder..write("&#xA;" ?? ""));
				} else if ((c == 9) && attribute) {
					(builder..write("&#x9;" ?? ""));
				} else {
					(builder..writeCharCode(c));
				}
			}
		}
	}
}
