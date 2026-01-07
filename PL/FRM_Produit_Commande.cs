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
    public partial class FRM_Produit_Commande : Form
    {
        public Form frmdetail;
        public FRM_Produit_Commande(Form frm)
        {
            InitializeComponent();
            frmdetail = frm;
        }

        private void txtquantité_KeyPress(object sender, KeyPressEventArgs e)
        {
            //text numerique
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }

        private void txtremise_KeyPress(object sender, KeyPressEventArgs e)
        {
            //text numerique
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }

        private void txtquantité_TextChanged(object sender, EventArgs e)
        {
            if (txtquantité.Text != "")
            {
                int quantite;
                int prix;

                // Vérifie si la quantité saisie est supérieure au stock disponible
                if (int.TryParse(txtquantité.Text, out quantite) && int.TryParse(lblstock.Text, out int stock) && quantite > stock)
                {
                    MessageBox.Show("Il y a seulement " + stock + " dans le stock", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Vérifie si txtquantité.Text est un nombre entier valide
                if (int.TryParse(txtquantité.Text, out quantite))
                {
                    // Si txtquantité.Text est un nombre valide, vous pouvez maintenant procéder à la conversion de lblprix.Text
                    if (int.TryParse(lblprix.Text, out prix))
                    {
                        // Calcule le total et l'affiche dans txttotal
                        txttotal.Text = (quantite * prix).ToString();
                    }
                    else
                    {
                        // Si lblprix.Text n'est pas un nombre valide, affichez un message d'erreur ou prenez une autre action appropriée
                        MessageBox.Show("Le prix n'est pas un nombre valide.", "Erreur de prix", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // Si txtquantité.Text n'est pas un nombre valide, affichez un message d'erreur ou prenez une autre action appropriée
                    MessageBox.Show("La quantité n'est pas un nombre valide.", "Erreur de quantité", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Si txtquantité.Text est vide, réinitialisez le champ txttotal avec la valeur de lblprix.Text
                txttotal.Text = lblprix.Text;
            }
        }

        private void txtremise_TextChanged(object sender, EventArgs e)
        {
            if (txtremise.Text != "")
            {
                int quantite;
                if (txtquantité.Text != "")
                {
                    quantite = int.Parse(txtquantité.Text);
                }
                else
                {
                    quantite = 1;
                }

                int prix = int.Parse(lblprix.Text);
                int total = quantite * prix;
                int remise = int.Parse(txtremise.Text);
                txttotal.Text = (total - (total * remise / 100)).ToString();
            }
            else
            {
                int quantite;
                if (txtquantité.Text != "")
                {
                    quantite = int.Parse(txtquantité.Text);
                }
                else
                {
                    quantite = 1;
                }
                int prix = int.Parse(lblprix.Text);
                txttotal.Text = (quantite * prix).ToString();
            }
        }

        private void btnenregistrer_Click(object sender, EventArgs e)
        {
            int Quant, Re;
            if (txtquantité.Text != "")
            {
                Quant = int.Parse(txtquantité.Text);
            }
            else
            {
                Quant = 1;
            }
            if (txtremise.Text != "")
            {
                Re = int.Parse(txtremise.Text);
            }
            else
            {
                Re = 0;
            }
            // ajouter produit dans commande
            Bl.D_Commande DETAIL = new Bl.D_Commande
            {
                Id = int.Parse(lblid.Text),
                Nom = lblnom.Text,
                Quantite = Quant,
                Prix = lblprix.Text,
                Remise = Re.ToString(),
                Total = txttotal.Text
            };

            // ajouter dans liste
            if (grpproduit.Text == "Vendre Produit")
            {
                if (Bl.D_Commande.listDetail.SingleOrDefault(s => s.Id == DETAIL.Id) != null)
                {
                    MessageBox.Show("Produit déjà existant dans la commande", "Produit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    Bl.D_Commande.listDetail.Add(DETAIL);
                }
            }
            else
            { // Modifier liste
                DialogResult PR = MessageBox.Show("Voulez-vous vraiment modifier ?", "Modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (PR == DialogResult.Yes)
                {
                    int index = Bl.D_Commande.listDetail.FindIndex(s => s.Id == int.Parse(lblid.Text));
                    Bl.D_Commande.listDetail[index] = DETAIL;
                    MessageBox.Show("Modification réussie", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    Close();
                }
                else
                {
                    MessageBox.Show("Modification annulée", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
     (frmdetail as FRM_Detail_Commande).Actualise_DetailCommande();
        }
    }
}


