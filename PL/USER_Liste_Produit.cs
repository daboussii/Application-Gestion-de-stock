using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using GestionDeStock.Bl;
using Microsoft.Reporting.WinForms;
using Microsoft.Office.Interop.Excel;

namespace GestionDeStock.PL
{
    public partial class USER_Liste_Produit : UserControl
    {
        private static USER_Liste_Produit Userclient;
        private dbStockContext db;
        public static USER_Liste_Produit Instance
        {
            get
            {
                if (Userclient == null)
                {
                    Userclient = new USER_Liste_Produit();
                }
                return Userclient;
            }
        }
        public USER_Liste_Produit()
        {
            InitializeComponent();
            db = new dbStockContext();
        }


        public void Actualiserdvg()
        {
            db = new dbStockContext();
            dvgProduit.Rows.Clear();
            Categorie Cat = new Categorie();

            foreach (var Lis in db.Produits)
            {
                Cat = db.Categories.SingleOrDefault(s => s.ID_CATEGORIE == Lis.ID_CATEGORIE);
                if (Cat != null)
                {
                    dvgProduit.Rows.Add(false, Lis.ID_Produit, Lis.Nom_Produit, Lis.Quantite_Produit, Lis.Prix_Produit, Cat.Nom_Categorie);
                }
            }

            // Colorer le stock vide en rouge
            for (int i = 0; i < dvgProduit.Rows.Count; i++)
            {
                int quantite;
                if (int.TryParse(dvgProduit.Rows[i].Cells[3].Value?.ToString(), out quantite))
                {
                    if (quantite == 0)
                    {
                        dvgProduit.Rows[i].Cells[3].Style.BackColor = Color.Red;
                    }
                    else
                    {
                        dvgProduit.Rows[i].Cells[3].Style.BackColor = Color.LightGreen;
                    }
                }
                else
                {
                    // Gérer le cas où la valeur de la cellule n'est pas un entier valide
                    // Vous pouvez afficher un message d'erreur ou prendre une autre action appropriée
                }
            }
        }

