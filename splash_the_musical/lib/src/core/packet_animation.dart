// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PacketAnimation {
	static const String FieldPrefix = "field:";

	static String fieldId(int index) {
		return "field:${(index + 1).toString()}";
	}

	static List<(double, double)> fields(PacketDocument document) {
		List<(double, double)> fields = <(double, double)>[];
		double lastBit = -1.0;
		List<PacketBlock> t13227_l = document.blocks;
		int t13228_n = t13227_l.length;
		for (int t13229_i = 0; t13229_i < t13228_n; t13229_i++) {
			PacketBlock block = t13227_l[t13229_i];
			{
				double start = block.start ?? (lastBit + 1.0);
				double end = block.end ?? ((start + (block.bits ?? 1.0)) - 1.0);
				fields.add((start, end));
				lastBit = end;
			}
		}
		return fields;
	}

	static int fieldOf(List<(double, double)> fields, double start) {
		for (int i = 0; i < fields.length; i++) {
			if ((fields[i].$1 <= start) && (start <= fields[i].$2)) {
				return i;
			}
		}
		return -1;
	}

	static AnimationScope scope(PacketDocument document) {
		List<(double, double)> fields = PacketAnimation.fields(document);
		List<(String, ScopeElement)> elements = <(String, ScopeElement)>[];
		List<ScopeElement> wideFn(double? bits) {
			List<ScopeElement> wide = <ScopeElement>[];
			for (int i = 0; i < elements.length; i++) {
				if ((bits != null) && (((fields[i].$2 - fields[i].$1) + 1.0) == bits!)) {
					wide.add(elements[i].$2);
				}
			}
			return wide;
		}
		for (int i = 0; i < fields.length; i++) {
			elements.add(("field:", ScopeElement(AnimationElement.ofStringAnimationElementKind(PacketAnimation.fieldId(i), 0), null, StringTrim.trimString(document.blocks[i].label), null, null, <String>[])));
		}
		double? narrowest = null;
		double? widest = null;
		List<(double, double)> t13230_l = fields;
		int t13231_n = t13230_l.length;
		for (int t13232_i = 0; t13232_i < t13231_n; t13232_i++) {
			(double, double) t13233_e = t13230_l[t13232_i];
			double start = t13233_e.$1;
			double end = t13233_e.$2;
			{
				double width = (end - start) + 1.0;
				if (width.isFinite) {
					double? t13234_p;
					narrowest = (((t13234_p = narrowest) != null) && (t13234_p! <= width)) ? t13234_p! : width;
					double? t13235_p;
					widest = (((t13235_p = widest) != null) && (t13235_p! >= width)) ? t13235_p! : width;
				}
			}
		}
		return AnimationScope.numberedStringStringStringIEnumerableBoolAnimationPlanIReadOnlyListIReadOnlyListIReadOnlyListIReadOnlyDictionaryBoolIReadOnlyList("packet diagram", "field", "write a field's label, field:<n>, a range such as field:1..field:3, nodes, or the highlight biggest or lowest", elements, false, null, wideFn(narrowest), wideFn(widest), null, null, false, null);
	}

	static AnimationOrder order(AnimationScope scope) {
		List<List<ScopeElement>?> positions = List<List<ScopeElement>?>.filled(scope.elements.length, null);
		for (int i = 0; i < positions.length; i++) {
			positions[i] = <ScopeElement>[scope.elements[i]];
		}
		return AnimationOrder(positions.cast<List<ScopeElement>>(), <ScopeElement>[]);
	}

	static AttentionPlace? place(PacketLayout layout, AnimationElement element) {
		ShapeBounds? box = null;
		ShapeBounds? anchor = null;
		List<(String?, PacketBlockDrawing)> t13236_l = PacketAnimation.pieces(layout);
		int t13237_n = t13236_l.length;
		for (int t13238_i = 0; t13238_i < t13237_n; t13238_i++) {
			(String?, PacketBlockDrawing) t13239_e = t13236_l[t13238_i];
			String? id = t13239_e.$1;
			PacketBlockDrawing block = t13239_e.$2;
			{
				if (id == element.id) {
					ShapeBounds piece = PacketAnimation.box(block!);
					anchor = anchor ?? piece;
					ShapeBounds? t13240_p;
					box = ((t13240_p = box) != null) ? t13240_p!.union(piece) : piece;
				}
			}
		}
		ShapeBounds? t13241_p;
		return ((t13241_p = box) != null) ? (AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(t13241_p!, anchor!, null)) : null;
	}

	static ShapeBounds box(PacketBlockDrawing block) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(block.x, block.y, block.x + block.width, block.y + block.height);
	}

	static List<(String?, PacketBlockDrawing)> pieces(PacketLayout layout) {
		List<(String?, PacketBlockDrawing)> pieces = <(String?, PacketBlockDrawing)>[];
		List<(double, double)> fields = layout.fields;
		List<List<PacketBlockDrawing>> t13242_l = layout.words;
		int t13243_n = t13242_l.length;
		for (int t13244_i = 0; t13244_i < t13243_n; t13244_i++) {
			List<PacketBlockDrawing> word = t13242_l[t13244_i];
			{
				List<PacketBlockDrawing> t13245_l = word;
				int t13246_n = t13245_l.length;
				for (int t13247_i = 0; t13247_i < t13246_n; t13247_i++) {
					PacketBlockDrawing block = t13245_l[t13247_i];
					{
						int index = PacketAnimation.fieldOf(fields, block.start);
						pieces.add(((index < 0) ? null : PacketAnimation.fieldId(index), block));
					}
				}
			}
		}
		return pieces;
	}
}
