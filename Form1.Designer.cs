namespace TerAA_FlappyBird
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.lblScoreEmann = new System.Windows.Forms.Label();
            this.pbxPipeDownEmann = new System.Windows.Forms.PictureBox();
            this.pbxFlappyBirdEmann = new System.Windows.Forms.PictureBox();
            this.pbxGroundEmann = new System.Windows.Forms.PictureBox();
            this.pbxPipeUpEmann = new System.Windows.Forms.PictureBox();
            this.tmrGameEmann = new System.Windows.Forms.Timer(this.components);
            this.btnNewGameEMann = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbxPipeDownEmann)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxFlappyBirdEmann)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxGroundEmann)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxPipeUpEmann)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Trebuchet MS", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 22);
            this.label1.TabIndex = 4;
            this.label1.Text = "Score:";
            // 
            // lblScoreEmann
            // 
            this.lblScoreEmann.AutoSize = true;
            this.lblScoreEmann.Font = new System.Drawing.Font("Trebuchet MS", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScoreEmann.Location = new System.Drawing.Point(83, 26);
            this.lblScoreEmann.Name = "lblScoreEmann";
            this.lblScoreEmann.Size = new System.Drawing.Size(40, 22);
            this.lblScoreEmann.TabIndex = 5;
            this.lblScoreEmann.Text = "XXX";
            // 
            // pbxPipeDownEmann
            // 
            this.pbxPipeDownEmann.Image = global::TerAA_FlappyBird.Properties.Resources.pipe;
            this.pbxPipeDownEmann.Location = new System.Drawing.Point(294, 313);
            this.pbxPipeDownEmann.Name = "pbxPipeDownEmann";
            this.pbxPipeDownEmann.Size = new System.Drawing.Size(100, 291);
            this.pbxPipeDownEmann.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxPipeDownEmann.TabIndex = 3;
            this.pbxPipeDownEmann.TabStop = false;
            // 
            // pbxFlappyBirdEmann
            // 
            this.pbxFlappyBirdEmann.Image = global::TerAA_FlappyBird.Properties.Resources.bird;
            this.pbxFlappyBirdEmann.Location = new System.Drawing.Point(194, 142);
            this.pbxFlappyBirdEmann.Name = "pbxFlappyBirdEmann";
            this.pbxFlappyBirdEmann.Size = new System.Drawing.Size(77, 61);
            this.pbxFlappyBirdEmann.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxFlappyBirdEmann.TabIndex = 2;
            this.pbxFlappyBirdEmann.TabStop = false;
            // 
            // pbxGroundEmann
            // 
            this.pbxGroundEmann.Image = global::TerAA_FlappyBird.Properties.Resources.ground1;
            this.pbxGroundEmann.Location = new System.Drawing.Point(1, 394);
            this.pbxGroundEmann.Name = "pbxGroundEmann";
            this.pbxGroundEmann.Size = new System.Drawing.Size(798, 112);
            this.pbxGroundEmann.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxGroundEmann.TabIndex = 1;
            this.pbxGroundEmann.TabStop = false;
            // 
            // pbxPipeUpEmann
            // 
            this.pbxPipeUpEmann.Image = global::TerAA_FlappyBird.Properties.Resources.pipedown;
            this.pbxPipeUpEmann.Location = new System.Drawing.Point(439, -205);
            this.pbxPipeUpEmann.Name = "pbxPipeUpEmann";
            this.pbxPipeUpEmann.Size = new System.Drawing.Size(100, 303);
            this.pbxPipeUpEmann.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxPipeUpEmann.TabIndex = 0;
            this.pbxPipeUpEmann.TabStop = false;
            // 
            // tmrGameEmann
            // 
            this.tmrGameEmann.Enabled = true;
            this.tmrGameEmann.Tick += new System.EventHandler(this.tmrGameEmann_Tick);
            // 
            // btnNewGameEMann
            // 
            this.btnNewGameEMann.Location = new System.Drawing.Point(251, 209);
            this.btnNewGameEMann.Name = "btnNewGameEMann";
            this.btnNewGameEMann.Size = new System.Drawing.Size(133, 36);
            this.btnNewGameEMann.TabIndex = 6;
            this.btnNewGameEMann.Text = "New Game";
            this.btnNewGameEMann.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Aqua;
            this.ClientSize = new System.Drawing.Size(601, 450);
            this.Controls.Add(this.btnNewGameEMann);
            this.Controls.Add(this.lblScoreEmann);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbxFlappyBirdEmann);
            this.Controls.Add(this.pbxGroundEmann);
            this.Controls.Add(this.pbxPipeUpEmann);
            this.Controls.Add(this.pbxPipeDownEmann);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.pbxPipeDownEmann)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxFlappyBirdEmann)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxGroundEmann)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxPipeUpEmann)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbxPipeUpEmann;
        private System.Windows.Forms.PictureBox pbxGroundEmann;
        private System.Windows.Forms.PictureBox pbxFlappyBirdEmann;
        private System.Windows.Forms.PictureBox pbxPipeDownEmann;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblScoreEmann;
        private System.Windows.Forms.Timer tmrGameEmann;
        private System.Windows.Forms.Button btnNewGameEMann;
    }
}

