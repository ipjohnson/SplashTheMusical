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
		return <String?>["body", "style", "preset", "canvas", "states", "data", "fill", "components", "use"];
	}

	static List<String?> buildAnimationKeys() {
		return <String?>["show", "hide", "highlight", "travel", "flow", "mark", "badge", "count", "fill", "clear", "focus", "callout", "group", "because", "hang", "fail", "cut", "restore", "cascade", "retry", "scale", "recover", "ghost", "ping", "stream", "draw", "erase", "run", "try", "play", "note", "sweep", "move", "expand", "set", "trace", "type", "press", "span", "text", "as", "at", "from", "to", "unit", "value", "close", "nodes", "label", "route", "reason", "times", "backoff", "succeeds", "token", "becomes", "each", "ends", "speed", "request", "reply", "rate", "always", "cards", "bar", "path", "only", "node", "preset", "reveal", "then", "pointer", "pace", "stepDuration", "loop", "hold", "intro", "duration", "tokens", "steps", "tracks", "marks", "endings", "highlights", "opacity", "translate", "stroke", "stroke-width", "dash", "role", "meter", "replicas", "caret", "ease", "begin", "dur", "dot", "r", "width", "until", "pattern", "offset", "name", "state", "id", "target"];
	}

	static List<String?> buildAnimationValues() {
		return <String?>["ok", "fail", "warn", "info", "on", "close", "none", "arrives", "lost", "stall", "trickle", "steady", "busy", "walk", "build", "tour", "point", "flow", "auto", "linear", "ease", "ease-in", "ease-out", "ease-in-out"];
	}

	static List<SourceTable?> buildAll() {
		SourceTable t22016_new = SourceTable(<String?>["flowchart", "graph", "swimlane-beta"], 1);
		t22016_new.keywords = SourceTables.FlowchartKeywords;
		t22016_new.wordsAreIds = true;
		SourceTable t22017_new = SourceTable(<String?>["mockup"], 2);
		t22017_new.keywords = SourceTables.MockupBodyKeys;
		SourceTable t22018_new = SourceTable(<String?>["sequenceDiagram"], 0);
		t22018_new.ignoreCase = true;
		t22018_new.keywords = <String?>["box", "opt", "alt", "par", "par_over", "and", "else", "end", "loop", "rect", "critical", "option", "break", "note", "over", "left", "right", "of", "participant", "actor", "create", "destroy", "activate", "deactivate", "as", "autonumber", "off", "link", "links", "properties", "details", "title", "accTitle", "accDescr"];
		t22018_new.textKeywords = <String?>["title", "accTitle", "accDescr", "box", "loop", "rect", "opt", "alt", "else", "par", "par_over", "and", "critical", "option", "break"];
		t22018_new.operators = <String?>["<<-->>", "<<->>", "-->>", "->>", "-->", "->", "--x", "-x", "--)", "-)", "--|\\", "--|/", "--\\\\", "--//", "\\\\--", "//--", "/|--", "\\|--", "-|\\", "-|/", "-\\\\", "-//", "\\\\-", "//-", "/|-", "\\|-", "+", "-"];
		t22018_new.punctuation = ",;";
		t22018_new.colonText = true;
		t22018_new.quotes = "";
		t22018_new.lineComments = <String?>["#"];
		t22018_new.wordsAreIds = true;
		SourceTable t22019_new = SourceTable(<String?>["classDiagram"], 0);
		t22019_new.keywords = <String?>["class", "namespace", "style", "classDef", "cssClass", "callback", "call", "link", "click", "href", "note", "for", "direction", "TB", "BT", "RL", "LR", "_self", "_blank", "_parent", "_top", "accTitle", "accDescr"];
		t22019_new.textKeywords = <String?>["accTitle", "accDescr"];
		t22019_new.operators = <String?>[":::", "<|--", "--|>", "<|..", "..|>", "*--", "--*", "o--", "--o", "<--", "-->", "<..", "..>", "<|", "|>", "()", "--", "..", "<<", ">>", "<", ">", "*"];
		t22019_new.punctuation = "{}[],=+~";
		t22019_new.colonText = true;
		t22019_new.quotes = "\"`";
		t22019_new.wordsAreIds = true;
		SourceTable t22020_new = SourceTable(<String?>["stateDiagram"], 0);
		t22020_new.ignoreCase = true;
		t22020_new.keywords = <String?>["state", "as", "note", "left", "right", "of", "end", "classDef", "class", "style", "default", "click", "href", "scale", "width", "hide", "empty", "description", "direction", "TB", "BT", "RL", "LR", "accTitle", "accDescr", "fork", "join", "choice"];
		t22020_new.textKeywords = <String?>["accTitle", "accDescr"];
		t22020_new.operators = <String?>["-->", ":::", "[*]", "<<", ">>", "[[", "]]", "--"];
		t22020_new.punctuation = "{}:,";
		t22020_new.colonText = true;
		t22020_new.lineComments = <String?>["#"];
		t22020_new.wordsAreIds = true;
		SourceTable t22021_new = SourceTable(<String?>["erDiagram"], 0);
		t22021_new.ignoreCase = true;
		t22021_new.keywords = <String?>["style", "classDef", "class", "subgraph", "end", "direction", "TB", "BT", "RL", "LR", "accTitle", "accDescr", "one", "or", "zero", "more", "many", "only", "to", "optionally", "PK", "FK", "UK"];
		t22021_new.textKeywords = <String?>["accTitle", "accDescr"];
		t22021_new.operators = <String?>[":::", "|o", "||", "}o", "}|", "o|", "o{", "|{", "--", "..", ".-", "-."];
		t22021_new.punctuation = "{}[],;";
		t22021_new.colonText = true;
		t22021_new.wordsAreIds = true;
		SourceTable t22022_new = SourceTable(<String?>["requirement"], 0);
		t22022_new.ignoreCase = true;
		t22022_new.keywords = <String?>["requirement", "functionalRequirement", "interfaceRequirement", "performanceRequirement", "physicalRequirement", "designConstraint", "element", "id", "text", "risk", "verifyMethod", "type", "docref", "low", "medium", "high", "analysis", "inspection", "test", "demonstration", "contains", "copies", "derives", "satisfies", "verifies", "refines", "traces", "style", "classDef", "class", "title", "direction", "TB", "BT", "RL", "LR", "accTitle", "accDescr"];
		t22022_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22022_new.operators = <String?>[":::", "->", "<-", "-"];
		t22022_new.punctuation = "{}:,";
		t22022_new.lineComments = <String?>["#"];
		t22022_new.wordsAreIds = true;
		SourceTable t22023_new = SourceTable(<String?>["C4Context", "C4Container", "C4Component", "C4Dynamic", "C4Deployment"], 0);
		t22023_new.keywords = <String?>["Person", "Person_Ext", "System", "System_Ext", "SystemDb", "SystemDb_Ext", "SystemQueue", "SystemQueue_Ext", "Container", "Container_Ext", "ContainerDb", "ContainerDb_Ext", "ContainerQueue", "ContainerQueue_Ext", "Component", "Component_Ext", "ComponentDb", "ComponentDb_Ext", "ComponentQueue", "ComponentQueue_Ext", "Boundary", "Enterprise_Boundary", "System_Boundary", "Container_Boundary", "Deployment_Node", "Node", "Node_L", "Node_R", "Rel", "BiRel", "Rel_Up", "Rel_U", "Rel_Down", "Rel_D", "Rel_Left", "Rel_L", "Rel_Right", "Rel_R", "Rel_Back", "RelIndex", "UpdateElementStyle", "UpdateRelStyle", "UpdateLayoutConfig", "title", "accDescription", "accTitle", "accDescr", "direction", "TB", "BT", "RL", "LR"];
		t22023_new.textKeywords = <String?>["title", "accDescription", "accTitle", "accDescr"];
		t22023_new.punctuation = "(),{}=";
		t22023_new.wordsAreIds = true;
		SourceTable t22024_new = SourceTable(<String?>["block"], 1);
		t22024_new.keywords = <String?>["block", "columns", "auto", "space", "end", "classDef", "class", "style", "accTitle", "accDescr", "right", "left", "up", "down", "default", "linkStyle", "interpolate"];
		t22024_new.wordsAreIds = true;
		SourceTable t22025_new = SourceTable(<String?>["architecture"], 0);
		t22025_new.keywords = <String?>["junction", "service", "group", "in", "L", "R", "T", "B", "column", "align", "row", "title", "accTitle", "accDescr"];
		t22025_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22025_new.operators = <String?>["--", "-", "<", ">"];
		t22025_new.punctuation = ":()[]{}";
		t22025_new.quotes = "\"'";
		t22025_new.wordsAreIds = true;
		SourceTable t22026_new = SourceTable(<String?>["agentflow-beta"], 1);
		t22026_new.keywords = <String?>["flow", "connector", "global", "end", "style", "default", "linkStyle", "interpolate", "classDef", "class", "click", "href", "call", "accTitle", "accDescr", "_self", "_blank", "_parent", "_top", "direction", "LR", "RL", "TB", "BT", "TD", "BR"];
		t22026_new.wordsAreIds = true;
		SourceTable t22027_new = SourceTable(<String?>["zenuml"], 0);
		t22027_new.keywords = <String?>["if", "else", "while", "for", "foreach", "forEach", "loop", "return", "new", "par", "group", "opt", "critical", "section", "frame", "ref", "as", "try", "catch", "finally", "in", "true", "false", "nil", "null", "const", "readonly", "static", "await", "title"];
		t22027_new.textKeywords = <String?>["title"];
		t22027_new.operators = <String?>["-->", "->", "<<", ">>", "<=", ">=", "==", "!=", "||", "&&", "<", ">", "=", "!", "+", "-", "*", "/", "%", "^"];
		t22027_new.punctuation = "(){}[];,.";
		t22027_new.colonText = true;
		t22027_new.lineComments = <String?>["//"];
		t22027_new.wordsAreIds = true;
		SourceTable t22028_new = SourceTable(<String?>["usecase-beta"], 0);
		t22028_new.keywords = <String?>["actor", "systemBoundary", "end", "direction", "TD", "TB", "BT", "LR", "RL", "note", "for", "json", "classDef", "class", "style", "true", "false", "include", "extend", "accTitle", "accDescr"];
		t22028_new.textKeywords = <String?>["accTitle", "accDescr"];
		t22028_new.operators = <String?>["--|>", "..>", ":::", "<<", ">>", "<--", "--o", "o--", "--x", "x--", "@{", "--->", "-->", "--"];
		t22028_new.punctuation = "{}[](),:@";
		t22028_new.quotes = "\"'";
		t22028_new.wordsAreIds = true;
		SourceTable t22029_new = SourceTable(<String?>["gantt"], 0);
		t22029_new.keywords = <String?>["dateFormat", "axisFormat", "tickInterval", "includes", "excludes", "todayMarker", "inclusiveEndDates", "topAxis", "weekday", "weekend", "monday", "tuesday", "wednesday", "thursday", "friday", "saturday", "sunday", "title", "section", "accTitle", "accDescr", "accDescription", "click", "call", "href", "active", "done", "crit", "milestone", "vert", "after", "until"];
		t22029_new.textKeywords = <String?>["dateFormat", "axisFormat", "tickInterval", "includes", "excludes", "todayMarker", "title", "section", "accTitle", "accDescr", "accDescription"];
		t22029_new.punctuation = ":,()";
		SourceTable t22030_new = SourceTable(<String?>["gitGraph"], 0);
		t22030_new.keywords = <String?>["commit", "branch", "checkout", "switch", "merge", "cherry-pick", "HIGHLIGHT", "REVERSE", "NORMAL", "id", "tag", "type", "msg", "order", "parent", "LR", "TB", "BT", "title", "accTitle", "accDescr"];
		t22030_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22030_new.punctuation = ":";
		t22030_new.quotes = "\"'";
		t22030_new.wordsAreIds = true;
		SourceTable t22031_new = SourceTable(<String?>["journey"], 0);
		t22031_new.ignoreCase = true;
		t22031_new.keywords = <String?>["title", "section", "accTitle", "accDescr"];
		t22031_new.textKeywords = <String?>["title", "section", "accTitle", "accDescr"];
		t22031_new.punctuation = ":,";
		t22031_new.quotes = "";
		t22031_new.lineComments = <String?>["#"];
		SourceTable t22032_new = SourceTable(<String?>["timeline"], 0);
		t22032_new.ignoreCase = true;
		t22032_new.keywords = <String?>["title", "section", "accTitle", "accDescr", "LR", "TD"];
		t22032_new.textKeywords = <String?>["title", "section", "accTitle", "accDescr"];
		t22032_new.colonText = true;
		t22032_new.quotes = "";
		t22032_new.lineComments = <String?>["#"];
		SourceTable t22033_new = SourceTable(<String?>["mindmap"], 0);
		t22033_new.ignoreCase = true;
		t22033_new.operators = <String?>[":::", "::icon"];
		t22033_new.punctuation = "()[]{}";
		SourceTable t22034_new = SourceTable(<String?>["kanban"], 0);
		t22034_new.ignoreCase = true;
		t22034_new.keywords = <String?>["label", "icon", "assigned", "ticket", "priority", "shape"];
		t22034_new.operators = <String?>[":::", "::icon", "@{"];
		t22034_new.punctuation = "()[]{},:";
		SourceTable t22035_new = SourceTable(<String?>["treeView-beta"], 0);
		t22035_new.keywords = <String?>["title", "accTitle", "accDescr", "icon"];
		t22035_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22035_new.operators = <String?>[":::", "##"];
		t22035_new.punctuation = "():";
		t22035_new.quotes = "\"'";
		SourceTable t22036_new = SourceTable(<String?>["info"], 0);
		t22036_new.keywords = <String?>["showInfo", "title", "accTitle", "accDescr"];
		t22036_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		SourceTable t22037_new = SourceTable(<String?>["pie"], 0);
		t22037_new.keywords = <String?>["showData", "title", "accTitle", "accDescr"];
		t22037_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22037_new.punctuation = ":";
		t22037_new.quotes = "\"'";
		SourceTable t22038_new = SourceTable(<String?>["packet"], 0);
		t22038_new.keywords = <String?>["title", "accTitle", "accDescr"];
		t22038_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22038_new.punctuation = "-+:";
		t22038_new.quotes = "\"'";
		SourceTable t22039_new = SourceTable(<String?>["quadrantChart"], 0);
		t22039_new.ignoreCase = true;
		t22039_new.keywords = <String?>["title", "accTitle", "accDescr", "x-axis", "y-axis", "quadrant-1", "quadrant-2", "quadrant-3", "quadrant-4", "classDef", "radius", "color", "stroke-color", "stroke-width"];
		t22039_new.textKeywords = <String?>["title", "accTitle", "accDescr", "quadrant-1", "quadrant-2", "quadrant-3", "quadrant-4"];
		t22039_new.operators = <String?>[":::", "-->"];
		t22039_new.punctuation = ":,[];";
		SourceTable t22040_new = SourceTable(<String?>["xychart"], 0);
		t22040_new.ignoreCase = true;
		t22040_new.keywords = <String?>["title", "accTitle", "accDescr", "vertical", "horizontal", "x-axis", "y-axis", "line", "bar"];
		t22040_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22040_new.operators = <String?>["-->"];
		t22040_new.punctuation = "[],;:";
		SourceTable t22041_new = SourceTable(<String?>["radar-beta"], 0);
		t22041_new.keywords = <String?>["showLegend", "graticule", "curve", "ticks", "axis", "max", "min", "circle", "polygon", "true", "false", "title", "accTitle", "accDescr"];
		t22041_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22041_new.punctuation = ":,[]{}";
		t22041_new.quotes = "\"'";
		t22041_new.wordsAreIds = true;
		SourceTable t22042_new = SourceTable(<String?>["sankey"], 0);
		t22042_new.ignoreCase = true;
		t22042_new.punctuation = ",";
		SourceTable t22043_new = SourceTable(<String?>["treemap"], 0);
		t22043_new.keywords = <String?>["classDef", "title", "accTitle", "accDescr"];
		t22043_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22043_new.operators = <String?>[":::"];
		t22043_new.punctuation = ":,;";
		t22043_new.quotes = "\"'";
		t22043_new.wordsAreIds = true;
		SourceTable t22044_new = SourceTable(<String?>["venn-beta"], 0);
		t22044_new.ignoreCase = true;
		t22044_new.keywords = <String?>["title", "set", "union", "text", "style"];
		t22044_new.textKeywords = <String?>["title"];
		t22044_new.punctuation = ",:[]";
		t22044_new.wordsAreIds = true;
		SourceTable t22045_new = SourceTable(<String?>["ishikawa"], 0);
		t22045_new.typeIgnoreCase = true;
		t22045_new.quotes = "";
		SourceTable t22046_new = SourceTable(<String?>["cynefin-beta"], 0);
		t22046_new.keywords = <String?>["complex", "complicated", "clear", "chaotic", "confusion", "title", "accTitle", "accDescr"];
		t22046_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22046_new.operators = <String?>["-->"];
		t22046_new.punctuation = ":";
		t22046_new.quotes = "\"'";
		SourceTable t22047_new = SourceTable(<String?>["wardley-beta"], 0);
		t22047_new.typeIgnoreCase = true;
		t22047_new.keywords = <String?>["size", "evolution", "anchor", "component", "label", "inertia", "evolve", "pipeline", "note", "annotations", "annotation", "accelerator", "deaccelerator", "build", "buy", "outsource", "market", "title", "accTitle", "accDescr"];
		t22047_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22047_new.operators = <String?>["-.->", "-->", "->", "+<>", "+<", "+>", ">"];
		t22047_new.punctuation = "[],@/(){}";
		t22047_new.quotes = "\"'";
		t22047_new.wordsAreIds = true;
		SourceTable t22048_new = SourceTable(<String?>["railroad-beta"], 0);
		t22048_new.typeIgnoreCase = true;
		t22048_new.keywords = <String?>["sequence", "choice", "optional", "oneOrMore", "zeroOrMore", "terminal", "nonterminal", "special", "title", "accTitle", "accDescr"];
		t22048_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22048_new.punctuation = "=;(,)";
		t22048_new.quotes = "\"'";
		t22048_new.blockComments = <String?>["/*", "*/"];
		t22048_new.wordsAreIds = true;
		SourceTable t22049_new = SourceTable(<String?>["railroad-ebnf-beta"], 0);
		t22049_new.typeIgnoreCase = true;
		t22049_new.keywords = <String?>["title", "accTitle", "accDescr"];
		t22049_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22049_new.operators = <String?>["::=", "="];
		t22049_new.punctuation = ";|,()[]{}?*+-";
		t22049_new.quotes = "\"'";
		t22049_new.blockComments = <String?>["(*", "*)", "/*", "*/"];
		t22049_new.wordsAreIds = true;
		SourceTable t22050_new = SourceTable(<String?>["railroad-abnf-beta"], 0);
		t22050_new.typeIgnoreCase = true;
		t22050_new.keywords = <String?>["title", "accTitle", "accDescr"];
		t22050_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22050_new.operators = <String?>["=", "/"];
		t22050_new.punctuation = "()[]*";
		t22050_new.lineComments = <String?>[";"];
		t22050_new.wordsAreIds = true;
		SourceTable t22051_new = SourceTable(<String?>["railroad-peg-beta"], 0);
		t22051_new.typeIgnoreCase = true;
		t22051_new.keywords = <String?>["title", "accTitle", "accDescr"];
		t22051_new.textKeywords = <String?>["title", "accTitle", "accDescr"];
		t22051_new.operators = <String?>["<-"];
		t22051_new.punctuation = ";/&!?*+().";
		t22051_new.quotes = "\"'";
		t22051_new.lineComments = <String?>["#"];
		t22051_new.wordsAreIds = true;
		SourceTable t22052_new = SourceTable(<String?>["eventmodeling"], 0);
		t22052_new.keywords = <String?>["tf", "timeframe", "rf", "resetframe", "entity", "data", "note", "gwt", "given", "when", "then", "rmo", "readmodel", "ui", "cmd", "command", "evt", "event", "pcr", "processor", "json", "jsobj", "figma", "salt", "uri", "md", "html", "text"];
		t22052_new.operators = <String?>["->>", "[[", "]]"];
		t22052_new.punctuation = "`.{}";
		t22052_new.quotes = "\"'";
		t22052_new.lineComments = <String?>["//"];
		t22052_new.blockComments = <String?>["/*", "*/"];
		t22052_new.wordsAreIds = true;
		return <SourceTable?>[t22016_new, t22017_new, t22018_new, t22019_new, t22020_new, t22021_new, t22022_new, t22023_new, t22024_new, t22025_new, t22026_new, t22027_new, t22028_new, t22029_new, t22030_new, t22031_new, t22032_new, t22033_new, t22034_new, t22035_new, t22036_new, t22037_new, t22038_new, t22039_new, t22040_new, t22041_new, t22042_new, t22043_new, t22044_new, t22045_new, t22046_new, t22047_new, t22048_new, t22049_new, t22050_new, t22051_new, t22052_new];
	}

	static SourceTable for_(String text, int start, int length) {
		List<SourceTable?> t22053_a = SourceTables.All;
		int t22054_o = 0;
		int t22055_n = SourceTables.All.length;
		for (int t22056_i = 0; t22056_i < t22055_n; t22056_i++) {
			SourceTable table = t22053_a[t22054_o + t22056_i]!;
			{
				List<String?> t22057_a = table.types;
				int t22058_o = 0;
				int t22059_n = table.types.length;
				for (int t22060_i = 0; t22060_i < t22059_n; t22060_i++) {
					String type = t22057_a[t22058_o + t22060_i]!;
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
