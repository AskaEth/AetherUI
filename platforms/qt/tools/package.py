#!/usr/bin/env python3
# Aether UI · Qt
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0
"""Build the Qt source tarball and verify it against the current source tree."""

import argparse
import gzip
import hashlib
import io
from pathlib import Path
import posixpath
import re
import tarfile

ROOT = Path(__file__).resolve().parents[3]
VERSION = "0.1.0"
NAME = f"askaeth-aether-ui-qt-{VERSION}"


def manifest():
    # Preserve the relative paths used by CMake and the gallery launcher.
    files = {
        "LICENSE", "NOTICE", "foundations/tokens.json", "showcase/gallery/mark.svg",
        "showcase/examples/media/aether-demo.mp4", "showcase/examples/media/aether-demo-poster.svg",
        "platforms/qt/README.md", "platforms/qt/CHANGELOG.md", "platforms/qt/COMPONENTS.md",
        "platforms/qt/run.sh",
    }
    for subdir in ("", "gallery", "tests", "qml/Aether/UI", "qml/Aether/Media"):
        directory = Path("platforms/qt") / subdir
        cmake = directory / "CMakeLists.txt"
        files.add(cmake.as_posix())
        # Only include source files declared by these targets, even for in-tree builds.
        for source in re.findall(r"\b\w+\.(?:qml|cpp|h)\b", (ROOT / cmake).read_text(encoding="utf-8")):
            files.add((directory / source).as_posix())
    sources = {name: ROOT / name for name in files}
    sources["README.md"] = ROOT / f"docs/release-qt-v{VERSION}.md"
    for name, source in sources.items():
        if not source.is_file() or source.is_symlink():
            raise SystemExit(f"Missing or invalid source: {source}")
        if name.endswith(".md"):
            for link in re.findall(r"\]\(([^)]+)\)", source.read_text(encoding="utf-8")):
                if link.startswith(("https://", "#")):
                    continue
                target = posixpath.join(posixpath.dirname(name), link.split("#")[0])
                if posixpath.normpath(target) not in sources:
                    raise SystemExit(f"Broken package link: {name} -> {link}")
    return sources


def build(sources):
    # TarInfo defaults to zero timestamps and IDs. Omit the gzip filename as well.
    buffer = io.BytesIO()
    with gzip.GzipFile(filename="", fileobj=buffer, mode="wb", mtime=0, compresslevel=9) as stream:
        with tarfile.open(fileobj=stream, mode="w", format=tarfile.USTAR_FORMAT) as archive:
            for name, source in sorted(sources.items()):
                data = source.read_bytes()
                info = tarfile.TarInfo(f"{NAME}/{name}")
                info.mode = 0o755 if name.endswith("/run.sh") else 0o644
                info.size = len(data)
                archive.addfile(info, io.BytesIO(data))
    return buffer.getvalue()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("directory", type=Path, nargs="?", default=ROOT / ".tmp" / f"release-qt-v{VERSION}")
    parser.add_argument("--check", action="store_true", help="compare an existing archive without writing")
    args = parser.parse_args()
    path = args.directory / f"{NAME}.tar.gz"
    sources = manifest()
    data = build(sources)
    if not args.check:
        args.directory.mkdir(parents=True, exist_ok=True)
        path.write_bytes(data)
    if not path.is_file() or path.read_bytes() != data:
        raise SystemExit(f"Archive missing or differs from the reproducible build: {path}")
    print(f"{path} ({len(sources)} files, {len(data)} bytes)")
    print(f"{hashlib.sha256(data).hexdigest()}  {path.name}")


if __name__ == "__main__":
    main()
