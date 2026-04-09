using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TerAA_FlappyBird
{
    public partial class Form1 : Form
    {

        Pipe pipeOne = null;

        int gravity = 5;
        int pipeCounter = 0;
        int pipeUpStartTop = 9;
        int pipeDownStartTop = 10;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnNewGameEMann.Visible = false;
            pipeOne = new Pipe(100, "Top", 8);


        }


        private void tmrGameEmann_Tick(object sender, EventArgs e)
        {
            // bird bewegen
            pbxFlappyBirdEmann.Top += gravity;

            // pipes bewegen
            pbxPipeDownEmann.Left -= pipeOne.GetPipeSpeed();
            pbxPipeUpEmann.Left -= pipeOne.GetPipeSpeed();


            lblScoreEmann.Text = pipeCounter.ToString();

            // pipeDown voorbij
            if (pbxPipeDownEmann.Left < -70)
            {
                pbxPipeDownEmann.Left = 500;
                pipeCounter++;
                UpdatePipeDifficulty(pipeOne);
                // pas hoogte aan bij reset
                pbxPipeDownEmann.Top = 100 + pipeOne.GetPipeHeight(); // 300 = startTop, pas aan naar wens
            }

            // pipeUp voorbij
            if (pbxPipeUpEmann.Left < -50)
            {
                pbxPipeUpEmann.Left = 450;
                pipeCounter++;
                UpdatePipeDifficulty(pipeOne);
                pbxPipeUpEmann.Top = 1 - pipeOne.GetPipeHeight(); // 100 = startTop voor bovenste pipe
            }

            if (pbxFlappyBirdEmann.Bounds.IntersectsWith(pbxPipeUpEmann.Bounds) ||
                pbxFlappyBirdEmann.Bounds.IntersectsWith(pbxPipeDownEmann.Bounds) ||
                pbxFlappyBirdEmann.Bounds.IntersectsWith(pbxGroundEmann.Bounds))
            {
                btnNewGameEMann.Visible = true;
                GameOver();
            }
        }
        private void UpdatePipeDifficulty(Pipe pipe)
        {
            if (pipeCounter % 10  == 0)
            {
                pipe.SetPipeSpeed(pipe.GetPipeSpeed() + 4);
                pipe.SetPipeHeight(pipe.GetPipeHeight() + 5);
                if (pbxPipeDownEmann.Top == 20 && pbxPipeUpEmann.Top == 50)
                {
                    pbxPipeUpEmann.Top = pipeUpStartTop;
                    pbxPipeDownEmann.Top = pipeDownStartTop;
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) 
            {
                gravity = -8;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 5;
            }
        }

        private void GameOver()
        {
            pipeCounter = 0;
            tmrGameEmann.Stop();
            lblScoreEmann.Text = "0";
        }
    }
}
