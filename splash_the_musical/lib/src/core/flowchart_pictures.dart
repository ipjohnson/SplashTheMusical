// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartPictures {
	late DiagramRenderContext context;
	int _icons = 0;

	FlowchartPictures(DiagramRenderContext context) {
		this.context = context;
	}

	void write(SvgWriter svg, FlowchartNodeDrawing node, ShapeBounds picture, FlowchartStyle style) {
		String? name = null;
		if ((name = node.icon) != null) {
			this.writeIcon(svg, name!, node, picture, style);
		} else {
			String? image = null;
			if ((image = node.image) != null) {
				this.writeImage(svg, image!, node, picture);
			}
		}
	}

	void writeIcon(SvgWriter svg, String name, FlowchartNodeDrawing node, ShapeBounds picture, FlowchartStyle style) {
		MermaidIcon? icon = this.context.icons.getIcon(name);
		if (icon == null) {
			this.context.report(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "The icon '${name}' of node '${node.id}' is in no registered icon pack, so it is drawn as mermaid's unknown icon.", 0, 0));
			icon = MermaidIcons.unknown;
		}
		String idPrefix = "${this.context.svgId}-icon${(this._icons++).toString()}-";
		(double, double, double, double, String?) t10967_t = icon!.drawing();
		double left = t10967_t.$1;
		double top = t10967_t.$2;
		double width = t10967_t.$3;
		double height = t10967_t.$4;
		String? transform = t10967_t.$5;
		svg.startElementString("g");
		svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(picture.minX, picture.minY, ", "));
		String? stroke = null;
		String? color = (((stroke = node.iconColor) != null) && SvgValues.isAllowedPaint(chars(stroke!), 0, stroke!.length)) ? stroke! : style.nodeStroke;
		if ((color != null) && SvgValues.isAllowedPaint(chars(color!), 0, color!.length)) {
			svg.writeAttributeStringString("color", color!);
		}
		svg.startElementString("svg");
		svg.writeAttributeStringDouble("width", picture.width);
		svg.writeAttributeStringDouble("height", picture.height);
		SvgValueHandler t10969_h = SvgValueHandler.ofIntIntSvgWriter(3, 4, svg);
		t10969_h.appendFormattedDouble(left);
		t10969_h.appendLiteral(" ");
		t10969_h.appendFormattedDouble(top);
		t10969_h.appendLiteral(" ");
		t10969_h.appendFormattedDouble(width);
		t10969_h.appendLiteral(" ");
		t10969_h.appendFormattedDouble(height);
		svg.writeAttributeStringSvgValueHandler("viewBox", t10969_h);
		if (transform != null) {
			svg.startElementString("g");
			svg.writeAttributeStringString("transform", transform!);
		}
		List<IconElement> t10970_l = icon!.content;
		int t10971_n = t10970_l.length;
		for (int t10972_i = 0; t10972_i < t10971_n; t10972_i++) {
			IconElement element = t10970_l[t10972_i];
			{
				FlowchartPictures.writeContent(svg, element, idPrefix);
			}
		}
		if (transform != null) {
			svg.endElement();
		}
		svg.endElement();
		svg.endElement();
	}

	static void writeContent(SvgWriter svg, IconElement element, String idPrefix) {
		if (element.name == null) {
			svg.writeText(chars(element.text ?? ""), 0, (element.text ?? "").length);
			return;
		}
		if ((!SvgValues.WriterElements.contains(element.name!)) || (element.name! == "svg")) {
			return;
		}
		svg.startElementString(element.name!);
		List<IconAttribute> t10973_l = element.attributes;
		int t10974_n = t10973_l.length;
		for (int t10975_i = 0; t10975_i < t10974_n; t10975_i++) {
			IconAttribute attribute = t10973_l[t10975_i];
			{
				String value = (!attribute.isIdReference) ? attribute.value : ((attribute.name == "id") ? "${idPrefix}${attribute.value}" : "url(#${idPrefix}${attribute.value})");
				if (((SvgValues.WriterAttributes.contains(attribute.name) || SvgValues.isDataOrAriaName(chars(attribute.name), 0, attribute.name.length)) && svg.takesAttribute(attribute.name)) && SvgValues.isAllowedValueStringCharSpan(attribute.name, chars(value), 0, value.length)) {
					svg.writeAttributeStringString(attribute.name, value);
				}
			}
		}
		List<IconElement> t10976_l = element.children;
		int t10977_n = t10976_l.length;
		for (int t10978_i = 0; t10978_i < t10977_n; t10978_i++) {
			IconElement child = t10976_l[t10978_i];
			{
				FlowchartPictures.writeContent(svg, child, idPrefix);
			}
		}
		svg.endElement();
	}

	void writeImage(SvgWriter svg, String image, FlowchartNodeDrawing node, ShapeBounds picture) {
		if (SvgWriter.isDrawableImage(image, this.context.allowRemoteImages)) {
			svg.writeImage(image, this.context.allowRemoteImages, picture.width, picture.height, "translate(${FlowchartPictures.n(picture.minX)}, ${FlowchartPictures.n(picture.minY)})");
			return;
		}
		String reason = SvgWriter.isRemoteImage(image) ? "remote images are off. Set AllowRemoteImages to draw it; STM does not fetch it" : "it is neither a base64 data: PNG or SVG image nor an http or https URL";
		this.context.report(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "The image '${image}' of node '${node.id}' is not drawn, because ${reason}.", 0, 0));
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}
}
