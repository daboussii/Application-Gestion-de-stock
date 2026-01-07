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
    public partial class FRM_Connexion : Form
    {
        private dbStockContext db;
        private Form frmmenu;

        Bl.CLS_Connexion C= new Bl.CLS_Connexion();
        public FRM_Connexion(Form Menu)
        {
            InitializeComponent();
            this.frmmenu = Menu;
            db = new dbStockContext();
          
        }
        string testobligatoire()
        {
            if(txtNom.Text==""|| txtNom.Text=="Nom d'utilisateur")
            {
                return "Entrer votre Nom";
            }
            if(txtmotdepasse.Text==""|| txtmotdepasse.Text=="Mot de Passe")
            {
                return "Entrer votre Mot de Passe";
            }
            return null;
        }
        private void btnquitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNom_Enter(object sender, EventArgs e)
        {
            if(txtNom.Text =="Nom d'utilisateur")
            {
                txtNom.Text = "";
                txtNom.ForeColor = Color.WhiteSmoke;

            }
        }

        private void txtmotdepasse_Enter(object sender, EventArgs e)
        {
            if (txtmotdepasse.Text == "Mot de Passe")
            {
                txtmotdepasse.Text = "";
                txtmotdepasse.UseSystemPasswordChar = false;
                txtmotdepasse.PasswordChar = '*';
                txtmotdepasse.ForeColor = Color.WhiteSmoke;

            }
        }
        private void txtNom_Leave(object sender, EventArgs e)
        {
            if (txtNom.Text == "")
            {
                txtNom.Text = "Nom d'utilisateur";
                txtNom.ForeColor = Color.Silver;

            }
        }
        private void txtmotdepasse_Leave(object sender, EventArgs e)
        {
            if (txtmotdepasse.Text == "")
            {
                txtmotdepasse.Text = "Mot de Passe";
                txtmotdepasse.UseSystemPasswordChar = true;
                txtmotdepasse.ForeColor = Color.Silver;

            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (testobligatoire() == null)
            {
                if (C.ConnexionValide(db, txtNom.Text, txtmotdepasse.Text) == true)
                {
                    MessageBox.Show("connexion a reussi","Connexion",MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    (frmmenu as FRM_Menu).activerForm();
                    this.Close();
                }else
                {
                    MessageBox.Show("connexion a echoué", "Connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }else
            {
                MessageBox.Show(testobligatoire(), "obligatoire", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtNom_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
