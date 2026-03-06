# 🎯 Bulls and Cows - C# .NET

A classic logic and code-breaking game implemented in **C#** using the **.NET** framework.

This project was developed with a strong emphasis on **Object-Oriented Programming (OOP)** principles and clean architecture, showcasing modular design, maintainability, and robust logic using modern .NET features.

---

## 🧠 Architecture & OOP Principles

The game's architecture is deeply rooted in OOP methodologies to ensure separation of concerns and scalability:

- **Encapsulation:** Game logic and state management are strictly encapsulated within dedicated classes. Access modifiers are used meticulously to protect the internal state of objects.
- **Abstraction:** Complex gameplay mechanics are abstracted into simple, intuitive interfaces or base classes, making the main game loop clean and highly readable.
- **Modularity & Separation of Concerns:** The project is strictly structured into two distinct layers to separate the backend logic from the frontend interface. The core game mechanics reside in the MastermindGUILogic module, which handles rules, state, and comparisons through classes like GameLogic.cs, Sequence.cs, and SequenceComparison.cs. The graphical interface is managed independently in the MastermindGUIUI module, utilizing specialized Windows Forms components such as GameBoard.cs, ColorSelection.cs, and NumberOfGuessesSetup.cs. This clear division ensures highly maintainable and easily testable code.

---

## 🎮 How to Play

1. The computer generates a secret 4-digit code. Each digit is unique (no duplicates).
2. The player attempts to guess the code within a limited number of turns.
3. After each guess, the computer provides feedback:
   - **Black:** Correct digit in the correct position.
   - **Yellow:** Correct digit, but in the wrong position.
4. The game continues until the player guesses the exact code (4 Blacks) or runs out of attempts.

---

## 🚀 Getting Started

### Installation & Execution

1. Clone the repository:
   ```bash
   git clone [https://github.com/shirelbar80/Bulls-and-Cows.git]
   ```
2. Open the Visual Studio Solution
3. Choose MastermindGUIUI as your startup project
4. Run the program
