// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttDb {
	static final List<String?> TagNames = GanttDb.buildTagNames();
	final List<GanttDbTask> _tasks = <GanttDbTask>[];
	final Map<String, int> _positions = <String, int>{};
	final List<String> _sections = <String>[];
	final List<String> _excludes = <String>[];
	final List<String> _includes = <String>[];
	final Map<String, String> _links = <String, String>{};
	late final String _dateFormat;
	bool _inclusiveEndDates = false;
	int _weekendStart = 0;
	double _now = 0.0;
	int _taskCount = 0;
	late final String title;

	GanttDb(GanttDocument document, double now) {
		this._now = now;
		this._dateFormat = document.dateFormat ?? "";
		this._inclusiveEndDates = document.inclusiveEndDates;
		this._weekendStart = document.weekendStart ?? 6;
		String title = document.diagramTitle ?? (document.title ?? "");
		int t11647_p = StateLexer.trimStart(chars(title), 0, title.length);
		Uint16List t11644_a = chars(title);
		int t11645_o = t11647_p ~/ 67108864;
		int t11646_n = t11647_p % 67108864;
		this.title = String.fromCharCodes(t11644_a, t11645_o, t11645_o + t11646_n);
		List<String> t11648_l = document.excludes;
		int t11649_n = t11648_l.length;
		for (int t11650_i = 0; t11650_i < t11649_n; t11650_i++) {
			String excludes = t11648_l[t11650_i];
			{
				GanttDb.mergeTokens(this._excludes, excludes);
			}
		}
		List<String> t11651_l = document.includes;
		int t11652_n = t11651_l.length;
		for (int t11653_i = 0; t11653_i < t11652_n; t11653_i++) {
			String includes = t11651_l[t11653_i];
			{
				GanttDb.mergeTokens(this._includes, includes);
			}
		}
		String section = "";
		String? lastId = null;
		Int32List order = Int32List(1);
		order[0] = 0;
		List<GanttStatement> t11654_l = document.statements;
		int t11655_n = t11654_l.length;
		for (int t11656_i = 0; t11656_i < t11655_n; t11656_i++) {
			GanttStatement statement = t11654_l[t11656_i];
			{
				GanttSection? s = null;
				GanttTask? task = null;
				GanttClick? click = null;
				GanttStatement t11657_s = statement;
				if ((s = t11657_s is GanttSection ? t11657_s as GanttSection : null) != null) {
					section = s!.name;
					this._sections.add(s!.name);
				} else if ((task = t11657_s is GanttTask ? t11657_s as GanttTask : null) != null) {
					lastId = this.addTask(section, task!, lastId, order);
				} else if ((click = t11657_s is GanttClick ? t11657_s as GanttClick : null) != null) {
					this.click(click!);
				}
			}
		}
	}

	static List<String?> buildTagNames() {
		return <String?>["active", "done", "crit", "milestone", "vert"];
	}

	List<String> get sections {
		return this._sections;
	}

	List<GanttDbTask> get tasks {
		return this._tasks;
	}

	List<String> get excludes {
		return this._excludes;
	}

	List<String> get includes {
		return this._includes;
	}

	Map<String, String> get links {
		return this._links;
	}

	static GanttDb resolve(GanttDocument document, double now) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		GanttDb db = GanttDb(document, now);
		bool allProcessed = db.compileTasks();
		for (int i = 0; (!allProcessed) && (i < 10); i++) {
			allProcessed = db.compileTasks();
		}
		return db;
	}

	static GanttDb resolveOrRefuse(GanttDocument document, double now) {
		try {
			return GanttDb.resolve(document, now);
		} catch (t11658_e) {
			if (t11658_e is GanttScriptException) {
				GanttScriptException e = t11658_e;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
			} else {
				rethrow;
			}
		}
	}

	static void mergeTokens(List<String> existing, String text) {
		String lower = InvariantCase.toLowerInvariantString(text);
		int at = 0;
		while (at < lower.length) {
			while ((at < lower.length) && ((lower.codeUnitAt(at) == 44) || PreambleParser.isSpace(lower.codeUnitAt(at)))) {
				at++;
			}
			int end = at;
			while (((end < lower.length) && (lower.codeUnitAt(end) != 44)) && (!PreambleParser.isSpace(lower.codeUnitAt(end)))) {
				end++;
			}
			if (end > at) {
				String token = lower.substring(at, end);
				if (!existing.contains(token)) {
					existing.add(token);
				}
			}
			at = end;
		}
	}

	String? addTask(String section, GanttTask statement, String? lastId, Int32List order) {
		List<String> items = List.of(statement.data.split(String.fromCharCode(44)).cast<String>());
		GanttDbTask task = GanttDbTask(section, statement.name);
		task.previousTaskId = lastId;
		bool found = true;
		while (found) {
			found = false;
			List<String?> t11659_a = GanttDb.TagNames;
			int t11660_o = 0;
			int t11661_n = GanttDb.TagNames.length;
			for (int t11662_i = 0; t11662_i < t11661_n; t11662_i++) {
				String tag = t11659_a[t11660_o + t11662_i]!;
				{
					if (items.length == 0) {
						throw GanttScriptException("Cannot read properties of undefined (reading 'match')");
					}
					int t11666_p = StateLexer.trim(chars(items[0]), 0, items[0].length);
					Uint16List t11663_a = chars(items[0]);
					int t11664_o = t11666_p ~/ 67108864;
					int t11665_n = t11666_p % 67108864;
					if (CharSpan.sequenceEqual(t11663_a, t11664_o, t11665_n, chars(tag), 0, tag.length)) {
						task.setTag(tag);
						items.removeAt(0);
						found = true;
					}
				}
			}
		}
		for (int i = 0; i < items.length; i++) {
			int t11670_p = StateLexer.trim(chars(items[i]), 0, items[i].length);
			Uint16List t11667_a = chars(items[i]);
			int t11668_o = t11670_p ~/ 67108864;
			int t11669_n = t11670_p % 67108864;
			items[i] = String.fromCharCodes(t11667_a, t11668_o, t11668_o + t11669_n);
		}
		int t11671_s = items.length;
		if (t11671_s == 1) {
			task.id = this.nextId();
			task.startKind = 1;
			task.endData = items[0];
		} else if (t11671_s == 2) {
			task.id = this.nextId();
			task.startKind = 2;
			task.startData = items[0];
			task.endData = items[1];
		} else if (t11671_s == 3) {
			task.id = items[0];
			task.startKind = 2;
			task.startData = items[1];
			task.endData = items[2];
		}
		if (task.vert) {
			task.order = -1;
		} else {
			task.order = order[0]++;
		}
		this._tasks.add(task);
		String key = task.id ?? "undefined";
		if (key != "__proto__") {
			this._positions[key] = this._tasks.length - 1;
		}
		return task.id;
	}

	String nextId() {
		this._taskCount++;
		return "task${JsNumber.toString_(this._taskCount.toDouble())}";
	}

	void click(GanttClick click) {
		if (click.callback != null) {
			this.addClass(click.ids, "clickable");
		}
		String? href = null;
		if ((href = click.href) != null) {
			List<String?> t11673_a = click.ids.split(String.fromCharCode(44));
			int t11674_o = 0;
			int t11675_n = t11673_a.length;
			for (int t11676_i = 0; t11676_i < t11675_n; t11676_i++) {
				String id = t11673_a[t11674_o + t11676_i]!;
				{
					if (this.findTask(id) != null) {
						this._links[id] = href!;
					}
				}
			}
			this.addClass(click.ids, "clickable");
		}
	}

	void addClass(String ids, String className) {
		List<String?> t11677_a = ids.split(String.fromCharCode(44));
		int t11678_o = 0;
		int t11679_n = t11677_a.length;
		for (int t11680_i = 0; t11680_i < t11679_n; t11680_i++) {
			String id = t11677_a[t11678_o + t11680_i]!;
			{
				GanttDbTask? task = this.findTask(id);
				if (task != null) {
					task!.classes.add(className);
				}
			}
		}
	}

	GanttDbTask? findTask(String? id) {
		Int32List position = Int32List(1);
		return (dictionaryTryGetValue<String, int>(this._positions, id ?? "undefined", position, 0)) ? this._tasks[position[0]] : null;
	}

	bool compileTasks() {
		bool allProcessed = true;
		List<GanttDbTask> t11681_l = this._tasks;
		int t11682_n = t11681_l.length;
		for (int t11683_i = 0; t11683_i < t11682_n; t11683_i++) {
			GanttDbTask task = t11681_l[t11683_i];
			{
				this.compileTask(task);
				allProcessed = allProcessed && task.processed;
			}
		}
		return allProcessed;
	}

	void compileTask(GanttDbTask task) {
		int t11684_s = task.startKind;
		if (t11684_s == 1) {
			GanttDbTask previous = this.findTask(task.previousTaskId) ?? (throw GanttScriptException("Cannot read properties of undefined (reading 'endTime')"));
			task.startTime = previous.endTime;
		} else if (t11684_s == 2) {
			double? t11685_p;
			if ((t11685_p = this.startDate(task.startData!)) != null) {
				task.startTime = t11685_p!;
			}
		} else {
			throw GanttScriptException("Cannot read properties of undefined (reading 'type')");
		}
		double? t11686_p;
		if ((t11686_p = task.startTime) != null) {
			task.endTime = this.endDate(t11686_p!, task.endData!);
			if (task.endTime != null) {
				task.processed = true;
				task.manualEndTime = !GanttDayjs.parseStrict(task.endData!, "YYYY-MM-DD", this._now).isNaN;
				this.checkTaskDates(task);
			}
		}
	}

	double? startDate(String text) {
		int t11690_p = StateLexer.trim(chars(text), 0, text.length);
		Uint16List t11687_a = chars(text);
		int t11688_o = t11690_p ~/ 67108864;
		int t11689_n = t11690_p % 67108864;
		String str = String.fromCharCodes(t11687_a, t11688_o, t11688_o + t11689_n);
		int t11694_p = StateLexer.trim(chars(this._dateFormat), 0, this._dateFormat.length);
		Uint16List t11691_a = chars(this._dateFormat);
		int t11692_o = t11694_p ~/ 67108864;
		int t11693_n = t11694_p % 67108864;
		String format = String.fromCharCodes(t11691_a, t11692_o, t11692_o + t11693_n);
		if ((((format == "x") || (format == "X")) && (str.length > 0)) && (CharSpan.indexOfAnyExceptInRange(chars(str), 0, str.length, 48, 57) < 0)) {
			return JsDate.timeClip(JsDate.toNumber(chars(str), 0, str.length));
		}
		List<String>? afterIds = null;
		if ((afterIds = GanttDb.references(str, "after")) != null) {
			GanttDbTask? latest = null;
			List<String> t11696_l = afterIds!;
			int t11697_n = t11696_l.length;
			for (int t11698_i = 0; t11698_i < t11697_n; t11698_i++) {
				String id = t11696_l[t11698_i];
				{
					GanttDbTask? task = this.findTask(id);
					if (task == null) {
						continue;
					}
					if ((latest == null) || GanttDb.greater(task!.endTime, latest!.endTime)) {
						latest = task!;
					}
				}
			}
			return (latest != null) ? latest!.endTime : this.today();
		}
		double date = GanttDayjs.parseStrict(str, format, this._now);
		if (!date.isNaN) {
			return date;
		}
		double parsed = JsDate.parse(chars(str), 0, str.length);
		if ((parsed.isNaN || (JsDate.year(parsed) < (-10000.0))) || (JsDate.year(parsed) > 10000.0)) {
			throw GanttScriptException("Invalid date:${str}");
		}
		return parsed;
	}

	double? endDate(double previous, String text) {
		int t11702_p = StateLexer.trim(chars(text), 0, text.length);
		Uint16List t11699_a = chars(text);
		int t11700_o = t11702_p ~/ 67108864;
		int t11701_n = t11702_p % 67108864;
		String str = String.fromCharCodes(t11699_a, t11700_o, t11700_o + t11701_n);
		List<String>? untilIds = null;
		if ((untilIds = GanttDb.references(str, "until")) != null) {
			GanttDbTask? earliest = null;
			List<String> t11704_l = untilIds!;
			int t11705_n = t11704_l.length;
			for (int t11706_i = 0; t11706_i < t11705_n; t11706_i++) {
				String id = t11704_l[t11706_i];
				{
					GanttDbTask? task = this.findTask(id);
					if (task == null) {
						continue;
					}
					if ((earliest == null) || GanttDb.greater(earliest!.startTime, task!.startTime)) {
						earliest = task!;
					}
				}
			}
			return (earliest != null) ? earliest!.startTime : this.today();
		}
		int t11710_p = StateLexer.trim(chars(this._dateFormat), 0, this._dateFormat.length);
		Uint16List t11707_a = chars(this._dateFormat);
		int t11708_o = t11710_p ~/ 67108864;
		int t11709_n = t11710_p % 67108864;
		double date = GanttDayjs.parseStrict(str, String.fromCharCodes(t11707_a, t11708_o, t11708_o + t11709_n), this._now);
		if (!date.isNaN) {
			return this._inclusiveEndDates ? GanttDayjs.add(date, 1.0, "d") : date;
		}
		double end = previous;
		(double, String)? t11711_p;
		if ((t11711_p = GanttDb.parseDuration(str)) != null) {
			double next = GanttDayjs.add(end, t11711_p!.$1, t11711_p!.$2);
			if (!next.isNaN) {
				end = next;
			}
		}
		return end;
	}

	static bool greater(double? a, double? b) {
		return ((a != null) && (b != null)) && (a! > b!);
	}

	double today() {
		return JsDate.makeDate(JsDate.day(this._now), 0.0);
	}

	static List<String>? references(String text, String keyword) {
		if (!text.startsWith(keyword)) {
			return null;
		}
		int at = keyword.length;
		int spaceEnd = at;
		while ((spaceEnd < text.length) && PreambleParser.isSpace(text.codeUnitAt(spaceEnd))) {
			spaceEnd++;
		}
		if (spaceEnd == at) {
			return null;
		}
		List<String> ids = <String>[];
		if (!GanttDb.isIdChar(text, spaceEnd)) {
			return CharSpan.containsCharSpanChar(chars(text), at + 1, (spaceEnd - at) - 1, 32) ? ids : null;
		}
		int end = spaceEnd;
		while (GanttDb.isIdChar(text, end)) {
			end++;
		}
		List<String?> t11712_a = text.substring(spaceEnd, end).split(String.fromCharCode(32));
		int t11713_o = 0;
		int t11714_n = t11712_a.length;
		for (int t11715_i = 0; t11715_i < t11714_n; t11715_i++) {
			String id = t11712_a[t11713_o + t11715_i]!;
			{
				if (id.length > 0) {
					ids.add(id);
				}
			}
		}
		return ids;
	}

	static bool isIdChar(String text, int at) {
		int t11716_p = 0;
		return (at < text.length) && (CharIsAscii.isAsciiLetterOrDigit(text.codeUnitAt(at)) || ((((t11716_p = text.codeUnitAt(at)) == 95) || (t11716_p == 45)) || (t11716_p == 32)));
	}

	static (double, String)? parseDuration(String text) {
		int str_p = StateLexer.trim(chars(text), 0, text.length);
		Uint16List str_a = chars(text);
		int str_o = str_p ~/ 67108864;
		int str_n = str_p % 67108864;
		int at = 0;
		while ((at < str_n) && CharIsAscii.isAsciiDigit(str_a[str_o + at])) {
			at++;
		}
		if (at == 0) {
			return null;
		}
		if ((((at + 1) < str_n) && (str_a[str_o + at] == 46)) && CharIsAscii.isAsciiDigit(str_a[str_o + (at + 1)])) {
			at++;
			while ((at < str_n) && CharIsAscii.isAsciiDigit(str_a[str_o + at])) {
				at++;
			}
		}
		Uint16List unit_a = str_a;
		int unit_o = str_o + at;
		int unit_n = str_n - at;
		if (!(((((((CharSpan.isText(unit_a, unit_o, unit_n, "M") || CharSpan.isText(unit_a, unit_o, unit_n, "d")) || CharSpan.isText(unit_a, unit_o, unit_n, "h")) || CharSpan.isText(unit_a, unit_o, unit_n, "m")) || CharSpan.isText(unit_a, unit_o, unit_n, "s")) || CharSpan.isText(unit_a, unit_o, unit_n, "w")) || CharSpan.isText(unit_a, unit_o, unit_n, "y")) || CharSpan.isText(unit_a, unit_o, unit_n, "ms"))) {
			return null;
		}
		return (JsDate.toNumber(str_a, str_o, at), String.fromCharCodes(unit_a, unit_o, unit_o + unit_n));
	}

	void checkTaskDates(GanttDbTask task) {
		if ((this._excludes.length == 0) || task.manualEndTime) {
			return;
		}
		double start = GanttDayjs.add(task.startTime!, 1.0, "d");
		double end = task.endTime!;
		bool invalid = false;
		double? renderEnd = null;
		double maxEnd = GanttDayjs.add(end, 10000.0, "d");
		while (start <= end) {
			if (!invalid) {
				renderEnd = end;
			}
			invalid = this.isInvalidDate(start);
			if (invalid) {
				end = GanttDayjs.add(end, 1.0, "d");
				if (end > maxEnd) {
					throw GanttScriptException("Failed to find a valid date that was not excluded by `excludes` after 10,000 iterations.");
				}
			}
			start = GanttDayjs.add(start, 1.0, "d");
		}
		task.endTime = end;
		task.renderEndTime = renderEnd;
	}

	bool isInvalidDate(double date) {
		int t11720_p = StateLexer.trim(chars(this._dateFormat), 0, this._dateFormat.length);
		Uint16List t11717_a = chars(this._dateFormat);
		int t11718_o = t11720_p ~/ 67108864;
		int t11719_n = t11720_p % 67108864;
		String formatted = GanttDayjs.format(date, String.fromCharCodes(t11717_a, t11718_o, t11718_o + t11719_n));
		String dateOnly = GanttDayjs.format(date, "YYYY-MM-DD");
		if (this._includes.contains(formatted) || this._includes.contains(dateOnly)) {
			return false;
		}
		double weekday = GanttDayjs.isoWeekday(date);
		int weekendStart = (this._weekendStart == 5) ? 5 : 6;
		if (this._excludes.contains("weekends") && ((weekday == (weekendStart.toDouble())) || (weekday == ((weekendStart + 1).toDouble())))) {
			return true;
		}
		if (this._excludes.contains(InvariantCase.toLowerInvariantString(GanttDayjs.format(date, "dddd")))) {
			return true;
		}
		return this._excludes.contains(formatted) || this._excludes.contains(dateOnly);
	}
}
