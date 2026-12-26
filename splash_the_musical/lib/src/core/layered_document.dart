// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LayeredDocument {
	List<PathSampler?>? _samplers = null;
	static final JsonWriterOptions IndentedJson = (JsonWriterOptions()).withIndented(true).withEncoder(JavaScriptEncoder.unsafeRelaxedJsonEscaping);
	static final JsonWriterOptions CompactJson = (JsonWriterOptions()).withEncoder(JavaScriptEncoder.unsafeRelaxedJsonEscaping);
	late final Int32List _still;
	late final List<LayerSpan> _spans;
	late final Int32List _spanOwners;
	late final List<(String, String)> _names;
	late final DiagramAnimation animation;
	late final DiagramAnimation model;
	bool autoplay = false;
	late final List<ViewKey> view;
	late final List<LayeredDocumentLayer> layers;
	late final List<LayeredDocumentPart> parts;
	final List<(LayeredDocumentLayer, AnimationTrack)> tracks = <(LayeredDocumentLayer, AnimationTrack)>[];
	(double, double, double, double) viewBox = (0.0, 0.0, 0.0, 0.0);
	late final String fontFamily;

	LayeredDocument(Int32List still, LayerRecording recording, String fontFamily, DiagramAnimation animation, bool autoplay, AnimationScope scope, Checkpoint checkpoint, DiagramAnimation? model, AnimationStates? states, AnimationMessages? messages, List<ViewKey>? view) {
		this._still = still;
		this.autoplay = autoplay;
		this.view = view ?? (<ViewKey>[]);
		this._spans = recording.spans;
		this.animation = animation;
		this.model = model ?? animation;
		this.viewBox = recording.viewBox;
		this.fontFamily = fontFamily;
		Int32List bySlot = Int32List(recording.elements.length);
		bySlot.fillRange(0, bySlot.length, -1);
		List<LayeredDocumentLayer> layers = <LayeredDocumentLayer>[];
		this._spanOwners = Int32List(this._spans.length);
		for (int i = 0; i < this._spans.length; i++) {
			LayerSpan span = this._spans[i];
			if (bySlot[span.layer] < 0) {
				bySlot[span.layer] = layers.length;
				AnimationElement element = recording.elements[span.layer];
				(double, double)? center = null;
				(double, double, double, double)? bounds = recording.bounds[span.layer];
				if (bounds != null) {
					(double, double, double, double) t5600_t = bounds!;
					double box_1 = t5600_t.$1;
					double box_2 = t5600_t.$2;
					double box_3 = t5600_t.$3;
					double box_4 = t5600_t.$4;
					center = ((box_1 + box_3) / 2.0, (box_2 + box_4) / 2.0);
				}
				LayeredDocumentLayer t5601_new = LayeredDocumentLayer(element.id, element.kind, layers.length, recording.painted[span.layer] ? recording.geometry[span.layer] : null, center);
				t5601_new.box = bounds;
				layers.add(t5601_new);
			}
			this._spanOwners[i] = bySlot[span.layer];
			layers[bySlot[span.layer]].spans.add(span);
		}
		this.layers = layers;
		checkpoint.check(0, 0);
		this.parts = this.cut(LayeredDocumentSvgElement.scan(still, 0, still.length));
		Map<String, LayeredDocumentLayer> byId = <String, LayeredDocumentLayer>{};
		List<LayeredDocumentLayer> t5602_l = layers;
		int t5603_n = t5602_l.length;
		for (int t5604_i = 0; t5604_i < t5603_n; t5604_i++) {
			LayeredDocumentLayer layer = t5602_l[t5604_i];
			{
				dictionaryAdd(byId, layer.id, layer);
			}
		}
		List<AnimationTrack> t5605_l = animation.tracks;
		int t5606_n = t5605_l.length;
		for (int t5607_i = 0; t5607_i < t5606_n; t5607_i++) {
			AnimationTrack track = t5605_l[t5607_i];
			{
				List<AnimationElement> t5608_l = track.elements;
				int t5609_n = t5608_l.length;
				for (int t5610_i = 0; t5610_i < t5609_n; t5610_i++) {
					AnimationElement element = t5608_l[t5610_i];
					{
						List<LayeredDocumentLayer?> layer = List<LayeredDocumentLayer?>.filled(1, null);
						if (dictionaryTryGetValue<String, LayeredDocumentLayer>(byId, element.id, layer, null)) {
							this.tracks.add((layer[0]!, track));
							layer[0]!.tracks.add(track);
						}
					}
				}
			}
		}
		this._names = LayeredDocument.names(scope, animation, byId, states, messages);
	}

	String frameAt(TimeSpan time) {
		List<(int, int, int, LayerSpan)> events = <(int, int, int, LayerSpan)>[];
		List<LayeredDocumentLayerState?> states = List<LayeredDocumentLayerState?>.filled(this.layers.length, null);
		for (int i = 0; i < this.layers.length; i++) {
			states[i] = this.state(this.layers[i], time);
			LayeredDocumentLayer layer = this.layers[i];
			if (states[i]!.wraps) {
				List<LayerSpan> t5529_l = layer.spans;
				int t5530_n = t5529_l.length;
				for (int t5531_i = 0; t5531_i < t5530_n; t5531_i++) {
					LayerSpan span = t5529_l[t5531_i];
					{
						events.add((span.start, 2, i, span));
						events.add((span.end, 1, i, span));
					}
				}
			}
			LayerGeometry? geometry = null;
			if (((geometry = layer.geometry) != null) && (geometry!.end > 0)) {
				if (states[i]!.paint.length > 0) {
					events.add((geometry!.tagStart, 3, i, LayerSpan()));
				}
				if (states[i]!.marks.length > 0) {
					events.add((geometry!.end, 0, i, LayerSpan()));
				}
			}
		}
		events.sort(((int, int, int, LayerSpan) a, (int, int, int, LayerSpan) b) => (a.$1 != b.$1) ? a.$1.compareTo(b.$1) : ((a.$2 != b.$2) ? a.$2.compareTo(b.$2) : a.$3.compareTo(b.$3)));
		int t5533_b = this._still.length + (events.length * 64);
		StringBuffer output = StringBuffer();
		int at = 0;
		(double, double, double)? t5534_p;
		if ((t5534_p = this.viewAt(time)) != null) {
			LayeredDocumentSvgElement root = this.parts[0].root;
			(output..write(LayeredDocument.movedRoot(Utf8Encoding.uTF8.getStringOfRun(this._still, root.start, root.tagEnd - root.start), t5534_p!) ?? ""));
			at = root.tagEnd;
		}
		List<(int, int, int, LayerSpan)> t5535_l = events;
		int t5536_n = t5535_l.length;
		for (int t5537_i = 0; t5537_i < t5536_n; t5537_i++) {
			(int, int, int, LayerSpan) t5538_e = t5535_l[t5537_i];
			int position = t5538_e.$1;
			int order = t5538_e.$2;
			int index = t5538_e.$3;
			LayerSpan span = t5538_e.$4;
			{
				this.append(output, at, position);
				at = position;
				LayeredDocumentLayerState? state = states[index];
				if (order == 0) {
					this.writeMarks(output, this.layers[index], state!);
				} else if (order == 1) {
					(output..write("</g>" ?? ""));
				} else if (order == 2) {
					this.writeWrapper(output, this.layers[index], state!, span);
				} else {
					LayerGeometry geometry = this.layers[index].geometry!;
					LayeredDocument.rewriteTag(output, this._still, geometry.tagStart, geometry.tagEnd - geometry.tagStart, state!.paint);
					at = geometry.tagEnd;
				}
			}
		}
		this.append(output, at, this._still.length);
		return output.toString();
	}

	AnimationFrame stateAt(TimeSpan time) {
		(String?, double) split(String? color) => (color == null) ? (null, 0.0) : (color!.substring(0, 7), LayeredDocument.alpha(color!));
		List<LayeredDocumentLayerState?> states = List<LayeredDocumentLayerState?>.filled(this.layers.length, null);
		for (int i = 0; i < this.layers.length; i++) {
			states[i] = this.state(this.layers[i], time);
		}
		List<AnimationLayerFrame?> frames = List<AnimationLayerFrame?>.filled(this.parts.length - 1, null);
		for (int p = 1; p < this.parts.length; p++) {
			LayeredDocumentPart part_ = this.parts[p];
			LayeredDocumentLayer? layer = null;
			if ((layer = part_.layer) == null) {
				frames[p - 1] = AnimationLayerFrame(1.0, null, null, <AnimationMark>[]);
				continue;
			}
			LayeredDocumentLayerState? state = states[layer!.index];
			Affine? t5541_p;
			AnimationMatrix? transform = ((t5541_p = state!.transform(layer!)) != null) ? (AnimationMatrix(t5541_p!.a, t5541_p!.b, t5541_p!.c, t5541_p!.d, t5541_p!.e, t5541_p!.f)) : null;
			AnimationShapePaint? paint = null;
			List<AnimationMark> marks = <AnimationMark>[];
			LayerGeometry? geometry = null;
			if ((part_.painter && ((geometry = layer!.geometry) != null)) && (geometry!.end > 0)) {
				if (state!.paint.length > 0) {
					(String?, double) t5543_t = split(state!.fill);
					String? fill = t5543_t.$1;
					double fillOpacity = t5543_t.$2;
					(String?, double) t5544_t = split(state!.stroke);
					String? stroke = t5544_t.$1;
					double strokeOpacity = t5544_t.$2;
					paint = AnimationShapePaint(fill, fillOpacity, stroke, strokeOpacity, state!.width, state!.dashes, state!.dashOffset);
				}
				if (state!.marks.length > 0) {
					marks = this.marks(layer!, state!);
				}
			}
			frames[p - 1] = AnimationLayerFrame(state!.opacity, transform, paint, marks);
		}
		(double, double, double)? t5545_p;
		AnimationView? view = ((t5545_p = this.viewAt(time)) != null) ? (AnimationView(t5545_p!.$1, t5545_p!.$2, t5545_p!.$3)) : null;
		return AnimationFrame(view, frames.cast<AnimationLayerFrame>());
	}

	List<AnimationMark> marks(LayeredDocumentLayer layer, LayeredDocumentLayerState state) {
		List<AnimationMark> marks = <AnimationMark>[];
		LayerGeometry geometry = layer.geometry!;
		this._samplers = this._samplers ?? (List<PathSampler?>.filled(this.layers.length, null));
		PathSampler? sampler = this._samplers![layer.index] = this._samplers![layer.index] ?? PathSampler.read(geometry.outline);
		if (sampler == null) {
			return marks;
		}
		String color = state.stroke;
		List<(AnimationTravel, bool, bool, double, bool)> t5546_l = state.marks;
		int t5547_n = t5546_l.length;
		for (int t5548_i = 0; t5548_i < t5547_n; t5548_i++) {
			(AnimationTravel, bool, bool, double, bool) t5549_e = t5546_l[t5548_i];
			AnimationTravel travel = t5549_e.$1;
			bool dot = t5549_e.$2;
			bool highlight = t5549_e.$3;
			double progress = t5549_e.$4;
			bool reverse = t5549_e.$5;
			{
				AnimationHighlightStroke? stroke = null;
				AnimationHighlight? h = null;
				if (highlight && ((h = travel!.highlight) != null)) {
					double total = sampler!.totalLength;
					String outline = geometry.outline;
					Float64List? dashes = (progress < 1.0) ? (Float64List.fromList([progress * total, total])) : null;
					double offset = 0.0;
					if (reverse && (dashes != null)) {
						String? backwards = null;
						if ((backwards = PathData.reverse(outline)) != null) {
							outline = backwards!;
						} else {
							offset = (-(1.0 - progress)) * total;
						}
					}
					stroke = AnimationHighlightStroke(outline, color.substring(0, 7), h!.opacity * LayeredDocument.alpha(color), h!.width, dashes, offset);
				}
				AnimationDotFill? circle = null;
				double along = reverse ? (1.0 - progress) : progress;
				AnimationDot? d = null;
				PathPoint? t5553_p = null;
				if ((dot && ((d = travel!.dot) != null)) && ((t5553_p = sampler!.pointAtLength(along * sampler!.totalLength)) != null)) {
					String fill = d!.fill ?? color;
					circle = AnimationDotFill(t5553_p!.x, t5553_p!.y, d!.radius, fill.substring(0, 7), LayeredDocument.alpha(fill));
				}
				marks.add(AnimationMark(stroke, circle));
			}
		}
		return marks;
	}

	(double, double, double)? viewAt(TimeSpan time) {
		if (this.view.length == 0) {
			return null;
		}
		double x = this.view[this.view.length - 1].x;
		double y = this.view[this.view.length - 1].y;
		double scale = this.view[this.view.length - 1].scale;
		if (TimeSpan.lessThanOrEqual(time, this.view[0].at)) {
			double t5554_d = this.view[0].x;
			double t5555_d = this.view[0].y;
			double t5556_d = this.view[0].scale;
			x = t5554_d;
			y = t5555_d;
			scale = t5556_d;
		} else {
			for (int i = 1; i < this.view.length; i++) {
				if (TimeSpan.lessThan(time, this.view[i].at)) {
					ViewKey from = this.view[i - 1];
					ViewKey to = this.view[i];
					int length = TimeSpan.subtraction(to.at, from.at).ticks;
					double p = LayeredDocument.easeAnimationEaseDouble(to.ease, (length == 0) ? 1.0 : ((TimeSpan.subtraction(time, from.at).ticks.toDouble()) / (length.toDouble())));
					double t5557_d = LayeredDocument.lerp(from.x, to.x, p);
					double t5558_d = LayeredDocument.lerp(from.y, to.y, p);
					double t5559_d = LayeredDocument.lerp(from.scale, to.scale, p);
					x = t5557_d;
					y = t5558_d;
					scale = t5559_d;
					break;
				}
			}
		}
		return (((x == 0.0) && (y == 0.0)) && (scale == 1.0)) ? null : (x, y, scale);
	}

	static String movedRoot(String tag, (double, double, double) view) {
		String Name = " viewBox=\"";
		int start = tag.indexOf(" viewBox=\"");
		if ((start < 0) || (!(view.$3 > 0.0))) {
			return tag;
		}
		start += " viewBox=\"".length;
		int end = tag.indexOf(String.fromCharCode(34), start);
		List<String?> parts = StringSplit.splitStringCharBoolBool(tag.substring(start, end), 32, true, false);
		if (parts.length != 4) {
			return tag;
		}
		Float64List box = Float64List(parts.length);
		for (int i = 0; i < parts.length; i++) {
			box[i] = doubleParse(parts[i]!, 167);
		}
		String moved = "${LayeredDocument.number((box[0] - view.$1) / view.$3)} ${LayeredDocument.number((box[1] - view.$2) / view.$3)} ${LayeredDocument.number(box[2] / view.$3)} ${LayeredDocument.number(box[3] / view.$3)}";
		return "${tag.substring(0, start)}${moved}${tag.substring(end, tag.length)}";
	}

	void append(StringBuffer output, int from, int to) {
		if (to > from) {
			(output..write(Utf8Encoding.uTF8.getStringOfRun(this._still, from, to - from) ?? ""));
		}
	}

	LayeredDocumentLayerState state(LayeredDocumentLayer layer, TimeSpan time) {
		LayeredDocumentLayerState state = LayeredDocumentLayerState();
		AnimationValue? t5560_b = LayeredDocument.valueAt(layer, 0, time);
		AnimationNumber? opacity = t5560_b is AnimationNumber ? t5560_b as AnimationNumber : null;
		state.opacity = MathClamp.clampDoubleDoubleDouble((opacity == null) ? 1.0 : opacity!.value, 0.0, 1.0);
		AnimationPoint? point = null;
		AnimationValue? t5561_p;
		if ((point = ((t5561_p = LayeredDocument.valueAt(layer, 1, time)) is AnimationPoint) ? (t5561_p as AnimationPoint?) : null) != null) {
			state.translate = (point!.x, point!.y);
		}
		AnimationNumber? scale = null;
		AnimationValue? t5562_p;
		if ((scale = ((t5562_p = LayeredDocument.valueAt(layer, 2, time)) is AnimationNumber) ? (t5562_p as AnimationNumber?) : null) != null) {
			state.scale = scale!.value;
		}
		LayerGeometry? geometry = null;
		if ((geometry = layer.geometry) != null) {
			this.paint(state, layer, geometry!, time);
			List<AnimationTrack> t5564_l = layer.tracks;
			int t5565_n = t5564_l.length;
			for (int t5566_i = 0; t5566_i < t5565_n; t5566_i++) {
				AnimationTrack track = t5564_l[t5566_i];
				{
					AnimationTravel? travel = null;
					if ((travel = track.travel) == null) {
						continue;
					}
					TimeSpan begin = travel!.begin;
					TimeSpan dotEnd = TimeSpan.addition(travel!.begin, travel!.duration);
					bool showsDot = ((travel!.dot != null) && TimeSpan.greaterThan(time, begin)) && TimeSpan.lessThan(time, dotEnd);
					AnimationHighlight? highlight = null;
					bool showsHighlight = (((highlight = travel!.highlight) != null) && TimeSpan.greaterThan(time, begin)) && TimeSpan.lessThanOrEqual(time, highlight!.until);
					if (showsDot || showsHighlight) {
						double progress = LayeredDocument.easeAnimationEaseDouble(travel!.ease, (TimeSpan.subtraction(time, begin).ticks.toDouble()) / (travel!.duration.ticks.toDouble()));
						state.marks.add((travel!, showsDot, showsHighlight, progress, LayeredDocument.reverses(track, layer)));
					}
				}
			}
		}
		return state;
	}

	void paint(LayeredDocumentLayerState state, LayeredDocumentLayer layer, LayerGeometry geometry, TimeSpan time) {
		String stroke = layer.ownColor(4);
		state.fill = (geometry.name == "line") ? null : LayeredDocument.color(geometry.fill, geometry.fillOpacity);
		state.width = geometry.strokeWidth;
		state.dashes = geometry.dashes;
		state.dashOffset = geometry.dashOffset;
		AnimationColor? fill = null;
		AnimationValue? t5569_p;
		if ((fill = ((t5569_p = LayeredDocument.valueAt(layer, 3, time)) is AnimationColor) ? (t5569_p as AnimationColor?) : null) != null) {
			String own = layer.ownColor(3);
			String value = fill!.isInherit ? own : fill!.value;
			if (!StringIgnoreCase.equalsIgnoreCase(value, own)) {
				LayeredDocument.addPaint(state, "fill", "fill-opacity", value);
				state.fill = value;
			}
		}
		AnimationColor? strokeValue = null;
		AnimationValue? t5570_p;
		if ((strokeValue = ((t5570_p = LayeredDocument.valueAt(layer, 4, time)) is AnimationColor) ? (t5570_p as AnimationColor?) : null) != null) {
			String value = strokeValue!.isInherit ? stroke : strokeValue!.value;
			if (!StringIgnoreCase.equalsIgnoreCase(value, stroke)) {
				LayeredDocument.addPaint(state, "stroke", "stroke-opacity", value);
				stroke = value;
			}
		}
		AnimationNumber? width = null;
		AnimationValue? t5571_p;
		if (((width = ((t5571_p = LayeredDocument.valueAt(layer, 5, time)) is AnimationNumber) ? (t5571_p as AnimationNumber?) : null) != null) && (width!.value != geometry.strokeWidth)) {
			state.paint.add(("stroke-width", LayeredDocument.number(math.max(width!.value, 0.0))));
			state.width = math.max(width!.value, 0.0);
		}
		AnimationDash? dash = null;
		Float64List? ownDashes = null;
		AnimationValue? t5572_p;
		bool t5576_b = (dash = ((t5572_p = LayeredDocument.valueAt(layer, 6, time)) is AnimationDash) ? (t5572_p as AnimationDash?) : null) != null;
		if (t5576_b) {
			bool t5575_b = (ownDashes = geometry.dashes) != null;
			if (t5575_b) {
				Float64List t5574_a = Float64List.fromList(<double>[...dash!.pattern]);
				t5575_b = SpanSequence.sequenceEqualDoubleSpanDoubleSpan(ownDashes!, 0, ownDashes!.length, t5574_a, 0, t5574_a.length);
			}
			t5576_b = !(t5575_b && (geometry.dashOffset == dash!.offset));
		}
		if (t5576_b) {
			state.paint.add(("stroke-dasharray", AttributeStyles.foldDashes(Float64List.fromList(<double>[...dash!.pattern]), dash!.offset)));
			state.dashes = Float64List.fromList(<double>[...dash!.pattern]);
			state.dashOffset = dash!.offset;
		}
		state.stroke = stroke;
	}

	static void addPaint(LayeredDocumentLayerState state, String name, String opacityName, String color) {
		state.paint.add((name, color.substring(0, 7)));
		double alpha = (color.length == 9) ? ((IntParse.parseCharSpanInt(chars(color), 7, 2, 515).toDouble()) / 255.0) : 1.0;
		state.paint.add((opacityName, LayeredDocument.number(alpha)));
	}

	static AnimationValue? valueAt(LayeredDocumentLayer layer, int property, TimeSpan time) {
		AnimationTrack? spanning = null;
		AnimationTrack? ended = null;
		AnimationTrack? first = null;
		List<AnimationTrack> t5577_l = layer.tracks;
		int t5578_n = t5577_l.length;
		for (int t5579_i = 0; t5579_i < t5578_n; t5579_i++) {
			AnimationTrack track = t5577_l[t5579_i];
			{
				if ((track.property != property) || (track.keyframes.length == 0)) {
					continue;
				}
				if (TimeSpan.lessThanOrEqual(track.begin, time) && TimeSpan.lessThanOrEqual(time, track.end)) {
					spanning = track;
				} else if (TimeSpan.lessThan(track.end, time) && ((ended == null) || TimeSpan.greaterThanOrEqual(track.end, ended!.end))) {
					ended = track;
				}
				if ((first == null) || TimeSpan.lessThan(track.begin, first!.begin)) {
					first = track;
				}
			}
		}
		AnimationTrack? chosen = null;
		return ((chosen = spanning ?? (ended ?? first)) != null) ? LayeredDocument.keyedValue(chosen!.keyframes, time, layer, property) : null;
	}

	static AnimationValue keyedValue(List<AnimationKeyframe> keys, TimeSpan time, LayeredDocumentLayer layer, int property) {
		if (TimeSpan.lessThanOrEqual(time, keys[0].at)) {
			return keys[0].value;
		}
		for (int i = 1; i < keys.length; i++) {
			if (TimeSpan.lessThan(time, keys[i].at)) {
				AnimationKeyframe from = keys[i - 1];
				AnimationKeyframe to = keys[i];
				int length = TimeSpan.subtraction(to.at, from.at).ticks;
				double progress = LayeredDocument.easeAnimationEaseDouble(to.ease, (length == 0) ? 1.0 : ((TimeSpan.subtraction(time, from.at).ticks.toDouble()) / (length.toDouble())));
				return LayeredDocument.interpolate(from.value, to.value, progress, layer, property);
			}
		}
		return keys[keys.length - 1].value;
	}

	static AnimationValue interpolate(AnimationValue from, AnimationValue to, double p, LayeredDocumentLayer layer, int property) {
		AnimationNumber? a = null;
		AnimationNumber? b = null;
		AnimationPoint? a_2 = null;
		AnimationPoint? b_2 = null;
		AnimationColor? a_3 = null;
		AnimationColor? b_3 = null;
		AnimationDash? a_4 = null;
		AnimationDash? b_4 = null;
		AnimationDash? a_5 = null;
		AnimationDash? b_5 = null;
		return (((a = from is AnimationNumber ? from as AnimationNumber : null) != null) && ((b = to is AnimationNumber ? to as AnimationNumber : null) != null)) ? (AnimationNumber(LayeredDocument.lerp(a!.value, b!.value, p))) : ((((a_2 = from is AnimationPoint ? from as AnimationPoint : null) != null) && ((b_2 = to is AnimationPoint ? to as AnimationPoint : null) != null)) ? (AnimationPoint(LayeredDocument.lerp(a_2!.x, b_2!.x, p), LayeredDocument.lerp(a_2!.y, b_2!.y, p))) : ((((a_3 = from is AnimationColor ? from as AnimationColor : null) != null) && ((b_3 = to is AnimationColor ? to as AnimationColor : null) != null)) ? (AnimationColor(LayeredDocument.lerpColor(a_3!.isInherit ? layer.ownColor(property) : a_3!.value, b_3!.isInherit ? layer.ownColor(property) : b_3!.value, p))) : ((((a_4 = from is AnimationDash ? from as AnimationDash : null) != null) && (((b_4 = to is AnimationDash ? to as AnimationDash : null) != null) && (a_4!.pattern.length == b_4!.pattern.length))) ? (AnimationDash(LayeredDocument.lerpPattern(a_4!.pattern, b_4!.pattern, p), LayeredDocument.lerp(a_4!.offset, b_4!.offset, p))) : ((((a_5 = from is AnimationDash ? from as AnimationDash : null) != null) && ((b_5 = to is AnimationDash ? to as AnimationDash : null) != null)) ? (AnimationDash((p < 0.5) ? a_5!.pattern : b_5!.pattern, LayeredDocument.lerp(a_5!.offset, b_5!.offset, p))) : ((p < 0.5) ? from : to)))));
	}

	static double lerp(double a, double b, double p) {
		return a + ((b - a) * p);
	}

	static Float64List lerpPattern(List<double> a, List<double> b, double p) {
		Float64List pattern = Float64List(a.length);
		for (int i = 0; i < pattern.length; i++) {
			pattern[i] = LayeredDocument.lerp(a[i], b[i], p);
		}
		return pattern;
	}

	static String lerpColor(String from, String to, double p) {
		void channelsFn(String color, Float64List channels_a, int channels_o, int channels_n) {
			for (int i = 0; i < 4; i++) {
				channels_a[channels_o + i] = (((1 + (2 * i)) < color.length) ? IntParse.parseCharSpanInt(chars(color), 1 + (2 * i), 2, 515) : 255).toDouble();
			}
		}
		int a_n = 4;
		int a_o = stack.allocF64(a_n);
		Float64List a_a = stack.f64;
		final a_ma = a_a;
		final a_mo = a_o;
		try {
			int b_n = 4;
			int b_o = stack.allocF64(b_n);
			Float64List b_a = stack.f64;
			final b_ma = b_a;
			final b_mo = b_o;
			try {
				channelsFn(from, a_a, a_o, a_n);
				channelsFn(to, b_a, b_o, b_n);
				StringBuffer builder = StringBuffer("#" ?? "");
				for (int i = 0; i < 4; i++) {
					int channel = MathRound.roundIn(LayeredDocument.lerp(a_a[a_o + i], b_a[b_o + i], p), 0, 1).toInt();
					if ((i < 3) || (channel != 255)) {
						(builder..write(NumberFormat.toHex(channel, 2, false) ?? ""));
					}
				}
				return builder.toString();
			} finally {
				stack.freeF64(b_ma, b_mo);
			}
		} finally {
			stack.freeF64(a_ma, a_mo);
		}
	}

	static double easeAnimationEaseDouble(AnimationEase ease, double x) {
		double bezier(double p1, double p2, double t) => ((((((1.0 - (3.0 * p2)) + (3.0 * p1)) * t) + ((3.0 * p2) - (6.0 * p1))) * t) + (3.0 * p1)) * t;
		double slopeFn(double p1, double p2, double t) => ((((3.0 * ((1.0 - (3.0 * p2)) + (3.0 * p1))) * t) * t) + ((2.0 * ((3.0 * p2) - (6.0 * p1))) * t)) + (3.0 * p1);
		if (!(x > 0.0)) {
			return 0.0;
		}
		if (x >= 1.0) {
			return 1.0;
		}
		if (ease == AnimationEase.linear) {
			return x;
		}
		double u = x;
		for (int i = 0; i < 8; i++) {
			double error = bezier(ease.x1, ease.x2, u) - x;
			if (error.abs() < 1E-09) {
				return bezier(ease.y1, ease.y2, u);
			}
			double slope = slopeFn(ease.x1, ease.x2, u);
			if (slope.abs() < 1E-09) {
				break;
			}
			u -= error / slope;
		}
		double low = 0.0;
		double high = 1.0;
		u = x;
		for (int i = 0; i < 64; i++) {
			double value = bezier(ease.x1, ease.x2, u);
			if ((value - x).abs() < 1E-09) {
				break;
			}
			if (value < x) {
				low = u;
			} else {
				high = u;
			}
			u = (low + high) / 2.0;
		}
		return bezier(ease.y1, ease.y2, u);
	}

	void writeWrapper(StringBuffer output, LayeredDocumentLayer layer, LayeredDocumentLayerState state, LayerSpan span) {
		(output..write("<g" ?? ""));
		if (state.opacity < 1.0) {
			String opacity = LayeredDocument.number(state.opacity);
			(((((output..write(" opacity=\"" ?? "")))..write(opacity ?? "")))..writeCharCode(34));
			if (opacity == "0") {
				(output..write(" display=\"none\"" ?? ""));
			}
		}
		Affine? t5581_p;
		if ((t5581_p = state.transform(layer)) != null) {
			Affine local = span.parent.invert().then(t5581_p!).then(span.parent);
			(((((output..write(" transform=\"" ?? "")))..write(LayeredDocument.transformText(local) ?? "")))..writeCharCode(34));
		}
		(output..writeCharCode(62));
	}

	void writeMarks(StringBuffer output, LayeredDocumentLayer layer, LayeredDocumentLayerState state) {
		LayerGeometry geometry = layer.geometry!;
		this._samplers = this._samplers ?? (List<PathSampler?>.filled(this.layers.length, null));
		PathSampler? sampler = this._samplers![layer.index] = this._samplers![layer.index] ?? PathSampler.read(geometry.outline);
		if (sampler == null) {
			return;
		}
		String color = state.stroke;
		String? own = null;
		if ((own = geometry.ownTransform) != null) {
			(((((output..write("<g transform=\"" ?? "")))..write(LayeredDocument.escape(own!) ?? "")))..write("\">" ?? ""));
		}
		List<(AnimationTravel, bool, bool, double, bool)> t5583_l = state.marks;
		int t5584_n = t5583_l.length;
		for (int t5585_i = 0; t5585_i < t5584_n; t5585_i++) {
			(AnimationTravel, bool, bool, double, bool) t5586_e = t5583_l[t5585_i];
			AnimationTravel travel = t5586_e.$1;
			bool dot = t5586_e.$2;
			bool highlight = t5586_e.$3;
			double progress = t5586_e.$4;
			bool reverse = t5586_e.$5;
			{
				AnimationHighlight? h = null;
				if (highlight && ((h = travel!.highlight) != null)) {
					double total = sampler!.totalLength;
					String outline = geometry.outline;
					String? dashes = (progress < 1.0) ? "${LayeredDocument.number(progress * total)},${LayeredDocument.number(total)}" : null;
					if (reverse && (dashes != null)) {
						String? backwards = null;
						if ((backwards = PathData.reverse(outline)) != null) {
							outline = backwards!;
						} else {
							dashes = AttributeStyles.foldDashes(Float64List.fromList([progress * total, total]), (-(1.0 - progress)) * total);
						}
					}
					(((((((((((((((((output..write("<path d=\"" ?? "")))..write(LayeredDocument.escape(outline) ?? "")))..write("\" fill=\"none\" stroke=\"" ?? "")))..write(color.substring(0, 7) ?? "")))..write("\" stroke-width=\"" ?? "")))..write(LayeredDocument.number(h!.width) ?? "")))..write("\" stroke-opacity=\"" ?? "")))..write(LayeredDocument.number(h!.opacity * LayeredDocument.alpha(color)) ?? "")))..write("\" stroke-linecap=\"round\"" ?? ""));
					if (dashes != null) {
						(((((output..write(" stroke-dasharray=\"" ?? "")))..write(dashes! ?? "")))..writeCharCode(34));
					}
					(output..write("/>" ?? ""));
				}
				double along = reverse ? (1.0 - progress) : progress;
				AnimationDot? d = null;
				PathPoint? t5590_p = null;
				if ((dot && ((d = travel!.dot) != null)) && ((t5590_p = sampler!.pointAtLength(along * sampler!.totalLength)) != null)) {
					String fill = d!.fill ?? color;
					(((((((((((((((((output..write("<circle cx=\"" ?? "")))..write(LayeredDocument.number(t5590_p!.x) ?? "")))..write("\" cy=\"" ?? "")))..write(LayeredDocument.number(t5590_p!.y) ?? "")))..write("\" r=\"" ?? "")))..write(LayeredDocument.number(d!.radius) ?? "")))..write("\" fill=\"" ?? "")))..write(fill.substring(0, 7) ?? "")))..writeCharCode(34));
					if (LayeredDocument.alpha(fill) < 1.0) {
						(((((output..write(" fill-opacity=\"" ?? "")))..write(LayeredDocument.number(LayeredDocument.alpha(fill)) ?? "")))..writeCharCode(34));
					}
					(output..write("/>" ?? ""));
				}
			}
		}
		if (geometry.ownTransform != null) {
			(output..write("</g>" ?? ""));
		}
	}

	static void rewriteTag(StringBuffer output, Int32List tag_a, int tag_o, int tag_n, List<(String, String)> paint) {
		Uint16List text_a = chars(Utf8Encoding.uTF8.getStringByteSpan(tag_a, tag_o, tag_n));
		int text_o = 0;
		int text_n = text_a.length;
		int close = CharSpan.endsWithCharSpanCharSpan(text_a, text_o, text_n, chars("/>"), 0, 2) ? 2 : 1;
		int nameEnd = CharSpan.indexOfAnyCharSpanCharCharChar(text_a, text_o, text_n, 32, 47, 62);
		(output..write((String.fromCharCodes(text_a, text_o, text_o + nameEnd)) ?? ""));
		int at = nameEnd;
		while (at < (text_n - close)) {
			while ((at < (text_n - close)) && (text_a[text_o + at] == 32)) {
				at++;
			}
			int equals = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + at, text_n - at, 61);
			if (equals < 0) {
				break;
			}
			Uint16List name_a = text_a;
			int name_o = text_o + at;
			int name_n = equals;
			int valueStart = (at + equals) + 2;
			int valueEnd = valueStart + SpanIndexOf.indexOfCharSpanChar(text_a, text_o + valueStart, text_n - valueStart, 34);
			bool replaced = false;
			List<(String, String)> t5591_l = paint;
			int t5592_n = t5591_l.length;
			for (int t5593_i = 0; t5593_i < t5592_n; t5593_i++) {
				(String, String) t5594_e = t5591_l[t5593_i];
				String paintName = t5594_e.$1;
				{
					replaced |= CharSpan.sequenceEqual(name_a, name_o, name_n, chars(paintName!), 0, paintName!.length);
				}
			}
			if (!replaced) {
				((output..writeCharCode(32))..write((String.fromCharCodes(text_a, text_o + at, (text_o + at) + ((valueEnd + 1) - at))) ?? ""));
			}
			at = valueEnd + 1;
		}
		List<(String, String)> t5595_l = paint;
		int t5596_n = t5595_l.length;
		for (int t5597_i = 0; t5597_i < t5596_n; t5597_i++) {
			(String, String) t5598_e = t5595_l[t5597_i];
			String name = t5598_e.$1;
			String value = t5598_e.$2;
			{
				((((((((output..writeCharCode(32))..write(name! ?? "")))..write("=\"" ?? "")))..write(value! ?? "")))..writeCharCode(34));
			}
		}
		(output..write((String.fromCharCodes(text_a, text_o + (text_n - close), (text_o + (text_n - close)) + (text_n - (text_n - close)))) ?? ""));
	}

	static String transformText(Affine m) {
		if ((m.b == 0.0) && (m.c == 0.0)) {
			String translate = "translate(${LayeredDocument.number(m.e)}, ${LayeredDocument.number(m.f)})";
			return ((m.a == 1.0) && (m.d == 1.0)) ? translate : "${translate} scale(${LayeredDocument.number(m.a)}, ${LayeredDocument.number(m.d)})";
		}
		return "matrix(${LayeredDocument.number(m.a)}, ${LayeredDocument.number(m.b)}, ${LayeredDocument.number(m.c)}, ${LayeredDocument.number(m.d)}, ${LayeredDocument.number(m.e)}, ${LayeredDocument.number(m.f)})";
	}

	static double alpha(String color) {
		return (color.length == 9) ? ((IntParse.parseCharSpanInt(chars(color), 7, 2, 515).toDouble()) / 255.0) : 1.0;
	}

	static String number(double value) {
		int buffer_n = 32;
		int buffer_o = stack.allocU16(buffer_n);
		Uint16List buffer_a = stack.u16;
		final buffer_ma = buffer_a;
		final buffer_mo = buffer_o;
		try {
			double rounded = MathRound.roundIn(value, 6, 1);
			int t5599_s = JsNumber.format((rounded == 0.0) ? 0.0 : rounded, buffer_a, buffer_o, buffer_n);
			return String.fromCharCodes(buffer_a, buffer_o, buffer_o + t5599_s);
		} finally {
			stack.freeU16(buffer_ma, buffer_mo);
		}
	}

	static String escape(String text) {
		return StringReplace.replaceStringStringString(StringReplace.replaceStringStringString(StringReplace.replaceStringStringString(text, "&", "&amp;"), "\"", "&quot;"), "<", "&lt;");
	}

	String get still {
		return Utf8Encoding.uTF8.getStringByteArray(this._still);
	}

	String partSvgLayeredDocumentPart(LayeredDocumentPart part_) {
		return this.partSvgLayeredDocumentPartIntInt(part_, 0, 2147483647);
	}

	String partSvgLayeredDocumentPartIntInt(LayeredDocumentPart part_, int from, int to) {
		void clipped(ArrayBufferWriter output, LayeredDocumentSvgElement element, int from, int to) {
			if ((from <= element.start) && (element.end <= to)) {
				output.write(this._still, element.start, element.end - element.start);
				return;
			}
			output.write(this._still, element.start, element.tagEnd - element.start);
			List<LayeredDocumentSvgElement> t5611_l = element.children;
			int t5612_n = t5611_l.length;
			for (int t5613_i = 0; t5613_i < t5612_n; t5613_i++) {
				LayeredDocumentSvgElement child = t5611_l[t5613_i];
				{
					if ((child.end > from) && (child.start < to)) {
						clipped(output, child, from, to);
					}
				}
			}
			output.write(Int32List.fromList([60, 47]), 0, 2);
			Int32List t5614_a = Utf8Encoding.aSCII.getBytesString(element.name);
			output.write(t5614_a, 0, t5614_a.length);
			output.write(Int32List.fromList([62]), 0, 1);
		}
		void close(ArrayBufferWriter output, List<LayeredDocumentSvgElement> open, int keep) {
			for (int i = open.length - 1; i >= keep; i--) {
				output.write(Int32List.fromList([60, 47]), 0, 2);
				Int32List t5615_a = Utf8Encoding.aSCII.getBytesString(open[i].name);
				output.write(t5615_a, 0, t5615_a.length);
				output.write(Int32List.fromList([62]), 0, 1);
				open.removeAt(i);
			}
		}
		ArrayBufferWriter output = ArrayBufferWriter.ofInt(1024);
		LayeredDocumentSvgElement root = part_.root;
		output.write(this._still, root.start, root.tagEnd - root.start);
		List<LayeredDocumentSvgElement> open = <LayeredDocumentSvgElement>[];
		List<(LayeredDocumentSvgElement, List<LayeredDocumentSvgElement>)> t5616_l = part_.units;
		int t5617_n = t5616_l.length;
		for (int t5618_i = 0; t5618_i < t5617_n; t5618_i++) {
			(LayeredDocumentSvgElement, List<LayeredDocumentSvgElement>) t5619_e = t5616_l[t5618_i];
			LayeredDocumentSvgElement element = t5619_e.$1;
			List<LayeredDocumentSvgElement> groups = t5619_e.$2;
			{
				if ((element!.end <= from) || (element!.start >= to)) {
					continue;
				}
				int common = 0;
				while (((common < open.length) && (common < groups!.length)) && (identical(open[common], groups![common]))) {
					common++;
				}
				close(output, open, common);
				for (int i = common; i < groups!.length; i++) {
					output.write(this._still, groups![i].start, groups![i].tagEnd - groups![i].start);
					open.add(groups![i]);
				}
				clipped(output, element!, from, to);
			}
		}
		close(output, open, 0);
		output.write(Int32List.fromList([60, 47]), 0, 2);
		Int32List t5620_a = Utf8Encoding.aSCII.getBytesString(root.name);
		output.write(t5620_a, 0, t5620_a.length);
		output.write(Int32List.fromList([62]), 0, 1);
		int t5624_p = output.writtenSpan;
		Int32List t5621_a = output.Buffer;
		int t5622_o = t5624_p ~/ 67108864;
		int t5623_n = t5624_p % 67108864;
		return Utf8Encoding.uTF8.getStringByteSpan(t5621_a, t5622_o, t5623_n);
	}

	AnimationBox? box(LayeredDocumentPart part_) {
		LayeredDocumentLayer? layer = null;
		(double, double, double, double)? t5626_p = null;
		return ((part_.painter && (((layer = part_.layer) != null) && ((t5626_p = layer!.box) != null))) && layer!.tracks.any((AnimationTrack t) => t.property == 2)) ? (AnimationBox(t5626_p!.$1, t5626_p!.$2, t5626_p!.$3 - t5626_p!.$1, t5626_p!.$4 - t5626_p!.$2)) : null;
	}

	AnimatedShape? shape(LayeredDocumentPart part_) {
		LayeredDocumentSvgElement? find(LayeredDocumentSvgElement element, int start) {
			if (element.start == start) {
				return element;
			}
			if ((start < element.tagEnd) || (start >= element.end)) {
				return null;
			}
			List<LayeredDocumentSvgElement> t5627_l = element.children;
			int t5628_n = t5627_l.length;
			for (int t5629_i = 0; t5629_i < t5628_n; t5629_i++) {
				LayeredDocumentSvgElement child = t5627_l[t5629_i];
				{
					LayeredDocumentSvgElement? found = null;
					if ((found = find(child, start)) != null) {
						return found!;
					}
				}
			}
			return null;
		}
		LayerGeometry? geometry = null;
		if (((!part_.painter) || ((geometry = (part_.layer == null) ? null : part_.layer!.geometry) == null)) || (geometry!.end <= 0)) {
			return null;
		}
		LayeredDocumentSvgElement? shape = null;
		List<(LayeredDocumentSvgElement, List<LayeredDocumentSvgElement>)> t5632_l = part_.units;
		int t5633_n = t5632_l.length;
		for (int t5634_i = 0; t5634_i < t5633_n; t5634_i++) {
			(LayeredDocumentSvgElement, List<LayeredDocumentSvgElement>) t5635_e = t5632_l[t5634_i];
			LayeredDocumentSvgElement element = t5635_e.$1;
			{
				shape = shape ?? find(element!, geometry!.tagStart);
			}
		}
		if (shape == null) {
			return null;
		}
		Affine m = geometry!.toRoot;
		int end = math.max(shape!.end, geometry!.end);
		return AnimatedShape(this.partSvgLayeredDocumentPartIntInt(part_, 0, shape!.start), this.partSvgLayeredDocumentPartIntInt(part_, shape!.start, shape!.end), this.partSvgLayeredDocumentPartIntInt(part_, shape!.end, end), this.partSvgLayeredDocumentPartIntInt(part_, end, 2147483647), geometry!.name, geometry!.outline, AnimationMatrix(m.a, m.b, m.c, m.d, m.e, m.f));
	}

	List<LayeredDocumentPart> cut(LayeredDocumentSvgElement root) {
		List<LayeredDocumentPart> parts = <LayeredDocumentPart>[LayeredDocumentPart("base", null, root, -1)];
		int statics = 0;
		void walk(LayeredDocumentSvgElement group, List<LayeredDocumentSvgElement> groups) {
			List<LayeredDocumentSvgElement> t5636_l = group.children;
			int t5637_n = t5636_l.length;
			for (int t5638_i = 0; t5638_i < t5637_n; t5638_i++) {
				LayeredDocumentSvgElement child = t5636_l[t5638_i];
				{
					int owner = this.owner(child);
					if ((owner < 0) && this.containsSpan(child)) {
						walk(child, <LayeredDocumentSvgElement>[...groups, child]);
						continue;
					}
					LayeredDocumentPart current = parts[parts.length - 1];
					LayeredDocumentLayer? layer = (owner < 0) ? null : this.layers[owner];
					if ((layer == null) && child.drawsNothing) {
						current.units.add((child, groups));
					} else if (layer == current.layer) {
						current.units.add((child, groups));
					} else {
						String id = (layer == null) ? "static:${(statics++).toString()}" : layer!.id;
						LayeredDocumentPart part_ = LayeredDocumentPart(id, layer, root, parts.length - 1);
						part_.units.add((child, groups));
						parts.add(part_);
					}
				}
			}
		}
		walk(root, <LayeredDocumentSvgElement>[]);
		List<LayeredDocumentLayer> t5639_l = this.layers;
		int t5640_n = t5639_l.length;
		for (int t5641_i = 0; t5641_i < t5640_n; t5641_i++) {
			LayeredDocumentLayer layer = t5639_l[t5641_i];
			{
				LayerGeometry? geometry = null;
				LayeredDocumentPart? painter = ((geometry = layer.geometry) != null) ? ListMembers.find<LayeredDocumentPart>(parts, (LayeredDocumentPart p) => (p.layer == layer) && p.units.any(((LayeredDocumentSvgElement, List<LayeredDocumentSvgElement>) u) => (u.$1.start <= geometry!.tagStart) && (geometry!.tagStart < u.$1.end))) : null;
				painter = painter ?? ListMembers.find<LayeredDocumentPart>(parts, (LayeredDocumentPart p) => p.layer == layer);
				painter!.painter = true;
			}
		}
		return parts;
	}

	int owner(LayeredDocumentSvgElement element) {
		int i = this.lastSpanFrom(element.start);
		return ((i >= 0) && (element.end <= this._spans[i].end)) ? this._spanOwners[i] : (-1);
	}

	bool containsSpan(LayeredDocumentSvgElement element) {
		int i = this.lastSpanFrom(element.end - 1);
		return (i >= 0) && (this._spans[i].start >= element.tagEnd);
	}

	int lastSpanFrom(int place) {
		int low = 0;
		int high = this._spans.length - 1;
		int found = -1;
		while (low <= high) {
			int middle = (low + high) ~/ 2;
			if (this._spans[middle].start <= place) {
				found = middle;
				low = middle + 1;
			} else {
				high = middle - 1;
			}
		}
		return found;
	}

	String manifest(String? baseText, List<String>? layerTexts, List<AnimatedSvg?>? others) {
		ArrayBufferWriter buffer = ArrayBufferWriter.ofInt(4096);
		Utf8JsonWriter json = Utf8JsonWriter.ofArrayBufferWriterJsonWriterOptions(buffer, (baseText != null) ? LayeredDocument.CompactJson : LayeredDocument.IndentedJson);
		try {
			this.writeManifest(json, baseText, layerTexts, "", others);
		} finally {
			json.dispose();
		}
		int t5647_p = buffer.writtenSpan;
		Int32List t5644_a = buffer.Buffer;
		int t5645_o = t5647_p ~/ 67108864;
		int t5646_n = t5647_p % 67108864;
		return Utf8Encoding.uTF8.getStringByteSpan(t5644_a, t5645_o, t5646_n);
	}

	void writeManifest(Utf8JsonWriter json, String? baseText, List<String>? layerTexts, String folder, List<AnimatedSvg?>? others) {
		bool bundle = baseText != null;
		json.writeStartObject();
		json.writeNumberStringInt("version", 1);
		if (bundle) {
			json.writeString("svgText", baseText);
		} else {
			json.writeString("svg", "${folder}base.svg");
		}
		json.writeStartArrayString("viewBox");
		json.writeNumberValueDouble(this.viewBox.$1);
		json.writeNumberValueDouble(this.viewBox.$2);
		json.writeNumberValueDouble(this.viewBox.$3);
		json.writeNumberValueDouble(this.viewBox.$4);
		json.writeEndArray();
		json.writeString("fontFamily", this.fontFamily);
		json.writeNumberStringDouble("duration", LayeredDocument.seconds(this.animation.duration));
		json.writeBoolean("autoplay", this.autoplay);
		json.writeBoolean("loop", this.animation.loop);
		json.writeNumberStringDouble("hold", LayeredDocument.seconds(this.animation.hold));
		json.writeNumberStringDouble("intro", LayeredDocument.seconds(this.animation.intro));
		json.writeStartArrayString("steps");
		List<AnimationStep> t5648_l = this.animation.steps;
		int t5649_n = t5648_l.length;
		for (int t5650_i = 0; t5650_i < t5649_n; t5650_i++) {
			AnimationStep step = t5648_l[t5650_i];
			{
				json.writeStartObject();
				json.writeNumberStringDouble("begin", LayeredDocument.seconds(step.begin));
				json.writeNumberStringDouble("end", LayeredDocument.seconds(step.end));
				json.writeString("label", step.label);
				LayeredDocument.nullableString(json, "from", step.from);
				LayeredDocument.nullableString(json, "to", step.to);
				json.writeEndObject();
			}
		}
		json.writeEndArray();
		json.writeStartObjectString("names");
		List<(String, String)> t5651_l = this._names;
		int t5652_n = t5651_l.length;
		for (int t5653_i = 0; t5653_i < t5652_n; t5653_i++) {
			(String, String) t5654_e = t5651_l[t5653_i];
			String id = t5654_e.$1;
			String label = t5654_e.$2;
			{
				json.writeString(id!, label!);
			}
		}
		json.writeEndObject();
		json.writeStartArrayString("layers");
		List<LayeredDocumentPart> t5655_l = this.parts;
		int t5656_n = t5655_l.length;
		for (int t5657_i = 0; t5657_i < t5656_n; t5657_i++) {
			LayeredDocumentPart part_ = t5655_l[t5657_i];
			{
				if (part_.index >= 0) {
					LayeredDocument.writeLayer(json, part_, (layerTexts == null) ? null : layerTexts![part_.index], folder);
				}
			}
		}
		json.writeEndArray();
		json.writeStartArrayString("tracks");
		List<(LayeredDocumentLayer, AnimationTrack)> t5658_l = this.tracks;
		int t5659_n = t5658_l.length;
		for (int t5660_i = 0; t5660_i < t5659_n; t5660_i++) {
			(LayeredDocumentLayer, AnimationTrack) t5661_e = t5658_l[t5660_i];
			LayeredDocumentLayer layer = t5661_e.$1;
			AnimationTrack track = t5661_e.$2;
			{
				LayeredDocument.writeTrack(json, layer!, track!);
			}
		}
		json.writeEndArray();
		if (this.view.length > 0) {
			this.writeView(json);
		}
		if (this.model.endings.length > 0) {
			this.writeEndings(json, bundle, others);
		}
		json.writeEndObject();
	}

	void writeEndings(Utf8JsonWriter json, bool bundle, List<AnimatedSvg?>? others) {
		json.writeNumberStringInt("ending", this.model.playing);
		json.writeStartArrayString("endings");
		for (int i = 0; i < this.model.endings.length; i++) {
			AnimationEnding ending = this.model.endings[i];
			json.writeStartObject();
			json.writeString("name", ending.name);
			int? t5662_p;
			LayeredDocument.nullableString(json, "as", ((t5662_p = ending.role) != null) ? AnimationRoles.name(t5662_p!) : null);
			json.writeNumberStringDouble("begin", LayeredDocument.seconds(ending.begin));
			AnimatedSvg? other = null;
			if (((others != null) && (i < others!.length)) && ((other = others![i]) != null)) {
				json.writePropertyName("manifest");
				other!.writeManifest(json, bundle, "ending-${i.toString()}/");
			}
			json.writeEndObject();
		}
		json.writeEndArray();
	}

	static void writeLayer(Utf8JsonWriter json, LayeredDocumentPart part_, String? text, String folder) {
		json.writeStartObject();
		json.writeString("id", part_.id);
		json.writeNumberStringInt("index", part_.index);
		if (text != null) {
			json.writeString("svgText", text!);
		} else {
			json.writeString("svg", "${folder}${part_.fileName}");
		}
		LayeredDocumentLayer? layer = null;
		if ((!part_.painter) || ((layer = part_.layer) == null)) {
			json.writeEndObject();
			return;
		}
		LayerGeometry? geometry = null;
		String? path = null;
		if (((geometry = layer!.geometry) != null) && ((path = PathData.transform(geometry!.outline, geometry!.toRoot)) != null)) {
			json.writeString("path", path!);
			String? fill = null;
			if ((geometry!.name != "line") && ((fill = LayeredDocument.color(geometry!.fill, geometry!.fillOpacity)) != null)) {
				json.writeString("fill", fill!);
			}
			String? stroke = null;
			if ((stroke = LayeredDocument.color(geometry!.stroke, geometry!.strokeOpacity)) != null) {
				json.writeString("stroke", stroke!);
			}
			json.writeNumberStringDouble("strokeWidth", geometry!.strokeWidth);
			Float64List? dashes = null;
			if ((dashes = geometry!.dashes) != null) {
				json.writePropertyName("dash");
				LayeredDocument.dash(json, dashes!, geometry!.dashOffset);
			}
		}
		(double, double)? t5670_p;
		if (((t5670_p = layer!.center) != null) && layer!.tracks.any((AnimationTrack t) => t.property == 2)) {
			json.writeStartArrayString("center");
			json.writeNumberValueDouble(t5670_p!.$1);
			json.writeNumberValueDouble(t5670_p!.$2);
			json.writeEndArray();
		}
		json.writeEndObject();
	}

	static void writeTrack(Utf8JsonWriter json, LayeredDocumentLayer layer, AnimationTrack track) {
		json.writeStartObject();
		json.writeString("layer", layer.id);
		json.writeString("property", LayeredDocument.propertyName(track.property));
		AnimationTravel? travel = null;
		if ((travel = track.travel) != null) {
			json.writeNumberStringDouble("begin", LayeredDocument.seconds(travel!.begin));
			json.writeNumberStringDouble("dur", LayeredDocument.seconds(travel!.duration));
			LayeredDocument.easeUtf8JsonWriterAnimationEase(json, travel!.ease);
			if (LayeredDocument.reverses(track, layer)) {
				json.writeBoolean("reverse", true);
			}
			AnimationDot? dot = null;
			if ((dot = travel!.dot) != null) {
				json.writeStartObjectString("dot");
				json.writeNumberStringDouble("r", dot!.radius);
				json.writeString("fill", dot!.fill ?? layer.strokeColor);
				json.writeEndObject();
			}
			AnimationHighlight? highlight = null;
			if ((highlight = travel!.highlight) != null) {
				json.writeStartObjectString("highlight");
				json.writeNumberStringDouble("width", highlight!.width);
				json.writeNumberStringDouble("opacity", highlight!.opacity);
				json.writeNumberStringDouble("until", LayeredDocument.seconds(highlight!.until));
				json.writeEndObject();
			}
		} else {
			json.writeStartArrayString("keys");
			for (int i = 0; i < track.keyframes.length; i++) {
				AnimationKeyframe key = track.keyframes[i];
				json.writeStartObject();
				json.writeNumberStringDouble("t", LayeredDocument.seconds(key.at));
				json.writePropertyName("v");
				LayeredDocument.value(json, layer, track.property, key.value);
				if (i > 0) {
					LayeredDocument.easeUtf8JsonWriterAnimationEase(json, key.ease);
				}
				json.writeEndObject();
			}
			json.writeEndArray();
		}
		json.writeEndObject();
	}

	void writeView(Utf8JsonWriter json) {
		json.writeStartObjectString("view");
		json.writeStartArrayString("keys");
		for (int i = 0; i < this.view.length; i++) {
			ViewKey key = this.view[i];
			json.writeStartObject();
			json.writeNumberStringDouble("t", LayeredDocument.seconds(key.at));
			json.writeStartArrayString("v");
			json.writeNumberValueDouble(key.x);
			json.writeNumberValueDouble(key.y);
			json.writeNumberValueDouble(key.scale);
			json.writeEndArray();
			if (i > 0) {
				LayeredDocument.easeUtf8JsonWriterAnimationEase(json, key.ease);
			}
			json.writeEndObject();
		}
		json.writeEndArray();
		json.writeEndObject();
	}

	static void value(Utf8JsonWriter json, LayeredDocumentLayer layer, int property, AnimationValue value) {
		AnimationNumber? number = null;
		AnimationPoint? point = null;
		AnimationColor? color = null;
		AnimationDash? dash = null;
		AnimationValue t5674_s = value;
		if ((number = t5674_s is AnimationNumber ? t5674_s as AnimationNumber : null) != null) {
			json.writeNumberValueDouble(number!.value);
		} else if ((point = t5674_s is AnimationPoint ? t5674_s as AnimationPoint : null) != null) {
			json.writeStartArray();
			json.writeNumberValueDouble(point!.x);
			json.writeNumberValueDouble(point!.y);
			json.writeEndArray();
		} else if ((color = t5674_s is AnimationColor ? t5674_s as AnimationColor : null) != null) {
			json.writeStringValue(color!.isInherit ? layer.ownColor(property) : color!.value);
		} else if ((dash = t5674_s is AnimationDash ? t5674_s as AnimationDash : null) != null) {
			LayeredDocument.dash(json, dash!.pattern, dash!.offset);
		}
	}

	static void dash(Utf8JsonWriter json, List<double> pattern, double offset) {
		json.writeStartObject();
		json.writeStartArrayString("pattern");
		List<double> t5675_l = pattern;
		int t5676_n = t5675_l.length;
		for (int t5677_i = 0; t5677_i < t5676_n; t5677_i++) {
			double length = t5675_l[t5677_i];
			{
				json.writeNumberValueDouble(length);
			}
		}
		json.writeEndArray();
		json.writeNumberStringDouble("offset", offset);
		json.writeEndObject();
	}

	static void easeUtf8JsonWriterAnimationEase(Utf8JsonWriter json, AnimationEase ease) {
		json.writeStartArrayString("ease");
		json.writeNumberValueDouble(ease.x1);
		json.writeNumberValueDouble(ease.y1);
		json.writeNumberValueDouble(ease.x2);
		json.writeNumberValueDouble(ease.y2);
		json.writeEndArray();
	}

	static void nullableString(Utf8JsonWriter json, String name, String? value) {
		if (value == null) {
			json.writeNull(name);
		} else {
			json.writeString(name, value!);
		}
	}

	static String propertyName(int property) {
		return (property == 0) ? "opacity" : ((property == 1) ? "translate" : ((property == 2) ? "scale" : ((property == 3) ? "fill" : ((property == 4) ? "stroke" : ((property == 5) ? "stroke-width" : ((property == 6) ? "dash" : ((property == 7) ? "travel" : (throw StateError("The manifest has no ${(property == 0) ? "Opacity" : ((property == 1) ? "Translate" : ((property == 2) ? "Scale" : ((property == 3) ? "Fill" : ((property == 4) ? "Stroke" : ((property == 5) ? "StrokeWidth" : ((property == 6) ? "Dash" : ((property == 7) ? "Travel" : ((property == 8) ? "Role" : ((property == 9) ? "Badge" : ((property == 10) ? "Count" : ((property == 11) ? "Meter" : ((property == 12) ? "Focus" : ((property == 13) ? "Callout" : ((property == 14) ? "Group" : ((property == 15) ? "Because" : ((property == 16) ? "Cut" : ((property == 17) ? "Ghost" : ((property == 18) ? "Replicas" : ((property == 19) ? "Note" : ((property == 20) ? "Sweep" : ((property == 21) ? "Move" : ((property == 22) ? "Value" : ((property == 23) ? "Text" : ((property == 24) ? "Caret" : NumberFormat.toDecimal(property, 0)))))))))))))))))))))))))} track: AnimationStates lowers it to opacity and stroke tracks.")))))))));
	}

	static double seconds(TimeSpan time) {
		return (time.ticks.toDouble()) / 10000000.0;
	}

	static bool reverses(AnimationTrack track, LayeredDocumentLayer layer) {
		List<AnimationElement> t5678_l = track.reversed;
		int t5679_n = t5678_l.length;
		for (int t5680_i = 0; t5680_i < t5679_n; t5680_i++) {
			AnimationElement element = t5678_l[t5680_i];
			{
				if (element.id == layer.id) {
					return true;
				}
			}
		}
		return false;
	}

	static String stateName(AnimationScope scope, StateOverlay overlay) {
		int t5681_p;
		return ((((t5681_p = overlay.kind) == 7) || (t5681_p == 8)) || (t5681_p == 13)) ? AttentionDrawing.name(scope, overlay) : LayeredDocument.ownerName(scope, overlay.owner);
	}

	static String ownerName(AnimationScope scope, AnimationElement owner) {
		ScopeElement? element = null;
		List<ScopeElement> t5682_l = scope.elements;
		int t5683_n = t5682_l.length;
		for (int t5684_i = 0; t5684_i < t5683_n; t5684_i++) {
			ScopeElement candidate = t5682_l[t5684_i];
			{
				if (candidate.element == owner) {
					element = candidate;
					break;
				}
			}
		}
		if (element == null) {
			return owner.id;
		}
		return (((element!.label.length == 0) && (element!.from != null)) && (element!.to != null)) ? "${scope.labelOf(element!.from!)} \u2192 ${scope.labelOf(element!.to!)}" : element!.label;
	}

	static String? color(Paint paint, double opacity) {
		String text = paint.text;
		if ((text.length != 7) || (text.codeUnitAt(0) != 35)) {
			return null;
		}
		int alpha = MathRound.roundIn(MathClamp.clampDoubleDoubleDouble(paint.alpha * opacity, 0.0, 1.0) * 255.0, 0, 1).toInt();
		return (alpha == 255) ? text : "${text}${NumberFormat.toHex(alpha, 2, false)}";
	}

	static List<(String, String)> names(AnimationScope scope, DiagramAnimation animation, Map<String, LayeredDocumentLayer> layers, AnimationStates? states, AnimationMessages? messages) {
		String labelFn(String id) => scope.labelOf(id);
		Set<String> wanted = Set.of(<String>[...(layers.keys)]);
		List<AnimationStep> t5685_l = animation.steps;
		int t5686_n = t5685_l.length;
		for (int t5687_i = 0; t5687_i < t5686_n; t5687_i++) {
			AnimationStep step = t5685_l[t5687_i];
			{
				if (step.from != null) {
					wanted.add(step.from!);
				}
				if (step.to != null) {
					wanted.add(step.to!);
				}
			}
		}
		List<(String, String)> names = <(String, String)>[];
		List<ScopeElement> t5688_l = scope.elements;
		int t5689_n = t5688_l.length;
		for (int t5690_i = 0; t5690_i < t5689_n; t5690_i++) {
			ScopeElement element = t5688_l[t5690_i];
			{
				String id = element.element.id;
				if (!wanted.remove(id)) {
					continue;
				}
				String label = (((element.label.length == 0) && (element.from != null)) && (element.to != null)) ? "${labelFn(element.from!)} \u2192 ${labelFn(element.to!)}" : element.label;
				names.add((id, label));
			}
		}
		List<ScopeFollower> t5691_l = scope.followers;
		int t5692_n = t5691_l.length;
		for (int t5693_i = 0; t5693_i < t5692_n; t5693_i++) {
			ScopeFollower follower = t5691_l[t5693_i];
			{
				if (wanted.remove(follower.element.id)) {
					names.add((follower.element.id, follower.leader.label));
				}
			}
		}
		List<ScopeElement> t5694_l = scope.layers;
		int t5695_n = t5694_l.length;
		for (int t5696_i = 0; t5696_i < t5695_n; t5696_i++) {
			ScopeElement layer = t5694_l[t5696_i];
			{
				if (wanted.remove(layer.element.id)) {
					names.add((layer.element.id, layer.label));
				}
			}
		}
		List<StateOverlay> t5697_l = (states == null) ? (<StateOverlay>[]) : states!.overlays;
		int t5698_n = t5697_l.length;
		for (int t5699_i = 0; t5699_i < t5698_n; t5699_i++) {
			StateOverlay overlay = t5697_l[t5699_i];
			{
				if (wanted.remove(overlay.id)) {
					names.add((overlay.id, LayeredDocument.stateName(scope, overlay)));
				}
			}
		}
		List<MessageOverlay> t5700_l = (messages == null) ? (<MessageOverlay>[]) : messages!.overlays;
		int t5701_n = t5700_l.length;
		for (int t5702_i = 0; t5702_i < t5701_n; t5702_i++) {
			MessageOverlay overlay = t5700_l[t5702_i];
			{
				if (wanted.remove(overlay.id)) {
					names.add((overlay.id, LayeredDocument.ownerName(scope, overlay.owner)));
				}
			}
		}
		List<ScopeElement> t5703_l = (scope.drill == null) ? (<ScopeElement>[]) : scope.drill!.elements(animation);
		int t5704_n = t5703_l.length;
		for (int t5705_i = 0; t5705_i < t5704_n; t5705_i++) {
			ScopeElement level = t5703_l[t5705_i];
			{
				if (wanted.remove(level.element.id)) {
					names.add((level.element.id, level.label));
				}
			}
		}
		List<String> unnamed = List.of(<String>[...wanted]);
		unnamed.sort((String t5706_a, String t5707_b) => StringCompareOrdinal.compareOrdinalStringString(t5706_a, t5707_b));
		List<String> t5708_l = unnamed;
		int t5709_n = t5708_l.length;
		for (int t5710_i = 0; t5710_i < t5709_n; t5710_i++) {
			String id = t5708_l[t5710_i];
			{
				names.add((id, id));
			}
		}
		return names;
	}
}
