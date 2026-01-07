using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Mail;
using System.Runtime.Remoting.Messaging;
using System.Diagnostics.Eventing.Reader;

namespace GestionDeStock.PL
{
    public partial class FRM_Ajout_Modifier_Client : Form
    {
        private UserControl usclient;

        public FRM_Ajout_Modifier_Client( UserControl userC)
        {
            InitializeComponent();
            this.usclient = userC;
        }
        string testobligatoire()
        {
            if (txtNom.Text == "" || txtNom.Text == "Nom de Client")
            {
                return "Entrer le Nom de client";
            }
            if (txtPrenom.Text == "" || txtPrenom.Text == "Prenom de Client")
            {
                return "Entrer le Prenom de client";
            }
            if (txtadresse.Text == "" || txtadresse.Text == "Adresse Client")
            {
                return "Entrer l'adresse de client";
            }
            if (txttelephone.Text == "" || txttelephone.Text == "Telephone Client")
            {
                return "Entrer le telephone de client";
            }
            if (txtpays.Text == "" || txtpays.Text == "Pays Client")
            {
                return "Entrer le pays de client";
            }

            if (txtville.Text == "" || txtville.Text == "Ville Client")
            {
                return "Entrer le ville de client";
            }
            if (txtemail.Text == "" || txtemail.Text == "Email Client")
            {
                return "Entrer l'email de client";
            }
           
          
         
            if (txtemail.Text != "" || txtemail.Text != "Email Client")
            {
                try
                {
                    new MailAddress(txtemail.Text);
                }
                catch (Exception e)
                {
                    return "Email Invalide";
                }
            }
            return null;
        }


        private void FRM_Ajout_Modifier_Client_Load(object sender, EventArgs e)
        {

        }

        private void txtNom_Enter(object sender, EventArgs e)
        {
            if (txtNom.Text == "Nom de Client")
            {
                txtNom.Text = "";
                txtNom.ForeColor = Color.White;

            }
        }

        private void txtNom_Leave(object sender, EventArgs e)
        {
            if (txtNom.Text == "")
            {
                txtNom.Text = "Nom de Client";
                txtNom.ForeColor = Color.Silver;

            }
        }

        private void btnquitter_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void txtPrenom_Enter(object sender, EventArgs e)
        {
            if (txtPrenom.Text == "Prenom de Client")
            {
                txtPrenom.Text = "";
                txtPrenom.ForeColor = Color.White;

            }
        }

        private void txtPrenom_Leave(object sender, EventArgs e)
        {
            if (txtPrenom.Text == "")
            {
                txtPrenom.Text = "Prenom de Client";
                txtPrenom.ForeColor = Color.Silver;

            }

        }

        private void txtadresse_Enter(object sender, EventArgs e)
        {
            if (txtadresse.Text == "Adresse Client ")
            {
                txtadresse.Text = "";
                txtadresse.ForeColor = Color.White;

            }
        }

        private void txtadresse_Leave(object sender, EventArgs e)
        {
            if (txtadresse.Text == "")
            {
                txtadresse.Text = "Adresse Client ";
                txtadresse.ForeColor = Color.Silver;

            }
        }
       

        private void txttelephone_Enter(object sender, EventArgs e)
        {
            if (txttelephone.Text == "Telephone Client")
            {
                txttelephone.Text = "";
                txttelephone.ForeColor = Color.White;

            }
        }

        private void txttelephone_Leave(object sender, EventArgs e)
        {
            if (txttelephone.Text == "")
            {
                txttelephone.Text = "Telephone Client";
                txttelephone.ForeColor = Color.Silver;

            }
        }

     
        private void txtpays_Enter(object sender, EventArgs e)
        {
            if (txtpays.Text == "Pays Client")
            {
                txtpays.Text = "";
                txtpays.ForeColor = Color.White;

            }
        }
        private void txtpays_Leave(object sender, EventArgs e)
        {
            if (txtpays.Text == "")
            {
                txtpays.Text = "Pays Client";
                txtpays.ForeColor = Color.Silver;

            }
        }



        private void txtville_Enter(object sender, EventArgs e)
        {
            if (txtville.Text == "Ville Client")
            {
                txtville.Text = "";
                txtville.ForeColor = Color.White;

            }
        }

        private void txtville_Leave(object sender, EventArgs e)
        {
            if (txtville.Text == "")
            {
                txtville.Text = "Ville Client";
                txtville.ForeColor = Color.Silver;

            }
        }
        private void txtemail_Enter(object sender, EventArgs e)
        {
            if (txtemail.Text == "Email Client")
            {
                txtemail.Text = "";
                txtemail.ForeColor = Color.White;

            }

        }

        private void txtemail_Leave(object sender, EventArgs e)
        {
            if (txtemail.Text == "")
            {
                txtemail.Text = "Email Client";
                txtemail.ForeColor = Color.Silver;

            }
        }

        private void txttelephone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar < 48 || e.KeyChar > 57)
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8)
            { e.Handled = false; }
        }
        public int IdSELECT;

        private void btnenregistrer_Click(object sender, EventArgs e)
        {
          

                    if (testobligatoire() != null)
                    {
                        MessageBox.Show(testobligatoire(), "Obligatoire", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    if(lblTitre.Text=="Ajouter Client")
                    {
                        Bl.CLS_Client clclient = new Bl.CLS_Client();
                        if (clclient.Ajouter_Client(txtNom.Text, txtPrenom.Text, txtadresse.Text, txttelephone.Text,  txtpays.Text, txtville.Text, txtemail.Text))
                        {
                            MessageBox.Show("Client ajouté avec succès", "Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            (usclient as USER_Liste_Client).Actualisedatagrid();
                        }
                        else
                        {
                            MessageBox.Show("Nom et Prénom du client existent déjà", "Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

            }
            else
            {
                Bl.CLS_Client clclient = new Bl.CLS_Client();
                DialogResult R = MessageBox.Show("voulez-vous vraiement modifier le client", "Modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(R==DialogResult.Yes)
                {
                    clclient.Modifier_Client(IdSELECT, txtNom.Text, txtPrenom.Text, txtadresse.Text, txttelephone.Text, txtpays.Text, txtville.Text, txtemail.Text);
                    (usclient as USER_Liste_Client).Actualisedatagrid();
                    MessageBox.Show("Client Modifier avec succées", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Modification est annulé", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
               // clclient.Modifier_Client(user.IDselect, txtNom.Text, txtPrenom.Text, txtadresse.Text, txttelephone.Text, txtemail.Text, txtpays.Text, txtville.Text);

                //(usclient as USER_Liste_Client).Actualisedatagrid(); 
            }
                }
            
    

        private void btnactualiser_Click(object sender, EventArgs e)
        {
            txtNom.Text = "Nom de Client";txtNom.ForeColor = Color.Silver;
            txtPrenom.Text = "Prenom de Client";txtPrenom.ForeColor = Color.Silver;
            txtadresse.Text = "Adresse Client";txtadresse.ForeColor = Color.Silver;
            txttelephone.Text = "Telephone Client"; txttelephone.ForeColor = Color.Silver;

            txtpays.Text = "Pays Client"; txtpays.ForeColor = Color.Silver;
            txtville.Text = "Ville Client"; txtville.ForeColor = Color.Silver;
            txtemail.Text = "Email Client"; txtemail.ForeColor = Color.Silver;
        
        }
    }
}
