using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Windows.Input;
using System.ComponentModel.DataAnnotations;

namespace TetrisWPF
{
    public partial class MainWindow : Window
    {
        private const int Rows = 15;
        private const int Columns = 10;
        private const int BlockSize = 30;
        private const int PreviewBlockSize = 20;
        private DispatcherTimer? gameTimer;
        private int[,] gameGrid;
        private TetrisPiece? currentPiece;
        private int nextPieceType;
        private Random random;
        private int score;
        private bool gameOver;

        // Tetris piece shapes
        private readonly int[][][,] pieceShapes = new int[][][,]
        {
            // I-piece
            new int[][,] {
                new int[,] { {1,1,1,1} },
                new int[,] { {1},{1},{1},{1} }
            },
            // O-piece
            new int[][,] {
                new int[,] { {1,1},{1,1} }
            },
            // T-piece
            new int[][,] {
                new int[,] { {0,1,0},{1,1,1} },
                new int[,] { {1,0},{1,1},{1,0} },
                new int[,] { {1,1,1},{0,1,0} },
                new int[,] { {0,1},{1,1},{0,1} }
            },
            // S-piece
            new int[][,] {
                new int[,] { {0,1,1},{1,1,0} },
                new int[,] { {1,0},{1,1},{0,1} }
            },
            // Z-piece
            new int[][,] {
                new int[,] { {1,1,0},{0,1,1} },
                new int[,] { {0,1},{1,1},{1,0} }
            },
            // J-piece
            new int[][,] {
                new int[,] { {1,0,0},{1,1,1} },
                new int[,] { {1,1},{1,0},{1,0} },
                new int[,] { {1,1,1},{0,0,1} },
                new int[,] { {0,1},{0,1},{1,1} }
            },
            // L-piece
            new int[][,] {
                new int[,] { {0,0,1},{1,1,1} },
                new int[,] { {1,0},{1,0},{1,1} },
                new int[,] { {1,1,1},{1,0,0} },
                new int[,] { {1,1},{0,1},{0,1} }
            }
        };

        private readonly Color[] pieceColors = {
            Colors.Cyan,    // I
            Colors.Yellow,  // O
            Colors.Purple,  // T
            Colors.Green,   // S
            Colors.Red,     // Z
            Colors.Blue,    // J
            Colors.Orange   // L
        };


        public MainWindow()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            // Stop any existing timer first
            if (gameTimer != null)
            {
                gameTimer.Stop();
                gameTimer.Tick -= GameTick;
                gameTimer = null;
            }

            // Reset all game state
            gameGrid = new int[Rows, Columns];
            random = new Random();
            score = 0;
            gameOver = false;
            currentPiece = null;

            // Clear both canvases
            GameCanvas.Children.Clear();
            NextPieceCanvas.Children.Clear();

            // Set up canvas size
            GameCanvas.Width = Columns * BlockSize;
            GameCanvas.Height = Rows * BlockSize;

            DrawGrid();

            // Initialize the first two pieces
            nextPieceType = random.Next(pieceShapes.Length);
            SpawnNewPiece();
            UpdateNextPieceDisplay();

            // Set up the game loop with a fresh timer
            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(500);
            gameTimer.Tick += GameTick;
            gameTimer.Start();

            UpdateScore();

            // Make sure the window has focus for key events
            this.Focus();
        }

