using System.Globalization;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

/// <summary>
/// Runs the cases of <c>tools/packages/probe/viewer.txt</c> through the viewer kernel and prints a line for each, which
/// <c>viewer.mjs</c> and <c>viewer.dart</c> beside the file print from the npm and pub packages. Each prints a number as
/// JavaScript does, a flag as 1 or 0, and the outputs of a case's segments after its first, joined by " | ".
/// </summary>
/// <remarks>
/// A case's first segment is its kind and its setup:
/// <list type="bullet">
/// <item><c>camera</c>: <see cref="Camera.Identity"/> over a diagram box of 0 by 0, a viewer of 0 by 0 and
/// <see cref="CameraLimits.Default"/>. <c>diagram x y w h</c>, <c>viewport w h</c>, <c>limits min max margin</c> and
/// <c>move scale x y start duration easing</c>, a transition from the camera, print nothing. <c>fit padding</c>,
/// <c>fitbox x y w h padding</c>, <c>zoom factor x y</c>, <c>scale s x y</c>, <c>pan dx dy</c>, <c>clamp</c>,
/// <c>hold fromX fromY toX toY</c> and <c>reveal x y w h padding</c> change the
/// camera and print it, and <c>at now</c> prints the transition's camera, each as "scale x y". <c>screen x y</c> and
/// <c>point x y</c> print a point, <c>visible</c> a box, <c>done now</c> a flag and <c>ease easing p</c> a number.</item>
/// <item><c>player duration autoplay loop hold intro b0,b1,...</c>: a timeline whose steps run between the boundaries.
/// <c>new now reduced autoplay</c>, with <c>-</c> for the timeline's autoplay, makes the player. <c>play</c>,
/// <c>pause</c>, <c>toggle</c> and <c>tick now</c>, <c>seek t</c>, <c>step i</c> and <c>reduced flag now</c> print the
/// state, "time step playing previous next", and <c>next now</c> and <c>prev now</c> print their answer before it.</item>
/// <item><c>hits</c>: <c>target id x y w h</c> adds a part and prints nothing. <c>at x y</c> prints the id or <c>-</c>,
/// <c>in x y w h</c> the ids joined by commas or <c>-</c>, and <c>bounds id</c> a box or <c>-</c>.</item>
/// <item><c>collapse id:parent,...</c>: the groups of a diagram, each with its parent or <c>-</c>, none closed.
/// <c>closed a,b</c>, <c>open id</c>, <c>close id</c>, <c>toggle id</c>, <c>openall</c> and <c>closeall</c> change the
/// state and print its closed ids joined by commas or <c>-</c>. <c>shown id</c> prints a flag and <c>hidden id</c> the
/// id of the closed group that hides it or <c>-</c>.</item>
/// <item><c>motion anchor</c>, with <c>-</c> for none: <c>before id kind x y w h</c> and <c>after id kind x y w h</c>
/// add a part of the old and of the new drawing, where kind is <c>g</c> for a group's frame and <c>n</c> for a node,
/// and two more numbers are the part's title. They print nothing. <c>plan</c> prints the held points as "x y x y", the
/// opened frame as a box or <c>-</c>, and each motion as "kind id from to begin end", joined by ", ".</item>
/// <item><c>drill path</c>: the spec at the path from the repository's root, drawn with <see cref="ViewerRender.Draw"/>
/// and <see cref="Mermaid.Default"/> for a <see cref="ViewerRequest"/> with nothing set, and its
/// <see cref="DrillState.From"/>. <c>state</c> prints the state. <c>click suffix</c> clicks the id of the SVG's id, a
/// <c>-</c> and the suffix, and <c>row i</c>, <c>crumb d</c>, <c>filter i</c>, <c>back</c>, <c>next</c> and <c>prev</c>
/// call <see cref="DrillState.Open"/>, <see cref="DrillState.ToCrumb"/>, <see cref="DrillState.ShowFilter"/>,
/// <see cref="DrillState.Up"/>, <see cref="DrillState.NextPage"/> and <see cref="DrillState.PreviousPage"/>. Each prints
/// the move as "kind [focus] page filter depth", or <c>-</c> for none, and then draws the move's request, arrives and
/// prints " => " and the state. <c>slide</c> prints the plan of the last move as its bar's and body's boxes and each
/// slide as "band leaving fromX toX fromOpacity toOpacity begin end", joined by ", ". The state is "[focus] depth
/// page/pages filter opening/rows", with the filter's name or <c>-</c>, the rows that open a level and all rows, and for
/// an outline its open rows after it, as "{trail, trail}". <c>close i</c>, <c>openrow trail</c> and <c>closerow trail</c>
/// call <see cref="DrillState.Close"/>, <see cref="DrillState.OpenInPlace"/> and <see cref="DrillState.CloseInPlace"/>.
/// <c>rows</c> prints each row of the outline as "indent mark trail", with the mark's number, and <c>frame</c>
/// <see cref="DrillState.Frame"/>. <c>bands</c> prints the <see cref="OutlineTransition.Plan"/> of the last move as its
/// heights, each still box after "still" and each band as "kind from to fromOpacity toOpacity begin end", joined by
/// ", ".</item>
/// <item><c>classify source</c>: the rest of the line is a source, with <c>\n</c> for a line break, <c>\r</c> for a
/// carriage return, <c>\t</c> for a tab and <c>\\</c> for a backslash, and "; " in it splits nothing. It prints the
/// spans of <see cref="SourceClassifier.Classify"/>, each as "start length kind" with the kind's
/// <see cref="SourceClassifier.KindName"/>, joined by ", ", or <c>-</c> for none.</item>
/// </list>
/// </remarks>
internal static class ViewerProbe
{
	public static string Script() => File.ReadAllText(Path.Combine(Repository.Root(), "tools", "packages", "probe", "viewer.txt"));

