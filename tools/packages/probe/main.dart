// Renders each source of the file the first argument names through the package's renderSvg, and prints each SVG as a
// line, with each line feed written as \n, as AppProbe.Lines does in .NET. With the second argument attributes, it
// renders the attribute output. A line of the file is a source with each
// backslash written as \\ and each line feed as \n, as AppProbeTests.WritesTheFilesWhenAsked writes it.
import 'dart:io';

import 'package:splash_the_musical/splash_the_musical.dart';

void main(List<String> arguments) {
  final options = RenderOptions();
  if (arguments.length > 1 && arguments[1] == 'attributes') {
    options.output = SvgOutput.attributes;
  }
  final output = StringBuffer();
  for (final line in File(arguments[0]).readAsLinesSync()) {
    if (line.isEmpty) {
      continue;
    }
    final source = line.replaceAllMapped(RegExp(r'\\(.)'), (m) => m[1] == 'n' ? '\n' : m[1]!);
    output.writeln(renderSvg(source, options: options).replaceAll('\n', r'\n'));
  }
  stdout.write(output);
}
