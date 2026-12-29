# Match-3 Prototype

A small match-3 game made with Unity and C#. Swipe a piece to swap it with its neighbour, line up three or more, and reach the target score before you run out of moves.

![Gameplay: a match of four creates a rocket, which then clears a row](docs/gameplay.gif)

## Features

- Swipe controls for mouse and touch
- Cascades, with a higher score multiplier for each one
- Rocket pieces: a match of four or more creates one, and it clears a whole row or column
- Rockets that set off other rockets in their path
- A hint after five seconds without a move
- Five levels stored as ScriptableObject assets
- Boards that never start with a ready-made match and always have a possible move
- Automatic reshuffle when no moves are left

## Structure

| Folder | What it does |
|---|---|
| `Assets/Scripts/Core` | The rules, in plain C# with no Unity code |
| `Assets/Scripts/Game` | Input, animation, HUD and generated sprites |
| `Assets/Editor` | A menu command that builds the scene and the levels |
| `Assets/Tests/EditMode` | Unit tests for the rules |

`GameSession` applies a swap, `ClearResolver` handles rockets, and the session returns a `TurnResult` that lists every clear, fall and spawn. `BoardView` replays that list as animation, so the rules can be tested without opening a scene. `IMatchFinder` and `IPieceSource` let the match rules and the piece order be replaced, and the tests use this to control which pieces fall.

## Run it

1. Open the project in Unity 6.7 (6000.7) or newer.
2. If there is no `Match3` scene yet, choose **Tools > Match-3 > Create Game Scene**.
3. Press Play.

To run the tests, install **Test Framework** from the Package Manager if it is missing. Then open **Window > General > Test Runner**, choose **EditMode** and select **Run All**.