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
		int t21137_s = 0;
		return ((((variables = this._config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) ? (((t21137_s = value[0]!.kind) == 3) ? value[0]!.string : ((t21137_s == 2) ? JsNumber.toString_(value[0]!.number) : null)) : null;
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
		List<(int, int, int)> t21140_l = order;
		int t21141_n = t21140_l.length;
		for (int t21142_i = 0; t21142_i < t21141_n; t21142_i++) {
			(int, int, int) t21143_e = t21140_l[t21142_i];
			int index = t21143_e.$3;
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
		RoughOptions t21144_new = RoughOptions();
		t21144_new.seed = this.seed;
		t21144_new.unseeded = this.mathRandom;
		t21144_new.check = this._check;
		t21144_new.budget = this._budget;
		t21144_new.disableMultiStroke = this._budget.light;
		t21144_new.disableMultiStrokeFill = this._budget.light;
		return t21144_new;
	}

	RoughOptions nodeOverrides(List<String> compiledStyles, List<String> styles) {
		Map<String, String?> map = HandDrawn.stylesMap(compiledStyles, styles);
		List<String?> width = List<String?>.filled(1, null);
		String? t21145_p = null;
		double t21148_c;
		if ((dictionaryTryGetValue<String, String?>(map, "stroke-width", width, null)) && (((t21145_p = width[0]) != null) && (t21145_p!.length > 0))) {
			Uint16List t21147_a = chars(StringReplace.replaceStringStringString(width[0]!, "px", ""));
			t21148_c = JsDate.toNumber(t21147_a, 0, t21147_a.length);
		} else {
			t21148_c = 1.3;
		}
		double strokeWidth = t21148_c;
		RoughOptions t21149_new = RoughOptions();
		t21149_new.roughness = 0.7;
		t21149_new.fill = HandDrawn.truthy(map["fill"]) ?? this.mainBackground;
		t21149_new.fillStyle = "hachure";
		t21149_new.fillWeight = 1.5;
		t21149_new.hachureGap = 1.5;
		t21149_new.stroke = HandDrawn.truthy(map["stroke"]) ?? (this.nodeBorder ?? "undefined");
		t21149_new.seed = this.seed;
		t21149_new.unseeded = this.mathRandom;
		t21149_new.check = this._check;
		t21149_new.budget = this._budget;
		t21149_new.strokeWidth = strokeWidth;
		t21149_new.fillLineDash = <double>[0.0, 0.0];
		t21149_new.strokeLineDash = HandDrawn.strokeDashArray(map["stroke-dasharray"]);
		t21149_new.disableMultiStroke = this._budget.light;
		t21149_new.disableMultiStrokeFill = this._budget.light;
		return t21149_new;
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
		RoughOptions t21153_new = o.copy();
		t21153_new.roughness = rough!.roughness ?? o.roughness;
		t21153_new.fill = (fill == null) ? o.fill : ((fill! == "\u0000undefined") ? null : fill!);
		t21153_new.fillStyle = rough!.fillStyle ?? o.fillStyle;
		t21153_new.fillWeight = rough!.fillWeight ?? o.fillWeight;
		t21153_new.hachureGap = rough!.hachureGap ?? o.hachureGap;
		t21153_new.hachureAngle = rough!.hachureAngle ?? o.hachureAngle;
		t21153_new.stroke = stroke ?? o.stroke;
		t21153_new.strokeWidth = rough!.strokeWidth ?? o.strokeWidth;
		t21153_new.strokeLineDash = rough!.strokeLineDash ?? o.strokeLineDash;
		return t21153_new;
	}

	String? firstThemed(List<String> variables) {
		List<String> t21154_l = variables;
		int t21155_n = t21154_l.length;
		for (int t21156_i = 0; t21156_i < t21155_n; t21156_i++) {
			String variable = t21154_l[t21156_i];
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
		int t21159_s;
		return ((t21159_s = element.kind) == 0) ? RoughGenerator.rectangle(element.x, element.y, element.width, element.height, o) : ((t21159_s == 1) ? RoughGenerator.polygon(HandDrawn.roughPoints(element.points!).cast<RoughPoint>(), o) : ((t21159_s == 2) ? RoughGenerator.path(element.pathData, o) : ((t21159_s == 3) ? RoughGenerator.circle(element.x, element.y, element.rx * 2.0, o) : ((t21159_s == 4) ? RoughGenerator.ellipse(element.x, element.y, element.rx * 2.0, element.ry * 2.0, o) : ((t21159_s == 5) ? RoughGenerator.line(element.x, element.y, element.width, element.height, o) : (throw StateError("roughjs draws no ${EnumText.name(element.kind, Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7]), <String?>["Rect", "Polygon", "Path", "Circle", "Ellipse", "Line", "Text", "Group"])}.")))))));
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
		List<(int, int)> t21160_l = order;
		int t21161_n = t21160_l.length;
		for (int t21162_i = 0; t21162_i < t21161_n; t21162_i++) {
			(int, int) t21163_e = t21160_l[t21162_i];
			int index = t21163_e.$2;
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
		ShapeGeometry t21164_new = ShapeGeometry();
		t21164_new.width = bounds.width;
		t21164_new.height = bounds.height;
		t21164_new.bounds = bounds;
		t21164_new.elements = elements.cast<ShapeElement>();
		t21164_new.label = geometry.label;
		t21164_new.labelTranslate = geometry.labelTranslate;
		t21164_new.intersect = geometry.intersect;
		t21164_new.picture = geometry.picture;
		return t21164_new;
	}

	static bool isRough(ShapeElement element) {
		return (element.rough && (element.drawable == null)) && (element.kind != 7);
	}

	static void collect(List<ShapeElement> elements, List<ShapeElement> rough) {
		List<ShapeElement> t21165_l = elements;
		int t21166_n = t21165_l.length;
		for (int t21167_i = 0; t21167_i < t21166_n; t21167_i++) {
			ShapeElement element = t21165_l[t21167_i];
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
				ShapeElement t21169_new = element.copy();
				t21169_new.drawable = drawn[next[0]++]!;
				element = t21169_new;
			}
			List<ShapeElement>? children = null;
			if ((children = element.children) != null) {
				ShapeElement t21171_new = element.copy();
				t21171_new.children = HandDrawn.replace(children!, drawn, next).cast<ShapeElement>();
				element = t21171_new;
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
			double t21172_p = 0.0;
			return (((i < parts.length) && ((identical(t21172_p = JsDate.toNumber(chars(parts[i]!), 0, parts[i]!.length), t21172_p)) || true)) && (!t21172_p.isNaN)) ? t21172_p : 0.0;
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
