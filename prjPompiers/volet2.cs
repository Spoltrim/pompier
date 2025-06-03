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

        private DataTable dtNecessiter;
        private SQLiteDataAdapter adaptateurNecessiter;

        private DataTable dtEngins;
        private SQLiteDataAdapter adaptateurEngins;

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

            //chargement de la table Necessiter
            adaptateurNecessiter = new SQLiteDataAdapter("SELECT * FROM Necessiter", Connexion.Connec);
            dtNecessiter = new DataTable();
            adaptateurNecessiter.Fill(dtNecessiter);

            //charger les engins disponibles par caserne
            adaptateurEngins = new SQLiteDataAdapter("SELECT * FROM Engin WHERE enMission = 0 AND enPanne = 0", Connexion.Connec);
            dtEngins = new DataTable();
            adaptateurEngins.Fill(dtEngins);
        }

        private bool VerifierDisponibiliteEngins(int idCaserne, Dictionary<string, int> enginsRequis, out List<int> enginsAffectes)
        {
            enginsAffectes = new List<int>();

            foreach (var enginDemande in enginsRequis)
            {
                string codeType = enginDemande.Key;
                int quantite = enginDemande.Value;

                // Récupère tous les engins disponibles dans la caserne avec ce code
                var enginsTrouves = dtEngins.AsEnumerable()
                    .Where(e => Convert.ToInt32(e["idCaserne"]) == idCaserne
                             && e["type"].ToString() == codeType)
                    .Take(quantite)
                    .ToList();

                // Si pas assez d'engins disponibles, la mission est annulée
                if (enginsTrouves.Count < quantite)
                {
                    MessageBox.Show("Mission annulée : pas assez de " + codeType + " disponibles.", "Engins manquants", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // On enregistre les ID des engins retenus
                foreach (var engin in enginsTrouves)
                {
                    enginsAffectes.Add(Convert.ToInt32(engin["id"]));
                }
            }

            return true;
        }
        private Dictionary<string, int> ObtenirEnginsNecessaires(int idTypeSinistre)
        {
            // Renvoie : codeTypeEngin → nombre requis
            return dtNecessiter.AsEnumerable()
                .Where(row => Convert.ToInt32(row["idNatureSinistre"]) == idTypeSinistre)
                .GroupBy(row => row["codeTypeEngin"].ToString())
                .ToDictionary(g => g.Key, g => g.Sum(r => Convert.ToInt32(r["nombre"])));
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

        private void btn_creation_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_raison.Text) || string.IsNullOrWhiteSpace(txt_rue.Text) || string.IsNullOrWhiteSpace(txt_cp.Text) ||
                string.IsNullOrWhiteSpace(txt_ville.Text) || cbo_sinistre.SelectedIndex == -1 || cbo_caserne.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez remplir tous les champs avant de créer la mission.", "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                // Affiche le formulaire de chargement
                loading frm = new loading();
                DialogResult dr = frm.ShowDialog();
                try
                {
                    SQLiteCommand ajout = new SQLiteCommand(Connexion.Connec);
                    ajout.CommandText = @"INSERT INTO Mission 
                        (id, dateHeureDepart, motifAppel, adresse, cp, ville, terminee, idNatureSinistre, idCaserne)
                        VALUES (@id, @date, @motif, @adresse, @cp, @ville, @terminee, @idSinistre, @idCaserne)";

                    ajout.Parameters.AddWithValue("@id", Convert.ToInt32(lbl_num_mission.Text));
                    ajout.Parameters.AddWithValue("@date", lbl_date.Text + " " + lbl_heure.Text);
                    ajout.Parameters.AddWithValue("@motif", txt_raison.Text);
                    ajout.Parameters.AddWithValue("@adresse", txt_rue.Text);
                    ajout.Parameters.AddWithValue("@cp", txt_cp.Text);
                    ajout.Parameters.AddWithValue("@ville", txt_ville.Text);
                    ajout.Parameters.AddWithValue("@terminee", 0);
                    ajout.Parameters.AddWithValue("@idSinistre", Convert.ToInt32(cbo_sinistre.SelectedValue));
                    ajout.Parameters.AddWithValue("@idCaserne", Convert.ToInt32(cbo_caserne.SelectedValue));

                    //execution de la commande sql
                    ajout.ExecuteNonQuery();

                    //choix des engins
                    int idSinistre = Convert.ToInt32(cbo_sinistre.SelectedValue);
                    var enginsRequis = ObtenirEnginsNecessaires(idSinistre);
                    int idCaserne = Convert.ToInt32(cbo_caserne.SelectedValue);

                    string msg = "Engins requis pour sinistre " + idSinistre + " :\n";
                    foreach (var engin in enginsRequis)
                    {
                        msg += "- " + engin.Key + " x" + engin.Value + "\n";
                    }
                    MessageBox.Show(msg);

                    Dictionary<string, int> enginsDemandes = ObtenirEnginsNecessaires(idSinistre);
                    List<int> enginsAffectes;

                    bool ok = VerifierDisponibiliteEngins(idCaserne, enginsDemandes, out enginsAffectes);
                    if (!ok)
                    {
                        MessageBox.Show(
                            "🚫 Mission annulée :\nPas assez d'engins disponibles dans la caserne sélectionnée.",
                            "Mission annulée",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                        return;
                    }

                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message);
                }
            }
        }
    }
}