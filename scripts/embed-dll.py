#!/usr/bin/env python3
"""Embed a compiled extension DLL (and its XML documentation file) into an Integration Studio .xif.

On macOS, `istudio code compile` builds OutSystems.NssXmlRecords.dll with Integration Studio's engine
but doesn't put it in the .xif, `istudio resources replace` doesn't keep it, and a full Verify or
1-Click Publish rewrites AssemblyInfo.cs with the platform version (and a publish stamps the
environment's activation code into the file). This script does the one missing step: it replaces the
bytes of the Binaries resource and its .xml in the .xif, sets their LastModified, and marks the
extension Valid. Everything else in the file is left byte for byte as it was.

Run scripts/check-xif.py (with --compare-dll and --version) and TARGET=xif tests/run-tests.sh on the
result: they prove the embedded DLL matches the repository sources.

Usage:
    python3 scripts/embed-dll.py XmlRecords.xif --dll <build>/OutSystems.NssXmlRecords.dll \
        [--xml <build>/OutSystems.NssXmlRecords.xml] [--output out.xif]
"""
import argparse
import base64
import datetime
import re
import sys
import zlib

DLL_NAME = "OutSystems.NssXmlRecords.dll"
XML_NAME = "OutSystems.NssXmlRecords.xml"


def replace_resource(doc, filename, data, stamp):
    pattern = re.compile(r'<Resource\b[^>]*\bFilename="%s"[^>]*>' % re.escape(filename))
    matches = list(pattern.finditer(doc))
    if len(matches) != 1:
        raise SystemExit("expected exactly one resource named %s, found %d" % (filename, len(matches)))
    head = matches[0]
    if filename == DLL_NAME and 'CompileAction="Binaries"' not in head.group(0):
        raise SystemExit("%s is not the Binaries resource" % filename)
    data_start = doc.index("<Data>", head.end())
    data_end = doc.index("</Data>", data_start)
    if doc.find("</Resource>", head.end(), data_start) >= 0:
        raise SystemExit("%s has no <Data> element" % filename)
    new_head = re.sub(r'LastModified="[^"]*"', 'LastModified="%s"' % stamp, head.group(0))
    return doc[:head.start()] + new_head + doc[head.end():data_start + len("<Data>")] \
        + base64.b64encode(data).decode("ascii") + doc[data_end:]


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("xif")
    ap.add_argument("--dll", required=True)
    ap.add_argument("--xml")
    ap.add_argument("--output")
    args = ap.parse_args()

    raw = open(args.xif, "rb").read()
    doc = zlib.decompress(raw).decode("utf-8")
    if not re.search(r'<Extension\b[^>]*\bActivationCode=""', doc):
        raise SystemExit("the .xif carries an activation code (IP-protected): start from an unstamped file")

    stamp = datetime.datetime.now().strftime("%Y-%m-%d %H:%M:%S")
    doc = replace_resource(doc, DLL_NAME, open(args.dll, "rb").read(), stamp)
    if args.xml:
        doc = replace_resource(doc, XML_NAME, open(args.xml, "rb").read(), stamp)
    doc, n = re.subn(r'(<Extension\b[^>]*\b)Valid="No"', r'\1Valid="Yes"', doc, count=1)

    open(args.output or args.xif, "wb").write(zlib.compress(doc.encode("utf-8"), 9))
    print("embedded %s%s into %s%s" % (DLL_NAME, " and " + XML_NAME if args.xml else "",
                                       args.output or args.xif, " (marked Valid)" if n else ""))


if __name__ == "__main__":
    sys.exit(main())
