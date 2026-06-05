using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Bioskop
{
    public partial class Rezervacija2 : Form
    {
        public Rezervacija2()
        {
            InitializeComponent();
        }

        private void Rezervacija2_Load(object sender, EventArgs e)
        {
            rtbIspis.Text = "Vaše ime i prezime: " + Klasa.Imeiprezime;
            rtbIspis.Text += "\nFIlm koji gledate: " + Klasa.Film;
            rtbIspis.Text += "\nDatum filma: " + Klasa.Datum;
            rtbIspis.Text += "\nBroj vašeg mesta: " + Klasa.Brojmesta;
            rtbIspis.Text += "\nCena vaše karte: " + Klasa.Cenakarte;
            rtbIspis.Text += "\nRežiser filma: " + Klasa.Reziser;
            rtbIspis.Text += "\nTrajanje filma: " + Klasa.Trajanje;
            rtbIspis.Text += "\nHrana koju ste izabrali: " + Klasa.Hrana;
            rtbIspis.Text += "\nPiće koje ste izabrali: " + Klasa.Pice;
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "rtf fajlovi|*.rtf";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                rtbIspis.SaveFile(saveFileDialog1.FileName);
                MessageBox.Show("Vaša rezervacija je sačuvana");
            }
        }

        private void tbTel_Validating(object sender, CancelEventArgs e)
        {
            if (Regex.IsMatch(tbTel.Text, @"^[0-9]{1,11}$"))
            {
                {
                    errorProvider1.SetError(tbTel, "");
                }
            }
            else
            {
                errorProvider1.SetError(tbTel, "Unesite od 1 do 11 brojeva");
                tbTel.SelectAll();
                tbTel.Focus();
            }
        }
    }
}
