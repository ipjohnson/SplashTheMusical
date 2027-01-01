import 'package:material_ui/material_ui.dart';
import 'package:flutter/services.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';

import 'editor_page.dart';

Future<void> main() async {
  WidgetsFlutterBinding.ensureInitialized();
  final icons = await StmAssetIcons.load(['assets/icons/demo.json']);
  final samples = await Sample.load(rootBundle);
  runApp(
    ExampleApp(
      renderer: StmRenderer(icons: icons),
      samples: samples,
    ),
  );
}

/// A source the example draws, with the name the list shows.
final class Sample {
  const Sample(this.name, this.group, this.source, {this.collapsible = false});

  final String name;
  final String group;
  final String source;

  /// Whether the diagram's groups open and close on a tap.
  final bool collapsible;

  /// The diagram with icons, the animated flowchart, the flowchart whose groups open and close, and the corpus cases
  /// that tool/prepare-example.sh copied. An OpenAPI spec or a data document keeps its extension in its name, so
  /// plans.yaml and plans.json are told apart.
  static Future<List<Sample>> load(AssetBundle bundle) async {
    final samples = [
      Sample('Icons from assets/icons/demo.json', 'Samples', await bundle.loadString('assets/samples/icons.mmd')),
      Sample('Animated flowchart', 'Samples', await bundle.loadString('assets/generated/animated.mmd')),
      Sample(
        'Groups that open and close on a tap',
        'Samples',
        await bundle.loadString('assets/samples/groups.mmd'),
        collapsible: true,
      ),
    ];
    final manifest = await AssetManifest.loadFromAssetBundle(bundle);
    final cases = manifest.listAssets().where((path) => path.startsWith('assets/generated/cases/')).toList()..sort();
    for (final path in cases) {
      final file = path.substring(path.lastIndexOf('/') + 1);
      final extension = file.substring(file.lastIndexOf('.') + 1);
      final sourceOnly = const {'mmd', 'mockup', 'figure'}.contains(extension);
      final named = sourceOnly ? file.substring(0, file.lastIndexOf('.')) : file;
      final parts = named.split('__');
      samples.add(Sample(parts.last, parts.first, await bundle.loadString(path)));
    }
    return samples;
  }
}

class ExampleApp extends StatelessWidget {
  const ExampleApp({super.key, required this.renderer, required this.samples});

  final StmRenderer renderer;
  final List<Sample> samples;

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'StmDiagram',
      theme: ThemeData(colorSchemeSeed: const Color(0xFF2563EB), useMaterial3: true),
      home: ExamplePage(renderer: renderer, samples: samples),
    );
  }
}

class ExamplePage extends StatefulWidget {
  const ExamplePage({super.key, required this.renderer, required this.samples});

  final StmRenderer renderer;
  final List<Sample> samples;

  @override
  State<ExamplePage> createState() => _ExamplePageState();
}

class _ExamplePageState extends State<ExamplePage> {
  final _controller = StmDiagramController();
  final _id = TextEditingController();
  var _selected = 0;
  String? _tapped;

  @override
  void dispose() {
    _controller.dispose();
    _id.dispose();
    super.dispose();
  }

  void _zoomTo() {
    final id = _id.text.trim();
    if (id.isNotEmpty && !_controller.zoomTo(id)) {
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('The drawing has no element $id.')));
    }
  }

  @override
  Widget build(BuildContext context) {
    final wide = MediaQuery.sizeOf(context).width >= 720;
    final list = _SampleList(
      samples: widget.samples,
      selected: _selected,
      onSelected: (index) {
        setState(() {
          _selected = index;
          _tapped = null;
        });
        if (!wide) {
          Navigator.of(context).maybePop();
        }
      },
    );
    final sample = widget.samples[_selected];
    final body = Column(
      children: [
        _Toolbar(controller: _controller, id: _id, onZoomTo: _zoomTo),
        const Divider(height: 1),
        _LevelBar(controller: _controller),
        Expanded(
          child: StmDiagram(
            source: sample.source,
            collapsible: sample.collapsible,
            controller: _controller,
            renderer: widget.renderer,
            background: Colors.white,
            autofocus: true,
            onTap: (id) => setState(() => _tapped = id),
          ),
        ),
        _PlayerBar(controller: _controller),
        const Divider(height: 1),
        _StatusLine(controller: _controller, tapped: _tapped),
      ],
    );
    final scaffold = Scaffold(
      appBar: AppBar(
        title: Text('${sample.group}: ${sample.name}'),
        actions: [
          IconButton(
            tooltip: 'Edit the source',
            icon: const Icon(Icons.edit),
            onPressed: () => Navigator.of(context).push(
              MaterialPageRoute<void>(
                builder: (context) => EditorPage(renderer: widget.renderer, title: sample.name, source: sample.source),
              ),
            ),
          ),
        ],
      ),
      drawer: wide ? null : Drawer(child: list),
      body: wide
          ? Row(
              children: [
                SizedBox(width: 300, child: list),
                const VerticalDivider(width: 1),
                Expanded(child: body),
              ],
            )
          : body,
    );
    // Back goes up a level before it leaves the page.
    return ValueListenableBuilder<String?>(
      valueListenable: _controller.trail,
      builder: (context, trail, child) => PopScope(
        canPop: trail == null || trail.isEmpty,
        onPopInvokedWithResult: (popped, _) {
          if (!popped) {
            _controller.goUp();
          }
        },
        child: child!,
      ),
      child: scaffold,
    );
  }
}

