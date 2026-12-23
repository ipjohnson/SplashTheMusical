using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The presets and libraries of a registry, as docs/mockup.md's Libraries and What a host gives a render give them: a
/// file read as a preset or a library, a library's bodies checked once its <c>use</c> is resolved, and a source's
/// <c>preset</c> and <c>use</c> resolved in the registry it is parsed with.
/// </summary>
internal ref partial struct MockupParser
{
	/// <summary>
	/// The preset or library <paramref name="name"/> whose keyword is at <see cref="MockupParseContext.BodyStart"/>, or
	/// <c>null</c> when it has a problem, each in <paramref name="context"/>.
	/// </summary>
	public static MockupFile? ParseFile(string name, string text, MockupFileKind kind, MockupParseContext context)
	{
		var parser = new MockupParser(text, context) { _fileName = name };
		return parser.ReadFile(name, text, kind);
	}

	private MockupFile? ReadFile(string name, string text, MockupFileKind kind)
	{
		if (ReadYaml(out var line) is not { } value)
		{
			return null;
		}

		var kindName = MockupFiles.KindName(kind);
		var keys = kind == MockupFileKind.Preset ? "style" : "style, components and use";
		if (value.Kind is not (MermaidValueKind.Null or MermaidValueKind.Mapping))
		{
			Fail(MockupProblems.Yaml, $"A {kindName}'s body is a mapping of {keys}, such as 'style: |' with '  .card {{ padding: 16px }}' under it.", line + 1, 1);
			return null;
		}

		var file = new MockupFile(name, text, kind) { Palette = MockupPresets.Default };
		var scratch = new MockupDocument();
		var styleLine = line;
		var styleColumn = 1;
		for (var i = 0; value.Kind == MermaidValueKind.Mapping && i < value.Entries.Count; i++)
		{
			var pair = value.EntryAt(i);
			var key = pair.Key;
			var entry = pair.Value;
			var keySpan = _spans.Key(value, i);
			var valueSpan = _spans.Value(value, i);
			switch (key)
			{
				case "style":
					(styleLine, styleColumn) = (keySpan.Line, keySpan.Column);
					if (Text(entry, "style", valueSpan) is { } css)
					{
						MockupCssReader.ReadRules(css, TextPlace(valueSpan), file.Rules, _context.Add);
					}

					break;
				case "components" when kind == MockupFileKind.Library:
					ReadComponents(entry, valueSpan, scratch);
					break;
				case "use" when kind == MockupFileKind.Library:
					ReadUses(entry, valueSpan, file.Uses);
					break;
				case "components":
					Fail(MockupProblems.UnknownKey, "A preset styles the tags and the classes, and defines no components. Put them in a library, which a source names in 'use'.", keySpan);
					break;
				case "use":
					Fail(MockupProblems.UnknownKey, "A preset styles the tags and the classes, and uses no library. A source names its libraries in 'use'.", keySpan);
					break;
				case "body" or HtmlKey:
					Fail(MockupProblems.UnknownKey, kind == MockupFileKind.Preset
						? $"A preset styles the tags and the classes, and draws nothing by itself, so it has no '{key}'."
						: $"A library draws nothing by itself, so it has no '{key}'. A source that names it in 'use' draws its components.", keySpan);
					break;
				default:
					var ofSource = Array.IndexOf(BodyKeys, key) >= 0 ? $"'{key}' is a key of a source" : $"'{key}' is not a key of a mockup";
					Fail(MockupProblems.UnknownKey, $"{ofSource}, and a {kindName} holds {keys}.", keySpan);
					break;
			}
		}

		foreach (var (_, names, _) in _ins)
		{
			var (state, inLine, inColumn) = names[0];
			Fail(MockupProblems.UnknownState, $"'in: {state}' names a state of a source, and a library has no states, so the body of its component takes no 'in'. Give 'in' to the use, as '- PlanCard: {{ in: {state} }}'.", inLine, inColumn);
		}

		if (kind == MockupFileKind.Preset)
		{
			CheckClasses(file, styleLine, styleColumn);
		}

		var problem = _failed;
		foreach (var diagnostic in _context.Diagnostics)
		{
			problem |= diagnostic.Severity == DiagnosticSeverity.Error;
		}

		if (problem)
		{
			return null;
		}

		SetFileOfRules(file.Rules, name);
		foreach (var component in scratch.Components)
		{
			SetFileOfRules(component.Rules, name);
			if (component.Root is { } root)
			{
				SetFileOfElement(root, name);
			}

			file.Components.Add(component);
		}

		return file;
	}

	/// <summary>Refuses a preset whose <c>style</c> leaves a class of the presets without a rule.</summary>
	private void CheckClasses(MockupFile file, int line, int column)
	{
		var named = new HashSet<string>(StringComparer.Ordinal);
		foreach (var rule in file.Rules)
		{
			foreach (var selector in rule.Selectors)
			{
				foreach (var compound in selector.Compounds)
				{
					named.UnionWith(compound.Classes);
				}
			}
		}

		var missing = new List<string>();
		foreach (var (classes, _) in MockupPresets.ClassGroups)
		{
			foreach (var name in classes)
			{
				if (!named.Contains(name))
				{
					missing.Add("." + name);
				}
			}
		}

		if (missing.Count > 0)
		{
			Fail(MockupProblems.InvalidValue, $"A preset styles every class a source may use, so a source changes its preset without changing its tree, and this one has no rule for {MockupProblems.List([.. missing])}. Give each a rule in 'style', such as '{missing[0]} {{ padding: 4px }}'.", line, column);
		}
	}

	/// <summary>The declarations of the rules with the file they are in, so a problem the cascade finds in one names it.</summary>
	private static void SetFileOfRules(List<MockupRule> rules, string name)
	{
		foreach (var rule in rules)
		{
			SetFileOfDeclarations(rule.Declarations, name);
		}
	}

	private static void SetFileOfDeclarations(List<MockupDeclaration> declarations, string name)
	{
		for (var i = 0; i < declarations.Count; i++)
		{
			var declaration = declarations[i];
			declarations[i] = declaration.In(name);
		}
	}

	private static void SetFileOfElement(MockupElement element, string name)
	{
		SetFileOfDeclarations(element.Style, name);
		foreach (var child in element.Children)
		{
			SetFileOfElement(child, name);
		}
	}

	/// <summary>The names of <c>use</c>: one library's name, or a list of them.</summary>
	private void ReadUses(MermaidValue entry, YamlSpan span, List<MockupNamed> into)
	{
		if (entry.Kind == MermaidValueKind.String)
		{
			AddUse(entry.String.Trim(), span, into);
			return;
		}

		if (entry.Kind == MermaidValueKind.Null)
		{
			return;
		}

		if (entry.Kind != MermaidValueKind.Sequence)
		{
			Fail(MockupProblems.InvalidValue, "'use' is a list of the names of libraries, such as 'use: [app]'.", span);
			return;
		}

		for (var i = 0; i < entry.Items.Count; i++)
		{
			var place = _spans.Item(entry, i);
			if (entry.Items[i].Kind != MermaidValueKind.String)
			{
				Fail(MockupProblems.InvalidValue, "A library of 'use' is a name, such as 'app'.", place);
				continue;
			}

			AddUse(entry.Items[i].String.Trim(), place, into);
		}
	}

	private void AddUse(string name, YamlSpan place, List<MockupNamed> into)
	{
		if (!CssText.IsIdentifier(name))
		{
			Fail(MockupProblems.InvalidValue, $"'{name}' is not a library's name. 'use' names libraries the host gives, such as 'use: [app]', and never a path.", place);
			return;
		}

		if (into.Exists(use => use.Name == name))
		{
			Fail(MockupProblems.InvalidValue, $"'use' names the library '{name}' twice. Name each library once.", place);
			return;
		}

		into.Add(new MockupNamed(name, place.Line, place.Column));
	}

	/// <summary>
	/// Gives the source the preset and the libraries of the registry it is parsed with: the default preset when it
	/// names none, and <c>standard</c>, the default libraries and then those of <c>use</c>, whose components a use
	/// names where the source defines none of that name. <c>standard</c>'s rules come first and its components are
	/// found last, so a library's component of the same name is no warning. A name the registry lacks is a problem
	/// that lists what it has.
	/// </summary>
	private void ResolveFiles(MockupDocument document, bool presetWritten)
	{
		var files = _context.Files;
		document.Files = files;
		document.DefaultPreset = files.DefaultPreset;
		if (!presetWritten)
		{
			document.Preset = files.DefaultPreset;
		}

		document.PresetFile = files.Preset(document.Preset);
		var names = new List<string>();
		if (files.Library(MockupStandard.Name) is { } standard)
		{
			document.Libraries.Add(standard.File);
		}

		foreach (var name in files.DefaultLibraries)
		{
			if (files.Library(name) is { } library)
			{
				MockupFiles.Merge(library, document.Libraries, document.Visible, names, null, default, document.Shadowed);
			}
		}

		foreach (var use in document.Uses)
		{
			if (Array.IndexOf(files.DefaultLibraries, use.Name) >= 0)
			{
				continue;
			}

			if (files.Library(use.Name) is not { } library)
			{
				Fail(MockupProblems.UnknownLibrary, $"'{use.Name}' is not a library. {MockupFiles.LibrariesSentence(files.LibraryNames())}", use.Line, use.Column);
				continue;
			}

			MockupFiles.Merge(library, document.Libraries, document.Visible, names, null, use, document.Shadowed);
		}
	}

	/// <summary>
	/// Checks the bodies of the library's own components against the components it sees: each use's component, props
	/// and slots, a component that uses itself, and each <c>$name</c> and <c>if</c> a body reads.
	/// </summary>
	public static void CheckLibrary(MockupLibrary library, MockupParseContext context)
	{
		var parser = new MockupParser(library.File.Text, context) { _fileName = library.File.Name, _library = library };
		parser.CheckFile(library.File);
	}

	private void CheckFile(MockupFile file)
	{
		var document = new MockupDocument { Components = file.Components };
		CheckUses(document);
		foreach (var component in file.Components)
		{
			if (component.Root is not { } root)
			{
				continue;
			}

			var props = new MockupRow();
			foreach (var prop in component.Props)
			{
				props.Fields.Add(prop.Name);
				props.Values.Add("");
			}

			_scope = new MockupUseScope(component, props, root, null);
			CheckReads(root);
			_scope = null;
		}
	}

	/// <summary>Reads each text and <c>if</c> of the body as a draw does, so a <c>$name</c> no prop has is a problem now.</summary>
	private void CheckReads(MockupElement element)
	{
		_context.Checkpoint.Check();
		Shown(element);
		Fill(element.Text, element.Line, element.Column);
		Fill(element.Value, element.Line, element.Column);
		Fill(element.Placeholder, element.Line, element.Column);
		Fill(element.Name, element.Line, element.Column);
		Fill(element.Alt, element.Line, element.Column);
		Fill(element.Href, element.Line, element.Column);
		foreach (var attribute in element.Raw ?? [])
		{
			Fill(attribute.Text, attribute.ValueAt.Line, attribute.ValueAt.Column);
		}

		foreach (var given in element.Props ?? [])
		{
			Fill(given.Text, given.ValueAt.Line, given.ValueAt.Column);
		}

		if (element.Runs is { } runs)
		{
			CheckReads(runs, element);
		}

		foreach (var child in element.Children)
		{
			CheckReads(child);
		}
	}

	private void CheckReads(List<MockupRun> runs, MockupElement owner)
	{
		foreach (var run in runs)
		{
			if (run.Element is not { } element)
			{
				Fill(run.Text, owner.Line, owner.Column);
				continue;
			}

			Fill(element.Text, element.Line, element.Column);
			Fill(element.Href, element.Line, element.Column);
			if (element.Runs is { } inner)
			{
				CheckReads(inner, element);
			}
		}
	}
}
