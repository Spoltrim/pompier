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
        private DataTable dtTypeEngin;
        private DataTable dtPasser;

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
            dtTypeEngin = MesDatas.DsGlobal.Tables["TypeEngin"];
            dtPasser = MesDatas.DsGlobal.Tables["Passer"];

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
            //dictionnaire qui stocke le code de l'engin et le nombre nécéssaire de ceux ci
            Dictionary<string, int> engins = new Dictionary<string, int>();
            //récupération des infos nécéssaires
            foreach (DataRow ligne in dtNecessiter.Rows)
            {
                int idSinistre = Convert.ToInt32(ligne["idNatureSinistre"]);
                if (idSinistre == idTypeSinistre)
                {
                    string codeEngin = ligne["codeTypeEngin"].ToString();
                    int nombrenecessaire = Convert.ToInt32(ligne["nombre"]);
                    if (engins.ContainsKey(codeEngin))
                    {
                        engins[codeEngin] += nombrenecessaire;
                    }
                    else 
                    {
                        engins.Add(codeEngin, nombrenecessaire);
                    }
                }
            }
            //retourner tous les engins nécéssaires
            return engins;
        }

        private bool VerifierDisponibiliteEngins(int idCaserne, Dictionary<string, int> enginsRequis, out List<string> enginsAffectes)
        {
            enginsAffectes = new List<string>();
            HashSet<string> enginsDejaAffectes = new HashSet<string>();

            foreach (KeyValuePair<string, int> enginDemande in enginsRequis)
            {

                string codeType = enginDemande.Key;
                int quantiteVoulue = enginDemande.Value;

                // DEBUG : afficher les engins disponibles pour ce type
                DataRow type = dtTypeEngin.AsEnumerable().FirstOrDefault(t => t["code"].ToString() == codeType);
                string nomType = type != null ? type["nom"].ToString() : "Inconnu";

                string debug = "🔍 Engins disponibles pour le type : " + codeType + " (" + nomType + ")\n\n";
                foreach (DataRow ligne in dtEngins.Rows)
                {
                    if (ligne["codeTypeEngin"].ToString() == codeType)
                    {
                        string numero = ligne["numero"].ToString();
                        string caserne = ligne["idCaserne"].ToString();
                        string mission = ligne["enMission"].ToString();
                        string panne = ligne["enPanne"].ToString();

                        debug += "- n°" + numero + " | caserne " + caserne + " | mission: " + mission + " | panne: " + panne + "\n";
                    }
                }
                MessageBox.Show(debug, "🔧 DEBUG TYPES ENGINS", MessageBoxButtons.OK, MessageBoxIcon.Information);



                List<string> enginsTrouves = new List<string>();

                foreach (DataRow ligne in dtEngins.Rows)
                {
                    string numeroEngin = ligne["numero"].ToString();
                    if (enginsDejaAffectes.Contains(numeroEngin))
                        continue;

                    int caserne = Convert.ToInt32(ligne["idCaserne"]);
                    string codeEngin = ligne["codeTypeEngin"].ToString();
                    int enMission = Convert.ToInt32(ligne["enMission"]);
                    int enPanne = Convert.ToInt32(ligne["enPanne"]);

                    if (caserne == idCaserne && codeEngin == codeType && enMission == 0 && enPanne == 0)
                    {
                        enginsTrouves.Add(numeroEngin);
                        enginsDejaAffectes.Add(numeroEngin);

                        if (enginsTrouves.Count == quantiteVoulue)
                            break;
                    }
                }

                if (enginsTrouves.Count < quantiteVoulue)
                    return false;

                enginsAffectes.AddRange(enginsTrouves);

                string debugag = "🔍 Engins affectés dans VerifierDisponibiliteEngins :\n";
                foreach (string numero in enginsTrouves)
                {
                    var engin = dtEngins.AsEnumerable().FirstOrDefault(r => r["numero"].ToString() == numero);
                    if (engin != null)
                    {
                        string code = engin["codeTypeEngin"].ToString();
                        var nom = dtTypeEngin.AsEnumerable().FirstOrDefault(t => t["code"].ToString() == code)?["nom"].ToString();
                        debugag += "- " + nom + " (n° " + numero + ")\n";
                    }
                }
                MessageBox.Show(debugag, "DEBUG TYPE ENGINS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (enginsAffectes.Count > 0)
            {
                string message = "🚒 Engins affectés :\n\n";
                foreach (string numero in enginsAffectes)
                {
                    // On cherche l'engin par son numéro
                    DataRow engin = dtEngins.AsEnumerable().FirstOrDefault(e => e["numero"].ToString() == numero);
                    if (engin != null)
                    {
                        string codeType = engin["codeTypeEngin"].ToString();

                        // On cherche le nom du type d'engin
                        DataRow type = dtTypeEngin.AsEnumerable().FirstOrDefault(t => t["code"].ToString() == codeType);
                        string nomType = type != null ? type["nom"].ToString() : codeType;

                        message += "- " + nomType + " (n° " + numero + ")\n";
                    }
                }

                MessageBox.Show(message, "Engins sélectionnés", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            return true;
        }


        private List<int> TrouverPompiersPourEngins(List<string> engins, int idCaserne, out bool annulee)
        {
            annulee = false;
            List<int> pompiersAffectes = new List<int>();

            foreach (string numeroEngin in engins)
            {
                string codeType = "";
                foreach (DataRow ligne in dtEngins.Rows)
                {
                    if (ligne["numero"].ToString() == numeroEngin)
                    {
                        codeType = ligne["codeTypeEngin"].ToString();
                        break;
                    }
                }

                List<int> habilitationsRequises = new List<int>();
                foreach (DataRow ligne in dtEmbarquer.Rows)
                {
                    if (ligne["codeTypeEngin"].ToString() == codeType)
                        habilitationsRequises.Add(Convert.ToInt32(ligne["idHabilitation"]));
                }

                bool trouve = false;
                foreach (DataRow pompier in dtPompiers.Rows)
                {
                    int idPompier = Convert.ToInt32(pompier["matricule"]);
                    if (pompiersAffectes.Contains(idPompier)) continue;

                    int enMission = Convert.ToInt32(pompier["enMission"]);
                    int enConge = Convert.ToInt32(pompier["enConge"]);

                    List<int> habilitations = new List<int>();
                    foreach (DataRow passer in dtPasser.Rows)
                    {
                        if (Convert.ToInt32(passer["matriculePompier"]) == idPompier)
                            habilitations.Add(Convert.ToInt32(passer["idHabilitation"]));
                    }

                    DataRow[] lignesAffectation = MesDatas.DsGlobal.Tables["Affectation"]
                        .Select("matriculePompier = " + idPompier);
                    bool estDansBonneCaserne = lignesAffectation.Any(l => Convert.ToInt32(l["idCaserne"]) == idCaserne);

                    if (enMission == 0 && enConge == 0 && estDansBonneCaserne && habilitationsRequises.Any(h => habilitations.Contains(h)))
                    {
                        pompiersAffectes.Add(idPompier);
                        trouve = true;
                        break;
                    }
                }

                if (!trouve)
                {
                    annulee = true;
                    return new List<int>();
                }
            }

            return pompiersAffectes;
        }


        //bouton simulation de mission
        private async void btn_creation_Click_1(object sender, EventArgs e)
        {
            //pour pouvoir cliquer sur le bouton "simulation de mission" il faut que tout soit rempli
            if (string.IsNullOrWhiteSpace(txt_raison.Text) || string.IsNullOrWhiteSpace(txt_rue.Text) ||
                string.IsNullOrWhiteSpace(txt_cp.Text) || string.IsNullOrWhiteSpace(txt_ville.Text) ||
                cbo_sinistre.SelectedIndex == -1 || cbo_caserne.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                //affichage du formulaire de chargement
                loading frm = new loading();
                frm.Show();
                await Task.Delay(6000);
                frm.Close();


                int idMission = Convert.ToInt32(lbl_num_mission.Text);
                string date = lbl_date.Text + " " + lbl_heure.Text;
                int idSinistre = Convert.ToInt32(cbo_sinistre.SelectedValue);
                int idCaserne = Convert.ToInt32(cbo_caserne.SelectedValue);

                //création d'un dictionnaire pour savoir quels engins il faut pour quel type de sinistre
                Dictionary<string, int> enginsDemandes = ObtenirEnginsNecessaires(idSinistre);
                
                //affichage du dictionnaire pour test
                string message = "Contenu du dictionnaire :\n\n";
                foreach (KeyValuePair<string, int> pair in enginsDemandes)
                {
                    message += "- " + pair.Key + " : " + pair.Value + "\n";
                }
                MessageBox.Show(message, "Dictionnaire", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //
                List<string> enginsAffectes;
                bool enginsOk = VerifierDisponibiliteEngins(idCaserne, enginsDemandes, out enginsAffectes);
                if (enginsOk)
                {
                    string messages = "Engins affectés :\n";
                    foreach (string numero in enginsAffectes)
                    {
                        messages += "- " + numero + "\n";
                    }

                    MessageBox.Show(messages, "Liste des engins", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (!enginsOk)
                {
                    MessageBox.Show("🚫 Mission annulée : pas assez d'engins.");
                    return;
                }

                //
                bool missionAnnulee;
                List<int> pompiers = TrouverPompiersPourEngins(enginsAffectes, idCaserne, out missionAnnulee);

                if (missionAnnulee)
                {
                    MessageBox.Show("🚫 Mission annulée : pompiers insuffisants.");
                    return;
                }


                //recap pour test
                string recap = $"✅ Mission {idMission} créée\n\n🚒 Engins :\n";

                foreach (string numero in enginsAffectes)
                {
                    DataRow engin = dtEngins.AsEnumerable().FirstOrDefault(row => row["numero"].ToString() == numero);

                    if (engin != null)
                    {
                        string codeType = engin["codeTypeEngin"].ToString();
                        DataRow type = dtTypeEngin.AsEnumerable().FirstOrDefault(t => t["code"].ToString() == codeType);
                        string nomType = type != null ? type["nom"].ToString() : codeType;

                        recap += "- " + nomType + " (Numéro " + numero + ")\n";

                    }
                }

                recap += "\n👨‍🚒 Pompiers :\n";

                foreach (int id in pompiers)
                {
                    DataRow pompier = dtPompiers.AsEnumerable().FirstOrDefault(row => Convert.ToInt32(row["matricule"]) == id);

                    if (pompier != null)
                        recap += "- " + pompier["prenom"] + " " + pompier["nom"] + " (ID " + id + ")\n";
                }

                MessageBox.Show(recap, "Affectation automatique", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_ajout_mission_Click(object sender, EventArgs e)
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
        }
    }
}
