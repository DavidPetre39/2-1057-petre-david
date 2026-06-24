using System;
using _2_1057_PETRE_DAVID.Models;
using System.Windows.Forms;

namespace _2_1057_PETRE_DAVID.UI
{
    public partial class FormMaterial : Form
    {
        public Material MaterialCurent { get; private set; }
        public FormMaterial()
        {
            InitializeComponent();
            MaterialCurent = new Material();
        }

        public FormMaterial(Material m)
        {
            InitializeComponent();
            MaterialCurent = m;
            txtDenumire.Text = m.Denumire;
            nudPret.Value = m.Pret;
            nudStoc.Value = m.Stoc;
            txtUnitateDeMasura.Text = m.UnitateDeMasura;
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            MaterialCurent.Denumire = txtDenumire.Text;
            MaterialCurent.Pret = nudPret.Value;
            MaterialCurent.Stoc = (int)nudStoc.Value;
            MaterialCurent.UnitateDeMasura = txtUnitateDeMasura.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
