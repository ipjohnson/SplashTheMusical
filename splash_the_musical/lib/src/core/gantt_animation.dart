// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GanttAnimation {
	static const String TaskPrefix = "task:";
	static const String SectionPrefix = "section:";
	static final List<String?> IsoFormats = GanttAnimation.buildIsoFormats();

	static List<String?> buildIsoFormats() {
		return <String?>["YYYY-MM-DD", "YYYY-MM-DD[T]HH:mm", "YYYY-MM-DD[T]HH:mm:ss", "YYYY-MM-DD[T]HH:mm:ss.SSS"];
	}

	static String sectionId(int index) {
		return "section:${(index + 1).toString()}";
	}

	static GanttDb? db(GanttDocument document) {
		try {
			return GanttDb.resolve(document, 0.0);
		} catch (t11471_e) {
			if (t11471_e is GanttScriptException) {
				return null;
			} else {
				rethrow;
			}
		}
	}

	static AnimationScope scope(GanttDocument document) {
		GanttDb? db = GanttAnimation.db(document);
		List<(String, ScopeElement)> elements = <(String, ScopeElement)>[];
		Map<String, (double, double)> tasks = <String, (double, double)>{};
		double start = double.infinity;
		double end = double.negativeInfinity;
		List<GanttDbTask> t11472_l = (db == null) ? (<GanttDbTask>[]) : db!.tasks;
		int t11473_n = t11472_l.length;
		for (int t11474_i = 0; t11474_i < t11473_n; t11474_i++) {
			GanttDbTask task = t11472_l[t11474_i];
			{
				String? id = null;
				if (((id = task.id) == null) || tasks.containsKey(id!)) {
					continue;
				}
				double from = task.startTime ?? double.nan;
				double to = task.renderEndTime ?? (task.endTime ?? double.nan);
				tasks[id!] = (from, to);
				start = math.min(start, from);
				end = math.max(end, task.endTime ?? double.nan);
				elements.add(("task:", ScopeElement(AnimationElement.ofStringAnimationElementKind(id!, 0), id!, StringTrim.trimString(EntityCodes.decodeCharSpan(chars(task.name), 0, task.name.length)), null, null, task.classes)));
			}
		}
		List<String> sections = (db == null) ? (<String>[]) : db!.sections;
		for (int i = 0; i < sections.length; i++) {
			elements.add(("section:", ScopeElement(AnimationElement.ofStringAnimationElementKind(GanttAnimation.sectionId(i), 1), null, StringTrim.trimString(sections[i]), null, null, <String>[])));
		}
		int t11479_p = StateLexer.trim(chars(document.dateFormat ?? ""), 0, (document.dateFormat ?? "").length);
		Uint16List t11476_a = chars(document.dateFormat ?? "");
		int t11477_o = t11479_p ~/ 67108864;
		int t11478_n = t11479_p % 67108864;
		String format = String.fromCharCodes(t11476_a, t11477_o, t11477_o + t11478_n);
		AnimationPlan? plan = (((tasks.length > 0) && start.isFinite) && end.isFinite) ? (AnimationPlan(start, end, tasks, (String text) => GanttAnimation.parse(text, format), GanttAnimation.format)) : null;
		return AnimationScope.numberedStringStringStringIEnumerableBoolAnimationPlanIReadOnlyListIReadOnlyListIReadOnlyListIReadOnlyDictionaryBoolIReadOnlyList("gantt chart", "task", "write a task's id or name, task:<n>, task:<first>..task:<last>, a section's name, section:<n>, class:<name> or nodes", elements, false, plan, null, null, null, null, false, null);
	}

	static AnimationOrder order(GanttDocument document, AnimationScope scope) {
		AnimationPlan? plan = scope.plan;
		List<(ScopeElement, double, int)> tasks = <(ScopeElement, double, int)>[];
		List<ScopeElement> t11480_l = scope.elements;
		int t11481_n = t11480_l.length;
		for (int t11482_i = 0; t11482_i < t11481_n; t11482_i++) {
			ScopeElement e = t11480_l[t11482_i];
			{
				if (e.element.kind == 0) {
					tasks.add((e, (plan == null) ? 0.0 : (dictionaryGetValueOrDefault<String, (double, double)>(plan!.tasks, e.element.id, (0.0, 0.0))).$1, tasks.length));
				}
			}
		}
		tasks.sort(((ScopeElement, double, int) a, (ScopeElement, double, int) b) {
			int c = NumberCompare.compareToDoubleDouble(a.$2, b.$2);
			return (c != 0) ? c : (a.$3 - b.$3);
		});
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		Map<String, int> placed = <String, int>{};
		double? last = null;
		List<(ScopeElement, double, int)> t11483_l = tasks;
		int t11484_n = t11483_l.length;
		for (int t11485_i = 0; t11485_i < t11484_n; t11485_i++) {
			(ScopeElement, double, int) t11486_e = t11483_l[t11485_i];
			ScopeElement task = t11486_e.$1;
			double at = t11486_e.$2;
			{
				if (((!(last != null)) || (last! != at)) || (positions.length == 0)) {
					positions.add(<ScopeElement>[]);
					last = at;
				}
				positions[positions.length - 1].add(task!);
				placed[task!.element.id] = positions.length - 1;
			}
		}
		GanttDb? db = GanttAnimation.db(document);
		List<ScopeElement> t11487_l = scope.elements;
		int t11488_n = t11487_l.length;
		for (int t11489_i = 0; t11489_i < t11488_n; t11489_i++) {
			ScopeElement section = t11487_l[t11489_i];
			{
				if (section.element.kind != 1) {
					continue;
				}
				int? earliest = null;
				List<GanttDbTask> t11490_l = (db == null) ? (<GanttDbTask>[]) : db!.tasks;
				int t11491_n = t11490_l.length;
				for (int t11492_i = 0; t11492_i < t11491_n; t11492_i++) {
					GanttDbTask t = t11490_l[t11492_i];
					{
						Int32List p = Int32List(1);
						int? t11493_p = null;
						if ((((StringTrim.trimString(t.section) == section.label) && (t.id != null)) && (dictionaryTryGetValue<String, int>(placed, t.id!, p, 0))) && (((t11493_p = earliest) == null) || (p[0] < t11493_p!))) {
							earliest = p[0];
						}
					}
				}
				int first = earliest ?? 0;
				if (positions.length == 0) {
					positions.add(<ScopeElement>[]);
				}
				positions[first].add(section);
			}
		}
		return AnimationOrder(<List<ScopeElement>>[...positions], <ScopeElement>[]);
	}

	static double? parse(String text, String format) {
		List<String?> t11494_a = List<String?>.of(<String?>[format, ...GanttAnimation.IsoFormats], growable: false);
		int t11495_o = 0;
		int t11496_n = t11494_a.length;
		for (int t11497_i = 0; t11497_i < t11496_n; t11497_i++) {
			String form = t11494_a[t11495_o + t11497_i]!;
			{
				if (form.length == 0) {
					continue;
				}
				try {
					double time = GanttDayjs.parseStrict(text, form, 0.0);
					if (!time.isNaN) {
						return time;
					}
				} catch (t11498_e) {
					if (t11498_e is GanttScriptException) {
					} else {
						rethrow;
					}
				}
			}
		}
		return null;
	}

	static String format(double time) {
		double Day = 86400000.0;
		double ofDay = ((time.remainder(86400000.0)) + 86400000.0).remainder(86400000.0);
		String form = (ofDay == 0.0) ? GanttAnimation.IsoFormats[0]! : (((ofDay.remainder(1000.0)) == 0.0) ? GanttAnimation.IsoFormats[2]! : GanttAnimation.IsoFormats[3]!);
		return GanttDayjs.format(time, form);
	}

	static String? fill(GanttDbTask task, MermaidConfig config) {
		String name = task.active ? "activeTaskBkgColor" : (task.done ? "doneTaskBkgColor" : (task.crit ? "critBkgColor" : "taskBkgColor"));
		return GanttAnimation.theme(config, name);
	}

	static String? stroke(GanttDbTask task, MermaidConfig config) {
		String name = task.crit ? "critBorderColor" : (task.active ? "activeTaskBorderColor" : (task.done ? "doneTaskBorderColor" : "taskBorderColor"));
		return GanttAnimation.theme(config, name);
	}

	static String? theme(MermaidConfig config, String name) {
		MermaidValue? options = null;
		MermaidValue? color = null;
		return ((((options = config.themeVariables) != null) && (options!.kind == 5)) && (((color = options!.getItem(name)) != null) && (color!.kind == 3))) ? color!.string : null;
	}
}
