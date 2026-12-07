# THE LOOP — livraison Unity 6.3

## État du projet après audit

- `WhiteRoom`, `Shadow` et `Watcher` existent et sont activées dans `ProjectSettings/EditorBuildSettings.asset`, dans cet ordre (indices 0 à 2). `WhiteRoom` charge déjà `Shadow`. Aucun Build Profile Unity 6 séparé n'a été trouvé dans les fichiers inspectés. Aucune scène finale identifiable n'existe actuellement; les scènes `MainMenu`, `Double` et `Forest` existent aussi mais ne sont pas dans cette liste.
- Les contrôles de déplacement et de caméra, la transition et le gestionnaire de défaite existaient déjà. Ils sont conservés. L'ancien composant `PlayerInteraction` hérite maintenant de l'Interactor commun; `LeftDoorController` implémente l'interface commune.
- Le YAML sauvegardé de `Shadow.unity` contient des instances de modèles `Chest.FBX`, `KeypadMeshUrp.fbx`, le modèle ExitKey et `SmallKey.fbx`, ainsi que la chambre et les meubles. Ce sont des modèles présents, mais le YAML ne montre aucun composant `ChestController`, keypad interactif NavKeypad, `ExitKeyPickup`, `InteractableItem`, `ExitDoor` ou `RoomTransition` dans Shadow. Ne pas ajouter de nouveaux modèles en double; connecter les composants aux instances existantes dans Unity.
- Le keypad NavKeypad fourni est conservé. Ses boutons appellent déjà `Keypad.AddInput`; son événement `OnAccessGranted` doit appeler le coffre. Son code doit être `4271`.
- Le placard est un mesh fusionné. L'interaction consomme SmallKey et déverrouille l'accès logique; elle ne fait pas pivoter le meuble entier. Place la feuille devant/intérieur visible du placard, avec son propre collider, et bloque son interaction jusqu'à `ClosetInteractable.IsOpen`.

## Assemblage manuel requis dans Unity

1. Dans `Shadow`, sur Player, ajouter `PlayerInteraction` (qui dérive de `Interactor`) si absent, puis `Inventory` si souhaité (Interactor le crée sinon). Dans l'Interactor, relier la caméra enfant et un TMP_Text d'indication. Le raycast est centré sur la caméra, longueur 2,5 m, touche E.
2. Sur les objets `Drawer01` et `Drawer02` du prefab `Table`, ajouter `DrawerInteractable` et un collider utilisable par le raycast. Sur le tiroir qui doit contenir la clé, cocher `Contains Small Key`, assigner `Contained Key Visual` au modèle SmallKey déjà présent, puis ajouter `InteractableItem` configuré avec l'ID `SmallKey`. Placer ce modèle dans/sous le tiroir et le laisser au script, qui le masque au démarrage puis le révèle à l'ouverture. Assigner Moving Part au transform du tiroir et régler l'offset local selon l'axe de sortie du meuble. Vérifier que le raycast touche le tiroir, pas uniquement le corps de la table.
3. Sur le placard de la scène, ajouter `ClosetInteractable`. Le prefab Closet comporte déjà des MeshColliders; attacher le script au bon objet touché par le raycast ou ajouter un BoxCollider enfant dédié. Laisser `Visual Door` vide pour le mesh fusionné. SmallKey est consommée une seule fois.
4. Ajouter une feuille (quad ou UI World Space) au niveau du placard et son collider. Ajouter `NoteReader`, relier le `ClosetInteractable` et le `NotePanel`.
5. Créer un Canvas Screen Space Overlay avec une fenêtre large centrée. Dedans, créer une Image pour l'illustration de feuille, un TMP_Text de fort contraste et un Button `Close`. Ajouter `NotePanel` à un objet actif et connecter Window, Note Image, Note Text et Close Button. Le texte par défaut est « Code du coffre : 4 2 7 1 »; ajuster le texte au contenu pédagogique retenu. Le panneau doit être désactivé au démarrage.
6. Le modèle KeypadMeshUrp est déjà présent dans Shadow, mais aucun composant NavKeypad n'est sérialisé sur lui. S'il contient les dix boutons utilisables, connecter ses boutons à NavKeypad; sinon remplacer ce modèle par `Assets/_Project/Models 3D/Keypad/Prefabs/Keypad.prefab` au même emplacement et retirer/désactiver l'ancien modèle afin de ne pas en afficher deux. Définir `Keypad Combo = 4271`, puis connecter `On Access Granted` à `ChestController.UnlockAndOpen`. Ajouter/renseigner les références audio/panneau/texte manquantes. La saisie erronée est effacée après le refus.
7. Réutiliser le modèle Chest déjà placé dans Shadow. Ajouter `ChestController`, connecter Lid au pivot mobile et Exit Key au modèle ExitKey existant. Garder ExitKey désactivée au départ. Si le coffre importé n'a pas de couvercle mobile, créer un pivot/couvercle distinct plutôt que faire tourner tout le coffre.
8. Ajouter `ExitKeyPickup` au modèle ExitKey existant (avec collider) et `ExitDoor` au pivot de porte de sortie (avec collider). Sur ce même objet ExitDoor, ajouter `RoomTransition`, régler `Next Room Name` à `Watcher`, assigner ExitDoor dans `Required Exit Door`, puis assigner ce RoomTransition dans `Transition On Open` de ExitDoor. N'ajouter aucun trigger de transition séparé : ExitDoor appelle le système RoomTransition seulement à la fin de son animation d'ouverture; RoomTransition refuse aussi une route vers Watcher sans la référence ExitDoor.
9. Quand l'équipe aura fourni/confirmé le nom exact de la scène finale, l'ajouter après Watcher dans Build Profiles. Dans cette scène uniquement, placer une zone Collider `Is Trigger` avec `VictoryZone`, tag Player sur le joueur, puis régler `Final Scene Name` sur le nom exact de cette scène. Le script rejette explicitement Shadow et Watcher et ignore toute scène qui ne correspond pas au nom configuré.
10. Vérifier `Project Settings > Player > Active Input Handling`: les scripts actuels utilisent l'Input Manager classique. Si seul le nouveau Input System est actif, choisir `Both` pour garder les contrôles existants.
11. Sauvegarder les scènes, attendre la fin de compilation Unity et vérifier la Console sans erreurs. Lancer depuis WhiteRoom; pour tester une scène séparément, ouvrir cette scène et utiliser Play.

