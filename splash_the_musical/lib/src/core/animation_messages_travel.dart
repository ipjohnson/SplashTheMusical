// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationMessagesTravel {
	late AnimationTrack _track;
	late AnimationTravel travel;
	late AnimationElement link;
	late AnimationTarget target;
	late String path;
	late PathSampler sampler;
	late TimeSpan duration;
	late List<AnimationTrack> tracks;
	late List<MessageOverlay> overlays;
	late String Function(AnimationElement, String) name;
	bool _reverse = false;
	double _length = 0.0;
	TimeSpan _begin = TimeSpan();
	TimeSpan _end = TimeSpan();

	AnimationMessagesTravel(AnimationTrack track, AnimationTravel travel, AnimationElement link, AnimationTarget target, String path, PathSampler sampler, TimeSpan duration, List<AnimationTrack> tracks, List<MessageOverlay> overlays, String Function(AnimationElement, String) name) {
		this._track = track;
		this.travel = travel;
		this.link = link;
		this.target = target;
		this.path = path;
		this.sampler = sampler;
		this.duration = duration;
		this.tracks = tracks;
		this.overlays = overlays;
		this.name = name;
		this._reverse = AnimationMessages.holds(track.reversed, link);
		this._length = sampler.totalLength;
		this._begin = travel.begin;
		this._end = TimeSpan.addition(travel.begin, travel.duration);
	}

	double get cover {
		return this._length.ceilToDouble() + 1.0;
	}

	String get directed {
		return this._reverse ? (PathData.reverse(this.path) ?? this.path) : this.path;
	}

	double get reach {
		int t3229_s;
		return ((t3229_s = this.travel.ends) == 1) ? 0.5 : ((t3229_s == 2) ? 0.7 : 1.0);
	}

	void lower() {
		int? t3230_p;
		if ((t3230_p = this.travel.link) != null) {
			this.lowerLink(t3230_p!);
		}
		AnimationHighlight? highlight = null;
		if ((highlight = this.travel.highlight) != null) {
			this.lowerTrail(highlight!);
		}
		int? t3232_p;
		if ((t3232_p = this.travel.stream) != null) {
			this.lowerStream(t3232_p!);
		}
		if (((this.travel.token != null) || (this.travel.becomes != null)) || (this.travel.dot != null)) {
			this.lowerTokens();
		}
	}

	void lowerLink(int change) {
		MessageOverlay t3233_new = MessageOverlay(this.name(this.link, "draw"), this.link, 3);
		t3233_new.path = this.directed;
		t3233_new.width = (this.target.strokeWidth > 0.0) ? this.target.strokeWidth : 1.0;
		t3233_new.stroke = this.target.stroke;
		MessageOverlay overlay = this.add(t3233_new);
		double cover = this.cover;
		this.keys(overlay, 0, this.shown(this._begin, this._end));
		(double, double) t3234_t = (change == 0) ? (cover, 0.0) : (0.0, cover);
		double from = t3234_t.$1;
		double to = t3234_t.$2;
		this.keys(overlay, 6, <AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(this._begin, AnimationMessagesTravel.dash(cover, from), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(this._end, AnimationMessagesTravel.dash(cover, to), this.travel.ease)]);
		List<AnimationKeyframe> linkKeys = (change == 0) ? (<AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(AnimationMessagesTravel.later(TimeSpan.subtraction(this._end, AnimationMessages.Step), this._begin), AnimationMessagesTravel.number(0.0), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(this._end, AnimationMessagesTravel.number(1.0), AnimationEase.linear)]) : (<AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(this._begin, AnimationMessagesTravel.number(1.0), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.addition(this._begin, AnimationMessages.Step), AnimationMessagesTravel.number(0.0), AnimationEase.linear)]);
		this.tracks.add(AnimationMessagesTravel.track(this._track.target, this.link, 0, linkKeys));
	}

	void lowerTrail(AnimationHighlight highlight) {
		AnimationToken? carried = this.travel.token ?? this.travel.becomes;
		MessageOverlay t3235_new = MessageOverlay(this.name(this.link, "trail"), this.link, 1);
		t3235_new.path = this.directed;
		t3235_new.width = highlight.width;
		t3235_new.opacity = highlight.opacity;
		t3235_new.stroke = this.target.stroke;
		t3235_new.token = AnimationToken("", (carried == null) ? null : carried!.role);
		MessageOverlay overlay = this.add(t3235_new);
		double cover = this.cover;
		this.keys(overlay, 0, this.shown(this._begin, highlight.until));
		List<(TimeSpan, double)> motion = this.motion();
		List<AnimationKeyframe> dashes = <AnimationKeyframe>[];
		List<(TimeSpan, double)> t3236_l = motion;
		int t3237_n = t3236_l.length;
		for (int t3238_i = 0; t3238_i < t3237_n; t3238_i++) {
			(TimeSpan, double) t3239_e = t3236_l[t3238_i];
			TimeSpan at = t3239_e.$1;
			double along = t3239_e.$2;
			{
				dashes.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(at, AnimationMessagesTravel.dash(cover, cover - along), AnimationEase.linear));
			}
		}
		this.keys(overlay, 6, dashes);
	}

	void lowerStream(int rate) {
		MessageOverlay t3240_new = MessageOverlay(this.name(this.link, "stream"), this.link, 2);
		t3240_new.path = this.directed;
		t3240_new.width = 4.0;
		t3240_new.stroke = this.target.stroke;
		MessageOverlay overlay = this.add(t3240_new);
		double spacing = AnimationMessagesTravel.spacing(rate);
		List<AnimationKeyframe> keys = TimeSpan.greaterThan(this._begin, TimeSpan.zero) ? this.shown(this._begin, this._end) : (TimeSpan.lessThanOrEqual(TimeSpan.addition(this._end, AnimationMessages.Step), this.duration) ? (<AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(this._end, AnimationMessagesTravel.number(1.0), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.addition(this._end, AnimationMessages.Step), AnimationMessagesTravel.number(0.0), AnimationEase.linear)]) : (<AnimationKeyframe>[]));
		if (keys.length > 0) {
			this.keys(overlay, 0, keys);
		}
		Float64List pattern = Float64List.fromList([4.0, spacing - 4.0]);
		this.keys(overlay, 6, <AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(this._begin, AnimationDash(pattern, 0.0), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(this._end, AnimationDash(pattern, -MathRound.roundDoubleInt(60.0 * this.travel.duration.totalSeconds, 3)), AnimationEase.linear)]);
	}

	void lowerTokens() {
		(double, double) t3241_t = this.at(0.0);
		double start_1 = t3241_t.$1;
		double start_2 = t3241_t.$2;
		List<(TimeSpan, double)> motion = this.motion();
		(TimeSpan, double) t3242_t = motion[motion.length - 1];
		TimeSpan arrived_1 = t3242_t.$1;
		double arrived_2 = t3242_t.$2;
		List<AnimationKeyframe> translate = <AnimationKeyframe>[];
		List<(TimeSpan, double)> t3243_l = motion;
		int t3244_n = t3243_l.length;
		for (int t3245_i = 0; t3245_i < t3244_n; t3245_i++) {
			(TimeSpan, double) t3246_e = t3243_l[t3245_i];
			TimeSpan at = t3246_e.$1;
			double along = t3246_e.$2;
			{
				translate.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(at, AnimationMessagesTravel.offset(this.at(along), (start_1, start_2)), AnimationEase.linear));
			}
		}
		TimeSpan fallen = AnimationMessagesTravel.later(TimeSpan.addition(this._begin, AnimationMessagesTravel.scale(this.travel.duration, 0.75)), TimeSpan.addition(arrived_1, AnimationMessages.Step));
		List<AnimationKeyframe> ending(TimeSpan shown) {
			int t3247_s;
			return ((t3247_s = this.travel.ends) == 1) ? (<AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(AnimationMessagesTravel.later(arrived_1, shown), AnimationMessagesTravel.number(1.0), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(fallen, AnimationMessagesTravel.number(0.0), AnimationEase.easeIn)]) : ((t3247_s == 2) ? this.hidden(AnimationMessagesTravel.later((this.travel.highlight == null) ? this._end : this.travel.highlight!.until, shown)) : (<AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(AnimationMessagesTravel.later(TimeSpan.subtraction(this._end, AnimationMessages.Step), shown), AnimationMessagesTravel.number(1.0), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(this._end, AnimationMessagesTravel.number(0.0), AnimationEase.linear)]));
		}
		if (this.travel.ends == 1) {
			AnimationPoint dropped = AnimationMessagesTravel.offset(this.at(arrived_2), (start_1, start_2));
			translate.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(fallen, AnimationPoint(dropped.x, dropped.y + 10.0), AnimationEase.easeIn));
		}
		AnimationToken first = this.travel.token ?? (AnimationToken("", null));
		TimeSpan middle = TimeSpan.addition(this._begin, AnimationMessagesTravel.scale(this.travel.duration, 0.5));
		MessageOverlay token = this.add(this.tokenOverlay(first, (start_1, start_2)));
		List<AnimationKeyframe> keys = this.shown(this._begin, null);
		listAddRange(keys, (this.travel.becomes == null) ? ending(TimeSpan.addition(this._begin, AnimationMessages.Step)) : this.hidden(middle));
		this.keys(token, 0, keys);
		this.keys(token, 1, translate);
		AnimationToken? becomes = null;
		if ((becomes = this.travel.becomes) != null) {
			MessageOverlay after = this.add(this.tokenOverlay(becomes!, (start_1, start_2)));
			List<AnimationKeyframe> shown = <AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(middle, AnimationMessagesTravel.number(0.0), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.addition(middle, AnimationMessages.Step), AnimationMessagesTravel.number(1.0), AnimationEase.linear)];
			listAddRange(shown, ending(TimeSpan.addition(middle, AnimationMessages.Step)));
			this.keys(after, 0, shown);
			this.keys(after, 1, translate);
		}
	}

	MessageOverlay tokenOverlay(AnimationToken token, (double, double) start) {
		MessageOverlay t3249_new = MessageOverlay(this.name(this.link, "token"), this.link, 0);
		t3249_new.token = token;
		t3249_new.radius = (this.travel.dot == null) ? AnimationDot.default_.radius : this.travel.dot!.radius;
		t3249_new.fill = (this.travel.dot == null) ? null : this.travel.dot!.fill;
		t3249_new.start = start;
		t3249_new.stroke = this.target.stroke;
		return t3249_new;
	}

	List<(TimeSpan, double)> motion() {
		double reach = this.reach;
		double stop = (reach >= 1.0) ? 1.0 : this.until(reach);
		int count = MathClamp.clampDoubleDoubleDouble(((reach * this._length) / 6.0).ceilToDouble(), 2.0, 64.0).toInt();
		List<(TimeSpan, double)> motion = <(TimeSpan, double)>[];
		for (int k = 0; k <= count; k++) {
			double x = (stop * (k.toDouble())) / (count.toDouble());
			TimeSpan at = ((k == count) && (reach >= 1.0)) ? this._end : TimeSpan.addition(this._begin, AnimationMessagesTravel.scale(this.travel.duration, x));
			motion.add((at, math.min(LayeredDocument.easeAnimationEaseDouble(this.travel.ease, x), reach) * this._length));
		}
		return motion;
	}

	double until(double reach) {
		double low = 0.0;
		double high = 1.0;
		for (int i = 0; i < 48; i++) {
			double middle = (low + high) / 2.0;
			if (LayeredDocument.easeAnimationEaseDouble(this.travel.ease, middle) < reach) {
				low = middle;
			} else {
				high = middle;
			}
		}
		return high;
	}

	(double, double) at(double along) {
		PathPoint point = this.sampler.pointAtLength(this._reverse ? (this._length - along) : along)!;
		return (point.x, point.y);
	}

	static AnimationPoint offset((double, double) point, (double, double) start) {
		return AnimationPoint(MathRound.roundDoubleInt(point.$1 - start.$1, 3), MathRound.roundDoubleInt(point.$2 - start.$2, 3));
	}

	MessageOverlay add(MessageOverlay overlay) {
		this.overlays.add(overlay);
		return overlay;
	}

	void keys(MessageOverlay overlay, int property, List<AnimationKeyframe> keys) {
		List<AnimationKeyframe> kept = <AnimationKeyframe>[];
		List<AnimationKeyframe> t3250_l = keys;
		int t3251_n = t3250_l.length;
		for (int t3252_i = 0; t3252_i < t3251_n; t3252_i++) {
			AnimationKeyframe key = t3250_l[t3252_i];
			{
				if ((kept.length > 0) && TimeSpan.lessThanOrEqual(key.at, kept[kept.length - 1].at)) {
					AnimationKeyframe merged = kept[kept.length - 1].copy();
					merged.value = key.value;
					kept[kept.length - 1] = merged;
					continue;
				}
				kept.add(key);
			}
		}
		if (kept.length == 0) {
			return;
		}
		this.tracks.add(AnimationMessagesTravel.track(overlay.id, AnimationElement.ofStringAnimationElementKind(overlay.id, 5), property, kept));
	}

	List<AnimationKeyframe> shown(TimeSpan from, TimeSpan? until) {
		List<AnimationKeyframe> keys = <AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(from, AnimationMessagesTravel.number(0.0), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.addition(from, AnimationMessages.Step), AnimationMessagesTravel.number(1.0), AnimationEase.linear)];
		if (until != null) {
			listAddRange(keys, this.hidden(AnimationMessagesTravel.later(until!, TimeSpan.addition(from, AnimationMessages.Step))));
		}
		return keys;
	}

	List<AnimationKeyframe> hidden(TimeSpan at) {
		return TimeSpan.lessThanOrEqual(TimeSpan.addition(at, AnimationMessages.Step), this.duration) ? (<AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(at, AnimationMessagesTravel.number(1.0), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.addition(at, AnimationMessages.Step), AnimationMessagesTravel.number(0.0), AnimationEase.linear)]) : (<AnimationKeyframe>[]);
	}

	static TimeSpan later(TimeSpan a, TimeSpan b) {
		return TimeSpan.greaterThan(a, b) ? a : b;
	}

	static TimeSpan scale(TimeSpan time, double factor) {
		return TimeSpan.fromTicks(MathRound.roundDouble((time.ticks.toDouble()) * factor).toInt());
	}

	static AnimationDash dash(double cover, double offset) {
		return AnimationDash(<double>[cover, cover], MathRound.roundDoubleInt(offset, 3));
	}

	static AnimationNumber number(double value) {
		return AnimationNumber(value);
	}

	static double spacing(int rate) {
		return ((rate == 0) ? 48 : ((rate == 2) ? 12 : 24)).toDouble();
	}

	static AnimationTrack track(String target, AnimationElement element, int property, List<AnimationKeyframe> keys) {
		AnimationTrack t3253_new = AnimationTrack();
		t3253_new.target = target;
		t3253_new.elements = <AnimationElement>[element];
		t3253_new.property = property;
		t3253_new.keyframes = keys;
		t3253_new.begin = keys[0].at;
		t3253_new.end = keys[keys.length - 1].at;
		return t3253_new;
	}
}
