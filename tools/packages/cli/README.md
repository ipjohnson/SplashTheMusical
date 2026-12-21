# splash-the-musical-cli

The `stm` command of [SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical) in node. It draws Mermaid
diagrams as SVG and PNG, with no browser and no .NET, and its SVG is the SVG that .NET's `stm` writes. It is an alpha.

```bash
npx splash-the-musical-cli@alpha render diagram.mmd -o diagram.svg
npx splash-the-musical-cli@alpha render diagram.mmd -o diagram.png --font LiberationSans-Regular.ttf --font LiberationSans-Bold.ttf
```

It runs the command of .NET's `stm`, which InauguralSwim transpiles from C# into `splash-the-musical/commands`, so
`render`, `parse`, `format`, `version` and `help` take the same options and give the same output, messages and exit
codes. This package is the host that gives that command node's files, standard input and output, and PNGs. The library
it draws with is the npm package `splash-the-musical`.

## PNG

[resvg](https://github.com/linebender/resvg), through `@resvg/resvg-js`, draws the PNG from the attribute output, at
`--scale` pixels per unit, 2 by default, on white. STM measures text in Liberation Sans, and .NET's `stm` draws its PNG
in it. This package carries no font, so it stays MIT. `--font` gives the font files to draw in, once per face, and
without it the text is drawn in the system's fonts, so its width can differ from the width STM measured.

## What it does not do yet

`render --animated`, `render --bundle`, `animate` and `mockup`, which .NET's `stm` has. `stm help` lists them, and this
`stm` exits with 1 on them.

## Icons

It draws the icons that .NET's `stm` draws, from the npm package `splash-the-musical-icons`, which holds the packs of
.NET's `SplashTheMusical.IconPacks`: Material Symbols' most popular icons, the cloud logos of SVG Logos, and Font
Awesome's common solid and brand icons. A diagram that names one gives the same SVG as .NET's `stm`, and a name that
.NET's `stm` does not know is unknown here too.

## Licence

MIT. The icons of `splash-the-musical-icons` keep their own licences, which its README gives.
