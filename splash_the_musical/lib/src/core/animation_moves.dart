// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AnimationMoves {
	static final TimeSpan Step = TimeSpan.fromMillisecondsLong(1);

	static double lower(List<AnimationTrack> moves, BoardGeometry board, List<AnimationTrack> tracks, List<MessageOverlay> overlays, String Function(AnimationElement, String) name) {
		Map<String, AnimationElement> elements = <String, AnimationElement>{};
		List<(TimeSpan, TimeSpan, AnimationEase, String, String)> events = <(TimeSpan, TimeSpan, AnimationEase, String, String)>[];
		List<AnimationTrack> t3255_l = moves;
		int t3256_n = t3255_l.length;
		for (int t3257_i = 0; t3257_i < t3256_n; t3257_i++) {
			AnimationTrack track = t3255_l[t3257_i];
			{
				List<AnimationKeyframe> keys = <AnimationKeyframe>[];
				List<AnimationKeyframe> t3258_l = track.keyframes;
				int t3259_n = t3258_l.length;
				for (int t3260_i = 0; t3260_i < t3259_n; t3260_i++) {
					AnimationKeyframe key = t3258_l[t3260_i];
					{
						if (key.value is AnimationColumn) {
							keys.add(key);
						}
					}
				}
				List<AnimationElement> t3262_l = track.elements;
				int t3263_n = t3262_l.length;
				for (int t3264_i = 0; t3264_i < t3263_n; t3264_i++) {
					AnimationElement element = t3262_l[t3264_i];
					{
						if (!board.cards.containsKey(element.id)) {
							continue;
						}
						dictionaryTryAdd(elements, element.id, element);
						for (int i = 0; i < keys.length; i++) {
							String column = (keys[i].value as AnimationColumn).column;
							List<List<String>?> stack_ = List<List<String>?>.filled(1, null);
							bool stands = (i == 0) ? ((dictionaryTryGetValue<String, List<String>>(board.stacks, column, stack_, null)) && AnimationMoves.holds(stack_[0]!, element.id)) : ((keys[i - 1].value as AnimationColumn).column == column);
							if (!stands) {
								events.add(((i == 0) ? TimeSpan.zero : keys[i - 1].at, (i == 0) ? TimeSpan.zero : keys[i].at, keys[i].ease, element.id, column));
							}
						}
					}
				}
			}
		}
		Map<String, List<String>> stacks = <String, List<String>>{};
		List<BoardColumn> t3265_l = board.columns;
		int t3266_n = t3265_l.length;
		for (int t3267_i = 0; t3267_i < t3266_n; t3267_i++) {
			BoardColumn column = t3265_l[t3267_i];
			{
				List<List<String>?> cards = List<List<String>?>.filled(1, null);
				dictionaryAdd(stacks, column.id, (dictionaryTryGetValue<String, List<String>>(board.stacks, column.id, cards, null)) ? (<String>[...cards[0]!]) : (<String>[]));
			}
		}
		Map<String, List<AnimationKeyframe>> translates = <String, List<AnimationKeyframe>>{};
		Map<String, List<(TimeSpan, int)>> counts = <String, List<(TimeSpan, int)>>{};
		Map<String, double> heights = <String, double>{};
		List<BoardColumn> t3268_l = board.columns;
		int t3269_n = t3268_l.length;
		for (int t3270_i = 0; t3270_i < t3269_n; t3270_i++) {
			BoardColumn column = t3268_l[t3270_i];
			{
				dictionaryAdd(counts, column.id, <(TimeSpan, int)>[(TimeSpan.zero, (dictionaryGet<String, List<String>>(stacks, column.id)).length)]);
				dictionaryAdd(heights, column.id, column.height);
			}
		}
		Map<(TimeSpan, TimeSpan), List<(TimeSpan, TimeSpan, AnimationEase, String, String)>> groups = <(TimeSpan, TimeSpan), List<(TimeSpan, TimeSpan, AnimationEase, String, String)>>{};
		List<(TimeSpan, TimeSpan)> spans = <(TimeSpan, TimeSpan)>[];
		List<(TimeSpan, TimeSpan, AnimationEase, String, String)> t3271_l = events;
		int t3272_n = t3271_l.length;
		for (int t3273_i = 0; t3273_i < t3272_n; t3273_i++) {
			(TimeSpan, TimeSpan, AnimationEase, String, String) t3274_e = t3271_l[t3273_i];
			TimeSpan move_1 = t3274_e.$1;
			TimeSpan move_2 = t3274_e.$2;
			AnimationEase move_3 = t3274_e.$3;
			String move_4 = t3274_e.$4;
			String move_5 = t3274_e.$5;
			{
				if (!stacks.containsKey(move_5)) {
					continue;
				}
				List<List<(TimeSpan, TimeSpan, AnimationEase, String, String)>?> group = List<List<(TimeSpan, TimeSpan, AnimationEase, String, String)>?>.filled(1, null);
				if (!(dictionaryTryGetValue<(TimeSpan, TimeSpan), List<(TimeSpan, TimeSpan, AnimationEase, String, String)>>(groups, (move_1, move_2), group, null))) {
					groups[(move_1, move_2)] = group[0] = <(TimeSpan, TimeSpan, AnimationEase, String, String)>[];
					spans.add((move_1, move_2));
				}
				group[0]!.add((move_1, move_2, move_3, move_4, move_5));
			}
		}
		spans.sort(((TimeSpan, TimeSpan) a, (TimeSpan, TimeSpan) b) => (!(a.$1 == b.$1)) ? a.$1.compareTo(b.$1) : a.$2.compareTo(b.$2));
		double below = 0.0;
		Map<String, (double, double)> positions = AnimationMoves.positions(board, stacks);
		List<(TimeSpan, TimeSpan)> t3275_l = spans;
		int t3276_n = t3275_l.length;
		for (int t3277_i = 0; t3277_i < t3276_n; t3277_i++) {
			(TimeSpan, TimeSpan) t3278_e = t3275_l[t3277_i];
			TimeSpan from = t3278_e.$1;
			TimeSpan to = t3278_e.$2;
			{
				List<(TimeSpan, TimeSpan, AnimationEase, String, String)> group = dictionaryGet<(TimeSpan, TimeSpan), List<(TimeSpan, TimeSpan, AnimationEase, String, String)>>(groups, (from, to));
				AnimationEase ease = group[0].$3;
				List<(TimeSpan, TimeSpan, AnimationEase, String, String)> t3279_l = group;
				int t3280_n = t3279_l.length;
				for (int t3281_i = 0; t3281_i < t3280_n; t3281_i++) {
					(TimeSpan, TimeSpan, AnimationEase, String, String) t3282_e = t3279_l[t3281_i];
					String card = t3282_e.$4;
					String column = t3282_e.$5;
					{
						for (final List<String> stack_ in stacks.values) {
							{
								stack_.remove(card!);
							}
						}
						(dictionaryGet<String, List<String>>(stacks, column!)).add(card!);
					}
				}
				Map<String, (double, double)> after = AnimationMoves.positions(board, stacks);
				for (final MapEntry(key: card, value: t3283_k) in after.entries) {
					double place_1 = t3283_k.$1;
					double place_2 = t3283_k.$2;
					{
						if (((dictionaryGet<String, (double, double)>(positions, card)).$1 == place_1) && ((dictionaryGet<String, (double, double)>(positions, card)).$2 == place_2)) {
							continue;
						}
						List<List<AnimationKeyframe>?> keys = List<List<AnimationKeyframe>?>.filled(1, null);
						if (!(dictionaryTryGetValue<String, List<AnimationKeyframe>>(translates, card, keys, null))) {
							translates[card] = keys[0] = <AnimationKeyframe>[];
						}
						keys[0]!.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(from, AnimationMoves.point(dictionaryGet<String, (double, double)>(positions, card)), AnimationEase.linear));
						keys[0]!.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(to, AnimationMoves.point((place_1, place_2)), ease));
					}
				}
				TimeSpan middle = TimeSpan.addition(from, TimeSpan.division(TimeSpan.subtraction(to, from), 2.0));
				List<BoardColumn> t3285_l = board.columns;
				int t3286_n = t3285_l.length;
				for (int t3287_i = 0; t3287_i < t3286_n; t3287_i++) {
					BoardColumn column = t3285_l[t3287_i];
					{
						int count = (dictionaryGet<String, List<String>>(stacks, column.id)).length;
						if ((dictionaryGet<String, List<(TimeSpan, int)>>(counts, column.id))[(dictionaryGet<String, List<(TimeSpan, int)>>(counts, column.id)).length - 1].$2 != count) {
							(dictionaryGet<String, List<(TimeSpan, int)>>(counts, column.id)).add((middle, count));
						}
						double stacked = 0.0;
						List<String> t3288_l = dictionaryGet<String, List<String>>(stacks, column.id);
						int t3289_n = t3288_l.length;
						for (int t3290_i = 0; t3290_i < t3289_n; t3290_i++) {
							String card = t3288_l[t3290_i];
							{
								stacked += (dictionaryGet<String, BoardCard>(board.cards, card)).height + board.gap;
							}
						}
						double height = board.heightOf(stacked);
						if (height > ((dictionaryGet<String, double>(heights, column.id)) + 0.001)) {
							heights[column.id] = height;
							AnimationElement owner = AnimationElement.ofStringAnimationElementKind(column.id, 1);
							MessageOverlay t3291_new = MessageOverlay(name(owner, "grow"), owner, 6);
							t3291_new.box = (column.x, column.y, column.width, height);
							MessageOverlay grown = AnimationMoves.addListMessageOverlay(overlays, t3291_new);
							AnimationMoves.addListStringAnimationPropertyList(tracks, grown.id, 0, TimeSpan.greaterThan(to, from) ? (<AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.zero, AnimationMoves.number(0.0), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(from, AnimationMoves.number(0.0), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(to, AnimationMoves.number(1.0), AnimationEase.easeOut)]) : (<AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.zero, AnimationMoves.number(1.0), AnimationEase.linear)]));
							below = math.max(below, ((column.y + height) + board.padding) - board.viewBottom);
						}
					}
				}
				positions = after;
			}
		}
		for (final MapEntry(key: card, value: keys) in translates.entries) {
			{
				List<AnimationElement?> element = List<AnimationElement?>.filled(1, null);
				AnimationMoves.addListStringAnimationElementAnimationPropertyList(tracks, card, (dictionaryTryGetValue<String, AnimationElement>(elements, card, element, AnimationElement())) ? element[0]! : (AnimationElement.ofStringAnimationElementKind(card, 0)), 1, keys);
			}
		}
		List<BoardColumn> t3293_l = board.columns;
		int t3294_n = t3293_l.length;
		for (int t3295_i = 0; t3295_i < t3294_n; t3295_i++) {
			BoardColumn column = t3293_l[t3295_i];
			{
				AnimationElement owner = AnimationElement.ofStringAnimationElementKind(column.id, 1);
				List<(TimeSpan, int)> changes = dictionaryGet<String, List<(TimeSpan, int)>>(counts, column.id);
				for (int k = 0; k < changes.length; k++) {
					MessageOverlay t3296_new = MessageOverlay(name(owner, "count"), owner, 0);
					t3296_new.token = AnimationToken(changes[k].$2.toString(), null);
					t3296_new.start = (column.count.x, column.count.y);
					MessageOverlay pill = AnimationMoves.addListMessageOverlay(overlays, t3296_new);
					List<AnimationKeyframe> shown = <AnimationKeyframe>[];
					if (k == 0) {
						shown.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.zero, AnimationMoves.number(1.0), AnimationEase.linear));
					} else {
						shown.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.zero, AnimationMoves.number(0.0), AnimationEase.linear));
						shown.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(changes[k].$1, AnimationMoves.number(0.0), AnimationEase.linear));
						shown.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.addition(changes[k].$1, AnimationMoves.Step), AnimationMoves.number(1.0), AnimationEase.linear));
					}
					if ((k + 1) < changes.length) {
						shown.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(changes[k + 1].$1, AnimationMoves.number(1.0), AnimationEase.linear));
						shown.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.addition(changes[k + 1].$1, AnimationMoves.Step), AnimationMoves.number(0.0), AnimationEase.linear));
					}
					AnimationMoves.addListStringAnimationPropertyList(tracks, pill.id, 0, shown);
				}
			}
		}
		return below;
	}

	static Map<String, (double, double)> positions(BoardGeometry board, Map<String, List<String>> stacks) {
		Map<String, (double, double)> places = <String, (double, double)>{};
		List<BoardColumn> t3297_l = board.columns;
		int t3298_n = t3297_l.length;
		for (int t3299_i = 0; t3299_i < t3298_n; t3299_i++) {
			BoardColumn column = t3297_l[t3299_i];
			{
				double y = column.cardsTop;
				List<String> t3300_l = dictionaryGet<String, List<String>>(stacks, column.id);
				int t3301_n = t3300_l.length;
				for (int t3302_i = 0; t3302_i < t3301_n; t3302_i++) {
					String id = t3300_l[t3302_i];
					{
						BoardCard card = dictionaryGet<String, BoardCard>(board.cards, id);
						double centre = y + (card.height / 2.0);
						places[id] = (AnimationMoves.round((column.x + (column.width / 2.0)) - card.x), AnimationMoves.round(centre - card.y));
						y = (centre + (card.height / 2.0)) + board.gap;
					}
				}
			}
		}
		return places;
	}

	static bool holds(List<String> stack_, String card) {
		for (int i = 0; i < stack_.length; i++) {
			if (stack_[i] == card) {
				return true;
			}
		}
		return false;
	}

	static AnimationPoint point((double, double) offset) {
		return AnimationPoint(offset.$1, offset.$2);
	}

	static MessageOverlay addListMessageOverlay(List<MessageOverlay> overlays, MessageOverlay overlay) {
		overlays.add(overlay);
		return overlay;
	}

	static void addListStringAnimationPropertyList(List<AnimationTrack> tracks, String id, int property, List<AnimationKeyframe> keys) {
		AnimationMoves.addListStringAnimationElementAnimationPropertyList(tracks, id, AnimationElement.ofStringAnimationElementKind(id, 5), property, keys);
	}

	static void addListStringAnimationElementAnimationPropertyList(List<AnimationTrack> tracks, String target, AnimationElement element, int property, List<AnimationKeyframe> keys) {
		List<(AnimationKeyframe, int)> sorted = <(AnimationKeyframe, int)>[];
		for (int i = 0; i < keys.length; i++) {
			sorted.add((keys[i], i));
		}
		sorted.sort(((AnimationKeyframe, int) a, (AnimationKeyframe, int) b) => (!(a.$1.at == b.$1.at)) ? a.$1.at.compareTo(b.$1.at) : a.$2.compareTo(b.$2));
		List<AnimationKeyframe> kept = <AnimationKeyframe>[];
		List<(AnimationKeyframe, int)> t3303_l = sorted;
		int t3304_n = t3303_l.length;
		for (int t3305_i = 0; t3305_i < t3304_n; t3305_i++) {
			(AnimationKeyframe, int) t3306_e = t3303_l[t3305_i];
			AnimationKeyframe key = t3306_e.$1;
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
		AnimationTrack t3307_new = AnimationTrack();
		t3307_new.target = target;
		t3307_new.elements = <AnimationElement>[element];
		t3307_new.property = property;
		t3307_new.keyframes = kept;
		t3307_new.begin = kept[0].at;
		t3307_new.end = kept[kept.length - 1].at;
		tracks.add(t3307_new);
	}

	static double round(double value) {
		return MathRound.roundDoubleInt(value, 3);
	}

	static AnimationNumber number(double value) {
		return AnimationNumber(value);
	}
}
