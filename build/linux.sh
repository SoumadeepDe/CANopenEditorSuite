#!/usr/bin/env bash
set -euo pipefail

# Resolve the portable SDK policy here without changing Windows solution selection.
cd "$(dirname "$0")"
if ! command -v dotnet >/dev/null && [[ -x "$HOME/.dotnet/dotnet" ]]; then
    export DOTNET_ROOT="$HOME/.dotnet"
    export PATH="$DOTNET_ROOT:$PATH"
fi
configuration=${1:-Release}
case "$configuration" in
    Debug|Release) ;;
    *) echo "Usage: $0 [Debug|Release]" >&2; exit 2 ;;
esac
dotnet --version
options=(-c "$configuration" -f net8.0 -p:BuildNet8=true)
for suite in Tests GUITests; do
    project="../$suite/$suite.csproj"
    # Project references build the CLI, GUI2 and shared library first.
    dotnet build "$project" "${options[@]}"
    dotnet test "$project" "${options[@]}" --no-build \
        --results-directory "$PWD/../$suite/bin/$configuration/results" \
        --logger "trx;LogFileName=$suite.trx" --logger "console;verbosity=minimal"
done
