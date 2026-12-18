# AMD shader generator · 1.2.0-beta.1

Shader39.exe is a separate offline program built from the GPL-3.0-or-later
[larp-shader and larp-tracy sources in VODKA RDNA](https://github.com/VGLALALA/vodka-rdna/tree/97365ae9e0fc074ced01f3a9aabef02e2d9a37b6)
and the optimizer from [skuza-oss/vodka PR #3586](https://github.com/skuza-oss/vodka/pull/3586)
at 7436c23402980d4d1ed79fda6ef300c9cb27c43a. Credit to the original
authors including conewaffler, vanya890, eldavier888, and the LARP,
VODKA and VODKA RDNA contributors. See the attribution in values.rs.

Adapted on 2026-12-18 for this project. The pass uses the earlier merge API.
The generator accepts one BLAKE3-verified compute program from the user's
local VICPSHD1 cache, regenerates its DXIL and checks the output digest.
Nothing from the cache is uploaded. The setup checks the SHA-256 of both
the helper and its output. No SDK or Rust toolchain is required to use it.

The generator is provided under GPL-3.0-or-later without warranty. See
COPYING and the corresponding source archive beside the installer in
[the GitHub release](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4x6/releases/tag/v1.2.0-beta.1).
The source archive includes the adapted crates, Rust dependencies with
their original licenses, build script, Windows setup and tests. To rebuild
the helper from that archive with the MSVC Rust toolchain, run
`cargo build --release -p larp-shader --example shader39` in generator/.
Copy target/release/examples/shader39.exe to the root as Shader39.exe,
then run compiler.cmd from the root. The environment variable
PROBE39_OPT is set by the setup for the helper process only.

## Français

Shader39.exe est un générateur indépendant sous licence GPL-3.0 ou ultérieure.
Le code adapté et les sources sont disponibles avec la version publiée sur GitHub.
Le calcul se fait sur le PC. Le cache reste local. L’outil vérifie les empreintes
du générateur et du shader. Aucun fichier du jeu ni shader de jeu n’est distribué.
