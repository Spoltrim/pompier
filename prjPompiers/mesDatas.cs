using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SQLite;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace prjPompiers
{
    public class MesDatas
    {
        private static DataSet dsGlobal = new DataSet();

        public static DataSet DsGlobal { get { return MesDatas.dsGlobal; } }

        public static void ChargerToutesLesTables(SQLiteConnection connec)
        {
            dsGlobal.Tables.Clear(); // on vide tout au cas où

            List<string> tables = new List<string>
            {
                "Admin",
                "Affectation",
                "Caserne",
                "Embarquer",
                "Engin",
                "Grade",
                "Habilitation",
                "Mission",
                "Mobiliser",
                "NatureSinistre",
                "Necessiter",
                "PartirAvec",
                "Passer",
                "Pompier",
                "TypeEngin"
            };

            // Crée un DataTable nommé comme la table SQL
            foreach (string table in tables)
            {
                string sql = $"SELECT * FROM {table}";
                SQLiteDataAdapter da = new SQLiteDataAdapter(sql, connec);
                da.Fill(dsGlobal, table); 
            }
        }
    }
}
