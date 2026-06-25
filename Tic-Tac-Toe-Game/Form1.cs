using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Toe_Game.Properties;

namespace Tic_Tac_Toe_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        enum enCurrentPlayer
        {
            Player1 = 0 , Player2 = 1
        }

        short Counter = 0;

        private enCurrentPlayer CurrentPlayer = enCurrentPlayer.Player1;
        enCurrentPlayer? IsWinning(Button b1 , Button b2 , Button b3)
        {
            if (b1.Tag == null || b2.Tag == null || b3.Tag == null)
            {
                return null;
            }

            if (b1.Tag.Equals(b2.Tag )&& b2.Tag.Equals(b3.Tag))
            {
                b1.BackColor = Color.LightGreen ;
                b2 .BackColor = Color.LightGreen ;
                b3 .BackColor = Color.LightGreen ;
                return (enCurrentPlayer)b1.Tag;

            }
            return null;
        }
        void DisableButtons()
        {
            foreach (Control c in this.Controls)
            {
                if (c is Button b && c != btnRestartGame)
                {
                    b.Enabled = false;
                }
            }
        }
        void CheckWinner()
        {
            enCurrentPlayer? Winner =
                IsWinning(btn1, btn2, btn3) ??

                IsWinning(btn4, btn5, btn6) ??

                IsWinning(btn7, btn8, btn9) ??

                IsWinning(btn1, btn4, btn7) ??

                IsWinning(btn2, btn5, btn8) ??

                IsWinning(btn3, btn6, btn9) ??

                IsWinning(btn1, btn5, btn9) ??

                IsWinning(btn3, btn5, btn7);
                
        if (Winner != null)
        {
            lblWinner.Text = Winner.ToString();
            lblCurrentPlayer.Text = "Game Over";
            DisableButtons();
            
        }
        }
        void UpdateOptions(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (btn.Tag != null)
            {
                return;
            }

            btn.Tag = CurrentPlayer;

            if (CurrentPlayer == enCurrentPlayer.Player1)
            {
                lblCurrentPlayer.Text = "Player 2";
                CurrentPlayer = enCurrentPlayer.Player2;
                btn.Image = Resources.X;

            }
            else
            {
                lblCurrentPlayer.Text = "Player 1";
                CurrentPlayer = enCurrentPlayer.Player1;
                btn.Image = Resources.O;
            }

            Counter++;

            CheckWinner();

            if (Counter == 9)
            {
                lblWinner.Text = "Draw";
                lblCurrentPlayer.Text = "Game Over";
                DisableButtons();
            }

        }
        void Reset ()
        {
            Counter = 0;
            lblWinner.Text = "No One";
            lblCurrentPlayer.Text = "Player 1";
            CurrentPlayer = enCurrentPlayer.Player1;
            foreach (Control c in this.Controls)
            {
                if (c is Button b && c != btnRestartGame)
                {
                    b.BackColor = Color.Black;
                    b.Image = Resources.question_mark_96;
                    b.Tag = null;
                    b.Enabled = true;
                }
            }
        }
        private void btnRestartGame_Click(object sender, EventArgs e)
        {
            Reset();
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color White = Color.White;

            Pen Pen = new Pen(White);
            Pen.Width = 10;

            Pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            Pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(Pen, 395, 60,395 , 360);
            e.Graphics.DrawLine(Pen, 525, 60, 525, 360);
            e.Graphics.DrawLine(Pen, 270, 160, 650, 160);
            e.Graphics.DrawLine(Pen, 270, 268, 650, 268);
            }
    }
}
