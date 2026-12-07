# 🎴 Infinite Gacha

A Unity game project that recreates a gacha (character summoning) system inspired by the manhwa *Pick Me Up, Infinite Gacha*.

## About

Infinite Gacha is a Unity project that adapts ideas from the manhwa *Pick Me Up, Infinite Gacha*: a character summoning (gacha) system, character management, a progression structure and a base for combat. It is a personal project, and the game is still at an early stage. All characters, names and art in this project are original.

## Features

- Gacha pulls from a weighted pool of characters (`GachaPool` ScriptableObject), with support for pulling several characters at once (`GachaSystem.Pull(count)`).
- Pity system: the 90th pull is forced to be a Legendary if no Legendary came before it (`pityThreshold = 90`).
- The pity counter is saved between sessions with `PlayerPrefs`.
- Characters are `CharacterData` assets grouped by star level, from 1 to 5 stars (`Assets/Data`).
- Scripts for the gacha UI, result slots, inventory and currency (`GachaUI.cs`, `ResultSlot.cs`, `InventoryManager.cs`, `CurrencyManager.cs`).
- A demo scene: `Assets/Scenes/GachaDemo.unity`.

## Tech Stack

- C# (main language of the project)
- Unity 2022.3.62f3 (from `ProjectSettings/ProjectVersion.txt`)
- TextMesh Pro (included in `Assets/TextMesh Pro`, with ShaderLab shaders)

## Getting Started

Requirements: Unity 2022.3.62f3. The project was saved with this version.

1. Clone or download this repository.
2. Open the project folder in Unity Hub using Unity 2022.3.62f3.
3. Open `Assets/Scenes/GachaDemo.unity` and run it in the Unity Editor.

## Project Status

In development. The original README says the game is at an early stage and that many features are still being built.