	public static List<string> Lines(string script)
	{
		var lines = new List<string>();
		foreach (var raw in script.Split('\n'))
		{
			var line = raw.TrimEnd('\r');
			if (line.Length == 0 || line.StartsWith('#'))
			{
				continue;
			}

			if (line.StartsWith("classify ", StringComparison.Ordinal))
			{
				lines.Add(line + " | " + ClassifyCase(line["classify ".Length..]));
				continue;
			}

			var segments = line.Split("; ");
			var head = segments[0].Split(' ');
			var outputs = head[0] switch
			{
				"camera" => CameraCase(segments),
				"player" => PlayerCase(head, segments),
				"hits" => HitsCase(segments),
				"collapse" => CollapseCase(head, segments),
				"motion" => MotionCase(head, segments),
				"drill" => DrillCase(head, segments),
				_ => throw new FormatException($"A case is camera, player, hits, collapse, motion, drill or classify, and this one is {head[0]}."),
			};
			lines.Add(segments[0] + " | " + string.Join(" | ", outputs));
		}

		return lines;
	}

	private static List<string> CameraCase(string[] segments)
	{
		var outputs = new List<string>();
		var camera = Camera.Identity;
		var diagram = new ViewerRect(0, 0, 0, 0);
		var viewport = new ViewerSize(0, 0);
		var limits = CameraLimits.Default;
		CameraTransition? move = null;
		for (var i = 1; i < segments.Length; i++)
		{
			var t = segments[i].Split(' ');
			switch (t[0])
			{
				case "diagram":
					diagram = new ViewerRect(D(t[1]), D(t[2]), D(t[3]), D(t[4]));
					break;
				case "viewport":
					viewport = new ViewerSize(D(t[1]), D(t[2]));
					break;
				case "limits":
					limits = new CameraLimits(D(t[1]), D(t[2]), D(t[3]));
					break;
				case "move":
					move = new CameraTransition(camera, new Camera(D(t[1]), D(t[2]), D(t[3])), D(t[4]), D(t[5]), Easing(t[6]));
					break;
				case "fit":
					camera = Camera.Fit(diagram, viewport, D(t[1]), limits);
					outputs.Add(Text(camera));
					break;
				case "fitbox":
					camera = Camera.Fit(new ViewerRect(D(t[1]), D(t[2]), D(t[3]), D(t[4])), viewport, D(t[5]), limits);
					outputs.Add(Text(camera));
					break;
				case "zoom":
					camera = camera.ZoomAbout(D(t[1]), D(t[2]), D(t[3]), limits);
					outputs.Add(Text(camera));
					break;
				case "scale":
					camera = camera.ScaleAbout(D(t[1]), D(t[2]), D(t[3]), limits);
					outputs.Add(Text(camera));
					break;
				case "pan":
					camera = camera.Pan(D(t[1]), D(t[2]));
					outputs.Add(Text(camera));
					break;
				case "clamp":
					camera = camera.Clamp(diagram, viewport, limits);
					outputs.Add(Text(camera));
					break;
				case "hold":
					camera = camera.Holding(new ViewerPoint(D(t[1]), D(t[2])), new ViewerPoint(D(t[3]), D(t[4])));
					outputs.Add(Text(camera));
					break;
				case "reveal":
					camera = camera.Reveal(new ViewerRect(D(t[1]), D(t[2]), D(t[3]), D(t[4])), viewport, D(t[5]), limits);
					outputs.Add(Text(camera));
					break;
				case "screen":
					outputs.Add(Text(camera.ToScreen(D(t[1]), D(t[2]))));
					break;
				case "point":
					outputs.Add(Text(camera.ToDiagram(D(t[1]), D(t[2]))));
					break;
				case "visible":
					outputs.Add(Text(camera.Visible(viewport)));
					break;
				case "at":
					outputs.Add(Text(NotNull(move).At(D(t[1]))));
					break;
				case "done":
					outputs.Add(Flag(NotNull(move).IsDone(D(t[1]))));
					break;
				case "ease":
					outputs.Add(N(CameraTransition.Ease(Easing(t[1]), D(t[2]))));
					break;
				default:
					throw new FormatException($"A camera case has no segment {t[0]}.");
			}
		}

		return outputs;
	}

