using System.Buffers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using SplashTheMusical.Animations;

namespace SplashTheMusical.Commands;

/// <summary><c>stm animate</c>: the expansion, the resolved model and the problems of a diagram's animation block.</summary>
internal static class AnimateCommand
{
	public static readonly JsonWriterOptions JsonOptions = new()
	{
		Indented = true,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
	};

	/// <returns>0 on success, 1 when the diagram is refused or the block has an error, and 2 on a usage error.</returns>
	public static int Run(IReadOnlyList<string> args, IStmHost host)
	{
		var error = new string?[1];
		if (AnimateOptions.Parse(args, error) is not { } options)
		{
			return StmCommand.UsageError(host, error[0]);
		}

		var fromStdin = options.Input is null or "-";
		var source = fromStdin ? host.ReadStdin() : host.ReadText(options.Input!);
		var name = fromStdin ? "<stdin>" : options.Input!;
#pragma warning disable STM0001 // swim compiles the unit without the project's NoWarn.
		var mermaid = !fromStdin && name.EndsWith(".mockup", StringComparison.OrdinalIgnoreCase) ? Mockup.Default : new Mermaid();
#pragma warning restore STM0001
		var parsed = mermaid.TryParse(source, out var document, out var diagnostics);
		foreach (var diagnostic in diagnostics)
		{
			host.WriteStderr(diagnostic.ToString() + "\n");
		}

		if (!parsed || document is null)
		{
			return 1;
		}

		var animation = document.Animation;
		IReadOnlyList<AnimationProblem> problems = animation is null ? new List<AnimationProblem>() : animation.Problems;
		if (options.Mode == "--expand")
		{
			WriteProblems(host, false, name, problems);
			host.WriteStdout(mermaid.ExpandAnimation(source));
			return 0;
		}

		if (options.Mode == "--resolve")
		{
			WriteProblems(host, false, name, problems);
			if (animation is null)
			{
				host.WriteStderr($"stm: {name} has no animation block\n");
				return 1;
			}

			host.WriteStdout(ResolvedJson(animation) + "\n");
			return 0;
		}

		if (options.Json)
		{
			host.WriteStdout(ProblemsJson(problems) + "\n");
		}
		else
		{
			WriteProblems(host, true, name, problems);
		}

		foreach (var problem in problems)
		{
			if (problem.Severity == DiagnosticSeverity.Error)
			{
				return 1;
			}
		}

		return 0;
	}

	/// <summary>
	/// Each problem as a compiler prints it, such as <c>flow.mmd:4:15: error STM-A001: unknown target 'e7' (did you mean
	/// 'e2'?)</c>, to stdout or to stderr.
	/// </summary>
	private static void WriteProblems(IStmHost host, bool toStdout, string name, IReadOnlyList<AnimationProblem> problems)
	{
		foreach (var problem in problems)
		{
			var place = problem.Line > 0 ? $"{name}:{problem.Line}:{problem.Column}" : name;
			var severity = problem.Severity == DiagnosticSeverity.Error ? "error" : "warning";
			var suggestion = problem.Suggestion is null ? "" : $" (did you mean '{problem.Suggestion}'?)";
			var line = $"{place}: {severity} {problem.CodeName}: {problem.Message}{suggestion}\n";
			if (toStdout)
			{
				host.WriteStdout(line);
			}
			else
			{
				host.WriteStderr(line);
			}
		}
	}

	/// <summary>The problems as a JSON array of the fields of <see cref="AnimationProblem"/>.</summary>
	private static string ProblemsJson(IReadOnlyList<AnimationProblem> problems)
	{
		var buffer = new ArrayBufferWriter<byte>(4096);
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

		return Encoding.UTF8.GetString(buffer.WrittenSpan);
	}

