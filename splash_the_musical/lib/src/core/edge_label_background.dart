// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

base class EdgeLabelBackground {
	late String paint;
	bool html = false;
	int layers = 0;
	bool opaque = false;

	EdgeLabelBackground(String Paint, bool Html, int Layers) {
		this.paint = Paint;
		this.html = Html;
		this.layers = Layers;
	}

	EdgeLabelBackground._copy(EdgeLabelBackground other) {
		this.paint = other.paint;
		this.html = other.html;
		this.layers = other.layers;
		this.opaque = other.opaque;
	}

	EdgeLabelBackground copy() {
		return EdgeLabelBackground._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other.runtimeType == runtimeType && other is EdgeLabelBackground && this.paint == other.paint && this.html == other.html && this.layers == other.layers && this.opaque == other.opaque;
	}

	@override
	int get hashCode => Object.hash(this.paint, this.html, this.layers, this.opaque);

	static EdgeLabelBackground? of(String? html, String? svg, bool htmlLabels, int htmlLayers) {
		String? paint = null;
		return ((paint = htmlLabels ? html : svg) != null) ? (EdgeLabelBackground(paint!, htmlLabels, htmlLabels ? htmlLayers : 1)) : null;
	}

	static FlowchartStyle inLook(FlowchartStyle style, DiagramRenderContext context, FlowchartDrawing? drawing) {
		LookOptions look = context.look;
		double? t10271_p;
		if ((t10271_p = look.cornerRadius) != null) {
			FlowchartStyle t10272_new = style.copy();
			t10272_new.cornerRadius = t10271_p!;
			style = t10272_new;
		}
		if ((look.shadow != null) || (look.sheen != null)) {
			FlowchartStyle t10273_new = style.copy();
			t10273_new.shadow = look.shadow;
			t10273_new.sheen = look.sheen;
			style = t10273_new;
		}
		if ((drawing != null) && (drawing!.labelTags == true)) {
			String fill = EdgeLabelBackground.theme(context.config, "background") ?? "#ffffff";
			String paint = look.opaqueEdgeLabels ? EdgeLabelBackground.opaquePaint(context.config, (style.edgeLabelBackground == null) ? null : style.edgeLabelBackground!.paint) : fill;
			FlowchartStyle t10275_new = style.copy();
			EdgeLabelTag t10276_new = EdgeLabelTag(fill, style.lineColor, paint, look.opaqueEdgeLabels);
			t10276_new.opaque = look.opaqueEdgeLabels;
			t10275_new.edgeLabelBackground = t10276_new;
			return t10275_new;
		}
		if (!look.opaqueEdgeLabels) {
			return style;
		}
		EdgeLabelBackground background = EdgeLabelBackground(EdgeLabelBackground.opaquePaint(context.config, (style.edgeLabelBackground == null) ? null : style.edgeLabelBackground!.paint), true, 1);
		background.opaque = true;
		FlowchartStyle t10277_new = style.copy();
		t10277_new.edgeLabelBackground = background;
		return t10277_new;
	}

	static String opaquePaint(MermaidConfig config, String? paint) {
		(int, int, int) t10278_t = EdgeLabelBackground.over(EdgeLabelBackground.theme(config, "background"), 255, 255, 255);
		int under_1 = t10278_t.$1;
		int under_2 = t10278_t.$2;
		int under_3 = t10278_t.$3;
		paint = paint ?? EdgeLabelBackground.theme(config, "edgeLabelBackground");
		(int, int, int) t10279_t = (paint == null) ? (under_1, under_2, under_3) : EdgeLabelBackground.over(paint!, under_1, under_2, under_3);
		int color_1 = t10279_t.$1;
		int color_2 = t10279_t.$2;
		int color_3 = t10279_t.$3;
		return "#${NumberFormat.toHex(color_1, 2, false)}${NumberFormat.toHex(color_2, 2, false)}${NumberFormat.toHex(color_3, 2, false)}";
	}

	static (int, int, int) over(String? color, int r, int g, int b) {
		int mix(double top, int under, double alpha) => MathClamp.clampDoubleDoubleDouble(MathRound.roundDouble((top * alpha) + ((under.toDouble()) * (1.0 - alpha))), 0.0, 255.0).toInt();
		Float64List cr = Float64List(1);
		Float64List cg = Float64List(1);
		Float64List cb = Float64List(1);
		Float64List alpha = Float64List(1);
		if ((color == null) || (!Khroma.tryRgba(color!, cr, cg, cb, alpha))) {
			return (r, g, b);
		}
		alpha[0] = MathClamp.clampDoubleDoubleDouble(alpha[0], 0.0, 1.0);
		return (mix(cr[0], r, alpha[0]), mix(cg[0], g, alpha[0]), mix(cb[0], b, alpha[0]));
	}

	static String? theme(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		return (((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) && (value[0]!.kind == 3)) ? value[0]!.string : null;
	}
}
