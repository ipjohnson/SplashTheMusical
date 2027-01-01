// Runs the cases of the file the first argument names, viewer.txt beside this file, through the viewer kernel of the
// package, and prints a line for each, as ViewerProbe.Lines in tests/SplashTheMusical.Tests/Viewer does in .NET, whose
// remarks say what each segment does and prints.
import 'dart:io';

import 'package:splash_the_musical/splash_the_musical.dart';

const _easings = {'linear': CameraEasing.Linear, 'easeout': CameraEasing.EaseOut, 'easeinout': CameraEasing.EaseInOut};

int _easing(String name) => _easings[name] ?? (throw FormatException('There is no easing $name.'));

double _d(String text) => double.parse(text);

// A number as JavaScript's String writes it: Dart writes a whole double with ".0" and negative zero as "-0.0".
String _n(double value) => value.isFinite && value == value.truncateToDouble() && value.abs() < 1e21 ? value.toInt().toString() : value.toString();

String _flag(bool value) => value ? '1' : '0';

String _camera(Camera c) => '${_n(c.scale)} ${_n(c.offsetX)} ${_n(c.offsetY)}';

String _point(ViewerPoint p) => '${_n(p.x)} ${_n(p.y)}';

String _rect(ViewerRect r) => '${_n(r.x)} ${_n(r.y)} ${_n(r.width)} ${_n(r.height)}';

List<String> _cameraCase(List<String> segments) {
  final outputs = <String>[];
  var c = Camera.identity;
  var diagram = ViewerRect(0, 0, 0, 0);
  var viewport = ViewerSize(0, 0);
  var limits = CameraLimits.default_;
  CameraTransition? move;
  for (final segment in segments.skip(1)) {
    final t = segment.split(' ');
    switch (t[0]) {
      case 'diagram':
        diagram = ViewerRect(_d(t[1]), _d(t[2]), _d(t[3]), _d(t[4]));
      case 'viewport':
        viewport = ViewerSize(_d(t[1]), _d(t[2]));
      case 'limits':
        limits = CameraLimits(_d(t[1]), _d(t[2]), _d(t[3]));
      case 'move':
        move = CameraTransition(c, Camera(_d(t[1]), _d(t[2]), _d(t[3])), _d(t[4]), _d(t[5]), _easing(t[6]));
      case 'fit':
        c = Camera.fit(diagram, viewport, _d(t[1]), limits);
        outputs.add(_camera(c));
      case 'fitbox':
        c = Camera.fit(ViewerRect(_d(t[1]), _d(t[2]), _d(t[3]), _d(t[4])), viewport, _d(t[5]), limits);
        outputs.add(_camera(c));
      case 'zoom':
        c = c.zoomAbout(_d(t[1]), _d(t[2]), _d(t[3]), limits);
        outputs.add(_camera(c));
      case 'scale':
        c = c.scaleAbout(_d(t[1]), _d(t[2]), _d(t[3]), limits);
        outputs.add(_camera(c));
      case 'pan':
        c = c.pan(_d(t[1]), _d(t[2]));
        outputs.add(_camera(c));
      case 'clamp':
        c = c.clamp(diagram, viewport, limits);
        outputs.add(_camera(c));
      case 'hold':
        c = c.holding(ViewerPoint(_d(t[1]), _d(t[2])), ViewerPoint(_d(t[3]), _d(t[4])));
        outputs.add(_camera(c));
      case 'reveal':
        c = c.reveal(ViewerRect(_d(t[1]), _d(t[2]), _d(t[3]), _d(t[4])), viewport, _d(t[5]), limits);
        outputs.add(_camera(c));
      case 'screen':
        outputs.add(_point(c.toScreen(_d(t[1]), _d(t[2]))));
      case 'point':
        outputs.add(_point(c.toDiagram(_d(t[1]), _d(t[2]))));
      case 'visible':
        outputs.add(_rect(c.visible(viewport)));
      case 'at':
        outputs.add(_camera(move!.at(_d(t[1]))));
      case 'done':
        outputs.add(_flag(move!.isDone(_d(t[1]))));
      case 'ease':
        outputs.add(_n(CameraTransition.ease(_easing(t[1]), _d(t[2]))));
      default:
        throw FormatException('A camera case has no segment ${t[0]}.');
    }
  }
  return outputs;
}

