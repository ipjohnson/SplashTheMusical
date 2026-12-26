// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../commands.dart';

abstract final class AnimateCommand {
	static final JsonWriterOptions JsonOptions = (JsonWriterOptions()).withIndented(true).withEncoder(JavaScriptEncoder.unsafeRelaxedJsonEscaping);

	static int run(List<String> args, IStmHost host) {
		List<String?> error = List<String?>.filled(1, null);
		AnimateCommandAnimateOptions? options = null;
		if ((options = AnimateCommandAnimateOptions.parse(args, error)) == null) {
			return StmCommand.usageError(host, error[0]);
		}
		String? t22809_p;
		bool fromStdin = ((t22809_p = options!.input) == null) || (t22809_p == "-");
		String source = fromStdin ? host.readStdin() : host.readText(options!.input!);
		String name = fromStdin ? "<stdin>" : options!.input!;
		Mermaid mermaid = ((!fromStdin) && StringIgnoreCase.endsWithIgnoreCase(name, ".mockup")) ? Mockup.default_ : (Mermaid(null, null, null, null, null, null, null, null, null, null));
		List<MermaidDocument?> document = List<MermaidDocument?>.filled(1, null);
		List<List<MermaidDiagnostic>?> diagnostics = List<List<MermaidDiagnostic>?>.filled(1, null);
		bool parsed = mermaid.tryParse(chars(source), 0, source.length, document, diagnostics, null, CancellationToken());
		List<MermaidDiagnostic> t22810_l = diagnostics[0]!;
		int t22811_n = t22810_l.length;
		for (int t22812_i = 0; t22812_i < t22811_n; t22812_i++) {
			MermaidDiagnostic diagnostic = t22810_l[t22812_i];
			{
				host.writeStderr("${diagnostic.toString()}\n");
			}
		}
		if ((!parsed) || (document[0] == null)) {
			return 1;
		}
		DiagramAnimation? animation = document[0]!.animation;
		List<AnimationProblem> problems = (animation == null) ? (<AnimationProblem>[]) : animation!.problems;
		if (options!.mode == "--expand") {
			AnimateCommand.writeProblems(host, false, name, problems);
			host.writeStdout(mermaid.expandAnimation(chars(source), 0, source.length, null, CancellationToken()));
			return 0;
		}
		if (options!.mode == "--resolve") {
			AnimateCommand.writeProblems(host, false, name, problems);
			if (animation == null) {
				host.writeStderr("stm: ${name} has no animation block\n");
				return 1;
			}
			host.writeStdout("${AnimateCommand.resolvedJson(animation!)}\n");
			return 0;
		}
		if (options!.json) {
			host.writeStdout("${AnimateCommand.problemsJson(problems)}\n");
		} else {
			AnimateCommand.writeProblems(host, true, name, problems);
		}
		List<AnimationProblem> t22813_l = problems;
		int t22814_n = t22813_l.length;
		for (int t22815_i = 0; t22815_i < t22814_n; t22815_i++) {
			AnimationProblem problem = t22813_l[t22815_i];
			{
				if (problem.severity == 0) {
					return 1;
				}
			}
		}
		return 0;
	}

	static void writeProblems(IStmHost host, bool toStdout, String name, List<AnimationProblem> problems) {
		List<AnimationProblem> t22816_l = problems;
		int t22817_n = t22816_l.length;
		for (int t22818_i = 0; t22818_i < t22817_n; t22818_i++) {
			AnimationProblem problem = t22816_l[t22818_i];
			{
				String place = (problem.line > 0) ? "${name}:${problem.line}:${problem.column}" : name;
				String severity = (problem.severity == 0) ? "error" : "warning";
				String suggestion = (problem.suggestion == null) ? "" : " (did you mean '${problem.suggestion!}'?)";
				String line = "${place}: ${severity} ${problem.codeName}: ${problem.message}${suggestion}\n";
				if (toStdout) {
					host.writeStdout(line);
				} else {
					host.writeStderr(line);
				}
			}
		}
	}

