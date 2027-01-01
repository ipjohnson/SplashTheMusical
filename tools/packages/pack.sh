#!/usr/bin/env bash
# Packs the src projects to .artifacts/package, then publishes samples/SplashTheMusical.Sample with native AOT from
# those packages alone and runs it. A package that misses a file or a dependency fails here, where a project
# reference would hide it.
set -euo pipefail

root=$(cd "$(dirname "$0")/../.." && pwd)
cd "$root"
packages=.artifacts/package
check=.artifacts/package-check

rm -rf "$packages" "$check"
dotnet pack SplashTheMusical.slnx -c Release -warnaserror -o "$packages"

# The packages release.yml publishes and no other. Each is MIT, apart from the icons of SplashTheMusical.IconPacks, which
# keep their own licences.
version=$(dotnet msbuild src/SplashTheMusical/SplashTheMusical.csproj -getProperty:Version)
expected="SplashTheMusical SplashTheMusical.Layout SplashTheMusical.Layout.Sugiyama SplashTheMusical.IconPacks SplashTheMusical.Raster"
for id in $expected; do
	if [ ! -f "$packages/$id.$version.nupkg" ]; then
		echo "dotnet pack wrote no $id.$version.nupkg." >&2
		exit 1
	fi
	licence=MIT
	if [ "$id" = SplashTheMusical.IconPacks ]; then
		licence="MIT AND Apache-2.0 AND CC-BY-4.0 AND CC0-1.0"
	fi
	if ! unzip -p "$packages/$id.$version.nupkg" "$id.nuspec" | grep -qF "<license type=\"expression\">$licence</license>"; then
		echo "$id.$version.nupkg does not state the licence $licence." >&2
		exit 1
	fi
done
# The raster package reads the core's internals, so it depends on the core of its own version alone.
if ! unzip -p "$packages/SplashTheMusical.Raster.$version.nupkg" SplashTheMusical.Raster.nuspec | grep -qF "<dependency id=\"SplashTheMusical\" version=\"[$version]\""; then
	echo "SplashTheMusical.Raster.$version.nupkg does not depend on SplashTheMusical [$version] exactly." >&2
	exit 1
fi
# It ships no font: Liberation Sans is under the SIL Open Font License, and the raster package is MIT.
if unzip -Z1 "$packages/SplashTheMusical.Raster.$version.nupkg" | grep -qiE '\.(ttf|otf|woff2?)$'; then
	echo "SplashTheMusical.Raster.$version.nupkg holds a font file." >&2
	exit 1
fi
written=$(cd "$packages" && ls -- *.nupkg | sed "s/\.$version\.nupkg\$//" | sort | tr '\n' ' ')
if [ "$written" != "$(tr ' ' '\n' <<< "$expected" | sort | tr '\n' ' ')" ]; then
	echo "dotnet pack wrote $written, not exactly $expected." >&2
	exit 1
fi

# The files of a package that no build of the sample reads.
for entry in \
	SplashTheMusical:skills/splashthemusical-animate/SKILL.md \
	SplashTheMusical:skills/splashthemusical-figure/SKILL.md; do
	id=${entry%%:*}
	file=${entry#*:}
	listing=$(unzip -Z1 "$packages/$id.$version.nupkg")
	if ! grep -qxF "$file" <<< "$listing"; then
		echo "$id.$version.nupkg has no $file." >&2
		exit 1
	fi
done

mkdir -p "$check"
cat > "$check/nuget.config" <<CONFIG
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <clear />
    <add key="local" value="$root/$packages" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="local"><package pattern="SplashTheMusical*" /></packageSource>
    <packageSource key="nuget.org"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
CONFIG

# Its own packages folder, so a package of the same version restored earlier is not reused.
dotnet publish samples/SplashTheMusical.Sample -warnaserror \
	-p:StmFromPackages=true \
	-p:RestoreConfigFile="$check/nuget.config" \
	-p:RestorePackagesPath="$check/packages" \
	--artifacts-path "$check/build" \
	-o "$check/sample"
"$check/sample/SplashTheMusical.Sample" > /dev/null

ls "$packages"
