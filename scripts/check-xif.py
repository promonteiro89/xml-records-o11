#!/usr/bin/env python3
"""Validate an OutSystems Integration Studio .xif package against the repository.

Checks performed (unless --extract-dll is used alone):
  (a) Every .cs, .csproj and .sln resource under \\Source\\NET\\ in the .xif is
      byte-identical to the file in the repository (no line-ending normalization),
      and every tracked source file in XmlRecords/Source/NET is in the .xif.
  (b) Exactly one resource has CompileAction="Binaries": OutSystems.NssXmlRecords.dll.
  (c) Extension attributes ActivationCode="" and Valid="Yes".
  (d) Embedded DLL freshness: LastModified is not older than the newest embedded
      .cs resource, Interface.cs action/parameter names appear in the DLL metadata,
      AssemblyInfo.cs AssemblyFileVersion matches the DLL version resource (when
      present), and every --dll-strings value appears in the DLL as UTF-16LE.
  (e) With --version X.Y.Z: CHANGELOG.md's top entry is "## X.Y.Z" (with optional
      date/suffix) and the DLL's AssemblyFileVersion equals X.Y.Z(.0) if readable.

Also supports --extract-dll PATH to write the embedded OutSystems.NssXmlRecords.dll
to disk (e.g. for TARGET=xif tests/run-tests.sh).
"""

import argparse
import base64
import datetime
import os
import re
import struct
import sys
import xml.etree.ElementTree as ET
import zlib
from pathlib import Path

SOURCE_EXTS = (".cs", ".csproj", ".sln")
IGNORED_REPO_DIRS = {"bin", "obj", "packages"}
TARGET_DLL_NAME = "OutSystems.NssXmlRecords.dll"
TARGET_DLL_PATH = "\\source\\net\\bin\\"


def parse_timestamp(value):
    if not value:
        return None
    text = value.strip()
    for fmt in ("%Y-%m-%d %H:%M:%S", "%Y-%m-%dT%H:%M:%S", "%Y-%m-%d %H:%M:%S.%f"):
        try:
            return datetime.datetime.strptime(text, fmt)
        except ValueError:
            pass
    try:
        return datetime.datetime.fromisoformat(text.replace("Z", "+00:00")).replace(tzinfo=None)
    except ValueError:
        return None


def normalize_version(version):
    parts = version.strip().split(".")
    if len(parts) == 3 and all(p.isdigit() for p in parts):
        return ".".join(parts) + ".0"
    return version.strip()


def read_pe_file_version(dll_bytes):
    """Read FileVersion from the PE .rsrc VS_FIXEDFILEINFO (fallback: StringFileInfo)."""
    if len(dll_bytes) < 0x40 or dll_bytes[:2] != b"MZ":
        return None
    pe_off = struct.unpack_from("<I", dll_bytes, 0x3C)[0]
    if pe_off + 24 > len(dll_bytes) or dll_bytes[pe_off:pe_off + 4] != b"PE\x00\x00":
        return None
    _, num_sections = struct.unpack_from("<HH", dll_bytes, pe_off + 4)
    opt_size = struct.unpack_from("<H", dll_bytes, pe_off + 20)[0]
    sec_off = pe_off + 24 + opt_size

    rsrc_slices = []
    for i in range(num_sections):
        off = sec_off + i * 40
        if off + 40 > len(dll_bytes):
            break
        name = dll_bytes[off:off + 8].rstrip(b"\x00")
        _, _, raw_size, raw_ptr = struct.unpack_from("<IIII", dll_bytes, off + 8)
        if name == b".rsrc" and raw_ptr + raw_size <= len(dll_bytes):
            rsrc_slices.append(dll_bytes[raw_ptr:raw_ptr + raw_size])

    for buf in rsrc_slices:
        # VS_FIXEDFILEINFO signature 0xFEEF04BD (little-endian)
        idx = buf.find(b"\xbd\x04\xef\xfe")
        if idx != -1 and idx + 16 <= len(buf):
            sig, _, fv_ms, fv_ls = struct.unpack_from("<IIII", buf, idx)
            if sig == 0xFEEF04BD:
                return "{}.{}.{}.{}".format(
                    fv_ms >> 16, fv_ms & 0xFFFF, fv_ls >> 16, fv_ls & 0xFFFF
                )

        # Fallback: UTF-16LE StringFileInfo "FileVersion\0" followed by aligned value
        key = "FileVersion\0".encode("utf-16-le")
        kidx = buf.find(key)
        if kidx != -1:
            pos = kidx + len(key)
            # Align to 4-byte boundary (skipping padding nulls)
            while pos + 2 <= len(buf) and buf[pos:pos + 2] == b"\x00\x00":
                pos += 2
            end = pos
            while end + 2 <= len(buf) and buf[end:end + 2] != b"\x00\x00":
                end += 2
            if end > pos:
                try:
                    val = buf[pos:end].decode("utf-16-le").strip()
                    if val:
                        return val
                except UnicodeDecodeError:
                    pass
    return None


