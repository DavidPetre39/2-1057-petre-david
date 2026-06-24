namespace _2_1057_PETRE_DAVID.UI
{
    partial class FormMaterial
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nudPret = new System.Windows.Forms.NumericUpDown();
            this.nudStoc = new System.Windows.Forms.NumericUpDown();
            this.txtDenumire = new System.Windows.Forms.TextBox();
            this.txtUnitateDeMasura = new System.Windows.Forms.TextBox();
            this.btnSalveaza = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudPret)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStoc)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Denumire";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Pret";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 151);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Stoc";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 226);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Unitate de masura";
            // 
            // nudPret
            // 
            this.nudPret.Location = new System.Drawing.Point(16, 100);
            this.nudPret.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudPret.Name = "nudPret";
            this.nudPret.Size = new System.Drawing.Size(120, 22);
            this.nudPret.TabIndex = 4;
            // 
            // nudStoc
            // 
            this.nudStoc.Location = new System.Drawing.Point(16, 170);
            this.nudStoc.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudStoc.Name = "nudStoc";
            this.nudStoc.Size = new System.Drawing.Size(120, 22);
            this.nudStoc.TabIndex = 6;
            // 
            // txtDenumire
            // 
            this.txtDenumire.Location = new System.Drawing.Point(15, 32);
            this.txtDenumire.Name = "txtDenumire";
            this.txtDenumire.Size = new System.Drawing.Size(98, 22);
            this.txtDenumire.TabIndex = 7;
            // 
            // txtUnitateDeMasura
            // 
            this.txtUnitateDeMasura.Location = new System.Drawing.Point(16, 245);
            this.txtUnitateDeMasura.Name = "txtUnitateDeMasura";
            this.txtUnitateDeMasura.Size = new System.Drawing.Size(100, 22);
            this.txtUnitateDeMasura.TabIndex = 9;
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.Location = new System.Drawing.Point(15, 306);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(100, 37);
            this.btnSalveaza.TabIndex = 10;
            this.btnSalveaza.Text = "Salveaza";
            this.btnSalveaza.UseVisualStyleBackColor = true;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);
            // 
            // FormMaterial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSalveaza);
            this.Controls.Add(this.txtUnitateDeMasura);
            this.Controls.Add(this.txtDenumire);
            this.Controls.Add(this.nudStoc);
            this.Controls.Add(this.nudPret);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormMaterial";
            this.Text = "FormMaterial";
            ((System.ComponentModel.ISupportInitialize)(this.nudPret)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStoc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudPret;
        private System.Windows.Forms.NumericUpDown nudStoc;
        private System.Windows.Forms.TextBox txtDenumire;
        private System.Windows.Forms.TextBox txtUnitateDeMasura;
        private System.Windows.Forms.Button btnSalveaza;
    }
}