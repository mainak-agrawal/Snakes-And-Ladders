# Snakes and Ladders

A console-based Snakes and Ladders game written in C# by **Mainak Agrawal**, without the use of AI (except for this README).

## About

This is a fully interactive, console-rendered Snakes and Ladders game that runs in the terminal. Players take turns rolling a dice, moving across the board, and encountering snakes (which drop you down) and ladders (which lift you up). The first player to reach the last tile wins.

## Features

- Configurable board size (default 10×10)
- Configurable number of snakes and ladders with custom coordinates
- Support for multiple players
- Console-printed board showing snake/ladder positions, path markers, and current player locations
- Turn-by-turn game loop with win detection

## Project Structure

```
SnakesAndLadders/
├── src/
│   ├── Program.cs        # Entry point
│   ├── GameManager.cs    # Orchestrates game setup and the main game loop
│   ├── Game.cs           # Game state and turn logic
│   ├── Board.cs          # Board initialisation, movement, and rendering
│   ├── Player.cs         # Player name and position
│   ├── Snake.cs          # Snake with mouth and tail coordinates
│   ├── Ladder.cs         # Ladder with foot and head coordinates
│   └── Dice.cs           # Dice roll logic
└── SnakesAndLadders.sln
```

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## How to Run

```bash
git clone <repo-url>
cd SnakesAndLadders
dotnet build
dotnet run --project src/SnakesAndLadders.csproj
```

## How to Play

1. Enter the board side length (or press Enter for the default of 10).
2. Enter the number of snakes and their mouth/tail coordinates.
3. Enter the number of ladders and their foot/head coordinates.
4. Enter the number of players and their names.
5. Players take turns; the game rolls the dice and moves automatically.
6. The game ends when a player lands exactly on the last tile.

## Board Coordinates

The board uses a 2D coordinate system `(row, col)` starting at `(0,0)` in the bottom-left corner. The board is traversed in a boustrophedon (snake) pattern — left-to-right on even rows, right-to-left on odd rows.