        private void GameTick(object sender, EventArgs e)
        {
            if (gameOver) return;

            if (currentPiece != null)
            {
                if (CanMove(currentPiece, 0, 1, currentPiece.Rotation))
                {
                    currentPiece.Y++;
                }
                else
                {
                    PlacePiece();
                    ClearLines();
                    SpawnNewPiece();

                    if (!CanMove(currentPiece, 0, 0, currentPiece.Rotation))
                    {
                        GameOver();
                    }
                }
                UpdateDisplay();
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameOver || currentPiece == null)
            {
                e.Handled = true;
                return;
            }

            switch (e.Key)
            {
                case Key.Left:
                    if (CanMove(currentPiece, -1, 0, currentPiece.Rotation))
                    {
                        currentPiece.X--;
                        UpdateDisplay();
                    }
                    e.Handled = true;
                    break;
                case Key.Right:
                    if (CanMove(currentPiece, 1, 0, currentPiece.Rotation))
                    {
                        currentPiece.X++;
                        UpdateDisplay();
                    }
                    e.Handled = true;
                    break;
                case Key.Down:
                    if (CanMove(currentPiece, 0, 1, currentPiece.Rotation))
                    {
                        currentPiece.Y++;
                        UpdateDisplay();
                    }
                    e.Handled = true;
                    break;
                case Key.Up:
                    int newRotation = (currentPiece.Rotation + 1) % pieceShapes[currentPiece.Type].Length;
                    if (CanMove(currentPiece, 0, 0, newRotation))
                    {
                        currentPiece.Rotation = newRotation;
                        UpdateDisplay();
                    }
                    e.Handled = true;
                    break;
                case Key.Space:
                    // Hard drop - only execute if game is active
                    if (!gameOver && currentPiece != null)
                    {
                        while (CanMove(currentPiece, 0, 1, currentPiece.Rotation))
                        {
                            currentPiece.Y++;
                        }
                        UpdateDisplay();
                    }
                    e.Handled = true;
                    break;
            }
        }

        private void SpawnNewPiece()
        {
            // Use the next piece type for the current piece
            currentPiece = new TetrisPiece
            {
                Type = nextPieceType,
                X = Columns / 2 - 2,
                Y = 0,
                Rotation = 0
            };

            // Generate a new next piece
            nextPieceType = random.Next(pieceShapes.Length);
            UpdateNextPieceDisplay();
        }

        private void UpdateNextPieceDisplay()
        {
            NextPieceCanvas.Children.Clear();

            // Get the shape of the next piece (always use rotation 0 for preview)
            int[,] shape = pieceShapes[nextPieceType][0];
            Color color = pieceColors[nextPieceType];

            // Calculate centering offset
            int shapeWidth = shape.GetLength(1);
            int shapeHeight = shape.GetLength(0);
            double offsetX = (NextPieceCanvas.Width - (shapeWidth * PreviewBlockSize)) / 2;
            double offsetY = (NextPieceCanvas.Height - (shapeHeight * PreviewBlockSize)) / 2;

            // Draw the next piece
            for (int r = 0; r < shapeHeight; r++)
            {
                for (int c = 0; c < shapeWidth; c++)
                {
                    if (shape[r, c] == 1)
                    {
                        Rectangle rect = new Rectangle
                        {
                            Width = PreviewBlockSize - 1,
                            Height = PreviewBlockSize - 1,
                            Fill = new SolidColorBrush(color),
                            Stroke = Brushes.White,
                            StrokeThickness = 1
                        };
                        Canvas.SetLeft(rect, offsetX + c * PreviewBlockSize);
                        Canvas.SetTop(rect, offsetY + r * PreviewBlockSize);
                        NextPieceCanvas.Children.Add(rect);
                    }
                }
            }
        }

        private bool CanMove(TetrisPiece piece, int deltaX, int deltaY, int rotation)
        {
            int newX = piece.X + deltaX;
            int newY = piece.Y + deltaY;
            int[,] shape = pieceShapes[piece.Type][rotation];

            for (int r = 0; r < shape.GetLength(0); r++)
            {
                for (int c = 0; c < shape.GetLength(1); c++)
                {
                    if (shape[r, c] == 1)
                    {
                        int gridX = newX + c;
                        int gridY = newY + r;

                        if (gridX < 0 || gridX >= Columns || gridY >= Rows)
                            return false;

                        if (gridY >= 0 && gameGrid[gridY, gridX] != 0)
                            return false;
                    }
                }
            }
            return true;
        }

