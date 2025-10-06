using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeStock.BL
{
    public class CLS_Commande_DetailCommande 
    {
        private GESTION_DE_STOCKEntities db = new GESTION_DE_STOCKEntities();
        private Commande clscmd;
        private Details_Commande clsD;
        public int idCommande;
        //Fonction pour suvegarder la commande

        public void Ajouter_Commande(DateTime dateCommande, int IdClient, string totalHT, string tva, string totalTTC)
        {
            clscmd = new Commande();
            clscmd.DATE_Commande = dateCommande;
            clscmd.ID_Client = IdClient;
            clscmd.Total_HT = totalHT;
            clscmd.TVA = tva;
            clscmd.Total_TTC = totalTTC;

            db.Commandes.Add(clscmd);
            db.SaveChanges();
            idCommande = clscmd.ID_Commande;//ID de commande ajouter
        }

        //Fonction on va ajouter détail de commande 
        public void Ajouter_Detail(int idProduit, string Nomproduit, int quantite, string prix, string remis, string total)
        {
            clsD = new Details_Commande();
            clsD.ID_Commande = idCommande;
            clsD.ID_Produit = idProduit;
            clsD.Nom_Produit = Nomproduit;
            clsD.Quantite = quantite;
            clsD.Prix = prix;
            clsD.Remise = remis;
            clsD.Total = total;
            db.Details_Commande.Add(clsD);
            db.SaveChanges() ;
        }
    }

   
}
