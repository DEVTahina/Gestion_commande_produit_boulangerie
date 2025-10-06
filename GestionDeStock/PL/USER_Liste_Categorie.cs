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
using Microsoft.Office.Interop.Excel;
using Microsoft.Reporting.WinForms;

namespace GestionDeStock.PL
{
    public partial class USER_Liste_Categorie : UserControl
    {
        private static USER_Liste_Categorie usercategorie;
        private GESTION_DE_STOCKEntities db;

        //Créer un instance pour le usercontrole
        public static USER_Liste_Categorie Instance
        {
            get
            {
                if (usercategorie == null)
                {
                    usercategorie = new USER_Liste_Categorie();
                }
                return usercategorie;
            }
        }
        public USER_Liste_Categorie()
        {
            InitializeComponent();
            db = new GESTION_DE_STOCKEntities();
           
        }

        //Fonction surcharge les données des catégorie dans le dataGridViews
        public void remplirdatagrid()
        {
            db = new GESTION_DE_STOCKEntities();
            dvgcategorie.Rows.Clear();
            foreach(var Cat in db.Categories)
            {
                dvgcategorie.Rows.Add(false, Cat.ID_CATEGORIE, Cat.Nom_Categorie);
            }
        }

         
        //Vérifier combien de ligne est sélectionner
        public string SelectVerifyCategorie()
        {
            int NombreLigneSelect = 0;
            for (int i = 0; i < dvgcategorie.Rows.Count; i++)
            {
                if ((bool)dvgcategorie.Rows[i].Cells[0].Value == true)
                {
                    NombreLigneSelect++;//incrémente la valeur de nombre de ligne sélectionnée
                }
            }

            if (NombreLigneSelect == 0)
            {
                return "Sélectionner un catégorie";
            }
            if (NombreLigneSelect > 1)
            {
                return "Sélectionner seulement 1 catégorie";
            }

            return null;
        }