	/// <summary>
	/// The resolved model as JSON: its duration, loop, hold and intro, its steps as the manifest writes them, and its
	/// tracks with absolute times in seconds and the ids of the elements each target names. A block with endings also
	/// has <c>endings</c>, each with its name, its role, the time its own steps begin, and its duration, intro, steps and
	/// tracks as the block's are written.
	/// </summary>
	private static string ResolvedJson(DiagramAnimation animation)
	{
		var buffer = new ArrayBufferWriter<byte>(4096);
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

		return Encoding.UTF8.GetString(buffer.WrittenSpan);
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
			json.WriteString("ends", EndName(travel.Ends));
			NullableString(json, "stream", travel.Stream is { } stream ? StreamName(stream) : null);
			NullableString(json, "link", travel.Link is { } link ? LinkName(link) : null);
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
				if (DateText(date.Time) is { } written)
				{
					json.WriteStringValue(written);
				}
				else
				{
					json.WriteNullValue();
				}

				break;
		}
	}

	/// <summary>
	/// The time in milliseconds from 1970 as <c>yyyy-MM-ddTHH:mm:ss.fff</c>, or null outside the years 1 to 9999. The
	/// time is the chart's wall-clock time read as UTC, as JavaScript's Date holds a local date.
	/// </summary>
	private static string? DateText(double time)
	{
		if (!(time >= -62_135_596_800_000 && time <= 253_402_300_799_999))
		{
			return null;
		}

		var day = Math.Floor(time / 86_400_000);
		var milliseconds = (int)(Math.Floor(time) - day * 86_400_000);
		// The civil date of the day, counted from 0000-03-01 in eras of 400 years, as Howard Hinnant's civil_from_days
		// gives it.
		var days = (int)day + 719_468;
		var era = (days >= 0 ? days : days - 146_096) / 146_097;
		var dayOfEra = days - era * 146_097;
		var yearOfEra = (dayOfEra - dayOfEra / 1460 + dayOfEra / 36_524 - dayOfEra / 146_096) / 365;
		var dayOfYear = dayOfEra - (365 * yearOfEra + yearOfEra / 4 - yearOfEra / 100);
		var monthFromMarch = (5 * dayOfYear + 2) / 153;
		var dayOfMonth = dayOfYear - (153 * monthFromMarch + 2) / 5 + 1;
		var month = monthFromMarch < 10 ? monthFromMarch + 3 : monthFromMarch - 9;
		var year = yearOfEra + era * 400 + (month <= 2 ? 1 : 0);
		return Digits(year, 4) + "-" + Digits(month, 2) + "-" + Digits(dayOfMonth, 2) + "T" + Digits(milliseconds / 3_600_000, 2) + ":"
			+ Digits(milliseconds / 60_000 % 60, 2) + ":" + Digits(milliseconds / 1000 % 60, 2) + "." + Digits(milliseconds % 1000, 3);
	}

	/// <summary>The digits of <paramref name="value"/>, with zeros before them to make <paramref name="width"/>.</summary>
	private static string Digits(int value, int width)
	{
		var digits = value.ToString(System.Globalization.CultureInfo.InvariantCulture);
		while (digits.Length < width)
		{
			digits = "0" + digits;
		}

		return digits;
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

	private static string EndName(AnimationTravelEnd end) => end switch
	{
		AnimationTravelEnd.Arrives => "arrives",
		AnimationTravelEnd.Lost => "lost",
		_ => "stall",
	};

	private static string StreamName(AnimationStreamRate rate) => rate switch
	{
		AnimationStreamRate.Trickle => "trickle",
		AnimationStreamRate.Steady => "steady",
		_ => "busy",
	};

	private static string LinkName(AnimationLinkChange change) => change == AnimationLinkChange.Draw ? "draw" : "erase";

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

	public static void NullableString(Utf8JsonWriter json, string name, string? value)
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
		NullableString(json, "as", token.Role is { } role ? RoleName(role) : null);
		json.WriteEndObject();
	}

	private static double Seconds(TimeSpan time) => time.Ticks / (double)TimeSpan.TicksPerSecond;

	/// <summary>The options of animate: one of <c>--expand</c>, <c>--resolve</c> and <c>--check</c>, an input, and <c>--json</c>.</summary>
	private sealed class AnimateOptions
	{
		public string Mode { get; private set; } = "";

		public string? Input { get; private set; }

		public bool Json { get; private set; }

		/// <summary>The options of <paramref name="args"/>, or null with the usage error in <paramref name="error"/>'s one element.</summary>
		public static AnimateOptions? Parse(IReadOnlyList<string> args, string?[] error)
		{
			var options = new AnimateOptions();
			string? mode = null;
			string? problem = null;
			for (var i = 1; i < args.Count && problem is null; i++)
			{
				var arg = args[i];
				if (arg is "--expand" or "--resolve" or "--check")
				{
					problem = mode is null ? null : "animate takes one of --expand, --resolve and --check";
					mode = arg;
				}
				else if (arg == "--json")
				{
					problem = options.Json ? $"{arg} is given twice" : null;
					options.Json = true;
				}
				else if (arg.Length > 1 && arg[0] == '-')
				{
					problem = $"animate has no option {arg}";
				}
				else
				{
					problem = options.Input is null ? null : "animate takes one input";
					options.Input = arg;
				}
			}

			problem ??= mode is null ? "animate needs --expand, --resolve or --check"
				: options.Json && mode != "--check" ? "--json applies only to animate --check"
				: null;
			error[0] = problem;
			if (problem is not null)
			{
				return null;
			}

			options.Mode = mode!;
			return options;
		}
	}
}
