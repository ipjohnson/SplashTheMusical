namespace SplashTheMusical.Diagrams.Protobuf;

/// <summary>
/// The names a file declares, and the message or enum each use of a name refers to, by the
/// <see href="https://protobuf.dev/programming-guides/proto3/#name-resolution">name resolution</see> of the language
/// guide. A declaration goes by its path within the package, such as <c>Order.State</c>.
/// </summary>
internal sealed class ProtobufNames
{
	private readonly string _package;

	/// <summary>The full name of each message, enum and service, and whether it is a type.</summary>
	private readonly Dictionary<string, bool> _names = new(StringComparer.Ordinal);

	public ProtobufNames(ProtobufFile file)
	{
		_package = file.Package?.Name ?? "";
		foreach (var service in file.Services)
		{
			_names.Add(Within(_package, service.Name), false);
		}

		Add(file, _package);
	}

	private void Add(ProtobufScope scope, string path)
	{
		foreach (var type in scope.Enums)
		{
			_names.Add(Within(path, type.Name), true);
		}

		foreach (var message in scope.Messages)
		{
			var name = Within(path, message.Name);
			_names.Add(name, true);
			Add(message, name);
		}
	}

	/// <summary><paramref name="name"/> in the scope <paramref name="scope"/>, which is empty for the root.</summary>
	public static string Within(string scope, string name) => scope.Length == 0 ? name : $"{scope}.{name}";

	/// <summary>
	/// The path of the message or enum that <paramref name="name"/> refers to inside the message at <paramref name="path"/>,
	/// which is empty for the file, or <c>null</c> when the file declares none.
	/// </summary>
	/// <remarks>
	/// The first part of a name with dots is looked up alone, from the innermost scope outwards. The scope that has it is
	/// the only one the rest is looked up in, as <c>protoc</c> does.
	/// </remarks>
	public string? Find(string name, string path)
	{
		if (name[0] == '.')
		{
			return PathOf(name[1..]);
		}

		var dot = name.IndexOf('.', StringComparison.Ordinal);
		var first = dot < 0 ? name : name[..dot];
		var scope = path.Length == 0 ? _package : Within(_package, path);
		while (true)
		{
			var found = Within(scope, first);
			if (dot < 0 ? IsType(found) : _names.ContainsKey(found) || IsPackage(found))
			{
				return PathOf(Within(scope, name));
			}

			if (scope.Length == 0)
			{
				return null;
			}

			scope = scope[..Math.Max(scope.LastIndexOf('.'), 0)];
		}
	}

	/// <summary>
	/// <paramref name="name"/>, which refers to the declaration at <paramref name="path"/>, as the file writes it. The whole
	/// package before it is left out.
	/// </summary>
	public string Shown(string name, string? path) => path is not null && name.TrimStart('.') == Within(_package, path) ? path : name;

	private bool IsType(string name) => _names.TryGetValue(name, out var isType) && isType;

	private bool IsPackage(string name) =>
		_package.StartsWith(name, StringComparison.Ordinal) && (_package.Length == name.Length || _package[name.Length] == '.');

	private string? PathOf(string name) => !IsType(name) ? null : _package.Length == 0 ? name : name[(_package.Length + 1)..];
}
