using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SnakeGame
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            Form1 game = new Form1();

            game.Show();

            this.Hide();
        }

        private void btnInstructions_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "HOW TO PLAY SNAKE GAME\n\n" +
                "1. Use Arrow Keys or WASD to move.\n" +
                "2. Eat food to increase your score.\n" +
                "3. Avoid hitting the walls.\n" +
                "4. Avoid hitting your own body.\n" +
                "5. Press Pause to stop the game.\n\n" +
                "GOOD LUCK!",
                "Game Instructions",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit Game",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
