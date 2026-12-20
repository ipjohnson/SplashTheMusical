using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using SplashTheMusical.Animations;

namespace SplashTheMusical.Cli;

/// <summary><c>stm animate</c>: the expansion, the resolved model and the problems of a diagram's animation block.</summary>
public static partial class StmCommand
{
	private static readonly JsonWriterOptions JsonOptions = new()
	{
		Indented = true,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
	};

	private static int Animate(AnimateOptions options, Func<TextReader> stdin, TextWriter stdout, TextWriter stderr)
	{
		var fromStdin = options.Input is null or "-";
		var source = fromStdin ? stdin().ReadToEnd() : File.ReadAllText(options.Input!, Utf8);
		var name = fromStdin ? "<stdin>" : options.Input!;
		var mermaid = new Mermaid();
		var parsed = mermaid.TryParse(source, out var document, out var diagnostics);
		foreach (var diagnostic in diagnostics)
		{
			stderr.Write(diagnostic + "\n");
		}

		if (!parsed)
		{
			return 1;
		}

		var problems = document!.Animation?.Problems ?? [];
		switch (options.Mode)
		{
			case "--check" when options.Json:
				stdout.Write(ProblemsJson(problems) + "\n");
				break;
			case "--check":
				WriteProblems(stdout, name, problems);
				break;
			case "--expand":
				WriteProblems(stderr, name, problems);
				stdout.Write(mermaid.ExpandAnimation(source));
				return 0;
			default:
				WriteProblems(stderr, name, problems);
				if (document.Animation is not { } animation)
				{
					stderr.Write($"stm: {name} has no animation block\n");
					return 1;
				}

				stdout.Write(ResolvedJson(animation) + "\n");
				return 0;
		}

		return problems.Any(p => p.Severity == DiagnosticSeverity.Error) ? 1 : 0;
	}

	/// <summary>Each problem as a compiler prints it, such as <c>flow.mmd:4:15: error STM-A001: unknown target 'e7' (did you mean 'e2'?)</c>.</summary>
	private static void WriteProblems(TextWriter writer, string name, IReadOnlyList<AnimationProblem> problems)
	{
		foreach (var problem in problems)
		{
			var place = problem.Line > 0
				? string.Create(CultureInfo.InvariantCulture, $"{name}:{problem.Line}:{problem.Column}")
				: name;
			var severity = problem.Severity == DiagnosticSeverity.Error ? "error" : "warning";
			var suggestion = problem.Suggestion is null ? "" : $" (did you mean '{problem.Suggestion}'?)";
			writer.Write($"{place}: {severity} {problem.CodeName}: {problem.Message}{suggestion}\n");
		}
	}

	/// <summary>The problems as a JSON array of the fields of <see cref="AnimationProblem"/>.</summary>
	private static string ProblemsJson(IReadOnlyList<AnimationProblem> problems)
	{
		using var buffer = new MemoryStream();
		using (var json = new Utf8JsonWriter(buffer, JsonOptions))
		{
			json.WriteStartArray();
			foreach (var problem in problems)
			{
				json.WriteStartObject();
				json.WriteString("code", CodeName(problem.Code));
				json.WriteString("codeName", problem.CodeName);
				json.WriteString("severity", problem.Severity == DiagnosticSeverity.Error ? "error" : "warning");
				json.WriteString("message", problem.Message);
				json.WriteNumber("line", problem.Line);
				json.WriteNumber("column", problem.Column);
				json.WriteNumber("length", problem.Length);
				NullableString(json, "path", problem.Path);
				NullableString(json, "suggestion", problem.Suggestion);
				json.WriteEndObject();
			}

			json.WriteEndArray();
		}

		return Encoding.UTF8.GetString(buffer.ToArray());
	}

