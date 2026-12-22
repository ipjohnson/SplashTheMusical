// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EventModelingBuilder {
	final EventModelingDocument _document = EventModelingDocument();

	EventModelingBuilder timeFrame(String name, int type, String entity, List<String?> sources) {
		return this.frame(0, name, type, entity, sources);
	}

	EventModelingBuilder resetFrame(String name, int type, String entity, List<String?> sources) {
		return this.frame(1, name, type, entity, sources);
	}

	EventModelingBuilder data(String name, String block) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if (block == null) {
			throw ArgumentError("ArgumentNullException: block");
		}
		EventModelingData t9136_new = EventModelingData();
		t9136_new.name = name;
		t9136_new.block = block;
		this._document.data.add(t9136_new);
		return this;
	}

	EventModelingDocument build() {
		return this._document;
	}

	EventModelingBuilder frame(int kind, String name, int type, String entity, List<String?> sources) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if (entity == null) {
			throw ArgumentError("ArgumentNullException: entity");
		}
		if (sources == null) {
			throw ArgumentError("ArgumentNullException: sources");
		}
		EventModelingFrame frame = EventModelingFrame();
		frame.kind = kind;
		frame.name = name;
		frame.entityType = type;
		frame.entityIdentifier = entity;
		List<String?> t9137_a = sources;
		int t9138_o = 0;
		int t9139_n = sources.length;
		for (int t9140_i = 0; t9140_i < t9139_n; t9140_i++) {
			String source = t9137_a[t9138_o + t9140_i]!;
			{
				if (source == null) {
					throw ArgumentError("ArgumentNullException: sources");
				}
				frame.sourceFrames.add(source);
			}
		}
		this._document.frames.add(frame);
		return this;
	}
}
