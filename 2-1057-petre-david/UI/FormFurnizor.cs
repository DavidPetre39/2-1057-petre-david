using _2_1057_PETRE_DAVID.Models;
using System;
using System.Windows.Forms;

namespace _2_1057_PETRE_DAVID.UI
{
    public partial class FormFurnizor : Form
    {
        public Furnizor FurnizorCurent { get; private set; }
        public FormFurnizor()
        {
            InitializeComponent();
            FurnizorCurent = new Furnizor();

        }
        public FormFurnizor(Furnizor f)
        {
            InitializeComponent();
            FurnizorCurent = f;
            txtNume.Text = f.Nume;
            txtEmail.Text = f.Email;
            txtTelefon.Text = f.Telefon;
            txtAdresa.Text = f.Adresa;
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            FurnizorCurent.Nume = txtNume.Text;
            FurnizorCurent.Email = txtEmail.Text;
            FurnizorCurent.Telefon = txtTelefon.Text;
            FurnizorCurent.Adresa = txtAdresa.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
