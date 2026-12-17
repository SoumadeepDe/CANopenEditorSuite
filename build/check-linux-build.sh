#!/usr/bin/env bash
# Exercise source archive, Git checkout and incremental code generation behavior.
set -euo pipefail
cd "$(dirname "$0")"
if ! command -v dotnet >/dev/null && [[ -x "$HOME/.dotnet/dotnet" ]]; then
    export DOTNET_ROOT="$HOME/.dotnet"
    export PATH="$DOTNET_ROOT:$PATH"
fi
project=libEDSsharp/libEDSsharp.csproj
temporary=$(mktemp -d)
trap 'rm -rf -- "$temporary"' EXIT

version() {
    dotnet msbuild "$1/$project" -target:AssignInformationalVersion \
        -property:TargetFramework=net8.0 -getProperty:InformationalVersion
}

mkdir -p "$temporary/archive/libEDSsharp"
cp "../$project" "$temporary/archive/$project"
[[ $(version "$temporary/archive") == "1.0.0-archive" ]]

# All fixtures are private to the temporary directory. No commits are created.
git clone -q --no-local --depth 1 --no-tags .. "$temporary/no tags"
cp "../$project" "$temporary/no tags/$project"
expected=$(git -C "$temporary/no tags" describe --tags --always --long --dirty)
[[ $(version "$temporary/no tags") == "$expected" ]]
git -C "$temporary/no tags" tag build-check
expected=$(git -C "$temporary/no tags" describe --tags --long --dirty)
[[ $(version "$temporary/no tags") == "$expected" ]]

configuration=${1:-Release}
generated="../libEDSsharp/obj/$configuration/net8.0/CanOpen.cs"
[[ -s "$generated" ]]
before=$(stat -c %y "$generated")
dotnet build "../$project" -c "$configuration" -f net8.0 -p:BuildNet8=true --no-restore
[[ $(stat -c %y "$generated") == "$before" ]]
echo "Archive, untagged, tagged and incremental build checks passed."
