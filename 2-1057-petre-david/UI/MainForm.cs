using _2_1057_PETRE_DAVID.Data;
using _2_1057_PETRE_DAVID.Models;
using System;
using System.Windows.Forms;

namespace _2_1057_PETRE_DAVID.UI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        #region Logica pentru Furnizori
        private FurnizorRepository FurnizorRepo = new FurnizorRepository();
        private void IncarcaDateFurnizori()
        {
            dgvFurnizori.DataSource = null;
            dgvFurnizori.DataSource = FurnizorRepo.GetFurnizori();
            dgvFurnizori.Columns["Id"].Visible = false;
        }

        private void btnAfiseazaFurnizori_Click(object sender, EventArgs e)
        {
            IncarcaDateFurnizori();
        }

        private void btnAdaugaFurnizor_Click(object sender, EventArgs e)
        {
            FormFurnizor frm = new FormFurnizor();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                FurnizorRepo.AddFurnizor(frm.FurnizorCurent);
                IncarcaDateFurnizori();
            }
        }

        private void btnEditeazaFurnizor_Click(object sender, EventArgs e)
        {
            if (dgvFurnizori.DataSource == null)
            {
                MessageBox.Show("Te rog să apeși mai întâi butonul 'Afișează' pentru a încărca lista de furnizori!", "Date neîncărcate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvFurnizori.SelectedRows.Count > 0)
            {
                Furnizor fSelectat = (Furnizor)dgvFurnizori.SelectedRows[0].DataBoundItem;

                FormFurnizor frm = new FormFurnizor(fSelectat);

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    FurnizorRepo.UpdateFurnizor(frm.FurnizorCurent);
                    IncarcaDateFurnizori();
                }
            }
            else
            {
                MessageBox.Show("Te rog să selectezi un rând complet din tabel pentru a-l edita!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnStergeFurnizori_Click(object sender, EventArgs e)
        {
            if (dgvFurnizori.DataSource == null)
            {
                MessageBox.Show("Te rog să apeși mai întâi butonul 'Afișează'!", "Date neîncărcate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvFurnizori.SelectedRows.Count > 0)
            {
                Furnizor fSelectat = (Furnizor)dgvFurnizori.SelectedRows[0].DataBoundItem;

                DialogResult raspuns = MessageBox.Show(
                    $"Ești sigur că vrei să ștergi furnizorul {fSelectat.Nume}?",
                    "Confirmare Ștergere",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (raspuns == DialogResult.Yes)
                {
                    FurnizorRepo.DeleteFurnizor(fSelectat.Id);
                    IncarcaDateFurnizori();
                }
            }
            else
            {
                MessageBox.Show("Te rog să selectezi un furnizor din tabel pentru a-l șterge!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        #endregion

        #region Logica pentru Materiale
        private MaterialRepository MaterialRepo = new MaterialRepository();
        private void IncarcaDateMateriale()
        {
            dgvMateriale.DataSource = null;
            dgvMateriale.DataSource = MaterialRepo.GetMateriale();
            dgvMateriale.Columns["Id"].Visible = false;
        }

        private void btnAfiseazaMateriale_Click(object sender, EventArgs e)
        {
            IncarcaDateMateriale();
        }

        private void btnAdaugaMateriale_Click(object sender, EventArgs e)
        {
            FormMaterial frm = new FormMaterial();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                MaterialRepo.AddMaterial(frm.MaterialCurent);
                IncarcaDateMateriale();
            }
        }

        private void btnEditeazaMateriale_Click(object sender, EventArgs e)
        {
            if (dgvMateriale.DataSource == null)
            {
                MessageBox.Show("Te rog să apeși mai întâi butonul 'Afișează' pentru a încărca lista de materiale!", "Date neîncărcate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvMateriale.SelectedRows.Count > 0)
            {
                Material mSelectat = (Material)dgvMateriale.SelectedRows[0].DataBoundItem;

                FormMaterial frm = new FormMaterial(mSelectat);

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    MaterialRepo.UpdateMaterial(frm.MaterialCurent);
                    IncarcaDateMateriale();
                }
            }
            else
            {
                MessageBox.Show("Te rog să selectezi un rând complet din tabel pentru a-l edita!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnStergeMateriale_Click(object sender, EventArgs e)
        {
            if (dgvMateriale.DataSource == null)
            {
                MessageBox.Show("Te rog să apeși mai întâi butonul 'Afișează'!", "Date neîncărcate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dgvMateriale.SelectedRows.Count > 0)
            {
                Material mSelectat = (Material)dgvMateriale.SelectedRows[0].DataBoundItem;
                DialogResult raspuns = MessageBox.Show(
                    $"Ești sigur că vrei să ștergi acest material?",
                    "Confirmare Ștergere",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (raspuns == DialogResult.Yes)
                {
                    MaterialRepo.DeleteMaterial(mSelectat.Id);
                    IncarcaDateMateriale();
                }
            }
            else
            {
                MessageBox.Show("Te rog să selectezi un material din tabel pentru a-l șterge!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        #endregion

        #region Logica pentru Contracte

        private ContractRepository contractRepo = new ContractRepository();
        private void IncarcaDateContracte()
        {
            dgvContracte.DataSource = null;
            dgvContracte.DataSource = contractRepo.GetContracte();
            dgvContracte.Columns["DataSemnare"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvContracte.Columns["DataExpirare"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvContracte.Columns["Id"].Visible = false;
        }

        private void btnAfiseazaContracte_Click(object sender, EventArgs e)
        {
            IncarcaDateContracte();
        }

        private void btnAdaugaContracte_Click(object sender, EventArgs e)
        {
            FormContract frm = new FormContract();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                contractRepo.AddContract(frm.ContractCurent);
                IncarcaDateContracte();
            }

        }

        private void btnEditeazaContracte_Click(object sender, EventArgs e)
        {
            if (dgvContracte.DataSource == null)
            {
                MessageBox.Show("Te rog să apeși mai întâi butonul 'Afișează' pentru a încărca lista de contracte!", "Date neîncărcate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvContracte.SelectedRows.Count > 0)
            {
                Contract cSelectat = (Contract)dgvContracte.SelectedRows[0].DataBoundItem;
                FormContract frm = new FormContract(cSelectat);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    contractRepo.UpdateContract(frm.ContractCurent);
                    IncarcaDateContracte();
                }

            }
            else
            {
                MessageBox.Show("Te rog să selectezi un rând complet din tabel pentru a-l edita!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnStergeContracte_Click(object sender, EventArgs e)
        {
            if (dgvContracte.DataSource == null)
            {
                MessageBox.Show("Te rog să apeși mai întâi butonul 'Afișează'!", "Date neîncărcate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dgvContracte.SelectedRows.Count > 0)
            {
                Contract cSelectat = (Contract)dgvContracte.SelectedRows[0].DataBoundItem;
                DialogResult raspuns = MessageBox.Show(
                    $"Ești sigur că vrei să ștergi acest contract?",
                    "Confirmare Ștergere",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (raspuns == DialogResult.Yes)
                {
                    contractRepo.DeleteContract(cSelectat.Id);
                    IncarcaDateContracte();
                }
            }
            else
            {
                MessageBox.Show("Te rog să selectezi un contract din tabel pentru a-l șterge!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        #endregion

        #region Logica pentru Comenzi si detaliile lor

        private ComandaRepository comandaRepo = new ComandaRepository();
        private DetaliiComandaRepository detaliiRepo = new DetaliiComandaRepository();

        private void IncarcaDateComenzi()
        {
            dgvComenzi.DataSource = null;
            dgvComenzi.DataSource = comandaRepo.GetComenzi();
            dgvComenzi.Columns["DataComanda"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvComenzi.Columns["Id"].Visible = false;
        }

        private void IncarcaDateDetaliiPentruComandaSelectata()
        {
            Comanda cSelectata = (Comanda)dgvComenzi.SelectedRows[0].DataBoundItem;

            dgvDetaliiComenzi.DataSource = null;
            dgvDetaliiComenzi.DataSource = detaliiRepo.GetDetaliiPentruComanda(cSelectata.Id);
            dgvDetaliiComenzi.Columns["Id"].Visible = false;
        }

        private void btnAfiseazaComenzi_Click(object sender, EventArgs e)
        {
            IncarcaDateComenzi();
        }

        private void btnAdaugaComenzi_Click(object sender, EventArgs e)
        {
            FormComanda frmMaster = new FormComanda();
            if (frmMaster.ShowDialog() == DialogResult.OK)
            {
                comandaRepo.AddComanda(frmMaster.ComandaCurenta);
                IncarcaDateComenzi();
                FormDetaliiComanda frmDetail = new FormDetaliiComanda(frmMaster.ComandaCurenta.Id);
                if (frmDetail.ShowDialog() == DialogResult.OK)
                {
                    detaliiRepo.AddDetaliiComanda(frmDetail.DetaliuCurent);
                    IncarcaDateDetaliiPentruComandaSelectata();
                }
            }
        }

        private void btnEditeazaComenzi_Click(object sender, EventArgs e)
        {
            if (dgvComenzi.DataSource == null || dgvComenzi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează o comandă pentru a o edita!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Comanda cSelectata = (Comanda)dgvComenzi.SelectedRows[0].DataBoundItem;
            FormComanda frm = new FormComanda(cSelectata);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                comandaRepo.UpdateComanda(frm.ComandaCurenta);
                IncarcaDateComenzi();
            }
        }

        private void btnStergeComenzi_Click(object sender, EventArgs e)
        {
            if (dgvComenzi.DataSource == null || dgvComenzi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează o comandă pentru a o șterge!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Comanda cSelectata = (Comanda)dgvComenzi.SelectedRows[0].DataBoundItem;

            DialogResult raspuns = MessageBox.Show(
                "Atenție! Ștergând comanda vei șterge automat și TOATE detaliile (materialele) de pe ea.\n\nEști sigur că vrei să continui?",
                "Confirmare Ștergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (raspuns == DialogResult.Yes)
            {
                comandaRepo.DeleteComanda(cSelectata.Id);
                IncarcaDateComenzi();
            }
        }

        private void btnAfiseazaDetaliiComenzi_Click(object sender, EventArgs e)
        {
            dgvDetaliiComenzi.DataSource = null;
            dgvDetaliiComenzi.DataSource = detaliiRepo.GetToateDetaliile();
            dgvDetaliiComenzi.Columns["Id"].Visible = false;
            
        }

        private void btnEditeazaDetaliiComenzi_Click(object sender, EventArgs e)
        {
            if (dgvDetaliiComenzi.DataSource == null || dgvDetaliiComenzi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează un rând din tabelul de Detalii pentru a-l edita!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DetaliiComanda dSelectat = (DetaliiComanda)dgvDetaliiComenzi.SelectedRows[0].DataBoundItem;
            FormDetaliiComanda frm = new FormDetaliiComanda(dSelectat);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                detaliiRepo.UpdateDetaliiComanda(frm.DetaliuCurent);
                btnAfiseazaDetaliiComenzi_Click(null, null);
            }
        }

        #endregion
    }
}

