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
		(List<SvgViolation>, bool) t22560_t = SvgSanitizer.sanitizeMarkupDocumentFrozenSetFrozenSetBoolInt(document!, allowedElements, allowedAttributes, allowStyle, depth);
		List<SvgViolation>? violations = t22560_t.$1;
		bool rejected = t22560_t.$2;
		if (rejected) {
			SvgSanitizeResult t22561_new = SvgSanitizeResult();
			t22561_new.svg = "<svg xmlns=\"http://www.w3.org/2000/svg\"></svg>";
			t22561_new.hasViolations = true;
			t22561_new.violations = violations!;
			return t22561_new;
		}
		if (violations!.length == 0) {
			SvgSanitizeResult t22562_new = SvgSanitizeResult();
			t22562_new.svg = svg;
			t22562_new.hasViolations = false;
			t22562_new.violations = <SvgViolation>[];
			return t22562_new;
		}
		SvgSanitizeResult t22563_new = SvgSanitizeResult();
		t22563_new.svg = SvgMarkup.write(document!);
		t22563_new.hasViolations = true;
		t22563_new.violations = violations!;
		return t22563_new;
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
		List<MarkupNode> t22564_l = document.nodes;
		int t22565_n = t22564_l.length;
		for (int t22566_i = 0; t22566_i < t22565_n; t22566_i++) {
			MarkupNode node = t22564_l[t22566_i];
			{
				listAddRange(instructions, (node.kind == 0) ? node.descendantNodesAndSelf().where((MarkupNode n) => n.kind == 4).toList() : ((node.kind == 4) ? (<MarkupNode>[node]) : (<MarkupNode>[])));
			}
		}
		List<MarkupNode> t22567_l = instructions;
		int t22568_n = t22567_l.length;
		for (int t22569_i = 0; t22569_i < t22568_n; t22569_i++) {
			MarkupNode instruction = t22567_l[t22569_i];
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
		List<MarkupNode> t22570_l = elementsToRemove;
		int t22571_n = t22570_l.length;
		for (int t22572_i = 0; t22572_i < t22571_n; t22572_i++) {
			MarkupNode element = t22570_l[t22572_i];
			{
				violations.add(SvgViolation.ofStringStringString("element", element.localName, null));
				if (!element.hasAncestorIn(removed)) {
					element.remove();
				}
			}
		}
		List<MarkupNode> t22573_l = root.descendantsAndSelf();
		int t22574_n = t22573_l.length;
		for (int t22575_i = 0; t22575_i < t22574_n; t22575_i++) {
			MarkupNode element = t22573_l[t22575_i];
			{
				List<MarkupAttribute> t22576_l = element.attributes.where((MarkupAttribute a) => !SvgSanitizer.isAllowedAttribute(element, a, root, allowedAttributes, depth)).toList();
				int t22577_n = t22576_l.length;
				for (int t22578_i = 0; t22578_i < t22577_n; t22578_i++) {
					MarkupAttribute attribute = t22576_l[t22578_i];
					{
						violations.add(SvgViolation.ofStringStringString("attribute", attribute.localName, element.localName));
						element.attributes.remove(attribute);
					}
				}
			}
		}
		List<MarkupNode> t22580_l = root.descendantsAndSelf().where((MarkupNode e) {
			String t22579_p;
			return ((((t22579_p = e.localName) == "image") || (t22579_p == "title")) || (t22579_p == "desc")) || (t22579_p == "metadata");
		}).toList();
		int t22581_n = t22580_l.length;
		for (int t22582_i = 0; t22582_i < t22581_n; t22582_i++) {
			MarkupNode element = t22580_l[t22582_i];
			{
				bool image = element.localName == "image";
				List<MarkupNode> t22583_l = element.children.where((MarkupNode n) => image || (!n.isText)).toList();
				int t22584_n = t22583_l.length;
				for (int t22585_i = 0; t22585_i < t22584_n; t22585_i++) {
					MarkupNode child = t22583_l[t22585_i];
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
		SvgSanitizeResult t22586_new = SvgSanitizeResult();
		t22586_new.svg = "<svg xmlns=\"http://www.w3.org/2000/svg\"></svg>";
		t22586_new.hasViolations = true;
		t22586_new.violations = <SvgViolation>[violation];
		return t22586_new;
	}

	static bool isAllowedAttribute(MarkupNode element, MarkupAttribute attribute, MarkupNode root, Set<String> allowed, int depth) {
		String name = attribute.localName;
		if (attribute.isNamespaceDeclaration) {
			return (identical(element, root)) && (((name == "xmlns") && (attribute.value == "http://www.w3.org/2000/svg")) || ((name == "xlink") && (attribute.value == "http://www.w3.org/1999/xlink")));
		}
		if (name == "href") {
			String t22587_p;
			return ((((t22587_p = attribute.namespaceName) == "") || (t22587_p == "http://www.w3.org/1999/xlink")) && (element.localName == "image")) && (SvgValues.decodeImageDataUri(attribute.value, (String svg) => (depth < 4) && (!SvgSanitizer.sanitizeStringFrozenSetFrozenSetBoolInt(svg, SvgValues.Elements, SvgValues.Attributes, false, depth + 1).hasViolations)) != null);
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
		bool t22590_b = (((element.localName == "style") && (element.attributes.length == 0)) && element.children.every((MarkupNode n) => n.isText)) && ((id = root.attribute("id")) != null);
		if (t22590_b) {
			Uint16List t22589_a = chars(element.textValue());
			t22590_b = StyleTextCheck.isAllowed(t22589_a, 0, t22589_a.length, id!.value);
		}
		return t22590_b;
	}
}
