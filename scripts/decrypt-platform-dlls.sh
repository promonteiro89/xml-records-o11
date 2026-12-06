#!/bin/sh
# Decrypts tests/lib/platform-dlls.tar.gz.gpg (written by scripts/encrypt-platform-dlls.sh) and unpacks the
# three OutSystems platform assemblies into a folder. tests/run-tests.sh and tests/run-tests.ps1 use
# tests/lib when the DLLs are there. CI (.github/workflows/tests.yml) runs this before the tests.
#
#   PLATFORM_DLLS_PASSPHRASE  the passphrase (required; in CI the PLATFORM_DLLS_PASSPHRASE Actions secret)
#   PLATFORM_DLLS_ARCHIVE     encrypted archive (default: tests/lib/platform-dlls.tar.gz.gpg)
#
# Usage: PLATFORM_DLLS_PASSPHRASE=... scripts/decrypt-platform-dlls.sh [destination]
#        destination defaults to tests/lib
set -eu

ROOT=$(cd "$(dirname "$0")/.." && pwd)
ARCHIVE=${PLATFORM_DLLS_ARCHIVE:-$ROOT/tests/lib/platform-dlls.tar.gz.gpg}
DEST=${1:-$ROOT/tests/lib}
DLLS="OutSystems.HubEdition.RuntimePlatform.dll OutSystems.RuntimeCommon.dll OutSystems.HubEdition.DatabaseAbstractionLayer.dll"

if [ -z "${PLATFORM_DLLS_PASSPHRASE:-}" ]; then
  echo "PLATFORM_DLLS_PASSPHRASE is not set (in CI: the PLATFORM_DLLS_PASSPHRASE Actions secret)" >&2
  exit 2
fi
[ -f "$ARCHIVE" ] || { echo "missing $ARCHIVE (create it with scripts/encrypt-platform-dlls.sh)" >&2; exit 2; }
command -v gpg >/dev/null 2>&1 || { echo "gpg not found" >&2; exit 2; }

TMP=$(mktemp -d)
trap 'rm -rf "$TMP"' EXIT INT TERM

printf '%s' "$PLATFORM_DLLS_PASSPHRASE" | gpg --quiet --batch --yes --pinentry-mode loopback --passphrase-fd 0 \
  --decrypt --output "$TMP/platform-dlls.tar.gz" "$ARCHIVE" \
  || { echo "failed to decrypt $ARCHIVE (wrong passphrase?)" >&2; exit 1; }

mkdir -p "$DEST"
# extract only the expected members; run from the destination so Windows drive letters never reach tar
# shellcheck disable=SC2086
(cd "$DEST" && tar -xzf "$TMP/platform-dlls.tar.gz" $DLLS) || { echo "failed to unpack the DLLs" >&2; exit 1; }

sha256() {
  if command -v sha256sum >/dev/null 2>&1; then sha256sum "$1" | cut -d' ' -f1
  else shasum -a 256 "$1" | cut -d' ' -f1; fi
}
echo "Unpacked into $DEST:"
for f in $DLLS; do
  [ -f "$DEST/$f" ] || { echo "missing $f in the archive" >&2; exit 1; }
  echo "  $(sha256 "$DEST/$f")  $f"
done
