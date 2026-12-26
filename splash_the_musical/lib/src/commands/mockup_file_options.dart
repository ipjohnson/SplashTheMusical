// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../commands.dart';

final class MockupFileOptions {
	final List<String> _presetNames = <String>[];
	final List<String> _presetFiles = <String>[];
	final List<String> _libraryNames = <String>[];
	final List<String> _libraryFiles = <String>[];
	final List<String> _defaultLibraries = <String>[];
	String? _defaultPreset = null;
	String? first = null;

	int take(List<String> args, int i, List<String?> error) {
		error[0] = null;
		String arg = args[i];
		if (!((((arg == "--preset") || (arg == "--library")) || (arg == "--default-preset")) || (arg == "--default-library"))) {
			return 0;
		}
		this.first = this.first ?? arg;
		if ((i + 1) >= args.length) {
			error[0] = "${arg} needs a value";
			return 1;
		}
		String value = args[i + 1];
		if (arg == "--default-preset") {
			error[0] = (this._defaultPreset == null) ? null : "${arg} is given twice";
			this._defaultPreset = value;
		} else if (arg == "--default-library") {
			error[0] = this._defaultLibraries.contains(value) ? "${arg} gives the library '${value}' twice" : null;
			this._defaultLibraries.add(value);
		} else {
			String kind = arg.substring(2);
			List<String> names = (kind == "preset") ? this._presetNames : this._libraryNames;
			int equals = value.indexOf(String.fromCharCode(61));
			if ((equals <= 0) || (equals == (value.length - 1))) {
				error[0] = "${arg} needs a name and a file, such as ${arg} app=design/app.mockup, not '${value}'";
			} else if (names.contains(value.substring(0, 0 + equals))) {
				error[0] = "${arg} gives the ${kind} '${value.substring(0, 0 + equals)}' twice";
			} else {
				names.add(value.substring(0, 0 + equals));
				((kind == "preset") ? this._presetFiles : this._libraryFiles).add(value.substring(equals + 1));
			}
		}
		return 2;
	}

	MockupRegistry? build(IStmHost host, List<MermaidDiagnostic>? problems) {
		if (this.first == null) {
			return MockupRegistry.default_;
		}
		Map<String, String>? presets = MockupFileOptions.texts(host, this._presetNames, this._presetFiles);
		Map<String, String>? libraries = MockupFileOptions.texts(host, this._libraryNames, this._libraryFiles);
		MockupRegistry? registry = null;
		List<MermaidDiagnostic> found;
		try {
			registry = MockupRegistry.build(presets, libraries, this._defaultPreset, (this._defaultLibraries.length == 0) ? null : this._defaultLibraries, null);
			found = registry!.warnings;
		} catch (t22930_e) {
			if (t22930_e is MermaidParseException) {
				MermaidParseException e = t22930_e;
				found = e.diagnostics;
			} else {
				rethrow;
			}
		}
		List<MermaidDiagnostic> t22931_l = found;
		int t22932_n = t22931_l.length;
		for (int t22933_i = 0; t22933_i < t22932_n; t22933_i++) {
			MermaidDiagnostic problem = t22931_l[t22933_i];
			{
				if (problems == null) {
					host.writeStderr("${this.inPath(problem).toString()}\n");
				} else {
					problems!.add(problem);
				}
			}
		}
		return registry;
	}

	String pathOf(String name) {
		int preset = this._presetNames.indexOf(name);
		if (preset >= 0) {
			return this._presetFiles[preset];
		}
		int library_ = this._libraryNames.indexOf(name);
		return (library_ >= 0) ? this._libraryFiles[library_] : name;
	}

	MermaidDiagnostic inPath(MermaidDiagnostic problem) {
		String? file = null;
		MermaidDiagnostic t22934_c;
		if ((file = problem.file) != null) {
			MermaidDiagnostic t22936_new = problem.copy();
			t22936_new.file = this.pathOf(file!);
			t22934_c = t22936_new;
		} else {
			t22934_c = problem;
		}
		return t22934_c;
	}

	static Map<String, String>? texts(IStmHost host, List<String> names, List<String> files) {
		if (names.length == 0) {
			return null;
		}
		Map<String, String> texts = <String, String>{};
		for (int i = 0; i < names.length; i++) {
			texts[names[i]] = host.readText(files[i]);
		}
		return texts;
	}
}
