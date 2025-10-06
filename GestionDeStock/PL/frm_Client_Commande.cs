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

namespace GestionDeStock.PL
{
    public partial class frm_Client_Commande : Form
    {
        private GESTION_DE_STOCKEntities db;
        public frm_Client_Commande()
        {
            InitializeComponent();
            db = new GESTION_DE_STOCKEntities();
        }
        //Fonction pour remplir le dvgClient 
        public void remplirdvgclient()
        {
            dvgclient.Rows.Clear();
            foreach (var LC in db.Clients)
            {
                dvgclient.Rows.Add(LC.ID_Client, LC.Nom_Client, LC.Prenom_Client, LC.Adresse_Client, LC.Telephone_Client, LC.Email_Client, LC.Pays_Client, LC.Ville_Client);
            }
            // Vider le formulaire 
            dvgclient.ClearSelection();
        }

        private void frm_Client_Commande_Load(object sender, EventArgs e)
        {
            remplirdvgclient();
        }

        private void txtRechercheClient_TextChanged(object sender, EventArgs e)
        {
            db = new GESTION_DE_STOCKEntities();
            string searchText = txtRechercheClient.Text.Trim();

            if (string.IsNullOrEmpty(searchText) || txtRechercheClient.Text == "Recherche")
            {
                remplirdvgclient();
                return;
            }
            var listerecherche = db.Clients
                .Where(c =>
                    c.Nom_Client.Contains(searchText) ||
                    c.Prenom_Client.Contains(searchText) ||
                    c.Adresse_Client.Contains(searchText) ||
                    c.Telephone_Client.Contains( searchText) ||
                    c.Email_Client.Contains(searchText) ||
                    c.Pays_Client.Contains(searchText)||
                    c.Ville_Client.Contains(searchText)||
                    SqlFunctions.StringConvert((double)c.ID_Client).Contains(searchText)

                ).ToList();
            dvgclient.Rows.Clear();
            foreach (var LC in listerecherche)
            {
                dvgclient.Rows.Add(LC.ID_Client, LC.Nom_Client, LC.Prenom_Client, LC.Adresse_Client, LC.Telephone_Client, LC.Email_Client, LC.Pays_Client, LC.Ville_Client);
            }
        }

        private void txtRechercheClient_Enter(object sender, EventArgs e)
        {
           if(txtRechercheClient.Text == "Recherche")
            {
                txtRechercheClient.Text = "";
                txtRechercheClient.ForeColor = Color.Black;
            }
        }

        private void txtRechercheClient_Leave(object sender, EventArgs e)
        {
            if (txtRechercheClient.Text == "")
            {
                txtRechercheClient.Text = "Recherche";
                txtRechercheClient.ForeColor = Color.Silver;
            }
        }

        private void dvgclient_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //Quitter le formulaire quand le le client clicker deux fois
            this.Close();
        }
    }
}
