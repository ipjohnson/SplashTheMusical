// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GitRenderer {

	static void render(GitLayout layout, SvgWriter svg, String svgId, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages, double arrowWidth) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		bool animated = (((animation != null) || (states != null)) || (messages != null)) || svg.recordsLayers;
		GitRenderer.writeDefinitions(layout, svg, svgId);
		GitRenderer.group(svg, "commit-bullets");
		svg.endElement();
		GitRenderer.group(svg, "commit-labels");
		svg.endElement();
		if (layout.branches.length > 0) {
			svg.startElementString("g");
			List<GitBranchPart> t12362_l = layout.branches;
			int t12363_n = t12362_l.length;
			for (int t12364_i = 0; t12364_i < t12363_n; t12364_i++) {
				GitBranchPart branch = t12362_l[t12364_i];
				{
					String id = GitAnimation.branchId(branch.name);
					svg.beginLayer(id);
					bool classed = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id, 0));
					if (classed) {
						svg.startElementString("g");
					}
					GitRenderer.writeBranch(branch, svg, animated);
					if (classed) {
						svg.endElement();
					}
					AnimationStylesheet.endGroup(svg, classed);
					svg.endLayer();
				}
			}
			svg.endElement();
		}
		GitRenderer.group(svg, "commit-arrows");
		List<GitArrow> t12365_l = layout.arrows;
		int t12366_n = t12365_l.length;
		for (int t12367_i = 0; t12367_i < t12366_n; t12367_i++) {
			GitArrow arrow = t12365_l[t12367_i];
			{
				String id = GitAnimation.arrowId(arrow.from, arrow.to);
				svg.beginLayer(id);
				bool classed = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id, 0));
				GitRenderer.writeArrow(arrow, svg, classed);
				if (classed) {
					animation!.writeTravels(svg, id);
				}
				AnimationStylesheet.endGroup(svg, classed);
				svg.endLayer();
				if (states != null) {
					states!.writeLink(svg, id, GitAnimation.pathData(arrow), arrowWidth, null);
				}
				if (messages != null) {
					messages!.writeLink(svg, id);
				}
			}
		}
		svg.endElement();
		if ((states != null) && GitRenderer.anyCommit(layout, states!.drawsBehind)) {
			svg.startElementSvgName(SvgName.G);
			svg.writeAttributeSvgNameString(SvgName.Class, "stm-replicas");
			List<GitCommitPart> t12368_l = layout.commits;
			int t12369_n = t12368_l.length;
			for (int t12370_i = 0; t12370_i < t12369_n; t12370_i++) {
				GitCommitPart commit = t12368_l[t12370_i];
				{
					ShapeBounds bullet = GitAnimation.bullet(commit);
					states!.writeBehind(svg, commit.id, (bullet.minX + bullet.maxX) / 2.0, (bullet.minY + bullet.maxY) / 2.0, bullet.width, bullet.height);
				}
			}
			svg.endElement();
		}
		GitRenderer.group(svg, "commit-bullets");
		List<GitCommitPart> t12371_l = layout.commits;
		int t12372_n = t12371_l.length;
		for (int t12373_i = 0; t12373_i < t12372_n; t12373_i++) {
			GitCommitPart commit = t12371_l[t12373_i];
			{
				if (animated) {
					GitRenderer.writeCommit(commit, svg, animation);
					continue;
				}
				List<GitShape> t12374_l = commit.bullet;
				int t12375_n = t12374_l.length;
				for (int t12376_i = 0; t12376_i < t12375_n; t12376_i++) {
					GitShape shape = t12374_l[t12376_i];
					{
						GitRenderer.writeShape(shape, svg);
					}
				}
			}
		}
		svg.endElement();
		GitRenderer.group(svg, "commit-labels");
		if (!animated) {
			List<GitCommitPart> t12377_l = layout.commits;
			int t12378_n = t12377_l.length;
			for (int t12379_i = 0; t12379_i < t12378_n; t12379_i++) {
				GitCommitPart commit = t12377_l[t12379_i];
				{
					GitRenderer.writeLabels(commit, svg);
				}
			}
		}
		svg.endElement();
		GitRenderer.writeStates(svg, layout, states);
		if ((messages != null) && GitRenderer.anyArrow(layout, messages!.drawsTokens)) {
			svg.startElementSvgName(SvgName.G);
			svg.writeAttributeSvgNameString(SvgName.Class, "stm-tokens");
			List<GitArrow> t12380_l = layout.arrows;
			int t12381_n = t12380_l.length;
			for (int t12382_i = 0; t12382_i < t12381_n; t12382_i++) {
				GitArrow arrow = t12380_l[t12382_i];
				{
					messages!.writeTokens(svg, GitAnimation.arrowId(arrow.from, arrow.to));
				}
			}
			svg.endElement();
		}
		GitTitle? title = null;
		if ((title = layout.title) != null) {
			svg.startElementString("text");
			svg.writeAttributeStringString("text-anchor", "middle");
			svg.writeAttributeStringDouble("x", title!.x);
			svg.writeAttributeStringDouble("y", title!.y);
			svg.writeAttributeStringString("class", "gitTitleText");
			svg.writeText(chars(title!.text), 0, title!.text.length);
			svg.endElement();
		}
	}

	static bool anyCommit(GitLayout layout, bool Function(String) test) {
		List<GitCommitPart> t12384_l = layout.commits;
		int t12385_n = t12384_l.length;
		for (int t12386_i = 0; t12386_i < t12385_n; t12386_i++) {
			GitCommitPart commit = t12384_l[t12386_i];
			{
				if (test(commit.id)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool anyArrow(GitLayout layout, bool Function(String) test) {
		List<GitArrow> t12387_l = layout.arrows;
		int t12388_n = t12387_l.length;
		for (int t12389_i = 0; t12389_i < t12388_n; t12389_i++) {
			GitArrow arrow = t12387_l[t12389_i];
			{
				if (test(GitAnimation.arrowId(arrow.from, arrow.to))) {
					return true;
				}
			}
		}
		return false;
	}

	static void group(SvgWriter svg, String cls) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", cls);
	}

	static void writeCommit(GitCommitPart commit, SvgWriter svg, AnimationStylesheet? animation) {
		svg.beginLayer(commit.id);
		bool classed = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(commit.id, 0));
		svg.startElementString("g");
		List<GitShape> t12390_l = commit.bullet;
		int t12391_n = t12390_l.length;
		for (int t12392_i = 0; t12392_i < t12391_n; t12392_i++) {
			GitShape shape = t12390_l[t12392_i];
			{
				GitRenderer.writeShape(shape, svg);
			}
		}
		if ((commit.label != null) || (commit.tags.length > 0)) {
			GitRenderer.group(svg, "label");
			GitRenderer.writeLabels(commit, svg);
			svg.endElement();
		}
		svg.endElement();
		AnimationStylesheet.endGroup(svg, classed);
		svg.endLayer();
	}

	static void writeLabels(GitCommitPart commit, SvgWriter svg) {
		GitCommitLabel? label = null;
		if ((label = commit.label) != null) {
			GitRenderer.writeLabel(label!, svg);
		}
		List<GitTag> t12394_l = commit.tags;
		int t12395_n = t12394_l.length;
		for (int t12396_i = 0; t12396_i < t12395_n; t12396_i++) {
			GitTag tag = t12394_l[t12396_i];
			{
				GitRenderer.writeTag(tag, svg);
			}
		}
	}

	static void writeStates(SvgWriter svg, GitLayout layout, StateDrawing? states) {
		if ((states == null) || (!GitRenderer.anyCommit(layout, states!.drawsString))) {
			return;
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, "stm-states");
		List<GitCommitPart> t12397_l = layout.commits;
		int t12398_n = t12397_l.length;
		for (int t12399_i = 0; t12399_i < t12398_n; t12399_i++) {
			GitCommitPart commit = t12397_l[t12399_i];
			{
				ShapeBounds bullet = GitAnimation.bullet(commit);
				states!.writeOn(svg, commit.id, (bullet.minX + bullet.maxX) / 2.0, (bullet.minY + bullet.maxY) / 2.0, bullet.width, bullet.height);
			}
		}
		svg.endElement();
	}

	static void writeDefinitions(GitLayout layout, SvgWriter svg, String svgId) {
		(String, String)? t12400_p;
		if ((t12400_p = layout.gradient) != null) {
			svg.startElementString("defs");
			svg.startElementString("linearGradient");
			svg.writeAttributeStringString("id", "${svgId}-gradient");
			svg.writeAttributeStringString("gradientUnits", "objectBoundingBox");
			svg.writeAttributeStringString("x1", "0%");
			svg.writeAttributeStringString("y1", "0%");
			svg.writeAttributeStringString("x2", "100%");
			svg.writeAttributeStringString("y2", "0%");
			List<(String, String)?> t12401_l = <(String, String)?>[("0%", t12400_p!.$1), ("100%", t12400_p!.$2)];
			int t12402_n = t12401_l.length;
			for (int t12403_i = 0; t12403_i < t12402_n; t12403_i++) {
				(String, String) t12404_e = t12401_l[t12403_i]!;
				String offset = t12404_e.$1;
				String color = t12404_e.$2;
				{
					svg.startElementString("stop");
					svg.writeAttributeStringString("offset", offset!);
					if (SvgValues.isAllowedPaint(chars(color!), 0, color!.length)) {
						svg.writeAttributeStringString("stop-color", color!);
					}
					svg.writeAttributeStringDouble("stop-opacity", 1.0);
					svg.endElement();
				}
			}
			svg.endElement();
			svg.endElement();
		}
		String? shadow = null;
		if ((shadow = layout.dropShadow) != null) {
			svg.startElementString("defs");
			svg.startElementString("filter");
			svg.writeAttributeStringString("id", "${svgId}-drop-shadow");
			svg.writeAttributeStringString("height", "130%");
			svg.writeAttributeStringString("width", "130%");
			svg.startElementString("feDropShadow");
			svg.writeAttributeStringDouble("dx", 4.0);
			svg.writeAttributeStringDouble("dy", 4.0);
			svg.writeAttributeStringDouble("stdDeviation", 0.0);
			svg.writeAttributeStringString("flood-opacity", "0.06");
			if (SvgValues.isAllowedPaint(chars(shadow!), 0, shadow!.length)) {
				svg.writeAttributeStringString("flood-color", shadow!);
			}
			svg.endElement();
			svg.endElement();
			svg.endElement();
		}
	}

	static void writeBranch(GitBranchPart branch, SvgWriter svg, bool animated) {
		String color = JsNumber.toString_(branch.color);
		if (animated) {
			svg.beginEffect(false);
		}
		svg.startElementString("line");
		svg.writeAttributeStringDouble("x1", branch.x1);
		svg.writeAttributeStringDouble("y1", branch.y1);
		svg.writeAttributeStringDouble("x2", branch.x2);
		svg.writeAttributeStringDouble("y2", branch.y2);
		svg.writeAttributeStringString("class", "branch branch${color}");
		svg.endElement();
		if (animated) {
			svg.endEffect(false);
		}
		svg.startElementString("rect");
		if (branch.neo) {
			svg.writeAttributeStringString("data-look", "neo");
		}
		svg.writeAttributeStringString("class", "branchLabelBkg label${color}");
		svg.writeAttributeStringDouble("rx", branch.radius);
		svg.writeAttributeStringDouble("ry", branch.radius);
		svg.writeAttributeStringDouble("x", branch.background.x);
		svg.writeAttributeStringDouble("y", branch.background.y);
		svg.writeAttributeStringDouble("width", branch.background.width);
		svg.writeAttributeStringDouble("height", branch.background.height);
		(double, double)? t12406_p;
		if ((t12406_p = branch.backgroundMove) != null) {
			svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(t12406_p!.$1, t12406_p!.$2, ", "));
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "branchLabel");
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "label branch-label${color}");
		svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(branch.labelX, branch.labelY, ", "));
		svg.startElementString("text");
		List<String> t12407_l = branch.rows;
		int t12408_n = t12407_l.length;
		for (int t12409_i = 0; t12409_i < t12408_n; t12409_i++) {
			String row = t12407_l[t12409_i];
			{
				svg.startElementString("tspan");
				svg.writeAttributeStringString("dy", "1em");
				svg.writeAttributeStringDouble("x", 0.0);
				svg.writeAttributeStringString("class", "row");
				svg.writeText(chars(row), 0, row.length);
				svg.endElement();
			}
		}
		svg.endElement();
		svg.endElement();
		svg.endElement();
	}

	static void writeArrow(GitArrow arrow, SvgWriter svg, bool edge) {
		List<(double, double)> p = arrow.points;
		double r = arrow.radius;
		svg.startElementString("path");
		int t12410_s = p.length;
		if (t12410_s == 2) {
			SvgValueHandler t12411_h = SvgValueHandler.ofIntIntSvgWriter(7, 4, svg);
			t12411_h.appendLiteral("M ");
			t12411_h.appendFormattedDouble(p[0].$1);
			t12411_h.appendLiteral(" ");
			t12411_h.appendFormattedDouble(p[0].$2);
			t12411_h.appendLiteral(" L ");
			t12411_h.appendFormattedDouble(p[1].$1);
			t12411_h.appendLiteral(" ");
			t12411_h.appendFormattedDouble(p[1].$2);
			svg.writeAttributeStringSvgValueHandler("d", t12411_h);
		} else if (t12410_s == 4) {
			SvgValueHandler t12412_h = SvgValueHandler.ofIntIntSvgWriter(26, 11, svg);
			t12412_h.appendLiteral("M ");
			t12412_h.appendFormattedDouble(p[0].$1);
			t12412_h.appendLiteral(" ");
			t12412_h.appendFormattedDouble(p[0].$2);
			t12412_h.appendLiteral(" L ");
			t12412_h.appendFormattedDouble(p[1].$1);
			t12412_h.appendLiteral(" ");
			t12412_h.appendFormattedDouble(p[1].$2);
			t12412_h.appendLiteral(" A ");
			t12412_h.appendFormattedDouble(r);
			t12412_h.appendLiteral(" ");
			t12412_h.appendFormattedDouble(r);
			t12412_h.appendLiteral(", 0, 0, ");
			t12412_h.appendFormattedInt(arrow.sweep1);
			t12412_h.appendLiteral(", ");
			t12412_h.appendFormattedDouble(p[2].$1);
			t12412_h.appendLiteral(" ");
			t12412_h.appendFormattedDouble(p[2].$2);
			t12412_h.appendLiteral(" L ");
			t12412_h.appendFormattedDouble(p[3].$1);
			t12412_h.appendLiteral(" ");
			t12412_h.appendFormattedDouble(p[3].$2);
			svg.writeAttributeStringSvgValueHandler("d", t12412_h);
		} else {
			SvgValueHandler t12413_h = SvgValueHandler.ofIntIntSvgWriter(45, 18, svg);
			t12413_h.appendLiteral("M ");
			t12413_h.appendFormattedDouble(p[0].$1);
			t12413_h.appendLiteral(" ");
			t12413_h.appendFormattedDouble(p[0].$2);
			t12413_h.appendLiteral(" L ");
			t12413_h.appendFormattedDouble(p[1].$1);
			t12413_h.appendLiteral(" ");
			t12413_h.appendFormattedDouble(p[1].$2);
			t12413_h.appendLiteral(" A ");
			t12413_h.appendFormattedDouble(r);
			t12413_h.appendLiteral(" ");
			t12413_h.appendFormattedDouble(r);
			t12413_h.appendLiteral(", 0, 0, ");
			t12413_h.appendFormattedInt(arrow.sweep1);
			t12413_h.appendLiteral(", ");
			t12413_h.appendFormattedDouble(p[2].$1);
			t12413_h.appendLiteral(" ");
			t12413_h.appendFormattedDouble(p[2].$2);
			t12413_h.appendLiteral(" L ");
			t12413_h.appendFormattedDouble(p[3].$1);
			t12413_h.appendLiteral(" ");
			t12413_h.appendFormattedDouble(p[3].$2);
			t12413_h.appendLiteral(" A ");
			t12413_h.appendFormattedDouble(r);
			t12413_h.appendLiteral(" ");
			t12413_h.appendFormattedDouble(r);
			t12413_h.appendLiteral(", 0, 0, ");
			t12413_h.appendFormattedInt(arrow.sweep2);
			t12413_h.appendLiteral(", ");
			t12413_h.appendFormattedDouble(p[4].$1);
			t12413_h.appendLiteral(" ");
			t12413_h.appendFormattedDouble(p[4].$2);
			t12413_h.appendLiteral(" L ");
			t12413_h.appendFormattedDouble(p[5].$1);
			t12413_h.appendLiteral(" ");
			t12413_h.appendFormattedDouble(p[5].$2);
			svg.writeAttributeStringSvgValueHandler("d", t12413_h);
		}
		svg.writeAttributeStringString("class", "arrow arrow${arrow.color.toString()}");
		if (edge) {
			svg.writeAttributeStringString("data-edge", "true");
		}
		svg.endElement();
	}

	static void writeShape(GitShape shape, SvgWriter svg) {
		int t12414_s = shape.kind;
		if (t12414_s == 0) {
			svg.startElementString("circle");
			svg.writeAttributeStringDouble("cx", shape.x);
			svg.writeAttributeStringDouble("cy", shape.y);
			svg.writeAttributeStringDouble("r", shape.size);
			String? fill = null;
			if ((fill = shape.paint) != null) {
				svg.writeAttributeStringString("fill", fill!);
			}
		} else if (t12414_s == 1) {
			svg.startElementString("rect");
			svg.writeAttributeStringDouble("x", shape.x);
			svg.writeAttributeStringDouble("y", shape.y);
			svg.writeAttributeStringDouble("width", shape.size);
			svg.writeAttributeStringDouble("height", shape.size);
		} else if (t12414_s == 2) {
			svg.startElementString("line");
			svg.writeAttributeStringDouble("x1", shape.x);
			svg.writeAttributeStringDouble("y1", shape.y);
			svg.writeAttributeStringDouble("x2", shape.x2);
			svg.writeAttributeStringDouble("y2", shape.y2);
			String? stroke = null;
			if ((stroke = shape.paint) != null) {
				svg.writeAttributeStringString("stroke", stroke!);
			}
		} else {
			double x = shape.x;
			double y = shape.y;
			double c = shape.size;
			svg.startElementString("path");
			SvgValueHandler t12417_h = SvgValueHandler.ofIntIntSvgWriter(9, 8, svg);
			t12417_h.appendLiteral("M ");
			t12417_h.appendFormattedDouble(x - c);
			t12417_h.appendLiteral(",");
			t12417_h.appendFormattedDouble(y - c);
			t12417_h.appendLiteral("L");
			t12417_h.appendFormattedDouble(x + c);
			t12417_h.appendLiteral(",");
			t12417_h.appendFormattedDouble(y + c);
			t12417_h.appendLiteral("M");
			t12417_h.appendFormattedDouble(x - c);
			t12417_h.appendLiteral(",");
			t12417_h.appendFormattedDouble(y + c);
			t12417_h.appendLiteral("L");
			t12417_h.appendFormattedDouble(x + c);
			t12417_h.appendLiteral(",");
			t12417_h.appendFormattedDouble(y - c);
			svg.writeAttributeStringSvgValueHandler("d", t12417_h);
		}
		svg.writeAttributeStringString("class", shape.class_);
		svg.endElement();
	}

	static void writeLabel(GitCommitLabel label, SvgWriter svg) {
		svg.startElementString("g");
		GitRenderer.writeTransform(label.wrapper, svg);
		svg.startElementString("rect");
		svg.writeAttributeStringString("class", "commit-label-bkg");
		svg.writeAttributeStringDouble("x", label.background.x);
		svg.writeAttributeStringDouble("y", label.background.y);
		svg.writeAttributeStringDouble("width", label.background.width);
		svg.writeAttributeStringDouble("height", label.background.height);
		GitRenderer.writeTransform(label.children, svg);
		svg.endElement();
		svg.startElementString("text");
		svg.writeAttributeStringDouble("x", label.textX);
		svg.writeAttributeStringDouble("y", label.textY);
		svg.writeAttributeStringString("class", "commit-label");
		GitRenderer.writeTransform(label.children, svg);
		svg.writeText(chars(label.text), 0, label.text.length);
		svg.endElement();
		svg.endElement();
	}

	static void writeTag(GitTag tag, SvgWriter svg) {
		svg.startElementString("polygon");
		svg.writeAttributeStringString("class", "tag-label-bkg");
		svg.writeAttributeStringT<SvgPoints>("points", SvgPoints.ofIReadOnlyList(tag.points));
		GitRenderer.writeTransform(tag.shape, svg);
		svg.endElement();
		svg.startElementString("circle");
		svg.writeAttributeStringDouble("cy", tag.holeY);
		svg.writeAttributeStringDouble("cx", tag.holeX);
		svg.writeAttributeStringDouble("r", 1.5);
		svg.writeAttributeStringString("class", "tag-hole");
		GitRenderer.writeTransform(tag.shape, svg);
		svg.endElement();
		svg.startElementString("text");
		svg.writeAttributeStringDouble("y", tag.textY);
		svg.writeAttributeStringString("class", "tag-label");
		svg.writeAttributeStringDouble("x", tag.textX);
		GitRenderer.writeTransform(tag.textTransform, svg);
		svg.writeText(chars(tag.text), 0, tag.text.length);
		svg.endElement();
	}

	static void writeTransform(GitTransform transform, SvgWriter svg) {
		int t12418_s = transform.turn;
		if (t12418_s == 1) {
			SvgValueHandler t12419_h = SvgValueHandler.ofIntIntSvgWriter(12, 3, svg);
			t12419_h.appendLiteral("rotate(");
			t12419_h.appendFormattedDouble(transform.angle);
			t12419_h.appendLiteral(", ");
			t12419_h.appendFormattedDouble(transform.cx);
			t12419_h.appendLiteral(", ");
			t12419_h.appendFormattedDouble(transform.cy);
			t12419_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("transform", t12419_h);
		} else if (t12418_s == 2) {
			SvgValueHandler t12420_h = SvgValueHandler.ofIntIntSvgWriter(26, 5, svg);
			t12420_h.appendLiteral("translate(");
			t12420_h.appendFormattedDouble(transform.tx);
			t12420_h.appendLiteral(", ");
			t12420_h.appendFormattedDouble(transform.ty);
			t12420_h.appendLiteral(") rotate(");
			t12420_h.appendFormattedDouble(transform.angle);
			t12420_h.appendLiteral(", ");
			t12420_h.appendFormattedDouble(transform.cx);
			t12420_h.appendLiteral(", ");
			t12420_h.appendFormattedDouble(transform.cy);
			t12420_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("transform", t12420_h);
		}
	}
}
