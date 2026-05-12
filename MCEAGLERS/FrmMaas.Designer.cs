namespace MCEAGLERS
{
    partial class FrmMaas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMaas));
            this.lblMain = new System.Windows.Forms.Label();
            this.btnMainMenu = new System.Windows.Forms.Button();
            this.dataGridMaas = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridMaas)).BeginInit();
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
            this.btnMainMenu.Location = new System.Drawing.Point(693, 750);
            this.btnMainMenu.Name = "btnMainMenu";
            this.btnMainMenu.Size = new System.Drawing.Size(200, 150);
            this.btnMainMenu.TabIndex = 27;
            this.btnMainMenu.Text = "ANA MENÜ";
            this.btnMainMenu.UseVisualStyleBackColor = false;
            this.btnMainMenu.Click += new System.EventHandler(this.btnMainMenu_Click);
            // 
            // dataGridMaas
            // 
            this.dataGridMaas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridMaas.BackgroundColor = System.Drawing.Color.DarkSeaGreen;
            this.dataGridMaas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridMaas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            this.dataGridMaas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.dataGridMaas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridMaas.GridColor = System.Drawing.Color.MediumSeaGreen;
            this.dataGridMaas.Location = new System.Drawing.Point(406, 219);
            this.dataGridMaas.Name = "dataGridMaas";
            this.dataGridMaas.RowTemplate.Height = 24;
            this.dataGridMaas.Size = new System.Drawing.Size(800, 475);
            this.dataGridMaas.TabIndex = 29;
            // 
            // FrmMaas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.ClientSize = new System.Drawing.Size(1612, 912);
            this.Controls.Add(this.dataGridMaas);
            this.Controls.Add(this.btnMainMenu);
            this.Controls.Add(this.lblMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmMaas";
            this.Text = "FrmMaas";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmMaas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridMaas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblMain;
        private System.Windows.Forms.Button btnMainMenu;
        private System.Windows.Forms.DataGridView dataGridMaas;
    }
}