// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupSketch implements IMockupSketch {
	late HandDrawn handDrawn;
	Uint16List _outline = Uint16List(256);

	MockupSketch(HandDrawn handDrawn) {
		this.handDrawn = handDrawn;
	}

	static MockupSketch? for_(DiagramRenderContext context) {
		HandDrawn? handDrawn = null;
		return ((handDrawn = HandDrawn.for_(context.config, context)) != null) ? (MockupSketch(handDrawn!)) : null;
	}

	List<String> outline(MockupOutline outline) {
		return MockupSketch.paths(RoughGenerator.path(this.format(outline), this.options()));
	}

	List<String> line(double x1, double y1, double x2, double y2) {
		return MockupSketch.paths(RoughGenerator.line(x1, y1, x2, y2, this.options()));
	}

	RoughOptions options() {
		RoughOptions t20051_new = this.handDrawn.defaults().copy();
		t20051_new.roughness = 0.7;
		return t20051_new;
	}

	String format(MockupOutline outline) {
		Int32List written = Int32List(1);
		while (!outline.tryFormat(this._outline, 0, this._outline.length, written)) {
			this._outline = Uint16List(this._outline.length * 2);
		}
		return String.fromCharCodes(this._outline, 0, written[0]);
	}

	static List<String> paths(RoughDrawable drawable) {
		RoughOptions o = drawable.options;
		List<String> paths = <String>[];
		List<RoughOpSet> t20052_l = drawable.sets;
		int t20053_n = t20052_l.length;
		for (int t20054_i = 0; t20054_i < t20053_n; t20054_i++) {
			RoughOpSet set = t20052_l[t20054_i];
			{
				paths.add(o.light ? RoughLightPath.format(set, RoughLightPath.straight(drawable, set)) : RoughSvg.opsToPath(set, o.check, o.budget));
			}
		}
		return paths;
	}
}
