import 'dart:async';
import 'dart:isolate';

import 'stm_drawing.dart';
import 'stm_renderer.dart';

StmRenderer createPlatformRenderer(StmRendererParts parts) => _IsolateRenderer(parts);

final class _IsolateRenderer implements StmRenderer {
  _IsolateRenderer(this._parts);

  final StmRendererParts _parts;
  final _pending = <int, Completer<StmDrawing>>{};
  Future<SendPort>? _port;
  ReceivePort? _replies;
  ReceivePort? _errors;
  Completer<SendPort>? _ready;
  Isolate? _isolate;
  var _next = 0;
  var _disposed = false;

  @override
  Future<StmDrawing> render(String source, {String? look, List<String>? collapsed}) =>
      _send((id) => _Request(id, source, look, collapsed, null, null));

  @override
  Future<StmDrawing> transition(
    String source, {
    String? look,
    required List<String> from,
    required List<String> to,
    String? anchor,
  }) => _send((id) => _Request(id, source, look, to, from, anchor));

  Future<StmDrawing> _send(_Request Function(int id) request) async {
    if (_disposed) {
      throw StateError('The StmRenderer is disposed.');
    }
    final port = await (_port ??= _start());
    if (_disposed) {
      throw StateError('The StmRenderer is disposed.');
    }
    final id = _next++;
    final completer = Completer<StmDrawing>();
    _pending[id] = completer;
    port.send(request(id));
    return completer.future;
  }

  Future<SendPort> _start() async {
    final replies = ReceivePort();
    final errors = ReceivePort();
    _replies = replies;
    _errors = errors;
    final ready = _ready = Completer<SendPort>();
    // dispose may fail it while Isolate.spawn runs, before render awaits it.
    ready.future.ignore();
    replies.listen((message) {
      switch (message) {
        case SendPort port:
          ready.complete(port);
        case _Reply reply:
          final completer = _pending.remove(reply.id);
          if (reply.drawing case final drawing?) {
            completer?.complete(drawing);
          } else {
            completer?.completeError(reply.error!);
          }
      }
    });
    errors.listen((message) {
      // The isolate's uncaught error, as [error, stack] strings. Each render waiting on it fails with it.
      final text = message is List && message.isNotEmpty ? '${message[0]}' : '$message';
      final error = StmRenderException('The render isolate failed: $text', const []);
      if (!ready.isCompleted) {
        ready.completeError(error);
      }
      _failAll(error);
    });
    _isolate = await Isolate.spawn(
      _main,
      (replies.sendPort, _parts),
      onError: errors.sendPort,
      errorsAreFatal: false,
      debugName: 'StmRenderer',
    );
    if (_disposed) {
      _isolate?.kill(priority: Isolate.immediate);
    }
    return ready.future;
  }

  void _failAll(Object error) {
    final waiting = _pending.values.toList();
    _pending.clear();
    for (final completer in waiting) {
      completer.completeError(error);
    }
  }

  @override
  void dispose() {
    if (_disposed) {
      return;
    }
    _disposed = true;
    _isolate?.kill(priority: Isolate.immediate);
    _replies?.close();
    _errors?.close();
    final ready = _ready;
    if (ready != null && !ready.isCompleted) {
      ready.completeError(StateError('The StmRenderer is disposed.'));
    }
    _failAll(StateError('The StmRenderer is disposed.'));
  }
}

final class _Request {
  const _Request(this.id, this.source, this.look, this.collapsed, this.from, this.anchor);

  final int id;
  final String source;
  final String? look;
  final List<String>? collapsed;

  /// The closed groups of the drawing before, for a transition, or null for a render.
  final List<String>? from;
  final String? anchor;
}

final class _Reply {
  const _Reply(this.id, this.drawing, this.error);

  final int id;
  final StmDrawing? drawing;
  final StmRenderException? error;
}

void _main((SendPort, StmRendererParts) start) {
  final (replies, parts) = start;
  final rendering = StmRendering(parts);
  final requests = ReceivePort();
  replies.send(requests.sendPort);
  requests.listen((message) {
    final request = message as _Request;
    try {
      final from = request.from;
      final drawing = from == null
          ? rendering.render(request.source, look: request.look, collapsed: request.collapsed)
          : rendering.transition(
              request.source,
              look: request.look,
              from: from,
              to: request.collapsed ?? const [],
              anchor: request.anchor,
            );
      replies.send(_Reply(request.id, drawing, null));
    } on StmRenderException catch (e) {
      replies.send(_Reply(request.id, null, e));
    } on Object catch (e) {
      replies.send(_Reply(request.id, null, StmRenderException('$e', const [])));
    }
  });
}
