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
		List<GitDataCommit> t11961_l = data.commits;
		int t11962_n = t11961_l.length;
		for (int t11963_i = 0; t11963_i < t11962_n; t11963_i++) {
			GitDataCommit commit = t11961_l[t11963_i];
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
		List<GitDataBranch> t11965_l = data.branches;
		int t11966_n = t11965_l.length;
		for (int t11967_i = 0; t11967_i < t11966_n; t11967_i++) {
			GitDataBranch branch = t11965_l[t11967_i];
			{
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(GitAnimation.branchId(branch.name), 1), branch.name, branch.name, null, null, <String>[]));
			}
		}
		List<GitDataCommit> t11968_l = data.mapOrder;
		int t11969_n = t11968_l.length;
		for (int t11970_i = 0; t11970_i < t11969_n; t11970_i++) {
			GitDataCommit commit = t11968_l[t11970_i];
			{
				List<String> t11971_l = commit.parents;
				int t11972_n = t11971_l.length;
				for (int t11973_i = 0; t11973_i < t11972_n; t11973_i++) {
					String parent = t11971_l[t11973_i];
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
		int t11975_s = element.kind;
		if ((t11975_s == 2) && ((arrow = GitAnimation.arrow(layout, element.id)) != null)) {
			String color = arrow!.color.toString();
			return AnimationTarget.ofStringStringStringDouble(null, GitAnimation.paint(rules, ".arrow${color}", "stroke"), GitAnimation.pathData(arrow!), GitAnimation.arrowWidthList(rules));
		} else if ((t11975_s == 0) && ((commit = GitAnimation.commit(layout, element.id)) != null)) {
			String cls = ".commit${commit!.color}";
			return AnimationTarget.ofStringStringStringDouble(GitAnimation.paint(rules, cls, "fill") ?? GitAnimation.paint(rules, ".commit-bullets", "fill"), GitAnimation.paint(rules, cls, "stroke"), null, 1.0);
		} else if ((t11975_s == 1) && ((branch = GitAnimation.branch(layout, element.id)) != null)) {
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
		int t11979_s = element.kind;
		if ((t11979_s == 2) && ((arrow = GitAnimation.arrow(layout, element.id)) != null)) {
			(double, double) t11981_t = GitAnimation.middle(arrow!.points);
			double x = t11981_t.$1;
			double y = t11981_t.$2;
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(GitAnimation.bounds(arrow!.box), ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x, y), null);
		} else if ((t11979_s == 0) && ((commit = GitAnimation.commit(layout, element.id)) != null)) {
			ShapeBounds bullet = GitAnimation.bullet(commit!);
			ShapeBounds box = bullet;
			GitCommitLabel? label = null;
			if ((label = commit!.label) != null) {
				box = box.union(GitAnimation.bounds(label!.box));
			}
			List<GitTag> t11984_l = commit!.tags;
			int t11985_n = t11984_l.length;
			for (int t11986_i = 0; t11986_i < t11985_n; t11986_i++) {
				GitTag tag = t11984_l[t11986_i];
				{
					box = box.union(GitAnimation.bounds(tag.box)).union(GitAnimation.bounds(tag.holeBox));
				}
			}
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, bullet, null);
		} else if ((t11979_s == 1) && ((branch = GitAnimation.branch(layout, element.id)) != null)) {
			ShapeBounds name = GitAnimation.bounds(branch!.labelBox);
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(GitAnimation.bounds(branch!.lineBox).union(name), name, null);
		} else {
			return null;
		}
	}

	static ShapeBounds bullet(GitCommitPart commit) {
		ShapeBounds box = ShapeBounds.none;
		List<GitShape> t11988_l = commit.bullet;
		int t11989_n = t11988_l.length;
		for (int t11990_i = 0; t11990_i < t11989_n; t11990_i++) {
			GitShape shape = t11988_l[t11990_i];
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
		int t11991_s;
		return ((t11991_s = p.length) == 2) ? "M ${GitAnimation.n(p[0].$1)} ${GitAnimation.n(p[0].$2)} L ${GitAnimation.n(p[1].$1)} ${GitAnimation.n(p[1].$2)}" : ((t11991_s == 4) ? "M ${GitAnimation.n(p[0].$1)} ${GitAnimation.n(p[0].$2)} L ${GitAnimation.n(p[1].$1)} ${GitAnimation.n(p[1].$2)} A ${r} ${r}, 0, 0, ${s1!}, ${GitAnimation.n(p[2].$1)} ${GitAnimation.n(p[2].$2)} L ${GitAnimation.n(p[3].$1)} ${GitAnimation.n(p[3].$2)}" : "M ${GitAnimation.n(p[0].$1)} ${GitAnimation.n(p[0].$2)} L ${GitAnimation.n(p[1].$1)} ${GitAnimation.n(p[1].$2)} A ${r} ${r}, 0, 0, ${s1!}, ${GitAnimation.n(p[2].$1)} ${GitAnimation.n(p[2].$2)} L ${GitAnimation.n(p[3].$1)} ${GitAnimation.n(p[3].$2)} A ${r} ${r}, 0, 0, ${s2!}, ${GitAnimation.n(p[4].$1)} ${GitAnimation.n(p[4].$2)} L ${GitAnimation.n(p[5].$1)} ${GitAnimation.n(p[5].$2)}");
	}

	static double arrowWidthMermaidConfig(MermaidConfig config) {
		return GitAnimation.arrowWidthList(GitStyles.rules(config));
	}

	static double arrowWidthList(List<CssRule> rules) {
		Float64List width = Float64List(1);
		String? text = null;
		bool t12000_b = (text = GitAnimation.paint(rules, ".arrow", "stroke-width")) != null;
		if (t12000_b) {
			Uint16List t11993_a = chars(text!);
			int t11994_p = CharSpan.trimCharSpan(t11993_a, 0, text!.length);
			int t11995_o = t11994_p ~/ 67108864;
			int t11996_n = t11994_p % 67108864;
			int t11997_p = CharSpan.trimEndCharSpanCharSpan(t11993_a, t11995_o, t11996_n, chars("px"), 0, 2);
			int t11998_o = t11997_p ~/ 67108864;
			int t11999_n = t11997_p % 67108864;
			t12000_b = doubleTryParseSpan(t11993_a, t11998_o, t11999_n, 167, width);
		}
		return t12000_b ? width[0] : 8.0;
	}

	static GitArrow? arrow(GitLayout layout, String id) {
		List<GitArrow> t12001_l = layout.arrows;
		int t12002_n = t12001_l.length;
		for (int t12003_i = 0; t12003_i < t12002_n; t12003_i++) {
			GitArrow arrow = t12001_l[t12003_i];
			{
				if (GitAnimation.arrowId(arrow.from, arrow.to) == id) {
					return arrow;
				}
			}
		}
		return null;
	}

	static GitCommitPart? commit(GitLayout layout, String id) {
		List<GitCommitPart> t12004_l = layout.commits;
		int t12005_n = t12004_l.length;
		for (int t12006_i = 0; t12006_i < t12005_n; t12006_i++) {
			GitCommitPart commit = t12004_l[t12006_i];
			{
				if (commit.id == id) {
					return commit;
				}
			}
		}
		return null;
	}

	static GitBranchPart? branch(GitLayout layout, String id) {
		List<GitBranchPart> t12007_l = layout.branches;
		int t12008_n = t12007_l.length;
		for (int t12009_i = 0; t12009_i < t12008_n; t12009_i++) {
			GitBranchPart branch = t12007_l[t12009_i];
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
		List<CssRule> t12010_l = rules;
		int t12011_n = t12010_l.length;
		for (int t12012_i = 0; t12012_i < t12011_n; t12012_i++) {
			CssRule rule = t12010_l[t12012_i];
			{
				CssStyleRule? style = null;
				if (((style = rule is CssStyleRule ? rule as CssStyleRule : null) != null) && GitAnimation.hasSelector(style!, wanted)) {
					List<CssDeclaration> t12013_l = style!.declarations;
					int t12014_n = t12013_l.length;
					for (int t12015_i = 0; t12015_i < t12014_n; t12015_i++) {
						CssDeclaration declaration = t12013_l[t12015_i];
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
		List<CssSelector> t12016_l = style.selectors;
		int t12017_n = t12016_l.length;
		for (int t12018_i = 0; t12018_i < t12017_n; t12018_i++) {
			CssSelector selector = t12016_l[t12018_i];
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
