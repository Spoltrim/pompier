namespace prjPompiers
{
    partial class affectation_mission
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
            this.lblCaserne = new System.Windows.Forms.Label();
            this.lblEngins = new System.Windows.Forms.Label();
            this.lblPompiers = new System.Windows.Forms.Label();
            this.lvengin = new System.Windows.Forms.ListView();
            this.lvpompier = new System.Windows.Forms.ListView();
            this.SuspendLayout();
            // 
            // lblCaserne
            // 
            this.lblCaserne.AutoSize = true;
            this.lblCaserne.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCaserne.Location = new System.Drawing.Point(473, 19);
            this.lblCaserne.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCaserne.Name = "lblCaserne";
            this.lblCaserne.Size = new System.Drawing.Size(91, 20);
            this.lblCaserne.TabIndex = 1;
            this.lblCaserne.Text = "Caserne : ";
            // 
            // lblEngins
            // 
            this.lblEngins.AutoSize = true;
            this.lblEngins.Location = new System.Drawing.Point(207, 59);
            this.lblEngins.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEngins.Name = "lblEngins";
            this.lblEngins.Size = new System.Drawing.Size(142, 17);
            this.lblEngins.TabIndex = 2;
            this.lblEngins.Text = "Engins sélectionnés :";
            // 
            // lblPompiers
            // 
            this.lblPompiers.AutoSize = true;
            this.lblPompiers.Location = new System.Drawing.Point(728, 59);
            this.lblPompiers.Name = "lblPompiers";
            this.lblPompiers.Size = new System.Drawing.Size(151, 17);
            this.lblPompiers.TabIndex = 0;
            this.lblPompiers.Text = "Pompiers sélectionné :";
            // 
            // lvengin
            // 
            this.lvengin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.lvengin.ForeColor = System.Drawing.Color.White;
            this.lvengin.HideSelection = false;
            this.lvengin.Location = new System.Drawing.Point(22, 86);
            this.lvengin.Name = "lvengin";
            this.lvengin.Size = new System.Drawing.Size(485, 241);
            this.lvengin.TabIndex = 3;
            this.lvengin.UseCompatibleStateImageBehavior = false;
            // 
            // lvpompier
            // 
            this.lvpompier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.lvpompier.ForeColor = System.Drawing.Color.White;
            this.lvpompier.HideSelection = false;
            this.lvpompier.Location = new System.Drawing.Point(531, 86);
            this.lvpompier.Name = "lvpompier";
            this.lvpompier.Size = new System.Drawing.Size(485, 241);
            this.lvpompier.TabIndex = 4;
            this.lvpompier.UseCompatibleStateImageBehavior = false;
            // 
            // affectation_mission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.Controls.Add(this.lvpompier);
            this.Controls.Add(this.lvengin);
            this.Controls.Add(this.lblPompiers);
            this.Controls.Add(this.lblEngins);
            this.Controls.Add(this.lblCaserne);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.ForeColor = System.Drawing.Color.White;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "affectation_mission";
            this.Size = new System.Drawing.Size(1031, 346);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblCaserne;
        private System.Windows.Forms.Label lblEngins;
        private System.Windows.Forms.Label lblPompiers;
        private System.Windows.Forms.ListView lvengin;
        private System.Windows.Forms.ListView lvpompier;
    }
}
