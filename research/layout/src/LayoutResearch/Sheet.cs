using System.Globalization;
using System.Net;
using System.Text;

namespace LayoutResearch;

/// <summary>
/// Writes drawings as SVG, and a page that shows one diagram under several variants for a person to judge. The page is
/// how the weights of the scores get set: the scorer cannot say which of two passing drawings looks better. Text width
/// is estimated, so a label can wrap in the wrong place. That is this file's fault and not the layout's.
/// </summary>
static class Sheet
{
	private static int _marker;

	private static string F(double v) => Math.Round(v, 2).ToString(CultureInfo.InvariantCulture);

	public static string Svg(Diagram d, Drawing g, double scale)
	{
		var id = ++_marker;
		var sb = new StringBuilder();
		var w = g.Width + 24;
		var h = g.Height + 24;
		sb.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"-12 -12 {F(w)} {F(h)}\" width=\"{F(w * scale)}\" height=\"{F(h * scale)}\" font-family=\"'trebuchet ms', verdana, arial, sans-serif\">");
		sb.Append($"<defs><marker id=\"m{id}\" viewBox=\"0 0 10 10\" refX=\"9.5\" refY=\"5\" markerWidth=\"8\" markerHeight=\"8\" orient=\"auto-start-reverse\"><path d=\"M0,1 L10,5 L0,9 z\" fill=\"#3b4a6b\"/></marker></defs>");

		foreach (var frame in g.Frames)
		{
			sb.Append($"<rect x=\"{F(frame.X)}\" y=\"{F(frame.Y)}\" width=\"{F(frame.Width)}\" height=\"{F(frame.Height)}\" rx=\"6\" fill=\"#fbf7ea\" stroke=\"#b9a45c\" stroke-width=\"1.2\"/>");
			sb.Append($"<text x=\"{F(frame.X + 10)}\" y=\"{F(frame.Y + 16)}\" font-size=\"13\" fill=\"#6b5a1e\" dominant-baseline=\"central\">{WebUtility.HtmlEncode(frame.Label)}</text>");
		}

		foreach (var route in g.Routes)
		{
			var e = d.Edges[route.Edge];
			if (e.Line == "invisible")
			{
				continue;
			}

			var dash = e.Line == "dotted" ? " stroke-dasharray=\"3 4\"" : "";
			var width = e.Line == "thick" ? "3.2" : "1.6";
			var end = e.ToEnd == "arrow" ? $" marker-end=\"url(#m{id})\"" : "";
			var start = e.FromEnd == "arrow" ? $" marker-start=\"url(#m{id})\"" : "";
			sb.Append($"<path d=\"{Path(route.Points)}\" fill=\"none\" stroke=\"#3b4a6b\" stroke-width=\"{width}\"{dash}{end}{start}/>");
		}

		// A dot where a shared trace splits, so a branch reads as a branch and not as a crossing.
		var dots = new HashSet<(long, long)>();
		foreach (var route in g.Routes)
		{
			for (var c = 1; c + 1 < route.Points.Count; c++)
			{
				var corner = route.Points[c];
				foreach (var other in g.Routes)
				{
					if (other == route || other.Owner != route.Owner)
					{
						continue;
					}

					for (var i = 0; i + 1 < other.Points.Count; i++)
					{
						var a = other.Points[i];
						var b = other.Points[i + 1];
						var inside = Math.Abs(a.Y - b.Y) < 0.01 && Math.Abs(corner.Y - a.Y) < 0.01 && corner.X > Math.Min(a.X, b.X) + 0.5 && corner.X < Math.Max(a.X, b.X) - 0.5
							|| Math.Abs(a.X - b.X) < 0.01 && Math.Abs(corner.X - a.X) < 0.01 && corner.Y > Math.Min(a.Y, b.Y) + 0.5 && corner.Y < Math.Max(a.Y, b.Y) - 0.5;
						if (inside && dots.Add(((long)Math.Round(corner.X * 10), (long)Math.Round(corner.Y * 10))))
						{
							sb.Append($"<circle cx=\"{F(corner.X)}\" cy=\"{F(corner.Y)}\" r=\"2.6\" fill=\"#3b4a6b\"/>");
						}
					}
				}
			}
		}

