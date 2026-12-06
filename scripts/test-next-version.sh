#!/usr/bin/env bash
# Testy skryptu next-version.sh na sztucznych historiach commitów (uruchamiane w CI).
set -euo pipefail
script="$(cd "$(dirname "$0")" && pwd)/next-version.sh"
repo=$(mktemp -d)
trap 'rm -rf "$repo"' EXIT
cd "$repo"
git init -q
git config user.email ci@example.com
git config user.name ci

commit() { git commit -q --allow-empty -m "$1"; }
expect() {
  local actual
  actual=$(bash "$script" 2>/dev/null)
  if [[ "$actual" == "$1" ]]; then echo "OK   $2 -> $actual"; else echo "FAIL $2: oczekiwano $1, jest $actual"; exit 1; fi
}

commit "init";                    expect 1.0.0 "brak tagów"
git tag v1.4.2
commit "fix: poprawka";           expect 1.4.3 "fix"
commit "feat: nowa funkcja";      expect 1.5.0 "feat"
commit "feat!: zmiana API";       expect 2.0.0 "feat!"
git tag v2.0.0
commit "ci: zmiana pipeline'u";   expect 2.0.1 "ci"
commit "docs: opis

BREAKING CHANGE: usunięto endpoint"; expect 3.0.0 "BREAKING CHANGE w treści"
