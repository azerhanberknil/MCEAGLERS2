using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MCEAGLERS;

namespace MCEAGLERS
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        FrmMain frmMain;
        mceaglersDBEntities db = new mceaglersDBEntities();

        bool surukle;
        Point offset;

        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }

        public bool LoginKontrol(bool girdiMi)
        {
            string sorgu = (from log in db.LOGINs where log.USERNAME == txtUserName.Text && log.USERPASSWORD == txtPass.Text select log.USERNAME).SingleOrDefault(); 
            girdiMi = false;
            if (sorgu != null)
            {
                girdiMi = true;
                return (girdiMi);
            }
            else
            {
                girdiMi = false;
                return (girdiMi);
            }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {

            if (LoginKontrol(true))
            {
                frmMain = new FrmMain();
                this.Hide();
                frmMain.Show();

            }
            else
            {
                MessageBox.Show("Yanlış Giriş Yaptın. Lütfen Tekrar Dene...", "HATALI GİRİŞ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserName.Text = "(Kulanıcı Adı Girin)";
                txtPass.Text = "(Şifre Girin)";
            }
        }

        private void FrmLogin_MouseDown(object sender, MouseEventArgs e)
        {
            surukle = true;
            offset = e.Location;
        }

        private void FrmLogin_MouseUp(object sender, MouseEventArgs e)
        {
            surukle = false;
        }

        private void FrmLogin_MouseMove(object sender, MouseEventArgs e)
        {
            if (surukle)
            {
                Point currentScreenPos = PointToScreen(e.Location);
                Location = new Point(currentScreenPos.X - offset.X, currentScreenPos.Y - offset.Y);
            }
        }
    }
}
