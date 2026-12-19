# Check-up d'En place ! et d'Applis Pro — 18 décembre 2026

J'ai relu tout le code (l'appli `www/en-place/index.html` et le lanceur `outils/ApplisPro.cs`) et testé chaque écran, y compris les cas limites. J'ai aussi regardé chaque écran à la taille d'un portable de collège (1366 × 768).

## 1. Bugs trouvés et corrigés

| Gravité | Problème | Corrigé |
|---|---|---|
| **Grave** | **« Restaurer » une sauvegarde ne faisait rien** : la fenêtre de confirmation se refermait toute seule, comme si on avait cliqué sur « Annuler ». | Oui |
| **Grave** | Même cause : **« Tout effacer et recharger l'exemple » ne faisait rien**. | Oui |
| **Grave** | **Deux fenêtres d'En place ! ouvertes en même temps s'écrasaient** : la fenêtre restée en arrière renvoyait sa vieille version au moindre clic et effaçait le travail fait dans l'autre (une salle modifiée, par exemple). Désormais chaque fenêtre reprend aussitôt ce que l'autre enregistre. | Oui |
| **Grave** (lanceur) | **Applis Pro plantait au démarrage si le port 8795 était déjà pris**, par exemple par la copie du PC quand on lance celle de la clé USB. Le passage au port suivant ne pouvait pas marcher. | Oui, **à recompiler** (voir §3) |
| Moyen | Avec Applis Pro installé à deux endroits (PC et clé), la copie gardée par le navigateur pouvait passer d'une installation à l'autre. Maintenant, chaque installation ne reprend que sa propre copie. | Oui |
| Moyen (lanceur) | Le serveur local acceptait de lire un dossier voisin de `www` dont le nom commence pareil (`www2`, `www.bak`…). | Oui, à recompiler |
| Faible | Ardoise sans aucune classe : « Nouveaux groupes » et « Mettre sur l'ardoise » plantaient. | Oui |
| Faible | Roue et tirage d'une classe vide : « Tout le monde est passé » au lieu de « Aucun élève dans cette classe » (ou « Personne de présent »). | Oui |
| Faible | La roue utilisait une police qui n'est plus chargée. | Oui |

## 2. Ergonomie améliorée

- **Nouveaux élèves placés tout seuls aux places libres.** Après un import ou un « Coller une liste » dans une classe déjà placée, les nouveaux s'assoient sur les places libres et **personne d'autre ne bouge**. Avant, ils attendaient dans « Non placés » sans qu'on le remarque. Un bouton « Les mettre aux places libres » fait la même chose à la main.
- **Plan de classe : barre d'outils sur 2 lignes au lieu de 3.**
  - « Projeter » et « Imprimer » sont passés en haut à droite.
  - Le menu des noms dit maintenant « Prénoms / Sans initiale / Noms complets ».
  - Le plan gagne de la hauteur, et les prénoms longs rétrécissent un peu plus avant d'être coupés : « Clément » était coupé sur un portable.
- **Élèves : un pictogramme par profil** (💬 ⚡ 🍃 🚀 🧩 🤝).
  - Le pictogramme est en couleur quand le profil est actif et grisé sinon. Le nom s'affiche au survol, et la légende est au-dessus du tableau.
  - Une ligne d'élève passe de 125 px à 80 px : la classe se parcourt beaucoup plus vite.
- **Salles : la salle tient dans l'écran.**
  - Les boutons « Ajouter » sont plus courts et tiennent sur une ligne.
  - Les actions sur la salle elle-même (par défaut, dupliquer, supprimer, utiliser pour mes plans) sont passées dans la colonne de gauche.
- **Contraintes entre élèves :** le second menu ne propose plus le même élève que le premier.

## 3. À faire de ton côté

**Recompiler le lanceur.** Applis Pro était ouvert pendant mon travail, donc je n'ai pas pu remplacer `Applis Pro.exe`. Le code est corrigé et j'ai testé une copie compilée à part.
1. Quitte Applis Pro (clic droit sur l'icône près de l'horloge → Quitter).
2. Double-clique sur `outils\construire.cmd`.

L'appli elle-même est déjà à jour : recharge simplement la page (F5).

## 4. Pistes d'amélioration (pas encore faites)

Classées de la plus utile à la moins utile, selon moi.