	/// <summary>
	/// The resolved model as JSON: its duration, loop, hold and intro, its steps as the manifest writes them, and its
	/// tracks with absolute times in seconds and the ids of the elements each target names. A block with endings also
	/// has <c>endings</c>, each with its name, its role, the time its own steps begin, and its duration, intro, steps and
	/// tracks as the block's are written.
	/// </summary>
	private static string ResolvedJson(DiagramAnimation animation)
	{
		using var buffer = new MemoryStream();
		using (var json = new Utf8JsonWriter(buffer, JsonOptions))
		{
			json.WriteStartObject();
			json.WriteNumber("duration", Seconds(animation.Duration));
			json.WriteBoolean("loop", animation.Loop);
			json.WriteNumber("hold", Seconds(animation.Hold));
			json.WriteNumber("intro", Seconds(animation.Intro));
			WriteSteps(json, animation);
			if (animation.Endings.Count > 0)
			{
				json.WriteStartArray("endings");
				foreach (var ending in animation.Endings)
				{
					json.WriteStartObject();
					json.WriteString("name", ending.Name);
					NullableString(json, "as", ending.Role is { } role ? RoleName(role) : null);
					json.WriteNumber("begin", Seconds(ending.Begin));
					json.WriteNumber("duration", Seconds(ending.Animation.Duration));
					json.WriteNumber("intro", Seconds(ending.Animation.Intro));
					WriteSteps(json, ending.Animation);
					json.WriteEndObject();
				}

				json.WriteEndArray();
			}

			json.WriteEndObject();
		}

		return Encoding.UTF8.GetString(buffer.ToArray());
	}

	/// <summary>The steps and the tracks of <paramref name="animation"/>.</summary>
	private static void WriteSteps(Utf8JsonWriter json, DiagramAnimation animation)
	{
		json.WriteStartArray("steps");
		foreach (var step in animation.Steps)
		{
			json.WriteStartObject();
			json.WriteNumber("begin", Seconds(step.Begin));
			json.WriteNumber("end", Seconds(step.End));
			json.WriteString("label", step.Label);
			NullableString(json, "from", step.From);
			NullableString(json, "to", step.To);
			json.WriteEndObject();
		}

		json.WriteEndArray();
		json.WriteStartArray("tracks");
		foreach (var track in animation.Tracks)
		{
			WriteTrack(json, track);
		}

		json.WriteEndArray();
	}

	private static void WriteTrack(Utf8JsonWriter json, AnimationTrack track)
	{
		json.WriteStartObject();
		NullableString(json, "id", track.Id);
		json.WriteString("target", track.Target);
		json.WriteStartArray("elements");
		foreach (var element in track.Elements)
		{
			json.WriteStringValue(element.Id);
		}

		json.WriteEndArray();
		if (track.Reversed.Count > 0)
		{
			json.WriteStartArray("reversed");
			foreach (var element in track.Reversed)
			{
				json.WriteStringValue(element.Id);
			}

			json.WriteEndArray();
		}

		json.WriteString("property", PropertyName(track.Property));
		json.WriteNumber("begin", Seconds(track.Begin));
		json.WriteNumber("end", Seconds(track.End));
		if (track.Travel is { } travel)
		{
			json.WriteStartObject("travel");
			json.WriteNumber("begin", Seconds(travel.Begin));
			json.WriteNumber("dur", Seconds(travel.Duration));
			Ease(json, travel.Ease);
			if (travel.Dot is { } dot)
			{
				json.WriteStartObject("dot");
				json.WriteNumber("r", dot.Radius);
				NullableString(json, "fill", dot.Fill);
				json.WriteEndObject();
			}
			else
			{
				json.WriteNull("dot");
			}

			if (travel.Highlight is { } highlight)
			{
				json.WriteStartObject("highlight");
				json.WriteNumber("width", highlight.Width);
				json.WriteNumber("opacity", highlight.Opacity);
				json.WriteNumber("until", Seconds(highlight.Until));
				json.WriteEndObject();
			}
			else
			{
				json.WriteNull("highlight");
			}

			Token(json, "token", travel.Token);
			Token(json, "becomes", travel.Becomes);
			json.WriteString("ends", travel.Ends.ToString().ToLowerInvariant());
			NullableString(json, "stream", travel.Stream?.ToString().ToLowerInvariant());
			NullableString(json, "link", travel.Link?.ToString().ToLowerInvariant());
			json.WriteEndObject();
		}
		else
		{
			json.WriteStartArray("keys");
			for (var i = 0; i < track.Keyframes.Count; i++)
			{
				var key = track.Keyframes[i];
				json.WriteStartObject();
				json.WriteNumber("t", Seconds(key.At));
				json.WritePropertyName("v");
				Value(json, key.Value);
				if (i > 0)
				{
					Ease(json, key.Ease);
				}

				json.WriteEndObject();
			}

			json.WriteEndArray();
		}

		json.WriteEndObject();
	}

