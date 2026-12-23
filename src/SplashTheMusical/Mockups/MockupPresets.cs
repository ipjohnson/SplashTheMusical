namespace SplashTheMusical.Mockups;

/// <summary>
/// STM's own stylesheets for a mockup, each written in the subset a source's <c>style</c> is: the tags' defaults, which
/// sit under every preset, and the presets a source names.
/// </summary>
internal static class MockupPresets
{
	public const string Default = "wireframe";

	public const string Clean = "clean";

	/// <summary>The defaults of the canvas and of the tags, which the preset <c>none</c> draws alone.</summary>
	internal const string TagsText = """
		:root { background: var(--bg); color: var(--text); font-family: var(--font) }
		h1 { font-size: 28px; font-weight: bold }
		h2 { font-size: 22px; font-weight: bold }
		h3 { font-size: 17px; font-weight: bold }
		h4 { font-size: 15px; font-weight: bold }
		h5 { font-size: 14px; font-weight: bold }
		h6 { font-size: 12px; font-weight: bold }
		strong, b { font-weight: bold }
		em, i { font-style: italic }
		u { text-decoration: underline }
		s { text-decoration: line-through }
		mark { background: #ffff00; color: #000000 }
		code, kbd, pre { font-family: var(--mono) }
		pre { white-space: pre }
		blockquote, figure { margin: 1em 40px }
		small { font-size: 12px }
		a { color: var(--accent); text-decoration: underline }
		ul, ol { padding-left: 24px }
		ul { list-style-type: disc }
		ol { list-style-type: decimal }
		button { flex-direction: row; align-items: center; justify-content: center }
		hr { border-top: 1px solid var(--border) }
		input, select { width: 200px; height: 32px; min-width: 0; min-height: 0 }
		textarea { width: 300px; height: 80px; min-width: 0; min-height: 0 }
		input[type=checkbox], input[type=radio] { width: 16px; height: 16px; flex: none }
		img { width: 160px; height: 120px; min-width: 0; min-height: 0 }
		icon { width: 20px; height: 20px; flex: none }
		th { font-weight: bold }
		fieldset { margin: 0 2px; padding: 0.35em 0.75em 0.625em; border: 2px solid var(--border) }
		legend { padding: 0 2px }
		caption { text-align: center }
		summary { padding-left: 1em }
		progress { width: 160px; height: 16px; min-width: 0; min-height: 0; border-radius: 8px; background: var(--border); color: var(--accent) }
		""";

