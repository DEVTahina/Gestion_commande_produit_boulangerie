using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeStock.BL
{
    public class CLS_Categorie
    {
        private GESTION_DE_STOCKEntities db = new GESTION_DE_STOCKEntities();
        private Categorie Cat;
        //Fonction ajouter catégorie

        public bool Ajouter_Categorie(string NomCat)
        {
            Cat = new Categorie();
            Cat.Nom_Categorie = NomCat;
            if(db.Categories.SingleOrDefault(s=>s.Nom_Categorie == NomCat) == null)//if n'existe pas
            {
                db.Categories.Add(Cat);
                db.SaveChanges();
                return true;
            }
            else//Si le Nom de catégorie existe déjà 
            {
                return false;
            }
               
        }

        //Modifier catégorie
        public void Modifier_Categorie(int idcat, string NomCat)

        {
            Cat = new Categorie();
            Cat = db.Categories.SingleOrDefault(c=>c.ID_CATEGORIE == idcat);
            if(Cat != null)
            {
                Cat.Nom_Categorie = NomCat;
                db.SaveChanges();
            }
        }

        //Fonctionne Supprimer une catégorie
        public void Supprimer_Categorie(int idcat)
        {
            Cat = new Categorie();
            Cat = db.Categories.SingleOrDefault(c => c.ID_CATEGORIE == idcat);
            if(Cat != null)
            {
                db.Categories.Remove(Cat);
                db.SaveChanges();
            }
        }
    }
}
