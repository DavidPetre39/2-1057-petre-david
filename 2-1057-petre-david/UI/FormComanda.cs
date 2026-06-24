using _2_1057_PETRE_DAVID.Data;
using _2_1057_PETRE_DAVID.Models;
using System;
using System.Windows.Forms;

namespace _2_1057_PETRE_DAVID.UI
{
    public partial class FormComanda : Form
    {
        public Comanda ComandaCurenta { get; private set; }
        private FurnizorRepository _furnizorRepo = new FurnizorRepository();

        public FormComanda()
        {
            InitializeComponent();
            ComandaCurenta = new Comanda();
            IncarcaFurnizori();
        }

        public FormComanda(Comanda c)
        {
            InitializeComponent();
            ComandaCurenta = c;
            IncarcaFurnizori();
            cmbFurnizor.SelectedValue = c.IdFurnizor;
            dtpDataComanda.Value = c.DataComanda;
            txtStatus.Text = c.Status;
            nudValoareTotala.Value = (decimal)c.ValoareTotala;
        }

        private void IncarcaFurnizori()
        {
            cmbFurnizor.DataSource = _furnizorRepo.GetFurnizori();
            cmbFurnizor.DisplayMember = "Nume";
            cmbFurnizor.ValueMember = "Id";
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbFurnizor.SelectedValue == null)
                {
                    MessageBox.Show("Selectează un furnizor!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ComandaCurenta.IdFurnizor = (Guid)cmbFurnizor.SelectedValue;
                ComandaCurenta.DataComanda = dtpDataComanda.Value;
                ComandaCurenta.Status = txtStatus.Text;
                ComandaCurenta.ValoareTotala = nudValoareTotala.Value;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Eroare Validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

