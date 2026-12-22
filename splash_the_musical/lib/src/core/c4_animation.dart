// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class C4Animation {

	static ScopeWords get words {
		return ScopeWords("element", "relation", "element, boundary or relation");
	}

	static AnimationScope scope(C4Document document) {
		C4Db db = C4Db.from(document);
		List<ScopeElement> elements = <ScopeElement>[];
		Map<String, List<String>> members = <String, List<String>>{};
		void member(String? parent, String alias) {
			if (((parent == null) || (parent == "")) || (parent == "global")) {
				return;
			}
			List<List<String>?> list = List<List<String>?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, List<String>>(members, parent!, list, null))) {
				members[parent!] = list[0] = <String>[];
			}
			list[0]!.add(alias);
		}
		Set<String> aliases = <String>{};
		List<C4DbItem> t7508_l = db.shapes;
		int t7509_n = t7508_l.length;
		for (int t7510_i = 0; t7510_i < t7509_n; t7510_i++) {
			C4DbItem shape = t7508_l[t7510_i];
			{
				String alias = shape.stringOf("alias") ?? "";
				aliases.add(alias);
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(alias, 0), alias, C4Animation.label(shape, alias), null, null, <String>[]));
				member(shape.stringOf("parentBoundary"), alias);
			}
		}
		for (int b = 1; b < db.boundaries.length; b++) {
			C4DbItem boundary = db.boundaries[b];
			String alias = boundary.stringOf("alias") ?? "";
			aliases.add(alias);
			elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(alias, 1), alias, C4Animation.label(boundary, alias), null, null, <String>[]));
			member(boundary.stringOf("parentBoundary"), alias);
		}
		bool dynamic_ = document.kind == 3;
		for (int i = 0; i < db.rels.length; i++) {
			C4DbItem rel = db.rels[i];
			String number = (i + 1).toString();
			String? sourceId = (dynamic_ && (!aliases.contains(number))) ? number : null;
			elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(C4Animation.relId(i), 2), sourceId, rel.textOf("label") ?? "", rel.stringOf("from"), rel.stringOf("to"), <String>[]));
		}
		Map<String, List<String>> children = <String, List<String>>{};
		for (final MapEntry(key: key, value: value) in members.entries) {
			{
				dictionaryAdd(children, key, value);
			}
		}
		return AnimationScope.graph("C4 diagram", elements, children, C4Animation.words, dynamic_, null, null, null, null);
	}

	static String relId(int index) {
		return "rel:${(index + 1).toString()}";
	}

	static AnimationTarget target(C4Layout layout, AnimationElement element) {
		int t7512_s = element.kind;
		if (t7512_s == 2) {
			C4RelDrawing? rel = null;
			return ((rel = C4Animation.rel(layout, element.id)) != null) ? (AnimationTarget.ofStringStringStringDouble(null, rel!.stroke, C4Animation.pathData(rel!), 1.0)) : (AnimationTarget());
		} else {
			List<C4Drawing> t7514_l = layout.drawings;
			int t7515_n = t7514_l.length;
			for (int t7516_i = 0; t7516_i < t7515_n; t7516_i++) {
				C4Drawing drawing = t7514_l[t7516_i];
				{
					C4ShapeDrawing? shape = null;
					C4BoundaryDrawing? boundary = null;
					C4Drawing t7517_s = drawing;
					if (((shape = t7517_s is C4ShapeDrawing ? t7517_s as C4ShapeDrawing : null) != null) && ((shape!.alias == element.id) && (element.kind == 0))) {
						return AnimationTarget.ofStringStringStringDouble(shape!.fill, shape!.stroke, null, 1.0);
					} else if (((boundary = t7517_s is C4BoundaryDrawing ? t7517_s as C4BoundaryDrawing : null) != null) && ((boundary!.alias == element.id) && (element.kind == 1))) {
						return AnimationTarget.ofStringStringStringDouble(boundary!.fill, boundary!.stroke, null, 1.0);
					}
				}
			}
			return AnimationTarget();
		}
	}

	static AttentionPlace? place(C4Layout layout, AnimationElement element) {
		if (element.kind == 2) {
			C4RelDrawing? rel = null;
			if ((rel = C4Animation.rel(layout, element.id)) == null) {
				return null;
			}
			ShapeBounds box = ShapeBounds.none.add(rel!.start.x, rel!.start.y).add(rel!.end.x, rel!.end.y);
			double x = (rel!.start.x + rel!.end.x) / 2.0;
			double y = (rel!.start.y + rel!.end.y) / 2.0;
			C4TextLine? label = null;
			if ((label = C4Animation.firstText(rel!.texts)) != null) {
				double t7520_d = label!.x;
				double t7521_d = label!.y + label!.dy;
				x = t7520_d;
				y = t7521_d;
				box = box.add(x, y);
			}
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x, y), null);
		}
		List<C4Drawing> t7522_l = layout.drawings;
		int t7523_n = t7522_l.length;
		for (int t7524_i = 0; t7524_i < t7523_n; t7524_i++) {
			C4Drawing drawing = t7522_l[t7524_i];
			{
				C4ShapeDrawing? shape = null;
				C4BoundaryDrawing? boundary = null;
				C4Drawing t7525_s = drawing;
				if (((shape = t7525_s is C4ShapeDrawing ? t7525_s as C4ShapeDrawing : null) != null) && ((shape!.alias == element.id) && (element.kind == 0))) {
					ShapeBounds outline = ShapeBounds.ofDoubleDoubleDoubleDouble(shape!.x, shape!.y, shape!.x + shape!.width, shape!.y + shape!.height);
					return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(outline, outline, null);
				} else if (((boundary = t7525_s is C4BoundaryDrawing ? t7525_s as C4BoundaryDrawing : null) != null) && ((boundary!.alias == element.id) && (element.kind == 1))) {
					ShapeBounds frame = ShapeBounds.ofDoubleDoubleDoubleDouble(boundary!.x, boundary!.y, boundary!.x + boundary!.width, boundary!.y + boundary!.height);
					return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(frame, frame, null);
				}
			}
		}
		return null;
	}

	static String pathData(C4RelDrawing rel) {
		return rel.isLine ? "M${C4Animation.n(rel.start.x)},${C4Animation.n(rel.start.y)} L${C4Animation.n(rel.end.x)},${C4Animation.n(rel.end.y)}" : rel.pathData;
	}

	static C4RelDrawing? rel(C4Layout layout, String id) {
		Int32List n = Int32List(1);
		int index = (id.startsWith("rel:") && IntParse.tryParseCharSpanIntOutInt(chars(id), 4, id.length - 4, 0, n)) ? (n[0] - 1) : (-1);
		return ((index >= 0) && (index < layout.rels.length)) ? layout.rels[index] : null;
	}

	static C4TextLine? firstText(List<C4TextLine> texts) {
		List<C4TextLine> t7526_l = texts;
		int t7527_n = t7526_l.length;
		for (int t7528_i = 0; t7528_i < t7527_n; t7528_i++) {
			C4TextLine text = t7526_l[t7528_i];
			{
				if (text.text.length > 0) {
					return text;
				}
			}
		}
		return null;
	}

	static String label(C4DbItem item, String alias) {
		String? label = null;
		C4Value? t7529_p;
		return ((((t7529_p = item.getItem("label")) != null) && (t7529_p!.argument == null)) && (((label = item.textOf("label")) != null) && (label!.length > 0))) ? label! : alias;
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}
}
