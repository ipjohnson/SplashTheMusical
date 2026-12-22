// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DreadLevelsEngineRun {
	late LayoutGraph graph;
	DreadCheck? check = null;
	DreadConfig? _dread = null;
	late List<bool> closed;
	int _n = 0;
	final Map<int, DreadLevelsEngineLevel> _levels = <int, DreadLevelsEngineLevel>{};
	late final List<List<DreadLevelsEngineHop>?> _ways;
	final DreadScratch _scratch = DreadScratch();
	final DreadOptions _options = DreadOptions();
	int _undeclared = 0;
	double margin = 0.0;
	double strip = 0.0;

	DreadLevelsEngineRun(LayoutGraph graph, DreadCheck? check, DreadConfig? dread, List<bool> closed) {
		this.graph = graph;
		this.check = check;
		this._dread = dread;
		this.closed = closed;
		this._n = graph.nodes.length;
		this._ways = List<List<DreadLevelsEngineHop>?>.filled(graph.edges.length, null);
		this.margin = DreadLevelsEngineRun.room((dread == null) ? null : dread!.levels.margin, 16.0);
		this.strip = DreadLevelsEngineRun.room((dread == null) ? null : dread!.levels.strip, 12.0);
	}

	static double room(double? value, double otherwise) {
		return (((value != null) && (value! >= 0.0)) && value!.isFinite) ? value! : otherwise;
	}

	DreadLevelsEngineLevel get top {
		return dictionaryGet<int, DreadLevelsEngineLevel>(this._levels, -1);
	}

	int get stubBase {
		return this._n + this.graph.groups.length;
	}

	int levelOf(int item) {
		return (item < this._n) ? this.graph.nodes[item].group : this.graph.groups[item - this._n].group;
	}

	int declared(int item) {
		if (item < this._n) {
			return (this.graph.nodes[item].declared >= 0) ? this.graph.nodes[item].declared : (this._undeclared + item);
		}
		int least = 2147483647;
		LayoutGroup group = this.graph.groups[item - this._n];
		List<int> t8616_l = group.nodes;
		int t8617_n = t8616_l.length;
		for (int t8618_i = 0; t8618_i < t8617_n; t8618_i++) {
			int v = t8616_l[t8618_i];
			{
				least = math.min(least, this.declared(v));
			}
		}
		List<int> t8619_l = group.groups;
		int t8620_n = t8619_l.length;
		for (int t8621_i = 0; t8621_i < t8620_n; t8621_i++) {
			int g = t8619_l[t8621_i];
			{
				least = math.min(least, this.declared(this._n + g));
			}
		}
		return least;
	}

	int order(DreadLevelsEngineLevel level, int code) {
		if (code < this.stubBase) {
			return this.declared(code);
		}
		DreadLevelsEngineStub stub = level.stubs[code - this.stubBase];
		return ((stub.out_ ? 2 : 1) * 2147483647) + (this.declared(stub.far));
	}

	bool isGroup(int item) {
		return (item >= this._n) || this.closed[item];
	}

	void plan() {
		List<LayoutNode> t8622_l = this.graph.nodes;
		int t8623_n = t8622_l.length;
		for (int t8624_i = 0; t8624_i < t8623_n; t8624_i++) {
			LayoutNode node = t8622_l[t8624_i];
			{
				this._undeclared = math.max(this._undeclared, node.declared + 1);
			}
		}
		int undeclaredEdge = 0;
		List<LayoutEdge> t8625_l = this.graph.edges;
		int t8626_n = t8625_l.length;
		for (int t8627_i = 0; t8627_i < t8626_n; t8627_i++) {
			LayoutEdge edge = t8625_l[t8627_i];
			{
				undeclaredEdge = math.max(undeclaredEdge, edge.declared + 1);
			}
		}
		for (int g = -1; g < this.graph.groups.length; g++) {
			DreadLevelsEngineLevel level = DreadLevelsEngineLevel();
			level.group = g;
			this._levels[g] = level;
		}
		List<(int, int)> items = <(int, int)>[];
		for (int v = 0; v < this._n; v++) {
			items.add((this.declared(v), v));
		}
		for (int g = 0; g < this.graph.groups.length; g++) {
			items.add((this.declared(this._n + g), this._n + g));
		}
		items.sort(((int, int) a, (int, int) b) => (a.$1 != b.$1) ? a.$1.compareTo(b.$1) : b.$2.compareTo(a.$2));
		List<(int, int)> t8628_l = items;
		int t8629_n = t8628_l.length;
		for (int t8630_i = 0; t8630_i < t8629_n; t8630_i++) {
			(int, int) t8631_e = t8628_l[t8630_i];
			int item = t8631_e.$2;
			{
				(dictionaryGet<int, DreadLevelsEngineLevel>(this._levels, this.levelOf(item))).items.add(item);
			}
		}
		for (int e = 0; e < this.graph.edges.length; e++) {
			if (this.check != null) {
				this.check!.tick();
			}
			LayoutEdge edge = this.graph.edges[e];
			int a = (edge.source >= 0) ? edge.source : (this._n + edge.sourceGroup);
			int b = (edge.target >= 0) ? edge.target : (this._n + edge.targetGroup);
			List<int> up = this.chain(a);
			List<int> down = this.chain(b);
			(int, int) t8632_t = this.meet(up, down);
			int i = t8632_t.$1;
			int j = t8632_t.$2;
			if (i < 0) {
				continue;
			}
			int declared = (edge.declared >= 0) ? edge.declared : (undeclaredEdge + e);
			List<DreadLevelsEngineHop> way = <DreadLevelsEngineHop>[];
			bool own = (((i == 0) && (j == 0)) && (!this.isGroup(up[0]))) && (!this.isGroup(down[0]));
			String key = own ? "e${e}" : "${up[i]}>${down[j]}";
			for (int t = 0; t < i; t++) {
				DreadLevelsEngineLevel level = dictionaryGet<int, DreadLevelsEngineLevel>(this._levels, this.levelOf(up[t]));
				DreadLevelsEngineStub stub = DreadLevelsEngineRun.stubIn(level, key, true, down[j]);
				way.add(DreadLevelsEngineHop.ofDreadLevelsEngineLevelDreadLevelsEngineLineDreadLevelsEngineStubDreadLevelsEngineStub(level, DreadLevelsEngineRun.lineIn(level, "${up[t]}>${key}", up[t], this.stubBase + (dictionaryGet<String, int>(level.stubOf, DreadLevelsEngineRun.stubKey(key, true))), e, declared, false), null, stub));
			}
			DreadLevelsEngineLevel common = dictionaryGet<int, DreadLevelsEngineLevel>(this._levels, this.levelOf(up[i]));
			way.add(DreadLevelsEngineHop.ofDreadLevelsEngineLevelDreadLevelsEngineLineDreadLevelsEngineStubDreadLevelsEngineStub(common, DreadLevelsEngineRun.lineIn(common, key, up[i], down[j], e, declared, own), null, null));
			for (int t = j - 1; t >= 0; t--) {
				DreadLevelsEngineLevel level = dictionaryGet<int, DreadLevelsEngineLevel>(this._levels, this.levelOf(down[t]));
				DreadLevelsEngineStub stub = DreadLevelsEngineRun.stubIn(level, key, false, up[i]);
				way.add(DreadLevelsEngineHop.ofDreadLevelsEngineLevelDreadLevelsEngineLineDreadLevelsEngineStubDreadLevelsEngineStub(level, DreadLevelsEngineRun.lineIn(level, "${key}>${down[t]}", this.stubBase + (dictionaryGet<String, int>(level.stubOf, DreadLevelsEngineRun.stubKey(key, false))), down[t], e, declared, false), stub, null));
			}
			this._ways[e] = way;
		}
		for (int e = 0; e < this.graph.edges.length; e++) {
			List<DreadLevelsEngineHop>? way = this._ways[e];
			if (((way == null) || (way!.length < 2)) || (DreadLevelsEngineRun.centre(this.graph.edges[e]) == null)) {
				continue;
			}
			int middle = DreadLevelsEngineRun.middle(way!);
			List<int> order = <int>[];
			for (int t = 0; t < middle; t++) {
				order.add(t);
			}
			for (int t = way!.length - 1; t > middle; t--) {
				order.add(t);
			}
			order.add(middle);
			List<int> t8633_l = order;
			int t8634_n = t8633_l.length;
			for (int t8635_i = 0; t8635_i < t8634_n; t8635_i++) {
				int t = t8633_l[t8635_i];
				{
					DreadLevelsEngineLine line = way![t].line;
					if ((line.edges.length == 1) && (line.label < 0)) {
						line.label = e;
						break;
					}
				}
			}
		}
		for (final DreadLevelsEngineLevel level in this._levels.values) {
			{
				List<DreadLevelsEngineLine> t8636_l = level.lines;
				int t8637_n = t8636_l.length;
				for (int t8638_i = 0; t8638_i < t8637_n; t8638_i++) {
					DreadLevelsEngineLine line = t8636_l[t8638_i];
					{
						if (line.a >= this.stubBase) {
							level.stubs[line.a - this.stubBase].legs++;
						}
						if (line.b >= this.stubBase) {
							level.stubs[line.b - this.stubBase].legs++;
						}
					}
				}
			}
		}
	}

	static int middle(List<DreadLevelsEngineHop> way) {
		int middle = 0;
		while (way[middle].exit != null) {
			middle++;
		}
		return middle;
	}

	static String stubKey(String key, bool leaving) {
		return leaving ? "o${key}" : "i${key}";
	}

	static DreadLevelsEngineStub stubIn(DreadLevelsEngineLevel level, String key, bool leaving, int far) {
		String name = DreadLevelsEngineRun.stubKey(key, leaving);
		Int32List index = Int32List(1);
		if (!(dictionaryTryGetValue<String, int>(level.stubOf, name, index, 0))) {
			index[0] = level.stubs.length;
			level.stubOf[name] = index[0];
			DreadLevelsEngineStub t8639_new = DreadLevelsEngineStub();
			t8639_new.key = key;
			t8639_new.out_ = leaving;
			t8639_new.far = far;
			t8639_new.pin = leaving ? 2 : 1;
			level.stubs.add(t8639_new);
		}
		return level.stubs[index[0]];
	}

	static DreadLevelsEngineLine lineIn(DreadLevelsEngineLevel level, String key, int a, int b, int edge, int declared, bool own) {
		Int32List index = Int32List(1);
		if (!(dictionaryTryGetValue<String, int>(level.lineOf, key, index, 0))) {
			index[0] = level.lines.length;
			level.lineOf[key] = index[0];
			DreadLevelsEngineLine t8640_new = DreadLevelsEngineLine();
			t8640_new.key = key;
			t8640_new.a = a;
			t8640_new.b = b;
			t8640_new.own = own;
			level.lines.add(t8640_new);
		}
		DreadLevelsEngineLine line = level.lines[index[0]];
		line.edges.add(edge);
		line.declared = math.min(line.declared, declared);
		return line;
	}

	List<int> chain(int item) {
		List<int> chain = <int>[item];
		for (int g = this.levelOf(item); g >= 0; g = this.graph.groups[g].group) {
			chain.add(this._n + g);
		}
		return chain;
	}

	(int, int) meet(List<int> up, List<int> down) {
		for (int i = 0; i < up.length; i++) {
			for (int j = 0; j < down.length; j++) {
				if (up[i] == down[j]) {
					return (((i == 0) && (j == 0)) && (up[0] < this._n)) ? (0, 0) : (-1, -1);
				}
				if (this.levelOf(up[i]) == this.levelOf(down[j])) {
					return (i, j);
				}
			}
		}
		return (-1, -1);
	}

	static LayoutLabel? centre(LayoutEdge edge) {
		List<LayoutLabel> t8642_l = edge.labels;
		int t8643_n = t8642_l.length;
		for (int t8644_i = 0; t8644_i < t8643_n; t8644_i++) {
			LayoutLabel label = t8642_l[t8644_i];
			{
				if ((label.placement == 0) && (label.width > 0.0)) {
					return label;
				}
			}
		}
		return null;
	}

	static bool horizontal(int direction) {
		return (direction == 2) || (direction == 3);
	}

	static bool backward(int direction) {
		return (direction == 3) || (direction == 1);
	}

	void lay(int g) {
		DreadLevelsEngineLevel level = dictionaryGet<int, DreadLevelsEngineLevel>(this._levels, g);
		int? t8645_p = null;
		level.direction = (((g >= 0) && (level.stubs.length == 0)) && ((t8645_p = this.graph.groups[g].direction) != null)) ? t8645_p! : this.graph.direction;
		this.dread(level, true);
		List<DreadLevelsEngineLine> t8646_l = level.lines;
		int t8647_n = t8646_l.length;
		for (int t8648_i = 0; t8648_i < t8647_n; t8648_i++) {
			DreadLevelsEngineLine line = t8646_l[t8648_i];
			{
				this.side(level, line, line.a, true);
				this.side(level, line, line.b, false);
			}
		}
		List<int> t8649_l = level.items;
		int t8650_n = t8649_l.length;
		for (int t8651_i = 0; t8651_i < t8650_n; t8651_i++) {
			int item = t8649_l[t8651_i];
			{
				if (item >= this._n) {
					this.lay(item - this._n);
				}
			}
		}
		this.dread(level, false);
		double pad = (g >= 0) ? this.graph.groups[g].padding : 0.0;
		double title = (g >= 0) ? this.graph.groups[g].labelHeight : 0.0;
		bool first = false;
		bool last = false;
		List<DreadLevelsEngineStub> t8652_l = level.stubs;
		int t8653_n = t8652_l.length;
		for (int t8654_i = 0; t8654_i < t8653_n; t8654_i++) {
			DreadLevelsEngineStub stub = t8652_l[t8654_i];
			{
				first = first || (stub.pin == 1);
				last = last || (stub.pin == 2);
			}
		}
		double before = (DreadLevelsEngineRun.backward(level.direction) ? last : first) ? this.strip : 0.0;
		double after = (DreadLevelsEngineRun.backward(level.direction) ? first : last) ? this.strip : 0.0;
		bool horizontal = DreadLevelsEngineRun.horizontal(level.direction);
		level.insetX = pad + (horizontal ? before : 0.0);
		level.insetY = (pad + title) + (horizontal ? 0.0 : before);
		level.frameWidth = math.max((level.width + (2.0 * pad)) + (horizontal ? (before + after) : 0.0), (g >= 0) ? (this.graph.groups[g].labelWidth + (2.0 * pad)) : 0.0);
		level.frameHeight = ((level.height + (2.0 * pad)) + title) + (horizontal ? 0.0 : (before + after));
	}

	static String connection(DreadLevelsEngineLevel level, DreadLevelsEngineLine line, int stubBase) {
		return (line.a >= stubBase) ? level.stubs[line.a - stubBase].key : ((line.b >= stubBase) ? level.stubs[line.b - stubBase].key : line.key);
	}

	void side(DreadLevelsEngineLevel level, DreadLevelsEngineLine line, int item, bool atA) {
		if (((item < this._n) || (item >= this.stubBase)) || (line.points.length == 0)) {
			return;
		}
		DreadLevelsEngineLevel inner = dictionaryGet<int, DreadLevelsEngineLevel>(this._levels, item - this._n);
		Int32List index = Int32List(1);
		if (!(dictionaryTryGetValue<String, int>(inner.stubOf, DreadLevelsEngineRun.stubKey(DreadLevelsEngineRun.connection(level, line, this.stubBase), atA), index, 0))) {
			return;
		}
		(double, double, double, double) t8655_t = dictionaryGet<int, (double, double, double, double)>(level.boxes, item);
		double box_1 = t8655_t.$1;
		double box_2 = t8655_t.$2;
		double box_3 = t8655_t.$3;
		double box_4 = t8655_t.$4;
		LayoutPoint point = atA ? line.points[0] : line.points[line.points.length - 1];
		double along = DreadLevelsEngineRun.horizontal(level.direction) ? (point.x - box_1) : (point.y - box_2);
		if (DreadLevelsEngineRun.backward(level.direction)) {
			along = -along;
		}
		inner.stubs[index[0]].pin = (along < 0.0) ? 1 : 2;
		inner.stubs[index[0]].across = DreadLevelsEngineRun.horizontal(level.direction) ? point.y : point.x;
	}

	static double across(DreadLevelsEngineLevel outer, DreadLevelsEngineLevel inner, DreadLevelsEngineStub stub) {
		return DreadLevelsEngineRun.horizontal(outer.direction) ? ((inner.insetY + stub.y) - (inner.frameHeight / 2.0)) : ((inner.insetX + stub.x) - (inner.frameWidth / 2.0));
	}

	void dread(DreadLevelsEngineLevel level, bool first) {
		bool horizontal = DreadLevelsEngineRun.horizontal(level.direction);
		Map<int, int> at = <int, int>{};
		LayoutGraph sub = LayoutGraph();
		sub.direction = level.direction;
		sub.nodeSpacing = this.graph.nodeSpacing;
		sub.rankSpacing = this.graph.rankSpacing;
		bool groups = false;
		List<int> t8656_l = level.items;
		int t8657_n = t8656_l.length;
		for (int t8658_i = 0; t8658_i < t8657_n; t8658_i++) {
			int item = t8656_l[t8658_i];
			{
				at[item] = sub.nodes.length;
				groups = groups || this.isGroup(item);
				if (item < this._n) {
					LayoutNode node = this.graph.nodes[item];
					LayoutNode t8659_c;
					if (first && this.closed[item]) {
						LayoutNode t8660_new = LayoutNode();
						t8660_new.id = node.id;
						t8660_new.width = 120.0;
						t8660_new.height = 60.0;
						t8660_new.declared = sub.nodes.length;
						t8659_c = t8660_new;
					} else {
						LayoutNode t8661_new = LayoutNode();
						t8661_new.id = node.id;
						t8661_new.width = node.width;
						t8661_new.height = node.height;
						t8661_new.outline = node.outline;
						t8661_new.declared = sub.nodes.length;
						t8659_c = t8661_new;
					}
					sub.nodes.add(t8659_c);
				} else {
					DreadLevelsEngineLevel inner = dictionaryGet<int, DreadLevelsEngineLevel>(this._levels, item - this._n);
					LayoutNode t8662_new = LayoutNode();
					t8662_new.id = this.graph.groups[item - this._n].id;
					t8662_new.width = first ? 120.0 : (inner.frameWidth + (2.0 * this.margin));
					t8662_new.height = first ? 60.0 : (inner.frameHeight + (2.0 * this.margin));
					t8662_new.declared = sub.nodes.length;
					sub.nodes.add(t8662_new);
				}
			}
		}
		List<(int, double, int, int)> stubs = <(int, double, int, int)>[];
		for (int s = 0; s < level.stubs.length; s++) {
			stubs.add((level.stubs[s].pin, level.stubs[s].across, this.order(level, this.stubBase + s), s));
		}
		stubs.sort(((int, double, int, int) a, (int, double, int, int) b) => (a.$1 != b.$1) ? a.$1.compareTo(b.$1) : ((a.$2 != b.$2) ? NumberCompare.compareToDoubleDouble(a.$2, b.$2) : ((a.$3 != b.$3) ? a.$3.compareTo(b.$3) : a.$4.compareTo(b.$4))));
		Int32List sides = Int32List(3);
		List<(int, double, int, int)> t8663_l = stubs;
		int t8664_n = t8663_l.length;
		for (int t8665_i = 0; t8665_i < t8664_n; t8665_i++) {
			(int, double, int, int) t8666_e = t8663_l[t8665_i];
			int stub_1 = t8666_e.$1;
			double stub_2 = t8666_e.$2;
			int stub_3 = t8666_e.$3;
			int stub_4 = t8666_e.$4;
			{
				sides[stub_1]++;
			}
		}
		Int32List placed = Int32List(3);
		Map<int, double> places = <int, double>{};
		List<(int, double, int, int)> t8667_l = stubs;
		int t8668_n = t8667_l.length;
		for (int t8669_i = 0; t8669_i < t8668_n; t8669_i++) {
			(int, double, int, int) t8670_e = t8667_l[t8669_i];
			int pin = t8670_e.$1;
			int s = t8670_e.$4;
			{
				at[this.stubBase + s] = sub.nodes.length;
				places[sub.nodes.length] = (sides[pin] <= 1) ? 0.5 : ((placed[pin].toDouble()) / ((sides[pin] - 1).toDouble()));
				placed[pin]++;
				double across = ((math.max(level.stubs[s].legs, 1) - 1).toDouble()) * 12.0;
				LayoutNode t8671_new = LayoutNode();
				t8671_new.id = "stub${s}";
				t8671_new.width = horizontal ? 0.0 : across;
				t8671_new.height = horizontal ? across : 0.0;
				t8671_new.declared = sub.nodes.length;
				sub.nodes.add(t8671_new);
			}
		}
		List<(int, int)> lines = <(int, int)>[];
		for (int l = 0; l < level.lines.length; l++) {
			lines.add((level.lines[l].declared, l));
		}
		lines.sort(((int, int) a, (int, int) b) => (a.$1 != b.$1) ? a.$1.compareTo(b.$1) : a.$2.compareTo(b.$2));
		Int32List edgeAt = Int32List(level.lines.length);
		List<(int, int)> t8672_l = lines;
		int t8673_n = t8672_l.length;
		for (int t8674_i = 0; t8674_i < t8673_n; t8674_i++) {
			(int, int) t8675_e = t8672_l[t8674_i];
			int index = t8675_e.$2;
			{
				DreadLevelsEngineLine line = level.lines[index];
				edgeAt[index] = sub.edges.length;
				line.flipped = ((line.b >= this.stubBase) && (level.stubs[line.b - this.stubBase].pin == 1)) || ((line.a >= this.stubBase) && (level.stubs[line.a - this.stubBase].pin == 2));
				LayoutEdge one = this.graph.edges[line.edges[0]];
				bool invisible = true;
				List<int> t8676_l = line.edges;
				int t8677_n = t8676_l.length;
				for (int t8678_i = 0; t8678_i < t8677_n; t8678_i++) {
					int e = t8676_l[t8678_i];
					{
						invisible = invisible && this.graph.edges[e].invisible;
					}
				}
				LayoutEdge edge = LayoutEdge();
				edge.id = line.key;
				edge.source = dictionaryGet<int, int>(at, line.flipped ? line.b : line.a);
				edge.target = dictionaryGet<int, int>(at, line.flipped ? line.a : line.b);
				edge.minLength = line.own ? one.minLength : 1.0;
				edge.invisible = invisible;
				edge.line = one.line;
				edge.sourceMarker = line.own ? one.sourceMarker : 0.0;
				edge.targetMarker = (line.own || ((line.b < this._n) && (!line.flipped))) ? one.targetMarker : 0.0;
				edge.declared = sub.edges.length;
				if ((!first) && line.own) {
					List<LayoutLabel> t8679_l = one.labels;
					int t8680_n = t8679_l.length;
					for (int t8681_i = 0; t8681_i < t8680_n; t8681_i++) {
						LayoutLabel label = t8679_l[t8681_i];
						{
							LayoutLabel t8682_new = LayoutLabel();
							t8682_new.placement = label.placement;
							t8682_new.width = label.width;
							t8682_new.height = label.height;
							edge.labels.add(t8682_new);
						}
					}
				} else {
					LayoutLabel? centre = null;
					if (((!first) && (line.label >= 0)) && ((centre = DreadLevelsEngineRun.centre(this.graph.edges[line.label])) != null)) {
						LayoutLabel t8684_new = LayoutLabel();
						t8684_new.placement = 0;
						t8684_new.width = centre!.width;
						t8684_new.height = centre!.height;
						edge.labels.add(t8684_new);
					}
				}
				sub.edges.add(edge);
			}
		}
		List<Int32List?> slots = List<Int32List?>.filled(1, null);
		DreadInput input = DreadLayoutEngine.input(sub, slots);
		input.compaction = DreadLayoutEngine.compaction(this._dread);
		DreadHolds? holds = (groups || (level.stubs.length > 0)) ? (DreadHolds()) : null;
		if ((holds != null) && (level.stubs.length > 0)) {
			Int32List pins = Int32List(sub.nodes.length);
			for (int s = 0; s < level.stubs.length; s++) {
				pins[dictionaryGet<int, int>(at, this.stubBase + s)] = level.stubs[s].pin;
			}
			holds!.nodePin = pins;
		}
		if ((holds != null) && (first ? (places.length > 0) : (level.kept.length > 0))) {
			Float64List held = Float64List(sub.nodes.length);
			held.fillRange(0, held.length, double.nan);
			if (first) {
				for (final MapEntry(key: index, value: place) in places.entries) {
					{
						held[index] = place;
					}
				}
			} else {
				for (final MapEntry(key: code, value: index) in at.entries) {
					{
						held[index] = dictionaryGet<int, double>(level.kept, code);
					}
				}
			}
			holds!.nodePlace = held;
			holds!.placeWeight = 1000.0;
		}
		if ((!first) && (holds != null)) {
			List<bool> given = List<bool>.filled(sub.nodes.length, false);
			Float64List sources = Float64List(sub.edges.length);
			Float64List targets = Float64List(sub.edges.length);
			sources.fillRange(0, sources.length, double.nan);
			targets.fillRange(0, targets.length, double.nan);
			for (int l = 0; l < level.lines.length; l++) {
				DreadLevelsEngineLine line = level.lines[l];
				String key = DreadLevelsEngineRun.connection(level, line, this.stubBase);
				if ((line.a >= this._n) && (line.a < this.stubBase)) {
					DreadLevelsEngineLevel from = dictionaryGet<int, DreadLevelsEngineLevel>(this._levels, line.a - this._n);
					Int32List leaves = Int32List(1);
					if (dictionaryTryGetValue<String, int>(from.stubOf, DreadLevelsEngineRun.stubKey(key, true), leaves, 0)) {
						given[dictionaryGet<int, int>(at, line.a)] = true;
						Float64List ports = line.flipped ? targets : sources;
						ports[edgeAt[l]] = DreadLevelsEngineRun.across(level, from, from.stubs[leaves[0]]);
					}
				}
				if ((line.b >= this._n) && (line.b < this.stubBase)) {
					DreadLevelsEngineLevel to = dictionaryGet<int, DreadLevelsEngineLevel>(this._levels, line.b - this._n);
					Int32List enters = Int32List(1);
					if (dictionaryTryGetValue<String, int>(to.stubOf, DreadLevelsEngineRun.stubKey(key, false), enters, 0)) {
						given[dictionaryGet<int, int>(at, line.b)] = true;
						Float64List ports = line.flipped ? sources : targets;
						ports[edgeAt[l]] = DreadLevelsEngineRun.across(level, to, to.stubs[enters[0]]);
					}
				}
			}
			holds!.nodePortsGiven = given;
			holds!.edgeSourcePort = sources;
			holds!.edgeTargetPort = targets;
		}
		DreadResult result = DreadLayout.runDreadInputDreadScratchDreadOptionsDreadCheckDreadHolds(input, this._scratch, this._options, this.check, holds);
		if (first) {
			level.kept.clear();
			if (holds != null) {
				for (final MapEntry(key: code, value: index) in at.entries) {
					{
						int rank = this._scratch.nodeRank[index];
						int count = this._scratch.rankStart[rank + 1] - this._scratch.rankStart[rank];
						level.kept[code] = (count <= 1) ? 0.5 : ((this._scratch.itemPlace[this._scratch.nodeItem[index]].toDouble()) / ((count - 1).toDouble()));
					}
				}
			}
		}
		DreadLayoutEngine.write(sub, result, slots[0]!);
		level.boxes.clear();
		List<int> t8688_l = level.items;
		int t8689_n = t8688_l.length;
		for (int t8690_i = 0; t8690_i < t8689_n; t8690_i++) {
			int item = t8688_l[t8690_i];
			{
				LayoutNode node = sub.nodes[dictionaryGet<int, int>(at, item)];
				level.boxes[item] = (node.x, node.y, node.width, node.height);
			}
		}
		for (int s = 0; s < level.stubs.length; s++) {
			level.stubs[s].x = sub.nodes[dictionaryGet<int, int>(at, this.stubBase + s)].x;
			level.stubs[s].y = sub.nodes[dictionaryGet<int, int>(at, this.stubBase + s)].y;
		}
		for (int l = 0; l < level.lines.length; l++) {
			DreadLevelsEngineLine line = level.lines[l];
			line.points.clear();
			listAddRange(line.points, sub.edges[edgeAt[l]].points);
			if (line.flipped) {
				listReverse(line.points);
			}
			line.labels.clear();
			List<LayoutLabel> t8691_l = sub.edges[edgeAt[l]].labels;
			int t8692_n = t8691_l.length;
			for (int t8693_i = 0; t8693_i < t8692_n; t8693_i++) {
				LayoutLabel label = t8691_l[t8693_i];
				{
					line.labels.add(LayoutPoint.ofDoubleDouble(label.x, label.y));
				}
			}
		}
		level.width = sub.width;
		level.height = sub.height;
	}

	void place(int g, double x, double y) {
		DreadLevelsEngineLevel level = dictionaryGet<int, DreadLevelsEngineLevel>(this._levels, g);
		level.originX = x;
		level.originY = y;
		List<int> t8694_l = level.items;
		int t8695_n = t8694_l.length;
		for (int t8696_i = 0; t8696_i < t8695_n; t8696_i++) {
			int item = t8694_l[t8696_i];
			{
				(double, double, double, double) t8697_t = dictionaryGet<int, (double, double, double, double)>(level.boxes, item);
				double box_1 = t8697_t.$1;
				double box_2 = t8697_t.$2;
				double box_3 = t8697_t.$3;
				double box_4 = t8697_t.$4;
				if (item < this._n) {
					this.graph.nodes[item].x = x + box_1;
					this.graph.nodes[item].y = y + box_2;
					continue;
				}
				LayoutGroup group = this.graph.groups[item - this._n];
				DreadLevelsEngineLevel inner = dictionaryGet<int, DreadLevelsEngineLevel>(this._levels, item - this._n);
				group.x = x + box_1;
				group.y = y + box_2;
				group.width = box_3 - (2.0 * this.margin);
				group.height = box_4 - (2.0 * this.margin);
				this.place(item - this._n, (group.x - (group.width / 2.0)) + inner.insetX, (group.y - (group.height / 2.0)) + inner.insetY);
			}
		}
	}

	(LayoutPoint, LayoutPoint) ends(DreadLevelsEngineLevel level, DreadLevelsEngineStub stub) {
		LayoutGroup group = this.graph.groups[level.group];
		LayoutPoint at = LayoutPoint.ofDoubleDouble(level.originX + stub.x, level.originY + stub.y);
		bool first = (stub.pin == 1) != DreadLevelsEngineRun.backward(level.direction);
		return DreadLevelsEngineRun.horizontal(level.direction) ? (at, LayoutPoint.ofDoubleDouble(first ? ((group.x - (group.width / 2.0)) - this.margin) : ((group.x + (group.width / 2.0)) + this.margin), at.y)) : (at, LayoutPoint.ofDoubleDouble(at.x, first ? ((group.y - (group.height / 2.0)) - this.margin) : ((group.y + (group.height / 2.0)) + this.margin)));
	}

	void routes() {
		for (int e = 0; e < this.graph.edges.length; e++) {
			if (this.check != null) {
				this.check!.tick();
			}
			LayoutEdge edge = this.graph.edges[e];
			edge.points.clear();
			List<DreadLevelsEngineHop>? way = this._ways[e];
			if (way == null) {
				(double, double) t8699_t = this.end(edge.source, edge.sourceGroup);
				double ax = t8699_t.$1;
				double ay = t8699_t.$2;
				(double, double) t8700_t = this.end(edge.target, edge.targetGroup);
				double bx = t8700_t.$1;
				double by = t8700_t.$2;
				edge.points.add(LayoutPoint.ofDoubleDouble(ax, ay));
				edge.points.add(LayoutPoint.ofDoubleDouble(bx, by));
				DreadLevelsEngineRun.label(edge, DreadLevelsEngineRun.along(edge.points, 0.5));
				continue;
			}
			List<LayoutPoint> points = <LayoutPoint>[];
			bool carried = false;
			LayoutPoint label = LayoutPoint.ofDoubleDouble(0.0, 0.0);
			List<DreadLevelsEngineHop> t8701_l = way!;
			int t8702_n = t8701_l.length;
			for (int t8703_i = 0; t8703_i < t8702_n; t8703_i++) {
				DreadLevelsEngineHop hop = t8701_l[t8703_i];
				{
					DreadLevelsEngineLevel level = hop.level;
					DreadLevelsEngineStub? enter = null;
					if ((enter = hop.enter) != null) {
						(LayoutPoint, LayoutPoint) t8705_t = this.ends(level, enter!);
						LayoutPoint stub = t8705_t.$1;
						LayoutPoint border = t8705_t.$2;
						points.add(border);
						points.add(stub);
					}
					List<LayoutPoint> t8706_l = hop.line.points;
					int t8707_n = t8706_l.length;
					for (int t8708_i = 0; t8708_i < t8707_n; t8708_i++) {
						LayoutPoint p = t8706_l[t8708_i];
						{
							points.add(LayoutPoint.ofDoubleDouble(level.originX + p.x, level.originY + p.y));
						}
					}
					if ((hop.line.label == e) && (hop.line.labels.length > 0)) {
						carried = true;
						label = LayoutPoint.ofDoubleDouble(level.originX + hop.line.labels[0].x, level.originY + hop.line.labels[0].y);
					}
					DreadLevelsEngineStub? exit = null;
					if ((exit = hop.exit) != null) {
						(LayoutPoint, LayoutPoint) t8710_t = this.ends(level, exit!);
						LayoutPoint stub = t8710_t.$1;
						LayoutPoint border = t8710_t.$2;
						points.add(stub);
						points.add(border);
					}
				}
			}
			listAddRange(edge.points, DreadLevelsEngineRun.tidy(points));
			if ((way!.length == 1) && way![0].line.own) {
				DreadLevelsEngineLevel level = way![0].level;
				for (int l = 0; (l < edge.labels.length) && (l < way![0].line.labels.length); l++) {
					edge.labels[l].x = level.originX + way![0].line.labels[l].x;
					edge.labels[l].y = level.originY + way![0].line.labels[l].y;
				}
			} else if (carried) {
				DreadLevelsEngineRun.label(edge, label);
			} else {
				List<int> shared = way![DreadLevelsEngineRun.middle(way!)].line.edges;
				DreadLevelsEngineRun.label(edge, DreadLevelsEngineRun.along(edge.points, ((shared.indexOf(e).toDouble()) + 1.0) / ((shared.length + 1).toDouble())));
			}
		}
	}

	(double, double) end(int node, int group) {
		return (node >= 0) ? (this.graph.nodes[node].x, this.graph.nodes[node].y) : (this.graph.groups[group].x, this.graph.groups[group].y);
	}

	static void label(LayoutEdge edge, LayoutPoint at) {
		List<LayoutLabel> t8712_l = edge.labels;
		int t8713_n = t8712_l.length;
		for (int t8714_i = 0; t8714_i < t8713_n; t8714_i++) {
			LayoutLabel label = t8712_l[t8714_i];
			{
				label.x = at.x;
				label.y = at.y;
			}
		}
	}

	static LayoutPoint along(List<LayoutPoint> points, double share) {
		double length = 0.0;
		for (int i = 0; (i + 1) < points.length; i++) {
			length += (points[i + 1].x - points[i].x).abs() + (points[i + 1].y - points[i].y).abs();
		}
		double left = length * share;
		for (int i = 0; (i + 1) < points.length; i++) {
			double step = (points[i + 1].x - points[i].x).abs() + (points[i + 1].y - points[i].y).abs();
			if ((step >= left) && (step > 0.0)) {
				double t = left / step;
				return LayoutPoint.ofDoubleDouble(points[i].x + ((points[i + 1].x - points[i].x) * t), points[i].y + ((points[i + 1].y - points[i].y) * t));
			}
			left -= step;
		}
		return (points.length > 0) ? points[0] : (LayoutPoint.ofDoubleDouble(0.0, 0.0));
	}

	static List<LayoutPoint> tidy(List<LayoutPoint> points) {
		List<LayoutPoint> square = <LayoutPoint>[];
		List<LayoutPoint> t8715_l = points;
		int t8716_n = t8715_l.length;
		for (int t8717_i = 0; t8717_i < t8716_n; t8717_i++) {
			LayoutPoint p = t8715_l[t8717_i];
			{
				if (square.length > 0) {
					LayoutPoint last = square[square.length - 1];
					if (((last.x - p.x).abs() < 0.01) && ((last.y - p.y).abs() < 0.01)) {
						continue;
					}
					if (((last.x - p.x).abs() > 0.01) && ((last.y - p.y).abs() > 0.01)) {
						LayoutPoint before = (square.length > 1) ? square[square.length - 2] : last;
						square.add(((before.y - last.y).abs() < 0.01) ? (LayoutPoint.ofDoubleDouble(p.x, last.y)) : (LayoutPoint.ofDoubleDouble(last.x, p.y)));
					}
				}
				square.add(p);
			}
		}
		List<LayoutPoint> result = <LayoutPoint>[];
		for (int i = 0; i < square.length; i++) {
			if ((i > 0) && ((i + 1) < square.length)) {
				LayoutPoint a = result[result.length - 1];
				LayoutPoint b = square[i];
				LayoutPoint c = square[i + 1];
				bool straightX = (((a.x - b.x).abs() < 0.01) && ((b.x - c.x).abs() < 0.01)) && (((b.y - a.y) * (c.y - b.y)) > 0.0);
				bool straightY = (((a.y - b.y).abs() < 0.01) && ((b.y - c.y).abs() < 0.01)) && (((b.x - a.x) * (c.x - b.x)) > 0.0);
				if (straightX || straightY) {
					continue;
				}
			}
			result.add(square[i]);
		}
		return result;
	}
}
