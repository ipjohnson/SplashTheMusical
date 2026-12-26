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
			List<AnimationTrack> t19431_l = (this.played == null) ? (<AnimationTrack>[]) : this.played!.tracks;
			int t19432_n = t19431_l.length;
			for (int t19433_i = 0; t19433_i < t19432_n; t19433_i++) {
				AnimationTrack track = t19431_l[t19433_i];
				{
					AnimationNumber? end = null;
					AnimationValue t19434_p;
					if (((track.property == 0) && (track.keyframes.length > 0)) && ((end = ((t19434_p = track.keyframes[track.keyframes.length - 1].value) is AnimationNumber) ? (t19434_p as AnimationNumber?) : null) != null)) {
						List<AnimationElement> t19435_l = track.elements;
						int t19436_n = t19435_l.length;
						for (int t19437_i = 0; t19437_i < t19436_n; t19437_i++) {
							AnimationElement element = t19435_l[t19437_i];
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
		List<StateOverlay> t19438_l = this.states!.inElementOverlays(MockupAnimation.idOf(node, frame.prefix));
		int t19439_n = t19438_l.length;
		for (int t19440_i = 0; t19440_i < t19439_n; t19440_i++) {
			StateOverlay overlay = t19438_l[t19440_i];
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
			List<StateOverlay> t19441_l = overlays;
			int t19442_n = t19441_l.length;
			for (int t19443_i = 0; t19443_i < t19442_n; t19443_i++) {
				StateOverlay overlay = t19441_l[t19443_i];
				{
					if ((overlay.kind == 15) && ((end == null) || overlay.shownAtEnd)) {
						end = overlay.text;
					}
				}
			}
			Int32List t19444_a = Int32List.fromList([15, 16]);
			int t19445_o = 0;
			int t19446_n = 2;
			for (int t19447_i = 0; t19447_i < t19446_n; t19447_i++) {
				int kind = t19444_a[t19445_o + t19447_i];
				{
					List<StateOverlay> t19448_l = overlays;
					int t19449_n = t19448_l.length;
					for (int t19450_i = 0; t19450_i < t19449_n; t19450_i++) {
						StateOverlay overlay = t19448_l[t19450_i];
						{
							if ((overlay.kind != kind) || (!this.states!.shows(overlay))) {
								continue;
							}
							String t19452_c;
							if (kind == 15) {
								t19452_c = overlay.text;
							} else {
								int t19451_s = math.min(overlay.characters, (end ?? "").length);
								t19452_c = (end ?? "").substring(0, t19451_s);
							}
							String text = t19452_c;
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
				AttentionPlace? t19453_p = null;
				if (this.states!.drawsString(id) && ((t19453_p = MockupAnimation.place(layout, AnimationElement.ofStringAnimationElementKind(id, 0))) != null)) {
					if (!started) {
						this.svg.startElementString("g");
						this.svg.writeAttributeStringString("class", "stm-states");
						started = true;
					}
					ShapeBounds box = t19453_p!.box;
					this.states!.writeOn(this.svg, id, (box.minX + box.maxX) / 2.0, (box.minY + box.maxY) / 2.0, box.maxX - box.minX, box.maxY - box.minY);
				}
			}
			List<MockupNode> t19454_l = node.children;
			int t19455_n = t19454_l.length;
			for (int t19456_i = 0; t19456_i < t19455_n; t19456_i++) {
				MockupNode child = t19454_l[t19456_i];
				{
					write(child, prefix);
				}
			}
		}
		List<MockupFrame> t19457_l = frames;
		int t19458_n = t19457_l.length;
		for (int t19459_i = 0; t19459_i < t19458_n; t19459_i++) {
			MockupFrame frame = t19457_l[t19459_i];
			{
				write(frame.root, frame.prefix);
			}
		}
		if (started) {
			this.svg.endElement();
		}
	}
}
