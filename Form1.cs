using System;
using System.Windows.Forms;

namespace tpmod3_00091
{
    public partial class Form1 : Form
    {
        private int rincianInput = 0;
        private int angkaPertama = 0;
        private string operatorAktif = "";

        public Form1()
        {
            InitializeComponent();
            labelOutput.Text = "0"; 
        }

        private void TombolAngka_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (labelOutput.Text == "0")
                labelOutput.Text = btn.Text;
            else
                labelOutput.Text += btn.Text;
        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
            angkaPertama += int.Parse(labelOutput.Text);

            labelOutput.Text = "0";
            operatorAktif = "+";
        }

        private void buttonSamaDengan_Click(object sender, EventArgs e)
        {
            int angkaKedua = int.Parse(labelOutput.Text);
            int hasil = angkaPertama + angkaKedua;

            labelOutput.Text = hasil.ToString();

            angkaPertama = 0;
        }
    }
}