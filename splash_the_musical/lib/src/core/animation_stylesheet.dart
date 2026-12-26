// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationStylesheet {
	static const String MetadataClass = "stm-animation";
	static const String AnimatedClass = "stm-anim";
	static const String DotClass = "stm-anim-dot";
	static const String HighlightClass = "stm-anim-trail";
	static final TimeSpan Shown = TimeSpan.fromMillisecondsLong(1);
	final Map<String, (String, String?)> _classes = <String, (String, String?)>{};
	final Map<String, List<AnimationTravelMark>> _travels = <String, List<AnimationTravelMark>>{};
	final List<CssRule> _rules = <CssRule>[];
	final List<CssSelector> _paused = <CssSelector>[CssSelector.parse(".stm-anim")];
	late final String _svgId;
	double _duration = 0.0;
	late final List<AnimationStep> _steps;
	AnimationEnding? _ending = null;
	int _keyframes = 0;
	late final String metadata;
	String? viewClass = null;

	AnimationStylesheet(String svgId, double duration, String metadata, List<AnimationStep> steps, AnimationEnding? ending) {
		this._svgId = svgId;
		this._duration = duration;
		this.metadata = metadata;
		this._steps = steps;
		this._ending = ending;
	}

	List<CssRule> get rules {
		return this._rules;
	}

	String description(String? accessibilityDescription) {
		void lineFn(StringBuffer text, String line) {
			if (text.length > 0) {
				(text..writeCharCode(10));
			}
			(text..write(line ?? ""));
		}
		StringBuffer text = StringBuffer(accessibilityDescription ?? "");
		bool named = this._ending == null;
		for (int i = 0; i < this._steps.length; i++) {
			if ((!named) && TimeSpan.greaterThanOrEqual(this._steps[i].begin, this._ending!.begin)) {
				lineFn(text, "Ending: ${this._ending!.name}");
				named = true;
			}
			if (CharIsWhiteSpace.isNullOrWhiteSpace(this._steps[i].label)) {
				continue;
			}
			lineFn(text, "${(i + 1).toString()}. ${this._steps[i].label}");
		}
		if (!named) {
			lineFn(text, "Ending: ${this._ending!.name}");
		}
		return text.toString();
	}

	String? classOf(String elementId, int part_) {
		List<(String, String?)?> classes = List<(String, String?)?>.filled(1, null);
		return (dictionaryTryGetValue<String, (String, String?)>(this._classes, elementId, classes, null)) ? ((part_ == 0) ? classes[0]!.$1 : classes[0]!.$2) : null;
	}

	List<AnimationTravelMark> travels(String elementId) {
		List<List<AnimationTravelMark>?> marks = List<List<AnimationTravelMark>?>.filled(1, null);
		return (dictionaryTryGetValue<String, List<AnimationTravelMark>>(this._travels, elementId, marks, null)) ? marks[0]! : (<AnimationTravelMark>[]);
	}

	static bool startGroup(SvgWriter svg, String? classes) {
		if (classes == null) {
			return false;
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, classes!);
		return true;
	}

	static void endGroup(SvgWriter svg, bool started) {
		if (started) {
			svg.endElement();
		}
	}

	static void writeExtent(SvgWriter svg, ShapeBounds box) {
		double Room = 4.0;
		svg.startElementSvgName(SvgName.Rect);
		svg.writeAttributeSvgNameDouble(SvgName.X, box.minX - 4.0);
		svg.writeAttributeSvgNameDouble(SvgName.Y, box.minY - 4.0);
		svg.writeAttributeSvgNameDouble(SvgName.Width, box.width + 8.0);
		svg.writeAttributeSvgNameDouble(SvgName.Height, box.height + 8.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		svg.writeAttributeSvgNameString(SvgName.Stroke, "none");
		svg.endElement();
	}

	void writeTravels(SvgWriter svg, String elementId) {
		List<AnimationTravelMark> t5181_l = this.travels(elementId);
		int t5182_n = t5181_l.length;
		for (int t5183_i = 0; t5183_i < t5182_n; t5183_i++) {
			AnimationTravelMark mark = t5181_l[t5183_i];
			{
				String? stroke = null;
				String? paint = (((stroke = mark.stroke) != null) && SvgValues.isAllowedPaint(chars(stroke!), 0, stroke!.length)) ? stroke! : null;
				String? highlight = null;
				if ((highlight = mark.highlightClass) != null) {
					svg.startElementSvgName(SvgName.Path);
					svg.writeAttributeSvgNameString(SvgName.Class, highlight!);
					svg.writeAttributeStringString("aria-hidden", "true");
					svg.writeAttributeSvgNameString(SvgName.D, mark.path);
					svg.writeAttributeStringDouble("pathLength", 1.0);
					svg.writeAttributeSvgNameString(SvgName.Fill, "none");
					if (paint != null) {
						svg.writeAttributeSvgNameString(SvgName.Stroke, paint!);
					}
					svg.writeAttributeStringDouble("stroke-width", mark.width);
					svg.writeAttributeStringDouble("stroke-opacity", mark.opacity);
					svg.writeAttributeStringString("stroke-linecap", "round");
					svg.writeAttributeStringDouble("stroke-dasharray", 1.0);
					svg.writeAttributeStringString("pointer-events", "none");
					svg.endElement();
				}
				String? dot = null;
				if ((dot = mark.dotClass) != null) {
					svg.startElementString("circle");
					svg.writeAttributeSvgNameString(SvgName.Class, dot!);
					svg.writeAttributeStringString("aria-hidden", "true");
					svg.writeAttributeStringDouble("r", mark.radius);
					String? fill = null;
					if (((fill = mark.dotFill) != null) && SvgValues.isAllowedPaint(chars(fill!), 0, fill!.length)) {
						svg.writeAttributeSvgNameString(SvgName.Fill, fill!);
					}
					svg.writeAttributeSvgNameString(SvgName.Stroke, "none");
					svg.writeAttributeStringString("pointer-events", "none");
					svg.endElement();
				}
			}
		}
	}

	static AnimationStylesheet? build(DiagramAnimation animation, AnimationScope scope, AnimationTarget Function(AnimationElement) targets, String svgId, bool autoplay, AnimationStates? states, AnimationMessages? messages, List<ViewKey>? view) {
		if (animation == null) {
			throw ArgumentError("ArgumentNullException: animation");
		}
		if (scope == null) {
			throw ArgumentError("ArgumentNullException: scope");
		}
		if (targets == null) {
			throw ArgumentError("ArgumentNullException: targets");
		}
		double duration = AnimationStylesheet.seconds(animation.duration);
		if ((animation.steps.length == 0) || (!(duration > 0.0))) {
			return null;
		}
		AnimationEnding? ending = (animation.endings.length > 0) ? animation.endings[animation.playing] : null;
		AnimationStylesheet sheet = AnimationStylesheet(svgId, duration, AnimationStylesheet.metadataJson(animation, scope, autoplay, states, messages), animation.steps, ending);
		sheet.addView(view ?? (<ViewKey>[]), autoplay);
		sheet.addElements(animation, scope, targets, autoplay, states, messages);
		return sheet;
	}

	void addView(List<ViewKey> view, bool autoplay) {
		if (view.length == 0) {
			return;
		}
		List<AnimationStylesheetKey> keys = <AnimationStylesheetKey>[];
		for (int i = 0; i < view.length; i++) {
			ViewKey key = view[i];
			keys.add(AnimationStylesheetKey.ofTimeSpanCssDeclarationArrayString(key.at, <CssDeclaration?>[CssDeclaration.animated("translate", "${AnimationStylesheet.number(key.x)}px ${AnimationStylesheet.number(key.y)}px", false), CssDeclaration.animated("scale", AnimationStylesheet.number(key.scale), false)], (i == 0) ? "step-end" : AnimationStylesheet.ease(key.ease)));
		}
		String name = this.keyframes(keys)!;
		this.addRule(<CssSelector?>[CssSelector.parse(".stm-anim-view")], <String>[name], this.timing(autoplay), <CssDeclaration?>[CssDeclaration.animated("transform-box", "view-box", false), CssDeclaration.animated("transform-origin", "0 0", false)]);
		this.viewClass = "stm-anim stm-anim-view";
	}

	void addElements(DiagramAnimation animation, AnimationScope scope, AnimationTarget Function(AnimationElement) targets, bool autoplay, AnimationStates? states, AnimationMessages? messages) {
		List<CssDeclaration?> timing = this.timing(autoplay);
		int index = 0;
		List<AnimationElement> elements = <AnimationElement>[];
		List<ScopeElement> t5188_l = scope.elements;
		int t5189_n = t5188_l.length;
		for (int t5190_i = 0; t5190_i < t5189_n; t5190_i++) {
			ScopeElement element = t5188_l[t5190_i];
			{
				elements.add(element.element);
			}
		}
		List<ScopeFollower> t5191_l = scope.followers;
		int t5192_n = t5191_l.length;
		for (int t5193_i = 0; t5193_i < t5192_n; t5193_i++) {
			ScopeFollower follower = t5191_l[t5193_i];
			{
				elements.add(follower.element);
			}
		}
		List<ScopeElement> t5194_l = scope.layers;
		int t5195_n = t5194_l.length;
		for (int t5196_i = 0; t5196_i < t5195_n; t5196_i++) {
			ScopeElement layer = t5194_l[t5196_i];
			{
				elements.add(layer.element);
			}
		}
		List<ScopeElement> t5197_l = (scope.drill == null) ? (<ScopeElement>[]) : scope.drill!.elements(animation);
		int t5198_n = t5197_l.length;
		for (int t5199_i = 0; t5199_i < t5198_n; t5199_i++) {
			ScopeElement level = t5197_l[t5199_i];
			{
				elements.add(level.element);
			}
		}
		List<StateOverlay> t5200_l = (states == null) ? (<StateOverlay>[]) : states!.overlays;
		int t5201_n = t5200_l.length;
		for (int t5202_i = 0; t5202_i < t5201_n; t5202_i++) {
			StateOverlay overlay = t5200_l[t5202_i];
			{
				elements.add(AnimationElement.ofStringAnimationElementKind(overlay.id, 5));
			}
		}
		List<MessageOverlay> t5203_l = (messages == null) ? (<MessageOverlay>[]) : messages!.overlays;
		int t5204_n = t5203_l.length;
		for (int t5205_i = 0; t5205_i < t5204_n; t5205_i++) {
			MessageOverlay overlay = t5203_l[t5205_i];
			{
				elements.add(AnimationElement.ofStringAnimationElementKind(overlay.id, 5));
			}
		}
		List<AnimationElement> t5206_l = elements;
		int t5207_n = t5206_l.length;
		for (int t5208_i = 0; t5208_i < t5207_n; t5208_i++) {
			AnimationElement element = t5206_l[t5208_i];
			{
				List<AnimationTrack> tracks = <AnimationTrack>[];
				List<AnimationTrack> t5209_l = animation.tracks;
				int t5210_n = t5209_l.length;
				for (int t5211_i = 0; t5211_i < t5210_n; t5211_i++) {
					AnimationTrack track = t5209_l[t5211_i];
					{
						if (AnimationStylesheet.holds(track.elements, element)) {
							tracks.add(track);
						}
					}
				}
				if (tracks.length == 0) {
					continue;
				}
				String cls = "stm-anim-${(index++).toString()}";
				AnimationTarget target = targets(element);
				List<String> body = <String>[];
				List<String> fade = <String>[];
				List<String> paint = <String>[];
				Int32List t5212_a = Int32List.fromList([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24]);
				int t5213_o = 0;
				int t5214_n = t5212_a.length;
				for (int t5215_i = 0; t5215_i < t5214_n; t5215_i++) {
					int property = t5212_a[t5213_o + t5215_i];
					{
						List<AnimationTrack> keyed = <AnimationTrack>[];
						List<AnimationTrack> t5216_l = tracks;
						int t5217_n = t5216_l.length;
						for (int t5218_i = 0; t5218_i < t5217_n; t5218_i++) {
							AnimationTrack track = t5216_l[t5218_i];
							{
								if ((track.property == property) && (property != 7)) {
									keyed.add(track);
								}
							}
						}
						String? name = null;
						if ((keyed.length == 0) || ((name = this.keyframes(AnimationStylesheet.keys(keyed, property, target))) == null)) {
							continue;
						}
						if (property == 0) {
							body.add(name!);
							if (element.kind == 3) {
								fade.add(name!);
							}
						} else if ((property == 1) || (property == 2)) {
							body.add(name!);
						} else {
							paint.add(name!);
						}
					}
				}
				int travels = 0;
				List<AnimationTrack> t5220_l = tracks;
				int t5221_n = t5220_l.length;
				for (int t5222_i = 0; t5222_i < t5221_n; t5222_i++) {
					AnimationTrack track = t5220_l[t5222_i];
					{
						if (track.property == 7) {
							this.addTravel(element.id, cls, travels++, track.travel!, AnimationStylesheet.holds(track.reversed, element), target, timing);
						}
					}
				}
				bool transforms = tracks.any((AnimationTrack t) {
					int t5223_p;
					return ((t5223_p = t.property) == 1) || (t5223_p == 2);
				});
				this.addRule(<CssSelector?>[CssSelector.parse(".${cls}")], body, timing, transforms ? (<CssDeclaration?>[CssDeclaration.animated("transform-box", "fill-box", false), CssDeclaration.animated("transform-origin", "50% 50%", false)]) : (<CssDeclaration?>[]));
				this.addRule(<CssSelector?>[CssSelector.parse(".${cls}-fade")], fade, timing, <CssDeclaration?>[]);
				if (paint.length > 0) {
					List<CssSelector?> selectors = AnimationStylesheet.paintSelectors(cls, element.kind);
					this.addRule(selectors, paint, timing, <CssDeclaration?>[]);
					listAddRange(this._paused, selectors.cast<CssSelector>());
				}
				this._classes[element.id] = ("stm-anim ${cls}", (fade.length > 0) ? "stm-anim ${cls}-fade" : null);
			}
		}
		if ((this._classes.length > 0) || (this.viewClass != null)) {
			this._rules.add(CssReducedMotionRule(this.paused(this.delay()).cast<CssStyleRule>()));
			this._rules.add(CssPrintRule(this.paused("-${AnimationStylesheet.number(AnimationStylesheet.seconds(animation.steps[animation.steps.length - 1].end))}s").cast<CssStyleRule>()));
		}
	}

	List<CssStyleRule?> paused(String delay) {
		return <CssStyleRule?>[CssStyleRule.ofIReadOnlyListCssDeclarationSpan(<CssSelector>[...this._paused], <CssDeclaration?>[CssDeclaration.animated("animation-delay", delay, true), CssDeclaration.animated("animation-play-state", "paused", true)], 0, 2), CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(".stm-anim-dot"), <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("display", "none", false)], 0, 1)];
	}

	static List<CssSelector?> paintSelectors(String cls, int kind) {
		List<String?> selectors = (kind == 0) ? (<String?>[">g:not(.stm-shadow):not(.stm-glow)>:not(.label)", ">g:not(.stm-shadow):not(.stm-glow)>:not(.label) *"]) : ((kind == 1) ? (<String?>[">g>rect"]) : ((kind == 3) ? (<String?>[">g>:not(text):not(.stm-shadow)", ">g>:not(text):not(.stm-shadow) *"]) : ((kind == 2) ? (<String?>[">[data-edge]"]) : ((kind == 5) ? (<String?>[">g>path"]) : ((kind == 6) ? (<String?>[">g>rect.note"]) : ((kind == 7) ? (<String?>[">g>rect", ">rect"]) : (<String?>[">[data-et=\"message\"]", ">g>.message-line", ">g>.return-line"])))))));
		List<CssSelector?> parsed = List<CssSelector?>.filled(selectors.length, null);
		for (int i = 0; i < selectors.length; i++) {
			parsed[i] = CssSelector.parse(".${cls}${selectors[i]!}");
		}
		return parsed;
	}

	static bool holds(List<AnimationElement> elements, AnimationElement element) {
		for (int i = 0; i < elements.length; i++) {
			if (elements[i] == element) {
				return true;
			}
		}
		return false;
	}

	void addTravel(String elementId, String cls, int index, AnimationTravel travel, bool reverse, AnimationTarget target, List<CssDeclaration?> timing) {
		String? path = null;
		CssDeclaration? offsetPath = null;
		if ((!(((path = target.path) != null) && (path!.length > 0))) || ((offsetPath = CssDeclaration.animated("offset-path", "path(\"${path!}\")", false)) == null)) {
			return;
		}
		String number = index.toString();
		TimeSpan end = TimeSpan.addition(travel.begin, travel.duration);
		String ease = AnimationStylesheet.ease(travel.ease);
		String? dotClass = null;
		if (travel.dot != null) {
			String? position = this.keyframes(<AnimationStylesheetKey>[AnimationStylesheetKey.ofTimeSpanCssDeclarationArrayString(travel.begin, <CssDeclaration?>[CssDeclaration.animated("offset-distance", reverse ? "100%" : "0%", false)], "linear"), AnimationStylesheetKey.ofTimeSpanCssDeclarationArrayString(end, <CssDeclaration?>[CssDeclaration.animated("offset-distance", reverse ? "0%" : "100%", false)], ease)]);
			String? shown = this.keyframes(this.visibility(TimeSpan.addition(travel.begin, AnimationStylesheet.Shown), end));
			String name = "${cls}-dot-${number}";
			this.addRule(<CssSelector?>[CssSelector.parse(".${name}")], <String>[position!, shown!], timing, <CssDeclaration?>[offsetPath!]);
			dotClass = "stm-anim stm-anim-dot ${name}";
		}
		String? highlightClass = null;
		AnimationHighlight? highlight = null;
		if ((highlight = travel.highlight) != null) {
			String? reveal = this.keyframes(<AnimationStylesheetKey>[AnimationStylesheetKey.ofTimeSpanCssDeclarationArrayString(travel.begin, <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke-dashoffset", reverse ? "-1" : "1", false)], "linear"), AnimationStylesheetKey.ofTimeSpanCssDeclarationArrayString(end, <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke-dashoffset", "0", false)], ease)]);
			String? shown = this.keyframes(this.visibility(TimeSpan.addition(travel.begin, AnimationStylesheet.Shown), TimeSpan.addition(highlight!.until, AnimationStylesheet.Shown)));
			String name = "${cls}-trail-${number}";
			this.addRule(<CssSelector?>[CssSelector.parse(".${name}")], <String>[reveal!, shown!], timing, <CssDeclaration?>[]);
			highlightClass = "stm-anim stm-anim-trail ${name}";
		}
		if ((dotClass == null) && (highlightClass == null)) {
			return;
		}
		List<List<AnimationTravelMark>?> marks = List<List<AnimationTravelMark>?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, List<AnimationTravelMark>>(this._travels, elementId, marks, null))) {
			this._travels[elementId] = marks[0] = <AnimationTravelMark>[];
		}
		marks[0]!.add(AnimationTravelMark(path!, dotClass, (travel.dot == null) ? 0.0 : travel.dot!.radius, ((travel.dot == null) ? null : travel.dot!.fill) ?? target.stroke, highlightClass, (travel.highlight == null) ? 0.0 : travel.highlight!.width, (travel.highlight == null) ? 0.0 : travel.highlight!.opacity, target.stroke));
	}

	List<AnimationStylesheetKey> visibility(TimeSpan from, TimeSpan to) {
		List<AnimationStylesheetKey> keys = <AnimationStylesheetKey>[AnimationStylesheetKey.ofTimeSpanCssDeclarationArrayString(TimeSpan.zero, <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("visibility", "hidden", false)], "step-end"), AnimationStylesheetKey.ofTimeSpanCssDeclarationArrayString(from, <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("visibility", "visible", false)], "step-end")];
		if (AnimationStylesheet.seconds(to) <= this._duration) {
			keys.add(AnimationStylesheetKey.ofTimeSpanCssDeclarationArrayString(to, <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("visibility", "hidden", false)], "step-end"));
		}
		return keys;
	}

	void addRule(List<CssSelector?> selectors, List<String> names, List<CssDeclaration?> timing, List<CssDeclaration?> declarations) {
		if (names.length == 0) {
			return;
		}
		List<CssDeclaration?> all = <CssDeclaration?>[...declarations, CssDeclaration.animated("animation-name", StringJoin.joinCharIEnumerable(44, names), false)];
		listAddRange(all, timing);
		List<CssDeclaration?> t5228_a = List<CssDeclaration?>.of(<CssDeclaration?>[...all], growable: false);
		this._rules.add(CssStyleRule.ofIReadOnlyListCssDeclarationSpan(selectors.cast<CssSelector>(), t5228_a, 0, t5228_a.length));
	}

	List<CssDeclaration?> timing(bool autoplay) {
		return <CssDeclaration?>[CssDeclaration.animated("animation-duration", "${AnimationStylesheet.number(this._duration)}s", false), CssDeclaration.animated("animation-timing-function", "linear", false), CssDeclaration.animated("animation-delay", autoplay ? "0s" : this.delay(), false), CssDeclaration.animated("animation-iteration-count", "1", false), CssDeclaration.animated("animation-fill-mode", "both", false), CssDeclaration.animated("animation-play-state", autoplay ? "running" : "paused", false)];
	}

	String delay() {
		return "-${AnimationStylesheet.number(this._duration)}s";
	}

	static List<AnimationStylesheetKey> keys(List<AnimationTrack> tracks, int property, AnimationTarget target) {
		List<(AnimationTrack, int)> order = <(AnimationTrack, int)>[];
		for (int i = 0; i < tracks.length; i++) {
			order.add((tracks[i], i));
		}
		order.sort(((AnimationTrack, int) a, (AnimationTrack, int) b) => (!(a.$1.begin == b.$1.begin)) ? a.$1.begin.compareTo(b.$1.begin) : a.$2.compareTo(b.$2));
		List<AnimationStylesheetKey> keys = <AnimationStylesheetKey>[];
		List<(AnimationTrack, int)> t5229_l = order;
		int t5230_n = t5229_l.length;
		for (int t5231_i = 0; t5231_i < t5230_n; t5231_i++) {
			(AnimationTrack, int) t5232_e = t5229_l[t5231_i];
			AnimationTrack track = t5232_e.$1;
			{
				for (int i = 0; i < track!.keyframes.length; i++) {
					AnimationKeyframe keyframe = track!.keyframes[i];
					List<CssDeclaration?> declarations = AnimationStylesheet.declarations(property, keyframe.value, target);
					if (declarations.length == 0) {
						continue;
					}
					keys.add(AnimationStylesheetKey.ofTimeSpanCssDeclarationArrayString(keyframe.at, declarations, (i == 0) ? "step-end" : AnimationStylesheet.ease(keyframe.ease)));
				}
			}
		}
		return keys;
	}

	static List<CssDeclaration?> declarations(int property, AnimationValue value, AnimationTarget target) {
		AnimationNumber? number = null;
		AnimationPoint? point = null;
		AnimationNumber? number_2 = null;
		AnimationColor? color = null;
		AnimationColor? color_2 = null;
		AnimationNumber? number_3 = null;
		AnimationDash? dash = null;
		List<CssDeclaration?> declarations = ((property == 0) && ((number = value is AnimationNumber ? value as AnimationNumber : null) != null)) ? (<CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("opacity", AnimationStylesheet.number(number!.value), false)]) : (((property == 1) && ((point = value is AnimationPoint ? value as AnimationPoint : null) != null)) ? (<CssDeclaration?>[CssDeclaration.animated("translate", "${AnimationStylesheet.number(point!.x)}px ${AnimationStylesheet.number(point!.y)}px", false)]) : (((property == 2) && ((number_2 = value is AnimationNumber ? value as AnimationNumber : null) != null)) ? (<CssDeclaration?>[CssDeclaration.animated("scale", AnimationStylesheet.number(number_2!.value), false)]) : (((property == 3) && ((color = value is AnimationColor ? value as AnimationColor : null) != null)) ? (<CssDeclaration?>[AnimationStylesheet.paint("fill", color!, target.fill)]) : (((property == 4) && ((color_2 = value is AnimationColor ? value as AnimationColor : null) != null)) ? (<CssDeclaration?>[AnimationStylesheet.paint("stroke", color_2!, target.stroke)]) : (((property == 5) && ((number_3 = value is AnimationNumber ? value as AnimationNumber : null) != null)) ? (<CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke-width", "${AnimationStylesheet.number(number_3!.value)}px", false)]) : (((property == 6) && ((dash = value is AnimationDash ? value as AnimationDash : null) != null)) ? (<CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke-dasharray", AnimationStylesheet.dashArray(dash!.pattern), false), CssDeclaration.fromThemeStringStringBool("stroke-dashoffset", AnimationStylesheet.number(dash!.offset), false)]) : (<CssDeclaration?>[])))))));
		List<CssDeclaration> kept = <CssDeclaration>[];
		List<CssDeclaration?> t5233_a = declarations;
		int t5234_o = 0;
		int t5235_n = declarations.length;
		for (int t5236_i = 0; t5236_i < t5235_n; t5236_i++) {
			CssDeclaration? declaration = t5233_a[t5234_o + t5236_i];
			{
				if (declaration != null) {
					kept.add(declaration!);
				}
			}
		}
		return List<CssDeclaration?>.of(<CssDeclaration?>[...kept], growable: false);
	}

	static String dashArray(List<double> pattern) {
		List<String?> numbers = List<String?>.filled(pattern.length, null);
		for (int i = 0; i < numbers.length; i++) {
			numbers[i] = AnimationStylesheet.number(pattern[i]);
		}
		return StringJoin.joinCharStringArray(44, numbers);
	}

	static CssDeclaration? paint(String property, AnimationColor color, String? own) {
		return color.isInherit ? ((own == null) ? null : CssDeclaration.fromThemeStringStringBool(property, own!, false)) : CssDeclaration.fromThemeStringStringBool(property, color.value, false);
	}

	String? keyframes(List<AnimationStylesheetKey> keys) {
		if (keys.length == 0) {
			return null;
		}
		List<(String, List<CssDeclaration?>)> frames = <(String, List<CssDeclaration?>)>[];
		if (TimeSpan.greaterThan(keys[0].at, TimeSpan.zero)) {
			frames.add(("0%", List<CssDeclaration?>.of(<CssDeclaration?>[...keys[0].declarations, CssDeclaration.animated("animation-timing-function", "linear", false)], growable: false)));
		}
		for (int i = 0; i < keys.length; i++) {
			AnimationStylesheetKey key = keys[i];
			frames.add((this.percent(key.at), ((i + 1) < keys.length) ? (List<CssDeclaration?>.of(<CssDeclaration?>[...key.declarations, CssDeclaration.animated("animation-timing-function", keys[i + 1].timing, false)], growable: false)) : key.declarations));
		}
		if (AnimationStylesheet.seconds(keys[keys.length - 1].at) < this._duration) {
			frames.add(("100%", keys[keys.length - 1].declarations));
		}
		String name = "${this._svgId}-stm-anim-${(this._keyframes++).toString()}";
		this._rules.add(CssKeyframesRule(name, frames));
		return name;
	}

	String percent(TimeSpan at) {
		double millionths = MathRound.roundDoubleInt(MathClamp.clampDoubleDoubleDouble((AnimationStylesheet.seconds(at) / this._duration) * 100.0, 0.0, 100.0) * 1000000.0, 3);
		double percent = ((millionths <= 0.0) || (millionths >= 100000000.0)) ? (millionths / 1000000.0) : ((millionths.ceilToDouble() - 1.0) / 1000000.0);
		return "${DoubleFormat.places(percent, 6)}%";
	}

	static String ease(AnimationEase ease) {
		return (ease == AnimationEase.linear) ? "linear" : "cubic-bezier(${AnimationStylesheet.number(ease.x1)},${AnimationStylesheet.number(ease.y1)},${AnimationStylesheet.number(ease.x2)},${AnimationStylesheet.number(ease.y2)})";
	}

	static double seconds(TimeSpan time) {
		return (time.ticks.toDouble()) / 10000000.0;
	}

	static String number(double value) {
		double rounded = MathRound.roundIn(value, 4, 1);
		return (rounded == 0.0) ? "0" : DoubleFormat.places(rounded, 4);
	}

	static String metadataJson(DiagramAnimation animation, AnimationScope scope, bool autoplay, AnimationStates? states, AnimationMessages? messages) {
		StringBuffer json = StringBuffer();
		(((((((((((((((((((((json..write("{\"version\":1,\"duration\":" ?? "")))..write(JsNumber.toString_(AnimationStylesheet.seconds(animation.duration)) ?? "")))..write(",\"autoplay\":" ?? "")))..write((autoplay ? "true" : "false") ?? "")))..write(",\"loop\":" ?? "")))..write((animation.loop ? "true" : "false") ?? "")))..write(",\"hold\":" ?? "")))..write(JsNumber.toString_(AnimationStylesheet.seconds(animation.hold)) ?? "")))..write(",\"intro\":" ?? "")))..write(JsNumber.toString_(AnimationStylesheet.seconds(animation.intro)) ?? "")))..write(",\"steps\":[" ?? ""));
		Set<String> named = <String>{};
		for (int i = 0; i < animation.steps.length; i++) {
			AnimationStep step = animation.steps[i];
			(((((((((((json..write(((i == 0) ? "{" : ",{") ?? "")))..write("\"begin\":" ?? "")))..write(JsNumber.toString_(AnimationStylesheet.seconds(step.begin)) ?? "")))..write(",\"end\":" ?? "")))..write(JsNumber.toString_(AnimationStylesheet.seconds(step.end)) ?? "")))..write(",\"label\":" ?? ""));
			AnimationStylesheet.string(json, step.label);
			(json..write(",\"from\":" ?? ""));
			AnimationStylesheet.string(json, step.from);
			(json..write(",\"to\":" ?? ""));
			AnimationStylesheet.string(json, step.to);
			(json..writeCharCode(125));
			if (step.from != null) {
				named.add(step.from!);
			}
			if (step.to != null) {
				named.add(step.to!);
			}
		}
		List<AnimationTrack> t5237_l = animation.tracks;
		int t5238_n = t5237_l.length;
		for (int t5239_i = 0; t5239_i < t5238_n; t5239_i++) {
			AnimationTrack track = t5237_l[t5239_i];
			{
				List<AnimationElement> t5240_l = track.elements;
				int t5241_n = t5240_l.length;
				for (int t5242_i = 0; t5242_i < t5241_n; t5242_i++) {
					AnimationElement element = t5240_l[t5242_i];
					{
						named.add(element.id);
					}
				}
			}
		}
		(json..write("],\"names\":{" ?? ""));
		bool first = true;
		List<ScopeElement> t5243_l = scope.elements;
		int t5244_n = t5243_l.length;
		for (int t5245_i = 0; t5245_i < t5244_n; t5245_i++) {
			ScopeElement element = t5243_l[t5245_i];
			{
				if (!named.remove(element.element.id)) {
					continue;
				}
				(json..write((first ? "" : ",") ?? ""));
				first = false;
				AnimationStylesheet.string(json, element.element.id);
				(json..writeCharCode(58));
				AnimationStylesheet.string(json, AnimationStylesheet.label(element, scope));
			}
		}
		List<ScopeElement> t5246_l = scope.layers;
		int t5247_n = t5246_l.length;
		for (int t5248_i = 0; t5248_i < t5247_n; t5248_i++) {
			ScopeElement layer = t5246_l[t5248_i];
			{
				if (!named.remove(layer.element.id)) {
					continue;
				}
				(json..write((first ? "" : ",") ?? ""));
				first = false;
				AnimationStylesheet.string(json, layer.element.id);
				(json..writeCharCode(58));
				AnimationStylesheet.string(json, layer.label);
			}
		}
		List<ScopeElement> t5249_l = (scope.drill == null) ? (<ScopeElement>[]) : scope.drill!.elements(animation);
		int t5250_n = t5249_l.length;
		for (int t5251_i = 0; t5251_i < t5250_n; t5251_i++) {
			ScopeElement level = t5249_l[t5251_i];
			{
				if (!named.remove(level.element.id)) {
					continue;
				}
				(json..write((first ? "" : ",") ?? ""));
				first = false;
				AnimationStylesheet.string(json, level.element.id);
				(json..writeCharCode(58));
				AnimationStylesheet.string(json, level.label);
			}
		}
		List<StateOverlay> t5252_l = (states == null) ? (<StateOverlay>[]) : states!.overlays;
		int t5253_n = t5252_l.length;
		for (int t5254_i = 0; t5254_i < t5253_n; t5254_i++) {
			StateOverlay overlay = t5252_l[t5254_i];
			{
				if (!named.remove(overlay.id)) {
					continue;
				}
				(json..write((first ? "" : ",") ?? ""));
				first = false;
				AnimationStylesheet.string(json, overlay.id);
				(json..writeCharCode(58));
				AnimationStylesheet.string(json, LayeredDocument.stateName(scope, overlay));
			}
		}
		List<MessageOverlay> t5255_l = (messages == null) ? (<MessageOverlay>[]) : messages!.overlays;
		int t5256_n = t5255_l.length;
		for (int t5257_i = 0; t5257_i < t5256_n; t5257_i++) {
			MessageOverlay overlay = t5255_l[t5257_i];
			{
				if (!named.remove(overlay.id)) {
					continue;
				}
				(json..write((first ? "" : ",") ?? ""));
				first = false;
				AnimationStylesheet.string(json, overlay.id);
				(json..writeCharCode(58));
				AnimationStylesheet.string(json, LayeredDocument.ownerName(scope, overlay.owner));
			}
		}
		(json..writeCharCode(125));
		if (animation.endings.length > 0) {
			(((((json..write(",\"ending\":" ?? "")))..write(animation.playing.toString() ?? "")))..write(",\"endings\":[" ?? ""));
			for (int i = 0; i < animation.endings.length; i++) {
				AnimationEnding ending = animation.endings[i];
				(((json..write(((i == 0) ? "{" : ",{") ?? "")))..write("\"name\":" ?? ""));
				AnimationStylesheet.string(json, ending.name);
				(json..write(",\"as\":" ?? ""));
				int? t5258_p;
				AnimationStylesheet.string(json, ((t5258_p = ending.role) != null) ? AnimationRoles.name(t5258_p!) : null);
				(((((json..write(",\"begin\":" ?? "")))..write(JsNumber.toString_(AnimationStylesheet.seconds(ending.begin)) ?? "")))..writeCharCode(125));
			}
			(json..writeCharCode(93));
		}
		return (json..writeCharCode(125)).toString();
	}

	static String label(ScopeElement element, AnimationScope scope) {
		return (((element.label.length == 0) && (element.from != null)) && (element.to != null)) ? "${scope.labelOf(element.from!)} \u2192 ${scope.labelOf(element.to!)}" : element.label;
	}

	static void string(StringBuffer json, String? value) {
		if (value == null) {
			(json..write("null" ?? ""));
			return;
		}
		(json..writeCharCode(34));
		String t5259_l = value!;
		int t5260_n = t5259_l.length;
		for (int t5261_i = 0; t5261_i < t5260_n; t5261_i++) {
			int c = t5259_l.codeUnitAt(t5261_i);
			{
				if (c == 34) {
					(json..write("\\\"" ?? ""));
				} else if (c == 92) {
					(json..write("\\\\" ?? ""));
				} else if (c == 10) {
					(json..write("\\n" ?? ""));
				} else if (c == 13) {
					(json..write("\\r" ?? ""));
				} else if (c == 9) {
					(json..write("\\t" ?? ""));
				} else if (c < 32) {
					(((json..write("\\u" ?? "")))..write(NumberFormat.toHex(c, 4, false) ?? ""));
				} else {
					(json..writeCharCode(c));
				}
			}
		}
		(json..writeCharCode(34));
	}
}