        private void PlacePiece()
        {
            if (currentPiece == null) return;

            int[,] shape = pieceShapes[currentPiece.Type][currentPiece.Rotation];

            for (int r = 0; r < shape.GetLength(0); r++)
            {
                for (int c = 0; c < shape.GetLength(1); c++)
                {
                    if (shape[r, c] == 1)
                    {
                        int gridX = currentPiece.X + c;
                        int gridY = currentPiece.Y + r;

                        if (gridY >= 0 && gridY < Rows && gridX >= 0 && gridX < Columns)
                        {
                            gameGrid[gridY, gridX] = currentPiece.Type + 1;
                        }
                    }
                }
            }
        }

        private void ClearLines()
        {
            int linesCleared = 0;

            for (int r = Rows - 1; r >= 0; r--)
            {
                bool fullLine = true;
                for (int c = 0; c < Columns; c++)
                {
                    if (gameGrid[r, c] == 0)
                    {
                        fullLine = false;
                        break;
                    }
                }

                if (fullLine)
                {
                    // Move all lines above down
                    for (int moveRow = r; moveRow > 0; moveRow--)
                    {
                        for (int c = 0; c < Columns; c++)
                        {
                            gameGrid[moveRow, c] = gameGrid[moveRow - 1, c];
                        }
                    }

                    // Clear top row
                    for (int c = 0; c < Columns; c++)
                    {
                        gameGrid[0, c] = 0;
                    }

                    linesCleared++;
                    r++; // Check this row again
                }
            }

            if (linesCleared > 0)
            {
                score += linesCleared * 100;
                UpdateScore();
            }
        }

        private void UpdateDisplay()
        {
            // Clear previous display
            GameCanvas.Children.Clear();
            DrawGrid();

            // Draw placed pieces
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    if (gameGrid[r, c] != 0)
                    {
                        DrawBlock(c, r, pieceColors[gameGrid[r, c] - 1]);
                    }
                }
            }

            // Draw current falling piece
            if (currentPiece != null)
            {
                int[,] shape = pieceShapes[currentPiece.Type][currentPiece.Rotation];
                Color color = pieceColors[currentPiece.Type];

                for (int r = 0; r < shape.GetLength(0); r++)
                {
                    for (int c = 0; c < shape.GetLength(1); c++)
                    {
                        if (shape[r, c] == 1)
                        {
                            int drawX = currentPiece.X + c;
                            int drawY = currentPiece.Y + r;

                            if (drawY >= 0 && drawY < Rows && drawX >= 0 && drawX < Columns)
                            {
                                DrawBlock(drawX, drawY, color);
                            }
                        }
                    }
                }
            }
        }

        private void DrawGrid()
        {
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    Rectangle rect = new Rectangle
                    {
                        Width = BlockSize,
                        Height = BlockSize,
                        Stroke = Brushes.Gray,
                        StrokeThickness = 0.5,
                        Fill = Brushes.Black
                    };
                    Canvas.SetLeft(rect, c * BlockSize);
                    Canvas.SetTop(rect, r * BlockSize);
                    GameCanvas.Children.Add(rect);
                }
            }
        }

        private void DrawBlock(int x, int y, Color color)
        {
            Rectangle rect = new Rectangle
            {
                Width = BlockSize - 1,
                Height = BlockSize - 1,
                Fill = new SolidColorBrush(color),
                Stroke = Brushes.White,
                StrokeThickness = 1
            };
            Canvas.SetLeft(rect, x * BlockSize);
            Canvas.SetTop(rect, y * BlockSize);
            GameCanvas.Children.Add(rect);
        }

        private void UpdateScore()
        {
            if (ScoreText != null)
            {
                ScoreText.Text = $"Score: {score}";
            }
        }

        private void GameOver()
        {
            gameOver = true;
            gameTimer?.Stop();
            MessageBox.Show($"Game Over! Final Score: {score}", "Tetris");
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            InitializeGame();
        }
    }

    public class TetrisPiece
    {
        public int Type { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Rotation { get; set; }
    }
}