	static String problemsJson(List<AnimationProblem> problems) {
		ArrayBufferWriter buffer = ArrayBufferWriter.ofInt(4096);
		Utf8JsonWriter json = Utf8JsonWriter.ofArrayBufferWriterJsonWriterOptions(buffer, AnimateCommand.JsonOptions);
		try {
			json.writeStartArray();
			List<AnimationProblem> t22819_l = problems;
			int t22820_n = t22819_l.length;
			for (int t22821_i = 0; t22821_i < t22820_n; t22821_i++) {
				AnimationProblem problem = t22819_l[t22821_i];
				{
					json.writeStartObject();
					json.writeString("code", AnimateCommand.codeName(problem.code));
					json.writeString("codeName", problem.codeName);
					json.writeString("severity", (problem.severity == 0) ? "error" : "warning");
					json.writeString("message", problem.message);
					json.writeNumberStringInt("line", problem.line);
					json.writeNumberStringInt("column", problem.column);
					json.writeNumberStringInt("length", problem.length);
					AnimateCommand.nullableString(json, "path", problem.path);
					AnimateCommand.nullableString(json, "suggestion", problem.suggestion);
					json.writeEndObject();
				}
			}
			json.writeEndArray();
		} finally {
			json.dispose();
		}
		int t22826_p = buffer.writtenSpan;
		Int32List t22823_a = buffer.Buffer;
		int t22824_o = t22826_p ~/ 67108864;
		int t22825_n = t22826_p % 67108864;
		return Utf8Encoding.uTF8.getStringByteSpan(t22823_a, t22824_o, t22825_n);
	}

	static String resolvedJson(DiagramAnimation animation) {
		ArrayBufferWriter buffer = ArrayBufferWriter.ofInt(4096);
		Utf8JsonWriter json = Utf8JsonWriter.ofArrayBufferWriterJsonWriterOptions(buffer, AnimateCommand.JsonOptions);
		try {
			json.writeStartObject();
			json.writeNumberStringDouble("duration", AnimateCommand.seconds(animation.duration));
			json.writeBoolean("loop", animation.loop);
			json.writeNumberStringDouble("hold", AnimateCommand.seconds(animation.hold));
			json.writeNumberStringDouble("intro", AnimateCommand.seconds(animation.intro));
			AnimateCommand.writeSteps(json, animation);
			if (animation.endings.length > 0) {
				json.writeStartArrayString("endings");
				List<AnimationEnding> t22827_l = animation.endings;
				int t22828_n = t22827_l.length;
				for (int t22829_i = 0; t22829_i < t22828_n; t22829_i++) {
					AnimationEnding ending = t22827_l[t22829_i];
					{
						json.writeStartObject();
						json.writeString("name", ending.name);
						int? t22830_p;
						AnimateCommand.nullableString(json, "as", ((t22830_p = ending.role) != null) ? AnimateCommand.roleName(t22830_p!) : null);
						json.writeNumberStringDouble("begin", AnimateCommand.seconds(ending.begin));
						json.writeNumberStringDouble("duration", AnimateCommand.seconds(ending.animation.duration));
						json.writeNumberStringDouble("intro", AnimateCommand.seconds(ending.animation.intro));
						AnimateCommand.writeSteps(json, ending.animation);
						json.writeEndObject();
					}
				}
				json.writeEndArray();
			}
			json.writeEndObject();
		} finally {
			json.dispose();
		}
		int t22835_p = buffer.writtenSpan;
		Int32List t22832_a = buffer.Buffer;
		int t22833_o = t22835_p ~/ 67108864;
		int t22834_n = t22835_p % 67108864;
		return Utf8Encoding.uTF8.getStringByteSpan(t22832_a, t22833_o, t22834_n);
	}

	static void writeSteps(Utf8JsonWriter json, DiagramAnimation animation) {
		json.writeStartArrayString("steps");
		List<AnimationStep> t22836_l = animation.steps;
		int t22837_n = t22836_l.length;
		for (int t22838_i = 0; t22838_i < t22837_n; t22838_i++) {
			AnimationStep step = t22836_l[t22838_i];
			{
				json.writeStartObject();
				json.writeNumberStringDouble("begin", AnimateCommand.seconds(step.begin));
				json.writeNumberStringDouble("end", AnimateCommand.seconds(step.end));
				json.writeString("label", step.label);
				AnimateCommand.nullableString(json, "from", step.from);
				AnimateCommand.nullableString(json, "to", step.to);
				json.writeEndObject();
			}
		}
		json.writeEndArray();
		json.writeStartArrayString("tracks");
		List<AnimationTrack> t22839_l = animation.tracks;
		int t22840_n = t22839_l.length;
		for (int t22841_i = 0; t22841_i < t22840_n; t22841_i++) {
			AnimationTrack track = t22839_l[t22841_i];
			{
				AnimateCommand.writeTrack(json, track);
			}
		}
		json.writeEndArray();
	}