	private static List<string> PlayerCase(string[] head, string[] segments)
	{
		var boundaries = head[6].Split(',');
		var steps = new List<PlayerStep>();
		for (var i = 1; i < boundaries.Length; i++)
		{
			steps.Add(new PlayerStep(D(boundaries[i - 1]), D(boundaries[i])));
		}

		var timeline = new PlayerTimeline(D(head[1]), head[2] == "1", head[3] == "1", D(head[4]), D(head[5]), steps, [], -1);
		var outputs = new List<string>();
		PlayerTiming? player = null;
		for (var i = 1; i < segments.Length; i++)
		{
			var t = segments[i].Split(' ');
			var answer = "";
			switch (t[0])
			{
				case "new":
					player = new PlayerTiming(timeline, D(t[1]), t[2] == "1", t[3] == "-" ? null : t[3] == "1");
					break;
				case "play":
					NotNull(player).Play(D(t[1]));
					break;
				case "pause":
					NotNull(player).Pause(D(t[1]));
					break;
				case "toggle":
					NotNull(player).Toggle(D(t[1]));
					break;
				case "tick":
					NotNull(player).Tick(D(t[1]));
					break;
				case "seek":
					NotNull(player).Seek(D(t[1]));
					break;
				case "step":
					NotNull(player).GoToStep(int.Parse(t[1], CultureInfo.InvariantCulture));
					break;
				case "reduced":
					NotNull(player).SetReducedMotion(t[1] == "1", D(t[2]));
					break;
				case "next":
					answer = Flag(NotNull(player).NextStep(D(t[1]))) + " ";
					break;
				case "prev":
					answer = Flag(NotNull(player).PreviousStep(D(t[1]))) + " ";
					break;
				default:
					throw new FormatException($"A player case has no segment {t[0]}.");
			}

			var p = NotNull(player);
			outputs.Add($"{answer}{N(p.Time)} {p.CurrentStep} {Flag(p.IsPlaying)} {Flag(p.CanGoPrevious)} {Flag(p.CanGoNext)}");
		}

		return outputs;
	}

