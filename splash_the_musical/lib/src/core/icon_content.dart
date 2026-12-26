// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class IconContent {
	static const int MaxBodyLength = 1048576;
	static final Set<String> StyleProperties = <String>{"fill", "stroke", "stroke-width", "stroke-dasharray", "stroke-dashoffset", "stroke-linecap", "stroke-linejoin", "stroke-miterlimit", "stroke-opacity", "fill-opacity", "fill-rule", "clip-rule", "opacity", "font-family", "font-size", "font-weight", "font-style", "text-anchor", "dominant-baseline", "letter-spacing", "color", "stop-color", "stop-opacity", "display", "visibility"};
	static final Set<String> ReferenceAttributes = <String>{"fill", "stroke", "marker-start", "marker-mid", "marker-end"};

	static (List<IconElement>, String, List<SvgViolation>) sanitize(String body) {
		if (body == null) {
			throw ArgumentError("ArgumentNullException: body");
		}
		if (body.length > 1048576) {
			return (<IconElement>[], "", <SvgViolation>[SvgViolation.ofStringStringString("document", "too-long", null)]);
		}
		String svg = "<svg xmlns=\"http://www.w3.org/2000/svg\">${body}</svg>";
		MarkupDocument? document = null;
		if ((document = SvgMarkup.parse(svg, false)) == null) {
			return (<IconElement>[], "", <SvgViolation>[SvgViolation.ofStringStringString("document", "malformed-xml", null)]);
		}
		MarkupNode root = document!.root;
		List<MarkupNode> t18992_l = root.descendantsAndSelf();
		int t18993_n = t18992_l.length;
		for (int t18994_i = 0; t18994_i < t18993_n; t18994_i++) {
			MarkupNode element = t18992_l[t18994_i];
			{
				MarkupAttribute? style = null;
				if ((!(identical(element, root))) && ((style = element.attribute("style")) != null)) {
					IconContent.applyStyle(element, style!.value);
				}
			}
		}
		(List<SvgViolation>, bool) t18996_t = SvgSanitizer.sanitizeMarkupDocumentFrozenSetFrozenSetBoolInt(document!, SvgValues.WriterElements, SvgValues.WriterAttributes, false, 0);
		List<SvgViolation>? violations = t18996_t.$1;
		bool rejected = t18996_t.$2;
		List<SvgViolation> removed = violations!.where((SvgViolation v) => !((v.kind == "attribute") && (v.name == "style"))).toList();
		if (rejected) {
			return (<IconElement>[], "", removed);
		}
		List<IconElement> content = IconContent.convertList(root.children);
		return (content, IconContent.writeImmutableArray(content), removed);
	}

	static void applyStyle(MarkupNode element, String style) {
		List<String?> t18997_a = style.split(String.fromCharCode(59));
		int t18998_o = 0;
		int t18999_n = t18997_a.length;
		for (int t19000_i = 0; t19000_i < t18999_n; t19000_i++) {
			String declaration = t18997_a[t18998_o + t19000_i]!;
			{
				int colon = declaration.indexOf(String.fromCharCode(58));
				if (colon <= 0) {
					continue;
				}
				String name = InvariantCase.toLowerInvariantString(StringTrim.trimString(declaration.substring(0, colon)));
				String value = StringTrim.trimString(declaration.substring(colon + 1, declaration.length));
				if (StringIgnoreCase.endsWithIgnoreCase(value, "!important")) {
					value = StringTrim.trimEndString(value.substring(0, value.length - "!important".length));
				}
				if ((IconContent.StyleProperties.contains(name) && IconContent.isSafeValue(value)) && SvgValues.isAllowedValueStringCharSpan(name, chars(value), 0, value.length)) {
					element.setAttributeValue(name, value);
				}
			}
		}
	}

	static bool isSafeValue(String value) {
		int t19001_p;
		return ((((t19001_p = value.length) > 0) && (t19001_p <= 256)) && (StringSearch.indexOfAny(value, Uint16List.fromList([123, 125, 92, 60, 62, 64])) < 0)) && ((!value.contains(String.fromCharCode(40))) || SvgValues.isAllowedPaint(chars(value), 0, value.length));
	}

	static List<IconElement> convertList(List<MarkupNode> nodes) {
		List<IconElement> list = <IconElement>[];
		List<MarkupNode> t19002_l = nodes;
		int t19003_n = t19002_l.length;
		for (int t19004_i = 0; t19004_i < t19003_n; t19004_i++) {
			MarkupNode node = t19002_l[t19004_i];
			{
				if (node.kind == 0) {
					list.add(IconContent.convertMarkupNode(node));
				} else if (node.isText && (node.value.length > 0)) {
					list.add(IconElement(null, <IconAttribute>[], <IconElement>[], node.value));
				}
			}
		}
		return List.of(list);
	}

	static IconElement convertMarkupNode(MarkupNode element) {
		List<IconAttribute> attributes = <IconAttribute>[];
		List<MarkupAttribute> t19005_l = element.attributes;
		int t19006_n = t19005_l.length;
		for (int t19007_i = 0; t19007_i < t19006_n; t19007_i++) {
			MarkupAttribute attribute = t19005_l[t19007_i];
			{
				if (attribute.isNamespaceDeclaration || (attribute.namespaceName.length > 0)) {
					continue;
				}
				String name = attribute.localName;
				String value = attribute.value;
				if (name == "id") {
					attributes.add(IconAttribute.ofStringStringBool(name, value, true));
				} else if (IconContent.ReferenceAttributes.contains(name) && value.startsWith("url(#")) {
					attributes.add(IconAttribute.ofStringStringBool(name, value.substring(5, value.length - 1), true));
				} else {
					attributes.add(IconAttribute.ofStringStringBool(name, value, false));
				}
			}
		}
		return IconElement(element.localName, List.of(attributes), IconContent.convertList(element.children), null);
	}

	static String writeImmutableArray(List<IconElement> content) {
		StringBuffer builder = StringBuffer();
		List<IconElement> t19008_l = content;
		int t19009_n = t19008_l.length;
		for (int t19010_i = 0; t19010_i < t19009_n; t19010_i++) {
			IconElement element = t19008_l[t19010_i];
			{
				IconContent.writeStringBuilderIconElement(builder, element);
			}
		}
		return builder.toString();
	}

	static void writeStringBuilderIconElement(StringBuffer builder, IconElement element) {
		if (element.name == null) {
			SvgMarkup.appendEscaped(builder, element.text ?? "", false);
			return;
		}
		((builder..writeCharCode(60))..write(element.name! ?? ""));
		List<IconAttribute> t19011_l = element.attributes;
		int t19012_n = t19011_l.length;
		for (int t19013_i = 0; t19013_i < t19012_n; t19013_i++) {
			IconAttribute attribute = t19011_l[t19013_i];
			{
				String value = (attribute.isIdReference && (attribute.name != "id")) ? "url(#${attribute.value})" : attribute.value;
				((((builder..writeCharCode(32))..write(attribute.name ?? "")))..write("=\"" ?? ""));
				SvgMarkup.appendEscaped(builder, value, true);
				(builder..writeCharCode(34));
			}
		}
		if (element.children.isEmpty) {
			(builder..write("/>" ?? ""));
			return;
		}
		(builder..writeCharCode(62));
		List<IconElement> t19014_l = element.children;
		int t19015_n = t19014_l.length;
		for (int t19016_i = 0; t19016_i < t19015_n; t19016_i++) {
			IconElement child = t19014_l[t19016_i];
			{
				IconContent.writeStringBuilderIconElement(builder, child);
			}
		}
		(((((builder..write("</" ?? "")))..write(element.name! ?? "")))..writeCharCode(62));
	}
}
