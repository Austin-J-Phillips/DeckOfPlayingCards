# 🃏 5 Card Draw (C#)

![.NET](https://img.shields.io/badge/.NET-ConsoleApp-blue)
![Language](https://img.shields.io/badge/C%23-Programming-green)
![Status](https://img.shields.io/badge/Status-Complete-brightgreen)

---

## 📸 Example Output

⚠️ Note: The output below is an example. Each execution will produce different results due to shuffling.

![Hand Dealt](Images/hand-dealt-output.png)

---

## 📌 Features

- 🧮 Computes:
  - A shuffled 52-card deck
  - Five-card hands for multiple players
  - Sorted hands based on card values
- 🖥️ Clean console-based user interaction
- 🧱 Demonstrates core C# fundamentals:
  - Classes and objects (OOP)
  - Methods and encapsulation
  - Input parsing and arithmetic operations

---


## 🧠 Algorithm Overview

This application simulates a simplified 5 Card Draw dealing process using an object-oriented design. It models a deck of cards, multiple player hands, and the dealing of cards from a shuffled deck.

---

### 🔹 Program Initialization

- A `Deck` object is instantiated.
  - The deck is automatically built with 52 standard playing cards.
  - The deck is shuffled using a randomized swapping algorithm.
- An array of `Hand` objects is created to represent each player.
- A fixed number of players (4) and hand size (5 cards per player) are defined.

---

### 🔹 Hand Initialization

- A loop initializes each element in the `Hand[]` array.
- Each player is assigned an empty hand.

---

### 🔹 Dealing Process

- Cards are dealt in rounds rather than player-by-player:
  - For each iteration up to the hand size (5 rounds):
    - Each player receives one card per round.
    - Cards are removed from the top of the deck using the `DealCard()` method.
- This simulates real-world dealing where cards are distributed one at a time in sequence to each player.

---

### 🔹 Card Storage and Sorting

- Each `Hand` maintains a list of `Card` objects.
- When a card is added:
  - It is inserted into the hand.
  - The hand is automatically sorted using a bubble sort algorithm based on card value.
- Sorting ensures that each hand is displayed in ascending order of card rank.

---

### 🔹 Deck Management

- The `Deck` class:
  - Stores a list of 52 `Card` objects.
  - Uses a combination of faces, suits, and values to construct the full deck.
  - Shuffles the deck using repeated Fisher-Yates-style swapping.
  - Removes and returns the top card when dealing.

---

### 🔹 Output Generation

- After dealing is complete:
  - A header message is displayed.
  - Each player's hand is printed.
  - Cards within each hand are displayed in sorted order.
  - Each hand is formatted using the overridden `ToString()` method in the `Hand` class.

---

### 🔹 Design Structure

- **`Card` class** → Represents an individual playing card with face, suit, color, and value.
- **`Deck` class** → Manages creation, shuffling, and dealing of cards.
- **`Hand` class** → Stores and sorts a collection of cards for each player.
- **`HandOfPlayingCards` (Main)** → Controls program flow, dealing logic, and output display.

---

### 🔹 Summary of Flow

1. Build and shuffle deck  
2. Initialize player hands  
3. Deal cards in rounds (one per player per iteration)  
4. Sort each hand automatically  
5. Display each player's sorted hand  

---

## ▶️ Getting Started

### Prerequisites

* .NET SDK installed
* Visual Studio or compatible IDE

### Run the App

```bash
dotnet build
dotnet run
```

Or in Visual Studio:

* Open the `.sln` file
* Press `F5` to run

---

## 💻 Example Run

⚠️ Note: The output below is an example. Each execution will produce different results due to shuffling.

```text
Shuffle-up and deal!

Player 1
=================
5 of Hearts
8 of Spades
9 of Spades
Jack of Spades
King of Spades

Player 2
=================
2 of Spades
4 of Spades
Jack of Diamonds
Jack of Hearts
King of Hearts

Player 3
=================
8 of Clubs
9 of Clubs
Jack of Clubs
King of Diamonds
King of Clubs

Player 4
=================
6 of Diamonds
8 of Hearts
10 of Hearts
10 of Spades
Queen of Hearts
```

---

## 📁 Project Structure

```text
DeckOfPlayingCards/
│
├── DeckOfPlayingCards.sln
├── DeckOfPlayingCards/
│   ├── HandOfPlayingCards.cs
│   ├── Deck.cs
│   ├── Card.cs
│   ├── Hand.cs
│   ├── DeckOfPlayingCards.csproj
│
├── Images/
│   └── hand-dealt-output.png

```

---

## ⚠️ Limitations

- The application is single-run and does not include a persistent menu loop for repeated operations within the same session.

---

## 🚀 Future Improvements

* [ ] Convert to GUI (WinForms or WPF)
* [ ] Display who has the best hand
* [ ] Implement menu to display new hand or exit

---

## 🔗 Repository

https://github.com/Austin-J-Phillips/DeckOfPlayingCards

---

## 📜 License

This project is open-source and available for educational use.

---

## 👤 Author

Austin Phillips
C# Developer (Learning & Building Projects)