	private static List<string> HitsCase(string[] segments)
	{
		var outputs = new List<string>();
		var targets = new List<HitTarget>();
		for (var i = 1; i < segments.Length; i++)
		{
			var t = segments[i].Split(' ');
			switch (t[0])
			{
				case "target":
					targets.Add(new HitTarget(t[1], new ViewerRect(D(t[2]), D(t[3]), D(t[4]), D(t[5]))));
					break;
				case "at":
					outputs.Add(new HitIndex(targets).At(D(t[1]), D(t[2])) ?? "-");
					break;
				case "in":
					var ids = new HitIndex(targets).Within(new ViewerRect(D(t[1]), D(t[2]), D(t[3]), D(t[4])));
					outputs.Add(ids.Count == 0 ? "-" : string.Join(',', ids));
					break;
				case "bounds":
					outputs.Add(new HitIndex(targets).Bounds(t[1]) is { } bounds ? Text(bounds) : "-");
					break;
				default:
					throw new FormatException($"A hits case has no segment {t[0]}.");
			}
		}

		return outputs;
	}

	private static List<string> CollapseCase(string[] head, string[] segments)
	{
		var groups = new List<CollapseGroup>();
		foreach (var each in head[1].Split(','))
		{
			var colon = each.IndexOf(':');
			var parent = each[(colon + 1)..];
			groups.Add(new CollapseGroup(each[..colon], parent == "-" ? null : parent));
		}

		var state = new CollapseState(groups, []);
		var outputs = new List<string>();
		for (var i = 1; i < segments.Length; i++)
		{
			var t = segments[i].Split(' ');
			switch (t[0])
			{
				case "closed":
					state = new CollapseState(groups, t[1].Split(','));
					break;
				case "open":
					state = state.Open(t[1]);
					break;
				case "close":
					state = state.Close(t[1]);
					break;
				case "toggle":
					state = state.Toggle(t[1]);
					break;
				case "openall":
					state = state.OpenAll();
					break;
				case "closeall":
					state = state.CloseAll();
					break;
				case "shown":
					outputs.Add(Flag(state.IsShown(t[1])));
					continue;
				case "hidden":
					outputs.Add(state.HiddenBy(t[1]) ?? "-");
					continue;
				default:
					throw new FormatException($"A collapse case has no segment {t[0]}.");
			}

			outputs.Add(state.Closed.Count == 0 ? "-" : string.Join(',', state.Closed));
		}

		return outputs;
	}

	private static List<string> MotionCase(string[] head, string[] segments)
	{
		var before = new List<CollapsePart>();
		var after = new List<CollapsePart>();
		var outputs = new List<string>();
		for (var i = 1; i < segments.Length; i++)
		{
			var t = segments[i].Split(' ');
			switch (t[0])
			{
				case "before":
				case "after":
					var title = t.Length > 7 ? new ViewerPoint(D(t[7]), D(t[8])) : null;
					(t[0] == "before" ? before : after).Add(new CollapsePart(t[1], t[2] == "g", new ViewerRect(D(t[3]), D(t[4]), D(t[5]), D(t[6])), title));
					break;
				case "plan":
					var plan = CollapseTransition.Plan(before, after, head[1] == "-" ? null : head[1]);
					var parts = new List<string> { $"{Text(plan.HeldFrom)} {Text(plan.HeldTo)}", plan.Opened is { } opened ? Text(opened) : "-" };
					foreach (var m in plan.Motions)
					{
						parts.Add($"{MotionName(m.Kind)} {m.Id} {Text(m.From)} {Text(m.To)} {N(m.Begin)} {N(m.End)}");
					}

					outputs.Add(string.Join(", ", parts));
					break;
				default:
					throw new FormatException($"A motion case has no segment {t[0]}.");
			}
		}

		return outputs;
	}

