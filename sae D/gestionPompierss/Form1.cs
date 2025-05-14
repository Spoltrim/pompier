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

namespace gestionPompierss
{
    public partial class frmGestion : Form
    {
        public frmGestion()
        {
            InitializeComponent();
        }

        private void frmGestion_Load(object sender, EventArgs e)
        {
           // Console.WriteLine(Connexion.Connec.State.ToString());
            pbGIF.Image = Image.FromFile("C:\\Users\\sarahw\\Documents\\cours\\A21\\pompiers\\sae D\\gif_pompier.gif");
            pbGIF.SizeMode = PictureBoxSizeMode.StretchImage;
            pbretour.Image = Image.FromFile("C:\\Users\\sarahw\\Documents\\cours\\A21\\pompiers\\sae D\\btnretour.jpg");
            pbretour.SizeMode = PictureBoxSizeMode.StretchImage;
            pbajout.Image = Image.FromFile("C:\\Users\\sarahw\\Documents\\cours\\A21\\pompiers\\sae D\\imageajout.jpg");
            pbajout.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void btninfos_Click(object sender, EventArgs e)
        {
            btninfos.Visible = false;
            grbinfos.Visible = true;
        }

        
    }
}
