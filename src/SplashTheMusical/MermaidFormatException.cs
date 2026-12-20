namespace SplashTheMusical;

/// <summary>
/// Thrown when a text STM reads as a JavaScript library does is not one the library reads, such as a colour that khroma
/// cannot parse. Its message is the library's.
/// </summary>
public sealed class MermaidFormatException(string message) : Exception(message);
