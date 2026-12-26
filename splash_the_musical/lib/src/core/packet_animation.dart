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
		List<PacketBlock> t13372_l = document.blocks;
		int t13373_n = t13372_l.length;
		for (int t13374_i = 0; t13374_i < t13373_n; t13374_i++) {
			PacketBlock block = t13372_l[t13374_i];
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
		List<(double, double)> t13375_l = fields;
		int t13376_n = t13375_l.length;
		for (int t13377_i = 0; t13377_i < t13376_n; t13377_i++) {
			(double, double) t13378_e = t13375_l[t13377_i];
			double start = t13378_e.$1;
			double end = t13378_e.$2;
			{
				double width = (end - start) + 1.0;
				if (width.isFinite) {
					double? t13379_p;
					narrowest = (((t13379_p = narrowest) != null) && (t13379_p! <= width)) ? t13379_p! : width;
					double? t13380_p;
					widest = (((t13380_p = widest) != null) && (t13380_p! >= width)) ? t13380_p! : width;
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
		List<(String?, PacketBlockDrawing)> t13381_l = PacketAnimation.pieces(layout);
		int t13382_n = t13381_l.length;
		for (int t13383_i = 0; t13383_i < t13382_n; t13383_i++) {
			(String?, PacketBlockDrawing) t13384_e = t13381_l[t13383_i];
			String? id = t13384_e.$1;
			PacketBlockDrawing block = t13384_e.$2;
			{
				if (id == element.id) {
					ShapeBounds piece = PacketAnimation.box(block!);
					anchor = anchor ?? piece;
					ShapeBounds? t13385_p;
					box = ((t13385_p = box) != null) ? t13385_p!.union(piece) : piece;
				}
			}
		}
		ShapeBounds? t13386_p;
		return ((t13386_p = box) != null) ? (AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(t13386_p!, anchor!, null)) : null;
	}

	static ShapeBounds box(PacketBlockDrawing block) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(block.x, block.y, block.x + block.width, block.y + block.height);
	}

	static List<(String?, PacketBlockDrawing)> pieces(PacketLayout layout) {
		List<(String?, PacketBlockDrawing)> pieces = <(String?, PacketBlockDrawing)>[];
		List<(double, double)> fields = layout.fields;
		List<List<PacketBlockDrawing>> t13387_l = layout.words;
		int t13388_n = t13387_l.length;
		for (int t13389_i = 0; t13389_i < t13388_n; t13389_i++) {
			List<PacketBlockDrawing> word = t13387_l[t13389_i];
			{
				List<PacketBlockDrawing> t13390_l = word;
				int t13391_n = t13390_l.length;
				for (int t13392_i = 0; t13392_i < t13391_n; t13392_i++) {
					PacketBlockDrawing block = t13390_l[t13392_i];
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
