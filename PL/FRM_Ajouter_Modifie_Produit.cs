using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GestionDeStock.PL
{
    public partial class FRM_Ajouter_Modifie_Produit : Form
    {
        private dbStockContext db;
        private UserControl userProduit;

        public FRM_Ajouter_Modifie_Produit(UserControl User)
        {
            InitializeComponent();
            db = new dbStockContext();
            this.userProduit = User;
            combocategorie.DataSource = db.Categories.ToList();
            combocategorie.DisplayMember = "Nom_Categorie";
            combocategorie.ValueMember = "ID_CATEGORIE";
            this.userProduit = userProduit;
        }
        string testobligatoire()
        {
            if (txtNomP.Text == "Nom Produit" || txtNomP.Text == "")
            {
                return "Entrer le Nom de produit";
            }
            if (txtQuantite.Text == "Quantité" || txtQuantite.Text == "")
            {
                return "Entrer Quantité ";
            }
            if (txtprix.Text == "Prix" || txtprix.Text == "")
            {
                return "Entrer Prix ";
            }
            if (PicProduit.Image == null)
            {
                return "Entrer l'image de Produit ";
            }
            if (combocategorie.Text == "")
            {
                return "Entrer Categorie ";
            }

            return null;
        }




        private void txtNomP_Enter(object sender, EventArgs e)
        {
            if (txtNomP.Text == "Nom Produit")
            {
                txtNomP.Text = "";
                txtNomP.ForeColor = Color.White;

            }
        }

        private void txtNomP_Leave(object sender, EventArgs e)
        {
            if (txtNomP.Text == "")
            {
                txtNomP.Text = "Nom Produit";
                txtNomP.ForeColor = Color.Silver;

            }
        }

        private void txtQuantite_Enter(object sender, EventArgs e)
        {
            if (txtQuantite.Text == "Quantité")
            {
                txtQuantite.Text = "";
                txtQuantite.ForeColor = Color.White;

            }
        }

        private void txtQuantite_Leave(object sender, EventArgs e)
        {
            if (txtQuantite.Text == "")
            {
                txtQuantite.Text = "Quantité";
                txtQuantite.ForeColor = Color.Silver;

            }

        }

        private void txtprix_Enter(object sender, EventArgs e)
        {
            if (txtprix.Text == "Prix")
            {
                txtprix.Text = "";
                txtprix.ForeColor = Color.White;

            }
        }

        private void txtprix_Leave(object sender, EventArgs e)
        {
            if (txtprix.Text == "")
            {
                txtprix.Text = "Prix";
                txtprix.ForeColor = Color.Silver;

            }
        }

        private void btnquitter_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnparcourie_Click(object sender, EventArgs e)
        {
            OpenFileDialog OP = new OpenFileDialog();
            OP.Filter = "|*.JPG;*.PNG;*.GIF;*.BMP";
            if (OP.ShowDialog() == DialogResult.OK)
            {
                PicProduit.Image = Image.FromFile(OP.FileName);
            }
        }

        private void btnactualiser_Click(object sender, EventArgs e)
        {
            txtNomP.Text = "Nom Produit"; txtNomP.ForeColor = Color.Silver;
            txtQuantite.Text = "Quantité"; txtQuantite.ForeColor = Color.Silver;
            txtprix.Text = "Prix"; txtprix.ForeColor = Color.Silver;
            combocategorie.Text = "";
            PicProduit.Image = null;


        }

        private void txtQuantite_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar < 48 || e.KeyChar > 57)
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8)
            { e.Handled = false; }
        }

        private void txtprix_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar < 48 || e.KeyChar > 57)
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8)
            { e.Handled = false; }
        }

        public int IDPRODUIT;

        private void btnenregistrer_Click(object sender, EventArgs e)
        {
            if (testobligatoire() != null)
            {
                MessageBox.Show(testobligatoire(), "Obligatoire", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (lblTitre.Text == "Ajouter Produit")
                {
                    Bl.CLS_Produit clproduit = new Bl.CLS_Produit();
                    MemoryStream MR = new MemoryStream();
                    PicProduit.Image.Save(MR, PicProduit.Image.RawFormat);
                    byte[] byteimageP = MR.ToArray();
                    if (clproduit.Ajouter_Produit(txtNomP.Text, txtQuantite.Text, txtprix.Text, byteimageP, Convert.ToInt32(combocategorie.SelectedValue)) == true)
                    {
                        MessageBox.Show("Produit ajoutée avec succées", "Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        (userProduit as USER_Liste_Produit).Actualiserdvg();
                    }

                    else
                    {
                        MessageBox.Show("Produit est existe déja .", "Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MemoryStream MR = new MemoryStream();
                    PicProduit.Image.Save(MR, PicProduit.Image.RawFormat);
                    byte[] byteimageP = MR.ToArray();
                    Bl.CLS_Produit clsproduit = new Bl.CLS_Produit();
                    DialogResult RS = MessageBox.Show("voulez vous vraiment modifier", "Modofication", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (RS == DialogResult.Yes)
                    {
                        clsproduit.Modifier_Produit(IDPRODUIT, txtNomP.Text, txtQuantite.Text, txtprix.Text, byteimageP, Convert.ToInt32(combocategorie.SelectedValue));
                        MessageBox.Show("Produit modifier avec succes", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        (userProduit as USER_Liste_Produit).Actualiserdvg();
                        Close();

                    }
                    else
                    {
                        MessageBox.Show("Modification est annnulé", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }

                }
            }

        }

        private void combocategorie_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

