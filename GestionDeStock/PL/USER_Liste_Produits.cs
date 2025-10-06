using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.SqlServer;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.Reporting.WinForms;

namespace GestionDeStock.PL
{
    public partial class USER_Liste_Produits : UserControl
    {
        private static USER_Liste_Produits Userproduit;
        private GESTION_DE_STOCKEntities db;
        //Créer un instance pour le usercontrole
        public static USER_Liste_Produits Instance
        {
            get
            {
                if (Userproduit == null)
                {
                    Userproduit = new USER_Liste_Produits();
                }
                return Userproduit;
            }
        }
        public USER_Liste_Produits()
        {
            InitializeComponent();

        }
        private void USER_Liste_Produits_Load(object sender, EventArgs e)
        {
            ActualisedatagridProduit();
        }


        //Ajouter dans le dataGirViews

        public void ActualisedatagridProduit()
        {
            db = new GESTION_DE_STOCKEntities();
            dvgproduit.Rows.Clear();//Vider datagridViews

            //Pour afficher le Nom de catégorie a partie de idCategorie
            Categorie Cat = new Categorie();
            foreach (var P in db.Produits)
            {
                Cat = db.Categories.SingleOrDefault(c => c.ID_CATEGORIE == P.ID_CATEGORIE);//Sil IDCatégorie dans le produit = IDCategorie dans le categorie
                if (Cat != null)
                {
                    //Ajouter les lignes  dans le datagrid
                    dvgproduit.Rows.Add(false, P.ID_Produit, P.Nom_Produit, P.Quantite_Produit, P.Prix_Produit, Cat.Nom_Categorie);
                }

            }
            colorerproduitinsuffisant();
            //Vider ligne selectionner
            dvgproduit.ClearSelection();
        }

        //Vérifier combien de ligne est sélectionner
        public string SelectVerifyProduit()
        {
            int NombreLigneSelect = 0;
            for (int i = 0; i < dvgproduit.Rows.Count; i++)
            {
                if ((bool)dvgproduit.Rows[i].Cells[0].Value == true)
                {
                    NombreLigneSelect++;//incrémente la valeur de nombre de ligne sélectionnée
                }
            }

            if (NombreLigneSelect == 0)
            {
                return "Sélectionner un produit";
            }
            if (NombreLigneSelect > 1)
            {
                return "Sélectionner seulement 1 produit";
            }

            return null;
        }

        private void txtRecherhe_Enter(object sender, EventArgs e)
        {
            if (txtRecherhe.Text == "Recherche")
            {
                txtRecherhe.Text = "";
                txtRecherhe.ForeColor = Color.Black;
            }
        }

        //Fonction pour colorer le produit insuffisant
        public void colorerproduitinsuffisant()
        {
            //Coloration Stock en rouge
            for (int i = 0; i < dvgproduit.Rows.Count; i++)
            {
                if ((int)dvgproduit.Rows[i].Cells[3].Value == 0)
                {
                    dvgproduit.Rows[i].Cells[3].Style.BackColor = Color.Red;
                }
                else if ((int)dvgproduit.Rows[i].Cells[3].Value <= 10)
                {
                    dvgproduit.Rows[i].Cells[3].Style.BackColor = Color.Coral;
                }
                else
                {
                    dvgproduit.Rows[i].Cells[3].Style.BackColor = Color.LightGreen;
                }

                dvgproduit.Rows[i].Cells[0].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dvgproduit.Rows[i].Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dvgproduit.Rows[i].Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

        }

        private void txtRecherhe_Leave(object sender, EventArgs e)
        {
            if (txtRecherhe.Text == "")
            {
                txtRecherhe.Text = "Recherche";
                txtRecherhe.ForeColor = Color.Gray;
            }
        }

        private void comborecherche_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtRecherhe.Enabled = true;
            txtRecherhe.Text = "";
        }

        private void btnAjouteproduit_Click(object sender, EventArgs e)
        {
            PL.FRM_Ajoute_Modifier_Produit frmproduit = new FRM_Ajoute_Modifier_Produit(this);
            frmproduit.ShowDialog();
        }

