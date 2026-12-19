# XeFG ×4 / ×6 Multi-Launcher · 1.3.0-preview.2

**Version de test / Test build** · [Windows x64 · GitHub Actions](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4x6/actions/workflows/multi-launcher.yml?query=branch%3Abeta%2Fmulti-launcher) · [Français](LIRE-MOI.txt) · [English](README-EN.txt)

**Windows x64 · Radeon DX12** — Extrayez le ZIP complet et ouvrez **XeFG-Multi-Launcher-x4x6.exe**. Les profils et sauvegardes des versions précédentes restent au même endroit.

Extract the full ZIP and run **XeFG-Multi-Launcher-x4x6.exe**. Existing profiles and backups stay in their original location.

| Mode | Cible / Target | Fonctionnement / Behavior |
| --- | --- | --- |
| **VODKA RDNA** | launcher-config.json | Profil automatique et journal VODKA / Automatic profile and VODKA log |
| **Raccourcis / Shortcuts** | Jeu x64 · Game .exe | Profil OptiScaler et restauration par dossier / Per-folder OptiScaler setup and restore |

**FR** — Activez FSR FG ×2 dans le jeu ou le lanceur, puis fermez les deux. Cliquez sur le bouton de votre lanceur. Si plusieurs copies apparaissent, choisissez celle que vous utilisez. **Parcourir** permet de choisir le .exe du jeu manuellement. Vérifiez le chemin avant l’installation. Le jeu garde ses réglages. Pour annuler, resélectionnez ce même fichier puis cliquez sur **Restaurer**.

**EN** — Enable FSR FG ×2 in the game or launcher, then close both. Click your launcher button. If several copies appear, select the one you use. **Browse** lets you select the actual game executable manually. Check the destination before installation. Game settings stay unchanged. Select the same file again to **Restore**.

**Limites / Limits** · Windows x64, Radeon, DirectX 12, FSR FG ×2, solo hors ligne sans anti-triche / offline single-player without anti-cheat. Le shader 39f0 et la correction à grande vitesse restent réservés à VODKA RDNA. / Shader 39f0 and the high-speed setting are VODKA RDNA only. La détection des fichiers ne garantit pas la compatibilité. / File checks do not guarantee runtime compatibility.

The manual check accepts a local x64 FidelityFX DX12 runtime (combined DLL or loader + frame generation + upscaler) in the game directory or [common subfolders](ManualGame.cs). It does not check the launcher’s logs or promise ×6. Keep the installer outside the game folder. Avoid any title using anti-cheat even if it is not detected.

### Détection / Discovery

**VODKA RDNA** · **VODKA** · **ReVIctory** · **Americas** · **CNF AMD** · **CNF Community** · **CNF Original** · **LARP More Better** · **Parcourir / Browse**

**FR** — Cliquez sur le nom du lanceur. Le programme cherche sur ce PC dans la configuration du compte Windows, les installations Americas (y compris les dossiers personnalisés et le mode portable détecté), les raccourcis reconnus du Bureau et du menu Démarrer et les applications enregistrées dans Windows ou ouvertes dans la session. Les mentions de version de CNF dans `BUILD.txt` permettent de reconnaître les dossiers renommés. Il ne lance aucun jeu. Le bouton **Americas** regroupe les moteurs trouvés par Americas.

- Une seule installation utilisable est sélectionnée directement. Si plusieurs conviennent, choisissez une fois. Le choix reste local à ce bouton et à ce compte Windows.
- **Maj + clic** sur un bouton permet de changer de copie. Si le fichier disparaît, la détection reprend. Si une copie choisie est bloquée, l’outil indique pourquoi avant toute installation.
- Si rien n’est reconnu, utilisez **Parcourir**. Pour une installation portable d’Americas introuvable, créez un raccourci Bureau nommé AmericasLauncher vers AmericasLauncher.exe ou sélectionnez directement le .exe du jeu. VODKA RDNA utilise son fichier launcher-config.json.
- La sélection ne modifie aucun fichier du jeu. Les dossiers partagés et les profils existants restent protégés.

**EN** — Click the launcher name. Setup checks the current Windows account’s configuration, Americas installations (including custom folders and detected portable copies), recognized Desktop and Start menu shortcuts and known applications registered in Windows or running in the current session. CNF edition markers in `BUILD.txt` help identify renamed folders. No game is launched. The **Americas** button groups runtimes found through Americas.

