using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Drawing;

namespace Password_Manager
{
    public partial class Form1 : Form
    {
        const string AraPlaceholder = "🔍 Ara";
        const string SitePlaceholder = "Site giriniz";
        const string KullaniciPlaceholder = "Kullanıcı adı giriniz";
        const string SifrePlaceholder = "Şifre giriniz";

        int silAnimasyonAdim = 0;
        Size btnSilNormalBoyut;
        Point btnSilNormalKonum;

        int ekleAnimasyonAdim = 0;
        Size btnEkleNormalBoyut;
        Point btnEkleNormalKonum;

        List<SifreKaydi> kayitlar = new List<SifreKaydi>();
        SifreKaydi seciliKayit = null;
        string dosyaYolu = "passwords.json";

        public class SifreKaydi
        {
            public string Site { get; set; }
            public string KullaniciAdi { get; set; }
            public string Sifre { get; set; }
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TasarimiUygula();

            txtAra.ForeColor = Color.Gray;
            txtAra.Text = AraPlaceholder;

            btnSilNormalBoyut = btnSil.Size;
            btnSilNormalKonum = btnSil.Location;

            btnEkleNormalBoyut = btnEkle.Size;
            btnEkleNormalKonum = btnEkle.Location;

            PlaceholderlariGeriGetir();
            VerileriYukle();

            dataGridView1.ClearSelection();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (AlanlarBosMu())
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SifreKaydi yeniKayit = new SifreKaydi()
            {
                Site = txtSite.Text,
                KullaniciAdi = txtKullanici.Text,
                Sifre = txtSifre.Text
            };

            kayitlar.Add(yeniKayit);

            ListeyiGuncelle();
            VerileriKaydet();
            PlaceholderlariGeriGetir();

            seciliKayit = null;
            dataGridView1.ClearSelection();

            MessageBox.Show("Kayıt eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ekleAnimasyonAdim = 0;
            timerAnimasyon.Start();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
            {
                MessageBox.Show("Silmek için bir satır seç.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SifreKaydi secilenKayit = dataGridView1.CurrentRow.DataBoundItem as SifreKaydi;

            if (secilenKayit == null)
            {
                MessageBox.Show("Geçerli bir kayıt seç.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Bu kaydı silmek istediğine emin misin?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc == DialogResult.No)
            {
                return;
            }

            kayitlar.Remove(secilenKayit);

            ListeyiGuncelle();
            VerileriKaydet();
            PlaceholderlariGeriGetir();

            seciliKayit = null;
            dataGridView1.ClearSelection();

            MessageBox.Show("Kayıt silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            silAnimasyonAdim = 0;
            timerSilAnimasyon.Start();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliKayit == null && dataGridView1.CurrentRow != null)
            {
                seciliKayit = dataGridView1.CurrentRow.DataBoundItem as SifreKaydi;
            }

            if (seciliKayit == null)
            {
                MessageBox.Show("Güncellemek için bir kayıt seç.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AlanlarBosMu())
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            seciliKayit.Site = txtSite.Text;
            seciliKayit.KullaniciAdi = txtKullanici.Text;
            seciliKayit.Sifre = txtSifre.Text;

            ListeyiGuncelle();
            VerileriKaydet();
            PlaceholderlariGeriGetir();

            seciliKayit = null;
            dataGridView1.ClearSelection();

            MessageBox.Show("Kayıt güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGoster_Click(object sender, EventArgs e)
        {
            if (txtSifre.ForeColor == Color.Gray)
            {
                return;
            }

            if (txtSifre.PasswordChar == '*')
            {
                txtSifre.PasswordChar = '\0';
                btnGoster.Text = "Gizle";
            }
            else
            {
                txtSifre.PasswordChar = '*';
                btnGoster.Text = "Göster";
            }
        }

        private void btnSifreUret_Click(object sender, EventArgs e)
        {
            txtSifre.PasswordChar = '\0';
            txtSifre.ForeColor = Color.Black;
            txtSifre.Text = RastgeleSifreUret(12);

            btnGoster.Text = "Gizle";
        }

        private bool AlanlarBosMu()
        {
            return string.IsNullOrWhiteSpace(txtSite.Text) ||
                   string.IsNullOrWhiteSpace(txtKullanici.Text) ||
                   string.IsNullOrWhiteSpace(txtSifre.Text) ||
                   txtSite.Text == SitePlaceholder ||
                   txtKullanici.Text == KullaniciPlaceholder ||
                   txtSifre.Text == SifrePlaceholder;
        }

        private void PlaceholderlariGeriGetir()
        {
            txtSite.Text = SitePlaceholder;
            txtSite.ForeColor = Color.Gray;

            txtKullanici.Text = KullaniciPlaceholder;
            txtKullanici.ForeColor = Color.Gray;

            txtSifre.PasswordChar = '\0';
            txtSifre.Text = SifrePlaceholder;
            txtSifre.ForeColor = Color.Gray;

            btnGoster.Text = "Göster";
        }

        private void txtSite_Enter(object sender, EventArgs e)
        {
            if (txtSite.Text == SitePlaceholder)
            {
                txtSite.Text = "";
            }

            txtSite.ForeColor = Color.Black;
        }

        private void txtKullanici_Enter(object sender, EventArgs e)
        {
            if (txtKullanici.Text == KullaniciPlaceholder)
            {
                txtKullanici.Text = "";
            }

            txtKullanici.ForeColor = Color.Black;
        }

        private void txtSifre_Enter(object sender, EventArgs e)
        {
            if (txtSifre.Text == SifrePlaceholder)
            {
                txtSifre.Text = "";
            }

            txtSifre.ForeColor = Color.Black;
            txtSifre.PasswordChar = '*';
        }

        private void txtSite_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSite.Text))
            {
                txtSite.Text = SitePlaceholder;
                txtSite.ForeColor = Color.Gray;
            }
        }

        private void txtKullanici_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullanici.Text))
            {
                txtKullanici.Text = KullaniciPlaceholder;
                txtKullanici.ForeColor = Color.Gray;
            }
        }

        private void txtSifre_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                txtSifre.PasswordChar = '\0';
                txtSifre.Text = SifrePlaceholder;
                txtSifre.ForeColor = Color.Gray;
            }
        }

