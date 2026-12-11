
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Media;
using System.IO;
namespace SnakeGame
{
    public partial class Form1 : Form
    {
        List<Circle> snake = new List<Circle>();
        Circle food = new Circle();
        Random rand = new Random();

        string direction = "right";

        int cell = 16;
        int maxX, maxY;

        int score = 0;
        int highScore = 0;
        int level = 1;

        bool isPaused = false;
        bool gameOver = false;
        private SoundPlayer eatSoundPlayer;

        public Form1()
        {
            InitializeComponent();

            // Load Food Eat Sound
            eatSoundPlayer = new SoundPlayer(
                Path.Combine(Application.StartupPath, "EatSound.wav"));

            eatSoundPlayer.Load();

            this.KeyPreview = true;

            gameTimer.Interval = 100;

            picCanvas.BackColor = Color.FromArgb(15, 22, 35);

            lblHighScore.Text = "High Score : 0";
            lblLevel.Text = "Level : 1";
        }

        // Food Eat Sound

        // Food Eat Sound
        private void PlayEatSound()
        {
            eatSoundPlayer.Play();
        }

        // Arrow Keys and WASD Controls
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (isPaused || gameOver || snake.Count == 0)
                return base.ProcessCmdKey(ref msg, keyData);

            if ((keyData == Keys.Left || keyData == Keys.A)
                && direction != "right")
                direction = "left";

            else if ((keyData == Keys.Right || keyData == Keys.D)
                && direction != "left")
                direction = "right";

            else if ((keyData == Keys.Up || keyData == Keys.W)
                && direction != "down")
                direction = "up";

            else if ((keyData == Keys.Down || keyData == Keys.S)
                && direction != "up")
                direction = "down";

            else
                return base.ProcessCmdKey(ref msg, keyData);

            return true;
        }

        // Start Game
        private void startButton_Click(object sender, EventArgs e)
        {
            maxX = picCanvas.Width / cell;
            maxY = picCanvas.Height / cell;

            snake.Clear();

            direction = "right";

            score = 0;
            txtScore.Text = "Score : " + score;

            level = 1;
            gameTimer.Interval = 100;
            lblLevel.Text = "Level : " + level;

            isPaused = false;
            gameOver = false;

            btnPause.Text = "Pause";

            for (int i = 0; i < 4; i++)
            {
                snake.Add(new Circle
                {
                    X = 10 - i,
                    Y = 5
                });
            }

            PlaceFood();

            gameTimer.Start();

            picCanvas.Invalidate();
        }

        // Place Food
        private void PlaceFood()
        {
            do
            {
                food.X = rand.Next(0, maxX);
                food.Y = rand.Next(0, maxY);
            }
            while (snake.Any(s =>
                s.X == food.X && s.Y == food.Y));
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Keyboard controls handled in ProcessCmdKey
        }

        // Game Timer

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (snake.Count == 0 || gameOver || isPaused)
                return;

            int tailX = snake[snake.Count - 1].X;
            int tailY = snake[snake.Count - 1].Y;

            // Move Snake Body
            for (int i = snake.Count - 1; i > 0; i--)
            {
                snake[i].X = snake[i - 1].X;
                snake[i].Y = snake[i - 1].Y;
            }

            // Move Snake Head
            if (direction == "left")
                snake[0].X--;

            if (direction == "right")
                snake[0].X++;

            if (direction == "up")
                snake[0].Y--;

            if (direction == "down")
                snake[0].Y++;

            // Wall Collision
            if (snake[0].X < 0 || snake[0].X >= maxX ||
                snake[0].Y < 0 || snake[0].Y >= maxY)
            {
                EndGame();
                return;
            }

            // Self Collision
            for (int i = 1; i < snake.Count; i++)
            {
                if (snake[0].X == snake[i].X &&
                    snake[0].Y == snake[i].Y)
                {
                    EndGame();
                    return;
                }
            }

            // Food Collision
            if (snake[0].X == food.X &&
                snake[0].Y == food.Y)
            {
                score++;

                // Play Food Eat Sound
                PlayEatSound();

                txtScore.Text = "Score : " + score;

                // Update High Score
                if (score > highScore)
                {
                    highScore = score;
                    lblHighScore.Text = "High Score : " + highScore;
                }

                // Increase Snake Length
                snake.Add(new Circle
                {
                    X = tailX,
                    Y = tailY
                });

                // Level System
                int newLevel = (score / 5) + 1;

                if (newLevel > level)
                {
                    level = newLevel;

                    lblLevel.Text = "Level : " + level;

                    gameTimer.Interval = Math.Max(
                        50,
                        100 - ((level - 1) * 10)
                    );
                }

                PlaceFood();
            }

