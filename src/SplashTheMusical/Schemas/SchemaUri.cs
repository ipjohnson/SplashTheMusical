namespace SplashTheMusical.Schemas;

/// <summary>
/// Resolves the URI references of <c>$id</c> and <c>$ref</c> against a base, as RFC 3986 section 5.2 gives it. Each is
/// the name of a schema and is compared as text, and STM fetches none. A base may be empty or relative, as in a schema
/// whose root has no <c>$id</c>.
/// </summary>
internal static class SchemaUri
{
	/// <summary>The URI of <paramref name="reference"/>, which is not empty and has no fragment, against <paramref name="from"/>.</summary>
	public static string Resolve(string from, string reference)
	{
		if (SchemeLength(reference) > 0)
		{
			return reference;
		}

		var scheme = SchemeLength(from);
		if (reference.StartsWith("//", StringComparison.Ordinal))
		{
			return from.Substring(0, scheme) + reference;
		}

		var hasAuthority = from.AsSpan(scheme).StartsWith("//", StringComparison.Ordinal);
		var path = scheme;
		if (hasAuthority)
		{
			path += 2;
			while (path < from.Length && from[path] is not ('/' or '?'))
			{
				path++;
			}
		}

		var head = from.Substring(0, path);
		if (reference[0] == '/')
		{
			return head + WithoutDots(reference);
		}

		var query = from.IndexOf('?', path);
		var pathEnd = query < 0 ? from.Length : query;
		if (reference[0] == '?')
		{
			return from.Substring(0, pathEnd) + reference;
		}

		var slash = from.AsSpan(path, pathEnd - path).LastIndexOf('/');
		var folder = slash >= 0 ? from.Substring(path, slash + 1) : hasAuthority ? "/" : "";
		return head + WithoutDots(folder + reference);
	}

	/// <summary>The length of a URI's scheme with its colon, or 0 for a relative reference.</summary>
	private static int SchemeLength(string uri)
	{
		for (var i = 0; i < uri.Length; i++)
		{
			var c = uri[i];
			if (c == ':')
			{
				return i == 0 ? 0 : i + 1;
			}

			if (!char.IsAsciiLetter(c) && (i == 0 || !(char.IsAsciiDigit(c) || c is '+' or '-' or '.')))
			{
				return 0;
			}
		}

		return 0;
	}

	private static string WithoutDots(string path)
	{
		if (!path.Contains('.', StringComparison.Ordinal))
		{
			return path;
		}

		var kept = new List<string>();
		var parts = path.Split('/');
		for (var i = 0; i < parts.Length; i++)
		{
			var part = parts[i];
			if (part is not ("." or ".."))
			{
				kept.Add(part);
				continue;
			}

			// The first part of a path that starts with a slash is the empty text before it, which stays.
			if (part == ".." && kept.Count > (path[0] == '/' ? 1 : 0))
			{
				kept.RemoveAt(kept.Count - 1);
			}

			if (i == parts.Length - 1)
			{
				kept.Add("");
			}
		}

		return string.Join('/', kept);
	}
}
