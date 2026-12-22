// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CoseTiling {
	late CoseGraphManager graphManager;
	late CoseOptions options;
	final Map<CoseNode, bool> _toBeTiled = <CoseNode, bool>{};
	final JsObject<List<CoseNode>> _memberGroups = JsObject<List<CoseNode>>();
	final Map<String, CoseNode> _idToDummyNode = <String, CoseNode>{};
	final List<CoseNode> _compoundOrder = <CoseNode>[];
	final Map<CoseNode, CoseTilingOrganization> _tiledMemberPack = <CoseNode, CoseTilingOrganization>{};
	final JsObject<CoseTilingOrganization> _tiledZeroDegreePack = JsObject<CoseTilingOrganization>();

	CoseTiling(CoseGraphManager graphManager, CoseOptions options) {
		this.graphManager = graphManager;
		this.options = options;
	}

	void preLayout() {
		this.groupZeroDegreeMembers();
		this.clearCompounds();
		this.clearZeroDegreeMembers();
	}

	void postLayout() {
		List<String> t144_l = this._tiledZeroDegreePack.keys;
		int t145_n = t144_l.length;
		for (int t146_i = 0; t146_i < t145_n; t146_i++) {
			String id = t144_l[t146_i];
			{
				CoseNode compoundNode = dictionaryGet<String, CoseNode>(this._idToDummyNode, id);
				CoseTiling.adjustLocations(this._tiledZeroDegreePack.getItem(id), compoundNode.X, compoundNode.Y, CoseTiling.padding(compoundNode), CoseTiling.padding(compoundNode));
			}
		}
		for (int i = this._compoundOrder.length - 1; i >= 0; i--) {
			CoseNode compoundNode = this._compoundOrder[i];
			CoseTiling.adjustLocations(dictionaryGet<CoseNode, CoseTilingOrganization>(this._tiledMemberPack, compoundNode), compoundNode.X, compoundNode.Y, CoseTiling.padding(compoundNode), CoseTiling.padding(compoundNode));
		}
	}

	static double padding(CoseNode node) {
		return node.paddingLeft ?? double.nan;
	}

	void groupZeroDegreeMembers() {
		List<CoseNode> zeroDegree = <CoseNode>[];
		List<CoseNode> t147_l = this.graphManager.allNodes();
		int t148_n = t147_l.length;
		for (int t149_i = 0; t149_i < t148_n; t149_i++) {
			CoseNode node = t147_l[t149_i];
			{
				CoseNode parent = node.parent!;
				if ((CoseTiling.nodeDegreeWithChildren(node) == 0) && ((parent.id == null) || (!this.toBeTiled(parent)))) {
					zeroDegree.add(node);
				}
			}
		}
		JsObject<List<CoseNode>> tempMemberGroups = JsObject<List<CoseNode>>();
		List<CoseNode> t150_l = zeroDegree;
		int t151_n = t150_l.length;
		for (int t152_i = 0; t152_i < t151_n; t152_i++) {
			CoseNode node = t150_l[t152_i];
			{
				String parentId = node.parent!.id ?? "undefined";
				List<List<CoseNode>?> group = List<List<CoseNode>?>.filled(1, null);
				if (!tempMemberGroups.tryGetValue(parentId, group)) {
					tempMemberGroups.setItem(parentId, group[0] = <CoseNode>[]);
				}
				group[0]!.add(node);
			}
		}
		List<String> t153_l = tempMemberGroups.keys;
		int t154_n = t153_l.length;
		for (int t155_i = 0; t155_i < t154_n; t155_i++) {
			String parentId = t153_l[t155_i];
			{
				List<CoseNode> members = tempMemberGroups.getItem(parentId);
				if (members.length <= 1) {
					continue;
				}
				String dummyCompoundId = "DummyCompound_${parentId}";
				this._memberGroups.setItem(dummyCompoundId, members);
				CoseNode parent = members[0].parent!;
				CoseNode dummyCompound = CoseNode(-1, dummyCompoundId);
				double? t156_p;
				dummyCompound.paddingLeft = ((((t156_p = parent.paddingLeft) != null) && (t156_p! != 0.0)) && (!t156_p!.isNaN)) ? t156_p! : 0.0;
				this._idToDummyNode[dummyCompoundId] = dummyCompound;
				CoseGraph dummyParentGraph = this.graphManager.addGraph(dummyCompound);
				CoseGraph parentGraph = parent.child!;
				parentGraph.addCoseNode(dummyCompound);
				List<CoseNode> t157_l = members;
				int t158_n = t157_l.length;
				for (int t159_i = 0; t159_i < t158_n; t159_i++) {
					CoseNode node = t157_l[t159_i];
					{
						parentGraph.removeCoseNode(node);
						dummyParentGraph.addCoseNode(node);
					}
				}
			}
		}
	}

	void clearCompounds() {
		this.fillCompoundOrderByDfs(this.graphManager.root.nodes);
		JsObject<List<CoseNode>> childGraphMap = JsObject<List<CoseNode>>();
		Map<String, CoseNode> idToNode = <String, CoseNode>{};
		List<CoseNode> t160_l = this._compoundOrder;
		int t161_n = t160_l.length;
		for (int t162_i = 0; t162_i < t161_n; t162_i++) {
			CoseNode compound = t160_l[t162_i];
			{
				idToNode[compound.id!] = compound;
				childGraphMap.setItem(compound.id!, <CoseNode>[...compound.child!.nodes]);
				this.graphManager.removeGraph(compound.child!);
				compound.child = null;
			}
		}
		this.graphManager.resetAllNodes();
		List<String> t163_l = childGraphMap.keys;
		int t164_n = t163_l.length;
		for (int t165_i = 0; t165_i < t164_n; t165_i++) {
			String id = t163_l[t165_i];
			{
				CoseNode compoundNode = dictionaryGet<String, CoseNode>(idToNode, id);
				CoseTilingOrganization organization = this.tileNodes(childGraphMap.getItem(id), CoseTiling.padding(compoundNode) + CoseTiling.padding(compoundNode));
				this._tiledMemberPack[compoundNode] = organization;
				compoundNode.Width = organization.width;
				compoundNode.Height = organization.height;
			}
		}
	}

	void clearZeroDegreeMembers() {
		List<String> t166_l = this._memberGroups.keys;
		int t167_n = t166_l.length;
		for (int t168_i = 0; t168_i < t167_n; t168_i++) {
			String id = t166_l[t168_i];
			{
				CoseNode compoundNode = dictionaryGet<String, CoseNode>(this._idToDummyNode, id);
				CoseTilingOrganization organization = this.tileNodes(this._memberGroups.getItem(id), CoseTiling.padding(compoundNode) + CoseTiling.padding(compoundNode));
				this._tiledZeroDegreePack.setItem(id, organization);
				compoundNode.Width = organization.width;
				compoundNode.Height = organization.height;
			}
		}
	}

	bool toBeTiled(CoseNode node) {
		List<bool> known = List<bool>.filled(1, false);
		if (dictionaryTryGetValue<CoseNode, bool>(this._toBeTiled, node, known, false)) {
			return known[0];
		}
		if (node.child == null) {
			this._toBeTiled[node] = false;
			return false;
		}
		List<CoseNode> t169_l = node.child!.nodes;
		int t170_n = t169_l.length;
		for (int t171_i = 0; t171_i < t170_n; t171_i++) {
			CoseNode child = t169_l[t171_i];
			{
				if (CoseTiling.nodeDegree(child) > 0) {
					this._toBeTiled[node] = false;
					return false;
				}
				if (child.child == null) {
					this._toBeTiled[child] = false;
					continue;
				}
				if (!this.toBeTiled(child)) {
					this._toBeTiled[node] = false;
					return false;
				}
			}
		}
		this._toBeTiled[node] = true;
		return true;
	}

	static int nodeDegree(CoseNode node) {
		int degree = 0;
		List<CoseEdge> t172_l = node.edges;
		int t173_n = t172_l.length;
		for (int t174_i = 0; t174_i < t173_n; t174_i++) {
			CoseEdge edge = t172_l[t174_i];
			{
				if (edge.source.id != edge.target.id) {
					degree++;
				}
			}
		}
		return degree;
	}

	static int nodeDegreeWithChildren(CoseNode node) {
		int degree = CoseTiling.nodeDegree(node);
		if (node.child == null) {
			return degree;
		}
		List<CoseNode> t175_l = node.child!.nodes;
		int t176_n = t175_l.length;
		for (int t177_i = 0; t177_i < t176_n; t177_i++) {
			CoseNode child = t175_l[t177_i];
			{
				degree += CoseTiling.nodeDegreeWithChildren(child);
			}
		}
		return degree;
	}

	void fillCompoundOrderByDfs(List<CoseNode> children) {
		List<CoseNode> t178_l = children;
		int t179_n = t178_l.length;
		for (int t180_i = 0; t180_i < t179_n; t180_i++) {
			CoseNode child = t178_l[t180_i];
			{
				if (child.child != null) {
					this.fillCompoundOrderByDfs(child.child!.nodes);
				}
				if (this.toBeTiled(child)) {
					this._compoundOrder.add(child);
				}
			}
		}
	}

	static void adjustLocations(CoseTilingOrganization organization, double x, double y, double compoundHorizontalMargin, double compoundVerticalMargin) {
		x += compoundHorizontalMargin;
		y += compoundVerticalMargin;
		double left = x;
		List<List<CoseNode>> t181_l = organization.rows;
		int t182_n = t181_l.length;
		for (int t183_i = 0; t183_i < t182_n; t183_i++) {
			List<CoseNode> row = t181_l[t183_i];
			{
				x = left;
				double maxHeight = 0.0;
				List<CoseNode> t184_l = row;
				int t185_n = t184_l.length;
				for (int t186_i = 0; t186_i < t185_n; t186_i++) {
					CoseNode lNode = t184_l[t186_i];
					{
						lNode.X = x;
						lNode.Y = y;
						x += lNode.Width + organization.horizontalPadding;
						if (lNode.Height > maxHeight) {
							maxHeight = lNode.Height;
						}
					}
				}
				y += maxHeight + organization.verticalPadding;
			}
		}
	}

	CoseTilingOrganization tileNodes(List<CoseNode> nodes, double minWidth) {
		CoseTilingOrganization organization = CoseTilingOrganization(this.options.tilingPaddingVertical, this.options.tilingPaddingHorizontal);
		organization.height = minWidth;
		JsSort.sort<CoseNode>(nodes, (CoseNode n1, CoseNode n2) {
			double a1 = n1.Width * n1.Height;
			double a2 = n2.Width * n2.Height;
			return ((a1 > a2) ? (-1) : ((a1 < a2) ? 1 : 0)).toDouble();
		});
		List<CoseNode> t187_l = nodes;
		int t188_n = t187_l.length;
		for (int t189_i = 0; t189_i < t188_n; t189_i++) {
			CoseNode lNode = t187_l[t189_i];
			{
				if (organization.rows.length == 0) {
					CoseTiling.insertNodeToRow(organization, lNode, 0, minWidth);
				} else if (CoseTiling.canAddHorizontal(organization, lNode.Width, lNode.Height)) {
					CoseTiling.insertNodeToRow(organization, lNode, CoseTiling.shortestRowIndex(organization), minWidth);
				} else {
					CoseTiling.insertNodeToRow(organization, lNode, organization.rows.length, minWidth);
				}
				CoseTiling.shiftToLastRow(organization);
			}
		}
		return organization;
	}

	static void insertNodeToRow(CoseTilingOrganization organization, CoseNode node, int rowIndex, double minWidth) {
		if (rowIndex == organization.rows.length) {
			organization.rows.add(<CoseNode>[]);
			organization.rowWidth.add(minWidth);
			organization.rowHeight.add(0.0);
		}
		double w = organization.rowWidth[rowIndex] + node.Width;
		if (organization.rows[rowIndex].length > 0) {
			w += organization.horizontalPadding;
		}
		organization.rowWidth[rowIndex] = w;
		if (organization.width < w) {
			organization.width = w;
		}
		double h = node.Height;
		if (rowIndex > 0) {
			h += organization.verticalPadding;
		}
		double extraHeight = 0.0;
		if (h > organization.rowHeight[rowIndex]) {
			extraHeight = organization.rowHeight[rowIndex];
			organization.rowHeight[rowIndex] = h;
			extraHeight = organization.rowHeight[rowIndex] - extraHeight;
		}
		organization.height += extraHeight;
		organization.rows[rowIndex].add(node);
	}

	static int shortestRowIndex(CoseTilingOrganization organization) {
		int r = -1;
		double min = 1.7976931348623157E+308;
		for (int i = 0; i < organization.rows.length; i++) {
			if (organization.rowWidth[i] < min) {
				r = i;
				min = organization.rowWidth[i];
			}
		}
		return r;
	}

	static int longestRowIndex(CoseTilingOrganization organization) {
		int r = -1;
		double max = 5E-324;
		for (int i = 0; i < organization.rows.length; i++) {
			if (organization.rowWidth[i] > max) {
				r = i;
				max = organization.rowWidth[i];
			}
		}
		return r;
	}

	static bool canAddHorizontal(CoseTilingOrganization organization, double extraWidth, double extraHeight) {
		int sri = CoseTiling.shortestRowIndex(organization);
		if (sri < 0) {
			return true;
		}
		double min = organization.rowWidth[sri];
		if (((min + organization.horizontalPadding) + extraWidth) <= organization.width) {
			return true;
		}
		double hDiff = 0.0;
		if ((organization.rowHeight[sri] < extraHeight) && (sri > 0)) {
			hDiff = (extraHeight + organization.verticalPadding) - organization.rowHeight[sri];
		}
		double addToRowRatio = ((organization.width - min) >= (extraWidth + organization.horizontalPadding)) ? ((organization.height + hDiff) / ((min + extraWidth) + organization.horizontalPadding)) : ((organization.height + hDiff) / organization.width);
		hDiff = extraHeight + organization.verticalPadding;
		double addNewRowRatio = (organization.width < extraWidth) ? ((organization.height + hDiff) / extraWidth) : ((organization.height + hDiff) / organization.width);
		if (addNewRowRatio < 1.0) {
			addNewRowRatio = 1.0 / addNewRowRatio;
		}
		if (addToRowRatio < 1.0) {
			addToRowRatio = 1.0 / addToRowRatio;
		}
		return addToRowRatio < addNewRowRatio;
	}

	static void shiftToLastRow(CoseTilingOrganization organization) {
		if (CoseTiling.longestRowIndex(organization) < 0) {
			throw StateError("cose-base cannot tile a group whose rows have no width.");
		}
	}
}
