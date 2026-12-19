<div align="right">

🌐 [English](README.md) · **Français**

</div>

<div align="center">

# 🌀 THE LOOP

### *Tu peux t'échapper des pièces… mais pas de ton propre esprit.*

**Un escape room psychologique en vue à la première personne, développé avec Unity**

<br>

![Unity](https://img.shields.io/badge/Unity-6000.3.26f1-222C37?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Scripts-512BD4?style=for-the-badge&logo=csharp&logoColor=white)
![URP](https://img.shields.io/badge/Rendu-URP-0A84FF?style=for-the-badge)
![Genre](https://img.shields.io/badge/Genre-Escape%20Room-C0392B?style=for-the-badge)
![Vue](https://img.shields.io/badge/Vue-1%C3%A8re%20personne-8E44AD?style=for-the-badge)
![Langue](https://img.shields.io/badge/Jeu-Anglais-27AE60?style=for-the-badge)

<br>

**ENSAM Casablanca · Université Hassan II · C# pour Unity · 2026–2027**
*Projet 1 — Escape Room · Encadrant : Abdelhakim EL GHAYOUBI*

</div>

---

## 📑 Sommaire

1. [🎭 Présentation](#-présentation)
2. [🧭 Parcours du joueur](#-parcours-du-joueur)
3. [🎮 Commandes](#-commandes)
4. [🌑 Shadow — la salle principale](#-shadow--la-salle-principale)
5. [⚪ WhiteRoom](#-whiteroom)
6. [⏳ Watcher](#-watcher)
7. [🌌 Ending](#-ending)
8. [🧩 Systèmes communs](#-systèmes-communs)
9. [🔧 Technologies et ressources](#-technologies-et-ressources)
10. [📁 Structure du projet](#-structure-du-projet)
11. [🚀 Installation et lancement](#-installation-et-lancement)
12. [✅ Tests effectués](#-tests-effectués)
13. [⚠️ Problèmes connus et limitations](#️-problèmes-connus-et-limitations)
14. [🎬 Vidéo de démonstration](#-vidéo-de-démonstration)
15. [👥 Équipe](#-équipe)

---

## 🎭 Présentation

**THE LOOP** est un jeu d'escape room psychologique, entièrement en anglais. Le joueur se réveille dans une grande salle blanche et doit trouver la sortie. Chaque porte franchie l'amène dans une nouvelle pièce, avec ses énigmes et son atmosphère. L'expérience passe d'une énigme psychologique à une menace physique, puis à une révélation finale : le joueur peut s'échapper des salles… mais pas de ses propres pensées. **Tout se passait dans sa tête.**

Le projet est basé sur le sujet « Escape Room » du cours : détection d'objets par raycast, interaction avec la touche **E**, inventaire, portes verrouillées et digicode. Nous l'avons étendu à quatre scènes reliées entre elles.

| Salle | Thème principal | Rôle dans le projet | Ambiance |
|:---:|---|---|---|
| 🌑 **Shadow** | Exploration et énigmes | **Salle principale** : l'escape room complète | Chambre sombre, énigme de 200 secondes |
| ⚪ **WhiteRoom** | Expérience psychologique | Salle de départ (facultative) | Grande salle blanche, mystérieuse |
| ⏳ **Watcher** | Temps et poursuite | Salle facultative | Horloges, séisme, chien zombie |
| 🌌 **Ending** | La vérité | Séquence finale | Narration et révélation |

---

## 🧭 Parcours du joueur

```mermaid
flowchart LR
    A(["⚪ WhiteRoom<br/>Trouver la porte"]) --> B(["🌑 Shadow<br/>Résoudre l'énigme en 200 s"])
    B --> C(["⏳ Watcher<br/>Collecter les horloges, fuir le chien"])
    C --> D(["🌌 Ending<br/>La révélation"])
    D -. "Restart" .-> A

    style A fill:#F2F2F7,stroke:#8E8E93,stroke-width:2px,color:#1C1C1E
    style B fill:#2C2C54,stroke:#706FD3,stroke-width:3px,color:#FFFFFF
    style C fill:#B33939,stroke:#FF5252,stroke-width:2px,color:#FFFFFF
    style D fill:#1B1464,stroke:#9980FA,stroke-width:2px,color:#FFFFFF
```

---

## 🎮 Commandes

| Action | Touche |
|---|:---:|
| 🚶 Se déplacer | **W A S D** / flèches |
| 👀 Regarder autour de soi | **Souris** |
| 🤚 Interagir (ouvrir, ramasser, utiliser) | **E** |
| 🕰️ Collecter une horloge (Watcher) | **Clic gauche** |
| ❄️ Figer la rotation des horloges (Watcher) | **F** |
| ❌ Fermer un panneau | **Échap** |
| 🔄 Recommencer après une défaite | **R** ou bouton **Restart** |

---

## 🌑 Shadow — la salle principale

<div align="center">
  <img src="Images/Shadow.png" alt="La salle Shadow" width="90%">
  <br><em>La salle Shadow : lit, table, placard, miroir et coffre</em>
</div>

<br>

### 📖 Scénario

*The Hidden Key.* Le joueur se réveille dans une salle sombre dont la porte d'entrée a disparu. Il doit explorer les meubles, découvrir des objets cachés et résoudre une énigme pour récupérer la clé de sortie, avant la fin du compte à rebours de **200 secondes**.

**Objectif :** récupérer la SmallKey, découvrir le code 4271, ouvrir le coffre et obtenir l'ExitKey pour quitter la salle.

### 🔑 L'énigme, étape par étape

```text
🗝️ SmallKey  ──►  🗄️ Placard  ──►  📝 Code 4271  ──►  ⌨️ Keypad du coffre  ──►  📦 Coffre  ──►  🔑 ExitKey  ──►  🚪 Porte de sortie
```

1. **L'exploration** : le joueur examine les meubles pour trouver des objets utiles.
2. **Le tiroir** (`Drawer01`) contient une petite clé, la **SmallKey**. Le joueur s'approche et appuie sur **E** pour la récupérer.
3. **Le placard** : la SmallKey le déverrouille. Il s'ouvre en coulissant vers l'avant et peut être refermé avec **E**. La clé est consommée au déverrouillage.
4. **Le code secret** : à l'intérieur du placard, le joueur trouve une note avec le code **`4271`**. Le code **n'est pas ajouté à l'inventaire** : le joueur doit le mémoriser.
5. **L'énigme du coffre** : le coffre est équipé d'un **keypad à 10 chiffres** (0 à 9). Si le code est incorrect, le coffre reste fermé et la saisie est remise à zéro. S'il est correct, le coffre s'ouvre.
6. **L'ExitKey** : quand le coffre termine son animation d'ouverture, l'**ExitKey** est automatiquement récupérée et ajoutée à l'inventaire.
7. **L'évasion** : le joueur retourne vers la porte de sortie. Une indication lui demande d'appuyer sur **E**. La porte pivote autour de son axe vertical et mène à la salle suivante, **Watcher**.

### ⏳ Compte à rebours

- **200 secondes** pour s'échapper, avec un chronomètre affiché en haut de l'écran.
- Dans les dernières secondes, **les bords de l'écran rougissent** et **pulsent comme une lumière d'alarme**, de plus en plus vite.
- À 0, la partie est perdue : un panneau de défaite s'affiche et la touche **R** relance le jeu.
- Si la porte de sortie s'ouvre à temps, le chronomètre s'arrête.

### ⚙️ Ce qui a été utilisé dans Shadow

| Script | Description |
|---|---|
| `DrawerInteractable` | Tiroir qui coulisse en douceur, avec objet caché et contenu révélé à l'ouverture |
| `ClosetInteractable` | Placard verrouillé : demande la `SmallKey` pour se déverrouiller |
| `InteractableItem` | Objet ramassable : ajouté à l'inventaire, puis retiré de la scène |
| `InteractionState` | Énumération des états `Locked`, `Closed`, `Opening`, `Open`, qui empêche les doubles interactions |
| `CodeRevealPanel` | Affichage du code une fois le placard ouvert |
| `KeypadTerminal` | Logique du digicode : saisie, vérification du code `4271`, communication avec le coffre |
| `KeypadUI` | Interface du keypad à 10 chiffres |
| `ChestController` | Ouverture animée du coffre et récupération de la clé de sortie |
| `ExitKeyPickup` | Ajout de l'`ExitKey` à l'inventaire |
| `ExitDoor` | Porte de sortie : consomme l'`ExitKey`, s'ouvre en 1 s puis lance la transition |
| `ShadowInventoryUI` | Affichage de l'inventaire du joueur |
| `NotificationUI` | Messages à l'écran (par exemple « Objet obtenu ») |
| `ShadowRoomPuzzleBootstrap` | Initialisation et raccordement des éléments de l'énigme au lancement de la scène |
| `ShadowCountdown` | Compte à rebours de 200 s, contour rouge pulsant, défaite et redémarrage |

**Éléments de décor :** lit, table, placard, miroir, coffre, modèle de keypad.

---

## ⚪ WhiteRoom

<div align="center">
  <img src="Images/WhiteRoom.png" alt="La salle WhiteRoom" width="90%">
  <br><em>WhiteRoom : le point de départ du jeu</em>
</div>

<br>

### 📖 Scénario

Le joueur se réveille dans une **grande salle blanche**, sans savoir comment il y est arrivé. Il doit trouver la **porte de sortie**. Une chute dans le vide signifie la défaite. La porte mène à la salle Shadow.
### ✨ Fonctionnalités

- 🚪 **Porte interactive** : le joueur s'en approche, un message d'aide apparaît, et **E** l'ouvre avec une animation.
- 💬 **Indication contextuelle** : un texte apparaît quand le joueur entre dans la zone de la porte et disparaît quand il en sort.
- 🕳️ **Chute et Game Over** : si le joueur tombe sous une limite de hauteur, un panneau de défaite s'affiche avec un bouton **Restart** qui relance la partie.
- 🎵 **Ambiance sonore** : un son d'ambiance au démarrage et un son dédié à la défaite.
- ➡️ **Transition** vers la salle Shadow en franchissant la porte.

### ⚙️ Ce qui a été utilisé

| Script | Description |
|---|---|
| `LeftDoorController` | Porte à ouverture animée, implémente l'interface `IInteractable` |
| `DoorHint` | Affiche et masque le message d'aide dans la zone de la porte |
| `PlayerFallDetector` | Détecte la chute du joueur sous une hauteur limite |
| `GameOverManager` | Affiche le panneau de défaite et redémarre la partie (`RestartGame`) |
| `RoomTransition` | Chargement de la salle suivante quand le joueur entre dans le déclencheur |
| `GameSessionTimer` | Démarre le chronomètre global au début de la partie |

**Ressources :** porte du kit de modèles 3D *Barking Dog*, sons `find_treasure.mp3` (ambiance) et `gotU.mp3` (défaite).

---

## ⏳ Watcher

<div align="center">
  <img src="Images/Watcher.png" alt="La salle Watcher" width="90%">
  <br><em>Watcher : horloges qui tournent, clé cachée et chien zombie</em>
</div>

<br>

### 📖 Scénario

*The Watcher.* Une chambre mystérieuse remplie d'horloges. Le joueur doit trouver une clé cachée dans l'une d'elles, mais il n'est pas seul : quelque chose l'observe, et finira par le poursuivre.

1. **L'exploration** : la salle contient **12 horloges** qui tournent. Le joueur les examine pour retrouver celle qui cache la clé. Le **clic gauche** récupère une horloge, et la touche **F** arrête leur rotation pour les inspecter plus facilement.
2. **Le danger** : récupérer la **cinquième horloge** déclenche un **tremblement de terre**.
3. **La poursuite** : quand le joueur a collecté **la cinquième horloge**, un **chien zombie** apparaît et le poursuit à travers la salle. La clé est collecté automatiquement et le joueur doit rejoindre rapidement la porte de sortie pour s'échapper.

**Objectif :** collecter les horloges, récupérer la clé et atteindre la porte avant que le chien zombie ne l'attrape.

### ✨ Fonctionnalités

- 🕰️ **Collecte d'horloges** : un raycast depuis la caméra détecte l'horloge visée et le clic gauche la collecte. Un compteur à l'écran indique la progression (**x / 12**).
- 🗝️ **Horloge spéciale** : l'une des horloges cache la clé.
- 🌍 **Séisme** : la caméra et la salle se mettent à trembler.
- 🧟 **Chien zombie** : il suit le joueur en se déplaçant sur un **NavMesh**, avec son animation et son son.
- ❄️ **Gel du temps** : la touche **F** fige la rotation des horloges.
- ➡️ **Sortie** : un déclencheur à la porte mène vers la séquence finale.

### ⚙️ Ce qui a été utilisé

| Script | Description |
|---|---|
| `PlayerClockInteraction` | Raycast depuis la caméra et collecte au clic gauche (portée de 2,5 m) |
| `ClockCollectible` | Horloge collectable, détruite après collecte, avec option de clé |
| `ClockCollectionManager` | Compte les horloges, met à jour l'interface, déclenche le séisme et le chien |
| `DogFollower` | Suivi du joueur avec un `NavMeshAgent`, avec gestion du son |
| `EarthquakeManager` | Tremblement aléatoire de la caméra et de la salle |
| `FreezeManager` | Bascule l'état « gelé » avec la touche F |
| `RotateClock` | Rotation continue des horloges, respectant le gel |
| `RoomTransition1` | Passage vers la scène finale |

**Ressources :** modèle et animation du chien zombie (`DOG.controller`), sons `dog.mp3` et `introwatcher.mp3`, données **NavMesh** générées avec le package *AI Navigation*.

---

## 🌌 Ending

<div align="center">
  <img src="Images/Ending.png" alt="La scène Ending" width="90%">
  <br><em>Ending : la révélation finale</em>
</div>

<br>

### 📖 Scénario

La dernière salle est la première, et c'est ici que le joueur comprend que **tout était dans sa tête**.

1. L'écran devient complètement noir et affiche :
   *« Congrats, player. You made it till here... but do you really think this is the end? »*
2. La salle réapparaît. Les lumières s'allument et s'éteignent plusieurs fois pour créer une atmosphère inquiétante.
3. L'écran redevient noir et affiche :
   *« You can escape the room, but you can't escape your mind. »*
4. Un bouton **RESTART** apparaît. En cliquant dessus, le joueur recommence le jeu depuis le début.

| Script | Description |
|---|---|
| `EndingSequence` | Enchaîne les textes narratifs avec des fondus et lance la musique de fin |
| `EndingScreenUI` | Interface de l'écran final et bouton de redémarrage |

**Ressource :** musique `ending.mp3`.

---

## 🧩 Systèmes communs

Ces scripts sont partagés par plusieurs salles (dossier `Scripts/Shared`).

| Système | Script | Rôle |
|---|---|---|
| 🏃 Déplacement | `PlayerMovement` | Mouvement avec `CharacterController`, gravité, indépendant de la cadence d'images (`Time.deltaTime`) |
| 👁️ Caméra | `PlayerLook` | Rotation de la vue à la souris, avec limite verticale à ±85° |
| 🤝 Interaction | `IInteractable` | Interface commune : une propriété `Prompt` et une méthode `Interact` |
| 🎯 Détection | `Interactor` / `PlayerInteraction` | Raycast de 2,5 m depuis la caméra, message TextMeshPro, touche **E** |
| 🎒 Inventaire | `Inventory` | `Dictionary<string,int>` avec événements d'ajout et de retrait |
| 🚪 Transition | `RoomTransition` | Passage d'une scène à l'autre, avec porte requise le cas échéant |

### 🏗️ Principes de conception

- **Un rôle par script** : chaque script fait une seule chose.
- **Interface commune `IInteractable`** : un seul script du joueur utilise n'importe quel objet interactif.
- **États énumérés** (`Locked`, `Closed`, `Opening`, `Open`) : empêchent un double usage.
- **Coroutines** pour les animations de portes, tiroirs et couvercle, fluides à toute cadence.
- **Événements C#** pour que l'inventaire et l'interface communiquent sans se rechercher dans la scène.
- **Erreurs claires** : les références oubliées dans l'Inspector sont signalées dans la Console avec le nom de l'objet.

---

## 🔧 Technologies et ressources

| Catégorie | Détails |
|---|---|
| 🎮 Moteur | **Unity 6** — version `6000.3.26f1` |
| 💻 Langage | **C#** |
| 🎨 Rendu | **Universal Render Pipeline (URP)** |
| 🔤 Interface | **TextMeshPro** et **UGUI** |
| 🧭 Navigation | **AI Navigation** (NavMesh) pour le chien zombie |
| 🎞️ Animation | **Animator** (contrôleur du chien) |
| 🔊 Audio | Des effets sonores et des sons d'ambiance ont été intégrés aux différentes scènes afin de renforcer l'atmosphère et l'immersion du joueur. |

---

## 📁 Structure du projet

```text

THE LOOP/
├── Assets/
│   ├── _Project/
│   │   ├── Animations/       → Contrôleurs et animations
│   │   ├── Audio/            → Effets sonores et sons d'ambiance
│   │   ├── Materials/        → Matériaux utilisés dans les scènes
│   │   ├── Models 3D/        → Modèles 3D et objets du jeu
│   │   ├── Scenes/           → WhiteRoom, Shadow, Watcher, Ending
│   │   ├── Scripts/          → Scripts C# du jeu
│   │   └── textures/         → Textures utilisées dans le projet
│   ├── Settings/             → Ressources de configuration Unity
│   ├── TextMesh Pro/         → Ressources TextMesh Pro
│   ├── TutorialInfo/         → Informations du tutoriel Unity
│   ├── InputSystem_Actions.inputactions
│   └── Readme.asset
│
├── Images/                   → Captures d'écran du jeu
├── Packages/                 → Dépendances et packages Unity
├── ProjectSettings/          → Configuration du projet Unity
├── Video/
│   ├── CSharp.mp4            → Démonstration complète du gameplay
│   ├── room1.mp4             → Test du Game Over dans WhiteRoom
│   └── room2.mp4             → Test du Game Over dans Shadow
│
├── README.md
├── README.fr.md
├── .gitattributes
└── .gitignore

```

---

## 🚀 Installation et lancement

1. Installer **Unity Hub** puis **Unity 6000.3.26f1**.
2. Cloner ou télécharger le dépôt, puis l'ouvrir avec Unity Hub (**Add project from disk**).
3. Attendre la fin de l'importation des ressources.
4. Dans **File > Build Profiles**, vérifier l'ordre des scènes : `WhiteRoom`, `Shadow`, `Watcher`, `Ending`.
5. Ouvrir la scène **WhiteRoom** et appuyer sur **Play ▶** pour commencer le parcours depuis le début.

> 💡 Pour tester uniquement l'énigme principale, ouvrez directement la scène **Shadow**.

---

## ✅ Tests effectués

Nous avons testé l'ensemble des fonctionnalités et des contraintes de chaque salle.

### 🌑 Shadow

| Test | Résultat |
|---|:---:|
| Le message d'interaction n'apparaît qu'à portée (2,5 m) et disparaît quand on détourne le regard | ✔ |
| Le tiroir s'ouvre avec E, sans casser l'animation en cas d'appuis répétés | ✔ |
| La `SmallKey` se ramasse et s'ajoute à l'inventaire | ✔ |
| Le placard reste verrouillé sans la `SmallKey`, puis coulisse et peut être refermé avec E | ✔ |
| Le code `4271` se trouve à l'intérieur du placard | ✔ |
| Un mauvais code laisse le coffre fermé et remet le keypad à zéro | ✔ |
| Le bon code ouvre le coffre une seule fois | ✔ |
| L'`ExitKey` est récupérée automatiquement à la fin de l'ouverture du coffre | ✔ |
| La porte de sortie reste verrouillée sans l'`ExitKey` | ✔ |
| La porte de sortie mène à la salle Watcher | ✔ |
| Le compte à rebours de 200 s, le contour rouge pulsant et la défaite à 0 fonctionnent | ✔ |
| **R** relance la partie proprement | ✔ |

### ⚪ WhiteRoom

| Test | Résultat |
|---|:---:|
| Déplacement et caméra fluides | ✔ |
| La porte s'ouvre avec E et affiche son message d'aide | ✔ |
| La chute déclenche le Game Over et le bouton Restart fonctionne | ✔ |
| Les sons d'ambiance et de défaite se déclenchent | ✔ |
| La transition vers Shadow fonctionne | ✔ |

### ⏳ Watcher

| Test | Résultat |
|---|:---:|
| Les 12 horloges se collectent au clic gauche et le compteur est juste | ✔ |
| La touche F fige la rotation des horloges | ✔ |
| Le séisme démarre à la 5ᵉ horloge | ✔ |
| Après la recuperation du 5ᵉ horloge, le chien zombie apparaît et poursuit le joueur sur le NavMesh | ✔ |
| La clé est automatiquement récupérée et la porte de sortie fonctionne | ✔ |
| La collecte de la cinquième horloge déclenche le séisme et l'apparition du chien zombie | ✔ |
| Le chien zombie poursuit le joueur à l'aide du NavMesh| ✔ |
| La transition vers la scène finale fonctionne | ✔ |

### 🌌 Ending

| Test | Résultat |
|---|:---:|
| La séquence de textes et la musique se déroulent correctement | ✔ |
| Le bouton Restart ramène au début du jeu | ✔ |

---
## ⚠️ Problèmes connus et limitations

- **Transitions entre les salles :** lors du passage d'une scène à une autre, certaines fonctionnalités peuvent occasionnellement interférer entre elles. Ce comportement peut affecter certaines interactions ou certains systèmes pendant l'enchaînement des scènes.
- **Lancement individuel des scènes :** lorsque chaque salle est lancée directement et testée indépendamment, ses fonctionnalités fonctionnent correctement.

Cette limitation concerne principalement l'enchaînement des scènes et non le fonctionnement individuel des salles.

---
## 🎬 Vidéo de démonstration

Le dossier `Video/` contient trois vidéos présentant le projet :

- **CSharp.mp4** : Démonstration complète du gameplay de THE LOOP, présentant l'expérience globale du jeu.
- **room1.mp4** : Test du gameplay montrant la séquence Game Over dans la WhiteRoom.
- **room2.mp4** : Test du gameplay montrant la séquence Game Over dans la salle Shadow.

Pour regarder la démonstration complète du jeu, cliquez sur le lien ci-dessous :

▶️ [**Regarder la démonstration **](https://drive.google.com/file/d/1mYfOu_LliDZY25xCiZdptR68Lt3E_DYM/view?usp=sharing)


> 📝 *Remarque : de légers décalages sont visibles dans la vidéo. Ils proviennent du lancement simultané du jeu et de l'enregistrement d'écran, qui est lourd pour l'ordinateur utilisé. Ils n'apparaissent pas pendant le jeu normal.*

---

## 👥 Équipe

Ce projet a été développé par :

- 🔷 [**Safaa MOUNKID**](https://github.com/SafaaM1234) 
- 🔷 [**Imane ZAZA**](https://github.com/zazaimane2005-jpg) 

<br>

<div align="center">

**ENSAM Casablanca · Université Hassan II de Casablanca**
Cours « C# pour Unity » · 2026–2027

*Merci d'avoir joué à THE LOOP* 🌀

</div>
