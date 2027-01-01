using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.AsyncApi;

/// <summary>
/// An operation or a message with its <c>traits</c> merged in, key by key as a level asks for them. The traits merge in
/// their order with the algorithm of JSON Merge Patch, RFC 7386.
/// </summary>
/// <param name="traitsReplace">
/// Whether the traits merge into the object and replace what it says, as in AsyncAPI 2.x. In 3.x the object merges last,
/// so a trait never replaces what it says, as section "Traits Merge Mechanism" of AsyncAPI 3.0 defines.
/// </param>
internal sealed class AsyncApiObject(SchemaReferences references, MermaidValue value, bool traitsReplace)
{
	/// <summary>The object without its traits.</summary>
	public MermaidValue Own { get; } = value;

	/// <summary>The value of <paramref name="key"/> after the merge, or <c>null</c>.</summary>
	public MermaidValue? Get(string key)
	{
		var merged = traitsReplace ? Apply(null, Own[key]) : null;
		if (Own["traits"] is { Kind: MermaidValueKind.Sequence } traits)
		{
			foreach (var trait in traits.Items)
			{
				merged = Apply(merged, SchemaValues.Get(references.Deref(trait), key));
			}
		}

		return traitsReplace ? merged : Apply(merged, Own[key]);
	}

	/// <summary>The first line of the first of the summary, title and description the object has.</summary>
	public string? Summary() =>
		SchemaValues.FirstLine(Get("summary")) ?? SchemaValues.FirstLine(Get("title")) ?? SchemaValues.FirstLine(Get("description"));

	// A $ref stands for the object it names, so an object with one merges as the object named. Below that, a $ref
	// replaces what the traits gave, which keeps the merge within what the document holds.
	private MermaidValue? Apply(MermaidValue? target, MermaidValue? patch)
	{
		if (patch is null)
		{
			return target;
		}

		if (patch.Kind == MermaidValueKind.Null)
		{
			return null;
		}

		if (target is null || (SchemaReferences.RefOf(target) is { } reference && reference == SchemaReferences.RefOf(patch)))
		{
			return patch;
		}

		return references.Deref(target) is { Kind: MermaidValueKind.Mapping } under && references.Deref(patch) is { Kind: MermaidValueKind.Mapping } over
			? Merge(under, over)
			: patch;
	}

	private static MermaidValue Merge(MermaidValue target, MermaidValue patch)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(target.Entries.Count + patch.Entries.Count, StringComparer.Ordinal);
		foreach (var (key, value) in target.Entries)
		{
			entries.Add(key, value);
		}

		foreach (var (key, value) in patch.Entries)
		{
			if (value.Kind == MermaidValueKind.Null)
			{
				entries.Remove(key);
			}
			else if (value.Kind == MermaidValueKind.Mapping && SchemaReferences.RefOf(value) is null
				&& entries.TryGetValue(key, out var under) && under.Kind == MermaidValueKind.Mapping && SchemaReferences.RefOf(under) is null)
			{
				entries[key] = Merge(under, value);
			}
			else
			{
				entries[key] = value;
			}
		}

		return MermaidValue.FromEntries(entries);
	}
}
