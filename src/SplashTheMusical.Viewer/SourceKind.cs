namespace SplashTheMusical.Viewer;

/// <summary>
/// What a part of an STM source is, which an editor colours it by. <see cref="SourceClassifier.KindName"/> gives each
/// a stable name, and docs/viewers.md's "The source classifier" says which parts of each diagram type get which kind.
/// </summary>
public enum SourceKind
{
	/// <summary>A key of the YAML front matter at any depth, and a key of the <c>animation:</c> block that its reader does not know.</summary>
	FrontMatterKey,

	/// <summary>A scalar of the YAML front matter: a plain, a quoted or a block value.</summary>
	FrontMatterValue,

	/// <summary>A <c>%%{ }%%</c> directive, whole.</summary>
	Directive,

	/// <summary>A <c>%%</c> comment, a YAML <c>#</c> comment, a CSS <c>/* */</c> comment, or a comment of a type's own, such as ZenUML's <c>//</c>.</summary>
	Comment,

	/// <summary>The keyword of the diagram type line, such as <c>flowchart</c> or <c>mockup</c>.</summary>
	DiagramType,

	/// <summary>A word the diagram type gives a meaning, such as <c>subgraph</c>, <c>LR</c> or a mockup's tag, and a key or a value the <c>animation:</c> block gives a meaning.</summary>
	Keyword,

	/// <summary>The id of a node, an edge or an element.</summary>
	Id,

	/// <summary>The name of a class, such as the name after <c>:::</c> or a mockup's <c>.card</c>.</summary>
	ClassName,

	/// <summary>The name of a setting, an attribute or a style declaration, such as <c>fill</c> or <c>shape</c>, and a key of a JSON or YAML document.</summary>
	Property,

	/// <summary>Text that is not quoted, such as a node's label or a style's value.</summary>
	Text,

	/// <summary>A quoted string, its quotes included.</summary>
	String,

	/// <summary>A number, with its unit when one follows it, such as <c>4px</c>.</summary>
	Number,

	/// <summary>An edge arrow of any length and form, <c>:::</c>, <c>@{</c>, <c>&amp;</c>, and a CSS combinator.</summary>
	Operator,

	/// <summary>A bracket of a shape, a pipe around an edge label, and the separators <c>:</c>, <c>;</c>, <c>,</c>, <c>-</c> and <c>---</c>.</summary>
	Punctuation,
}

/// <summary>A span of an STM source: what it is, and where it starts and how long it is in UTF-16 code units.</summary>
public sealed record SourceSpan(SourceKind Kind, int Start, int Length);