	private static List<string> DrillCase(string[] head, string[] segments)
	{
		var source = File.ReadAllText(Path.Combine(Repository.Root(), head[1]));
		var mermaid = Mermaid.Default;
		var document = mermaid.Parse(source);
		var request = new ViewerRequest();
		var options = new RenderOptions();
		var state = DrillState.From(NotNull(ViewerRender.Draw(mermaid, source, document, request, options).Level));
		DrillMove? last = null;
		DiagramLevel? before = null;
		var outputs = new List<string>();
		for (var i = 1; i < segments.Length; i++)
		{
			var t = segments[i].Split(' ');
			DrillMove? move;
			switch (t[0])
			{
				case "state":
					outputs.Add(StateText(state));
					continue;
				case "slide":
					var plan = DrillTransition.Plan(NotNull(last).Kind, NotNull(before), state.Level);
					var parts = new List<string> { Text(plan.Bar), Text(plan.Body) };
					foreach (var slide in plan.Slides)
					{
						parts.Add($"{(slide.Band == DrillBand.Bar ? "bar" : "body")} {Flag(slide.Leaving)} {N(slide.FromX)} {N(slide.ToX)} {N(slide.FromOpacity)} {N(slide.ToOpacity)} {N(slide.Begin)} {N(slide.End)}");
					}

					outputs.Add(string.Join(", ", parts));
					continue;
				case "bands":
					outputs.Add(BandsText(OutlineTransition.Plan(NotNull(before), state.Level)));
					continue;
				case "rows":
					outputs.Add(string.Join(", ", NotNull(state.Level.Outline).Rows.Select(r => $"{r.Indent} {(int)r.Mark} {r.Trail}")));
					continue;
				case "frame":
					outputs.Add(Text(state.Frame));
					continue;
				case "close":
					move = state.Close(int.Parse(t[1], CultureInfo.InvariantCulture));
					break;
				case "openrow":
					move = state.OpenInPlace(segments[i]["openrow ".Length..]);
					break;
				case "closerow":
					move = state.CloseInPlace(segments[i]["closerow ".Length..]);
					break;
				case "click":
					move = state.Click(state.Level.SvgId + "-" + t[1]);
					break;
				case "row":
					move = state.Open(int.Parse(t[1], CultureInfo.InvariantCulture));
					break;
				case "crumb":
					move = state.ToCrumb(int.Parse(t[1], CultureInfo.InvariantCulture));
					break;
				case "filter":
					move = state.ShowFilter(int.Parse(t[1], CultureInfo.InvariantCulture));
					break;
				case "back":
					move = state.Up();
					break;
				case "next":
					move = state.NextPage();
					break;
				case "prev":
					move = state.PreviousPage();
					break;
				default:
					throw new FormatException($"A drill case has no segment {t[0]}.");
			}

			if (move is null)
			{
				outputs.Add("-");
				continue;
			}

			var level = NotNull(ViewerRender.Draw(mermaid, source, document, move.Request(request), options).Level);
			before = state.Level;
			last = move;
			state = state.Arrive(move, level);
			outputs.Add($"{MoveName(move.Kind)} [{move.Focus}] {move.Page} {move.Filter ?? "-"} {move.Depth} => {StateText(state)}");
		}

		return outputs;
	}

	private static string StateText(DrillState state)
	{
		var level = state.Level;
		var opening = 0;
		for (var i = 0; i < level.Rows.Count; i++)
		{
			if (state.Opens(i))
			{
				opening++;
			}
		}

		var open = state.OpenRows is { } rows ? $" {{{string.Join(", ", rows)}}}" : "";
		return $"[{level.Focus}] {state.Depth} {level.Page}/{level.Pages} {state.Filter ?? "-"} {opening}/{level.Rows.Count}{open}";
	}

