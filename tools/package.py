"""Create verified release files. Never pick up caches, DXIL or settings."""
from hashlib import sha256
from pathlib import Path
import subprocess
import sys
from zipfile import ZipFile, ZIP_DEFLATED

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "dist"
SRC = ROOT / "build" / "rdna"
NAME = "XeFG-Multi-Launcher-x4x6-v1.3.0-preview.2-FR-EN.zip"
BIN = ("XeFG-Multi-Launcher-x4x6.exe", "Shader39.exe")
GUIDES = ("README-EN.txt", "LIRE-MOI.txt")
CODE = ("Setup.cs", "Interface.cs", "Language.cs", "ShaderFix.cs", "ManualGame.cs", "Launchers.cs", "LarpMoreBetter.cs", "profil.ico",
        "compiler.cmd", "tools/build_shader.py", "tools/package.py", "tests/check.cmd",
        "tests/ShaderTests.cs", "tests/ManualTests.cs", "shader/NOTICE.md", "shader/shader39.rs")


def digest(path):
    return sha256(path.read_bytes()).hexdigest()


def pack(path, items):
    with ZipFile(path, "x", ZIP_DEFLATED) as z:
        for name, data in items.items():
            if name.lower().endswith((".dxil", ".bin", ".log", ".ini", ".dll", ".asi")):
                raise ValueError(name)
            z.writestr(name, data)
    with ZipFile(path) as z:
        if z.testzip() or z.namelist() != list(items) or any(z.read(n) != d for n, d in items.items()):
            raise ValueError("Archive verification failed")


def main():
    OUT.mkdir(exist_ok=True)
    files = {f: (ROOT / f).read_bytes() for f in (*BIN, *GUIDES, "shader/NOTICE.md")}
    for exe in BIN:
        if files[exe][:2] != b"MZ" or len(files[exe]) < 10000:
            raise ValueError(exe)
    for guide in GUIDES:
        content = files[guide].decode("utf-8-sig")
        if not all(term in content for term in ("Shader39.exe", "×4", "×6", "39f0e9aeb156a61c")):
            raise ValueError(guide)
    if (ROOT / "Shader39.sha256").read_text().strip().lower() != digest(ROOT / BIN[1]):
        raise ValueError("Helper changed since setup compilation")
    files["SHA256.txt"] = "".join(f"{digest(ROOT / n)}  {n}\n" for n in BIN).encode()
    preview = sys.argv[1:] == ["--preview"]
    license_file = ROOT / "old/shader/COPYING" if preview else SRC / "LICENSE"
    files["shader/COPYING"] = license_file.read_bytes()
    pack(OUT / NAME, files)
    source = {f: (ROOT / f).read_bytes() for f in CODE}
    if preview:
        # The unchanged helper ships with its original, exact source archive.
        old = OUT / "XeFG-1.2.0-beta.1-sources.zip"
        if digest(old) != "d4178756a1373d993d7cc4ae5b8882ce79f7166b955c0e6d7ed7ef0c6831d23c":
            raise ValueError("Missing or different helper source")
        setup = OUT / "XeFG-1.3.0-preview.2-setup-sources.zip"
        pack(setup, source)
        sums = "".join(f"{digest(p)}  {p.name}\n" for p in (OUT / NAME, setup, old))
        (OUT / "SHA256SUMS.txt").write_text(sums, encoding="ascii")
        print(sums)
        return
    # Include the exact patched translator and instrumentation crates.
    for crate in ["larp-shader", "larp-tracy"]:
        base = SRC / "crates" / crate
        for path in [base / "Cargo.toml", *sorted((base / "src").rglob("*"))]:
            if path.is_file():
                source["generator/" + path.relative_to(SRC).as_posix()] = path.read_bytes()
    source["generator/crates/larp-shader/examples/shader39.rs"] = source["shader/shader39.rs"]
    for f in ("LICENSE", "Cargo.lock", "rust-toolchain.toml"):
        source["generator/" + f] = (SRC / f).read_bytes()
    manifest = (SRC / "Cargo.toml").read_text(encoding="utf-8")
    manifest = manifest.replace('members = ["crates/*", "apps/*"]', 'members = ["crates/*"]')
    source["generator/Cargo.toml"] = manifest.encode()
    # Third-party Rust package sources are pinned by Cargo.lock. Include
    # their original archives along with the compiled helper's source.
    from os import environ
    registry = Path(environ.get("CARGO_HOME", Path.home()/".cargo"))/"registry"/"cache"
    tree = subprocess.check_output(["cargo","tree","--locked","-p","larp-shader",
                                    "--prefix","none","--no-dedupe"], cwd=SRC, text=True)
    for dep in set(tree.splitlines()):
        name, version, *extras = dep.split()
        if name.startswith("larp-") or not version.startswith("v"):
            continue
        file = name+"-"+version[1:]+".crate"
        archive = next(registry.glob("*/"+file))
        if digest(archive) not in source["generator/Cargo.lock"].decode():
            raise ValueError("Dependency integrity check failed for "+file)
        source["generator/dependencies/"+file] = archive.read_bytes()
    sources = OUT / "XeFG-1.3.0-preview.2-sources.zip"
    pack(sources, source)
    sums = "".join(f"{digest(p)}  {p.name}\n" for p in (OUT / NAME, sources))
    (OUT / "SHA256SUMS.txt").write_text(sums, encoding="ascii")
    print(sums)


if __name__ == "__main__":
    main()
