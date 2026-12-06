#!/bin/sh
# Packs the three OutSystems platform assemblies the tests build against into a tar.gz and encrypts it
# with a passphrase (GnuPG, AES256), so CI can use them without publishing them in plain form:
#   OutSystems.HubEdition.RuntimePlatform.dll, OutSystems.RuntimeCommon.dll,
#   OutSystems.HubEdition.DatabaseAbstractionLayer.dll
# scripts/decrypt-platform-dlls.sh is the reverse; .github/workflows/tests.yml runs it.
#
#   PLATFORM_DLLS_PASSPHRASE  the passphrase (required; the same value as the PLATFORM_DLLS_PASSPHRASE
#                             Actions secret). Read from the environment only, never from an argument.
#   OS_PLATFORM_BIN           folder with the three DLLs (default: XmlRecords/Source/NET/Bin)
#
# Usage: PLATFORM_DLLS_PASSPHRASE=... scripts/encrypt-platform-dlls.sh [output]
#        output defaults to tests/lib/platform-dlls.tar.gz.gpg
set -eu

ROOT=$(cd "$(dirname "$0")/.." && pwd)
BIN=${OS_PLATFORM_BIN:-$ROOT/XmlRecords/Source/NET/Bin}
OUTPUT=${1:-$ROOT/tests/lib/platform-dlls.tar.gz.gpg}
DLLS="OutSystems.HubEdition.RuntimePlatform.dll OutSystems.RuntimeCommon.dll OutSystems.HubEdition.DatabaseAbstractionLayer.dll"

if [ -z "${PLATFORM_DLLS_PASSPHRASE:-}" ]; then
  echo "PLATFORM_DLLS_PASSPHRASE is not set" >&2
  exit 2
fi
command -v gpg >/dev/null 2>&1 || { echo "gpg not found" >&2; exit 2; }
for f in $DLLS; do
  [ -f "$BIN/$f" ] || { echo "missing $BIN/$f (set OS_PLATFORM_BIN)" >&2; exit 2; }
done

sha256() {
  if command -v sha256sum >/dev/null 2>&1; then sha256sum "$1" | cut -d' ' -f1
  else shasum -a 256 "$1" | cut -d' ' -f1; fi
}

echo "Packing from $BIN:"
for f in $DLLS; do
  echo "  $(sha256 "$BIN/$f")  $f"
done

TMP=$(mktemp -d)
trap 'rm -rf "$TMP"' EXIT INT TERM
# only these three files, no directory entries, no extended attributes (macOS tar adds ._ files otherwise)
# shellcheck disable=SC2086
COPYFILE_DISABLE=1 tar -czf "$TMP/platform-dlls.tar.gz" -C "$BIN" $DLLS

mkdir -p "$(dirname "$OUTPUT")"
rm -f "$OUTPUT"
printf '%s' "$PLATFORM_DLLS_PASSPHRASE" | gpg --quiet --batch --yes --pinentry-mode loopback --passphrase-fd 0 \
  --symmetric --cipher-algo AES256 --output "$OUTPUT" "$TMP/platform-dlls.tar.gz"

echo "Wrote $OUTPUT ($(sha256 "$OUTPUT"))"
