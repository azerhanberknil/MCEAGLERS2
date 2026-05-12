using MCEAGLERS.PersonelBilgiFormlar;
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
    public partial class FrmPersonel : Form
    {
        public FrmPersonel()
        {
            InitializeComponent();
        }
        private void btnOzluk_Click(object sender, EventArgs e)
        {            
            FrmOzluk frmOzluk = new FrmOzluk();
            frmOzluk.Show();
            this.Hide();
        }

        private void btnDepartman_Click(object sender, EventArgs e)
        {
            FrmDepartman frmDepartman = new FrmDepartman();
            frmDepartman.Show();
            this.Hide();
        }

        private void btnKullanici_Click(object sender, EventArgs e)
        {
            FrmKullanici frmKullanici = new FrmKullanici();
            frmKullanici.Show();
            this.Hide();
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            FrmMain frmMain = new FrmMain();
            frmMain.Show();
            this.Close();
        }
    }
}
