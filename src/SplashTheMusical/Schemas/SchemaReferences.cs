using System.Text;

namespace SplashTheMusical.Schemas;

/// <summary>
/// Resolves the <c>$ref</c>s of a document that holds schemas. Each resolves within the document as a JSON pointer, such
/// as <c>#/$defs/Step</c>.
/// </summary>
internal sealed class SchemaReferences(MermaidValue root)
{
	/// <summary>The most <c>$ref</c>s followed in a row, past which a chain is taken for a cycle.</summary>
	public const int MaxHops = 32;

	public MermaidValue Root { get; } = root;

	/// <summary>The <c>$ref</c> of a reference object, or <c>null</c> for any other value.</summary>
	public static string? RefOf(MermaidValue? value) =>
		SchemaValues.Get(value, "$ref") is { Kind: MermaidValueKind.String } reference ? reference.String : null;

	/// <summary>
	/// <paramref name="value"/>, or the value its <c>$ref</c> resolves to, through a chain of them. A chain that does not
	/// end within <see cref="MaxHops"/> gives <c>null</c>.
	/// </summary>
	public MermaidValue? Deref(MermaidValue? value)
	{
		for (var hop = 0; hop < MaxHops; hop++)
		{
			if (RefOf(value) is not { } reference)
			{
				return value;
			}

			value = Resolve(reference);
		}

		return null;
	}

	/// <summary>The value a <c>$ref</c> within the document points to, or <c>null</c> when it points to nothing or to another file.</summary>
	public MermaidValue? Resolve(string reference)
	{
		if (reference.Length == 0 || reference[0] != '#')
		{
			return null;
		}

		var pointer = reference.AsSpan(1);
		if (pointer.IsEmpty)
		{
			return Root;
		}

		if (pointer[0] != '/')
		{
			return null;
		}

		var value = Root;
		var at = 1;
		while (true)
		{
			var end = pointer[at..].IndexOf('/');
			var token = Unescape(end < 0 ? pointer[at..] : pointer.Slice(at, end));
			value = Step(value, token);
			if (value is null || end < 0)
			{
				return value;
			}

			at += end + 1;
		}
	}

	private static MermaidValue? Step(MermaidValue value, string token)
	{
		if (value.Kind == MermaidValueKind.Mapping)
		{
			return value[token];
		}

		if (value.Kind == MermaidValueKind.Sequence && int.TryParse(token, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var index))
		{
			return index < value.Items.Count ? value.Items[index] : null;
		}

		return null;
	}

	/// <summary>A pointer's token with <c>%xx</c>, <c>~1</c> and <c>~0</c> read back.</summary>
	public static string Unescape(ReadOnlySpan<char> token)
	{
		if (token.IndexOfAny('~', '%') < 0)
		{
			return token.ToString();
		}

		var bytes = new List<byte>(token.Length);
		Span<byte> scratch = stackalloc byte[4];
		for (var i = 0; i < token.Length; i++)
		{
			var c = token[i];
			if (c == '%' && i + 2 < token.Length && IsHex(token[i + 1]) && IsHex(token[i + 2]))
			{
				bytes.Add((byte)((Hex(token[i + 1]) << 4) | Hex(token[i + 2])));
				i += 2;
				continue;
			}

			if (c == '~' && i + 1 < token.Length && token[i + 1] is '0' or '1')
			{
				bytes.Add(token[i + 1] == '0' ? (byte)'~' : (byte)'/');
				i++;
				continue;
			}

			var written = Encoding.UTF8.GetBytes(token.Slice(i, char.IsHighSurrogate(c) && i + 1 < token.Length ? 2 : 1), scratch);
			for (var b = 0; b < written; b++)
			{
				bytes.Add(scratch[b]);
			}

			if (written == 4)
			{
				i++;
			}
		}

		return Encoding.UTF8.GetString([.. bytes]);
	}

	/// <summary>A key as a pointer's token, which <see cref="Unescape"/> reads back.</summary>
	public static string Escape(string key) =>
		key.AsSpan().IndexOfAny('~', '/', '%') < 0
			? key
			: key.Replace("~", "~0", StringComparison.Ordinal).Replace("/", "~1", StringComparison.Ordinal).Replace("%", "%25", StringComparison.Ordinal);

	private static bool IsHex(char c) => char.IsAsciiHexDigit(c);

	private static int Hex(char c) => c <= '9' ? c - '0' : (c | 0x20) - 'a' + 10;
}
