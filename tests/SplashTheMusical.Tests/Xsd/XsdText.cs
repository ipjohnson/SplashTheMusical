using SplashTheMusical.Benchmarks;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Xsd;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Xsd;

/// <summary>Reads a source with <see cref="XsdReader"/>, and writes each component it gives as a line.</summary>
internal static class XsdText
{
	/// <summary>The line of the keyword and a schema's start tag, so that the first line of <paramref name="body"/> is line 3.</summary>
	public static string Schema(string body) =>
		"xsd\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:t=\"urn:t\" targetNamespace=\"urn:t\">\n" + body + "\n</xs:schema>";

	public static string Corpus(string name) =>
		"xsd\n" + File.ReadAllText(Path.Combine(Repository.Resolve("corpus/xsd"), name)).ReplaceLineEndings("\n");

	public static XsdDocument? Read(string source, out string[] problems, ResourceLimits? limits = null, CancellationToken cancellation = default)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var context = new DiagramParseContext(XsdDocument.Type, 0, limits ?? ResourceLimits.Default with { RenderDeadline = null }, diagnostics, cancellation);
		var document = XsdReader.Read(source, context);
		problems = [.. diagnostics.Select(d => d.ToString())];
		return document;
	}

	/// <summary>The schema of <paramref name="source"/>, which reads with the problems <paramref name="warnings"/> alone.</summary>
	public static XsdSchema SchemaOf(string source, params string[] warnings)
	{
		var document = Read(source, out var problems);
		problems.Should().Equal(warnings);
		return NotNull(document).Schema;
	}

	/// <summary>Each component with its place, and its description after a dash.</summary>
	public static List<string> Describe(XsdSchema schema)
	{
		var lines = new List<string> { $"schema {string.Join(", ", schema.Namespaces)}{Words(schema.Description)}" };
		void Add(int depth, XsdComponent component, string text) =>
			lines.Add($"{new string(' ', depth * 2)}{component.Place.Line}:{component.Place.Column} {text}{Words(component.Description)}");

		void Inner(int depth, string word, XsdTypeUse? use)
		{
			if (use?.Type is { } type)
			{
				Type(depth, type, word);
			}
		}

		void Values(int depth, XsdType type)
		{
			foreach (var facet in type.Enumeration.Concat(type.Facets))
			{
				Add(depth, facet, $"{facet.Name} '{facet.Value}'{(facet.IsFixed ? " fixed" : "")}");
			}
		}

		void Type(int depth, XsdType type, string word)
		{
			var derivation = type.Derivation == XsdDerivation.None ? "" : " " + type.Derivation.ToString().ToLowerInvariant();
			var members = type.Members.Count == 0 ? "" : " of " + string.Join(" | ", type.Members.Select(Use));
			Add(
				depth,
				type,
				$"{word}{(type.IsAbstract ? "abstract " : "")}{(type.IsMixed ? "mixed " : "")}{(type.HasSimpleContent ? "simple content " : "")}{(type.IsComplex ? "complex" : "simple")}"
				+ $"{(type.Name.Length > 0 ? " " + type.Name : "")}{derivation}{Of(type.Base)}{Of(type.Item)}{members}");
			Inner(depth + 1, "base ", type.Base);
			Inner(depth + 1, "item ", type.Item);
			foreach (var member in type.Members)
			{
				Inner(depth + 1, "member ", member);
			}

			Inner(depth + 1, "content ", type.Content);
			Values(depth + 1, type);
			Part(depth + 1, type.Particle);
			AttributesOf(depth + 1, type.Attributes);
		}

		void Element(int depth, XsdElement element, string occurs)
		{
			Add(
				depth,
				element,
				$"{(element.IsAbstract ? "abstract " : "")}element {element.Name}{occurs}{Of(element.Type)}{(element.IsNillable ? " nillable" : "")}{Value(element.Default, element.Fixed)}"
				+ (element.Substitutes.Count == 0 ? "" : " for " + string.Join(' ', element.Substitutes.Select(Name))));
			Inner(depth + 1, "", element.Type);
		}

		void Part(int depth, XsdParticle? part)
		{
			if (part is null)
			{
				return;
			}

			var occurs = part is { MinOccurs: "1", MaxOccurs: "1" } ? "" : $" {part.MinOccurs}..{part.MaxOccurs}";
			if (part.Element is { } element)
			{
				Element(depth, element, occurs);
				return;
			}

			var word = part.Kind.ToString().ToLowerInvariant();
			Add(depth, part, $"{word}{(part.Reference is { } reference ? " ref " + Name(reference) : "")}{(part.Wildcard is { } any ? Wildcard(any) : "")}{occurs}");
			foreach (var item in part.Items)
			{
				Part(depth + 1, item);
			}
		}

		void Attribute(int depth, XsdAttribute attribute)
		{
			var name = attribute.Reference is { } reference ? "ref " + Name(reference) : attribute.Name;
			var use = attribute.Use == XsdUse.Optional ? "" : " " + attribute.Use.ToString().ToLowerInvariant();
			Add(depth, attribute, $"attribute {name}{Of(attribute.Type)}{use}{Value(attribute.Default, attribute.Fixed)}");
			Inner(depth + 1, "", attribute.Type);
		}

		void AttributesOf(int depth, XsdAttributes attributes)
		{
			foreach (var attribute in attributes.Items)
			{
				Attribute(depth, attribute);
			}

			foreach (var group in attributes.Groups)
			{
				lines.Add($"{new string(' ', depth * 2)}{group.Place.Line}:{group.Place.Column} attributes of {Name(group)}");
			}

			if (attributes.Any is { } any)
			{
				Add(depth, any, $"any attribute{Wildcard(any)}");
			}
		}

		foreach (var element in schema.Elements.Items)
		{
			Element(0, element, "");
		}

		foreach (var attribute in schema.Attributes.Items)
		{
			Attribute(0, attribute);
		}

		foreach (var type in schema.Types.Items)
		{
			Type(0, type, "");
		}

		foreach (var group in schema.Groups.Items)
		{
			Add(0, group, $"group {group.Name}");
			Part(1, group.Particle);
		}

		foreach (var group in schema.AttributeGroups.Items)
		{
			Add(0, group, $"attribute group {group.Name}");
			AttributesOf(1, group.Attributes);
		}

		return lines;
	}

	private static string Words(string? description) => description is null ? "" : " - " + description.Replace("\n", "|", StringComparison.Ordinal);

	private static string Value(string? standard, string? isFixed) => (standard is null ? "" : $" = '{standard}'") + (isFixed is null ? "" : $" fixed '{isFixed}'");

	private static string Wildcard(XsdWildcard any) => $" {any.Namespaces}{(any.NotNamespaces is { } not ? " but " + not : "")} {any.Process}";

	private static string Of(XsdTypeUse? use) => use is null ? "" : ": " + Use(use);

	private static string Use(XsdTypeUse use) => use.Reference is { } reference ? Name(reference) : "in place";

	/// <summary>The name as it is written, with its namespace when a prefix hides that, and a mark when it is outside.</summary>
	private static string Name(XsdReference reference) => reference.Text + (reference.IsOutside ? " (outside)" : "");
}
