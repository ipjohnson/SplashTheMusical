// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GitAnimation {

	static ScopeWords get words {
		return ScopeWords("commit", "arrow", "commit, branch or arrow");
	}

	static AnimationScope scope(GitDocument document) {
		GitData data = GitData.build(document);
		List<ScopeElement> elements = <ScopeElement>[];
		Map<String, List<String>> members = <String, List<String>>{};
		List<GitDataCommit> t12068_l = data.commits;
		int t12069_n = t12068_l.length;
		for (int t12070_i = 0; t12070_i < t12069_n; t12070_i++) {
			GitDataCommit commit = t12068_l[t12070_i];
			{
				String? message = null;
				String label = (((message = commit.message) != null) && (StringTrim.trimString(message!).length > 0)) ? message! : commit.drawnId;
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(commit.drawnId, 0), commit.drawnId, label, null, null, <String>[]));
				List<List<String>?> list = List<List<String>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<String>>(members, commit.branch, list, null))) {
					members[commit.branch] = list[0] = <String>[];
				}
				list[0]!.add(commit.drawnId);
			}
		}
		List<GitDataBranch> t12072_l = data.branches;
		int t12073_n = t12072_l.length;
		for (int t12074_i = 0; t12074_i < t12073_n; t12074_i++) {
			GitDataBranch branch = t12072_l[t12074_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(GitAnimation.branchId(branch.name), 1), branch.name, branch.name, null, null, <String>[]));
			}
		}
		List<GitDataCommit> t12075_l = data.mapOrder;
		int t12076_n = t12075_l.length;
		for (int t12077_i = 0; t12077_i < t12076_n; t12077_i++) {
			GitDataCommit commit = t12075_l[t12077_i];
			{
				List<String> t12078_l = commit.parents;
				int t12079_n = t12078_l.length;
				for (int t12080_i = 0; t12080_i < t12079_n; t12080_i++) {
					String parent = t12078_l[t12080_i];
					{
						elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(GitAnimation.arrowId(parent, commit.drawnId), 2), null, "", parent, commit.drawnId, <String>[]));
					}
				}
			}
		}
		Map<String, List<String>> children = <String, List<String>>{};
		for (final MapEntry(key: branch, value: ids) in members.entries) {
			{
				dictionaryAdd(children, branch, ids);
			}
		}
		return AnimationScope.landing("git graph", elements, children, GitAnimation.words, (document.direction ?? 0) == 0);
	}

	static String arrowId(String parent, String child) {
		return "${parent}->${child}";
	}

	static String branchId(String name) {
		return "branch:${name}";
	}

	static AnimationTarget target(GitLayout layout, MermaidConfig config, AnimationElement element) {
		List<CssRule> rules = GitStyles.rules(config);
		GitArrow? arrow = null;
		GitCommitPart? commit = null;
		GitBranchPart? branch = null;
		int t12082_s = element.kind;
		if ((t12082_s == 2) && ((arrow = GitAnimation.arrow(layout, element.id)) != null)) {
			String color = arrow!.color.toString();
			return AnimationTarget.ofStringStringStringDouble(null, GitAnimation.paint(rules, ".arrow${color}", "stroke"), GitAnimation.pathData(arrow!), GitAnimation.arrowWidthList(rules));
		} else if ((t12082_s == 0) && ((commit = GitAnimation.commit(layout, element.id)) != null)) {
			String cls = ".commit${commit!.color}";
			return AnimationTarget.ofStringStringStringDouble(GitAnimation.paint(rules, cls, "fill") ?? GitAnimation.paint(rules, ".commit-bullets", "fill"), GitAnimation.paint(rules, cls, "stroke"), null, 1.0);
		} else if ((t12082_s == 1) && ((branch = GitAnimation.branch(layout, element.id)) != null)) {
			String label = ".label${JsNumber.toString_(branch!.color)}";
			return AnimationTarget.ofStringStringStringDouble(GitAnimation.paint(rules, label, "fill"), GitAnimation.paint(rules, label, "stroke"), null, 1.0);
		} else {
			return AnimationTarget();
		}
	}

	static AttentionPlace? place(GitLayout layout, AnimationElement element) {
		GitArrow? arrow = null;
		GitCommitPart? commit = null;
		GitBranchPart? branch = null;
		int t12086_s = element.kind;
		if ((t12086_s == 2) && ((arrow = GitAnimation.arrow(layout, element.id)) != null)) {
			(double, double) t12088_t = GitAnimation.middle(arrow!.points);
			double x = t12088_t.$1;
			double y = t12088_t.$2;
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(GitAnimation.bounds(arrow!.box), ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x, y), null);
		} else if ((t12086_s == 0) && ((commit = GitAnimation.commit(layout, element.id)) != null)) {
			ShapeBounds bullet = GitAnimation.bullet(commit!);
			ShapeBounds box = bullet;
			GitCommitLabel? label = null;
			if ((label = commit!.label) != null) {
				box = box.union(GitAnimation.bounds(label!.box));
			}
			List<GitTag> t12091_l = commit!.tags;
			int t12092_n = t12091_l.length;
			for (int t12093_i = 0; t12093_i < t12092_n; t12093_i++) {
				GitTag tag = t12091_l[t12093_i];
				{
					box = box.union(GitAnimation.bounds(tag.box)).union(GitAnimation.bounds(tag.holeBox));
				}
			}
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, bullet, null);
		} else if ((t12086_s == 1) && ((branch = GitAnimation.branch(layout, element.id)) != null)) {
			ShapeBounds name = GitAnimation.bounds(branch!.labelBox);
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(GitAnimation.bounds(branch!.lineBox).union(name), name, null);
		} else {
			return null;
		}
	}

	static ShapeBounds bullet(GitCommitPart commit) {
		ShapeBounds box = ShapeBounds.none;
		List<GitShape> t12095_l = commit.bullet;
		int t12096_n = t12095_l.length;
		for (int t12097_i = 0; t12097_i < t12096_n; t12097_i++) {
			GitShape shape = t12095_l[t12097_i];
			{
				box = box.union(GitAnimation.bounds(shape.box));
			}
		}
		return box;
	}

	static String pathData(GitArrow arrow) {
		List<(double, double)> p = arrow.points;
		String r = GitAnimation.n(arrow.radius);
		String? s1 = GitAnimation.n(arrow.sweep1.toDouble());
		String? s2 = GitAnimation.n(arrow.sweep2.toDouble());
		int t12098_s;
		return ((t12098_s = p.length) == 2) ? "M ${GitAnimation.n(p[0].$1)} ${GitAnimation.n(p[0].$2)} L ${GitAnimation.n(p[1].$1)} ${GitAnimation.n(p[1].$2)}" : ((t12098_s == 4) ? "M ${GitAnimation.n(p[0].$1)} ${GitAnimation.n(p[0].$2)} L ${GitAnimation.n(p[1].$1)} ${GitAnimation.n(p[1].$2)} A ${r} ${r}, 0, 0, ${s1!}, ${GitAnimation.n(p[2].$1)} ${GitAnimation.n(p[2].$2)} L ${GitAnimation.n(p[3].$1)} ${GitAnimation.n(p[3].$2)}" : "M ${GitAnimation.n(p[0].$1)} ${GitAnimation.n(p[0].$2)} L ${GitAnimation.n(p[1].$1)} ${GitAnimation.n(p[1].$2)} A ${r} ${r}, 0, 0, ${s1!}, ${GitAnimation.n(p[2].$1)} ${GitAnimation.n(p[2].$2)} L ${GitAnimation.n(p[3].$1)} ${GitAnimation.n(p[3].$2)} A ${r} ${r}, 0, 0, ${s2!}, ${GitAnimation.n(p[4].$1)} ${GitAnimation.n(p[4].$2)} L ${GitAnimation.n(p[5].$1)} ${GitAnimation.n(p[5].$2)}");
	}

	static double arrowWidthMermaidConfig(MermaidConfig config) {
		return GitAnimation.arrowWidthList(GitStyles.rules(config));
	}

	static double arrowWidthList(List<CssRule> rules) {
		Float64List width = Float64List(1);
		String? text = null;
		bool t12107_b = (text = GitAnimation.paint(rules, ".arrow", "stroke-width")) != null;
		if (t12107_b) {
			Uint16List t12100_a = chars(text!);
			int t12101_p = CharSpan.trimCharSpan(t12100_a, 0, text!.length);
			int t12102_o = t12101_p ~/ 67108864;
			int t12103_n = t12101_p % 67108864;
			int t12104_p = CharSpan.trimEndCharSpanCharSpan(t12100_a, t12102_o, t12103_n, chars("px"), 0, 2);
			int t12105_o = t12104_p ~/ 67108864;
			int t12106_n = t12104_p % 67108864;
			t12107_b = doubleTryParseSpan(t12100_a, t12105_o, t12106_n, 167, width);
		}
		return t12107_b ? width[0] : 8.0;
	}

	static GitArrow? arrow(GitLayout layout, String id) {
		List<GitArrow> t12108_l = layout.arrows;
		int t12109_n = t12108_l.length;
		for (int t12110_i = 0; t12110_i < t12109_n; t12110_i++) {
			GitArrow arrow = t12108_l[t12110_i];
			{
				if (GitAnimation.arrowId(arrow.from, arrow.to) == id) {
					return arrow;
				}
			}
		}
		return null;
	}

	static GitCommitPart? commit(GitLayout layout, String id) {
		List<GitCommitPart> t12111_l = layout.commits;
		int t12112_n = t12111_l.length;
		for (int t12113_i = 0; t12113_i < t12112_n; t12113_i++) {
			GitCommitPart commit = t12111_l[t12113_i];
			{
				if (commit.id == id) {
					return commit;
				}
			}
		}
		return null;
	}

	static GitBranchPart? branch(GitLayout layout, String id) {
		List<GitBranchPart> t12114_l = layout.branches;
		int t12115_n = t12114_l.length;
		for (int t12116_i = 0; t12116_i < t12115_n; t12116_i++) {
			GitBranchPart branch = t12114_l[t12116_i];
			{
				if (GitAnimation.branchId(branch.name) == id) {
					return branch;
				}
			}
		}
		return null;
	}

	static String? paint(List<CssRule> rules, String selector, String property) {
		CssSelector wanted = CssSelector.parse(selector);
		String? value = null;
		List<CssRule> t12117_l = rules;
		int t12118_n = t12117_l.length;
		for (int t12119_i = 0; t12119_i < t12118_n; t12119_i++) {
			CssRule rule = t12117_l[t12119_i];
			{
				CssStyleRule? style = null;
				if (((style = rule is CssStyleRule ? rule as CssStyleRule : null) != null) && GitAnimation.hasSelector(style!, wanted)) {
					List<CssDeclaration> t12120_l = style!.declarations;
					int t12121_n = t12120_l.length;
					for (int t12122_i = 0; t12122_i < t12121_n; t12122_i++) {
						CssDeclaration declaration = t12120_l[t12122_i];
						{
							if (declaration.property == property) {
								value = declaration.value;
							}
						}
					}
				}
			}
		}
		return value;
	}

	static bool hasSelector(CssStyleRule style, CssSelector wanted) {
		List<CssSelector> t12123_l = style.selectors;
		int t12124_n = t12123_l.length;
		for (int t12125_i = 0; t12125_i < t12124_n; t12125_i++) {
			CssSelector selector = t12123_l[t12125_i];
			{
				if (selector == wanted) {
					return true;
				}
			}
		}
		return false;
	}

	static (double, double) middle(List<(double, double)> points) {
		double lengthFn((double, double) a, (double, double) b) => math.sqrt(((b.$1 - a.$1) * (b.$1 - a.$1)) + ((b.$2 - a.$2) * (b.$2 - a.$2)));
		double total = 0.0;
		for (int i = 1; i < points.length; i++) {
			total += lengthFn(points[i - 1], points[i]);
		}
		double left = total / 2.0;
		for (int i = 1; i < points.length; i++) {
			double length = lengthFn(points[i - 1], points[i]);
			if ((length >= left) && (length > 0.0)) {
				double t = left / length;
				return (points[i - 1].$1 + ((points[i].$1 - points[i - 1].$1) * t), points[i - 1].$2 + ((points[i].$2 - points[i - 1].$2) * t));
			}
			left -= length;
		}
		return points[0];
	}

	static ShapeBounds bounds(GitBox box) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(box.x, box.y, box.right, box.bottom);
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}
}
