using System.Collections.ObjectModel;
using System.IO.Compression;
using SplashTheMusical.Icons;

namespace SplashTheMusical.IconPacks;

/// <summary>
/// The icons of the bundle, under the prefixes <see cref="Prefixes"/> names: Material Symbols' 600 most popular icons,
/// filled and outline, under <c>material-symbols</c>; the cloud logos of SVG Logos under <c>logos</c>; common Font
/// Awesome solid icons under <c>fa</c> and <c>fas</c>; and common Font Awesome brands under <c>fab</c>. A name is looked
/// up in the provider this one wraps first, so a host's pack of the same prefix wins.
/// </summary>
/// <remarks>
/// Each pack is decoded and sanitized on the first lookup of one of its prefixes, once per process. An instance is
/// stateless and thread safe.
/// </remarks>
public sealed class BundledIcons : IIconProvider
{
	private readonly IIconProvider _fallback;
	private readonly BundlePacks _packs;

	/// <summary>The bundle over <paramref name="fallback"/>.</summary>
	/// <param name="fallback">The provider a name is looked up in first. Default: <see cref="IconRegistry.Default"/>.</param>
	public BundledIcons(IIconProvider? fallback = null)
		: this(fallback, BundlePacks.Shared)
	{
	}

	internal BundledIcons(IIconProvider? fallback, BundlePacks packs)
	{
		_fallback = fallback ?? IconRegistry.Default;
		_packs = packs;
	}

	/// <summary>The bundle over <see cref="IconRegistry.Default"/>, which holds mermaid's architecture icons.</summary>
	public static BundledIcons Default { get; } = new();

	/// <summary>The prefixes of the bundle's packs.</summary>
	public static ReadOnlyCollection<string> Prefixes { get; } = new(IconBundleData.Prefixes);

	/// <summary>The provider a name is looked up in before the bundle.</summary>
	public IIconProvider Fallback => _fallback;

	public MermaidIcon? GetIcon(string name)
	{
		ArgumentNullException.ThrowIfNull(name);
		return _fallback.GetIcon(name) ?? _packs.GetIcon(name);
	}
}

/// <summary>The bundle's packs, each decoded on its first lookup.</summary>
internal sealed class BundlePacks
{
	private readonly Lazy<IconPack>[] _packs;

	public BundlePacks()
	{
		_packs = new Lazy<IconPack>[IconBundleData.PackCount];
		for (var i = 0; i < _packs.Length; i++)
		{
			var pack = i;
			_packs[i] = new Lazy<IconPack>(() => Decode(pack), LazyThreadSafetyMode.ExecutionAndPublication);
		}
	}

	/// <summary>The packs every <see cref="BundledIcons"/> of the public constructor shares.</summary>
	public static BundlePacks Shared { get; } = new();

	/// <summary>Whether the pack of <paramref name="prefix"/> is decoded.</summary>
	public bool IsDecoded(string prefix) => IconBundleData.PackOf(prefix) is var pack and >= 0 && _packs[pack].IsValueCreated;

	public MermaidIcon? GetIcon(string name) =>
		Split(name) is var (prefix, icon) && IconBundleData.PackOf(prefix) is var pack and >= 0 ? _packs[pack].Value.GetIcon(icon) : null;

	/// <summary>The pack's icons: its Iconify JSON icon set read.</summary>
	internal static IconPack Decode(int pack) => IconPack.FromIconifyJson(Json(pack));

	/// <summary>
	/// The pack's Iconify JSON as UTF-8, its deflate stream inflated. The npm package <c>splash-the-musical-icons</c>
	/// holds these bytes.
	/// </summary>
	internal static byte[] Json(int pack)
	{
		using var deflate = new DeflateStream(new MemoryStream(IconBundleData.Data(pack).ToArray(), false), CompressionMode.Decompress);
		using var json = new MemoryStream();
		deflate.CopyTo(json);
		return json.ToArray();
	}

	/// <summary>
	/// The prefix and the name, as <see cref="IconRegistry.GetIcon"/> splits them: <c>prefix:name</c>,
	/// <c>@provider:prefix:name</c> or <c>prefix-name</c>.
	/// </summary>
	private static (string Prefix, string Name)? Split(string value)
	{
		var parts = value.Split(':');
		if (parts.Length > 3 || (value.StartsWith('@') && parts.Length < 3))
		{
			return null;
		}

		if (parts.Length > 1)
		{
			var (prefix, name) = (parts[^2], parts[^1]);
			return prefix.Length > 0 && name.Length > 0 ? (prefix, name) : null;
		}

		var text = value.StartsWith('@') ? value.AsSpan(1) : value.AsSpan();
		var dash = text.IndexOf('-');
		return dash > 0 && dash < text.Length - 1 ? (text[..dash].ToString(), text[(dash + 1)..].ToString()) : null;
	}
}
