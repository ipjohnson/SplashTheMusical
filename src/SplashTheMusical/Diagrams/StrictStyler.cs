
namespace SplashTheMusical.Diagrams;

/// <summary>
/// A module whose diagrams have styling statements, which it drops from a copy of the document for
/// <see cref="StrictStyling"/>.
/// </summary>
internal interface IStrictStylingModule
{
	/// <summary>
	/// The document without the styling <paramref name="styler"/> drops, with each dropped item given to
	/// <see cref="StrictStyler.Drop"/>. It never changes <paramref name="document"/>, and returns it when nothing is dropped.
	/// </summary>
	MermaidDocument Strip(MermaidDocument document, StrictStyler styler);
}

/// <summary>
/// One render's <see cref="StrictStyling"/>: which classes stay, and where a dropped item goes. A styler that does not
/// report drops silently, as <see cref="IMermaidRenderer.ResolveStyles(MermaidDocument, RenderOptions?)"/> needs.
/// </summary>
internal sealed class StrictStyler
{
	/// <summary>The config keys a diagram cannot set, dropped at every depth as a locked key is.</summary>
	internal static readonly string[] ConfigKeys = ["theme", "themeVariables", "themeCSS", "look", "fontFamily"];

	private readonly StrictStyling _policy;
	private readonly ICollection<MermaidDiagnostic>? _diagnostics;
	private readonly bool _report;

	public StrictStyler(StrictStyling policy, ICollection<MermaidDiagnostic>? diagnostics, bool report)
	{
		_policy = policy;
		_diagnostics = diagnostics;
		_report = report;
	}

	/// <summary>Whether a diagram may give an element the class <paramref name="className"/>.</summary>
	public bool Allows(string className)
	{
		if (_policy.AllowedClasses is ICollection<string> collection)
		{
			return collection.Contains(className);
		}

		foreach (var allowed in _policy.AllowedClasses)
		{
			if (string.Equals(allowed, className, StringComparison.Ordinal))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Reports <paramref name="item"/>, such as <c>classDef hot</c>, or refuses the diagram for it.</summary>
	/// <exception cref="MermaidParseException">The mode is <see cref="StrictStylingMode.Refuse"/>.</exception>
	public void Drop(string item)
	{
		if (!_report)
		{
			return;
		}

		if (_policy.Mode == StrictStylingMode.Refuse)
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, $"Strict styling refuses {item}.", 0, 0));
		}

		_diagnostics?.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, $"Strict styling dropped {item}.", 0, 0));
	}

	/// <summary>
	/// The classes of <paramref name="classes"/> the policy allows, with <c>class X on target</c> dropped for each other.
	/// The same list when it drops none.
	/// </summary>
	public List<string>? Classes(List<string>? classes, string target)
	{
		if (classes is null || classes.TrueForAll(Allows))
		{
			return classes;
		}

		var kept = new List<string>(classes.Count);
		foreach (var className in classes)
		{
			if (Allows(className))
			{
				kept.Add(className);
			}
			else
			{
				Drop($"class {className} on {target}");
			}
		}

		return kept;
	}

	/// <summary>The class <paramref name="className"/> when it is allowed, else <c>null</c> with the class dropped.</summary>
	public string? Class(string? className, string target)
	{
		if (className is null || Allows(className))
		{
			return className;
		}

		Drop($"class {className} on {target}");
		return null;
	}

	/// <summary>
	/// The config of the front matter and the directives without <see cref="ConfigKeys"/>, at every depth, with each
	/// dropped key reported by its path, such as <c>config key flowchart.fontFamily</c>. The same value when it has none.
	/// </summary>
	public MermaidValue Config(MermaidValue config) => Strip(config, "");

	private MermaidValue Strip(MermaidValue value, string path)
	{
		if (value.Kind == MermaidValueKind.Sequence)
		{
			List<MermaidValue>? items = null;
			for (var i = 0; i < value.Items.Count; i++)
			{
				var item = Strip(value.Items[i], path);
				if (items is null && !ReferenceEquals(item, value.Items[i]))
				{
					items = new List<MermaidValue>(value.Items.Count);
					for (var j = 0; j < i; j++)
					{
						items.Add(value.Items[j]);
					}
				}

				items?.Add(item);
			}

			return items is null ? value : MermaidValue.FromItems(items);
		}

		if (value.Kind != MermaidValueKind.Mapping)
		{
			return value;
		}

		OrderedDictionary<string, MermaidValue>? entries = null;
		var index = 0;
		foreach (var (key, item) in value.Entries)
		{
			var keyPath = path.Length == 0 ? key : path + "." + key;
			if (Array.IndexOf(ConfigKeys, key) >= 0)
			{
				Drop("config key " + keyPath);
				entries ??= Prefix(value, index);
			}
			else
			{
				var stripped = Strip(item, keyPath);
				if (entries is null && !ReferenceEquals(stripped, item))
				{
					entries = Prefix(value, index);
				}

				entries?.Add(key, stripped);
			}

			index++;
		}

		return entries is null ? value : MermaidValue.FromEntries(entries);
	}

	private static OrderedDictionary<string, MermaidValue> Prefix(MermaidValue mapping, int count)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		foreach (var (key, item) in mapping.Entries)
		{
			if (entries.Count == count)
			{
				break;
			}

			entries.Add(key, item);
		}

		return entries;
	}
}
