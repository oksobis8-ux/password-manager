namespace Password_Manager
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtSite = new TextBox();
            txtKullanici = new TextBox();
            txtSifre = new TextBox();
            btnEkle = new Button();
            btnSil = new Button();
            btnGoster = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnSifreUret = new Button();
            timerAnimasyon = new System.Windows.Forms.Timer(components);
            timerSilAnimasyon = new System.Windows.Forms.Timer(components);
            txtAra = new TextBox();
            lblAraIcon = new Label();
            btnGuncelle = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            pnlHeader = new Panel();
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // txtSite
            // 
            txtSite.Location = new Point(6, 62);
            txtSite.Name = "txtSite";
            txtSite.Size = new Size(109, 23);
            txtSite.TabIndex = 0;
            txtSite.Enter += txtSite_Enter;
            txtSite.Leave += txtSite_Leave;
            // 
            // txtKullanici
            // 
            txtKullanici.Location = new Point(6, 122);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(109, 23);
            txtKullanici.TabIndex = 1;
            txtKullanici.Enter += txtKullanici_Enter;
            txtKullanici.Leave += txtKullanici_Leave;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(6, 187);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(109, 23);
            txtSifre.TabIndex = 2;
            txtSifre.Enter += txtSifre_Enter;
            txtSifre.Leave += txtSifre_Leave;
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.FromArgb(0, 192, 0);
            btnEkle.Location = new Point(6, 276);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(82, 35);
            btnEkle.TabIndex = 3;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.FromArgb(192, 0, 0);
            btnSil.Location = new Point(175, 276);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(75, 35);
            btnSil.TabIndex = 4;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnGoster
            // 
            btnGoster.Location = new Point(112, 187);
            btnGoster.Name = "btnGoster";
            btnGoster.Size = new Size(75, 23);
            btnGoster.TabIndex = 5;
            btnGoster.Text = "Göster";
            btnGoster.UseVisualStyleBackColor = true;
            btnGoster.Click += btnGoster_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 66);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(385, 188);
            dataGridView1.TabIndex = 7;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(6, 36);
            label1.Name = "label1";
            label1.Size = new Size(56, 23);
            label1.TabIndex = 8;
            label1.Text = "Site:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(0, 96);
            label2.Name = "label2";
            label2.Size = new Size(139, 23);
            label2.TabIndex = 9;
            label2.Text = "Kullanıcı Adı:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label3.Location = new Point(6, 161);
            label3.Name = "label3";
            label3.Size = new Size(64, 23);
            label3.TabIndex = 10;
            label3.Text = "Şifre:";
            // 
            // btnSifreUret
            // 
            btnSifreUret.Location = new Point(6, 216);
            btnSifreUret.Name = "btnSifreUret";
            btnSifreUret.Size = new Size(75, 23);
            btnSifreUret.TabIndex = 11;
            btnSifreUret.Text = "Şifre Üret";
            btnSifreUret.UseVisualStyleBackColor = true;
            btnSifreUret.Click += btnSifreUret_Click;
            // 
            // timerAnimasyon
            // 
            timerAnimasyon.Interval = 15;
            timerAnimasyon.Tick += timerAnimasyon_Tick;
            // 
            // timerSilAnimasyon
            // 
            timerSilAnimasyon.Interval = 15;
            timerSilAnimasyon.Tick += timerSilAnimasyon_Tick;
            // 
            // txtAra
            // 
            txtAra.Location = new Point(72, 19);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(100, 23);
            txtAra.TabIndex = 12;
            txtAra.TextChanged += txtAra_TextChanged;
            txtAra.Enter += txtAra_Enter;
            txtAra.Leave += txtAra_Leave;
            // 
            // lblAraIcon
            // 
            lblAraIcon.AutoSize = true;
            lblAraIcon.Font = new Font("Verdana", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblAraIcon.Location = new Point(15, 19);
            lblAraIcon.Name = "lblAraIcon";
            lblAraIcon.Size = new Size(51, 23);
            lblAraIcon.TabIndex = 13;
            lblAraIcon.Text = "Ara:";
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(94, 276);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(75, 35);
            btnGuncelle.TabIndex = 14;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnSil);
            groupBox1.Controls.Add(btnGuncelle);
            groupBox1.Controls.Add(btnEkle);
            groupBox1.Controls.Add(btnSifreUret);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnGoster);
            groupBox1.Controls.Add(txtSifre);
            groupBox1.Controls.Add(txtKullanici);
            groupBox1.Controls.Add(txtSite);
            groupBox1.Location = new Point(12, 74);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(318, 332);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Yeni Kayıt";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblAraIcon);
            groupBox2.Controls.Add(txtAra);
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Location = new Point(516, 74);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(390, 347);
            groupBox2.TabIndex = 16;
            groupBox2.TabStop = false;
            groupBox2.Text = "Kayıtlar";
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblBaslik);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(934, 68);
            pnlHeader.TabIndex = 17;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Light", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = SystemColors.MenuText;
            lblBaslik.Location = new Point(22, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(156, 32);
            lblBaslik.TabIndex = 18;
            lblBaslik.Text = "Şifre Yöneticisi";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Location = new Point(22, 45);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(172, 15);
            lblAltBaslik.TabIndex = 15;
            lblAltBaslik.Text = "Şifrelerini düzenli ve hızlı yönet.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(934, 481);
            Controls.Add(lblAltBaslik);
            Controls.Add(pnlHeader);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Şifre Yöneticisi";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSite;
        private TextBox txtKullanici;
        private TextBox txtSifre;
        private Button btnEkle;
        private Button btnSil;
        private Button btnGoster;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnSifreUret;
        private System.Windows.Forms.Timer timerAnimasyon;
        private System.Windows.Forms.Timer timerSilAnimasyon;
        private TextBox txtAra;
        private Label lblAraIcon;
        private Button btnGuncelle;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Panel pnlHeader;
        private Label lblBaslik;
        private Label lblAltBaslik;
    }
}
