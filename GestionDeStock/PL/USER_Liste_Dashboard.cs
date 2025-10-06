using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static GestionDeStock.BL.CLS_DashboardModels;

namespace GestionDeStock.PL
{
    public partial class USER_Liste_Dashboard : UserControl
    {
        private static USER_Liste_Dashboard Userdasboard;
        BL.CLS_Dashboard clsdashboard = new BL.CLS_Dashboard();
        //Créer un instance pour le usercontrole
        public static USER_Liste_Dashboard Instance
        {
            get
            {
                if (Userdasboard == null)
                {
                    Userdasboard = new USER_Liste_Dashboard();
                }
                return Userdasboard;
            }
        }

        public USER_Liste_Dashboard()
        {
            InitializeComponent();
        }

        private void USER_Liste_Dashboard_Load(object sender, EventArgs e)
        {
            AfficherDonneesDashboard();
            AfficherGraphiqueCategories();
            AfficherGraphiqueTopVentes();
        }
        public void AfficherDonneesDashboard()
        {
            try
            {
                // 1. Clients
                lbnombreclient.Text = clsdashboard.NombreTotalClients().ToString();

                // 2. Produits
                lbnbproduit.Text = clsdashboard.NombreTotalProduits().ToString();

                // 3. Commandes
                lbnombrecommande.Text = clsdashboard.NombreTotalCommandes().ToString();

                // 4. Revenu Total
                // Formater le revenu avec deux décimales et la devise (€) pour l'affichage
                lbtotalrevenue.Text = clsdashboard.CalculerRevenuTotal().ToString("N2") + " Ar";
            }
            catch (Exception ex)
            {
                // Gérer les exceptions (par exemple, problème de connexion à la DB, erreur de parsing)
                MessageBox.Show("Erreur lors du chargement des données du tableau de bord: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //---------------------------------------------------------
        // Méthode pour le Donut Chart : Répartition par Catégorie
        //---------------------------------------------------------
        private void AfficherGraphiqueCategories()
        {
            List<CategorieRepartition> donnees = clsdashboard.GetRepartitionProduitsParCategorie();

            // Vider les séries précédentes du graphique
            chartDonut.Series.Clear();

            // Créer la série pour le graphique Donut
            Series serieDonut = new Series("ProduitsParCategorie");
            serieDonut.ChartType = SeriesChartType.Doughnut; // Définir le type de graphique

            chartDonut.Series.Add(serieDonut);

            foreach (var item in donnees)
            {
                // Ajouter le point de données
                // X (Catégorie) = Nom de la catégorie
                // Y (Valeur) = Nombre de produits
                serieDonut.Points.AddXY(item.Categorie, item.NombreProduits);
            }

            // Optionnel : Afficher le pourcentage sur les parts
            serieDonut.Label = "#PERCENT";
            serieDonut.LegendText = "#VALX"; // Afficher le nom de la catégorie dans la légende
            chartDonut.Titles.Clear();
            chartDonut.Titles.Add("Répartition des Produits par Catégorie");
        }

        private void AfficherGraphiqueTopVentes()
        {
            List<ProduitVendu> donnees = clsdashboard.GetTop5ProduitsVendus();
            chartBar.Series.Clear();

            // Créer la série pour le graphique Bar
            Series serieBar = new Series("Top Produits Vendus");
            serieBar.ChartType = SeriesChartType.Column;

            chartBar.Series.Add(serieBar);

            // Itérer sur le type défini (plus de 'dynamic' ou de 'List<dynamic>')
            foreach (var item in donnees)
            {
                // Ajouter le point de données
                // X (Produit) = NomProduit
                // Y (Valeur) = QuantiteTotaleVendue
                serieBar.Points.AddXY(item.NomProduit, item.QuantiteTotaleVendue);
            }

            // Configuration visuelle
            serieBar.IsValueShownAsLabel = true;
            chartBar.ChartAreas[0].AxisX.Interval = 1;
            chartBar.Titles.Clear();
            chartBar.Titles.Add("Top 5 des Produits Vendus (Quantité)");
        }

    }
}
