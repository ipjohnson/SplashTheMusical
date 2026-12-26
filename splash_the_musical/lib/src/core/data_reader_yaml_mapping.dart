// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DataReaderYamlMapping {
	late YamlAnchors anchors;
	late Checkpoint checkpoint;
	final Map<YamlAnchor, DataNode> _anchored = <YamlAnchor, DataNode>{};
	final Map<String, int> _names = <String, int>{};
	bool _marked = false;
	final List<DataNode> definitions = <DataNode>[];

	DataReaderYamlMapping(YamlAnchors anchors, Checkpoint checkpoint) {
		this.anchors = anchors;
		this.checkpoint = checkpoint;
		this._marked = anchors.anchors.length > 0;
	}

	DataNode root(MermaidValue value, int document) {
		DataNode node = this.node(value);
		YamlAnchor? anchor = null;
		if (this._marked && ((anchor = this.anchors.rootAnchor(document)) != null)) {
			this.anchor(node, anchor!);
		}
		return node;
	}

	DataNode node(MermaidValue value) {
		int t8621_s = value.kind;
		if (t8621_s == 5) {
			{
				this.checkpoint.check(0, 0);
				List<DataEntry> entries = <DataEntry>[];
				int index = 0;
				for (final MapEntry(key: key, value: item) in value.entries.entries) {
					{
						entries.add(DataEntry.ofStringDataNode(key, this.entry(value, index, item)));
						index++;
					}
				}
				return DataNode.map("mapping", entries);
			}
		} else if (t8621_s == 4) {
			{
				this.checkpoint.check(0, 0);
				List<DataEntry> items = <DataEntry>[];
				for (int i = 0; i < value.items.length; i++) {
					items.add(DataEntry.ofStringDataNode(DataReader.index(i), this.entry(value, i, value.items[i])));
				}
				return DataNode.list("sequence", items);
			}
		} else if (t8621_s == 3) {
			return DataNode.scalar("string", value.string, true);
		} else if (t8621_s == 2) {
			return DataNode.scalar("number", DataReader.yamlNumber(value.number), false);
		} else if (t8621_s == 1) {
			return DataNode.scalar("boolean", value.boolean_ ? "true" : "false", false);
		} else {
			return DataNode.scalar("null", "null", false);
		}
	}

	DataNode entry(MermaidValue collection, int index, MermaidValue item) {
		if (!this._marked) {
			return this.node(item);
		}
		YamlAlias? alias = null;
		if ((alias = this.anchors.alias(collection, index)) != null) {
			List<DataNode?> anchored = List<DataNode?>.filled(1, null);
			DataNode target = (dictionaryTryGetValue<YamlAnchor, DataNode>(this._anchored, alias!.anchor, anchored, null)) ? anchored[0]! : this.node(item);
			if (target.opens && (target.definition == null)) {
				target.definition = this.uniqueName(alias!.anchor.name);
				this.definitions.add(target);
			}
			return DataNode.alias(alias!.anchor.name, target);
		}
		DataNode node = this.node(item);
		YamlAnchor? anchor = null;
		if ((anchor = this.anchors.anchor(collection, index)) != null) {
			this.anchor(node, anchor!);
		}
		return node;
	}

	void anchor(DataNode node, YamlAnchor anchor) {
		node.anchor = anchor.name;
		this._anchored[anchor] = node;
	}

	String uniqueName(String anchor) {
		String name = "&${anchor}";
		int seen = dictionaryGetValueOrDefault<String, int>(this._names, name, 0);
		this._names[name] = seen + 1;
		return (seen == 0) ? name : "${name} (${DataReader.index(seen + 1)})";
	}
}
