// Checks the pub package splash_the_musical_icons that tools/packages/transpiled.sh builds, as BundledIconsTests
// checks .NET's BundledIcons and tools/packages/icons/check.mjs the npm package: each pack parsed on the first lookup
// of one of its prefixes, every name of src/SplashTheMusical.IconPacks/Generated/icons.txt, the names outside the
// bundle and the wrapped provider answering first. It prints each problem and exits with 1 on any.
//
//   dart run tool/check.dart <icons.txt>
import 'dart:io';

import 'package:splash_the_musical/splash_the_musical.dart';
import 'package:splash_the_musical_icons/splash_the_musical_icons.dart';

final class _Marked implements IIconProvider {
  @override
  MermaidIcon? getIcon(String name) => name == 'logos:aws'
      ? MermaidIcon.ofStringDoubleDoubleDoubleDoubleIntBoolBool('<rect width="1" height="1"/>', 1, 1, 0, 0, 0, false, false)
      : null;
}

void main(List<String> args) {
  if (args.length != 1) {
    stderr.writeln('usage: dart run tool/check.dart <icons.txt>');
    exit(2);
  }
  final problems = <String>[];
  void check(bool condition, String problem) {
    if (!condition) {
      problems.add(problem);
    }
  }

  check(BundledIcons.parsed.isEmpty, 'A pack was parsed before any lookup: ${BundledIcons.parsed}.');
  check(BundledIcons.default_.getIcon('material-symbols:inbox') != null, 'material-symbols:inbox is not an icon.');
  check(
    BundledIcons.parsed.join(' ') == 'material-symbols.json',
    'One lookup parsed ${BundledIcons.parsed}, not material-symbols.json alone.',
  );
  check(
    BundledIcons.prefixes.toSet().containsAll(['material-symbols', 'logos', 'fa', 'fas', 'fab']),
    'The prefixes are ${BundledIcons.prefixes}.',
  );

  final names = File(args[0]).readAsLinesSync().where((line) => line.isNotEmpty).toList();
  final missing = names.where((name) => BundledIcons.default_.getIcon(name) == null).toList();
  check(missing.isEmpty, '${missing.length} names of icons.txt are not icons, such as ${missing.take(5).join(', ')}.');
  check(names.length > 100, 'icons.txt lists ${names.length} names.');

  check(BundledIcons.default_.getIcon('nope:inbox') == null, 'A prefix outside the bundle gave an icon.');
  check(BundledIcons.default_.getIcon('material-symbols:no-such-icon') == null, 'A name outside the pack gave an icon.');
  check(BundledIcons.default_.getIcon('fas:user') != null, 'fas, the second prefix of fa.json, gave no icon.');
  check(BundledIcons(_Marked()).getIcon('logos:aws')?.body.contains('<rect') ?? false, 'The wrapped provider did not answer first.');

  for (final problem in problems) {
    stderr.writeln(problem);
  }
  if (problems.isNotEmpty) {
    exit(1);
  }
  print('splash_the_musical_icons: ${BundledIcons.prefixes.length} prefixes, every name of icons.txt an icon');
}