        private void txtAra_Enter(object sender, EventArgs e)
        {
            if (txtAra.Text == AraPlaceholder)
            {
                txtAra.Text = "";
                txtAra.ForeColor = Color.Black;
            }
        }

        private void txtAra_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAra.Text))
            {
                txtAra.Text = AraPlaceholder;
                txtAra.ForeColor = Color.Gray;
                ListeyiGuncelle();
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (txtAra.ForeColor == Color.Gray || txtAra.Text == AraPlaceholder)
            {
                return;
            }

            ListeyiGuncelle();
        }

        private void ListeyiGuncelle()
        {
            string aranan = txtAra.Text.ToLower();

            if (string.IsNullOrWhiteSpace(aranan) || txtAra.ForeColor == Color.Gray || txtAra.Text == AraPlaceholder)
            {
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = kayitlar;
                DataGridViewKolonlariniAyarla();
                return;
            }

            var filtreliKayitlar = kayitlar
                .Where(k =>
                    (k.Site ?? "").ToLower().Contains(aranan) ||
                    (k.KullaniciAdi ?? "").ToLower().Contains(aranan) ||
                    (k.Sifre ?? "").ToLower().Contains(aranan))
                .ToList();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = filtreliKayitlar;
            DataGridViewKolonlariniAyarla();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            seciliKayit = dataGridView1.Rows[e.RowIndex].DataBoundItem as SifreKaydi;

            if (seciliKayit == null)
            {
                return;
            }

            txtSite.Text = seciliKayit.Site;
            txtSite.ForeColor = Color.Black;

            txtKullanici.Text = seciliKayit.KullaniciAdi;
            txtKullanici.ForeColor = Color.Black;

            txtSifre.Text = seciliKayit.Sifre;
            txtSifre.ForeColor = Color.Black;
            txtSifre.PasswordChar = '*';

            btnGoster.Text = "Göster";
        }

        private void VerileriKaydet()
        {
            string json = JsonSerializer.Serialize(kayitlar);
            File.WriteAllText(dosyaYolu, json);
        }

        private void VerileriYukle()
        {
            if (File.Exists(dosyaYolu))
            {
                string json = File.ReadAllText(dosyaYolu);

                if (!string.IsNullOrWhiteSpace(json))
                {
                    kayitlar = JsonSerializer.Deserialize<List<SifreKaydi>>(json);
                }
            }

            if (kayitlar == null)
            {
                kayitlar = new List<SifreKaydi>();
            }

            ListeyiGuncelle();
        }

