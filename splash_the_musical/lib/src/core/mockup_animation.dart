// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MockupAnimation {

	static bool isControl(String tag) {
		return ((tag == "input") || (tag == "select")) || (tag == "textarea");
	}

	static String idOf(MockupNode node, String prefix) {
		MockupElement? element = null;
		if ((element = node.element) == null) {
			return "";
		}
		String? id = null;
		if ((id = element!.id) != null) {
			return "${prefix}${id!}";
		}
		List<int> places = <int>[];
		for (MockupNode? at = node; ((at == null) ? null : at!.element) != null; at = at!.parent) {
			places.add(at!.index + 1);
		}
		listReverse(places);
		return "${prefix}${MockupAnimation.placedId(element!.tag, places)}";
	}

	static String placedId(String tag, List<int> places) {
		StringBuffer id = ((StringBuffer(tag ?? ""))..writeCharCode(64));
		for (int i = 0; i < places.length; i++) {
			if (i > 0) {
				(id..writeCharCode(46));
			}
			(id..write(places[i].toString() ?? ""));
		}
		return id.toString();
	}

	static AnimationScope scope(MockupDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		Map<String, String> where = <String, String>{};
		Map<String, String> captions = <String, String>{};
		Map<String, List<ScopeBranch>> branches = <String, List<ScopeBranch>>{};
		List<ScopeElement> layers = <ScopeElement>[ScopeElement(AnimationElement.ofStringAnimationElementKind("pointer", 0), "pointer", "Pointer", null, null, <String>[])];
		if (document.states.length == 0) {
			return AnimationScope.boxes("mockup", MockupAnimation.elements(document, null, where, captions, branches, layers), branches, ScreenWords(where, captions)).withLayers(layers);
		}
		List<ScreenStateDraft> drafts = <ScreenStateDraft>[];
		List<MockupState> t19131_l = document.states;
		int t19132_n = t19131_l.length;
		for (int t19133_i = 0; t19133_i < t19132_n; t19133_i++) {
			MockupState state = t19131_l[t19133_i];
			{
				String id = state.frameId;
				ScopeElement frame = ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 1), id, state.name, null, null, <String>[]);
				drafts.add(ScreenStateDraft(state.name, frame, MockupAnimation.elements(document, state, where, captions, branches, layers)));
			}
		}
		return AnimationScope.screens("mockup", drafts, branches, ScreenWords(where, captions)).withLayers(layers);
	}

	static List<ScopeElement> elements(MockupDocument document, MockupState? state, Map<String, String> where, Map<String, String> captions, Map<String, List<ScopeBranch>> branches, List<ScopeElement> layers) {
		String? slug = (state == null) ? null : state!.slug;
		String prefix = document.prefixOf(state);
		List<MockupAnimationBox> items = <MockupAnimationBox>[];
		void walk(List<MockupElement> children, int parent, MockupElement? parentElement, List<int> places) {
			for (int i = 0; i < children.length; i++) {
				MockupElement element = children[i];
				List<String>? shown = null;
				if (((((slug != null) && ((shown = element.in_) != null)) && (!shown!.contains(slug!))) || ((element.tag == "dialog") && (!element.open))) || ((((parentElement != null) && (parentElement!.tag == "details")) && (parentElement!.open == false)) && (i > 0))) {
					continue;
				}
				places.add(i + 1);
				int index = items.length;
				items.add(MockupAnimationBox(element, parent, element.id ?? MockupAnimation.placedId(element.tag, places), MockupAnimation.ownText(element)));
				if (parent >= 0) {
					items[parent].children.add(index);
				}
				if (element.tag != "select") {
					walk(element.children, index, element, places);
				}
				places.removeAt(places.length - 1);
			}
		}
		walk(document.drawn, -1, null, <int>[]);
		MockupAnimation.label(items);
		MockupAnimation.caption(items);
		List<ScopeElement> elements = <ScopeElement>[];
		List<MockupAnimationBox> t19137_l = items;
		int t19138_n = t19137_l.length;
		for (int t19139_i = 0; t19139_i < t19138_n; t19139_i++) {
			MockupAnimationBox item = t19137_l[t19139_i];
			{
				MockupElement element = item.element;
				String id = "${prefix}${item.id}";
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 0), item.id, item.label, null, null, element.classes));
				if (element.id == null) {
					where[id] = "the ${element.tag} at line ${element.line.toString()}";
				}
				String? caption = null;
				if ((caption = item.caption) != null) {
					captions[id] = caption!;
				}
				if (MockupWalk.isControl(element.tag)) {
					String ring = MockupWalk.ringId(id);
					layers.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(ring, 0), ring, (item.label.length > 0) ? item.label : (item.caption ?? id), null, null, <String>[]));
				}
			}
		}
		for (int i = 0; i < items.length; i++) {
			List<ScopeBranch> list = <ScopeBranch>[];
			List<int> t19141_l = items[i].children;
			int t19142_n = t19141_l.length;
			for (int t19143_i = 0; t19143_i < t19142_n; t19143_i++) {
				int child = t19141_l[t19143_i];
				{
					ScopeElement held = elements[child];
					ScopeElement t19144_c;
					if (prefix.length == 0) {
						t19144_c = held;
					} else {
						ScopeElement t19145_new = held.copy();
						t19145_new.sourceId = held.element.id;
						t19144_c = t19145_new;
					}
					list.add(ScopeBranch(null, t19144_c));
				}
			}
			branches[elements[i].element.id] = list;
		}
		return elements;
	}

	static void label(List<MockupAnimationBox> items) {
		List<int> tops = <int>[];
		for (int i = 0; i < items.length; i++) {
			if (items[i].parent < 0) {
				tops.add(i);
			}
		}
		for (int i = 0; i < items.length; i++) {
			MockupAnimationBox control = items[i];
			if (!MockupAnimation.isControl(control.element.tag)) {
				continue;
			}
			int holder = control.parent;
			while ((holder >= 0) && (items[holder].element.tag != "label")) {
				holder = items[holder].parent;
			}
			List<int> given = <int>[];
			if (holder >= 0) {
				given.add(holder);
				MockupAnimation.texts(items, holder, given);
			} else {
				int? t19146_p;
				if (((t19146_p = MockupAnimation.before(items, tops, i)) != null) && (items[t19146_p!].element.tag == "label")) {
					given.add(t19146_p!);
					MockupAnimation.texts(items, t19146_p!, given);
				}
			}
			StringBuffer text = StringBuffer();
			List<int> t19147_l = given;
			int t19148_n = t19147_l.length;
			for (int t19149_i = 0; t19149_i < t19148_n; t19149_i++) {
				int g = t19147_l[t19149_i];
				{
					if (items[g].label.length > 0) {
						(((text..write(((text.length > 0) ? " " : "") ?? "")))..write(items[g].label ?? ""));
					}
				}
			}
			if (text.length == 0) {
				continue;
			}
			control.label = text.toString();
			List<int> t19150_l = given;
			int t19151_n = t19150_l.length;
			for (int t19152_i = 0; t19152_i < t19151_n; t19152_i++) {
				int g = t19150_l[t19152_i];
				{
					items[g].caption = items[g].caption ?? ((items[g].label.length > 0) ? items[g].label : null);
					items[g].label = "";
				}
			}
		}
	}

	static void texts(List<MockupAnimationBox> items, int label, List<int> given) {
		List<int> t19153_l = items[label].children;
		int t19154_n = t19153_l.length;
		for (int t19155_i = 0; t19155_i < t19154_n; t19155_i++) {
			int child = t19153_l[t19155_i];
			{
				if (MockupAnimation.isControl(items[child].element.tag)) {
					continue;
				}
				given.add(child);
				MockupAnimation.texts(items, child, given);
			}
		}
	}

	static int? before(List<MockupAnimationBox> items, List<int> tops, int index) {
		List<int> siblings = (items[index].parent >= 0) ? items[items[index].parent].children : tops;
		int at = siblings.indexOf(index);
		return (at > 0) ? siblings[at - 1] : null;
	}

	static void caption(List<MockupAnimationBox> items) {
		for (int i = items.length - 1; i >= 0; i--) {
			MockupAnimationBox item = items[i];
			if ((item.label.length > 0) || (item.caption != null)) {
				continue;
			}
			List<int> t19156_l = item.children;
			int t19157_n = t19156_l.length;
			for (int t19158_i = 0; t19158_i < t19157_n; t19158_i++) {
				int child = t19156_l[t19158_i];
				{
					String? text = (items[child].label.length > 0) ? items[child].label : items[child].caption;
					if (text != null) {
						item.caption = text!;
						break;
					}
				}
			}
		}
	}

	static String ownText(MockupElement element) {
		void append(List<MockupRun> runs, StringBuffer joined) {
			MockupRun? previous = null;
			List<MockupRun> t19159_l = runs;
			int t19160_n = t19159_l.length;
			for (int t19161_i = 0; t19161_i < t19160_n; t19161_i++) {
				MockupRun run = t19159_l[t19161_i];
				{
					if (run.isBreak) {
						(joined..writeCharCode(32));
						previous = null;
						continue;
					}
					if ((previous != null) && MockupRun.spaced(previous!, run)) {
						(joined..writeCharCode(32));
					}
					List<MockupRun>? inner = null;
					MockupElement? t19162_p;
					if (((t19162_p = run.element) != null) && ((inner = t19162_p!.runs) != null)) {
						append(inner!, joined);
					} else {
						(joined..write(StringTrim.trimString(((run.element == null) ? null : run.element!.text) ?? (run.text ?? "")) ?? ""));
					}
					previous = run;
				}
			}
		}
		String? text = null;
		if ((text = element.text) != null) {
			return StringTrim.trimString(text!);
		}
		List<MockupRun>? runs = null;
		if ((runs = element.runs) == null) {
			return "";
		}
		StringBuffer joined = StringBuffer();
		append(runs!, joined);
		return StringTrim.trimString(joined.toString());
	}

	static AnimationOrder order(AnimationScope scope, String? from) {
		if (scope == null) {
			throw ArgumentError("ArgumentNullException: scope");
		}
		if (scope.states.length > 0) {
			scope = scope.states[0].scope;
		}
		List<ScopeElement> tops = <ScopeElement>[];
		ScopeElement? named = null;
		if ((from != null) && ((named = scope.find(from!)) != null)) {
			tops.add(named!);
		} else {
			Set<String> inside = <String>{};
			for (final List<ScopeBranch> branches in scope.branches.values) {
				{
					List<ScopeBranch> t19167_l = branches;
					int t19168_n = t19167_l.length;
					for (int t19169_i = 0; t19169_i < t19168_n; t19169_i++) {
						ScopeBranch branch = t19167_l[t19169_i];
						{
							inside.add(branch.child.element.id);
						}
					}
				}
			}
			List<ScopeElement> t19170_l = scope.elements;
			int t19171_n = t19170_l.length;
			for (int t19172_i = 0; t19172_i < t19171_n; t19172_i++) {
				ScopeElement element = t19170_l[t19172_i];
				{
					if (!inside.contains(element.element.id)) {
						tops.add(element);
					}
				}
			}
		}
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		List<ScopeElement> t19173_l = tops;
		int t19174_n = t19173_l.length;
		for (int t19175_i = 0; t19175_i < t19174_n; t19175_i++) {
			ScopeElement top = t19173_l[t19175_i];
			{
				positions.add(<ScopeElement>[top]);
			}
		}
		List<ScopeElement> t19176_l = tops;
		int t19177_n = t19176_l.length;
		for (int t19178_i = 0; t19178_i < t19177_n; t19178_i++) {
			ScopeElement top = t19176_l[t19178_i];
			{
				List<ScopeBranch> t19179_l = (scope.branches[top.element.id]) ?? (<ScopeBranch>[]);
				int t19180_n = t19179_l.length;
				for (int t19181_i = 0; t19181_i < t19180_n; t19181_i++) {
					ScopeBranch branch = t19179_l[t19181_i];
					{
						List<ScopeElement> position = <ScopeElement>[branch.child];
						List<List<ScopeElement>> t19182_l = scope.levels(branch.child, null);
						int t19183_n = t19182_l.length;
						for (int t19184_i = 0; t19184_i < t19183_n; t19184_i++) {
							List<ScopeElement> level = t19182_l[t19184_i];
							{
								listAddRange(position, level);
							}
						}
						positions.add(position);
					}
				}
			}
		}
		return AnimationOrder(positions, <ScopeElement>[]);
	}

	static AttentionPlace? place(MockupLayout layout, AnimationElement element) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (layout.places == null) {
			Map<String, ShapeBounds> places = <String, ShapeBounds>{};
			List<MockupFrame> t19185_l = layout.frames;
			int t19186_n = t19185_l.length;
			for (int t19187_i = 0; t19187_i < t19186_n; t19187_i++) {
				MockupFrame frame = t19185_l[t19187_i];
				{
					MockupAnimation.placed(frame.root, frame.x, 0.0, frame.prefix, places);
				}
			}
			layout.places = places;
		}
		List<ShapeBounds?> box = List<ShapeBounds?>.filled(1, null);
		return (dictionaryTryGetValue<String, ShapeBounds>(layout.places!, element.id, box, ShapeBounds())) ? (AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box[0]!, box[0]!, null)) : null;
	}

	static void placed(MockupNode node, double originX, double originY, String prefix, Map<String, ShapeBounds> places) {
		PwtBox box = node.box;
		if (box.hidden || (node.run >= 0)) {
			return;
		}
		(double, double) t19188_t = (node.element == null) ? (originX, originY) : MockupRenderer.origin(node, originX, originY);
		double x = t19188_t.$1;
		double y = t19188_t.$2;
		if (node.element != null) {
			dictionaryTryAdd(places, MockupAnimation.idOf(node, prefix), ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x + box.boxWidth, y + box.boxHeight));
		}
		List<MockupNode> t19189_l = node.children;
		int t19190_n = t19189_l.length;
		for (int t19191_i = 0; t19191_i < t19190_n; t19191_i++) {
			MockupNode child = t19189_l[t19191_i];
			{
				MockupAnimation.placed(child, x, y, prefix, places);
			}
		}
	}

	static void reportHidden(MockupLayout layout, DiagramAnimation played, void Function(MermaidDiagnostic) report) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (played == null) {
			throw ArgumentError("ArgumentNullException: played");
		}
		if (report == null) {
			throw ArgumentError("ArgumentNullException: report");
		}
		Set<String> named = <String>{};
		List<AnimationTrack> t19192_l = played.tracks;
		int t19193_n = t19192_l.length;
		for (int t19194_i = 0; t19194_i < t19193_n; t19194_i++) {
			AnimationTrack track = t19192_l[t19194_i];
			{
				List<AnimationElement> t19195_l = track.elements;
				int t19196_n = t19195_l.length;
				for (int t19197_i = 0; t19197_i < t19196_n; t19197_i++) {
					AnimationElement element = t19195_l[t19197_i];
					{
						named.add(element.id);
					}
				}
			}
		}
		Set<MockupElement> reported = <MockupElement>{};
		void walk(MockupNode node, MockupFrame frame, bool hidden, bool parentNamed) {
			if (node.run >= 0) {
				return;
			}
			hidden |= node.box.hidden;
			bool isNamed = false;
			MockupElement? element = null;
			if ((element = node.element) != null) {
				isNamed = named.contains(MockupAnimation.idOf(node, frame.prefix));
				if (((isNamed && hidden) && (!parentNamed)) && reported.add(element!)) {
					String text = MockupAnimation.ownText(element!);
					String? id = null;
					String what = ((id = element!.id) != null) ? "'${id!}'" : ((text.length > 0) ? "the ${element!.tag} '${text}'" : "the ${element!.tag} at line ${element!.line.toString()}");
					MockupState? state = null;
					String where = ((state = frame.state) != null) ? " in the state ${state!.name}" : "";
					report(MockupProblems.warning("HiddenTarget", "The animation names ${what}, which a rule hides${where}, so its action draws nothing. Show it there, or name a box that is drawn.", element!.line, element!.column, 0));
				}
			}
			List<MockupNode> t19201_l = node.children;
			int t19202_n = t19201_l.length;
			for (int t19203_i = 0; t19203_i < t19202_n; t19203_i++) {
				MockupNode child = t19201_l[t19203_i];
				{
					walk(child, frame, hidden, isNamed);
				}
			}
		}
		List<MockupFrame> t19204_l = layout.frames;
		int t19205_n = t19204_l.length;
		for (int t19206_i = 0; t19206_i < t19205_n; t19206_i++) {
			MockupFrame frame = t19204_l[t19206_i];
			{
				walk(frame.root, frame, false, false);
			}
		}
	}
}
