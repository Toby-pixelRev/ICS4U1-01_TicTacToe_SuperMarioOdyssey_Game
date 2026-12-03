using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace ICS4U1_01_SuperMarioOdyssey_TicTacToe
{
    
    public partial class SuperMarioOdyssey_TicTacToe_Game : Form
    {
        SoundPlayer SuperMarioOdyssey_MainMusic = new SoundPlayer (Properties.Resources.Lake_Lamode_1__Lake_Kingdom____Super_Mario_Odyssey_Soundtrack);
        SoundPlayer Ultimate_Winner_Music = new SoundPlayer (Properties.Resources.YOU_GOT_A_MOON__2);
        SoundPlayer CatsGame_Music = new SoundPlayer (Properties.Resources.super_mario_world_death_player_down_sfx_7091636224390970818);
        SoundPlayer Switch_Turns_Music = new SoundPlayer (Properties.Resources.Mario_Coin_Sound___Sound_Effect_HD);
        string[] board = {"", "", "", "", "", "", "", "", ""};
        string turn = "player1";
        int clicks = 0;
        public SuperMarioOdyssey_TicTacToe_Game()
        {
            InitializeComponent();
        }
        
        private void FindWinner()
        {
            #region
            //IF PLAYER ONE WINS (SITUATION 1)
            if (board[0] == "X" && board[1] == "X" && board[2] == "X")
            {
                Winning_Horizontal_Line1.Visible = true;
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 1!!!");
                Application.Exit();
            }
            if (board[3] == "X" && board[4] == "X" && board[5] == "X")
            {
                Winning_Horizontal_Line2.Visible = true;
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 1!!!");
                Application.Exit();
            }
            if (board[6] == "X" && board[7] == "X" && board[8] == "X")
            {
                Winning_Horizontal_Line3.Visible = true;
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 1!!!");
                Application.Exit();
            }
            //IF PLAYER TWO WINS (SITUATION 1)
            if (board[0] == "O" && board[1] == "O" && board[2] == "O")
            {
                Winning_Horizontal_Line1.Visible = true;
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 2!!!");
                Application.Exit();
            }
            if (board[3] == "O" && board[4] == "O" && board[5] == "O")
            {
                Winning_Horizontal_Line2.Visible = true;
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 2!!!");
                Application.Exit();
            }
            if (board[6] == "O" && board[7] == "O" && board[8] == "O")
            {
                Winning_Horizontal_Line3.Visible = true;
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 2!!!");
                Application.Exit();
            }
            #endregion

            #region
            //IF PLAYER ONE WINS (SITUATION 2)
            if (board[0] == "X" && board[3] == "X" && board[6] == "X")
            {
                Winning_Vertical_Line1.Visible = true;
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 1!!!");
                Application.Exit();
            }
            if (board[1] == "X" && board[4] == "X" && board[7] == "X")
            {
                Winning_Vertical_Line2.Visible = true;
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 1!!!");
                Application.Exit();
            }
            if (board[2] == "X" && board[5] == "X" && board[8] == "X")
            {
                Winning_Vertical_Line3.Visible = true;
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 1!!!");
                Application.Exit();
            }
            //IF PLAYER TWO WINS (SITUATION 2)
            if (board[0] == "O" && board[3] == "O" && board[6] == "O")
            {
                Winning_Vertical_Line1.Visible = true;
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 2!!!");
                Application.Exit();
            }
            if (board[1] == "O" && board[4] == "O" && board[7] == "O")
            {
                Winning_Vertical_Line2.Visible = true;
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 2!!!");
                Application.Exit();
            }
            if (board[2] == "O" && board[5] == "O" && board[8] == "O")
            {
                Winning_Vertical_Line3.Visible = true;
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 2!!!");
                Application.Exit();
            }
            #endregion

            #region
            //IF PLAYER ONE WINS (SITUATION 3)
            if (board[6] == "X" && board[4] == "X" && board[2] == "X")
            {
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 1!!!");
                Application.Exit();
            }
            if (board[8] == "X" && board[4] == "X" && board[0] == "X")
            {
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 1!!!");
                Application.Exit();
            }

            //IF PLAYER TWO WINS (SITUATION 3)
            if (board[6] == "O" && board[4] == "O" && board[2] == "O")
            {
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 2!!!");
                Application.Exit();
            }
            if (board[8] == "O" && board[4] == "O" && board[0] == "O")
            {
                Ultimate_Winner_Music.Play();
                DialogResult dialogResult = MessageBox.Show("The winner of this game is Player 2!!!");
                Application.Exit();
            }
            #endregion
        }

        private void SuperMarioOdyssey_TicTacToe_Game_Load(object sender, EventArgs e)
        {
            SuperMarioOdyssey_MainMusic.PlayLooping();
            Winning_Horizontal_Line1.Visible = false;
            Winning_Horizontal_Line2.Visible = false;
            Winning_Horizontal_Line3.Visible = false;
            Winning_Vertical_Line1.Visible = false;
            Winning_Vertical_Line2.Visible = false;
            Winning_Vertical_Line3.Visible = false;
        }


        private void SuperMario_TicTacToe_Click(object sender, EventArgs e)
        {
            #region
            clicks++;
            PictureBox ClickOnTicTacToeSpot = (PictureBox)sender; //whatever tic tac toe spot the user decides to click
            char[] spot_name = ClickOnTicTacToeSpot.Name.ToCharArray(); //break the name of the tic tac toe spot into an array
            #endregion

            //get the integer from the tic tac toe spot name
            #region
            int num_in_spot_name = int.Parse(spot_name[5].ToString()); //gets element 5 (the spot in the array)
            switch (turn)
            {
                case "player1":
                    board[num_in_spot_name] = "X";
                    ClickOnTicTacToeSpot.BackgroundImage = Properties.Resources.Mario_And_Cappy;
                    turn = "player2";
                    Switch_Turns_Music.Play();
                    DialogResult dialogResult = MessageBox.Show("Alright, it's Player 2's turn now.");
                    SuperMarioOdyssey_MainMusic.PlayLooping();
                    break;
                case "player2":
                    board[num_in_spot_name] = "O";
                    ClickOnTicTacToeSpot.BackgroundImage = Properties.Resources.Bowser_Tuxedo_Image;
                    turn = "player1";
                    Switch_Turns_Music.Play();
                    MessageBox.Show("Alright, it's Player 1's turn now.");
                    SuperMarioOdyssey_MainMusic.PlayLooping();
                    break;
            }
            FindWinner();

            if (clicks == 9)
            {
                CatsGame_Music.Play();
                DialogResult dialogResult = MessageBox.Show("Oh- Oh wow- Um... It's a tie I- Uh- RESTART THE DANG GAME, PRONTO!!!!");
                Application.Restart();
            }
            #endregion
        }
    }
}
