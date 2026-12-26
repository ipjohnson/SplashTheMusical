// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class HandDrawn {
	late final Mulberry32 _random;
	late final MermaidConfig _config;
	late final LayoutCheck _check;
	late final RoughStrokeBudget _budget;
	List<(int, int, void Function())>? _queue = null;
	int seed = 0;
	late final double Function() mathRandom;
	String? mainBackground = null;
	String? nodeBorder = null;

	HandDrawn(MermaidConfig config, int randomSeed, Checkpoint checkpoint, ResourceLimits limits, int detail) {
		this._config = config;
		this._check = LayoutCheck(checkpoint.isActive ? (() => checkpoint.check(0, 0)) : null, null);
		int maxLength = limits.maxOutputLength;
		this._budget = RoughStrokeBudget(maxLength, (int chars_) {
			throw MermaidResourceLimitException("MaxOutputLength", chars_, maxLength, 0, 0);
		}, detail == 1);
		this.seed = HandDrawn.seedOf(config.handDrawnSeed);
		this._random = Mulberry32(randomSeed);
		this.mathRandom = this._random.next;
		this.mainBackground = this.theme("mainBkg");
		this.nodeBorder = this.theme("nodeBorder");
	}

	static HandDrawn? for_(MermaidConfig config, DiagramRenderContext context) {
		return (config.look == "handDrawn") ? (HandDrawn(config, context.mathRandomSeed, context.checkpoint, context.limits, context.look.handDrawnDetail)) : null;
	}

	String? theme(String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		int t22083_s = 0;
		return ((((variables = this._config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) ? (((t22083_s = value[0]!.kind) == 3) ? value[0]!.string : ((t22083_s == 2) ? JsNumber.toString_(value[0]!.number) : null)) : null;
	}

	void queue(int texts, void Function() draw) {
		if (draw == null) {
			throw ArgumentError("ArgumentNullException: draw");
		}
		List<(int, int, void Function())>? queue = null;
		if ((queue = this._queue) != null) {
			queue!.add((texts, queue!.length, draw));
		} else {
			draw();
		}
	}

	void beginQueue() {
		this._queue = this._queue ?? (<(int, int, void Function())>[]);
	}

	void drawQueued() {
		List<(int, int, void Function())>? queue = null;
		if ((queue = this._queue) == null) {
			return;
		}
		this._queue = null;
		List<(int, int, int)> order = <(int, int, int)>[];
		for (int i = 0; i < queue!.length; i++) {
			order.add((queue![i].$1, queue![i].$2, i));
		}
		order.sort(((int, int, int) a, (int, int, int) b) => (a.$1 != b.$1) ? a.$1.compareTo(b.$1) : ((a.$2 != b.$2) ? a.$2.compareTo(b.$2) : a.$3.compareTo(b.$3)));
		List<(int, int, int)> t22086_l = order;
		int t22087_n = t22086_l.length;
		for (int t22088_i = 0; t22088_i < t22087_n; t22088_i++) {
			(int, int, int) t22089_e = t22086_l[t22088_i];
			int index = t22089_e.$3;
			{
				queue![index].$3();
			}
		}
	}

	void skip(int count) {
		for (int i = 0; i < count; i++) {
			this._random.next();
		}
	}

	RoughOptions defaults() {
		RoughOptions t22090_new = RoughOptions();
		t22090_new.seed = this.seed;
		t22090_new.unseeded = this.mathRandom;
		t22090_new.check = this._check;
		t22090_new.budget = this._budget;
		t22090_new.disableMultiStroke = this._budget.light;
		t22090_new.disableMultiStrokeFill = this._budget.light;
		return t22090_new;
	}

	RoughOptions nodeOverrides(List<String> compiledStyles, List<String> styles) {
		Map<String, String?> map = HandDrawn.stylesMap(compiledStyles, styles);
		List<String?> width = List<String?>.filled(1, null);
		String? t22091_p = null;
		double t22094_c;
		if ((dictionaryTryGetValue<String, String?>(map, "stroke-width", width, null)) && (((t22091_p = width[0]) != null) && (t22091_p!.length > 0))) {
			Uint16List t22093_a = chars(StringReplace.replaceStringStringString(width[0]!, "px", ""));
			t22094_c = JsDate.toNumber(t22093_a, 0, t22093_a.length);
		} else {
			t22094_c = 1.3;
		}
		double strokeWidth = t22094_c;
		RoughOptions t22095_new = RoughOptions();
		t22095_new.roughness = 0.7;
		t22095_new.fill = HandDrawn.truthy(map["fill"]) ?? this.mainBackground;
		t22095_new.fillStyle = "hachure";
		t22095_new.fillWeight = 1.5;
		t22095_new.hachureGap = 1.5;
		t22095_new.stroke = HandDrawn.truthy(map["stroke"]) ?? (this.nodeBorder ?? "undefined");
		t22095_new.seed = this.seed;
		t22095_new.unseeded = this.mathRandom;
		t22095_new.check = this._check;
		t22095_new.budget = this._budget;
		t22095_new.strokeWidth = strokeWidth;
		t22095_new.fillLineDash = <double>[0.0, 0.0];
		t22095_new.strokeLineDash = HandDrawn.strokeDashArray(map["stroke-dasharray"]);
		t22095_new.disableMultiStroke = this._budget.light;
		t22095_new.disableMultiStrokeFill = this._budget.light;
		return t22095_new;
	}

	RoughOptions options(ShapeRough? rough, List<String> compiledStyles, List<String> styles) {
		RoughOptions o = ((rough != null) && (rough!.nodeOverrides == false)) ? this.defaults() : this.nodeOverrides(compiledStyles, styles);
		if (rough == null) {
			return o;
		}
		String? fillVariable = null;
		String? fill = ((fillVariable = rough!.fillVariable) != null) ? (this.theme(fillVariable!) ?? "\u0000undefined") : rough!.fill;
		List<String>? strokeVariables = null;
		String? stroke = ((strokeVariables = rough!.strokeVariables) != null) ? (this.firstThemed(strokeVariables!) ?? "undefined") : rough!.stroke;
		RoughOptions t22099_new = o.copy();
		t22099_new.roughness = rough!.roughness ?? o.roughness;
		t22099_new.fill = (fill == null) ? o.fill : ((fill! == "\u0000undefined") ? null : fill!);
		t22099_new.fillStyle = rough!.fillStyle ?? o.fillStyle;
		t22099_new.fillWeight = rough!.fillWeight ?? o.fillWeight;
		t22099_new.hachureGap = rough!.hachureGap ?? o.hachureGap;
		t22099_new.hachureAngle = rough!.hachureAngle ?? o.hachureAngle;
		t22099_new.stroke = stroke ?? o.stroke;
		t22099_new.strokeWidth = rough!.strokeWidth ?? o.strokeWidth;
		t22099_new.strokeLineDash = rough!.strokeLineDash ?? o.strokeLineDash;
		return t22099_new;
	}

	String? firstThemed(List<String> variables) {
		List<String> t22100_l = variables;
		int t22101_n = t22100_l.length;
		for (int t22102_i = 0; t22102_i < t22101_n; t22102_i++) {
			String variable = t22100_l[t22102_i];
			{
				String? value = null;
				if (((value = this.theme(variable)) != null) && (value!.length > 0)) {
					return value!;
				}
			}
		}
		return null;
	}

	static RoughDrawable draw(ShapeElement element, RoughOptions o) {
		int t22105_s;
		return ((t22105_s = element.kind) == 0) ? RoughGenerator.rectangle(element.x, element.y, element.width, element.height, o) : ((t22105_s == 1) ? RoughGenerator.polygon(HandDrawn.roughPoints(element.points!).cast<RoughPoint>(), o) : ((t22105_s == 2) ? RoughGenerator.path(element.pathData, o) : ((t22105_s == 3) ? RoughGenerator.circle(element.x, element.y, element.rx * 2.0, o) : ((t22105_s == 4) ? RoughGenerator.ellipse(element.x, element.y, element.rx * 2.0, element.ry * 2.0, o) : ((t22105_s == 5) ? RoughGenerator.line(element.x, element.y, element.width, element.height, o) : (throw StateError("roughjs draws no ${EnumText.name(element.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7]), <String?>["Rect", "Polygon", "Path", "Circle", "Ellipse", "Line", "Text", "Group"])}.")))))));
	}

	static List<RoughPoint?> roughPoints(List<ShapePoint> points) {
		List<RoughPoint?> rough = List<RoughPoint?>.filled(points.length, null);
		for (int i = 0; i < points.length; i++) {
			rough[i] = RoughPoint.ofDoubleDouble(points[i].x, points[i].y);
		}
		return rough;
	}

	ShapeGeometry apply(ShapeGeometry geometry, List<String> compiledStyles, List<String> styles) {
		List<ShapeElement> rough = <ShapeElement>[];
		HandDrawn.collect(geometry.elements, rough);
		if (rough.length == 0) {
			return geometry;
		}
		List<RoughDrawable?> drawn = List<RoughDrawable?>.filled(rough.length, null);
		List<(int, int)> order = <(int, int)>[];
		for (int i = 0; i < rough.length; i++) {
			order.add((rough[i].roughOrder, i));
		}
		order.sort(((int, int) a, (int, int) b) => (a.$1 != b.$1) ? a.$1.compareTo(b.$1) : a.$2.compareTo(b.$2));
		List<(int, int)> t22106_l = order;
		int t22107_n = t22106_l.length;
		for (int t22108_i = 0; t22108_i < t22107_n; t22108_i++) {
			(int, int) t22109_e = t22106_l[t22108_i];
			int index = t22109_e.$2;
			{
				ShapeElement element = rough[index];
				RoughDrawable drawable = HandDrawn.draw(element, this.options(element.roughCall, compiledStyles, styles));
				for (int i = 0; i < rough.length; i++) {
					if (identical(rough[i], element)) {
						drawn[i] = drawable;
					}
				}
			}
		}
		Int32List next = Int32List(1);
		next[0] = 0;
		List<ShapeElement?> elements = HandDrawn.replace(geometry.elements, drawn, next);
		ShapeBounds bounds = ShapeDrawings.boundsOf(elements.cast<ShapeElement>(), geometry.label, geometry.labelTranslate);
		ShapeGeometry t22110_new = ShapeGeometry();
		t22110_new.width = bounds.width;
		t22110_new.height = bounds.height;
		t22110_new.bounds = bounds;
		t22110_new.elements = elements.cast<ShapeElement>();
		t22110_new.label = geometry.label;
		t22110_new.labelTranslate = geometry.labelTranslate;
		t22110_new.intersect = geometry.intersect;
		t22110_new.picture = geometry.picture;
		return t22110_new;
	}

	static bool isRough(ShapeElement element) {
		return (element.rough && (element.drawable == null)) && (element.kind != 7);
	}

	static void collect(List<ShapeElement> elements, List<ShapeElement> rough) {
		List<ShapeElement> t22111_l = elements;
		int t22112_n = t22111_l.length;
		for (int t22113_i = 0; t22113_i < t22112_n; t22113_i++) {
			ShapeElement element = t22111_l[t22113_i];
			{
				if (HandDrawn.isRough(element)) {
					rough.add(element);
				}
				List<ShapeElement>? children = null;
				if ((children = element.children) != null) {
					HandDrawn.collect(children!, rough);
				}
			}
		}
	}

	static List<ShapeElement?> replace(List<ShapeElement> elements, List<RoughDrawable?> drawn, Int32List next) {
		List<ShapeElement?> result = List<ShapeElement?>.filled(elements.length, null);
		for (int i = 0; i < elements.length; i++) {
			ShapeElement element = elements[i];
			if (HandDrawn.isRough(element)) {
				ShapeElement t22115_new = element.copy();
				t22115_new.drawable = drawn[next[0]++]!;
				element = t22115_new;
			}
			List<ShapeElement>? children = null;
			if ((children = element.children) != null) {
				ShapeElement t22117_new = element.copy();
				t22117_new.children = HandDrawn.replace(children!, drawn, next).cast<ShapeElement>();
				element = t22117_new;
			}
			result[i] = element;
		}
		return result;
	}

	static Map<String, String?> stylesMap(List<String> compiledStyles, List<String> styles) {
		Map<String, String?> map = <String, String?>{};
		for (int i = 0; i < (compiledStyles.length + styles.length); i++) {
			String style = (i < compiledStyles.length) ? compiledStyles[i] : styles[i - compiledStyles.length];
			List<String?> parts = style.split(String.fromCharCode(58));
			map[StringTrim.trimString(parts[0]!)] = (parts.length > 1) ? StringTrim.trimString(parts[1]!) : null;
		}
		return map;
	}

	static Float64List strokeDashArray(String? style) {
		if ((style ?? "").isEmpty) {
			return Float64List.fromList([0.0, 0.0]);
		}
		List<String?> parts = StringSplit.splitStringCharArrayBoolBool(StringTrim.trimString(style!), null, true, false);
		double number(int i) {
			double t22118_p = 0.0;
			return (((i < parts.length) && ((identical(t22118_p = JsDate.toNumber(chars(parts[i]!), 0, parts[i]!.length), t22118_p)) || true)) && (!t22118_p.isNaN)) ? t22118_p : 0.0;
		}
		return (parts.length <= 1) ? (Float64List.fromList([number(0), number(0)])) : (Float64List.fromList([number(0), number(1)]));
	}

	static String? truthy(String? value) {
		return ((value ?? "").isEmpty) ? null : value!;
	}

	static int seedOf(double? seed) {
		return ((seed != null) && seed!.isFinite) ? ((((seed!.remainder(4294967296.0)).truncateToDouble().toInt()).toUnsigned(32)).toSigned(32)) : 0;
	}
}
