namespace ICS4U1_01_SuperMarioOdyssey_TicTacToe
{
    partial class Super_MarioOdyssey_IntroScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.MarioCappy_Intro_Picture = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.Start_Button = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.MarioCappy_Intro_Picture)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // MarioCappy_Intro_Picture
            // 
            this.MarioCappy_Intro_Picture.BackColor = System.Drawing.Color.Transparent;
            this.MarioCappy_Intro_Picture.BackgroundImage = global::ICS4U1_01_SuperMarioOdyssey_TicTacToe.Properties.Resources.Super_MarioOdyssey_TitleScreen;
            this.MarioCappy_Intro_Picture.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.MarioCappy_Intro_Picture.Location = new System.Drawing.Point(138, 12);
            this.MarioCappy_Intro_Picture.Name = "MarioCappy_Intro_Picture";
            this.MarioCappy_Intro_Picture.Size = new System.Drawing.Size(618, 542);
            this.MarioCappy_Intro_Picture.TabIndex = 0;
            this.MarioCappy_Intro_Picture.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::ICS4U1_01_SuperMarioOdyssey_TicTacToe.Properties.Resources.SuperMario_Title_Card;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(345, 503);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(212, 97);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImage = global::ICS4U1_01_SuperMarioOdyssey_TicTacToe.Properties.Resources.Tic_Tac_Yahoo;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(282, 594);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(341, 72);
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // Start_Button
            // 
            this.Start_Button.BackColor = System.Drawing.Color.SkyBlue;
            this.Start_Button.BackgroundImage = global::ICS4U1_01_SuperMarioOdyssey_TicTacToe.Properties.Resources.Lets_A_Go;
            this.Start_Button.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Start_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Start_Button.ForeColor = System.Drawing.Color.AliceBlue;
            this.Start_Button.Location = new System.Drawing.Point(372, 686);
            this.Start_Button.Name = "Start_Button";
            this.Start_Button.Size = new System.Drawing.Size(160, 67);
            this.Start_Button.TabIndex = 3;
            this.Start_Button.Text = "START";
            this.Start_Button.UseVisualStyleBackColor = false;
            this.Start_Button.Click += new System.EventHandler(this.Start_Button_Click);
            // 
            // Super_MarioOdyssey_IntroScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ICS4U1_01_SuperMarioOdyssey_TicTacToe.Properties.Resources.Lake_Kingdom_ConceptArt;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(910, 765);
            this.Controls.Add(this.Start_Button);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.MarioCappy_Intro_Picture);
            this.Name = "Super_MarioOdyssey_IntroScreen";
            this.Text = "Super_MarioOdyssey_IntroScreen";
            this.Load += new System.EventHandler(this.Super_MarioOdyssey_IntroScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.MarioCappy_Intro_Picture)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox MarioCappy_Intro_Picture;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button Start_Button;
    }
}