	internal const string WireframeText = """
		:root { font-size: 14px; line-height: 1.4 }
		h1, h2, h3, h4, h5, h6 { line-height: 1.25 }
		button { padding: 6px 12px; border: 1px solid var(--border); border-radius: var(--radius); background: var(--surface); white-space: nowrap }
		input, select, textarea { padding: 0 8px; border: 1px solid var(--border); border-radius: var(--radius); background: var(--bg) }
		select { padding-right: 28px }
		textarea { padding: 6px 8px }
		input[type=checkbox], input[type=radio] { padding: 0; border-color: var(--muted) }
		input[type=radio] { border-radius: 50% }
		input[checked] { background: var(--accent); border-color: var(--accent); color: var(--on-accent) }
		img { border: 1px solid var(--border); background: var(--surface); color: var(--muted) }
		th, td { padding: 6px 8px; border-bottom: 1px solid var(--border) }
		th { background: var(--surface) }
		.row { flex-direction: row; align-items: center; gap: 8px }
		.grow, .spacer { flex: 1 }
		.window { border: 1px solid var(--border); border-radius: var(--radius); background: var(--bg); overflow: hidden }
		.panel { padding: 12px; gap: 8px; border: 1px solid var(--border); border-radius: var(--radius) }
		.card { padding: 12px; gap: 6px; background: var(--surface); border: 1px solid var(--border); border-radius: var(--radius) }
		.dialog, dialog { padding: 16px; gap: 12px; background: var(--bg); border: 1px solid var(--border); border-radius: var(--radius); box-shadow: 0 4px rgba(0, 0, 0, 0.15) }
		.overlay { position: absolute; top: 0; right: 0; bottom: 0; left: 0; background: rgba(0, 0, 0, 0.35); justify-content: center; align-items: center }
		.toolbar { flex-direction: row; align-items: center; gap: 8px; padding: 8px 12px; background: var(--surface); border-bottom: 1px solid var(--border) }
		.sidebar { padding: 12px; gap: 4px; background: var(--surface); border-right: 1px solid var(--border) }
		.tabs { flex-direction: row; gap: 4px; border-bottom: 1px solid var(--border) }
		.tab { padding: 6px 12px; color: var(--muted) }
		.tab.selected { color: var(--text); background: transparent; border-bottom: 2px solid var(--accent) }
		.list { border: 1px solid var(--border); border-radius: var(--radius); overflow: hidden }
		.item { flex-direction: row; align-items: center; gap: 8px; padding: 8px 12px; border-bottom: 1px solid var(--border) }
		.list > .item:last-child { border-bottom: none }
		.chip { align-self: flex-start; padding: 2px 8px; border: 1px solid var(--border); border-radius: 10px; font-size: 12px }
		.badge { align-self: flex-start; padding: 2px 8px; border-radius: 10px; background: var(--accent); color: var(--on-accent); font-size: 12px; font-weight: bold }
		.avatar { width: 32px; height: 32px; border-radius: 50%; background: var(--border); align-items: center; justify-content: center }
		.selected { background: var(--border) }
		.disabled { opacity: 0.5 }
		.primary { background: var(--accent); color: var(--on-accent); border-color: var(--accent) }
		.danger { color: var(--fail); border-color: var(--fail) }
		.muted { color: var(--muted) }
		.ok { color: var(--ok) }
		.warn { color: var(--warn) }
		.fail { color: var(--fail) }
		.info { color: var(--info) }
		.badge.ok { background: var(--ok); color: var(--on-accent) }
		.badge.warn { background: var(--warn); color: var(--on-accent) }
		.badge.fail { background: var(--fail); color: var(--on-accent) }
		.badge.info { background: var(--info); color: var(--on-accent) }
		.icon-button { position: relative; width: 36px; height: 36px; padding: 0; border-color: transparent; border-radius: 50%; background: transparent; flex: none }
		.icon-button-badge { position: absolute; top: 2px; right: 2px }
		.badge.small { width: 6px; height: 6px; padding: 0; border-radius: 3px }
		.app-bar { min-height: 52px }
		.app-bar-text { flex: 1; min-width: 0; gap: 2px }
		.app-bar-headline { font-size: 18px }
		.app-bar-subtitle { font-size: 12px; color: var(--muted) }
		.app-bar.center-aligned .app-bar-text { align-items: center; text-align: center }
		.app-bar.medium-flexible, .app-bar.large-flexible { position: relative; align-items: flex-start; justify-content: flex-end; padding-bottom: 48px }
		.app-bar.large-flexible { padding-bottom: 72px }
		.app-bar.medium-flexible .app-bar-leading-button, .app-bar.large-flexible .app-bar-leading-button { margin-right: auto }
		.app-bar.medium-flexible .app-bar-text, .app-bar.large-flexible .app-bar-text { position: absolute; left: 12px; right: 12px; bottom: 8px }
		.app-bar.medium-flexible .app-bar-headline { font-size: 22px }
		.app-bar.large-flexible .app-bar-headline { font-size: 28px }
		.navigation-rail { width: 80px; padding: 12px 0; gap: 12px; align-items: center; flex: none; background: var(--surface); border-right: 1px solid var(--border) }
		.navigation-rail > .navigation-destination { align-self: stretch }
		.navigation-rail.expanded { width: 220px; padding: 12px; gap: 4px; align-items: stretch }
		.navigation-rail.expanded > .navigation-rail-menu { margin-left: 4px }
		.navigation-bar { flex-direction: row; padding: 8px 0 12px; background: var(--surface); border-top: 1px solid var(--border) }
		.navigation-bar > .navigation-destination { flex: 1 }
		.navigation-drawer { width: 240px; gap: 2px; flex: none }
		.navigation-drawer.modal { position: absolute; top: 0; bottom: 0; left: 0; border-right: none; box-shadow: 4px 0 rgba(0, 0, 0, 0.15) }
		.navigation-drawer-headline { padding: 8px 12px; font-size: 14px; color: var(--muted) }
		.navigation-destination { align-items: center; gap: 4px; font-size: 12px; color: var(--muted) }
		.navigation-destination.selected { background: transparent; color: var(--text) }
		.navigation-destination-active-indicator { position: relative; flex-direction: row; align-items: center; justify-content: center; width: 56px; height: 32px; border-radius: 16px }
		.navigation-destination.selected .navigation-destination-active-indicator { background: var(--border) }
		.navigation-destination-badge { position: absolute; top: 0; left: 30px; padding: 0 4px; font-size: 10px }
		.navigation-destination-badge.small { top: 4px; left: 34px; padding: 0 }
		.navigation-rail.expanded .navigation-destination, .navigation-bar.horizontal .navigation-destination, .navigation-drawer .navigation-destination { flex-direction: row; gap: 8px }
		.navigation-rail.expanded .navigation-destination, .navigation-drawer .navigation-destination { position: relative; height: 40px; padding: 0 12px; border-radius: 20px; font-size: 14px }
		.navigation-rail.expanded .navigation-destination .navigation-destination-active-indicator, .navigation-drawer .navigation-destination .navigation-destination-active-indicator { position: static; width: auto; height: auto; background: transparent }
		.navigation-rail.expanded .navigation-destination.selected, .navigation-drawer .navigation-destination.selected { background: var(--border) }
		.navigation-drawer .navigation-destination-badge { top: 0; right: 12px; left: auto; padding: 0; background: transparent; color: var(--muted); font-size: 12px; line-height: 40px }
		.navigation-bar.horizontal .navigation-destination { justify-content: center }
		.navigation-bar.horizontal .navigation-destination-active-indicator { width: 32px }
		.tab { position: relative; align-items: center; gap: 2px }
		.tab-badge { position: absolute; top: 2px; right: -4px; padding: 0 4px; font-size: 10px }
		.tab-badge.small { top: 6px; right: 4px; padding: 0 }
		.tabs.secondary .tab { flex-direction: row; gap: 6px }
		.tabs.secondary .tab.selected { border-bottom-width: 1px }
		.card-image { width: 100% }
		.card-headline { font-size: 16px }
		.card-subhead { font-size: 12px; color: var(--muted) }
		.card-supporting-text { margin: 0 }
		.card-buttons { flex-direction: row; flex-wrap: wrap; justify-content: flex-end; column-gap: 8px; margin-top: -6px }
		.card-buttons > :nth-child(odd), .card-buttons > :nth-child(even) { margin-top: 8px }
		.card.elevated { border-color: transparent; background: var(--bg); box-shadow: 0 2px rgba(0, 0, 0, 0.15) }
		.card.filled { border-color: transparent; background: var(--border) }
		.card.outlined { background: var(--bg) }
		.list.segmented { gap: 4px; border: none; border-radius: 0; overflow: visible }
		.list.segmented > .item { border: 1px solid var(--border); border-radius: var(--radius) }
		.list-item { min-height: 48px }
		.list-item-text { flex: 1; min-width: 0; gap: 2px }
		.list-item-supporting-text, .list-item-trailing-supporting-text { font-size: 12px; color: var(--muted) }
		.list-item-leading-video-thumbnail { width: 80px; height: 56px }
		.list-item-leading-avatar-container { flex: none }
		.list-item-leading-icon, .list-item-trailing-icon { color: var(--muted) }
		.navigation-destination-icon, .tab-icon, .icon-button-icon { flex: none }
		.navigation-destination-label-text, .tab-label { white-space: nowrap }
		.list-item-headline { font-weight: normal }
		.dialog-divider { margin: 0 }
		.list-item.selected .list-item-supporting-text, .list-item.selected .list-item-trailing-supporting-text, .navigation-drawer .navigation-destination.selected .navigation-destination-badge { color: var(--text) }
		.dialog-container { width: 320px }
		.dialog-icon { align-self: center; width: 24px; height: 24px }
		.dialog-headline { font-size: 18px }
		.dialog-supporting-text { color: var(--muted) }
		.dialog-buttons { flex-direction: row; flex-wrap: wrap; justify-content: flex-end; column-gap: 8px; margin-top: -12px }
		.dialog-buttons > :nth-child(odd), .dialog-buttons > :nth-child(even) { margin-top: 12px }
		.dialog-scrim.full-screen .dialog-container { flex: 1; align-self: stretch; width: auto; border: none; border-radius: 0; box-shadow: none }
		.menu { align-self: flex-start; min-width: 160px; padding: 4px 0; background: var(--bg); border: 1px solid var(--border); border-radius: var(--radius); box-shadow: 0 2px rgba(0, 0, 0, 0.15) }
		.menu > .item { min-height: 32px; padding: 6px 12px; border-bottom: none }
		.menu > .divider { margin: 4px 0 }
		.divider.inset { margin-left: 16px }
		.divider.middle-inset { margin-left: 16px; margin-right: 16px }
		.divider.vertical { align-self: stretch; border-top: none; border-left: 1px solid var(--border) }
		.data-table { border: 1px solid var(--border); border-radius: var(--radius); overflow: hidden }
		.data-table-table { width: 100% }
		.data-table th, .data-table td { text-align: left }
		.data-table tr:last-child td { border-bottom: none }
		.data-table-pagination { padding: 6px 8px; border-top: 1px solid var(--border); font-size: 12px; color: var(--muted); text-align: right }
		""";

