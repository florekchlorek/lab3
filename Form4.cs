using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form4 : Form
    {
        public string Imie => txtImie.Text;
        public string Nazwisko => txtNazwisko.Text;
        public string Wiekowosc => Wiek.Text;
        public string Stanowisko => cmbStanowisko.SelectedItem.ToString();
        public Form4()
        {
            InitializeComponent();

            cmbStanowisko.Items.Add("Kierownik");
            cmbStanowisko.Items.Add("Programista");
            cmbStanowisko.Items.Add("Magazynier");
            cmbStanowisko.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

    }
}
