using SplashTheMusical.Levels;

namespace SplashTheMusical.Schemas;

/// <summary>
/// One filter of the switch of a schema's level: the fields it keeps by their <see cref="LevelRow.Flags"/>. The caller
/// of <see cref="SchemaLevels"/> gives the filters in the order of the switch.
/// </summary>
/// <param name="name">The filter's name on the switch.</param>
/// <param name="with">The flags a field needs, or none to keep any.</param>
/// <param name="without">The flags that leave a field out.</param>
internal sealed class SchemaFilter(string name, LevelRowFlags with = LevelRowFlags.None, LevelRowFlags without = LevelRowFlags.None)
{
	/// <summary>The name of the filter a level shows first when the caller gives it.</summary>
	public const string AllName = "all";

	public string Name { get; } = name;

	/// <summary>The filter <c>required</c>, which keeps the fields the schema requires.</summary>
	public static SchemaFilter Required() => new("required", with: LevelRowFlags.Required);

	/// <summary>The filter <c>all</c>, which keeps every field.</summary>
	public static SchemaFilter All() => new(AllName);

	public bool Keeps(LevelRowFlags flags) => (flags & with) == with && (flags & without) == 0;
}
