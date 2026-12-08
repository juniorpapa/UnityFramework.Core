UnityFramework.Core v1.8

Change the project name from 'UnityFramework_Core' to 'UnityFramework.Core'.
Move the scripts from the original 'UnityFramework_Core' namespace to 'UnityFramework.Core'.

## Core Classes

| Class | Purpose |
|---|---|
| `EventManager` | Stores and manages in-game events. |
| `ResourceManager` | Stores and manages in-game resources. |
| `ScriptManager` | Manages C#/sandbox scripts. |
| `Environment` | Stores scripts in the game that do not inherit from Mono. |
| `GameLog` | Game log. |
| `ConsoleWindow` | Console window. |
| `Initialize` | Initializes the game. |
| `OldKeyInput` | Keybinding system based on the old input system. |
| `Storage` | Stores data locally. |
| `HotFixActuator` | Performs game hot updates. |
| `NewKeyInput` | Keybinding system based on the new input system. Temporarily removed. |
