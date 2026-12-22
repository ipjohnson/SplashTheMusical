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
		String? t21863_p;
		bool fromStdin = ((t21863_p = options!.input) == null) || (t21863_p == "-");
		String source = fromStdin ? host.readStdin() : host.readText(options!.input!);
		String name = fromStdin ? "<stdin>" : options!.input!;
		Mermaid mermaid = Mermaid(null, null, null, null, null, null, null, null, null, null);
		List<MermaidDocument?> document = List<MermaidDocument?>.filled(1, null);
		List<List<MermaidDiagnostic>?> diagnostics = List<List<MermaidDiagnostic>?>.filled(1, null);
		bool parsed = mermaid.tryParse(chars(source), 0, source.length, document, diagnostics, null, CancellationToken());
		List<MermaidDiagnostic> t21864_l = diagnostics[0]!;
		int t21865_n = t21864_l.length;
		for (int t21866_i = 0; t21866_i < t21865_n; t21866_i++) {
			MermaidDiagnostic diagnostic = t21864_l[t21866_i];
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
		List<AnimationProblem> t21867_l = problems;
		int t21868_n = t21867_l.length;
		for (int t21869_i = 0; t21869_i < t21868_n; t21869_i++) {
			AnimationProblem problem = t21867_l[t21869_i];
			{
				if (problem.severity == 0) {
					return 1;
				}
			}
		}
		return 0;
	}

	static void writeProblems(IStmHost host, bool toStdout, String name, List<AnimationProblem> problems) {
		List<AnimationProblem> t21870_l = problems;
		int t21871_n = t21870_l.length;
		for (int t21872_i = 0; t21872_i < t21871_n; t21872_i++) {
			AnimationProblem problem = t21870_l[t21872_i];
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
			List<AnimationProblem> t21873_l = problems;
			int t21874_n = t21873_l.length;
			for (int t21875_i = 0; t21875_i < t21874_n; t21875_i++) {
				AnimationProblem problem = t21873_l[t21875_i];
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
		int t21880_p = buffer.writtenSpan;
		Int32List t21877_a = buffer.Buffer;
		int t21878_o = t21880_p ~/ 67108864;
		int t21879_n = t21880_p % 67108864;
		return Utf8Encoding.uTF8.getStringByteSpan(t21877_a, t21878_o, t21879_n);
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
				List<AnimationEnding> t21881_l = animation.endings;
				int t21882_n = t21881_l.length;
				for (int t21883_i = 0; t21883_i < t21882_n; t21883_i++) {
					AnimationEnding ending = t21881_l[t21883_i];
					{
						json.writeStartObject();
						json.writeString("name", ending.name);
						int? t21884_p;
						AnimateCommand.nullableString(json, "as", ((t21884_p = ending.role) != null) ? AnimateCommand.roleName(t21884_p!) : null);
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
		int t21889_p = buffer.writtenSpan;
		Int32List t21886_a = buffer.Buffer;
		int t21887_o = t21889_p ~/ 67108864;
		int t21888_n = t21889_p % 67108864;
		return Utf8Encoding.uTF8.getStringByteSpan(t21886_a, t21887_o, t21888_n);
	}

	static void writeSteps(Utf8JsonWriter json, DiagramAnimation animation) {
		json.writeStartArrayString("steps");
		List<AnimationStep> t21890_l = animation.steps;
		int t21891_n = t21890_l.length;
		for (int t21892_i = 0; t21892_i < t21891_n; t21892_i++) {
			AnimationStep step = t21890_l[t21892_i];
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
		List<AnimationTrack> t21893_l = animation.tracks;
		int t21894_n = t21893_l.length;
		for (int t21895_i = 0; t21895_i < t21894_n; t21895_i++) {
			AnimationTrack track = t21893_l[t21895_i];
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
		List<AnimationElement> t21896_l = track.elements;
		int t21897_n = t21896_l.length;
		for (int t21898_i = 0; t21898_i < t21897_n; t21898_i++) {
			AnimationElement element = t21896_l[t21898_i];
			{
				json.writeStringValue(element.id);
			}
		}
		json.writeEndArray();
		if (track.reversed.length > 0) {
			json.writeStartArrayString("reversed");
			List<AnimationElement> t21899_l = track.reversed;
			int t21900_n = t21899_l.length;
			for (int t21901_i = 0; t21901_i < t21900_n; t21901_i++) {
				AnimationElement element = t21899_l[t21901_i];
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
			int? t21905_p;
			AnimateCommand.nullableString(json, "stream", ((t21905_p = travel!.stream) != null) ? AnimateCommand.streamName(t21905_p!) : null);
			int? t21906_p;
			AnimateCommand.nullableString(json, "link", ((t21906_p = travel!.link) != null) ? AnimateCommand.linkName(t21906_p!) : null);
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
		AnimationValue t21907_s = value;
		if ((number = t21907_s is AnimationNumber ? t21907_s as AnimationNumber : null) != null) {
			json.writeNumberValueDouble(number!.value);
		} else if ((point = t21907_s is AnimationPoint ? t21907_s as AnimationPoint : null) != null) {
			json.writeStartArray();
			json.writeNumberValueDouble(point!.x);
			json.writeNumberValueDouble(point!.y);
			json.writeEndArray();
		} else if ((color = t21907_s is AnimationColor ? t21907_s as AnimationColor : null) != null) {
			json.writeStringValue(color!.value);
		} else if ((dash = t21907_s is AnimationDash ? t21907_s as AnimationDash : null) != null) {
			json.writeStartObject();
			json.writeStartArrayString("pattern");
			List<double> t21908_l = dash!.pattern;
			int t21909_n = t21908_l.length;
			for (int t21910_i = 0; t21910_i < t21909_n; t21910_i++) {
				double length = t21908_l[t21910_i];
				{
					json.writeNumberValueDouble(length);
				}
			}
			json.writeEndArray();
			json.writeNumberStringDouble("offset", dash!.offset);
			json.writeEndObject();
		} else if (t21907_s is AnimationNone) {
			json.writeNullValue();
		} else if (t21907_s is AnimationOn) {
			json.writeBooleanValue(true);
		} else if ((role = t21907_s is AnimationRoleValue ? t21907_s as AnimationRoleValue : null) != null) {
			json.writeStringValue(AnimateCommand.roleName(role!.role));
		} else if ((badge = t21907_s is AnimationBadge ? t21907_s as AnimationBadge : null) != null) {
			json.writeStartObject();
			json.writeString("text", badge!.text);
			AnimateCommand.role(json, badge!.role);
			json.writeEndObject();
		} else if ((count = t21907_s is AnimationCount ? t21907_s as AnimationCount : null) != null) {
			json.writeStartObject();
			json.writeNumberStringDouble("value", count!.value);
			json.writeString("unit", count!.unit);
			AnimateCommand.role(json, count!.role);
			json.writeEndObject();
		} else if ((meter = t21907_s is AnimationMeter ? t21907_s as AnimationMeter : null) != null) {
			json.writeStartObject();
			json.writeNumberStringInt("value", meter!.value);
			json.writeNumberStringInt("slots", meter!.slots);
			json.writeEndObject();
		} else if ((focus = t21907_s is AnimationFocus ? t21907_s as AnimationFocus : null) != null) {
			json.writeStringValue(focus!.close ? "close" : "on");
		} else if ((note = t21907_s is AnimationNote ? t21907_s as AnimationNote : null) != null) {
			json.writeStartObject();
			json.writeString("text", note!.text);
			AnimateCommand.role(json, note!.role);
			json.writeEndObject();
		} else if ((column = t21907_s is AnimationColumn ? t21907_s as AnimationColumn : null) != null) {
			json.writeStringValue(column!.column);
		} else if ((text = t21907_s is AnimationText ? t21907_s as AnimationText : null) != null) {
			json.writeStringValue(text!.text);
		} else if ((date = t21907_s is AnimationDate ? t21907_s as AnimationDate : null) != null) {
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
		int? t21912_p;
		AnimateCommand.nullableString(json, "as", ((t21912_p = token!.role) != null) ? AnimateCommand.roleName(t21912_p!) : null);
		json.writeEndObject();
	}

	static double seconds(TimeSpan time) {
		return (time.ticks.toDouble()) / 10000000.0;
	}
}
