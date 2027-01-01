using System.Diagnostics.CodeAnalysis;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Mockups;

namespace SplashTheMusical;

/// <summary>
/// The entry point of the diagram type <c>mockup</c>: a picture of a screen, written as a tree of HTML-like elements
/// in YAML and styled with a subset of CSS. The type is STM's own, and <see cref="Mermaid.Default"/> reads it.
/// </summary>
/// <remarks>
/// The type is a prototype. This version reads <c>body</c>, <c>style</c>, <c>preset</c>, <c>canvas</c> and
/// <c>states</c>, and draws boxes, text, controls, images and icons with flex layout. Its syntax and this API may change
/// in any release until the attribute is removed.
/// </remarks>
[Experimental(DiagnosticId)]
public static class Mockup
{
	/// <summary>The id of the diagnostic a use of the type gives, which a project that uses it suppresses.</summary>
	public const string DiagnosticId = "STM0001";

	/// <summary>The module of the type, for a <see cref="Mermaid"/> a host builds with its own options.</summary>
	public static IDiagramModule Module => MockupModule.Instance;

	/// <summary>
	/// A module of the type whose sources take their presets and libraries from <paramref name="registry"/>, unless a
	/// call's <see cref="ParseOptions.MockupRegistry"/> or <see cref="RenderOptions.MockupRegistry"/> gives another.
	/// </summary>
	public static IDiagramModule ModuleWith(MockupRegistry registry)
	{
		ArgumentNullException.ThrowIfNull(registry);
		return ReferenceEquals(registry, MockupRegistry.Default) ? MockupModule.Instance : new MockupModule(registry.Files);
	}

	/// <summary><see cref="Mermaid.Default"/>, which reads mockups.</summary>
	public static Mermaid Default => Mermaid.Default;

	/// <summary>
	/// The format on one page, for an agent's instructions: the file, the forms of an element, every tag, attribute,
	/// selector and property the parser takes with their values, the presets' classes, the defaults, and a worked example.
	/// It is the text <c>stm mockup --reference</c> prints, with a line break after each line.
	/// </summary>
	public static string Reference => MockupReference.Text;

	/// <summary>
	/// Converts a one-file HTML prototype into a mockup's source in the canonical form, which is what
	/// <c>stm mockup --from-html</c> writes. The tags, attributes, selectors and properties of the subset are kept, and
	/// each one outside it is dropped with a warning in <paramref name="diagnostics"/> at its line and column in the
	/// HTML. The source names the preset <c>none</c>, because a prototype styles itself.
	/// </summary>
	/// <param name="html">The prototype: one file with its <c>style</c> blocks. STM fetches no stylesheet and runs no script.</param>
	/// <param name="diagnostics">Gets each warning, and an error when the HTML has no element or the source has a problem the converter cannot drop.</param>
	/// <param name="canvasWidth">The canvas's width in pixels, above 0 and at most 100,000.</param>
	/// <returns>The source, or <c>null</c> when the HTML holds no element.</returns>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="canvasWidth"/> is not above 0 and at most 100,000.</exception>
	/// <exception cref="MermaidResourceLimitException">The HTML has more elements than <see cref="ResourceLimits.MaxElements"/>, or nests deeper than <see cref="ResourceLimits.MaxRecursionDepth"/>.</exception>
	public static string? FromHtml(string html, ICollection<MermaidDiagnostic> diagnostics, double canvasWidth = MockupDocument.DefaultCanvasWidth)
	{
		ArgumentNullException.ThrowIfNull(html);
		ArgumentNullException.ThrowIfNull(diagnostics);
		CheckWidth(canvasWidth);
		return MockupFromHtml.Convert(html, canvasWidth, diagnostics, ResourceLimits.Default);
	}

	/// <summary>
	/// Converts a JSON Schema, or a request body or schema of an OpenAPI spec, into the source of a mockup of the form a
	/// person would fill in, which an author can edit. It is what <c>stm mockup --from-schema</c> writes. A string is an
	/// input of its <c>format</c>'s type, an <c>enum</c> a select, a boolean a check box, an object a fieldset, an array
	/// one item with a button that adds another, and a <c>oneOf</c> a select of its schemas with the fields of one. A
	/// required field has a mark. A control shows the <c>default</c>, or the first of <c>examples</c>, or nothing. A
	/// schema that contains itself, and one inside three others, is a button that names it.
	/// </summary>
	/// <param name="schema">
	/// The schema, in JSON or YAML, as the diagram type <c>jsonschema</c> reads it, which needs neither a <c>$schema</c>
	/// nor the keyword line. Or an OpenAPI 3.0 or 3.1 spec, which its key <c>openapi</c> tells apart.
	/// </param>
	/// <param name="diagnostics">
	/// Gets each problem of the schema at its line and column, and an error when it describes no value, when
	/// <paramref name="focus"/> names no schema, and when a spec has no focus. The last one lists the bodies.
	/// </param>
	/// <param name="canvasWidth">The canvas's width in pixels, above 0 and at most 100,000.</param>
	/// <param name="focus">
	/// The body or the schema to convert, as the trail <see cref="RenderOptions.Focus"/> takes, such as
	/// <c>/orders &gt; POST &gt; body</c> of a spec or <c>$defs &gt; Address</c> of a JSON Schema. A body is its first media
	/// type that has a schema. Default: the root of a JSON Schema.
	/// </param>
	/// <returns>The source, or <c>null</c> when <paramref name="schema"/> has an error.</returns>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="canvasWidth"/> is not above 0 and at most 100,000.</exception>
	/// <exception cref="MermaidResourceLimitException">The schema is past a limit of <see cref="ResourceLimits.Default"/>, or its form has more elements than <see cref="ResourceLimits.MaxElements"/>.</exception>
	public static string? FromSchema(string schema, ICollection<MermaidDiagnostic> diagnostics, double canvasWidth = MockupFromSchema.DefaultCanvasWidth, string? focus = null)
	{
		ArgumentNullException.ThrowIfNull(schema);
		ArgumentNullException.ThrowIfNull(diagnostics);
		CheckWidth(canvasWidth);
		return MockupFromSchema.Convert(schema, focus, canvasWidth, diagnostics, ResourceLimits.Default);
	}

	private static void CheckWidth(double canvasWidth)
	{
		if (!(canvasWidth > 0 && canvasWidth <= 100_000))
		{
			throw new ArgumentOutOfRangeException(nameof(canvasWidth), canvasWidth, "The canvas's width is a number of pixels above 0 and at most 100,000.");
		}
	}
}
