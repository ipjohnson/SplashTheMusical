import 'package:splash_the_musical/splash_the_musical.dart';

/// The ids of the parts of the level drawn that a click moves, in the order Tab goes through them: the crumbs, the
/// switch, the rows and the pager.
List<String> levelParts(DrillState state, HitIndex hits) {
  final level = state.level;
  return [
    for (final part in [
      for (var i = 0; i < state.depth; i++) 'crumb-$i',
      for (var i = 0; i < level.filters.length; i++) 'filter-$i',
      for (var i = 0; i < level.rows.length; i++) 'row-$i',
      'page-previous',
      'page-next',
    ])
      if (hits.bounds('${level.svgId}-$part') != null && state.click('${level.svgId}-$part') != null)
        '${level.svgId}-$part',
  ];
}

bool isRowPart(DiagramLevel level, String part) => part.startsWith('${level.svgId}-row-');

/// The part of the new drawing that has the focus after a move from a drawing where [part] had it. A row that opens or
/// closes keeps it, a move up gives it to the row the trail came up through, and an arrow keeps it while it still turns
/// the page. Otherwise the first row that moves gets it.
String? partAfter(String part, DrillState last, DrillMove move, DrillState now, HitIndex hits) {
  final parts = levelParts(now, hits);
  final id = now.level.svgId;
  String? wanted;
  switch (move.kind) {
    case DrillMoveKind.OpenRow || DrillMoveKind.CloseRow:
      wanted = isRowPart(last.level, part) ? _sameRow(part, last.level, now.level) : part;
      if (!parts.contains(wanted)) {
        wanted = '$id-row-${now.rowAt(move.row!)}';
      }
    case DrillMoveKind.Up:
      final crumbs = last.level.crumbs;
      if (now.depth + 1 < crumbs.length) {
        final trail = crumbs[now.depth + 1].focus;
        final row = now.level.outline == null
            ? now.level.rows.indexWhere((row) => row.focus == trail)
            : now.rowAt(trail);
        wanted = '$id-row-$row';
      }
    case DrillMoveKind.NextPage || DrillMoveKind.PreviousPage:
      wanted = part;
      if (part.startsWith('$id-page-') && !parts.contains(part)) {
        wanted = part == '$id-page-next' ? '$id-page-previous' : '$id-page-next';
      } else if (isRowPart(now.level, part)) {
        wanted = null;
      }
  }
  if (wanted != null && parts.contains(wanted)) {
    return wanted;
  }
  for (final other in parts) {
    if (isRowPart(now.level, other)) {
      return other;
    }
  }
  return parts.isEmpty ? null : parts.first;
}

/// The id in the new drawing of the outline's row that had the id [part] in the old one.
String? _sameRow(String part, DiagramLevel last, DiagramLevel now) {
  for (final row in last.outline?.rows ?? const <DiagramOutlineRow>[]) {
    if (row.id != part) {
      continue;
    }
    final rest = row.mark == DiagramOutlineMark.More;
    for (final other in now.outline?.rows ?? const <DiagramOutlineRow>[]) {
      if (other.trail == row.trail && (other.mark == DiagramOutlineMark.More) == rest) {
        return other.id;
      }
    }
  }
  return null;
}