		for (var i = 0; i < d.Nodes.Count; i++)
		{
			var node = d.Nodes[i];
			var x = g.X[i];
			var y = g.Y[i];
			var hw = node.Width / 2;
			var hh = node.Height / 2;
			const string Paint = "fill=\"#f4f6fb\" stroke=\"#3b4a6b\" stroke-width=\"1.4\"";
			switch (node.Shape)
			{
				case "diam":
					sb.Append($"<polygon points=\"{F(x)},{F(y - hh)} {F(x + hw)},{F(y)} {F(x)},{F(y + hh)} {F(x - hw)},{F(y)}\" {Paint}/>");
					break;
				case "circle" or "sm-circ" or "fr-circ" or "dbl-circ":
					sb.Append($"<ellipse cx=\"{F(x)}\" cy=\"{F(y)}\" rx=\"{F(hw)}\" ry=\"{F(hh)}\" {Paint}/>");
					break;
				case "hex":
					var inset = Math.Min(14, hw / 2);
					sb.Append($"<polygon points=\"{F(x - hw + inset)},{F(y - hh)} {F(x + hw - inset)},{F(y - hh)} {F(x + hw)},{F(y)} {F(x + hw - inset)},{F(y + hh)} {F(x - hw + inset)},{F(y + hh)} {F(x - hw)},{F(y)}\" {Paint}/>");
					break;
				case "cyl":
					var ry = Math.Min(9, hh / 2);
					sb.Append($"<path d=\"M{F(x - hw)},{F(y - hh + ry)} A{F(hw)},{F(ry)} 0 0 1 {F(x + hw)},{F(y - hh + ry)} L{F(x + hw)},{F(y + hh - ry)} A{F(hw)},{F(ry)} 0 0 1 {F(x - hw)},{F(y + hh - ry)} Z\" {Paint}/>");
					sb.Append($"<path d=\"M{F(x - hw)},{F(y - hh + ry)} A{F(hw)},{F(ry)} 0 0 0 {F(x + hw)},{F(y - hh + ry)}\" fill=\"none\" stroke=\"#3b4a6b\" stroke-width=\"1.4\"/>");
					break;
				default:
					var rx = node.Shape == "stadium" ? hh : node.Shape == "rounded" ? 10 : 3;
					sb.Append($"<rect x=\"{F(x - hw)}\" y=\"{F(y - hh)}\" width=\"{F(node.Width)}\" height=\"{F(node.Height)}\" rx=\"{F(rx)}\" {Paint}/>");
					break;
			}

			Text(sb, node.Label, x, y, node.Width - 14, 15, "#1c2333");
		}

		foreach (var label in g.Labels)
		{
			sb.Append($"<rect x=\"{F(label.X - label.Width / 2)}\" y=\"{F(label.Y - label.Height / 2)}\" width=\"{F(label.Width)}\" height=\"{F(label.Height)}\" fill=\"#ffffff\" fill-opacity=\"0.92\"/>");
			// A label one line high is drawn on one line. Its measured width already holds its text.
			Text(sb, d.Edges[label.Edge].Label, label.X, label.Y, label.Height < 30 ? 10000 : label.Width, 13, "#3b4a6b");
		}

