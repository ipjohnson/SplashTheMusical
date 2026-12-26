// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationOrder {
	late List<List<ScopeElement>> positions;
	late List<ScopeElement> edges;
	Map<String, String> groups = <String, String>{};

	AnimationOrder(List<List<ScopeElement>> Positions, List<ScopeElement> Edges) {
		this.positions = Positions;
		this.edges = Edges;
	}

	AnimationOrder._copy(AnimationOrder other) {
		this.positions = other.positions;
		this.edges = other.edges;
		this.groups = other.groups;
	}

	AnimationOrder copy() {
		return AnimationOrder._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationOrder && this.positions == other.positions && this.edges == other.edges && this.groups == other.groups;
	}

	@override
	int get hashCode => Object.hash(this.positions, this.edges, this.groups);

	static AnimationOrder entries(AnimationScope scope) {
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		List<ScopeElement> t3308_l = scope.elements;
		int t3309_n = t3308_l.length;
		for (int t3310_i = 0; t3310_i < t3309_n; t3310_i++) {
			ScopeElement element = t3308_l[t3310_i];
			{
				positions.add(<ScopeElement>[element]);
			}
		}
		return AnimationOrder(positions, <ScopeElement>[]);
	}

	static AnimationOrder tree(AnimationScope scope, String? from) {
		List<ScopeElement> edges = AnimationOrder.ofKind(scope, 2);
		ScopeElement? root = null;
		if ((root = AnimationOrder.treeRoot(scope, from)) == null) {
			return AnimationOrder(<List<ScopeElement>>[], edges);
		}
		return AnimationOrder(<List<ScopeElement>>[<ScopeElement>[root!], ...scope.levels(root!, null)], edges);
	}

	static PointPick? treePoint(AnimationScope scope) {
		ScopeElement? root = null;
		return (((root = AnimationOrder.treeRoot(scope, null)) != null) && (root!.sourceId != null)) ? PointPick.of(<ScopeElement>[root!]) : null;
	}

	static ScopeElement? treeRoot(AnimationScope scope, String? from) {
		ScopeElement? named = null;
		if (((from != null) && ((named = scope.find(from!)) != null)) && (named!.element.kind == 0)) {
			return named!;
		}
		Set<String> children = <String>{};
		for (final List<ScopeBranch> branches in scope.branches.values) {
			{
				List<ScopeBranch> t3317_l = branches;
				int t3318_n = t3317_l.length;
				for (int t3319_i = 0; t3319_i < t3318_n; t3319_i++) {
					ScopeBranch branch = t3317_l[t3319_i];
					{
						children.add(branch.child.element.id);
					}
				}
			}
		}
		List<ScopeElement> t3320_l = scope.elements;
		int t3321_n = t3320_l.length;
		for (int t3322_i = 0; t3322_i < t3321_n; t3322_i++) {
			ScopeElement element = t3320_l[t3322_i];
			{
				if ((element.element.kind == 0) && (!children.contains(element.element.id))) {
					return element;
				}
			}
		}
		return null;
	}

	static List<ScopeElement> ofKind(AnimationScope scope, int kind) {
		List<ScopeElement> elements = <ScopeElement>[];
		List<ScopeElement> t3323_l = scope.elements;
		int t3324_n = t3323_l.length;
		for (int t3325_i = 0; t3325_i < t3324_n; t3325_i++) {
			ScopeElement element = t3323_l[t3325_i];
			{
				if (element.element.kind == kind) {
					elements.add(element);
				}
			}
		}
		return elements;
	}

	static AnimationOrder graph(AnimationScope scope, Map<String, List<String>> children, String? from, List<ScopeElement>? implied) {
		List<ScopeElement> nodes = AnimationOrder.ofKind(scope, 0);
		List<ScopeElement> groups = AnimationOrder.ofKind(scope, 1);
		List<ScopeElement> edges = AnimationOrder.ofKind(scope, 2);
		(List<String>, Set<String>, Map<String, List<String>>, Set<String>) t3326_t = AnimationOrder.adjacency(nodes, <ScopeElement>[...edges, ...(implied ?? (<ScopeElement>[]))]);
		List<String>? vertices = t3326_t.$1;
		Set<String>? known = t3326_t.$2;
		Map<String, List<String>>? outgoing = t3326_t.$3;
		Set<String>? entered = t3326_t.$4;
		Map<String, int> level = <String, int>{};
		Map<String, int> visits = <String, int>{};
		int last = -1;
		void pass(List<String> roots, int first) {
			Queue<String> queue = Queue<String>();
			List<String> t3327_l = roots;
			int t3328_n = t3327_l.length;
			for (int t3329_i = 0; t3329_i < t3328_n; t3329_i++) {
				String root = t3327_l[t3329_i];
				{
					if (dictionaryTryAdd(level, root, first)) {
						visits[root] = visits.length;
						queue.enqueue(root);
					}
				}
			}
			while (queue.count > 0) {
				String vertex = queue.dequeue();
				last = math.max(last, dictionaryGet<String, int>(level, vertex));
				List<List<String>?> targets = List<List<String>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<String>>(outgoing!, vertex, targets, null))) {
					continue;
				}
				List<String> t3330_l = targets[0]!;
				int t3331_n = t3330_l.length;
				for (int t3332_i = 0; t3332_i < t3331_n; t3332_i++) {
					String target = t3330_l[t3332_i];
					{
						if (dictionaryTryAdd(level, target, (dictionaryGet<String, int>(level, vertex)) + 1)) {
							visits[target] = visits.length;
							queue.enqueue(target);
						}
					}
				}
			}
		}
		List<String> starts = ((from != null) && known!.contains(from!)) ? (<String>[from!]) : AnimationOrder.roots(vertices!, entered!);
		pass(starts, 0);
		List<String> t3333_l = vertices!;
		int t3334_n = t3333_l.length;
		for (int t3335_i = 0; t3335_i < t3334_n; t3335_i++) {
			String vertex = t3333_l[t3335_i];
			{
				if (!level.containsKey(vertex)) {
					pass(<String>[vertex], last + 1);
				}
			}
		}
		Map<String, int> groupPositions = <String, int>{};
		int groupPosition(String id, int depth) {
			Int32List cached = Int32List(1);
			if (dictionaryTryGetValue<String, int>(groupPositions, id, cached, 0)) {
				return cached[0];
			}
			Int32List own = Int32List(1);
			int position = (dictionaryTryGetValue<String, int>(level, id, own, 0)) ? own[0] : 2147483647;
			List<List<String>?> members = List<List<String>?>.filled(1, null);
			if ((depth < 64) && (dictionaryTryGetValue<String, List<String>>(children, id, members, null))) {
				List<String> t3336_l = members[0]!;
				int t3337_n = t3336_l.length;
				for (int t3338_i = 0; t3338_i < t3337_n; t3338_i++) {
					String member = t3336_l[t3338_i];
					{
						Int32List memberLevel = Int32List(1);
						int child = (dictionaryTryGetValue<String, int>(level, member, memberLevel, 0)) ? memberLevel[0] : (children.containsKey(member) ? groupPosition(member, depth + 1) : 2147483647);
						position = math.min(position, child);
					}
				}
			}
			position = (position == 2147483647) ? 0 : position;
			groupPositions[id] = position;
			return position;
		}
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		List<ScopeElement> at(int position) {
			while (positions.length <= position) {
				positions.add(<ScopeElement>[]);
			}
			return positions[position];
		}
		List<(ScopeElement, int, int)> visited = <(ScopeElement, int, int)>[];
		for (int i = 0; i < nodes.length; i++) {
			visited.add((nodes[i], dictionaryGet<String, int>(visits, AnimationOrder.key(nodes[i])), i));
		}
		visited.sort(((ScopeElement, int, int) a, (ScopeElement, int, int) b) => (a.$2 != b.$2) ? a.$2.compareTo(b.$2) : a.$3.compareTo(b.$3));
		List<(ScopeElement, int, int)> t3339_l = visited;
		int t3340_n = t3339_l.length;
		for (int t3341_i = 0; t3341_i < t3340_n; t3341_i++) {
			(ScopeElement, int, int) t3342_e = t3339_l[t3341_i];
			ScopeElement node = t3342_e.$1;
			{
				at(dictionaryGet<String, int>(level, AnimationOrder.key(node!))).add(node!);
			}
		}
		List<ScopeElement> t3343_l = groups;
		int t3344_n = t3343_l.length;
		for (int t3345_i = 0; t3345_i < t3344_n; t3345_i++) {
			ScopeElement group = t3343_l[t3345_i];
			{
				at(groupPosition(AnimationOrder.key(group), 0)).add(group);
			}
		}
		List<ScopeElement> t3346_l = edges;
		int t3347_n = t3346_l.length;
		for (int t3348_i = 0; t3348_i < t3347_n; t3348_i++) {
			ScopeElement edge = t3346_l[t3348_i];
			{
				Int32List source = Int32List(1);
				at(((edge.from != null) && (dictionaryTryGetValue<String, int>(level, edge.from!, source, 0))) ? (source[0] + 1) : 0).add(edge);
			}
		}
		Map<String, String> memberOf = <String, String>{};
		List<ScopeElement> t3349_l = groups;
		int t3350_n = t3349_l.length;
		for (int t3351_i = 0; t3351_i < t3350_n; t3351_i++) {
			ScopeElement group = t3349_l[t3351_i];
			{
				List<List<String>?> members = List<List<String>?>.filled(1, null);
				if (dictionaryTryGetValue<String, List<String>>(children, AnimationOrder.key(group), members, null)) {
					List<String> t3352_l = members[0]!;
					int t3353_n = t3352_l.length;
					for (int t3354_i = 0; t3354_i < t3353_n; t3354_i++) {
						String member = t3352_l[t3354_i];
						{
							if (member != AnimationOrder.key(group)) {
								dictionaryTryAdd(memberOf, member, AnimationOrder.key(group));
							}
						}
					}
				}
			}
		}
		AnimationOrder t3355_new = AnimationOrder(positions, edges);
		t3355_new.groups = memberOf;
		return t3355_new;
	}

	static List<String> longestPath(AnimationScope scope) {
		(List<String>, Set<String>, Map<String, List<String>>, Set<String>) t3356_t = AnimationOrder.adjacency(AnimationOrder.ofKind(scope, 0), AnimationOrder.ofKind(scope, 2));
		List<String>? vertices = t3356_t.$1;
		Map<String, List<String>>? outgoing = t3356_t.$3;
		Set<String>? entered = t3356_t.$4;
		if (vertices!.length == 0) {
			return <String>[];
		}
		Map<String, bool> done = <String, bool>{};
		Map<String, int> length = <String, int>{};
		Map<String, String?> next = <String, String?>{};
		List<String> starts = <String>[];
		void search(String root) {
			if (!dictionaryTryAdd(done, root, false)) {
				return;
			}
			starts.add(root);
			Stack<(String, int)> stack_ = Stack<(String, int)>();
			stack_.push((root, 0));
			List<(String, int)?> top = List<(String, int)?>.filled(1, null);
			while (stack_.tryPop(top, null)) {
				List<String>? targets = outgoing![top[0]!.$1];
				if ((targets != null) && (top[0]!.$2 < targets!.length)) {
					stack_.push((top[0]!.$1, top[0]!.$2 + 1));
					String target = targets![top[0]!.$2];
					if (dictionaryTryAdd(done, target, false)) {
						stack_.push((target, 0));
					}
					continue;
				}
				int best = 1;
				String? bestNext = null;
				List<String> t3357_l = targets ?? (<String>[]);
				int t3358_n = t3357_l.length;
				for (int t3359_i = 0; t3359_i < t3358_n; t3359_i++) {
					String target = t3357_l[t3359_i];
					{
						if ((dictionaryGet<String, bool>(done, target)) && (((dictionaryGet<String, int>(length, target)) + 1) > best)) {
							best = (dictionaryGet<String, int>(length, target)) + 1;
							bestNext = target;
						}
					}
				}
				done[top[0]!.$1] = true;
				length[top[0]!.$1] = best;
				next[top[0]!.$1] = bestNext;
			}
		}
		List<String> t3360_l = AnimationOrder.roots(vertices!, entered!);
		int t3361_n = t3360_l.length;
		for (int t3362_i = 0; t3362_i < t3361_n; t3362_i++) {
			String root = t3360_l[t3362_i];
			{
				search(root);
			}
		}
		List<String> t3363_l = vertices!;
		int t3364_n = t3363_l.length;
		for (int t3365_i = 0; t3365_i < t3364_n; t3365_i++) {
			String vertex = t3363_l[t3365_i];
			{
				search(vertex);
			}
		}
		String start = starts[0];
		List<String> t3366_l = starts;
		int t3367_n = t3366_l.length;
		for (int t3368_i = 0; t3368_i < t3367_n; t3368_i++) {
			String candidate = t3366_l[t3368_i];
			{
				if ((dictionaryGet<String, int>(length, candidate)) > (dictionaryGet<String, int>(length, start))) {
					start = candidate;
				}
			}
		}
		List<String> path = <String>[start];
		String? step = null;
		while ((step = dictionaryGet<String, String?>(next, path[path.length - 1])) != null) {
			path.add(step!);
		}
		return path;
	}

	static String key(ScopeElement node) {
		return node.sourceId ?? node.element.id;
	}

	static List<String> roots(List<String> vertices, Set<String> entered) {
		List<String> roots = <String>[];
		List<String> t3370_l = vertices;
		int t3371_n = t3370_l.length;
		for (int t3372_i = 0; t3372_i < t3371_n; t3372_i++) {
			String vertex = t3370_l[t3372_i];
			{
				if (!entered.contains(vertex)) {
					roots.add(vertex);
				}
			}
		}
		return roots;
	}

	static (List<String>, Set<String>, Map<String, List<String>>, Set<String>) adjacency(List<ScopeElement> nodes, List<ScopeElement> edges) {
		List<String> vertices = <String>[];
		Set<String> known = <String>{};
		List<ScopeElement> t3373_l = nodes;
		int t3374_n = t3373_l.length;
		for (int t3375_i = 0; t3375_i < t3374_n; t3375_i++) {
			ScopeElement node = t3373_l[t3375_i];
			{
				if (known.add(AnimationOrder.key(node))) {
					vertices.add(AnimationOrder.key(node));
				}
			}
		}
		Map<String, List<String>> outgoing = <String, List<String>>{};
		Set<String> entered = <String>{};
		List<ScopeElement> t3376_l = edges;
		int t3377_n = t3376_l.length;
		for (int t3378_i = 0; t3378_i < t3377_n; t3378_i++) {
			ScopeElement edge = t3376_l[t3378_i];
			{
				List<String?> t3379_a = <String?>[edge.from, edge.to];
				int t3380_o = 0;
				int t3381_n = 2;
				for (int t3382_i = 0; t3382_i < t3381_n; t3382_i++) {
					String? end = t3379_a[t3380_o + t3382_i];
					{
						if ((end != null) && known.add(end!)) {
							vertices.add(end!);
						}
					}
				}
				if ((edge.from == null) || (edge.to == null)) {
					continue;
				}
				List<List<String>?> targets = List<List<String>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<String>>(outgoing, edge.from!, targets, null))) {
					outgoing[edge.from!] = targets[0] = <String>[];
				}
				targets[0]!.add(edge.to!);
				entered.add(edge.to!);
			}
		}
		return (vertices, known, outgoing, entered);
	}

	static AnimationOrder landing(AnimationScope scope, String? from) {
		List<ScopeElement> nodes = AnimationOrder.ofKind(scope, 0);
		Map<String, int> index = <String, int>{};
		for (int i = 0; i < nodes.length; i++) {
			dictionaryTryAdd(index, AnimationOrder.key(nodes[i]), i);
		}
		Int32List named = Int32List(1);
		int start = ((from != null) && (dictionaryTryGetValue<String, int>(index, from!, named, 0))) ? named[0] : 0;
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		for (int i = start; i < nodes.length; i++) {
			positions.add(<ScopeElement>[nodes[i]]);
		}
		List<(ScopeElement, int, int)> entering = <(ScopeElement, int, int)>[];
		List<ScopeElement> t3383_l = AnimationOrder.ofKind(scope, 2);
		int t3384_n = t3383_l.length;
		for (int t3385_i = 0; t3385_i < t3384_n; t3385_i++) {
			ScopeElement edge = t3383_l[t3385_i];
			{
				Int32List to = Int32List(1);
				entering.add((edge, ((edge.to != null) && (dictionaryTryGetValue<String, int>(index, edge.to!, to, 0))) ? to[0] : (-1), entering.length));
			}
		}
		entering.sort(((ScopeElement, int, int) a, (ScopeElement, int, int) b) => (a.$2 != b.$2) ? a.$2.compareTo(b.$2) : a.$3.compareTo(b.$3));
		List<ScopeElement> edges = <ScopeElement>[];
		List<(ScopeElement, int, int)> t3386_l = entering;
		int t3387_n = t3386_l.length;
		for (int t3388_i = 0; t3388_i < t3387_n; t3388_i++) {
			(ScopeElement, int, int) t3389_e = t3386_l[t3388_i];
			ScopeElement edge = t3389_e.$1;
			{
				edges.add(edge!);
			}
		}
		List<ScopeElement> t3390_l = edges;
		int t3391_n = t3390_l.length;
		for (int t3392_i = 0; t3392_i < t3391_n; t3392_i++) {
			ScopeElement edge = t3390_l[t3392_i];
			{
				Int32List to = Int32List(1);
				if (((edge.to != null) && (dictionaryTryGetValue<String, int>(index, edge.to!, to, 0))) && (to[0] >= start)) {
					positions[to[0] - start].add(edge);
				}
			}
		}
		List<ScopeElement> t3393_l = AnimationOrder.ofKind(scope, 1);
		int t3394_n = t3393_l.length;
		for (int t3395_i = 0; t3395_i < t3394_n; t3395_i++) {
			ScopeElement group = t3393_l[t3395_i];
			{
				List<List<String>?> members = List<List<String>?>.filled(1, null);
				Int32List first = Int32List(1);
				if ((((dictionaryTryGetValue<String, List<String>>(scope.children, AnimationOrder.key(group), members, null)) && (members[0]!.length > 0)) && (dictionaryTryGetValue<String, int>(index, members[0]![0], first, 0))) && (first[0] >= start)) {
					positions[first[0] - start].add(group);
				}
			}
		}
		return AnimationOrder(<List<ScopeElement>>[...positions], edges);
	}

	static AnimationOrder messages(AnimationScope scope) {
		List<ScopeElement> messages = AnimationOrder.ofKind(scope, 4);
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		Map<String, int> index = <String, int>{};
		for (int i = 0; i < messages.length; i++) {
			positions.add(<ScopeElement>[messages[i]]);
			index[messages[i].element.id] = i;
		}
		if (positions.length > 0) {
			List<ScopeElement> t3396_l = scope.elements;
			int t3397_n = t3396_l.length;
			for (int t3398_i = 0; t3398_i < t3397_n; t3398_i++) {
				ScopeElement element = t3396_l[t3398_i];
				{
					int t3399_p;
					if (((t3399_p = element.element.kind) == 6) || (t3399_p == 7)) {
						Int32List at = Int32List(1);
						String? message = null;
						positions[(((message = element.with_) != null) && (dictionaryTryGetValue<String, int>(index, message!, at, 0))) ? at[0] : 0].add(element);
					}
				}
			}
		}
		return AnimationOrder(<List<ScopeElement>>[...positions], messages);
	}
}
