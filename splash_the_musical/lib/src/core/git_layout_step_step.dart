// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitLayoutStepStep {
	late final GitDocument _document;
	late final DiagramRenderContext _context;
	late final MermaidConfig _config;
	late final GitGraphDiagramConfig _git;
	late final ITextMeasurer _measurer;
	late final GitData _data;
	int _dir = 0;
	bool _vertical = false;
	bool _redux = false;
	bool _colorTheme = false;
	bool _dark = false;
	bool _parallel = false;
	FontSpec _font = FontSpec();
	final Map<String, (double, int)> _branchPos = <String, (double, int)>{};
	final Map<String, (double, double)> _commitPos = <String, (double, double)>{};
	final Map<String, GitLayoutStepCommit> _commits = <String, GitLayoutStepCommit>{};
	final List<GitLayoutStepCommit> _sorted = <GitLayoutStepCommit>[];
	final List<double> _lanes = <double>[];
	final List<GitCommitPart> _drawn = <GitCommitPart>[];
	double _maxPos = 0.0;

	GitLayoutStepStep(GitDocument document, DiagramRenderContext context) {
		this._document = document;
		this._context = context;
		this._config = context.config;
		this._git = this._config.gitGraph;
		this._measurer = context.textMeasurer;
		this._data = GitData.build(document);
		this._dir = document.direction ?? 0;
		int t12108_p;
		this._vertical = ((t12108_p = this._dir) == 1) || (t12108_p == 2);
		String? theme = this._config.theme;
		this._redux = GitLayoutStep.isRedux(theme);
		this._colorTheme = GitLayoutStep.isColorTheme(theme);
		this._dark = GitLayoutStep.isDark(theme);
		this._parallel = this._git.parallelCommits ?? false;
		String family = StringTrim.trimEndStringChar(GitLayoutStep.themeString(this._config, "fontFamily") ?? (this._config.fontFamily ?? "\"trebuchet ms\", verdana, arial, sans-serif"), 59);
		double size = GitLayoutStep.cssPixels(GitLayoutStep.themeString(this._config, "fontSize")) ?? (this._config.fontSize ?? 16.0);
		this._font = FontSpec.ofStringDoubleIntFontStyle(family, size, 400, 0);
		for (int i = 0; i < this._data.commits.length; i++) {
			GitLayoutStepCommit commit = GitLayoutStepCommit(this._data.commits[i], i);
			this._commits[commit.data.drawnId] = commit;
			this._sorted.add(commit);
		}
	}

	bool get rotate {
		return this._git.rotateCommitLabel ?? false;
	}

	GitLayout run() {
		List<String> branches = this.branches();
		double pos = 0.0;
		for (int index = 0; index < branches.length; index++) {
			String name = branches[index];
			this._context.checkpoint.check(0, 0);
			List<String> rows = GitLayoutStep.rows(name);
			FontSpec branchFont = this._font.copy();
			branchFont.family = this._config.fontFamily ?? this._font.family;
			GitBox? label = this.rowsBox(rows, branchFont);
			this._branchPos[name] = (pos, index);
			pos += ((50 + (this.rotate ? 40 : 0)).toDouble()) + (this._vertical ? (((label == null) ? 0.0 : label!.width) / 2.0) : 0.0);
		}
		this.commits(false);
		List<GitBranchPart> drawnBranches = (this._git.showBranches ?? false) ? this.drawBranches(branches) : (<GitBranchPart>[]);
		List<GitArrow> arrows = this.arrows();
		this.commits(true);
		GitBounds bounds = GitBounds();
		List<GitBranchPart> t12109_l = drawnBranches;
		int t12110_n = t12109_l.length;
		for (int t12111_i = 0; t12111_i < t12110_n; t12111_i++) {
			GitBranchPart branch = t12109_l[t12111_i];
			{
				bounds.add(branch.lineBox);
				bounds.add(branch.labelBox);
			}
		}
		List<GitArrow> t12112_l = arrows;
		int t12113_n = t12112_l.length;
		for (int t12114_i = 0; t12114_i < t12113_n; t12114_i++) {
			GitArrow arrow = t12112_l[t12114_i];
			{
				bounds.add(arrow.box);
			}
		}
		List<GitCommitPart> t12115_l = this._drawn;
		int t12116_n = t12115_l.length;
		for (int t12117_i = 0; t12117_i < t12116_n; t12117_i++) {
			GitCommitPart commit = t12115_l[t12117_i];
			{
				List<GitShape> t12118_l = commit.bullet;
				int t12119_n = t12118_l.length;
				for (int t12120_i = 0; t12120_i < t12119_n; t12120_i++) {
					GitShape shape = t12118_l[t12120_i];
					{
						bounds.add(shape.box);
					}
				}
				bounds.add((commit.label == null) ? null : commit.label!.box);
				List<GitTag> t12121_l = commit.tags;
				int t12122_n = t12121_l.length;
				for (int t12123_i = 0; t12123_i < t12122_n; t12123_i++) {
					GitTag tag = t12121_l[t12123_i];
					{
						bounds.add(tag.box);
						bounds.add(tag.holeBox);
					}
				}
			}
		}
		GitTitle? title = this.title(bounds.box);
		bounds.add((title == null) ? null : title!.box);
		GitBox box = bounds.box ?? (GitBox());
		double padding = this._git.diagramPadding ?? 8.0;
		double width = box.width + (padding * 2.0);
		double height = box.height + (padding * 2.0);
		MermaidValue? gradient = null;
		bool useGradient = ((gradient = GitLayoutStep.themeValue(this._config, "useGradient")) != null) && PreambleParser.isTruthy(gradient!);
		GitLayout t12125_new = GitLayout(width, (this._git.useMaxWidth ?? false) ? null : height, SvgViewBox.ofDoubleDoubleDoubleDouble(box.x - padding, box.y - padding, width, height));
		t12125_new.gradient = useGradient ? (GitLayoutStep.themeString(this._config, "gradientStart") ?? "undefined", GitLayoutStep.themeString(this._config, "gradientStop") ?? "undefined") : null;
		t12125_new.dropShadow = ((this._config.look == "neo") && this._redux) ? (GitLayoutStep.themeString(this._config, "filterColor") ?? "undefined") : null;
		t12125_new.branches = drawnBranches;
		t12125_new.arrows = arrows;
		t12125_new.commits = this._drawn;
		t12125_new.title = title;
		return t12125_new;
	}

	List<String> branches() {
		double? mainOrder = this._git.mainBranchOrder;
		List<(String, double, int)> ordered = <(String, double, int)>[];
		for (int i = 0; i < this._data.branches.length; i++) {
			GitDataBranch b = this._data.branches[i];
			ordered.add((b.name, b.order ?? (mainOrder ?? (doubleParse("0.${i.toString()}", 231))), i));
		}
		ordered.sort(((String, double, int) a, (String, double, int) b) {
			int c = NumberCompare.compareToDoubleDouble(a.$2, b.$2);
			return (c != 0) ? c : (a.$3 - b.$3);
		});
		List<String> names = <String>[];
		List<(String, double, int)> t12126_l = ordered;
		int t12127_n = t12126_l.length;
		for (int t12128_i = 0; t12128_i < t12127_n; t12128_i++) {
			(String, double, int) t12129_e = t12126_l[t12128_i];
			String b_1 = t12129_e.$1;
			double b_2 = t12129_e.$2;
			int b_3 = t12129_e.$3;
			{
				names.add(b_1);
			}
		}
		return names;
	}

	void commits(bool draw) {
		double pos = this._vertical ? 30.0 : 0.0;
		bool reverse = this._dir == 2;
		if (reverse && this._parallel) {
			this.parallelBottomToTop(pos);
		}
		for (int i = 0; i < this._sorted.length; i++) {
			GitLayoutStepCommit commit = this._sorted[reverse ? ((this._sorted.length - 1) - i) : i];
			this._context.checkpoint.check(0, 0);
			if (this._parallel) {
				pos = this.calculatePosition(commit.data);
			}
			(double, double, double) t12130_t = this.commitPosition(commit.data, pos);
			double x = t12130_t.$1;
			double y = t12130_t.$2;
			double posWithOffset = t12130_t.$3;
			if (draw) {
				this.drawCommit(commit, x, y, posWithOffset, pos);
			}
			this._commitPos[commit.data.drawnId] = this._vertical ? (x, posWithOffset) : (posWithOffset, y);
			pos = ((this._dir == 2) && this._parallel) ? (pos + 40.0) : ((pos + 40.0) + 10.0);
			if (pos > this._maxPos) {
				this._maxPos = pos;
			}
		}
	}

	(double, double, double) commitPosition(GitDataCommit commit, double pos) {
		double posWithOffset = ((this._dir == 2) && this._parallel) ? pos : (pos + 10.0);
		double branchY = (dictionaryGet<String, (double, int)>(this._branchPos, commit.branch)).$1;
		double x = this._vertical ? branchY : posWithOffset;
		double y = this._vertical ? posWithOffset : (branchY + (this._redux ? 7.0 : (-2.0)));
		return (x, y, posWithOffset);
	}

	double calculatePosition(GitDataCommit commit) {
		if (commit.parents.length > 0) {
			String? closest = null;
			if ((closest = this.closestParent(commit.parents)) != null) {
				(double, double) t12132_t = dictionaryGetValueOrDefault<String, (double, double)>(this._commitPos, closest!, (0.0, 0.0));
				double parent_1 = t12132_t.$1;
				double parent_2 = t12132_t.$2;
				int t12133_s;
				return ((t12133_s = this._dir) == 1) ? (parent_2 + 40.0) : ((t12133_s == 2) ? ((dictionaryGetValueOrDefault<String, (double, double)>(this._commitPos, commit.drawnId, (0.0, 0.0))).$2 - 40.0) : (parent_1 + 40.0));
			}
			return 0.0;
		}
		int t12134_s;
		return ((t12134_s = this._dir) == 1) ? 30.0 : ((t12134_s == 2) ? ((dictionaryGetValueOrDefault<String, (double, double)>(this._commitPos, commit.drawnId, (0.0, 0.0))).$2 - 40.0) : 0.0);
	}

	String? closestParent(List<String> parents) {
		String? closest = null;
		bool bottomToTop = this._dir == 2;
		double target = bottomToTop ? double.infinity : 0.0;
		List<String> t12135_l = parents;
		int t12136_n = t12135_l.length;
		for (int t12137_i = 0; t12137_i < t12136_n; t12137_i++) {
			String parent = t12135_l[t12137_i];
			{
				List<(double, double)?> position = List<(double, double)?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, (double, double)>(this._commitPos, parent, position, (0.0, 0.0)))) {
					continue;
				}
				double at = this._vertical ? position[0]!.$2 : position[0]!.$1;
				if (bottomToTop ? (at <= target) : (at >= target)) {
					closest = parent;
					target = at;
				}
			}
		}
		return closest;
	}

	void parallelBottomToTop(double defaultPos) {
		double curPos = defaultPos;
		double maxPosition = defaultPos;
		List<GitDataCommit> roots = <GitDataCommit>[];
		List<GitLayoutStepCommit> t12138_l = this._sorted;
		int t12139_n = t12138_l.length;
		for (int t12140_i = 0; t12140_i < t12139_n; t12140_i++) {
			GitLayoutStepCommit t12141_e = t12138_l[t12140_i];
			GitDataCommit? commit = t12141_e.data;
			{
				if (commit!.parents.length > 0) {
					String? closest = this.closestParent(commit!.parents);
					curPos = ((closest == null) ? 0.0 : (dictionaryGet<String, (double, double)>(this._commitPos, closest!)).$2) + 40.0;
					maxPosition = math.max(curPos, maxPosition);
				} else {
					roots.add(commit!);
				}
				this._commitPos[commit!.drawnId] = ((dictionaryGet<String, (double, int)>(this._branchPos, commit!.branch)).$1, curPos + 10.0);
			}
		}
		curPos = maxPosition;
		List<GitDataCommit> t12142_l = roots;
		int t12143_n = t12142_l.length;
		for (int t12144_i = 0; t12144_i < t12143_n; t12144_i++) {
			GitDataCommit root = t12142_l[t12144_i];
			{
				this._commitPos[root.drawnId] = ((dictionaryGet<String, (double, int)>(this._branchPos, root.branch)).$1, curPos + defaultPos);
			}
		}
		List<GitLayoutStepCommit> t12145_l = this._sorted;
		int t12146_n = t12145_l.length;
		for (int t12147_i = 0; t12147_i < t12146_n; t12147_i++) {
			GitLayoutStepCommit t12148_e = t12145_l[t12147_i];
			GitDataCommit? commit = t12148_e.data;
			{
				if (commit!.parents.length == 0) {
					continue;
				}
				String? closest = null;
				double maxY = double.infinity;
				List<String> t12149_l = commit!.parents;
				int t12150_n = t12149_l.length;
				for (int t12151_i = 0; t12151_i < t12150_n; t12151_i++) {
					String parent = t12149_l[t12151_i];
					{
						List<(double, double)?> position = List<(double, double)?>.filled(1, null);
						double parentY = (dictionaryTryGetValue<String, (double, double)>(this._commitPos, parent, position, (0.0, 0.0))) ? position[0]!.$2 : double.nan;
						if (parentY <= maxY) {
							closest = parent;
							maxY = parentY;
						}
					}
				}
				curPos = ((closest == null) ? 0.0 : (dictionaryGet<String, (double, double)>(this._commitPos, closest!)).$2) - 40.0;
				if (curPos <= maxPosition) {
					maxPosition = curPos;
				}
				this._commitPos[commit!.drawnId] = ((dictionaryGet<String, (double, int)>(this._branchPos, commit!.branch)).$1, curPos - 10.0);
			}
		}
	}

	void drawCommit(GitLayoutStepCommit commit, double x, double y, double posWithOffset, double pos) {
		GitDataCommit data = commit.data;
		int? t12152_s;
		int kind = (((t12152_s = data.customType) != null) && (t12152_s! == 0)) ? 0 : (((t12152_s != null) && (t12152_s! == 1)) ? 1 : (((t12152_s != null) && (t12152_s! == 2)) ? 2 : data.kind));
		String typeClass = (kind == 1) ? "commit-reverse" : ((kind == 2) ? "commit-highlight" : ((kind == 3) ? "commit-merge" : ((kind == 4) ? "commit-cherry-pick" : "commit-normal")));
		int branchIndex = (dictionaryGet<String, (double, int)>(this._branchPos, data.branch)).$2;
		GitCommitPart t12153_new = GitCommitPart();
		t12153_new.index = commit.index;
		t12153_new.id = data.drawnId;
		t12153_new.color = JsNumber.toString_(GitLayoutStep.colorIndex(branchIndex.toDouble(), 8.0, this._colorTheme));
		t12153_new.bullet = this.bullet(data.drawnId, x, y, typeClass, branchIndex, kind);
		t12153_new.label = this.label(data, x, y, posWithOffset, pos);
		t12153_new.tags = this.tags(data, x, y, posWithOffset, pos);
		this._drawn.add(t12153_new);
	}

	List<GitShape> bullet(String id, double x, double y, String typeClass, int branchIndex, int kind) {
		String color = JsNumber.toString_(GitLayoutStep.colorIndex(branchIndex.toDouble(), 8.0, this._colorTheme));
		List<GitShape> shapes = <GitShape>[];
		if (kind == 2) {
			shapes.add(GitShape(1, "commit ${id} commit-highlight${color} ${typeClass}-outer", (x - 10.0) + ((this._redux ? 3 : 0).toDouble()), (y - 10.0) + ((this._redux ? 3 : 0).toDouble()), (this._redux ? 14 : 20).toDouble(), 0.0, 0.0));
			shapes.add(GitShape(1, "commit ${id} commit${color} ${typeClass}-inner", (x - 6.0) + ((this._redux ? 2 : 0).toDouble()), (y - 6.0) + ((this._redux ? 2 : 0).toDouble()), (this._redux ? 8 : 12).toDouble(), 0.0, 0.0));
		} else if (kind == 4) {
			String cls = "commit ${id} ${typeClass}";
			String paint = this._dark ? "#000000" : "#fff";
			double small = this._redux ? 2.5 : 2.75;
			shapes.add(GitShape(0, cls, x, y, (this._redux ? 7 : 10).toDouble(), 0.0, 0.0));
			GitShape t12154_new = GitShape(0, cls, x - 3.0, y + 2.0, small, 0.0, 0.0);
			t12154_new.paint = paint;
			shapes.add(t12154_new);
			GitShape t12155_new = GitShape(0, cls, x + 3.0, y + 2.0, small, 0.0, 0.0);
			t12155_new.paint = paint;
			shapes.add(t12155_new);
			GitShape t12156_new = GitShape(2, cls, x + 3.0, y + 1.0, 0.0, x, y - 5.0);
			t12156_new.paint = paint;
			shapes.add(t12156_new);
			GitShape t12157_new = GitShape(2, cls, x - 3.0, y + 1.0, 0.0, x, y - 5.0);
			t12157_new.paint = paint;
			shapes.add(t12157_new);
		} else {
			shapes.add(GitShape(0, "commit ${id} commit${color}", x, y, (this._redux ? 7 : 10).toDouble(), 0.0, 0.0));
			if (kind == 3) {
				shapes.add(GitShape(0, "commit ${typeClass} ${id} commit${color}", x, y, (this._redux ? 5 : 6).toDouble(), 0.0, 0.0));
			}
			if (kind == 1) {
				shapes.add(GitShape(3, "commit ${typeClass} ${id} commit${color}", x, y, (this._redux ? 4 : 5).toDouble(), 0.0, 0.0));
			}
		}
		return shapes;
	}

	GitCommitLabel? label(GitDataCommit commit, double x, double y, double posWithOffset, double pos) {
		if (((commit.kind == 4) || ((commit.kind == 3) && (commit.id == null))) || (!(this._git.showCommitLabel ?? false))) {
			return null;
		}
		FontSpec font = this.commitLabelFont();
		String text = GitLayoutStep.collapsed(commit.drawnId);
		GitBox? t12158_p;
		if ((t12158_p = this.textBox(text, font, 0.0, 0.0, false)) == null) {
			return null;
		}
		double w = t12158_p!.width;
		double h = t12158_p!.height;
		double textX;
		double textY;
		GitBox background = GitBox();
		if (this._vertical) {
			background = GitBox.ofDoubleDoubleDoubleDouble(x - ((w + 16.0) + 5.0), y - 12.0, w + 4.0, h + 4.0);
			textX = x - (w + 16.0);
			textY = (y + h) - 12.0;
		} else {
			background = GitBox.ofDoubleDoubleDoubleDouble((posWithOffset - (w / 2.0)) - 2.0, y + 13.5, w + 4.0, h + 4.0);
			textX = posWithOffset - (w / 2.0);
			textY = y + 25.0;
		}
		GitTransform wrapper = GitTransform.None;
		GitTransform children = GitTransform.None;
		if (this.rotate) {
			if (this._vertical) {
				children = GitTransform.ofGitTurnDoubleDoubleDoubleDoubleDouble(1, -45.0, x, y, 0.0, 0.0);
			} else {
				double rx = (-7.5) - (((w + 10.0) / 25.0) * 9.5);
				double ry = 10.0 + ((w / 25.0) * 8.5);
				wrapper = GitTransform.ofGitTurnDoubleDoubleDoubleDoubleDouble(2, -45.0, pos, y, rx, ry);
			}
		}
		GitBounds local = GitBounds();
		local.add(children.apply(background));
		GitBox? t12159_p;
		local.add(((t12159_p = this.textBox(text, font, textX, textY, false)) != null) ? children.apply(t12159_p!) : null);
		GitCommitLabel t12160_new = GitCommitLabel();
		t12160_new.text = GitLayoutStep.shownString(text);
		t12160_new.textX = textX;
		t12160_new.textY = textY;
		t12160_new.background = background;
		t12160_new.wrapper = wrapper;
		t12160_new.children = children;
		t12160_new.box = wrapper.apply(local.box!);
		return t12160_new;
	}

	List<GitTag> tags(GitDataCommit commit, double x, double y, double posWithOffset, double pos) {
		List<GitTag> tags = <GitTag>[];
		if (commit.tags.length == 0) {
			return tags;
		}
		FontSpec font = this.tagFont();
		List<(String, GitBox?, double)> measured = <(String, GitBox?, double)>[];
		double maxWidth = 0.0;
		double maxHeight = 0.0;
		double yOffset = 0.0;
		for (int i = commit.tags.length - 1; i >= 0; i--) {
			String text = GitLayoutStep.collapsed(commit.tags[i]);
			GitBox? box = this.textBox(text, font, 0.0, (y - 16.0) - yOffset, false);
			maxWidth = math.max(maxWidth, (box == null) ? 0.0 : box!.width);
			maxHeight = math.max(maxHeight, (box == null) ? 0.0 : box!.height);
			measured.add((text, box, yOffset));
			yOffset += 20.0;
		}
		List<(String, GitBox?, double)> t12161_l = measured;
		int t12162_n = t12161_l.length;
		for (int t12163_i = 0; t12163_i < t12162_n; t12163_i++) {
			(String, GitBox?, double) t12164_e = t12161_l[t12163_i];
			String text = t12164_e.$1;
			GitBox? box = t12164_e.$2;
			double offset = t12164_e.$3;
			{
				double h2 = maxHeight / 2.0;
				double ly = (y - 19.2) - offset;
				List<ShapePoint?> points;
				double holeX;
				double holeY;
				double textX;
				double textY;
				GitTransform shape = GitTransform.None;
				GitTransform textTransform = GitTransform.None;
				if (this._vertical) {
					double yOrigin = pos + offset;
					points = <ShapePoint?>[ShapePoint.ofDoubleDouble(x, yOrigin + 2.0), ShapePoint.ofDoubleDouble(x, yOrigin - 2.0), ShapePoint.ofDoubleDouble(x + 10.0, (yOrigin - h2) - 2.0), ShapePoint.ofDoubleDouble(((x + 10.0) + maxWidth) + 4.0, (yOrigin - h2) - 2.0), ShapePoint.ofDoubleDouble(((x + 10.0) + maxWidth) + 4.0, (yOrigin + h2) + 2.0), ShapePoint.ofDoubleDouble(x + 10.0, (yOrigin + h2) + 2.0)];
					holeX = x + 2.0;
					holeY = yOrigin;
					textX = x + 5.0;
					textY = yOrigin + 3.0;
					shape = GitTransform.ofGitTurnDoubleDoubleDoubleDoubleDouble(2, 45.0, x, pos, 12.0, 12.0);
					textTransform = GitTransform.ofGitTurnDoubleDoubleDoubleDoubleDouble(2, 45.0, x, pos, 14.0, 14.0);
				} else {
					points = <ShapePoint?>[ShapePoint.ofDoubleDouble((pos - (maxWidth / 2.0)) - 2.0, ly + 2.0), ShapePoint.ofDoubleDouble((pos - (maxWidth / 2.0)) - 2.0, ly - 2.0), ShapePoint.ofDoubleDouble((posWithOffset - (maxWidth / 2.0)) - 4.0, (ly - h2) - 2.0), ShapePoint.ofDoubleDouble((posWithOffset + (maxWidth / 2.0)) + 4.0, (ly - h2) - 2.0), ShapePoint.ofDoubleDouble((posWithOffset + (maxWidth / 2.0)) + 4.0, (ly + h2) + 2.0), ShapePoint.ofDoubleDouble((posWithOffset - (maxWidth / 2.0)) - 4.0, (ly + h2) + 2.0)];
					holeX = (pos - (maxWidth / 2.0)) + 2.0;
					holeY = ly;
					textX = posWithOffset - (((box == null) ? 0.0 : box!.width) / 2.0);
					textY = (y - 16.0) - offset;
				}
				GitBounds polygon = GitBounds();
				List<ShapePoint?> t12165_l = points;
				int t12166_n = t12165_l.length;
				for (int t12167_i = 0; t12167_i < t12166_n; t12167_i++) {
					ShapePoint t12168_e = t12165_l[t12167_i]!;
					double px = t12168_e.x;
					double py = t12168_e.y;
					{
						polygon.add(GitBox.ofDoubleDoubleDoubleDouble(px, py, 0.0, 0.0));
					}
				}
				GitBounds union = GitBounds();
				union.add(shape.apply(polygon.box!));
				GitBox? t12169_p;
				union.add(((t12169_p = this.textBox(text!, font, textX, textY, false)) != null) ? textTransform.apply(t12169_p!) : null);
				GitTag t12170_new = GitTag();
				t12170_new.text = GitLayoutStep.shownString(text!);
				t12170_new.points = points.cast<ShapePoint>();
				t12170_new.holeX = holeX;
				t12170_new.holeY = holeY;
				t12170_new.textX = textX;
				t12170_new.textY = textY;
				t12170_new.shape = shape;
				t12170_new.textTransform = textTransform;
				t12170_new.box = union.box!;
				t12170_new.holeBox = shape.apply(GitBox.ofDoubleDoubleDoubleDouble(holeX - 1.5, holeY - 1.5, 3.0, 3.0));
				tags.add(t12170_new);
			}
		}
		return tags;
	}

	List<GitBranchPart> drawBranches(List<String> branches) {
		List<GitBranchPart> parts = <GitBranchPart>[];
		double limit = this._redux ? GitLayoutStep.themeNumber(GitLayoutStep.themeValue(this._config, "THEME_COLOR_LIMIT")) : 8.0;
		bool neo = this._config.look == "neo";
		FontSpec font = this._font;
		if (this._redux) {
			FontSpec t12171_new = this._font.copy();
			t12171_new.weight = GitLayoutStep.fontWeight(GitLayoutStep.themeValue(this._config, "noteFontWeight"));
			font = t12171_new;
		}
		for (int index = 0; index < branches.length; index++) {
			String name = branches[index];
			double color = GitLayoutStep.colorIndex(index.toDouble(), limit, this._colorTheme);
			double pos = (dictionaryGet<String, (double, int)>(this._branchPos, name)).$1;
			double spineY = this._vertical ? pos : (this._redux ? ((pos + 6.0) + 1.0) : (pos - 2.0));
			int t12172_s;
			(double, double, double, double) t12173_t = ((t12172_s = this._dir) == 1) ? (pos, 30.0, pos, this._maxPos) : ((t12172_s == 2) ? (pos, this._maxPos, pos, 30.0) : (0.0, spineY, this._maxPos, spineY));
			double x1 = t12173_t.$1;
			double y1 = t12173_t.$2;
			double x2 = t12173_t.$3;
			double y2 = t12173_t.$4;
			this._lanes.add(spineY);
			List<String> rows = GitLayoutStep.rows(name);
			GitBox? text = this.rowsBox(rows, font);
			double w = (text == null) ? 0.0 : text!.width;
			double h = (text == null) ? 0.0 : text!.height;
			int radius = this._redux ? 0 : 4;
			int padX = this._redux ? 16 : 0;
			double padY = this._redux ? 12.0 : 0.0;
			int turn = this.rotate ? 30 : 0;
			GitBox background = GitBox.ofDoubleDoubleDoubleDouble(((-w) - 4.0) - (turn.toDouble()), ((-h) / 2.0) + 10.0, (w + 18.0) + (padX.toDouble()), (h + 4.0) + padY);
			double labelX = (((-w) - 14.0) - (turn.toDouble())) + ((padX ~/ 2).toDouble());
			double labelY = (spineY - (h / 2.0)) - 2.0;
			(double, double)? move = null;
			int t12174_s = this._dir;
			if (t12174_s == 1) {
				GitBox t12175_new = background.copy();
				t12175_new.x = (pos - (w / 2.0)) - 10.0;
				t12175_new.y = 0.0;
				background = t12175_new;
				double t12176_d = (pos - (w / 2.0)) - 5.0;
				labelX = t12176_d;
				labelY = 0.0;
				if (this._redux) {
					move = ((((-padX) ~/ 2) - 3).toDouble(), (-padY) - 10.0);
					labelY = ((-padY) * 2.0) + 7.0;
				}
			} else if (t12174_s == 2) {
				GitBox t12177_new = background.copy();
				t12177_new.x = (pos - (w / 2.0)) - 10.0;
				t12177_new.y = this._maxPos;
				background = t12177_new;
				double t12178_d = (pos - (w / 2.0)) - 5.0;
				double t12179_d = this._maxPos;
				labelX = t12178_d;
				labelY = t12179_d;
				if (this._redux) {
					move = ((((-padX) ~/ 2) - 3).toDouble(), padY + 10.0);
					labelY = (this._maxPos + (padY * 2.0)) + 4.0;
				}
			} else {
				move = (-19.0, (spineY - 12.0) - (padY / 2.0));
			}
			GitBounds labelBox = GitBounds();
			(double, double)? t12180_p;
			labelBox.add(((t12180_p = move) != null) ? background.offset(t12180_p!.$1, t12180_p!.$2) : background);
			labelBox.add((text == null) ? null : text!.offset(labelX, labelY));
			GitBranchPart t12181_new = GitBranchPart();
			t12181_new.name = name;
			t12181_new.color = color;
			t12181_new.x1 = x1;
			t12181_new.y1 = y1;
			t12181_new.x2 = x2;
			t12181_new.y2 = y2;
			t12181_new.background = background;
			t12181_new.radius = radius.toDouble();
			t12181_new.backgroundMove = move;
			t12181_new.neo = neo;
			t12181_new.labelX = labelX;
			t12181_new.labelY = labelY;
			t12181_new.rows = GitLayoutStep.shownList(rows).cast<String>();
			t12181_new.labelBox = labelBox.box!;
			parts.add(t12181_new);
		}
		return parts;
	}

	List<GitArrow> arrows() {
		List<GitArrow> arrows = <GitArrow>[];
		List<GitDataCommit> t12182_l = this._data.mapOrder;
		int t12183_n = t12182_l.length;
		for (int t12184_i = 0; t12184_i < t12183_n; t12184_i++) {
			GitDataCommit commit = t12182_l[t12184_i];
			{
				List<String> t12185_l = commit.parents;
				int t12186_n = t12185_l.length;
				for (int t12187_i = 0; t12187_i < t12186_n; t12187_i++) {
					String parent = t12185_l[t12187_i];
					{
						this._context.checkpoint.check(0, 0);
						List<GitLayoutStepCommit?> from = List<GitLayoutStepCommit?>.filled(1, null);
						GitArrow? arrow = null;
						if ((dictionaryTryGetValue<String, GitLayoutStepCommit>(this._commits, parent, from, null)) && ((arrow = this.arrow(from[0]!.data, commit)) != null)) {
							arrows.add(arrow!);
						}
					}
				}
			}
		}
		return arrows;
	}

	GitArrow? arrow(GitDataCommit a, GitDataCommit b) {
		List<(double, double)?> p1 = List<(double, double)?>.filled(1, null);
		List<(double, double)?> p2 = List<(double, double)?>.filled(1, null);
		if ((!(dictionaryTryGetValue<String, (double, double)>(this._commitPos, a.drawnId, p1, (0.0, 0.0)))) || (!(dictionaryTryGetValue<String, (double, double)>(this._commitPos, b.drawnId, p2, (0.0, 0.0))))) {
			return null;
		}
		bool reroute = this.shouldReroute(a, b, p1[0]!, p2[0]!);
		int color = (dictionaryGet<String, (double, int)>(this._branchPos, b.branch)).$2;
		bool mergeFromOther = (b.kind == 3) && (a.drawnId != b.parents[0]);
		if (mergeFromOther) {
			color = (dictionaryGet<String, (double, int)>(this._branchPos, a.branch)).$2;
		}
		List<(double, double)?> points;
		double radius;
		int sweep1;
		int sweep2 = 0;
		if (reroute) {
			radius = 10.0;
			double Offset = 10.0;
			double lineY = (p1[0]!.$2 < p2[0]!.$2) ? this.findLane(p1[0]!.$2, p2[0]!.$2, 0) : this.findLane(p2[0]!.$2, p1[0]!.$2, 0);
			double lineX = (p1[0]!.$1 < p2[0]!.$1) ? this.findLane(p1[0]!.$1, p2[0]!.$1, 0) : this.findLane(p2[0]!.$1, p1[0]!.$1, 0);
			if (this._dir == 1) {
				if (p1[0]!.$1 < p2[0]!.$1) {
					sweep1 = 1;
					sweep2 = 0;
					points = <(double, double)?>[p1[0]!, (lineX - radius, p1[0]!.$2), (lineX, p1[0]!.$2 + 10.0), (lineX, p2[0]!.$2 - radius), (lineX + 10.0, p2[0]!.$2), p2[0]!];
				} else {
					color = (dictionaryGet<String, (double, int)>(this._branchPos, a.branch)).$2;
					sweep1 = 0;
					sweep2 = 1;
					points = <(double, double)?>[p1[0]!, (lineX + radius, p1[0]!.$2), (lineX, p1[0]!.$2 + 10.0), (lineX, p2[0]!.$2 - radius), (lineX - 10.0, p2[0]!.$2), p2[0]!];
				}
			} else if (this._dir == 2) {
				if (p1[0]!.$1 < p2[0]!.$1) {
					sweep1 = 0;
					sweep2 = 1;
					points = <(double, double)?>[p1[0]!, (lineX - radius, p1[0]!.$2), (lineX, p1[0]!.$2 - 10.0), (lineX, p2[0]!.$2 + radius), (lineX + 10.0, p2[0]!.$2), p2[0]!];
				} else {
					color = (dictionaryGet<String, (double, int)>(this._branchPos, a.branch)).$2;
					sweep1 = 1;
					sweep2 = 0;
					points = <(double, double)?>[p1[0]!, (lineX + radius, p1[0]!.$2), (lineX, p1[0]!.$2 - 10.0), (lineX, p2[0]!.$2 + radius), (lineX - 10.0, p2[0]!.$2), p2[0]!];
				}
			} else if (p1[0]!.$2 < p2[0]!.$2) {
				sweep1 = 0;
				sweep2 = 1;
				points = <(double, double)?>[p1[0]!, (p1[0]!.$1, lineY - radius), (p1[0]!.$1 + 10.0, lineY), (p2[0]!.$1 - radius, lineY), (p2[0]!.$1, lineY + 10.0), p2[0]!];
			} else {
				color = (dictionaryGet<String, (double, int)>(this._branchPos, a.branch)).$2;
				sweep1 = 1;
				sweep2 = 0;
				points = <(double, double)?>[p1[0]!, (p1[0]!.$1, lineY + radius), (p1[0]!.$1 + 10.0, lineY), (p2[0]!.$1 - radius, lineY), (p2[0]!.$1, lineY - 10.0), p2[0]!];
			}
		} else {
			radius = 20.0;
			double Offset = 20.0;
			sweep1 = 0;
			points = <(double, double)?>[p1[0]!, p2[0]!];
			if (this._vertical) {
				bool down = this._dir == 1;
				double turnY = down ? (p2[0]!.$2 - radius) : (p2[0]!.$2 + radius);
				double stepY = down ? (p1[0]!.$2 + 20.0) : (p1[0]!.$2 - 20.0);
				if ((p1[0]!.$1 < p2[0]!.$1) && mergeFromOther) {
					sweep1 = down ? 0 : 1;
					points = <(double, double)?>[p1[0]!, (p1[0]!.$1, turnY), (p1[0]!.$1 + 20.0, p2[0]!.$2), p2[0]!];
				} else if (p1[0]!.$1 < p2[0]!.$1) {
					sweep1 = down ? 1 : 0;
					points = <(double, double)?>[p1[0]!, (p2[0]!.$1 - radius, p1[0]!.$2), (p2[0]!.$1, stepY), p2[0]!];
				} else if ((p1[0]!.$1 > p2[0]!.$1) && mergeFromOther) {
					sweep1 = down ? 1 : 0;
					points = <(double, double)?>[p1[0]!, (p1[0]!.$1, turnY), (p1[0]!.$1 - 20.0, p2[0]!.$2), p2[0]!];
				} else if (p1[0]!.$1 > p2[0]!.$1) {
					sweep1 = down ? 0 : 1;
					points = <(double, double)?>[p1[0]!, (p2[0]!.$1 + radius, p1[0]!.$2), (p2[0]!.$1, stepY), p2[0]!];
				}
			} else if ((p1[0]!.$2 < p2[0]!.$2) && mergeFromOther) {
				sweep1 = 1;
				points = <(double, double)?>[p1[0]!, (p2[0]!.$1 - radius, p1[0]!.$2), (p2[0]!.$1, p1[0]!.$2 + 20.0), p2[0]!];
			} else if (p1[0]!.$2 < p2[0]!.$2) {
				points = <(double, double)?>[p1[0]!, (p1[0]!.$1, p2[0]!.$2 - radius), (p1[0]!.$1 + 20.0, p2[0]!.$2), p2[0]!];
			} else if ((p1[0]!.$2 > p2[0]!.$2) && mergeFromOther) {
				points = <(double, double)?>[p1[0]!, (p2[0]!.$1 - radius, p1[0]!.$2), (p2[0]!.$1, p1[0]!.$2 - 20.0), p2[0]!];
			} else if (p1[0]!.$2 > p2[0]!.$2) {
				sweep1 = 1;
				points = <(double, double)?>[p1[0]!, (p1[0]!.$1, p2[0]!.$2 + radius), (p1[0]!.$1 + 20.0, p2[0]!.$2), p2[0]!];
			}
		}
		GitArrow t12189_new = GitArrow();
		t12189_new.points = points.cast<(double, double)>();
		t12189_new.radius = radius;
		t12189_new.sweep1 = sweep1;
		t12189_new.sweep2 = sweep2;
		t12189_new.color = GitLayoutStep.colorIndex(color.toDouble(), 8.0, this._colorTheme).toInt();
		t12189_new.from = a.drawnId;
		t12189_new.to = b.drawnId;
		return t12189_new;
	}

	bool shouldReroute(GitDataCommit a, GitDataCommit b, (double, double) p1, (double, double) p2) {
		bool bIsFurthest = this._vertical ? (p1.$1 < p2.$1) : (p1.$2 < p2.$2);
		String branch = bIsFurthest ? b.branch : a.branch;
		List<GitDataCommit> t12190_l = this._data.mapOrder;
		int t12191_n = t12190_l.length;
		for (int t12192_i = 0; t12192_i < t12191_n; t12192_i++) {
			GitDataCommit commit = t12190_l[t12192_i];
			{
				if (((commit.seq > a.seq) && (commit.seq < b.seq)) && (commit.branch == branch)) {
					return true;
				}
			}
		}
		return false;
	}

	double findLane(double y1, double y2, int depth) {
		while (true) {
			double candidate = y1 + ((y1 - y2).abs() / 2.0);
			if (depth > 5) {
				return candidate;
			}
			if (this._lanes.every((double lane) => (lane - candidate).abs() >= 10.0)) {
				this._lanes.add(candidate);
				return candidate;
			}
			double diff = (y1 - y2).abs();
			y2 -= diff / 5.0;
			depth++;
		}
	}

	GitTitle? title(GitBox? bounds) {
		String? title = this._document.diagramTitle ?? this._document.title;
		if ((title ?? "").isEmpty) {
			return null;
		}
		String text = GitLayoutStep.collapsed(FlowchartLabels.sanitizedString(title!));
		GitBox box = bounds ?? (GitBox());
		double x = box.x + (box.width / 2.0);
		double y = -(this._git.titleTopMargin ?? 0.0);
		FontSpec font = this._font.copy();
		font.size = 18.0;
		GitBox measured = this.textBox(text, font, x, y, true) ?? (GitBox.ofDoubleDoubleDoubleDouble(x, y, 0.0, 0.0));
		return GitTitle(GitLayoutStep.shownString(text), x, y, measured);
	}

	FontSpec commitLabelFont() {
		FontSpec font = this._font.copy();
		font.size = GitLayoutStep.cssPixels(GitLayoutStep.themeString(this._config, "commitLabelFontSize")) ?? this._font.size;
		if (GitLayoutStep.neoColors(this._config.theme)) {
			FontSpec t12193_new = font.copy();
			t12193_new.weight = GitLayoutStep.fontWeight(GitLayoutStep.themeValue(this._config, "noteFontWeight"));
			return t12193_new;
		}
		return font;
	}

	FontSpec tagFont() {
		FontSpec t12194_new = this._font.copy();
		t12194_new.size = GitLayoutStep.cssPixels(GitLayoutStep.themeString(this._config, "tagLabelFontSize")) ?? this._font.size;
		return t12194_new;
	}

	GitBox? textBox(String text, FontSpec font, double x, double y, bool middle) {
		if (text.length == 0) {
			return null;
		}
		String measured = XyChartEntities.encode(text);
		TextMetrics metrics = this._measurer.measure(chars(measured), 0, measured.length, font);
		double width = (metrics.width * 64.0).ceilToDouble() / 64.0;
		double start = middle ? (x - (width / 2.0)) : x;
		double left = start;
		double right = start + width;
		double top = ((y - (metrics.ascent + 0.5).floorToDouble()) * 64.0).floorToDouble() / 64.0;
		double bottom = ((y + (metrics.descent + 0.5).floorToDouble()) * 64.0).ceilToDouble() / 64.0;
		FontTableTextMeasurer? inkMeasurer = null;
		ITextMeasurer t12195_p;
		TextInk? t12196_p = null;
		if (((inkMeasurer = ((t12195_p = this._measurer) is FontTableTextMeasurer) ? (t12195_p as FontTableTextMeasurer?) : null) != null) && ((t12196_p = inkMeasurer!.ink(chars(measured), 0, measured.length, font)) != null)) {
			double line = (y * 64.0).floorToDouble() / 64.0;
			left = math.min(left, start + t12196_p!.left);
			right = math.max(right, start + t12196_p!.right);
			top = math.min(top, line + t12196_p!.top);
			bottom = math.max(bottom, line + t12196_p!.bottom);
		}
		return GitBox.ofDoubleDoubleDoubleDouble(left, top, right - left, bottom - top);
	}

	GitBox? rowsBox(List<String> rows, FontSpec font) {
		GitBounds bounds = GitBounds();
		double baseline = 0.0;
		List<String> t12197_l = rows;
		int t12198_n = t12197_l.length;
		for (int t12199_i = 0; t12199_i < t12198_n; t12199_i++) {
			String row = t12197_l[t12199_i];
			{
				if (row.length == 0) {
					continue;
				}
				baseline += font.size;
				bounds.add(this.textBox(StringReplace.replaceStringCharChar(row, 9, 32), font, 0.0, baseline, false));
			}
		}
		return bounds.box;
	}
}
