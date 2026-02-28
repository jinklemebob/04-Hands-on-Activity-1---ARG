using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace StudentGradeApplication
{
    public partial class AppLabel : Form
    {
        public AppLabel()
        {
            InitializeComponent();
        }

        private void AppLabel_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            String name = NameBox.Text;
            double English = double.Parse(EnglishGrade.Text);
            double Math = double.Parse(MathGrade.Text);
            double Science = double.Parse(ScienceGrade.Text);
            double Filipino = double.Parse(FilipinoGrade.Text);
            double History = double.Parse(HistoryGrade.Text);
            double average = (English + Math + Science + Filipino + History) / 5;

            if (average <= 74.99)
            {
                NotGoodJob.Visible = true;
                OutputLabel.Visible = true;
                OutputLabel.Text = "Hello, " + name + "\nYour average is " + average.ToString() + ". You did not pass :(";
            }
            else if (average >= 75.00)
            {
                GoodJob.Visible = true;
                OutputLabel.Visible = true;
                OutputLabel.Text = "Hello, " + name + "." + "\nYour average is " + average.ToString() + ". You passed :D";
            }

            GradeCalcButton.Visible = false;
            TryAgain.Visible = true;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void EnglishGrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void HistoryGrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void FilipinoGrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void ScienceGrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void MathGrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void TryAgain_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
    }
}
