// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CoseNode {
	double X = 0.0;
	double Y = 0.0;
	double Width = 0.0;
	double Height = 0.0;
	double SpringForceX = 0.0;
	double SpringForceY = 0.0;
	double RepulsionForceX = 0.0;
	double RepulsionForceY = 0.0;
	double GravitationForceX = 0.0;
	double GravitationForceY = 0.0;
	double DisplacementX = 0.0;
	double DisplacementY = 0.0;
	int StartX = 0;
	int FinishX = 0;
	int StartY = 0;
	int FinishY = 0;
	int ProcessedMark = 0;
	int SurroundingMark = 0;
	int index = 0;
	String? id = null;
	final List<CoseEdge> edges = <CoseEdge>[];
	CoseGraph? owner = null;
	CoseGraph? child = null;
	double? paddingLeft = null;
	double estimatedSize = -2147483648.0;
	int inclusionTreeDepth = 2147483647;
	double NoOfChildren = 0.0;
	double nodeRepulsion = 4500.0;
	List<CoseNode?> Surrounding = <CoseNode?>[];
	int SurroundingCount = 0;

	CoseNode(int index, String? id) {
		this.index = index;
		this.id = id;
	}

	void addSurrounding(CoseNode node) {
		if (this.SurroundingCount == this.Surrounding.length) {
			int t6_b = math.max(8, this.SurroundingCount * 2);
			if (t6_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this.Surrounding.length != t6_b) {
				List<CoseNode?> t7_resized = List<CoseNode?>.filled(t6_b, null);
				t7_resized.setRange(0, (t6_b < this.Surrounding.length) ? t6_b : this.Surrounding.length, this.Surrounding, 0);
				this.Surrounding = t7_resized;
			}
		}
		this.Surrounding[this.SurroundingCount++] = node;
	}

	double get centerX {
		return this.X + (this.Width / 2.0);
	}

	double get centerY {
		return this.Y + (this.Height / 2.0);
	}

	double get right {
		return this.X + this.Width;
	}

	double get bottom {
		return this.Y + this.Height;
	}

	CoseNode? get parent {
		return (this.owner == null) ? null : this.owner!.parent;
	}

	void setCenter(double cx, double cy) {
		this.X = cx - (this.Width / 2.0);
		this.Y = cy - (this.Height / 2.0);
	}

	void moveBy(double dx, double dy) {
		this.X += dx;
		this.Y += dy;
	}

	double diagonal() {
		return math.sqrt((this.Width * this.Width) + (this.Height * this.Height));
	}

	List<CoseEdge> edgesBetween(CoseNode? other) {
		List<CoseEdge> list = <CoseEdge>[];
		List<CoseEdge> t8_l = this.edges;
		int t9_n = t8_l.length;
		for (int t10_i = 0; t10_i < t9_n; t10_i++) {
			CoseEdge edge = t8_l[t10_i];
			{
				if ((edge.target == other) || (edge.source == other)) {
					list.add(edge);
				}
			}
		}
		return list;
	}

	void addWithChildren(List<CoseNode> into, Set<CoseNode> seen) {
		if (seen.add(this)) {
			into.add(this);
		}
		CoseGraph? child = null;
		if ((child = this.child) != null) {
			List<CoseNode> t12_l = child!.nodes;
			int t13_n = t12_l.length;
			for (int t14_i = 0; t14_i < t13_n; t14_i++) {
				CoseNode node = t12_l[t14_i];
				{
					node.addWithChildren(into, seen);
				}
			}
		}
	}

	double countChildren() {
		double count = 0.0;
		if (this.child == null) {
			count = 1.0;
		} else {
			List<CoseNode> t15_l = this.child!.nodes;
			int t16_n = t15_l.length;
			for (int t17_i = 0; t17_i < t16_n; t17_i++) {
				CoseNode node = t15_l[t17_i];
				{
					count += node.countChildren();
				}
			}
		}
		return (count == 0.0) ? 1.0 : count;
	}

	double calcEstimatedSize() {
		if (this.child == null) {
			return this.estimatedSize = (this.Width + this.Height) / 2.0;
		}
		this.estimatedSize = this.child!.calcEstimatedSize();
		this.Width = this.estimatedSize;
		this.Height = this.estimatedSize;
		return this.estimatedSize;
	}

	void updateBounds() {
		CoseGraph? child = null;
		if (((child = this.child) == null) || (child!.nodes.length <= 0)) {
			return;
		}
		child!.updateBounds(true);
		this.X = child!.left;
		this.Y = child!.top;
		this.Width = child!.right - child!.left;
		this.Height = child!.bottom - child!.top;
	}

	void transform(double worldOrgX, double worldOrgY, double deviceOrgX, double deviceOrgY) {
		double left = MathClamp.clampDoubleDoubleDouble(this.X, -1000000.0, 1000000.0);
		double top = MathClamp.clampDoubleDoubleDouble(this.Y, -1000000.0, 1000000.0);
		this.X = CoseLayout.inverseTransform(left, worldOrgX, deviceOrgX);
		this.Y = CoseLayout.inverseTransform(top, worldOrgY, deviceOrgY);
	}

	void propagateDisplacementToChildren(double dx, double dy) {
		List<CoseNode> t19_l = this.child!.nodes;
		int t20_n = t19_l.length;
		for (int t21_i = 0; t21_i < t20_n; t21_i++) {
			CoseNode node = t19_l[t21_i];
			{
				if (node.child == null) {
					node.moveBy(dx, dy);
					node.DisplacementX += dx;
					node.DisplacementY += dy;
				} else {
					node.propagateDisplacementToChildren(dx, dy);
				}
			}
		}
	}
}
