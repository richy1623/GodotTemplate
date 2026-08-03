#!/usr/bin/env bash

# Customizes the template's title, bundle identifier, text references, and names
# of files such as the generated .csproj and .sln using Bash built-ins.
set -euo pipefail

# This must be enabled before Bash parses functions containing extglob patterns.
shopt -s extglob

readonly TITLE_PLACEHOLDER='GodotGameTitleReplacement'
readonly BUNDLE_IDENTIFIER_PLACEHOLDER='GodotGameBundleIdentifierReplacement'
readonly SCRIPT_PATH="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)/$(basename -- "${BASH_SOURCE[0]}")"
readonly PROJECT_ROOT="$(cd -- "${1:-$(dirname -- "$SCRIPT_PATH")}" && pwd)"

readonly EXCLUDED_DIRECTORIES=(
  '.git'
  '.godot'
  '.vs'
  'android'
  'build'
  'store'
)

die() {
  printf 'Error: %s\n' "$1" >&2
  exit 1
}

prompt_for_title() {
  local value

  while true; do
    read -r -p 'GodotGameTitleReplacement (game title): ' value
    value="${value##+([[:space:]])}"
    value="${value%%+([[:space:]])}"

    if [[ -z "$value" ]]; then
      printf 'A game title is required.\n' >&2
    elif [[ "$value" == */* || "$value" == *"\\"* ]]; then
      printf 'The game title cannot contain path separators.\n' >&2
    else
      printf '%s' "$value"
      return
    fi
  done
}

prompt_for_bundle_identifier() {
  local value

  while true; do
    read -r -p 'GodotGameBundleIdentifierReplacement (bundle identifier): ' value

    if [[ -z "$value" ]]; then
      printf 'A bundle identifier is required.\n' >&2
    elif [[ ! "$value" =~ ^[A-Za-z0-9][A-Za-z0-9.-]*$ ]]; then
      printf 'Use letters, numbers, periods, and hyphens only; do not include spaces.\n' >&2
    else
      printf '%s' "$value"
      return
    fi
  done
}

is_excluded_path() {
  local path="$1"
  local directory

  for directory in "${EXCLUDED_DIRECTORIES[@]}"; do
    if [[ "$path" == "$PROJECT_ROOT/$directory" || "$path" == "$PROJECT_ROOT/$directory/"* ]]; then
      return 0
    fi
  done

  return 1
}

replace_in_text_files() {
  local path

  while IFS= read -r -d '' path; do
    [[ "$path" == "$SCRIPT_PATH" ]] && continue
    is_excluded_path "$path" && continue

    # grep -Iq treats files containing NUL bytes as binary, protecting assets
    # from accidental modification. Empty files are harmless to skip.
    if [[ -f "$path" ]] && [[ -s "$path" ]] && LC_ALL=C grep -Iq . "$path" \
      && (grep -Fq -- "$TITLE_PLACEHOLDER" "$path" || grep -Fq -- "$BUNDLE_IDENTIFIER_PLACEHOLDER" "$path"); then
      local content
      local updated_content
      local temporary_path

      # Bash can read a text file to EOF while preserving its newlines.
      IFS= read -r -d '' content < "$path" || true
      updated_content="${content//"$TITLE_PLACEHOLDER"/"$GAME_TITLE"}"
      updated_content="${updated_content//"$BUNDLE_IDENTIFIER_PLACEHOLDER"/"$BUNDLE_IDENTIFIER"}"

      temporary_path="${path}.replacement.$$"
      [[ ! -e "$temporary_path" ]] || die "Temporary file already exists: $temporary_path"
      printf '%s' "$updated_content" > "$temporary_path"
      mv -- "$temporary_path" "$path"
      UPDATED_COUNT=$((UPDATED_COUNT + 1))
    fi
  done < <(find "$PROJECT_ROOT" -type f -print0)
}

rename_placeholder_paths() {
  local path
  local directory
  local name
  local replacement_name

  while IFS= read -r -d '' path; do
    [[ "$path" == "$SCRIPT_PATH" ]] && continue
    is_excluded_path "$path" && continue

    name="${path##*/}"
    replacement_name="${name//"$TITLE_PLACEHOLDER"/"$GAME_TITLE"}"
    replacement_name="${replacement_name//"$BUNDLE_IDENTIFIER_PLACEHOLDER"/"$BUNDLE_IDENTIFIER"}"

    if [[ "$replacement_name" != "$name" ]]; then
      directory="${path%/*}"
      mv -- "$path" "$directory/$replacement_name"
      UPDATED_COUNT=$((UPDATED_COUNT + 1))
    fi
  done < <(find "$PROJECT_ROOT" -depth \( -type f -o -type d \) -print0)
}

[[ -d "$PROJECT_ROOT" ]] || die "Project root does not exist: $PROJECT_ROOT"

BUNDLE_IDENTIFIER="$(prompt_for_bundle_identifier)"
GAME_TITLE="$(prompt_for_title)"

UPDATED_COUNT=0
replace_in_text_files
rename_placeholder_paths

printf 'Replacement complete. Updated %d item(s).\n' "$UPDATED_COUNT"