	/// <summary>A neutral finished interface: white surfaces with soft shadows, rounder corners and a blue accent.</summary>
	internal const string CleanText = """
		:root { font-size: 14px; line-height: 1.5 }
		h1, h2, h3, h4, h5, h6 { line-height: 1.3 }
		button { padding: 8px 14px; border: 1px solid var(--border); border-radius: var(--radius); background: var(--bg); font-weight: bold; white-space: nowrap }
		input, select, textarea { padding: 0 10px; border: 1px solid var(--border); border-radius: var(--radius); background: var(--bg) }
		select { padding-right: 30px }
		textarea { padding: 8px 10px }
		input[type=checkbox], input[type=radio] { padding: 0; border-color: var(--muted); border-radius: 4px }
		input[type=radio] { border-radius: 50% }
		input[checked] { background: var(--accent); border-color: var(--accent); color: var(--on-accent) }
		img { border-radius: var(--radius); background: var(--surface); color: var(--muted) }
		th, td { padding: 10px 12px; border-bottom: 1px solid var(--border) }
		th { color: var(--muted) }
		.row { flex-direction: row; align-items: center; gap: 12px }
		.grow, .spacer { flex: 1 }
		.window { border: 1px solid var(--border); border-radius: var(--radius); background: var(--bg); box-shadow: 0 2px rgba(0, 0, 0, 0.08); overflow: hidden }
		.panel { padding: 16px; gap: 12px; background: var(--surface); border-radius: var(--radius) }
		.card { padding: 16px; gap: 8px; background: var(--bg); border: 1px solid var(--border); border-radius: var(--radius); box-shadow: 0 1px rgba(0, 0, 0, 0.08) }
		.dialog, dialog { padding: 24px; gap: 16px; background: var(--bg); border-radius: 12px; box-shadow: 0 8px rgba(0, 0, 0, 0.2) }
		.overlay { position: absolute; top: 0; right: 0; bottom: 0; left: 0; background: rgba(15, 20, 30, 0.45); justify-content: center; align-items: center }
		.toolbar { flex-direction: row; align-items: center; gap: 12px; padding: 12px 16px; background: var(--bg); border-bottom: 1px solid var(--border) }
		.sidebar { padding: 16px 12px; gap: 4px; background: var(--surface); border-right: 1px solid var(--border) }
		.tabs { flex-direction: row; gap: 20px; border-bottom: 1px solid var(--border) }
		.tab { padding: 10px 2px; color: var(--muted); font-weight: bold }
		.tab.selected { color: var(--accent); background: transparent; border-bottom: 2px solid var(--accent) }
		.list { border: 1px solid var(--border); border-radius: var(--radius); background: var(--bg); overflow: hidden }
		.item { flex-direction: row; align-items: center; gap: 12px; padding: 10px 16px; border-bottom: 1px solid var(--border) }
		.list > .item:last-child { border-bottom: none }
		.sidebar > .item { padding: 8px 12px; border-bottom: none; border-radius: var(--radius) }
		.chip { align-self: flex-start; padding: 2px 10px; border: 1px solid var(--border); border-radius: 12px; background: var(--surface); font-size: 12px }
		.badge { align-self: flex-start; padding: 2px 8px; border-radius: 10px; background: var(--accent); color: var(--on-accent); font-size: 12px; font-weight: bold }
		.avatar { width: 32px; height: 32px; border-radius: 50%; background: var(--accent); color: var(--on-accent); font-weight: bold; align-items: center; justify-content: center }
		.selected { background: var(--surface); color: var(--accent) }
		.disabled { opacity: 0.45 }
		.primary { background: var(--accent); color: var(--on-accent); border-color: var(--accent) }
		.danger { color: var(--fail); border-color: var(--fail) }
		.muted { color: var(--muted) }
		.ok { color: var(--ok) }
		.warn { color: var(--warn) }
		.fail { color: var(--fail) }
		.info { color: var(--info) }
		.badge.ok { background: var(--ok); color: var(--on-accent) }
		.badge.warn { background: var(--warn); color: var(--on-accent) }
		.badge.fail { background: var(--fail); color: var(--on-accent) }
		.badge.info { background: var(--info); color: var(--on-accent) }
		.icon-button { position: relative; width: 40px; height: 40px; padding: 0; border-color: transparent; border-radius: 50%; background: transparent; flex: none }
		.icon-button-badge { position: absolute; top: 2px; right: 2px }
		.badge.small { width: 6px; height: 6px; padding: 0; border-radius: 3px }
		.app-bar { min-height: 64px }
		.app-bar-text { flex: 1; min-width: 0; gap: 2px }
		.app-bar-headline { font-size: 20px }
		.app-bar-subtitle { font-size: 13px; font-weight: normal; color: var(--muted) }
		.app-bar.center-aligned .app-bar-text { align-items: center; text-align: center }
		.app-bar.medium-flexible, .app-bar.large-flexible { position: relative; align-items: flex-start; justify-content: flex-end; padding-bottom: 56px }
		.app-bar.large-flexible { padding-bottom: 84px }
		.app-bar.medium-flexible .app-bar-leading-button, .app-bar.large-flexible .app-bar-leading-button { margin-right: auto }
		.app-bar.medium-flexible .app-bar-text, .app-bar.large-flexible .app-bar-text { position: absolute; left: 16px; right: 16px; bottom: 12px }
		.app-bar.medium-flexible .app-bar-headline { font-size: 24px }
		.app-bar.large-flexible .app-bar-headline { font-size: 32px }
		.navigation-rail { width: 88px; padding: 16px 0; gap: 12px; align-items: center; flex: none; background: var(--bg); border-right: 1px solid var(--border) }
		.navigation-rail > .navigation-destination { align-self: stretch }
		.navigation-rail.expanded { width: 240px; padding: 16px 12px; gap: 4px; align-items: stretch }
		.navigation-rail.expanded > .navigation-rail-menu { margin-left: 4px }
		.navigation-bar { flex-direction: row; padding: 12px 0 16px; background: var(--surface); border-top: 1px solid var(--border) }
		.navigation-bar > .navigation-destination { flex: 1 }
		.navigation-drawer { width: 260px; gap: 2px; flex: none }
		.navigation-drawer.modal { position: absolute; top: 0; bottom: 0; left: 0; border-right: none; box-shadow: 4px 0 rgba(0, 0, 0, 0.12) }
		.navigation-drawer-headline { padding: 12px 16px; font-size: 14px; color: var(--muted) }
		.navigation-destination { align-items: center; gap: 4px; font-size: 12px; font-weight: bold; color: var(--muted) }
		.navigation-destination.selected { background: transparent; color: var(--text) }
		.navigation-destination-active-indicator { position: relative; flex-direction: row; align-items: center; justify-content: center; width: 56px; height: 32px; border-radius: 16px }
		.navigation-destination.selected .navigation-destination-active-indicator { background: var(--surface) }
		.navigation-destination-badge { position: absolute; top: 0; left: 30px; padding: 0 5px; font-size: 10px }
		.navigation-destination-badge.small { top: 4px; left: 34px; padding: 0 }
		.navigation-rail.expanded .navigation-destination, .navigation-bar.horizontal .navigation-destination, .navigation-drawer .navigation-destination { flex-direction: row; gap: 12px }
		.navigation-rail.expanded .navigation-destination, .navigation-drawer .navigation-destination { position: relative; height: 44px; padding: 0 16px; border-radius: 22px; font-size: 14px }
		.navigation-rail.expanded .navigation-destination .navigation-destination-active-indicator, .navigation-drawer .navigation-destination .navigation-destination-active-indicator { position: static; width: auto; height: auto; background: transparent }
		.navigation-rail.expanded .navigation-destination.selected, .navigation-drawer .navigation-destination.selected { background: var(--surface) }
		.navigation-drawer .navigation-destination-badge { top: 0; right: 16px; left: auto; padding: 0; background: transparent; color: var(--muted); font-size: 12px; line-height: 44px }
		.navigation-bar.horizontal .navigation-destination { justify-content: center }
		.navigation-bar.horizontal .navigation-destination-active-indicator { width: 32px }
		.tab { position: relative; align-items: center; gap: 4px }
		.tab-badge { position: absolute; top: 4px; right: -12px; padding: 0 5px; font-size: 10px }
		.tab-badge.small { top: 8px; right: -8px; padding: 0 }
		.tabs.secondary .tab { flex-direction: row; gap: 8px }
		.tabs.secondary .tab.selected { border-bottom-width: 1px }
		.card-image { width: 100% }
		.card-headline { font-size: 17px }
		.card-subhead { font-size: 13px; color: var(--muted) }
		.card-supporting-text { margin: 0 }
		.card-buttons { flex-direction: row; flex-wrap: wrap; justify-content: flex-end; column-gap: 8px; margin-top: -8px }
		.card-buttons > :nth-child(odd), .card-buttons > :nth-child(even) { margin-top: 12px }
		.card.elevated { border-color: transparent; box-shadow: 0 2px rgba(0, 0, 0, 0.12) }
		.card.filled { border-color: transparent; background: var(--surface); box-shadow: none }
		.card.outlined { box-shadow: none }
		.list.segmented { gap: 6px; border: none; border-radius: 0; background: transparent; overflow: visible }
		.list.segmented > .item { border: 1px solid var(--border); border-radius: var(--radius); background: var(--bg) }
		.list-item { min-height: 56px }
		.list-item-text { flex: 1; min-width: 0; gap: 2px }
		.list-item-supporting-text, .list-item-trailing-supporting-text { font-size: 13px; color: var(--muted) }
		.list-item-leading-video-thumbnail { width: 96px; height: 64px }
		.list-item-leading-avatar-container { flex: none }
		.list-item-leading-icon, .list-item-trailing-icon { color: var(--muted) }
		.navigation-destination-icon, .tab-icon, .icon-button-icon { flex: none }
		.navigation-destination-label-text, .tab-label { white-space: nowrap }
		.list-item-headline { font-weight: normal }
		.dialog-divider { margin: 0 }
		.list-item.selected { color: var(--text) }
		.dialog-container { width: 360px }
		.dialog-icon { align-self: center; width: 24px; height: 24px; color: var(--accent) }
		.dialog-headline { font-size: 20px }
		.dialog-supporting-text { color: var(--muted) }
		.dialog-buttons { flex-direction: row; flex-wrap: wrap; justify-content: flex-end; column-gap: 8px; margin-top: -16px }
		.dialog-buttons > :nth-child(odd), .dialog-buttons > :nth-child(even) { margin-top: 16px }
		.dialog-scrim.full-screen .dialog-container { flex: 1; align-self: stretch; width: auto; border-radius: 0; box-shadow: none }
		.menu { align-self: flex-start; min-width: 180px; padding: 6px 0; background: var(--bg); border: 1px solid var(--border); border-radius: var(--radius); box-shadow: 0 4px rgba(0, 0, 0, 0.12) }
		.menu > .item { min-height: 36px; padding: 8px 16px; border-bottom: none }
		.menu > .divider { margin: 6px 0 }
		.divider.inset { margin-left: 16px }
		.divider.middle-inset { margin-left: 16px; margin-right: 16px }
		.divider.vertical { align-self: stretch; border-top: none; border-left: 1px solid var(--border) }
		.data-table { border: 1px solid var(--border); border-radius: var(--radius); background: var(--bg); overflow: hidden }
		.data-table-table { width: 100% }
		.data-table th, .data-table td { text-align: left }
		.data-table tr:last-child td { border-bottom: none }
		.data-table-pagination { padding: 8px 12px; border-top: 1px solid var(--border); font-size: 12px; color: var(--muted); text-align: right }
		""";

