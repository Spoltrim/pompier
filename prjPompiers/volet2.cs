using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prjPompiers
{
    public partial class creationMission : Form
    {
        private DataTable dtEngins;
        private DataTable dtPompiers;
        private DataTable dtNecessiter;
        private DataTable dtEmbarquer;

        public creationMission()
        {
            InitializeComponent();
        }

        private void creationMission_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.Location = Screen.PrimaryScreen.WorkingArea.Location;
            txt_raison.Focus();

            pbgif1.SizeMode = PictureBoxSizeMode.StretchImage;
            pbgif2.SizeMode = PictureBoxSizeMode.StretchImage;
            pbgif3.SizeMode = PictureBoxSizeMode.StretchImage;

            cbo_caserne.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_sinistre.DropDownStyle = ComboBoxStyle.DropDownList;

            // Liaison locale aux tables globales
            dtEngins = MesDatas.DsGlobal.Tables["Engin"];
            dtPompiers = MesDatas.DsGlobal.Tables["Pompier"];
            dtNecessiter = MesDatas.DsGlobal.Tables["Necessiter"];
            dtEmbarquer = MesDatas.DsGlobal.Tables["Embarquer"];

            // Combo sinistres
            cbo_sinistre.DataSource = MesDatas.DsGlobal.Tables["NatureSinistre"];
            cbo_sinistre.DisplayMember = "libelle";
            cbo_sinistre.ValueMember = "id";

            // Combo casernes
            cbo_caserne.DataSource = MesDatas.DsGlobal.Tables["Caserne"];
            cbo_caserne.DisplayMember = "nom";
            cbo_caserne.ValueMember = "id";

            cbo_sinistre.SelectedIndex = -1;
            cbo_caserne.SelectedIndex = -1;

            // Numéro mission
            lbl_num_mission.Text = (MesDatas.DsGlobal.Tables["Mission"].Rows.Count + 1).ToString();
            lbl_date.Text = DateTime.Now.ToString("yyyy-MM-dd");
            lbl_heure.Text = DateTime.Now.ToString("HH:mm");
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_cp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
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

        private Dictionary<string, int> ObtenirEnginsNecessaires(int idTypeSinistre)
        {
            return dtNecessiter.AsEnumerable()
                .Where(row => Convert.ToInt32(row["idNatureSinistre"]) == idTypeSinistre)
                .GroupBy(row => row["codeTypeEngin"].ToString())
                .ToDictionary(g => g.Key, g => g.Sum(r => Convert.ToInt32(r["nombre"])));
        }

        private bool VerifierDisponibiliteEngins(int idCaserne, Dictionary<string, int> enginsRequis, out List<int> enginsAffectes)
        {
            enginsAffectes = new List<int>();

            foreach (var engin in enginsRequis)
            {
                string code = engin.Key;
                int nb = engin.Value;

                var disponibles = dtEngins.AsEnumerable()
                    .Where(r => Convert.ToInt32(r["idCaserne"]) == idCaserne &&
                                r["type"].ToString() == code &&
                                Convert.ToInt32(r["enMission"]) == 0 &&
                                Convert.ToInt32(r["enPanne"]) == 0)
                    .Take(nb)
                    .ToList();

                if (disponibles.Count < nb)
                    return false;

                enginsAffectes.AddRange(disponibles.Select(r => Convert.ToInt32(r["id"])));
            }

            return true;
        }

        private List<int> TrouverPompiersPourEngins(List<int> engins, int idCaserne, out bool annulee)
        {
            annulee = false;
            List<int> result = new List<int>();

            foreach (int id in engins)
            {
                string code = dtEngins.AsEnumerable().First(r => Convert.ToInt32(r["id"]) == id)["type"].ToString();

                var habilitations = dtEmbarquer.AsEnumerable()
                    .Where(r => r["codeTypeEngin"].ToString() == code)
                    .Select(r => Convert.ToInt32(r["idHabilitation"]))
                    .ToList();

                var pompier = dtPompiers.AsEnumerable().FirstOrDefault(p =>
                    Convert.ToInt32(p["idCaserne"]) == idCaserne &&
                    Convert.ToInt32(p["enMission"]) == 0 &&
                    Convert.ToInt32(p["enConge"]) == 0 &&
                    habilitations.Contains(Convert.ToInt32(p["idHabilitation"])));

                if (pompier == null)
                {
                    annulee = true;
                    return new List<int>();
                }

                result.Add(Convert.ToInt32(pompier["id"]));
            }

            return result;
        }

        private async void btn_creation_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_raison.Text) || string.IsNullOrWhiteSpace(txt_rue.Text) ||
                string.IsNullOrWhiteSpace(txt_cp.Text) || string.IsNullOrWhiteSpace(txt_ville.Text) ||
                cbo_sinistre.SelectedIndex == -1 || cbo_caserne.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            loading frm = new loading();
            frm.Show();
            await Task.Delay(1500);
            frm.Close();

            int idMission = Convert.ToInt32(lbl_num_mission.Text);
            string date = lbl_date.Text + " " + lbl_heure.Text;
            int idSinistre = Convert.ToInt32(cbo_sinistre.SelectedValue);
            int idCaserne = Convert.ToInt32(cbo_caserne.SelectedValue);

            try
            {
                /*
                using (SQLiteConnection cnx = new SQLiteConnection(Connexion.Connec.ConnectionString))
                {
                    cnx.Open();

                    using (SQLiteCommand cmd = new SQLiteCommand(cnx))
                    {
                        cmd.CommandText = @"INSERT INTO Mission 
                            (id, dateHeureDepart, motifAppel, adresse, cp, ville, terminee, idNatureSinistre, idCaserne)
                            VALUES (@id, @date, @motif, @adresse, @cp, @ville, 0, @sinistre, @caserne)";

                        cmd.Parameters.AddWithValue("@id", idMission);
                        cmd.Parameters.AddWithValue("@date", date);
                        cmd.Parameters.AddWithValue("@motif", txt_raison.Text);
                        cmd.Parameters.AddWithValue("@adresse", txt_rue.Text);
                        cmd.Parameters.AddWithValue("@cp", txt_cp.Text);
                        cmd.Parameters.AddWithValue("@ville", txt_ville.Text);
                        cmd.Parameters.AddWithValue("@sinistre", idSinistre);
                        cmd.Parameters.AddWithValue("@caserne", idCaserne);

                        cmd.ExecuteNonQuery();
                    }
                    cnx.Close();
                }
                */
                var enginsDemandes = ObtenirEnginsNecessaires(idSinistre);

                if (!VerifierDisponibiliteEngins(idCaserne, enginsDemandes, out List<int> enginsAffectes))
                {
                    MessageBox.Show("🚫 Mission annulée : pas assez d'engins.");
                    return;
                }

                var pompiers = TrouverPompiersPourEngins(enginsAffectes, idCaserne, out bool annulee);
                if (annulee)
                {
                    MessageBox.Show("🚫 Mission annulée : pompiers insuffisants.");
                    return;
                }

                string recap = $"✅ Mission {idMission} créée\n\n🚒 Engins :\n";
                foreach (int id in enginsAffectes)
                {
                    DataRow r = dtEngins.AsEnumerable().FirstOrDefault(x => Convert.ToInt32(x["id"]) == id);
                    if (r != null)
                        recap += "- " + r["type"] + " (ID " + id + ")\n";
                }

                recap += "\n👨‍🚒 Pompiers :\n";
                foreach (int id in pompiers)
                {
                    DataRow p = dtPompiers.AsEnumerable().FirstOrDefault(x => Convert.ToInt32(x["id"]) == id);
                    if (p != null)
                        recap += "- " + p["prenom"] + " " + p["nom"] + " (ID " + id + ")\n";
                }

                MessageBox.Show(recap, "Affectation automatique", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
