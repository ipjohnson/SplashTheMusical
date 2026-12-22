// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SvgSanitizer {

	static Set<String> get defaultAllowedElements {
		return SvgValues.Elements;
	}

	static Set<String> get defaultAllowedAttributes {
		return SvgValues.Attributes;
	}

	static SvgSanitizeResult sanitizeString(String svg) {
		return SvgSanitizer.sanitizeStringFrozenSetFrozenSetBoolInt(svg, SvgValues.Elements, SvgValues.Attributes, false, 0);
	}

	static SvgSanitizeResult sanitizeStringSanitizeMode(String svg, int mode) {
		return SvgSanitizer.applyMode(SvgSanitizer.sanitizeString(svg), mode);
	}

	static SvgSanitizeResult sanitizeStringFrozenSetFrozenSet(String svg, Set<String> allowedElements, Set<String> allowedAttributes) {
		return SvgSanitizer.sanitizeStringFrozenSetFrozenSetBoolInt(svg, allowedElements, allowedAttributes, false, 0);
	}

	static SvgSanitizeResult sanitizeStringFrozenSetFrozenSetSanitizeMode(String svg, Set<String> allowedElements, Set<String> allowedAttributes, int mode) {
		return SvgSanitizer.applyMode(SvgSanitizer.sanitizeStringFrozenSetFrozenSet(svg, allowedElements, allowedAttributes), mode);
	}

	static SvgSanitizeResult sanitizeRendererOutput(String svg) {
		return SvgSanitizer.sanitizeStringFrozenSetFrozenSetBoolInt(svg, SvgValues.Elements, SvgValues.Attributes, true, 0);
	}

	static SvgSanitizeResult applyMode(SvgSanitizeResult result, int mode) {
		if (!((mode == 0) || (mode == 1))) {
			throw ArgumentError("ArgumentOutOfRangeException: mode");
		}
		return ((mode == 1) && result.hasViolations) ? (throw MermaidSvgException(result.violations)) : result;
	}

	static SvgSanitizeResult sanitizeStringFrozenSetFrozenSetBoolInt(String svg, Set<String> allowedElements, Set<String> allowedAttributes, bool allowStyle, int depth) {
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		if (allowedElements == null) {
			throw ArgumentError("ArgumentNullException: allowedElements");
		}
		if (allowedAttributes == null) {
			throw ArgumentError("ArgumentNullException: allowedAttributes");
		}
		MarkupDocument? document = null;
		if ((document = SvgMarkup.parse(svg, true)) == null) {
			return SvgSanitizer.rejected(SvgViolation.ofStringStringString("document", "malformed-xml", null));
		}
		(List<SvgViolation>, bool) t21614_t = SvgSanitizer.sanitizeMarkupDocumentFrozenSetFrozenSetBoolInt(document!, allowedElements, allowedAttributes, allowStyle, depth);
		List<SvgViolation>? violations = t21614_t.$1;
		bool rejected = t21614_t.$2;
		if (rejected) {
			SvgSanitizeResult t21615_new = SvgSanitizeResult();
			t21615_new.svg = "<svg xmlns=\"http://www.w3.org/2000/svg\"></svg>";
			t21615_new.hasViolations = true;
			t21615_new.violations = violations!;
			return t21615_new;
		}
		if (violations!.length == 0) {
			SvgSanitizeResult t21616_new = SvgSanitizeResult();
			t21616_new.svg = svg;
			t21616_new.hasViolations = false;
			t21616_new.violations = <SvgViolation>[];
			return t21616_new;
		}
		SvgSanitizeResult t21617_new = SvgSanitizeResult();
		t21617_new.svg = SvgMarkup.write(document!);
		t21617_new.hasViolations = true;
		t21617_new.violations = violations!;
		return t21617_new;
	}

	static (List<SvgViolation>, bool) sanitizeMarkupDocumentFrozenSetFrozenSetBoolInt(MarkupDocument document, Set<String> allowedElements, Set<String> allowedAttributes, bool allowStyle, int depth) {
		MarkupNode root = document.root;
		String rootNamespace = root.namespaceName;
		if ((((root.localName != "svg") || (!allowedElements.contains("svg"))) || (!((rootNamespace == "") || (rootNamespace == "http://www.w3.org/2000/svg")))) || ((rootNamespace == "http://www.w3.org/2000/svg") && (SvgSanitizer.defaultNamespace(root) != "http://www.w3.org/2000/svg"))) {
			return (<SvgViolation>[SvgViolation.ofStringStringString("element", root.localName, null)], true);
		}
		List<SvgViolation> violations = <SvgViolation>[];
		if (document.hasDeclaration) {
			violations.add(SvgViolation.ofStringStringString("node", "xml-declaration", null));
			document.hasDeclaration = false;
		}
		List<MarkupNode> instructions = <MarkupNode>[];
		List<MarkupNode> t21618_l = document.nodes;
		int t21619_n = t21618_l.length;
		for (int t21620_i = 0; t21620_i < t21619_n; t21620_i++) {
			MarkupNode node = t21618_l[t21620_i];
			{
				listAddRange(instructions, (node.kind == 0) ? node.descendantNodesAndSelf().where((MarkupNode n) => n.kind == 4).toList() : ((node.kind == 4) ? (<MarkupNode>[node]) : (<MarkupNode>[])));
			}
		}
		List<MarkupNode> t21621_l = instructions;
		int t21622_n = t21621_l.length;
		for (int t21623_i = 0; t21623_i < t21622_n; t21623_i++) {
			MarkupNode instruction = t21621_l[t21623_i];
			{
				violations.add(SvgViolation.ofStringStringString("node", instruction.localName, null));
				if (instruction.parent == null) {
					document.nodes.remove(instruction);
				} else {
					instruction.remove();
				}
			}
		}
		MarkupNode? style = allowStyle ? ListMembers.find<MarkupNode>(root.children, (MarkupNode e) => (e.kind == 0) && SvgSanitizer.isRendererStyle(e, root)) : null;
		List<MarkupNode> elementsToRemove = root.descendantsAndSelf().where((MarkupNode e) => (e.namespaceName != rootNamespace) || ((e.localName == "style") ? (!(identical(e, style))) : ((!allowedElements.contains(e.localName)) || (!SvgValues.Elements.contains(e.localName))))).toList();
		Set<MarkupNode> removed = Set.of(elementsToRemove);
		List<MarkupNode> t21624_l = elementsToRemove;
		int t21625_n = t21624_l.length;
		for (int t21626_i = 0; t21626_i < t21625_n; t21626_i++) {
			MarkupNode element = t21624_l[t21626_i];
			{
				violations.add(SvgViolation.ofStringStringString("element", element.localName, null));
				if (!element.hasAncestorIn(removed)) {
					element.remove();
				}
			}
		}
		List<MarkupNode> t21627_l = root.descendantsAndSelf();
		int t21628_n = t21627_l.length;
		for (int t21629_i = 0; t21629_i < t21628_n; t21629_i++) {
			MarkupNode element = t21627_l[t21629_i];
			{
				List<MarkupAttribute> t21630_l = element.attributes.where((MarkupAttribute a) => !SvgSanitizer.isAllowedAttribute(element, a, root, allowedAttributes, depth)).toList();
				int t21631_n = t21630_l.length;
				for (int t21632_i = 0; t21632_i < t21631_n; t21632_i++) {
					MarkupAttribute attribute = t21630_l[t21632_i];
					{
						violations.add(SvgViolation.ofStringStringString("attribute", attribute.localName, element.localName));
						element.attributes.remove(attribute);
					}
				}
			}
		}
		List<MarkupNode> t21634_l = root.descendantsAndSelf().where((MarkupNode e) {
			String t21633_p;
			return ((((t21633_p = e.localName) == "image") || (t21633_p == "title")) || (t21633_p == "desc")) || (t21633_p == "metadata");
		}).toList();
		int t21635_n = t21634_l.length;
		for (int t21636_i = 0; t21636_i < t21635_n; t21636_i++) {
			MarkupNode element = t21634_l[t21636_i];
			{
				bool image = element.localName == "image";
				List<MarkupNode> t21637_l = element.children.where((MarkupNode n) => image || (!n.isText)).toList();
				int t21638_n = t21637_l.length;
				for (int t21639_i = 0; t21639_i < t21638_n; t21639_i++) {
					MarkupNode child = t21637_l[t21639_i];
					{
						violations.add((child.kind == 0) ? (SvgViolation.ofStringStringString("element", child.localName, element.localName)) : (SvgViolation.ofStringStringString("content", child.nodeTypeName, element.localName)));
						child.remove();
					}
				}
			}
		}
		return (violations, false);
	}

	static String defaultNamespace(MarkupNode element) {
		MarkupAttribute? declaration = ListMembers.findLast<MarkupAttribute>(element.attributes, (MarkupAttribute a) => a.isNamespaceDeclaration && (a.prefix.length == 0));
		return (declaration == null) ? "" : declaration!.value;
	}

	static SvgSanitizeResult rejected(SvgViolation violation) {
		SvgSanitizeResult t21640_new = SvgSanitizeResult();
		t21640_new.svg = "<svg xmlns=\"http://www.w3.org/2000/svg\"></svg>";
		t21640_new.hasViolations = true;
		t21640_new.violations = <SvgViolation>[violation];
		return t21640_new;
	}

	static bool isAllowedAttribute(MarkupNode element, MarkupAttribute attribute, MarkupNode root, Set<String> allowed, int depth) {
		String name = attribute.localName;
		if (attribute.isNamespaceDeclaration) {
			return (identical(element, root)) && (((name == "xmlns") && (attribute.value == "http://www.w3.org/2000/svg")) || ((name == "xlink") && (attribute.value == "http://www.w3.org/1999/xlink")));
		}
		if (name == "href") {
			String t21641_p;
			return ((((t21641_p = attribute.namespaceName) == "") || (t21641_p == "http://www.w3.org/1999/xlink")) && (element.localName == "image")) && (SvgValues.decodeImageDataUri(attribute.value, (String svg) => (depth < 4) && (!SvgSanitizer.sanitizeStringFrozenSetFrozenSetBoolInt(svg, SvgValues.Elements, SvgValues.Attributes, false, depth + 1).hasViolations)) != null);
		}
		if (attribute.namespaceName.length > 0) {
			return false;
		}
		if (name.startsWith("data-") || name.startsWith("aria-")) {
			return true;
		}
		return (allowed.contains(name) && SvgValues.Attributes.contains(name)) && SvgValues.isAllowedValueStringCharSpan(name, chars(attribute.value), 0, attribute.value.length);
	}

	static bool isRendererStyle(MarkupNode element, MarkupNode root) {
		MarkupAttribute? id = null;
		bool t21644_b = (((element.localName == "style") && (element.attributes.length == 0)) && element.children.every((MarkupNode n) => n.isText)) && ((id = root.attribute("id")) != null);
		if (t21644_b) {
			Uint16List t21643_a = chars(element.textValue());
			t21644_b = StyleTextCheck.isAllowed(t21643_a, 0, t21643_a.length, id!.value);
		}
		return t21644_b;
	}
}
