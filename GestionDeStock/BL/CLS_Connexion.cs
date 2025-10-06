using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeStock.BL
{
    public class CLS_Connexion
    {
        //Fonction pour vérifier la connexion
        public bool connexionValide(GESTION_DE_STOCKEntities db, string Nom, string Mot_de_passe)
        {
            Utilisateur U = new Utilisateur();//Table de utilisateur
            U.NomUtilisateur = Nom;
            U.Mot_De_Passe = Mot_de_passe;
            if(db.Utilisateurs.SingleOrDefault(s=>s.NomUtilisateur == Nom && s.Mot_De_Passe == Mot_de_passe) != null)// si le nom d l'utilisateur est le mot de passe existe dans la base de données
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
