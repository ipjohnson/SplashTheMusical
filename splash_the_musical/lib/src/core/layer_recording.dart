// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LayerRecording {
	late final Map<String, int> _index;
	late final PooledBufferWriter _document;
	Int32List _tagStart = Int32List(16);
	Int32List _tagEnd = Int32List(16);
	List<Affine?> _matrix = List<Affine?>.filled(16, null);
	int _active = -1;
	int _nesting = 0;
	bool _pending = false;
	int _spanStart = 0;
	int _spanDepth = 0;
	Affine _spanParent = Affine();
	int _geometryDepth = -1;
	int _effects = 0;
	int _apartEffects = 0;
	Map<String, Paint>? _gradients = null;
	String? _gradient = null;
	int _gradientDepth = -1;
	late final List<AnimationElement> elements;
	late final List<bool> painted;
	late final List<bool> scaled;
	final List<LayerSpan> spans = <LayerSpan>[];
	late final List<LayerGeometry?> geometry;
	late final List<(double, double, double, double)?> bounds;
	(double, double, double, double) viewBox = (0.0, 0.0, 0.0, 0.0);

	LayerRecording(List<AnimationElement> ids, List<bool> painted, List<bool> scaled, PooledBufferWriter document) {
		this.elements = ids;
		this._index = <String, int>{};
		for (int i = 0; i < ids.length; i++) {
			dictionaryTryAdd(this._index, ids[i].id, i);
		}
		this.painted = painted;
		this.scaled = scaled;
		this.geometry = List<LayerGeometry?>.filled(ids.length, null);
		this.bounds = List<(double, double, double, double)?>.filled(ids.length, null);
		this._document = document;
	}

	int get position {
		int t21924_p = this._document.writtenSpan;
		Int32List t21921_a = this._document._buffer;
		int t21922_o = t21924_p ~/ 67108864;
		int t21923_n = t21924_p % 67108864;
		return t21923_n;
	}

	void begin(String id) {
		if ((this._nesting++) > 0) {
			return;
		}
		this._active = dictionaryGetValueOrDefault<String, int>(this._index, id, -1);
		this._pending = this._active >= 0;
	}

	void end() {
		if ((this._nesting == 0) || ((--this._nesting) > 0)) {
			return;
		}
		if ((this._active >= 0) && (!this._pending)) {
			this.spans.add(LayerSpan.ofIntIntIntAffine(this._active, this._spanStart, this.position, this._spanParent));
		}
		this._active = -1;
		this._pending = false;
		this._geometryDepth = -1;
	}

	void beginEffect(bool apart) {
		this._effects++;
		this._apartEffects += apart ? 1 : 0;
	}

	void endEffect(bool apart) {
		this._effects--;
		this._apartEffects -= apart ? 1 : 0;
	}

	void elementStarts(int depth, bool toDocument) {
		if ((!this._pending) || (!toDocument)) {
			return;
		}
		this._pending = false;
		this._spanStart = this.position;
		this._spanDepth = depth;
		this._spanParent = (depth == 0) ? Affine.identity : this._matrix[depth - 1]!;
	}

	void tagStarts(int depth) {
		this.grow(depth);
		this._tagStart[depth] = this.position;
		this._tagEnd[depth] = this.position;
	}

	void tagWritten(int depth, String name, ResolvedAttributes resolved, ComputedStyle? style, bool toDocument) {
		this.grow(depth);
		if (toDocument) {
			this._tagEnd[depth] = this.position;
		}
		List<Uint16List?> transform_a = List<Uint16List?>.filled(1, null);
		Int32List transform_o = Int32List(1);
		Int32List transform_n = Int32List(1);
		Affine? t21925_p = null;
		Affine own = (resolved.tryGet("transform", transform_a, transform_o, transform_n) && ((t21925_p = Affine.parse(transform_a[0]!, transform_o[0], transform_n[0])) != null)) ? t21925_p! : Affine.identity;
		if ((depth > 0) && (name == "svg")) {
			own = own.then(LayerRecording.viewport(resolved));
		}
		this._matrix[depth] = (depth == 0) ? own : this._matrix[depth - 1]!.then(own);
		if (depth == 0) {
			this.viewBox = LayerRecording.rootBox(resolved);
			return;
		}
		this.recordGradient(depth, name, resolved);
		if (((((this._active < 0) || this._pending) || (!toDocument)) || (depth < this._spanDepth)) || (style == null)) {
			return;
		}
		bool shape = ((((((name == "path") || (name == "line")) || (name == "rect")) || (name == "circle")) || (name == "ellipse")) || (name == "polygon")) || (name == "polyline");
		if (!shape) {
			return;
		}
		if (((this.painted[this._active] && (this._effects == 0)) && (this.geometry[this._active] == null)) && LayerRecording.isGeometry(this.elements[this._active].kind, name)) {
			String? outline = PathData.outline(name, (String a) => LayerRecording.attribute(resolved, a));
			if (outline != null) {
				List<Uint16List?> text_a = List<Uint16List?>.filled(1, null);
				Int32List text_o = Int32List(1);
				Int32List text_n = Int32List(1);
				String? ownTransform = resolved.tryGet("transform", text_a, text_o, text_n) ? (String.fromCharCodes(text_a[0]!, text_o[0], text_o[0] + text_n[0])) : null;
				LayerGeometry geometry = LayerGeometry(name, outline!, this._matrix[depth]!, ownTransform, style!.fill, style!.fillOpacity, this.solid(style!.stroke), style!.strokeOpacity, LayerRecording.strokeWidth(style!), style!.dashes, style!.dashOffset);
				geometry.tagStart = this._tagStart[depth];
				geometry.tagEnd = this._tagEnd[depth];
				this.geometry[this._active] = geometry;
				this._geometryDepth = depth;
			}
		}
		String? path = null;
		PathSampler? sampled = null;
		PathBox? t21928_p = null;
		if ((((this.scaled[this._active] && (this._apartEffects == 0)) && ((path = PathData.outline(name, (String a) => LayerRecording.attribute(resolved, a))) != null)) && ((sampled = PathSampler.read(path!)) != null)) && ((t21928_p = sampled!.bounds()) != null)) {
			Affine m = this._matrix[depth]!;
			(double, double, double, double)? bounds = this.bounds[this._active];
			List<(double, double)?> t21929_a = <(double, double)?>[(t21928_p!.minX, t21928_p!.minY), (t21928_p!.maxX, t21928_p!.minY), (t21928_p!.minX, t21928_p!.maxY), (t21928_p!.maxX, t21928_p!.maxY)];
			int t21930_o = 0;
			int t21931_n = 4;
			for (int t21932_i = 0; t21932_i < t21931_n; t21932_i++) {
				(double, double) t21933_e = t21929_a[t21930_o + t21932_i]!;
				double corner_1 = t21933_e.$1;
				double corner_2 = t21933_e.$2;
				{
					(double, double) t21934_t = m.apply(corner_1, corner_2);
					double px = t21934_t.$1;
					double py = t21934_t.$2;
					if (bounds != null) {
						(double, double, double, double) t21935_t = bounds!;
						double b_1 = t21935_t.$1;
						double b_2 = t21935_t.$2;
						double b_3 = t21935_t.$3;
						double b_4 = t21935_t.$4;
						bounds = (math.min(b_1, px), math.min(b_2, py), math.max(b_3, px), math.max(b_4, py));
					} else {
						bounds = (px, py, px, py);
					}
				}
			}
			this.bounds[this._active] = bounds;
		}
	}

	void elementEnded(int depth) {
		LayerGeometry? geometry = null;
		if (((depth == this._geometryDepth) && (this._active >= 0)) && ((geometry = this.geometry[this._active]) != null)) {
			geometry!.end = this.position;
			this._geometryDepth = -1;
		}
	}

	void recordGradient(int depth, String name, ResolvedAttributes resolved) {
		if (name == "linearGradient") {
			List<Uint16List?> id_a = List<Uint16List?>.filled(1, null);
			Int32List id_o = Int32List(1);
			Int32List id_n = Int32List(1);
			this._gradient = resolved.tryGet("id", id_a, id_o, id_n) ? (String.fromCharCodes(id_a[0]!, id_o[0], id_o[0] + id_n[0])) : null;
			this._gradientDepth = depth;
			return;
		}
		List<Uint16List?> color_a = List<Uint16List?>.filled(1, null);
		Int32List color_o = Int32List(1);
		Int32List color_n = Int32List(1);
		String? gradient = null;
		if ((((name == "stop") && ((gradient = this._gradient) != null)) && (depth == (this._gradientDepth + 1))) && resolved.tryGet("stop-color", color_a, color_o, color_n)) {
			this._gradients = this._gradients ?? (<String, Paint>{});
			dictionaryTryAdd(this._gradients!, gradient!, Paint.parse(String.fromCharCodes(color_a[0]!, color_o[0], color_o[0] + color_n[0]), Rgba.black));
			this._gradient = null;
		}
	}

	Paint solid(Paint paint) {
		if (((!paint.text.startsWith("url(#")) || (!paint.text.endsWith(String.fromCharCode(41)))) || (this._gradients == null)) {
			return paint;
		}
		Paint first = dictionaryGetValueOrDefault<String, Paint>(this._gradients!, paint.text.substring(5, paint.text.length - 1), Paint());
		return first.text.startsWith(String.fromCharCode(35)) ? first : paint;
	}

	static bool isGeometry(int kind, String name) {
		return ((kind == 2) || (kind == 4)) ? (((name == "path") || (name == "line")) || (name == "polyline")) : (name != "line");
	}

	static String? attribute(ResolvedAttributes resolved, String name) {
		List<Uint16List?> value_a = List<Uint16List?>.filled(1, null);
		Int32List value_o = Int32List(1);
		Int32List value_n = Int32List(1);
		return resolved.tryGet(name, value_a, value_o, value_n) ? (String.fromCharCodes(value_a[0]!, value_o[0], value_o[0] + value_n[0])) : null;
	}

	static double strokeWidth(ComputedStyle style) {
		Uint16List t21938_a = chars(style.writtenStrokeWidth ?? "1");
		int t21939_p = CharSpan.trimCharSpan(t21938_a, 0, (style.writtenStrokeWidth ?? "1").length);
		int t21940_o = t21939_p ~/ 67108864;
		int t21941_n = t21939_p % 67108864;
		Uint16List text_a = t21938_a;
		int text_o = t21940_o;
		int text_n = t21941_n;
		if (CharSpan.endsWithCharSpanCharSpan(text_a, text_o, text_n, chars("px"), 0, 2)) {
			int t21942_o = text_o;
			int t21943_n = text_n - 2;
			text_a = text_a;
			text_o = t21942_o;
			text_n = t21943_n;
		}
		Int32List at = Int32List(1);
		at[0] = 0;
		Float64List width = Float64List(1);
		return ((Affine.tryNumber(text_a, text_o, text_n, at, width) && (at[0] == text_n)) && (width[0] >= 0.0)) ? width[0] : 1.0;
	}

	static Affine viewport(ResolvedAttributes resolved) {
		double? number(ResolvedAttributes resolved, String name) {
			List<Uint16List?> text_a = List<Uint16List?>.filled(1, null);
			Int32List text_o = Int32List(1);
			Int32List text_n = Int32List(1);
			Float64List value = Float64List(1);
			return (resolved.tryGet(name, text_a, text_o, text_n) && (doubleTryParseSpan(text_a[0]!, text_o[0], text_n[0], 167, value))) ? value[0] : null;
		}
		double x = number(resolved, "x") ?? 0.0;
		double y = number(resolved, "y") ?? 0.0;
		(double, double, double, double)? t21944_p;
		double? t21945_p = null;
		double? t21946_p = null;
		if ((((((t21944_p = resolved.viewBox()) == null) || (t21944_p!.$3 <= 0.0)) || (t21944_p!.$4 <= 0.0)) || ((t21945_p = number(resolved, "width")) == null)) || ((t21946_p = number(resolved, "height")) == null)) {
			return Affine.translate(x, y);
		}
		double sx = t21945_p! / t21944_p!.$3;
		double sy = t21946_p! / t21944_p!.$4;
		List<Uint16List?> ratio_a = List<Uint16List?>.filled(1, null);
		Int32List ratio_o = Int32List(1);
		Int32List ratio_n = Int32List(1);
		bool t21951_b = resolved.tryGet("preserveAspectRatio", ratio_a, ratio_o, ratio_n);
		if (t21951_b) {
			Uint16List t21947_a = ratio_a[0]!;
			int t21948_p = CharSpan.trimCharSpan(t21947_a, ratio_o[0], ratio_n[0]);
			int t21949_o = t21948_p ~/ 67108864;
			int t21950_n = t21948_p % 67108864;
			t21951_b = CharSpan.sequenceEqual(t21947_a, t21949_o, t21950_n, chars("none"), 0, 4);
		}
		if (!t21951_b) {
			sx = sy = math.min(sx, sy);
		}
		double dx = (x + ((t21945_p! - (t21944_p!.$3 * sx)) / 2.0)) - (t21944_p!.$1 * sx);
		double dy = (y + ((t21946_p! - (t21944_p!.$4 * sy)) / 2.0)) - (t21944_p!.$2 * sy);
		return Affine.ofDoubleDoubleDoubleDoubleDoubleDouble(sx, 0.0, 0.0, sy, dx, dy);
	}

	static (double, double, double, double) rootBox(ResolvedAttributes resolved) {
		(double, double, double, double)? t21952_p;
		if ((t21952_p = resolved.viewBox()) != null) {
			return t21952_p!;
		}
		List<Uint16List?> w_a = List<Uint16List?>.filled(1, null);
		Int32List w_o = Int32List(1);
		Int32List w_n = Int32List(1);
		Float64List wv = Float64List(1);
		double width = (resolved.tryGet("width", w_a, w_o, w_n) && (doubleTryParseSpan(w_a[0]!, w_o[0], w_n[0], 231, wv))) ? wv[0] : 0.0;
		List<Uint16List?> h_a = List<Uint16List?>.filled(1, null);
		Int32List h_o = Int32List(1);
		Int32List h_n = Int32List(1);
		Float64List hv = Float64List(1);
		double height = (resolved.tryGet("height", h_a, h_o, h_n) && (doubleTryParseSpan(h_a[0]!, h_o[0], h_n[0], 231, hv))) ? hv[0] : 0.0;
		return (0.0, 0.0, width, height);
	}

	void grow(int depth) {
		if (depth < this._tagStart.length) {
			return;
		}
		int size = math.max(depth + 1, this._tagStart.length * 2);
		if (size < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: newSize");
		}
		if (this._tagStart.length != size) {
			Int32List t21954_resized = Int32List(size);
			t21954_resized.setRange(0, (size < this._tagStart.length) ? size : this._tagStart.length, this._tagStart, 0);
			this._tagStart = t21954_resized;
		}
		if (size < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: newSize");
		}
		if (this._tagEnd.length != size) {
			Int32List t21955_resized = Int32List(size);
			t21955_resized.setRange(0, (size < this._tagEnd.length) ? size : this._tagEnd.length, this._tagEnd, 0);
			this._tagEnd = t21955_resized;
		}
		if (size < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: newSize");
		}
		if (this._matrix.length != size) {
			List<Affine?> t21956_resized = List<Affine?>.filled(size, null);
			t21956_resized.setRange(0, (size < this._matrix.length) ? size : this._matrix.length, this._matrix, 0);
			this._matrix = t21956_resized;
		}
	}
}
