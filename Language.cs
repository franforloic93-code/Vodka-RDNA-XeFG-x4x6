using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;

namespace ProfilRadeon {
// Only the setup UI is translated. Log markers, configuration fields, paths and
// the install/restore engine retain their original format.
internal sealed class Language {
    readonly string file;
    public bool English {get;private set;}
    public Language(string settingsFolder) {
        file=Path.Combine(settingsFolder,"language.txt");
        English=CultureInfo.CurrentUICulture.TwoLetterISOLanguageName!="fr";
        try {
            Util.Safe(file);
            if(!File.Exists(file) || new FileInfo(file).Length>12)return;
            string code=File.ReadAllText(file).Trim();
            if(code=="fr"||code=="en")English=code=="en";
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    public bool Choose(bool english) {
        English=english;
        try{
            Util.Safe(file);
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllText(file,english?"en":"fr",Util.Utf);
            return true;
        }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
    }
    static readonly Dictionary<string,string> translations=new Dictionary<string,string>(StringComparer.Ordinal) {
        {ManualGame.VariantChanged,"The LARP More Better engine has changed. Click its button again before installing."},
        {"Choisir larp-launcher.exe ou le moteur du jeu dans bin","Choose larp-launcher.exe or the game engine in bin"},
        {"Choisir le .exe du jeu, larp-launcher.exe ou le fichier launcher-config.json de VODKA RDNA.","Choose the game .exe, larp-launcher.exe or the VODKA RDNA launcher-config.json file."},
        {"CIBLE DU PROFIL","PROFILE TARGET"},
        {ManualGame.Shared,"This folder also contains a launcher. Choose a separate game runtime installation."},
        {"JEU SÉLECTIONNÉ","SELECTED GAME"},
        {"Choisir le .exe du jeu ou le fichier launcher-config.json de VODKA RDNA.","Choose the game .exe or the VODKA RDNA launcher-config.json file."},
        {"Choisissez un lanceur ci-dessus. Si le jeu reste introuvable, utilisez « Parcourir… » pour sélectionner son exécutable.","Choose a launcher above. If the game cannot be found, use Browse to select its executable."},
        {"Installation introuvable. Utilisez « Parcourir… » ou choisissez un autre lanceur.","Installation not found. Use Browse or choose another launcher."},
        {"OptiScaler 10  +  MFG Unlocker 1.7.3     ·     78 Mo     ·     SHA-256     ·     Sauvegarde","OptiScaler 10  +  MFG Unlocker 1.7.3     ·     78 MB     ·     SHA-256     ·     Backup"},
        {"Jeu Windows x64|*.exe|Configuration Vodka RDNA|launcher-config.json","Windows x64 game|*.exe|Vodka RDNA configuration|launcher-config.json"},
        {"Sélectionner","Select"},
        {"Annuler","Cancel"},
        {"Choisir le fichier .exe du jeu compatible, pas celui du lanceur.","Select the compatible game's .exe file instead of the launcher."},
        {"Solo hors ligne sans anti-triche et FSR FG ×2 activé","Offline single-player, no anti-cheat and FSR FG ×2 enabled"},
        {"ENTRÉE DU JEU","GAME INPUT"},
        {"Réglages du jeu","Game settings"},
        {"Inser ouvre OptiScaler. Page ↑ affiche les FPS. Le jeu garde ses réglages.","Insert opens OptiScaler. Page Up shows FPS. Game settings stay unchanged."},
        {"Vérifier les fichiers et le profil OptiScaler sur disque.","Check the installed files and OptiScaler profile."},
        {"Détection automatique. Maj + clic pour changer d’installation.","Automatic detection. Shift + click to change installation."},
        {"Ce fichier ne correspond pas au lanceur choisi. Utilisez le bouton Parcourir pour un autre jeu.","This file does not match the selected launcher. Use Browse for a different game."},
        {"Ce choix est actif mais n’a pas pu être mémorisé.","This choice is active but could not be saved."},
        {"JEU DÉTECTÉ","GAME DETECTED"},
        {"MODE MANUEL","MANUAL MODE"},
        {"Vérifiez les fichiers ou restaurez la copie de ce dossier avant de réinstaller.","Verify the files or restore this folder’s backup before reinstalling."},
        {"Fermez le jeu et le lanceur. Activez FSR FG ×2 dans leurs réglages. Le shader 39f0 et la correction à grande vitesse restent réservés à VODKA RDNA.","Enable FSR FG ×2 in the game or launcher, then close both. The 39f0 shader and the high-speed setting are exclusive to VODKA RDNA."},
        {"Jeu à vérifier","Check game selection"},
        {"Choisir une installation","Choose an installation"},
        {"Choisir le jeu DX12 qui effectue le rendu","Select the DX12 game executable that renders the frames"},
        {"Jeu Windows x64|*.exe","Windows x64 game|*.exe"},
        {"Installer OptiScaler et MFG Unlocker pour ce jeu uniquement ?","Install OptiScaler and MFG Unlocker for this game only?"},
        {"Ce mode expérimental ajoute les modules à côté du jeu. Il conserve les réglages du lanceur et du jeu. Une copie de secours permettra de restaurer les fichiers. Le ×6 dépend du jeu et du pilote.","This experimental mode adds modules next to the game. It preserves game and launcher settings and makes a backup for restoration. ×6 availability depends on the game and driver."},
        {ManualGame.InvalidExe,"Select the x64 game executable, rather than a launcher, utility or installer."},
        {ManualGame.Missing,"No x64 FSR FG DX12 runtime found. Install FidelityFX through the launcher and check the game folder."},
        {ManualGame.Reserved,"Use the VODKA RDNA button and launcher-config.json for this installation."},
        {ManualGame.Conflict,"A profile or module is already installed here. Restore it using its original tool first."},
        {ManualGame.Offline,"Protected game detected. Use offline single-player only, without anti-cheat."},
        {ManualGame.Closed,"Close the selected game and its launcher before changing files."},
        {ManualGame.Confirm,"Confirm offline single-player mode and FSR FG ×2 in the game."},
        {ManualGame.Wrong,"This backup belongs to a different executable. Choose the original game."},
        {ManualGame.Only,"VODKA RDNA only."},
        {ManualGame.Installed,"×4 profile installed. Enable FSR FG ×2 in the launcher or game. Insert opens OptiScaler and Page Up shows FPS."},
        {ManualGame.Verified,"Files and ×4 profile verified. Use Insert in game to check XeFG output. This check does not measure FPS."},
        {ManualGame.Changed,"OptiScaler settings differ from ×4. If you chose ×6, press Insert to verify output."},
        {ManualGame.Incomplete,"OptiScaler or MFG files are missing or modified. Check the game folder."},
        {"SHADER AMD   ·   39F0   ·   BÊTA","AMD SHADER   ·   39F0   ·   BETA"},
        {"Ajouter le shader","Add shader"},
        {"Retirer","Remove"},
        {"Générer le shader depuis le cache local sans modifier le profil ×4 ou ×6.","Build the shader from your local cache without changing your ×4 or ×6 profile."},
        {"Sauvegarder et retirer uniquement le shader corrigé.","Back up and remove only the optimized shader."},
        {"Vérifiez le dossier RDNA","Check the RDNA folder"},
        {"Générer le shader AMD dans ce dossier à partir du cache local ?\n\nCe test cible un seul calcul. Il ne corrige pas la saturation de la mémoire vidéo en natif. Aucun réglage XeFG ne sera modifié.","Build the AMD shader in this folder from your local cache?\n\nThis test targets one compute shader. It cannot prevent VRAM exhaustion at native resolution. Your XeFG settings will stay unchanged."},
        {"Sauvegarder et retirer ce shader ? Seul le fichier à l’empreinte vérifiée sera retiré, même si vous l’avez installé manuellement.","Back up and remove this shader? Only the verified file will be removed, including a matching file you installed manually."},
        {"Shader AMD · 39f0","AMD shader · 39f0"},
        {"Génération locale et vérification du shader…","Building and verifying the shader locally…"},
        {"Sauvegarde du shader…","Backing up the shader…"},
        {"Dossier de shaders absent","Shader folder missing"},
        {"Non installé","Not installed"},
        {"Présent · SHA-256 vérifié","Present · SHA-256 verified"},
        {"Autre shader · protégé","Different shader · protected"},
        {"Installez les shaders dans le lanceur RDNA avant de continuer.","Install the shaders in the RDNA launcher first."},
        {"Le pack officiel gère déjà ce shader. Aucune modification.","The official pack already manages this shader. No changes made."},
        {"Le shader généré est différent du shader validé. Installation annulée.","Generated shader differs from the verified shader. Installation cancelled."},
        {"Échec du contrôle du shader installé.","Installed shader verification failed."},
        {"Shader absent ou différent. Aucun fichier supprimé.","Shader missing or different. No files removed."},
        {"Échec de la copie de secours du shader.","Shader backup failed."},
        {"Shader retiré et sauvegardé. Le profil XeFG est inchangé.","Shader backed up and removed. Your XeFG profile is unchanged."},
        {"Générateur manquant ou modifié. Extrayez le ZIP complet.","Missing or modified generator. Extract the entire ZIP."},
        {"Cache absent. Jouez une partie, quittez le jeu et réessayez.","Cache missing. Play a session, exit the game and retry."},
        {"Le générateur a dépassé le délai de trois minutes.","The generator exceeded the three-minute timeout."},
        {"Shader introuvable. Jouez une partie, quittez le jeu et réessayez.","Shader not found. Play a session, exit the game and retry."},
        {"Cache illisible ou incompatible. Aucune modification.","Unreadable or incompatible cache. No changes made."},
        {"Échec de la génération du shader. Aucune modification.","Shader generation failed. No changes made."},
        {"Le shader corrigé est déjà présent. SHA-256 vérifié.","Optimized shader already present. SHA-256 verified."},
        {"Un autre shader occupe cet emplacement. Il sera conservé.","Another shader already exists at this location. It will be preserved."},
        {"Version non validée. Utilisez la version x64 standard de RDNA 1.4.2-pre.3.","Unsupported build. Use the standard x64 release of RDNA 1.4.2-pre.3."},
        {"Shader installé. Relancez le jeu. Les réglages graphiques et XeFG sont inchangés.","Shader installed. Restart the game. Your graphics and XeFG settings are unchanged."},
        {"Profil expérimental","Experimental profile"},
        {"DOSSIER DE VODKA RDNA","VODKA RDNA FOLDER"},
        {"Parcourir…","Browse…"},
        {"Choisir le fichier launcher-config.json du lanceur RDNA.","Choose the RDNA launcher’s launcher-config.json file."},
        {"IMAGE","UPSCALING"},
        {"ENTRÉE VODKA","VODKA INPUT"},
        {"SORTIE OPTISCALER","OPTISCALER OUTPUT"},
        {"FSR Ultra qualité","FSR Ultra Quality"},
        {"XeFG ×4 fixe","Fixed XeFG ×4"},
        {"Garder la génération d’images active à grande vitesse","Keep frame generation active at high speed"},
        {"Coché = LARP_FG_PAUSE_SPEED à 0. Décoché = réglage actuel conservé.","Checked sets LARP_FG_PAUSE_SPEED to 0. Unchecked keeps the current value."},
        {"Si des traînées réapparaissent, restaurez le profil puis décochez cette option.","If ghosting returns, restore the previous profile and reinstall with this option off."},
        {"OptiScaler 10 préversion 1   +   MFG Unlocker 1.7.3","OptiScaler 10 preview 1   +   MFG Unlocker 1.7.3"},
        {"GitHub  ·  78 Mo  ·  Contrôle SHA-256  ·  Copie de secours avant modification","GitHub  ·  78 MB  ·  SHA-256 verification  ·  Backup before installation"},
        {"Installer le ×4","Install ×4"},
        {"Vérifier","Verify"},
        {"Vérifier les fichiers et le dernier lancement dans le journal de Vodka.","Check the files and the latest game session in the Vodka log."},
        {"Annuler la dernière installation faite par cet outil.","Undo the last installation made by this tool."},
        {"COPIE DE SECOURS DISPONIBLE","BACKUP AVAILABLE"},
        {"PRÊT À INSTALLER","READY TO INSTALL"},
        {"Après une partie, cliquez sur Vérifier pour contrôler le ×4. Restaurer annule la dernière installation de ce profil.","After playing, click Verify to check ×4. Restore undoes the last installation for this profile."},
        {"Fermez le jeu et le lanceur. Le profil est expérimental et peut provoquer des artefacts ou des plantages. Utilisez-le en mode solo hors ligne.","Close the game and launcher. This experimental profile may cause visual artifacts or crashes. Use it in offline single-player mode only."},
        {"Profil RDNA à vérifier","Check your RDNA profile"},
        {"DÉTECTION","PROFILE DETECTION"},
        {"Choisir le fichier launcher-config.json de Vodka RDNA","Choose the Vodka RDNA launcher-config.json file"},
        {"Configuration Vodka RDNA|launcher-config.json","Vodka RDNA configuration|launcher-config.json"},
        {"EN COURS","IN PROGRESS"},
        {"PROFIL MODIFIÉ","PROFILE CHANGED"},
        {"Le dossier actif a changé. Vérifiez le chemin affiché et choisissez de nouveau votre action.","The active folder has changed. Check the path above and select your action again."},
        {"Revenir à la configuration précédant la dernière installation ?\n\nLes fichiers ajoutés seront retirés et les fichiers remplacés seront restaurés. Les copies de secours seront conservées.","Restore the configuration you had before the last installation?\n\nThe tool will remove files it added and restore files it replaced. Your backups will be kept."},
        {"Restaurer le profil","Restore profile"},
        {"Installer les modules tiers OptiScaler et MFG Unlocker dans ce dossier ?\n\n","Install the third-party OptiScaler and MFG Unlocker modules in this folder?\n\n"},
        {"\n\nLe profil règle l’image sur FSR Ultra qualité et utilise FSR ×2 pour alimenter XeFG ×4. Le module MFG de Vodka sera désactivé s’il est actif.","\n\nThis profile sets upscaling to FSR Ultra Quality and uses FSR ×2 as the input for XeFG ×4. It turns off Vodka’s own MFG module if enabled."},
        {" La pause automatique à grande vitesse sera désactivée."," Frame generation will stay active at high speed."},
        {"\n\nUne copie de secours sera créée avant les changements. L’outil ne lancera pas le jeu.","\n\nThe tool will back up affected files before making changes. You will need to start the game yourself."},
        {"Confirmer l’installation","Confirm installation"},
        {"Préparation…","Preparing…"},
        {"INSTALLATION","INSTALLATION"},
        {"RESTAURATION","RESTORE"},
        {"VÉRIFICATION","VERIFICATION"},
        {"À VÉRIFIER","CHECK REQUIRED"},
        {"Téléchargement impossible. Vérifiez Internet ou utilisez les archives locales indiquées dans le guide.\n","Download failed. Check your internet connection or use the local archives listed in the guide.\n"},
        {"Chemin trop long pour Windows. Choisissez un dossier RDNA plus court depuis le lanceur et réessayez.","The path is too long for Windows. Choose a shorter RDNA folder path in the launcher and try again."},
        {"OPÉRATION INTERROMPUE","OPERATION STOPPED"},
        {"Profil XeFG ×4","XeFG ×4 profile"},
        {"Le programme est déjà ouvert.","The setup is already running."},
        {"Vérification de l’archive locale ","Verifying local archive "},
        {"Téléchargement depuis GitHub · ","Downloading from GitHub · "},
        {"Adresse de téléchargement inattendue.","Unexpected download address."},
        {"Téléchargement interrompu.","Download interrupted."},
        {"La taille reçue est incorrecte.","Unexpected download size."},
        {"Archive manquante ou empreinte SHA-256 incorrecte. Vérifiez le fichier ","Missing archive or incorrect SHA-256 checksum. Check the file "},
        {"Délai dépassé pendant l’extraction.","Extraction timed out."},
        {"Extraction des deux archives vérifiées…","Extracting both verified archives…"},
        {"Windows ne peut pas extraire le .7z. Installez 7-Zip x64 depuis 7-zip.org puis réessayez.","Windows cannot extract this .7z archive. Install 7-Zip x64 from 7-zip.org and try again."},
        {"Module MFG inattendu.","Unexpected MFG module."},
        {"Contrôle du fichier impossible · ","Could not verify the file · "},
        {"Les 19 fichiers extraits sont conformes.","All 19 extracted files passed verification."},
        {"Chemin Windows local attendu. Vérifiez les chemins dans Vodka RDNA.","A local Windows path is required. Check the paths in Vodka RDNA."},
        {"Lien ou jonction détecté. Choisissez un dossier local classique.\n","Link or junction detected. Choose a regular local folder.\n"},
        {"Configuration JSON invalide.","Invalid JSON configuration."},
        {"Champ de configuration absent ou invalide · ","Missing or invalid configuration field · "},
        {"Fichier de réglages trop volumineux · ","Settings file too large · "},
        {"Fichier modifié pendant l’opération · ","File modified during the operation · "},
        {"Copie incomplète · ","Incomplete copy · "},
        {"Le fichier a changé · ","File changed · "},
        {"Section en double · ","Duplicate section · "},
        {"Réglage en double · ","Duplicate setting · "},
        {"Ouvrez Vodka RDNA une première fois, configurez le jeu puis fermez le lanceur. Sélectionnez son launcher-config.json si nécessaire.","Open Vodka RDNA, configure the game and close the launcher. If needed, click Browse and select its launcher-config.json file."},
        {"Ce profil ne pointe pas vers vodka.exe et vodka-launcher.exe. Configurez d’abord le lanceur RDNA.","This profile does not point to vodka.exe and vodka-launcher.exe. Configure the RDNA launcher first."},
        {"Impossible de confirmer Vodka RDNA avec son README.md. Utilisez le dossier RDNA complet. Les autres versions, dont Americas, sont exclues.","Could not confirm Vodka RDNA using README.md. Select a complete RDNA installation. Other versions, including Americas, are unsupported."},
        {"Dossier de données introuvable. Vérifiez le chemin des données dans Vodka RDNA.","Data folder missing. Check the data path in Vodka RDNA."},
        {"Chemins de données incohérents.","Inconsistent data paths."},
        {"Entrée de sauvegarde inconnue.","Unknown backup entry."},
        {"Fermez le jeu et le lanceur Vodka, puis réessayez. Aucune application ne sera fermée automatiquement.","Close the game and the Vodka launcher, then try again. This tool will not close any applications."},
        {"FSR manque dans Vodka RDNA. Dans Composants, installez AMD FidelityFX puis quittez Vodka.","FSR is missing in Vodka RDNA. Install AMD FidelityFX under Runtimes, then quit Vodka."},
        {"Autre module détecté · ","Another module was found · "},
        {". Vérifiez son rôle avant de continuer. Ce fichier sera conservé.",". Check what it does before continuing. This file will be kept."},
        {"Un autre plugin est présent. Vérifiez le conflit possible.\n","Another plugin is present. Check for a possible conflict.\n"},
        {"Un dossier occupe un emplacement requis.\n","A folder is in the way of a required file.\n"},
        {"OptiScaler.ini est déjà présent sans dxgi.dll. Vérifiez l’installation existante.","OptiScaler.ini is already present without dxgi.dll. Check the existing installation."},
        {"Conflit avec un fichier différent. Il ne sera pas remplacé.\n","A different file already exists. It will be left untouched.\n"},
        {"Une option personnalisée de Vodka peut prendre la priorité · ","A custom Vodka option may take priority · "},
        {". Vérifiez-la avant d’installer.",". Check it before installing."},
        {"Désactivez DLSS INT8 dans Vodka avant de continuer.","Turn off DLSS INT8 in Vodka before continuing."},
        {"Chemin de plugins personnalisé dans OptiScaler. Vérifiez ce réglage.","OptiScaler uses a custom plugin path. Check this setting."},
        {"Fichier manquant · ","Missing file · "},
        {"Un autre logiciel a modifié ","Another application has modified "},
        {"Échec de la copie de secours · ","Backup failed · "},
        {"Échec du contrôle · ","Verification failed · "},
        {"Simulation d’interruption.","Simulated interruption."},
        {"Restauration à terminer pour ","The following files still need to be restored · "},
        {".\nCopie de secours : ",".\nBackup location · "},
        {"\nLes écritures effectuées ont été annulées.","\nAll changes have been rolled back."},
        {"Vérification du profil, de FSR et des modules présents…","Checking the profile, FSR and installed modules…"},
        {"Le dossier actif a changé. Relancez le programme.","The active folder has changed. Restart the setup."},
        {"Tout est déjà en place. Aucun fichier modifié.","Everything is already in place. No files were changed."},
        {"Le dossier de sauvegarde existe déjà. Réessayez.","The backup folder already exists. Try again."},
        {"Sauvegarde des fichiers concernés…","Backing up affected files…"},
        {"Installation du profil XeFG ×4 et contrôle des copies…","Installing the XeFG ×4 profile and verifying files…"},
        {"Installation terminée. Lancez une partie avec Vodka RDNA, puis revenez sur « Vérifier ». En jeu, Inser ouvre OptiScaler et Page ↑ affiche les FPS.","Installation complete. Start a game in Vodka RDNA, then return here and click Verify. In game, press Insert to open OptiScaler and Page Up to show FPS."},
        {"Aucune installation à restaurer pour ce profil.","There is no installation to restore for this profile."},
        {"Le chemin de Vodka a changé depuis cette sauvegarde.","The Vodka path has changed since this backup."},
        {"Historique non conforme · ","Invalid backup history · "},
        {"Copie de secours absente ou modifiée · ","Backup missing or modified · "},
        {"Le fichier a changé depuis l’installation. Restauration interrompue pour le protéger.\n","This file has changed since installation. Restore stopped to protect it.\n"},
        {"État installé non vérifiable.","Could not verify the installed state."},
        {"Réglages déplacés · ","Settings moved · "},
        {"Restauration du profil précédent…","Restoring the previous profile…"},
        {"Profil précédent restauré. Les copies de secours restent disponibles. Les journaux, les caches et les sauvegardes de jeu sont conservés.","Previous profile restored. Your backups are still available. Logs, caches and game saves were preserved."},
        {"Contrôle des fichiers et du dernier lancement de Vodka…","Checking the files and the latest Vodka session…"},
        {"MFG chargé par Vodka","MFG loaded by Vodka"},
        {"Profil différent du ×4 attendu. À vérifier : ","The profile differs from the expected ×4 settings. Check "},
        {"Fichiers conformes. Aucun journal de jeu trouvé. Le ×4 reste à confirmer.","Files verified. No game log found. The ×4 setting remains unconfirmed."},
        {"Fichiers conformes. Lancez une partie pour vérifier le ×4.","Files verified. Play a session to check ×4."},
        {"Fichiers conformes. Il manque une session récente de ce Vodka dans le journal. Le ×4 reste à confirmer.","Files verified. The log has no recent session for this Vodka installation. The ×4 setting remains unconfirmed."},
        {"Session du ","Session on "},
        {" · XeFG ×4 détecté. MFG Unlocker chargé, XeFG activé et trois images interpolées demandées. "," · XeFG ×4 detected. MFG Unlocker loaded, XeFG activated and three interpolated frames requested. "},
        {"Dernier état enregistré en pause.","The last recorded state was paused."},
        {" · Dernier réglage XeFG détecté : ×"," · Latest XeFG setting detected · ×"},
        {". Le ×4 fixe reste à vérifier.",". Fixed ×4 still needs verification."},
        {" · ×4 non confirmé. "," · ×4 unconfirmed. "},
        {"Chargement de MFG Unlocker non retrouvé.","No log entry for MFG Unlocker loading."},
        {"Activation de XeFG non retrouvée.","No log entry for XeFG activation."},
        {"Le journal ne confirme pas trois images interpolées.","The log does not confirm three interpolated frames."},
        {" Contrôlez avec Inser en jeu."," Press Insert to check in game."},
        {"Restaurer","Restore"},
        {"Impossible de mémoriser la langue. Ce choix reste actif jusqu’à la fermeture du programme.","Could not save your language preference. Your choice will apply until you close this window."},
        {"Oui","Yes"},
        {"Non","No"},
    };

    // Messages with paths use only the fixed prefix. Never translate a filename.
    static readonly string[] prefixes={
        "Téléchargement impossible. Vérifiez Internet ou utilisez les archives locales indiquées dans le guide.\n",
        "Vérification de l’archive locale ",
        "Téléchargement depuis GitHub · ",
        "Archive manquante ou empreinte SHA-256 incorrecte. Vérifiez le fichier ",
        "Contrôle du fichier impossible · ",
        "Lien ou jonction détecté. Choisissez un dossier local classique.\n",
        "Champ de configuration absent ou invalide · ",
        "Fichier de réglages trop volumineux · ",
        "Fichier modifié pendant l’opération · ",
        "Copie incomplète · ",
        "Le fichier a changé · ",
        "Section en double · ",
        "Réglage en double · ",
        "Un autre plugin est présent. Vérifiez le conflit possible.\n",
        "Un dossier occupe un emplacement requis.\n",
        "Conflit avec un fichier différent. Il ne sera pas remplacé.\n",
        "Fichier manquant · ",
        "Un autre logiciel a modifié ",
        "Échec de la copie de secours · ",
        "Échec du contrôle · ",
        "Historique non conforme · ",
        "Copie de secours absente ou modifiée · ",
        "Le fichier a changé depuis l’installation. Restauration interrompue pour le protéger.\n",
        "Réglages déplacés · ",
    };
    public string T(string raw) {
        if(!English || String.IsNullOrEmpty(raw))return raw;
        string translated;
        if(translations.TryGetValue(raw,out translated))return translated;
        const string rollback="\nLes écritures effectuées ont été annulées.";
        if(raw.EndsWith(rollback,StringComparison.Ordinal))
            return T(raw.Substring(0,raw.Length-rollback.Length))+translations[rollback];
        foreach(var prefix in prefixes)if(raw.StartsWith(prefix,StringComparison.Ordinal))
            return translations[prefix]+raw.Substring(prefix.Length);
        if(raw.StartsWith("Autre module détecté · ",StringComparison.Ordinal))
            return raw.Replace("Autre module détecté · ",translations["Autre module détecté · "]).Replace(". Vérifiez son rôle avant de continuer. Ce fichier sera conservé.",translations[". Vérifiez son rôle avant de continuer. Ce fichier sera conservé."]);
        if(raw.StartsWith("Une option personnalisée de Vodka peut prendre la priorité · ",StringComparison.Ordinal))
            return raw.Replace("Une option personnalisée de Vodka peut prendre la priorité · ",translations["Une option personnalisée de Vodka peut prendre la priorité · "]).Replace(". Vérifiez-la avant d’installer.",translations[". Vérifiez-la avant d’installer."]);
        if(raw.StartsWith("Restauration à terminer pour ",StringComparison.Ordinal))
            return raw.Replace("Restauration à terminer pour ",translations["Restauration à terminer pour "]).Replace(".\nCopie de secours : ",translations[".\nCopie de secours : "]);
        if(raw.StartsWith("Profil différent du ×4 attendu. À vérifier : ",StringComparison.Ordinal))
            return raw.Replace("Profil différent du ×4 attendu. À vérifier : ",translations["Profil différent du ×4 attendu. À vérifier : "]).Replace("MFG chargé par Vodka",translations["MFG chargé par Vodka"]);
        if(raw.StartsWith("Session du ",StringComparison.Ordinal)) {
            foreach(var part in new[]{
                "Session du ",
                " · XeFG ×4 détecté. MFG Unlocker chargé, XeFG activé et trois images interpolées demandées. ",
                "Dernier état enregistré en pause.",
                " · Dernier réglage XeFG détecté : ×",
                ". Le ×4 fixe reste à vérifier.",
                " · ×4 non confirmé. ",
                "Chargement de MFG Unlocker non retrouvé.",
                "Activation de XeFG non retrouvée.",
                "Le journal ne confirme pas trois images interpolées.",
                " Contrôlez avec Inser en jeu.",
            })raw=raw.Replace(part,translations[part]);
        }
        return raw;
    }
}
}
