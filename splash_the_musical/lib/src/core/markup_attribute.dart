// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MarkupAttribute {
	late final String prefix;
	late final String localName;
	late final String namespaceName;
	late String value;
	bool isNamespaceDeclaration = false;

	MarkupAttribute(String prefix, String localName, String namespaceName, String value, bool isNamespaceDeclaration) {
		this.prefix = prefix;
		this.localName = localName;
		this.namespaceName = namespaceName;
		this.value = value;
		this.isNamespaceDeclaration = isNamespaceDeclaration;
	}
}
