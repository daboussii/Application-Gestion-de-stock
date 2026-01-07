using GestionDeStock.Bl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;


namespace GestionDeStock.PL
{
    public partial class USER_Liste_Commande : UserControl
    {
        private static USER_Liste_Commande UserCommande;
        private dbStockContext db;
        public static USER_Liste_Commande Instance
        {
            get
            {
                if (UserCommande == null)
                {
                    UserCommande = new USER_Liste_Commande();
                }
                return UserCommande;
            }
        }
        public USER_Liste_Commande()
        {
            InitializeComponent();
           db = new dbStockContext();
        }
        //Remplir datagrid commde
        public void Replirdata()
        {
            dgvCommande.Rows.Clear();
            Client c = new Client();
            string NomPrenom;
            foreach(var LC in db.Commandes)
            {
                //afficher nom et prenom de client
                c=db.Clients.Single(s=>s.ID_Client==LC.ID_Client);
                NomPrenom= c.Nom_Client + " " + c.Prenom_Client;
                dgvCommande.Rows.Add(LC.ID_Commande, LC.DATE_Commande, NomPrenom, LC.ToTal_HT, LC.TVA, LC.TOTAL_TTC);
            }
        }



       
      
       

        private void USER_Liste_Commande_Load(object sender, EventArgs e)
        {
            Replirdata();
        }

        private void btnajouteclient_Click(object sender, EventArgs e)
        {
            PL.FRM_Detail_Commande frmC = new FRM_Detail_Commande(this);
            frmC.ShowDialog();
        }

   

        private void btnrecher_Click(object sender, EventArgs e)
        {
            //recherche entre date
            var listecommande = db.Commandes.ToList();//listes de cmmd
            if (dgvCommande.Rows.Count != 0)
            {
                listecommande = listecommande.Where(s => s.DATE_Commande.Date >= dateD.Value.Date && s.DATE_Commande.Date <= dateF.Value.Date).ToList();
                //remplir datagrid
                dgvCommande.Rows.Clear();
                Client c = new Client();
                string NomPrenom;
                foreach (var LC in listecommande)
                {
                    //afficher nom et prenom de client
                    c = db.Clients.Single(s => s.ID_Client == LC.ID_Client);
                    NomPrenom = c.Nom_Client + " " + c.Prenom_Client;
                    dgvCommande.Rows.Add(LC.ID_Commande, LC.DATE_Commande, NomPrenom, LC.ToTal_HT, LC.TVA, LC.TOTAL_TTC);
                }
            }
        }

        private void btnimprimertout_Click(object sender, EventArgs e)
        {
            RAP.FRM_RAPPORT frmrap= new RAP.FRM_RAPPORT();
            db = new dbStockContext();
            try
            {
                //Commande selectionner
                int Idcommande = (int)dgvCommande.CurrentRow.Cells[0].Value;
                var Commande =db.Commandes.Single(s => s.ID_Commande== Idcommande);
                //Client
                var ClientCommande= db.Clients.Single(s => s.ID_Client== Commande.ID_Client);
                //Detail de commande
                var listedetail= db.Details_Commande.Where(s => s.ID_Commande== Idcommande).ToList();


                //Ajouter listedetail dans datasource de rapport
                frmrap.RPAfficher.LocalReport.ReportEmbeddedResource= "GestionDeStock.RAP.RPT_Commande.rdlc";
                frmrap.RPAfficher.LocalReport.DataSources.Add(new ReportDataSource("Datacommande", listedetail));


                //ajouter information de client
                ReportParameter NomPrenom = new ReportParameter("NomPrenomClient", ClientCommande.Nom_Client + " " + ClientCommande.Prenom_Client);
                ReportParameter Adresse= new ReportParameter("AdresseC", ClientCommande.Adresse_Client);
                ReportParameter Telephone = new ReportParameter("TelephoneC", ClientCommande.Telepone_Client);
                ReportParameter Email= new ReportParameter("EmailC", ClientCommande.Email_Client);
                //Ajouter Info de commande
                ReportParameter NumeroCommande=new ReportParameter("IDCommande", Idcommande.ToString());
                ReportParameter Datecommande= new ReportParameter("DateCommande", Commande.DATE_Commande.ToString());
                //Ajouter totalht, tva, totalttc
                ReportParameter totalht =new ReportParameter("Totalht", Commande.ToTal_HT);
                ReportParameter tva = new ReportParameter("tva", Commande.TVA);
                ReportParameter totalttc= new ReportParameter("Totalttc", Commande.TOTAL_TTC);
                //Enregistrer les valeurs
                frmrap.RPAfficher.LocalReport.SetParameters(new ReportParameter[] { NomPrenom, Adresse, Telephone, Email,NumeroCommande, Datecommande, totalht, tva,totalttc });
                frmrap.RPAfficher.RefreshReport();
                frmrap.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    }