		sb.Append("</svg>");
		return sb.ToString();
	}

	private static void Text(StringBuilder sb, string text, double x, double y, double width, double size, string fill)
	{
		// Widths are estimated: a CJK character is about as wide as the font size, and other characters about 0.56 of it.
		double Wide(char ch) => ch >= 0x2E80 ? size : size * 0.56;
		var lines = new List<string>();
		var line = new StringBuilder();
		var used = 0.0;
		void Break()
		{
			if (line.Length > 0)
			{
				lines.Add(line.ToString());
				line.Clear();
				used = 0;
			}
		}

		foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
		{
			var wordWidth = 0.0;
			foreach (var ch in word)
			{
				wordWidth += Wide(ch);
			}

			if (line.Length > 0 && used + size * 0.56 + wordWidth > width)
			{
				Break();
			}

			if (line.Length > 0)
			{
				line.Append(' ');
				used += size * 0.56;
			}

			foreach (var ch in word)
			{
				if (used + Wide(ch) > width && line.Length > 0)
				{
					Break();
				}

				line.Append(ch);
				used += Wide(ch);
			}
		}

		Break();
		var lead = size * 1.25;
		var top = y - (lines.Count - 1) * lead / 2;
		for (var i = 0; i < lines.Count; i++)
		{
			sb.Append($"<text x=\"{F(x)}\" y=\"{F(top + i * lead)}\" font-size=\"{F(size)}\" fill=\"{fill}\" text-anchor=\"middle\" dominant-baseline=\"central\">{WebUtility.HtmlEncode(lines[i])}</text>");
		}
	}

	/// <summary>The trace as a path whose corners are rounded with one radius.</summary>
	private static string Path(List<Point> p)
	{
		const double Radius = 7;
		var sb = new StringBuilder();
		sb.Append($"M{F(p[0].X)},{F(p[0].Y)}");
		for (var i = 1; i + 1 < p.Count; i++)
		{
			var before = Math.Abs(p[i].X - p[i - 1].X) + Math.Abs(p[i].Y - p[i - 1].Y);
			var after = Math.Abs(p[i + 1].X - p[i].X) + Math.Abs(p[i + 1].Y - p[i].Y);
			var r = Math.Min(Radius, Math.Min(before, after) / 2);
			var a = Toward(p[i], p[i - 1], r);
			var b = Toward(p[i], p[i + 1], r);
			sb.Append($" L{F(a.X)},{F(a.Y)} Q{F(p[i].X)},{F(p[i].Y)} {F(b.X)},{F(b.Y)}");
		}

		sb.Append($" L{F(p[^1].X)},{F(p[^1].Y)}");
		return sb.ToString();
	}

	private static Point Toward(Point from, Point to, double distance)
	{
		var length = Math.Abs(to.X - from.X) + Math.Abs(to.Y - from.Y);
		return length < 1e-9 ? from : new Point(from.X + (to.X - from.X) * distance / length, from.Y + (to.Y - from.Y) * distance / length);
	}

	/// <summary>
	/// The page: one row per diagram, one cell per distinct drawing, in an order shuffled by the diagram's id so no
	/// variant always sits in one column. A click picks a cell, and the picks are shown as JSON to copy.
	/// </summary>
	public static string Page(List<(Diagram Diagram, List<(string Variants, Drawing Drawing)> Cells)> rows, string intro)
	{
		var sb = new StringBuilder();
		sb.Append("<!doctype html><html><head><meta charset=\"utf-8\"><title>Layout sheet</title><style>");
		sb.Append("body{font-family:system-ui,sans-serif;margin:24px;background:#fafafa;color:#1c2333}");
		sb.Append(".row{display:flex;gap:16px;align-items:flex-start;margin:0 0 28px;padding:0 0 20px;border-bottom:1px solid #ddd;overflow-x:auto}");
		sb.Append(".cell{background:#fff;border:2px solid #e2e5ec;border-radius:8px;padding:10px;cursor:pointer;flex:0 0 auto}");
		sb.Append(".cell.picked{border-color:#1f8f4e;box-shadow:0 0 0 3px #c9efd8}.cell:hover{border-color:#8fa0c4}");
		sb.Append("h2{font-size:14px;margin:0 0 8px;font-weight:600}.tag{font-size:12px;color:#667}textarea{width:100%;height:120px;font-family:monospace}");
		sb.Append("#bar{position:sticky;top:0;background:#fafafa;padding:8px 0;border-bottom:1px solid #ddd;margin-bottom:20px;z-index:2}");
		sb.Append("</style></head><body>");
		sb.Append($"<h1 style=\"font-size:20px\">Layout sheet</h1><p>{intro}</p>");
		sb.Append("<div id=\"bar\"><span id=\"count\">0</span> of <span id=\"total\"></span> rows picked. <button onclick=\"navigator.clipboard.writeText(document.getElementById('out').value)\">Copy picks</button></div>");
		var number = 0;
		foreach (var (diagram, cells) in rows)
		{
			number++;
			sb.Append($"<h2>{number}. {diagram.Nodes.Count} nodes, {(diagram.Direction.Length > 0 ? diagram.Direction : "TB")} <span class=\"tag\">{diagram.Id}</span></h2>");
			sb.Append($"<div class=\"row\" data-id=\"{diagram.Id}\">");
			var scale = 1.0;
			foreach (var (_, drawing) in cells)
			{
				scale = Math.Min(scale, 520 / (drawing.Width + 24));
			}

			foreach (var (variants, drawing) in cells)
			{
				sb.Append($"<div class=\"cell\" data-v=\"{variants}\">{Svg(diagram, drawing, scale)}</div>");
			}

			sb.Append("</div>");
		}

		sb.Append("<h2>Picks</h2><textarea id=\"out\" readonly></textarea>");
		sb.Append("<script>const picks={};const rows=document.querySelectorAll('.row');document.getElementById('total').textContent=rows.length;");
		sb.Append("rows.forEach(r=>r.querySelectorAll('.cell').forEach(c=>c.addEventListener('click',()=>{const was=c.classList.contains('picked');r.querySelectorAll('.cell').forEach(x=>x.classList.remove('picked'));");
		sb.Append("if(was){delete picks[r.dataset.id]}else{c.classList.add('picked');picks[r.dataset.id]=c.dataset.v}");
		sb.Append("document.getElementById('out').value=JSON.stringify(picks);document.getElementById('count').textContent=Object.keys(picks).length})));</script>");
		sb.Append("</body></html>");
		return sb.ToString();
	}
}
