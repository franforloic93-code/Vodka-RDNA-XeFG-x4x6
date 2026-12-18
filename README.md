# Vodka RDNA · XeFG ×4 / ×6

**[Download the Windows installer · Télécharger l’installateur](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4x6/releases/download/v1.1.0/Vodka-RDNA-x4.exe)** · [English guide](README-EN.txt) · [Guide français](LIRE-MOI.txt) · [Changelog](CHANGELOG.md)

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

1. Save **Vodka-RDNA-x4.exe** outside the game folder. Close the game and exit the launcher, including the tray icon. GitHub’s automatic source archives contain code only.
2. Run the installer, choose **English**, check the detected folder and select **Install ×4**. The tool backs up affected files before applying the profile.
3. Start an offline single-player session. Leave Vodka at **FSR FG ×2**. Press **Insert** and check for **FSR FG** input and **XeFG** output in OptiScaler.
4. For **×6**, choose the **6×** multiplier in that menu if available. Follow any restart prompt and check the setting again. To switch back, select **4×**. You can keep using ×4 if ×6 is unavailable or unstable.

**What does Verify check?** Version 1.1.0 checks the fixed ×4 profile and reads the latest launcher log. A manual switch to ×6 can trigger a profile mismatch or an unconfirmed ×4 result. Check ×6 in the OptiScaler menu. The multiplier includes generated frames. Actual FPS and latency depend on your system.

**Restore** — Close the game and launcher, then select **Restore** to undo the last installation. If driving causes ghosting, try ×4 or restore and reinstall with **Keep frame generation active at high speed** unchecked.

## Français

**Prérequis** — Windows x64, .NET Framework 4.8, AMD Radeon, DirectX 12 et Vodka RDNA configuré avec AMD FidelityFX. Les versions NVIDIA et Americas ne sont pas prises en charge.

1. Enregistre **Vodka-RDNA-x4.exe** hors du dossier du jeu. Quitte le jeu et le lanceur, y compris dans la zone de notification. Les archives « Source code » de GitHub contiennent uniquement les sources.
2. Lance l’outil, choisis **Français**, vérifie le dossier détecté et clique sur **Installer le ×4**. L’outil sauvegarde les fichiers concernés avant de les modifier.
3. Lance une partie solo hors ligne. Garde **FSR FG ×2** dans Vodka. Appuie sur **Inser** et vérifie que le menu OptiScaler indique **FSR FG** en entrée et **XeFG** en sortie.
4. Pour le **×6**, sélectionne le multiplicateur **6×** dans ce menu si l’option apparaît. Si OptiScaler demande un redémarrage, relance le jeu et vérifie le réglage. Tu peux revenir au **4×** dans le même menu si le ×6 est absent ou instable.

**Que contrôle le bouton Vérifier ?** La version 1.1.0 contrôle le profil ×4 fixe et lit le dernier journal du lanceur. Après un passage manuel au ×6, l’outil peut signaler un profil différent ou un ×4 non confirmé. Contrôle le ×6 dans le menu OptiScaler. Le multiplicateur inclut les images générées. Les FPS et la latence dépendent de ta configuration.

**Restauration** — Ferme le jeu et le lanceur puis clique sur **Restaurer** pour annuler la dernière installation. Si tu vois des traînées en voiture, essaie le ×4 ou restaure le profil et réinstalle-le en décochant **Garder la génération d’images active à grande vitesse**.

## Downloads and safety · Téléchargements et précautions

Experimental, unsigned utility for **offline single-player only**, without anti-cheat. Crashes, artifacts and added latency are possible. Keep Windows security enabled. Keep backups private.

Utilitaire expérimental non signé, réservé au **solo hors ligne** sans anti-triche. Des plantages, des artefacts ou une latence supplémentaire sont possibles. Garde les protections Windows actives et tes sauvegardes privées.

**SHA-256 · Vodka-RDNA-x4.exe · 1.1.0**

```text
e818f79ae9d0c5a28755ca186f28cef64ff9b53d9acc88f002b272a8704fb4ef
```

Setup downloads and checks the following archives against pinned SHA-256 hashes. The guides explain how to supply them locally. No game, launcher or third-party graphics binaries are bundled.

L’outil télécharge les archives suivantes et vérifie leurs empreintes SHA-256. Les guides expliquent comment les fournir en local. Aucun jeu, lanceur ou module graphique tiers n’est inclus.

- [OptiScaler 10.0.0-pre1 · ce7aba6e](https://github.com/optiscaler/OptiScaler-nightly/releases/tag/nightly-20261217)
- [MFG Unlocker 1.7.3](https://github.com/dashdogy/MFG-Unlocker/releases/tag/v1.7.3) · [XeMFG with OptiScaler](https://github.com/dashdogy/MFG-Unlocker/blob/main/docs/xemfg.md#xemfg-with-optiscaler)

## Build · Compilation

Run [compiler.cmd](compiler.cmd) on Windows with the x64 .NET Framework compiler installed. / Exécute [compiler.cmd](compiler.cmd) sous Windows avec le compilateur .NET Framework x64.
