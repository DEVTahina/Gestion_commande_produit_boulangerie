using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace GestionDeStock.PL
{
    public partial class FRM_Ajoute_Modifier_Produit : Form
    {
        private GESTION_DE_STOCKEntities db;
        private UserControl userProduit;
        public FRM_Ajoute_Modifier_Produit(UserControl userP)
        {
            InitializeComponent();
            db = new GESTION_DE_STOCKEntities();
            this.userProduit = userP;
            //Afficher les catégorie du produit dans le comboBox
            combocategorie.DataSource = db.Categories.ToList();
            //Pour afficher deulement les nom du catégorie
            combocategorie.DisplayMember = "Nom_Categorie"; //Afficher les Nom de catégorie
            combocategorie.ValueMember = "ID_CATEGORIE";
        }

        private void USER_Ajoute_Modifier_Produit_Load(object sender, EventArgs e)
        {

        }
        //Fonction pour actualiser la formulaire du produit
        public void viderFormulaire()
        {
            txtNomProduit.Text = "Nom Produit"; txtNomProduit.ForeColor = Color.Silver;
            txtQuantite.Text = "Quantité"; txtQuantite.ForeColor = Color.Silver;
            txtPrix.Text = "Prix"; txtPrix.ForeColor = Color.Silver;
            combocategorie.Text = "";
            pitBoxImage.Image = null;
        }
        // Fonction pour Vérifier le champ obligatoire du formulaire du produit
        public string testObligatoire()
        {
            if(txtNomProduit.Text == "Nom Produit" || txtNomProduit.Text =="" )
            {
                return "Entrer le nom du Produit";
            }
            if(txtQuantite.Text == "Quantité" || txtQuantite.Text == "")
            {
                return "Entrer la quantité du Produit";
            }
            if(txtPrix.Text == "Prix" || txtPrix.Text == "")
            {
                return "Entrer un prix du Produit";
            }

            if(combocategorie.Text == "")
            {
                return "Sélectionner un catégorie du produit";
            }
            if(pitBoxImage.Image == null)
            {
                return "Entrer l' image du produit";
            }
            return null;
        }
        private void btnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNomProduit_Enter(object sender, EventArgs e)
        {
            if (txtNomProduit.Text == "Nom Produit")
            {
                txtNomProduit.Text = "";
                txtNomProduit.ForeColor = Color.WhiteSmoke;

            }
        }

        private void txtNomProduit_Leave(object sender, EventArgs e)
        {
            if (txtNomProduit.Text == "")
            {
                txtNomProduit.Text = "Nom Produit";
                txtNomProduit.ForeColor = Color.Silver;

            }
        }
        private void txtQuantite_Enter(object sender, EventArgs e)
        {
            if (txtQuantite.Text == "Quantité")
            {
                txtQuantite.Text = "";
                txtQuantite.ForeColor = Color.WhiteSmoke;
            }
        }

        private void txtQuantite_Leave(object sender, EventArgs e)
        {
            if (txtQuantite.Text == "")
            {
                txtQuantite.Text = "Quantité";
                txtQuantite.ForeColor = Color.Silver;
            }
        }


        private void txtPrix_Enter(object sender, EventArgs e)
        {
            if( txtPrix.Text == "Prix")
            {
                txtPrix.Text = "";
                txtPrix.ForeColor = Color.WhiteSmoke;
            }
        }

        private void txtPrix_Leave(object sender, EventArgs e)
        {
            if(txtPrix.Text == "")
            {
                txtPrix.Text = "Prix";
                txtPrix.ForeColor = Color.Silver;
            }
        }

  

        private void txtPrix_KeyPress(object sender, KeyPressEventArgs e)
        {
            //TextBox numeric
            if (e.KeyChar < 48 || e.KeyChar > 57)//code ASCI des numéro
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
        }

        private void txtQuantite_KeyPress(object sender, KeyPressEventArgs e)
        {
            //TextBox numeric
            if (e.KeyChar < 48 || e.KeyChar > 57)//code ASCI des numéro
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
        }

        private void btnDownloadImage_Click(object sender, EventArgs e)
        {
            //Affichier fichier Image
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "|*.JPG;*PNG;*.GIF;*.BMP"; //Pour afficher seulement les images
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                pitBoxImage.Image = Image.FromFile(ofd.FileName);

            }
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            //Vider Formulaire
            viderFormulaire();
        }
        public int IDSelect;
        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if(testObligatoire() !=null)
            {
                MessageBox.Show(testObligatoire(), "Obligatoire", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(lbTitreFormProduit.Text == "Ajouter Produit")
                {
                    BL.CLS_Produit clproduit = new BL.CLS_Produit();
                    //Convertir image en format byte
                    //Ajouter system.IO
                    MemoryStream MR = new MemoryStream();
                    pitBoxImage.Image.Save(MR, pitBoxImage.Image.RawFormat);
                    byte[] byteimageP = MR.ToArray();//Convertir image on format byte
                    
                    if(clproduit.Ajouter_Produit(txtNomProduit.Text, int.Parse(txtQuantite.Text), txtPrix.Text, byteimageP, Convert.ToInt32(combocategorie.SelectedValue)) == true )
                    {
                        MessageBox.Show("Produit ajouter avec succés ", "Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                       (userProduit as USER_Liste_Produits).ActualisedatagridProduit();
                       //(userProduit as USER_Liste_Dashboard).AfficherDonneesDashboard();
                        viderFormulaire();
                    }
                    else
                    {
                        MessageBox.Show("Produit déjà existe", "Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                }
                else
                {
                    BL.CLS_Produit clproduit = new BL.CLS_Produit();
                    MemoryStream MR = new MemoryStream();
                    pitBoxImage.Image.Save(MR, pitBoxImage.Image.RawFormat);
                    byte[] byteimageP = MR.ToArray();//Convertir image on format byte

                    DialogResult dr = MessageBox.Show("Voulez vous vraiment modifier le produit N° : " + IDSelect, "Modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr == DialogResult.Yes)
                    {
                        clproduit.Modifier_Produit(IDSelect, txtNomProduit.Text, int.Parse(txtQuantite.Text), txtPrix.Text, byteimageP, Convert.ToInt32(combocategorie.SelectedValue));
                        //Pour actualiser datagrid client
                        (userProduit as USER_Liste_Produits).ActualisedatagridProduit();
                        MessageBox.Show("Produit modifier avec succés ", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        this.Close();

                    }
                    else
                    {
                        MessageBox.Show("Modification est annulé", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

      
    }
}
