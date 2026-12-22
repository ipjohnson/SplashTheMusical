#:project ../../src/SplashTheMusical.Raster/SplashTheMusical.Raster.csproj

// Draws each SVG named on the command line as a PNG beside it, with STM's raster package.
foreach (var path in args)
{
	var png = SplashTheMusical.Raster.RasterImage.Png(File.ReadAllText(path));
	File.WriteAllBytes(Path.ChangeExtension(path, ".png"), png);
	Console.WriteLine(Path.ChangeExtension(path, ".png"));
}
