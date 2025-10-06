using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.SqlServer;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace GestionDeStock.PL
{
    public partial class USER_Liste_Commande : UserControl
    {
        private static USER_Liste_Commande Usercommande;
        private GESTION_DE_STOCKEntities db;
        //Créer un instance pour le usercontrole
        public static USER_Liste_Commande Instance
        {
            get
            {
                if (Usercommande == null)
                {
                    Usercommande = new USER_Liste_Commande();
                }
                return Usercommande;
            }
        }
        public USER_Liste_Commande()
        {
            InitializeComponent();
            db = new GESTION_DE_STOCKEntities();
        }
        //Fonction por remplir des données dans datagrid Commande
        public void remplirDataCommande()
        {
            Client client = new Client();
            string NomPrenom;
            dvgCommande.Rows.Clear();
            foreach (var LC in db.Commandes)
            {
                //Trouvons le client qui a effectué le commande
                client = db.Clients.Single(s => s.ID_Client == LC.ID_Client);
                NomPrenom = client.Nom_Client + " " + client.Prenom_Client;
                dvgCommande.Rows.Add(LC.ID_Commande, NomPrenom, LC.DATE_Commande, LC.Total_HT, LC.TVA, LC.Total_TTC);
            }
            centerchamp();
        }

        //Fonction pour aligner le champ du tableau 
        public void centerchamp()
        {
            for (int i = 0; i < dvgCommande.Rows.Count; i++) 
            {
                dvgCommande.Rows[i].Cells[0].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dvgCommande.Rows[i].Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dvgCommande.Rows[i].Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dvgCommande.Rows[i].Cells[5].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            dvgCommande.ClearSelection();
        }
        private void USER_Liste_Commande_Load(object sender, EventArgs e)
        {
            remplirDataCommande();
        }

        private void btnAjouteCommande_Click(object sender, EventArgs e)
        {
            PL.FRM_Details_Commande frmDC = new PL.FRM_Details_Commande(this);
            frmDC.ShowDialog();
        }

        private void txtRecherhe_Enter(object sender, EventArgs e)
        {
            if (txtRecherhe.Text == "Recherche")
            {
                txtRecherhe.Text = "";
                txtRecherhe.ForeColor = Color.Black;
            }
        }

        private void txtRecherhe_Leave(object sender, EventArgs e)
        {
            if (txtRecherhe.Text == "")
            {
                txtRecherhe.Text = "Recherche";
                txtRecherhe.ForeColor = Color.Silver;
            }
        }

        private void txtRecherhe_TextChanged(object sender, EventArgs e)
        {
            db = new GESTION_DE_STOCKEntities();
            string searchText = txtRecherhe.Text.Trim();

            if (string.IsNullOrEmpty(searchText) || txtRecherhe.Text == "Recherche")
            {
                remplirDataCommande();
                return;
            }
            var listerecherche = db.Commandes
                .Where(c =>
                    c.Total_HT.Contains(searchText) ||
                    c.TVA.Contains(searchText) ||
                    c.Total_TTC.Contains(searchText) ||
                    SqlFunctions.StringConvert((double)c.ID_Commande).Contains(searchText)

                ).ToList();

            dvgCommande.Rows.Clear();

            Client client = new Client();
            string NomPrenom = null;
            foreach (var LS in listerecherche)
            {
                client = db.Clients.SingleOrDefault(c => c.ID_Client == LS.ID_Client);
                NomPrenom = client.Nom_Client + " " + client.Prenom_Client;
                dvgCommande.Rows.Add(
                    LS.ID_Commande,
                    NomPrenom,
                    LS.DATE_Commande,
                    LS.Total_HT,
                    LS.TVA,
                    LS.Total_TTC

                );
            }
        }

        private void btnRechercheEntreDeuxxDate_Click(object sender, EventArgs e)
        {

            //Recherche entre deux date
            var listecommande = db.Commandes.ToList();
            if (dvgCommande.Rows.Count != 0)
            {
                listecommande = listecommande.Where(s => s.DATE_Commande >= dateD.Value.Date && s.DATE_Commande <= dateF.Value.Date).ToList();

                //Remplir datagrid
                dvgCommande.Rows.Clear();
                Client C = new Client();
                string NomPrenom;
                foreach (var LS in listecommande)
                {
                    //Afficher NOM + Prenom de client
                    C = db.Clients.Single(s => s.ID_Client == LS.ID_Client);
                    NomPrenom = C.Nom_Client + " " + C.Prenom_Client;
                    dvgCommande.Rows.Add(
                        LS.ID_Commande,
                        NomPrenom,
                        LS.DATE_Commande,
                        LS.Total_HT,
                        LS.TVA,
                        LS.Total_TTC
                    );
                }
            }
        }



        private void btnImprimerTout_Click(object sender, EventArgs e)
        {
            RAP.FRM_RAPPORT frmrap = new RAP.FRM_RAPPORT();

            try
            {
                //Commande selectionner
                int IdCommande = (int)dvgCommande.CurrentRow.Cells[0].Value;
                var Commande = db.Commandes.Single(s => s.ID_Commande == IdCommande);

                //Client
                var ClientCommande = db.Clients.Single(s => s.ID_Client == Commande.ID_Client);

                //Detail de commande 
                var listedetail = db.Details_Commande.Where(s => s.ID_Commande == IdCommande).ToList();

                //Ajouter listDetail dans dataSource de rapport
                frmrap.RPTAfficher.LocalReport.ReportEmbeddedResource = "GestionDeStock.RAP.RPT_Commande.rdlc";
                frmrap.RPTAfficher.LocalReport.DataSources.Add(new ReportDataSource("DataCommande", listedetail));

                //Ajouter information du client
                ReportParameter NomPrenom = new ReportParameter("NomPrenomClient", ClientCommande.Nom_Client + " " + ClientCommande.Prenom_Client);
                ReportParameter Adresse = new ReportParameter("AdressC", ClientCommande.Adresse_Client);
                ReportParameter telephone = new ReportParameter("TelephoneC", ClientCommande.Telephone_Client);
                ReportParameter email = new ReportParameter("EmailC", ClientCommande.Email_Client);

                //Ajouter info de commande
                ReportParameter NumeroCommande = new ReportParameter("IDCommande", IdCommande.ToString());
                ReportParameter DateCommande = new ReportParameter("DateCommande", Commande.DATE_Commande.ToString());

                //Ajouter totalht, tva, totalttc
                ReportParameter totalht = new ReportParameter("Totalht", Commande.Total_HT);
                ReportParameter tva = new ReportParameter("tva", Commande.TVA);
                ReportParameter totalttc = new ReportParameter("Totalttc", Commande.Total_TTC);

                //Enregistrer les valeurs
                frmrap.RPTAfficher.LocalReport.SetParameters(new ReportParameter[] {
                    NomPrenom,
                    Adresse,
                    telephone,
                    email,
                    NumeroCommande,
                    DateCommande,
                    totalht,
                    tva,
                    totalttc
                });
                frmrap.RPTAfficher.Refresh();
                frmrap.ShowDialog();
            }
            catch (Exception ex)
            {
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