        private void USER_Liste_Categorie_Load(object sender, EventArgs e)
        {
            remplirdatagrid();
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

        private void btnAjoutecategorie_Click(object sender, EventArgs e)
        {
            PL.FRM_Ajoute_Modifier_Categorie frmCat= new FRM_Ajoute_Modifier_Categorie(this);
            frmCat.ShowDialog();
        }

        private void dvgcategorie_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            PL.FRM_Ajoute_Modifier_Categorie frmCat = new FRM_Ajoute_Modifier_Categorie(this);
            if (dvgcategorie.Columns[e.ColumnIndex].Name =="Modifier") // si j'ai click sur button modifier
            {
                //ID de catégorie
                frmCat.idcategorie = (int)dvgcategorie.Rows[e.RowIndex].Cells[1].Value;
                //Afficher Nom de catégorie dans formulaire pour modifie
                frmCat.lbTitreCategorie.Text = "Modifier Catégorie";
                frmCat.txtNomCategorie.Text = dvgcategorie.Rows[e.RowIndex].Cells[2].Value.ToString();//e.rowIndex c'est l'index de ligne 
                frmCat.ShowDialog();
            }

            if (dvgcategorie.Columns[e.ColumnIndex].Name == "Supprimer")//si j'ai click sur le bouton supprimer
            {
                BL.CLS_Categorie clscat = new BL.CLS_Categorie();
                DialogResult DR = MessageBox.Show("Voulez-vous vraiment supprimé Catégorie ", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (DR == DialogResult.Yes)
                {
                    //Vérifier si il y a des produit dans cette catégorie
                    int idCat = (int)dvgcategorie.Rows[e.RowIndex].Cells[1].Value;
                    int P = db.Produits.Count(p=>p.ID_CATEGORIE == idCat);// count = combien de produit dans le catégorie
                    if(P == 0)//Aucun produit dans cette catégorie
                    {
                        clscat.Supprimer_Categorie(idCat);
                        MessageBox.Show("Catégorie supprimer avec succès", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        remplirdatagrid();
                    }
                    else
                    {
                        //Il y a produit dans cette catégorie
                        DialogResult PDP = MessageBox.Show("Il y a " + P + " produits dans cette catégorie voulez-vous vraiment supprimer", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if(PDP == DialogResult.Yes)
                        {
                            clscat.Supprimer_Categorie(idCat);
                            MessageBox.Show("Catégorie supprimer avec succès", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            remplirdatagrid();
                        }
                        else
                        {
                            MessageBox.Show("Suppression annulé", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Suppression annulé ", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            
        }

        private void txtRecherhe_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtRecherhe.Text.Trim();

            if (string.IsNullOrEmpty(searchText) || txtRecherhe.Text == "Recherche")
            {
                remplirdatagrid();
                return;
            }
            var maliste = db.Categories
               .Where(c =>
                    c.Nom_Categorie.Contains(searchText) ||
                    SqlFunctions.StringConvert((double)c.ID_CATEGORIE).Contains(searchText)
                ).ToList();
            dvgcategorie.Rows.Clear();
            foreach (var c in maliste)
            {
                dvgcategorie.Rows.Add(false, c.ID_CATEGORIE, c.Nom_Categorie);
            }
        }

        private void btnImprimerTout_Click(object sender, EventArgs e)
        {
            RAP.FRM_RAPPORT frmR = new RAP.FRM_RAPPORT();
            db = new GESTION_DE_STOCKEntities();
            try
            {
                //Liste Catégoirre de la base de données
                var listeCat = db.Categories.ToList();
                //Nombre de catégorie
                int NombreCat = db.Categories.Count();
                frmR.RPTAfficher.LocalReport.ReportEmbeddedResource = "GestionDeStock.RAP.RPT_LISTES_CATEGORIE.rdlc";
                frmR.RPTAfficher.LocalReport.DataSources.Add(new ReportDataSource( "databasecategorie", listeCat));
                //Date de systéme
                ReportParameter date = new ReportParameter("Date", DateTime.Now.ToString());
                //Nombre de catégorie
                ReportParameter NbC = new ReportParameter("NBCategorie", NombreCat.ToString());
                frmR.RPTAfficher.LocalReport.SetParameters(new ReportParameter[] {date, NbC});
                frmR.RPTAfficher.RefreshReport();
                frmR.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSauvgardeExcel_Click(object sender, EventArgs e)
        {
            db = new GESTION_DE_STOCKEntities();
            string NomCategorie = "";
            int idcategorie = 0;
            if(SelectVerifyCategorie() != null)
            {
                MessageBox.Show(SelectVerifyCategorie(), "Sélectionner", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                using (SaveFileDialog SFD = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", ValidateNames = true })
                {
                    if (SFD.ShowDialog() == DialogResult.OK)
                    {
                        //Exporter le dataGridViews vers Excel
                        Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                        Workbook wb = app.Workbooks.Add(XlSheetType.xlWorksheet);
                        Worksheet ws = (Worksheet)app.ActiveSheet;
                        app.Visible = true;

                        //Nom de catégorie et ID catégorie
                        for(int i = 0; i <dvgcategorie.Rows.Count; i++)
                        {
                            if ((bool)dvgcategorie.Rows[i].Cells[0].Value == true)
                            {
                                NomCategorie = dvgcategorie.Rows [i].Cells[2].Value.ToString();
                                idcategorie = (int)dvgcategorie.Rows[i].Cells [1].Value;
                            }
                        }

                        //Ecrire Nom de catégorie dans ficier Execel
                        ws.Range["A1:D1"].Merge();
                        ws.Range["A1:D1"].Value = NomCategorie;
                        //Ajouter cells de produit
                        ws.Cells[2, 1] = "ID Produit";
                        ws.Cells[2, 2] = "Nom Produit";
                        ws.Cells[2, 3] = "Quantité";
                        ws.Cells[2, 4] = "Prix";

                        //Liste produit dans cette catégorie
                        var listeProduit = db.Produits.Where(p => p.ID_CATEGORIE == idcategorie).ToList();
                        int j = 3;
                        foreach(var LP in listeProduit)
                        {
                            ws.Cells[3, 1] = LP.ID_CATEGORIE;
                            ws.Cells[3, 2] = LP.Nom_Produit;
                            ws.Cells[3, 3] = LP.Quantite_Produit;
                            ws.Cells[3, 4] = LP.Prix_Produit;
                            j++;
                        }
                        //Style de fichier excel
                        //Produit
                        ws.Range["A2:D2"].Interior.Color = Color.Teal;
                        ws.Range["A2:D2"].Font.Color = Color.White;
                        ws.Range["A2:D2"].Font.Size = 15;

                        //Catégorie
                        ws.Range["A1:D1"].Interior.Color = Color.DarkGreen;
                        ws.Range["A1:D1"].Font.Color = Color.White;
                        ws.Range["A1:D1"].Font.Size = 15;

                        //Centre text
                        ws.Range["A:D"].HorizontalAlignment = XlHAlign.xlHAlignCenter;
                        ws.Range["A2:D2"].ColumnWidth = 16;
                        //Sauvgarder le fichier Excel
                        wb.SaveAs(SFD.FileNames, XlFileFormat.xlWorkbookDefault, Type.Missing, Type.Missing, true, false); // sauvgarder le fichier excel
                        MessageBox.Show("Fichier Excel sauvgarder avec succès", "Sauvgarde Excel", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        app.Quit();

                    }
                }
            }
                
        }
    }
}
