using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;

namespace GestionDeStock.PL
{
    public partial class FRM_Ajouter_Modifier_Client : Form
    {
        private UserControl userclient;
        public FRM_Ajouter_Modifier_Client(UserControl userC)
        {
            InitializeComponent();
            this.userclient = userC;
        }

        //Fonxtion pour vide le champ de saisie de formaulaire du client
        public void Viderformulaire()
        {
            //Vider les champs de saisie
            txtNom.Text = "Nom du Client"; txtNom.ForeColor = Color.Silver;
            txtPrenom.Text = "Prénom du Client"; txtPrenom.ForeColor = Color.Silver;
            txtAdresse.Text = "Adresse Client"; txtAdresse.ForeColor = Color.Silver;
            txtTelephone.Text = "Téléphone Client"; txtTelephone.ForeColor = Color.Silver;
            txtEmail.Text = "Email Client"; txtEmail.ForeColor = Color.Silver;
            txtVille.Text = "Ville Client"; txtVille.ForeColor = Color.Silver;
            txtPays.Text = "Pays Client"; txtPays.ForeColor = Color.Silver;
        }
        //Les champs obligatoire
        public string testobligatoire()
        {
            if(txtNom.Text == "" || txtNom.Text == "Nom du Client")
            {
                return "Entrer le nom du client";
            }
            if(txtPrenom.Text == "" || txtPrenom.Text == "Prénom du Client")
            {
                return "Entrer le prénom du client";
            }
            if(txtAdresse.Text == "" || txtAdresse.Text == "Adresse Client")
            {
                return "Entrer l'adresse du client";
            }
            if(txtTelephone.Text == ""||  txtTelephone.Text == "Téléphone Client")
            {
                return "Entrer le numéro téléphone du client";
            }
            if(txtVille.Text =="" ||  txtVille.Text == "Ville Client")
            {
                return "Entrer la ville du client";
            }
            if (txtPays.Text == "" || txtPays.Text == "Pays Client")
            {
                return "Entrer la pays du client";
            }
            if(txtEmail.Text =="" || txtEmail.Text == "Email Client")
            {
                return null;
            }
            if(txtEmail.Text != "" || txtEmail.Text != "Email Client")
            {
                try
                {
                    new MailAddress(txtEmail.Text);//pour vérifier email s'il est valide ou pas
                }catch(Exception e)
                {
                    return "Email invalide " + e;
                }
            }
            
            
            return null;
        }
        private void btnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtNom_Enter(object sender, EventArgs e)
        {
            if(txtNom.Text == "Nom du Client")
            {
                txtNom.Text = "";
                txtNom.ForeColor = Color.WhiteSmoke;
            }
        }

        private void txtNom_Leave(object sender, EventArgs e)
        {
            if (txtNom.Text == "")
            {
                txtNom.Text = "Nom du Client";
                txtNom.ForeColor = Color.Silver;
            }
        }

        private void txtAdresse_Enter(object sender, EventArgs e)
        {
            if (txtAdresse.Text == "Adresse Client")
            {
                txtAdresse.Text = "";
                txtAdresse.ForeColor = Color.WhiteSmoke;
            }
        }

        private void txtAdresse_Leave(object sender, EventArgs e)
        {
            if (txtAdresse.Text == "")
            {
                txtAdresse.Text = "Adresse Client";
                txtAdresse.ForeColor = Color.Silver;
            }
        }

        private void txtPays_Enter(object sender, EventArgs e)
        {
            if(txtPays.Text == "Pays Client")
            {
                txtPays.Text = "";
                txtPays.ForeColor = Color.WhiteSmoke;
            }
        }

        private void txtPays_Leave(object sender, EventArgs e)
        {
            if(txtPays.Text == "")
            {
                txtPays.Text = "Pays Client";
                txtPays.ForeColor= Color.Silver;
            }
        }

        private void txtPrenom_Enter(object sender, EventArgs e)
        {
            if(txtPrenom.Text == "Prénom du Client")
            {
                txtPrenom.Text = "";
                txtPrenom.ForeColor = Color.WhiteSmoke;
            }
        }

        private void txtPrenom_Leave(object sender, EventArgs e)
        {
            if(txtPrenom.Text == "")
            {
                txtPrenom.Text = "Prénom du Client";
                txtPrenom.ForeColor = Color.Silver;
            }
        }

        private void txtTelephone_Enter(object sender, EventArgs e)
        {
            if(txtTelephone.Text == "Téléphone Client")
            {
                txtTelephone.Text = "";
                txtTelephone.ForeColor = Color.WhiteSmoke;
            }
        }

        private void txtTelephone_Leave(object sender, EventArgs e)
        {
            if (txtTelephone.Text == "")
            {
                txtTelephone.Text = "Téléphone Client";
                txtTelephone.ForeColor = Color.Silver;
            }
        }

        private void txtEmail_Enter(object sender, EventArgs e)
        {
            if(txtEmail.Text == "Email Client")
            {
                txtEmail.Text = "";
                txtEmail.ForeColor = Color.WhiteSmoke;  
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if(txtEmail.Text =="")
            {
                txtEmail.Text = "Email Client";
                txtEmail.ForeColor= Color.Silver;
            }
        }

        private void txtVille_Enter(object sender, EventArgs e)
        {
            if(txtVille.Text =="Ville Client")
            {
                txtVille.Text = "";
                txtVille.ForeColor = Color.WhiteSmoke;
            }
        }

        private void txtVille_Leave(object sender, EventArgs e)
        {
            if(txtVille.Text == "")
            {
                txtVille.Text = "Ville Client";
                txtVille.ForeColor = Color.Silver;
            }
        }

        private void txtTelephone_KeyPress(object sender, KeyPressEventArgs e)
        {
            //TextBox numeric
            if(e.KeyChar < 48 || e.KeyChar > 57)//code ASCI des numéro
            {
                e.Handled = true;
            }
            if(e.KeyChar == 8)
            {
                e.Handled= false;
            }
        }
        public int IDselect;
        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if(testobligatoire() != null)
            {
                MessageBox.Show(testobligatoire(), "Obligatoire", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(lbTitreFormClient.Text == "Ajouter Client")
                {
                    BL.CLS_Client clclient = new BL.CLS_Client();
                    if (clclient.Ajouter_Client(txtNom.Text, txtPrenom.Text, txtAdresse.Text, txtTelephone.Text, txtEmail.Text, txtPays.Text, txtVille.Text) == true)
                    {
                        MessageBox.Show("Client ajouter avec succés", "Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        (userclient as USER_Liste_Client).Actualisedatagrid();
                        //(userclient as USER_Liste_Dashboard).AfficherDonneesDashboard();
                        Viderformulaire();

                    }
                    else
                    {
                        MessageBox.Show("Nom et prénoms client déjà existant", "Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else// le lTitreFormClient 
                {
                    BL.CLS_Client clclient = new BL.CLS_Client();
                    DialogResult dr = MessageBox.Show("Voulez vous vraiment modifier le client N° : " + IDselect, "Modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr == DialogResult.Yes)
                    {
                        clclient.Modifier_Client(IDselect, txtNom.Text, txtPrenom.Text, txtAdresse.Text, txtTelephone.Text, txtEmail.Text, txtPays.Text, txtVille.Text);
                        //Pour actualiser datagrid client
                        Viderformulaire();
                        (userclient as USER_Liste_Client).Actualisedatagrid();
                        MessageBox.Show("Client modifier avec succés ", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                      
                    }
                    else
                    {
                        MessageBox.Show("Modification est annulé", "Modification", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    }
                 
                }
            }
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            Viderformulaire();
        }
    }
}
