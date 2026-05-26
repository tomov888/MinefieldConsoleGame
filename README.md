# Minefield Console Game

Minefield Console Game is a small terminal-based navigation game built with .NET. You start near the bottom of a 10x10 grid and try to reach the top row without running out of lives. Some cells hide mines, so every move is a tradeoff between progress and risk.

The game is intentionally simple to pick up: choose a difficulty, move with the arrow keys, and find a safe path through the field.

## Game Goal

Your objective is to move the player from the starting position on the bottom of the board to any cell on the top row.

- Board size: 10x10
- Starting position: `E10`
- Starting lives: 3
- Controls: arrow keys only
- Win condition: reach row `1`
- Loss condition: trigger mines until lives reach `0`

## Difficulty Levels

Before the game starts, you choose one of three difficulty levels:

- Easy: 10 mines
- Medium: 20 mines
- Hard: 30 mines

![Difficulty selection](Screenshots/choose-difficulty.png)

## How To Play

Each turn, press an arrow key to move one cell up, down, left, or right.

### Board Symbols

- `P` = your current position
- `.` = unopened cell
- blank space = opened safe cell
- `X` = a mine you triggered
- `*` = hidden mine, revealed only on the final board after the game ends

### Rules

1. The starting cell is already open.
2. Moving onto a safe unopened cell opens it and counts as a move.
3. Moving onto an already opened safe cell is allowed and still counts as a move.
4. Stepping on a mine costs 1 life and counts as a move.
5. After a mine is triggered, that mine becomes inactive, so the cell can be crossed later.
6. Attempting to move outside the board is rejected and does not count as a move.
7. The game ends immediately when you reach the top row or lose your last life.

## Example: Start Of The Game

At the start, the board is hidden except for the initial player position. The status line explains the controls and shows the selected difficulty.

![Start of the game](Screenshots/start-of-the-game-screen.png)

## Possible Outcomes

### Victory

You win as soon as your player reaches the top row. The final screen keeps your player position visible and reveals the remaining hidden mines.

![Victory screen](Screenshots/victory-screen.png)

### Game Over

You lose when you trigger the third mine and your lives drop to zero. The final screen reveals all remaining hidden mines so you can see the full board state.

![Game over screen](Screenshots/game-over-screen.png)

## Running The Game

From the solution directory, run:

```bash
dotnet run --project MinefieldGame/MinefieldGame.ConsoleUI
```

Or open the solution in your preferred IDE and start the `MinefieldGame.ConsoleUI` project.

## Project Structure

- `MinefieldGame.Core` contains the game rules, board model, mine placement, and turn resolution.
- `MinefieldGame.ConsoleUI` contains rendering, input handling, status messages, and the console game loop.
- `MinefieldGame.Core.Tests` and `MinefieldGame.ConsoleUI.Tests` contain automated tests for the gameplay and UI helpers.
