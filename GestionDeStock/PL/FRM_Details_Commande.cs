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
using GestionDeStock.BL;
using Microsoft.Reporting.WinForms;

namespace GestionDeStock.PL
{
    public partial class FRM_Details_Commande : Form
    {
         private GESTION_DE_STOCKEntities db;
        private UserControl userCommande;
        public FRM_Details_Commande(UserControl user)
        {
            InitializeComponent();
            db =new GESTION_DE_STOCKEntities();
           userCommande = user;
        }

        private void FRM_Details_Commande_Load(object sender, EventArgs e)
        {
            RemplirdvgProduit();
        }
        //Fonction Remplir datagrid de détail commande 
        public void RemplirdvgDetaiCommande()
        {
            //Calculer total ht, tva, total, ttc
            float TotalHT = 0, TVA =0, TotalTTC =0;
            if(txtTVA.Text !="")
            {
                TVA = float.Parse(txtTVA.Text);
            }
           
            dvgDetailCommande.Rows.Clear();
            foreach(var DC in BL.D_Commande.listeDetail)
            {
                dvgDetailCommande.Rows.Add(DC.id, DC.Nom, DC.Quantite, DC.Prix, DC.Remise, DC.Total);
                TotalHT = TotalHT + float.Parse(DC.Total);
            }
            txtTotalHT.Text = TotalHT.ToString();
            //Calculer Total ttc
            TotalTTC = (TotalHT + (TotalHT * TVA / 100));

            //Afficher Total ttc dans textbox txtttc
            txtTotalTTC.Text = TotalTTC.ToString();
        }

        //Fonction Remplir datagrid de produit
        public void RemplirdvgProduit()
        {
            db = new GESTION_DE_STOCKEntities();
            dvgproduit.Rows.Clear();
            foreach (var p in db.Produits)
            {
                dvgproduit.Rows.Add(p.ID_Produit, p.Nom_Produit, p.Quantite_Produit, p.Prix_Produit);
            }
            coloreeproduitmaquante();

            //Vider le formulaire sélectionné
            dvgproduit.ClearSelection();
        }

