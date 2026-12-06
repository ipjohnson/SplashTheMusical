// Upstream: packages/mermaid/src/diagrams/git/gitGraphRenderer.ts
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
	public static void Render(GitLayout layout, SvgWriter svg, string svgId)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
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
				WriteBranch(branch, svg);
			}

			svg.EndElement();
		}

		Group(svg, "commit-arrows");
		foreach (var arrow in layout.Arrows)
		{
			WriteArrow(arrow, svg);
		}

		svg.EndElement();
		Group(svg, "commit-bullets");
		foreach (var commit in layout.Commits)
		{
			foreach (var shape in commit.Bullet)
			{
				WriteShape(shape, svg);
			}
		}

		svg.EndElement();
		Group(svg, "commit-labels");
		foreach (var commit in layout.Commits)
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

		svg.EndElement();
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

	private static void Group(SvgWriter svg, string cls)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", cls);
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

	private static void WriteBranch(GitBranchPart branch, SvgWriter svg)
	{
		var color = branch.Color.ToString(System.Globalization.CultureInfo.InvariantCulture);
		svg.StartElement("line");
		svg.WriteAttribute("x1", branch.X1);
		svg.WriteAttribute("y1", branch.Y1);
		svg.WriteAttribute("x2", branch.X2);
		svg.WriteAttribute("y2", branch.Y2);
		svg.WriteAttribute("class", "branch branch" + color);
		svg.EndElement();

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

	private static void WriteArrow(GitArrow arrow, SvgWriter svg)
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
