# 🎮 Tetris WPF

A simple implementation of the classic **Tetris** game built with **C# and WPF (Windows Presentation Foundation)**.  
The game features falling tetrominoes, scoring, line clearing, next piece preview, and basic controls.

---

## 🖼️ Features

- Classic **7 Tetris pieces** (I, O, T, S, Z, J, L) with rotation support.  
- **Grid-based gameplay** (15 rows × 10 columns).  
- **Line clearing** with score increments (+100 points per line).  
- **Next piece preview** window.  
- **Scoring system** displayed in real-time.  
- **Game Over detection** with final score popup.  
- **Restart button** to play again without closing the app.  
- Clean **WPF UI** with grid borders and piece coloring.  

---

## 🎮 Controls

| Key               | Action                          |
|-------------------|---------------------------------|
| **← Left Arrow**  | Move piece left                 |
| **→ Right Arrow** | Move piece right                |
| **↓ Down Arrow**  | Soft drop (move piece down)     |
| **↑ Up Arrow**    | Rotate piece clockwise          |
| **Space**         | Hard drop (instantly drop down) |

---

## 🛠️ Project Structure

- **MainWindow.xaml** → Defines the UI layout (game board, next piece preview, score, controls, restart button).  
- **MainWindow.xaml.cs** → Contains the game logic (piece movement, collision detection, line clearing, score updates).  
- **TetrisPiece.cs** → Defines the `TetrisPiece` class (type, position, rotation).  

---

## 🚀 How to Run

1. Open the solution in **Visual Studio**.  
2. Build the project (`Ctrl + Shift + B`).  
3. Run (`F5`) → the Tetris game window will open.  

---

## 📸 Preview

- **Main Game Area**: 10×15 grid where tetrominoes fall.  
- **Next Piece Preview**: Shows which piece will appear next.  
- **Score Display**: Updates as you clear lines.  
- **Restart Button**: Lets you start over after game over.  

<img width="407" height="410" alt="Screenshot 2025-08-22 220235" src="https://github.com/user-attachments/assets/3312498c-7716-44f1-a72e-41a094ae4114" />
<br>
<br>
<img width="427" height="410" alt="Screenshot 2025-08-22 220032" src="https://github.com/user-attachments/assets/ace1a8c8-1ec8-4693-a029-9bf6d88165e9" />


---

## 📂 Requirements

- **.NET 6 or later**  
- **Visual Studio 2022 (or newer)** with WPF support enabled  


