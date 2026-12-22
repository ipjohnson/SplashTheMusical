// The library package:splash_the_musical_icons/splash_the_musical_icons.dart, written by hand. tools/packages/transpiled.sh
// copies it beside lib/src/packs.dart, which tools/packages/dart-icons/write-packs.mjs writes from the Iconify JSON that
// .NET inflates from IconBundle.g.cs, so it holds the icons SplashTheMusical.IconPacks does.
library;

import 'package:splash_the_musical/splash_the_musical.dart';

import 'src/packs.dart';

/// The icons of the bundle, under the prefixes [BundledIcons.prefixes] names: Material Symbols' 600 most popular icons,
/// filled and outline, under `material-symbols`; the cloud logos of SVG Logos under `logos`; common Font Awesome solid
/// icons under `fa` and `fas`; and common Font Awesome brands under `fab`. A name is looked up in the provider this one
/// wraps first, so a host's pack of the same prefix wins. Each pack is parsed on the first lookup of one of its
/// prefixes, once per isolate.
final class BundledIcons implements IIconProvider {
  /// The bundle over the fallback, IconRegistry.default_ when it is left out.
  BundledIcons([IIconProvider? fallback]) : fallback = fallback ?? IconRegistry.default_;

  /// The bundle over IconRegistry.default_, which holds mermaid's architecture icons.
  static final BundledIcons default_ = BundledIcons();

  /// The prefixes of the bundle's packs.
  static final List<String> prefixes = List.unmodifiable(packOfPrefix.keys);

  static final _parsed = <String, IconPack>{};

  /// The provider a name is looked up in before the bundle.
  final IIconProvider fallback;

  @override
  MermaidIcon? getIcon(String name) => fallback.getIcon(name) ?? _bundled(name);

  /// The files of the packs parsed so far in this isolate, for a test.
  static List<String> get parsed => List.unmodifiable(_parsed.keys);

  static MermaidIcon? _bundled(String name) {
    final parts = _split(name);
    if (parts == null) {
      return null;
    }
    final file = packOfPrefix[parts.$1];
    if (file == null) {
      return null;
    }
    final pack = _parsed[file] ??= IconPack.fromIconifyJsonStringString(packJson[file]!, null);
    return pack.getIcon(parts.$2);
  }

  /// The prefix and the name, as IconRegistry splits them: `prefix:name`, `@provider:prefix:name` or `prefix-name`.
  static (String, String)? _split(String value) {
    final provider = value.startsWith('@');
    final parts = value.split(':');
    if (parts.length > 3 || (provider && parts.length < 3)) {
      return null;
    }
    if (parts.length > 1) {
      final prefix = parts[parts.length - 2];
      final name = parts[parts.length - 1];
      return prefix.isNotEmpty && name.isNotEmpty ? (prefix, name) : null;
    }
    final dash = value.indexOf('-');
    return dash > 0 && dash < value.length - 1 ? (value.substring(0, dash), value.substring(dash + 1)) : null;
  }
}
