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
    public partial class USER_Liste_Categorie : UserControl
    {
        private static USER_Liste_Categorie usercategorie;
        private dbStockContext db;
        public static USER_Liste_Categorie Instance
        {

            get
            {
                if (usercategorie == null)
                {
                    usercategorie = new USER_Liste_Categorie();
                }
                return usercategorie;
            }
        }

        public USER_Liste_Categorie()
        {
            InitializeComponent();
            db = new dbStockContext();
        }
        public void remplirdatagrid()
        {
            db = new dbStockContext();
            dvgcategorie.Rows.Clear();
            foreach (var Cat in db.Categories)
            {
                dvgcategorie.Rows.Add(false, Cat.ID_CATEGORIE, Cat.Nom_Categorie);
            }
        }

        private void txtrecherche_Enter(object sender, EventArgs e)
        {
            if (txtrecherche.Text == "Recherche")
            {
                txtrecherche.Text = "";
                txtrecherche.ForeColor = Color.Black;
            }
        }

        private void USER_Liste_Categorie_Load(object sender, EventArgs e)
        {
            remplirdatagrid();
        }

        private void btnajouteclient_Click(object sender, EventArgs e)
        {
            PL.FRM_Ajout_Modifie_Categorie frmcat = new PL.FRM_Ajout_Modifie_Categorie(this);
            frmcat.ShowDialog();
        }

        private void dvgcategorie_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            PL.FRM_Ajout_Modifie_Categorie frmcat = new PL.FRM_Ajout_Modifie_Categorie(this);
            if (dvgcategorie.Columns[e.ColumnIndex].Name == "Modifier")
            {
                frmcat.idcategorie = (int)dvgcategorie.Rows[e.RowIndex].Cells[1].Value;

                frmcat.lblTitre.Text = "Modifier Categorie";
                frmcat.txtNom.Text = dvgcategorie.Rows[e.RowIndex].Cells[2].Value.ToString();
                frmcat.ShowDialog();
            }
            if (dvgcategorie.Columns[e.ColumnIndex].Name == "Supprimer")
            {
                Bl.CLS_Categorie clscat = new Bl.CLS_Categorie();
                DialogResult PR = MessageBox.Show("Voulez-vous vraiment supprimer cette catégorie ?", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (PR == DialogResult.Yes)
                {
                    // Vérifier s'il y a des produits dans cette catégorie
                    int idcat = (int)dvgcategorie.Rows[e.RowIndex].Cells[1].Value;
                    int P = db.Produits.Count(s => s.ID_CATEGORIE == idcat); // Compter combien de produits sont dans cette catégorie
                    if (P == 0) // Aucun produit dans cette catégorie
                    {
                        clscat.Supprimer_Categorie(idcat);

                        MessageBox.Show("Catégorie supprimée avec succès", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        remplirdatagrid();
                    }
                    else // Il y a des produits dans cette catégorie
                    {
                        DialogResult PDP = MessageBox.Show("Il y a " + P + " produit(s) dans cette catégorie. Voulez-vous vraiment supprimer ?", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (PDP == DialogResult.Yes)
                        {
                            clscat.Supprimer_Categorie(idcat);
                            MessageBox.Show("Catégorie supprimée avec succès", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                        else
                        {
                            MessageBox.Show("Suppression annulée", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Suppression annulée", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
        }

        private void txtrecherche_TextChanged(object sender, EventArgs e)
        {
            var maliste = db.Categories.ToList();
            maliste = maliste.Where(s => s.Nom_Categorie.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
            dvgcategorie.Rows.Clear();
            foreach (var l in maliste)
            {
                {
                }
                dvgcategorie.Rows.Add(false, l.ID_CATEGORIE, l.Nom_Categorie);
            }
        }
    }
}

