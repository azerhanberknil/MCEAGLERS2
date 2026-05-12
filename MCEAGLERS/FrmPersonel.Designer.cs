namespace MCEAGLERS
{
    partial class FrmPersonel
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPersonel));
            this.lblMain = new System.Windows.Forms.Label();
            this.btnKullanici = new System.Windows.Forms.Button();
            this.btnDepartman = new System.Windows.Forms.Button();
            this.btnOzluk = new System.Windows.Forms.Button();
            this.btnMainMenu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblMain
            // 
            this.lblMain.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMain.BackColor = System.Drawing.Color.PeachPuff;
            this.lblMain.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMain.Font = new System.Drawing.Font("Bookman Old Style", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMain.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblMain.Location = new System.Drawing.Point(481, 25);
            this.lblMain.Name = "lblMain";
            this.lblMain.Size = new System.Drawing.Size(650, 120);
            this.lblMain.TabIndex = 21;
            this.lblMain.Text = " McEagler\'s\r\nİnsan Kaynakları Yönetimi";
            this.lblMain.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnKullanici
            // 
            this.btnKullanici.BackColor = System.Drawing.Color.Chocolate;
            this.btnKullanici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKullanici.FlatAppearance.BorderColor = System.Drawing.Color.LightSalmon;
            this.btnKullanici.FlatAppearance.BorderSize = 10;
            this.btnKullanici.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnKullanici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKullanici.Font = new System.Drawing.Font("Bookman Old Style", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKullanici.ForeColor = System.Drawing.Color.Maroon;
            this.btnKullanici.Location = new System.Drawing.Point(1147, 375);
            this.btnKullanici.Name = "btnKullanici";
            this.btnKullanici.Size = new System.Drawing.Size(250, 200);
            this.btnKullanici.TabIndex = 24;
            this.btnKullanici.Text = "Kullanıcı Bilgileri";
            this.btnKullanici.UseVisualStyleBackColor = false;
            this.btnKullanici.Click += new System.EventHandler(this.btnKullanici_Click);
            // 
            // btnDepartman
            // 
            this.btnDepartman.BackColor = System.Drawing.Color.Chocolate;
            this.btnDepartman.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDepartman.FlatAppearance.BorderColor = System.Drawing.Color.LightSalmon;
            this.btnDepartman.FlatAppearance.BorderSize = 10;
            this.btnDepartman.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnDepartman.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDepartman.Font = new System.Drawing.Font("Bookman Old Style", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDepartman.ForeColor = System.Drawing.Color.Maroon;
            this.btnDepartman.Location = new System.Drawing.Point(681, 350);
            this.btnDepartman.Name = "btnDepartman";
            this.btnDepartman.Size = new System.Drawing.Size(250, 200);
            this.btnDepartman.TabIndex = 23;
            this.btnDepartman.Text = "Departman Bilgileri";
            this.btnDepartman.UseVisualStyleBackColor = false;
            this.btnDepartman.Click += new System.EventHandler(this.btnDepartman_Click);
            // 
            // btnOzluk
            // 
            this.btnOzluk.BackColor = System.Drawing.Color.Chocolate;
            this.btnOzluk.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOzluk.FlatAppearance.BorderColor = System.Drawing.Color.LightSalmon;
            this.btnOzluk.FlatAppearance.BorderSize = 10;
            this.btnOzluk.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnOzluk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOzluk.Font = new System.Drawing.Font("Bookman Old Style", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOzluk.ForeColor = System.Drawing.Color.Maroon;
            this.btnOzluk.Location = new System.Drawing.Point(215, 375);
            this.btnOzluk.Name = "btnOzluk";
            this.btnOzluk.Size = new System.Drawing.Size(250, 200);
            this.btnOzluk.TabIndex = 22;
            this.btnOzluk.Text = "Özlük Bilgileri";
            this.btnOzluk.UseVisualStyleBackColor = false;
            this.btnOzluk.Click += new System.EventHandler(this.btnOzluk_Click);
            // 
            // btnMainMenu
            // 
            this.btnMainMenu.BackColor = System.Drawing.Color.DarkGreen;
            this.btnMainMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMainMenu.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen;
            this.btnMainMenu.FlatAppearance.BorderSize = 10;
            this.btnMainMenu.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnMainMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainMenu.Font = new System.Drawing.Font("Bookman Old Style", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMainMenu.ForeColor = System.Drawing.Color.DarkSeaGreen;
            this.btnMainMenu.Location = new System.Drawing.Point(706, 720);
            this.btnMainMenu.Name = "btnMainMenu";
            this.btnMainMenu.Size = new System.Drawing.Size(200, 150);
            this.btnMainMenu.TabIndex = 25;
            this.btnMainMenu.Text = "ANA MENÜ";
            this.btnMainMenu.UseVisualStyleBackColor = false;
            this.btnMainMenu.Click += new System.EventHandler(this.btnMainMenu_Click);
            // 
            // FrmPersonel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.ClientSize = new System.Drawing.Size(1612, 912);
            this.Controls.Add(this.btnMainMenu);
            this.Controls.Add(this.btnKullanici);
            this.Controls.Add(this.btnDepartman);
            this.Controls.Add(this.btnOzluk);
            this.Controls.Add(this.lblMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmPersonel";
            this.Text = "FrmPersonel";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;            
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblMain;
        private System.Windows.Forms.Button btnKullanici;
        private System.Windows.Forms.Button btnDepartman;
        private System.Windows.Forms.Button btnOzluk;
        private System.Windows.Forms.Button btnMainMenu;
    }
}