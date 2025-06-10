namespace prjPompiers
{
    partial class creationMission
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(creationMission));
            this.grp_sinistre = new System.Windows.Forms.GroupBox();
            this.cbo_caserne = new System.Windows.Forms.ComboBox();
            this.cbo_sinistre = new System.Windows.Forms.ComboBox();
            this.lbl_caserne = new System.Windows.Forms.Label();
            this.btn_reset = new System.Windows.Forms.Button();
            this.btn_mobilisation = new System.Windows.Forms.Button();
            this.lbl_type = new System.Windows.Forms.Label();
            this.grp_infos_sinistre = new System.Windows.Forms.GroupBox();
            this.pbgif3 = new System.Windows.Forms.PictureBox();
            this.txt_ville = new System.Windows.Forms.TextBox();
            this.txt_cp = new System.Windows.Forms.TextBox();
            this.txt_rue = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbladresse = new System.Windows.Forms.Label();
            this.txt_raison = new System.Windows.Forms.TextBox();
            this.lbl_raison = new System.Windows.Forms.Label();
            this.lbl_heure = new System.Windows.Forms.Label();
            this.lbl_date = new System.Windows.Forms.Label();
            this.lbl_declenchement = new System.Windows.Forms.Label();
            this.lbl_num_mission = new System.Windows.Forms.Label();
            this.lbl_mission = new System.Windows.Forms.Label();
            this.grpEnTete = new System.Windows.Forms.GroupBox();
            this.pbgif2 = new System.Windows.Forms.PictureBox();
            this.pbgif1 = new System.Windows.Forms.PictureBox();
            this.btnFermer = new System.Windows.Forms.Button();
            this.grp_equipe_choisie = new System.Windows.Forms.GroupBox();
            //this.uc_mission = new prjPompiers.affectation_mission();
            this.grp_all = new System.Windows.Forms.GroupBox();
            this.btn_ajout_mission = new System.Windows.Forms.Button();
            this.grp_sinistre.SuspendLayout();
            this.grp_infos_sinistre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbgif3)).BeginInit();
            this.grpEnTete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbgif2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbgif1)).BeginInit();
            this.grp_equipe_choisie.SuspendLayout();
            this.SuspendLayout();
            // 
            // grp_sinistre
            // 
            this.grp_sinistre.AutoSize = true;
            this.grp_sinistre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.grp_sinistre.Controls.Add(this.cbo_caserne);
            this.grp_sinistre.Controls.Add(this.cbo_sinistre);
            this.grp_sinistre.Controls.Add(this.lbl_caserne);
            this.grp_sinistre.Controls.Add(this.btn_reset);
            this.grp_sinistre.Controls.Add(this.btn_mobilisation);
            this.grp_sinistre.Controls.Add(this.lbl_type);
            this.grp_sinistre.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.grp_sinistre.ForeColor = System.Drawing.Color.White;
            this.grp_sinistre.Location = new System.Drawing.Point(872, 129);
            this.grp_sinistre.Name = "grp_sinistre";
            this.grp_sinistre.Size = new System.Drawing.Size(630, 221);
            this.grp_sinistre.TabIndex = 14;
            this.grp_sinistre.TabStop = false;
            this.grp_sinistre.Text = "Informations sur le sinistre";
            // 
            // cbo_caserne
            // 
            this.cbo_caserne.FormattingEnabled = true;
            this.cbo_caserne.Location = new System.Drawing.Point(338, 96);
            this.cbo_caserne.Name = "cbo_caserne";
            this.cbo_caserne.Size = new System.Drawing.Size(244, 33);
            this.cbo_caserne.TabIndex = 14;
            // 
            // cbo_sinistre
            // 
            this.cbo_sinistre.FormattingEnabled = true;
            this.cbo_sinistre.Location = new System.Drawing.Point(164, 40);
            this.cbo_sinistre.Name = "cbo_sinistre";
            this.cbo_sinistre.Size = new System.Drawing.Size(395, 33);
            this.cbo_sinistre.TabIndex = 13;
            // 
            // lbl_caserne
            // 
            this.lbl_caserne.AutoSize = true;
            this.lbl_caserne.Location = new System.Drawing.Point(17, 98);
            this.lbl_caserne.Name = "lbl_caserne";
            this.lbl_caserne.Size = new System.Drawing.Size(310, 25);
            this.lbl_caserne.TabIndex = 12;
            this.lbl_caserne.Text = "Caserne à mobiliser de préférence";
            // 
            // btn_reset
            // 
            this.btn_reset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.btn_reset.Location = new System.Drawing.Point(190, 157);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(142, 34);
            this.btn_reset.TabIndex = 11;
            this.btn_reset.Text = "Réinitialiser";
            this.btn_reset.UseVisualStyleBackColor = true;
            this.btn_reset.Click += new System.EventHandler(this.btn_reset_Click);
            // 
            // btn_mobilisation
            // 
            this.btn_mobilisation.BackColor = System.Drawing.Color.White;
            this.btn_mobilisation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.btn_mobilisation.Location = new System.Drawing.Point(354, 157);
            this.btn_mobilisation.Name = "btn_mobilisation";
            this.btn_mobilisation.Size = new System.Drawing.Size(270, 34);
            this.btn_mobilisation.TabIndex = 10;
            this.btn_mobilisation.Text = "Simulation de mobilisation";
            this.btn_mobilisation.UseVisualStyleBackColor = false;
            this.btn_mobilisation.Click += new System.EventHandler(this.btn_creation_Click_1);
            // 
            // lbl_type
            // 
            this.lbl_type.AutoSize = true;
            this.lbl_type.Location = new System.Drawing.Point(17, 40);
            this.lbl_type.Name = "lbl_type";
            this.lbl_type.Size = new System.Drawing.Size(142, 25);
            this.lbl_type.TabIndex = 0;
            this.lbl_type.Text = "type de sinistre";
            // 
            // grp_infos_sinistre
            // 
            this.grp_infos_sinistre.AutoSize = true;
            this.grp_infos_sinistre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.grp_infos_sinistre.Controls.Add(this.pbgif3);
            this.grp_infos_sinistre.Controls.Add(this.txt_ville);
            this.grp_infos_sinistre.Controls.Add(this.txt_cp);
            this.grp_infos_sinistre.Controls.Add(this.txt_rue);
            this.grp_infos_sinistre.Controls.Add(this.label5);
            this.grp_infos_sinistre.Controls.Add(this.label4);
            this.grp_infos_sinistre.Controls.Add(this.label3);
            this.grp_infos_sinistre.Controls.Add(this.lbladresse);
            this.grp_infos_sinistre.Controls.Add(this.txt_raison);
            this.grp_infos_sinistre.Controls.Add(this.lbl_raison);
            this.grp_infos_sinistre.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.grp_infos_sinistre.ForeColor = System.Drawing.Color.White;
            this.grp_infos_sinistre.Location = new System.Drawing.Point(15, 128);
            this.grp_infos_sinistre.Name = "grp_infos_sinistre";
            this.grp_infos_sinistre.Size = new System.Drawing.Size(850, 284);
            this.grp_infos_sinistre.TabIndex = 13;
            this.grp_infos_sinistre.TabStop = false;
            this.grp_infos_sinistre.Text = "Informations sur le sinistre";
            // 
            // pbgif3
            // 
            this.pbgif3.Image = ((System.Drawing.Image)(resources.GetObject("pbgif3.Image")));
            this.pbgif3.Location = new System.Drawing.Point(538, 121);
            this.pbgif3.Margin = new System.Windows.Forms.Padding(2);
            this.pbgif3.Name = "pbgif3";
            this.pbgif3.Size = new System.Drawing.Size(296, 132);
            this.pbgif3.TabIndex = 9;
            this.pbgif3.TabStop = false;
            // 
            // txt_ville
            // 
            this.txt_ville.Location = new System.Drawing.Point(85, 224);
            this.txt_ville.Name = "txt_ville";
            this.txt_ville.Size = new System.Drawing.Size(416, 30);
            this.txt_ville.TabIndex = 8;
            // 
            // txt_cp
            // 
            this.txt_cp.Location = new System.Drawing.Point(138, 183);
            this.txt_cp.MaxLength = 5;
            this.txt_cp.Name = "txt_cp";
            this.txt_cp.Size = new System.Drawing.Size(100, 30);
            this.txt_cp.TabIndex = 7;
            this.txt_cp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_cp_KeyPress);
            // 
            // txt_rue
            // 
            this.txt_rue.Location = new System.Drawing.Point(85, 145);
            this.txt_rue.Name = "txt_rue";
            this.txt_rue.Size = new System.Drawing.Size(416, 30);
            this.txt_rue.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 224);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 25);
            this.label5.TabIndex = 5;
            this.label5.Text = "Ville :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(5, 183);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(133, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Code postal : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 145);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 25);
            this.label3.TabIndex = 3;
            this.label3.Text = "Rue : ";
            // 
            // lbladresse
            // 
            this.lbladresse.AutoSize = true;
            this.lbladresse.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.lbladresse.Location = new System.Drawing.Point(129, 110);
            this.lbladresse.Name = "lbladresse";
            this.lbladresse.Size = new System.Drawing.Size(105, 25);
            this.lbladresse.TabIndex = 2;
            this.lbladresse.Text = "Adresse :";
            // 
            // txt_raison
            // 
            this.txt_raison.Location = new System.Drawing.Point(183, 40);
            this.txt_raison.Multiline = true;
            this.txt_raison.Name = "txt_raison";
            this.txt_raison.Size = new System.Drawing.Size(651, 67);
            this.txt_raison.TabIndex = 1;
            // 
            // lbl_raison
            // 
            this.lbl_raison.AutoSize = true;
            this.lbl_raison.Location = new System.Drawing.Point(5, 36);
            this.lbl_raison.Name = "lbl_raison";
            this.lbl_raison.Size = new System.Drawing.Size(176, 25);
            this.lbl_raison.TabIndex = 0;
            this.lbl_raison.Text = "Raison du sinistre :";
            // 
            // lbl_heure
            // 
            this.lbl_heure.AutoSize = true;
            this.lbl_heure.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.lbl_heure.Location = new System.Drawing.Point(1069, 35);
            this.lbl_heure.Name = "lbl_heure";
            this.lbl_heure.Size = new System.Drawing.Size(83, 31);
            this.lbl_heure.TabIndex = 12;
            this.lbl_heure.Text = "heure";
            // 
            // lbl_date
            // 
            this.lbl_date.AutoSize = true;
            this.lbl_date.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.lbl_date.Location = new System.Drawing.Point(900, 35);
            this.lbl_date.Name = "lbl_date";
            this.lbl_date.Size = new System.Drawing.Size(67, 31);
            this.lbl_date.TabIndex = 11;
            this.lbl_date.Text = "date";
            // 
            // lbl_declenchement
            // 
            this.lbl_declenchement.AutoSize = true;
            this.lbl_declenchement.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.lbl_declenchement.Location = new System.Drawing.Point(698, 35);
            this.lbl_declenchement.Name = "lbl_declenchement";
            this.lbl_declenchement.Size = new System.Drawing.Size(208, 31);
            this.lbl_declenchement.TabIndex = 10;
            this.lbl_declenchement.Text = "Déclenchée le : ";
            // 
            // lbl_num_mission
            // 
            this.lbl_num_mission.AutoSize = true;
            this.lbl_num_mission.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.lbl_num_mission.Location = new System.Drawing.Point(465, 35);
            this.lbl_num_mission.Name = "lbl_num_mission";
            this.lbl_num_mission.Size = new System.Drawing.Size(105, 31);
            this.lbl_num_mission.TabIndex = 9;
            this.lbl_num_mission.Text = "numéro";
            // 
            // lbl_mission
            // 
            this.lbl_mission.AutoSize = true;
            this.lbl_mission.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.lbl_mission.Location = new System.Drawing.Point(328, 35);
            this.lbl_mission.Name = "lbl_mission";
            this.lbl_mission.Size = new System.Drawing.Size(139, 31);
            this.lbl_mission.TabIndex = 8;
            this.lbl_mission.Text = "Mission n°";
            // 
            // grpEnTete
            // 
            this.grpEnTete.AutoSize = true;
            this.grpEnTete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.grpEnTete.Controls.Add(this.pbgif2);
            this.grpEnTete.Controls.Add(this.pbgif1);
            this.grpEnTete.Controls.Add(this.lbl_num_mission);
            this.grpEnTete.Controls.Add(this.lbl_mission);
            this.grpEnTete.Controls.Add(this.lbl_declenchement);
            this.grpEnTete.Controls.Add(this.lbl_heure);
            this.grpEnTete.Controls.Add(this.lbl_date);
            this.grpEnTete.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.grpEnTete.ForeColor = System.Drawing.Color.White;
            this.grpEnTete.Location = new System.Drawing.Point(15, 11);
            this.grpEnTete.Name = "grpEnTete";
            this.grpEnTete.Size = new System.Drawing.Size(1487, 112);
            this.grpEnTete.TabIndex = 15;
            this.grpEnTete.TabStop = false;
            // 
            // pbgif2
            // 
            this.pbgif2.Image = ((System.Drawing.Image)(resources.GetObject("pbgif2.Image")));
            this.pbgif2.Location = new System.Drawing.Point(1328, 14);
            this.pbgif2.Margin = new System.Windows.Forms.Padding(2);
            this.pbgif2.Name = "pbgif2";
            this.pbgif2.Size = new System.Drawing.Size(154, 70);
            this.pbgif2.TabIndex = 14;
            this.pbgif2.TabStop = false;
            // 
            // pbgif1
            // 
            this.pbgif1.Image = ((System.Drawing.Image)(resources.GetObject("pbgif1.Image")));
            this.pbgif1.Location = new System.Drawing.Point(9, 14);
            this.pbgif1.Margin = new System.Windows.Forms.Padding(2);
            this.pbgif1.Name = "pbgif1";
            this.pbgif1.Size = new System.Drawing.Size(154, 70);
            this.pbgif1.TabIndex = 13;
            this.pbgif1.TabStop = false;
            // 
            // btnFermer
            // 
            this.btnFermer.AutoSize = true;
            this.btnFermer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.btnFermer.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnFermer.ForeColor = System.Drawing.Color.White;
            this.btnFermer.Location = new System.Drawing.Point(1178, 365);
            this.btnFermer.Margin = new System.Windows.Forms.Padding(2);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(323, 35);
            this.btnFermer.TabIndex = 15;
            this.btnFermer.Text = "Fermer la page sans sauvegarder";
            this.btnFermer.UseVisualStyleBackColor = false;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // grp_equipe_choisie
            // 
            this.grp_equipe_choisie.AutoSize = true;
            this.grp_equipe_choisie.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
           // this.grp_equipe_choisie.Controls.Add(this.uc_mission);
            this.grp_equipe_choisie.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.grp_equipe_choisie.ForeColor = System.Drawing.Color.White;
            this.grp_equipe_choisie.Location = new System.Drawing.Point(15, 418);
            this.grp_equipe_choisie.Name = "grp_equipe_choisie";
            this.grp_equipe_choisie.Size = new System.Drawing.Size(1486, 417);
            this.grp_equipe_choisie.TabIndex = 16;
            this.grp_equipe_choisie.TabStop = false;
            this.grp_equipe_choisie.Text = "Mobilisation";
            // 
            // uc_mission
            // 
            /*this.uc_mission.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.uc_mission.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.uc_mission.ForeColor = System.Drawing.Color.White;
            this.uc_mission.Location = new System.Drawing.Point(7, 23);
            this.uc_mission.Margin = new System.Windows.Forms.Padding(4);
            this.uc_mission.Name = "uc_mission";
            this.uc_mission.Size = new System.Drawing.Size(1417, 364);
           this.uc_mission.TabIndex = 0;
            */
            // grp_all
            // 
            this.grp_all.AutoSize = true;
            this.grp_all.Location = new System.Drawing.Point(-103, -202);
            this.grp_all.Margin = new System.Windows.Forms.Padding(2);
            this.grp_all.Name = "grp_all";
            this.grp_all.Padding = new System.Windows.Forms.Padding(2);
            this.grp_all.Size = new System.Drawing.Size(4, 17);
            this.grp_all.TabIndex = 17;
            this.grp_all.TabStop = false;
            // 
            // btn_ajout_mission
            // 
            this.btn_ajout_mission.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.btn_ajout_mission.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btn_ajout_mission.ForeColor = System.Drawing.Color.White;
            this.btn_ajout_mission.Location = new System.Drawing.Point(1236, 847);
            this.btn_ajout_mission.Margin = new System.Windows.Forms.Padding(2);
            this.btn_ajout_mission.Name = "btn_ajout_mission";
            this.btn_ajout_mission.Size = new System.Drawing.Size(266, 34);
            this.btn_ajout_mission.TabIndex = 18;
            this.btn_ajout_mission.Text = "confirmation de la mission";
            this.btn_ajout_mission.UseVisualStyleBackColor = false;
            this.btn_ajout_mission.Click += new System.EventHandler(this.btn_ajout_mission_Click);
            // 
            // creationMission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1474, 918);
            this.Controls.Add(this.btn_ajout_mission);
            this.Controls.Add(this.grp_equipe_choisie);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.grpEnTete);
            this.Controls.Add(this.grp_sinistre);
            this.Controls.Add(this.grp_infos_sinistre);
            this.Controls.Add(this.grp_all);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "creationMission";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "création d\'une nouvelle mission";
            this.Load += new System.EventHandler(this.creationMission_Load);
            this.grp_sinistre.ResumeLayout(false);
            this.grp_sinistre.PerformLayout();
            this.grp_infos_sinistre.ResumeLayout(false);
            this.grp_infos_sinistre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbgif3)).EndInit();
            this.grpEnTete.ResumeLayout(false);
            this.grpEnTete.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbgif2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbgif1)).EndInit();
            this.grp_equipe_choisie.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grp_sinistre;
        private System.Windows.Forms.ComboBox cbo_caserne;
        private System.Windows.Forms.ComboBox cbo_sinistre;
        private System.Windows.Forms.Label lbl_caserne;
        private System.Windows.Forms.Button btn_reset;
        private System.Windows.Forms.Button btn_mobilisation;
        private System.Windows.Forms.Label lbl_type;
        private System.Windows.Forms.GroupBox grp_infos_sinistre;
        private System.Windows.Forms.TextBox txt_ville;
        private System.Windows.Forms.TextBox txt_cp;
        private System.Windows.Forms.TextBox txt_rue;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbladresse;
        private System.Windows.Forms.TextBox txt_raison;
        private System.Windows.Forms.Label lbl_raison;
        private System.Windows.Forms.Label lbl_heure;
        private System.Windows.Forms.Label lbl_date;
        private System.Windows.Forms.Label lbl_declenchement;
        private System.Windows.Forms.Label lbl_num_mission;
        private System.Windows.Forms.Label lbl_mission;
        private System.Windows.Forms.GroupBox grpEnTete;
        private System.Windows.Forms.PictureBox pbgif1;
        private System.Windows.Forms.PictureBox pbgif2;
        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.GroupBox grp_equipe_choisie;
        private System.Windows.Forms.GroupBox grp_all;
        private System.Windows.Forms.Button btn_ajout_mission;
        private System.Windows.Forms.PictureBox pbgif3;
        //private affectation_mission uc_mission;
    }
}