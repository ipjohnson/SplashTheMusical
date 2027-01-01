using SplashTheMusical.Parsing;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.AsyncApi;

/// <summary>
/// Maps a document of one major version of AsyncAPI onto the channels of an <see cref="AsyncApiModel"/>, and adds an
/// error at the place of each value of the wrong shape.
/// </summary>
/// <param name="references">
/// The document's <c>$ref</c>s, which <see cref="SchemaSource.CheckReferences"/> has checked, so one that resolves to
/// nothing has its error already.
/// </param>
internal abstract class AsyncApiMapper(DiagramParseContext context, SchemaSource text, SchemaReferences references)
{
	protected DiagramParseContext Context { get; } = context;

	protected SchemaSource Text { get; } = text;

	protected SchemaReferences References { get; } = references;

	public abstract List<AsyncApiChannel> Channels();

	protected List<(string Name, MermaidValue Value, YamlSpan Place)> ChannelObjects() =>
		Objects(Text.Root, "channels", "The channels of an AsyncAPI document are", name => $"The channel '{name}' is a mapping, such as of its address and messages.");

	protected List<(string Name, MermaidValue Value, YamlSpan Place)> ParameterObjects(string channel, MermaidValue value) =>
		Objects(value, "parameters", $"The parameters of the channel '{channel}' are", key => $"The parameter '{key}' of the channel '{channel}' is a mapping, such as of its description.");

	/// <summary>
	/// The entries of the mapping <paramref name="key"/> of <paramref name="parent"/>, each through its <c>$ref</c> and
	/// with the place of its value. A value that is no mapping is an error, and is left out.
	/// </summary>
	/// <param name="what">The start of the error of a value that is no mapping of names.</param>
	protected List<(string Name, MermaidValue Value, YamlSpan Place)> Objects(MermaidValue parent, string key, string what, Func<string, string> problem)
	{
		var objects = new List<(string Name, MermaidValue Value, YamlSpan Place)>();
		var map = References.Deref(parent[key]);
		if (map is null || map.Kind == MermaidValueKind.Null)
		{
			return objects;
		}

		if (map.Kind != MermaidValueKind.Mapping)
		{
			Text.Error($"{what} a mapping of each name to its object.", Text.ValuePlace(parent, key));
			return objects;
		}

		var index = 0;
		foreach (var (name, entry) in map.Entries)
		{
			var place = Text.Spans.Value(map, index++);
			if (References.Deref(entry) is not { } value)
			{
				continue;
			}

			if (value.Kind == MermaidValueKind.Mapping)
			{
				objects.Add((name, value, place));
			}
			else
			{
				Text.Error(problem(name), place);
			}
		}

		return objects;
	}
}
