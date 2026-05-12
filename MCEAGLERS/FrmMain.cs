using System;
using System.Windows.Forms;

namespace MCEAGLERS
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            pnlTakvim.Visible = false;
        }

        private void btnCV_Click(object sender, EventArgs e)
        {
            FrmCV frmCV = new FrmCV();
            frmCV.Show();
            this.Hide();
        }

        private void btnPersonel_Click(object sender, EventArgs e)
        {
            FrmPersonel frmPersonel = new FrmPersonel();
            frmPersonel.Show();
            this.Hide();
        }

        private void btnMaas_Click(object sender, EventArgs e)
        {            
            FrmMaas frmMaas = new FrmMaas();
            frmMaas.Show();
            this.Hide();
        }

        private void btnIzin_Click(object sender, EventArgs e)
        {
            FrmIzinler frmIzinler = new FrmIzinler();
            frmIzinler.Show();
            this.Hide();
        }


        private void btnShift_Click(object sender, EventArgs e)
        {
            FrmShift frmShift = new FrmShift();
            frmShift.Show();
            this.Hide();
        }

        private void btnTakvim_Click(object sender, EventArgs e)
        {
            FrmMain frmMain = new FrmMain();
            frmMain.Enabled = false;
            pnlTakvim.Visible = true;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin();
            frmLogin.Show();
            this.Close();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }
    }
}
