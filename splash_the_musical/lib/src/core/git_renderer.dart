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
			List<GitBranchPart> t12255_l = layout.branches;
			int t12256_n = t12255_l.length;
			for (int t12257_i = 0; t12257_i < t12256_n; t12257_i++) {
				GitBranchPart branch = t12255_l[t12257_i];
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
		List<GitArrow> t12258_l = layout.arrows;
		int t12259_n = t12258_l.length;
		for (int t12260_i = 0; t12260_i < t12259_n; t12260_i++) {
			GitArrow arrow = t12258_l[t12260_i];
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
			List<GitCommitPart> t12261_l = layout.commits;
			int t12262_n = t12261_l.length;
			for (int t12263_i = 0; t12263_i < t12262_n; t12263_i++) {
				GitCommitPart commit = t12261_l[t12263_i];
				{
					ShapeBounds bullet = GitAnimation.bullet(commit);
					states!.writeBehind(svg, commit.id, (bullet.minX + bullet.maxX) / 2.0, (bullet.minY + bullet.maxY) / 2.0, bullet.width, bullet.height);
				}
			}
			svg.endElement();
		}
		GitRenderer.group(svg, "commit-bullets");
		List<GitCommitPart> t12264_l = layout.commits;
		int t12265_n = t12264_l.length;
		for (int t12266_i = 0; t12266_i < t12265_n; t12266_i++) {
			GitCommitPart commit = t12264_l[t12266_i];
			{
				if (animated) {
					GitRenderer.writeCommit(commit, svg, animation);
					continue;
				}
				List<GitShape> t12267_l = commit.bullet;
				int t12268_n = t12267_l.length;
				for (int t12269_i = 0; t12269_i < t12268_n; t12269_i++) {
					GitShape shape = t12267_l[t12269_i];
					{
						GitRenderer.writeShape(shape, svg);
					}
				}
			}
		}
		svg.endElement();
		GitRenderer.group(svg, "commit-labels");
		if (!animated) {
			List<GitCommitPart> t12270_l = layout.commits;
			int t12271_n = t12270_l.length;
			for (int t12272_i = 0; t12272_i < t12271_n; t12272_i++) {
				GitCommitPart commit = t12270_l[t12272_i];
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
			List<GitArrow> t12273_l = layout.arrows;
			int t12274_n = t12273_l.length;
			for (int t12275_i = 0; t12275_i < t12274_n; t12275_i++) {
				GitArrow arrow = t12273_l[t12275_i];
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
		List<GitCommitPart> t12277_l = layout.commits;
		int t12278_n = t12277_l.length;
		for (int t12279_i = 0; t12279_i < t12278_n; t12279_i++) {
			GitCommitPart commit = t12277_l[t12279_i];
			{
				if (test(commit.id)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool anyArrow(GitLayout layout, bool Function(String) test) {
		List<GitArrow> t12280_l = layout.arrows;
		int t12281_n = t12280_l.length;
		for (int t12282_i = 0; t12282_i < t12281_n; t12282_i++) {
			GitArrow arrow = t12280_l[t12282_i];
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
		List<GitShape> t12283_l = commit.bullet;
		int t12284_n = t12283_l.length;
		for (int t12285_i = 0; t12285_i < t12284_n; t12285_i++) {
			GitShape shape = t12283_l[t12285_i];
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
		List<GitTag> t12287_l = commit.tags;
		int t12288_n = t12287_l.length;
		for (int t12289_i = 0; t12289_i < t12288_n; t12289_i++) {
			GitTag tag = t12287_l[t12289_i];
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
		List<GitCommitPart> t12290_l = layout.commits;
		int t12291_n = t12290_l.length;
		for (int t12292_i = 0; t12292_i < t12291_n; t12292_i++) {
			GitCommitPart commit = t12290_l[t12292_i];
			{
				ShapeBounds bullet = GitAnimation.bullet(commit);
				states!.writeOn(svg, commit.id, (bullet.minX + bullet.maxX) / 2.0, (bullet.minY + bullet.maxY) / 2.0, bullet.width, bullet.height);
			}
		}
		svg.endElement();
	}

	static void writeDefinitions(GitLayout layout, SvgWriter svg, String svgId) {
		(String, String)? t12293_p;
		if ((t12293_p = layout.gradient) != null) {
			svg.startElementString("defs");
			svg.startElementString("linearGradient");
			svg.writeAttributeStringString("id", "${svgId}-gradient");
			svg.writeAttributeStringString("gradientUnits", "objectBoundingBox");
			svg.writeAttributeStringString("x1", "0%");
			svg.writeAttributeStringString("y1", "0%");
			svg.writeAttributeStringString("x2", "100%");
			svg.writeAttributeStringString("y2", "0%");
			List<(String, String)?> t12294_l = <(String, String)?>[("0%", t12293_p!.$1), ("100%", t12293_p!.$2)];
			int t12295_n = t12294_l.length;
			for (int t12296_i = 0; t12296_i < t12295_n; t12296_i++) {
				(String, String) t12297_e = t12294_l[t12296_i]!;
				String offset = t12297_e.$1;
				String color = t12297_e.$2;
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
		(double, double)? t12299_p;
		if ((t12299_p = branch.backgroundMove) != null) {
			svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(t12299_p!.$1, t12299_p!.$2, ", "));
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "branchLabel");
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "label branch-label${color}");
		svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(branch.labelX, branch.labelY, ", "));
		svg.startElementString("text");
		List<String> t12300_l = branch.rows;
		int t12301_n = t12300_l.length;
		for (int t12302_i = 0; t12302_i < t12301_n; t12302_i++) {
			String row = t12300_l[t12302_i];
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
		int t12303_s = p.length;
		if (t12303_s == 2) {
			SvgValueHandler t12304_h = SvgValueHandler.ofIntIntSvgWriter(7, 4, svg);
			t12304_h.appendLiteral("M ");
			t12304_h.appendFormattedDouble(p[0].$1);
			t12304_h.appendLiteral(" ");
			t12304_h.appendFormattedDouble(p[0].$2);
			t12304_h.appendLiteral(" L ");
			t12304_h.appendFormattedDouble(p[1].$1);
			t12304_h.appendLiteral(" ");
			t12304_h.appendFormattedDouble(p[1].$2);
			svg.writeAttributeStringSvgValueHandler("d", t12304_h);
		} else if (t12303_s == 4) {
			SvgValueHandler t12305_h = SvgValueHandler.ofIntIntSvgWriter(26, 11, svg);
			t12305_h.appendLiteral("M ");
			t12305_h.appendFormattedDouble(p[0].$1);
			t12305_h.appendLiteral(" ");
			t12305_h.appendFormattedDouble(p[0].$2);
			t12305_h.appendLiteral(" L ");
			t12305_h.appendFormattedDouble(p[1].$1);
			t12305_h.appendLiteral(" ");
			t12305_h.appendFormattedDouble(p[1].$2);
			t12305_h.appendLiteral(" A ");
			t12305_h.appendFormattedDouble(r);
			t12305_h.appendLiteral(" ");
			t12305_h.appendFormattedDouble(r);
			t12305_h.appendLiteral(", 0, 0, ");
			t12305_h.appendFormattedInt(arrow.sweep1);
			t12305_h.appendLiteral(", ");
			t12305_h.appendFormattedDouble(p[2].$1);
			t12305_h.appendLiteral(" ");
			t12305_h.appendFormattedDouble(p[2].$2);
			t12305_h.appendLiteral(" L ");
			t12305_h.appendFormattedDouble(p[3].$1);
			t12305_h.appendLiteral(" ");
			t12305_h.appendFormattedDouble(p[3].$2);
			svg.writeAttributeStringSvgValueHandler("d", t12305_h);
		} else {
			SvgValueHandler t12306_h = SvgValueHandler.ofIntIntSvgWriter(45, 18, svg);
			t12306_h.appendLiteral("M ");
			t12306_h.appendFormattedDouble(p[0].$1);
			t12306_h.appendLiteral(" ");
			t12306_h.appendFormattedDouble(p[0].$2);
			t12306_h.appendLiteral(" L ");
			t12306_h.appendFormattedDouble(p[1].$1);
			t12306_h.appendLiteral(" ");
			t12306_h.appendFormattedDouble(p[1].$2);
			t12306_h.appendLiteral(" A ");
			t12306_h.appendFormattedDouble(r);
			t12306_h.appendLiteral(" ");
			t12306_h.appendFormattedDouble(r);
			t12306_h.appendLiteral(", 0, 0, ");
			t12306_h.appendFormattedInt(arrow.sweep1);
			t12306_h.appendLiteral(", ");
			t12306_h.appendFormattedDouble(p[2].$1);
			t12306_h.appendLiteral(" ");
			t12306_h.appendFormattedDouble(p[2].$2);
			t12306_h.appendLiteral(" L ");
			t12306_h.appendFormattedDouble(p[3].$1);
			t12306_h.appendLiteral(" ");
			t12306_h.appendFormattedDouble(p[3].$2);
			t12306_h.appendLiteral(" A ");
			t12306_h.appendFormattedDouble(r);
			t12306_h.appendLiteral(" ");
			t12306_h.appendFormattedDouble(r);
			t12306_h.appendLiteral(", 0, 0, ");
			t12306_h.appendFormattedInt(arrow.sweep2);
			t12306_h.appendLiteral(", ");
			t12306_h.appendFormattedDouble(p[4].$1);
			t12306_h.appendLiteral(" ");
			t12306_h.appendFormattedDouble(p[4].$2);
			t12306_h.appendLiteral(" L ");
			t12306_h.appendFormattedDouble(p[5].$1);
			t12306_h.appendLiteral(" ");
			t12306_h.appendFormattedDouble(p[5].$2);
			svg.writeAttributeStringSvgValueHandler("d", t12306_h);
		}
		svg.writeAttributeStringString("class", "arrow arrow${arrow.color.toString()}");
		if (edge) {
			svg.writeAttributeStringString("data-edge", "true");
		}
		svg.endElement();
	}

	static void writeShape(GitShape shape, SvgWriter svg) {
		int t12307_s = shape.kind;
		if (t12307_s == 0) {
			svg.startElementString("circle");
			svg.writeAttributeStringDouble("cx", shape.x);
			svg.writeAttributeStringDouble("cy", shape.y);
			svg.writeAttributeStringDouble("r", shape.size);
			String? fill = null;
			if ((fill = shape.paint) != null) {
				svg.writeAttributeStringString("fill", fill!);
			}
		} else if (t12307_s == 1) {
			svg.startElementString("rect");
			svg.writeAttributeStringDouble("x", shape.x);
			svg.writeAttributeStringDouble("y", shape.y);
			svg.writeAttributeStringDouble("width", shape.size);
			svg.writeAttributeStringDouble("height", shape.size);
		} else if (t12307_s == 2) {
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
			SvgValueHandler t12310_h = SvgValueHandler.ofIntIntSvgWriter(9, 8, svg);
			t12310_h.appendLiteral("M ");
			t12310_h.appendFormattedDouble(x - c);
			t12310_h.appendLiteral(",");
			t12310_h.appendFormattedDouble(y - c);
			t12310_h.appendLiteral("L");
			t12310_h.appendFormattedDouble(x + c);
			t12310_h.appendLiteral(",");
			t12310_h.appendFormattedDouble(y + c);
			t12310_h.appendLiteral("M");
			t12310_h.appendFormattedDouble(x - c);
			t12310_h.appendLiteral(",");
			t12310_h.appendFormattedDouble(y + c);
			t12310_h.appendLiteral("L");
			t12310_h.appendFormattedDouble(x + c);
			t12310_h.appendLiteral(",");
			t12310_h.appendFormattedDouble(y - c);
			svg.writeAttributeStringSvgValueHandler("d", t12310_h);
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
		int t12311_s = transform.turn;
		if (t12311_s == 1) {
			SvgValueHandler t12312_h = SvgValueHandler.ofIntIntSvgWriter(12, 3, svg);
			t12312_h.appendLiteral("rotate(");
			t12312_h.appendFormattedDouble(transform.angle);
			t12312_h.appendLiteral(", ");
			t12312_h.appendFormattedDouble(transform.cx);
			t12312_h.appendLiteral(", ");
			t12312_h.appendFormattedDouble(transform.cy);
			t12312_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("transform", t12312_h);
		} else if (t12311_s == 2) {
			SvgValueHandler t12313_h = SvgValueHandler.ofIntIntSvgWriter(26, 5, svg);
			t12313_h.appendLiteral("translate(");
			t12313_h.appendFormattedDouble(transform.tx);
			t12313_h.appendLiteral(", ");
			t12313_h.appendFormattedDouble(transform.ty);
			t12313_h.appendLiteral(") rotate(");
			t12313_h.appendFormattedDouble(transform.angle);
			t12313_h.appendLiteral(", ");
			t12313_h.appendFormattedDouble(transform.cx);
			t12313_h.appendLiteral(", ");
			t12313_h.appendFormattedDouble(transform.cy);
			t12313_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("transform", t12313_h);
		}
	}
}
