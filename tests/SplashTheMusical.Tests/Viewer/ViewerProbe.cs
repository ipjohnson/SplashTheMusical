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
/// <c>fitbox x y w h padding</c>, <c>zoom factor x y</c>, <c>scale s x y</c>, <c>pan dx dy</c> and <c>clamp</c> change the
/// camera and print it, and <c>at now</c> prints the transition's camera, each as "scale x y". <c>screen x y</c> and
/// <c>point x y</c> print a point, <c>visible</c> a box, <c>done now</c> a flag and <c>ease easing p</c> a number.</item>
/// <item><c>player duration autoplay loop hold intro b0,b1,...</c>: a timeline whose steps run between the boundaries.
/// <c>new now reduced autoplay</c>, with <c>-</c> for the timeline's autoplay, makes the player. <c>play</c>,
/// <c>pause</c>, <c>toggle</c> and <c>tick now</c>, <c>seek t</c>, <c>step i</c> and <c>reduced flag now</c> print the
/// state, "time step playing previous next", and <c>next now</c> and <c>prev now</c> print their answer before it.</item>
/// <item><c>hits</c>: <c>target id x y w h</c> adds a part and prints nothing. <c>at x y</c> prints the id or <c>-</c>,
/// <c>in x y w h</c> the ids joined by commas or <c>-</c>, and <c>bounds id</c> a box or <c>-</c>.</item>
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

			var segments = line.Split("; ");
			var head = segments[0].Split(' ');
			var outputs = head[0] switch
			{
				"camera" => CameraCase(segments),
				"player" => PlayerCase(head, segments),
				"hits" => HitsCase(segments),
				_ => throw new FormatException($"A case is camera, player or hits, and this one is {head[0]}."),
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