	private static string BandsText(OutlinePlan plan)
	{
		var parts = new List<string> { $"{N(plan.FromHeight)} {N(plan.ToHeight)}" };
		foreach (var box in plan.Still)
		{
			parts.Add("still " + Text(box));
		}

		foreach (var band in plan.Bands)
		{
			parts.Add($"{BandName(band.Kind)} {Text(band.From)} {Text(band.To)} {N(band.FromOpacity)} {N(band.ToOpacity)} {N(band.Begin)} {N(band.End)}");
		}

		return string.Join(", ", parts);
	}

	private static string BandName(OutlineBandKind kind) => kind switch
	{
		OutlineBandKind.Leave => "leave",
		OutlineBandKind.Appear => "appear",
		OutlineBandKind.Move => "move",
		_ => throw new FormatException($"There is no band {kind}."),
	};

	private static string MoveName(DrillMoveKind kind) => kind switch
	{
		DrillMoveKind.Down => "down",
		DrillMoveKind.Up => "up",
		DrillMoveKind.NextPage => "next",
		DrillMoveKind.PreviousPage => "prev",
		DrillMoveKind.Switch => "switch",
		DrillMoveKind.OpenRow => "open",
		DrillMoveKind.CloseRow => "close",
		_ => throw new FormatException($"There is no move {kind}."),
	};

	private static string ClassifyCase(string escaped)
	{
		var spans = SourceClassifier.Classify(Unescape(escaped));
		var parts = new List<string>();
		foreach (var span in spans)
		{
			parts.Add($"{span.Start} {span.Length} {SourceClassifier.KindName(span.Kind)}");
		}

		return parts.Count == 0 ? "-" : string.Join(", ", parts);
	}

	/// <summary>The source a classify case writes: <c>\n</c>, <c>\r</c>, <c>\t</c> and <c>\\</c> stand for a line break, a carriage return, a tab and a backslash.</summary>
	public static string Unescape(string escaped)
	{
		var text = new System.Text.StringBuilder();
		for (var i = 0; i < escaped.Length; i++)
		{
			if (escaped[i] != '\\' || i + 1 == escaped.Length)
			{
				text.Append(escaped[i]);
				continue;
			}

			i++;
			text.Append(escaped[i] switch
			{
				'n' => '\n',
				'r' => '\r',
				't' => '\t',
				'\\' => '\\',
				_ => throw new FormatException($"A classify case has no escape \\{escaped[i]}."),
			});
		}

		return text.ToString();
	}

	/// <summary>The line of a classify case for <paramref name="source"/>, which <see cref="Unescape"/> reads back.</summary>
	public static string Escape(string source) =>
		"classify " + source.Replace("\\", "\\\\").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");

	private static string MotionName(CollapseMotionKind kind) => kind switch
	{
		CollapseMotionKind.Move => "move",
		CollapseMotionKind.Grow => "grow",
		CollapseMotionKind.Appear => "appear",
		CollapseMotionKind.Leave => "leave",
		CollapseMotionKind.Shrink => "shrink",
		_ => throw new FormatException($"There is no motion {kind}."),
	};

	private static CameraEasing Easing(string name) => name switch
	{
		"linear" => CameraEasing.Linear,
		"easeout" => CameraEasing.EaseOut,
		"easeinout" => CameraEasing.EaseInOut,
		_ => throw new FormatException($"There is no easing {name}."),
	};

	private static double D(string text) => double.Parse(text, CultureInfo.InvariantCulture);

	private static string N(double value) => JsNumber.ToString(value);

	private static string Flag(bool value) => value ? "1" : "0";

	private static string Text(Camera camera) => $"{N(camera.Scale)} {N(camera.OffsetX)} {N(camera.OffsetY)}";

	private static string Text(ViewerPoint point) => $"{N(point.X)} {N(point.Y)}";

	private static string Text(ViewerRect rect) => $"{N(rect.X)} {N(rect.Y)} {N(rect.Width)} {N(rect.Height)}";
}
