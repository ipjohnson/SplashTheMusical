# The built-in mockup components

Dec 23, 2026 · with facts from the code at `0a68a768`. This is a design of the library `standard`, which
[The built-in components](mockup.md#the-built-in-components) in docs/mockup.md lists. ipjohnson/SplashTheMusical#847
tracks the work. STM's registry holds `standard` in `MockupStandard`, with the navigation and containment components,
Tab, NavigationDestination, IconButton and Badge as defined below, and `wireframe` and `clean` style their classes. The
rest of Actions, Input and Communication are not built yet.

Each component has Material Design 3's name and the parts of Material's anatomy for it, as decision 24 has it. Its look
is the preset's. For each component this document gives its props with their defaults, its slots, the classes on its
root and its parts, its variants as classes, its definition in the mockup language as it is on main, and one example of
a use. [What the language lacks](#what-the-language-lacks) lists what a component needs that the language does not have.

Every definition here was held to the language on main. The definitions, written as one library, and a source that
uses each component as its example does, pass `stm mockup --check` with no problem and no warning, and `stm render`
draws both of the source's states.

## Contents

- [Where the names come from](#where-the-names-come-from)
- [The rules every component follows](#the-rules-every-component-follows)
- [Navigation](#navigation): [AppBar](#appbar), [NavigationRail](#navigationrail), [NavigationBar](#navigationbar),
  [NavigationDrawer](#navigationdrawer), [NavigationDestination](#navigationdestination), [Tabs](#tabs), [Tab](#tab)
- [Containment](#containment): [Card](#card), [List](#list), [ListItem](#listitem), [Dialog](#dialog),
  [Menu](#menu), [Divider](#divider), [DataTable](#datatable)
- [Actions](#actions): [Button](#button), [IconButton](#iconbutton), [Chip](#chip)
- [Input](#input): [TextField](#textfield), [Checkbox](#checkbox), [Radio](#radio), [Switch](#switch)
- [Communication](#communication): [Badge](#badge), [Snackbar](#snackbar), [ProgressIndicator](#progressindicator)
- [What the language lacks](#what-the-language-lacks)
- [What stays out](#what-stays-out)

## Where the names come from

m3.material.io draws its pages with JavaScript, and a fetch of a component's specs or guidelines page gets only its
title. So each anatomy here is the one the Material Components for Android documentation gives, in
`docs/components/<file>.md` of material-components/material-components-android at commit `d925edbf` of Dec 10, 2026.
Each of those pages copies the numbered anatomy of M3's guidelines for the component and links it to that page. A
part's name below is written as that list writes it.

| Component | File | Anatomy, in the list's order |
|---|---|---|
| AppBar | `TopAppBar.md` | Container, Leading button, Trailing elements, Headline, Subtitle |
| NavigationRail | `NavigationRail.md` | Container, Menu (optional), FAB or Extended FAB (optional), Icon, Active indicator, Label text, Large badge (optional), Large badge label (optional), Small badge (optional) |
| NavigationBar | `BottomNavigation.md` | Container, Icon, Label text, Active indicator, Small badge (optional), Large badge (optional), Large badge label |
| NavigationDrawer | `NavigationDrawer.md` | Container, Headline, Label text, Icon, Active indicator, Badge label text, Scrim |
| Tabs | `Tabs.md` | Primary tabs: Container, Badge (optional), Icon (optional), Label, Divider, Active indicator. Secondary tabs: the same without Icon |
| Card | `Card.md` | Container, Headline, Subhead, Supporting text, Image, Buttons |
| List, ListItem | `List.md` | Leading video thumbnail (optional), Container, Headline, Supporting text (optional), Trailing supporting text (optional), Leading icon (optional), Leading avatar label text (optional), Trailing icon (optional), Leading avatar container (optional), Divider (optional) |
| Dialog | `Dialog.md` | Basic dialogs: Container, Icon (optional), Headline, Supporting text, Divider (optional), Button (label text), Scrim. Full-screen dialogs: Container, Header, Icon (close affordance), Header, Text button, Divider (optional) |
| Menu | `Menu.md` | Dropdown menu: List item, Leading icon, Trailing icon, Trailing text, Container, Divider |
| Divider | `Divider.md` | Divider |
| Button | `CommonButton.md` | Container, Label text, Icon (optional) |
| IconButton | `IconButton.md` | Icon, Container |
| Chip | `Chip.md` | Assist: Container, Label text, Leading icon. Filter: the same and Trailing icon. Input: Container, Label text, Trailing icon, Leading icon. Suggestion: Container, Label text |
| TextField | `TextField.md` | Filled: Container, Leading icon (optional), Label text (empty), Label text (populated), Trailing icon (optional), Active indicator (focused), Caret, Input text, Supporting text (optional), Active Indicator (enabled). Outlined: Container outline (enabled), Leading icon (optional), Label text (unpopulated), Label text (populated), Trailing icon (optional), Container outline (focused), Caret, Input text, Supporting text (optional) |
| Checkbox | `Checkbox.md` | Container, Icon |
| Radio | `RadioButton.md` | Icon (selected), Adjacent label text, Icon (unselected) |
| Switch | `Switch.md` | Track, Handle (formerly "thumb"), Icon |
| Badge | `BadgeDrawable.md` | Small badge, Large badge container, Large badge label |
| Snackbar | `Snackbar.md` | Container, Supporting text, Action (optional), Close button (optional) |
| ProgressIndicator | `ProgressIndicator.md` | Active indicator, Track, Stop indicator |

- **DataTable has no M3 anatomy.** Material Design 3 has no data table, and `DataTable.md` says only that the component
  "is yet to be completed". m2.material.io draws its page with JavaScript too. So DataTable's parts take the names of
  Material Components Web's `packages/mdc-data-table/README.md`, the Material Design 2 implementation, which names a
  header row, a header row checkbox, a row checkbox, a sort button, pagination and a container.
- **The app bar was renamed.** `TopAppBar.md` says "The top app bar component is renamed to app bar in the design
  language", so the component is `AppBar`. M3 Expressive's variants are a search app bar, small, medium flexible and
  large flexible, and it deprecates medium and large.
- **The navigation drawer is deprecated.** `NavigationDrawer.md` says "The navigation drawer is being deprecated in the
  Material 3 expressive update" and points to the expanded navigation rail. It stays in the set because docs/mockup.md
  lists it and an agent writes it.
- **The navigation rail has two types**, collapsed and expanded. The expanded one does what the drawer did.

## The rules every component follows

These hold for every component, so a section below gives only what is its own.

- **The root's classes** are the component's name in kebab case, such as `list-item` for ListItem, and the class of
  [Presets](mockup.md#presets) that already draws its kind of box where one does: `toolbar`, `sidebar`, `tabs`, `tab`,
  `card`, `list`, `item`, `avatar`, `dialog`, `overlay`, `chip` and `badge`. So a component draws as a box with that
  class draws today, before a preset styles it.
- **A part's class** is the root's class, a hyphen and the part's name in kebab case, such as `list-item-headline`. The
  prefix keeps two components' parts apart, so a ListItem inside a Card does not take the Card's headline rule.
- **A variant is a class on the use**, such as `- Card.outlined:`, which goes on the root as every class of a use does.
  Its name is Material's name for the variant in kebab case, with "filled tonal" written `tonal`, as M3 Expressive's
  "configurations" write it. A component with no variant class draws as the presets draw its tags and classes today.
- **A state is a class too.** `selected` and `disabled` are the presets' classes. `error` and `focused` are new. TextField
  and Checkbox take `error`, and only TextField takes `focused`.
- **A prop's name** is the part's name in snake case, such as `supporting_text`, because a prop is read as `$name`.
- **The main text is the prop `text`.** A use's scalar is the prop `text`, so `- Button: Save` and `- ListItem: Inbox`
  read as `- button: Save` does. The part keeps Material's name in its class, such as `list-item-headline`, and the
  prop that fills it is `text`. Each section says which part `text` fills.
- **An icon is a prop** that holds the icon's whole name, the pack's prefix and the icon's, such as
  `material-symbols:add`. A component draws it with `- icon: { name: $icon, if: icon }`, so an icon a use does not give
  draws nothing and takes no gap.
- **An optional part is drawn with `if`** on its prop, so a part a use leaves out takes no room. A prop that switches a
  part on, such as Dialog's `divider`, is `"false"` by default and `"true"` on a use.
- **A part a source fills with its own elements is a slot.** A slot stands where its part stands, with no box of its
  own, because a box around it would take its gap when the use gives the slot nothing, and the language has no `if` on
  a slot. So the elements a slot draws carry no part class. Card's and Dialog's buttons are the exceptions: they stand
  in a row inside a column, so their slot has a box, and the presets space that box's children with margins and not
  the box with a gap, so an empty one takes no room.
- **The default slot** is the part a use fills most often, so a use's children go there without `slot`.
- **The look is the preset's.** `wireframe` and `clean` each give a rule for every class here, and this document gives
  none of their values. No value is Material's: not a colour, a shape, a size or a type scale.
- **A part component draws a part that repeats.** Tabs holds tabs, and a rail, a bar and a drawer hold destinations.
  The language has no list prop, so each repeated part is a component of its own, `Tab` and `NavigationDestination`,
  which a use gives as children. Material's anatomy names their parts under the component that holds them. They are
  the two components here that docs/mockup.md's list does not name.
- **A project replaces any of them** by defining a component of the same name, as [Libraries](mockup.md#libraries)
  gives, and reskins them with a preset that styles these classes.

The tables below give each part of Material's anatomy, the prop or slot that fills it, and its class. A row whose part
is in parentheses is not in Material's anatomy, and the text under the table says why it is here.

## Navigation

### AppBar

The bar at the top of a screen, with a leading button, a headline and the trailing elements.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Container | | `app-bar`, `toolbar` on the root, a `header` |
| Leading button | `leading_icon: ""`, the icon of an IconButton | `app-bar-leading-button` |
| (Text) | | `app-bar-text`, a column of the headline and the subtitle |
| Headline | `text: ""` | `app-bar-headline` |
| Subtitle | `subtitle: ""` | `app-bar-subtitle` |
| Trailing elements | The default slot | |

**Variants.** `center-aligned` centres the headline. `medium-flexible` and `large-flexible` draw the headline larger
under the row of buttons. Small, the default, has no class. A search app bar is not a variant here, because its search
field is Material's search bar, which the set does not have. A source puts a TextField in the default slot instead.

**Why it differs.** `app-bar-text` stacks the headline over the subtitle, because a row draws its children side by side
and Material's anatomy names no box for the two. The flexible variants move the text under the row with
`position: absolute`, because the subset has no `order` to move a child after its siblings.

```yaml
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
```

```yaml
- AppBar:
    text: Plans
    subtitle: 3 open
    leading_icon: material-symbols:menu
    children:
      - IconButton: { icon: material-symbols:search }
      - IconButton: { icon: material-symbols:more-vert }
```

### NavigationRail

A column of destinations at the side of a screen, with an optional menu button and FAB above them.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Container | | `navigation-rail` on the root, a `nav` |
| Menu (optional) | `menu_icon: ""`, the icon of an IconButton | `navigation-rail-menu` |
| FAB or Extended FAB (optional) | The slot `fab` | |
| Icon, Active indicator, Label text, Large badge, Large badge label, Small badge | The default slot, of NavigationDestination uses | As [NavigationDestination](#navigationdestination) gives |

**Variants.** Collapsed, the default, has no class. `expanded` draws each destination as a row with its label beside its
icon, as Material's expanded rail does.

**Why it differs.** The FAB is a slot, because the set has no FAB. A source gives it a Button.

```yaml
NavigationRail:
  props:
    menu_icon: ""
  body:
    - nav.navigation-rail:
        - IconButton.navigation-rail-menu: { icon: $menu_icon, if: menu_icon }
        - slot: fab
        - slot:
```

```yaml
- NavigationRail:
    menu_icon: material-symbols:menu
    children:
      - Button: { slot: fab, icon: material-symbols:edit, text: Compose }
      - NavigationDestination.selected: { icon: material-symbols:inbox, text: Inbox, badge: "3" }
      - NavigationDestination: { icon: material-symbols:star, text: Starred }
```

### NavigationBar

A row of three to five destinations at the bottom of a screen.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Container | | `navigation-bar` on the root, a `nav` |
| Icon, Label text, Active indicator, Small badge, Large badge, Large badge label | The default slot, of NavigationDestination uses | As [NavigationDestination](#navigationdestination) gives |

**Variants.** `horizontal` draws each destination's label beside its icon, as M3 Expressive's bar does in a medium or
wider window. The default has no class.

```yaml
NavigationBar:
  body:
    - nav.navigation-bar:
        - slot:
```

```yaml
- NavigationBar:
    - NavigationDestination.selected: { icon: material-symbols:home, text: Home }
    - NavigationDestination: { icon: material-symbols:search, text: Search, small_badge: "true" }
    - NavigationDestination: { icon: material-symbols:person, text: Profile }
```

### NavigationDrawer

A panel of destinations at the side of a screen, under a headline.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Container | | `navigation-drawer`, `sidebar` on the root, a `nav` |
| Headline | `text: ""` | `navigation-drawer-headline` |
| Label text, Icon, Active indicator, Badge label text | The default slot, of NavigationDestination uses | As [NavigationDestination](#navigationdestination) gives |
| Scrim | | Not drawn by the component |

**Variants.** Standard, the default, has no class. `modal` draws the drawer as tall as what holds it, at its start.

**Why it differs.** The scrim is not a part. A modal drawer stands in an `.overlay`, which is its scrim, and the
presets place a `.modal` drawer at the overlay's start. A drawer cannot draw a layer over the rest of the screen from
inside itself, because a box paints only its own area, as decision 21 says of a dialog. A drawer's badge label text is
the destination's large badge, which the presets draw as text at the row's end inside a drawer. A section's headline
or a Divider between destinations goes in the default slot.

```yaml
NavigationDrawer:
  props:
    text: ""
  body:
    - nav.navigation-drawer.sidebar:
        - h2.navigation-drawer-headline: { text: $text, if: text }
        - slot:
```

```yaml
- NavigationDrawer:
    text: Mail
    children:
      - NavigationDestination.selected: { icon: material-symbols:inbox, text: Inbox, badge: "24" }
      - NavigationDestination: { icon: material-symbols:send, text: Sent }
      - Divider:
      - NavigationDestination: { icon: material-symbols:label, text: Labels }
```

### NavigationDestination

One destination of a rail, a bar or a drawer. It is a part component: Material names its parts in the anatomy of the
component that holds it, and calls each one a destination. Flutter's Material library names the part
`NavigationDestination` too.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| (Destination) | | `navigation-destination` on the root |
| Active indicator | | `navigation-destination-active-indicator`, filled when the use has `selected` |
| Icon | `icon: ""` | `navigation-destination-icon` |
| Large badge, Large badge label | `badge: ""`, the text of a Badge | `navigation-destination-badge` |
| Small badge | `small_badge: "false"`, a Badge with `small` | `navigation-destination-badge` |
| Label text | `text: ""` | `navigation-destination-label-text` |

**Variants.** None of its own. `selected` marks the current destination. The component that holds it lays it out: a
column in a rail and a bar, and a row in a drawer and an expanded rail, where the presets fill the whole row as the
active indicator.

**Why it differs.** The active indicator holds the icon and the badges, so the presets place a badge against the
indicator with `position: absolute`. Material draws the indicator behind the icon, and a box behind another is the box
that holds it.

```yaml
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
```

```yaml
- NavigationDestination.selected: { icon: material-symbols:inbox, text: Inbox, badge: "3" }
```

### Tabs

A row of tabs over the content they switch between.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Container | | `tabs` on the root |
| Badge, Icon, Label, Active indicator | The default slot, of Tab uses | As [Tab](#tab) gives |
| Divider | | The bottom border of `tabs` |

**Variants.** Primary, the default, has no class. `secondary` draws each tab's icon beside its label and a thinner
active indicator.

**Why it differs.** The divider is the container's bottom border, as the presets' `.tabs` draws it today. An element
for it would need a column around the row of tabs.

```yaml
Tabs:
  body:
    - .tabs:
        - slot:
```

```yaml
- Tabs:
    - Tab.selected: { text: Overview, icon: material-symbols:dashboard }
    - Tab: { text: Activity, badge: "2" }
    - Tab: Settings
```

### Tab

One tab of Tabs. It is a part component, as NavigationDestination is.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| (Tab) | | `tab` on the root |
| Icon (optional) | `icon: ""` | `tab-icon` |
| Label | `text: ""` | `tab-label` |
| Badge (optional) | `badge: ""`, the text of a Badge, or `small_badge: "false"`, a Badge with `small` | `tab-badge` |
| Active indicator | | The bottom border of a `tab` with `selected` |

**Variants.** None of its own. `selected` marks the current tab.

**Why it differs.** The active indicator is the selected tab's bottom border, as the presets' `.tab.selected` draws it
today, because only one tab draws it.

```yaml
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
```

```yaml
- Tab.selected: { text: Overview, icon: material-symbols:dashboard }
```

## Containment

### Card

A surface that holds the content and actions of one subject.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Container | | `card` on the root |
| Image | `image: ""`, the words of an `img` placeholder | `card-image` |
| Headline | `text: ""` | `card-headline` |
| Subhead | `subhead: ""` | `card-subhead` |
| Supporting text | `supporting_text: ""` | `card-supporting-text` |
| (Content) | The default slot | |
| Buttons | The slot `buttons` | `card-buttons`, a row |

**Variants.** `elevated`, `filled` and `outlined`. The default has no class and draws as the presets' `.card` does.

**Why it differs.** The image is a prop of the placeholder's words, because STM fetches no image and an `img` draws its
`alt`. The default slot holds content that is none of Material's parts, such as a ProgressIndicator or a ListItem.

```yaml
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
```

```yaml
- Card.outlined:
    text: Ship the editor
    subhead: Due Friday
    supporting_text: Two steps wait for review.
    image: The editor's new toolbar
    children:
      - ProgressIndicator: { value: "0.85" }
      - Button.text: { slot: buttons, text: Open }
      - Button.filled: { slot: buttons, icon: material-symbols:check, text: Approve }
```

### List

A column of list items.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| (List) | | `list` on the root |
| (Items) | The default slot, of ListItem uses | |

**Variants.** `segmented`, M3 Expressive's list whose items stand apart. The default, standard, has no class.

**Why it differs.** Material's anatomy for lists is the anatomy of one item, and List is the box that holds them.

```yaml
List:
  body:
    - .list:
        - slot:
```

```yaml
- List:
    - ListItem: { text: Alex Morgan, supporting_text: Owns the editor, leading_avatar: AM }
    - ListItem: { text: Archive, trailing_icon: material-symbols:chevron-right }
```

### ListItem

One row of a List or a Menu.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Container | | `list-item`, `item` on the root |
| Leading video thumbnail (optional) | `leading_video_thumbnail: ""`, the words of an `img` placeholder | `list-item-leading-video-thumbnail` |
| Leading avatar container (optional), Leading avatar label text (optional) | `leading_avatar: ""`, the label text | `list-item-leading-avatar-container`, `avatar` |
| Leading icon (optional) | `leading_icon: ""` | `list-item-leading-icon` |
| (Leading) | The slot `leading`, such as a Checkbox | |
| (Text) | | `list-item-text`, a column of the headline and the supporting text |
| Headline | `text`, which a use gives | `list-item-headline` |
| Supporting text (optional) | `supporting_text: ""` | `list-item-supporting-text` |
| Trailing supporting text (optional) | `trailing_supporting_text: ""` | `list-item-trailing-supporting-text` |
| Trailing icon (optional) | `trailing_icon: ""` | `list-item-trailing-icon` |
| (Trailing) | The default slot, such as a Switch | |
| Divider (optional) | | The bottom border of an `item` in a `list` |

**Variants.** None. Material's one-line, two-line and three-line sizes follow from the props a use gives, so they need
no class. `selected` and `disabled` mark a state.

**Why it differs.** The avatar's container and its label text are one box, whose text is the label, because a box
centres its text. `list-item-text` stacks the headline over the supporting text, which Material's anatomy names no box
for. The slots `leading` and the default slot hold what Material draws at either end and the anatomy does not list,
such as a checkbox or a switch. The divider is the item's bottom border, as the presets' `.list > .item` draws it
today.

```yaml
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
```

```yaml
- ListItem:
    text: Notifications
    leading_icon: material-symbols:notifications
    children:
      - Switch.selected:
```

### Dialog

A dialog over a dimmed screen, with a headline, supporting text and buttons.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Scrim | | `dialog-scrim`, `overlay` on the root |
| Container | | `dialog-container`, `dialog` |
| Icon (optional) | `icon: ""` | `dialog-icon` |
| Headline | `text: ""` | `dialog-headline` |
| Supporting text | `supporting_text: ""` | `dialog-supporting-text` |
| (Content) | The default slot, such as a TextField | |
| Divider (optional) | `divider: "false"` | `dialog-divider`, an `hr` |
| Button (label text) | The slot `buttons` | `dialog-buttons`, a row |

**Variants.** Basic, the default, has no class. `full-screen` draws the container over the whole scrim.

**Why it differs.** The root is the scrim, so one use draws the dimmed layer and the dialog on it, as the `.overlay` of
decision 21 does. So the use's id, classes and `in` go on the scrim, and a `focus` on the use's id lights the whole
layer. A full-screen dialog's header, with its close affordance, headline and text button in one row, is not drawn by
the parts of a basic dialog, because one body cannot draw the same parts in two orders and the subset has no `order`.
A source gives a full-screen dialog an AppBar in the default slot as its header. `dialog-buttons` is plural because it
holds every button.

```yaml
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
```

```yaml
- Dialog:
    in: Dialog
    text: Delete version 1?
    icon: material-symbols:delete
    supporting_text: The plan and its 20 steps are deleted for everyone.
    children:
      - Button.text: { slot: buttons, text: Cancel }
      - Button.filled: { slot: buttons, text: Delete }
```

### Menu

A dropdown menu of list items.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Container | | `menu` on the root |
| List item, Leading icon, Trailing icon, Trailing text | The default slot, of ListItem uses | As [ListItem](#listitem) gives, with Trailing text its `trailing_supporting_text` |
| Divider | A Divider in the default slot | `divider` |

**Variants.** None. A source places a menu with its `style`, such as `position: absolute` and its offsets.

**Why it differs.** A menu's item is a ListItem, because Material's anatomy calls it a list item. Its trailing text is
the ListItem's trailing supporting text, so one prop names both. Material's exposed dropdown menu is a text field with
a menu under it, which a source writes as a TextField with the trailing icon `material-symbols:arrow-drop-down` and a
Menu.

```yaml
Menu:
  body:
    - .menu:
        - slot:
```

```yaml
- Menu:
    style: "position: absolute; top: 120px; right: 24px"
    children:
      - ListItem: { text: Rename, leading_icon: material-symbols:edit }
      - ListItem: { text: Duplicate, leading_icon: material-symbols:content-copy, trailing_supporting_text: Ctrl+D }
      - Divider:
      - ListItem: { text: Delete, leading_icon: material-symbols:delete }
```

### Divider

A thin rule between groups of content.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Divider | | `divider` on the root, an `hr` |

**Variants.** Full width, the default, has no class. `inset` indents the start, and `middle-inset` indents both ends,
as `Divider.md` says its insets can draw "an inset or middle divider". `vertical` draws a rule between the items of a
row, which `Divider.md` does not list as a type.

```yaml
Divider:
  body:
    - hr.divider:
```

```yaml
- Divider.inset:
```

### DataTable

A table of rows with a header row and pagination. Its names are Material Design 2's, as
[Where the names come from](#where-the-names-come-from) gives.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Container | | `data-table` on the root |
| (Table) | | `data-table-table`, a `table` |
| Header row, Row | The default slot, of `tr` rows | |
| Header row checkbox, Row checkbox | A Checkbox in a row's first cell | |
| Sort button | An IconButton in a `th` | |
| Pagination | `pagination: ""`, its text | `data-table-pagination` |

**Variants.** None.

**Why it differs.** The rows are the source's own `tr` elements, because a component sees no data set and has no list
prop for its columns. A row of the default slot may repeat with `each`, because a slot is read where the use stands.
The presets style `.data-table th` and `.data-table td`, so a header row and a row need no class of their own.

```yaml
DataTable:
  props:
    pagination: ""
  body:
    - .data-table:
        - table.data-table-table:
            - slot:
        - p.data-table-pagination: { text: $pagination, if: pagination }
```

```yaml
- DataTable:
    pagination: 1–2 of 2
    children:
      - tr:
          - th: Plan
          - th: Steps
      - tr:
          each: plans
          children:
            - td: $name
            - td: $steps
```

## Actions

### Button

A button with a label and an optional icon before it.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Container | | `button` on the root, a `button` |
| Icon (optional) | `icon: ""` | `button-icon` |
| Label text | `text`, which a use gives | `button-label-text` |

**Variants.** `elevated`, `filled`, `tonal`, `outlined` and `text`, Material's five in order of emphasis. The default
has no class and draws as the presets' `button` does. `filled` draws as `.primary` does. M3 Expressive's sizes are
`extra-small`, `small`, `medium`, `large` and `extra-large`, with small the default, and its square shape is `square`.
`selected` marks a toggle button that is on.

```yaml
Button:
  props:
    text:
    icon: ""
  body:
    - button.button:
        - icon.button-icon: { name: $icon, if: icon }
        - span.button-label-text: $text
```

```yaml
- Button.filled: { icon: material-symbols:add, text: New plan }
```

### IconButton

A button that shows an icon alone.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Container | | `icon-button` on the root, a `button` |
| Icon | `icon`, which a use gives | `icon-button-icon` |
| (Badge) | `badge: ""`, the text of a Badge, or `small_badge: "false"`, a Badge with `small` | `icon-button-badge` |

**Variants.** `filled`, `tonal` and `outlined`. Standard, the default, has no class. The sizes are Button's, and the
widths are `narrow` and `wide`. `selected` marks a toggle icon button that is on.

**Why it differs.** It takes a badge, because Material puts badges on icons in app bars as well as on destinations, and
a badge drawn by the source would need a box around the button to stand against.

```yaml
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
```

```yaml
- IconButton.tonal: { icon: material-symbols:notifications, badge: "3" }
```

### Chip

A small labelled control: an action, a filter, an entry or a suggestion.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Container | | `chip` on the root |
| Leading icon | `leading_icon: ""` | `chip-leading-icon` |
| Label text | `text`, which a use gives | `chip-label-text` |
| Trailing icon | `trailing_icon: ""` | `chip-trailing-icon` |

**Variants.** `assist`, `filter`, `input` and `suggestion`, and `elevated` beside the first three. The default has no
class and draws as the presets' `.chip` does. `selected` marks a filter chip that is on.

**Why it differs.** The root is a `div` and not a `button`, so a walk does not press a chip as the screen's last button.
A selected filter chip's check mark is its leading icon, which the use gives, because a preset draws no icon.

```yaml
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
```

```yaml
- Chip.filter.selected: { text: Mine, leading_icon: material-symbols:check }
```

## Input

### TextField

A labelled field for text.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| (Text field) | | `text-field` on the root |
| Container, Container outline | | `text-field-container`, a row |
| Leading icon (optional) | `leading_icon: ""` | `text-field-leading-icon` |
| (Content) | | `text-field-content`, a column of the label text and the input text |
| Label text (populated) | `text: ""` | `text-field-label-text`, a `label` |
| Input text | `value: ""`, `placeholder: ""` and `type: text` | `text-field-input-text`, an `input` |
| Trailing icon (optional) | `trailing_icon: ""` | `text-field-trailing-icon` |
| Active indicator | | The bottom border of `text-field-container` |
| Supporting text (optional) | `supporting_text: ""` | `text-field-supporting-text` |
| Label text (empty), Caret | | Not parts |

**Variants.** Filled, the default, has no class. `outlined` draws the container's outline and the label text on it.
`focused` draws the focused active indicator or outline, `error` draws the indicator and the supporting text in
`--fail`, and `disabled` dims the field.

**Why it differs.** The label text is a `label` just before the `input`, so the input takes its text as its label: a
walk names the field by it, `value: auto` reads its kind from it, and a target names the field by it. A picture draws
the label populated, above the input text, and the placeholder stands where an empty label would. The caret is the
one a walk's `type` draws, so it is not a part. `text-field-content` stacks the label over the input, which
Material's anatomy names no box for. The outlined variant puts the label on the outline with `position: absolute` and
the background `--bg` behind it, which hides the outline there. A legend would break the outline itself, but it stands
only in a `fieldset`, and a fieldset draws its border in every variant.

```yaml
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
```

```yaml
- TextField.outlined:
    text: Search
    leading_icon: material-symbols:search
    placeholder: Plans, people, labels
```

### Checkbox

A box a person checks, with its label beside it.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| (Checkbox) | | `checkbox` on the root, a `label` |
| Container | `checked: "false"` | `checkbox-container`, an `input` of type `checkbox` |
| Icon | | The check mark the `input` draws when it is checked |
| (Label text) | `text: ""` | `checkbox-label-text` |

**Variants.** `error` draws the container in `--fail`. `disabled` dims it.

**Why it differs.** Checkbox draws its label, which Material's checkbox anatomy leaves out, because a form always
writes one and a `label` that holds the `input` gives it its text. The icon is the check mark that a checked `input`
draws, so it has no element of its own.

```yaml
Checkbox:
  props:
    text: ""
    checked: "false"
  body:
    - label.checkbox:
        - input.checkbox-container: { type: checkbox, checked: $checked }
        - span.checkbox-label-text: { text: $text, if: text }
```

```yaml
- Checkbox: { text: Email me a summary, checked: "true" }
```

### Radio

One choice of a set, with its label beside it.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| (Radio) | | `radio` on the root, a `label` |
| Icon (selected), Icon (unselected) | `checked: "false"` | `radio-icon`, an `input` of type `radio` |
| Adjacent label text | `text: ""` | `radio-adjacent-label-text` |

**Variants.** `disabled` dims it.

**Why it differs.** The two icons are one `input`, which draws the selected or the unselected icon by `checked`. The
component is `Radio`, as docs/mockup.md lists it, and Material's name is "radio button". A set of radios is a column
or a `.row` of uses, because the set has no radio group.

```yaml
Radio:
  props:
    text: ""
    checked: "false"
  body:
    - label.radio:
        - input.radio-icon: { type: radio, checked: $checked }
        - span.radio-adjacent-label-text: { text: $text, if: text }
```

```yaml
- Radio: { text: Weekly, checked: "true" }
```

### Switch

A switch that turns a setting on or off, with its label beside it.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| (Switch) | | `switch` on the root, a `label` |
| Track | | `switch-track` |
| Handle | | `switch-handle` |
| Icon | `icon: ""` | `switch-icon` |
| (Label text) | `text: ""` | `switch-label-text` |

**Variants.** `selected` turns the switch on, and the presets move the handle to the track's end. `disabled` dims it.

**Why it differs.** The handle is the name `Switch.md` gives the part it formerly called the thumb. Switch draws its
label, as Checkbox does. It is drawn from boxes, because no tag draws a track and a handle, so a walk does not press
it and `press` does not turn it on.

```yaml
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
```

```yaml
- Switch.selected: { text: Notifications, icon: material-symbols:check }
```

## Communication

### Badge

A dot or a short count on an icon or a destination.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Large badge container, Large badge label | `text: ""` | `badge` on the root, whose text is the label |
| Small badge | | `badge` with `small` |

**Variants.** `small`, the dot, which draws no text. The default is the large badge.

**Why it differs.** The large badge's container and its label are one box, whose text is the label, because a box
centres its text. A Badge stands where its use is. NavigationDestination, Tab and IconButton place theirs against
their icon, and a source places one elsewhere with its `style`.

```yaml
Badge:
  props:
    text: ""
  body:
    - span.badge: $text
```

```yaml
- Badge: "12"
```

### Snackbar

A short message at the bottom of a screen, with an optional action and close button.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| Container | | `snackbar` on the root |
| Supporting text | `text`, which a use gives | `snackbar-supporting-text` |
| Action (optional) | `action: ""`, the text of a Button with `text` | `snackbar-action` |
| Close button (optional) | `close_icon: ""`, the icon of an IconButton | `snackbar-close-button` |

**Variants.** None. The presets place a snackbar at the bottom of what holds it with `position: absolute`, so a source
puts it at the top of its tree to place it on the canvas.

**Why it differs.** The close button takes its icon as a prop, such as `material-symbols:close`, because STM's own
registry knows no icon by name. A host's pack gives the icon.

```yaml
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
```

```yaml
- Snackbar: { text: Plan archived, action: Undo, close_icon: material-symbols:close }
```

### ProgressIndicator

How far a task has gone, as a bar.

| Part | Prop, with its default, or slot | Class |
|---|---|---|
| (Progress indicator) | | `progress-indicator` on the root |
| Track, Active indicator | `value: "0"` and `max: "1"` | `progress-indicator-track`, a `progress` |
| Stop indicator | | `progress-indicator-stop-indicator` |

**Variants.** Linear, the default, has no class. `circular` draws the track as a ring.

**Why it differs.** The track and the active indicator are one `progress`, which draws the track and fills it to
`value` over `max`. The circular variant cannot draw its active indicator, because the subset draws no arc, so it
draws the ring alone. Neither type draws Material's indeterminate mode.

```yaml
ProgressIndicator:
  props:
    value: "0"
    max: "1"
  body:
    - .progress-indicator:
        - progress.progress-indicator-track: { value: $value, max: $max }
        - .progress-indicator-stop-indicator:
```

```yaml
- ProgressIndicator: { value: "0.85" }
```

## What the language lacks

Each definition above is written in the language on main. These are the places where a component draws less than
Material's part, or where a use behaves otherwise than a person would expect. None stops the library from being
built.

| Need | Components | What it would give |
|---|---|---|
| A bare icon name, such as `add` | Every component with an icon | docs/mockup.md's example `- Button: { icon: add, text: New plan }` draws the unknown icon today, because `IconRegistry` finds an icon by its prefix and a name without one names none. The library `standard` could read a bare name in one pack, such as Material Symbols, when the host has it |
| `if` on whether a slot is given | Card, Dialog, ListItem and every component with a slot | A slot could have a box with its part's class, drawn only when the use gives the slot something. Today a slot has no box, or a box that stays empty |
| A text of a control's own child as its label | Button | A target by text, such as `press: New plan`, names the element whose own text it is, which is Button's `span` and not its `button`. A walk's step still reads "Press New plan", because a box without a text takes the first text inside it as its caption |
| A prop given nothing leaves its attribute unset | TextField | `value: $value` with the default `""` is a written empty value, so `fill: auto` does not fill a TextField. `value: auto` on the use does |
| `order` | AppBar, Dialog | The flexible app bars and the full-screen dialog's header could reorder the same parts, where today they need positioned boxes or a slot |
| An arc | ProgressIndicator | The circular variant could draw its active indicator |
| An indeterminate state | Checkbox, ProgressIndicator | Material's indeterminate checkbox and progress indicator |
| A toggle that draws a track and a handle | Switch | A walk could press a Switch, and `press` turn it on |
| An id on a part | Dialog | A use's id goes on the root, which for Dialog is the scrim, so a `focus` on it lights the whole layer and not the dialog |

## What stays out

The set is the 22 components docs/mockup.md lists and the two part components. Material has more, and these are left
out until a source needs them: the floating action button, the search bar, bottom and side sheets, sliders, segmented
buttons, date and time pickers, tooltips, carousels and the toolbar of M3 Expressive. A source draws one with tags or a
component of its own, and a project's library may define it under Material's name.
