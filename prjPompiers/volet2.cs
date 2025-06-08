using System;
using System.Collections.Generic;
using System.Collections.Specialized;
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

        affectation_mission uc = new affectation_mission();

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

        private DataTable VerifierDisponibiliteEngins(int idCaserne, Dictionary<string, int> enginsRequis)
        {
            List<DataRow> enginsSelectionne = new List<DataRow>();
            foreach (KeyValuePair<string, int> enginDemande in enginsRequis)
            {
                DataRow[] dt = MesDatas.DsGlobal.Tables["Engin"].Select($"codeTypeEngin = '{enginDemande.Key}' AND idCaserne = {idCaserne} AND enMission = 0 AND enPanne = 0");
                enginsSelectionne.AddRange(dt.Take(enginDemande.Value));
            }
            DataTable dtEnginsSelectionne = enginsSelectionne.CopyToDataTable();
            return dtEnginsSelectionne;
        }


        private DataTable TrouverPompiersPourEngins(DataTable enginsSelectionne, int idCaserne)
        {
            Dictionary<int, int[]> dicHab = new Dictionary<int, int[]>();  // hab : [nombreTotal, nombreChoisi]

            foreach (DataRow engin in enginsSelectionne.Rows)
            {
                DataRow[] dt = MesDatas.DsGlobal.Tables["Embarquer"].Select($"codeTypeEngin = '{engin["codeTypeEngin"]}'");
                foreach (DataRow ligne in dt)
                {
                    if (dicHab.ContainsKey(Convert.ToInt32(ligne["idHabilitation"])))
                    {
                        dicHab[Convert.ToInt32(ligne["idHabilitation"])][0] += Convert.ToInt32(ligne["nombre"]);
                    }
                    else
                    {
                        dicHab.Add(Convert.ToInt32(ligne["idHabilitation"]), new int[2] { Convert.ToInt32(ligne["nombre"]), 0 });
                    }
                }
            }

            List<DataRow> habilitationsPompiers = new List<DataRow>();
            int nombreTotalPompiers = 0;
            foreach (int hab in dicHab.Keys)
            {
                nombreTotalPompiers += dicHab[hab][0];

                DataRow[] dt = MesDatas.DsGlobal.Tables["Passer"].Select($"idHabilitation = {hab}");
                habilitationsPompiers.AddRange(dt);
            }
            DataTable dtHabiliationsPompiers = habilitationsPompiers.CopyToDataTable();

            List<DataRow> habilitationsPompiersCaserne = new List<DataRow>();
            foreach (DataRow affectation in MesDatas.DsGlobal.Tables["Affectation"].Select($"dateFin is NULL AND idCaserne = {idCaserne}"))
            {
                DataRow[] row = dtHabiliationsPompiers.Select($"matriculePompier = {affectation["matriculePompier"]}");
                if (row != null)
                {
                    habilitationsPompiersCaserne.AddRange(row);
                }
            }

            List<DataRow> final = new List<DataRow>();
            List<int> matriculesPrises = new List<int>();
            foreach (DataRow ligne in habilitationsPompiersCaserne)
            {
                int matricule = Convert.ToInt32(ligne["matriculePompier"]);
                DataRow[] pompierInfos = MesDatas.DsGlobal.Tables["Pompier"].Select($"matricule = {matricule}");
                if (pompierInfos.Length == 0) continue;
                if (Convert.ToBoolean(pompierInfos[0]["enMission"]) || Convert.ToBoolean(pompierInfos[0]["enConge"])) continue;

                if (!matriculesPrises.Contains(matricule))
                {
                    if (dicHab[Convert.ToInt32(ligne["idHabilitation"])][1] < dicHab[Convert.ToInt32(ligne["idHabilitation"])][0])
                    {
                        dicHab[Convert.ToInt32(ligne["idHabilitation"])][1]++;
                        matriculesPrises.Add(matricule);
                        final.Add(ligne);
                    }
                }
            }
            // Vérifie que chaque habilitation a été remplie
            foreach (int hab in dicHab.Keys)
            {
                if (dicHab[hab][1] < dicHab[hab][0])
                {
                    MessageBox.Show($"Pas assez de pompiers disponibles pour l'habilitation {hab}");
                    return null;
                }
            }


            DataTable dtFinal = final.CopyToDataTable();
            dtFinal.Columns.Remove("dateObtention");

            return dtFinal;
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

                //vérification des engins             
                DataTable enginsSelectionne = VerifierDisponibiliteEngins(idCaserne, enginsDemandes);
                //affichage test du datatable
                string messages = "Contenu du DataTable :\n\n";

                foreach (DataRow lignes in enginsSelectionne.Rows)
                {
                    foreach (DataColumn colonnes in enginsSelectionne.Columns)
                    {
                        messages += colonnes.ColumnName + " : " + lignes[colonnes].ToString() + "    ";
                    }
                    messages += "\n";
                }
                
                MessageBox.Show(messages);
                //suite
                bool enginsok = false;
                foreach (KeyValuePair<string, int> besoin in enginsDemandes)
                {
                    string code = besoin.Key;
                    int nbRequis = besoin.Value;
                    int nbTrouves = 0;
                    foreach (DataRow ligne in enginsSelectionne.Rows)
                    {
                        string codeEngin = ligne["codeTypeEngin"].ToString();
                        if (codeEngin == code)
                        {
                            nbTrouves ++;
                        }
                    }
                    if (nbTrouves < nbRequis)
                    {
                        enginsok = true;
                        break;
                    }
                }
                if (enginsok==true)
                {
                    MessageBox.Show("Mission annulée : il n'y a pas assez de véhicules dans cette caserne.");
                    return;
                }

                //vérification des pompiers
                
                DataTable pompiers = TrouverPompiersPourEngins(enginsSelectionne, idCaserne);
                string messagess = "👨‍🚒 Pompiers affectés :\n\n";

                foreach (DataRow row in pompiers.Rows)
                {
                    string id = row["matriculePompier"].ToString();
                    string prenom = row["idHabilitation"].ToString();

                    messagess += "- " + prenom + " (ID " + id + ")\n";
                }

                MessageBox.Show(messagess, "Liste des pompiers", MessageBoxButtons.OK, MessageBoxIcon.Information);

                /*
                if (assezdepompiers==false)
                {
                    MessageBox.Show("Mission annulée : il n'y a pas assez de pompiers dans cette caserne.");
                    return;
                }  */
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
