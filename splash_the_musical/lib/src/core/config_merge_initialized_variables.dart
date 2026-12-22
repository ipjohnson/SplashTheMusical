// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ConfigMergeInitializedVariables {
	MermaidValue? site = null;
	MermaidValue? copied = null;

	ConfigMergeInitializedVariables(MermaidValue? Site, MermaidValue? Copied) {
		this.site = Site;
		this.copied = Copied;
	}

	ConfigMergeInitializedVariables._copy(ConfigMergeInitializedVariables other) {
		this.site = other.site;
		this.copied = other.copied;
	}

	ConfigMergeInitializedVariables copy() {
		return ConfigMergeInitializedVariables._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ConfigMergeInitializedVariables && this.site == other.site && this.copied == other.copied;
	}

	@override
	int get hashCode => Object.hash(this.site, this.copied);
}
