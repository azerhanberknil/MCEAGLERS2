using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MCEAGLERS.PersonelBilgiFormlar
{
    public partial class FrmOzluk : Form
    {
        public FrmOzluk()
        {
            InitializeComponent();
        }
        mceaglersDBEntities db = new mceaglersDBEntities();
        FrmPersonel frmPersonel = new FrmPersonel();

        private void FrmOzluk_Load(object sender, EventArgs e)
        {
            dataGridOzluk.DataSource = db.SP_OZLUKTABLOSU();
            pnlPersonelEkle.Visible = false;
            this.Enabled = true;
            this.Visible = true;
        }              
        
        public void UyeEkle()
        {
            OZLUK ozluk = new OZLUK();            
            int id = ozluk.PERSONELID;
            string ad = txtAd.Text;
            string soyad = txtSoyad.Text;
            string dogumYeri = txtDogumYeri.Text;
            string uyruk = txtUyruk.Text;
            string cinsiyet = txtCinsiyet.Text;
            string askerlik = txtAskerlik.Text;
            string egitim = txtEgitim.Text;
            string medeniHal = txtMedeniHal.Text;
            string adres = txtAdres.Text;
            string eMail = txtEmail.Text;
            string GSM = txtGSM.Text;            
            DateTime dogumTarihi = new DateTime();
            dogumTarihi = dateTimePicker1.Value.Date;
            foreach (Control item in this.Controls)
            {
                if (item is TextBox && item.Text == String.Empty)
                {
                    MessageBox.Show("Yanlış veya Eksik Bilgi Girdiniz. Tekrar Deneyin.","SIKINTI",MessageBoxButtons.OK ,MessageBoxIcon.Error);
                }
                else if (item is DateTimePicker && dogumTarihi == null)
                {
                    MessageBox.Show("Yanlış veya Eksik Bilgi Girdiniz. Tekrar Deneyin.", "SIKINTI", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    db.SP_PERSONELEKLE(id,ad, soyad, dogumYeri, dogumTarihi, uyruk, cinsiyet, askerlik, egitim, medeniHal, adres, eMail, GSM);
                }
            }
        }
        
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            UyeEkle();
        }        

        private void btnSil_Click(object sender, EventArgs e)
        {
            LOGIN log = new LOGIN();
            int ID = log.USERID;
            string AD = dataGridOzluk.CurrentRow.Cells["AD"].Value.ToString();
            string SOYAD = dataGridOzluk.CurrentRow.Cells["SOYAD"].Value.ToString();
            string DOGUMYERI = dataGridOzluk.CurrentRow.Cells["DOGUMYERI"].Value.ToString();
            DateTime dateTime = new DateTime();
            dateTime = Convert.ToDateTime(dataGridOzluk.CurrentRow.Cells["DOGUMTARIHI"].Value);

        }

        private void btnPersonelEkle_Click(object sender, EventArgs e)
        {
            FrmPersonel frmPersonel = new FrmPersonel();
            frmPersonel.Enabled = false;
            pnlPersonelEkle.Visible = true;
            pnlPersonelEkle.Enabled = true;
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {

        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            frmPersonel.Visible = false;
            frmPersonel.Show();
            this.Close();
        }
    }
}
