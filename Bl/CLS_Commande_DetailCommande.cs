using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GestionDeStock.Bl
{
    internal class CLS_Commande_DetailCommande
    {
        private dbStockContext db = new dbStockContext();
        private Commande clscmd;
        private Details_Commande clsD;
        public int IDCommande;
        //Sauvegarder Commande 
        public void Ajouter_Commande(DateTime dateCommande, int Idclient, string totalht, string tva, string totalttc)
        {
            clscmd = new Commande();
            clscmd.DATE_Commande = dateCommande;
            clscmd.ID_Client = Idclient;
            clscmd.ToTal_HT = totalht;
            clscmd.TVA = tva;
            clscmd.TOTAL_TTC = totalttc;
            db.Commandes.Add(clscmd);
            db.SaveChanges();
            IDCommande = clscmd.ID_Commande;
        }

        //ajouter detail de commande 
        public void Ajouter_Detail(int idproduit, string Nomproduit, int quantite, string prix, string remis, string total)
        {
            clsD = new Details_Commande();
            clsD.ID_Commande = IDCommande;
            clsD.ID_Produit = idproduit;
            clsD.Nom_Produit = Nomproduit;
            clsD.Quantite = quantite;
            clsD.Prix = prix;
            clsD.Remise = remis;
            clsD.ToTal = total;
            db.Details_Commande.Add(clsD);
            db.SaveChanges();
        }
    }

}