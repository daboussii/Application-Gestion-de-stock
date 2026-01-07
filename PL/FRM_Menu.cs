using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GestionDeStock.PL
{
    public partial class FRM_Menu : Form
    {
        public FRM_Menu()
        {
            InitializeComponent();
            panel1.Size = new Size(229, 659);
            pnlParamettrer.Visible = false;
        }
        void desactiverForm()
        {
            btnclient.Enabled = false;
            btnproduit.Enabled = false;
            btncategorie.Enabled = false;
            btnutilisateur.Enabled = false;
            btncopie.Enabled = false;
            btnrestaurer.Enabled = false;
            btndeconnecter.Enabled = false;
            btncommande.Enabled = false;
            pnlBut.Enabled = false;
            btnconnecter.Enabled = true;

        }
        public void activerForm()
        {
            btnclient.Enabled = true;
            btnproduit.Enabled = true;
            btncategorie.Enabled = true;
            btnutilisateur.Enabled = true;
            btncopie.Enabled = true;
            btnrestaurer.Enabled = true;
            btndeconnecter.Enabled = true;
            btncommande.Enabled = true;
            pnlBut.Enabled = true;
            btnconnecter.Enabled=false;
            pnlParamettrer.Visible = true;
        }





        private void button3_Click(object sender, EventArgs e)
        {
            if (panel1.Width==229)
            {
                panel1.Size = new Size(68, 659);
            }
            else
            {
                panel1.Size = new Size(229, 659);
            }
        }

      

        private void btnproduit_Click(object sender, EventArgs e)
        {
            pnlBut.Top=btnproduit.Top;
            if (!pnlaficher.Controls.Contains(USER_Liste_Produit.Instance))
            {
                pnlaficher.Controls.Add(USER_Liste_Produit.Instance);
                USER_Liste_Produit.Instance.Dock = DockStyle.Fill;
                USER_Liste_Produit.Instance.BringToFront();
            }
            else
            {
                USER_Liste_Produit.Instance.BringToFront();
            }
        }

        private void btnclient_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btnclient.Top;
            if(!pnlaficher.Controls.Contains(USER_Liste_Client.Instance))
            {
                pnlaficher.Controls.Add(USER_Liste_Client.Instance);
                USER_Liste_Client.Instance.Dock = DockStyle.Fill;
                USER_Liste_Client.Instance.BringToFront();
            }
            else
            {
                USER_Liste_Client.Instance.BringToFront();
            }
        }

        private void btncategorie_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btncategorie.Top;
         
            if (!pnlaficher.Controls.Contains(USER_Liste_Categorie.Instance))
            {
                pnlaficher.Controls.Add(USER_Liste_Categorie.Instance);
                USER_Liste_Categorie.Instance.Dock = DockStyle.Fill;
                USER_Liste_Categorie.Instance.BringToFront();
            }
            else
            {
                USER_Liste_Categorie.Instance.BringToFront();
            }
        

    }

        private void btncommande_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btncommande.Top;
         //   pnlBut.Top = btncategorie.Top;
            if (!pnlaficher.Controls.Contains(USER_Liste_Commande.Instance))
            {
                pnlaficher.Controls.Add(USER_Liste_Commande.Instance);
                USER_Liste_Commande.Instance.Dock = DockStyle.Fill;
                USER_Liste_Commande.Instance.BringToFront();
            }
            else
            {
                USER_Liste_Commande.Instance.BringToFront();
            }

        }

        private void btnutilisateur_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btnutilisateur.Top;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnparamettre_Click_1(object sender, EventArgs e)
        {
            pnlParamettrer.Size=new Size(295, 146);
            pnlParamettrer.Visible=!pnlParamettrer.Visible;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FRM_Connexion frmC = new FRM_Connexion(this);
            frmC.ShowDialog();
        }

       

        private void FRM_Menu_Load_1(object sender, EventArgs e)
        {
            desactiverForm();
        }

       
        private void btndeconnecter_Click(object sender, EventArgs e)
        {

            desactiverForm();

        }

        private void pnlBut_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
