// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class DagreScratch {
	bool _pooled = false;
	UniqueIds? _ids = null;
	final List<LayoutGraph> _layoutGraphs = <LayoutGraph>[];
	final List<LayerGraph> _layerGraphs = <LayerGraph>[];
	final List<SpanningTree> _trees = <SpanningTree>[];
	final List<List<Int32List?>> _matrices = <List<Int32List?>>[];
	ConstraintGraph? _constraints = null;
	IEngineScratch? _engine = null;
	int _layoutGraphsUsed = 0;
	int _layerGraphsUsed = 0;
	int _treesUsed = 0;
	Int32List _rankLengths = Int32List.fromList([]);
	List<bool> _visited = List<bool>.of([], growable: false);
	HandleMap? _handles = null;
	OrderScratch order = OrderScratch();
	PositionScratch position = PositionScratch();

	DagreScratch.of() {
		this.initOfBool(true);
	}

	DagreScratch.ofBool(bool pooled) {
		this.initOfBool(pooled);
	}

	static DagreScratch unpooled() {
		return DagreScratch.ofBool(false);
	}

	Int32List rankLengths(int count) {
		if (this._rankLengths.length < count) {
			this._rankLengths = Int32List(math.max(count, this._rankLengths.length * 2));
		} else {
			this._rankLengths.fillRange(0, count, 0);
		}
		return this._rankLengths;
	}

	HandleMap handles(int count) {
		return (this._handles = this._handles ?? (HandleMap())).start(count);
	}

	List<bool> visited(int count) {
		if (this._visited.length < count) {
			this._visited = List<bool>.filled(math.max(count, this._visited.length * 2), false);
		} else {
			this._visited.fillRange(0, count, false);
		}
		return this._visited;
	}

	List<Int32List?>? takeMatrix() {
		if (this._matrices.length == 0) {
			return null;
		}
		List<Int32List?> matrix = this._matrices[this._matrices.length - 1];
		this._matrices.removeAt(this._matrices.length - 1);
		return matrix;
	}

	void giveMatrix(List<Int32List?>? matrix) {
		if ((matrix != null) && (this._matrices.length < 4)) {
			this._matrices.add(matrix!);
		}
	}

	IEngineScratch? engine(IEngineScratch Function() create) {
		return this._pooled ? (this._engine = this._engine ?? create()) : null;
	}

	int get size {
		int size = (this._ids == null) ? 0 : this._ids!.kept;
		List<LayoutGraph> t403_l = this._layoutGraphs;
		int t404_n = t403_l.length;
		for (int t405_i = 0; t405_i < t404_n; t405_i++) {
			LayoutGraph g = t403_l[t405_i];
			{
				size += g.capacity;
			}
		}
		List<LayerGraph> t406_l = this._layerGraphs;
		int t407_n = t406_l.length;
		for (int t408_i = 0; t408_i < t407_n; t408_i++) {
			LayerGraph g = t406_l[t408_i];
			{
				size += g.capacity;
			}
		}
		List<SpanningTree> t409_l = this._trees;
		int t410_n = t409_l.length;
		for (int t411_i = 0; t411_i < t410_n; t411_i++) {
			SpanningTree t = t409_l[t411_i];
			{
				size += t.capacity;
			}
		}
		List<List<Int32List?>> t412_l = this._matrices;
		int t413_n = t412_l.length;
		for (int t414_i = 0; t414_i < t413_n; t414_i++) {
			List<Int32List?> matrix = t412_l[t414_i];
			{
				List<Int32List?> t415_a = matrix;
				int t416_o = 0;
				int t417_n = matrix.length;
				for (int t418_i = 0; t418_i < t417_n; t418_i++) {
					Int32List row = t415_a[t416_o + t418_i]!;
					{
						size += (row == null) ? 0 : row.length;
					}
				}
			}
		}
		return (((((size + (this._visited.length)) + ((this._handles == null) ? 0 : this._handles!.capacity)) + ((this._constraints == null) ? 0 : this._constraints!.capacity)) + this.order.size) + this.position.size) + ((this._engine == null) ? 0 : this._engine!.size);
	}

	bool get holdsNoGraph {
		return (((this._layoutGraphs.every((LayoutGraph g) => (g.nodeHandleCount == 0) && (g.edgeCount == 0)) && this._layerGraphs.every((LayerGraph g) => (g.nodeHandleCount == 0) && (g.edgeCount == 0))) && this._trees.every((SpanningTree t) => (t.graph.nodeHandleCount == 0) && (t.graph.edgeCount == 0))) && ((this._constraints == null) || (this._constraints!.nodeHandleCount == 0))) && ((this._engine == null) || this._engine!.holdsNoGraph);
	}

	void start() {
		this._layoutGraphsUsed = 0;
		this._layerGraphsUsed = 0;
		this._treesUsed = 0;
		if (this._ids != null) {
			this._ids!.restart();
		}
	}

	UniqueIds ids() {
		return this._ids ?? (UniqueIds(0, false));
	}

	LayoutGraph layoutGraph(GraphLabel label, UniqueIds ids, bool multigraph, bool compound, LayoutCheck check) {
		LayoutGraph g;
		if (this._pooled && (this._layoutGraphsUsed < this._layoutGraphs.length)) {
			g = this._layoutGraphs[this._layoutGraphsUsed];
		} else {
			g = LayoutGraph(label, ids, multigraph, compound);
			if (this._pooled) {
				this._layoutGraphs.add(g);
			}
		}
		this._layoutGraphsUsed++;
		g.resetGraphLabelUniqueIdsBoolBoolDagreScratchLayoutCheck(label, ids, multigraph, compound, this, check);
		return g;
	}

	LayerGraph layerGraph(String rootName, int capacity, LayoutCheck check) {
		LayerGraph g;
		if (this._pooled && (this._layerGraphsUsed < this._layerGraphs.length)) {
			g = this._layerGraphs[this._layerGraphsUsed];
			g.resetString(rootName);
		} else {
			g = LayerGraph(rootName, capacity);
			if (this._pooled) {
				this._layerGraphs.add(g);
			}
		}
		this._layerGraphsUsed++;
		g.check = check;
		return g;
	}

	SpanningTree spanningTree(LayoutGraph g) {
		SpanningTree t;
		Graph<TreeLabel, TreeLabel> tree;
		if (this._pooled && (this._treesUsed < this._trees.length)) {
			t = this._trees[this._treesUsed];
			tree = t.graph;
			tree.resetBoolBoolBool(false, false, false);
		} else {
			t = SpanningTree();
			tree = Graph<TreeLabel, TreeLabel>(false, false, false, 16);
			if (this._pooled) {
				this._trees.add(t);
			}
		}
		this._treesUsed++;
		tree.check = g.check;
		t.reset(g, tree);
		return t;
	}

	ConstraintGraph constraints(int count) {
		if (!this._pooled) {
			return (ConstraintGraph()).start(count);
		}
		this._constraints = this._constraints ?? (ConstraintGraph());
		return this._constraints!.start(count);
	}

	void release() {
		List<LayoutGraph> t419_l = this._layoutGraphs;
		int t420_n = t419_l.length;
		for (int t421_i = 0; t421_i < t420_n; t421_i++) {
			LayoutGraph g = t419_l[t421_i];
			{
				g.resetBoolBoolBool(true, false, false);
			}
		}
		List<LayerGraph> t422_l = this._layerGraphs;
		int t423_n = t422_l.length;
		for (int t424_i = 0; t424_i < t423_n; t424_i++) {
			LayerGraph g = t422_l[t424_i];
			{
				g.resetBoolBoolBool(true, false, true);
			}
		}
		List<SpanningTree> t425_l = this._trees;
		int t426_n = t425_l.length;
		for (int t427_i = 0; t427_i < t426_n; t427_i++) {
			SpanningTree t = t425_l[t427_i];
			{
				t.graph.resetBoolBoolBool(false, false, false);
				t.release();
			}
		}
		if (this._constraints != null) {
			this._constraints!.resetBoolBoolBool(true, false, false);
		}
		if (this._engine != null) {
			this._engine!.release();
		}
		this.start();
	}

	void clear() {
		this._layoutGraphs.clear();
		this._layerGraphs.clear();
		this._trees.clear();
		this._constraints = null;
		if (this._ids != null) {
			this._ids!.clear();
		}
		this.order = OrderScratch();
		this.position = PositionScratch();
		this._engine = null;
		this._matrices.clear();
		this._visited = List<bool>.of([], growable: false);
		this._handles = null;
		this.start();
	}

	void initOfBool(bool pooled) {
		this._pooled = pooled;
		if (pooled) {
			this._ids = UniqueIds(0, true);
		}
	}
}