        private string RastgeleSifreUret(int uzunluk = 12)
        {
            const string buyukHarfler = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string kucukHarfler = "abcdefghijklmnopqrstuvwxyz";
            const string rakamlar = "0123456789";
            const string ozelKarakterler = "!@#$%^&*";

            Random random = new Random();
            string sifre = "";

            sifre += buyukHarfler[random.Next(buyukHarfler.Length)];
            sifre += kucukHarfler[random.Next(kucukHarfler.Length)];
            sifre += rakamlar[random.Next(rakamlar.Length)];
            sifre += ozelKarakterler[random.Next(ozelKarakterler.Length)];

            string tumKarakterler = buyukHarfler + kucukHarfler + rakamlar + ozelKarakterler;

            while (sifre.Length < uzunluk)
            {
                sifre += tumKarakterler[random.Next(tumKarakterler.Length)];
            }

            return new string(sifre.OrderBy(x => random.Next()).ToArray());
        }

        private void timerAnimasyon_Tick(object sender, EventArgs e)
        {
            ekleAnimasyonAdim++;

            if (ekleAnimasyonAdim <= 5)
            {
                btnEkle.Width += 2;
                btnEkle.Height += 2;
                btnEkle.Left -= 1;
                btnEkle.Top -= 1;
            }
            else if (ekleAnimasyonAdim <= 10)
            {
                btnEkle.Width -= 2;
                btnEkle.Height -= 2;
                btnEkle.Left += 1;
                btnEkle.Top += 1;
            }
            else
            {
                timerAnimasyon.Stop();
                btnEkle.Size = btnEkleNormalBoyut;
                btnEkle.Location = btnEkleNormalKonum;
            }
        }

        private void timerSilAnimasyon_Tick(object sender, EventArgs e)
        {
            silAnimasyonAdim++;

            if (silAnimasyonAdim <= 5)
            {
                btnSil.Width += 2;
                btnSil.Height += 2;
                btnSil.Left -= 1;
                btnSil.Top -= 1;
            }
            else if (silAnimasyonAdim <= 10)
            {
                btnSil.Width -= 2;
                btnSil.Height -= 2;
                btnSil.Left += 1;
                btnSil.Top += 1;
            }
            else
            {
                timerSilAnimasyon.Stop();
                btnSil.Size = btnSilNormalBoyut;
                btnSil.Location = btnSilNormalKonum;
            }
        }

        private void TasarimiUygula()
        {
            pnlHeader.BackColor = Color.FromArgb(44, 62, 80);

            StilButon(btnEkle, Color.FromArgb(46, 204, 113));
            StilButon(btnGuncelle, Color.FromArgb(52, 152, 219));
            StilButon(btnSil, Color.FromArgb(231, 76, 60));

            StilKucukButon(btnGoster);
            StilKucukButon(btnSifreUret);

            pnlHeader.BackColor = Color.FromArgb(44, 62, 80);

            btnEkle.BackColor = Color.FromArgb(46, 204, 113);
            btnEkle.ForeColor = Color.White;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.FlatAppearance.BorderSize = 0;

            btnGuncelle.BackColor = Color.FromArgb(52, 152, 219);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.FlatAppearance.BorderSize = 0;

            btnSil.BackColor = Color.FromArgb(231, 76, 60);
            btnSil.ForeColor = Color.White;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;

            btnGoster.BackColor = Color.White;
            btnGoster.ForeColor = Color.FromArgb(44, 62, 80);
            btnGoster.FlatStyle = FlatStyle.Flat;
            btnGoster.FlatAppearance.BorderSize = 1;
            btnGoster.FlatAppearance.BorderColor = Color.FromArgb(189, 195, 199);

            btnSifreUret.BackColor = Color.White;
            btnSifreUret.ForeColor = Color.FromArgb(44, 62, 80);
            btnSifreUret.FlatStyle = FlatStyle.Flat;
            btnSifreUret.FlatAppearance.BorderSize = 1;
            btnSifreUret.FlatAppearance.BorderColor = Color.FromArgb(189, 195, 199);



            lblBaslik.ForeColor = Color.White;
            lblBaslik.Font = new Font("Segoe UI Semibold", 18);

            lblAltBaslik.ForeColor = Color.FromArgb(200, 210, 220);
            lblAltBaslik.Font = new Font("Segoe UI", 9);

            this.Text = "Password Manager";
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9);

