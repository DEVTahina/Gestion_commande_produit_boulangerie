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
    public partial class USER_Liste_Client : UserControl
    {
        private static USER_Liste_Client Userclient;
        private GESTION_DE_STOCKEntities db;
        //Créer un instance pour le usercontrole
        public static USER_Liste_Client Instance
        {
            get 
            { 
                 if (Userclient == null)
                {
                    Userclient = new USER_Liste_Client();
                }
                 return Userclient;
            }
        }
        public USER_Liste_Client()
        {
            InitializeComponent();
            db = new GESTION_DE_STOCKEntities();
        }

        //Ajouter dans le dataGirViews

        public void Actualisedatagrid()
        {
            db = new GESTION_DE_STOCKEntities();
            dvgclient.Rows.Clear();//Vider datagridViews
            foreach (var S in db.Clients)
            {
                //Ajouter les lignes  dans le datagrid
                dvgclient.Rows.Add(false, S.ID_Client, S.Nom_Client, S.Prenom_Client, S.Adresse_Client, S.Telephone_Client, S.Email_Client, S.Pays_Client, S.Ville_Client);
            }
        }

        //Vérifier combien de ligne est sélectionner
        public string SelectVerify()
        {
            int NombreLigneSelect = 0;
            for(int i = 0; i < dvgclient.Rows.Count; i++)
            {
                if ((bool)dvgclient.Rows[i].Cells[0].Value==true)
                {
                    NombreLigneSelect++;//incrémente la valeur de nombre de ligne sélectionnée
                }
            }

            if(NombreLigneSelect==0)
            {
                return "Sélectionner un client Que vous voulez modifier";
            }
            if(NombreLigneSelect>1)
            {
                return "Sélectionner seulement 1 client pour modifier";
            }

            return null;
        }
        private void txtRecherhe_Enter(object sender, EventArgs e)
        {
            if(txtRecherhe.Text == "Recherche")
            {
                txtRecherhe.Text = "";
                txtRecherhe.ForeColor = Color.Black;
            }
        }

        private void txtRecherhe_Leave(object sender, EventArgs e)
        {
            if(txtRecherhe.Text == "")
            {
                txtRecherhe.Text = "Recherche";
                txtRecherhe.ForeColor= Color.Gray;
            }
        }

        private void USER_Liste_Client_Load(object sender, EventArgs e)
        {
            Actualisedatagrid();
        }

        private void btnAjouteclient_Click(object sender, EventArgs e)
        {
            //Afficher le fomulaire de saisie client
            PL.FRM_Ajouter_Modifier_Client frmclient = new FRM_Ajouter_Modifier_Client(this);
            frmclient.ShowDialog();
        }

        public int IDselect;
        private void btnModifierClient_Click(object sender, EventArgs e)
        {
            PL.FRM_Ajouter_Modifier_Client frmclient = new FRM_Ajouter_Modifier_Client(this);
            if(SelectVerify()==null)
            {
               for(int i= 0; i<dvgclient.Rows.Count; i++)
                {
                    if ((bool)dvgclient.Rows[i].Cells[0].Value == true)//Si checkbox est cocher afficher l'information dans le formulaire client
                    {
                        frmclient.IDselect = (int)dvgclient.Rows[i].Cells[1].Value;
                        frmclient.txtNom.Text = dvgclient.Rows[i].Cells [2].Value.ToString();
                        frmclient.txtPrenom.Text = dvgclient.Rows[i].Cells[3].Value.ToString();
                        frmclient.txtAdresse.Text = dvgclient.Rows[i].Cells[4].Value.ToString();
                        frmclient.txtTelephone.Text = dvgclient.Rows[i].Cells[5].Value.ToString();
                        frmclient.txtEmail.Text = dvgclient.Rows[i].Cells[6].Value.ToString();
                        frmclient.txtPays.Text = dvgclient.Rows[i].Cells[7].Value.ToString();
                        frmclient.txtVille.Text = dvgclient.Rows[i].Cells[8].Value.ToString();
                    }
                }
                frmclient.lbTitreFormClient.Text = "Modifier Client";
                frmclient.btnActualiser.Visible = false;
                frmclient.ShowDialog();
            }
            else
            {
                MessageBox.Show(SelectVerify(), "Modification", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
        }

        private void btnSupprimerClient_Click(object sender, EventArgs e)
        {
            BL.CLS_Client clclient = new BL.CLS_Client();
            //Pour supprimer touts les client selectionner
            int select = 0;
            for(int i=0;i<dvgclient.Rows.Count;i++)
            {
                if ((bool)dvgclient.Rows[i].Cells[0].Value == true)
                {
                    select++;//combiend eclient est supprimé
                }
            }
            if(select == 0)
            {
                MessageBox.Show("Aucun client sélectionner", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult dr = MessageBox.Show("Voulez vous vraiment supprimer ", "Suppression",MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    //Pour suprimmer toutes les clients sélectionnnées

                    for (int i = 0; i < dvgclient.Rows.Count; i++)
                    {
                        if ((bool)dvgclient.Rows[i].Cells[0].Value == true)
                        {
                            clclient.Supprimer_Client(int.Parse(dvgclient.Rows[i].Cells[1].Value.ToString()));
                        }
                    }
                    Actualisedatagrid();
                    MessageBox.Show("Client supprimer avec succès", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Suppression est annulé","Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

        }

        private void comborecherch_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Activer le textBox recherche si j'ai choisi un champs
            txtRecherhe.Enabled = true;
            txtRecherhe.Text ="" ;//Vide le textBox de recherche
        }

        private void txtRecherhe_TextChanged(object sender, EventArgs e)
        {
            db = new GESTION_DE_STOCKEntities();
            string searchText = txtRecherhe.Text.Trim();

            if (string.IsNullOrEmpty(searchText) || txtRecherhe.Text == "Recherche")
            {
                Actualisedatagrid();
                return;
            }
            var listerecherche = db.Clients
                .Where(c =>
                    c.Nom_Client.Contains(searchText) ||
                    c.Prenom_Client.Contains(searchText) ||
                    c.Adresse_Client.Contains(searchText) ||
                    c.Telephone_Client.Contains(searchText) ||
                    c.Email_Client.Contains(searchText) ||
                    c.Ville_Client.Contains(searchText) ||
                    c.Pays_Client.Contains(searchText)  ||
                    SqlFunctions.StringConvert((double)c.ID_Client).Contains(searchText)

                ).ToList();

            dvgclient.Rows.Clear();
            //Ajouter listerecherche dans datagridviews client
            foreach (var l in listerecherche)
            {
                dvgclient.Rows.Add(false, l.ID_Client, l.Nom_Client, l.Prenom_Client, l.Adresse_Client, l.Telephone_Client, l.Email_Client, l.Pays_Client, l.Ville_Client);
            }
        }
    }
}


