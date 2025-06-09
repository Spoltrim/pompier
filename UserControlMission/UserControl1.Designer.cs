namespace UserControlMissions
{
    partial class UserControlMission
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
            this.pctRes = new System.Windows.Forms.PictureBox();
            this.lblResum = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.pctPDF = new System.Windows.Forms.PictureBox();
            this.pctType = new System.Windows.Forms.PictureBox();
            this.lblCaserne = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pctRes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctPDF)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctType)).BeginInit();
            this.SuspendLayout();
            // 
            // pctRes
            // 
            this.pctRes.Location = new System.Drawing.Point(1166, 153);
            this.pctRes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pctRes.Name = "pctRes";
            this.pctRes.Size = new System.Drawing.Size(92, 86);
            this.pctRes.TabIndex = 7;
            this.pctRes.TabStop = false;
            this.pctRes.Click += new System.EventHandler(this.pctRes_Click);
            // 
            // lblResum
            // 
            this.lblResum.AutoSize = true;
            this.lblResum.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResum.Location = new System.Drawing.Point(290, 203);
            this.lblResum.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblResum.Name = "lblResum";
            this.lblResum.Size = new System.Drawing.Size(60, 36);
            this.lblResum.TabIndex = 6;
            this.lblResum.Text = "--> ";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblType.Location = new System.Drawing.Point(276, 121);
            this.lblType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(257, 36);
            this.lblType.TabIndex = 5;
            this.lblType.Text = "Type de Mission : ";
            // 
            // pctPDF
            // 
            this.pctPDF.Location = new System.Drawing.Point(1166, 32);
            this.pctPDF.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pctPDF.Name = "pctPDF";
            this.pctPDF.Size = new System.Drawing.Size(92, 87);
            this.pctPDF.TabIndex = 4;
            this.pctPDF.TabStop = false;
            this.pctPDF.Click += new System.EventHandler(this.pctPDF_Click);
            // 
            // pctType
            // 
            this.pctType.Location = new System.Drawing.Point(33, 89);
            this.pctType.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pctType.Name = "pctType";
            this.pctType.Size = new System.Drawing.Size(147, 137);
            this.pctType.TabIndex = 3;
            this.pctType.TabStop = false;
            // 
            // lblCaserne
            // 
            this.lblCaserne.AutoSize = true;
            this.lblCaserne.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCaserne.Location = new System.Drawing.Point(710, 32);
            this.lblCaserne.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCaserne.Name = "lblCaserne";
            this.lblCaserne.Size = new System.Drawing.Size(150, 36);
            this.lblCaserne.TabIndex = 2;
            this.lblCaserne.Text = "Caserne : ";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Location = new System.Drawing.Point(228, 32);
            this.lblDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(224, 36);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "Date de début : ";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.Location = new System.Drawing.Point(37, 42);
            this.lblID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(128, 26);
            this.lblID.TabIndex = 0;
            this.lblID.Text = "Id Mission : ";
            // 
            // UserControlMission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblResum);
            this.Controls.Add(this.pctRes);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.pctPDF);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.pctType);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblCaserne);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "UserControlMission";
            this.Size = new System.Drawing.Size(1301, 273);
            ((System.ComponentModel.ISupportInitialize)(this.pctRes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctPDF)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctType)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.PictureBox pctPDF;
        private System.Windows.Forms.PictureBox pctType;
        private System.Windows.Forms.Label lblCaserne;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblResum;
        private System.Windows.Forms.PictureBox pctRes;
    }
}