            StilButon(btnEkle, Color.FromArgb(46, 204, 113));
            StilButon(btnSil, Color.FromArgb(231, 76, 60));
            StilButon(btnGuncelle, Color.FromArgb(52, 152, 219));

            StilKucukButon(btnGoster);
            StilKucukButon(btnSifreUret);

            StilTextBox(txtSite);
            StilTextBox(txtKullanici);
            StilTextBox(txtSifre);
            StilTextBox(txtAra);

            StilDataGridView();

            foreach (Control kontrol in this.Controls)
            {
                if (kontrol is Label)
                {
                    kontrol.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    kontrol.ForeColor = Color.FromArgb(44, 62, 80);
                }
            }
        }

        private void StilButon(Button buton, Color renk)
        {
            buton.UseVisualStyleBackColor = false;
            buton.BackColor = renk;
            buton.ForeColor = Color.White;
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderSize = 0;
            buton.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            buton.Cursor = Cursors.Hand;
        }

        private void StilKucukButon(Button buton)
        {
            buton.UseVisualStyleBackColor = false;
            buton.BackColor = Color.White;
            buton.ForeColor = Color.FromArgb(44, 62, 80);
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderColor = Color.FromArgb(189, 195, 199);
            buton.FlatAppearance.BorderSize = 1;
            buton.Font = new Font("Segoe UI", 9);
            buton.Cursor = Cursors.Hand;
        }

        private void StilTextBox(TextBox textBox)
        {
            textBox.Font = new Font("Segoe UI", 9);
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.White;
        }

        private void StilDataGridView()
        {
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.GridColor = Color.FromArgb(220, 220, 220);

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(44, 62, 80);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
        }

        private void DataGridViewKolonlariniAyarla()
        {
            if (dataGridView1.Columns.Count == 0)
            {
                return;
            }

            if (dataGridView1.Columns["Site"] != null)
            {
                dataGridView1.Columns["Site"].HeaderText = "Site";
            }

            if (dataGridView1.Columns["KullaniciAdi"] != null)
            {
                dataGridView1.Columns["KullaniciAdi"].HeaderText = "Kullanıcı Adı";
            }

            if (dataGridView1.Columns["Sifre"] != null)
            {
                dataGridView1.Columns["Sifre"].HeaderText = "Şifre";
            }
        }
        private void YerlesimiUygula()
        {
            this.Size = new Size(950, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Size = new Size(this.ClientSize.Width, 80);
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.BackColor = Color.FromArgb(245, 247, 250);

            lblBaslik.Location = new Point(25, 18);
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Light", 18);
            lblBaslik.ForeColor = Color.FromArgb(44, 62, 80);
            lblBaslik.BackColor = Color.Transparent;

            lblAltBaslik.Location = new Point(27, 55);
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Font = new Font("Segoe UI", 9);
            lblAltBaslik.ForeColor = Color.Black;
            lblAltBaslik.BackColor = Color.Transparent;

            groupBox1.Location = new Point(20, 90);
            groupBox1.Size = new Size(330, 325);

            groupBox2.Location = new Point(510, 80);
            groupBox2.Size = new Size(400, 350);

            label1.Location = new Point(20, 35);
            txtSite.Location = new Point(20, 70);
            txtSite.Size = new Size(100, 24);

            label2.Location = new Point(20, 110);
            txtKullanici.Location = new Point(20, 145);
            txtKullanici.Size = new Size(100, 24);

            label3.Location = new Point(20, 185);
            txtSifre.Location = new Point(20, 220);
            txtSifre.Size = new Size(100, 24);

            btnGoster.Location = new Point(125, 219);
            btnGoster.Size = new Size(75, 24);

            btnSifreUret.Location = new Point(20, 250);
            btnSifreUret.Size = new Size(75, 24);

            btnEkle.Location = new Point(20, 285);
            btnEkle.Size = new Size(80, 30);

            btnGuncelle.Location = new Point(110, 285);
            btnGuncelle.Size = new Size(80, 30);

            btnSil.Location = new Point(200, 285);
            btnSil.Size = new Size(80, 30);

            lblAraIcon.Location = new Point(20, 35);
            txtAra.Location = new Point(75, 35);
            txtAra.Size = new Size(120, 24);

            dataGridView1.Location = new Point(20, 80);
            dataGridView1.Size = new Size(360, 190);
        }

    }
}
