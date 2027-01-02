namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>
	/// A figure with every part it can draw: a row, a path with a point, a block at each side, a role, a mark, the kinds
	/// <c>fail</c> and <c>act</c>, a stub, code and bold words, notes, a source and what was left out.
	/// </summary>
	public const string Figure =
		"figure How a key is replaced\nsubtitle: A house with one locksmith.\nrole work = active: someone works on it\nmark form: Needs a form\n"
		+ "row: Before\n  Lost: The key is gone.\n  Search: Nobody finds it.\n  note: Most keys turn up.\n"
		+ "path: From the report to the key\n  reported [form]: The tenant says which key is gone.\n  > it is on the list > (who pays)\n"
		+ "  cut [work]: The locksmith cuts `key 7` **twice**.\n  > it fits\n  handed over [end]: The tenant signs.\n"
		+ "left: While it waits\n  asked: The owner answers.\n  (who pays) -> asked: the owner pays\n  act asked -> cut: agreed\n"
		+ "right:\n  broken [form]: The blank broke.\n  dropped [end]: No key is made.\n  fail cut -> broken: it snaps\n  broken -> cut: a new blank\n  any -> dropped: the key turns up\n"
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

	static partial void AddFigure(List<(string Name, string Source)> cases)
	{
		cases.Add(("figure", Figure));
		cases.Add(("figure-questions", FigureQuestions));
	}
}
