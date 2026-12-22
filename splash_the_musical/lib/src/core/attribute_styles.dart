// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AttributeStyles {
	static const int PropertyCount = 23;
	static final Int32List InheritedSimple = Int32List.fromList([4, 7, 8, 9, 10, 16, 19]);
	static final Int32List Inherited = Int32List.fromList(<int>[0, 1, 2, 3, 5, 13, 14, ...AttributeStyles.InheritedSimple]);
	static const int TypeOrder = 65536;
	static const int AfterOrder = 131072;
	static const int FontOrder = 196608;
	static const int OwnOrder = 262144;
	static const int MaxCached = 4096;
	List<AttributeStylesCompiledRules?> _shared = <AttributeStylesCompiledRules?>[];
	AttributeStylesCompiledRules _own = AttributeStylesCompiledRules.empty;
	final List<int> _keys = List<int>.filled(23, 0);
	final List<String?> _values = List<String?>.filled(23, null);
	final List<String?> _outputs = List<String?>.filled(23, null);
	final Map<String, String> _strings = <String, String>{};
	final Map<AttributeStylesNumberKey, String> _numbers = <AttributeStylesNumberKey, String>{};
	final Map<String, Paint> _paints = <String, Paint>{};
	final Map<(String, String, String?), String> _references = <(String, String, String?), String>{};
	final Map<(String, double), (Float64List?, String?)> _dashes = <(String, double), (Float64List?, String?)>{};
	final Map<(Float64List, double), String> _folded = <(Float64List, double), String>{};
	String _referencesId = "";
	String _svgId = "";

	static ComputedStyle get initial {
		return ComputedStyle.initial;
	}

	void reset() {
		void bound<TKey, TValue>(Map<TKey, TValue> cache) {
			if (cache.length > 4096) {
				cache.clear();
			}
		}
		this._shared = <AttributeStylesCompiledRules?>[];
		this._own = AttributeStylesCompiledRules.empty;
		this._svgId = "";
		bound(this._strings);
		bound(this._numbers);
		bound(this._paints);
		bound(this._references);
		if ((this._dashes.length > 4096) || (this._folded.length > 4096)) {
			this._dashes.clear();
			this._folded.clear();
		}
	}

	void setRulesStringIEnumerable(String svgId, List<CssRule> rules) {
		this.setId(svgId);
		this._shared = <AttributeStylesCompiledRules?>[];
		this._own = AttributeStylesCompiledRules.compile(rules, 0);
	}

	void setRulesStringAttributeStylesCompiledRulesArrayIEnumerable(String svgId, List<AttributeStylesCompiledRules?> shared, List<CssRule> rules) {
		this.setId(svgId);
		this._shared = shared;
		this._own = ((rules != null) && (rules.length == 0)) ? AttributeStylesCompiledRules.empty : AttributeStylesCompiledRules.compile(rules, 262144);
	}

	void setId(String svgId) {
		this._svgId = svgId;
		if (this._referencesId != svgId) {
			this._references.clear();
			this._referencesId = svgId;
		}
	}

	String resolve(CssElement element, ResolvedAttributes output, List<ViewportClip?> clip) {
		clip[0] = null;
		this.cascade(element);
		ComputedStyle parent = ((element.parent == null) ? null : element.parent!.style) ?? AttributeStyles.initial;
		ComputedStyle style = this.compute(parent, element.document);
		element.style = style;
		element.ownsStyle = !(identical(style, parent));
		this.outputs(parent, style);
		bool nested = (element.parent != null) && (element.name == "svg");
		if ((nested || (element.name == "g")) && (this._outputs[11] == "0")) {
			this._outputs[18] = "none";
		}
		for (int i = 0; i < element.attributeCount; i++) {
			String name = element.attributeName(i);
			int? t20577_p;
			if ((t20577_p = AttributeStyles.propertyOf(name)) != null) {
				this.takeOutput(output, t20577_p!);
			} else if (SvgValues.AttributeOutputFoldedAttributes.contains(name) || (nested && (((((((name == "x") || (name == "y")) || (name == "width")) || (name == "height")) || (name == "viewBox")) || (name == "preserveAspectRatio")) || (name == "transform")))) {
			} else {
				output.addStringTupleIntInt(name, element.attributeRange(i));
			}
		}
		for (int i = 0; i < 23; i++) {
			this.takeOutput(output, i);
		}
		if (nested) {
			String? transform = AttributeStyles.viewport(element, clip);
			if (transform != null) {
				output.addStringCharSpan("transform", chars(transform!), 0, transform!.length);
			}
		}
		return nested ? "g" : element.name;
	}

	static void restore(ComputedStyle style, ComputedStyle context, ResolvedAttributes output) {
		Int32List t20578_a = AttributeStyles.Inherited;
		int t20579_o = 0;
		int t20580_n = AttributeStyles.Inherited.length;
		for (int t20581_i = 0; t20581_i < t20580_n; t20581_i++) {
			int property = t20578_a[t20579_o + t20581_i];
			{
				String? value = null;
				if (((value = style.written(property)) != null) && (value! != context.written(property))) {
					output.addStringCharSpan(AttributeStyles.attributeName(property), chars(value!), 0, value!.length);
				}
			}
		}
	}

	void takeOutput(ResolvedAttributes output, int property) {
		String? text = ((((property == 6) || (property == 20)) || (property == 15)) || (property == 12)) ? null : this._outputs[property];
		if (text != null) {
			output.addStringCharSpan(AttributeStyles.attributeName(property), chars(text!), 0, text!.length);
			this._outputs[property] = null;
		}
	}

	void cascade(CssElement element) {
		this._keys.fillRange(0, this._keys.length, (-9223372036854775807 - 1));
		this._values.fillRange(0, this._values.length, null);
		for (int i = 0; i < element.attributeCount; i++) {
			int? t20583_p;
			if ((t20583_p = AttributeStyles.propertyOf(element.attributeName(i))) != null) {
				(Uint16List, int, int) t20587_r = element.attributeValue(i);
				Uint16List t20584_a = t20587_r.$1;
				int t20585_o = t20587_r.$2;
				int t20586_n = t20587_r.$3;
				String value = this.intern(t20584_a, t20585_o, t20586_n);
				if (AttributeStyles.isValid(t20583_p!, value)) {
					this._keys[t20583_p!] = -1;
					this._values[t20583_p!] = value;
				}
			}
		}
		List<AttributeStylesCompiledRules?> t20588_a = this._shared;
		int t20589_o = 0;
		int t20590_n = this._shared.length;
		for (int t20591_i = 0; t20591_i < t20590_n; t20591_i++) {
			AttributeStylesCompiledRules part_ = t20588_a[t20589_o + t20591_i]!;
			{
				part_.cascade(this, element);
			}
		}
		this._own.cascade(this, element);
	}

	void apply(List<AttributeStylesCandidate> candidates, CssElement element) {
		List<AttributeStylesCandidate> t20592_l = candidates;
		int t20593_n = t20592_l.length;
		for (int t20594_i = 0; t20594_i < t20593_n; t20594_i++) {
			AttributeStylesCandidate candidate = t20592_l[t20594_i];
			{
				if (!candidate.selector.matchesCssElement(element)) {
					continue;
				}
				List<CssDeclaration> declarations = candidate.rule.declarations;
				for (int i = 0; i < declarations.length; i++) {
					CssDeclaration declaration = declarations[i];
					int? t20595_p;
					if (((t20595_p = AttributeStyles.propertyOf(declaration.property)) == null) || ((declaration.referenceSuffix == null) && (!AttributeStyles.isValid(t20595_p!, declaration.value)))) {
						continue;
					}
					int key = (((declaration.important ? 72057594037927936 : 0) | ((candidate.selector.specificity) << 32)) | ((candidate.order) << 12)) | (math.min(i, 4095).toUnsigned(32));
					if (key > this._keys[t20595_p!]) {
						this._keys[t20595_p!] = key;
						this._values[t20595_p!] = (declaration.referenceSuffix == null) ? declaration.value : this.reference(declaration);
					}
				}
			}
		}
	}

	String intern(Uint16List text_a, int text_o, int text_n) {
		Map<String, String> lookup = this._strings;
		List<String?> value = List<String?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, String>(lookup, String.fromCharCodes(text_a, text_o, text_o + text_n), value, null))) {
			value[0] = String.fromCharCodes(text_a, text_o, text_o + text_n);
			this._strings[value[0]!] = value[0]!;
		}
		return value[0]!;
	}

	String reference(CssDeclaration declaration) {
		String key_1 = declaration.value;
		String key_2 = declaration.referenceSuffix!;
		String key_3 = declaration.after;
		List<String?> value = List<String?>.filled(1, null);
		if (!(dictionaryTryGetValue<(String, String, String?), String>(this._references, (key_1, key_2, key_3), value, null))) {
			value[0] = "${declaration.value}url(#${this._svgId}${declaration.referenceSuffix ?? ""})${declaration.after}";
			this._references[(key_1, key_2, key_3)] = value[0]!;
		}
		return value[0]!;
	}

	Float64List? cachedDashes(String value, double fontSize, List<String?> raw) {
		List<(Float64List?, String?)?> dashes = List<(Float64List?, String?)?>.filled(1, null);
		if (!(dictionaryTryGetValue<(String, double), (Float64List?, String?)>(this._dashes, (value, fontSize), dashes, (null, null)))) {
			List<String?> text = List<String?>.filled(1, null);
			dashes[0] = (AttributeStyles.dashes(value, fontSize, text), text[0]);
			this._dashes[(value, fontSize)] = dashes[0]!;
		}
		raw[0] = dashes[0]!.$2;
		return dashes[0]!.$1;
	}

	String cachedFold(Float64List? dashes, double offset) {
		if (dashes == null) {
			return AttributeStyles.foldDashes(null, offset);
		}
		List<String?> text = List<String?>.filled(1, null);
		if (!(dictionaryTryGetValue<(Float64List, double), String>(this._folded, (dashes!, offset), text, null))) {
			text[0] = AttributeStyles.foldDashes(dashes!, offset);
			this._folded[(dashes!, offset)] = text[0]!;
		}
		return text[0]!;
	}

	String number(double value) {
		List<String?> text = List<String?>.filled(1, null);
		if (!(dictionaryTryGetValue<AttributeStylesNumberKey, String>(this._numbers, AttributeStylesNumberKey.ofDouble(value), text, null))) {
			text[0] = CssText.number(value);
			this._numbers[AttributeStylesNumberKey.ofDouble(value)] = text[0]!;
		}
		return text[0]!;
	}

	Paint parsePaint(String value, Rgba color) {
		List<Paint?> paint = List<Paint?>.filled(1, null);
		if (dictionaryTryGetValue<String, Paint>(this._paints, value, paint, Paint())) {
			return paint[0]!;
		}
		paint[0] = Paint.parse(value, color);
		if (!StringIgnoreCase.containsIgnoreCase(value, "currentcolor")) {
			this._paints[value] = paint[0]!;
		}
		return paint[0]!;
	}

	String? value(int property) {
		return this._values[property];
	}

	bool specified(int property) {
		String? value = null;
		return ((value = this.value(property)) != null) && (!AttributeStyles.inherits(value!));
	}

	ComputedStyle compute(ComputedStyle parent, CssDocument document) {
		if (!this.anySpecified()) {
			return parent;
		}
		ComputedStyle style = document.copy(parent);
		if (this.specified(20)) {
			String value = this.value(20)!;
			List<Rgba?> color = List<Rgba?>.filled(1, null);
			style.color = AttributeStyles.isInitial(value) ? Rgba.black : (StringIgnoreCase.equalsIgnoreCase(value, "currentcolor") ? parent.color : (Rgba.tryParse(value, color) ? color[0]! : parent.color));
		}
		if (this.specified(13)) {
			String value = this.value(13)!;
			style.fontSize = AttributeStyles.isInitial(value) ? 16.0 : (AttributeStyles.fontSize(value, parent.fontSize) ?? parent.fontSize);
		}
		if (this.specified(14)) {
			String value = this.value(14)!;
			style.fontWeight = AttributeStyles.isInitial(value) ? 400.0 : (AttributeStyles.fontWeight(value, parent.fontWeight) ?? parent.fontWeight);
		}
		if (this.specified(0)) {
			String value = this.value(0)!;
			style.fill = AttributeStyles.isInitial(value) ? Paint.black : this.parsePaint(value, style.color);
		}
		if (this.specified(2)) {
			String value = this.value(2)!;
			style.stroke = AttributeStyles.isInitial(value) ? Paint.none : this.parsePaint(value, style.color);
		}
		if (this.specified(1)) {
			String value = this.value(1)!;
			style.fillOpacity = AttributeStyles.isInitial(value) ? 1.0 : (AttributeStyles.alpha(value, true) ?? parent.fillOpacity);
		}
		if (this.specified(3)) {
			String value = this.value(3)!;
			style.strokeOpacity = AttributeStyles.isInitial(value) ? 1.0 : (AttributeStyles.alpha(value, true) ?? parent.strokeOpacity);
		}
		if (this.specified(5)) {
			String value = this.value(5)!;
			List<String?> raw = List<String?>.filled(1, null);
			raw[0] = null;
			style.dashes = AttributeStyles.isInitial(value) ? null : this.cachedDashes(value, style.fontSize, raw);
			style.dashText = raw[0];
		}
		if (this.specified(6)) {
			String value = this.value(6)!;
			style.dashOffset = AttributeStyles.isInitial(value) ? 0.0 : (AttributeStyles.length(chars(value), 0, value.length, style.fontSize) ?? parent.dashOffset);
		}
		style.writtenFill = style.fill.text;
		if ((style.fillOpacity * style.fill.alpha) != (parent.fillOpacity * parent.fill.alpha)) {
			style.writtenFillOpacity = this.number(style.fillOpacity * style.fill.alpha);
		}
		style.writtenStroke = style.stroke.text;
		if ((style.strokeOpacity * style.stroke.alpha) != (parent.strokeOpacity * parent.stroke.alpha)) {
			style.writtenStrokeOpacity = this.number(style.strokeOpacity * style.stroke.alpha);
		}
		if ((((style.dashText != null) || (!(identical(style.dashes, parent.dashes)))) || (style.dashOffset != parent.dashOffset)) || (parent.dashText != null)) {
			style.writtenDashes = style.dashText ?? this.cachedFold(style.dashes, style.dashOffset);
		}
		if (style.fontSize != parent.fontSize) {
			style.writtenFontSize = this.number(style.fontSize);
		}
		if (style.fontWeight != parent.fontWeight) {
			style.writtenFontWeight = this.number(style.fontWeight);
		}
		return style;
	}

	bool anySpecified() {
		List<String?> t20597_a = this._values;
		int t20598_o = 0;
		int t20599_n = this._values.length;
		for (int t20600_i = 0; t20600_i < t20599_n; t20600_i++) {
			String? value = t20597_a[t20598_o + t20600_i];
			{
				if ((value != null) && (!AttributeStyles.inherits(value!))) {
					return true;
				}
			}
		}
		return false;
	}

	void outputs(ComputedStyle parent, ComputedStyle style) {
		void derived(int property, bool specified, String written, String inherited) {
			if (specified || (written != inherited)) {
				this._outputs[property] = written;
			}
		}
		void simple(int property, String? initial, String Function(AttributeStyles, String, double) convert, double fontSize) {
			if (this.specified(property)) {
				String value = this.value(property)!;
				this._outputs[property] = AttributeStyles.isInitial(value) ? initial : convert(this, value, fontSize);
			}
		}
		this._outputs.fillRange(0, this._outputs.length, null);
		derived(0, this.specified(0), style.writtenFill, parent.writtenFill);
		derived(1, this.specified(1), style.writtenFillOpacity, parent.writtenFillOpacity);
		derived(2, this.specified(2), style.writtenStroke, parent.writtenStroke);
		derived(3, this.specified(3), style.writtenStrokeOpacity, parent.writtenStrokeOpacity);
		derived(5, this.specified(5) || this.specified(6), style.writtenDashes, parent.writtenDashes);
		derived(13, this.specified(13), style.writtenFontSize, parent.writtenFontSize);
		if (this.specified(14) || (style.writtenFontWeight != parent.writtenFontWeight)) {
			String? t20601_p;
			this._outputs[14] = (((t20601_p = this.value(14)) == "normal") || (t20601_p == "bold")) ? this.value(14) : style.writtenFontWeight;
		}
		simple(4, "1", (AttributeStyles styles, String value, double fontSize) {
			double? t20602_p;
			return ((t20602_p = AttributeStyles.length(chars(value), 0, value.length, fontSize)) != null) ? styles.number(t20602_p!) : value;
		}, style.fontSize);
		simple(7, "butt", (AttributeStyles _, String value, double _2) => value, 0.0);
		simple(8, "miter", (AttributeStyles _, String value, double _2) => value, 0.0);
		simple(9, "4", (AttributeStyles styles, String value, double _) {
			double? t20603_p;
			return ((t20603_p = AttributeStyles.alpha(value, false)) != null) ? styles.number(t20603_p!) : value;
		}, 0.0);
		simple(10, "nonzero", (AttributeStyles _, String value, double _2) => value, 0.0);
		simple(11, "1", (AttributeStyles styles, String value, double _) {
			double? t20604_p;
			return ((t20604_p = AttributeStyles.alpha(value, true)) != null) ? styles.number(t20604_p!) : value;
		}, 0.0);
		simple(16, "start", (AttributeStyles _, String value, double _2) => value, 0.0);
		simple(17, "none", (AttributeStyles _, String value, double _2) => value, 0.0);
		simple(18, "inline", (AttributeStyles _, String value, double _2) => StringIgnoreCase.equalsIgnoreCase(value, "none") ? "none" : "inline", 0.0);
		simple(19, "visible", (AttributeStyles _, String value, double _2) => StringIgnoreCase.equalsIgnoreCase(value, "collapse") ? "hidden" : value, 0.0);
		Int32List t20605_a = AttributeStyles.InheritedSimple;
		int t20606_o = 0;
		int t20607_n = AttributeStyles.InheritedSimple.length;
		for (int t20608_i = 0; t20608_i < t20607_n; t20608_i++) {
			int property = t20605_a[t20606_o + t20608_i];
			{
				if (this.specified(property)) {
					style.setWritten(property, this._outputs[property]);
				}
			}
		}
		if (((((((this._outputs[3] != null) && (this._outputs[2] == null)) && (this._outputs[4] == null)) && (this._outputs[7] == null)) && (this._outputs[8] == null)) && (this._outputs[9] == null)) && (this._outputs[5] == null)) {
			this._outputs[2] = style.writtenStroke;
		}
		Paint? stopColor = this.specified(21) ? this.parsePaint(AttributeStyles.isInitial(this.value(21)!) ? "#000000" : this.value(21)!, style.color) : null;
		double stopOpacity = (this.specified(22) && (!AttributeStyles.isInitial(this.value(22)!))) ? (AttributeStyles.alpha(this.value(22)!, true) ?? 1.0) : 1.0;
		if (stopColor != null) {
			this._outputs[21] = stopColor!.text;
		}
		if (this.specified(22) || ((stopColor != null) && (stopColor!.alpha < 1.0))) {
			this._outputs[22] = this.number(stopOpacity * ((stopColor == null) ? 1.0 : stopColor!.alpha));
		}
	}

	static String? viewport(CssElement element, List<ViewportClip?> clip) {
		double alignFn(Uint16List align_a, int align_o, int align_n, double space) => CharSpan.endsWithIgnoreCase(align_a, align_o, align_n, chars("Mid"), 0, 3) ? (space / 2.0) : (CharSpan.endsWithIgnoreCase(align_a, align_o, align_n, chars("Max"), 0, 3) ? space : 0.0);
		clip[0] = null;
		double x = AttributeStyles.parseNumber(element.attributeText("x")) ?? 0.0;
		double y = AttributeStyles.parseNumber(element.attributeText("y")) ?? 0.0;
		double? width = AttributeStyles.parseNumber(element.attributeText("width"));
		double? height = AttributeStyles.parseNumber(element.attributeText("height"));
		List<String> parts = <String>[];
		String? own = null;
		if ((own = element.attributeText("transform")) != null) {
			parts.add(own!);
		}
		String? viewBox = element.attributeText("viewBox");
		List<String?>? box = (viewBox == null) ? null : StringSplit.splitStringCharArrayBoolBool(viewBox!, Uint16List.fromList([32, 44]), true, false);
		double? t20612_p = null;
		double? t20613_p = null;
		double? t20614_p = null;
		double? t20615_p = null;
		if ((((((((box != null) && (box!.length == 4)) && (width != null)) && (height != null)) && ((t20612_p = AttributeStyles.parseNumber(box![0]!)) != null)) && ((t20613_p = AttributeStyles.parseNumber(box![1]!)) != null)) && (((t20614_p = AttributeStyles.parseNumber(box![2]!)) != null) && (t20614_p! > 0.0))) && (((t20615_p = AttributeStyles.parseNumber(box![3]!)) != null) && (t20615_p! > 0.0))) {
			List<String?> aspect = StringSplit.splitStringCharBoolBool(element.attributeText("preserveAspectRatio") ?? "xMidYMid meet", 32, true, false);
			double sx = width! / t20614_p!;
			double sy = height! / t20615_p!;
			double tx = 0.0;
			double ty = 0.0;
			if ((aspect.length > 0) && (aspect[0]!.length == 8)) {
				sx = sy = ((aspect.length > 1) && (aspect[1]! == "slice")) ? math.max(sx, sy) : math.min(sx, sy);
				tx = alignFn(chars(aspect[0]!), 0, 4, width! - (t20614_p! * sx));
				ty = alignFn(chars(aspect[0]!), 4, aspect[0]!.length - 4, height! - (t20615_p! * sy));
			}
			parts.add("translate(${JsNumber.toString_((x + tx) - (t20612_p! * sx))}, ${JsNumber.toString_((y + ty) - (t20613_p! * sy))}) scale(${JsNumber.toString_(sx)}, ${JsNumber.toString_(sy)})");
			clip[0] = ViewportClip.ofDoubleDoubleDoubleDouble(t20612_p! - (tx / sx), t20613_p! - (ty / sy), width! / sx, height! / sy);
		} else {
			if ((x != 0.0) || (y != 0.0)) {
				parts.add("translate(${JsNumber.toString_(x)}, ${JsNumber.toString_(y)})");
			}
			if ((width != null) && (height != null)) {
				clip[0] = ViewportClip.ofDoubleDoubleDoubleDouble(0.0, 0.0, width!, height!);
			}
		}
		return (parts.length == 0) ? null : StringJoin.joinCharIEnumerable(32, parts);
	}

	static bool isValid(int property, String value) {
		if (!((((property == 0) || (property == 2)) || (property == 21)) || (property == 20))) {
			return true;
		}
		String text = StringTrim.trimString(value);
		return ((((AttributeStyles.inherits(text) || AttributeStyles.isInitial(text)) || StringIgnoreCase.equalsIgnoreCase(text, "none")) || StringIgnoreCase.equalsIgnoreCase(text, "currentcolor")) || text.startsWith("url(")) || Rgba.tryParse(text, List<Rgba?>.filled(1, null));
	}

	static bool inherits(String value) {
		return (StringIgnoreCase.equalsIgnoreCase(value, "inherit") || StringIgnoreCase.equalsIgnoreCase(value, "unset")) || StringIgnoreCase.equalsIgnoreCase(value, "revert");
	}

	static bool isInitial(String value) {
		return StringIgnoreCase.equalsIgnoreCase(value, "initial");
	}

	static double? parseNumber(String? text) {
		Float64List number = Float64List(1);
		bool t20620_b = text != null;
		if (t20620_b) {
			Uint16List t20616_a = chars(text!);
			int t20617_p = CharSpan.trimCharSpan(t20616_a, 0, text!.length);
			int t20618_o = t20617_p ~/ 67108864;
			int t20619_n = t20617_p % 67108864;
			t20620_b = doubleTryParseSpan(t20616_a, t20618_o, t20619_n, 167, number);
		}
		return (t20620_b && number[0].isFinite) ? number[0] : null;
	}

	static double? alpha(String value, bool clamp) {
		Uint16List t20621_a = chars(value);
		int t20622_p = CharSpan.trimCharSpan(t20621_a, 0, value.length);
		int t20623_o = t20622_p ~/ 67108864;
		int t20624_n = t20622_p % 67108864;
		Uint16List text_a = t20621_a;
		int text_o = t20623_o;
		int text_n = t20624_n;
		bool percent = CharSpan.endsWithCharSpanChar(text_a, text_o, text_n, 37);
		Float64List number = Float64List(1);
		if ((!(doubleTryParseSpan(text_a, text_o, percent ? (text_n - 1) : text_n, 167, number))) || (!number[0].isFinite)) {
			return null;
		}
		number[0] = percent ? (number[0] / 100.0) : number[0];
		return clamp ? MathClamp.clampDoubleDoubleDouble(number[0], 0.0, 1.0) : number[0];
	}

	static double? length(Uint16List value_a, int value_o, int value_n, double fontSize) {
		bool is_(Uint16List unit_a, int unit_o, int unit_n, String name) => CharSpan.sequenceEqualIgnoreCase(unit_a, unit_o, unit_n, chars(name), 0, name.length);
		int t20625_p = CharSpan.trimCharSpan(value_a, value_o, value_n);
		int t20626_o = t20625_p ~/ 67108864;
		int t20627_n = t20625_p % 67108864;
		Uint16List text_a = value_a;
		int text_o = t20626_o;
		int text_n = t20627_n;
		int end = text_n;
		while ((end > 0) && CharIsAscii.isAsciiLetter(text_a[text_o + (end - 1)])) {
			end--;
		}
		Float64List number = Float64List(1);
		if ((!(doubleTryParseSpan(text_a, text_o, end, 167, number))) || (!number[0].isFinite)) {
			return null;
		}
		Uint16List unit_a = text_a;
		int unit_o = text_o + end;
		int unit_n = text_n - end;
		return ((unit_n == 0) || is_(unit_a, unit_o, unit_n, "px")) ? number[0] : (is_(unit_a, unit_o, unit_n, "em") ? (number[0] * fontSize) : (is_(unit_a, unit_o, unit_n, "rem") ? (number[0] * 16.0) : (is_(unit_a, unit_o, unit_n, "pt") ? ((number[0] * 96.0) / 72.0) : (is_(unit_a, unit_o, unit_n, "pc") ? (number[0] * 16.0) : (is_(unit_a, unit_o, unit_n, "in") ? (number[0] * 96.0) : (is_(unit_a, unit_o, unit_n, "cm") ? ((number[0] * 96.0) / 2.54) : (is_(unit_a, unit_o, unit_n, "mm") ? ((number[0] * 96.0) / 25.4) : (is_(unit_a, unit_o, unit_n, "q") ? ((number[0] * 96.0) / 101.6) : null))))))));
	}

	static double? fontSize(String value, double parent) {
		String text = InvariantCase.toLowerInvariantString(StringTrim.trimString(value));
		if (text.endsWith(String.fromCharCode(37))) {
			double? t20628_p;
			return ((t20628_p = AttributeStyles.alpha(text, false)) != null) ? (t20628_p! * parent) : null;
		}
		return (text == "xx-small") ? 9.0 : ((text == "x-small") ? 10.0 : ((text == "small") ? 13.0 : ((text == "medium") ? 16.0 : ((text == "large") ? 18.0 : ((text == "x-large") ? 24.0 : ((text == "xx-large") ? 32.0 : ((text == "xxx-large") ? 48.0 : ((text == "smaller") ? (parent / 1.2) : ((text == "larger") ? (parent * 1.2) : AttributeStyles.length(chars(text), 0, text.length, parent))))))))));
	}

	static double? fontWeight(String value, double parent) {
		String text = InvariantCase.toLowerInvariantString(StringTrim.trimString(value));
		double? t20629_p = null;
		return (text == "normal") ? 400.0 : ((text == "bold") ? 700.0 : ((text == "bolder") ? (((parent < 350.0) ? 400 : ((parent < 550.0) ? 700 : 900)).toDouble()) : ((text == "lighter") ? (((parent < 550.0) ? 100 : ((parent < 750.0) ? 400 : 700)).toDouble()) : (((((t20629_p = AttributeStyles.parseNumber(text)) != null) && (t20629_p! >= 1.0)) && (t20629_p! <= 1000.0)) ? t20629_p! : null))));
	}

	static Float64List? dashes(String value, double fontSize, List<String?> raw) {
		raw[0] = null;
		if (StringIgnoreCase.equalsIgnoreCase(StringTrim.trimString(value), "none")) {
			return null;
		}
		List<String?> parts = StringSplit.splitStringCharArrayBoolBool(value, Uint16List.fromList([32, 44, 9, 10, 13, 12]), true, false);
		Float64List dashes = Float64List(((parts.length.remainder(2)) == 0) ? parts.length : (parts.length * 2));
		for (int i = 0; i < parts.length; i++) {
			double? t20630_p;
			if (((t20630_p = AttributeStyles.length(chars(parts[i]!), 0, parts[i]!.length, fontSize)) == null) || (t20630_p! < 0.0)) {
				raw[0] = value;
				return null;
			}
			dashes[i] = t20630_p!;
			if (dashes.length > parts.length) {
				dashes[i + parts.length] = t20630_p!;
			}
		}
		return ((parts.length == 0) || (AttributeStyles.sum(dashes) == 0.0)) ? null : dashes;
	}

	static double sum(Float64List values) {
		double sum = 0.0;
		Float64List t20631_a = values;
		int t20632_o = 0;
		int t20633_n = values.length;
		for (int t20634_i = 0; t20634_i < t20633_n; t20634_i++) {
			double value = t20631_a[t20632_o + t20634_i];
			{
				sum += value;
			}
		}
		return sum;
	}

	static String foldDashes(Float64List? dashes, double offset) {
		if (dashes == null) {
			return "none";
		}
		bool gaps = false;
		for (int i = 1; i < dashes!.length; i += 2) {
			gaps |= dashes![i] > 0.0;
		}
		if (!gaps) {
			return "none";
		}
		double total = AttributeStyles.sum(dashes!);
		double start = ((offset.remainder(total)) + total).remainder(total);
		List<double> lengths = <double>[];
		if (start == 0.0) {
			listAddRange(lengths, dashes!);
		} else {
			int at = 0;
			double before = 0.0;
			while ((before + dashes![at]) <= start) {
				before += dashes![at++];
			}
			double into = start - before;
			if ((at.remainder(2)) == 1) {
				lengths.add(0.0);
			}
			lengths.add(dashes![at] - into);
			for (int i = 1; i < dashes!.length; i++) {
				lengths.add(dashes![(at + i).remainder(dashes!.length)]);
			}
			lengths.add(into);
			if ((at.remainder(2)) == 0) {
				lengths.add(0.0);
			}
		}
		AttributeStyles.withoutZeros(lengths);
		List<String?> numbers = List<String?>.filled(lengths.length, null);
		for (int i = 0; i < lengths.length; i++) {
			numbers[i] = CssText.number(lengths[i]);
		}
		return StringJoin.joinCharStringArray(44, numbers);
	}

	static void withoutZeros(List<double> lengths) {
		double Short = 0.001;
		for (int i = 0; (i + 1) < lengths.length; ) {
			if ((lengths[i] == 0.0) && (lengths[i + 1] == 0.0)) {
				ListMembers.removeRange<double>(lengths, i, 2);
			} else {
				i++;
			}
		}
		for (int i = 0; i < lengths.length; i++) {
			if (lengths[i] != 0.0) {
				continue;
			}
			int from = ((i + 1) < lengths.length) ? (i + 1) : (i - 1);
			double length = math.min(0.001, lengths[from] / 2.0);
			lengths[i] = length;
			lengths[from] -= length;
		}
	}

	static int? propertyOf(String name) {
		return (name == "fill") ? 0 : ((name == "fill-opacity") ? 1 : ((name == "stroke") ? 2 : ((name == "stroke-opacity") ? 3 : ((name == "stroke-width") ? 4 : ((name == "stroke-dasharray") ? 5 : ((name == "stroke-dashoffset") ? 6 : ((name == "stroke-linecap") ? 7 : ((name == "stroke-linejoin") ? 8 : ((name == "stroke-miterlimit") ? 9 : ((name == "fill-rule") ? 10 : ((name == "opacity") ? 11 : ((name == "font-family") ? 12 : ((name == "font-size") ? 13 : ((name == "font-weight") ? 14 : ((name == "font-style") ? 15 : ((name == "text-anchor") ? 16 : ((name == "text-decoration") ? 17 : ((name == "display") ? 18 : ((name == "visibility") ? 19 : ((name == "color") ? 20 : ((name == "stop-color") ? 21 : ((name == "stop-opacity") ? 22 : null))))))))))))))))))))));
	}

	static String attributeName(int property) {
		return (property == 0) ? "fill" : ((property == 1) ? "fill-opacity" : ((property == 2) ? "stroke" : ((property == 3) ? "stroke-opacity" : ((property == 4) ? "stroke-width" : ((property == 5) ? "stroke-dasharray" : ((property == 6) ? "stroke-dashoffset" : ((property == 7) ? "stroke-linecap" : ((property == 8) ? "stroke-linejoin" : ((property == 9) ? "stroke-miterlimit" : ((property == 10) ? "fill-rule" : ((property == 11) ? "opacity" : ((property == 12) ? "font-family" : ((property == 13) ? "font-size" : ((property == 14) ? "font-weight" : ((property == 15) ? "font-style" : ((property == 16) ? "text-anchor" : ((property == 17) ? "text-decoration" : ((property == 18) ? "display" : ((property == 19) ? "visibility" : ((property == 20) ? "color" : ((property == 21) ? "stop-color" : "stop-opacity")))))))))))))))))))));
	}
}
