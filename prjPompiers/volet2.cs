using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prjPompiers
{
    public partial class creationMission : Form
    {
        private DataTable dtMissions;
        private SQLiteDataAdapter adaptateurMissions;

        private DataTable dtSinistres;
        private SQLiteDataAdapter adaptateurSinistre;

        private DataTable dtCaserne;
        private SQLiteDataAdapter adaptateurCaserne;

        public creationMission()
        {
            InitializeComponent();
        }

        private void creationMission_Load(object sender, EventArgs e)
        {
            //this.Size = Screen.PrimaryScreen.WorkingArea.Size;
            this.Location = Screen.PrimaryScreen.WorkingArea.Location;

            txt_raison.Focus();

            //affichage des gifs
            pbgif1.SizeMode = PictureBoxSizeMode.StretchImage;
            pbgif2.SizeMode = PictureBoxSizeMode.StretchImage;

            //empecher le fait de pouvoir écrire dans les cbo's
            cbo_caserne.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_sinistre.DropDownStyle = ComboBoxStyle.DropDownList;

            //chargement numero de mission
            adaptateurMissions = new SQLiteDataAdapter("SELECT * FROM Mission", Connexion.Connec);
            dtMissions = new DataTable();
            adaptateurMissions.Fill(dtMissions);

            int numeroTemp = dtMissions.Rows.Count + 1;
            lbl_num_mission.Text = numeroTemp.ToString();

            //chargement de l'heure et de la date
            lbl_date.Text = DateTime.Now.ToString("yyyy-MM-dd");
            lbl_heure.Text = DateTime.Now.ToString("HH:mm");

            //chargement cbo pour les types de sinistres
            adaptateurSinistre = new SQLiteDataAdapter("SELECT id, libelle FROM NatureSinistre", Connexion.Connec);
            dtSinistres = new DataTable();
            adaptateurSinistre.Fill(dtSinistres);

            cbo_sinistre.DataSource = dtSinistres;
            cbo_sinistre.DisplayMember = "libelle";
            cbo_sinistre.ValueMember = "id";

            //chargement cbo pour les casernes
            adaptateurCaserne = new SQLiteDataAdapter("SELECT id, nom FROM Caserne", Connexion.Connec);
            dtCaserne = new DataTable();
            adaptateurCaserne.Fill(dtCaserne);

            cbo_caserne.DataSource = dtCaserne;
            cbo_caserne.DisplayMember = "nom";
            cbo_caserne.ValueMember = "id";

            //affichage des cbo
            cbo_sinistre.SelectedIndex = -1;
            cbo_caserne.SelectedIndex = -1;
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_cp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            txt_rue.Text = "";
            txt_cp.Text = "";
            txt_ville.Text = "";
            txt_raison.Text = "";

            cbo_sinistre.SelectedIndex = -1;
            cbo_caserne.SelectedIndex = -1;
            txt_raison.Focus();
        }

        private void btn_creation_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_raison.Text) || string.IsNullOrWhiteSpace(txt_rue.Text) || string.IsNullOrWhiteSpace(txt_cp.Text) ||
                string.IsNullOrWhiteSpace(txt_ville.Text) || cbo_sinistre.SelectedIndex == -1 || cbo_caserne.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez remplir tous les champs avant de créer la mission.", "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    SQLiteCommand cmd = new SQLiteCommand(Connexion.Connec);
                    cmd.CommandText = @"INSERT INTO Mission 
                        (id, dateHeureDepart, motifAppel, adresse, cp, ville, terminee, idNatureSinistre, idCaserne)
                        VALUES (@id, @date, @motif, @adresse, @cp, @ville, @terminee, @idSinistre, @idCaserne)";

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(lbl_num_mission.Text));
                    cmd.Parameters.AddWithValue("@date", lbl_date.Text + " " + lbl_heure.Text);
                    cmd.Parameters.AddWithValue("@motif", txt_raison.Text);
                    cmd.Parameters.AddWithValue("@adresse", txt_rue.Text);
                    cmd.Parameters.AddWithValue("@cp", txt_cp.Text);
                    cmd.Parameters.AddWithValue("@ville", txt_ville.Text);
                    cmd.Parameters.AddWithValue("@terminee", 0);
                    cmd.Parameters.AddWithValue("@idSinistre", Convert.ToInt32(cbo_sinistre.SelectedValue));
                    cmd.Parameters.AddWithValue("@idCaserne", Convert.ToInt32(cbo_caserne.SelectedValue));
                    
                    cmd.ExecuteNonQuery(); //éxecution de la commande sql                    

                    //affiche du formulaire de chargement
                    loading formu = new loading();
                    DialogResult dr = formu.ShowDialog();
                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message);
                }
            }
        }
    }
}
