// Upstream: packages/mermaid/src/diagrams/git/gitGraphRenderer.ts
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// Writes a <see cref="GitLayout"/> as <c>draw</c> builds its DOM: the gradient and the drop shadow, the empty
/// <c>g.commit-bullets</c> and <c>g.commit-labels</c> of the first <c>drawCommits</c>, the branches, the arrows in
/// <c>g.commit-arrows</c>, the bullets and labels of the second <c>drawCommits</c>, and the title.
/// </summary>
/// <remarks>
/// A branch label's <c>tspan</c>s carry no <c>xml:space</c>, which <see cref="SvgWriter"/> does not write, so a run of
/// spaces in a branch name is drawn as one. The background of a branch label in the <c>neo</c> look takes its filter
/// from a rule of <see cref="GitStyles"/> where mermaid.js writes a <c>style</c> attribute.
/// </remarks>
internal static class GitRenderer
{
	/// <param name="animation">
	/// The animation of the stylesheet output, whose classes go on a group around each branch, arrow and commit, or
	/// <c>null</c>. Each is in the layer of its <see cref="GitAnimation"/> id.
	/// </param>
	/// <param name="states">The state actions' drawings: each arrow's line after it, and the commits' rings after the commits, or <c>null</c>.</param>
	/// <param name="messages">The travels' drawings, which follow each arrow, and their tokens, after the commits, or <c>null</c>.</param>
	/// <param name="arrowWidth">The stroke width of an arrow, which a role's line over it takes.</param>
	/// <remarks>
	/// An animated diagram draws each commit's bullet, label and tags together in a group of <c>g.commit-bullets</c>, the
	/// label and tags in a <c>g.label</c> that a paint does not reach, so a commit fades and scales as one, and leaves
	/// the second <c>g.commit-labels</c> empty. A still diagram draws every bullet and then every label, as mermaid.js
	/// does.
	/// </remarks>
	public static void Render(
		GitLayout layout,
		SvgWriter svg,
		string svgId,
		AnimationStylesheet? animation = null,
		StateDrawing? states = null,
		MessageDrawing? messages = null,
		double arrowWidth = 0)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		var animated = animation is not null || states is not null || messages is not null || svg.RecordsLayers;
		WriteDefinitions(layout, svg, svgId);
		Group(svg, "commit-bullets");
		svg.EndElement();
		Group(svg, "commit-labels");
		svg.EndElement();
		if (layout.Branches.Count > 0)
		{
			svg.StartElement("g");
			foreach (var branch in layout.Branches)
			{
				var id = GitAnimation.BranchId(branch.Name);
				svg.BeginLayer(id);
				var classed = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(id));
				if (classed)
				{
					// A group's paint rules reach the rect of a g inside its animated group.
					svg.StartElement("g");
				}

				WriteBranch(branch, svg, animated);
				if (classed)
				{
					svg.EndElement();
				}

				AnimationStylesheet.EndGroup(svg, classed);
				svg.EndLayer();
			}

