using System.Text.Json;
using SplashTheMusical.Icons;

namespace SplashTheMusical.Commands;

/// <summary>
/// What <see cref="StmCommand"/> reaches outside InauguralSwim's subset, which each language's <c>stm</c> implements:
/// the files, stdin, stdout and stderr, the PNG, the icons, and the commands that are not shared yet. A member that
/// reads or writes a file throws the host's own exception when it cannot, and the host's <c>stm</c> catches it and
/// prints its message.
/// </summary>
public interface IStmHost
{
	/// <summary>The STM version that <c>stm version</c> prints.</summary>
	string Version { get; }

	/// <summary>The icons that render draws, or null for none.</summary>
	IIconProvider? Icons { get; }

	/// <summary>The text of stdin, read as UTF-8.</summary>
	string ReadStdin();

	/// <summary>The text of the file at <paramref name="path"/>, read as UTF-8 without a byte order mark.</summary>
	string ReadText(string path);

	/// <summary>The bytes of the file at <paramref name="path"/>.</summary>
	byte[] ReadBytes(string path);

	/// <summary>Writes <paramref name="text"/> to the file at <paramref name="path"/> as UTF-8, replacing what it held.</summary>
	void WriteText(string path, string text);

	void WriteStdout(string text);

	void WriteStderr(string text);

	/// <summary>
	/// The message of a config file's JSON that does not parse. .NET's names the line and the byte, and the subset reads
	/// no message of an exception of .NET, so the host gives it.
	/// </summary>
	string JsonMessage(JsonException exception);

	/// <summary>
	/// Writes the PNG of <paramref name="svg"/>, the attribute output, to <paramref name="path"/> at
	/// <paramref name="scale"/> pixels per unit, with the text in the font files <paramref name="fonts"/> names, or in
	/// the host's own fonts when it names none.
	/// </summary>
	/// <returns>Null, or the reason the PNG is not drawn, such as its size, when no file is written.</returns>
	string? WritePng(string path, string svg, double scale, IReadOnlyList<string> fonts);

	/// <summary>
	/// <c>render --animated</c> and <c>render --bundle</c> of <paramref name="rendered"/>: the files of the animation
	/// to the folder <paramref name="output"/> names, or with <paramref name="bundle"/> the bundle to the file it names
	/// or to stdout. <paramref name="name"/> is the input's name in a message.
	/// </summary>
	/// <returns>The exit code.</returns>
	int WriteAnimated(RenderedSvg rendered, string name, string? output, bool bundle);

	/// <summary>A command that the shared command does not run itself, <c>animate</c> or <c>mockup</c>, with all its arguments.</summary>
	/// <returns>The exit code.</returns>
	int RunCommand(IReadOnlyList<string> args);
}
