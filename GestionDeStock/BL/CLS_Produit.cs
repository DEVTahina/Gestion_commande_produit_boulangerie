using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeStock.BL
{
    public class CLS_Produit
    {
        private GESTION_DE_STOCKEntities db = new GESTION_DE_STOCKEntities();
        private Produit PR;

        //Fonction pour ajouter nouveau produit 
        public bool Ajouter_Produit( string NomP, int  quantite, string prix, byte[] imageP, int idCategorie)
        {
            PR = new Produit();
            PR.Nom_Produit  = NomP;
            PR.Quantite_Produit = quantite;
            PR.Prix_Produit = prix;
            PR.Image_Produit = imageP;
            PR.ID_CATEGORIE = idCategorie;
            //Vérification si le produit est déjà existe 
            if(db.Produits.SingleOrDefault(p=>p.Nom_Produit== NomP) == null)
            {
                db.Produits.Add(PR);
                db.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }

        //Fonction pour modifier un produit dans la base de données
        public void Modifier_Produit(int idP, string NomP, int quantite, string prix, byte[] imageP, int idCategorie)
        {
            PR = new Produit();
            PR = db.Produits.SingleOrDefault(s => s.ID_Produit == idP); // Vérification si le produit existe
            if (PR != null) // s'il existe         
            {
                PR.Nom_Produit = NomP;
                PR.Quantite_Produit= quantite;
                PR.Prix_Produit= prix;
                PR.Image_Produit = imageP;
                PR.ID_CATEGORIE = idCategorie;
                db.SaveChanges();//Sauvgarder es nouveau information dans la base de donnée
            }
        }

        //Fonction pour supprimer un produit dans la base de données
        public void Supprimer_Produit(int id)
        {
            PR = new Produit();
            PR = db.Produits.SingleOrDefault(p=>p.ID_Produit == id);
            if (PR != null)
            {
                db.Produits.Remove(PR);
                db.SaveChanges();
            }
        }
    }
}
