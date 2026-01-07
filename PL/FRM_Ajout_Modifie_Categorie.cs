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
    public partial class FRM_Ajout_Modifie_Categorie : Form
    {
        private UserControl usercat;
        public FRM_Ajout_Modifie_Categorie(UserControl usercategorie)
        {
            InitializeComponent();
            this.usercat = usercategorie;
        }

        private void txtNom_Enter(object sender, EventArgs e)
        {
            if (txtNom.Text == "Nom de Categorie")
            {
                txtNom.Text = "";
                txtNom.ForeColor = Color.White;
            }
        }

        private void btnquitter_Click(object sender, EventArgs e)
        {
            Close();
        }
        public int idcategorie;
        private void btnenregistrer_Click(object sender, EventArgs e)
        {
            Bl.CLS_Categorie clcat = new Bl.CLS_Categorie();
            if (txtNom.Text == "" || txtNom.Text == "Nom de Categorie")
            {
                MessageBox.Show("Entrer Nom de categorie", "Ajoute categorie", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (lblTitre.Text == "Ajouter Categorie")
                {
                    if (clcat.Ajouter_categorie(txtNom.Text) == false)
                    {
                        MessageBox.Show("Categorie existe d'eja", "Ajoute categorie", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Categorie ajouter avec succes", "Ajoute categorie", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        (usercat as USER_Liste_Categorie).remplirdatagrid();
                    }
                }
                if (lblTitre.Text == "Modifier Categorie")
                {
                    DialogResult DR= MessageBox.Show("Voulez-vous vraiment modifier", "Modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (DR== DialogResult.Yes) { 
                        clcat.Modifier_Categorie(idcategorie, txtNom.Text);
                    MessageBox.Show("Categorie Modifier avec succes", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    //actualiser datagrrid
                    (usercat as USER_Liste_Categorie).remplirdatagrid();
                }else
                    {
                        MessageBox.Show("Modification est annulée", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }
                }
        }

    }
        }
    }


        
    

      
