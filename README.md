# 🐍 Snake Game – C# Windows Forms

A classic Snake Game developed using **C# and Windows Forms** in Visual Studio. The game provides an interactive experience with keyboard controls, sound effects, score tracking, multiple levels, and increasing difficulty.

## 🎮 Project Overview

The Snake Game allows players to control a snake that moves around a grid-based game board. The objective is to eat food, increase the snake's length, and achieve the highest possible score without colliding with the walls or the snake's own body.

## ✨ Features

- **Keyboard Controls:** Control the snake using Arrow Keys or WASD.
- **Score System:** Earn one point every time the snake eats food.
- **High Score:** Tracks the highest score during the application session.
- **Level System:** Level increases after every 5 points.
- **Increasing Speed:** Snake speed increases as the level increases.
- **Pause and Resume:** Pause or continue the game whenever needed.
- **Collision Detection:** Detects collisions with walls and the snake's body.
- **Sound Effects:** Plays a sound when the snake eats food.
- **Random Food Generation:** Food appears at random positions without overlapping the snake.
- **Graphics and Animation:** Features a dark-themed grid, colorful snake, glowing food, and animated movement.
- **Game Over Screen:** Displays the final score and restart instructions.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET Windows Forms | Graphical User Interface |
| Visual Studio | Development environment |
| System.Drawing | Graphics and drawing |
| System.Media | Sound effects |
| System.Collections.Generic | Dynamic List for snake segments |
| LINQ | Checking food and snake positions |

## 🎯 Game Controls

| Key | Action |
|---|---|
| ↑ | Move Up |
| ↓ | Move Down |
| ← | Move Left |
| → | Move Right |
| W | Move Up |
| S | Move Down |
| A | Move Left |
| D | Move Right |
| Pause Button | Pause the game |
| Resume Button | Continue the game |
| Start Game Button | Start or restart the game |
| Exit Button | Close the application |

## 📈 Level and Scoring System

The game starts at Level 1.

- Every food item increases the score by 1.
- Every 5 points increases the level.
- Each new level makes the snake move faster.
- The timer interval decreases as the level increases.
- The minimum timer interval is 50 milliseconds.

## 🧠 Core Programming Concepts

This project demonstrates the practical implementation of:

- Object-Oriented Programming (OOP)
- Classes and Objects
- Inheritance
- Lists and Collections
- Loops and Conditional Statements
- Methods and Constructors
- Event Handling
- Timer-Based Movement
- Collision Detection
- Random Number Generation
- Graphics Programming
- Exception-Free Resource Management using `using` statements

## 📂 Project Structure

```text
SnakeGame/
│
├── Form1.cs
├── Form1.Designer.cs
├── Form1.resx
├── Circle.cs
├── Program.cs
├── EatSound.wav
├── SnakeGame.csproj
└── README.md
```

*Note: The exact file structure may vary depending on the Visual Studio project configuration.*

## 🚀 How to Run the Project

1. Clone or download this repository.
2. Open the `SnakeGame.sln` file in Visual Studio.
3. Make sure the required .NET Windows Forms workload is installed.
4. Ensure that `EatSound.wav` is available in the application's startup directory.
5. Build the project.
6. Run the application.
7. Click **Start Game** to begin playing.

## 🕹️ How to Play

1. Click the Start Game button.
2. Use Arrow Keys or WASD to control the snake.
3. Eat the orange food to increase your score and snake length.
4. Reach new levels to increase the game difficulty.
5. Avoid hitting the walls or your own body.
6. Try to achieve the highest score!

## 👩‍💻 Developer

**Developed as a C# Windows Forms project.**

## 📜 License

This project is created for educational and learning purposes.
