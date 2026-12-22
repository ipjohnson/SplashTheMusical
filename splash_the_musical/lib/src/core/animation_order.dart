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
		List<ScopeElement> t3307_l = scope.elements;
		int t3308_n = t3307_l.length;
		for (int t3309_i = 0; t3309_i < t3308_n; t3309_i++) {
			ScopeElement element = t3307_l[t3309_i];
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
				List<ScopeBranch> t3316_l = branches;
				int t3317_n = t3316_l.length;
				for (int t3318_i = 0; t3318_i < t3317_n; t3318_i++) {
					ScopeBranch branch = t3316_l[t3318_i];
					{
						children.add(branch.child.element.id);
					}
				}
			}
		}
		List<ScopeElement> t3319_l = scope.elements;
		int t3320_n = t3319_l.length;
		for (int t3321_i = 0; t3321_i < t3320_n; t3321_i++) {
			ScopeElement element = t3319_l[t3321_i];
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
		List<ScopeElement> t3322_l = scope.elements;
		int t3323_n = t3322_l.length;
		for (int t3324_i = 0; t3324_i < t3323_n; t3324_i++) {
			ScopeElement element = t3322_l[t3324_i];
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
		(List<String>, Set<String>, Map<String, List<String>>, Set<String>) t3325_t = AnimationOrder.adjacency(nodes, <ScopeElement>[...edges, ...(implied ?? (<ScopeElement>[]))]);
		List<String>? vertices = t3325_t.$1;
		Set<String>? known = t3325_t.$2;
		Map<String, List<String>>? outgoing = t3325_t.$3;
		Set<String>? entered = t3325_t.$4;
		Map<String, int> level = <String, int>{};
		Map<String, int> visits = <String, int>{};
		int last = -1;
		void pass(List<String> roots, int first) {
			Queue<String> queue = Queue<String>();
			List<String> t3326_l = roots;
			int t3327_n = t3326_l.length;
			for (int t3328_i = 0; t3328_i < t3327_n; t3328_i++) {
				String root = t3326_l[t3328_i];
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
				List<String> t3329_l = targets[0]!;
				int t3330_n = t3329_l.length;
				for (int t3331_i = 0; t3331_i < t3330_n; t3331_i++) {
					String target = t3329_l[t3331_i];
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
		List<String> t3332_l = vertices!;
		int t3333_n = t3332_l.length;
		for (int t3334_i = 0; t3334_i < t3333_n; t3334_i++) {
			String vertex = t3332_l[t3334_i];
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
				List<String> t3335_l = members[0]!;
				int t3336_n = t3335_l.length;
				for (int t3337_i = 0; t3337_i < t3336_n; t3337_i++) {
					String member = t3335_l[t3337_i];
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
		List<(ScopeElement, int, int)> t3338_l = visited;
		int t3339_n = t3338_l.length;
		for (int t3340_i = 0; t3340_i < t3339_n; t3340_i++) {
			(ScopeElement, int, int) t3341_e = t3338_l[t3340_i];
			ScopeElement node = t3341_e.$1;
			{
				at(dictionaryGet<String, int>(level, AnimationOrder.key(node!))).add(node!);
			}
		}
		List<ScopeElement> t3342_l = groups;
		int t3343_n = t3342_l.length;
		for (int t3344_i = 0; t3344_i < t3343_n; t3344_i++) {
			ScopeElement group = t3342_l[t3344_i];
			{
				at(groupPosition(AnimationOrder.key(group), 0)).add(group);
			}
		}
		List<ScopeElement> t3345_l = edges;
		int t3346_n = t3345_l.length;
		for (int t3347_i = 0; t3347_i < t3346_n; t3347_i++) {
			ScopeElement edge = t3345_l[t3347_i];
			{
				Int32List source = Int32List(1);
				at(((edge.from != null) && (dictionaryTryGetValue<String, int>(level, edge.from!, source, 0))) ? (source[0] + 1) : 0).add(edge);
			}
		}
		Map<String, String> memberOf = <String, String>{};
		List<ScopeElement> t3348_l = groups;
		int t3349_n = t3348_l.length;
		for (int t3350_i = 0; t3350_i < t3349_n; t3350_i++) {
			ScopeElement group = t3348_l[t3350_i];
			{
				List<List<String>?> members = List<List<String>?>.filled(1, null);
				if (dictionaryTryGetValue<String, List<String>>(children, AnimationOrder.key(group), members, null)) {
					List<String> t3351_l = members[0]!;
					int t3352_n = t3351_l.length;
					for (int t3353_i = 0; t3353_i < t3352_n; t3353_i++) {
						String member = t3351_l[t3353_i];
						{
							if (member != AnimationOrder.key(group)) {
								dictionaryTryAdd(memberOf, member, AnimationOrder.key(group));
							}
						}
					}
				}
			}
		}
		AnimationOrder t3354_new = AnimationOrder(positions, edges);
		t3354_new.groups = memberOf;
		return t3354_new;
	}

	static List<String> longestPath(AnimationScope scope) {
		(List<String>, Set<String>, Map<String, List<String>>, Set<String>) t3355_t = AnimationOrder.adjacency(AnimationOrder.ofKind(scope, 0), AnimationOrder.ofKind(scope, 2));
		List<String>? vertices = t3355_t.$1;
		Map<String, List<String>>? outgoing = t3355_t.$3;
		Set<String>? entered = t3355_t.$4;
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
				List<String> t3356_l = targets ?? (<String>[]);
				int t3357_n = t3356_l.length;
				for (int t3358_i = 0; t3358_i < t3357_n; t3358_i++) {
					String target = t3356_l[t3358_i];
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
		List<String> t3359_l = AnimationOrder.roots(vertices!, entered!);
		int t3360_n = t3359_l.length;
		for (int t3361_i = 0; t3361_i < t3360_n; t3361_i++) {
			String root = t3359_l[t3361_i];
			{
				search(root);
			}
		}
		List<String> t3362_l = vertices!;
		int t3363_n = t3362_l.length;
		for (int t3364_i = 0; t3364_i < t3363_n; t3364_i++) {
			String vertex = t3362_l[t3364_i];
			{
				search(vertex);
			}
		}
		String start = starts[0];
		List<String> t3365_l = starts;
		int t3366_n = t3365_l.length;
		for (int t3367_i = 0; t3367_i < t3366_n; t3367_i++) {
			String candidate = t3365_l[t3367_i];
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
		List<String> t3369_l = vertices;
		int t3370_n = t3369_l.length;
		for (int t3371_i = 0; t3371_i < t3370_n; t3371_i++) {
			String vertex = t3369_l[t3371_i];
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
		List<ScopeElement> t3372_l = nodes;
		int t3373_n = t3372_l.length;
		for (int t3374_i = 0; t3374_i < t3373_n; t3374_i++) {
			ScopeElement node = t3372_l[t3374_i];
			{
				if (known.add(AnimationOrder.key(node))) {
					vertices.add(AnimationOrder.key(node));
				}
			}
		}
		Map<String, List<String>> outgoing = <String, List<String>>{};
		Set<String> entered = <String>{};
		List<ScopeElement> t3375_l = edges;
		int t3376_n = t3375_l.length;
		for (int t3377_i = 0; t3377_i < t3376_n; t3377_i++) {
			ScopeElement edge = t3375_l[t3377_i];
			{
				List<String?> t3378_a = <String?>[edge.from, edge.to];
				int t3379_o = 0;
				int t3380_n = 2;
				for (int t3381_i = 0; t3381_i < t3380_n; t3381_i++) {
					String? end = t3378_a[t3379_o + t3381_i];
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
		List<ScopeElement> t3382_l = AnimationOrder.ofKind(scope, 2);
		int t3383_n = t3382_l.length;
		for (int t3384_i = 0; t3384_i < t3383_n; t3384_i++) {
			ScopeElement edge = t3382_l[t3384_i];
			{
				Int32List to = Int32List(1);
				entering.add((edge, ((edge.to != null) && (dictionaryTryGetValue<String, int>(index, edge.to!, to, 0))) ? to[0] : (-1), entering.length));
			}
		}
		entering.sort(((ScopeElement, int, int) a, (ScopeElement, int, int) b) => (a.$2 != b.$2) ? a.$2.compareTo(b.$2) : a.$3.compareTo(b.$3));
		List<ScopeElement> edges = <ScopeElement>[];
		List<(ScopeElement, int, int)> t3385_l = entering;
		int t3386_n = t3385_l.length;
		for (int t3387_i = 0; t3387_i < t3386_n; t3387_i++) {
			(ScopeElement, int, int) t3388_e = t3385_l[t3387_i];
			ScopeElement edge = t3388_e.$1;
			{
				edges.add(edge!);
			}
		}
		List<ScopeElement> t3389_l = edges;
		int t3390_n = t3389_l.length;
		for (int t3391_i = 0; t3391_i < t3390_n; t3391_i++) {
			ScopeElement edge = t3389_l[t3391_i];
			{
				Int32List to = Int32List(1);
				if (((edge.to != null) && (dictionaryTryGetValue<String, int>(index, edge.to!, to, 0))) && (to[0] >= start)) {
					positions[to[0] - start].add(edge);
				}
			}
		}
		List<ScopeElement> t3392_l = AnimationOrder.ofKind(scope, 1);
		int t3393_n = t3392_l.length;
		for (int t3394_i = 0; t3394_i < t3393_n; t3394_i++) {
			ScopeElement group = t3392_l[t3394_i];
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
			List<ScopeElement> t3395_l = scope.elements;
			int t3396_n = t3395_l.length;
			for (int t3397_i = 0; t3397_i < t3396_n; t3397_i++) {
				ScopeElement element = t3395_l[t3397_i];
				{
					int t3398_p;
					if (((t3398_p = element.element.kind) == 6) || (t3398_p == 7)) {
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
