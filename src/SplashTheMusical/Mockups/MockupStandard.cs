namespace SplashTheMusical.Mockups;

/// <summary>
/// STM's own library <c>standard</c>, which every source and every library sees without <c>use</c>: components with
/// Material Design 3's names and parts, as docs/mockup-components.md designs them. The presets give their look.
/// </summary>
/// <remarks>
/// A use finds a component of <c>standard</c> only when the source, its libraries and the library its body is in define
/// none of that name, so a project's component replaces a built-in one with no warning.
/// </remarks>
internal static class MockupStandard
{
	public const string Name = "standard";

	/// <summary>
	/// The classes a use of each component gives, as <c>- Card.outlined:</c>: its variants and its states, as
	/// docs/mockup-components.md lists them. <see cref="MockupReference"/> prints them.
	/// </summary>
	internal static readonly (string Component, string[] Classes)[] UseClasses = BuildUseClasses();

	private static (string Component, string[] Classes)[] BuildUseClasses() =>
	[
		("AppBar", ["center-aligned", "medium-flexible", "large-flexible"]),
		("NavigationRail", ["expanded"]),
		("NavigationBar", ["horizontal"]),
		("NavigationDrawer", ["modal"]),
		("NavigationDestination", ["selected"]),
		("Tabs", ["secondary"]),
		("Tab", ["selected"]),
		("Card", ["elevated", "filled", "outlined"]),
		("List", ["segmented"]),
		("ListItem", ["selected", "disabled"]),
		("Dialog", ["full-screen"]),
		("Menu", []),
		("Divider", ["inset", "middle-inset", "vertical"]),
		("DataTable", []),
		("Button", ["elevated", "filled", "tonal", "outlined", "text", "extra-small", "small", "medium", "large", "extra-large", "square", "selected", "disabled"]),
		("IconButton", ["filled", "tonal", "outlined", "extra-small", "small", "medium", "large", "extra-large", "narrow", "wide", "square", "selected", "disabled"]),
		("Chip", ["assist", "filter", "input", "suggestion", "elevated", "selected", "disabled"]),
		("TextField", ["outlined", "focused", "error", "disabled"]),
		("Checkbox", ["error", "disabled"]),
		("Radio", ["disabled"]),
		("Switch", ["selected", "disabled"]),
		("Badge", ["small", "ok", "warn", "fail", "info"]),
		("Snackbar", []),
		("ProgressIndicator", ["circular"]),
	];

	/// <summary>The classes of <see cref="UseClasses"/> that are not the presets' own, which each preset styles too.</summary>
	internal static readonly string[] Variants = BuildVariants();

	private static string[] BuildVariants()
	{
		var own = new HashSet<string>(StringComparer.Ordinal);
		foreach (var (classes, _) in MockupPresets.ClassGroups)
		{
			own.UnionWith(classes);
		}

		var variants = new List<string>();
		foreach (var (_, classes) in UseClasses)
		{
			foreach (var name in classes)
			{
				if (!own.Contains(name) && !variants.Contains(name))
				{
					variants.Add(name);
				}
			}
		}

		return [.. variants];
	}