	/// <summary>
	/// The classes <c>wireframe</c> and <c>clean</c> each give, in groups, with what each group is. <see cref="MockupReference"/>
	/// prints it.
	/// </summary>
	internal static readonly (string[] Classes, string Are)[] ClassGroups = BuildClassGroups();

	private static (string[] Classes, string Are)[] BuildClassGroups() =>
	[
		(["row", "grow", "spacer"], "A row with a gap and its items centred, a box that takes the free space, and an empty one"),
		(["window", "panel", "card", "dialog"], "Surfaces with a border or a shadow"),
		(["overlay"], "A dimmed layer over the whole canvas, which centres what it holds, such as a .dialog"),
		(["toolbar", "sidebar", "tabs", "tab", "list", "item"], "Navigation and lists. A .toolbar, a .tabs and an .item are rows"),
		(["chip", "badge", "avatar"], "Small parts"),
		(["selected", "disabled", "primary", "danger", "muted"], "States of a part"),
		(["ok", "warn", "fail", "info"], "The colours of the four roles. On a .badge, its fill"),
	];

	private static readonly string[] AllNames = BuildAllNames();

	private static string[] BuildAllNames() => [Default, Clean, "none"];

	private static readonly MockupRule[] Tags = Read(TagsText);

	private static readonly MockupRule[] Wireframe = Read(WireframeText);