## Tests de remise

- [ ] Lancer depuis WhiteRoom; déplacement, souris, interaction de porte E et passage dans Shadow fonctionnent.
- [ ] Dans Shadow, les instances Chest, Keypad, ExitKey et SmallKey déjà présentes sont réutilisées; le prompt apparaît seulement quand un interactable est visé à portée; E ramasse SmallKey depuis un tiroir.
- [ ] Sans SmallKey, le placard reste verrouillé; avec SmallKey, il se déverrouille sans déformer le meuble.
- [ ] La feuille ne s'ouvre pas avant le déverrouillage. Après E, l'image et le texte sont lisibles; Close et Escape ferment la fenêtre et rendent souris/clavier au joueur.
- [ ] Les dix boutons du keypad répondent; quatre chiffres incorrects gardent le coffre fermé et permettent une nouvelle saisie.
- [ ] Le code 4271 ouvre le coffre et révèle ExitKey.
- [ ] Sans ExitKey la porte reste verrouillée; après ouverture avec ExitKey, la transition charge Watcher sans écran Victory.
- [ ] Watcher charge ensuite la scène finale confirmée par l'équipe; seule cette dernière affiche Victory et le temps total depuis WhiteRoom.
- [ ] R depuis Victory recharge WhiteRoom, remet le chronomètre à zéro et réinitialise l'inventaire (les scènes Single sont rechargées).
- [ ] Le système Game Over existant fonctionne toujours dans WhiteRoom et aucun objet de mobilier n'a été déplacé par l'assemblage.

## Bugs et limites connus

- La scène n'est pas câblée par ce dépôt de scripts; les références et placements de la liste d'assemblage sont nécessaires.
- Le chronomètre commence au chargement de WhiteRoom via son `RoomTransition` et utilise `Time.realtimeSinceStartup`, donc il continue entre les changements de scène. Il n'y a pas d'objet GameManager persistant.
- Il faut encore créer ou identifier la scène finale et la raccorder après Watcher. Aucun nom n'est présumé.
- Les références de gameplay de Shadow restent à connecter aux instances de modèles existantes. Le code fail-closed empêche une transition vers Watcher tant que le `RoomTransition` de sortie n'a pas sa référence ExitDoor.
- L'ancienne défaite est vérifiée uniquement dans WhiteRoom selon l'audit actuel. Aucun test Play Mode ou inspection visuelle n'a pu être fait pendant qu'une instance Unity utilisait déjà le projet.
- Unity Editor a signalé qu'une autre instance du même projet est ouverte. Son rafraîchissement des nouveaux fichiers est requis avant compilation dans l'éditeur.

## Contrôle de compilation

Depuis la racine du projet, après rafraîchissement Unity des fichiers C#:

```powershell
dotnet build Assembly-CSharp.csproj --no-restore
```

Les scripts existants et les nouveaux scripts ont été compilés ensemble via une copie temporaire du projet C# : 0 erreur et 0 avertissement. `Assembly-CSharp.csproj` peut rester périmé jusqu'au rafraîchissement de l'éditeur Unity; relancer la commande ci-dessus ensuite. Le contrôle batch Unity n'a pas pu démarrer, car une autre instance utilisait déjà ce projet.
