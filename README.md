<div align="right">

🌐 **English** · [Français](README.fr.md)

</div>

<div align="center">

# 🌀 THE LOOP

### *You can escape the rooms… but not your own mind.*

**A first-person psychological escape room game built with Unity**

<br>

![Unity](https://img.shields.io/badge/Unity-6000.3.26f1-222C37?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Scripts-512BD4?style=for-the-badge&logo=csharp&logoColor=white)
![URP](https://img.shields.io/badge/Render-URP-0A84FF?style=for-the-badge)
![Genre](https://img.shields.io/badge/Genre-Escape%20Room-C0392B?style=for-the-badge)
![View](https://img.shields.io/badge/View-First%20Person-8E44AD?style=for-the-badge)
![Language](https://img.shields.io/badge/Game-English-27AE60?style=for-the-badge)

<br>

**ENSAM Casablanca · Hassan II University · C# for Unity · 2026–2027**
*Project 1 — Escape Room · Supervisor: Abdelhakim EL GHAYOUBI*

</div>

---

## 📑 Table of Contents

1. [🎭 Overview](#-overview)
2. [🧭 Player Journey](#-player-journey)
3. [🎮 Controls](#-controls)
4. [🌑 Shadow — the Main Room](#-shadow--the-main-room)
5. [⚪ WhiteRoom](#-whiteroom)
6. [⏳ Watcher](#-watcher)
7. [🌌 Ending](#-ending)
8. [🧩 Shared Systems](#-shared-systems)
9. [🔧 Technologies and Resources](#-technologies-and-resources)
10. [📁 Project Structure](#-project-structure)
11. [🚀 Installation and Launch](#-installation-and-launch)
12. [✅ Tests Performed](#-tests-performed)
13. [⚠️ Known Bugs and Limitations](#️-known-bugs-and-limitations)
14. [🎬 Demo Video](#-demo-video)
15. [👥 Team](#-team)

---

## 🎭 Overview

**THE LOOP** is a psychological escape room game, played entirely in English. The player wakes up in a large white room and must find the exit. Every door leads to a new room with its own puzzles and atmosphere, and the experience moves from a psychological puzzle, to a physical threat, to a final revelation: the player can escape the rooms… but not their own thoughts. **It was all happening inside their head.**

The project is based on the course's "Escape Room" assignment: object detection with raycasts, interaction with the **E** key, an inventory, locked doors and a keypad. We extended it into four connected scenes.

| Room | Main theme | Role in the project | Atmosphere |
|:---:|---|---|---|
| 🌑 **Shadow** | Exploration and puzzles | **Main room**: the complete escape room | Dark bedroom, 200-second puzzle |
| ⚪ **WhiteRoom** | Psychological experience | Starting room (optional) | Large, mysterious white room |
| ⏳ **Watcher** | Time and pursuit | Optional room | Clocks, earthquake, zombie dog |
| 🌌 **Ending** | The truth | Final sequence | Narration and revelation |

---

## 🧭 Player Journey

```mermaid
flowchart LR
    A(["⚪ WhiteRoom<br/>Find the door"]) --> B(["🌑 Shadow<br/>Solve the puzzle in 200 s"])
    B --> C(["⏳ Watcher<br/>Collect the clocks, flee the dog"])
    C --> D(["🌌 Ending<br/>The revelation"])
    D -. "Restart" .-> A

    style A fill:#F2F2F7,stroke:#8E8E93,stroke-width:2px,color:#1C1C1E
    style B fill:#2C2C54,stroke:#706FD3,stroke-width:3px,color:#FFFFFF
    style C fill:#B33939,stroke:#FF5252,stroke-width:2px,color:#FFFFFF
    style D fill:#1B1464,stroke:#9980FA,stroke-width:2px,color:#FFFFFF
```

---

## 🎮 Controls

| Action | Key |
|---|:---:|
| 🚶 Move | **W A S D** / arrow keys |
| 👀 Look around | **Mouse** |
| 🤚 Interact (open, pick up, use) | **E** |
| 🕰️ Collect a clock (Watcher) | **Left click** |
| ❄️ Freeze the clocks' rotation (Watcher) | **F** |
| ❌ Close a panel | **Esc** |
| 🔄 Restart after a defeat | **R** or **Restart** button |

---

## 🌑 Shadow — the Main Room

<div align="center">
  <img src="Images/Shadow.png" alt="The Shadow room" width="90%">
  <br><em>The Shadow room: bed, table, closet, mirror and chest</em>
</div>

<br>

### 📖 Scenario

*The Hidden Key.* The player wakes up in a dark room where the entrance door has vanished. They must explore the furniture, discover hidden objects and solve a puzzle to get the exit key, all before the **200-second** countdown runs out.

**Goal:** get the SmallKey, discover the code 4271, open the chest and obtain the ExitKey to leave the room.

### 🔑 The puzzle, step by step

```text
🗝️ SmallKey  ──►  🗄️ Closet  ──►  📝 Code 4271  ──►  ⌨️ Chest keypad  ──►  📦 Chest  ──►  🔑 ExitKey  ──►  🚪 Exit door
```

1. **Exploration**: the player examines the furniture to find useful objects.
2. **The drawer** (`Drawer01`) contains a small key, the **SmallKey**. The player gets close and presses **E** to pick it up.
3. **The closet**: the SmallKey unlocks it. The closet slides open toward the front and can be closed again with **E**. The key is consumed when the closet is unlocked.
4. **The secret code**: inside the closet, the player finds a note with the code **`4271`**. The code is **not added to the inventory**: the player has to memorize it.
5. **The chest puzzle**: the chest has a **10-digit keypad** (0 to 9). If the code is wrong, the chest stays closed and the input resets. If it is correct, the chest opens.
6. **The ExitKey**: when the chest finishes its opening animation, the **ExitKey** is automatically picked up and added to the inventory.
7. **The escape**: the player goes back to the exit door. A hint asks them to press **E**. The door pivots around its vertical axis and leads to the next room, **Watcher**.

### ⏳ Countdown

- **200 seconds** to escape, with a timer displayed at the top of the screen.
- In the final seconds, **the edges of the screen turn red** and **pulse like an alarm light**, faster and faster.
- At 0, the game is lost: a defeat panel appears and the **R** key restarts the game.
- If the exit door opens in time, the timer stops.

### ⚙️ What was used in Shadow

| Script | Description |
|---|---|
| `DrawerInteractable` | Smoothly sliding drawer, with a hidden item and content revealed on opening |
| `ClosetInteractable` | Locked closet: requires the `SmallKey` to unlock |
| `InteractableItem` | Pickable object: added to the inventory, then removed from the scene |
| `InteractionState` | Enum of states `Locked`, `Closed`, `Opening`, `Open`, preventing double interactions |
| `CodeRevealPanel` | Displays the code once the closet is open |
| `KeypadTerminal` | Keypad logic: input, checking the code `4271`, communication with the chest |
| `KeypadUI` | 10-digit keypad interface |
| `ChestController` | Animated chest opening and retrieval of the exit key |
| `ExitKeyPickup` | Adds the `ExitKey` to the inventory |
| `ExitDoor` | Exit door: consumes the `ExitKey`, opens in 1 s, then triggers the transition |
| `ShadowInventoryUI` | Displays the player's inventory |
| `NotificationUI` | On-screen messages (for example "Item obtained") |
| `ShadowRoomPuzzleBootstrap` | Initializes and connects the puzzle elements when the scene starts |
| `ShadowCountdown` | 200 s countdown, pulsing red border, defeat and restart |

**Decor elements:** bed, table, closet, mirror, chest, keypad model.

---

## ⚪ WhiteRoom

<div align="center">
  <img src="Images/WhiteRoom.png" alt="The WhiteRoom" width="90%">
  <br><em>WhiteRoom: the starting point of the game</em>
</div>

<br>

### 📖 Scenario

The player wakes up in a **large white room** with no memory of how they got there. They must find the **exit door**. A fall off the edge means defeat. Going through the door leads to the Shadow room.
### ✨ Features

- 🚪 **Interactive door**: the player approaches it, a help message appears, and **E** opens it with an animation.
- 💬 **Contextual hint**: a text appears when the player enters the door zone and disappears when they leave.
- 🕳️ **Fall and Game Over**: if the player falls below a height limit, a defeat panel appears with a **Restart** button that relaunches the game.
- 🎵 **Sound design**: an ambient sound at startup and a dedicated defeat sound.
- ➡️ **Transition** to the Shadow room when going through the door.

### ⚙️ What was used

| Script | Description |
|---|---|
| `LeftDoorController` | Door with animated opening, implements the `IInteractable` interface |
| `DoorHint` | Shows and hides the help message in the door zone |
| `PlayerFallDetector` | Detects the player falling below a height limit |
| `GameOverManager` | Shows the defeat panel and restarts the game (`RestartGame`) |
| `RoomTransition` | Loads the next room when the player enters the trigger |
| `GameSessionTimer` | Starts the global timer at the beginning of the game |

**Resources:** door from the *Barking Dog* 3D model kit, sounds `find_treasure.mp3` (ambience) and `gotU.mp3` (defeat).

---

## ⏳ Watcher

<div align="center">
  <img src="Images/Watcher.png" alt="The Watcher room" width="90%">
  <br><em>Watcher: spinning clocks, a hidden key and a zombie dog</em>
</div>

<br>

### 📖 Scenario

*The Watcher.* A mysterious room full of clocks. The player must find a key hidden in one of them, but they are not alone: something is watching them, and sooner or later it will chase them.

1. **Exploration**: the room contains **12 spinning clocks**. The player examines them to find the one hiding the key. A **left click** collects a clock, and the **F** key stops the clocks' rotation to make them easier to inspect.
2. **Danger**: collecting the **fifth clock** triggers an **earthquake**.
3. **The chase**: once the player has collected **fifth clock**, a **zombie dog** appears and chases them across the room. The key is automatically collected and the player must quickly reach the exit door to escape.

**Goal:** collect the clocks, get the key and reach the door before the zombie dog catches you.

### ✨ Features

- 🕰️ **Clock collection**: a raycast from the camera detects the targeted clock, and a left click collects it. An on-screen counter shows progress (**x / 12**).
- 🗝️ **Special clock**: one of the clocks hides the key.
- 🌍 **Earthquake**: the camera and the room shake.
- 🧟 **Zombie dog**: it follows the player by moving on a **NavMesh**, with its animation and sound.
- ❄️ **Time freeze**: the **F** key freezes the clocks' rotation.
- ➡️ **Exit**: a trigger at the door leads to the final sequence.

### ⚙️ What was used

| Script | Description |
|---|---|
| `PlayerClockInteraction` | Raycast from the camera and collection on left click (2.5 m range) |
| `ClockCollectible` | Collectable clock, destroyed after collection, with an optional key |
| `ClockCollectionManager` | Counts the clocks, updates the UI, triggers the earthquake and the dog |
| `DogFollower` | Follows the player with a `NavMeshAgent`, with sound handling |
| `EarthquakeManager` | Random shaking of the camera and the room |
| `FreezeManager` | Toggles the "frozen" state with the F key |
| `RotateClock` | Continuous rotation of the clocks, respecting the freeze |
| `RoomTransition1` | Transition to the final scene |

**Resources:** zombie dog model and animation (`DOG.controller`), sounds `dog.mp3` and `introwatcher.mp3`, **NavMesh** data generated with the *AI Navigation* package.

---

## 🌌 Ending

<div align="center">
  <img src="Images/Ending.png" alt="The Ending scene" width="90%">
  <br><em>Ending: the final revelation</em>
</div>

<br>

### 📖 Scenario

The last room is the first one, and this is where the player realizes that **it was all in their head**.

1. The screen turns completely black and displays:
   *"Congrats, player. You made it till here... but do you really think this is the end?"*
2. The room reappears. The lights turn on and off several times, creating a disturbing atmosphere.
3. The screen goes black again and displays:
   *"You can escape the room, but you can't escape your mind."*
4. A **RESTART** button appears. Clicking it starts the game again from the beginning.

| Script | Description |
|---|---|
| `EndingSequence` | Chains the narrative texts with fades and plays the ending music |
| `EndingScreenUI` | Final screen interface and restart button |

**Resource:** music `ending.mp3`.

---

## 🧩 Shared Systems

These scripts are shared by several rooms (`Scripts/Shared` folder).

| System | Script | Role |
|---|---|---|
| 🏃 Movement | `PlayerMovement` | Movement with `CharacterController`, gravity, frame-rate independent (`Time.deltaTime`) |
| 👁️ Camera | `PlayerLook` | Mouse look, with a vertical limit of ±85° |
| 🤝 Interaction | `IInteractable` | Common interface: a `Prompt` property and an `Interact` method |
| 🎯 Detection | `Interactor` / `PlayerInteraction` | 2.5 m raycast from the camera, TextMeshPro message, **E** key |
| 🎒 Inventory | `Inventory` | `Dictionary<string,int>` with add and remove events |
| 🚪 Transition | `RoomTransition` | Moves from one scene to the next, with a required door when needed |

### 🏗️ Design principles

- **One role per script**: each script does a single thing.
- **Common `IInteractable` interface**: a single player script can use any interactive object.
- **Enumerated states** (`Locked`, `Closed`, `Opening`, `Open`): prevent double use.
- **Coroutines** for door, drawer and chest-lid animations, smooth at any frame rate.
- **C# events** so the inventory and the interface communicate without searching the scene.
- **Clear errors**: references forgotten in the Inspector are reported in the Console with the object's name.

---

## 🔧 Technologies and Resources

| Category | Details |
|---|---|
| 🎮 Engine | **Unity 6** — version `6000.3.26f1` |
| 💻 Language | **C#** |
| 🎨 Rendering | **Universal Render Pipeline (URP)** |
| 🔤 Interface | **TextMeshPro** and **UGUI** |
| 🧭 Navigation | **AI Navigation** (NavMesh) for the zombie dog |
| 🎞️ Animation | **Animator** (dog controller) |
| 🔊 Audio | Sound effects and ambient audio have been added to the different scenes to enhance the atmosphere and improve player immersion. |

---

## 📁 Project Structure

```text

THE LOOP/
├── Assets/
│   ├── _Project/
│   │   ├── Animations/       → Animation controllers and animations
│   │   ├── Audio/            → Sound effects and ambient audio
│   │   ├── Materials/        → Materials used in the scenes
│   │   ├── Models 3D/        → 3D models and game objects
│   │   ├── Scenes/           → WhiteRoom, Shadow, Watcher, Ending
│   │   ├── Scripts/          → C# game scripts
│   │   └── textures/         → Textures used in the project
│   ├── Settings/             → Unity project settings assets
│   ├── TextMesh Pro/         → TextMesh Pro resources
│   ├── TutorialInfo/         → Unity tutorial information
│   ├── InputSystem_Actions.inputactions
│   └── Readme.asset
│
├── Images/                   → Screenshots of the game
├── Packages/                 → Unity package dependencies
├── ProjectSettings/          → Unity project configuration
├── Video/
│   ├── CSharp.mp4            → Complete gameplay demonstration
│   ├── room1.mp4             → WhiteRoom Game Over test
│   └── room2.mp4             → Shadow Game Over test
│
├── README.md
├── README.fr.md
├── .gitattributes
└── .gitignore

```

---

## 🚀 Installation and Launch

1. Install **Unity Hub**, then **Unity 6000.3.26f1**.
2. Clone or download the repository, then open it with Unity Hub (**Add project from disk**).
3. Wait for the asset import to finish.
4. In **File > Build Profiles**, check the scene order: `WhiteRoom`, `Shadow`, `Watcher`, `Ending`.
5. Open the **WhiteRoom** scene and press **Play ▶** to start the journey from the beginning.

> 💡 To test only the main puzzle, open the **Shadow** scene directly.

---

## ✅ Tests Performed

We tested all the features and constraints of each room.

### 🌑 Shadow

| Test | Result |
|---|:---:|
| The interaction message only appears within range (2.5 m) and disappears when looking away | ✔ |
| The drawer opens with E, without breaking the animation when pressed repeatedly | ✔ |
| The `SmallKey` can be picked up and is added to the inventory | ✔ |
| The closet stays locked without the `SmallKey`, then slides open and can be closed with E | ✔ |
| The code `4271` is found inside the closet | ✔ |
| A wrong code keeps the chest closed and resets the keypad | ✔ |
| The correct code opens the chest only once | ✔ |
| The `ExitKey` is picked up automatically when the chest finishes opening | ✔ |
| The exit door stays locked without the `ExitKey` | ✔ |
| The exit door leads to the Watcher room | ✔ |
| The 200 s countdown, the pulsing red border and the defeat at 0 work | ✔ |
| **R** restarts the game cleanly | ✔ |

### ⚪ WhiteRoom

| Test | Result |
|---|:---:|
| Smooth movement and camera | ✔ |
| The door opens with E and shows its help message | ✔ |
| Falling triggers the Game Over and the Restart button works | ✔ |
| The ambient and defeat sounds play | ✔ |
| The transition to Shadow works | ✔ |

### ⏳ Watcher

| Test | Result |
|---|:---:|
| The 12 clocks are collected with a left click and the counter is correct | ✔ |
| The F key freezes the clocks' rotation | ✔ |
| The earthquake starts at the 5th clock | ✔ |
| After the collect of the 5th clock, the zombie dog appears and chases the player on the NavMesh | ✔ |
| The key is automatically collected and the exit door works | ✔ |
| Collecting the fifth clock triggers the earthquake and the zombie dog's appearance | ✔ |
| The zombie dog chases the player using the NavMesh | ✔ |
| The transition to the final scene works | ✔ |

### 🌌 Ending

| Test | Result |
|---|:---:|
| The text sequence and the music play correctly | ✔ |
| The Restart button brings the player back to the start of the game | ✔ |

---
## ⚠️ Known Bugs and Limitations

- **Room transitions:** when moving from one scene to another, some features may occasionally interfere with each other. This behavior can affect certain interactions or systems during scene transitions.
- **Individual scene testing:** when each room is launched and tested independently, its features work correctly.

This limitation mainly concerns the transitions between scenes rather than the individual functionality of each room.

---

## 🎬 Demo Video

The `Video/` folder contains three videos demonstrating the project:

- **CSharp.mp4**: Complete gameplay demonstration of THE LOOP, showing the overall game experience.
- **room1.mp4**: Gameplay test showing the Game Over sequence in the WhiteRoom.
- **room2.mp4**: Gameplay test showing the Game Over sequence in the Shadow room.

To watch the complete gameplay demonstration, click the link below:

▶️[**Watch the full demo**](https://drive.google.com/file/d/1mYfOu_LliDZY25xCiZdptR68Lt3E_DYM/view?usp=sharing)


> 📝 *Note: slight desynchronization is visible in the video. It comes from starting the game and the screen recording at the same time, which is heavy for the computer used. It does not appear during normal gameplay.*

---

## 👥 Team

This project is developed by:

- 🔷 [**Safaa MOUNKID**](https://github.com/SafaaM1234) 
- 🔷 [**Imane ZAZA**](https://github.com/zazaimane2005-jpg)
  
<br>

<div align="center">

**ENSAM Casablanca · Hassan II University of Casablanca**
Course "C# for Unity" · 2026–2027

*Thanks for playing THE LOOP* 🌀

</div>
