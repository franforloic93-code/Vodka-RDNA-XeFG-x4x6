"""Build the offline generator from two pinned commits. No game files involved."""
import os
import re
import shutil
import subprocess as sp
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SRC = ROOT / "build" / "rdna"
RDNA = "97365ae9e0fc074ced01f3a9aabef02e2d9a37b6"
OPT = "7436c23402980d4d1ed79fda6ef300c9cb27c43a"
CRATE = Path("crates/larp-shader")
PASS = CRATE / "src/emit/bitcode/opt/values.rs"


def port(source, values):
    """Adapt #3586 to the earlier merge(passes) API, retaining its tests."""
    values = values.replace("CseScope, ", "").replace(", cfg: OptConfig", "")
    values = values.replace("OptConfig, ", "").replace(", cfg", "")
    values = re.sub(r"(?ms)^    fn config\(m: &Module\) -> OptConfig \{.*?^    \}\n", "", values)
    values = re.sub(r"(?m)^ +let cfg = (OptConfig |config\().*?\n", "", values)
    if any(key in values for key in ["OptConfig", "CseScope", "let cfg", "cfg:"]):
        raise ValueError("unexpected optimizer API")
    source = source.replace("/// Dead-code elimination.", "mod values;\n\n/// Dead-code elimination.")
    source = source.replace("    fn kit() -> Kit {", "    pub(super) fn kit() -> Kit {")
    source = re.sub(r"(?ms)^    struct Kit \{.*?^    \}",
                    lambda m: re.sub(r"(?m)^        (\w+: )", r"        pub(super) \1",
                                     m[0].replace("struct Kit", "pub(super) struct Kit")), source)
    needle = "            self.narrow_raw_loads();\n        }"
    hook = '''
        if crate::emit::lower::host_is_amd() && std::env::var("PROBE39_OPT").as_deref() == Ok("39f0e9aeb156a61c") {
            let kept = self.place_shared_values(passes, values::MIN_MERGED);
            eprintln!("shared value placement retained: {kept}");
        }'''
    if source.count(needle) != 1 or source.count("mod values;") != 1 or values.count("#[test]") != 8:
        raise ValueError("unexpected optimizer layout")
    return source.replace(needle, needle + hook), values


def run(*args):
    sp.run(args, cwd=SRC, check=True)


def git(*args):
    return sp.check_output(["git", *args], cwd=SRC).decode("utf-8").replace("\r\n", "\n")


def prepare():
    if SRC.exists():
        raise FileExistsError("Use a new build folder. Existing checkout left untouched.")
    SRC.mkdir(parents=True)
    run("git", "init", "-q")
    run("git", "config", "core.autocrlf", "false")
    for repo, ref, commit in [
        ("VGLALALA/vodka-rdna", "refs/tags/v1.4.2-pre.3", RDNA),
        ("skuza-oss/vodka", OPT, OPT),
    ]:
        run("git", "fetch", "--no-tags", "--depth=1", "https://github.com/" + repo + ".git", ref)
        if git("rev-parse", "FETCH_HEAD^{commit}").strip() != commit:
            raise ValueError("upstream revision changed")
    run("git", "checkout", "--detach", RDNA)
    opt = SRC / PASS.parent.with_suffix(".rs")
    code, values = port(opt.read_text(encoding="utf-8"), git("show", OPT + ":" + PASS.as_posix()))
    opt.write_text(code, encoding="utf-8", newline="\n")
    (SRC / PASS).parent.mkdir(exist_ok=True)
    (SRC / PASS).write_text(values, encoding="utf-8", newline="\n")
    dest = SRC / CRATE / "examples"
    dest.mkdir(exist_ok=True)
    shutil.copyfile(ROOT / "shader/shader39.rs", dest / "shader39.rs")


def main():
    prepare()
    os.environ.update(CARGO_PROFILE_RELEASE_LTO="false", CARGO_PROFILE_RELEASE_CODEGEN_UNITS="12",
                      CARGO_PROFILE_RELEASE_OPT_LEVEL="2", CARGO_PROFILE_RELEASE_DEBUG="0",
                      CARGO_PROFILE_RELEASE_STRIP="symbols")
    run("cargo", "test", "--locked", "-p", "larp-shader", "--lib", "--example", "shader39")
    run("cargo", "build", "--locked", "--release", "-p", "larp-shader", "--example", "shader39")
    shutil.copyfile(SRC / "target/release/examples/shader39.exe", ROOT / "Shader39.exe")


if __name__ == "__main__":
    main()
