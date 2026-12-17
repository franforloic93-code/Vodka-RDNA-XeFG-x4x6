# Vodka RDNA · XeFG ×4

**[Download the Windows installer · Télécharger le ZIP](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4/releases/latest/download/Vodka-RDNA-XeFG-x4-FR-EN.zip)**  ·  [English guide](README-EN.txt)  ·  [Guide français](LIRE-MOI.txt)

A Windows utility that sets up **OptiScaler and MFG Unlocker** for Vodka RDNA on AMD Radeon. Check the last game session for XeFG ×4 activity and restore your previous files from the same window.

Cet utilitaire Windows configure **OptiScaler et MFG Unlocker** pour Vodka RDNA sur AMD Radeon. Il permet de vérifier l’activité de XeFG ×4 dans le journal de jeu et de restaurer les fichiers précédents.

![Setup 1.1 in English with an example installation path](preview.png)

| Windows x64 · DirectX 12 | Input / Entrée | Output / Sortie |
| --- | --- | --- |
| FSR Ultra Quality | Vodka · FSR FG ×2 | OptiScaler · XeFG ×4 |

## English

1. Download **Vodka-RDNA-XeFG-x4-FR-EN.zip** from [Releases](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4/releases/latest) and extract it outside the game folder. The automatic source archives do not include the installer.
2. Configure Vodka RDNA with the AMD FidelityFX runtime, then close the game and launcher.
3. Run **Vodka-RDNA-x4.exe**, select **English**, check the folder and click **Install ×4**.
4. Launch a single-player session offline. Press **Insert** for OptiScaler or **Page Up** for FPS. Click **Verify** after playing to check the log.

**Why does Vodka show ×2?** Leave it at ×2. OptiScaler takes that input and asks XeFG for three generated frames per rendered frame. The actual frame rate depends on your hardware and the game.

**To undo the setup**, close the game and launcher, then click **Restore**. If you see ghosting at high speed, restore and reinstall with the high-speed option unchecked.

## Français

1. Télécharge **Vodka-RDNA-XeFG-x4-FR-EN.zip** dans [Releases](https://github.com/franforloic93-code/Vodka-RDNA-XeFG-x4/releases/latest) et extrais-le hors du dossier du jeu. Les archives « Source code » ne contiennent pas l’installateur.
2. Configure Vodka RDNA avec le composant AMD FidelityFX, puis ferme le jeu et le lanceur.
3. Lance **Vodka-RDNA-x4.exe**, choisis **Français**, vérifie le dossier et clique sur **Installer le ×4**.
4. Lance une partie solo hors ligne. **Inser** ouvre OptiScaler et **Page ↑** affiche les FPS. Après la partie, clique sur **Vérifier** pour consulter le résultat.

**Pourquoi Vodka affiche ×2 ?** Garde le ×2 dans Vodka. OptiScaler utilise cette entrée pour demander à XeFG trois images générées par image rendue. Le nombre de FPS dépend de ta configuration et du jeu.

**Pour revenir en arrière**, ferme le jeu et le lanceur puis clique sur **Restaurer**. Si des traînées apparaissent à grande vitesse, restaure le profil et réinstalle-le en décochant l’option correspondante.

## Compatibility / Compatibilité

- Windows x64, .NET Framework 4.8, Radeon, DirectX 12, Vodka RDNA. NVIDIA and Americas are unsupported. / Les versions NVIDIA et Americas sont exclues.
- **Experimental, unsigned.** Use offline in single-player only, without anti-cheat. Crashes, artifacts and added latency are possible. Keep Windows security protections enabled.
- **Version expérimentale non signée.** Utilisation en solo hors ligne uniquement, sans anti-triche. Des plantages, des défauts d’affichage ou une latence supplémentaire sont possibles. Garde les protections Windows actives.
- This independent project includes no game, launcher or third-party graphics binaries. / Ce projet indépendant ne contient ni jeu, ni lanceur, ni module graphique tiers.

## Components / Composants

Setup checks both downloads against pinned SHA-256 hashes before extraction. It also supports the original local archives listed in the guides. / L’outil vérifie les empreintes SHA-256 avant extraction. Les archives d’origine indiquées dans les guides peuvent aussi être utilisées en local.

- [OptiScaler 10.0.0-pre1 · ce7aba6e](https://github.com/optiscaler/OptiScaler-nightly/releases/tag/nightly-20261217)
- [MFG Unlocker 1.7.3](https://github.com/dashdogy/MFG-Unlocker/releases/tag/v1.7.3)

## Build / Compilation

Run [compiler.cmd](compiler.cmd) on Windows with the .NET Framework x64 compiler installed. / Exécute [compiler.cmd](compiler.cmd) sous Windows avec le compilateur .NET Framework x64 installé.

Before posting an issue, remove personal paths and account names. Keep backups private. / Avant de signaler un problème, masque les chemins personnels et les noms de compte. Ne publie pas tes copies de secours.
