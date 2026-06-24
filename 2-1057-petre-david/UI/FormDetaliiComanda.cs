using _2_1057_PETRE_DAVID.Data;
using _2_1057_PETRE_DAVID.Models;
using System;
using System.Windows.Forms;

namespace _2_1057_PETRE_DAVID.UI
{
    public partial class FormDetaliiComanda : Form
    {
        public DetaliiComanda DetaliuCurent { get; private set; }
        private MaterialRepository _materialRepo = new MaterialRepository();
        public FormDetaliiComanda(Guid idComandaParinte)
        {
            InitializeComponent();
            DetaliuCurent = new DetaliiComanda();
            DetaliuCurent.IdComanda = idComandaParinte;
            IncarcaMateriale();
        }
        public FormDetaliiComanda(DetaliiComanda d)
        {
            InitializeComponent();
            DetaliuCurent = d;
            IncarcaMateriale();
            cmbMaterial.SelectedValue = d.IdMaterial;
            nudCantitate.Value = d.Cantitate;
            nudPret.Value = d.PretUnitate;
        }

        private void IncarcaMateriale()
        {
            cmbMaterial.DataSource = _materialRepo.GetMateriale();
            cmbMaterial.DisplayMember = "Denumire";
            cmbMaterial.ValueMember = "Id";
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMaterial.SelectedValue == null)
                {
                    MessageBox.Show("Selectează un material!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DetaliuCurent.IdMaterial = (Guid)cmbMaterial.SelectedValue;

                DetaliuCurent.Cantitate = (int)nudCantitate.Value;
                DetaliuCurent.PretUnitate = nudPret.Value;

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

