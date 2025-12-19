using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace squarchaser
{
    public partial class Form1 : Form
    {
        Rectangle player1;
        Rectangle player2;
        Rectangle targetSquare;
        Rectangle boostSquare;

        int p1Speed = 5;
        int p2Speed = 5;

        int p1Score = 0;
        int p2Score = 0;

        bool wDown, aDown, sDown, dDown;
        bool upDown, leftDown, rightDown, downDown;

        Random rand = new Random();
        
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            StartGame();

        }
        void StartGame()
        {
            player1 = new Rectangle(100, 150, 20, 20);
            player2 = new Rectangle(400, 150, 20, 20);

            targetSquare = new Rectangle(RandomX(), RandomY(), 15, 15);
            boostSquare = new Rectangle(RandomX(), RandomY(), 12, 12);

            p1Score = 0;
            p2Score = 0;
            gameTimer.Enabled = true;
            
        }

        // ----------------- RANDOM POSITION METHOD -----------------
        int RandomX()
        {
            return rand.Next(20, this.ClientSize.Width - 40);
        }

        int RandomY()
        {
            return rand.Next(20, this.ClientSize.Height - 40);
        }


        // ----------------- PLAYER MOVEMENT -----------------
        void MovePlayers()
        {
            // Player 1
            if (wDown) player1.Y -= p1Speed;
            if (sDown) player1.Y += p1Speed;
            if (aDown) player1.X -= p1Speed;
            if (dDown) player1.X += p1Speed;

            // Player 2
            if (upDown) player2.Y -= p2Speed;
            if (downDown) player2.Y += p2Speed;
            if (leftDown) player2.X -= p2Speed;
            if (rightDown) player2.X += p2Speed;

            KeepInBounds(player1);
            KeepInBounds(player2);
        }

        // ----------------- BOUNDARY METHOD -----------------
        void KeepInBounds(Rectangle player)
        {
            if (player.X < 0) player.X = 0;
            if (player.Y < 0) player.Y = 0;
            if (player.Right > ClientSize.Width) player.X = ClientSize.Width - player.Width;
            if (player.Bottom > ClientSize.Height) player.Y = ClientSize.Height - player.Height;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gameTimer_Tick_1(object sender, EventArgs e)
        {
            MovePlayers();
            CheckCollisions();
            this.Invalidate();
        }

        // ----------------- COLLISIONS -----------------
        void CheckCollisions()
        {
            if (player1.IntersectsWith(targetSquare))
            {
                p1Score++;
                SystemSounds.Beep.Play();
                MoveTarget();
            }

            if (player2.IntersectsWith(targetSquare))
            {
                p2Score++;
                SystemSounds.Beep.Play();
                MoveTarget();
            }

            if (player1.IntersectsWith(boostSquare))
            {
                p1Speed++;
                SystemSounds.Asterisk.Play();
                MoveBoost();
            }

            if (player2.IntersectsWith(boostSquare))
            {
                p2Speed++;
                SystemSounds.Asterisk.Play();
                MoveBoost();
            }

            if (p1Score == 5 || p2Score == 5)
            {
                gameTimer.Stop();

            }
        }

        void MoveTarget()
        {
            targetSquare.X = RandomX();
            targetSquare.Y = RandomY();
        }

        void MoveBoost()
        {
            boostSquare.X = RandomX();
            boostSquare.Y = RandomY();
        }

        // ----------------- DRAWING -----------------
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.FillRectangle(Brushes.HotPink, player1);
            e.Graphics.FillRectangle(Brushes.LimeGreen, player2);

            e.Graphics.FillRectangle(Brushes.White, targetSquare);
            e.Graphics.FillRectangle(Brushes.Yellow, boostSquare);

            e.Graphics.DrawString(
                $"P1: {p1Score}    P2: {p2Score}",
                new Font("Arial", 14),
                Brushes.White,
                10, 10
            );
            
        }


        // ----------------- INPUT -----------------
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) wDown = true;
            if (e.KeyCode == Keys.S) sDown = true;
            if (e.KeyCode == Keys.A) aDown = true;
            if (e.KeyCode == Keys.D) dDown = true;

            if (e.KeyCode == Keys.Up) upDown = true;
            if (e.KeyCode == Keys.Down) downDown = true;
            if (e.KeyCode == Keys.Left) leftDown = true;
            if (e.KeyCode == Keys.Right) rightDown = true;
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) wDown = false;
            if (e.KeyCode == Keys.S) sDown = false;
            if (e.KeyCode == Keys.A) aDown = false;
            if (e.KeyCode == Keys.D) dDown = false;

            if (e.KeyCode == Keys.Up) upDown = false;
            if (e.KeyCode == Keys.Down) downDown = false;
            if (e.KeyCode == Keys.Left) leftDown = false;
            if (e.KeyCode == Keys.Right) rightDown = false;
        }
    }
}