- Setup automatically selects the only usable installation. If several qualify, choose once. Your choice is saved locally per Windows account and per button.
- **Shift + click** to choose a different installation. Missing files trigger a new search. If the selected installation is blocked, setup explains why before installation.
- If detection fails, use **Browse**. To locate portable Americas, create a Desktop shortcut named AmericasLauncher pointing to AmericasLauncher.exe or select the game executable directly. VODKA RDNA uses launcher-config.json.
- Selection does not change game files. Shared folders and existing profiles are protected.

[Build identification](https://github.com/isaac-btw/AmericasLauncher/blob/main/src/AmericasLauncher/Services/InstallFinder.cs) · [Americas settings](https://github.com/isaac-btw/AmericasLauncher/blob/main/src/AmericasLauncher/Models/AppConfig.cs) · [Runner locations](https://github.com/isaac-btw/AmericasLauncher/blob/main/src/AmericasLauncher/Services/RunnerService.cs) · [ReVIctory](https://github.com/isaac-btw/AmericasLauncher/blob/main/src/AmericasLauncher/MainWindow.ReVIctory.cs)

### LARP More Better

**FR** — Activez FSR FG ×2, fermez le jeu et le lanceur, puis cliquez sur **LARP More Better**. La détection reconnaît le dossier local et les copies portables. Si nécessaire, sélectionnez **larp-launcher.exe** via **Parcourir**. Le programme cible le moteur dans le sous-dossier **bin** et laisse le lanceur intact.

**EN** — Enable FSR FG ×2, close the game and launcher, then click **LARP More Better**. Setup recognizes the local folder and portable copies. If needed, use **Browse** to select **larp-launcher.exe**. Setup targets the engine in **bin** and leaves the launcher untouched.

| Sélection / Selection | Moteur / Engine |
| --- | --- |
| Standard, x86-64-v3 | **bin/larp.exe** |
| Zen 5 avec AVX-512 ou choix znver5, si disponible / Zen 5 with AVX-512 or znver5 override, if present | **bin/larp-znver5.exe** |

Le [lanceur Windows](https://github.com/larp-more-better/larp-more-better/blob/main/launcher/apps/larp-launcher/src/discover.rs) donne la priorité à **LARP_CPU_VARIANT** dans **env.ini**. Si vous changez de moteur après installation, restaurez le profil avant de le réinstaller. Détection testée sur la version 0.6.3. Le ×4 et le ×6 restent à confirmer en jeu.

The Windows launcher reads **LARP_CPU_VARIANT** from **env.ini** first. After changing engines, restore the previous profile before reinstalling. Detection was checked on 0.6.3. In-game ×4 and ×6 still need confirmation.

## VODKA RDNA · Versions précédentes / Earlier versions

| En jeu · In game | Français | English |
| --- | --- | --- |
| **Ins / Inser / Insert** | Ouvrir ou fermer le menu OptiScaler. Choisir XeFG ×4 ou ×6 si disponible. | Open or close the OptiScaler menu. Select XeFG ×4 or ×6 if available. |
| **Page Up / Page ↑** | Afficher ou masquer le compteur de FPS. | Show or hide the FPS counter. |

**[1.2.0-beta.1 · Shader AMD / AMD shader](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4x6/releases/tag/v1.2.0-beta.1)** · Option absente de la version stable 1.1.1. / Not included in stable 1.1.1.

**FR** — Le **shader AMD 39f0** vise à stabiliser le profil **Series X** en réduisant les ralentissements liés à ce shader. Il ne change pas le multiplicateur XeFG et ne prévient pas les dépassements du budget de VRAM.

**EN** — The **AMD 39f0 shader** aims to stabilize the **Series X** profile by reducing slowdowns linked to this shader. It leaves the XeFG multiplier unchanged and cannot prevent VRAM budget overruns.

> [!IMPORTANT]
> **Series X en 1080p natif — Plus de 12 Go de VRAM recommandés.** Avec 12 Go, privilégiez **FSR Ultra Qualité**. Sur RX 7700 XT 12 Go, des ralentissements ont coïncidé avec des dépassements du budget vidéo. Les besoins varient selon la configuration.
>
> **Series X at native 1080p — More than 12 GB of VRAM recommended.** With 12 GB, use **FSR Ultra Quality**. On a 12 GB RX 7700 XT, slowdowns coincided with the game exceeding its video memory budget. Memory needs vary by system.

**FPS** · VODKA indique la cadence du moteur avant XeFG. Pour mesurer les FPS affichés, utilisez un compteur qui inclut les images générées. Multiplier les relevés par 4 ou 6 ne suffit pas.

**FPS** · VODKA logs the engine frame rate before XeFG. Use a counter that includes generated frames to measure displayed FPS. Multiplying the logged rate by 4 or 6 is unreliable.

## 1.2.0-beta.1 · AMD shader 39f0 / Shader AMD 39f0

**[ZIP FR-EN · Windows x64](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4x6/releases/download/v1.2.0-beta.1/Vodka-RDNA-XeFG-x4x6-v1.2.0-beta.1-FR-EN.zip)** · [Notes, SHA-256 et sources / Notes, SHA-256 and source](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4x6/releases/tag/v1.2.0-beta.1)

**FR** — Sur Radeon avec VODKA RDNA 1.4.2-pre.3 x64 standard, jouez une partie puis fermez le jeu et le lanceur. Extrayez le ZIP complet. Lancez **Vodka-RDNA-x4.exe** et cliquez sur **Ajouter le shader**. Le générateur local a besoin de votre cache. **Retirer** conserve une sauvegarde. Ces actions ne changent ni votre profil ×4/×6 ni vos réglages. [Guide](LIRE-MOI.txt)

**EN** — On Radeon with the standard VODKA RDNA 1.4.2-pre.3 x64 build, play a session, then close the game and launcher. Extract the full ZIP. Run **Vodka-RDNA-x4.exe** and click **Add shader** to build from your local cache. **Remove** keeps a backup. Both actions preserve ×4/×6 and graphics settings. [Guide](README-EN.txt)

[Source and credits / Code et crédits](shader/NOTICE.md) · [PR #3586](https://github.com/skuza-oss/vodka/pull/3586)

## 1.1.1 · Stable · Profil ×4 / ×6


**[Download ZIP · Télécharger le ZIP · v1.1.1](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4x6/releases/download/v1.1.1/Vodka-RDNA-XeFG-x4x6-v1.1.1-FR-EN.zip)** · [EXE](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4x6/releases/download/v1.1.1/Vodka-RDNA-x4.exe) · [Release notes](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4x6/releases/tag/v1.1.1)

[English guide](README-EN.txt) · [Guide français](LIRE-MOI.txt) · [Changelog](CHANGELOG.md)

Set up OptiScaler and MFG Unlocker for **Vodka RDNA on AMD Radeon**. Install the ×4 profile, then press **Insert** in game to select **×6** in OptiScaler. The creator tested ×6 using this menu. Both modes use the same installer.

Configure **Vodka RDNA sur AMD Radeon** avec OptiScaler et MFG Unlocker. Installe le profil ×4, puis appuie sur **Inser** en jeu pour passer au **×6** dans OptiScaler. Le créateur a testé le ×6 avec ce menu. Un seul installateur suffit pour les deux modes.

| Setting · Réglage | Where · Où | Value · Valeur |
| --- | --- | --- |
| Input · Entrée | Vodka RDNA | FSR Ultra Quality · FSR FG ×2 |
| Default · Par défaut | Installer · Installateur | XeFG ×4 |
| Optional · En option | OptiScaler · Insert / Inser | XeFG ×6 |

![English installer showing the default ×4 profile and the Restore button](preview.png)

## English

**Requirements** — Windows x64, .NET Framework 4.8, AMD Radeon, DirectX 12 and a configured Vodka RDNA installation with AMD FidelityFX. The NVIDIA and Americas versions are unsupported.

1. Extract the ZIP outside the game folder or download **Vodka-RDNA-x4.exe** on its own. Close the game and exit the launcher, including the tray icon. GitHub’s automatic source archives contain code only.
2. Run the installer, choose **English**, check the detected folder and select **Install ×4**. The tool backs up affected files before applying the profile.
3. Start an offline single-player session. Leave Vodka at **FSR FG ×2**. Press **Insert** and check for **FSR FG** input and **XeFG** output in OptiScaler.
4. For **×6**, choose the **6×** multiplier in that menu if available. Follow any restart prompt and check the setting again. To switch back, select **4×**. You can keep using ×4 if ×6 is unavailable or unstable.

**What does Verify check?** Version 1.1.0 checks the fixed ×4 profile and reads the latest launcher log. A manual switch to ×6 can trigger a profile mismatch or an unconfirmed ×4 result. Check ×6 in the OptiScaler menu. The multiplier includes generated frames. Actual FPS and latency depend on your system.

**Restore** — Close the game and launcher, then select **Restore** to undo the last installation. If driving causes ghosting, try ×4 or restore and reinstall with **Keep frame generation active at high speed** unchecked.

## Français

**Prérequis** — Windows x64, .NET Framework 4.8, AMD Radeon, DirectX 12 et Vodka RDNA configuré avec AMD FidelityFX. Les versions NVIDIA et Americas ne sont pas prises en charge.

1. Extrais le ZIP hors du dossier du jeu ou télécharge directement **Vodka-RDNA-x4.exe**. Quitte le jeu et le lanceur, y compris dans la zone de notification. Les archives « Source code » de GitHub contiennent uniquement les sources.
2. Lance l’outil, choisis **Français**, vérifie le dossier détecté et clique sur **Installer le ×4**. L’outil sauvegarde les fichiers concernés avant de les modifier.
3. Lance une partie solo hors ligne. Garde **FSR FG ×2** dans Vodka. Appuie sur **Inser** et vérifie que le menu OptiScaler indique **FSR FG** en entrée et **XeFG** en sortie.
4. Pour le **×6**, sélectionne le multiplicateur **6×** dans ce menu si l’option apparaît. Si OptiScaler demande un redémarrage, relance le jeu et vérifie le réglage. Tu peux revenir au **4×** dans le même menu si le ×6 est absent ou instable.

**Que contrôle le bouton Vérifier ?** La version 1.1.0 contrôle le profil ×4 fixe et lit le dernier journal du lanceur. Après un passage manuel au ×6, l’outil peut signaler un profil différent ou un ×4 non confirmé. Contrôle le ×6 dans le menu OptiScaler. Le multiplicateur inclut les images générées. Les FPS et la latence dépendent de ta configuration.

**Restauration** — Ferme le jeu et le lanceur puis clique sur **Restaurer** pour annuler la dernière installation. Si tu vois des traînées en voiture, essaie le ×4 ou restaure le profil et réinstalle-le en décochant **Garder la génération d’images active à grande vitesse**.

## Downloads and safety · Téléchargements et précautions

Experimental, unsigned utility for **offline single-player only**, without anti-cheat. Crashes, artifacts and added latency are possible. Keep Windows security enabled. Keep backups private.

Utilitaire expérimental non signé, réservé au **solo hors ligne** sans anti-triche. Des plantages, des artefacts ou une latence supplémentaire sont possibles. Garde les protections Windows actives et tes sauvegardes privées.

**SHA-256 · Package 1.1.1 / Installateur 1.1.0**

```text
268cd17de2fa7b8fc3df8dc4fe8951dc98d0e928a9d0c8e747b3fca4c5196f8b  Vodka-RDNA-XeFG-x4x6-v1.1.1-FR-EN.zip
e818f79ae9d0c5a28755ca186f28cef64ff9b53d9acc88f002b272a8704fb4ef  Vodka-RDNA-x4.exe
```

Setup downloads and checks the following archives against pinned SHA-256 hashes. The guides explain how to supply them locally. No game, launcher or third-party graphics binaries are bundled.

L’outil télécharge les archives suivantes et vérifie leurs empreintes SHA-256. Les guides expliquent comment les fournir en local. Aucun jeu, lanceur ou module graphique tiers n’est inclus.

- [OptiScaler 10.0.0-pre1 · ce7aba6e](https://github.com/optiscaler/OptiScaler-nightly/releases/tag/nightly-20261217)
- [MFG Unlocker 1.7.3](https://github.com/dashdogy/MFG-Unlocker/releases/tag/v1.7.3) · [XeMFG with OptiScaler](https://github.com/dashdogy/MFG-Unlocker/blob/main/docs/xemfg.md#xemfg-with-optiscaler)

## Build · Compilation

Windows x64, Python 3.10+, Git, Rust MSVC via rustup, Visual Studio C++ Build Tools, .NET Framework 4.8. Start with a clean checkout. / Partir d’une copie propre du dépôt.

```bat
python tools\build_shader.py
compiler.cmd
tests\check.cmd
python tools\package.py
```

The optional argument to tests\check.cmd is the local path to created-shaders.bin for a complete offline round trip in a temporary directory. Never commit your cache, DXIL or logs.

Pour tester le cycle complet dans un répertoire temporaire, passez le chemin local de created-shaders.bin à tests\check.cmd. Ne publiez ni cache, ni DXIL, ni journaux.