List<String> _playerCase(List<String> head, List<String> segments) {
  final boundaries = head[6].split(',');
  final steps = <PlayerStep>[];
  for (var i = 1; i < boundaries.length; i++) {
    steps.add(PlayerStep(_d(boundaries[i - 1]), _d(boundaries[i])));
  }
  final timeline = PlayerTimeline(_d(head[1]), head[2] == '1', head[3] == '1', _d(head[4]), _d(head[5]), steps, <PlayerEnding>[], -1);
  final outputs = <String>[];
  PlayerTiming? player;
  for (final segment in segments.skip(1)) {
    final t = segment.split(' ');
    var answer = '';
    switch (t[0]) {
      case 'new':
        player = PlayerTiming(timeline, _d(t[1]), t[2] == '1', t[3] == '-' ? null : t[3] == '1');
      case 'play':
        player!.play(_d(t[1]));
      case 'pause':
        player!.pause(_d(t[1]));
      case 'toggle':
        player!.toggle(_d(t[1]));
      case 'tick':
        player!.tick(_d(t[1]));
      case 'seek':
        player!.seek(_d(t[1]));
      case 'step':
        player!.goToStep(int.parse(t[1]));
      case 'reduced':
        player!.setReducedMotion(t[1] == '1', _d(t[2]));
      case 'next':
        answer = '${_flag(player!.nextStep(_d(t[1])))} ';
      case 'prev':
        answer = '${_flag(player!.previousStep(_d(t[1])))} ';
      default:
        throw FormatException('A player case has no segment ${t[0]}.');
    }
    final p = player!;
    outputs.add('$answer${_n(p.time)} ${p.currentStep} ${_flag(p.isPlaying)} ${_flag(p.canGoPrevious)} ${_flag(p.canGoNext)}');
  }
  return outputs;
}

List<String> _hitsCase(List<String> segments) {
  final outputs = <String>[];
  final targets = <HitTarget>[];
  for (final segment in segments.skip(1)) {
    final t = segment.split(' ');
    switch (t[0]) {
      case 'target':
        targets.add(HitTarget(t[1], ViewerRect(_d(t[2]), _d(t[3]), _d(t[4]), _d(t[5]))));
      case 'at':
        outputs.add(HitIndex(targets).at(_d(t[1]), _d(t[2])) ?? '-');
      case 'in':
        final ids = HitIndex(targets).within(ViewerRect(_d(t[1]), _d(t[2]), _d(t[3]), _d(t[4])));
        outputs.add(ids.isEmpty ? '-' : ids.join(','));
      case 'bounds':
        final bounds = HitIndex(targets).bounds(t[1]);
        outputs.add(bounds == null ? '-' : _rect(bounds));
      default:
        throw FormatException('A hits case has no segment ${t[0]}.');
    }
  }
  return outputs;
}

List<String> _collapseCase(List<String> head, List<String> segments) {
  final groups = <CollapseGroup>[];
  for (final each in head[1].split(',')) {
    final colon = each.indexOf(':');
    final parent = each.substring(colon + 1);
    groups.add(CollapseGroup(each.substring(0, colon), parent == '-' ? null : parent));
  }
  var state = CollapseState(groups, <String>[]);
  final outputs = <String>[];
  for (final segment in segments.skip(1)) {
    final t = segment.split(' ');
    switch (t[0]) {
      case 'closed':
        state = CollapseState(groups, t[1].split(','));
      case 'open':
        state = state.open(t[1]);
      case 'close':
        state = state.close(t[1]);
      case 'toggle':
        state = state.toggle(t[1]);
      case 'openall':
        state = state.openAll();
      case 'closeall':
        state = state.closeAll();
      case 'shown':
        outputs.add(_flag(state.isShown(t[1])));
        continue;
      case 'hidden':
        outputs.add(state.hiddenBy(t[1]) ?? '-');
        continue;
      default:
        throw FormatException('A collapse case has no segment ${t[0]}.');
    }
    outputs.add(state.closed.isEmpty ? '-' : state.closed.join(','));
  }
  return outputs;
}

