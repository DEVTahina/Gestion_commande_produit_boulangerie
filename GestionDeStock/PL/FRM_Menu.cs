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
    public partial class FRM_Menu : Form
    {
        public FRM_Menu()
        {
            InitializeComponent();
            panelParametres.Visible = false;
            panelMenu.Size = new Size(270, 725);
            panelNavigation.Location = new Point(0, 204);
            panelLogo.Visible = true;
        }


        private void FRM_Menu_Load(object sender, EventArgs e)
        {
            desactiverForm();
            //openDashboard();
        }

        //Fonction pour ouvrir dashboard 
        public void openDashboard()
        {
            pnlBut.Top = btndashboard.Top;
            if (!panelAfficher.Controls.Contains(USER_Liste_Dashboard.Instance))
            {
                panelAfficher.Controls.Add(USER_Liste_Dashboard.Instance);
                USER_Liste_Dashboard.Instance.Dock = DockStyle.Fill;
                USER_Liste_Dashboard.Instance.BringToFront();
            }
            else
            {
                USER_Liste_Dashboard.Instance.BringToFront();
            }
        }
        //Désactiver formulaire
        public void desactiverForm()
        {
            btndashboard.Enabled = false;
            btnclient.Enabled = false;
            btnproduit.Enabled = false;
            btncategorie.Enabled = false;
            btncommande.Enabled = false;
            btnutilisateur.Enabled = false;
            btnparametres.Enabled = false;
            btndeconnecter.Enabled = false;
            pnlBut.Enabled = false;
            //connecter activer
            btnseconnecter.Enabled=true;
        }
        //activer formulaire
        public void activerForm()
        {
            btndashboard.Enabled = true;
            btnclient.Enabled = true;
            btnproduit.Enabled = true;
            btncategorie.Enabled = true;
            btncommande.Enabled = true;
            btnutilisateur.Enabled = true;
            btnparametres.Enabled = true;
            btndeconnecter.Enabled = true;
            pnlBut.Enabled = true;
            panelParametres.Visible = false;
            //Connecter désactiver
            btnseconnecter.Enabled= false;
        }
        private void btnQuitteMenu_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnReduitMenu_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnburger_Click(object sender, EventArgs e)
        {
            if(panelMenu.Size == new Size(270, 1000))
            {
                panelMenu.Size = new Size(80, 1000);
                panelLogo.Visible = false;
                panelNavigation.Location = new Point(0, 100);
            }
            else
            {
                panelMenu.Size = new Size(270, 725);
                panelNavigation.Location = new Point(0, 204);
                panelLogo.Visible = true;
            }
        }

        private void btndashboard_Click(object sender, EventArgs e)
        {
            openDashboard();
        }

        private void btnclient_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btnclient.Top;
            if(!panelAfficher.Controls.Contains(USER_Liste_Client.Instance))
            {
                panelAfficher.Controls.Add(USER_Liste_Client.Instance);
                USER_Liste_Client.Instance.Dock = DockStyle.Fill;
                USER_Liste_Client.Instance.BringToFront();
            }
            else
            {
                USER_Liste_Client.Instance.BringToFront(); 
            }
        }

        private void btnproduit_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btnproduit.Top;
            if (!panelAfficher.Controls.Contains(USER_Liste_Produits.Instance))
            {
                panelAfficher.Controls.Add(USER_Liste_Produits.Instance);
                USER_Liste_Produits.Instance.Dock = DockStyle.Fill;
                USER_Liste_Produits.Instance.BringToFront();
            }
            else
            {
                USER_Liste_Produits.Instance.BringToFront();
            }
        }

        private void btncategorie_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btncategorie.Top;
            if (!panelAfficher.Controls.Contains(USER_Liste_Categorie.Instance))
            {
                panelAfficher.Controls.Add(USER_Liste_Categorie.Instance);
                USER_Liste_Categorie.Instance.Dock = DockStyle.Fill;
                USER_Liste_Categorie.Instance.BringToFront();
            }
            else
            {
                USER_Liste_Categorie.Instance.BringToFront();
            }
        }

        private void btncommande_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btncommande.Top;
            if (!panelAfficher.Controls.Contains(USER_Liste_Commande.Instance))
            {
                panelAfficher.Controls.Add(USER_Liste_Commande.Instance);
                USER_Liste_Commande.Instance.Dock = DockStyle.Fill;
                USER_Liste_Commande.Instance.BringToFront();
            }
            else
            {
                USER_Liste_Commande.Instance.BringToFront();
            }
        }

        private void btnutilisateur_Click(object sender, EventArgs e)
        {
            pnlBut.Top = btnutilisateur.Top;
        }

        private void btnQuitteMenu_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnReduitMenu_Click_1(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnparametre_Click(object sender, EventArgs e)
        {
            panelParametres.Size = new Size(233, 128);
            panelParametres.Visible = !panelParametres.Visible;
        }

        private void btnseconnecter_Click(object sender, EventArgs e)
        {
            PL.FRM_Connexion fRM_Connexion = new PL.FRM_Connexion(this);// this = FRM_Menu
            fRM_Connexion.ShowDialog();
        }

        private void btndeconnecter_Click(object sender, EventArgs e)
        {
            desactiverForm();
            openDashboard();
        }
    }
}
