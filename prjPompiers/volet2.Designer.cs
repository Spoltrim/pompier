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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbo_caserne = new System.Windows.Forms.ComboBox();
            this.cbo_sinistre = new System.Windows.Forms.ComboBox();
            this.lbl_caserne = new System.Windows.Forms.Label();
            this.btn_reset = new System.Windows.Forms.Button();
            this.btn_creation = new System.Windows.Forms.Button();
            this.lbl_type = new System.Windows.Forms.Label();
            this.grp_infos_sinistre = new System.Windows.Forms.GroupBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_raison = new System.Windows.Forms.TextBox();
            this.lbl_raison = new System.Windows.Forms.Label();
            this.lbl_heure = new System.Windows.Forms.Label();
            this.lbl_date = new System.Windows.Forms.Label();
            this.lbl_declenchement = new System.Windows.Forms.Label();
            this.lbl_num_mission = new System.Windows.Forms.Label();
            this.lbl_mission = new System.Windows.Forms.Label();
            this.grpEnTete = new System.Windows.Forms.GroupBox();
            this.pbgif1 = new System.Windows.Forms.PictureBox();
            this.pbgif2 = new System.Windows.Forms.PictureBox();
            this.btnFermer = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.grp_infos_sinistre.SuspendLayout();
            this.grpEnTete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbgif1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbgif2)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.groupBox1.Controls.Add(this.cbo_caserne);
            this.groupBox1.Controls.Add(this.cbo_sinistre);
            this.groupBox1.Controls.Add(this.lbl_caserne);
            this.groupBox1.Controls.Add(this.btn_reset);
            this.groupBox1.Controls.Add(this.btn_creation);
            this.groupBox1.Controls.Add(this.lbl_type);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(702, 153);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(653, 233);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Informations sur le sinistre";
            // 
            // cbo_caserne
            // 
            this.cbo_caserne.FormattingEnabled = true;
            this.cbo_caserne.Location = new System.Drawing.Point(332, 113);
            this.cbo_caserne.Margin = new System.Windows.Forms.Padding(4);
            this.cbo_caserne.Name = "cbo_caserne";
            this.cbo_caserne.Size = new System.Drawing.Size(160, 28);
            this.cbo_caserne.TabIndex = 14;
            // 
            // cbo_sinistre
            // 
            this.cbo_sinistre.FormattingEnabled = true;
            this.cbo_sinistre.Location = new System.Drawing.Point(153, 49);
            this.cbo_sinistre.Margin = new System.Windows.Forms.Padding(4);
            this.cbo_sinistre.Name = "cbo_sinistre";
            this.cbo_sinistre.Size = new System.Drawing.Size(160, 28);
            this.cbo_sinistre.TabIndex = 13;
            // 
            // lbl_caserne
            // 
            this.lbl_caserne.AutoSize = true;
            this.lbl_caserne.Location = new System.Drawing.Point(8, 116);
            this.lbl_caserne.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_caserne.Name = "lbl_caserne";
            this.lbl_caserne.Size = new System.Drawing.Size(267, 20);
            this.lbl_caserne.TabIndex = 12;
            this.lbl_caserne.Text = "Caserne à mobiliser de préférence";
            // 
            // btn_reset
            // 
            this.btn_reset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.btn_reset.Location = new System.Drawing.Point(252, 180);
            this.btn_reset.Margin = new System.Windows.Forms.Padding(4);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(148, 34);
            this.btn_reset.TabIndex = 11;
            this.btn_reset.Text = "Réinitialiser";
            this.btn_reset.UseVisualStyleBackColor = true;
            // 
            // btn_creation
            // 
            this.btn_creation.BackColor = System.Drawing.Color.White;
            this.btn_creation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.btn_creation.Location = new System.Drawing.Point(433, 180);
            this.btn_creation.Margin = new System.Windows.Forms.Padding(4);
            this.btn_creation.Name = "btn_creation";
            this.btn_creation.Size = new System.Drawing.Size(189, 34);
            this.btn_creation.TabIndex = 10;
            this.btn_creation.Text = "Créer la mission";
            this.btn_creation.UseVisualStyleBackColor = false;
            // 
            // lbl_type
            // 
            this.lbl_type.AutoSize = true;
            this.lbl_type.Location = new System.Drawing.Point(8, 53);
            this.lbl_type.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_type.Name = "lbl_type";
            this.lbl_type.Size = new System.Drawing.Size(123, 20);
            this.lbl_type.TabIndex = 0;
            this.lbl_type.Text = "type de sinistre";
            // 
            // grp_infos_sinistre
            // 
            this.grp_infos_sinistre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.grp_infos_sinistre.Controls.Add(this.textBox3);
            this.grp_infos_sinistre.Controls.Add(this.textBox2);
            this.grp_infos_sinistre.Controls.Add(this.textBox1);
            this.grp_infos_sinistre.Controls.Add(this.label5);
            this.grp_infos_sinistre.Controls.Add(this.label4);
            this.grp_infos_sinistre.Controls.Add(this.label3);
            this.grp_infos_sinistre.Controls.Add(this.label2);
            this.grp_infos_sinistre.Controls.Add(this.txt_raison);
            this.grp_infos_sinistre.Controls.Add(this.lbl_raison);
            this.grp_infos_sinistre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.grp_infos_sinistre.ForeColor = System.Drawing.Color.White;
            this.grp_infos_sinistre.Location = new System.Drawing.Point(14, 153);
            this.grp_infos_sinistre.Margin = new System.Windows.Forms.Padding(4);
            this.grp_infos_sinistre.Name = "grp_infos_sinistre";
            this.grp_infos_sinistre.Padding = new System.Windows.Forms.Padding(4);
            this.grp_infos_sinistre.Size = new System.Drawing.Size(653, 322);
            this.grp_infos_sinistre.TabIndex = 13;
            this.grp_infos_sinistre.TabStop = false;
            this.grp_infos_sinistre.Text = "Informations sur le sinistre";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(153, 276);
            this.textBox3.Margin = new System.Windows.Forms.Padding(4);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(491, 27);
            this.textBox3.TabIndex = 8;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(153, 225);
            this.textBox2.Margin = new System.Windows.Forms.Padding(4);
            this.textBox2.MaxLength = 5;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(132, 27);
            this.textBox2.TabIndex = 7;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(153, 183);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(491, 27);
            this.textBox1.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 276);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 20);
            this.label5.TabIndex = 5;
            this.label5.Text = "Ville :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 233);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Code postal : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 187);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Rue : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(172, 145);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Adresse ";
            // 
            // txt_raison
            // 
            this.txt_raison.Location = new System.Drawing.Point(197, 49);
            this.txt_raison.Margin = new System.Windows.Forms.Padding(4);
            this.txt_raison.Multiline = true;
            this.txt_raison.Name = "txt_raison";
            this.txt_raison.Size = new System.Drawing.Size(437, 81);
            this.txt_raison.TabIndex = 1;
            // 
            // lbl_raison
            // 
            this.lbl_raison.AutoSize = true;
            this.lbl_raison.Location = new System.Drawing.Point(8, 53);
            this.lbl_raison.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_raison.Name = "lbl_raison";
            this.lbl_raison.Size = new System.Drawing.Size(154, 20);
            this.lbl_raison.TabIndex = 0;
            this.lbl_raison.Text = "Raison du sinistre :";
            // 
            // lbl_heure
            // 
            this.lbl_heure.AutoSize = true;
            this.lbl_heure.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbl_heure.Location = new System.Drawing.Point(875, 64);
            this.lbl_heure.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_heure.Name = "lbl_heure";
            this.lbl_heure.Size = new System.Drawing.Size(62, 25);
            this.lbl_heure.TabIndex = 12;
            this.lbl_heure.Text = "heure";
            // 
            // lbl_date
            // 
            this.lbl_date.AutoSize = true;
            this.lbl_date.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbl_date.Location = new System.Drawing.Point(731, 64);
            this.lbl_date.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_date.Name = "lbl_date";
            this.lbl_date.Size = new System.Drawing.Size(50, 25);
            this.lbl_date.TabIndex = 11;
            this.lbl_date.Text = "date";
            // 
            // lbl_declenchement
            // 
            this.lbl_declenchement.AutoSize = true;
            this.lbl_declenchement.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbl_declenchement.Location = new System.Drawing.Point(561, 64);
            this.lbl_declenchement.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_declenchement.Name = "lbl_declenchement";
            this.lbl_declenchement.Size = new System.Drawing.Size(152, 25);
            this.lbl_declenchement.TabIndex = 10;
            this.lbl_declenchement.Text = "Déclenchée le : ";
            // 
            // lbl_num_mission
            // 
            this.lbl_num_mission.AutoSize = true;
            this.lbl_num_mission.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbl_num_mission.Location = new System.Drawing.Point(662, 24);
            this.lbl_num_mission.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_num_mission.Name = "lbl_num_mission";
            this.lbl_num_mission.Size = new System.Drawing.Size(78, 25);
            this.lbl_num_mission.TabIndex = 9;
            this.lbl_num_mission.Text = "numéro";
            // 
            // lbl_mission
            // 
            this.lbl_mission.AutoSize = true;
            this.lbl_mission.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbl_mission.Location = new System.Drawing.Point(561, 24);
            this.lbl_mission.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_mission.Name = "lbl_mission";
            this.lbl_mission.Size = new System.Drawing.Size(103, 25);
            this.lbl_mission.TabIndex = 8;
            this.lbl_mission.Text = "Mission n°";
            // 
            // grpEnTete
            // 
            this.grpEnTete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.grpEnTete.Controls.Add(this.pbgif2);
            this.grpEnTete.Controls.Add(this.pbgif1);
            this.grpEnTete.Controls.Add(this.lbl_num_mission);
            this.grpEnTete.Controls.Add(this.lbl_mission);
            this.grpEnTete.Controls.Add(this.lbl_declenchement);
            this.grpEnTete.Controls.Add(this.lbl_heure);
            this.grpEnTete.Controls.Add(this.lbl_date);
            this.grpEnTete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.grpEnTete.ForeColor = System.Drawing.Color.White;
            this.grpEnTete.Location = new System.Drawing.Point(14, 13);
            this.grpEnTete.Margin = new System.Windows.Forms.Padding(4);
            this.grpEnTete.Name = "grpEnTete";
            this.grpEnTete.Padding = new System.Windows.Forms.Padding(4);
            this.grpEnTete.Size = new System.Drawing.Size(1341, 110);
            this.grpEnTete.TabIndex = 15;
            this.grpEnTete.TabStop = false;
            // 
            // pbgif1
            // 
            this.pbgif1.Image = ((System.Drawing.Image)(resources.GetObject("pbgif1.Image")));
            this.pbgif1.Location = new System.Drawing.Point(114, 17);
            this.pbgif1.Name = "pbgif1";
            this.pbgif1.Size = new System.Drawing.Size(206, 86);
            this.pbgif1.TabIndex = 13;
            this.pbgif1.TabStop = false;
            // 
            // pbgif2
            // 
            this.pbgif2.Image = ((System.Drawing.Image)(resources.GetObject("pbgif2.Image")));
            this.pbgif2.Location = new System.Drawing.Point(1128, 17);
            this.pbgif2.Name = "pbgif2";
            this.pbgif2.Size = new System.Drawing.Size(206, 86);
            this.pbgif2.TabIndex = 14;
            this.pbgif2.TabStop = false;
            // 
            // btnFermer
            // 
            this.btnFermer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.btnFermer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.btnFermer.ForeColor = System.Drawing.Color.White;
            this.btnFermer.Location = new System.Drawing.Point(1056, 948);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(299, 34);
            this.btnFermer.TabIndex = 15;
            this.btnFermer.Text = "Fermer la page sans sauvegarder";
            this.btnFermer.UseVisualStyleBackColor = false;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // creationMission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1401, 994);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.grpEnTete);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grp_infos_sinistre);
            this.Name = "creationMission";
            this.Text = "création d\'une nouvelle mission";
            this.Load += new System.EventHandler(this.creationMission_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grp_infos_sinistre.ResumeLayout(false);
            this.grp_infos_sinistre.PerformLayout();
            this.grpEnTete.ResumeLayout(false);
            this.grpEnTete.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbgif1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbgif2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cbo_caserne;
        private System.Windows.Forms.ComboBox cbo_sinistre;
        private System.Windows.Forms.Label lbl_caserne;
        private System.Windows.Forms.Button btn_reset;
        private System.Windows.Forms.Button btn_creation;
        private System.Windows.Forms.Label lbl_type;
        private System.Windows.Forms.GroupBox grp_infos_sinistre;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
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
    }
}