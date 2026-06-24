namespace _2_1057_PETRE_DAVID.UI
{
    partial class FormContract
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbFurnizor = new System.Windows.Forms.ComboBox();
            this.dtpDataSemnare = new System.Windows.Forms.DateTimePicker();
            this.dtpDataExpirare = new System.Windows.Forms.DateTimePicker();
            this.nudValoare = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSalveaza = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudValoare)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbFurnizor
            // 
            this.cmbFurnizor.FormattingEnabled = true;
            this.cmbFurnizor.Location = new System.Drawing.Point(15, 38);
            this.cmbFurnizor.Name = "cmbFurnizor";
            this.cmbFurnizor.Size = new System.Drawing.Size(121, 24);
            this.cmbFurnizor.TabIndex = 0;
            // 
            // dtpDataSemnare
            // 
            this.dtpDataSemnare.Location = new System.Drawing.Point(15, 110);
            this.dtpDataSemnare.Name = "dtpDataSemnare";
            this.dtpDataSemnare.Size = new System.Drawing.Size(200, 22);
            this.dtpDataSemnare.TabIndex = 1;
            // 
            // dtpDataExpirare
            // 
            this.dtpDataExpirare.Location = new System.Drawing.Point(15, 176);
            this.dtpDataExpirare.Name = "dtpDataExpirare";
            this.dtpDataExpirare.Size = new System.Drawing.Size(200, 22);
            this.dtpDataExpirare.TabIndex = 3;
            // 
            // nudValoare
            // 
            this.nudValoare.Location = new System.Drawing.Point(15, 252);
            this.nudValoare.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudValoare.Name = "nudValoare";
            this.nudValoare.Size = new System.Drawing.Size(120, 22);
            this.nudValoare.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "ID Furnizor";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Data Semnare";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 157);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 16);
            this.label3.TabIndex = 9;
            this.label3.Text = "Data Expirare";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 233);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 16);
            this.label4.TabIndex = 11;
            this.label4.Text = "Valoare";
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.Location = new System.Drawing.Point(15, 305);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(100, 37);
            this.btnSalveaza.TabIndex = 12;
            this.btnSalveaza.Text = "Salveaza";
            this.btnSalveaza.UseVisualStyleBackColor = true;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);
            // 
            // FormContract
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSalveaza);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nudValoare);
            this.Controls.Add(this.dtpDataExpirare);
            this.Controls.Add(this.dtpDataSemnare);
            this.Controls.Add(this.cmbFurnizor);
            this.Name = "FormContract";
            this.Text = "FormContract";
            ((System.ComponentModel.ISupportInitialize)(this.nudValoare)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbFurnizor;
        private System.Windows.Forms.DateTimePicker dtpDataSemnare;
        private System.Windows.Forms.DateTimePicker dtpDataExpirare;
        private System.Windows.Forms.NumericUpDown nudValoare;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnSalveaza;
    }
}