namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>
	/// A screen in the preset <c>clean</c> with a toolbar, a field, a primary button, badges of the four roles, a card
	/// with a shadow, a check box, a table, an img, a select and a dialog with a shadow, each coloured through the
	/// canvas's custom properties, and a literal colour.
	/// </summary>
	public const string Mockup =
		"mockup\npreset: clean\ncanvas: { width: 560 }\nstyle: |\n  .board { padding: 16px; gap: 12px }\n  .num { text-align: right; color: var(--muted) }\n"
		+ "  .brand { color: #8e24aa }\nbody:\n  - .toolbar:\n      - h3: Plans\n      - span.brand: Literal\n      - .spacer:\n"
		+ "      - input: { placeholder: Search }\n      - button.primary: New plan\n  - .board:\n      - .row:\n          - .chip: All\n"
		+ "          - span.badge.ok: done\n          - span.badge.warn: late\n          - span.badge.fail: failed\n          - span.badge.info: new\n"
		+ "      - .card:\n          - h4: Ship the editor\n          - p.muted: Twelve of fourteen steps are done.\n          - .row:\n"
		+ "              - input: { type: checkbox, checked: true }\n              - label: Notify the team\n              - button.danger: Delete\n"
		+ "      - table:\n          - tr:\n              - th: Plan\n              - th.num: Steps\n          - tr:\n              - td: Ship the editor\n"
		+ "              - td.num: 12 of 14\n      - .row:\n          - img: { alt: Preview }\n          - select: { value: Weekly }\n"
		+ "      - .dialog:\n          - h4: New plan\n          - .row:\n              - .spacer:\n              - button: Cancel\n"
		+ "              - button.primary: Create\n";

	/// <summary><see cref="TestLook.PrimaryColor"/> as a mockup writes it, the <c>--surface</c> of the chip and the img of <see cref="Mockup"/>.</summary>
	public const string MockupPrimaryColor = "rgb(255,224,138)";

	static partial void AddMockup(List<(string Name, string Source)> cases) => cases.Add(("mockup", Mockup));
}
