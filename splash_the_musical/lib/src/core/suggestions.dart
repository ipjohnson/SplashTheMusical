// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class Suggestions {

	static String? closest(String name, List<String> candidates) {
		int limit = math.max(1, name.length ~/ 3);
		String? best = null;
		int bestDistance = 2147483647;
		bool tied = false;
		List<String> t5872_l = candidates;
		int t5873_n = t5872_l.length;
		for (int t5874_i = 0; t5874_i < t5873_n; t5874_i++) {
			String candidate = t5872_l[t5874_i];
			{
				if (candidate == name) {
					continue;
				}
				int distance = StringIgnoreCase.equalsIgnoreCase(candidate, name) ? 0 : Suggestions.distance(name, candidate, limit);
				if ((distance > limit) || (distance > bestDistance)) {
					continue;
				}
				if (distance < bestDistance) {
					best = candidate;
					bestDistance = distance;
					tied = false;
				} else if (best != candidate) {
					tied = true;
				}
			}
		}
		return tied ? null : best;
	}

	static int distance(String a, String b, int limit) {
		bool same(int x, int y) => InvariantCase.toLowerInvariantChar(x) == InvariantCase.toLowerInvariantChar(y);
		if ((a.length - b.length).abs() > limit) {
			return limit + 1;
		}
		int width = b.length + 1;
		Int32List rows = Int32List(3 * width);
		Int32List previous2_a = rows;
		int previous2_o = 0;
		int previous2_n = width;
		Int32List previous_a = rows;
		int previous_o = width;
		int previous_n = width;
		Int32List current_a = rows;
		int current_o = 2 * width;
		int current_n = width;
		for (int j = 0; j <= b.length; j++) {
			previous_a[previous_o + j] = j;
		}
		for (int i = 1; i <= a.length; i++) {
			current_a[current_o] = i;
			for (int j = 1; j <= b.length; j++) {
				int cost = same(a.codeUnitAt(i - 1), b.codeUnitAt(j - 1)) ? 0 : 1;
				int value = math.min(math.min(previous_a[previous_o + j] + 1, current_a[current_o + (j - 1)] + 1), previous_a[previous_o + (j - 1)] + cost);
				if ((((i > 1) && (j > 1)) && same(a.codeUnitAt(i - 1), b.codeUnitAt(j - 2))) && same(a.codeUnitAt(i - 2), b.codeUnitAt(j - 1))) {
					value = math.min(value, previous2_a[previous2_o + (j - 2)] + 1);
				}
				current_a[current_o + j] = value;
			}
			Int32List spare_a = previous2_a;
			int spare_o = previous2_o;
			int spare_n = previous2_n;
			int t5875_o = previous_o;
			int t5876_n = previous_n;
			previous2_a = previous_a;
			previous2_o = t5875_o;
			previous2_n = t5876_n;
			int t5877_o = current_o;
			int t5878_n = current_n;
			previous_a = current_a;
			previous_o = t5877_o;
			previous_n = t5878_n;
			int t5879_o = spare_o;
			int t5880_n = spare_n;
			current_a = spare_a;
			current_o = t5879_o;
			current_n = t5880_n;
		}
		return previous_a[previous_o + b.length];
	}
}