const _motions = {
  CollapseMotionKind.Move: 'move',
  CollapseMotionKind.Grow: 'grow',
  CollapseMotionKind.Appear: 'appear',
  CollapseMotionKind.Leave: 'leave',
  CollapseMotionKind.Shrink: 'shrink',
};

List<String> _motionCase(List<String> head, List<String> segments) {
  final before = <CollapsePart>[];
  final after = <CollapsePart>[];
  final outputs = <String>[];
  for (final segment in segments.skip(1)) {
    final t = segment.split(' ');
    switch (t[0]) {
      case 'before' || 'after':
        final title = t.length > 7 ? ViewerPoint(_d(t[7]), _d(t[8])) : null;
        (t[0] == 'before' ? before : after).add(CollapsePart(t[1], t[2] == 'g', ViewerRect(_d(t[3]), _d(t[4]), _d(t[5]), _d(t[6])), title));
      case 'plan':
        final plan = CollapseTransition.plan(before, after, head[1] == '-' ? null : head[1]);
        final opened = plan.opened;
        final parts = <String>['${_point(plan.heldFrom)} ${_point(plan.heldTo)}', opened == null ? '-' : _rect(opened)];
        for (final m in plan.motions) {
          parts.add('${_motions[m.kind]} ${m.id} ${_rect(m.from)} ${_rect(m.to)} ${_n(m.begin)} ${_n(m.end)}');
        }
        outputs.add(parts.join(', '));
      default:
        throw FormatException('A motion case has no segment ${t[0]}.');
    }
  }
  return outputs;
}

const _moves = {
  DrillMoveKind.Down: 'down',
  DrillMoveKind.Up: 'up',
  DrillMoveKind.NextPage: 'next',
  DrillMoveKind.PreviousPage: 'prev',
  DrillMoveKind.Switch: 'switch',
  DrillMoveKind.OpenRow: 'open',
  DrillMoveKind.CloseRow: 'close',
};

const _bands = {OutlineBandKind.Leave: 'leave', OutlineBandKind.Appear: 'appear', OutlineBandKind.Move: 'move'};

String _bandsText(OutlinePlan plan) => [
      '${_n(plan.fromHeight)} ${_n(plan.toHeight)}',
      for (final box in plan.still) 'still ${_rect(box)}',
      for (final b in plan.bands)
        '${_bands[b.kind]} ${_rect(b.from)} ${_rect(b.to)} ${_n(b.fromOpacity)} ${_n(b.toOpacity)} ${_n(b.begin)} ${_n(b.end)}',
    ].join(', ');

String _drillState(DrillState state) {
  final level = state.level;
  var opening = 0;
  for (var i = 0; i < level.rows.length; i++) {
    if (state.opens(i)) {
      opening++;
    }
  }
  final open = state.openRows;
  return '[${level.focus}] ${state.depth} ${level.page}/${level.pages} ${state.filter ?? '-'} $opening/${level.rows.length}${open == null ? '' : ' {${open.join(', ')}}'}';
}

