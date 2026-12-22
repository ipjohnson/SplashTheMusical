// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BlockBuilder {
	final BlockDocument _document = BlockDocument();

	BlockBuilder(int? columns) {
		if (columns != null) {
			this._document.statements.add(BlockColumns(columns!));
		}
	}

	BlockBuilder block(String id, String? label, int shape, int width) {
		BlockNode t7126_new = BlockNode(id);
		t7126_new.label = label;
		t7126_new.shape = (label == null) ? 0 : shape;
		t7126_new.width = width;
		this._document.statements.add(t7126_new);
		return this;
	}

	BlockBuilder space(int width) {
		this._document.statements.add(BlockSpace(width));
		return this;
	}

	BlockBuilder edge(String start, String end, String? label) {
		BlockNode startNode = BlockNode(start);
		BlockLink link = BlockLink();
		link.label = label;
		this._document.statements.add(BlockEdge.ofBlockNodeBlockLinkBlockNode(startNode, link, BlockNode(end)));
		return this;
	}

	BlockDocument build() {
		return this._document;
	}
}
