# The Dart packages of SplashTheMusical 0.6.0

This branch holds the Dart packages of [SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical), written by
tools/packages/dart-git.sh from its commit 9caf83dba2116528a7461494147b409ba169b533. Each release adds one commit here with the tag dart-v<version>.
They are not on pub.dev.

| Folder | Package |
|---|---|
| splash_the_musical | Mermaid diagrams in Dart, the .NET library transpiled |
| splash_the_musical_icons | The icon packs of SplashTheMusical.IconPacks |
| splash_the_musical_viewer | The Flutter viewer StmDiagram and the source editor StmSourceField |

A Flutter app depends on the viewer by git, and pub resolves splash_the_musical from the same tag:

```yaml
dependencies:
  splash_the_musical_viewer:
    git:
      url: https://github.com/ipjohnson/SplashTheMusical
      ref: dart-v0.6.0
      path: splash_the_musical_viewer
```

Each folder holds its licence. The icon packs keep the licences their README lists.