        //Fonction pour colorer le produits insuffissante 
        public void coloreeproduitmaquante()
        {
            //Coloration Stock en rouge
            for (int i = 0; i < dvgproduit.Rows.Count; i++)
            {
                if ((int)dvgproduit.Rows[i].Cells[2].Value == 0)
                {
                    dvgproduit.Rows[i].Cells[2].Style.BackColor = Color.Red;
                    dvgproduit.Rows[i].Cells[2].Style.SelectionBackColor = Color.Red;
                }
                else if ((int)dvgproduit.Rows[i].Cells[2].Value <= 10)
                {
                    dvgproduit.Rows[i].Cells[2].Style.BackColor = Color.Coral;
                    dvgproduit.Rows[i].Cells[2].Style.SelectionBackColor = Color.Coral;
                }
                else
                {
                    dvgproduit.Rows[i].Cells[2].Style.BackColor = Color.LightGreen;
                    dvgproduit.Rows[i].Cells[2].Style.SelectionBackColor = Color.LightGreen;

                }
                dvgproduit.Rows[i].Cells[0].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dvgproduit.Rows[i].Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dvgproduit.Rows[i].Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
        private void btnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
            BL.D_Commande.listeDetail.Clear();
        }

        private void txtRecherhe_Enter(object sender, EventArgs e)
        {
            if(txtRecherhe.Text == "Recherche")
            {
                txtRecherhe.Text = "";
                txtRecherhe.ForeColor = Color.White;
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
                RemplirdvgProduit();
                return;
            }
            var listerecherche = db.Produits
                .Where(p =>
                    p.Nom_Produit.Contains(searchText) ||
                    p.Prix_Produit.Contains(searchText) ||
                    SqlFunctions.StringConvert((double)p.Quantite_Produit).Contains(searchText) ||
                    SqlFunctions.StringConvert((double)p.ID_Produit).Contains(searchText)

                ).ToList();

            dvgproduit.Rows.Clear();
            Categorie Cat = new Categorie();
            foreach (var P in listerecherche)
            {
                Cat = db.Categories.SingleOrDefault(c => c.ID_CATEGORIE == P.ID_CATEGORIE);
                dvgproduit.Rows.Add(
                    P.ID_Produit,
                    P.Nom_Produit,
                    P.Quantite_Produit,
                    P.Prix_Produit
                );
            }
            coloreeproduitmaquante();
            dvgproduit.ClearSelection();
        }

        private void btnListeClient_Click(object sender, EventArgs e)
        {
            PL.frm_Client_Commande frmC = new frm_Client_Commande();
            frmC.ShowDialog();

            //Afficher les information de client
            IDCLIENT = (int)frmC.dvgclient.CurrentRow.Cells[0].Value;
            txtNom.Text= frmC.dvgclient.CurrentRow.Cells[1].Value.ToString();
            txtPrenom.Text = frmC.dvgclient.CurrentRow.Cells[2].Value.ToString();
            txtTelephone.Text = frmC.dvgclient.CurrentRow.Cells[3].Value.ToString();
            txtEmail.Text = frmC.dvgclient.CurrentRow.Cells[4].Value.ToString();
            txtPays.Text = frmC.dvgclient.CurrentRow.Cells[5].Value.ToString();
            txtVille.Text = frmC.dvgclient.CurrentRow.Cells[6].Value.ToString();
        }

        private void dvgproduit_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            FRM_Produit_Commande frmPC = new FRM_Produit_Commande(this);
            // si le stock vide 
            if ((int)dvgproduit.CurrentRow.Cells[2].Value == 0)
            {
                MessageBox.Show("Stock vide", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Error );
            }
            else
            {
                //Afficher information de produit
                frmPC.lbIDProduit.Text = dvgproduit.CurrentRow.Cells[0].Value.ToString();
                frmPC.lbNom.Text = dvgproduit.CurrentRow.Cells[1].Value.ToString();
                frmPC.lbStock.Text = dvgproduit.CurrentRow.Cells[2].Value.ToString();
                frmPC.lbPrix.Text = dvgproduit.CurrentRow.Cells[3].Value.ToString();
                frmPC.txttotal.Text = dvgproduit.CurrentRow.Cells[3].Value.ToString();
                frmPC.ShowDialog();
            }
            
        }

        private void modifierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_Produit_Commande frmPC= new FRM_Produit_Commande(this);
            Produit PR = new Produit();
            if(dvgDetailCommande.CurrentRow !=null)
            {
                frmPC.grpproduit.Text = "Modifier Vendre";

                //Afficher information de produit modifier
                frmPC.lbIDProduit.Text = dvgDetailCommande.CurrentRow.Cells[0].Value.ToString();
                frmPC.lbNom.Text = dvgDetailCommande.CurrentRow.Cells[1].Value.ToString();

                //Importer Stock de produit
                int IDP = int.Parse(dvgDetailCommande.CurrentRow.Cells[0].Value.ToString());
                PR = db.Produits.Single(s=>s.ID_Produit == IDP);
                frmPC.lbStock.Text = PR.Quantite_Produit.ToString();

                frmPC.lbPrix.Text = dvgDetailCommande.CurrentRow.Cells[3].Value.ToString();
                frmPC.txtquantite.Text = dvgDetailCommande.CurrentRow.Cells[2].Value.ToString();
                frmPC.txtRemise.Text = dvgDetailCommande.CurrentRow.Cells[4].Value.ToString();
                frmPC.ShowDialog();
            }
        }

