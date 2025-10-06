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
    public partial class FRM_Produit_Commande : Form
    {
        public Form frmdetail;
        public FRM_Produit_Commande(Form frmdetail)
        {
            InitializeComponent();
            this.frmdetail = frmdetail;
        }

        private void txtquantite_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                e.Handled = true;

            }
        }

        private void txtquantite_TextChanged(object sender, EventArgs e)
        {

            if(txtquantite.Text != "")//Pas vide
            {
                int prix = int.Parse(lbPrix.Text);
                int quantite = int.Parse(txtquantite.Text);
                if(quantite > int.Parse(lbStock.Text))
                {
                    MessageBox.Show("Quantité dépasser le stock actuel ", "Stockage", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtquantite.Text = "";
                    txttotal.Text = lbPrix.Text;
                    return;
                }
                //lbStock.Text = (int.Parse(lbStock.Text) - int.Parse(txtquantite.Text)).ToString();
               
                //calcul total 
                txttotal.Text = (quantite * prix).ToString();
            }
            else
            {
                txttotal.Text = lbPrix.Text;
            }
         

        }

        private void txtRemise_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                e.Handled = true;

            }
        }

        private void txtRemise_TextChanged(object sender, EventArgs e)
        {
            
            if (txtRemise.Text != "")
            {
                int quantite ;
                if (txtquantite.Text !="")
                {
                    quantite = int.Parse(txtquantite.Text);
                }
                else
                {
                    quantite = 1;
                }
                int prix = int.Parse(lbPrix.Text);
                int total = quantite * prix;
             
                if (int.Parse(txtRemise.Text) > 100)
                {
                    MessageBox.Show("La valeur de remise doit entre 0 à 100 ", "Remise", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRemise.Text = "";
                    txttotal.Text = (quantite * prix).ToString();
                } else
                {
                    int remis = int.Parse(txtRemise.Text);
                    txttotal.Text = (total - (total * remis / 100)).ToString();
                }
            }
            else
            {
                int quantite;
                if (txtquantite.Text != "")
                {
                    quantite = int.Parse(txtquantite.Text);
                }
                else
                {
                    quantite = 1;
                }
                int prix = int.Parse(lbPrix.Text);
                txttotal.Text = (quantite * prix).ToString();
            }
           
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            //Si txtbox Quantité et txtbox remis vide
            int Quant, Re;
            if(txtquantite.Text != "")
            {
                Quant = int.Parse(txtquantite.Text);
            }
            else
            {
                Quant = 1;

            }
            if(txtRemise.Text != "")
            {
                Re = int.Parse(txtRemise.Text);
            }
            else
            {
                Re = 0;
            }
                //Ajouter Produit dans Commande
                BL.D_Commande DETAIL = new BL.D_Commande
                {
                    id = int.Parse(lbIDProduit.Text),
                    Nom = lbNom.Text,
                    Quantite = Quant,
                    Prix = lbPrix.Text,
                    Remise = Re.ToString(),
                    Total = txttotal.Text,
                };
            //Ajouter dans le liste produit à vendre

            if(grpproduit.Text == "Vendre Produit")
            {
                if (BL.D_Commande.listeDetail.SingleOrDefault(l => l.id == DETAIL.id) != null)
                {
                    MessageBox.Show("Produit déjà existe dans commande", "Produit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    BL.D_Commande.listeDetail.Add(DETAIL);
                    this.Close();
                }
            }
            else //Modifier le produit à vendre
            {
                DialogResult DR = MessageBox.Show("Voulez-vous vraiment modifier", "Mdification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (DR == DialogResult.Yes)
                {
                    //Trouver index de produit vendre à modifier
                    int index = BL.D_Commande.listeDetail.FindIndex(s=>s.id == int.Parse(lbIDProduit.Text));
                    BL.D_Commande.listeDetail[index] = DETAIL;
                    (frmdetail as FRM_Details_Commande).RemplirdvgDetaiCommande();
                    MessageBox.Show("Modification succés", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Modification est annulé", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                }
            }
           
          
            //Actualiser datagird
            (frmdetail as FRM_Details_Commande).RemplirdvgDetaiCommande();

        }
    }
}
