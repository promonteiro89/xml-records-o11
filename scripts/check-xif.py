#!/usr/bin/env python3
"""Validate an OutSystems Integration Studio .xif package against the repository.

Checks performed (unless --extract-dll is used alone):
  (a) Every .cs, .csproj and .sln resource under \\Source\\NET\\ in the .xif is
      byte-identical to the file in the repository (no line-ending normalization),
      and every source file in XmlRecords/Source/NET is in the .xif.
  (b) Exactly one resource has CompileAction="Binaries": OutSystems.NssXmlRecords.dll.
  (c) Extension attributes ActivationCode="" and Valid="Yes".
  (d) Embedded DLL checks: LastModified is not older than the newest embedded
      .cs resource, Interface.cs action/parameter names appear in the DLL
      metadata, AssemblyInfo.cs AssemblyFileVersion (and AssemblyInformationalVersion,
      when present) match the DLL version resource, every --dll-strings value
      appears in the DLL as UTF-16LE, and with --compare-dll PATH the embedded
      DLL's #US user-string literals and metadata type/method/field names match
      a DLL compiled from the repository sources.
  (e) With --version X.Y.Z: CHANGELOG.md's top entry is "## X.Y.Z (YYYY-MM-DD)"
      with a valid date, and AssemblyInfo.cs and the embedded DLL's
      AssemblyFileVersion (and AssemblyInformationalVersion, if present) match
      X.Y.Z or X.Y.Z.0.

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


def version_matches(actual, expected):
    """Compare version strings, treating X.Y.Z and X.Y.Z.0 as equivalent."""
    a = actual.strip()
    e = expected.strip()
    return a == e or normalize_version(a) == normalize_version(e)


def _iter_rsrc_sections(dll_bytes):
    if len(dll_bytes) < 0x40 or dll_bytes[:2] != b"MZ":
        return []
    pe_off = struct.unpack_from("<I", dll_bytes, 0x3C)[0]
    if pe_off + 24 > len(dll_bytes) or dll_bytes[pe_off:pe_off + 4] != b"PE\x00\x00":
        return []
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
    return rsrc_slices


def read_pe_string_file_info(dll_bytes, key_name):
    """Read a UTF-16LE StringFileInfo entry (e.g. FileVersion, ProductVersion) from PE .rsrc."""
    key = (key_name + "\0").encode("utf-16-le")
    for buf in _iter_rsrc_sections(dll_bytes):
        kidx = buf.find(key)
        if kidx != -1:
            pos = kidx + len(key)
            # Align past UTF-16LE padding nulls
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


def read_pe_file_version(dll_bytes):
    """Read FileVersion from the PE .rsrc VS_FIXEDFILEINFO (fallback: StringFileInfo)."""
    for buf in _iter_rsrc_sections(dll_bytes):
        # VS_FIXEDFILEINFO signature 0xFEEF04BD (little-endian)
        idx = buf.find(b"\xbd\x04\xef\xfe")
        if idx != -1 and idx + 16 <= len(buf):
            sig, _, fv_ms, fv_ls = struct.unpack_from("<IIII", buf, idx)
            if sig == 0xFEEF04BD:
                return "{}.{}.{}.{}".format(
                    fv_ms >> 16, fv_ms & 0xFFFF, fv_ls >> 16, fv_ls & 0xFFFF
                )
    return read_pe_string_file_info(dll_bytes, "FileVersion")


def _rva_to_offset(dll_bytes, rva):
    if len(dll_bytes) < 0x40 or dll_bytes[:2] != b"MZ":
        return None
    pe_off = struct.unpack_from("<I", dll_bytes, 0x3C)[0]
    if pe_off + 24 > len(dll_bytes) or dll_bytes[pe_off:pe_off + 4] != b"PE\x00\x00":
        return None
    _, num_sections = struct.unpack_from("<HH", dll_bytes, pe_off + 4)
    opt_size = struct.unpack_from("<H", dll_bytes, pe_off + 20)[0]
    sec_off = pe_off + 24 + opt_size
    for i in range(num_sections):
        off = sec_off + i * 40
        if off + 40 > len(dll_bytes):
            break
        vs, va, rs, rp = struct.unpack_from("<IIII", dll_bytes, off + 8)
        span = max(vs, rs)
        if va <= rva < va + span:
            file_off = rva - va + rp
            return file_off if file_off < len(dll_bytes) else None
    return None


def parse_cli_streams(dll_bytes):
    """Parse .NET CLI metadata streams (#~, #Strings, #US, etc.) from a PE DLL."""
    if len(dll_bytes) < 0x40 or dll_bytes[:2] != b"MZ":
        return None
    pe_off = struct.unpack_from("<I", dll_bytes, 0x3C)[0]
    if pe_off + 26 > len(dll_bytes) or dll_bytes[pe_off:pe_off + 4] != b"PE\x00\x00":
        return None
    magic = struct.unpack_from("<H", dll_bytes, pe_off + 24)[0]
    if magic == 0x10B:  # PE32
        dd_off = pe_off + 24 + 96
    elif magic == 0x20B:  # PE32+
        dd_off = pe_off + 24 + 112
    else:
        return None
    if dd_off + 15 * 8 > len(dll_bytes):
        return None

    cli_rva, cli_size = struct.unpack_from("<II", dll_bytes, dd_off + 14 * 8)
    if not cli_rva or cli_size < 16:
        return None
    cli_off = _rva_to_offset(dll_bytes, cli_rva)
    if cli_off is None or cli_off + 16 > len(dll_bytes):
        return None

    md_rva, md_size = struct.unpack_from("<II", dll_bytes, cli_off + 8)
    if not md_rva or not md_size:
        return None
    md_off = _rva_to_offset(dll_bytes, md_rva)
    if md_off is None or md_off + 16 > len(dll_bytes):
        return None
    if dll_bytes[md_off:md_off + 4] != b"BSJB":
        return None

    ver_len = struct.unpack_from("<I", dll_bytes, md_off + 12)[0]
    pos = md_off + 16 + ver_len + 2  # skip Flags (2 bytes)
    if pos + 2 > len(dll_bytes):
        return None
    num_streams = struct.unpack_from("<H", dll_bytes, pos)[0]
    pos += 2

    streams = {}
    for _ in range(num_streams):
        if pos + 8 > len(dll_bytes):
            break
        s_off, s_size = struct.unpack_from("<II", dll_bytes, pos)
        pos += 8
        name_start = pos
        nul = dll_bytes.find(b"\x00", name_start)
        if nul == -1:
            break
        name = dll_bytes[name_start:nul].decode("ascii", errors="replace")
        name_len = (nul - name_start) + 1
        pos = name_start + ((name_len + 3) & ~3)
        start = md_off + s_off
        end = start + s_size
        if end <= len(dll_bytes):
            streams[name] = dll_bytes[start:end]
    return streams


def parse_us_heap(us_bytes):
    """Parse UTF-16LE user string literals from the #US metadata heap."""
    strings = set()
    if not us_bytes or len(us_bytes) < 2:
        return strings
    i = 1  # byte 0 is always 0x00
    n_bytes = len(us_bytes)
    while i < n_bytes:
        b0 = us_bytes[i]
        if (b0 & 0x80) == 0:
            length = b0
            i += 1
        elif (b0 & 0xC0) == 0x80:
            if i + 1 >= n_bytes:
                break
            length = ((b0 & 0x3F) << 8) | us_bytes[i + 1]
            i += 2
        elif (b0 & 0xE0) == 0xC0:
            if i + 3 >= n_bytes:
                break
            length = (
                ((b0 & 0x1F) << 24)
                | (us_bytes[i + 1] << 16)
                | (us_bytes[i + 2] << 8)
                | us_bytes[i + 3]
            )
            i += 4
        else:
            break
        if i + length > n_bytes:
            break
        if length > 0:
            # Final byte of each #US entry is the 1-byte terminal flag
            raw = us_bytes[i:i + length - 1]
            if len(raw) % 2 == 0:
                strings.add(raw.decode("utf-16-le", errors="replace"))
        i += length
    return strings


def _read_strings_heap_at(strings_bytes, idx):
    if idx < 0 or idx >= len(strings_bytes):
        return ""
    nul = strings_bytes.find(b"\x00", idx)
    if nul == -1:
        nul = len(strings_bytes)
    return strings_bytes[idx:nul].decode("utf-8", errors="replace")


def parse_cli_metadata(dll_bytes):
    """Extract #US literals, #Strings heap, and TypeDef/Field/MethodDef/Param names."""
    streams = parse_cli_streams(dll_bytes)
    if not streams:
        return None
    strings_bytes = streams.get("#Strings", b"")
    us_strings = parse_us_heap(streams.get("#US", b""))
    tbl = streams.get("#~") or streams.get("#-")

    result = {
        "us_strings": us_strings,
        "strings_bytes": strings_bytes,
        "types": set(),
        "fields": set(),
        "methods": set(),
        "all_methods": set(),
        "all_params": set(),
        "has_tables": False,
    }
    if not tbl or len(tbl) < 24:
        return result

    heap_sizes = tbl[6]
    str_sz = 4 if (heap_sizes & 0x01) else 2
    guid_sz = 4 if (heap_sizes & 0x02) else 2
    blob_sz = 4 if (heap_sizes & 0x04) else 2
    valid = struct.unpack_from("<Q", tbl, 8)[0]

    pos = 24
    counts = {}
    for t in range(64):
        if valid & (1 << t):
            if pos + 4 > len(tbl):
                return result
            counts[t] = struct.unpack_from("<I", tbl, pos)[0]
            pos += 4

    def c(t):
        return counts.get(t, 0)

    def idx_sz(t):
        return 4 if c(t) >= (1 << 16) else 2

    def coded_sz(tables, tag_bits):
        m = max((c(t) for t in tables), default=0)
        return 4 if m >= (1 << (16 - tag_bits)) else 2

    def unpack_uint(buf, off, sz):
        return struct.unpack_from("<I" if sz == 4 else "<H", buf, off)[0]

    extends_sz = coded_sz([0x02, 0x01, 0x1B], 2)
    field_idx_sz = idx_sz(0x04)
    method_idx_sz = idx_sz(0x06)
    param_idx_sz = idx_sz(0x08)

    row_sizes = {
        0x00: 2 + str_sz + guid_sz * 3,  # Module
        0x01: coded_sz([0x00, 0x1A, 0x23, 0x01], 2) + str_sz * 2,  # TypeRef
        0x02: 4 + str_sz * 2 + extends_sz + field_idx_sz + method_idx_sz,  # TypeDef
        0x03: field_idx_sz,  # FieldPtr
        0x04: 2 + str_sz + blob_sz,  # Field
        0x05: method_idx_sz,  # MethodPtr
        0x06: 4 + 2 + 2 + str_sz + blob_sz + param_idx_sz,  # MethodDef
        0x07: param_idx_sz,  # ParamPtr
        0x08: 2 + 2 + str_sz,  # Param
    }

    typedefs = []
    field_ptrs = []
    field_names = []
    method_ptrs = []
    method_names = []
    param_names = []

    for t in range(0x09):
        n = c(t)
        if not n:
            continue
        rs = row_sizes[t]
        if pos + n * rs > len(tbl):
            return result
        if t == 0x02:
            fl_off = 4 + str_sz * 2 + extends_sz
            ml_off = fl_off + field_idx_sz
            for i in range(n):
                ro = pos + i * rs
                tname = _read_strings_heap_at(strings_bytes, unpack_uint(tbl, ro + 4, str_sz))
                tns = _read_strings_heap_at(strings_bytes, unpack_uint(tbl, ro + 4 + str_sz, str_sz))
                fl = unpack_uint(tbl, ro + fl_off, field_idx_sz)
                ml = unpack_uint(tbl, ro + ml_off, method_idx_sz)
                typedefs.append((tns, tname, fl, ml))
        elif t == 0x03:
            for i in range(n):
                field_ptrs.append(unpack_uint(tbl, pos + i * rs, field_idx_sz))
        elif t == 0x04:
            for i in range(n):
                ro = pos + i * rs
                field_names.append(_read_strings_heap_at(strings_bytes, unpack_uint(tbl, ro + 2, str_sz)))
        elif t == 0x05:
            for i in range(n):
                method_ptrs.append(unpack_uint(tbl, pos + i * rs, method_idx_sz))
        elif t == 0x06:
            for i in range(n):
                ro = pos + i * rs
                method_names.append(_read_strings_heap_at(strings_bytes, unpack_uint(tbl, ro + 8, str_sz)))
        elif t == 0x08:
            for i in range(n):
                ro = pos + i * rs
                param_names.append(_read_strings_heap_at(strings_bytes, unpack_uint(tbl, ro + 4, str_sz)))
        pos += n * rs

    result["all_methods"] = set(method_names)
    result["all_params"] = set(param_names)
    result["has_tables"] = True

    def is_compiler_generated(name):
        return "<" in name or ">" in name

    num_fl = len(field_ptrs) if field_ptrs else len(field_names)
    num_ml = len(method_ptrs) if method_ptrs else len(method_names)

    for i, (tns, tname, fl_start, ml_start) in enumerate(typedefs):
        fl_end = typedefs[i + 1][2] if i + 1 < len(typedefs) else num_fl + 1
        ml_end = typedefs[i + 1][3] if i + 1 < len(typedefs) else num_ml + 1
        if is_compiler_generated(tname):
            continue
        full_type = f"{tns}.{tname}" if tns else tname
        result["types"].add(full_type)

        for idx1 in range(fl_start, min(fl_end, num_fl + 1)):
            f_idx = field_ptrs[idx1 - 1] if field_ptrs else idx1
            if 1 <= f_idx <= len(field_names):
                fname = field_names[f_idx - 1]
                if not is_compiler_generated(fname):
                    result["fields"].add(f"{full_type}.{fname}")

        for idx1 in range(ml_start, min(ml_end, num_ml + 1)):
            m_idx = method_ptrs[idx1 - 1] if method_ptrs else idx1
            if 1 <= m_idx <= len(method_names):
                mname = method_names[m_idx - 1]
                if not is_compiler_generated(mname):
                    result["methods"].add(f"{full_type}.{mname}")

    return result


def read_pe_informational_version(dll_bytes, meta=None):
    """Read AssemblyInformationalVersion (PE ProductVersion) if the attribute is present."""
    if meta is None:
        meta = parse_cli_metadata(dll_bytes)
    attr_marker = b"AssemblyInformationalVersionAttribute\x00"
    if meta is not None and meta.get("strings_bytes"):
        has_attr = attr_marker in meta["strings_bytes"]
    else:
        has_attr = attr_marker in dll_bytes
    if not has_attr:
        return None
    return read_pe_string_file_info(dll_bytes, "ProductVersion")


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


def extract_assembly_attr(assembly_info_bytes, attr_name):
    """Extract [assembly: <attr_name>("...")] from AssemblyInfo.cs."""
    text = assembly_info_bytes.decode("utf-8-sig", errors="replace")
    text = re.sub(r"/\*.*?\*/", "", text, flags=re.S)
    text = re.sub(r"//.*", "", text)
    pattern = (
        r'\[\s*assembly\s*:\s*(?:System\.Reflection\.)?'
        + re.escape(attr_name)
        + r'(?:Attribute)?\s*\(\s*"([^"]+)"\s*\)\s*\]'
    )
    m = re.search(pattern, text)
    return m.group(1).strip() if m else None


def extract_assembly_file_version(assembly_info_bytes):
    """Extract [assembly: AssemblyFileVersion("...")] from AssemblyInfo.cs."""
    return extract_assembly_attr(assembly_info_bytes, "AssemblyFileVersion")


def extract_assembly_informational_version(assembly_info_bytes):
    """Extract [assembly: AssemblyInformationalVersion("...")] from AssemblyInfo.cs."""
    return extract_assembly_attr(assembly_info_bytes, "AssemblyInformationalVersion")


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


def _format_diff_items(items, limit=10):
    shown = [repr(x) for x in items[:limit]]
    if len(items) > limit:
        shown.append(f"... (+{len(items) - limit} more)")
    return ", ".join(shown)


def check_dll(resources, dll_strings, compare_dll_bytes=None, compare_dll_label=None):
    failures = []
    notes = []
    dll_res = find_target_dll(resources)
    if dll_res is None:
        return [f"embedded {TARGET_DLL_NAME} resource not found in .xif"], notes
    if not dll_res["data"]:
        return [f"embedded {TARGET_DLL_NAME} resource is empty"], notes

    dll_bytes = dll_res["data"]
    xif_meta = parse_cli_metadata(dll_bytes)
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
        if xif_meta is not None and xif_meta["has_tables"]:
            known_syms = xif_meta["all_methods"] | xif_meta["all_params"]
            missing_syms = [sym for sym in symbols if sym not in known_syms]
        elif xif_meta is not None and xif_meta["strings_bytes"]:
            strings_heap = xif_meta["strings_bytes"]
            missing_syms = [
                sym for sym in symbols
                if (sym.encode("utf-8") + b"\x00") not in strings_heap
            ]
        else:
            missing_syms = [
                sym for sym in symbols
                if (sym.encode("utf-8") + b"\x00") not in dll_bytes
            ]
        if missing_syms:
            failures.append(
                "embedded DLL appears stale: Interface.cs symbol(s) missing from DLL metadata: "
                + ", ".join(missing_syms)
            )

    if assembly_info_res is not None:
        src_fv = extract_assembly_file_version(assembly_info_res["data"])
        dll_fv = read_pe_file_version(dll_bytes)
        if src_fv and dll_fv and not version_matches(dll_fv, src_fv):
            failures.append(
                f"embedded DLL FileVersion ({dll_fv}) does not match "
                f"XmlRecords/Source/NET/AssemblyInfo.cs AssemblyFileVersion ({src_fv})"
            )
        src_iv = extract_assembly_informational_version(assembly_info_res["data"])
        if src_iv:
            dll_iv = read_pe_informational_version(dll_bytes, xif_meta)
            if dll_iv is None:
                failures.append(
                    f"embedded DLL is missing AssemblyInformationalVersion "
                    f"(XmlRecords/Source/NET/AssemblyInfo.cs sets {src_iv!r})"
                )
            elif not version_matches(dll_iv, src_iv):
                failures.append(
                    f"embedded DLL AssemblyInformationalVersion ({dll_iv!r}) does not match "
                    f"XmlRecords/Source/NET/AssemblyInfo.cs ({src_iv!r})"
                )

    for s in dll_strings:
        if s.encode("utf-16-le") not in dll_bytes:
            failures.append(f"embedded DLL does not contain UTF-16LE user string {s!r}")

    if compare_dll_bytes is not None and compare_dll_bytes == dll_bytes:
        # Two separate builds never produce identical bytes (MVID, timestamps), so an identical file
        # means the reference is the embedded DLL itself (e.g. extracted by TARGET=xif into the same
        # path the source build uses), and comparing it would prove nothing.
        failures.append(
            f"--compare-dll {compare_dll_label or 'reference DLL'} is byte-identical to the embedded DLL: "
            "pass a DLL compiled from the repository sources, not one extracted from the .xif"
        )
    elif compare_dll_bytes is not None:
        label = compare_dll_label or "reference DLL"
        ref_meta = parse_cli_metadata(compare_dll_bytes)
        if xif_meta is None or not xif_meta["has_tables"]:
            failures.append(
                f"cannot parse CLI metadata from embedded {TARGET_DLL_NAME} for --compare-dll"
            )
        elif ref_meta is None or not ref_meta["has_tables"]:
            failures.append(f"cannot parse CLI metadata from --compare-dll {label}")
        else:
            comparisons = [
                ("#US user string(s)", "us_strings"),
                ("metadata type(s)", "types"),
                ("metadata method(s)", "methods"),
                ("metadata field(s)", "fields"),
            ]
            for desc, key in comparisons:
                only_in_ref = sorted(ref_meta[key] - xif_meta[key])
                only_in_xif = sorted(xif_meta[key] - ref_meta[key])
                if only_in_ref:
                    failures.append(
                        f"--compare-dll ({label}): {len(only_in_ref)} {desc} missing from "
                        f"embedded DLL: {_format_diff_items(only_in_ref)}"
                    )
                if only_in_xif:
                    failures.append(
                        f"--compare-dll ({label}): {len(only_in_xif)} extra {desc} in "
                        f"embedded DLL: {_format_diff_items(only_in_xif)}"
                    )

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
        else:
            m = re.match(
                r"^##\s+" + re.escape(version) + r"\s+\((\d{4}-\d{2}-\d{2})\)\s*$",
                top_heading,
            )
            valid_date = False
            if m:
                try:
                    datetime.datetime.strptime(m.group(1), "%Y-%m-%d")
                    valid_date = True
                except ValueError:
                    valid_date = False
            if not valid_date:
                failures.append(
                    f"CHANGELOG.md top entry is {top_heading!r}, expected "
                    f"'## {version} (YYYY-MM-DD)' with a real date"
                )

    repo_ai = repo_root / "XmlRecords" / "Source" / "NET" / "AssemblyInfo.cs"
    if repo_ai.is_file():
        ai_bytes = repo_ai.read_bytes()
        repo_fv = extract_assembly_file_version(ai_bytes)
        if repo_fv is None:
            failures.append(
                f"XmlRecords/Source/NET/AssemblyInfo.cs has no AssemblyFileVersion "
                f"(expected {version!r} or '{version}.0')"
            )
        elif not version_matches(repo_fv, version):
            failures.append(
                f"XmlRecords/Source/NET/AssemblyInfo.cs AssemblyFileVersion is {repo_fv!r}, "
                f"expected {version!r} or '{version}.0'"
            )
        repo_iv = extract_assembly_informational_version(ai_bytes)
        if repo_iv is not None and not version_matches(repo_iv, version):
            failures.append(
                f"XmlRecords/Source/NET/AssemblyInfo.cs AssemblyInformationalVersion is "
                f"{repo_iv!r}, expected {version!r}"
            )

    dll_res = find_target_dll(resources)
    if dll_res is None or not dll_res["data"]:
        failures.append(f"cannot check AssemblyFileVersion: embedded {TARGET_DLL_NAME} not found")
    else:
        dll_bytes = dll_res["data"]
        dll_fv = read_pe_file_version(dll_bytes)
        if dll_fv is None:
            notes.append("could not read AssemblyFileVersion from embedded DLL version resource")
        elif not version_matches(dll_fv, version):
            failures.append(
                f"embedded DLL AssemblyFileVersion is {dll_fv!r}, expected {version!r} or "
                f"'{version}.0' (update AssemblyFileVersion in XmlRecords/Source/NET/AssemblyInfo.cs "
                f"and rebuild the .xif)"
            )
        dll_iv = read_pe_informational_version(dll_bytes)
        if dll_iv is not None and not version_matches(dll_iv, version):
            failures.append(
                f"embedded DLL AssemblyInformationalVersion is {dll_iv!r}, expected {version!r} "
                f"(update AssemblyInformationalVersion in XmlRecords/Source/NET/AssemblyInfo.cs "
                f"and rebuild the .xif)"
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
        "--compare-dll",
        metavar="PATH",
        help=(
            "Compare the embedded DLL's #US user-string literals and metadata type/method/field "
            "names against a DLL compiled from the repository sources"
        ),
    )
    parser.add_argument(
        "--version",
        help=(
            "Expected release version X.Y.Z (checked against CHANGELOG.md heading with real "
            "date, AssemblyInfo.cs, and embedded DLL version resources)"
        ),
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

    compare_dll_bytes = None
    if args.compare_dll:
        try:
            compare_dll_bytes = Path(args.compare_dll).read_bytes()
        except OSError as exc:
            print(f"ERROR: cannot read --compare-dll {args.compare_dll}: {exc}", file=sys.stderr)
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
        run_checks = (
            args.check
            or bool(args.version)
            or bool(dll_strings)
            or bool(args.compare_dll)
        )
        if not run_checks:
            return 0

    repo_root = Path(args.repo_root).resolve()
    checks = []

    checks.append(("sources", check_sources(resources, repo_root), []))
    checks.append(("binaries", check_binaries(resources), []))
    checks.append(("attributes", check_extension_attrs(root), []))
    dll_fail, dll_notes = check_dll(
        resources,
        dll_strings,
        compare_dll_bytes=compare_dll_bytes,
        compare_dll_label=args.compare_dll,
    )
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
        print(f"\ncheck-xif: FAILED ({total_failures} issue(s))")
        sys.stdout.flush()
        return 1

    print("\ncheck-xif: OK")
    sys.stdout.flush()
    return 0


if __name__ == "__main__":
    sys.exit(main())
