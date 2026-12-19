# En place !

**Préparez votre plan de classe et projetez les consignes du cours depuis une seule application.** Dessinez la salle, placez les élèves à la main ou à partir de vos règles, puis ajustez le résultat. Les outils de classe fonctionnent hors ligne.

[**Télécharger le ZIP**](https://github.com/Talobius/en-place/archive/refs/heads/main.zip) · [Prise en main](#prise-en-main) · [Sauvegardes](#sauvegardes)

## Démarrer

1. Téléchargez le ZIP puis extrayez **tout le dossier** dans un emplacement où vous pouvez écrire.
2. Sous Windows, ouvrez **En place.exe** avec Chrome ou Edge installé. Le lanceur reste accessible près de l’horloge pendant l’utilisation.
3. Essayez la classe fictive de 5ᵉ B. Vous pouvez explorer l’application sans saisir de données personnelles.

Vous pouvez aussi ouvrir **index.html** directement dans un navigateur récent. Dans ce mode, les données restent dans le profil du navigateur. Les sauvegardes automatiques sur disque et la connexion à Mon Nuage nécessitent le lanceur Windows.

## Prise en main

| Onglet | Que faire en premier ? |
| --- | --- |
| **Salles** | Réglez les dimensions en centimètres. Ajoutez tables, îlots, bureau, portes et fenêtres. Activez **Grille** pour afficher des points tous les 20 cm et des repères chaque mètre. |
| **Élèves** | Importez un export Pronote ou collez une liste avec un élève par ligne. Vérifiez l’aperçu, puis indiquez les contraintes utiles au placement. |
| **Plan de classe** | Choisissez la salle, lancez le placement et faites glisser un élève sur un autre pour les échanger. Un double-clic épingle une place pour le prochain placement. |
| **Hasard** | Décochez les absents du jour avant de lancer la roue, de former les groupes ou de générer un ordre de passage. |
| **Projection** | Combinez minuteur, consignes, signal de classe, groupes et tirage au sort. Utilisez le plein écran pour la classe. |

Pour montrer le plan aux élèves, utilisez **Projeter**. Les repères réservés au professeur sont masqués dans cette vue et à l’impression. Pour créer un PDF, choisissez **Imprimer / PDF** puis la destination PDF de votre navigateur.

## Sauvegardes

- **Avec le lanceur Windows**, les données sont enregistrées dans `donnees/` à côté du programme. Le lanceur conserve jusqu’à 30 copies quotidiennes dans `donnees/sauvegardes/`.
- **Pour changer de poste ou mettre à jour l’application**, ouvrez **Sauvegarde → Enregistrer mes données dans un fichier**. Gardez cette copie à part. Sur le poste de destination, utilisez **Importer un fichier** et vérifiez les classes et dates avant de confirmer le remplacement.
- **Mon Nuage** est facultatif. Dans **Sauvegarde**, lancez la connexion à [Nuage](https://nuage.apps.education.fr/) et accordez l’accès dans le navigateur. La synchronisation dépend de la disponibilité du service et des droits de votre compte. La classe d’exemple est exclue des envois.

> Les fichiers de sauvegarde peuvent contenir des noms, des notes et des aménagements individuels. Conservez-les dans un espace autorisé et protégé. Ne les joignez jamais à un signalement public. Pour reproduire un problème, utilisez la classe fictive.

## Contenu du dépôt

L’interface, les styles et le code JavaScript se trouvent dans [index.html](index.html). Aucun outil de compilation n’est nécessaire pour modifier l’interface. Le dépôt fournit le lanceur Windows sous forme d’exécutable. Conservez le fichier `applis-pro.json`, les icônes et le dossier `polices/` à côté de l’application.

La police Lexend est fournie sous [licence SIL Open Font License](polices/OFL.txt).
