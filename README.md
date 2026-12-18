# Tower Defense (C# / Avalonia UI)

A real-time Tower Defense game built for the 2026 Q1 C# project (3BE).
Enemies follow a path from the **spawn** tile to your **base**. Build, upgrade and sell
towers with the gold you earn by killing enemies, and survive every wave.

- Full report (diagrams, design patterns, SOLID, extensibility): [`Report.md`](Report.md)

## Requirements

| Tool                                              | Version |
| ------------------------------------------------- | ------- |
| [.NET SDK](https://dotnet.microsoft.com/download) | 10.0    |

(developed on Windows)

## How to run

```bash
git clone <repository-url>
cd TowerDefense
dotnet run --project TowerDefenseApp
```

## How to play

1. **Click a green tile** to select it (a white frame appears).
2. Click **TYPE DE TOUR** to choose basic / slow / area (the cost is displayed).
3. Click **PLACER** to place the tower. The circle shows its range.
4. Select a tower and click:
   - **AMELIORER**: stronger tower (more damage and range, faster reload), costs gold
   - **VENDRE**: get 70 % of the gold invested back
   - **CIBLAGE**: cycle the targeting strategy of that tower
5. Kill enemies to earn gold. Do not let them reach the blue tile (your base).
6. When the game ends, your score is saved and **REJOUER** starts a new game.

| Colour | Meaning            |
| ------ | ------------------ |
| Red    | Spawn              |
| Brown  | Track (enemy path) |
| Green  | Buildable tile     |
| Blue   | Your base          |

## Creator

- Florian JURQUET 24092