            picCanvas.Invalidate();
        }


        // Game Over

        private void EndGame()
        {
            gameTimer.Stop();

            gameOver = true;
            isPaused = false;

            btnPause.Text = "Pause";

            picCanvas.Invalidate();
        }


        // Pause and Resume
        private void btnPause_Click(object sender, EventArgs e)
        {
            if (gameOver || snake.Count == 0)
                return;

            if (isPaused == false)
            {
                gameTimer.Stop();
                isPaused = true;
                btnPause.Text = "Resume";
            }
            else
            {
                gameTimer.Start();
                isPaused = false;
                btnPause.Text = "Pause";
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();

            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit the game?",
                "Exit Game",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                if (!gameOver && snake.Count > 0 && !isPaused)
                {
                    gameTimer.Start();
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();

            DialogResult result = MessageBox.Show(
                "Return to Main Menu?",
                "Main Menu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                WelcomeForm menu = new WelcomeForm();
                menu.Show();
                this.Close();
            }
            else
            {
                if (!gameOver && !isPaused)
                {
                    gameTimer.Start();
                }
            }
        }

        // Draw Snake, Food, Grid and Eyes
        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw Grid
            using (Pen gridPen = new Pen(
                Color.FromArgb(30, 255, 255, 255)))
            {
                for (int x = 0; x < picCanvas.Width; x += cell)
                {
                    e.Graphics.DrawLine(
                        gridPen, x, 0, x, picCanvas.Height);
                }

                for (int y = 0; y < picCanvas.Height; y += cell)
                {
                    e.Graphics.DrawLine(
                        gridPen, 0, y, picCanvas.Width, y);
                }
            }

            if (snake.Count == 0)
                return;

            // Food Glow
            int foodX = food.X * cell;
            int foodY = food.Y * cell;

            using (SolidBrush glow = new SolidBrush(
                Color.FromArgb(65, 255, 69, 0)))
            {
                e.Graphics.FillEllipse(
                    glow,
                    foodX - 5,
                    foodY - 5,
                    cell + 10,
                    cell + 10
                );
            }

            // Draw Food
            e.Graphics.FillEllipse(
                Brushes.OrangeRed,
                foodX,
                foodY,
                cell,
                cell
            );

            // Draw Snake Body and Head
            for (int i = 0; i < snake.Count; i++)
            {
                Brush colour = (i == 0)
                    ? Brushes.LimeGreen
                    : Brushes.MediumSeaGreen;

                e.Graphics.FillEllipse(
                    colour,
                    snake[i].X * cell,
                    snake[i].Y * cell,
                    cell,
                    cell
                );
            }

            // Draw Bigger Snake Eyes
            int headX = snake[0].X * cell;
            int headY = snake[0].Y * cell;

            int eye1X, eye1Y;
            int eye2X, eye2Y;

            if (direction == "right")
            {
                eye1X = headX + 8;
                eye1Y = headY + 2;

                eye2X = headX + 8;
                eye2Y = headY + 9;
            }
            else if (direction == "left")
            {
                eye1X = headX + 2;
                eye1Y = headY + 2;

                eye2X = headX + 2;
                eye2Y = headY + 9;
            }
            else if (direction == "up")
            {
                eye1X = headX + 2;
                eye1Y = headY + 2;

                eye2X = headX + 9;
                eye2Y = headY + 2;
            }
            else
            {
                eye1X = headX + 2;
                eye1Y = headY + 8;

                eye2X = headX + 9;
                eye2Y = headY + 8;
            }

            // White Eyes
            e.Graphics.FillEllipse(
                Brushes.White,
                eye1X, eye1Y, 6, 6
            );

            e.Graphics.FillEllipse(
                Brushes.White,
                eye2X, eye2Y, 6, 6
            );

            // Black Pupils
            e.Graphics.FillEllipse(
                Brushes.Black,
                eye1X + 2, eye1Y + 2, 3, 3
            );

            e.Graphics.FillEllipse(
                Brushes.Black,
                eye2X + 2, eye2Y + 2, 3, 3
            );


            // Game Over Screen
            if (gameOver)
            {
                using (SolidBrush overlay = new SolidBrush(
                    Color.FromArgb(210, 10, 15, 25)))
                {
                    e.Graphics.FillRectangle(
                        overlay,
                        0, 0,
                        picCanvas.Width,
                        picCanvas.Height
                    );
                }

                using (Font titleFont = new Font(
                    "Segoe UI", 28, FontStyle.Bold))
                using (Font scoreFont = new Font(
                    "Segoe UI", 17, FontStyle.Bold))
                using (Font messageFont = new Font(
                    "Segoe UI", 11, FontStyle.Regular))
                using (SolidBrush redBrush = new SolidBrush(Color.OrangeRed))
                using (SolidBrush whiteBrush = new SolidBrush(Color.White))
                using (SolidBrush greenBrush = new SolidBrush(Color.LimeGreen))
                {
                    string title = "GAME OVER!";
                    string scoreText = "Your Score: " + score;
                    string message = "Better luck next time!";
                    string restart = "Click START GAME to Restart";

                    SizeF titleSize = e.Graphics.MeasureString(title, titleFont);
                    SizeF scoreSize = e.Graphics.MeasureString(scoreText, scoreFont);
                    SizeF messageSize = e.Graphics.MeasureString(message, messageFont);
                    SizeF restartSize = e.Graphics.MeasureString(restart, messageFont);

                    float centerX = picCanvas.Width / 2f;
                    float centerY = picCanvas.Height / 2f;

                    e.Graphics.DrawString(
                        title, titleFont, redBrush,
                        centerX - titleSize.Width / 2,
                        centerY - 85
                    );

                    e.Graphics.DrawString(
                        scoreText, scoreFont, whiteBrush,
                        centerX - scoreSize.Width / 2,
                        centerY - 25
                    );

                    e.Graphics.DrawString(
                        message, messageFont, whiteBrush,
                        centerX - messageSize.Width / 2,
                        centerY + 20
                    );

                    e.Graphics.DrawString(
                        restart, messageFont, greenBrush,
                        centerX - restartSize.Width / 2,
                        centerY + 60
                    );
                }
            }

        }
    }
}
