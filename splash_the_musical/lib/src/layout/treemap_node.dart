// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class TreemapNode {
	List<TreemapNode>? _children = null;
	double ownValue = 0.0;
	double value = 0.0;
	TreemapNode? parent = null;
	int depth = 0;
	double x0 = 0.0;
	double y0 = 0.0;
	double x1 = 0.0;
	double y1 = 0.0;

	TreemapNode(double ownValue) {
		this.ownValue = ownValue;
	}

	List<TreemapNode> get children {
		return (this._children == null) ? (<TreemapNode>[]) : this._children!;
	}

	bool get hasChildren {
		List<TreemapNode>? t2929_p;
		return ((t2929_p = this._children) != null) && (t2929_p!.length > 0);
	}

	List<TreemapNode> get childList {
		return this._children!;
	}

	void add(TreemapNode child) {
		if (child == null) {
			throw ArgumentError("ArgumentNullException: child");
		}
		if (child.parent != null) {
			throw StateError("The node already has a parent.");
		}
		for (TreemapNode? ancestor = this; ancestor != null; ancestor = ancestor!.parent) {
			if (ancestor! == child) {
				throw StateError("A node cannot be added below itself.");
			}
		}
		child.parent = this;
		(this._children = this._children ?? (<TreemapNode>[])).add(child);
		Stack<TreemapNode> stack_ = Stack<TreemapNode>();
		stack_.push(child);
		List<TreemapNode?> node = List<TreemapNode?>.filled(1, null);
		while (stack_.tryPop(node, null)) {
			node[0]!.depth = node[0]!.parent!.depth + 1;
			List<TreemapNode>? children = null;
			if ((children = node[0]!._children) != null) {
				List<TreemapNode> t2932_l = children!;
				int t2933_n = t2932_l.length;
				for (int t2934_i = 0; t2934_i < t2933_n; t2934_i++) {
					TreemapNode grandchild = t2932_l[t2934_i];
					{
						stack_.push(grandchild);
					}
				}
			}
		}
	}
}
