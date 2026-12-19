# Changelog

## 1.3.0-preview.1 · 2026-12-19

- Détection locale par bouton et par compte Windows. Sélection automatique, choix mémorisé en cas de doublon et nouvelle recherche si le fichier disparaît.
- Per-user launcher discovery, automatic selection, saved choices for multiple copies and a fresh search when a file disappears.
- Mode manuel expérimental pour jeux x64 DirectX 12 avec FSR FG ×2. Vérification des fichiers et restauration par dossier. Le shader reste réservé à VODKA RDNA.
- Experimental manual setup for x64 DirectX 12 games with FSR FG ×2. Verify and restore per directory. The shader remains exclusive to VODKA RDNA.

## 1.2.0-beta.1 · 2026-12-18

- Optional offline generation and removal of the AMD 39f0 shader for RDNA 1.4.2-pre.3. This optional shader targets slowdowns on the Series X profile. See [release notes](release/v1.2.0-beta.1.md).
- Ajout et retrait indépendants du shader AMD 39f0 depuis le cache local. Le shader vise à stabiliser le profil Series X. La saturation de VRAM en natif reste possible.

## [1.1.1](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4x6/releases/tag/v1.1.1) · 2026-12-18

- Packaged the original installer, both guides and the source in a reproducible ZIP.
- Documented the creator’s ×6 test through the OptiScaler menu and how to switch back to ×4.
- Clarified why **Verify** still checks the fixed ×4 profile after a manual switch.
- Linked directly to the existing Windows executable and added its SHA-256 digest. The installer remains at 1.1.0.

- Regroupement de l’installateur d’origine, des deux guides et des sources dans un ZIP reproductible.
- Ajout du passage au ×6 testé par le créateur dans le menu OptiScaler et du retour au ×4.
- Explication du contrôle du profil ×4 par **Vérifier** après un changement manuel.
- Ajout du lien direct vers l’exécutable Windows et de son empreinte SHA-256. L’installateur reste en version 1.1.0.

## [1.1.0](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4x6/releases/tag/v1.1.0) · 2026-12-17

- English and French installer for Vodka RDNA with OptiScaler and MFG Unlocker, a fixed XeFG ×4 profile, session log checks and restore.
- Installateur bilingue pour Vodka RDNA avec OptiScaler et MFG Unlocker, profil XeFG ×4 fixe, vérification du journal de session et restauration.
