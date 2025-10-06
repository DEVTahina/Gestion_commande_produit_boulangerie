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
    public partial class FRM_Connexion : Form
    {
        private GESTION_DE_STOCKEntities db;
        private Form frmmenu;
        //classe connexion
        BL.CLS_Connexion C = new BL.CLS_Connexion();
        public FRM_Connexion(Form Menu)
        {
            InitializeComponent();
            db = new GESTION_DE_STOCKEntities();
            this.frmmenu = Menu;
        }
        //Pour vérifier les champ obligatoire
         string  testObligatoire()
        {
            if(txtNom.Text =="" || txtNom.Text == "Nom d'utilisateur")//Si le nom d'utilisateur est vide ou le text du champ
            {
                return "Entrer votre Nom";
            }

            if(txtModepasse.Text =="" || txtModepasse.Text == "Mot de passe")
            {
                return "Entrer votre Mot de passe";
            }

            //Si l'utilisateur est entrer son nom et son mot de apasse

            return null;
        }
        private void txtNom_Enter(object sender, EventArgs e)
        {
            if(txtNom.Text == "Nom d'utilisateur")
            {
                txtNom.Text = "";
                txtNom.ForeColor = Color.WhiteSmoke;
            }
        }

        private void btnquitter_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void txtModepasse_Enter(object sender, EventArgs e)
        {
            if (txtModepasse.Text == "Mot de passe")
            {
                txtModepasse.Text = "";
                txtModepasse.UseSystemPasswordChar = false;
                txtModepasse.PasswordChar = '*';
                txtModepasse.ForeColor = Color.WhiteSmoke;
            }
        }

        private void txtNom_Leave(object sender, EventArgs e)
        {
            if(txtNom.Text == "")
            {
                txtNom.Text = "Nom d'utilisateur";
                txtNom.ForeColor = Color.Silver;
            }
        }

        private void txtModepasse_Leave(object sender, EventArgs e)
        {
            if(txtModepasse.Text == "")
            {
                txtModepasse.Text = "Mot de passe";
                txtModepasse.UseSystemPasswordChar = true;
                txtModepasse.ForeColor = Color.Silver;
            }
        }

        private void btnconnexion_Click(object sender, EventArgs e)
        {
            if(testObligatoire() == null)
            {
                if(C.connexionValide(db, txtNom.Text, txtModepasse.Text) == true)
                {
                    MessageBox.Show("Connexion établie", "Connexion", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    (frmmenu as FRM_Menu).activerForm();
                    (frmmenu as FRM_Menu).openDashboard();
                    this.Close();
                }
                else//false n'existe pas
                {
                    MessageBox.Show("Connexion a échoué", "Connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show(testObligatoire(), "Obligatoire", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ckBoxvoirmodepasse_CheckedChanged(object sender, EventArgs e)
        {
            txtModepasse.PasswordChar = ckBoxvoirmodepasse.Checked ? '\0' : '*';
        }
    }
}