### Utiles en classe
1. ✅ *Fait le 18/12 : chaque classe a ses règles (tes anciens réglages ont été repris dans chacune) ; une nouvelle classe reprend les derniers réglages faits ; boutons « Appliquer à toutes mes classes » et « Réglages de départ ».* — **Règles propres à chaque classe.** Aujourd'hui les réglages « Règles par profil » (bavards, mixité, devant…) sont communs à toutes les classes. Une 6e et une 3e n'ont pas forcément les mêmes besoins.
2. ✅ *Fait le 18/12* — **Nouveau placement qui change vraiment les voisins.** Un bouton « Changer les places » qui évite de remettre les mêmes voisins que dans le plan précédent, pratique pour une rotation à chaque période.
3. ✅ *Fait le 18/12* — **Imprimer toutes les classes d'un coup** : un plan par page, pour la pochette du remplaçant ou la vie scolaire.
4. ✅ *Fait le 18/12* — **Le dessin de l'ardoise disparaît** si on change d'onglet ou recharge la page : on pourrait le garder.
5. ✅ *Fait le 18/12* — **Recherche d'un élève** dans l'onglet Élèves, utile au-delà de 30 élèves ou pour un groupe d'options.

### Données et confidentialité
6. ✅ *Fait le 18/12 : la police est dans `www/en-place/polices`, l'appli ne contacte plus Google.* — **Police d'écriture chargée chez Google.** Chaque ouverture demande la police Lexend à Google Fonts, ce qui transmet l'adresse IP de l'ordinateur à Google. C'est un point souvent relevé pour le RGPD dans les établissements. La police est libre (licence OFL) : on peut la mettre dans le dossier d'Applis Pro, ce qui supprime cet appel et rend l'appli identique hors connexion. Il faut juste télécharger un fichier de police (je te demanderai l'accord).
7. ✅ *Fait le 18/12 : la classe d'exemple n'est jamais envoyée ; s'il n'y a qu'elle (après « Tout effacer » par exemple), rien ne part et la copie du Nuage reste intacte.* — **« Tout effacer » part aussi dans le Nuage** après quelques secondes. Le bouton « Annuler » et la copie quotidienne du dossier `donnees\sauvegardes` permettent de revenir en arrière. Le Nuage garde aussi les anciennes versions (clic droit sur le fichier → Versions). On pourrait toutefois ne jamais envoyer la classe d'exemple au Nuage.
8. ✅ *Fait le 18/12* — **Fermer Applis Pro sans Internet** peut figer la fenêtre jusqu'à 20 secondes, le temps de renoncer à l'envoi au Nuage. On pourrait afficher un message ou ne pas attendre.

### Petits plus
9. ✅ *Fait le 18/12* — Annuler (Ctrl+Z) ne fonctionne que depuis l'ouverture de la page : l'historique disparaît quand on ferme.
10. ✅ *Fait le 18/12* — Les deux cases « Seul à sa table » et « AESH à côté » pourraient tenir sur une ligne pour gagner encore de la hauteur.
11. ✅ *Fait le 18/12* — Sur tablette ou téléphone, l'appli marche mais n'a pas été pensée pour : le plan devient petit.

### Détail de ce qui a été fait le 18/12 (2e série)
- **Ardoise** : le dessin est gardé dans ce navigateur (pas dans le Nuage) et revient après un changement d'onglet ou une réouverture. « Effacer » le supprime pour de bon.
- **Recherche** : champ « Rechercher un élève » dans l'onglet Élèves (prénom, nom ou note, sans tenir compte des accents). Échap vide la recherche.
- **Annuler** : les 60 dernières modifications restent annulables après fermeture, tant que les données n'ont pas été modifiées ailleurs entre-temps (autre PC, Nuage).
- **Cases** : « Seul à sa table » et « AESH » sur une ligne : une ligne d'élève passe de 83 à 57 px.
- **Tablette et téléphone** : en-tête sur 2 lignes, onglets qui tiennent sur un téléphone (« Plan » au lieu de « Plan de classe »), marges réduites ; sur téléphone le plan défile dans son cadre pour rester lisible.
- **Quitter sans Internet** : la fenêtre disparaît tout de suite. S'il reste un envoi au Nuage, il part en arrière-plan (8 s au plus) ; sans réseau, rien n'est tenté et l'envoi se refait à la prochaine ouverture. `Applis Pro.exe` est déjà recompilé.

## 5. Ce qui n'a pas pu être testé

- La vraie connexion au Nuage et un vrai envoi (il faut ton compte), dont l'envoi au moment de quitter.
- Une vraie tablette ou un vrai téléphone (testé en simulant leur taille d'écran).
- Le favori « Noms Pronote » sur le vrai Pronote (testé sur une copie fidèle de la page).
- L'impression sur papier (l'aperçu est bon).
- Le lanceur recompilé à son emplacement définitif (testé en copie : démarrage sur le port suivant et refus des fichiers hors du dossier).
