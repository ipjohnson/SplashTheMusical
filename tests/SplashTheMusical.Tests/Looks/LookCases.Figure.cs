namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>
	/// A figure with every part it can draw: a row, a path with a point, a block at each side, a role, a mark, the kinds
	/// <c>fail</c> and <c>act</c>, a stub, code and bold words, a table, notes, a source and what was left out.
	/// </summary>
	public const string Figure =
		"figure How a key is replaced\nsubtitle: A house with one locksmith.\nrole work = active: someone works on it\nmark form: Needs a form\n"
		+ "row: Before\n  Lost: The key is gone.\n  Search: Nobody finds it.\n  note: Most keys turn up.\n"
		+ "path: From the report to the key\n  reported [form]: The tenant says which key is gone.\n  > it is on the list > (who pays)\n"
		+ "  cut [work]: The locksmith cuts `key 7` **twice**.\n  > it fits\n  handed over [end]: The tenant signs.\n"
		+ "left: While it waits\n  asked: The owner answers.\n  (who pays) -> asked: the owner pays\n  act asked -> cut: agreed\n"
		+ "right:\n  broken [form]: The blank broke.\n  dropped [end]: No key is made.\n  fail cut -> broken: it snaps\n  broken -> cut: a new blank\n  any -> dropped: the key turns up\n"
		+ "table: What it costs\n  Lock: **Front door** | **Cellar**\n  A new key: 12 euros | 5 euros, or `none` when the old one is found\n"
		+ "notes:\n  Spare keys: One stays at the desk.\nsource: The notice at the desk\nleftout: The front door\n";

	/// <summary>
	/// Questions over outcomes with every part they can have: headings, roles, an end, a mark, rows, a note, texts at the
	/// ends of rows, code and bold words, a traced case, notes, a source and what was left out.
	/// </summary>
	public const string FigureQuestions =
		"figure Who gets the spare key?\nsubtitle: A house with one locksmith.\nrole kept = good: it stays here\nrole asked = ask: a person decides\nmark form: Needs a form\n"
		+ "outcomes: What happens\n  key box [kept, form]: The key goes back into `box 2`.\n    Who: The porter\n    Takes: 1 minute\n"
		+ "  owner [asked]: The owner **calls** back.\n    Who: The owner\n    a row with no heading\n    note: Not on Sundays.\n  bin [end]: The key is melted.\n"
		+ "questions: What the porter asks\n  Does the key fit a door?\n    Yes, `door 7` -> key box: with its number\n    Yes, but **nobody** knows whose -> owner\n"
		+ "  Is it broken?\n    Yes -> bin\n    No -> owner: with a photo\n"
		+ "trace Yes, but **nobody** knows whose: A key from a coat.\nnotes:\n  Spare keys: One stays at the desk.\nsource: The notice at the desk\nleftout: The front door\n";

	/// <summary>
	/// A figure of tracks with every part they can draw: a group of stages and a stage in none, a stage passed by, a role, a
	/// mark, a wait and an end beside a stage, a line back in the tone of its kind and one with no kind, rows, and a table.
	/// </summary>
	public const string FigureTracks =
		"figure Two ways to get a key\nsubtitle: A house with one locksmith.\nrole work = active: someone works on it\nmark form: Needs a form\n"
		+ "stages: What a key passes\n  At the desk\n    asked for\n    agreed: The owner knows\n  cut\n  handed over\n"
		+ "track A new key: The locksmith has no `pattern`.\n  asked for [form]: The tenant comes to the desk.\n  agreed\n  beside agreed as refused [end]: The tenant has **three** keys.\n"
		+ "  cut [work]: The locksmith makes a pattern.\n    Takes: two days\n  beside cut as waiting for a blank [wait]: None is in the drawer.\n  handed over [end]\n"
		+ "  fail cut -> asked for: it snaps, once at most\n  agreed -> agreed: asked again\n"
		+ "track A copy: The old key is there.\n  asked for\n  cut as copied [work]: In the shop.\n  handed over\n"
		+ "table: In words\n  It takes: 3 days | `10 min`\nnotes:\n  Spare keys: One stays at the desk.\n";

	/// <summary>
	/// A figure of lanes with every part they can draw: named rows and none, spans that overlap, a wait, one that runs on, a
	/// role, a mark, texts in a bar, beside one and under the picture, moments that lead up, down and nowhere, and notes.
	/// </summary>
	public const string FigureLanes =
		"figure Who waits for a key\nsubtitle: A house with one locksmith.\nrole work = active: someone works on it\nmark form: Needs a form\ntime 08:00 .. 09:00, tick 10 min\n"
		+ "lane The desk: One porter\n  asks for a key [wait] 08:05 .. 08:20: The tenant has **three** keys.\n  asks again [wait, form] 08:10 .. 08:48\n  signs 08:48 .. 08:50: In the book `keys`.\n"
		+ "  at 08:20 -> The shop: a new key\n  note: It opens at eight.\n"
		+ "lane The shop\n  Front\n    cuts the key [work] 08:20 .. 08:32: From the pattern.\n    cuts it again [work] 08:36 .. 08:46\n  Back: The store\n    looks for a blank [work, form] 08:32 .. 08:36: There is one left.\n    counts the blanks 08:50 ..\n"
		+ "  fail at 08:32: it snaps\n  at 08:46 -> The desk: it fits\n"
		+ "notes:\n  Spare keys: One stays at the desk.\nsource: The notice at the desk\nleftout: The front door\n";

	/// <summary>
	/// Lanes with a strip and panels with every part these can draw: texts in a part of the strip, over it and under the
	/// picture, a wait and a role in it, panels with a break and with none between them, and spans torn at either side.
	/// </summary>
	public const string FigurePanels =
		"figure Two busy minutes\nsubtitle: A house with one locksmith.\nrole work = active: someone works on it\nrole stuck = fail: nobody can get in\nmark form: Needs a form\ntime 08:00 .. 18:00, tick 1 h\n"
		+ "strip The day: As the `porter` saw it\n  quiet 08:00 .. 11:59: Nobody **asks**.\n  locked out [stuck] .. 12:01: 2 min\n  lunch [wait] .. 16:00\n  new key [work, form] .. 16:02: 2 min\n  quiet again .. 18:00\n"
		+ "panels: What happened\n  11:59 .. 12:01, tick 30 s: The door falls shut\n  break: nearly 4 h in which the **shop** is closed\n  15:59 .. 16:01: The `key 7`\n  16:01 .. 16:05, tick 1 min\n"
		+ "lane The door\n  open 08:00 .. 11:59:40: With a stone.\n  locked [stuck, wait] .. 16:02: Nobody gets in.\n  open 16:02 ..\n  fail at 11:59:40 -> The desk: a bang\n  at 12:00: the bell\n"
		+ "lane The desk\n  Front\n    asks for a key [form] 11:59:40 .. 12:00:30\n  Back: The store\n    cuts the key [work] 15:59:30 .. 16:02: From the pattern.\n  at 16:02 -> The door: it fits\n"
		+ "notes:\n  Spare keys: One stays at the desk.\n";

	/// <summary>
	/// A map with every part it can draw: a heading, a group in a group, a group with a role, one below another, a part in
	/// no group, a store, a folder, an end, a role, a mark, notes and rows of a group and of a part, and a step of two routes.
	/// </summary>
	public const string FigureMap =
		"figure Where a key is cut\nsubtitle: A house with one locksmith.\nrole work = active: someone works on it\nrole away = other: outside the house\nmark form: Needs a form\n"
		+ "map: Who has what\n  The house: Three **floors**.\n    Ground floor: Open to all.\n      note: The door is `door 7`.\n      Desk [form]: The porter sits here.\n      Key box [store]: One of each key.\n        note: It is locked at night.\n"
		+ "    Office [work]: The owner works here.\n  The shop [away]: In town.\n    Bench [work]: The locksmith cuts `key 7`.\n    Patterns [folder, form]: A drawing of each key.\n"
		+ "  The cellar below The shop: Nobody is there.\n    Scrap bin [end]: Old keys are melted.\n  Van: Brings the blanks.\n"
		+ "route A new key: From the desk and back\n  Desk -> Office: The porter asks.\n  Desk -> Bench: The porter brings the old key.\n  Bench -> Patterns -> Key box: The new key comes back.\nroute The old key\n  Bench -> Scrap bin: It is worn.\n  Desk -> Bench\n"
		+ "blocks:\n  Key box:\n    Holds: 40 keys\n    a row with no heading\n  The shop:\n    Open: until `6 pm`\n"
		+ "notes:\n  Spare keys: One stays at the desk.\nsource: The notice at the desk\nleftout: The front door\n";

	/// <summary>
	/// Two chains with every part they can have: headings, a frame that is open and one that is closed, roles, marks, an end,
	/// rows, a note, code and bold words, a block in both chains, one in both that holds others, and notes. A card, an open frame, a closed
	/// one and both blocks on the seam outlive what holds them.
	/// </summary>
	public const string FigureNest =
		"figure Who keeps a key\nsubtitle: A house with one locksmith.\nrole person = ask: who keeps it\nrole place = active: where it hangs\nmark form: Needs a form\n"
		+ "nest Who keeps it\n  Owner [person]: Lives on the **top** floor.\n    Safe [outlives]: In the wall.\n    Drawer [outlives]: In the hall.\n      Bulb: For the lamp.\n    Porter [person, form, outlives]: At the desk until 6 pm.\n      `key 7`\n      Key ring: A ring of steel.\n"
		+ "        Tag: Blue.\n        Whistle [end]: Nobody uses it.\n  Locksmith: Has a copy of each.\n    Patterns: In a drawer.\n"
		+ "nest Where it hangs\n  House [place]: Three floors.\n    Board [place]: Behind the `desk`.\n      `key 7`\n      Key ring\n    Letter boxes: 12 of them.\n"
		+ "blocks:\n  `key 7` [form, outlives]: Opens the front door.\n    Cut: twice\n    a row with no heading\n    note: One is lost.\n  Key ring [place, outlives]:\n    Holds: 9 keys\n  House:\n    Built: 1920\nnotes:\n  Spare keys: One stays at the desk.\n";

	static partial void AddFigure(List<(string Name, string Source)> cases)
	{
		cases.Add(("figure", Figure));
		cases.Add(("figure-questions", FigureQuestions));
		cases.Add(("figure-tracks", FigureTracks));
		cases.Add(("figure-lanes", FigureLanes));
		cases.Add(("figure-panels", FigurePanels));
		cases.Add(("figure-map", FigureMap));
		cases.Add(("figure-nest", FigureNest));
	}
}
