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
		int t11540_p = StateLexer.trimStart(chars(title), 0, title.length);
		Uint16List t11537_a = chars(title);
		int t11538_o = t11540_p ~/ 67108864;
		int t11539_n = t11540_p % 67108864;
		this.title = String.fromCharCodes(t11537_a, t11538_o, t11538_o + t11539_n);
		List<String> t11541_l = document.excludes;
		int t11542_n = t11541_l.length;
		for (int t11543_i = 0; t11543_i < t11542_n; t11543_i++) {
			String excludes = t11541_l[t11543_i];
			{
				GanttDb.mergeTokens(this._excludes, excludes);
			}
		}
		List<String> t11544_l = document.includes;
		int t11545_n = t11544_l.length;
		for (int t11546_i = 0; t11546_i < t11545_n; t11546_i++) {
			String includes = t11544_l[t11546_i];
			{
				GanttDb.mergeTokens(this._includes, includes);
			}
		}
		String section = "";
		String? lastId = null;
		Int32List order = Int32List(1);
		order[0] = 0;
		List<GanttStatement> t11547_l = document.statements;
		int t11548_n = t11547_l.length;
		for (int t11549_i = 0; t11549_i < t11548_n; t11549_i++) {
			GanttStatement statement = t11547_l[t11549_i];
			{
				GanttSection? s = null;
				GanttTask? task = null;
				GanttClick? click = null;
				GanttStatement t11550_s = statement;
				if ((s = t11550_s is GanttSection ? t11550_s as GanttSection : null) != null) {
					section = s!.name;
					this._sections.add(s!.name);
				} else if ((task = t11550_s is GanttTask ? t11550_s as GanttTask : null) != null) {
					lastId = this.addTask(section, task!, lastId, order);
				} else if ((click = t11550_s is GanttClick ? t11550_s as GanttClick : null) != null) {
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
		} catch (t11551_e) {
			if (t11551_e is GanttScriptException) {
				GanttScriptException e = t11551_e;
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
			List<String?> t11552_a = GanttDb.TagNames;
			int t11553_o = 0;
			int t11554_n = GanttDb.TagNames.length;
			for (int t11555_i = 0; t11555_i < t11554_n; t11555_i++) {
				String tag = t11552_a[t11553_o + t11555_i]!;
				{
					if (items.length == 0) {
						throw GanttScriptException("Cannot read properties of undefined (reading 'match')");
					}
					int t11559_p = StateLexer.trim(chars(items[0]), 0, items[0].length);
					Uint16List t11556_a = chars(items[0]);
					int t11557_o = t11559_p ~/ 67108864;
					int t11558_n = t11559_p % 67108864;
					if (CharSpan.sequenceEqual(t11556_a, t11557_o, t11558_n, chars(tag), 0, tag.length)) {
						task.setTag(tag);
						items.removeAt(0);
						found = true;
					}
				}
			}
		}
		for (int i = 0; i < items.length; i++) {
			int t11563_p = StateLexer.trim(chars(items[i]), 0, items[i].length);
			Uint16List t11560_a = chars(items[i]);
			int t11561_o = t11563_p ~/ 67108864;
			int t11562_n = t11563_p % 67108864;
			items[i] = String.fromCharCodes(t11560_a, t11561_o, t11561_o + t11562_n);
		}
		int t11564_s = items.length;
		if (t11564_s == 1) {
			task.id = this.nextId();
			task.startKind = 1;
			task.endData = items[0];
		} else if (t11564_s == 2) {
			task.id = this.nextId();
			task.startKind = 2;
			task.startData = items[0];
			task.endData = items[1];
		} else if (t11564_s == 3) {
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
			List<String?> t11566_a = click.ids.split(String.fromCharCode(44));
			int t11567_o = 0;
			int t11568_n = t11566_a.length;
			for (int t11569_i = 0; t11569_i < t11568_n; t11569_i++) {
				String id = t11566_a[t11567_o + t11569_i]!;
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
		List<String?> t11570_a = ids.split(String.fromCharCode(44));
		int t11571_o = 0;
		int t11572_n = t11570_a.length;
		for (int t11573_i = 0; t11573_i < t11572_n; t11573_i++) {
			String id = t11570_a[t11571_o + t11573_i]!;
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
		List<GanttDbTask> t11574_l = this._tasks;
		int t11575_n = t11574_l.length;
		for (int t11576_i = 0; t11576_i < t11575_n; t11576_i++) {
			GanttDbTask task = t11574_l[t11576_i];
			{
				this.compileTask(task);
				allProcessed = allProcessed && task.processed;
			}
		}
		return allProcessed;
	}

	void compileTask(GanttDbTask task) {
		int t11577_s = task.startKind;
		if (t11577_s == 1) {
			GanttDbTask previous = this.findTask(task.previousTaskId) ?? (throw GanttScriptException("Cannot read properties of undefined (reading 'endTime')"));
			task.startTime = previous.endTime;
		} else if (t11577_s == 2) {
			double? t11578_p;
			if ((t11578_p = this.startDate(task.startData!)) != null) {
				task.startTime = t11578_p!;
			}
		} else {
			throw GanttScriptException("Cannot read properties of undefined (reading 'type')");
		}
		double? t11579_p;
		if ((t11579_p = task.startTime) != null) {
			task.endTime = this.endDate(t11579_p!, task.endData!);
			if (task.endTime != null) {
				task.processed = true;
				task.manualEndTime = !GanttDayjs.parseStrict(task.endData!, "YYYY-MM-DD", this._now).isNaN;
				this.checkTaskDates(task);
			}
		}
	}

	double? startDate(String text) {
		int t11583_p = StateLexer.trim(chars(text), 0, text.length);
		Uint16List t11580_a = chars(text);
		int t11581_o = t11583_p ~/ 67108864;
		int t11582_n = t11583_p % 67108864;
		String str = String.fromCharCodes(t11580_a, t11581_o, t11581_o + t11582_n);
		int t11587_p = StateLexer.trim(chars(this._dateFormat), 0, this._dateFormat.length);
		Uint16List t11584_a = chars(this._dateFormat);
		int t11585_o = t11587_p ~/ 67108864;
		int t11586_n = t11587_p % 67108864;
		String format = String.fromCharCodes(t11584_a, t11585_o, t11585_o + t11586_n);
		if ((((format == "x") || (format == "X")) && (str.length > 0)) && (CharSpan.indexOfAnyExceptInRange(chars(str), 0, str.length, 48, 57) < 0)) {
			return JsDate.timeClip(JsDate.toNumber(chars(str), 0, str.length));
		}
		List<String>? afterIds = null;
		if ((afterIds = GanttDb.references(str, "after")) != null) {
			GanttDbTask? latest = null;
			List<String> t11589_l = afterIds!;
			int t11590_n = t11589_l.length;
			for (int t11591_i = 0; t11591_i < t11590_n; t11591_i++) {
				String id = t11589_l[t11591_i];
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
		int t11595_p = StateLexer.trim(chars(text), 0, text.length);
		Uint16List t11592_a = chars(text);
		int t11593_o = t11595_p ~/ 67108864;
		int t11594_n = t11595_p % 67108864;
		String str = String.fromCharCodes(t11592_a, t11593_o, t11593_o + t11594_n);
		List<String>? untilIds = null;
		if ((untilIds = GanttDb.references(str, "until")) != null) {
			GanttDbTask? earliest = null;
			List<String> t11597_l = untilIds!;
			int t11598_n = t11597_l.length;
			for (int t11599_i = 0; t11599_i < t11598_n; t11599_i++) {
				String id = t11597_l[t11599_i];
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
		int t11603_p = StateLexer.trim(chars(this._dateFormat), 0, this._dateFormat.length);
		Uint16List t11600_a = chars(this._dateFormat);
		int t11601_o = t11603_p ~/ 67108864;
		int t11602_n = t11603_p % 67108864;
		double date = GanttDayjs.parseStrict(str, String.fromCharCodes(t11600_a, t11601_o, t11601_o + t11602_n), this._now);
		if (!date.isNaN) {
			return this._inclusiveEndDates ? GanttDayjs.add(date, 1.0, "d") : date;
		}
		double end = previous;
		(double, String)? t11604_p;
		if ((t11604_p = GanttDb.parseDuration(str)) != null) {
			double next = GanttDayjs.add(end, t11604_p!.$1, t11604_p!.$2);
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
		List<String?> t11605_a = text.substring(spaceEnd, end).split(String.fromCharCode(32));
		int t11606_o = 0;
		int t11607_n = t11605_a.length;
		for (int t11608_i = 0; t11608_i < t11607_n; t11608_i++) {
			String id = t11605_a[t11606_o + t11608_i]!;
			{
				if (id.length > 0) {
					ids.add(id);
				}
			}
		}
		return ids;
	}

	static bool isIdChar(String text, int at) {
		int t11609_p = 0;
		return (at < text.length) && (CharIsAscii.isAsciiLetterOrDigit(text.codeUnitAt(at)) || ((((t11609_p = text.codeUnitAt(at)) == 95) || (t11609_p == 45)) || (t11609_p == 32)));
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
		int t11613_p = StateLexer.trim(chars(this._dateFormat), 0, this._dateFormat.length);
		Uint16List t11610_a = chars(this._dateFormat);
		int t11611_o = t11613_p ~/ 67108864;
		int t11612_n = t11613_p % 67108864;
		String formatted = GanttDayjs.format(date, String.fromCharCodes(t11610_a, t11611_o, t11611_o + t11612_n));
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
