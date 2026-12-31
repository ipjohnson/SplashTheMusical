using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The components of a mockup, as docs/mockup.md's Components gives them: the definitions of <c>components</c>, each use
/// of one as a tag, with its props, its slots and their problems, and the drawn tree, where a use is drawn as its
/// component's root.
/// </summary>
internal ref partial struct MockupParser
{
	/// <summary>The attributes that keep their meaning on a use and are never props.</summary>
	private static readonly string[] UseAttributes = BuildUseAttributes();

	private static string[] BuildUseAttributes() => ["class", "style", "in", "each", "if", "children", "slot"];

	private void ReadComponents(MermaidValue entry, YamlSpan span, MockupDocument document)
	{
		if (entry.Kind == MermaidValueKind.Null)
		{
			return;
		}

		if (entry.Kind != MermaidValueKind.Mapping)
		{
			Fail(MockupProblems.InvalidValue, "'components' maps each component's name to its props and its body, such as 'components:' with '  Chip:' under it, and under that '    props: { text: Draft }' and '    body: [span.badge: $text]'.", span.Line, span.Column);
			return;
		}

		for (var i = 0; i < entry.Entries.Count; i++)
		{
			_context.Checkpoint.Check();
			var pair = entry.EntryAt(i);
			var keySpan = _spans.Key(entry, i);
			var name = pair.Key;
			if (!MockupComponent.IsName(name) || !CssText.IsIdentifier(name))
			{
				Fail(MockupProblems.InvalidValue, $"'{name}' is not a component's name. A name starts with a capital letter, as PlanCard, or holds a hyphen, as plan-card, so that it is never a tag.", keySpan.Line, keySpan.Column);
				continue;
			}

			var component = new MockupComponent(name) { Line = keySpan.Line, Column = keySpan.Column, File = _fileName };
			if (ReadComponent(component, pair.Value, _spans.Value(entry, i)))
			{
				document.Components.Add(component);
			}
		}
	}

	/// <summary>Reads a component's <c>props</c> and <c>body</c>, and returns whether it is one the tree may use.</summary>
	private bool ReadComponent(MockupComponent component, MermaidValue definition, YamlSpan span)
	{
		if (definition.Kind != MermaidValueKind.Mapping)
		{
			Fail(MockupProblems.InvalidValue, $"The component {component.Name} is a mapping of its props and its body, such as 'props: {{ text: Draft }}' and 'body: [span.badge: $text]' under '{component.Name}:'.", span.Line, span.Column);
			return false;
		}

		var hasBody = false;
		for (var i = 0; i < definition.Entries.Count; i++)
		{
			var pair = definition.EntryAt(i);
			var keySpan = _spans.Key(definition, i);
			var valueSpan = _spans.Value(definition, i);
			switch (pair.Key)
			{
				case "props":
					ReadProps(component, pair.Value, valueSpan);
					break;
				case "body":
					hasBody = true;
					ReadComponentBody(component, pair.Value, valueSpan);
					break;
				case "style":
					if (Text(pair.Value, "style", valueSpan) is { } css)
					{
						component.StyleText = css;
						MockupCssReader.ReadRules(css, TextPlace(valueSpan), component.Rules, _context.Add, component.Name);
					}

					break;
				default:
					Fail(MockupProblems.UnknownKey, $"'{pair.Key}' is not a key of a component. The keys are props, style and body.", keySpan.Line, keySpan.Column);
					break;
			}
		}

		if (!hasBody)
		{
			Fail(MockupProblems.InvalidElement, $"The component {component.Name} needs a 'body' of one element, its root, such as 'body:' with '  - .card: $title' under it.", component.Line, component.Column);
		}

		return true;
	}

	private void ReadProps(MockupComponent component, MermaidValue props, YamlSpan span)
	{
		if (props.Kind == MermaidValueKind.Null)
		{
			return;
		}

		if (props.Kind != MermaidValueKind.Mapping)
		{
			Fail(MockupProblems.InvalidValue, "'props' maps each prop to its default, such as 'props:' with '  title:' and '  status: info' under it. A prop with no default is one each use gives.", span.Line, span.Column);
			return;
		}

		for (var i = 0; i < props.Entries.Count; i++)
		{
			var pair = props.EntryAt(i);
			var keySpan = _spans.Key(props, i);
			var name = pair.Key;
			if (Array.IndexOf(UseAttributes, name) >= 0)
			{
				Fail(MockupProblems.InvalidValue, $"'{name}' keeps its meaning on a use, so it is never a prop. Name the prop otherwise, such as 'tone'.", keySpan.Line, keySpan.Column);
				continue;
			}

			if (!IsField(name))
			{
				Fail(MockupProblems.InvalidValue, $"The prop '{name}' cannot be read as ${name}. A prop's name is letters, digits and '_', and starts with a letter or '_', such as 'due_date'.", keySpan.Line, keySpan.Column);
				continue;
			}

			if (pair.Value.Kind is not (MermaidValueKind.String or MermaidValueKind.Null))
			{
				var valueSpan = _spans.Value(props, i);
				Fail(MockupProblems.InvalidValue, $"A prop's default is a text, such as '{name}: info', or nothing for a prop each use gives, as '{name}:'.", valueSpan.Line, valueSpan.Column);
				continue;
			}

			component.Props.Add(new MockupProp(name, pair.Value.Kind == MermaidValueKind.String ? pair.Value.String : null));
		}
	}

	/// <summary>The one element of a component's body, read with ids and <c>each</c> refused and <c>slot</c> taken.</summary>
	private void ReadComponentBody(MockupComponent component, MermaidValue body, YamlSpan span)
	{
		if (body.Kind != MermaidValueKind.Sequence || body.Items.Count != 1)
		{
			var count = body.Kind == MermaidValueKind.Sequence ? body.Items.Count : 0;
			Fail(MockupProblems.InvalidElement, $"The body of {component.Name} is one element, its root, and it has {(count == 0 ? "none" : count.ToString(System.Globalization.CultureInfo.InvariantCulture))}. Write it as 'body:' with one '- .card:' under it, and the rest under that.", span.Line, span.Column);
			return;
		}

		var root = new List<MockupElement>(1);
		_reading = component;
		ReadChildren(body, span, root, component.Name);
		_reading = null;
		if (root.Count == 0)
		{
			return;
		}

		if (root[0].Tag == "slot")
		{
			Fail(MockupProblems.InvalidElement, $"The root of {component.Name} is a slot, and a root is an element. Put the slot in one, such as '- div:' with '- slot:' under it.", root[0].Line, root[0].Column);
			return;
		}

		component.Root = root[0];
	}

	/// <summary>A <c>slot</c> of a component's body: <c>- slot:</c> for the default slot, or <c>- slot: actions</c>.</summary>
	private void ReadSlot(MockupElement slot, MermaidValue value, YamlSpan span)
	{
		var name = "";
		if (value.Kind == MermaidValueKind.String)
		{
			name = value.String.Trim();
			if (!CssText.IsIdentifier(name))
			{
				Fail(MockupProblems.InvalidValue, $"'{name}' is not a slot's name. A slot is '- slot:' for the default slot, or '- slot: actions' for one named actions.", span.Line, span.Column);
				return;
			}
		}
		else if (value.Kind != MermaidValueKind.Null)
		{
			Fail(MockupProblems.InvalidElement, "A slot holds nothing, because a use gives what it draws. Write '- slot:' for the default slot, or '- slot: actions' for one named actions.", span.Line, span.Column);
			return;
		}

		var component = _reading!;
		if (component.Slots.Contains(name))
		{
			Fail(MockupProblems.InvalidElement, $"{SlotName(name, capital: true)} is in the body of {component.Name} twice. A slot draws what a use gives it, so give each slot one place.", slot.Line, slot.Column);
			return;
		}

		component.Slots.Add(name);
		slot.Slot = name;
	}

	/// <summary>A use of a component: a text, which is the prop <c>text</c>, its children, or its props and attributes.</summary>
	private void ReadUse(MockupElement use, string key, MermaidValue value, YamlSpan span)
	{
		switch (value.Kind)
		{
			case MermaidValueKind.String:
				// The key and the value are at the same place for a prop given as the use's scalar.
				use.Props = [new MockupRawAttribute("text", value.String) { KeyAt = span, ValueAt = span }];
				break;
			case MermaidValueKind.Sequence:
				ReadChildren(value, span, use.Children, key);
				break;
			case MermaidValueKind.Mapping:
				for (var i = 0; i < value.Entries.Count; i++)
				{
					var pair = value.EntryAt(i);
					var name = pair.Key;
					var keySpan = _spans.Key(value, i);
					var valueSpan = _spans.Value(value, i);
					if (Array.IndexOf(UseAttributes, name) < 0)
					{
						if (pair.Value.Kind is not (MermaidValueKind.String or MermaidValueKind.Null))
						{
							Fail(MockupProblems.InvalidValue, $"A prop's value is a text, such as '{name}: Ship the editor'.", valueSpan.Line, valueSpan.Column);
							continue;
						}

						use.Props ??= [];
						use.Props.Add(new MockupRawAttribute(name, pair.Value.Kind == MermaidValueKind.String ? pair.Value.String : "") { KeyAt = keySpan, ValueAt = valueSpan });
						continue;
					}

					if (pair.Value.Kind == MermaidValueKind.String
						&& pair.Value.String.Contains('$', StringComparison.Ordinal)
						&& name is "class" or "style" or "in")
					{
						use.Raw ??= [];
						use.Raw.Add(new MockupRawAttribute(name, pair.Value.String) { KeyAt = keySpan, ValueAt = valueSpan });
						continue;
					}

					ReadAttribute(use, key, name, pair.Value, keySpan, valueSpan);
				}

				break;
		}
	}

	/// <summary>
	/// Refuses a use of a name no component has, a prop its component lacks, a required prop it does not give, a child
	/// sent to a slot its component lacks, <c>slot</c> on an element that is not a child of a use, and a component that
	/// uses itself.
	/// </summary>
	private void CheckUses(MockupDocument document)
	{
		CheckUses(document, document.Body, null);
		foreach (var component in document.Components)
		{
			if (component.Root is { } root)
			{
				CheckUses(document, [root], null);
			}
		}

		var done = new HashSet<string>(StringComparer.Ordinal);
		var path = new List<MockupComponent>();
		foreach (var component in document.Components)
		{
			CheckCycles(document, component, path, done);
		}
	}

	private void CheckUses(MockupDocument document, List<MockupElement> elements, MockupElement? parent)
	{
		foreach (var element in elements)
		{
			if (element.Slot is { } slot && element.Tag != "slot" && parent is not { IsUse: true })
			{
				Fail(MockupProblems.InvalidElement, $"'slot: {slot}' sends a child of a component's use to a slot, and its parent is {Parent(parent)}. Put it under a use, such as '- PlanCard:' with the '{element.Tag}' under it.", element.SlotAt.Line, element.SlotAt.Column);
			}

			if (element.IsUse)
			{
				CheckUse(document, element);
			}

			CheckUses(document, element.Children, element);
		}
	}

	private void CheckUse(MockupDocument document, MockupElement use)
	{
		if (ComponentOf(document, use.Tag) is not { } component)
		{
			var (names, builtIn) = ComponentNames(document);
			var builtInSentence = builtIn.Count == 0 ? "" : $" The built-in components are {MockupProblems.List([.. builtIn])}.";
			Fail(MockupProblems.UnknownComponent, names.Count == 0
				? $"'{use.Tag}' is not a component, and the source defines none. Define it under 'components', with its props and a body of one element, such as 'components:' with '  {use.Tag}:' and '    body: [.card: $text]' under it.{builtInSentence}"
				: $"'{use.Tag}' is not a component. The components are {MockupProblems.List([.. names])}.{builtInSentence}", use.Line, use.Column);
			return;
		}

		foreach (var given in use.Props ?? [])
		{
			if (component.PropNamed(given.Name) is null)
			{
				var scalar = given.KeyAt.Line == given.ValueAt.Line && given.KeyAt.Column == given.ValueAt.Column && given.KeyAt.Length == given.ValueAt.Length ? $" The text after '{use.Tag}:' gives the prop text." : "";
				Fail(MockupProblems.UnknownProp, $"'{given.Name}' is not a prop of {component.Name}.{scalar} {PropsOf(component)}", given.KeyAt.Line, given.KeyAt.Column);
			}
		}

		foreach (var prop in component.Props)
		{
			if (prop.Default is null && Given(use, prop.Name) is null)
			{
				Fail(MockupProblems.MissingProp, $"{component.Name} needs the prop '{prop.Name}', which has no default. Give it on the use, as '- {use.Tag}: {{ {prop.Name}: ... }}', or give the prop a default.", use.Line, use.Column);
			}
		}

		if (component.Root is null)
		{
			return;
		}

		foreach (var child in use.Children)
		{
			var slot = child.Slot ?? "";
			if (!component.Slots.Contains(slot))
			{
				if (child.Slot is null)
				{
					var send = component.Slots.Count > 0 ? $"Send it to a slot, as 'slot: {component.Slots[0]}', or put" : "Put";
					Fail(MockupProblems.UnknownSlot, $"{component.Name} has no default slot, so a child without 'slot' is drawn nowhere. {SlotsOf(component)} {send} '- slot:' in the body of {component.Name}.", child.Line, child.Column);
				}
				else
				{
					Fail(MockupProblems.UnknownSlot, $"'{slot}' is not a slot of {component.Name}. {SlotsOf(component)}", child.SlotAt.Line, child.SlotAt.Column);
				}
			}
		}
	}

	/// <summary>Refuses a use, in the body of <paramref name="component"/> or under it, of a component on <paramref name="path"/>.</summary>
	private void CheckCycles(MockupDocument document, MockupComponent component, List<MockupComponent> path, HashSet<string> done)
	{
		if (done.Contains(component.Name) || component.Root is not { } root)
		{
			return;
		}

		path.Add(component);
		var uses = new List<MockupElement>();
		UsesUnder(root, uses);
		foreach (var use in uses)
		{
			// A library's component resolves its uses in its library, which a body of this file never reaches back to.
			if (ComponentOf(document, use.Tag) is not { } used || used.File != _fileName)
			{
				continue;
			}

			var at = path.IndexOf(used);
			if (at < 0)
			{
				CheckCycles(document, used, path, done);
				continue;
			}

			var through = new List<string>();
			for (var i = at + 1; i < path.Count; i++)
			{
				through.Add(path[i].Name);
			}

			Fail(MockupProblems.InvalidElement, through.Count == 0
				? $"{used.Name} uses itself, and a component may not, because its drawing would never end. Draw the inner part with its own elements, or with another component."
				: $"{used.Name} uses itself through {MockupProblems.List([.. through])}, and a component may not, because its drawing would never end. Draw the inner part with its own elements, or with another component.", use.Line, use.Column);
		}

		path.RemoveAt(path.Count - 1);
		done.Add(component.Name);
	}

	private static void UsesUnder(MockupElement element, List<MockupElement> into)
	{
		if (element.IsUse)
		{
			into.Add(element);
		}

		foreach (var child in element.Children)
		{
			UsesUnder(child, into);
		}
	}

	/// <summary>
	/// The component a use of <paramref name="name"/> draws where it stands: in a library's body, that library's; else
	/// the source's own, and then the one of the source's libraries.
	/// </summary>
	private readonly MockupComponent? ComponentOf(MockupDocument document, string name)
	{
		if (_library is { } library)
		{
			return library.Find(name);
		}

		if (_scope is { Component: { File: { } file } } && document.Files is { } files && files.Library(file) is { } home)
		{
			return home.Find(name);
		}

		foreach (var component in document.Components)
		{
			if (component.Name == name)
			{
				return component;
			}
		}

		if (document.Visible.TryGetValue(name, out var visible))
		{
			return visible;
		}

		return document.Files?.Library(MockupStandard.Name) is { } standard ? standard.Find(name) : null;
	}

	/// <summary>
	/// The names of the components a use where the uses are checked may name: those the source or the library defines
	/// or uses, and then the built-in ones of <c>standard</c> that none of them replaces.
	/// </summary>
	private readonly (List<string> Names, List<string> BuiltIn) ComponentNames(MockupDocument document)
	{
		List<string> names;
		MockupLibrary? standard;
		if (_library is { } library)
		{
			names = [.. library.Names];
			standard = library.BuiltIn;
		}
		else
		{
			names = document.Components.ConvertAll(static c => c.Name);
			foreach (var (name, _) in document.Visible)
			{
				if (!names.Contains(name))
				{
					names.Add(name);
				}
			}

			standard = document.Files?.Library(MockupStandard.Name);
		}

		var builtIn = new List<string>();
		foreach (var name in standard?.Names ?? [])
		{
			if (!names.Contains(name))
			{
				builtIn.Add(name);
			}
		}

		return (names, builtIn);
	}

	private static MockupRawAttribute? Given(MockupElement use, string prop)
	{
		foreach (var given in use.Props ?? [])
		{
			if (given.Name == prop)
			{
				return given;
			}
		}

		return null;
	}

	private static string PropsOf(MockupComponent component)
	{
		if (component.Props.Count == 0)
		{
			return $"{component.Name} has no props.";
		}

		var names = new string[component.Props.Count];
		for (var i = 0; i < names.Length; i++)
		{
			names[i] = component.Props[i].Name;
		}

		return $"Its props are {MockupProblems.List(names)}.";
	}

	private static string SlotsOf(MockupComponent component)
	{
		if (component.Slots.Count == 0)
		{
			return $"{component.Name} has no slots, so a use gives it no children.";
		}

		var names = new string[component.Slots.Count];
		for (var i = 0; i < names.Length; i++)
		{
			names[i] = SlotName(component.Slots[i], capital: false);
		}

		return $"Its slots are {MockupProblems.List(names)}.";
	}

	/// <summary>A slot as a message names it: <c>the default slot</c>, or its name in quotes.</summary>
	private static string SlotName(string name, bool capital) => name.Length > 0 ? $"'{name}'" : capital ? "The default slot" : "the default slot";

	/// <summary>
	/// Draws a use as its component's root: the root with each <c>$name</c> of the body read from the use's props, each
	/// slot drawn with what the use sends it, and the use's id, classes, <c>style</c> and <c>in</c> on the root.
	/// </summary>
	private void DrawUse(MockupDocument document, MockupElement use, List<MockupElement> into)
	{
		if (ComponentOf(document, use.Tag) is not { Root: { } root } component)
		{
			return;
		}

		for (var scope = _scope; scope is not null; scope = scope.Outer)
		{
			if (scope.Component == component)
			{
				// CheckCycles refused the use.
				return;
			}
		}

		var props = new MockupRow();
		foreach (var prop in component.Props)
		{
			props.Fields.Add(prop.Name);
			props.Values.Add(Given(use, prop.Name) is { } given ? Fill(given.Text, given.ValueAt.Line, given.ValueAt.Column) : prop.Default ?? "");
		}

		var before = into.Count;
		var file = _fileName;
		_scope = new MockupUseScope(component, props, use, _scope);
		_fileName = component.File;
		if (component.File is not null)
		{
			document.Drawing.Add(component);
		}

		if (Shown(root))
		{
			DrawOne(document, root, into);
		}

		_scope = _scope.Outer;
		_fileName = file;
		if (into.Count > before)
		{
			OnRoot(component, use, into[^1]);
		}
	}

	/// <summary>Puts the use's id, classes, <c>style</c> and <c>in</c> on the root it drew, and marks it a root of the component.</summary>
	private void OnRoot(MockupComponent component, MockupElement use, MockupElement root)
	{
		(root.Components ??= []).Add(component);
		root.Id ??= use.Id;
		root.Classes.AddRange(use.Classes);
		root.Style.AddRange(use.Style);
		root.StyleText = Joined(root.StyleText, use.StyleText);
		if (use.In is { } states)
		{
			root.In = root.In is { } own ? own.FindAll(states.Contains) : states;
		}

		foreach (var attribute in use.Raw ?? [])
		{
			if (Fill(attribute.Text, attribute.ValueAt.Line, attribute.ValueAt.Column) is { } text)
			{
				var style = root.StyleText;
				if (attribute.Html && attribute.Name == "in")
				{
					ReadInWords(root, text, attribute.ValueAt);
					continue;
				}

				ReadAttribute(root, use.Tag, attribute.Name, MermaidValue.FromString(text), attribute.KeyAt, attribute.ValueAt);
				if (attribute.Name == "style")
				{
					root.StyleText = Joined(style, text);
				}
			}
		}
	}

	private static string? Joined(string? first, string? second) =>
		first is null ? second : second is null ? first : $"{first}; {second}";

	/// <summary>Draws what the use around the body sends to the slot, where the use stands: with its rows and its own component's props.</summary>
	private void DrawSlot(MockupDocument document, MockupElement slot, List<MockupElement> into)
	{
		var scope = _scope!;
		var name = slot.Slot ?? "";
		var file = _fileName;
		_scope = scope.Outer;
		_fileName = scope.Outer?.Component.File;
		foreach (var child in scope.Use.Children)
		{
			if ((child.Slot ?? "") == name)
			{
				DrawElement(document, child, into);
			}
		}

		_scope = scope;
		_fileName = file;
	}
}

/// <summary>A use whose component's body is being drawn: its component, the values of its props, and the use around it.</summary>
internal sealed class MockupUseScope(MockupComponent component, MockupRow props, MockupElement use, MockupUseScope? outer)
{
	public MockupComponent Component { get; } = component;

	public MockupRow Props { get; } = props;

	public MockupElement Use { get; } = use;

	public MockupUseScope? Outer { get; } = outer;
}
