using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace prjPompiers
{
    public partial class affectation_mission : UserControl
    {
        private int idCasernePreferee;
        private int idTypeSinistre;
        public affectation_mission()
        {
            InitializeComponent();
        }

        public void Initialiser(int idCaserne, int idTypeSynistre)
        {
            idCasernePreferee = idCaserne;
            idTypeSinistre = idTypeSynistre;

            flpEngins.Controls.Clear();
            flpPompiers.Controls.Clear();

            // Récupère les engins requis pour ce type de sinistre
            List<int> enginsRequis = ObtenirEnginsNecessaires(idTypeSinistre);

            // Charge les engins disponibles dans la caserne préférée
            DataTable engins = ObtenirEnginsDisponibles(idCaserne);

            bool tousEnginsTrouves = true;

            // Vérifie si tous les engins requis sont disponibles
            foreach (int id in enginsRequis)
            {
                DataRow engin = engins.AsEnumerable().FirstOrDefault(r => (int)r["id"] == id);
                if (engin == null)
                {
                    tousEnginsTrouves = false;
                    break;
                }

                // Ajoute l'engin au visuel (sous forme de panel + label)
                var panel = new Panel { Width = flpEngins.Width - 25, Height = 35 };
                panel.Controls.Add(new Label
                {
                    Text = $"{engin["nom"]} ({engin["type"]})",
                    Dock = DockStyle.Fill
                });
                flpEngins.Controls.Add(panel);
            }

            // Si au moins un engin est manquant, tester les autres casernes
            if (!tousEnginsTrouves)
            {
                foreach (int autreCaserne in ObtenirAutresCaserne(idCaserne))
                {
                    engins = ObtenirEnginsDisponibles(autreCaserne);
                    if (enginsRequis.All(id => engins.AsEnumerable().Any(r => (int)r["id"] == id)))
                    {
                        // Caserne alternative trouvée
                        idCasernePreferee = autreCaserne;
                        flpEngins.Controls.Clear();

                        // Affiche les engins trouvés dans cette nouvelle caserne
                        foreach (int id in enginsRequis)
                        {
                            var row = engins.AsEnumerable().First(r => (int)r["id"] == id);
                            var panel = new Panel { Width = flpEngins.Width - 25, Height = 35 };
                            panel.Controls.Add(new Label
                            {
                                Text = $"{row["nom"]} ({row["type"]})",
                                Dock = DockStyle.Fill
                            });
                            flpEngins.Controls.Add(panel);
                        }

                        tousEnginsTrouves = true;
                        break;
                    }
                }
            }

            // Si aucun ensemble de caserne ne possède tous les engins requis : mission annulée
            if (!tousEnginsTrouves)
            {
                this.Enabled = false;
                return;
            }

            // Affiche la liste des pompiers disponibles avec les bonnes habilitations
            DataTable pompiers = ObtenirPompiersDisponibles(idCasernePreferee, enginsRequis);
            foreach (DataRow row in pompiers.Rows)
            {
                flpPompiers.Controls.Add(new CheckBox
                {
                    Text = $"{row["nom"]} {row["prenom"]} - {row["habilitation"]}",
                    Tag = row["id"],
                    AutoSize = true
                });
            }

        }



        private List<int> ObtenirEnginsNecessaires(int idTypeSinistre)
        {
            return new List<int> { 1, 2 }; // Exemple
        }

        private DataTable ObtenirEnginsDisponibles(int idCaserne)
        {
            return new DataTable();
        }

        private DataTable ObtenirPompiersDisponibles(int idCaserne, List<int> idEngins)
        {
            return new DataTable();
        }

        private List<int> ObtenirAutresCaserne(int idExclue)
        {
            return new List<int> { 2, 3, 4 }.Where(id => id != idExclue).ToList();
        }

    }
}