/// The host's bar of a diagram drawn one level at a time: Back, the trail, which a host may type, and the pager.
class _LevelBar extends StatefulWidget {
  const _LevelBar({required this.controller});

  final StmDiagramController controller;

  @override
  State<_LevelBar> createState() => _LevelBarState();
}

class _LevelBarState extends State<_LevelBar> {
  final _trail = TextEditingController();

  @override
  void initState() {
    super.initState();
    widget.controller.trail.addListener(_showTrail);
    _showTrail();
  }

  @override
  void dispose() {
    widget.controller.trail.removeListener(_showTrail);
    _trail.dispose();
    super.dispose();
  }

  void _showTrail() => _trail.text = widget.controller.trail.value ?? '';

  @override
  Widget build(BuildContext context) {
    final controller = widget.controller;
    // A page or a filter keeps the trail, so the bar also follows each new drawing.
    return ListenableBuilder(
      listenable: Listenable.merge([controller.trail, controller.status]),
      builder: (context, _) {
        final trail = controller.trail.value;
        final level = controller.level;
        if (trail == null || level == null) {
          return const SizedBox.shrink();
        }
        return Column(
          children: [
            Padding(
              padding: const EdgeInsets.symmetric(horizontal: 8),
              child: Row(
                children: [
                  IconButton(
                    tooltip: 'Up a level',
                    icon: const Icon(Icons.arrow_upward),
                    onPressed: controller.canGoUp ? controller.goUp : null,
                  ),
                  Expanded(
                    child: TextField(
                      controller: _trail,
                      decoration: const InputDecoration(isDense: true, hintText: 'Trail, such as /plans > GET'),
                      onSubmitted: (text) => controller.setTrail(text.trim()),
                    ),
                  ),
                  IconButton(
                    tooltip: 'Previous page',
                    icon: const Icon(Icons.chevron_left),
                    onPressed: controller.hasPreviousPage ? controller.previousPage : null,
                  ),
                  Text('${level.page + 1} of ${level.pages}'),
                  IconButton(
                    tooltip: 'Next page',
                    icon: const Icon(Icons.chevron_right),
                    onPressed: controller.hasNextPage ? controller.nextPage : null,
                  ),
                ],
              ),
            ),
            const Divider(height: 1),
          ],
        );
      },
    );
  }
}

class _SampleList extends StatelessWidget {
  const _SampleList({required this.samples, required this.selected, required this.onSelected});

  final List<Sample> samples;
  final int selected;
  final ValueChanged<int> onSelected;

  @override
  Widget build(BuildContext context) {
    return ListView.builder(
      itemCount: samples.length,
      itemBuilder: (context, index) {
        final sample = samples[index];
        return ListTile(
          dense: true,
          selected: index == selected,
          title: Text(sample.name, overflow: TextOverflow.ellipsis),
          subtitle: Text(sample.group),
          onTap: () => onSelected(index),
        );
      },
    );
  }
}

class _Toolbar extends StatelessWidget {
  const _Toolbar({required this.controller, required this.id, required this.onZoomTo});

