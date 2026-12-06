#!/usr/bin/env bash
# Wyznacza kolejną wersję (Semantic Versioning) na podstawie ostatniego tagu vX.Y.Z
# i wiadomości commitów od tego tagu (Conventional Commits):
#   "BREAKING CHANGE" albo "typ!:"  -> MAJOR   (1.4.2 -> 2.0.0)
#   "feat:"                         -> MINOR   (1.4.2 -> 1.5.0)
#   pozostałe (fix:, ci:, docs: ...) -> PATCH   (1.4.2 -> 1.4.3)
# Brak tagów -> pierwsza wersja 1.0.0.
set -euo pipefail

last_tag=$(git describe --tags --abbrev=0 --match 'v[0-9]*.[0-9]*.[0-9]*' 2>/dev/null || true)

if [[ -z "$last_tag" ]]; then
  next="1.0.0"
  bump="pierwsze wydanie"
else
  IFS=. read -r major minor patch <<< "${last_tag#v}"
  messages=$(git log --format=%B "${last_tag}..HEAD")

  if grep -qE '^BREAKING CHANGE|^[a-z]+(\([^)]*\))?!:' <<< "$messages"; then
    next="$((major + 1)).0.0";            bump="major"
  elif grep -qE '^feat(\([^)]*\))?:' <<< "$messages"; then
    next="${major}.$((minor + 1)).0";     bump="minor"
  else
    next="${major}.${minor}.$((patch + 1))"; bump="patch"
  fi
fi

echo "Poprzedni tag: ${last_tag:-brak} | zmiana: ${bump} | nowa wersja: ${next}" >&2
echo "$next"
