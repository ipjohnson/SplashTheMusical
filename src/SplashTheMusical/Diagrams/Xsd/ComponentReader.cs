using System.Text;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Xsd;

/// <summary>
/// What the readers of XML Schema and of WSDL share: the attributes of an element, the names that components have and the
/// QNames that stand for them, and the problems, each at its place.
/// </summary>
/// <param name="language">The language's name, as a problem says it.</param>
internal abstract class ComponentReader(string language, PlacedMarkup markup, MarkupProblems problems, DiagramParseContext context)
{
	protected PlacedMarkup Markup { get; } = markup;

	protected DiagramParseContext Context { get; } = context;

	protected void Error(string message, YamlSpan place) => problems.Error(message, place);

	protected void Warn(string message, YamlSpan place) => problems.Warn(message, place);

	protected void Misplaced(MarkupNode node, MarkupNode parent, string holds) =>
		Error($"'{Markup.NameOf(node)}' does not stand in '{Markup.NameOf(parent)}', which holds {holds}.", Markup.PlaceOf(node));

	/// <summary>Warns of each attribute of <paramref name="node"/> that is not one of <paramref name="allowed"/>, which holds names with a space between them.</summary>
	protected void Attributes(MarkupNode node, string allowed)
	{
		foreach (var attribute in node.Attributes)
		{
			Context.Checkpoint.Check();
			if (!attribute.IsNamespaceDeclaration && attribute.NamespaceName.Length == 0 && !HoldsWord(allowed, attribute.LocalName))
			{
				Warn($"The '{node.LocalName}' has no attribute '{attribute.LocalName}' here, so it does nothing.", Markup.NamePlaceOf(node, attribute));
			}
		}
	}

	protected static bool HoldsWord(string words, string word)
	{
		var at = words.IndexOf(word, StringComparison.Ordinal);
		while (at >= 0)
		{
			var end = at + word.Length;
			if ((at == 0 || words[at - 1] == ' ') && (end == words.Length || words[end] == ' '))
			{
				return true;
			}

			at = words.IndexOf(word, end, StringComparison.Ordinal);
		}

		return false;
	}

	/// <summary>The value of an attribute without the space around it, or <c>null</c> when it is not there or empty.</summary>
	protected static string? Token(MarkupNode node, string name) => node.Attribute(name)?.Value.Trim() is { Length: > 0 } value ? value : null;

	/// <summary>The name a component gives itself, or <c>null</c>. One that is no NCName of Namespaces in XML is a warning.</summary>
	protected string? Name(MarkupNode node)
	{
		if (Token(node, "name") is not { } name)
		{
			return null;
		}

		for (var i = 0; i < name.Length; i++)
		{
			var c = name[i];
			if (!(c >= '\u0080' || char.IsAsciiLetter(c) || c == '_' || (i > 0 && (char.IsAsciiDigit(c) || c is '-' or '.'))))
			{
				Warn($"'{name}' is not a name {language} allows. A name starts with a letter or _ and holds letters, digits, '.', '-' and '_'.", Markup.PlaceOf(node, node.Attribute("name")!));
				break;
			}
		}

		return name;
	}

	/// <summary>The one name that the attribute <paramref name="attribute"/> holds, or <c>null</c> when it is not there or empty.</summary>
	protected XsdReference? OnlyOf(List<XsdReference> references, string attribute)
	{
		if (references.Count > 1)
		{
			Warn($"The attribute '{attribute}' holds one name, so only '{references[0].Text}' is taken.", references[1].Place);
		}

		return references.Count == 0 ? null : references[0];
	}

	/// <summary>
	/// The names in the attribute <paramref name="attribute"/>, each with the namespace its prefix stands for. One whose
	/// prefix is not declared is a warning, and is <see cref="XsdReference.IsMissing"/>.
	/// </summary>
	protected List<XsdReference> QNames(MarkupNode node, string attribute)
	{
		var references = new List<XsdReference>();
		if (node.Attribute(attribute) is not { } names)
		{
			return references;
		}

		var value = names.Value;
		var at = 0;
		while (at < value.Length)
		{
			if (IsSpace(value[at]))
			{
				at++;
				continue;
			}

			Context.Checkpoint.Check();
			var start = at;
			while (at < value.Length && !IsSpace(value[at]))
			{
				at++;
			}

			var text = value[start..at];
			var colon = text.IndexOf(':');
			var prefix = colon < 0 ? "" : text[..colon];
			var space = NamespaceOf(node, prefix);
			var reference = new XsdReference(text, space ?? "", text[(colon + 1)..], Markup.PlaceOf(node, names, start, at - start));
			if (space is null)
			{
				reference.IsOutside = true;
				reference.IsMissing = true;
				Warn($"The prefix '{prefix}' is not declared, so '{text}' opens nothing. An element around its use declares it with 'xmlns:{prefix}'.", reference.Place);
			}

			references.Add(reference);
		}

		return references;
	}

	private static bool IsSpace(char c) => c is ' ' or '\t' or '\r' or '\n';

	/// <summary>
	/// The namespace <paramref name="prefix"/> stands for at <paramref name="node"/>, or <c>null</c> for one that is not
	/// declared. An empty prefix gives the default namespace, or an empty text without one.
	/// </summary>
	private static string? NamespaceOf(MarkupNode node, string prefix)
	{
		for (var around = node; around is not null; around = around.Parent)
		{
			foreach (var attribute in around.Attributes)
			{
				if (attribute.IsNamespaceDeclaration && (prefix.Length == 0 ? attribute.Prefix.Length == 0 : attribute.Prefix.Length > 0 && attribute.LocalName == prefix))
				{
					return attribute.Value;
				}
			}
		}

		return prefix.Length == 0 ? "" : prefix == "xml" ? SvgMarkup.XmlNamespace : null;
	}

	/// <summary>The lines of <paramref name="text"/> without the space around each, and with one empty line at most between two, or <c>null</c>.</summary>
	protected static string? TextOf(StringBuilder text)
	{
		var all = text.ToString();
		var result = new StringBuilder();
		var isEmpty = false;
		var start = 0;
		while (start < all.Length)
		{
			var end = all.IndexOf('\n', start);
			end = end < 0 ? all.Length : end;
			var line = all.AsSpan(start, end - start).Trim();
			start = end + 1;
			if (line.IsEmpty)
			{
				isEmpty = true;
				continue;
			}

			if (result.Length > 0)
			{
				result.Append(isEmpty ? "\n\n" : "\n");
			}

			result.Append(line);
			isEmpty = false;
		}

		return result.Length == 0 ? null : result.ToString();
	}
}