def extract_interface_symbols(interface_bytes):
    """Extract Mss* method names and ss* parameter names from Interface.cs."""
    text = interface_bytes.decode("utf-8-sig", errors="replace")
    # Strip single-line and block comments so XML doc comments aren't parsed
    text = re.sub(r"/\*.*?\*/", "", text, flags=re.S)
    text = re.sub(r"//.*", "", text)
    symbols = []
    for match in re.finditer(r"\b(Mss[A-Za-z0-9_]+)\s*\(([^)]*)\)\s*;", text):
        method_name = match.group(1)
        params_str = match.group(2)
        symbols.append(method_name)
        for param in params_str.split(","):
            tokens = param.strip().split()
            if tokens:
                pname = tokens[-1]
                if pname.startswith("ss"):
                    symbols.append(pname)
    return symbols


def extract_assembly_file_version(assembly_info_bytes):
    """Extract [assembly: AssemblyFileVersion("...")] from AssemblyInfo.cs."""
    text = assembly_info_bytes.decode("utf-8-sig", errors="replace")
    text = re.sub(r"/\*.*?\*/", "", text, flags=re.S)
    text = re.sub(r"//.*", "", text)
    m = re.search(r'\[\s*assembly\s*:\s*AssemblyFileVersion\s*\(\s*"([^"]+)"\s*\)\s*\]', text)
    return m.group(1).strip() if m else None


def load_xif(xif_path):
    try:
        raw = Path(xif_path).read_bytes()
    except OSError as exc:
        raise RuntimeError(f"cannot read {xif_path}: {exc}") from exc
    try:
        xml_bytes = zlib.decompress(raw)
    except zlib.error as exc:
        raise RuntimeError(f"cannot decompress {xif_path} (expected zlib stream): {exc}") from exc
    try:
        root = ET.fromstring(xml_bytes)
    except ET.ParseError as exc:
        raise RuntimeError(f"invalid XML inside {xif_path}: {exc}") from exc

    if root.tag != "Extension":
        raise RuntimeError(f"unexpected root element <{root.tag}> in {xif_path}, expected <Extension>")

    resources_el = root.find("Resources")
    if resources_el is None:
        raise RuntimeError(f"missing <Resources> element in {xif_path}")

    resources = []
    for res in resources_el.findall("Resource"):
        data_el = res.find("Data")
        data_text = data_el.text.strip() if (data_el is not None and data_el.text) else ""
        try:
            data = base64.b64decode(data_text) if data_text else b""
        except Exception as exc:
            raise RuntimeError(
                f"invalid base64 data for resource {res.get('Path', '')}{res.get('Filename', '')}: {exc}"
            ) from exc
        resources.append({
            "filename": res.get("Filename", ""),
            "path": res.get("Path", ""),
            "compile_action": res.get("CompileAction", ""),
            "last_modified": res.get("LastModified", ""),
            "data": data,
        })
    return root, resources


def find_target_dll(resources):
    exact = [
        r for r in resources
        if r["filename"].lower() == TARGET_DLL_NAME.lower()
        and r["path"].lower() == TARGET_DLL_PATH
    ]
    if exact:
        return exact[0]
    fallback = [r for r in resources if r["filename"].lower() == TARGET_DLL_NAME.lower()]
    return fallback[0] if fallback else None


def check_sources(resources, repo_root):
    failures = []
    net_root = repo_root / "XmlRecords" / "Source" / "NET"
    if not net_root.is_dir():
        return [f"repository source folder not found: {net_root}"]

    xif_sources = {}
    for r in resources:
        path_norm = r["path"].replace("/", "\\")
        if not path_norm.lower().startswith("\\source\\net\\"):
            continue
        if not r["filename"].lower().endswith(SOURCE_EXTS):
            continue
        rel_sub = path_norm[len("\\source\\net\\"):].strip("\\")
        rel_key = f"{rel_sub.replace(chr(92), '/')}/{r['filename']}" if rel_sub else r["filename"]
        xif_sources[rel_key.lower()] = (rel_key, r)

        repo_file = net_root / rel_key
        xif_display = f"{r['path']}{r['filename']}"
        if not repo_file.is_file():
            failures.append(f"extra in .xif (missing in repo): {xif_display}")
            continue
        repo_bytes = repo_file.read_bytes()
        if r["data"] != repo_bytes:
            note = ""
            if r["data"].replace(b"\r\n", b"\n") == repo_bytes.replace(b"\r\n", b"\n"):
                note = "; line endings differ"
            failures.append(
                f"differs from repo: {xif_display} "
                f"(.xif {len(r['data'])} bytes vs repo {len(repo_bytes)} bytes{note})"
            )

    # Reverse check: ensure every repo source file is embedded in the .xif
    for dirpath, dirnames, filenames in os.walk(net_root):
        dirnames[:] = [d for d in sorted(dirnames) if d.lower() not in IGNORED_REPO_DIRS]
        for fname in sorted(filenames):
            if fname.startswith("%Name%"):
                continue
            if not fname.lower().endswith(SOURCE_EXTS):
                continue
            full = Path(dirpath) / fname
            rel_key = full.relative_to(net_root).as_posix()
            if rel_key.lower() not in xif_sources:
                failures.append(f"missing in .xif (present in repo): XmlRecords/Source/NET/{rel_key}")

    return failures


