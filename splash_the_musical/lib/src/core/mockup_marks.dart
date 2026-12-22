// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupMarks implements IMockupMarks {
	late SvgWriter svg;
	AnimationStylesheet? animation = null;
	StateDrawing? states = null;
	DiagramAnimation? played = null;
	bool all = false;
	Map<String, double>? _ends = null;

	MockupMarks(SvgWriter svg, AnimationStylesheet? animation, StateDrawing? states, DiagramAnimation? played, bool all) {
		this.svg = svg;
		this.animation = animation;
		this.states = states;
		this.played = played;
		this.all = all;
	}

	Map<String, double> get ends {
		if (this._ends == null) {
			this._ends = <String, double>{};
			List<AnimationTrack> t19207_l = (this.played == null) ? (<AnimationTrack>[]) : this.played!.tracks;
			int t19208_n = t19207_l.length;
			for (int t19209_i = 0; t19209_i < t19208_n; t19209_i++) {
				AnimationTrack track = t19207_l[t19209_i];
				{
					AnimationNumber? end = null;
					AnimationValue t19210_p;
					if (((track.property == 0) && (track.keyframes.length > 0)) && ((end = ((t19210_p = track.keyframes[track.keyframes.length - 1].value) is AnimationNumber) ? (t19210_p as AnimationNumber?) : null) != null)) {
						List<AnimationElement> t19211_l = track.elements;
						int t19212_n = t19211_l.length;
						for (int t19213_i = 0; t19213_i < t19212_n; t19213_i++) {
							AnimationElement element = t19211_l[t19213_i];
							{
								this._ends![element.id] = end!.value;
							}
						}
					}
				}
			}
		}
		return this._ends!;
	}

	bool draws(String id) {
		Float64List end = Float64List(1);
		return (dictionaryTryGetValue<String, double>(this.ends, id, end, 0.0)) && (this.all || (end[0] > 0.0));
	}

	String? get pointerId {
		return this.draws("pointer") ? "pointer" : null;
	}

	bool takesText(MockupNode node, MockupFrame frame) {
		if (this.states == null) {
			return false;
		}
		List<StateOverlay> t19214_l = this.states!.inElementOverlays(MockupAnimation.idOf(node, frame.prefix));
		int t19215_n = t19214_l.length;
		for (int t19216_i = 0; t19216_i < t19215_n; t19216_i++) {
			StateOverlay overlay = t19214_l[t19216_i];
			{
				if (overlay.kind == 15) {
					return true;
				}
			}
		}
		return false;
	}

	List<MockupWalkLayer> walk(MockupNode node, MockupFrame frame) {
		String id = MockupAnimation.idOf(node, frame.prefix);
		List<MockupWalkLayer> layers = <MockupWalkLayer>[];
		if (this.states != null) {
			List<StateOverlay> overlays = this.states!.inElementOverlays(id);
			String? end = null;
			List<StateOverlay> t19217_l = overlays;
			int t19218_n = t19217_l.length;
			for (int t19219_i = 0; t19219_i < t19218_n; t19219_i++) {
				StateOverlay overlay = t19217_l[t19219_i];
				{
					if ((overlay.kind == 15) && ((end == null) || overlay.shownAtEnd)) {
						end = overlay.text;
					}
				}
			}
			Int32List t19220_a = Int32List.fromList([15, 16]);
			int t19221_o = 0;
			int t19222_n = 2;
			for (int t19223_i = 0; t19223_i < t19222_n; t19223_i++) {
				int kind = t19220_a[t19221_o + t19223_i];
				{
					List<StateOverlay> t19224_l = overlays;
					int t19225_n = t19224_l.length;
					for (int t19226_i = 0; t19226_i < t19225_n; t19226_i++) {
						StateOverlay overlay = t19224_l[t19226_i];
						{
							if ((overlay.kind != kind) || (!this.states!.shows(overlay))) {
								continue;
							}
							String t19228_c;
							if (kind == 15) {
								t19228_c = overlay.text;
							} else {
								int t19227_s = math.min(overlay.characters, (end ?? "").length);
								t19228_c = (end ?? "").substring(0, t19227_s);
							}
							String text = t19228_c;
							layers.add(MockupWalkLayer.ofStringMockupWalkKindString(overlay.id, (kind == 15) ? 0 : 1, text));
						}
					}
				}
			}
		}
		String ring = MockupWalk.ringId(id);
		if (this.draws(ring)) {
			layers.add(MockupWalkLayer.ofStringMockupWalkKindString(ring, 2, ""));
		}
		return layers;
	}

	bool beginLayer(String id) {
		this.svg.beginLayer(id);
		return AnimationStylesheet.startGroup(this.svg, (this.animation == null) ? null : this.animation!.classOf(id, 0));
	}

	bool begin(MockupNode node, MockupFrame frame) {
		String id = (node.element == null) ? ((frame.state == null) ? "" : frame.state!.frameId) : MockupAnimation.idOf(node, frame.prefix);
		this.svg.beginLayer(id);
		return AnimationStylesheet.startGroup(this.svg, (this.animation == null) ? null : this.animation!.classOf(id, 0));
	}

	void end(bool grouped) {
		AnimationStylesheet.endGroup(this.svg, grouped);
		this.svg.endLayer();
	}

	void finish(MockupLayout layout, List<MockupFrame> frames) {
		if (this.states == null) {
			return;
		}
		bool started = false;
		void write(MockupNode node, String prefix) {
			if (node.box.hidden || (node.run >= 0)) {
				return;
			}
			if (node.element != null) {
				String id = MockupAnimation.idOf(node, prefix);
				AttentionPlace? t19229_p = null;
				if (this.states!.drawsString(id) && ((t19229_p = MockupAnimation.place(layout, AnimationElement.ofStringAnimationElementKind(id, 0))) != null)) {
					if (!started) {
						this.svg.startElementString("g");
						this.svg.writeAttributeStringString("class", "stm-states");
						started = true;
					}
					ShapeBounds box = t19229_p!.box;
					this.states!.writeOn(this.svg, id, (box.minX + box.maxX) / 2.0, (box.minY + box.maxY) / 2.0, box.maxX - box.minX, box.maxY - box.minY);
				}
			}
			List<MockupNode> t19230_l = node.children;
			int t19231_n = t19230_l.length;
			for (int t19232_i = 0; t19232_i < t19231_n; t19232_i++) {
				MockupNode child = t19230_l[t19232_i];
				{
					write(child, prefix);
				}
			}
		}
		List<MockupFrame> t19233_l = frames;
		int t19234_n = t19233_l.length;
		for (int t19235_i = 0; t19235_i < t19234_n; t19235_i++) {
			MockupFrame frame = t19233_l[t19235_i];
			{
				write(frame.root, frame.prefix);
			}
		}
		if (started) {
			this.svg.endElement();
		}
	}
}
