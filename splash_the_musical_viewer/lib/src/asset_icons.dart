import 'package:flutter/services.dart';
import 'package:splash_the_musical/splash_the_musical.dart';

/// Icons from Iconify JSON icon sets among a Flutter app's assets, such as a copy of `@iconify-json/logos`'
/// `icons.json`. STM fetches nothing, so a diagram that names an icon, such as `logos:aws`, gets it from the provider
/// the app gives StmDiagram or its StmRenderer.
abstract final class StmAssetIcons {
  /// Reads each asset as an Iconify JSON set under its own prefix, or under the one [prefixes] gives the asset. The
  /// provider is complete when the future completes, so the render isolate reads no asset. With [withDefault] it also
  /// has IconRegistry.default_'s icons, mermaid's architecture icons such as `database`.
  static Future<IconRegistry> load(
    List<String> assets, {
    AssetBundle? bundle,
    Map<String, String> prefixes = const {},
    bool withDefault = true,
  }) async {
    final from = bundle ?? rootBundle;
    final packs = <IconPack>[];
    for (final asset in assets) {
      final json = await from.loadString(asset, cache: false);
      packs.add(IconPack.fromIconifyJsonStringString(json, prefixes[asset]));
    }
    return withDefault ? IconRegistry.default_.with_(packs) : IconRegistry(packs);
  }
}