def check_binaries(resources):
    binaries = [r for r in resources if r["compile_action"] == "Binaries"]
    if (
        len(binaries) == 1
        and binaries[0]["filename"] == TARGET_DLL_NAME
        and binaries[0]["path"].lower() == TARGET_DLL_PATH
    ):
        return []

    if not binaries:
        return [f'no CompileAction="Binaries" resource found (expected {TARGET_DLL_NAME})']

    listed = ", ".join(
        f"{r['path']}{r['filename']} ({len(r['data'])} bytes)" for r in binaries
    )
    unexpected = [
        f"{r['path']}{r['filename']}"
        for r in binaries
        if not (r["filename"] == TARGET_DLL_NAME and r["path"].lower() == TARGET_DLL_PATH)
    ]
    msg = f'expected exactly 1 CompileAction="Binaries" resource ({TARGET_DLL_NAME}), found {len(binaries)}: {listed}'
    if unexpected:
        msg += f" [unexpected: {', '.join(unexpected)}]"
    return [msg]


def check_extension_attrs(root):
    failures = []
    activation_code = root.get("ActivationCode")
    if activation_code:
        failures.append(
            f'ActivationCode is non-empty ({activation_code!r}); the .xif is IP-protected'
        )
    valid = root.get("Valid")
    if valid != "Yes":
        failures.append(f'Extension Valid is {valid!r}, expected "Yes"')
    return failures


def check_dll(resources, dll_strings):
    failures = []
    notes = []
    dll_res = find_target_dll(resources)
    if dll_res is None:
        return [f"embedded {TARGET_DLL_NAME} resource not found in .xif"], notes
    if not dll_res["data"]:
        return [f"embedded {TARGET_DLL_NAME} resource is empty"], notes

    dll_bytes = dll_res["data"]
    dll_ts = parse_timestamp(dll_res["last_modified"])
    if dll_ts is None:
        failures.append(
            f"cannot parse LastModified of {TARGET_DLL_NAME}: {dll_res['last_modified']!r}"
        )

    newest_cs = None
    interface_res = None
    assembly_info_res = None
    for r in resources:
        path_norm = r["path"].replace("/", "\\").lower()
        if not path_norm.startswith("\\source\\net\\"):
            continue
        if r["filename"].lower().endswith(".cs"):
            ts = parse_timestamp(r["last_modified"])
            if ts is not None and (newest_cs is None or ts > newest_cs[0]):
                newest_cs = (ts, r["last_modified"], f"{r['path']}{r['filename']}")
        if path_norm == "\\source\\net\\" and r["filename"].lower() == "interface.cs":
            interface_res = r
        if path_norm == "\\source\\net\\" and r["filename"].lower() == "assemblyinfo.cs":
            assembly_info_res = r

    if dll_ts is not None and newest_cs is not None and dll_ts < newest_cs[0]:
        failures.append(
            f"embedded DLL LastModified ({dll_res['last_modified']}) is older than "
            f"newest .cs resource {newest_cs[2]} ({newest_cs[1]})"
        )

    if interface_res is not None:
        symbols = extract_interface_symbols(interface_res["data"])
        missing_syms = [
            sym for sym in symbols
            if (b"\x00" + sym.encode("utf-8") + b"\x00") not in dll_bytes
        ]
        if missing_syms:
            failures.append(
                "embedded DLL appears stale: Interface.cs symbol(s) missing from DLL metadata: "
                + ", ".join(missing_syms)
            )

    if assembly_info_res is not None:
        src_fv = extract_assembly_file_version(assembly_info_res["data"])
        dll_fv = read_pe_file_version(dll_bytes)
        if src_fv and dll_fv and normalize_version(src_fv) != normalize_version(dll_fv):
            failures.append(
                f"embedded DLL FileVersion ({dll_fv}) does not match "
                f"AssemblyInfo.cs AssemblyFileVersion ({src_fv})"
            )

    for s in dll_strings:
        if s.encode("utf-16-le") not in dll_bytes:
            failures.append(f"embedded DLL does not contain UTF-16LE user string {s!r}")

    return failures, notes


