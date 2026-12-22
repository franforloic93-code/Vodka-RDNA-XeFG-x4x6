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
        {"Profil propre 1.5.0-pre.2 · RDNA3 12 Go","Clean 1.5.0-pre.2 profile · RDNA3 12 GB"},
        {"XeFG ×6 expérimental","Experimental XeFG ×6"},
        {"Profil testé RX 7700 XT 12 Go : FSR 4 natif, shaders 0.8.1, budget VRAM préservé, garde indirecte. Ne pas utiliser sur une carte 8 Go.","Profile tested on RX 7700 XT 12 GB: native FSR 4, 0.8.1 shaders, existing VRAM budget preserved, indirect guard. Do not use on an 8 GB card."},
        {"Coché : XeFG ×6. Décoché : XeFG ×4.","Checked: XeFG ×6. Unchecked: XeFG ×4."},
        {"FSR 4 natif","Native FSR 4"},
        {"XeFG ×6 fixe","Fixed XeFG ×6"},
        {"Shaders 0.8.1 · budget VRAM préservé · test RDNA3 12 Go.","0.8.1 shaders · VRAM budget preserved · RDNA3 12 GB test."},
        {"OptiScaler 10 · FSR FG ×2 · profil propre · sauvegarde","OptiScaler 10 · FSR FG ×2 · clean profile · backup"},
        {"Sélectionnez le dossier shader-replace extrait du ZIP VODKA v0.8.1 (182 fichiers). Lien dans le guide.","Select the shader-replace directory extracted from the VODKA v0.8.1 ZIP (182 files). Link in the guide."},
        {"Appliquer le profil propre VODKA 1.5.0-pre.2 testé sur RX 7700 XT 12 Go ?","Apply the clean VODKA 1.5.0-pre.2 profile tested on RX 7700 XT 12 GB?"},
        {"FSR 4 natif + FSR FG ×2, XeFG externe, shaders 0.8.1 vérifiés, budget VRAM préservé (12 Go ou plus), garde indirecte et désactivation du MFG natif. Les autres réglages graphiques et sauvegardes restent inchangés. Le ×6 est expérimental.","Native FSR 4 + FSR FG ×2, external XeFG, verified 0.8.1 shaders, existing VRAM budget preserved (12 GB or more), indirect guard and native MFG disabled. Other graphics settings and saved games remain unchanged. ×6 is experimental."},
        {"Une copie de secours sera créée avant les changements. L’outil ne lancera pas le jeu.","A backup will be created before changes. The tool will not launch the game."},
        {"Après une partie, cliquez sur Vérifier pour contrôler la génération. Restaurer annule la dernière installation de ce profil.","After playing, click Verify to check frame generation. Restore undoes the last installation of this profile."},
        {"Pack 0.8.1 verrouillé","0.8.1 pack locked"},
        {"Le profil propre est réservé à VODKA 1.5.0-pre.2.","The clean profile is limited to VODKA 1.5.0-pre.2."},
        {"Le manifeste des shaders 0.8.1 manque.","The 0.8.1 shader manifest is missing."},
        {"Manifeste de shaders invalide.","Invalid shader manifest."},
        {"Manifeste de shaders incomplet.","Incomplete shader manifest."},
        {"Placez les shaders 0.8.1 dans un dossier externe à Vodka.","Place the 0.8.1 shaders in a folder outside Vodka."},
        {"Sélectionnez le dossier shader-replace 0.8.1 (182 fichiers).","Select the 0.8.1 shader-replace folder (182 files)."},
        {"Le pack 0.8.1 doit contenir exactement 182 fichiers.","The 0.8.1 pack must contain exactly 182 files."},
        {"Shader 0.8.1 différent ou inconnu : ","Different or unknown 0.8.1 shader: "},
        {"Runtime XeSS de Vodka non conforme au profil testé : ","Vodka XeSS runtime differs from the tested profile: "},
        {"Profil propre appliqué. Lancez Prepare Shaders une fois, puis jouez. Le ×6 reste expérimental. Vérifier contrôle le dernier lancement.","Clean profile applied. Run Prepare Shaders once, then play. ×6 remains experimental. Verify checks the latest launch."},
        {"Fichiers conformes. Aucun journal de jeu trouvé. Le ×6 reste à confirmer.","Files verified. No game log found. ×6 remains unconfirmed."},
        {"Fichiers conformes. Lancez une partie pour vérifier le ×6.","Files verified. Play a session to check ×6."},
        {"Fichiers conformes. Il manque une session récente de ce Vodka dans le journal. Le ×6 reste à confirmer.","Files verified. No recent session for this Vodka installation in the log. ×6 remains unconfirmed."},
        {"Profil différent du ×6 attendu. À vérifier : ","The profile differs from expected ×6 settings. Check "},
        {" · Crash GPU détecté. Vodka peut désactiver la génération au prochain lancement (mode de secours)."," · GPU crash detected. Vodka may disable frame generation on the next launch (safe start)."},
        {" · Mode de secours : génération désactivée pour ce lancement."," · Safe start: frame generation disabled for this launch."},
        {" · XeFG ×6 détecté. Cinq images interpolées demandées. "," · XeFG ×6 detected. Five interpolated frames requested. "},
        {". Le ×6 fixe reste à vérifier.",". Fixed ×6 still needs verification."},
        {" · ×6 non confirmé. "," · ×6 unconfirmed. "},
        {"Le journal ne confirme pas cinq images interpolées.","The log does not confirm five interpolated frames."},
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
        "Shader 0.8.1 différent ou inconnu : ",
        "Runtime XeSS de Vodka non conforme au profil testé : ",
        "Profil différent du ×6 attendu. À vérifier : ",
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
            return (translations.ContainsKey(prefix)?translations[prefix]:prefix)+raw.Substring(prefix.Length);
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
                " · Crash GPU détecté. Vodka peut désactiver la génération au prochain lancement (mode de secours).",
                " · Mode de secours : génération désactivée pour ce lancement.",
                " · XeFG ×6 détecté. Cinq images interpolées demandées. ",
                ". Le ×6 fixe reste à vérifier.",
                " · ×6 non confirmé. ",
                "Le journal ne confirme pas cinq images interpolées.",
                " · XeFG ×4 détecté. MFG Unlocker chargé, XeFG activé et trois images interpolées demandées. ",
                "Dernier état enregistré en pause.",
                " · Dernier réglage XeFG détecté : ×",
                ". Le ×4 fixe reste à vérifier.",
                " · ×4 non confirmé. ",
                "Chargement de MFG Unlocker non retrouvé.",
                "Activation de XeFG non retrouvée.",
                "Le journal ne confirme pas trois images interpolées.",
                " Contrôlez avec Inser en jeu.",
            })if(translations.ContainsKey(part))raw=raw.Replace(part,translations[part]);
        }
        return raw;
    }
}
}
