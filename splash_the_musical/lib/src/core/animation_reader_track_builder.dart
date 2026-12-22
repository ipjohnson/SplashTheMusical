// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderTrackBuilder {
	late String target;
	int _property = 0;
	late AnimationReaderNode origin;
	late List<AnimationElement> elements;
	final List<TimeSpan> _times = <TimeSpan>[];
	MermaidValue? targetValue = null;
	final List<MermaidValue> keys = <MermaidValue>[];
	MermaidValue? travel = null;

	AnimationReaderTrackBuilder(String target, int property, AnimationReaderNode origin, List<AnimationElement> elements) {
		this.target = target;
		this._property = property;
		this.origin = origin;
		this.elements = elements;
	}

	int get property {
		return this._property;
	}

	TimeSpan get lastKey {
		return (this._times.length > 0) ? this._times[this._times.length - 1] : TimeSpan.zero;
	}

	MermaidValue? valueAt(TimeSpan at) {
		for (int i = this._times.length - 1; i >= 0; i--) {
			if (TimeSpan.lessThanOrEqual(this._times[i], at)) {
				return this.keys[i].getItem("value");
			}
		}
		return null;
	}

	void set(TimeSpan at, MermaidValue value, String? ease) {
		for (int i = this._times.length - 1; i >= 0; i--) {
			if (this._times[i] == at) {
				this._times.removeAt(i);
				this.keys.removeAt(i);
			}
		}
		this.key(at, value, ease);
	}

	void key(TimeSpan at, MermaidValue value, String? ease) {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		entries["at"] = AnimationReader.time(at);
		entries["value"] = value;
		if (ease != null) {
			entries["ease"] = MermaidValue.fromString(ease!);
		}
		int index = this._times.length;
		while ((index > 0) && TimeSpan.greaterThan(this._times[index - 1], at)) {
			index--;
		}
		this._times.insert(index, at);
		this.keys.insert(index, MermaidValue.fromEntries(entries));
	}

	AnimationReaderGeneratedTrack? toTrack() {
		if ((this.travel == null) && (this.keys.length == 0)) {
			return null;
		}
		Map<String, MermaidValue> t4730_new = <String, MermaidValue>{};
		t4730_new["target"] = this.targetValue ?? MermaidValue.fromString(this.target);
		t4730_new[AnimationReader.PropertyNames[this._property]!] = this.travel ?? MermaidValue.fromItems(this.keys);
		MermaidValue track = MermaidValue.fromEntries(t4730_new);
		return AnimationReaderGeneratedTrack(AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(track, this.origin.span, this.origin.path, YamlSpan()), this._property, this.elements);
	}
}