	private static readonly MockupRule[] CleanRules = Read(CleanText);

	// Each custom property with its light and its dark value. wireframe and none draw in greys.
	private static readonly (string Name, string Light, string Dark)[] Greys = BuildGreys();

	private static (string Name, string Light, string Dark)[] BuildGreys() =>
	[
		("--bg", "#ffffff", "#1e1e1e"),
		("--surface", "#f4f4f4", "#2b2b2b"),
		("--text", "#222222", "#e8e8e8"),
		("--muted", "#707070", "#a0a0a0"),
		("--border", "#c2c2c2", "#5a5a5a"),
		("--accent", "#444444", "#d6d6d6"),
		("--on-accent", "#ffffff", "#1e1e1e"),
		("--ok", "#2e7d32", "#66bb6a"),
		("--warn", "#b26a00", "#ffb74d"),
		("--fail", "#c62828", "#ef5350"),
		("--info", "#1565c0", "#64b5f6"),
		("--radius", "4px", "4px"),
		("--font", "sans-serif", "sans-serif"),
		("--mono", "monospace", "monospace"),
	];

	private static readonly (string Name, string Light, string Dark)[] CleanColours = BuildCleanColours();

	private static (string Name, string Light, string Dark)[] BuildCleanColours() =>
	[
		("--bg", "#ffffff", "#16181d"),
		("--surface", "#f5f7fa", "#20242b"),
		("--text", "#1d2129", "#e6e8eb"),
		("--muted", "#5f6875", "#9aa3ae"),
		("--border", "#d9dde3", "#363c46"),
		("--accent", "#2f6fde", "#7aa5f5"),
		("--on-accent", "#ffffff", "#10151f"),
		("--ok", "#1f8a4c", "#4cc27f"),
		("--warn", "#a95c00", "#f0a33a"),
		("--fail", "#cf3339", "#f06a6f"),
		("--info", "#0a7aa3", "#4fb7dd"),
		("--radius", "8px", "8px"),
		("--font", "sans-serif", "sans-serif"),
		("--mono", "monospace", "monospace"),
	];

