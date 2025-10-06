using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GestionDeStock.BL.CLS_DashboardModels;

namespace GestionDeStock.BL
{
    public class CLS_Dashboard
    {
        // Initialiser le contexte de la base de données (Entity Framework)
        private GESTION_DE_STOCKEntities db = new GESTION_DE_STOCKEntities();

        //---------------------------------------------------------
        // 1. Nombre Total de Clients
        //---------------------------------------------------------

        public int NombreTotalClients()
        {
            // La méthode Count() est l'équivalent de SELECT COUNT(*)
            return db.Clients.Count();
        }

        //---------------------------------------------------------
        // 2. Nombre Total de Produits
        //---------------------------------------------------------

        public int NombreTotalProduits()
        {
            return db.Produits.Count();
        }

        //---------------------------------------------------------
        // 3. Nombre Total de Commandes
        //---------------------------------------------------------

        public int NombreTotalCommandes()
        {
            return db.Details_Commande.Count();
        }

        //---------------------------------------------------------
        // 4. Calcul du Revenu Total (Total_TTC des Commandes)
        //---------------------------------------------------------

        public double CalculerRevenuTotal()
        {

            double totalRevenu = db.Commandes
                .Where(c => c.Total_TTC != null) // Ignorer les valeurs nulles pour éviter les erreurs de conversion
                .ToList() // Exécuter la requête et passer à la mémoire pour la conversion
                .Sum(c => double.Parse(c.Total_TTC));

            return totalRevenu;
        }

        // Dans votre CLS_Dashboard.cs

        public List<CategorieRepartition> GetRepartitionProduitsParCategorie() // Changement du type de retour
        {
            var repartition = db.Produits
                .GroupBy(p => p.Categorie.Nom_Categorie)
                .Select(g => new CategorieRepartition // Utilisation de la classe définie
                {
                    Categorie = g.Key,
                    NombreProduits = g.Count()
                })
                .OrderByDescending(r => r.NombreProduits)
                .ToList();

            return repartition; // Retourne List<CategorieRepartition>
        }

        public List<ProduitVendu> GetTop5ProduitsVendus() // Le type de retour est maintenant défini
        {
            var topVentes = db.Details_Commande
                .GroupBy(d => d.Nom_Produit) // Regrouper par le nom du produit
                .Select(g => new ProduitVendu // Utiliser la classe ProduitVendu
                {
                    NomProduit = g.Key,
                    QuantiteTotaleVendue = g.Sum(d => d.Quantite) // Somme de la Quantité
                })
                .OrderByDescending(r => r.QuantiteTotaleVendue) // Classer par la plus grande quantité
                .Take(5) // Prendre les 5 premiers
                .ToList();

            return topVentes;
        }

    }
}