	static void writeTrack(Utf8JsonWriter json, AnimationTrack track) {
		json.writeStartObject();
		AnimateCommand.nullableString(json, "id", track.id);
		json.writeString("target", track.target);
		json.writeStartArrayString("elements");
		List<AnimationElement> t22842_l = track.elements;
		int t22843_n = t22842_l.length;
		for (int t22844_i = 0; t22844_i < t22843_n; t22844_i++) {
			AnimationElement element = t22842_l[t22844_i];
			{
				json.writeStringValue(element.id);
			}
		}
		json.writeEndArray();
		if (track.reversed.length > 0) {
			json.writeStartArrayString("reversed");
			List<AnimationElement> t22845_l = track.reversed;
			int t22846_n = t22845_l.length;
			for (int t22847_i = 0; t22847_i < t22846_n; t22847_i++) {
				AnimationElement element = t22845_l[t22847_i];
				{
					json.writeStringValue(element.id);
				}
			}
			json.writeEndArray();
		}
		json.writeString("property", AnimateCommand.propertyName(track.property));
		json.writeNumberStringDouble("begin", AnimateCommand.seconds(track.begin));
		json.writeNumberStringDouble("end", AnimateCommand.seconds(track.end));
		AnimationTravel? travel = null;
		if ((travel = track.travel) != null) {
			json.writeStartObjectString("travel");
			json.writeNumberStringDouble("begin", AnimateCommand.seconds(travel!.begin));
			json.writeNumberStringDouble("dur", AnimateCommand.seconds(travel!.duration));
			AnimateCommand.ease(json, travel!.ease);
			AnimationDot? dot = null;
			if ((dot = travel!.dot) != null) {
				json.writeStartObjectString("dot");
				json.writeNumberStringDouble("r", dot!.radius);
				AnimateCommand.nullableString(json, "fill", dot!.fill);
				json.writeEndObject();
			} else {
				json.writeNull("dot");
			}
			AnimationHighlight? highlight = null;
			if ((highlight = travel!.highlight) != null) {
				json.writeStartObjectString("highlight");
				json.writeNumberStringDouble("width", highlight!.width);
				json.writeNumberStringDouble("opacity", highlight!.opacity);
				json.writeNumberStringDouble("until", AnimateCommand.seconds(highlight!.until));
				json.writeEndObject();
			} else {
				json.writeNull("highlight");
			}
			AnimateCommand.token(json, "token", travel!.token);
			AnimateCommand.token(json, "becomes", travel!.becomes);
			json.writeString("ends", AnimateCommand.endName(travel!.ends));
			int? t22851_p;
			AnimateCommand.nullableString(json, "stream", ((t22851_p = travel!.stream) != null) ? AnimateCommand.streamName(t22851_p!) : null);
			int? t22852_p;
			AnimateCommand.nullableString(json, "link", ((t22852_p = travel!.link) != null) ? AnimateCommand.linkName(t22852_p!) : null);
			json.writeEndObject();
		} else {
			json.writeStartArrayString("keys");
			for (int i = 0; i < track.keyframes.length; i++) {
				AnimationKeyframe key = track.keyframes[i];
				json.writeStartObject();
				json.writeNumberStringDouble("t", AnimateCommand.seconds(key.at));
				json.writePropertyName("v");
				AnimateCommand.value(json, key.value);
				if (i > 0) {
					AnimateCommand.ease(json, key.ease);
				}
				json.writeEndObject();
			}
			json.writeEndArray();
		}
		json.writeEndObject();
	}