	private static void Value(Utf8JsonWriter json, AnimationValue value)
	{
		switch (value)
		{
			case AnimationNumber number:
				json.WriteNumberValue(number.Value);
				break;
			case AnimationPoint point:
				json.WriteStartArray();
				json.WriteNumberValue(point.X);
				json.WriteNumberValue(point.Y);
				json.WriteEndArray();
				break;
			case AnimationColor color:
				json.WriteStringValue(color.Value);
				break;
			case AnimationDash dash:
				json.WriteStartObject();
				json.WriteStartArray("pattern");
				foreach (var length in dash.Pattern)
				{
					json.WriteNumberValue(length);
				}

				json.WriteEndArray();
				json.WriteNumber("offset", dash.Offset);
				json.WriteEndObject();
				break;
			case AnimationNone:
				json.WriteNullValue();
				break;
			case AnimationOn:
				json.WriteBooleanValue(true);
				break;
			case AnimationRoleValue role:
				json.WriteStringValue(RoleName(role.Role));
				break;
			case AnimationBadge badge:
				json.WriteStartObject();
				json.WriteString("text", badge.Text);
				Role(json, badge.Role);
				json.WriteEndObject();
				break;
			case AnimationCount count:
				json.WriteStartObject();
				json.WriteNumber("value", count.Value);
				json.WriteString("unit", count.Unit);
				Role(json, count.Role);
				json.WriteEndObject();
				break;
			case AnimationMeter meter:
				json.WriteStartObject();
				json.WriteNumber("value", meter.Value);
				json.WriteNumber("slots", meter.Slots);
				json.WriteEndObject();
				break;
			case AnimationFocus focus:
				json.WriteStringValue(focus.Close ? "close" : "on");
				break;
			case AnimationNote note:
				json.WriteStartObject();
				json.WriteString("text", note.Text);
				Role(json, note.Role);
				json.WriteEndObject();
				break;
			case AnimationColumn column:
				json.WriteStringValue(column.Column);
				break;
			case AnimationText text:
				json.WriteStringValue(text.Text);
				break;
			case AnimationDate date:
				// The time is the chart's wall-clock time read as UTC, as JavaScript's Date holds a local date.
				if (date.Time >= -62_135_596_800_000 && date.Time <= 253_402_300_799_999)
				{
					json.WriteStringValue(DateTime.UnixEpoch.AddMilliseconds(date.Time).ToString("yyyy-MM-dd'T'HH:mm:ss.fff", System.Globalization.CultureInfo.InvariantCulture));
				}
				else
				{
					json.WriteNullValue();
				}

				break;
		}
	}

	private static void Ease(Utf8JsonWriter json, AnimationEase ease)
	{
		json.WriteStartArray("ease");
		json.WriteNumberValue(ease.X1);
		json.WriteNumberValue(ease.Y1);
		json.WriteNumberValue(ease.X2);
		json.WriteNumberValue(ease.Y2);
		json.WriteEndArray();
	}