        private void btnModifierproduit_Click(object sender, EventArgs e)
        {
            Produit PR = new Produit();
            if (SelectVerifyProduit() != null)
            {
                MessageBox.Show(SelectVerifyProduit(), "Modification", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                PL.FRM_Ajoute_Modifier_Produit frmproduit = new FRM_Ajoute_Modifier_Produit(this);
                frmproduit.lbTitreFormProduit.Text = "Modifier produit";
                frmproduit.btnActualiser.Visible = false;

                for (int i = 0; i < dvgproduit.Rows.Count; i++)
                {
                    if ((bool)dvgproduit.Rows[i].Cells[0].Value == true)
                    {
                        int MYIDSELECT = (int)dvgproduit.Rows[i].Cells[1].Value;
                        PR = db.Produits.SingleOrDefault(p => p.ID_Produit == MYIDSELECT);//Vérifier si id de produit = id selectionner
                        if (PR != null)
                        {
                            frmproduit.combocategorie.Text = dvgproduit.Rows[i].Cells[5].Value.ToString();
                            frmproduit.txtNomProduit.Text = dvgproduit.Rows[i].Cells[2].Value.ToString();
                            frmproduit.txtQuantite.Text = dvgproduit.Rows[i].Cells[3].Value.ToString();
                            frmproduit.txtPrix.Text = dvgproduit.Rows[i].Cells[4].Value.ToString();
                            frmproduit.IDSelect = (int)dvgproduit.Rows[i].Cells[1].Value;
                            //Afficher image de produit à modier
                            MemoryStream MS = new MemoryStream(PR.Image_Produit);
                            frmproduit.pitBoxImage.Image = Image.FromStream(MS);
                        }
                    }
                }
                frmproduit.ShowDialog();
            }
        }

        private void btnaffichephoto_Click(object sender, EventArgs e)
        {
            Produit PR = new Produit();
            if (SelectVerifyProduit() != null)
            {
                MessageBox.Show(SelectVerifyProduit(), "Sélectionner", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                for (int i = 0; i < dvgproduit.Rows.Count; i++)
                {
                    if ((bool)dvgproduit.Rows[i].Cells[0].Value == true)//Si ligne sectionner
                    {
                        int MYIDSELECT = (int)dvgproduit.Rows[i].Cells[1].Value;
                        PR = db.Produits.SingleOrDefault(p => p.ID_Produit == MYIDSELECT);//Vérifier si id de produit = id selectionner
                        if (PR != null)
                        {
                            PL.FRM_Photo_Produit frmPhoto = new FRM_Photo_Produit();
                            MemoryStream MS = new MemoryStream(PR.Image_Produit);//Pour convertir image de produit paour afficher
                            frmPhoto.pictImage.Image = Image.FromStream(MS);
                            frmPhoto.lbnomproduit.Text = dvgproduit.Rows[i].Cells[2].Value.ToString();
                            frmPhoto.ShowDialog();
                        }
                    }
                }
            }
        }

        private void btnSupprimerproduit_Click(object sender, EventArgs e)
        {
            if (SelectVerifyProduit() == "Sélectionner un produit")//Vérifier si le produit est selectionner
            {
                MessageBox.Show(SelectVerifyProduit(), "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult DR = MessageBox.Show("Voulez vous vraiment supprimer", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (DR == DialogResult.Yes)
                {
                    //Verofoer combien de ligne selectionner
                    for (int i = 0; i < dvgproduit.Rows.Count; i++)
                    {
                        if ((bool)dvgproduit.Rows[i].Cells[0].Value == true)//Si le ligne cocher
                        {
                            BL.CLS_Produit clproduit = new BL.CLS_Produit();
                            int idselect = (int)dvgproduit.Rows[i].Cells[1].Value;
                            clproduit.Supprimer_Produit(idselect);
                        }
                    }
                    //Actualiser datagrid
                    ActualisedatagridProduit();
                    MessageBox.Show("Produit supprimer avec succès", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Suppression est annulé", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning); }

            }
        }

        private void txtRecherhe_TextChanged(object sender, EventArgs e)
        {
            db = new GESTION_DE_STOCKEntities();
            string searchText = txtRecherhe.Text.Trim();

            if (string.IsNullOrEmpty(searchText) || txtRecherhe.Text == "Recherche")
            {
                ActualisedatagridProduit();
                return;
            }
            var listerecherche = db.Produits
                .Where(p =>
                    p.Nom_Produit.Contains(searchText) ||
                    p.Prix_Produit.Contains(searchText) ||
                    SqlFunctions.StringConvert((double)p.Quantite_Produit).Contains(searchText)||
                    SqlFunctions.StringConvert((double)p.ID_Produit).Contains(searchText)

                ).ToList();

            dvgproduit.Rows.Clear();
            Categorie Cat = new Categorie();
            foreach (var P in listerecherche)
            {
                Cat = db.Categories.SingleOrDefault(c => c.ID_CATEGORIE == P.ID_CATEGORIE);
                dvgproduit.Rows.Add(
                    false,
                    P.ID_Produit,
                    P.Nom_Produit,
                    P.Quantite_Produit,
                    P.Prix_Produit,
                    Cat != null ? Cat.Nom_Categorie : string.Empty
                );
            }
            colorerproduitinsuffisant();
        }

        private void btnImprimmerSelect_Click(object sender, EventArgs e)
        {
            db =new GESTION_DE_STOCKEntities();
            int IDSelect = 0;
            string NomCategorie = null;
            RAP.FRM_RAPPORT frmrpt = new RAP.FRM_RAPPORT();
            Produit PR = new Produit();
            if(SelectVerifyProduit()!=null)
            {
                MessageBox.Show(SelectVerifyProduit(), "Imprimer Produit", MessageBoxButtons.OK, MessageBoxIcon.Error );//Vérifier si l'utilisateur cocher un produit
            }
            else
            {
                for(int i=0; i<dvgproduit.Rows.Count; i++)
                {
                    if ((bool)dvgproduit.Rows[i].Cells[0].Value == true) //Si ligne est cocher
                    {
                        IDSelect = (int)dvgproduit.Rows[i].Cells[1].Value;//ID de ligne selectionner
                        NomCategorie = dvgproduit.Rows[i].Cells[5].Value.ToString();//Nom du catégorie     
                    }
                }
                PR = db.Produits.SingleOrDefault(p=>p.ID_Produit == IDSelect);
                if(PR != null)//Si produit existe
                {
                    //Donner le rapporte
                    frmrpt.RPTAfficher.LocalReport.ReportEmbeddedResource = "GestionDeStock.RAP.RPT_Produit.rdlc"; //Chemein de rapporte
                    //Ajouter using microsoft.reporting.winform
                    ReportParameter PId = new ReportParameter("RPId", IDSelect.ToString());//ID Produit selectonner
                    ReportParameter Pcategorie = new ReportParameter("RPCategorie", NomCategorie ); // Nom catégorie
                    ReportParameter PNom = new ReportParameter("RPNom", PR.Nom_Produit); // Nom produit
                    ReportParameter Pquantite = new ReportParameter("RPQuantite", PR.Quantite_Produit.ToString()); // Quantité produit
                    ReportParameter Pprix = new ReportParameter("RPPrix", PR.Prix_Produit); // Prix produit

                    //Image de produit
                    string ImageString = Convert.ToBase64String(PR.Image_Produit);
                    ReportParameter PImage = new ReportParameter("RPImage", ImageString);  //Image dois vonvertie en string base64

                    //sauvgade les nouveau parametre dans le rapport
                    frmrpt.RPTAfficher.LocalReport.SetParameters(new ReportParameter[] {PId, Pcategorie, PNom, Pquantite, Pprix, Pprix, PImage });
                    frmrpt.RPTAfficher.RefreshReport();
                    frmrpt.ShowDialog();//Afficher le formulaire de rapport
                }
            }
        }

        private void btnImprimerTout_Click(object sender, EventArgs e)
        {
            RAP.FRM_RAPPORT frrpt = new RAP.FRM_RAPPORT();
            db = new GESTION_DE_STOCKEntities();

            try
            {
                var listeProduit = db.Produits.ToArray();//Liste des produits
                frrpt.RPTAfficher.LocalReport.ReportEmbeddedResource = "GestionDeStock.RAP.RPT_LISTES_PRODUITS.rdlc"; //Chemein de rapporte
                frrpt.RPTAfficher.LocalReport.DataSources.Add(new ReportDataSource("DATABASEPRODUIT", listeProduit));//liste de produits
                ReportParameter date = new ReportParameter("Date", DateTime.Now.ToString()); //date systeme
                frrpt.RPTAfficher.LocalReport.SetParameters(new ReportParameter[] { date });
                frrpt.RPTAfficher.RefreshReport();
                frrpt.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
           
        }

        private void btnSauvgardeExcel_Click(object sender, EventArgs e)
        {
            using(SaveFileDialog SFD = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", ValidateNames = true })
            {
                if(SFD.ShowDialog() == DialogResult.OK)
                {
                   //Exporter le dataGridViews vers Excel
                   Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                   Workbook wb=  app.Workbooks.Add(XlSheetType.xlWorksheet);
                   Worksheet ws = (Worksheet)app.ActiveSheet;
                   app.Visible = true;

                   //Ajouter les en-têtes de colonnes
                   ws.Cells[1, 1] = "ID Produit";
                   ws.Cells[1, 2] = "Nom Produit";
                   ws.Cells[1, 3] = "Quantité Produit";
                   ws.Cells[1, 4] = "Prix Produit";

                    //Ajouter liste des produits de base de donnée dans le fichier excel
                    var ListeProduit = db.Produits.ToList();
                    int i = 2;
                    foreach(var P in ListeProduit)
                    {
                        ws.Cells[i, 1] = P.ID_Produit;
                        ws.Cells[i, 2] = P.Nom_Produit;
                        ws.Cells[i, 3] = P.Quantite_Produit;
                        ws.Cells[i, 4] = P.Prix_Produit;
                        i++;
                    }

                    //Changer style de fichier excel
                    ws.Range["A1", "D1"].Interior.Color = Color.Teal;//Background color
                    ws.Range["A1", "D1"].Font.Color = Color.White;//text color
                    ws.Range["A1", "D1"].Font.Bold = true;//text bold
                    ws.Range["A1", "D1"].Font.Size = 15;//Size text

                    //Centre le text
                    ws.Range["A:D"].HorizontalAlignment = XlHAlign.xlHAlignCenter;
                    ws.Range["A1:D1"].ColumnWidth = 16;//change colonne change

                    //Sauvgarder le fichier Excel
                    wb.SaveAs(SFD.FileNames); // sauvgarder le fichier excel
                    MessageBox.Show("Fichier Excel sauvgarder avec succès", "Sauvgarde Excel", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    app.Quit();

                }
            }
        }
    }
}
