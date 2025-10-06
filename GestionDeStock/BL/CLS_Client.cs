using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeStock.BL
{
    public class CLS_Client
    {
        private GESTION_DE_STOCKEntities db = new GESTION_DE_STOCKEntities();
        private Client C;//Table cilent

        //Fonction pour ajouter Client dans la base de donnée

        public bool Ajouter_Client(String nom, string prenom, string adresse, string telephone, string email, string pays, string ville)
        {
            C= new Client();//Nouveau client
            C.Nom_Client = nom;
            C.Prenom_Client = prenom;
            C.Telephone_Client = telephone;
            C.Email_Client = email;
            C.Pays_Client = pays;
            C.Ville_Client = ville;
            C.Adresse_Client = adresse;

            //Vérifier si le nom et le prénom existe déjà dans la base donnée
            if(db.Clients.SingleOrDefault(s=>s.Nom_Client==nom && s.Prenom_Client==prenom)==null)//s'il n'existe pas
            {
                db.Clients.Add(C);//Ajouter la table client
                db.SaveChanges();
                return true;
            }
            else//si il existe
            {
                return false;
            }
        }

        //Fonction pour modifier un client dans la base de données
        public void Modifier_Client(int id, string nom, string prenom, string adresse, string telephone, string email, string pays, string ville)
        {
            C = new Client();
            C = db.Clients.SingleOrDefault(s => s.ID_Client == id); // Vérification si le client existe
            if(C != null) // s'il existe         
            {
                C.Nom_Client = nom;
                C.Prenom_Client= prenom;
                C.Adresse_Client= adresse;
                C.Telephone_Client = telephone;
                C.Email_Client = email;
                C.Pays_Client = pays;
                C.Ville_Client= ville;

                db.SaveChanges() ;//Sauvgarder es nouveau information dans la base de donnée
            }
        }

        //Fonction pour suprimer un clien dans la base des données
        public void Supprimer_Client(int id)
        {
            C = new Client();
            C=db.Clients.SingleOrDefault(c => c.ID_Client == id);
            if(C != null)
            {
                db.Clients.Remove(C);//pour supprimer le client
                db.SaveChanges();//sauvgarde
            }
        }
    }
}
