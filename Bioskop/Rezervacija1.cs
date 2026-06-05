using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bioskop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIzvrsi_Click(object sender, EventArgs e)
        {
            Rezervacija2 rez2 = new Rezervacija2();
            Klasa.Imeiprezime = tbImePrezime.Text;
            Klasa.Film = cmbFilm.Text;
            Klasa.Datum = mtbDatum.Text;
            Klasa.Brojmesta = cmbBrojMesta.Text;
            Klasa.Cenakarte = tbCenaKarte.Text;
            Klasa.Reziser = tbReziser.Text;
            Klasa.Trajanje = tbTrajanje.Text;
            if(cbMK.Checked)
            {
                Klasa.Hrana += "\n\t -Male kokice";
            }
            if (cbSK.Checked)
            {
                Klasa.Hrana += "\n\t -Srednje kokice";
            }
            if (cbVK.Checked)
            {
                Klasa.Hrana += "\n\t -Velike kokice";
            }
            if (cbNacosi.Checked)
            {
                Klasa.Hrana += "\n\t -Naćosi";
            }
            if (cbKK.Checked)
            {
                Klasa.Hrana += "\n\t -Kit Ket";
            }
            if (rbKola.Checked)
            {
                Klasa.Pice = "Koka kola";
            }
            if (rbFanta.Checked)
            {
                Klasa.Pice = "Fanta";
            }
            if (rbNestea.Checked)
            {
                Klasa.Pice = "Nestea";
            }
            rez2.Show();

        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            tbImePrezime.Clear();
            cmbFilm.Text = "";
            mtbDatum.Clear();
            cmbBrojMesta.Text = "";
            tbCenaKarte.Clear();
            tbReziser.Clear();
            tbTrajanje.Clear();
            cbMK.Checked = false;
            cbSK.Checked = false;
            cbVK.Checked = false;
            cbNacosi.Checked = false;
            cbKK.Checked = false;
            rbKola.Checked = false;
            rbFanta.Checked = false;
            rbNestea.Checked = false;
        }

        private void btnIzadji_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tbImePrezime_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(tbImePrezime.Text))
            {
                errorProvider1.SetError(tbImePrezime, "Uneti vrednost");
                tbImePrezime.Focus();
                tbImePrezime.SelectAll();
            }
            else
            {
                errorProvider1.SetError(tbImePrezime, "");
            }
        }

        private void cmbFilm_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(cmbFilm.Text))
            {
                errorProvider1.SetError(cmbFilm, "Uneti vrednost");
                cmbFilm.Focus();
                cmbFilm.SelectAll();
            }
            else
            {
                errorProvider1.SetError(cmbFilm, "");
            }
            if (cmbFilm.Text == "Mortal Kombat")
            {
                tbCenaKarte.Text = "800 rsd";
                tbReziser.Text = "Simon McQuoid";
                tbTrajanje.Text = "110 min";
            }
            if (cmbFilm.Text == "Duša")
            {
                tbCenaKarte.Text = "270 rsd";
                tbReziser.Text = "Pete Docter";
                tbTrajanje.Text = "107 min";
            }
            if (cmbFilm.Text == "Čovek koji je prodao svoju kožu")
            {
                tbCenaKarte.Text = "330 rsd";
                tbReziser.Text = "Kaouther Ben Hania";
                tbTrajanje.Text = "104 min";
            }
            if (cmbFilm.Text == "Godzila protiv konga")
            {
                tbCenaKarte.Text = "503 rsd";
                tbReziser.Text = "Adam WIngard";
                tbTrajanje.Text = "113 min";
            }
            if (cmbFilm.Text == "Niko")
            {
                tbCenaKarte.Text = "458 rsd";
                tbReziser.Text = "Ilya Naishuller";
                tbTrajanje.Text = "92 min";
            }

        }

        private void mtbDatum_TypeValidationCompleted(object sender, TypeValidationEventArgs e)
        {
            if (!e.IsValidInput)
            {
                errorProvider1.SetError(mtbDatum, "Uneli ste pogrešan format datuma, promenite ga");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(mtbDatum, "");
            }
        }

        private void cmbBrojMesta_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(cmbBrojMesta.Text))
            {
                errorProvider1.SetError(cmbBrojMesta, "Uneti vrednost");
                cmbBrojMesta.Focus();
                cmbBrojMesta.SelectAll();
            }
            else
            {
                errorProvider1.SetError(cmbBrojMesta, "");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
