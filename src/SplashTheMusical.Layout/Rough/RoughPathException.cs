namespace SplashTheMusical.Layout.Rough;

/// <summary>Thrown where roughjs fails on path data, with the message path-data-parser gives or the failure it has.</summary>
internal sealed class RoughPathException(string message) : Exception(message);
