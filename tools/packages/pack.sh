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

# The packages release.yml publishes, each with its licence expression. SplashTheMusical.ReindeerRenderingKernel is under ELK's licence,
# as docs/layered-layout/elk-port.md says, and the others are MIT.
version=$(dotnet msbuild src/SplashTheMusical/SplashTheMusical.csproj -getProperty:Version)
for entry in \
	"SplashTheMusical:MIT" \
	"SplashTheMusical.Layout:MIT" \
	"SplashTheMusical.Common:MIT" \
	"SplashTheMusical.Layout.Sugiyama:MIT" \
	"SplashTheMusical.ReindeerRenderingKernel:EPL-2.0 OR GPL-3.0-or-later"; do
	id=${entry%%:*}
	licence=${entry#*:}
	if [ ! -f "$packages/$id.$version.nupkg" ]; then
		echo "dotnet pack wrote no $id.$version.nupkg." >&2
		exit 1
	fi
	if ! unzip -p "$packages/$id.$version.nupkg" "$id.nuspec" | grep -qF "<license type=\"expression\">$licence</license>"; then
		echo "$id.$version.nupkg does not state the licence $licence." >&2
		exit 1
	fi
done

# The files of a package that no build of the sample reads.
for entry in \
	SplashTheMusical:skills/splashthemusical-animate/SKILL.md \
	SplashTheMusical.ReindeerRenderingKernel:LICENSE.md \
	SplashTheMusical.ReindeerRenderingKernel:NOTICE.md; do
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