def check_version(resources, repo_root, version):
    failures = []
    notes = []

    changelog = repo_root / "CHANGELOG.md"
    if not changelog.is_file():
        failures.append(f"CHANGELOG.md not found at {changelog}")
    else:
        top_heading = None
        for line in changelog.read_text(encoding="utf-8").splitlines():
            if line.startswith("## "):
                top_heading = line.strip()
                break
        if top_heading is None:
            failures.append("CHANGELOG.md has no '## ' release heading")
        elif not re.match(r"^##\s+" + re.escape(version) + r"(?:\s|$)", top_heading):
            failures.append(
                f"CHANGELOG.md top entry is {top_heading!r}, expected '## {version}'"
            )

    dll_res = find_target_dll(resources)
    if dll_res is None or not dll_res["data"]:
        failures.append(f"cannot check AssemblyFileVersion: embedded {TARGET_DLL_NAME} not found")
    else:
        dll_fv = read_pe_file_version(dll_res["data"])
        if dll_fv is None:
            notes.append("could not read AssemblyFileVersion from embedded DLL version resource")
        elif normalize_version(dll_fv) != normalize_version(version):
            failures.append(
                f"embedded DLL AssemblyFileVersion is {dll_fv!r}, expected {version!r} (or {version}.0)"
            )

    return failures, notes


def main(argv=None):
    default_repo_root = Path(__file__).resolve().parent.parent
    parser = argparse.ArgumentParser(
        description="Validate an OutSystems XmlRecords .xif package against the repository."
    )
    parser.add_argument(
        "xif",
        nargs="?",
        default="XmlRecords.xif",
        help="Path to the .xif file (default: XmlRecords.xif)",
    )
    parser.add_argument(
        "--repo-root",
        default=str(default_repo_root),
        help="Repository root directory (default: parent of scripts/)",
    )
    parser.add_argument(
        "--dll-strings",
        action="append",
        nargs="+",
        default=[],
        metavar="STR",
        help="Require each string to appear in the embedded DLL (UTF-16LE)",
    )
    parser.add_argument(
        "--version",
        help="Expected release version X.Y.Z (checked against CHANGELOG.md and DLL AssemblyFileVersion)",
    )
    parser.add_argument(
        "--extract-dll",
        metavar="PATH",
        help="Write the embedded OutSystems.NssXmlRecords.dll to PATH",
    )
    parser.add_argument(
        "--check",
        action="store_true",
        help="Run package validation checks even when --extract-dll is given",
    )
    args = parser.parse_args(argv)

    try:
        root, resources = load_xif(args.xif)
    except RuntimeError as exc:
        print(f"ERROR: {exc}", file=sys.stderr)
        return 2

    dll_strings = [s for group in args.dll_strings for s in group]

    if args.extract_dll:
        dll_res = find_target_dll(resources)
        if dll_res is None or not dll_res["data"]:
            print(f"ERROR: {TARGET_DLL_NAME} not found inside {args.xif}", file=sys.stderr)
            return 2
        out_path = Path(args.extract_dll)
        if out_path.parent:
            out_path.parent.mkdir(parents=True, exist_ok=True)
        out_path.write_bytes(dll_res["data"])
        run_checks = args.check or bool(args.version) or bool(dll_strings)
        if not run_checks:
            return 0

    repo_root = Path(args.repo_root).resolve()
    checks = []

    checks.append(("sources", check_sources(resources, repo_root), []))
    checks.append(("binaries", check_binaries(resources), []))
    checks.append(("attributes", check_extension_attrs(root), []))
    dll_fail, dll_notes = check_dll(resources, dll_strings)
    checks.append(("dll", dll_fail, dll_notes))
    if args.version:
        ver_fail, ver_notes = check_version(resources, repo_root, args.version)
        checks.append(("version", ver_fail, ver_notes))

    total_failures = 0
    for name, failures, notes in checks:
        if failures:
            total_failures += len(failures)
            print(f"FAIL  {name}")
            for msg in failures:
                print(f"      - {msg}")
        else:
            print(f"PASS  {name}")
        for note in notes:
            print(f"      note: {note}")

    if total_failures:
        print(f"\ncheck-xif: FAILED ({total_failures} issue(s))", file=sys.stderr)
        return 1

    print("\ncheck-xif: OK")
    return 0


if __name__ == "__main__":
    sys.exit(main())
