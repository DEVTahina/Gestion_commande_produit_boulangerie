using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionDeStock.PL
{
    public partial class FRM_Ajoute_Modifier_Categorie : Form
    {
        private UserControl userCat;
        public FRM_Ajoute_Modifier_Categorie(UserControl userCat)
        {
            InitializeComponent();
            this.userCat = userCat;
        }

        private void txtNomCategorie_Enter(object sender, EventArgs e)
        {
            if(txtNomCategorie.Text  == "Nom de Catégorie")
            {
                txtNomCategorie.Text = "";
                txtNomCategorie.ForeColor = Color.WhiteSmoke;
            }
        }

        private void txtNomCategorie_Leave(object sender, EventArgs e)
        {
            if (txtNomCategorie.Text == "")
            {
                txtNomCategorie.Text = "Nom de Catégorie";
                txtNomCategorie.ForeColor = Color.Silver;
            }
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public int idcategorie;
        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            BL.CLS_Categorie clsCat = new BL.CLS_Categorie();
            if(txtNomCategorie.Text == "" || txtNomCategorie.Text == "Nom de Catégorie")
            {
                MessageBox.Show("Entrer le Nom de catégorie", "Ajouter catégorie", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(lbTitreCategorie.Text == "Ajouter Catégorie")
                {
                    if(clsCat.Ajouter_Categorie(txtNomCategorie.Text) == false)
                    {
                        MessageBox.Show("Catégorie déjà existe", "Ajouter catégorie", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Catégorie ajouter avec succés ", "Ajouter catégorie", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        (userCat as USER_Liste_Categorie).remplirdatagrid();
                    }
                }
                if(lbTitreCategorie.Text == "Modifier Catégorie")
                {
                    
                    DialogResult DR = MessageBox.Show("Voulez-vous vraiment modifier ", "Modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if(DR == DialogResult.Yes)
                    {
                        clsCat.Modifier_Categorie(idcategorie, txtNomCategorie.Text);
                        MessageBox.Show("Catégorie modifier avec succés", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        //Actualiser datagrid
                        (userCat as USER_Liste_Categorie).remplirdatagrid();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Modication annulé", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.Close();
                    }
                   
                }
            }
        }
    }
}