  final StmDiagramController controller;
  final TextEditingController id;
  final VoidCallback onZoomTo;

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
      child: Wrap(
        spacing: 4,
        crossAxisAlignment: WrapCrossAlignment.center,
        children: [
          IconButton(tooltip: 'Fit', icon: const Icon(Icons.fit_screen), onPressed: controller.fit),
          IconButton(tooltip: '100%', icon: const Icon(Icons.crop_free), onPressed: controller.actualSize),
          IconButton(
            tooltip: 'Zoom in',
            icon: const Icon(Icons.zoom_in),
            onPressed: () => controller.zoomBy(1.25, animate: true),
          ),
          IconButton(
            tooltip: 'Zoom out',
            icon: const Icon(Icons.zoom_out),
            onPressed: () => controller.zoomBy(0.8, animate: true),
          ),
          ValueListenableBuilder<Camera>(
            valueListenable: controller.camera,
            builder: (context, camera, _) =>
                SizedBox(width: 56, child: Text('${(camera.scale * 100).round()}%', textAlign: TextAlign.center)),
          ),
          SizedBox(
            width: 160,
            child: TextField(
              controller: id,
              decoration: const InputDecoration(isDense: true, hintText: 'Element id'),
              onSubmitted: (_) => onZoomTo(),
            ),
          ),
          TextButton(onPressed: onZoomTo, child: const Text('Zoom to')),
        ],
      ),
    );
  }
}

/// The host's control bar of an animated diagram: previous, play or pause, next, and the step's caption.
class _PlayerBar extends StatelessWidget {
  const _PlayerBar({required this.controller});

  final StmDiagramController controller;

  String _caption(int index) {
    final steps = controller.steps;
    if (index < 0 || index >= steps.length) {
      return '';
    }
    final step = steps[index];
    final names = controller.names;
    final route = step.from != null && step.to != null
        ? '${names[step.from] ?? step.from} → ${names[step.to] ?? step.to}'
        : null;
    final parts = [?route, if (step.label.isNotEmpty) step.label];
    return 'Step ${index + 1} of ${steps.length}${parts.isEmpty ? '' : ': ${parts.join(' · ')}'}';
  }

  @override
  Widget build(BuildContext context) {
    return ValueListenableBuilder<StmRenderStatus?>(
      valueListenable: controller.status,
      builder: (context, status, _) {
        if (!controller.isAnimated) {
          return const SizedBox.shrink();
        }
        return Column(
          children: [
            const Divider(height: 1),
            Padding(
              padding: const EdgeInsets.symmetric(horizontal: 8),
              child: Row(
                children: [
                  IconButton(
                    tooltip: 'Previous step',
                    icon: const Icon(Icons.skip_previous),
                    onPressed: controller.previousStep,
                  ),
                  ValueListenableBuilder<bool>(
                    valueListenable: controller.isPlaying,
                    builder: (context, playing, _) => IconButton(
                      tooltip: playing ? 'Pause' : 'Play',
                      icon: Icon(playing ? Icons.pause : Icons.play_arrow),
                      onPressed: controller.toggle,
                    ),
                  ),
                  IconButton(tooltip: 'Next step', icon: const Icon(Icons.skip_next), onPressed: controller.nextStep),
                  const SizedBox(width: 8),
                  Expanded(
                    child: ValueListenableBuilder<int>(
                      valueListenable: controller.currentStep,
                      builder: (context, step, _) => Text(_caption(step), maxLines: 1, overflow: TextOverflow.ellipsis),
                    ),
                  ),
                ],
              ),
            ),
          ],
        );
      },
    );
  }
}

class _StatusLine extends StatelessWidget {
  const _StatusLine({required this.controller, required this.tapped});

  final StmDiagramController controller;
  final String? tapped;

  @override
  Widget build(BuildContext context) {
    return ValueListenableBuilder<StmRenderStatus?>(
      valueListenable: controller.status,
      builder: (context, status, _) {
        final text = switch (status) {
          null || StmRenderPending() => 'Rendering',
          StmRenderDone(:final drawing) =>
            '${drawing.hits.targets.length} parts'
                '${drawing.isAnimated ? ', animated' : ''}'
                '${drawing.diagnostics.isEmpty ? '' : ', ${drawing.diagnostics.length} diagnostics: ${drawing.diagnostics.first.message}'}'
                '${tapped == null ? '' : '. Tapped $tapped'}',
          StmRenderError(:final message, :final diagnostics) =>
            diagnostics.isEmpty ? message : '${diagnostics.first.line}:${diagnostics.first.column} $message',
        };
        return Padding(
          padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
          child: Align(
            alignment: Alignment.centerLeft,
            child: Text(text, maxLines: 2, overflow: TextOverflow.ellipsis),
          ),
        );
      },
    );
  }
}
