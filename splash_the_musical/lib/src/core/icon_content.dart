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
		List<MarkupNode> t18825_l = root.descendantsAndSelf();
		int t18826_n = t18825_l.length;
		for (int t18827_i = 0; t18827_i < t18826_n; t18827_i++) {
			MarkupNode element = t18825_l[t18827_i];
			{
				MarkupAttribute? style = null;
				if ((!(identical(element, root))) && ((style = element.attribute("style")) != null)) {
					IconContent.applyStyle(element, style!.value);
				}
			}
		}
		(List<SvgViolation>, bool) t18829_t = SvgSanitizer.sanitizeMarkupDocumentFrozenSetFrozenSetBoolInt(document!, SvgValues.WriterElements, SvgValues.WriterAttributes, false, 0);
		List<SvgViolation>? violations = t18829_t.$1;
		bool rejected = t18829_t.$2;
		List<SvgViolation> removed = violations!.where((SvgViolation v) => !((v.kind == "attribute") && (v.name == "style"))).toList();
		if (rejected) {
			return (<IconElement>[], "", removed);
		}
		List<IconElement> content = IconContent.convertList(root.children);
		return (content, IconContent.writeImmutableArray(content), removed);
	}

	static void applyStyle(MarkupNode element, String style) {
		List<String?> t18830_a = style.split(String.fromCharCode(59));
		int t18831_o = 0;
		int t18832_n = t18830_a.length;
		for (int t18833_i = 0; t18833_i < t18832_n; t18833_i++) {
			String declaration = t18830_a[t18831_o + t18833_i]!;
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
		int t18834_p;
		return ((((t18834_p = value.length) > 0) && (t18834_p <= 256)) && (StringSearch.indexOfAny(value, Uint16List.fromList([123, 125, 92, 60, 62, 64])) < 0)) && ((!value.contains(String.fromCharCode(40))) || SvgValues.isAllowedPaint(chars(value), 0, value.length));
	}

	static List<IconElement> convertList(List<MarkupNode> nodes) {
		List<IconElement> list = <IconElement>[];
		List<MarkupNode> t18835_l = nodes;
		int t18836_n = t18835_l.length;
		for (int t18837_i = 0; t18837_i < t18836_n; t18837_i++) {
			MarkupNode node = t18835_l[t18837_i];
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
		List<MarkupAttribute> t18838_l = element.attributes;
		int t18839_n = t18838_l.length;
		for (int t18840_i = 0; t18840_i < t18839_n; t18840_i++) {
			MarkupAttribute attribute = t18838_l[t18840_i];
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
		List<IconElement> t18841_l = content;
		int t18842_n = t18841_l.length;
		for (int t18843_i = 0; t18843_i < t18842_n; t18843_i++) {
			IconElement element = t18841_l[t18843_i];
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
		List<IconAttribute> t18844_l = element.attributes;
		int t18845_n = t18844_l.length;
		for (int t18846_i = 0; t18846_i < t18845_n; t18846_i++) {
			IconAttribute attribute = t18844_l[t18846_i];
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
		List<IconElement> t18847_l = element.children;
		int t18848_n = t18847_l.length;
		for (int t18849_i = 0; t18849_i < t18848_n; t18849_i++) {
			IconElement child = t18847_l[t18849_i];
			{
				IconContent.writeStringBuilderIconElement(builder, child);
			}
		}
		(((((builder..write("</" ?? "")))..write(element.name! ?? "")))..writeCharCode(62));
	}
}
