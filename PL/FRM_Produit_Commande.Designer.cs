namespace GestionDeStock.PL
{
    partial class FRM_Produit_Commande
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
            this.grpproduit = new System.Windows.Forms.GroupBox();
            this.btnenregistrer = new System.Windows.Forms.Button();
            this.txttotal = new System.Windows.Forms.TextBox();
            this.txtremise = new System.Windows.Forms.TextBox();
            this.txtquantité = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblid = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblprix = new System.Windows.Forms.Label();
            this.lblstock = new System.Windows.Forms.Label();
            this.lblnom = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grpproduit.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpproduit
            // 
            this.grpproduit.Controls.Add(this.btnenregistrer);
            this.grpproduit.Controls.Add(this.txttotal);
            this.grpproduit.Controls.Add(this.txtremise);
            this.grpproduit.Controls.Add(this.txtquantité);
            this.grpproduit.Controls.Add(this.label7);
            this.grpproduit.Controls.Add(this.label6);
            this.grpproduit.Controls.Add(this.label4);
            this.grpproduit.Controls.Add(this.groupBox2);
            this.grpproduit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpproduit.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.grpproduit.Location = new System.Drawing.Point(12, 12);
            this.grpproduit.Name = "grpproduit";
            this.grpproduit.Size = new System.Drawing.Size(706, 441);
            this.grpproduit.TabIndex = 0;
            this.grpproduit.TabStop = false;
            this.grpproduit.Text = "Vendre Produit";
            // 
            // btnenregistrer
            // 
            this.btnenregistrer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(8)))), ((int)(((byte)(55)))));
            this.btnenregistrer.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnenregistrer.FlatAppearance.BorderSize = 0;
            this.btnenregistrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnenregistrer.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnenregistrer.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnenregistrer.Location = new System.Drawing.Point(191, 369);
            this.btnenregistrer.Name = "btnenregistrer";
            this.btnenregistrer.Size = new System.Drawing.Size(285, 53);
            this.btnenregistrer.TabIndex = 22;
            this.btnenregistrer.Text = "Enregistrer";
            this.btnenregistrer.UseVisualStyleBackColor = false;
            this.btnenregistrer.Click += new System.EventHandler(this.btnenregistrer_Click);
            // 
            // txttotal
            // 
            this.txttotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txttotal.Enabled = false;
            this.txttotal.Location = new System.Drawing.Point(394, 266);
            this.txttotal.Multiline = true;
            this.txttotal.Name = "txttotal";
            this.txttotal.Size = new System.Drawing.Size(202, 32);
            this.txttotal.TabIndex = 9;
            // 
            // txtremise
            // 
            this.txtremise.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtremise.Location = new System.Drawing.Point(394, 158);
            this.txtremise.Multiline = true;
            this.txtremise.Name = "txtremise";
            this.txtremise.Size = new System.Drawing.Size(202, 32);
            this.txtremise.TabIndex = 8;
            this.txtremise.TextChanged += new System.EventHandler(this.txtremise_TextChanged);
            this.txtremise.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtremise_KeyPress);
            // 
            // txtquantité
            // 
            this.txtquantité.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtquantité.Location = new System.Drawing.Point(394, 63);
            this.txtquantité.Multiline = true;
            this.txtquantité.Name = "txtquantité";
            this.txtquantité.Size = new System.Drawing.Size(202, 32);
            this.txtquantité.TabIndex = 7;
            this.txtquantité.TextChanged += new System.EventHandler(this.txtquantité_TextChanged);
            this.txtquantité.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtquantité_KeyPress);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(390, 223);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 22);
            this.label7.TabIndex = 6;
            this.label7.Text = "Total";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(390, 115);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 22);
            this.label6.TabIndex = 5;
            this.label6.Text = "Remise";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(390, 27);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 22);
            this.label4.TabIndex = 3;
            this.label4.Text = "Quantité";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblid);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.lblprix);
            this.groupBox2.Controls.Add(this.lblstock);
            this.groupBox2.Controls.Add(this.lblnom);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox2.Location = new System.Drawing.Point(16, 27);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(291, 318);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Détail Produit";
            // 
            // lblid
            // 
            this.lblid.AutoSize = true;
            this.lblid.Location = new System.Drawing.Point(136, 39);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(20, 22);
            this.lblid.TabIndex = 7;
            this.lblid.Text = "lI";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(47, 39);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(32, 22);
            this.label8.TabIndex = 6;
            this.label8.Text = "Id:";
            // 
            // lblprix
            // 
            this.lblprix.AutoSize = true;
            this.lblprix.Location = new System.Drawing.Point(136, 215);
            this.lblprix.Name = "lblprix";
            this.lblprix.Size = new System.Drawing.Size(26, 22);
            this.lblprix.TabIndex = 5;
            this.lblprix.Text = "lp";
            // 
            // lblstock
            // 
            this.lblstock.AutoSize = true;
            this.lblstock.Location = new System.Drawing.Point(136, 159);
            this.lblstock.Name = "lblstock";
            this.lblstock.Size = new System.Drawing.Size(25, 22);
            this.lblstock.TabIndex = 4;
            this.lblstock.Text = "ls";
            // 
            // lblnom
            // 
            this.lblnom.AutoSize = true;
            this.lblnom.Location = new System.Drawing.Point(136, 98);
            this.lblnom.Name = "lblnom";
            this.lblnom.Size = new System.Drawing.Size(26, 22);
            this.lblnom.TabIndex = 3;
            this.lblnom.Text = "ln";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(47, 215);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Prix:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(47, 159);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "Stock:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(47, 98);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nom:";
            // 
            // FRM_Produit_Commande
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(28)))), ((int)(((byte)(38)))));
            this.ClientSize = new System.Drawing.Size(728, 467);
            this.Controls.Add(this.grpproduit);
            this.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FRM_Produit_Commande";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Produit";
            this.grpproduit.ResumeLayout(false);
            this.grpproduit.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.Button btnenregistrer;
        public System.Windows.Forms.Label lblstock;
        public System.Windows.Forms.Label lblnom;
        public System.Windows.Forms.Label lblprix;
        public System.Windows.Forms.TextBox txttotal;
        public System.Windows.Forms.Label lblid;
        private System.Windows.Forms.Label label8;
        public System.Windows.Forms.GroupBox grpproduit;
        public System.Windows.Forms.TextBox txtremise;
        public System.Windows.Forms.TextBox txtquantité;
    }
}