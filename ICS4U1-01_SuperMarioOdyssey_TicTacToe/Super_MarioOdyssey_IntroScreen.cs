using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;
using System.Windows.Forms;

namespace ICS4U1_01_SuperMarioOdyssey_TicTacToe
{
    public partial class Super_MarioOdyssey_IntroScreen : Form
    {
        SoundPlayer Mario_TitleScreen_Music = new SoundPlayer(Properties.Resources.Jump_Up__Super_Star____Super_Mario_Odyssey);
        public Super_MarioOdyssey_IntroScreen()
        {
            InitializeComponent();
        }

        private void Start_Button_Click(object sender, EventArgs e)
        {
            SuperMarioOdyssey_TicTacToe_Game F2 = new SuperMarioOdyssey_TicTacToe_Game();
            F2.Show();
            this.Hide();
        }

        private void Super_MarioOdyssey_IntroScreen_Load(object sender, EventArgs e)
        {
            Mario_TitleScreen_Music.PlayLooping();
        }
    }
}