        private void supprimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(dvgDetailCommande.CurrentRow !=null)
            {
                DialogResult DR = MessageBox.Show("Voulez-vous vraiment Supprimer cette commande", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(DR == DialogResult.Yes)
                {
                    //Supprimer produit commande dans la liste
                    int index =  BL.D_Commande.listeDetail.FindIndex(s=> s.id == int.Parse(dvgDetailCommande.CurrentRow.Cells[0].Value.ToString()));
                    BL.D_Commande.listeDetail.RemoveAt(index);

                    //Actualiser datagird
                    RemplirdvgDetaiCommande();
                    MessageBox.Show("Suppression Succès", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Suppression Annulé", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void txtTVA_TextChanged(object sender, EventArgs e)
        {
           
                RemplirdvgDetaiCommande();
            
           
        }
        //ID Client
        public int IDCLIENT;
        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            BL.CLS_Commande_DetailCommande clscommande = new BL.CLS_Commande_DetailCommande();
            if(dvgDetailCommande.Rows.Count == 0) // si datagrid est vide 
            {
                MessageBox.Show("Ajouter des produits", "Enregistrer", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(txtNom.Text =="")
                {
                    MessageBox.Show("Ajouter un Client", "Client", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    //Enregistrer Commande
                    clscommande.Ajouter_Commande(dateCommande.Value, IDCLIENT, txtTotalHT.Text, txtTVA.Text, txtTotalTTC.Text);

                    //Enregistrer liste Detail commande dans basse de donné
                    foreach(var LD in BL.D_Commande.listeDetail)
                    {
                        clscommande.Ajouter_Detail(LD.id, LD.Nom, LD.Quantite, LD.Prix, LD.Remise, LD.Total);
                    }
                    (userCommande as USER_Liste_Commande).remplirDataCommande();
                    //Vider liste
                    BL.D_Commande.listeDetail.Clear();

                    //Quitter form
                    Close();
                    MessageBox.Show("Commande Ajouter avec succès","Commande", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                    DialogResult DR = MessageBox.Show("Voulez-vous imprimer la facture N° 10", "Facturation", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    if (DR == DialogResult.OK)
                    {

                        // ========== Impression ==========
                        RAP.FRM_RAPPORT frmrap = new RAP.FRM_RAPPORT();
                        try {
                            var Commande = db.Commandes.Single(s => s.ID_Commande == clscommande.idCommande);
                            var ClientCommande = db.Clients.Single(s => s.ID_Client == Commande.ID_Client);
                            var listedetail = db.Details_Commande.Where(s => s.ID_Commande == clscommande.idCommande).ToList();

                            frmrap.RPTAfficher.LocalReport.ReportEmbeddedResource = "GestionDeStock.RAP.RPT_Commande.rdlc";
                            frmrap.RPTAfficher.LocalReport.DataSources.Clear();
                            frmrap.RPTAfficher.LocalReport.DataSources.Add(new ReportDataSource("DataCommande", listedetail));

                            // Paramètres client
                            ReportParameter NomPrenom = new ReportParameter("NomPrenomClient", ClientCommande.Nom_Client + " " + ClientCommande.Prenom_Client);
                            ReportParameter Adresse = new ReportParameter("AdressC", ClientCommande.Adresse_Client);
                            ReportParameter telephone = new ReportParameter("TelephoneC", ClientCommande.Telephone_Client);
                            ReportParameter email = new ReportParameter("EmailC", ClientCommande.Email_Client);

                            // Paramètres commande
                            ReportParameter NumeroCommande = new ReportParameter("IDCommande", Commande.ID_Commande.ToString());
                            ReportParameter DateCommande = new ReportParameter("DateCommande", Commande.DATE_Commande.ToString());
                            ReportParameter totalht = new ReportParameter("Totalht", Commande.Total_HT);
                            ReportParameter tva = new ReportParameter("tva", Commande.TVA);
                            ReportParameter totalttc = new ReportParameter("Totalttc", Commande.Total_TTC);

                            frmrap.RPTAfficher.LocalReport.SetParameters(new ReportParameter[] {
                                NomPrenom, Adresse, telephone, email,
                                NumeroCommande, DateCommande, totalht, tva, totalttc
                            });

                            frmrap.RPTAfficher.Refresh();
                            frmrap.ShowDialog();
                        

                            // Fermer le formulaire après tout
                            this.Close();

                        }catch (Exception ex)
                        
                            {
                                MessageBox.Show(ex.Message);
                            }
                        } 
                        else
                        {
                            MessageBox.Show("Impression facture annulé","Facture", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                }
            }
        }
    }
}
