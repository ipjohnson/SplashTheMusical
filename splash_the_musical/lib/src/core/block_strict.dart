// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class BlockStrict {

	static BlockDocument strip(BlockDocument document, StrictStyler styler) {
		BlockDocument copy = document.copyPreambleTo<BlockDocument>(BlockDocument());
		BlockStrict.statements(document.statements, copy.statements, styler);
		return copy;
	}

	static void statements(List<BlockStatement> statements, List<BlockStatement> kept, StrictStyler styler) {
		List<BlockStatement> t7449_l = statements;
		int t7450_n = t7449_l.length;
		for (int t7451_i = 0; t7451_i < t7450_n; t7451_i++) {
			BlockStatement statement = t7449_l[t7451_i];
			{
				BlockClassDefinition? definition = null;
				BlockStyle? style = null;
				BlockClassAssignment? assignment = null;
				BlockComposite? composite = null;
				BlockStatement t7452_s = statement;
				if ((definition = t7452_s is BlockClassDefinition ? t7452_s as BlockClassDefinition : null) != null) {
					styler.drop("classDef ${definition!.name}");
				} else if ((style = t7452_s is BlockStyle ? t7452_s as BlockStyle : null) != null) {
					styler.drop("style on ${style!.id}");
				} else if ((assignment = t7452_s is BlockClassAssignment ? t7452_s as BlockClassAssignment : null) != null) {
					if (styler.class_(assignment!.className, StringJoin.joinCharIEnumerable(44, assignment!.ids)) != null) {
						kept.add(assignment!);
					}
				} else if ((composite = t7452_s is BlockComposite ? t7452_s as BlockComposite : null) != null) {
					List<BlockStatement> inner = <BlockStatement>[];
					BlockStrict.statements(composite!.statements, inner, styler);
					BlockComposite t7453_new = BlockComposite(inner);
					t7453_new.header = composite!.header;
					kept.add(t7453_new);
				} else {
					kept.add(statement);
				}
			}
		}
	}
}
