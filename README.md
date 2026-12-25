# En place !

**Préparez votre plan de classe et projetez les consignes du cours depuis une seule application.** Dessinez la salle, placez les élèves à la main ou à partir de vos règles, puis ajustez le résultat. Les outils de classe fonctionnent hors ligne.

[**⬇ Télécharger En place ! pour Windows (ZIP)**](https://github.com/Talobius/en-place/releases/latest/download/En-place-Windows.zip) · [Toutes les versions](https://github.com/Talobius/en-place/releases) · [Prise en main](#prise-en-main) · [Sauvegardes](#sauvegardes)

## Clé USB

[**Télécharger l’édition portable Windows**](https://github.com/Talobius/en-place/releases/latest/download/En-place-Portable.zip). Décompressez le dossier sur la clé, lancez **En place.exe** depuis celle-ci et vérifiez la mention **Portable**. Pour reprendre des classes, utilisez **Sauvegarde → Récupérer mes données**. Attendez le point vert, fermez la fenêtre puis éjectez la clé.

Les classes et les sauvegardes quotidiennes sont à côté du lanceur. Cette édition ne synchronise rien et lance Chrome ou Edge avec un profil temporaire sur le même support. Les dessins et les annulations sont temporaires. Les JSON sont en clair. Protégez la clé et gardez une copie séparée. Les traces système, le presse-papiers, les impressions, les exports volontaires et les données des anciennes versions ne sont pas effacés.

Dans Sauvegarde, « Vérifier les mises à jour » consulte GitHub uniquement au clic, sans envoyer les classes. Si une version est disponible, télécharge le ZIP, attends le point vert, ferme En place ! et sauvegarde ton dossier. Décompresse le ZIP à part. Remplace uniquement En place.exe dans ton dossier habituel. Garde le dossier donnees.

« Récupérer mes données » accepte un ancien dossier ou une sauvegarde JSON. Compare les classes et les dates avant de confirmer. La copie précédant la dernière récupération est dans donnees/sauvegardes/avant-recuperation.json.

## Démarrer avec l’édition classique

1. Téléchargez le ZIP puis extrayez **tout le dossier** dans un emplacement où vous pouvez écrire.
2. Sous Windows, ouvrez **En place.exe** avec Chrome ou Edge installé. Le lanceur reste accessible près de l’horloge pendant l’utilisation.
3. Essayez la classe fictive de 5ᵉ B. Vous pouvez explorer l’application sans saisir de données personnelles.

La version Windows contient uniquement **En place.exe** et **Lisez-moi.txt**. Les polices, les icônes et l’interface sont intégrées. Aucun autre lanceur n’est requis.

Depuis les sources du dépôt, vous pouvez aussi ouvrir **index.html** directement dans un navigateur récent. Dans ce mode, les données restent dans le profil du navigateur. Les sauvegardes automatiques sur disque et la connexion à Mon Nuage nécessitent le lanceur Windows.

## Prise en main

| Onglet | Que faire en premier ? |
| --- | --- |
| **Salles** | Réglez les dimensions dans **Gérer la salle**. Ajoutez tables, îlots, bureau, portes et fenêtres. Activez **Grille** pour afficher des points tous les 20 cm et des repères chaque mètre. Le bouton **Aimantation** est activé à chaque ouverture. Cliquez dessus pour le désactiver. Ralentissez près d’une rangée ou d’une colonne pour aligner les meubles, puis écartez-les pour les libérer. Maintenez **Alt** pour suspendre cette aide. |
| **Élèves** | Importez un export Pronote ou collez une liste avec un élève par ligne. Vérifiez l’aperçu, puis indiquez les contraintes utiles au placement. |
| **Plan de classe** | Choisissez la salle, cliquez sur **Placer** (cochez « Nouveaux voisins » pour éviter les places et les voisins d’avant) et faites glisser un élève sur un autre pour les échanger. Un double-clic épingle une place pour le prochain placement. |
| **Hasard** | Décochez les absents du jour avant de lancer la roue, de former les groupes ou de générer un ordre de passage. |
| **Projection** | Combinez minuteur, consignes, signal de classe, groupes et tirage au sort. Utilisez le plein écran pour la classe. |

Pour montrer le plan aux élèves, utilisez **Projeter** : il s’affiche toujours dans leur sens, tableau en haut. Les repères réservés au professeur sont masqués dans cette vue et à l’impression. Pour créer un PDF, choisissez **Imprimer / PDF** puis la destination PDF de votre navigateur.

## En cours

- **Changement de salle** — Ouvrez le plan déjà préparé pour cette salle ou créez-en un pour garder les places et les épingles du premier. « Remplacer le plan actuel » relance le placement.
- **Élève en retard** — Cochez sa présence dans Hasard. Si les groupes sont déjà formés, l’élève apparaît dans « À répartir ». Glissez son prénom sur un groupe ou cliquez dessus pour choisir. Dans l’ordre de passage, « Ajouter à la fin » conserve les passages déjà effectués.
- **Fin de projection** — Les repères et règles individuels restent masqués en fermant le plan projeté. Après avoir coupé la projection, cliquez sur « Infos prof » pour les retrouver. Ils sont aussi masqués à chaque ouverture de l’appli.
- **Entre deux cours** — Le tableau reste commun aux classes. « Vider le tableau » retire les modules et les dessins et arrête les minuteurs après confirmation. Les groupes, les plans et les classes sont conservés.

## Raccourcis utiles

- **Plan** — Saisissez quelques lettres du nom ou du prénom pour repérer un élève. Survolez une règle non respectée pour retrouver les places concernées.
- **Salles** — Sélectionnez une table et tournez la molette dessus pour la faire pivoter de 45° par cran. Tracez un rectangle depuis le sol ou maintenez **Ctrl** en cliquant sur les meubles. Alignez la sélection en ligne ou en colonne. À partir de trois meubles, vous pouvez répartir les espaces. **Ctrl + D** duplique la sélection. **Verrouiller** empêche les déplacements involontaires. Un contour orange signale un chevauchement de plateaux sans bloquer le déplacement.
- **Projection** — Double-cliquez sur le titre d’un module pour l’agrandir. **Échap** rétablit sa taille. **Masquer** dissimule les outils et, avec une souris, les commandes réapparaissent au survol.
- **Annuler et rétablir** — Utilisez **Ctrl + Z** puis **Ctrl + Y** pour revenir sur une modification du plan ou de la salle et la rétablir.

## Sauvegardes

**Poste partagé** — Gardez le programme et son dossier de données dans un espace personnel protégé. Deux utilisateurs du même dossier retrouvent les mêmes classes, même avec des navigateurs différents. Utilisez aussi un profil de navigateur personnel pour les copies locales et les dessins. Le chemin du dossier figure dans **Sauvegarde**.

Le point du bouton **Sauvegarde** indique l’état local. Il est orange pendant l’écriture, vert lorsqu’elle aboutit et rouge en cas d’échec. Survolez-le pour lire le détail. L’icône du nuage indique séparément l’état de la synchronisation.

- **Avec le lanceur Windows**, les données sont enregistrées dans `donnees/` à côté du programme. Le lanceur conserve jusqu’à 30 copies quotidiennes dans `donnees/sauvegardes/`.
- **Pour changer de poste ou mettre à jour l’application**, ouvrez **Sauvegarde → Enregistrer mes données dans un fichier**. Gardez cette copie à part. Sur le poste de destination, utilisez **Importer un fichier** et vérifiez les classes et dates avant de confirmer le remplacement.
- **Mon Nuage** est facultatif. Dans **Sauvegarde**, lancez la connexion à [Nuage](https://nuage.apps.education.fr/) et accordez l’accès dans le navigateur. La synchronisation dépend de la disponibilité du service et des droits de votre compte. La classe d’exemple est exclue des envois.

> Les fichiers de sauvegarde peuvent contenir des noms, des notes et des aménagements individuels. Conservez-les dans un espace autorisé et protégé. Ne les joignez jamais à un signalement public. Pour reproduire un problème, utilisez la classe fictive.

## Contenu du dépôt

L’interface, les styles et le code JavaScript se trouvent dans [index.html](index.html). Aucun outil de compilation n’est nécessaire pour modifier l’interface. Le [code du lanceur](lanceur/EnPlace.cs) est fourni dans ce dépôt.

Sous Windows, exécutez [lanceur\\construire.cmd](lanceur/construire.cmd) depuis une copie complète des sources. Le script utilise le compilateur C# du .NET Framework 4.x et Windows PowerShell. Il produit `dist/En place/En place.exe` et `dist/En-place-Windows.zip`. Il génère aussi `dist/En-place-Portable.zip` avec la variante PORTABLE. Chaque ZIP ne contient que le programme et son guide. Relancez la compilation après chaque modification de l’interface.

La police Lexend est fournie sous [licence SIL Open Font License](polices/OFL.txt).
