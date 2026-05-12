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
    public partial class FrmDepartman : Form
    {
        public FrmDepartman()
        {
            InitializeComponent();
        }

        mceaglersDBEntities db = new mceaglersDBEntities();

        private void FrmDepartman_Load(object sender, EventArgs e)
        {
            dataGridDepartman.DataSource = db.SP_DEPARTMANBILGISI();
        }
    }
}
