// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

abstract final class SourceTables {
	static final List<String?> FlowchartKeywords = SourceTables.buildFlowchartKeywords();
	static final List<String?> MockupBodyKeys = SourceTables.buildMockupBodyKeys();
	static final List<String?> AnimationKeys = SourceTables.buildAnimationKeys();
	static final List<String?> AnimationValues = SourceTables.buildAnimationValues();
	static final SourceTable Fallback = SourceTable(<String?>[], 0);
	static final List<SourceTable?> All = SourceTables.buildAll();

	static List<String?> buildFlowchartKeywords() {
		return <String?>["subgraph", "end", "direction", "classDef", "class", "style", "linkStyle", "click", "call", "href", "default", "interpolate", "accTitle", "accDescr", "TB", "TD", "BT", "RL", "LR", "_self", "_blank", "_parent", "_top"];
	}

	static List<String?> buildMockupBodyKeys() {
		return <String?>["body", "html", "style", "preset", "canvas", "states", "data", "fill", "components", "use"];
	}

	static List<String?> buildAnimationKeys() {
		return <String?>["show", "hide", "highlight", "travel", "flow", "mark", "badge", "count", "fill", "clear", "focus", "callout", "group", "because", "hang", "fail", "cut", "restore", "cascade", "retry", "scale", "recover", "ghost", "ping", "stream", "draw", "erase", "run", "try", "play", "note", "sweep", "move", "expand", "set", "trace", "type", "press", "span", "text", "as", "at", "from", "to", "unit", "value", "close", "nodes", "label", "route", "reason", "times", "backoff", "succeeds", "token", "becomes", "each", "ends", "speed", "request", "reply", "rate", "always", "cards", "bar", "path", "only", "node", "preset", "reveal", "then", "pointer", "pace", "stepDuration", "loop", "hold", "intro", "duration", "tokens", "steps", "tracks", "marks", "endings", "highlights", "opacity", "translate", "stroke", "stroke-width", "dash", "role", "meter", "replicas", "caret", "ease", "begin", "dur", "dot", "r", "width", "until", "pattern", "offset", "name", "state", "drill", "id", "target"];
	}

	static List<String?> buildAnimationValues() {
		return <String?>["ok", "fail", "warn", "info", "on", "close", "none", "arrives", "lost", "stall", "trickle", "steady", "busy", "walk", "build", "tour", "point", "flow", "auto", "linear", "ease", "ease-in", "ease-out", "ease-in-out"];
	}