	static void value(Utf8JsonWriter json, AnimationValue value) {
		AnimationNumber? number = null;
		AnimationPoint? point = null;
		AnimationColor? color = null;
		AnimationDash? dash = null;
		AnimationRoleValue? role = null;
		AnimationBadge? badge = null;
		AnimationCount? count = null;
		AnimationMeter? meter = null;
		AnimationFocus? focus = null;
		AnimationNote? note = null;
		AnimationColumn? column = null;
		AnimationText? text = null;
		AnimationDate? date = null;
		AnimationValue t22853_s = value;
		if ((number = t22853_s is AnimationNumber ? t22853_s as AnimationNumber : null) != null) {
			json.writeNumberValueDouble(number!.value);
		} else if ((point = t22853_s is AnimationPoint ? t22853_s as AnimationPoint : null) != null) {
			json.writeStartArray();
			json.writeNumberValueDouble(point!.x);
			json.writeNumberValueDouble(point!.y);
			json.writeEndArray();
		} else if ((color = t22853_s is AnimationColor ? t22853_s as AnimationColor : null) != null) {
			json.writeStringValue(color!.value);
		} else if ((dash = t22853_s is AnimationDash ? t22853_s as AnimationDash : null) != null) {
			json.writeStartObject();
			json.writeStartArrayString("pattern");
			List<double> t22854_l = dash!.pattern;
			int t22855_n = t22854_l.length;
			for (int t22856_i = 0; t22856_i < t22855_n; t22856_i++) {
				double length = t22854_l[t22856_i];
				{
					json.writeNumberValueDouble(length);
				}
			}
			json.writeEndArray();
			json.writeNumberStringDouble("offset", dash!.offset);
			json.writeEndObject();
		} else if (t22853_s is AnimationNone) {
			json.writeNullValue();
		} else if (t22853_s is AnimationOn) {
			json.writeBooleanValue(true);
		} else if ((role = t22853_s is AnimationRoleValue ? t22853_s as AnimationRoleValue : null) != null) {
			json.writeStringValue(AnimateCommand.roleName(role!.role));
		} else if ((badge = t22853_s is AnimationBadge ? t22853_s as AnimationBadge : null) != null) {
			json.writeStartObject();
			json.writeString("text", badge!.text);
			AnimateCommand.role(json, badge!.role);
			json.writeEndObject();
		} else if ((count = t22853_s is AnimationCount ? t22853_s as AnimationCount : null) != null) {
			json.writeStartObject();
			json.writeNumberStringDouble("value", count!.value);
			json.writeString("unit", count!.unit);
			AnimateCommand.role(json, count!.role);
			json.writeEndObject();
		} else if ((meter = t22853_s is AnimationMeter ? t22853_s as AnimationMeter : null) != null) {
			json.writeStartObject();
			json.writeNumberStringInt("value", meter!.value);
			json.writeNumberStringInt("slots", meter!.slots);
			json.writeEndObject();
		} else if ((focus = t22853_s is AnimationFocus ? t22853_s as AnimationFocus : null) != null) {
			json.writeStringValue(focus!.close ? "close" : "on");
		} else if ((note = t22853_s is AnimationNote ? t22853_s as AnimationNote : null) != null) {
			json.writeStartObject();
			json.writeString("text", note!.text);
			AnimateCommand.role(json, note!.role);
			json.writeEndObject();
		} else if ((column = t22853_s is AnimationColumn ? t22853_s as AnimationColumn : null) != null) {
			json.writeStringValue(column!.column);
		} else if ((text = t22853_s is AnimationText ? t22853_s as AnimationText : null) != null) {
			json.writeStringValue(text!.text);
		} else if ((date = t22853_s is AnimationDate ? t22853_s as AnimationDate : null) != null) {
			String? written = null;
			if ((written = AnimateCommand.dateText(date!.time)) != null) {
				json.writeStringValue(written!);
			} else {
				json.writeNullValue();
			}
		}
	}

