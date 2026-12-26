// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupRegistry {
	static final MockupRegistry default_ = MockupRegistry(MockupFiles.own, null);
	late final MockupFiles files;
	MockupRegistry? base_ = null;

	MockupRegistry(MockupFiles files, MockupRegistry? baseRegistry) {
		this.files = files;
		this.base_ = baseRegistry;
	}

	String get version {
		return this.files.version;
	}

	String get defaultPreset {
		return this.files.defaultPreset;
	}

	List<String> get defaultLibraries {
		return this.files.defaultLibraries.cast<String>();
	}

	List<String> get presets {
		return this.files.presetNames().cast<String>();
	}

	List<String> get libraries {
		return this.files.libraryNames().cast<String>();
	}

	List<MockupComponentInfo> get components {
		List<MockupComponentInfo> components = <MockupComponentInfo>[];
		List<String?> t20588_a = this.files.libraryNames();
		int t20589_o = 0;
		int t20590_n = t20588_a.length;
		for (int t20591_i = 0; t20591_i < t20590_n; t20591_i++) {
			String name = t20588_a[t20589_o + t20591_i]!;
			{
				List<MockupComponent> t20592_l = this.files.library(name)!.file.components;
				int t20593_n = t20592_l.length;
				for (int t20594_i = 0; t20594_i < t20593_n; t20594_i++) {
					MockupComponent component = t20592_l[t20594_i];
					{
						List<MockupPropInfo> props = <MockupPropInfo>[];
						List<MockupProp> t20595_l = component.props;
						int t20596_n = t20595_l.length;
						for (int t20597_i = 0; t20597_i < t20596_n; t20597_i++) {
							MockupProp prop = t20595_l[t20597_i];
							{
								props.add(MockupPropInfo(prop.name, prop.default_));
							}
						}
						components.add(MockupComponentInfo(component.name, name, props, <String>[...component.slots]));
					}
				}
			}
		}
		return components;
	}

	List<MermaidDiagnostic> get warnings {
		return this.files.warnings;
	}

	static MockupRegistry build(Map<String, String>? presets, Map<String, String>? libraries, String? defaultPreset, List<String>? defaultLibraries, MockupRegistry? baseRegistry) {
		MockupRegistry under = baseRegistry ?? MockupRegistry.default_;
		MockupFiles files = MockupFiles.build(under.files, presets, libraries, defaultPreset, defaultLibraries, null);
		return MockupRegistry(files, under);
	}

	MockupRegistry with_(String name, String text) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		return MockupRegistry(this.files.with_(name, text), this.base_ ?? this);
	}
}
