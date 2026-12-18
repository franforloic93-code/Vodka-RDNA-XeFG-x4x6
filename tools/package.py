"""Package the unchanged v1.1.0 installer with the bilingual ×4 / ×6 guides."""
import argparse
import hashlib
from pathlib import Path
from zipfile import ZipFile, ZipInfo

ROOT = Path(__file__).resolve().parents[1]
EXE = "Vodka-RDNA-x4.exe"
DIGEST = "e818f79ae9d0c5a28755ca186f28cef64ff9b53d9acc88f002b272a8704fb4ef"
PACKAGE = "Vodka-RDNA-XeFG-x4x6-v1.1.1-FR-EN.zip"
GUIDES = ("README-EN.txt", "LIRE-MOI.txt")
SOURCES = ("Setup.cs", "Interface.cs", "Language.cs", "compiler.cmd", "profil.ico")


def package(installer, output):
    binary = installer.read_bytes()
    if hashlib.sha256(binary).hexdigest() != DIGEST:
        raise ValueError("The installer does not match the v1.1.0 release.")
    files = {EXE: binary}
    for name in GUIDES:
        content = (ROOT / name).read_bytes()
        guide = content.decode("utf-8-sig")
        if any(term not in guide for term in (DIGEST, EXE, "×4", "×6", "Inser", "XeFG")):
            raise ValueError(f"Incomplete guide: {name}")
        files[name] = content
    for name in SOURCES:
        files["Sources/" + name] = (ROOT / name).read_bytes()
    # Use fixed metadata and no compression for byte-identical small archives.
    output.mkdir(exist_ok=True, parents=True)
    path = output / PACKAGE
    with ZipFile(path, "x") as archive:
        for name, data in files.items():
            entry = ZipInfo(name, (2026, 12, 18, 0, 0, 0))
            entry.create_system = 0
            entry.external_attr = 0x20
            archive.writestr(entry, data)
    with ZipFile(path) as archive:
        if archive.namelist() != list(files) or archive.testzip() is not None:
            raise ValueError("ZIP file failed the contents check.")
        for name, data in files.items():
            if archive.read(name) != data:
                raise ValueError(f"Incorrect bytes for {name}")
    print(hashlib.sha256(path.read_bytes()).hexdigest(), path.name, sep="  ")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("installer", type=Path, help="Path to the official v1.1.0 EXE")
    parser.add_argument("--out", type=Path, default=Path("dist"))
    args = parser.parse_args()
    package(args.installer, args.out)
