using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GestionDeStock.Bl
{
    internal class CLS_Produit
    {
        private dbStockContext db =new dbStockContext();
        private Produit PR;
        public bool Ajouter_Produit(string NomP, string quantite, string prix, byte[] imageP, int idcategorie)
        {
            // Créer une nouvelle instance de Produit
            Produit nouveauProduit = new Produit();
            nouveauProduit.Nom_Produit = NomP;
            nouveauProduit.Quantite_Produit = quantite;
            nouveauProduit.Prix_Produit = prix;
            nouveauProduit.Image_Produit = imageP;
            nouveauProduit.ID_CATEGORIE = idcategorie;

            // Vérifier si un produit avec le même nom existe déjà dans la base de données
            Produit produitExist = db.Produits.SingleOrDefault(p => p.Nom_Produit == NomP);

            if (produitExist == null)
            {
                // Ajouter le nouveau produit à la base de données
                db.Produits.Add(nouveauProduit);
                db.SaveChanges();
                return true; // Retourner vrai si l'ajout est réussi
            }
            else
            {
                return false; // Retourner faux si un produit avec le même nom existe déjà
            }
        }
        public void Modifier_Produit(int IDP, string NomP, string quantite, string prix, byte[] imageP, int idcategorie)
        {
            PR = new Produit();
            PR= db.Produits.SingleOrDefault(s => s.ID_Produit == IDP);
            if(PR != null)
            {
                PR.Nom_Produit = NomP;
                PR.Quantite_Produit = quantite;
                PR.Prix_Produit = prix;
                PR.Image_Produit = imageP;
                PR.ID_CATEGORIE = idcategorie;
                db.SaveChanges();

            }
        }
        public void Supprimer_Produit(int id)
        {
            PR = new Produit();
            PR = db.Produits.SingleOrDefault(s => s.ID_Produit == id);
            if (PR != null)
            {
                db.Produits.Remove(PR);
                db.SaveChanges();
            }
        }
    }
}
