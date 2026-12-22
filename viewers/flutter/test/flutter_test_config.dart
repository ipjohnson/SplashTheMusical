import 'dart:async';
import 'dart:io';

import 'package:flutter/foundation.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';

/// The share of a golden's pixels that may differ between two Linux x64 hosts. A golden is drawn on Linux only, as
/// test/golden_test.dart says.
const goldenTolerance = 0.002;

Future<void> testExecutable(FutureOr<void> Function() testMain) async {
  TestWidgetsFlutterBinding.ensureInitialized();
  await loadLiberationSans();
  await loadLiberationMono();
  final comparator = goldenFileComparator;
  if (comparator is LocalFileComparator) {
    goldenFileComparator = _TolerantComparator(comparator.basedir.resolve('golden_test.dart'), goldenTolerance);
  }
  await testMain();
}

/// Registers the four Liberation Sans faces of tools/oracle/fonts as the family the attribute output names. A test
/// runs in viewers/flutter.
Future<void> loadLiberationSans() async {
  final loader = FontLoader('Liberation Sans');
  for (final face in ['Regular', 'Bold', 'Italic', 'BoldItalic']) {
    final bytes = File('../../tools/oracle/fonts/LiberationSans-$face.ttf').readAsBytesSync();
    loader.addFont(Future.value(ByteData.sublistView(bytes)));
  }
  await loader.load();
}

/// Registers the four Liberation Mono faces of tools/oracle/fonts, the family of StmSourceTheme's style.
Future<void> loadLiberationMono() async {
  final loader = FontLoader('Liberation Mono');
  for (final face in ['Regular', 'Bold', 'Italic', 'BoldItalic']) {
    final bytes = File('../../tools/oracle/fonts/LiberationMono-$face.ttf').readAsBytesSync();
    loader.addFont(Future.value(ByteData.sublistView(bytes)));
  }
  await loader.load();
}

final class _TolerantComparator extends LocalFileComparator {
  _TolerantComparator(super.testFile, this.tolerance);

  final double tolerance;

  @override
  Future<bool> compare(Uint8List imageBytes, Uri golden) async {
    final result = await GoldenFileComparator.compareLists(imageBytes, await getGoldenBytes(golden));
    if (result.passed || result.diffPercent <= tolerance) {
      result.dispose();
      return true;
    }
    final error = await generateFailureOutput(result, golden, basedir);
    result.dispose();
    throw FlutterError(error);
  }
}
