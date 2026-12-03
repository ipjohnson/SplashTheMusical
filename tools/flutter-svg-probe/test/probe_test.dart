import 'dart:async';
import 'dart:io';
import 'dart:isolate';
import 'dart:ui' as ui;

import 'package:flutter/foundation.dart';
import 'package:flutter/services.dart';
import 'package:flutter/widgets.dart';
import 'package:flutter_svg/flutter_svg.dart';
import 'package:flutter_test/flutter_test.dart';

// Draws every .svg file of the folder SVG_PROBE_IN names, svg/ by default, through flutter_svg and writes it as a PNG
// of the same name to the folder SVG_PROBE_OUT names, png/ by default, on the colour SVG_PROBE_BACKGROUND names as
// #rrggbb, white by default. Before each file it prints "== <name>", and flutter_svg prints "unhandled element <name/>"
// for each element it discards. check.sh reads those lines. README.md describes the probe.
void main() {
  testWidgets('draws each svg with flutter_svg', (tester) async {
    final input = Platform.environment['SVG_PROBE_IN'] ?? 'svg';
    final output = Platform.environment['SVG_PROBE_OUT'] ?? 'png';
    final background = ui.Color(0xFF000000 | int.parse((Platform.environment['SVG_PROBE_BACKGROUND'] ?? '#ffffff').substring(1), radix: 16));
    final failed = <String>[];
    await tester.runAsync(() async {
      // The font STM measures with, in its four faces. Without it flutter_test draws every glyph as a box.
      final loader = FontLoader('Liberation Sans');
      for (final face in ['Regular', 'Bold', 'Italic', 'BoldItalic']) {
        final font = File('../oracle/fonts/LiberationSans-$face.ttf').readAsBytesSync();
        loader.addFont(Future.value(ByteData.view(font.buffer)));
      }
      await loader.load();
      Directory(output).createSync(recursive: true);
      final files = Directory(input).listSync().whereType<File>().where((f) => f.path.endsWith('.svg')).toList()
        ..sort((a, b) => a.path.compareTo(b.path));
      for (final file in files) {
        final name = file.uri.pathSegments.last.replaceAll('.svg', '');
        print('== $name');
        try {
          // vector_graphics_compiler prints each unhandled element once per isolate, and flutter_svg parses in the
          // calling isolate in debug mode. A new isolate per file makes it print every file's. The isolate returns
          // what it printed, because its own output reaches stdout after the main isolate's.
          final text = file.readAsStringSync();
          final (encoded, printed) = await Isolate.run(() async {
            final lines = <String>[];
            try {
              final bytes = await runZoned(
                () => SvgStringLoader(text).loadBytes(null),
                zoneSpecification: ZoneSpecification(print: (self, parent, zone, line) => lines.add(line)),
              );
              return (bytes, lines);
            } catch (error) {
              lines.add('!! $name: $error'.replaceAll('\n', ' '));
              return (null, lines);
            }
          });
          printed.forEach(print);
          if (encoded == null) {
            failed.add(name);
            continue;
          }
          final info = await vg.loadPicture(_Encoded(encoded), null);
          const scale = 2.0;
          final recorder = ui.PictureRecorder();
          final canvas = ui.Canvas(recorder);
          canvas.drawColor(background, ui.BlendMode.src);
          canvas.scale(scale);
          canvas.drawPicture(info.picture);
          final image = await recorder.endRecording().toImage((info.size.width * scale).ceil(), (info.size.height * scale).ceil());
          final bytes = await image.toByteData(format: ui.ImageByteFormat.png);
          File('$output/$name.png').writeAsBytesSync(bytes!.buffer.asUint8List());
          print('   ${info.size.width} x ${info.size.height}');
        } catch (error) {
          print('!! $name: $error'.replaceAll('\n', ' '));
          failed.add(name);
        }
      }
    });
    expect(failed, isEmpty, reason: 'flutter_svg could not draw these files');
  });
}

class _Encoded extends BytesLoader {
  const _Encoded(this._bytes);

  final ByteData _bytes;

  @override
  Future<ByteData> loadBytes(BuildContext? context) => SynchronousFuture(_bytes);
}
