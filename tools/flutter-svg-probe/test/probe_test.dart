import 'dart:io';
import 'dart:ui' as ui;

import 'package:flutter/services.dart';
import 'package:flutter_svg/flutter_svg.dart';
import 'package:flutter_test/flutter_test.dart';

// Draws every .svg file of svg/ through flutter_svg and writes it to png/ under the same name. flutter_svg prints
// "unhandled element <name/>" for each element it discards. README.md describes the probe.
void main() {
  testWidgets('draws each svg with flutter_svg', (tester) async {
    await tester.runAsync(() async {
      // The font STM measures with. Without it flutter_test draws every glyph as a box.
      final font = File('../oracle/fonts/LiberationSans-Regular.ttf').readAsBytesSync();
      final loader = FontLoader('Liberation Sans')..addFont(Future.value(ByteData.view(font.buffer)));
      await loader.load();
      final files = Directory('svg').listSync().whereType<File>().where((f) => f.path.endsWith('.svg')).toList()
        ..sort((a, b) => a.path.compareTo(b.path));
      for (final file in files) {
        final name = file.uri.pathSegments.last.replaceAll('.svg', '');
        print('== $name');
        final info = await vg.loadPicture(SvgStringLoader(file.readAsStringSync()), null);
        const scale = 2.0;
        final recorder = ui.PictureRecorder();
        final canvas = ui.Canvas(recorder);
        canvas.drawColor(const ui.Color(0xFFFFFFFF), ui.BlendMode.src);
        canvas.scale(scale);
        canvas.drawPicture(info.picture);
        final image = await recorder.endRecording().toImage((info.size.width * scale).ceil(), (info.size.height * scale).ceil());
        final bytes = await image.toByteData(format: ui.ImageByteFormat.png);
        File('png/$name.png').writeAsBytesSync(bytes!.buffer.asUint8List());
        print('   ${info.size.width} x ${info.size.height}');
      }
    });
  });
}
