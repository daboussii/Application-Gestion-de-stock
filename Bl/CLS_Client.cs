using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;

namespace GestionDeStock.Bl
{
    internal class CLS_Client
    {
        private dbStockContext db = new dbStockContext();
        private Client C;
        public bool Ajouter_Client(string Nom, string prenom, string Adresse, string Telephone, string Pays, string Ville, string Email)
        {
            C = new Client();
            C.Nom_Client = Nom;
            C.Prenom_Client = prenom;
            C.Adresse_Client = Adresse;
            C.Telepone_Client = Telephone;
            C.Pays_Client = Pays;
            C.Ville_Client = Ville;
            C.Email_Client = Email;
        
         
         
        
            if (db.Clients.SingleOrDefault(S => S.Nom_Client == Nom && C.Prenom_Client == prenom) == null)
            {
                db.Clients.Add(C);
                db.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }
        public void Modifier_Client(int id, string Nom, string prenom, string Adresse, string Telephone, string Pays, string Ville, string Email)

        {
            C = new Client();
            C = db.Clients.SingleOrDefault(s => s.ID_Client == id);
            if (C != null)
            {
                C.Nom_Client = Nom;
                C.Prenom_Client = prenom;
                C.Adresse_Client = Adresse;
                C.Telepone_Client = Telephone;
             
                C.Pays_Client = Pays;
                C.Ville_Client = Ville;
                C.Email_Client = Email;

                db.SaveChanges();
            }
        }
        public void Supprimer_Client(int id)
        {
            C = new Client();
            C=db.Clients.SingleOrDefault(s=>s.ID_Client == id);
            if (C != null)
            {
                db.Clients.Remove(C);
                db.SaveChanges();
            }
        }
    }
}
