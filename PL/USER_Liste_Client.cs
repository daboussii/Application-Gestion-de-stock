using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GestionDeStock.PL
{
    public partial class USER_Liste_Client : UserControl
    {
        private static USER_Liste_Client Userclient;
        private dbStockContext db;
        public static USER_Liste_Client Instance
        {
            get
            {
                if (Userclient == null)
                {
                    Userclient = new USER_Liste_Client();
                }
                return Userclient;
            }
        }

        public USER_Liste_Client()
        {
            InitializeComponent();
            db = new dbStockContext();
            txtrecherche.Enabled = false;
        }
        public void Actualisedatagrid()
        {
            db = new dbStockContext();
            dgvclient.Rows.Clear();
            foreach (var S in db.Clients)
            {
                dgvclient.Rows.Add(false, S.ID_Client, S.Nom_Client, S.Prenom_Client, S.Adresse_Client, S.Telepone_Client, S.Pays_Client, S.Ville_Client, S.Email_Client);
            }
        }






        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            db = new dbStockContext();
            var listerecherche = db.Clients.ToList();
            if (txtrecherche.Text != "")
            {
                switch (comborecherche.Text)
                {
                    case "Nom":
                        listerecherche = listerecherche.Where(s => s.Nom_Client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList(); break;
                    case "Prenom":
                        listerecherche = listerecherche.Where(s => s.Prenom_Client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList(); break;
                    case "Adresse":
                        listerecherche = listerecherche.Where(s => s.Adresse_Client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList(); break;
                    case "Telephone":
                        listerecherche = listerecherche.Where(s => s.Telepone_Client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList(); break;
                   
                    
                    case "Pays":
                        listerecherche = listerecherche.Where(s => s.Pays_Client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList(); break;
                    case "Ville":
                        listerecherche = listerecherche.Where(s => s.Ville_Client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList(); break;
                    case "Email":
                        listerecherche = listerecherche.Where(s => s.Email_Client.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList(); break;
                }
            }
            dgvclient.Rows.Clear();
            foreach (var l in listerecherche)
            {
                dgvclient.Rows.Add(false,l.ID_Client, l.Nom_Client, l.Prenom_Client,l.Adresse_Client, l.Telepone_Client, l.Pays_Client,  l.Ville_Client, l.Email_Client);
            }
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (txtrecherche.Text == "Recherche")
            {
                txtrecherche.Text = "";
                txtrecherche.ForeColor = Color.Black;
            }
        }
        private void USER_Liste_Client_Load(object sender, EventArgs e)
        {
            Actualisedatagrid();
        }



        private void btnajouteclient_Click(object sender, EventArgs e)
        {
            PL.FRM_Ajout_Modifier_Client frmclient = new FRM_Ajout_Modifier_Client(this);
            frmclient.ShowDialog();
        }

        public string SelectVerif()
        {
            int Nombreligneselect = 0;

            // Vérifier les lignes sélectionnées dans dgvclient
            for (int i = 0; i < dgvclient.Rows.Count; i++)
            {
                // Vérifiez si la cellule n'est pas null avant de tenter de la convertir en booléen
                if (dgvclient.Rows[i].Cells[0].Value != null && (bool)dgvclient.Rows[i].Cells[0].Value == true)
                {
                    Nombreligneselect++;
                }

            }

            if (Nombreligneselect == 0)
            {
                return "Sélectionnez un client à modifier.";
            }
            else if (Nombreligneselect > 1)
            {
                return "Sélectionnez uniquement un client à modifier.";
            }
            else
            {
                return null; // Retourne null si une seule ligne est sélectionnée
            }
        }

        private void btnmodifier_Click(object sender, EventArgs e)
        {
            // Créer une instance de la fenêtre de modification du client
            PL.FRM_Ajout_Modifier_Client frmclient = new PL.FRM_Ajout_Modifier_Client(this);
            if (SelectVerif() == null)
            {

                for (int i = 0; i < dgvclient.Rows.Count; i++)
                {

                    if (dgvclient.Rows[i].Cells[0].Value != null && (bool)dgvclient.Rows[i].Cells[0].Value == true)
                    {



                        frmclient.IdSELECT = (int)dgvclient.Rows[i].Cells[1].Value;

                        frmclient.txtNom.Text = dgvclient.Rows[i].Cells[2].Value?.ToString();
                        frmclient.txtPrenom.Text = dgvclient.Rows[i].Cells[3].Value?.ToString();
                        frmclient.txtadresse.Text = dgvclient.Rows[i].Cells[4].Value?.ToString();
                        frmclient.txttelephone.Text = dgvclient.Rows[i].Cells[5].Value?.ToString();
                      
                        frmclient.txtpays.Text = dgvclient.Rows[i].Cells[7].Value?.ToString();
                        frmclient.txtville.Text = dgvclient.Rows[i].Cells[8].Value?.ToString();
                        frmclient.txtemail.Text = dgvclient.Rows[i].Cells[6].Value?.ToString();
                    }
                }
                frmclient.lblTitre.Text = "Modifier Client";
                frmclient.btnactualiser.Visible = false;
                frmclient.ShowDialog();
            }
            else
            {
                // Afficher un message d'erreur si aucune sélection n'est faite ou si plusieurs lignes sont sélectionnées
                MessageBox.Show(SelectVerif(), "Modification", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnsupprimer_Click(object sender, EventArgs e)
        {
            Bl.CLS_Client clclient = new Bl.CLS_Client();
            int select = 0;
            for (int i = 0; i < dgvclient.Rows.Count; i++)
            {
                if (dgvclient.Rows[i].Cells[0].Value != null && (bool)dgvclient.Rows[i].Cells[0].Value == true)
                {
                    select++;
                }
            }
            if (select == 0)
            {
                MessageBox.Show("Aucun client sélectionné", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult R = MessageBox.Show("Voulez-vous vraiment supprimer ?", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (R == DialogResult.Yes)
                {
                    for (int i = 0; i < dgvclient.Rows.Count; i++)
                    {
                        if (dgvclient.Rows[i].Cells[0].Value != null && (bool)dgvclient.Rows[i].Cells[0].Value == true)
                        {
                            // Vérifiez si la valeur de la cellule est convertible en entier avant de la convertir
                            if (int.TryParse(dgvclient.Rows[i].Cells[1].Value?.ToString(), out int clientID))
                            {
                                clclient.Supprimer_Client(clientID);
                            }
                            else
                            {
                                MessageBox.Show("Impossible de supprimer le client sélectionné.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    Actualisedatagrid();
                    MessageBox.Show("Suppression réussie.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Suppression annulée.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void comborecherche_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtrecherche.Enabled = true;
            txtrecherche.Text = "";
        }

        private void txtrecherche_Leave(object sender, EventArgs e)
        {

        }
    }
}


