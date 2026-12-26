// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MarkupNode {
	int kind = 0;
	late final String localName;
	late final String namespaceName;
	late final String value;
	MarkupNode? parent = null;
	final List<MarkupAttribute> attributes = <MarkupAttribute>[];
	final List<MarkupNode> children = <MarkupNode>[];

	MarkupNode(int kind, String localName, String namespaceName, String value) {
		this.kind = kind;
		this.localName = localName;
		this.namespaceName = namespaceName;
		this.value = value;
	}

	bool get isText {
		int t22238_p;
		return ((t22238_p = this.kind) == 1) || (t22238_p == 2);
	}

	String get nodeTypeName {
		int t22239_s;
		return ((t22239_s = this.kind) == 0) ? "Element" : ((t22239_s == 1) ? "Text" : ((t22239_s == 2) ? "CDATA" : ((t22239_s == 3) ? "Comment" : "ProcessingInstruction")));
	}

	static MarkupNode element(String localName, String namespaceName) {
		return MarkupNode(0, localName, namespaceName, "");
	}

	static MarkupNode leaf(int kind, String nameOrValue) {
		return (kind == 4) ? (MarkupNode(kind, nameOrValue, "", "")) : (MarkupNode(kind, "", "", nameOrValue));
	}

	void add(MarkupNode child) {
		child.parent = this;
		this.children.add(child);
	}

	void remove() {
		MarkupNode? parent = null;
		if ((parent = this.parent) != null) {
			parent!.children.remove(this);
			this.parent = null;
		}
	}

	MarkupAttribute? attribute(String localName) {
		List<MarkupAttribute> t22241_l = this.attributes;
		int t22242_n = t22241_l.length;
		for (int t22243_i = 0; t22243_i < t22242_n; t22243_i++) {
			MarkupAttribute attribute = t22241_l[t22243_i];
			{
				if (((!attribute.isNamespaceDeclaration) && (attribute.namespaceName.length == 0)) && (attribute.localName == localName)) {
					return attribute;
				}
			}
		}
		return null;
	}

	void setAttributeValue(String localName, String value) {
		MarkupAttribute? attribute = null;
		if ((attribute = this.attribute(localName)) != null) {
			attribute!.value = value;
		} else {
			this.attributes.add(MarkupAttribute("", localName, "", value, false));
		}
	}

	String textValue() {
		StringBuffer builder = StringBuffer();
		List<MarkupNode> t22245_l = this.descendantNodesAndSelf();
		int t22246_n = t22245_l.length;
		for (int t22247_i = 0; t22247_i < t22246_n; t22247_i++) {
			MarkupNode node = t22245_l[t22247_i];
			{
				if (node.isText) {
					(builder..write(node.value ?? ""));
				}
			}
		}
		return builder.toString();
	}

	List<MarkupNode> descendantNodesAndSelf() {
		List<MarkupNode> list = <MarkupNode>[];
		Stack<MarkupNode> stack_ = Stack<MarkupNode>();
		stack_.push(this);
		while (stack_.count > 0) {
			MarkupNode node = stack_.pop();
			list.add(node);
			for (int i = node.children.length - 1; i >= 0; i--) {
				stack_.push(node.children[i]);
			}
		}
		return list;
	}

	List<MarkupNode> descendantsAndSelf() {
		return this.descendantNodesAndSelf().where((MarkupNode n) => n.kind == 0).toList();
	}

	bool hasAncestorIn(Set<MarkupNode> set) {
		for (MarkupNode? node = this.parent; node != null; node = node!.parent) {
			if (set.contains(node!)) {
				return true;
			}
		}
		return false;
	}
}
