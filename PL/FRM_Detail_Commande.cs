using Microsoft.Office.Interop.Excel;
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
    public partial class FRM_Detail_Commande : Form
    {
        private UserControl userCommande;
        private dbStockContext db;

        public FRM_Detail_Commande(UserControl user)
        {
            InitializeComponent();
            db = new dbStockContext();
            userCommande = user;
        }
        public void Actualise_DetailCommande()
        { 
       
            
                //calcul total HT,tva,ttc

                float Totalht = 0, TVA = 0;
                float Totalttc = 0;
                if (txttva.Text != "")
                {
                    TVA = float.Parse(txttva.Text);
                }

                dvgdetailCommande.Rows.Clear();
                foreach (var L in Bl.D_Commande.listDetail)
                {
                    dvgdetailCommande.Rows.Add(L.Id, L.Nom, L.Quantite, L.Prix, L.Remise, L.Total);
                    Totalht = Totalht + float.Parse(L.Total);
                }
                txttotalht.Text = Totalht.ToString();
                //calcul total ttc
                Totalttc = (Totalht + (Totalht * TVA / 100));
                //afficher total ttc dans textbox txtttc
                txtttc.Text = Totalttc.ToString();

            } 

            //Remplir datagridview
            public void RemplirdvgProduit()
        {
            db = new dbStockContext();

            foreach (var l in db.Produits)
            {
                dvgProduit.Rows.Add(l.ID_Produit, l.Nom_Produit, l.Quantite_Produit, l.Prix_Produit);
            }
        }





        private void btnquitter_Click(object sender, EventArgs e)
        {
            Close();
            //vider la liste des produits commander
            Bl.D_Commande.listDetail.Clear();
        }

        private void FRM_Detail_Commande_Load(object sender, EventArgs e)
        {
            RemplirdvgProduit();
        }



        private void txtrecherche_TextChanged(object sender, EventArgs e)
        {
            db = new dbStockContext();
            var listerecherche = db.Produits.ToList();


            listerecherche = listerecherche.Where(s => s.Nom_Produit.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();


            dvgProduit.Rows.Clear();

            foreach (var l in listerecherche)
            {

                dvgProduit.Rows.Add(l.ID_Produit, l.Nom_Produit, l.Quantite_Produit, l.Prix_Produit);
            }
        }

        private void txtrecherche_Enter(object sender, EventArgs e)
        {
            if (txtrecherche.Text == "Recherche")
            {
                txtrecherche.Text = "";
                txtrecherche.ForeColor = Color.White;
            }
        }

        private void btnclient_Click(object sender, EventArgs e)
        {

            PL.FRM_Client_Commande frmC = new PL.FRM_Client_Commande();
            frmC.ShowDialog();
            IDCLIENT = (int)frmC.dvgclient.CurrentRow.Cells[0].Value;
            txtNomC.Text = frmC.dvgclient.CurrentRow.Cells[1].Value.ToString();
            txtprenomC.Text = frmC.dvgclient.CurrentRow.Cells[2].Value.ToString();
            txttelephoneC.Text = frmC.dvgclient.CurrentRow.Cells[4].Value.ToString();
            txtPaysC.Text = frmC.dvgclient.CurrentRow.Cells[5].Value.ToString();
            txtVilleC.Text = frmC.dvgclient.CurrentRow.Cells[6].Value.ToString();
            txtEmailC.Text = frmC.dvgclient.CurrentRow.Cells[7].Value.ToString();



        }



        private void dvgProduit_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            FRM_Produit_Commande frmp = new FRM_Produit_Commande(this);

            if (dvgProduit.CurrentRow != null && dvgProduit.CurrentRow.Cells[2].Value != null)
            {
                string stockValue = dvgProduit.CurrentRow.Cells[2].Value.ToString();
                int stockInt;

                if (int.TryParse(stockValue, out stockInt))
                {
                    if (stockInt == 0)
                    {
                        MessageBox.Show("Le stock est vide", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("La valeur du stock n'est pas un nombre valide.", "Erreur de stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("La valeur du stock est nulle.", "Erreur de stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Si le stock n'est pas vide et qu'il est valide, affichez le formulaire
            frmp.lblid.Text = dvgProduit.CurrentRow.Cells[0].Value.ToString();
            frmp.lblnom.Text = dvgProduit.CurrentRow.Cells[1].Value.ToString();
            frmp.lblstock.Text = dvgProduit.CurrentRow.Cells[2].Value.ToString();
            frmp.lblprix.Text = dvgProduit.CurrentRow.Cells[3].Value.ToString();
            frmp.txttotal.Text = dvgProduit.CurrentRow.Cells[3].Value.ToString();
            frmp.ShowDialog();
        }

        private void modifierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_Produit_Commande frm = new FRM_Produit_Commande(this);
            Produit PR = new Produit();
            if (dvgdetailCommande.CurrentRow != null)
            {
                frm.grpproduit.Text = "Modifier Produit";

                //afficher informaion de produit modifier
                frm.lblid.Text = dvgdetailCommande.CurrentRow.Cells[0].Value.ToString();
                frm.lblnom.Text = dvgdetailCommande.CurrentRow.Cells[1].Value.ToString();

                //IMPORTER stock de produit
                int IDP = int.Parse(dvgdetailCommande.CurrentRow.Cells[0].Value.ToString());
                PR = db.Produits.Single(s => s.ID_Produit == IDP);
                frm.lblstock.Text = PR.Quantite_Produit.ToString();
                frm.lblprix.Text = dvgdetailCommande.CurrentRow.Cells[3].Value.ToString();
                frm.txtquantité.Text = dvgdetailCommande.CurrentRow.Cells[2].Value.ToString();
                frm.txtremise.Text = dvgdetailCommande.CurrentRow.Cells[4].Value.ToString();
                frm.txttotal.Text = dvgdetailCommande.CurrentRow.Cells[5].Value.ToString();

                frm.ShowDialog();
            }
        }

        private void supprimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dvgProduit.CurrentRow != null)
            {
                DialogResult PR = MessageBox.Show("Voulez-vous vraiment supprimer", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (PR == DialogResult.Yes)
                {
                    int index = Bl.D_Commande.listDetail.FindIndex(s => s.Id == int.Parse(dvgdetailCommande.CurrentRow.Cells[0].Value.ToString()));
                    Bl.D_Commande.listDetail.RemoveAt(index);
                    Actualise_DetailCommande();
                    MessageBox.Show("Suppression réussie ", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    // Supprimer Close(); pour rester dans la même forme
                }
                else
                {
                    MessageBox.Show("Suppression annulée", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void txttva_TextChanged(object sender, EventArgs e)
        {
            //calcul ttc
            Actualise_DetailCommande();
        }
        //id client

         public int IDCLIENT;

        private void btnenregistrer_Click(object sender, EventArgs e)
        {
            Bl.CLS_Commande_DetailCommande clscommande = new Bl.CLS_Commande_DetailCommande();
            if (dvgdetailCommande.Rows.Count == 0) //si datagrid est vide 
            {
                MessageBox.Show("Ajouter des produit", "Entregistrer", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                if (txtNomC.Text == "")
                {
                    MessageBox.Show("Ajouter un client", "Client", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    //enregistrer commande
                    clscommande.Ajouter_Commande(commandedate.Value, IDCLIENT, txttotalht.Text, txttva.Text, txtttc.Text);
                    //enregistrer liste detail commande 
                    foreach (var LD in Bl.D_Commande.listDetail)
                    {
                        clscommande.Ajouter_Detail(LD.Id, LD.Nom, LD.Quantite, LD.Prix, LD.Remise, LD.Total);
                    }
                    (userCommande as USER_Liste_Commande).Replirdata();
                    //vider liste
                    Bl.D_Commande.listDetail.Clear();
                    //quitter form 
                    Close();
                    MessageBox.Show(" Commande Ajouter avec succées", "Commande", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);


                }
            }
    }

       
        
    }
}






