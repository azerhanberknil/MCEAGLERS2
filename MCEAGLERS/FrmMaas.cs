using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MCEAGLERS
{
    public partial class FrmMaas : Form
    {
        public FrmMaas()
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

        private void FrmMaas_Load(object sender, EventArgs e)
        {
            dataGridMaas.DataSource = db.SP_CALISANMAASLARI();
        }
    }
}
