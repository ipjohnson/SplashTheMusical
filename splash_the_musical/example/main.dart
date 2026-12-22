import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final svg = renderSvg('''
flowchart TD
  A[Start] --> B{Is it?}
  B -->|Yes| C[OK]
  B -->|No| D[End]
''');
  print(svg);
}
