using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeStock.BL
{
    public class CLS_DashboardModels
    {
        // Modèle pour le graphique de répartition par catégorie
        public class CategorieRepartition
        {
            public string Categorie { get; set; }
            public int NombreProduits { get; set; }
        }

        // Modèle pour le graphique des tops ventes (si vous le voulez)
        public class ProduitVendu
        {
            public string NomProduit { get; set; }
            public int QuantiteTotaleVendue { get; set; }
        }
    }
}
