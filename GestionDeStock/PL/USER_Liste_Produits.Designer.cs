namespace GestionDeStock.PL
{
    partial class USER_Liste_Produits
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(USER_Liste_Produits));
            this.dvgproduit = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txtRecherhe = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSupprimerproduit = new System.Windows.Forms.Button();
            this.btnModifierproduit = new System.Windows.Forms.Button();
            this.btnAjouteproduit = new System.Windows.Forms.Button();
            this.btnaffichephoto = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnSauvgardeExcel = new System.Windows.Forms.Button();
            this.btnImprimerTout = new System.Windows.Forms.Button();
            this.btnImprimmerSelect = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dvgproduit)).BeginInit();
            this.SuspendLayout();
            // 
            // dvgproduit
            // 
            this.dvgproduit.AllowUserToAddRows = false;
            this.dvgproduit.AllowUserToResizeColumns = false;
            this.dvgproduit.AllowUserToResizeRows = false;
            this.dvgproduit.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvgproduit.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dvgproduit.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dvgproduit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(5);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.WindowFrame;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgproduit.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dvgproduit.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgproduit.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column9,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            this.dvgproduit.EnableHeadersVisualStyles = false;
            this.dvgproduit.Location = new System.Drawing.Point(3, 155);
            this.dvgproduit.Name = "dvgproduit";
            this.dvgproduit.RowHeadersVisible = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            this.dvgproduit.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dvgproduit.Size = new System.Drawing.Size(1144, 454);
            this.dvgproduit.TabIndex = 16;
            // 
            // Column1
            // 
            this.Column1.FillWeight = 30F;
            this.Column1.HeaderText = "Select";
            this.Column1.Name = "Column1";
            // 
            // Column9
            // 
            this.Column9.FillWeight = 20F;
            this.Column9.HeaderText = "# ID ";
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.FillWeight = 60F;
            this.Column2.HeaderText = "Nom";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column3
            // 
            this.Column3.FillWeight = 30F;
            this.Column3.HeaderText = "Quantité";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.FillWeight = 30F;
            this.Column4.HeaderText = "Prix";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column5
            // 
            this.Column5.FillWeight = 50F;
            this.Column5.HeaderText = "Catégorie";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.panel3.Location = new System.Drawing.Point(606, 133);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(508, 2);
            this.panel3.TabIndex = 13;
            // 
            // txtRecherhe
            // 
            this.txtRecherhe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRecherhe.BackColor = System.Drawing.SystemColors.Control;
            this.txtRecherhe.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRecherhe.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRecherhe.ForeColor = System.Drawing.Color.Gray;
            this.txtRecherhe.Location = new System.Drawing.Point(606, 95);
            this.txtRecherhe.Multiline = true;
            this.txtRecherhe.Name = "txtRecherhe";
            this.txtRecherhe.Size = new System.Drawing.Size(508, 40);
            this.txtRecherhe.TabIndex = 14;
            this.txtRecherhe.Text = "Recherche";
            this.txtRecherhe.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtRecherhe.TextChanged += new System.EventHandler(this.txtRecherhe_TextChanged);
            this.txtRecherhe.Enter += new System.EventHandler(this.txtRecherhe_Enter);
            this.txtRecherhe.Leave += new System.EventHandler(this.txtRecherhe_Leave);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.panel1.Location = new System.Drawing.Point(26, 69);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1088, 2);
            this.panel1.TabIndex = 11;
            // 
            // btnSupprimerproduit
            // 
            this.btnSupprimerproduit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSupprimerproduit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnSupprimerproduit.FlatAppearance.BorderSize = 0;
            this.btnSupprimerproduit.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnSupprimerproduit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnSupprimerproduit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimerproduit.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSupprimerproduit.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnSupprimerproduit.Image = ((System.Drawing.Image)(resources.GetObject("btnSupprimerproduit.Image")));
            this.btnSupprimerproduit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSupprimerproduit.Location = new System.Drawing.Point(587, 13);
            this.btnSupprimerproduit.Name = "btnSupprimerproduit";
            this.btnSupprimerproduit.Size = new System.Drawing.Size(250, 50);
            this.btnSupprimerproduit.TabIndex = 10;
            this.btnSupprimerproduit.TabStop = false;
            this.btnSupprimerproduit.Text = "Supprimer";
            this.btnSupprimerproduit.UseVisualStyleBackColor = false;
            this.btnSupprimerproduit.Click += new System.EventHandler(this.btnSupprimerproduit_Click);
            // 
            // btnModifierproduit
            // 
            this.btnModifierproduit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnModifierproduit.FlatAppearance.BorderSize = 0;
            this.btnModifierproduit.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnModifierproduit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnModifierproduit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifierproduit.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifierproduit.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnModifierproduit.Image = ((System.Drawing.Image)(resources.GetObject("btnModifierproduit.Image")));
            this.btnModifierproduit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnModifierproduit.Location = new System.Drawing.Point(306, 13);
            this.btnModifierproduit.Name = "btnModifierproduit";
            this.btnModifierproduit.Size = new System.Drawing.Size(250, 50);
            this.btnModifierproduit.TabIndex = 9;
            this.btnModifierproduit.TabStop = false;
            this.btnModifierproduit.Text = "Modifier";
            this.btnModifierproduit.UseVisualStyleBackColor = false;
            this.btnModifierproduit.Click += new System.EventHandler(this.btnModifierproduit_Click);
            // 
            // btnAjouteproduit
            // 
            this.btnAjouteproduit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnAjouteproduit.FlatAppearance.BorderSize = 0;
            this.btnAjouteproduit.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnAjouteproduit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnAjouteproduit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouteproduit.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAjouteproduit.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAjouteproduit.Image = ((System.Drawing.Image)(resources.GetObject("btnAjouteproduit.Image")));
            this.btnAjouteproduit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAjouteproduit.Location = new System.Drawing.Point(26, 13);
            this.btnAjouteproduit.Name = "btnAjouteproduit";
            this.btnAjouteproduit.Size = new System.Drawing.Size(250, 50);
            this.btnAjouteproduit.TabIndex = 8;
            this.btnAjouteproduit.TabStop = false;
            this.btnAjouteproduit.Text = "Ajouter";
            this.btnAjouteproduit.UseVisualStyleBackColor = false;
            this.btnAjouteproduit.Click += new System.EventHandler(this.btnAjouteproduit_Click);
            // 
            // btnaffichephoto
            // 
            this.btnaffichephoto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnaffichephoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnaffichephoto.FlatAppearance.BorderSize = 0;
            this.btnaffichephoto.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnaffichephoto.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnaffichephoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnaffichephoto.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaffichephoto.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnaffichephoto.Image = ((System.Drawing.Image)(resources.GetObject("btnaffichephoto.Image")));
            this.btnaffichephoto.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnaffichephoto.Location = new System.Drawing.Point(864, 13);
            this.btnaffichephoto.Name = "btnaffichephoto";
            this.btnaffichephoto.Size = new System.Drawing.Size(250, 50);
            this.btnaffichephoto.TabIndex = 17;
            this.btnaffichephoto.TabStop = false;
            this.btnaffichephoto.Text = "      Afficher photos";
            this.btnaffichephoto.UseVisualStyleBackColor = false;
            this.btnaffichephoto.Click += new System.EventHandler(this.btnaffichephoto_Click);
            // 
            // panel4
            // 
            this.panel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.panel4.Location = new System.Drawing.Point(26, 147);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1088, 2);
            this.panel4.TabIndex = 12;
            // 
            // btnSauvgardeExcel
            // 
            this.btnSauvgardeExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSauvgardeExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnSauvgardeExcel.FlatAppearance.BorderSize = 0;
            this.btnSauvgardeExcel.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnSauvgardeExcel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnSauvgardeExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSauvgardeExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSauvgardeExcel.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnSauvgardeExcel.Image = ((System.Drawing.Image)(resources.GetObject("btnSauvgardeExcel.Image")));
            this.btnSauvgardeExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSauvgardeExcel.Location = new System.Drawing.Point(819, 615);
            this.btnSauvgardeExcel.Name = "btnSauvgardeExcel";
            this.btnSauvgardeExcel.Size = new System.Drawing.Size(300, 50);
            this.btnSauvgardeExcel.TabIndex = 20;
            this.btnSauvgardeExcel.TabStop = false;
            this.btnSauvgardeExcel.Text = "Importer dans Excel";
            this.btnSauvgardeExcel.UseVisualStyleBackColor = false;
            this.btnSauvgardeExcel.Click += new System.EventHandler(this.btnSauvgardeExcel_Click);
            // 
            // btnImprimerTout
            // 
            this.btnImprimerTout.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnImprimerTout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnImprimerTout.FlatAppearance.BorderSize = 0;
            this.btnImprimerTout.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnImprimerTout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnImprimerTout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimerTout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimerTout.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnImprimerTout.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimerTout.Image")));
            this.btnImprimerTout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnImprimerTout.Location = new System.Drawing.Point(489, 615);
            this.btnImprimerTout.Name = "btnImprimerTout";
            this.btnImprimerTout.Size = new System.Drawing.Size(300, 50);
            this.btnImprimerTout.TabIndex = 19;
            this.btnImprimerTout.TabStop = false;
            this.btnImprimerTout.Text = "        Imprimer toutes produits";
            this.btnImprimerTout.UseVisualStyleBackColor = false;
            this.btnImprimerTout.Click += new System.EventHandler(this.btnImprimerTout_Click);
            // 
            // btnImprimmerSelect
            // 
            this.btnImprimmerSelect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnImprimmerSelect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnImprimmerSelect.FlatAppearance.BorderSize = 0;
            this.btnImprimmerSelect.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnImprimmerSelect.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.btnImprimmerSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimmerSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimmerSelect.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnImprimmerSelect.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimmerSelect.Image")));
            this.btnImprimmerSelect.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnImprimmerSelect.Location = new System.Drawing.Point(159, 615);
            this.btnImprimmerSelect.Name = "btnImprimmerSelect";
            this.btnImprimmerSelect.Size = new System.Drawing.Size(300, 50);
            this.btnImprimmerSelect.TabIndex = 18;
            this.btnImprimmerSelect.TabStop = false;
            this.btnImprimmerSelect.Text = "        Imprimer produit cocher";
            this.btnImprimmerSelect.UseVisualStyleBackColor = false;
            this.btnImprimmerSelect.Click += new System.EventHandler(this.btnImprimmerSelect_Click);
            // 
            // USER_Liste_Produits
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnSauvgardeExcel);
            this.Controls.Add(this.btnImprimerTout);
            this.Controls.Add(this.btnImprimmerSelect);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.btnaffichephoto);
            this.Controls.Add(this.dvgproduit);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.txtRecherhe);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnSupprimerproduit);
            this.Controls.Add(this.btnModifierproduit);
            this.Controls.Add(this.btnAjouteproduit);
            this.Name = "USER_Liste_Produits";
            this.Size = new System.Drawing.Size(1150, 680);
            this.Load += new System.EventHandler(this.USER_Liste_Produits_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dvgproduit)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dvgproduit;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtRecherhe;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSupprimerproduit;
        private System.Windows.Forms.Button btnModifierproduit;
        private System.Windows.Forms.Button btnAjouteproduit;
        private System.Windows.Forms.Button btnaffichephoto;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnSauvgardeExcel;
        private System.Windows.Forms.Button btnImprimerTout;
        private System.Windows.Forms.Button btnImprimmerSelect;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
    }
}
