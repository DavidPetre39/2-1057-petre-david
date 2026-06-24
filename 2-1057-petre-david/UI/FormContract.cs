using _2_1057_PETRE_DAVID.Data;
using _2_1057_PETRE_DAVID.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace _2_1057_PETRE_DAVID.UI
{
    public partial class FormContract : Form
    {
        public Contract ContractCurent { get; private set; }
        private FurnizorRepository _furnizorRepo = new FurnizorRepository();

        public FormContract()
        {
            InitializeComponent();
            ContractCurent = new Contract();
            IncarcaFurnizoriInComboBox();
        }

        public FormContract(Contract c)
        {
            InitializeComponent();
            ContractCurent = c;
            IncarcaFurnizoriInComboBox();
            cmbFurnizor.SelectedValue = c.IdFurnizor;
            dtpDataSemnare.Value = c.DataSemnare;
            dtpDataExpirare.Value = c.DataExpirare;
        }

        private void IncarcaFurnizoriInComboBox()
        {
            List<Furnizor> listaFurnizori = _furnizorRepo.GetFurnizori();
            cmbFurnizor.DataSource = listaFurnizori;
            cmbFurnizor.DisplayMember = "Nume";
            cmbFurnizor.ValueMember = "Id";
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            ContractCurent.DataSemnare = dtpDataSemnare.Value;
            ContractCurent.DataExpirare = dtpDataExpirare.Value;
            ContractCurent.Valoare = nudValoare.Value;
            ContractCurent.IdFurnizor = Guid.Parse(cmbFurnizor.SelectedValue.ToString());
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}