List<String> _drillCase(String script, List<String> head, List<String> segments) {
  final source = File.fromUri(File(script).absolute.uri.resolve('../../../${head[1]}')).readAsStringSync();
  final mermaid = Mermaid.default_;
  final document = parse(source);
  final request = ViewerRequest();
  final options = RenderOptions();
  var state = DrillState.from(ViewerRender.draw(mermaid, source, document, request, options).level!);
  DrillMove? last;
  DiagramLevel? before;
  final outputs = <String>[];
  for (final segment in segments.skip(1)) {
    final t = segment.split(' ');
    DrillMove? move;
    switch (t[0]) {
      case 'state':
        outputs.add(_drillState(state));
        continue;
      case 'slide':
        final plan = DrillTransition.plan(last!.kind, before!, state.level);
        final parts = <String>[_rect(plan.bar), _rect(plan.body)];
        for (final s in plan.slides) {
          parts.add('${s.band == DrillBand.Bar ? 'bar' : 'body'} ${_flag(s.leaving)} ${_n(s.fromX)} ${_n(s.toX)} ${_n(s.fromOpacity)} ${_n(s.toOpacity)} ${_n(s.begin)} ${_n(s.end)}');
        }
        outputs.add(parts.join(', '));
        continue;
      case 'bands':
        outputs.add(_bandsText(OutlineTransition.plan(before!, state.level)));
        continue;
      case 'rows':
        outputs.add(state.level.outline!.rows.map((r) => '${r.indent} ${r.mark} ${r.trail}').join(', '));
        continue;
      case 'frame':
        outputs.add(_rect(state.frame));
        continue;
      case 'close':
        move = state.close(int.parse(t[1]));
      case 'openrow':
        move = state.openInPlace(segment.substring('openrow '.length));
      case 'closerow':
        move = state.closeInPlace(segment.substring('closerow '.length));
      case 'click':
        move = state.click('${state.level.svgId}-${t[1]}');
      case 'row':
        move = state.open(int.parse(t[1]));
      case 'crumb':
        move = state.toCrumb(int.parse(t[1]));
      case 'filter':
        move = state.showFilter(int.parse(t[1]));
      case 'back':
        move = state.up();
      case 'next':
        move = state.nextPage();
      case 'prev':
        move = state.previousPage();
      default:
        throw FormatException('A drill case has no segment ${t[0]}.');
    }
    if (move == null) {
      outputs.add('-');
      continue;
    }
    final level = ViewerRender.draw(mermaid, source, document, move.request(request), options).level!;
    before = state.level;
    last = move;
    state = state.arrive(move, level);
    outputs.add('${_moves[move.kind]} [${move.focus}] ${move.page} ${move.filter ?? '-'} ${move.depth} => ${_drillState(state)}');
  }
  return outputs;
}

const _escapes = {'n': '\n', 'r': '\r', 't': '\t', '\\': '\\'};

String _unescape(String escaped) {
  final text = StringBuffer();
  for (var i = 0; i < escaped.length; i++) {
    if (escaped[i] != '\\' || i + 1 == escaped.length) {
      text.write(escaped[i]);
      continue;
    }
    i++;
    text.write(_escapes[escaped[i]] ?? (throw FormatException('A classify case has no escape \\${escaped[i]}.')));
  }
  return text.toString();
}

String _classifyCase(String escaped) {
  final spans = SourceClassifier.classify(_unescape(escaped));
  return spans.isEmpty ? '-' : spans.map((s) => '${s.start} ${s.length} ${SourceClassifier.kindName(s.kind)}').join(', ');
}

void main(List<String> arguments) {
  final output = StringBuffer();
  for (final line in File(arguments[0]).readAsLinesSync()) {
    if (line.isEmpty || line.startsWith('#')) {
      continue;
    }
    if (line.startsWith('classify ')) {
      output.writeln('$line | ${_classifyCase(line.substring('classify '.length))}');
      continue;
    }
    final segments = line.split('; ');
    final head = segments[0].split(' ');
    final outputs = switch (head[0]) {
      'camera' => _cameraCase(segments),
      'player' => _playerCase(head, segments),
      'hits' => _hitsCase(segments),
      'collapse' => _collapseCase(head, segments),
      'motion' => _motionCase(head, segments),
      'drill' => _drillCase(arguments[0], head, segments),
      _ => throw FormatException('A case is camera, player, hits, collapse, motion, drill or classify, and this one is ${head[0]}.'),
    };
    output.writeln('${segments[0]} | ${outputs.join(' | ')}');
  }
  stdout.write(output);
}