	static String? dateText(double time) {
		if (!((time >= ((-62135596800000).toDouble())) && (time <= (253402300799999.toDouble())))) {
			return null;
		}
		double day = (time / 86400000.0).floorToDouble();
		int milliseconds = (time.floorToDouble() - (day * 86400000.0)).toInt();
		int days = (day.toInt()) + 719468;
		int era = ((days >= 0) ? days : (days - 146096)) ~/ 146097;
		int dayOfEra = days - (era * 146097);
		int yearOfEra = (((dayOfEra - (dayOfEra ~/ 1460)) + (dayOfEra ~/ 36524)) - (dayOfEra ~/ 146096)) ~/ 365;
		int dayOfYear = dayOfEra - (((365 * yearOfEra) + (yearOfEra ~/ 4)) - (yearOfEra ~/ 100));
		int monthFromMarch = ((5 * dayOfYear) + 2) ~/ 153;
		int dayOfMonth = (dayOfYear - (((153 * monthFromMarch) + 2) ~/ 5)) + 1;
		int month = (monthFromMarch < 10) ? (monthFromMarch + 3) : (monthFromMarch - 9);
		int year = (yearOfEra + (era * 400)) + ((month <= 2) ? 1 : 0);
		return "${AnimateCommand.digits(year, 4)}-${AnimateCommand.digits(month, 2)}-${AnimateCommand.digits(dayOfMonth, 2)}T${AnimateCommand.digits(milliseconds ~/ 3600000, 2)}:${AnimateCommand.digits((milliseconds ~/ 60000).remainder(60), 2)}:${AnimateCommand.digits((milliseconds ~/ 1000).remainder(60), 2)}.${AnimateCommand.digits(milliseconds.remainder(1000), 3)}";
	}

	static String digits(int value, int width) {
		String digits = value.toString();
		while (digits.length < width) {
			digits = "0${digits}";
		}
		return digits;
	}

	static void ease(Utf8JsonWriter json, AnimationEase ease) {
		json.writeStartArrayString("ease");
		json.writeNumberValueDouble(ease.x1);
		json.writeNumberValueDouble(ease.y1);
		json.writeNumberValueDouble(ease.x2);
		json.writeNumberValueDouble(ease.y2);
		json.writeEndArray();
	}

	static String codeName(int code) {
		return (code == 1) ? "UnknownTarget" : ((code == 2) ? "UnknownReference" : ((code == 3) ? "ReferenceCycle" : ((code == 4) ? "PropertyNotApplicable" : ((code == 5) ? "InvalidValue" : ((code == 6) ? "OptionNotApplicable" : ((code == 7) ? "OverlappingTracks" : "LimitExceeded"))))));
	}

	static String propertyName(int property) {
		return (property == 0) ? "opacity" : ((property == 1) ? "translate" : ((property == 2) ? "scale" : ((property == 3) ? "fill" : ((property == 4) ? "stroke" : ((property == 5) ? "stroke-width" : ((property == 6) ? "dash" : ((property == 8) ? "role" : ((property == 9) ? "badge" : ((property == 10) ? "count" : ((property == 11) ? "meter" : ((property == 12) ? "focus" : ((property == 13) ? "callout" : ((property == 14) ? "group" : ((property == 15) ? "because" : ((property == 16) ? "cut" : ((property == 17) ? "ghost" : ((property == 18) ? "replicas" : ((property == 19) ? "note" : ((property == 20) ? "sweep" : ((property == 21) ? "move" : ((property == 22) ? "value" : "travel")))))))))))))))))))));
	}

	static String roleName(int role) {
		return (role == 0) ? "ok" : ((role == 1) ? "fail" : ((role == 2) ? "warn" : "info"));
	}

	static String endName(int end) {
		return (end == 0) ? "arrives" : ((end == 1) ? "lost" : "stall");
	}

	static String streamName(int rate) {
		return (rate == 0) ? "trickle" : ((rate == 1) ? "steady" : "busy");
	}

	static String linkName(int change) {
		return (change == 0) ? "draw" : "erase";
	}

	static void role(Utf8JsonWriter json, int? role) {
		if (role != null) {
			json.writeString("as", AnimateCommand.roleName(role!));
		} else {
			json.writeNull("as");
		}
	}

	static void nullableString(Utf8JsonWriter json, String name, String? value) {
		if (value == null) {
			json.writeNull(name);
		} else {
			json.writeString(name, value!);
		}
	}

	static void token(Utf8JsonWriter json, String name, AnimationToken? token) {
		if (token == null) {
			json.writeNull(name);
			return;
		}
		json.writeStartObjectString(name);
		json.writeString("text", token!.text);
		int? t22858_p;
		AnimateCommand.nullableString(json, "as", ((t22858_p = token!.role) != null) ? AnimateCommand.roleName(t22858_p!) : null);
		json.writeEndObject();
	}

	static double seconds(TimeSpan time) {
		return (time.ticks.toDouble()) / 10000000.0;
	}
}