			svg.EndElement();
		}

		Group(svg, "commit-arrows");
		foreach (var arrow in layout.Arrows)
		{
			var id = GitAnimation.ArrowId(arrow.From, arrow.To);
			svg.BeginLayer(id);
			var classed = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(id));
			WriteArrow(arrow, svg, classed);
			if (classed)
			{
				animation!.WriteTravels(svg, id);
			}

			AnimationStylesheet.EndGroup(svg, classed);
			svg.EndLayer();
			states?.WriteLink(svg, id, GitAnimation.PathData(arrow), arrowWidth, null);
			messages?.WriteLink(svg, id);
		}

		svg.EndElement();
		if (states is not null && AnyCommit(layout, states.DrawsBehind))
		{
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, "stm-replicas");
			foreach (var commit in layout.Commits)
			{
				var bullet = GitAnimation.Bullet(commit);
				states.WriteBehind(svg, commit.Id, (bullet.MinX + bullet.MaxX) / 2, (bullet.MinY + bullet.MaxY) / 2, bullet.Width, bullet.Height);
			}

			svg.EndElement();
		}

		Group(svg, "commit-bullets");
		foreach (var commit in layout.Commits)
		{
			if (animated)
			{
				WriteCommit(commit, svg, animation);
				continue;
			}

			foreach (var shape in commit.Bullet)
			{
				WriteShape(shape, svg);
			}
		}

		svg.EndElement();
		Group(svg, "commit-labels");
		if (!animated)
		{
			foreach (var commit in layout.Commits)
			{
				WriteLabels(commit, svg);
			}
		}

		svg.EndElement();
		WriteStates(svg, layout, states);
		if (messages is not null && AnyArrow(layout, messages.DrawsTokens))
		{
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, "stm-tokens");
			foreach (var arrow in layout.Arrows)
			{
				messages.WriteTokens(svg, GitAnimation.ArrowId(arrow.From, arrow.To));
			}

			svg.EndElement();
		}
		if (layout.Title is { } title)
		{
			svg.StartElement("text");
			svg.WriteAttribute("text-anchor", "middle");
			svg.WriteAttribute("x", title.X);
			svg.WriteAttribute("y", title.Y);
			svg.WriteAttribute("class", "gitTitleText");
			svg.WriteText(title.Text);
			svg.EndElement();
		}
	}

	private static bool AnyCommit(GitLayout layout, Func<string, bool> test)
	{
		foreach (var commit in layout.Commits)
		{
			if (test(commit.Id))
			{
				return true;
			}
		}

		return false;
	}

	private static bool AnyArrow(GitLayout layout, Func<string, bool> test)
	{
		foreach (var arrow in layout.Arrows)
		{
			if (test(GitAnimation.ArrowId(arrow.From, arrow.To)))
			{
				return true;
			}
		}

		return false;
	}

	private static void Group(SvgWriter svg, string cls)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", cls);
	}

	/// <summary>A commit of an animated diagram in its layer: its bullet, then its label and tags in a <c>g.label</c>.</summary>
	private static void WriteCommit(GitCommitPart commit, SvgWriter svg, AnimationStylesheet? animation)
	{
		svg.BeginLayer(commit.Id);
		var classed = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(commit.Id));
		svg.StartElement("g");
		foreach (var shape in commit.Bullet)
		{
			WriteShape(shape, svg);
		}

		if (commit.Label is not null || commit.Tags.Count > 0)
		{
			Group(svg, "label");
			WriteLabels(commit, svg);
			svg.EndElement();
		}

		svg.EndElement();
		AnimationStylesheet.EndGroup(svg, classed);
		svg.EndLayer();
	}

	private static void WriteLabels(GitCommitPart commit, SvgWriter svg)
	{
		if (commit.Label is { } label)
		{
			WriteLabel(label, svg);
		}

		foreach (var tag in commit.Tags)
		{
			WriteTag(tag, svg);
		}
	}

	// The state actions' drawings on the commits, after every commit, so no label is drawn over them.
	private static void WriteStates(SvgWriter svg, GitLayout layout, StateDrawing? states)
	{
		if (states is null || !AnyCommit(layout, states.Draws))
		{
			return;
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-states");
		foreach (var commit in layout.Commits)
		{
			var bullet = GitAnimation.Bullet(commit);
			states.WriteOn(svg, commit.Id, (bullet.MinX + bullet.MaxX) / 2, (bullet.MinY + bullet.MaxY) / 2, bullet.Width, bullet.Height);
		}

		svg.EndElement();
	}

	private static void WriteDefinitions(GitLayout layout, SvgWriter svg, string svgId)
	{
		if (layout.Gradient is { } gradient)
		{
			svg.StartElement("defs");
			svg.StartElement("linearGradient");
			svg.WriteAttribute("id", svgId + "-gradient");
			svg.WriteAttribute("gradientUnits", "objectBoundingBox");
			svg.WriteAttribute("x1", "0%");
			svg.WriteAttribute("y1", "0%");
			svg.WriteAttribute("x2", "100%");
			svg.WriteAttribute("y2", "0%");
			foreach (var (offset, color) in new[] { ("0%", gradient.Start), ("100%", gradient.Stop) })
			{
				svg.StartElement("stop");
				svg.WriteAttribute("offset", offset);
				if (SvgValues.IsAllowedPaint(color))
				{
					svg.WriteAttribute("stop-color", color);
				}

				svg.WriteAttribute("stop-opacity", 1);
				svg.EndElement();
			}

			svg.EndElement();
			svg.EndElement();
		}

		if (layout.DropShadow is { } shadow)
		{
			svg.StartElement("defs");
			svg.StartElement("filter");
			svg.WriteAttribute("id", svgId + "-drop-shadow");
			svg.WriteAttribute("height", "130%");
			svg.WriteAttribute("width", "130%");
			svg.StartElement("feDropShadow");
			svg.WriteAttribute("dx", 4);
			svg.WriteAttribute("dy", 4);
			svg.WriteAttribute("stdDeviation", 0);
			svg.WriteAttribute("flood-opacity", "0.06");
			if (SvgValues.IsAllowedPaint(shadow))
			{
				svg.WriteAttribute("flood-color", shadow);
			}

			svg.EndElement();
			svg.EndElement();
			svg.EndElement();
		}
	}

	/// <param name="animated">
	/// Whether the diagram is animated, so the line is an effect of the branch's layer, and a painter of the attribute
	/// output redraws the label's background, as the stylesheet output's paint rules do.
	/// </param>
	private static void WriteBranch(GitBranchPart branch, SvgWriter svg, bool animated)
	{
		var color = JsNumber.ToString(branch.Color);
		if (animated)
		{
			svg.BeginEffect(apart: false);
		}

		svg.StartElement("line");
		svg.WriteAttribute("x1", branch.X1);
		svg.WriteAttribute("y1", branch.Y1);
		svg.WriteAttribute("x2", branch.X2);
		svg.WriteAttribute("y2", branch.Y2);
		svg.WriteAttribute("class", "branch branch" + color);
		svg.EndElement();
		if (animated)
		{
			svg.EndEffect(apart: false);
		}

		svg.StartElement("rect");
		if (branch.Neo)
		{
			svg.WriteAttribute("data-look", "neo");
		}

		svg.WriteAttribute("class", "branchLabelBkg label" + color);
		svg.WriteAttribute("rx", branch.Radius);
		svg.WriteAttribute("ry", branch.Radius);
		svg.WriteAttribute("x", branch.Background.X);
		svg.WriteAttribute("y", branch.Background.Y);
		svg.WriteAttribute("width", branch.Background.Width);
		svg.WriteAttribute("height", branch.Background.Height);
		if (branch.BackgroundMove is { } move)
		{
			svg.WriteAttribute("transform", new SvgTranslate(move.X, move.Y));
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "branchLabel");
		svg.StartElement("g");
		svg.WriteAttribute("class", "label branch-label" + color);
		svg.WriteAttribute("transform", new SvgTranslate(branch.LabelX, branch.LabelY));
		svg.StartElement("text");
		foreach (var row in branch.Rows)
		{
			svg.StartElement("tspan");
			svg.WriteAttribute("dy", "1em");
			svg.WriteAttribute("x", 0);
			svg.WriteAttribute("class", "row");
			svg.WriteText(row);
			svg.EndElement();
		}

		svg.EndElement();
		svg.EndElement();
		svg.EndElement();
	}

	/// <param name="edge">Whether the arrow is in a group of the stylesheet output's animation, whose paint rules reach the path by its <c>data-edge</c>.</param>
	private static void WriteArrow(GitArrow arrow, SvgWriter svg, bool edge)
	{
		var p = arrow.Points;
		var r = arrow.Radius;
		svg.StartElement("path");
		switch (p.Count)
		{
			case 2:
				svg.WriteAttribute("d", $"M {p[0].X} {p[0].Y} L {p[1].X} {p[1].Y}");
				break;
			case 4:
				svg.WriteAttribute("d", $"M {p[0].X} {p[0].Y} L {p[1].X} {p[1].Y} A {r} {r}, 0, 0, {arrow.Sweep1}, {p[2].X} {p[2].Y} L {p[3].X} {p[3].Y}");
				break;
			default:
				svg.WriteAttribute("d", $"M {p[0].X} {p[0].Y} L {p[1].X} {p[1].Y} A {r} {r}, 0, 0, {arrow.Sweep1}, {p[2].X} {p[2].Y} L {p[3].X} {p[3].Y} A {r} {r}, 0, 0, {arrow.Sweep2}, {p[4].X} {p[4].Y} L {p[5].X} {p[5].Y}");
				break;
		}

		svg.WriteAttribute("class", "arrow arrow" + arrow.Color.ToString(System.Globalization.CultureInfo.InvariantCulture));
		if (edge)
		{
			svg.WriteAttribute("data-edge", "true");
		}

		svg.EndElement();
	}

	private static void WriteShape(GitShape shape, SvgWriter svg)
	{
		switch (shape.Kind)
		{
			case GitShapeKind.Circle:
				svg.StartElement("circle");
				svg.WriteAttribute("cx", shape.X);
				svg.WriteAttribute("cy", shape.Y);
				svg.WriteAttribute("r", shape.Size);
				if (shape.Paint is { } fill)
				{
					svg.WriteAttribute("fill", fill);
				}

				break;
			case GitShapeKind.Rect:
				svg.StartElement("rect");
				svg.WriteAttribute("x", shape.X);
				svg.WriteAttribute("y", shape.Y);
				svg.WriteAttribute("width", shape.Size);
				svg.WriteAttribute("height", shape.Size);
				break;
			case GitShapeKind.Line:
				svg.StartElement("line");
				svg.WriteAttribute("x1", shape.X);
				svg.WriteAttribute("y1", shape.Y);
				svg.WriteAttribute("x2", shape.X2);
				svg.WriteAttribute("y2", shape.Y2);
				if (shape.Paint is { } stroke)
				{
					svg.WriteAttribute("stroke", stroke);
				}

				break;
			default:
				var (x, y, c) = (shape.X, shape.Y, shape.Size);
				svg.StartElement("path");
				svg.WriteAttribute("d", $"M {x - c},{y - c}L{x + c},{y + c}M{x - c},{y + c}L{x + c},{y - c}");
				break;
		}

		svg.WriteAttribute("class", shape.Class);
		svg.EndElement();
	}

	private static void WriteLabel(GitCommitLabel label, SvgWriter svg)
	{
		svg.StartElement("g");
		WriteTransform(label.Wrapper, svg);
		svg.StartElement("rect");
		svg.WriteAttribute("class", "commit-label-bkg");
		svg.WriteAttribute("x", label.Background.X);
		svg.WriteAttribute("y", label.Background.Y);
		svg.WriteAttribute("width", label.Background.Width);
		svg.WriteAttribute("height", label.Background.Height);
		WriteTransform(label.Children, svg);
		svg.EndElement();
		svg.StartElement("text");
		svg.WriteAttribute("x", label.TextX);
		svg.WriteAttribute("y", label.TextY);
		svg.WriteAttribute("class", "commit-label");
		WriteTransform(label.Children, svg);
		svg.WriteText(label.Text);
		svg.EndElement();
		svg.EndElement();
	}

	private static void WriteTag(GitTag tag, SvgWriter svg)
	{
		svg.StartElement("polygon");
		svg.WriteAttribute("class", "tag-label-bkg");
		svg.WriteAttribute("points", new SvgPoints(tag.Points));
		WriteTransform(tag.Shape, svg);
		svg.EndElement();
		svg.StartElement("circle");
		svg.WriteAttribute("cy", tag.HoleY);
		svg.WriteAttribute("cx", tag.HoleX);
		svg.WriteAttribute("r", 1.5);
		svg.WriteAttribute("class", "tag-hole");
		WriteTransform(tag.Shape, svg);
		svg.EndElement();
		svg.StartElement("text");
		svg.WriteAttribute("y", tag.TextY);
		svg.WriteAttribute("class", "tag-label");
		svg.WriteAttribute("x", tag.TextX);
		WriteTransform(tag.TextTransform, svg);
		svg.WriteText(tag.Text);
		svg.EndElement();
	}

	private static void WriteTransform(GitTransform transform, SvgWriter svg)
	{
		switch (transform.Turn)
		{
			case GitTurn.Rotate:
				svg.WriteAttribute("transform", $"rotate({transform.Angle}, {transform.Cx}, {transform.Cy})");
				break;
			case GitTurn.TranslateRotate:
				svg.WriteAttribute("transform", $"translate({transform.Tx}, {transform.Ty}) rotate({transform.Angle}, {transform.Cx}, {transform.Cy})");
				break;
		}
	}
}
