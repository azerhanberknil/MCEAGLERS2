using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MCEAGLERS.PersonelBilgiFormlar
{
    public partial class FrmKullanici : Form
    {
        public FrmKullanici()
        {
            InitializeComponent();
        }

         mceaglersDBEntities db = new mceaglersDBEntities();

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            FrmMain frmMain = new FrmMain();
            frmMain.Show();
            this.Close();
        }

        private void FrmKullanici_Load(object sender, EventArgs e)
        {
            dataGridLogin.DataSource = db.SP_KULLANICITABLOSU();
        }
    }
}