	internal const string Text = """
		mockup
		components:
		  AppBar:
		    props:
		      text: ""
		      subtitle: ""
		      leading_icon: ""
		    body:
		      - header.app-bar.toolbar:
		          - IconButton.app-bar-leading-button: { icon: $leading_icon, if: leading_icon }
		          - .app-bar-text:
		              - h1.app-bar-headline: { text: $text, if: text }
		              - p.app-bar-subtitle: { text: $subtitle, if: subtitle }
		          - slot:
		  NavigationRail:
		    props:
		      menu_icon: ""
		    body:
		      - nav.navigation-rail:
		          - IconButton.navigation-rail-menu: { icon: $menu_icon, if: menu_icon }
		          - slot: fab
		          - slot:
		  NavigationBar:
		    body:
		      - nav.navigation-bar:
		          - slot:
		  NavigationDrawer:
		    props:
		      text: ""
		    body:
		      - nav.navigation-drawer.sidebar:
		          - h2.navigation-drawer-headline: { text: $text, if: text }
		          - slot:
		  NavigationDestination:
		    props:
		      text: ""
		      icon: ""
		      badge: ""
		      small_badge: "false"
		    body:
		      - .navigation-destination:
		          - .navigation-destination-active-indicator:
		              - icon.navigation-destination-icon: { name: $icon, if: icon }
		              - Badge.navigation-destination-badge: { text: $badge, if: badge }
		              - Badge.small.navigation-destination-badge: { if: small_badge }
		          - span.navigation-destination-label-text: { text: $text, if: text }
		  Tabs:
		    body:
		      - .tabs:
		          - slot:
		  Tab:
		    props:
		      text: ""
		      icon: ""
		      badge: ""
		      small_badge: "false"
		    body:
		      - .tab:
		          - icon.tab-icon: { name: $icon, if: icon }
		          - span.tab-label: { text: $text, if: text }
		          - Badge.tab-badge: { text: $badge, if: badge }
		          - Badge.small.tab-badge: { if: small_badge }
		  Card:
		    props:
		      text: ""
		      subhead: ""
		      supporting_text: ""
		      image: ""
		    body:
		      - .card:
		          - img.card-image: { alt: $image, if: image }
		          - h3.card-headline: { text: $text, if: text }
		          - p.card-subhead: { text: $subhead, if: subhead }
		          - p.card-supporting-text: { text: $supporting_text, if: supporting_text }
		          - slot:
		          - .card-buttons:
		              - slot: buttons
		  List:
		    body:
		      - .list:
		          - slot:
		  ListItem:
		    props:
		      text:
		      supporting_text: ""
		      trailing_supporting_text: ""
		      leading_icon: ""
		      leading_avatar: ""
		      leading_video_thumbnail: ""
		      trailing_icon: ""
		    body:
		      - .list-item.item:
		          - img.list-item-leading-video-thumbnail: { alt: $leading_video_thumbnail, if: leading_video_thumbnail }
		          - .list-item-leading-avatar-container.avatar: { text: $leading_avatar, if: leading_avatar }
		          - icon.list-item-leading-icon: { name: $leading_icon, if: leading_icon }
		          - slot: leading
		          - .list-item-text:
		              - span.list-item-headline: $text
		              - span.list-item-supporting-text: { text: $supporting_text, if: supporting_text }
		          - span.list-item-trailing-supporting-text: { text: $trailing_supporting_text, if: trailing_supporting_text }
		          - icon.list-item-trailing-icon: { name: $trailing_icon, if: trailing_icon }
		          - slot:
		  Dialog:
		    props:
		      text: ""
		      icon: ""
		      supporting_text: ""
		      divider: "false"
		    body:
		      - .dialog-scrim.overlay:
		          - .dialog-container.dialog:
		              - icon.dialog-icon: { name: $icon, if: icon }
		              - h2.dialog-headline: { text: $text, if: text }
		              - p.dialog-supporting-text: { text: $supporting_text, if: supporting_text }
		              - slot:
		              - hr.dialog-divider: { if: divider }
		              - .dialog-buttons:
		                  - slot: buttons
		  Menu:
		    body:
		      - .menu:
		          - slot:
		  Divider:
		    body:
		      - hr.divider:
		  DataTable:
		    props:
		      pagination: ""
		    body:
		      - .data-table:
		          - table.data-table-table:
		              - slot:
		          - p.data-table-pagination: { text: $pagination, if: pagination }
		  Button:
		    props:
		      text:
		      icon: ""
		    body:
		      - button.button:
		          - icon.button-icon: { name: $icon, if: icon }
		          - span.button-label-text: $text
		  IconButton:
		    props:
		      icon:
		      badge: ""
		      small_badge: "false"
		    body:
		      - button.icon-button:
		          - icon.icon-button-icon: $icon
		          - Badge.icon-button-badge: { text: $badge, if: badge }
		          - Badge.small.icon-button-badge: { if: small_badge }
		  Chip:
		    props:
		      text:
		      leading_icon: ""
		      trailing_icon: ""
		    body:
		      - .chip:
		          - icon.chip-leading-icon: { name: $leading_icon, if: leading_icon }
		          - span.chip-label-text: $text
		          - icon.chip-trailing-icon: { name: $trailing_icon, if: trailing_icon }
		  TextField:
		    props:
		      text: ""
		      value: ""
		      placeholder: ""
		      type: text
		      leading_icon: ""
		      trailing_icon: ""
		      supporting_text: ""
		    body:
		      - .text-field:
		          - .text-field-container:
		              - icon.text-field-leading-icon: { name: $leading_icon, if: leading_icon }
		              - .text-field-content:
		                  - label.text-field-label-text: { text: $text, if: text }
		                  - input.text-field-input-text: { type: $type, value: $value, placeholder: $placeholder }
		              - icon.text-field-trailing-icon: { name: $trailing_icon, if: trailing_icon }
		          - p.text-field-supporting-text: { text: $supporting_text, if: supporting_text }
		  Checkbox:
		    props:
		      text: ""
		      checked: "false"
		    body:
		      - label.checkbox:
		          - input.checkbox-container: { type: checkbox, checked: $checked }
		          - span.checkbox-label-text: { text: $text, if: text }
		  Radio:
		    props:
		      text: ""
		      checked: "false"
		    body:
		      - label.radio:
		          - input.radio-icon: { type: radio, checked: $checked }
		          - span.radio-adjacent-label-text: { text: $text, if: text }
		  Switch:
		    props:
		      text: ""
		      icon: ""
		    body:
		      - label.switch:
		          - .switch-track:
		              - .switch-handle:
		                  - icon.switch-icon: { name: $icon, if: icon }
		          - span.switch-label-text: { text: $text, if: text }
		  Badge:
		    props:
		      text: ""
		    body:
		      - span.badge: $text
		  Snackbar:
		    props:
		      text:
		      action: ""
		      close_icon: ""
		    body:
		      - .snackbar:
		          - p.snackbar-supporting-text: $text
		          - Button.text.snackbar-action: { text: $action, if: action }
		          - IconButton.snackbar-close-button: { icon: $close_icon, if: close_icon }
		  ProgressIndicator:
		    props:
		      value: "0"
		      max: "1"
		    body:
		      - .progress-indicator:
		          - progress.progress-indicator-track: { value: $value, max: $max }
		          - .progress-indicator-stop-indicator:
		""";
}