	public static ReadOnlySpan<string> Names => AllNames;

	/// <summary>The custom properties every preset gives the canvas, in the order of its palette.</summary>
	public static string[] VariableNames()
	{
		var names = new string[Greys.Length];
		for (var i = 0; i < names.Length; i++)
		{
			names[i] = Greys[i].Name;
		}

		return names;
	}

	private static readonly MockupFile[] OwnFiles = BuildOwnFiles();

	private static MockupFile[] BuildOwnFiles()
	{
		var files = new MockupFile[AllNames.Length];
		for (var i = 0; i < files.Length; i++)
		{
			var name = AllNames[i];
			files[i] = new MockupFile(name, Text(name), MockupFileKind.Preset) { Rules = [.. Rules(name)], Palette = name == Clean ? Clean : Default };
		}

		return files;
	}

	/// <summary>STM's own preset of the name as a file of a registry, or <c>null</c> for a name that is not one.</summary>
	public static MockupFile? Own(string name)
	{
		var index = Array.IndexOf(AllNames, name);
		return index < 0 ? null : OwnFiles[index];
	}

	/// <summary>The rules under every preset.</summary>
	public static IReadOnlyList<MockupRule> TagRules => Tags;

	public static IReadOnlyList<MockupRule> Rules(string name) => name switch
	{
		Default => Wireframe,
		Clean => CleanRules,
		_ => [],
	};

	/// <summary>The stylesheet of a preset as CSS text, which is empty for <c>none</c>.</summary>
	public static string Text(string name) => name switch
	{
		Default => WireframeText,
		Clean => CleanText,
		_ => "",
	};

	/// <summary>
	/// The custom properties the canvas starts with under a preset, for a light or a dark look. A look whose theme is
	/// not one of mermaid's gives its own over them, which <see cref="MockupLook"/> reads.
	/// </summary>
	public static Dictionary<string, string> Variables(string preset, bool dark)
	{
		var palette = preset == Clean ? CleanColours : Greys;
		var variables = new Dictionary<string, string>(palette.Length, StringComparer.Ordinal);
		foreach (var (name, light, darkValue) in palette)
		{
			variables[name] = dark ? darkValue : light;
		}

		return variables;
	}

	private static MockupRule[] Read(string text)
	{
		var rules = new List<MockupRule>();
		var problems = new List<MermaidDiagnostic>();
		MockupCssReader.ReadRules(text, new MockupTextPlace(1, 1, 0), rules, problems.Add);
		return problems.Count == 0 ? [.. rules] : throw new InvalidOperationException($"A preset of STM's own has a problem: {problems[0]}");
	}
}