	private static string CodeName(AnimationProblemCode code) => code switch
	{
		AnimationProblemCode.UnknownTarget => "UnknownTarget",
		AnimationProblemCode.UnknownReference => "UnknownReference",
		AnimationProblemCode.ReferenceCycle => "ReferenceCycle",
		AnimationProblemCode.PropertyNotApplicable => "PropertyNotApplicable",
		AnimationProblemCode.InvalidValue => "InvalidValue",
		AnimationProblemCode.OptionNotApplicable => "OptionNotApplicable",
		AnimationProblemCode.OverlappingTracks => "OverlappingTracks",
		_ => "LimitExceeded",
	};

	private static string PropertyName(AnimationProperty property) => property switch
	{
		AnimationProperty.Opacity => "opacity",
		AnimationProperty.Translate => "translate",
		AnimationProperty.Scale => "scale",
		AnimationProperty.Fill => "fill",
		AnimationProperty.Stroke => "stroke",
		AnimationProperty.StrokeWidth => "stroke-width",
		AnimationProperty.Dash => "dash",
		AnimationProperty.Role => "role",
		AnimationProperty.Badge => "badge",
		AnimationProperty.Count => "count",
		AnimationProperty.Meter => "meter",
		AnimationProperty.Focus => "focus",
		AnimationProperty.Callout => "callout",
		AnimationProperty.Group => "group",
		AnimationProperty.Because => "because",
		AnimationProperty.Cut => "cut",
		AnimationProperty.Ghost => "ghost",
		AnimationProperty.Replicas => "replicas",
		AnimationProperty.Note => "note",
		AnimationProperty.Sweep => "sweep",
		AnimationProperty.Move => "move",
		AnimationProperty.Value => "value",
		_ => "travel",
	};

	private static string RoleName(AnimationRole role) => role switch
	{
		AnimationRole.Ok => "ok",
		AnimationRole.Fail => "fail",
		AnimationRole.Warn => "warn",
		_ => "info",
	};

	private static void Role(Utf8JsonWriter json, AnimationRole? role)
	{
		if (role is { } named)
		{
			json.WriteString("as", RoleName(named));
		}
		else
		{
			json.WriteNull("as");
		}
	}

	private static void NullableString(Utf8JsonWriter json, string name, string? value)
	{
		if (value is null)
		{
			json.WriteNull(name);
		}
		else
		{
			json.WriteString(name, value);
		}
	}

	private static void Token(Utf8JsonWriter json, string name, AnimationToken? token)
	{
		if (token is null)
		{
			json.WriteNull(name);
			return;
		}

		json.WriteStartObject(name);
		json.WriteString("text", token.Text);
		NullableString(json, "as", token.Role?.ToString().ToLowerInvariant());
		json.WriteEndObject();
	}

	private static double Seconds(TimeSpan time) => time.Ticks / (double)TimeSpan.TicksPerSecond;

	private sealed record AnimateOptions(string Mode, string? Input, bool Json)
	{
		public static AnimateOptions? Parse(IReadOnlyList<string> args, out string? error)
		{
			string? mode = null;
			string? input = null;
			var json = false;
			error = null;
			for (var i = 1; i < args.Count && error is null; i++)
			{
				var arg = args[i];
				switch (arg)
				{
					case "--expand" or "--resolve" or "--check":
						error = mode is null ? null : "animate takes one of --expand, --resolve and --check";
						mode = arg;
						break;
					case "--json":
						error = json ? $"{arg} is given twice" : null;
						json = true;
						break;
					case ['-', _, ..]:
						error = $"animate has no option {arg}";
						break;
					default:
						error = input is null ? null : "animate takes one input";
						input = arg;
						break;
				}
			}

			if (error is null && mode is null)
			{
				error = "animate needs --expand, --resolve or --check";
			}

			if (error is null && json && mode != "--check")
			{
				error = "--json applies only to animate --check";
			}

			return error is null ? new AnimateOptions(mode!, input, json) : null;
		}
	}
}
