using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SnakeGame
{
    public partial class Form1 : Form
    {
        List<Circle> snake = new List<Circle>();
        Circle food = new Circle();
        Random rand = new Random();

        string direction = "right";
        int cell = 16;      // har dabbe ka size
        int maxX, maxY;     // grid mein kitne dabbe hain
        int score = 0;

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            gameTimer.Interval = 100;
            picCanvas.BackColor = Color.Silver;
        }

        // Arrow keys ko button se pehle pakarta hai
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Left && direction != "right") direction = "left";
            else if (keyData == Keys.Right && direction != "left") direction = "right";
            else if (keyData == Keys.Up && direction != "down") direction = "up";
            else if (keyData == Keys.Down && direction != "up") direction = "down";
            else return base.ProcessCmdKey(ref msg, keyData);

            return true;
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            maxX = picCanvas.Width / cell;
            maxY = picCanvas.Height / cell;

            snake.Clear();
            direction = "right";

            score = 0;
            txtScore.Text = "Score : " + score;

            for (int i = 0; i < 4; i++)
                snake.Add(new Circle { X = 10 - i, Y = 5 });

            PlaceFood();

            gameTimer.Start();
            picCanvas.Invalidate();
        }

        // Food ki nayi jagah (snake ke jism par nahi)
        private void PlaceFood()
        {
            do
            {
                food.X = rand.Next(0, maxX);
                food.Y = rand.Next(0, maxY);
            }
            while (snake.Any(s => s.X == food.X && s.Y == food.Y));
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // keys ProcessCmdKey mein handle ho rahi hain
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // tail ki purani jagah yaad rakhein (grow karne ke liye)
            int tailX = snake[snake.Count - 1].X;
            int tailY = snake[snake.Count - 1].Y;

            // body ko aage wale hisse ki jagah par le jao (tail se shuru)
            for (int i = snake.Count - 1; i > 0; i--)
            {
                snake[i].X = snake[i - 1].X;
                snake[i].Y = snake[i - 1].Y;
            }

            // head ko direction mein hilao
            if (direction == "left") snake[0].X--;
            if (direction == "right") snake[0].X++;
            if (direction == "up") snake[0].Y--;
            if (direction == "down") snake[0].Y++;

            // wall collision
            if (snake[0].X < 0 || snake[0].X >= maxX ||
                snake[0].Y < 0 || snake[0].Y >= maxY)
            {
                gameTimer.Stop();
                MessageBox.Show("Game Over! Score: " + score);
                return;
            }

            // food khaya?
            if (snake[0].X == food.X && snake[0].Y == food.Y)
            {
                score++;
                txtScore.Text = "Score : " + score;
                snake.Add(new Circle { X = tailX, Y = tailY });
                PlaceFood();
            }

            picCanvas.Invalidate();
        }

        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (snake.Count == 0) return; // game shuru hone se pehle kuch draw nahi

            // food
            e.Graphics.FillEllipse(Brushes.DarkRed,
                food.X * cell, food.Y * cell, cell, cell);

            // snake
            for (int i = 0; i < snake.Count; i++)
            {
                Brush colour = (i == 0) ? Brushes.Black : Brushes.Aquamarine;
                e.Graphics.FillEllipse(colour,
                    snake[i].X * cell, snake[i].Y * cell, cell, cell);
            }
        }
    }
}