        //Verifier combien de ligne est selectionner
        public string SelectVerif()
        {
            int Nombreligneselect = 0;

            // Vérifier les lignes sélectionnées dans dgvclient
            for (int i = 0; i < dvgProduit.Rows.Count; i++)
            {
                // Vérifiez si la cellule n'est pas null avant de tenter de la convertir en booléen
                if (dvgProduit.Rows[i].Cells[0].Value != null && (bool)dvgProduit.Rows[i].Cells[0].Value == true)
                {
                    Nombreligneselect++;
                }

            }

            if (Nombreligneselect == 0)
            {
                return "Sélectionnez Produit";
            }
            else if (Nombreligneselect > 1)
            {
                return "Sélectionnez uniquement un produit ";
            }
            else
            {
                return null; // Retourne null si une seule ligne est sélectionnée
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


        private void btnajouter_Click(object sender, EventArgs e)
        {
            PL.FRM_Ajouter_Modifie_Produit frmProduit = new PL.FRM_Ajouter_Modifie_Produit(this);
            frmProduit.ShowDialog();
        }

        private void btnmodifier_Click(object sender, EventArgs e)
        {
            Produit PR = new Produit();
            if (SelectVerif() != null)
            {
                MessageBox.Show(SelectVerif(), "Modofication", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                PL.FRM_Ajouter_Modifie_Produit frmproduit = new PL.FRM_Ajouter_Modifie_Produit(this);
                frmproduit.lblTitre.Text = "Modifier Produit";
                frmproduit.btnactualiser.Visible = false;
                for (int i = 0; i < dvgProduit.Rows.Count; i++)
                {
                    if (dvgProduit.Rows[i].Cells[0].Value != null && (bool)dvgProduit.Rows[i].Cells[0].Value == true)
                    {
                        int MYIDSELECT = (int)dvgProduit.Rows[i].Cells[1].Value;
                        PR = db.Produits.SingleOrDefault(s => s.ID_Produit == MYIDSELECT);
                        if (PR != null)
                        {
                            frmproduit.combocategorie.Text = dvgProduit.Rows[i].Cells[5].Value.ToString();
                            frmproduit.txtNomP.Text = dvgProduit.Rows[i].Cells[2].Value.ToString();
                            frmproduit.txtQuantite.Text = dvgProduit.Rows[i].Cells[3].Value.ToString();
                            frmproduit.txtprix.Text = dvgProduit.Rows[i].Cells[4].Value.ToString();
                            frmproduit.IDPRODUIT = (int)dvgProduit.Rows[i].Cells[1].Value;
                            MemoryStream MS = new MemoryStream(PR.Image_Produit);

                            frmproduit.PicProduit.Image = Image.FromStream(MS);

                        }
                    }

                }

                frmproduit.ShowDialog();
            }
        }

        private void USER_Liste_Produit_Load(object sender, EventArgs e)
        {
            Actualiserdvg();
        }

        private void btnafficherphotoP_Click(object sender, EventArgs e)
        {
            Produit PR = new Produit();

            if (SelectVerif() != null)
            {
                MessageBox.Show(SelectVerif(), "Selectionner", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                for (int i = 0; i < dvgProduit.Rows.Count; i++)
                {
                    if (dvgProduit.Rows[i].Cells[0].Value != null && (bool)dvgProduit.Rows[i].Cells[0].Value == true)
                    {
                        int MYIDSELECT = (int)dvgProduit.Rows[i].Cells[1].Value;
                        PR = db.Produits.SingleOrDefault(s => s.ID_Produit == MYIDSELECT);
                        if (PR != null)
                        {
                            FRM_Phot_Produit frmP = new FRM_Phot_Produit();
                            MemoryStream MS = new MemoryStream(PR.Image_Produit);
                            frmP.ProduitImage.Image = Image.FromStream(MS);
                            frmP.ProduitNom.Text = dvgProduit.Rows[i].Cells[2].Value.ToString();
                            frmP.ShowDialog();
                        }
                    }
                }
            }
        }

        private void btnsupprimer_Click(object sender, EventArgs e)
        {
            if (SelectVerif() == "Selectionner Produit")
            {
                MessageBox.Show(SelectVerif(), "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult DR = MessageBox.Show("voulez vous vraiment supprimer", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (DR == DialogResult.Yes)
                {
                    for (int i = 0; i < dvgProduit.Rows.Count; i++)
                    {
                        if (dvgProduit.Rows[i].Cells[0].Value != null && (bool)dvgProduit.Rows[i].Cells[0].Value == true)
                        {
                            Bl.CLS_Produit clproduit = new Bl.CLS_Produit();
                            int idselect = (int)dvgProduit.Rows[i].Cells[1].Value;
                            clproduit.Supprimer_Produit(idselect);
                        }
                    }
                    Actualiserdvg();
                    MessageBox.Show("Produit supprimer avec succés", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                }
                else
                {
                    MessageBox.Show("suppression est avec annulé", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }

            }
        }

        private void txtrecherche_TextChanged(object sender, EventArgs e)
        {
            db = new dbStockContext();
            var listerecherche = db.Produits.ToList();
          
                  
                        listerecherche = listerecherche.Where(s => s.Nom_Produit.IndexOf(txtrecherche.Text, StringComparison.CurrentCultureIgnoreCase) != -1).ToList(); 
                 
             
            dvgProduit.Rows.Clear();
            Categorie cat=new Categorie();
            foreach (var l in listerecherche)
            {
                cat = db.Categories.SingleOrDefault(s => s.ID_CATEGORIE == l.ID_CATEGORIE);
                dvgProduit.Rows.Add(false, l.ID_CATEGORIE, l.Nom_Produit, l.Quantite_Produit,l.Prix_Produit,cat.Nom_Categorie) ;
            }
        

    }

        private void btnimprimer_Click(object sender, EventArgs e)
        {
            db=new dbStockContext();
            int idselect=0;
            string Nomcategorie = null;
            RAP.FRM_RAPPORT frmrpt= new RAP.FRM_RAPPORT();
            Produit PR= new Produit();
            if (SelectVerif() != null)
            {
                MessageBox.Show(SelectVerif(), "Imprimer Produit", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                for(int i = 0; i < dvgProduit.Rows.Count;i++)
                {
                    if (dvgProduit.Rows[i].Cells[0].Value != null && (bool)dvgProduit.Rows[i].Cells[0].Value == true)
                    {
                        idselect=(int)dvgProduit.Rows[i].Cells[1].Value;
                        Nomcategorie=dvgProduit.Rows[i].Cells[2].Value.ToString();
                    }
                }
                PR=db.Produits.SingleOrDefault(s=>s.ID_Produit==idselect);
                if (PR!=null)
                {
                    frmrpt.RPAfficher.LocalReport.ReportEmbeddedResource = "GestionDeStock.RAP.RPT_Produit.rdlc";
                    ReportParameter Pcategorie = new ReportParameter("RPCategorie", Nomcategorie);
                    ReportParameter PNom = new ReportParameter("RPNom", PR.Nom_Produit);
                    ReportParameter Pquantite = new ReportParameter("RPQuantité", PR.Quantite_Produit);
                    ReportParameter PPrix = new ReportParameter("RPPrix", PR.Prix_Produit);
                    string ImageString = Convert.ToBase64String(PR.Image_Produit);
                    ReportParameter Pimage = new ReportParameter("RPImage", ImageString);
                    frmrpt.RPAfficher.LocalReport.SetParameters(new ReportParameter[] { Pcategorie, PNom, Pquantite,PPrix, Pimage });
                    frmrpt.RPAfficher.RefreshReport();
                    frmrpt.ShowDialog();

                }
            }
            }

        private void btnexcel_Click(object sender, EventArgs e)
        {
            db = new dbStockContext();
            using (SaveFileDialog SFD = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", ValidateNames = true })
            {
                if (SFD.ShowDialog() == DialogResult.OK)
                {
                    Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                    Workbook wb = app.Workbooks.Add(XlSheetType.xlWorksheet);
                    Worksheet ws = (Worksheet)wb.ActiveSheet;
                    app.Visible = false;
                    ws.Cells[1, 1] = "Id Produit";
                    ws.Cells[1, 2] = "Nom Produit";
                    ws.Cells[1, 3] = "Quantité";
                    ws.Cells[1, 4] = "Prix";
                    var ListProduit = db.Produits.ToList();
                    int i = 2;
                    foreach (var L in ListProduit)
                    {
                        ws.Cells[i, 1] = L.ID_Produit;
                        ws.Cells[i, 2] = L.Nom_Produit;
                        ws.Cells[i, 3] = L.Quantite_Produit;
                        ws.Cells[i, 4] = L.Prix_Produit;
                        i++;
                    }
                    ws.Range["A1:D1"].Interior.Color = Color.Teal;
                    ws.Range["A1:D1"].Font.Color = Color.White;
                    ws.Range["A1:D1"].Font.Size = 15;
                    ws.Range["A:D"].HorizontalAlignment = XlHAlign.xlHAlignCenter;
                    ws.Range["A1:D1"].ColumnWidth = 16;

                    if (SFD.ShowDialog() == DialogResult.OK)
                    {
                        wb.SaveAs(SFD.FileName);
                        app.Quit();
                        MessageBox.Show("Sauvegarde réussie dans Excel", "Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Actualiserdvg();
        }
    }
}
        

                    
                