	static List<SourceTable?> buildAll() {
		SourceTable t23017_new = SourceTable(<String?>["flowchart", "graph", "swimlane-beta"], 1);
		t23017_new.keywords = SourceTables.FlowchartKeywords;
		t23017_new.wordsAreIds = true;
		SourceTable t23018_new = SourceTable(<String?>["mockup"], 2);
		t23018_new.keywords = SourceTables.MockupBodyKeys;
		SourceTable t23019_new = SourceTable(<String?>["sequenceDiagram"], 0);
		t23019_new.ignoreCase = true;
		t23019_new.keywords = <String?>["box", "opt", "alt", "par", "par_over", "and", "else", "end", "loop", "rect", "critical", "option", "break", "note", "over", "left", "right", "of", "participant", "actor", "create", "destroy", "activate", "deactivate", "as", "autonumber", "off", "link", "links", "properties", "details", "title", "accTitle", "accDescr"];
		t23019_new.textKeywords = <String?>["title", "accTitle", "accDescr", "box", "loop", "rect", "opt", "alt", "else", "par", "par_over", "and", "critical", "option", "break"];
		t23019_new.operators = <String?>["<<-->>", "<<->>", "-->>", "->>", "-->", "->", "--x", "-x", "--)", "-)", "--|\\", "--|/", "--\\\\", "--//", "\\\\--", "//--", "/|--", "\\|--", "-|\\", "-|/", "-\\\\", "-//", "\\\\-", "//-", "/|-", "\\|-", "+", "-"];
		t23019_new.punctuation = ",;";
		t23019_new.colonText = true;
		t23019_new.quotes = "";
		t23019_new.lineComments = <String?>["#"];
		t23019_new.wordsAreIds = true;
		SourceTable t23020_new = SourceTable(<String?>["classDiagram"], 0);
		t23020_new.keywords = <String?>["class", "namespace", "style", "classDef", "cssClass", "callback", "call", "link", "click", "href", "note", "for", "direction", "TB", "BT", "RL", "LR", "_self", "_blank", "_parent", "_top", "accTitle", "accDescr"];
		t23020_new.textKeywords = <String?>["accTitle", "accDescr"];
		t23020_new.operators = <String?>[":::", "<|--", "--|>", "<|..", "..|>", "*--", "--*", "o--", "--o", "<--", "-->", "<..", "..>", "<|", "|>", "()", "--", "..", "<<", ">>", "<", ">", "*"];
		t23020_new.punctuation = "{}[],=+~";
		t23020_new.colonText = true;
		t23020_new.quotes = "\"`";
		t23020_new.wordsAreIds = true;
		SourceTable t23021_new = SourceTable(<String?>["stateDiagram"], 0);
		t23021_new.ignoreCase = true;
		t23021_new.keywords = <String?>["state", "as", "note", "left", "right", "of", "end", "classDef", "class", "style", "default", "click", "href", "scale", "width", "hide", "empty", "description", "direction", "TB", "BT", "RL", "LR", "accTitle", "accDescr", "fork", "join", "choice"];
		t23021_new.textKeywords = <String?>["accTitle", "accDescr"];
		t23021_new.operators = <String?>["-->", ":::", "[*]", "<<", ">>", "[[", "]]", "--"];
		t23021_new.punctuation = "{}:,";
		t23021_new.colonText = true;
		t23021_new.lineComments = <String?>["#"];
		t23021_new.wordsAreIds = true;
		SourceTable t23022_new = SourceTable(<String?>["erDiagram"], 0);
		t23022_new.ignoreCase = true;
		t23022_new.keywords = <String?>["style", "classDef", "class", "subgraph", "end", "direction", "TB", "BT", "RL", "LR", "accTitle", "accDescr", "one", "or", "zero", "more", "many", "only", "to", "optionally", "PK", "FK", "UK"];
		t23022_new.textKeywords = <String?>["accTitle", "accDescr"];
		t23022_new.operators = <String?>[":::", "|o", "||", "}o", "}|", "o|", "o{", "|{", "--", "..", ".-", "-."];
		t23022_new.punctuation = "{}[],;";
		t23022_new.colonText = true;
		t23022_new.wordsAreIds = true;
		SourceTable t23023_new = SourceTable(<String?>["requirement"], 0);
		t23023_new.ignoreCase = true;
		t23023_new.keywords = <String?>["requirement", "functionalRequirement", "interfaceRequirement", "performanceRequirement", "physicalRequirement", "designConstraint", "element", "id", "text", "risk", "verifyMethod", "type", "docref", "low", "medium", "high", "analysis", "inspection", "test", "demonstration", "contains", "copies", "derives", "satisfies", "verifies", "refines", "traces", "style", "classDef", "class", "title", "direction", "TB", "BT", "RL", "LR", "accTitle", "accDescr"];
		t23023_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23023_new.operators = <String?>[":::", "->", "<-", "-"];
		t23023_new.punctuation = "{}:,";
		t23023_new.lineComments = <String?>["#"];
		t23023_new.wordsAreIds = true;
		SourceTable t23024_new = SourceTable(<String?>["C4Context", "C4Container", "C4Component", "C4Dynamic", "C4Deployment"], 0);
		t23024_new.keywords = <String?>["Person", "Person_Ext", "System", "System_Ext", "SystemDb", "SystemDb_Ext", "SystemQueue", "SystemQueue_Ext", "Container", "Container_Ext", "ContainerDb", "ContainerDb_Ext", "ContainerQueue", "ContainerQueue_Ext", "Component", "Component_Ext", "ComponentDb", "ComponentDb_Ext", "ComponentQueue", "ComponentQueue_Ext", "Boundary", "Enterprise_Boundary", "System_Boundary", "Container_Boundary", "Deployment_Node", "Node", "Node_L", "Node_R", "Rel", "BiRel", "Rel_Up", "Rel_U", "Rel_Down", "Rel_D", "Rel_Left", "Rel_L", "Rel_Right", "Rel_R", "Rel_Back", "RelIndex", "UpdateElementStyle", "UpdateRelStyle", "UpdateLayoutConfig", "title", "accDescription", "accTitle", "accDescr", "direction", "TB", "BT", "RL", "LR"];
		t23024_new.textKeywords = <String?>["title", "accDescription", "accTitle", "accDescr"];
		t23024_new.punctuation = "(),{}=";
		t23024_new.wordsAreIds = true;
		SourceTable t23025_new = SourceTable(<String?>["block"], 1);
		t23025_new.keywords = <String?>["block", "columns", "auto", "space", "end", "classDef", "class", "style", "accTitle", "accDescr", "right", "left", "up", "down", "default", "linkStyle", "interpolate"];
		t23025_new.wordsAreIds = true;
		SourceTable t23026_new = SourceTable(<String?>["architecture"], 0);
		t23026_new.keywords = <String?>["junction", "service", "group", "in", "L", "R", "T", "B", "column", "align", "row", "title", "accTitle", "accDescr"];
		t23026_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23026_new.operators = <String?>["--", "-", "<", ">"];
		t23026_new.punctuation = ":()[]{}";
		t23026_new.quotes = "\"'";
		t23026_new.wordsAreIds = true;
		SourceTable t23027_new = SourceTable(<String?>["agentflow-beta"], 1);
		t23027_new.keywords = <String?>["flow", "connector", "global", "end", "style", "default", "linkStyle", "interpolate", "classDef", "class", "click", "href", "call", "accTitle", "accDescr", "_self", "_blank", "_parent", "_top", "direction", "LR", "RL", "TB", "BT", "TD", "BR"];
		t23027_new.wordsAreIds = true;
		SourceTable t23028_new = SourceTable(<String?>["zenuml"], 0);
		t23028_new.keywords = <String?>["if", "else", "while", "for", "foreach", "forEach", "loop", "return", "new", "par", "group", "opt", "critical", "section", "frame", "ref", "as", "try", "catch", "finally", "in", "true", "false", "nil", "null", "const", "readonly", "static", "await", "title"];
		t23028_new.textKeywords = <String?>["title"];
		t23028_new.operators = <String?>["-->", "->", "<<", ">>", "<=", ">=", "==", "!=", "||", "&&", "<", ">", "=", "!", "+", "-", "*", "/", "%", "^"];
		t23028_new.punctuation = "(){}[];,.";
		t23028_new.colonText = true;
		t23028_new.lineComments = <String?>["//"];
		t23028_new.wordsAreIds = true;
		SourceTable t23029_new = SourceTable(<String?>["usecase-beta"], 0);
		t23029_new.keywords = <String?>["actor", "systemBoundary", "end", "direction", "TD", "TB", "BT", "LR", "RL", "note", "for", "json", "classDef", "class", "style", "true", "false", "include", "extend", "accTitle", "accDescr"];
		t23029_new.textKeywords = <String?>["accTitle", "accDescr"];
		t23029_new.operators = <String?>["--|>", "..>", ":::", "<<", ">>", "<--", "--o", "o--", "--x", "x--", "@{", "--->", "-->", "--"];
		t23029_new.punctuation = "{}[](),:@";
		t23029_new.quotes = "\"'";
		t23029_new.wordsAreIds = true;
		SourceTable t23030_new = SourceTable(<String?>["gantt"], 0);
		t23030_new.keywords = <String?>["dateFormat", "axisFormat", "tickInterval", "includes", "excludes", "todayMarker", "inclusiveEndDates", "topAxis", "weekday", "weekend", "monday", "tuesday", "wednesday", "thursday", "friday", "saturday", "sunday", "title", "section", "accTitle", "accDescr", "accDescription", "click", "call", "href", "active", "done", "crit", "milestone", "vert", "after", "until"];
		t23030_new.textKeywords = <String?>["dateFormat", "axisFormat", "tickInterval", "includes", "excludes", "todayMarker", "title", "section", "accTitle", "accDescr", "accDescription"];
		t23030_new.punctuation = ":,()";
		SourceTable t23031_new = SourceTable(<String?>["gitGraph"], 0);
		t23031_new.keywords = <String?>["commit", "branch", "checkout", "switch", "merge", "cherry-pick", "HIGHLIGHT", "REVERSE", "NORMAL", "id", "tag", "type", "msg", "order", "parent", "LR", "TB", "BT", "title", "accTitle", "accDescr"];
		t23031_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23031_new.punctuation = ":";
		t23031_new.quotes = "\"'";
		t23031_new.wordsAreIds = true;
		SourceTable t23032_new = SourceTable(<String?>["journey"], 0);
		t23032_new.ignoreCase = true;
		t23032_new.keywords = <String?>["title", "section", "accTitle", "accDescr"];
		t23032_new.textKeywords = <String?>["title", "section", "accTitle", "accDescr"];
		t23032_new.punctuation = ":,";
		t23032_new.quotes = "";
		t23032_new.lineComments = <String?>["#"];
		SourceTable t23033_new = SourceTable(<String?>["timeline"], 0);
		t23033_new.ignoreCase = true;
		t23033_new.keywords = <String?>["title", "section", "accTitle", "accDescr", "LR", "TD"];
		t23033_new.textKeywords = <String?>["title", "section", "accTitle", "accDescr"];
		t23033_new.colonText = true;
		t23033_new.quotes = "";
		t23033_new.lineComments = <String?>["#"];
		SourceTable t23034_new = SourceTable(<String?>["mindmap"], 0);
		t23034_new.ignoreCase = true;
		t23034_new.operators = <String?>[":::", "::icon"];
		t23034_new.punctuation = "()[]{}";
		SourceTable t23035_new = SourceTable(<String?>["kanban"], 0);
		t23035_new.ignoreCase = true;
		t23035_new.keywords = <String?>["label", "icon", "assigned", "ticket", "priority", "shape"];
		t23035_new.operators = <String?>[":::", "::icon", "@{"];
		t23035_new.punctuation = "()[]{},:";
		SourceTable t23036_new = SourceTable(<String?>["treeView-beta"], 0);
		t23036_new.keywords = <String?>["title", "accTitle", "accDescr", "icon"];
		t23036_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23036_new.operators = <String?>[":::", "##"];
		t23036_new.punctuation = "():";
		t23036_new.quotes = "\"'";
		SourceTable t23037_new = SourceTable(<String?>["info"], 0);
		t23037_new.keywords = <String?>["showInfo", "title", "accTitle", "accDescr"];
		t23037_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		SourceTable t23038_new = SourceTable(<String?>["pie"], 0);
		t23038_new.keywords = <String?>["showData", "title", "accTitle", "accDescr"];
		t23038_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23038_new.punctuation = ":";
		t23038_new.quotes = "\"'";
		SourceTable t23039_new = SourceTable(<String?>["packet"], 0);
		t23039_new.keywords = <String?>["title", "accTitle", "accDescr"];
		t23039_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23039_new.punctuation = "-+:";
		t23039_new.quotes = "\"'";
		SourceTable t23040_new = SourceTable(<String?>["quadrantChart"], 0);
		t23040_new.ignoreCase = true;
		t23040_new.keywords = <String?>["title", "accTitle", "accDescr", "x-axis", "y-axis", "quadrant-1", "quadrant-2", "quadrant-3", "quadrant-4", "classDef", "radius", "color", "stroke-color", "stroke-width"];
		t23040_new.textKeywords = <String?>["title", "accTitle", "accDescr", "quadrant-1", "quadrant-2", "quadrant-3", "quadrant-4"];
		t23040_new.operators = <String?>[":::", "-->"];
		t23040_new.punctuation = ":,[];";
		SourceTable t23041_new = SourceTable(<String?>["xychart"], 0);
		t23041_new.ignoreCase = true;
		t23041_new.keywords = <String?>["title", "accTitle", "accDescr", "vertical", "horizontal", "x-axis", "y-axis", "line", "bar"];
		t23041_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23041_new.operators = <String?>["-->"];
		t23041_new.punctuation = "[],;:";
		SourceTable t23042_new = SourceTable(<String?>["radar-beta"], 0);
		t23042_new.keywords = <String?>["showLegend", "graticule", "curve", "ticks", "axis", "max", "min", "circle", "polygon", "true", "false", "title", "accTitle", "accDescr"];
		t23042_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23042_new.punctuation = ":,[]{}";
		t23042_new.quotes = "\"'";
		t23042_new.wordsAreIds = true;
		SourceTable t23043_new = SourceTable(<String?>["sankey"], 0);
		t23043_new.ignoreCase = true;
		t23043_new.punctuation = ",";
		SourceTable t23044_new = SourceTable(<String?>["treemap"], 0);
		t23044_new.keywords = <String?>["classDef", "title", "accTitle", "accDescr"];
		t23044_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23044_new.operators = <String?>[":::"];
		t23044_new.punctuation = ":,;";
		t23044_new.quotes = "\"'";
		t23044_new.wordsAreIds = true;
		SourceTable t23045_new = SourceTable(<String?>["venn-beta"], 0);
		t23045_new.ignoreCase = true;
		t23045_new.keywords = <String?>["title", "set", "union", "text", "style"];
		t23045_new.textKeywords = <String?>["title"];
		t23045_new.punctuation = ",:[]";
		t23045_new.wordsAreIds = true;
		SourceTable t23046_new = SourceTable(<String?>["ishikawa"], 0);
		t23046_new.typeIgnoreCase = true;
		t23046_new.quotes = "";
		SourceTable t23047_new = SourceTable(<String?>["cynefin-beta"], 0);
		t23047_new.keywords = <String?>["complex", "complicated", "clear", "chaotic", "confusion", "title", "accTitle", "accDescr"];
		t23047_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23047_new.operators = <String?>["-->"];
		t23047_new.punctuation = ":";
		t23047_new.quotes = "\"'";
		SourceTable t23048_new = SourceTable(<String?>["wardley-beta"], 0);
		t23048_new.typeIgnoreCase = true;
		t23048_new.keywords = <String?>["size", "evolution", "anchor", "component", "label", "inertia", "evolve", "pipeline", "note", "annotations", "annotation", "accelerator", "deaccelerator", "build", "buy", "outsource", "market", "title", "accTitle", "accDescr"];
		t23048_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23048_new.operators = <String?>["-.->", "-->", "->", "+<>", "+<", "+>", ">"];
		t23048_new.punctuation = "[],@/(){}";
		t23048_new.quotes = "\"'";
		t23048_new.wordsAreIds = true;
		SourceTable t23049_new = SourceTable(<String?>["railroad-beta"], 0);
		t23049_new.typeIgnoreCase = true;
		t23049_new.keywords = <String?>["sequence", "choice", "optional", "oneOrMore", "zeroOrMore", "terminal", "nonterminal", "special", "title", "accTitle", "accDescr"];
		t23049_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23049_new.punctuation = "=;(,)";
		t23049_new.quotes = "\"'";
		t23049_new.blockComments = <String?>["/*", "*/"];
		t23049_new.wordsAreIds = true;
		SourceTable t23050_new = SourceTable(<String?>["railroad-ebnf-beta"], 0);
		t23050_new.typeIgnoreCase = true;
		t23050_new.keywords = <String?>["title", "accTitle", "accDescr"];
		t23050_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23050_new.operators = <String?>["::=", "="];
		t23050_new.punctuation = ";|,()[]{}?*+-";
		t23050_new.quotes = "\"'";
		t23050_new.blockComments = <String?>["(*", "*)", "/*", "*/"];
		t23050_new.wordsAreIds = true;
		SourceTable t23051_new = SourceTable(<String?>["railroad-abnf-beta"], 0);
		t23051_new.typeIgnoreCase = true;
		t23051_new.keywords = <String?>["title", "accTitle", "accDescr"];
		t23051_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23051_new.operators = <String?>["=", "/"];
		t23051_new.punctuation = "()[]*";
		t23051_new.lineComments = <String?>[";"];
		t23051_new.wordsAreIds = true;
		SourceTable t23052_new = SourceTable(<String?>["railroad-peg-beta"], 0);
		t23052_new.typeIgnoreCase = true;
		t23052_new.keywords = <String?>["title", "accTitle", "accDescr"];
		t23052_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t23052_new.operators = <String?>["<-"];
		t23052_new.punctuation = ";/&!?*+().";
		t23052_new.quotes = "\"'";
		t23052_new.lineComments = <String?>["#"];
		t23052_new.wordsAreIds = true;
		SourceTable t23053_new = SourceTable(<String?>["eventmodeling"], 0);
		t23053_new.keywords = <String?>["tf", "timeframe", "rf", "resetframe", "entity", "data", "note", "gwt", "given", "when", "then", "rmo", "readmodel", "ui", "cmd", "command", "evt", "event", "pcr", "processor", "json", "jsobj", "figma", "salt", "uri", "md", "html", "text"];
		t23053_new.operators = <String?>["->>", "[[", "]]"];
		t23053_new.punctuation = "`.{}";
		t23053_new.quotes = "\"'";
		t23053_new.lineComments = <String?>["//"];
		t23053_new.blockComments = <String?>["/*", "*/"];
		t23053_new.wordsAreIds = true;
		return <SourceTable?>[t23017_new, t23018_new, t23019_new, t23020_new, t23021_new, t23022_new, t23023_new, t23024_new, t23025_new, t23026_new, t23027_new, t23028_new, t23029_new, t23030_new, t23031_new, t23032_new, t23033_new, t23034_new, t23035_new, t23036_new, t23037_new, t23038_new, t23039_new, t23040_new, t23041_new, t23042_new, t23043_new, t23044_new, t23045_new, t23046_new, t23047_new, t23048_new, t23049_new, t23050_new, t23051_new, t23052_new, t23053_new];
	}

	static SourceTable for_(String text, int start, int length) {
		List<SourceTable?> t23054_a = SourceTables.All;
		int t23055_o = 0;
		int t23056_n = SourceTables.All.length;
		for (int t23057_i = 0; t23057_i < t23056_n; t23057_i++) {
			SourceTable table = t23054_a[t23055_o + t23057_i]!;
			{
				List<String?> t23058_a = table.types;
				int t23059_o = 0;
				int t23060_n = table.types.length;
				for (int t23061_i = 0; t23061_i < t23060_n; t23061_i++) {
					String type = t23058_a[t23059_o + t23061_i]!;
					{
						if ((type.length <= length) && SourceScan.startsWith(text, start, type, table.typeIgnoreCase)) {
							return table;
						}
					}
				}
			}
		}
		return SourceTables.Fallback;
	}
}
