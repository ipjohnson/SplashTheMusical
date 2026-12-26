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
		List<MockupState> t19355_l = document.states;
		int t19356_n = t19355_l.length;
		for (int t19357_i = 0; t19357_i < t19356_n; t19357_i++) {
			MockupState state = t19355_l[t19357_i];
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
		List<MockupAnimationBox> t19361_l = items;
		int t19362_n = t19361_l.length;
		for (int t19363_i = 0; t19363_i < t19362_n; t19363_i++) {
			MockupAnimationBox item = t19361_l[t19363_i];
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
			List<int> t19365_l = items[i].children;
			int t19366_n = t19365_l.length;
			for (int t19367_i = 0; t19367_i < t19366_n; t19367_i++) {
				int child = t19365_l[t19367_i];
				{
					ScopeElement held = elements[child];
					ScopeElement t19368_c;
					if (prefix.length == 0) {
						t19368_c = held;
					} else {
						ScopeElement t19369_new = held.copy();
						t19369_new.sourceId = held.element.id;
						t19368_c = t19369_new;
					}
					list.add(ScopeBranch(null, t19368_c));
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
				int? t19370_p;
				if (((t19370_p = MockupAnimation.before(items, tops, i)) != null) && (items[t19370_p!].element.tag == "label")) {
					given.add(t19370_p!);
					MockupAnimation.texts(items, t19370_p!, given);
				}
			}
			StringBuffer text = StringBuffer();
			List<int> t19371_l = given;
			int t19372_n = t19371_l.length;
			for (int t19373_i = 0; t19373_i < t19372_n; t19373_i++) {
				int g = t19371_l[t19373_i];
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
			List<int> t19374_l = given;
			int t19375_n = t19374_l.length;
			for (int t19376_i = 0; t19376_i < t19375_n; t19376_i++) {
				int g = t19374_l[t19376_i];
				{
					items[g].caption = items[g].caption ?? ((items[g].label.length > 0) ? items[g].label : null);
					items[g].label = "";
				}
			}
		}
	}

	static void texts(List<MockupAnimationBox> items, int label, List<int> given) {
		List<int> t19377_l = items[label].children;
		int t19378_n = t19377_l.length;
		for (int t19379_i = 0; t19379_i < t19378_n; t19379_i++) {
			int child = t19377_l[t19379_i];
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
			List<int> t19380_l = item.children;
			int t19381_n = t19380_l.length;
			for (int t19382_i = 0; t19382_i < t19381_n; t19382_i++) {
				int child = t19380_l[t19382_i];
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
			List<MockupRun> t19383_l = runs;
			int t19384_n = t19383_l.length;
			for (int t19385_i = 0; t19385_i < t19384_n; t19385_i++) {
				MockupRun run = t19383_l[t19385_i];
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
					MockupElement? t19386_p;
					if (((t19386_p = run.element) != null) && ((inner = t19386_p!.runs) != null)) {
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
					List<ScopeBranch> t19391_l = branches;
					int t19392_n = t19391_l.length;
					for (int t19393_i = 0; t19393_i < t19392_n; t19393_i++) {
						ScopeBranch branch = t19391_l[t19393_i];
						{
							inside.add(branch.child.element.id);
						}
					}
				}
			}
			List<ScopeElement> t19394_l = scope.elements;
			int t19395_n = t19394_l.length;
			for (int t19396_i = 0; t19396_i < t19395_n; t19396_i++) {
				ScopeElement element = t19394_l[t19396_i];
				{
					if (!inside.contains(element.element.id)) {
						tops.add(element);
					}
				}
			}
		}
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		List<ScopeElement> t19397_l = tops;
		int t19398_n = t19397_l.length;
		for (int t19399_i = 0; t19399_i < t19398_n; t19399_i++) {
			ScopeElement top = t19397_l[t19399_i];
			{
				positions.add(<ScopeElement>[top]);
			}
		}
		List<ScopeElement> t19400_l = tops;
		int t19401_n = t19400_l.length;
		for (int t19402_i = 0; t19402_i < t19401_n; t19402_i++) {
			ScopeElement top = t19400_l[t19402_i];
			{
				List<ScopeBranch> t19403_l = (scope.branches[top.element.id]) ?? (<ScopeBranch>[]);
				int t19404_n = t19403_l.length;
				for (int t19405_i = 0; t19405_i < t19404_n; t19405_i++) {
					ScopeBranch branch = t19403_l[t19405_i];
					{
						List<ScopeElement> position = <ScopeElement>[branch.child];
						List<List<ScopeElement>> t19406_l = scope.levels(branch.child, null);
						int t19407_n = t19406_l.length;
						for (int t19408_i = 0; t19408_i < t19407_n; t19408_i++) {
							List<ScopeElement> level = t19406_l[t19408_i];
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
			List<MockupFrame> t19409_l = layout.frames;
			int t19410_n = t19409_l.length;
			for (int t19411_i = 0; t19411_i < t19410_n; t19411_i++) {
				MockupFrame frame = t19409_l[t19411_i];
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
		(double, double) t19412_t = (node.element == null) ? (originX, originY) : MockupRenderer.origin(node, originX, originY);
		double x = t19412_t.$1;
		double y = t19412_t.$2;
		if (node.element != null) {
			dictionaryTryAdd(places, MockupAnimation.idOf(node, prefix), ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x + box.boxWidth, y + box.boxHeight));
		}
		List<MockupNode> t19413_l = node.children;
		int t19414_n = t19413_l.length;
		for (int t19415_i = 0; t19415_i < t19414_n; t19415_i++) {
			MockupNode child = t19413_l[t19415_i];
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
		List<AnimationTrack> t19416_l = played.tracks;
		int t19417_n = t19416_l.length;
		for (int t19418_i = 0; t19418_i < t19417_n; t19418_i++) {
			AnimationTrack track = t19416_l[t19418_i];
			{
				List<AnimationElement> t19419_l = track.elements;
				int t19420_n = t19419_l.length;
				for (int t19421_i = 0; t19421_i < t19420_n; t19421_i++) {
					AnimationElement element = t19419_l[t19421_i];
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
					report(MockupProblems.warning("HiddenTarget", "The animation names ${what}, which a rule hides${where}, so its action draws nothing. Show it there, or name a box that is drawn.", element!.line, element!.column, 0, element!.file));
				}
			}
			List<MockupNode> t19425_l = node.children;
			int t19426_n = t19425_l.length;
			for (int t19427_i = 0; t19427_i < t19426_n; t19427_i++) {
				MockupNode child = t19425_l[t19427_i];
				{
					walk(child, frame, hidden, isNamed);
				}
			}
		}
		List<MockupFrame> t19428_l = layout.frames;
		int t19429_n = t19428_l.length;
		for (int t19430_i = 0; t19430_i < t19429_n; t19430_i++) {
			MockupFrame frame = t19428_l[t19430_i];
			{
				walk(frame.root, frame, false, false);
			}
		}
	}
}
