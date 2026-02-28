namespace StudentGradeApplication
{
    partial class AppLabel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AppLabel));
            this.label1 = new System.Windows.Forms.Label();
            this.GradeLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.NameBox = new System.Windows.Forms.TextBox();
            this.EnglishGrade = new System.Windows.Forms.TextBox();
            this.MathGrade = new System.Windows.Forms.TextBox();
            this.ScienceGrade = new System.Windows.Forms.TextBox();
            this.FilipinoGrade = new System.Windows.Forms.TextBox();
            this.HistoryGrade = new System.Windows.Forms.TextBox();
            this.GradeCalcButton = new System.Windows.Forms.Button();
            this.OutputLabel = new System.Windows.Forms.Label();
            this.GoodJob = new System.Windows.Forms.PictureBox();
            this.NotGoodJob = new System.Windows.Forms.PictureBox();
            this.TryAgain = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.GoodJob)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NotGoodJob)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LavenderBlush;
            this.label1.Font = new System.Drawing.Font("Microsoft PhagsPa", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(76, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "Name:";
            this.label1.UseMnemonic = false;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // GradeLabel
            // 
            this.GradeLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.GradeLabel.AutoSize = true;
            this.GradeLabel.BackColor = System.Drawing.Color.LavenderBlush;
            this.GradeLabel.Font = new System.Drawing.Font("Microsoft PhagsPa", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GradeLabel.Location = new System.Drawing.Point(76, 62);
            this.GradeLabel.Name = "GradeLabel";
            this.GradeLabel.Size = new System.Drawing.Size(85, 27);
            this.GradeLabel.TabIndex = 1;
            this.GradeLabel.Text = "Grades:";
            this.GradeLabel.UseMnemonic = false;
            this.GradeLabel.Click += new System.EventHandler(this.label2_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.LavenderBlush;
            this.label2.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(77, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "English";
            this.label2.UseMnemonic = false;
            this.label2.Click += new System.EventHandler(this.label2_Click_1);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.LavenderBlush;
            this.label3.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(77, 130);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 21);
            this.label3.TabIndex = 3;
            this.label3.Text = "Math";
            this.label3.UseMnemonic = false;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.LavenderBlush;
            this.label4.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(77, 161);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 21);
            this.label4.TabIndex = 4;
            this.label4.Text = "Science";
            this.label4.UseMnemonic = false;
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.LavenderBlush;
            this.label5.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(77, 191);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 21);
            this.label5.TabIndex = 5;
            this.label5.Text = "Filipino";
            this.label5.UseMnemonic = false;
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.LavenderBlush;
            this.label6.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(78, 221);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 21);
            this.label6.TabIndex = 6;
            this.label6.Text = "History";
            this.label6.UseMnemonic = false;
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // NameBox
            // 
            this.NameBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.NameBox.Location = new System.Drawing.Point(159, 31);
            this.NameBox.Name = "NameBox";
            this.NameBox.Size = new System.Drawing.Size(235, 20);
            this.NameBox.TabIndex = 7;
            this.NameBox.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // EnglishGrade
            // 
            this.EnglishGrade.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.EnglishGrade.Location = new System.Drawing.Point(143, 100);
            this.EnglishGrade.Name = "EnglishGrade";
            this.EnglishGrade.Size = new System.Drawing.Size(60, 20);
            this.EnglishGrade.TabIndex = 8;
            this.EnglishGrade.TextChanged += new System.EventHandler(this.EnglishGrade_TextChanged);
            // 
            // MathGrade
            // 
            this.MathGrade.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MathGrade.Location = new System.Drawing.Point(143, 131);
            this.MathGrade.Name = "MathGrade";
            this.MathGrade.Size = new System.Drawing.Size(60, 20);
            this.MathGrade.TabIndex = 9;
            this.MathGrade.TextChanged += new System.EventHandler(this.MathGrade_TextChanged);
            // 
            // ScienceGrade
            // 
            this.ScienceGrade.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ScienceGrade.Location = new System.Drawing.Point(143, 162);
            this.ScienceGrade.Name = "ScienceGrade";
            this.ScienceGrade.Size = new System.Drawing.Size(60, 20);
            this.ScienceGrade.TabIndex = 10;
            this.ScienceGrade.TextChanged += new System.EventHandler(this.ScienceGrade_TextChanged);
            // 
            // FilipinoGrade
            // 
            this.FilipinoGrade.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.FilipinoGrade.Location = new System.Drawing.Point(143, 192);
            this.FilipinoGrade.Name = "FilipinoGrade";
            this.FilipinoGrade.Size = new System.Drawing.Size(60, 20);
            this.FilipinoGrade.TabIndex = 11;
            this.FilipinoGrade.TextChanged += new System.EventHandler(this.FilipinoGrade_TextChanged);
            // 
            // HistoryGrade
            // 
            this.HistoryGrade.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.HistoryGrade.Location = new System.Drawing.Point(143, 222);
            this.HistoryGrade.Name = "HistoryGrade";
            this.HistoryGrade.Size = new System.Drawing.Size(60, 20);
            this.HistoryGrade.TabIndex = 12;
            this.HistoryGrade.TextChanged += new System.EventHandler(this.HistoryGrade_TextChanged);
            // 
            // GradeCalcButton
            // 
            this.GradeCalcButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.GradeCalcButton.BackColor = System.Drawing.Color.LightPink;
            this.GradeCalcButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GradeCalcButton.Location = new System.Drawing.Point(188, 265);
            this.GradeCalcButton.Name = "GradeCalcButton";
            this.GradeCalcButton.Size = new System.Drawing.Size(149, 56);
            this.GradeCalcButton.TabIndex = 13;
            this.GradeCalcButton.Text = "Calculate Average";
            this.GradeCalcButton.UseVisualStyleBackColor = false;
            this.GradeCalcButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // OutputLabel
            // 
            this.OutputLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.OutputLabel.AutoSize = true;
            this.OutputLabel.BackColor = System.Drawing.Color.Linen;
            this.OutputLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OutputLabel.Location = new System.Drawing.Point(262, 133);
            this.OutputLabel.Name = "OutputLabel";
            this.OutputLabel.Size = new System.Drawing.Size(104, 25);
            this.OutputLabel.TabIndex = 14;
            this.OutputLabel.Text = "SAMPLE";
            this.OutputLabel.Visible = false;
            this.OutputLabel.Click += new System.EventHandler(this.label7_Click);
            // 
            // GoodJob
            // 
            this.GoodJob.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.GoodJob.BackColor = System.Drawing.Color.Transparent;
            this.GoodJob.BackgroundImage = global::StudentGradeApplication.Properties.Resources.Hatsune_Miku_PNG_Image;
            this.GoodJob.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.GoodJob.Location = new System.Drawing.Point(416, 191);
            this.GoodJob.Name = "GoodJob";
            this.GoodJob.Size = new System.Drawing.Size(274, 164);
            this.GoodJob.TabIndex = 16;
            this.GoodJob.TabStop = false;
            this.GoodJob.Visible = false;
            // 
            // NotGoodJob
            // 
            this.NotGoodJob.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.NotGoodJob.BackColor = System.Drawing.Color.Transparent;
            this.NotGoodJob.BackgroundImage = global::StudentGradeApplication.Properties.Resources.pngfind_com_girl_crying_png_4531943;
            this.NotGoodJob.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.NotGoodJob.Location = new System.Drawing.Point(416, 192);
            this.NotGoodJob.Name = "NotGoodJob";
            this.NotGoodJob.Size = new System.Drawing.Size(274, 202);
            this.NotGoodJob.TabIndex = 17;
            this.NotGoodJob.TabStop = false;
            this.NotGoodJob.Visible = false;
            // 
            // TryAgain
            // 
            this.TryAgain.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TryAgain.BackColor = System.Drawing.Color.LightGreen;
            this.TryAgain.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TryAgain.Location = new System.Drawing.Point(188, 265);
            this.TryAgain.Name = "TryAgain";
            this.TryAgain.Size = new System.Drawing.Size(149, 56);
            this.TryAgain.TabIndex = 18;
            this.TryAgain.Text = "Retry";
            this.TryAgain.UseVisualStyleBackColor = false;
            this.TryAgain.Visible = false;
            this.TryAgain.Click += new System.EventHandler(this.TryAgain_Click);
            // 
            // AppLabel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.BackgroundImage = global::StudentGradeApplication.Properties.Resources.Minecraft_Scenery_Wallpaper_On;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.TryAgain);
            this.Controls.Add(this.NotGoodJob);
            this.Controls.Add(this.GoodJob);
            this.Controls.Add(this.OutputLabel);
            this.Controls.Add(this.GradeCalcButton);
            this.Controls.Add(this.HistoryGrade);
            this.Controls.Add(this.FilipinoGrade);
            this.Controls.Add(this.ScienceGrade);
            this.Controls.Add(this.MathGrade);
            this.Controls.Add(this.EnglishGrade);
            this.Controls.Add(this.NameBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.GradeLabel);
            this.Controls.Add(this.label1);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AppLabel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student Grade Application";
            this.Load += new System.EventHandler(this.AppLabel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GoodJob)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NotGoodJob)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label GradeLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox NameBox;
        private System.Windows.Forms.TextBox EnglishGrade;
        private System.Windows.Forms.TextBox MathGrade;
        private System.Windows.Forms.TextBox ScienceGrade;
        private System.Windows.Forms.TextBox FilipinoGrade;
        private System.Windows.Forms.TextBox HistoryGrade;
        private System.Windows.Forms.Button GradeCalcButton;
        private System.Windows.Forms.Label OutputLabel;
        private System.Windows.Forms.PictureBox GoodJob;
        private System.Windows.Forms.PictureBox NotGoodJob;
        private System.Windows.Forms.Button TryAgain;
    }
}

