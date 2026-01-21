using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OgrenciNotSistemi
{
    public partial class Form1 : Form
    {
        private TabControl tabControl;
        private DataGridView dgvOgrenciler;
        private TextBox txtAd, txtSoyad, txtOgrenciNo, txtBolum;
        private Button btnEkle, btnSil, btnGuncelle, btnListele;

        public Form1()
        {
            InitializeComponent();
            DatabaseHelper.InitializeDatabase();
            InitializeCustomComponents();
            LoadOgrenciler();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Öğrenci Not Yönetim Sistemi";
            this.Size = new System.Drawing.Size(950, 600);

            // TabControl
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            this.Controls.Add(tabControl);

            // Öğrenciler Tab
            TabPage tabOgrenciler = new TabPage("Öğrenciler");
            tabControl.TabPages.Add(tabOgrenciler);

            // DataGridView
            dgvOgrenciler = new DataGridView();
            dgvOgrenciler.Location = new System.Drawing.Point(20, 20);
            dgvOgrenciler.Size = new System.Drawing.Size(600, 400);
            dgvOgrenciler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabOgrenciler.Controls.Add(dgvOgrenciler);

            // TextBox'lar
            Label lblAd = new Label() { Text = "Ad:", Location = new System.Drawing.Point(650, 20), Width = 80 };
            txtAd = new TextBox() { Location = new System.Drawing.Point(730, 20), Width = 120 };

            Label lblSoyad = new Label() { Text = "Soyad:", Location = new System.Drawing.Point(650, 60), Width = 80 };
            txtSoyad = new TextBox() { Location = new System.Drawing.Point(730, 60), Width = 120 };

            Label lblOgrenciNo = new Label() { Text = "Öğrenci No:", Location = new System.Drawing.Point(650, 100), Width = 80 };
            txtOgrenciNo = new TextBox() { Location = new System.Drawing.Point(730, 100), Width = 120 };

            Label lblBolum = new Label() { Text = "Bölüm:", Location = new System.Drawing.Point(650, 140), Width = 80 };
            txtBolum = new TextBox() { Location = new System.Drawing.Point(730, 140), Width = 120 };

            tabOgrenciler.Controls.Add(lblAd);
            tabOgrenciler.Controls.Add(txtAd);
            tabOgrenciler.Controls.Add(lblSoyad);
            tabOgrenciler.Controls.Add(txtSoyad);
            tabOgrenciler.Controls.Add(lblOgrenciNo);
            tabOgrenciler.Controls.Add(txtOgrenciNo);
            tabOgrenciler.Controls.Add(lblBolum);
            tabOgrenciler.Controls.Add(txtBolum);

            // Butonlar
            btnEkle = new Button() { Text = "Ekle", Location = new System.Drawing.Point(650, 200), Width = 80 };
            btnEkle.Click += BtnEkle_Click;

            btnSil = new Button() { Text = "Sil", Location = new System.Drawing.Point(740, 200), Width = 80 };
            btnSil.Click += BtnSil_Click;

            btnGuncelle = new Button() { Text = "Güncelle", Location = new System.Drawing.Point(650, 240), Width = 80 };
            btnGuncelle.Click += BtnGuncelle_Click;

            btnListele = new Button() { Text = "Listele", Location = new System.Drawing.Point(740, 240), Width = 80 };
            btnListele.Click += (s, e) => LoadOgrenciler();

            tabOgrenciler.Controls.Add(btnEkle);
            tabOgrenciler.Controls.Add(btnSil);
            tabOgrenciler.Controls.Add(btnGuncelle);
            tabOgrenciler.Controls.Add(btnListele);

            // Dersler Tab
            TabPage tabDersler = new TabPage("Dersler");
            tabControl.TabPages.Add(tabDersler);

            DataGridView dgvDersler = new DataGridView();
            dgvDersler.Location = new System.Drawing.Point(20, 20);
            dgvDersler.Size = new System.Drawing.Size(600, 400);
            dgvDersler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabDersler.Controls.Add(dgvDersler);

            Label lblDersAdi = new Label() { Text = "Ders Adı:", Location = new System.Drawing.Point(650, 20), Width = 80 };
            TextBox txtDersAdi = new TextBox() { Location = new System.Drawing.Point(730, 20), Width = 120 };

            Label lblDersKodu = new Label() { Text = "Ders Kodu:", Location = new System.Drawing.Point(650, 60), Width = 80 };
            TextBox txtDersKodu = new TextBox() { Location = new System.Drawing.Point(730, 60), Width = 120 };

            Label lblKredi = new Label() { Text = "Kredi:", Location = new System.Drawing.Point(650, 100), Width = 80 };
            TextBox txtKredi = new TextBox() { Location = new System.Drawing.Point(730, 100), Width = 120 };

            tabDersler.Controls.Add(lblDersAdi);
            tabDersler.Controls.Add(txtDersAdi);
            tabDersler.Controls.Add(lblDersKodu);
            tabDersler.Controls.Add(txtDersKodu);
            tabDersler.Controls.Add(lblKredi);
            tabDersler.Controls.Add(txtKredi);

            Button btnDersEkle = new Button() { Text = "Ekle", Location = new System.Drawing.Point(650, 150), Width = 80 };
            btnDersEkle.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtDersAdi.Text))
                {
                    MessageBox.Show("Ders adı boş olamaz!");
                    return;
                }

                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO Dersler (DersAdi, DersKodu, Kredi) VALUES (@adi, @kod, @kredi)";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@adi", txtDersAdi.Text);
                        command.Parameters.AddWithValue("@kod", txtDersKodu.Text);
                        command.Parameters.AddWithValue("@kredi", string.IsNullOrWhiteSpace(txtKredi.Text) ? 0 : int.Parse(txtKredi.Text));
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Ders eklendi!");
                LoadDersler(dgvDersler);
                txtDersAdi.Clear();
                txtDersKodu.Clear();
                txtKredi.Clear();
            };

            Button btnDersSil = new Button() { Text = "Sil", Location = new System.Drawing.Point(740, 150), Width = 80 };
            btnDersSil.Click += (s, e) =>
            {
                if (dgvDersler.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silinecek dersi seçin!");
                    return;
                }

                int dersID = Convert.ToInt32(dgvDersler.SelectedRows[0].Cells["DersID"].Value);

                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM Dersler WHERE DersID = @id";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", dersID);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Ders silindi!");
                LoadDersler(dgvDersler);
            };

            Button btnDersListele = new Button() { Text = "Listele", Location = new System.Drawing.Point(650, 190), Width = 80 };
            btnDersListele.Click += (s, e) => LoadDersler(dgvDersler);

            tabDersler.Controls.Add(btnDersEkle);
            tabDersler.Controls.Add(btnDersSil);
            tabDersler.Controls.Add(btnDersListele);

            LoadDersler(dgvDersler);

            // Notlar Tab
            TabPage tabNotlar = new TabPage("Notlar");
            tabControl.TabPages.Add(tabNotlar);

            DataGridView dgvNotlar = new DataGridView();
            dgvNotlar.Location = new System.Drawing.Point(20, 20);
            dgvNotlar.Size = new System.Drawing.Size(700, 400);
            dgvNotlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabNotlar.Controls.Add(dgvNotlar);

            Label lblOgrenciSec = new Label() { Text = "Öğrenci:", Location = new System.Drawing.Point(750, 20), Width = 80 };
            ComboBox cmbOgrenci = new ComboBox() { Location = new System.Drawing.Point(750, 45), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblDersSec = new Label() { Text = "Ders:", Location = new System.Drawing.Point(750, 85), Width = 80 };
            ComboBox cmbDers = new ComboBox() { Location = new System.Drawing.Point(750, 110), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblVize = new Label() { Text = "Vize:", Location = new System.Drawing.Point(750, 150), Width = 80 };
            TextBox txtVize = new TextBox() { Location = new System.Drawing.Point(750, 175), Width = 150 };

            Label lblFinal = new Label() { Text = "Final:", Location = new System.Drawing.Point(750, 215), Width = 80 };
            TextBox txtFinal = new TextBox() { Location = new System.Drawing.Point(750, 240), Width = 150 };

            tabNotlar.Controls.Add(lblOgrenciSec);
            tabNotlar.Controls.Add(cmbOgrenci);
            tabNotlar.Controls.Add(lblDersSec);
            tabNotlar.Controls.Add(cmbDers);
            tabNotlar.Controls.Add(lblVize);
            tabNotlar.Controls.Add(txtVize);
            tabNotlar.Controls.Add(lblFinal);
            tabNotlar.Controls.Add(txtFinal);

            LoadComboBoxes(cmbOgrenci, cmbDers);

            Button btnNotEkle = new Button() { Text = "Not Ekle", Location = new System.Drawing.Point(750, 290), Width = 150 };
            btnNotEkle.Click += (s, e) =>
            {
                if (cmbOgrenci.SelectedValue == null || cmbDers.SelectedValue == null)
                {
                    MessageBox.Show("Öğrenci ve ders seçmelisiniz!");
                    return;
                }

                if (!decimal.TryParse(txtVize.Text, out decimal vize) || !decimal.TryParse(txtFinal.Text, out decimal final))
                {
                    MessageBox.Show("Geçerli not giriniz!");
                    return;
                }

                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO Notlar (OgrenciID, DersID, Vize, Final) VALUES (@ogrenciID, @dersID, @vize, @final)";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ogrenciID", cmbOgrenci.SelectedValue);
                        command.Parameters.AddWithValue("@dersID", cmbDers.SelectedValue);
                        command.Parameters.AddWithValue("@vize", vize);
                        command.Parameters.AddWithValue("@final", final);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Not eklendi!");
                LoadNotlar(dgvNotlar);
                txtVize.Clear();
                txtFinal.Clear();
            };

            Button btnNotSil = new Button() { Text = "Sil", Location = new System.Drawing.Point(750, 330), Width = 70 };
            btnNotSil.Click += (s, e) =>
            {
                if (dgvNotlar.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silinecek notu seçin!");
                    return;
                }

                int notID = Convert.ToInt32(dgvNotlar.SelectedRows[0].Cells["NotID"].Value);

                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM Notlar WHERE NotID = @id";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", notID);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Not silindi!");
                LoadNotlar(dgvNotlar);
            };

            Button btnNotListele = new Button() { Text = "Listele", Location = new System.Drawing.Point(830, 330), Width = 70 };
            btnNotListele.Click += (s, e) => LoadNotlar(dgvNotlar);

            tabNotlar.Controls.Add(btnNotEkle);
            tabNotlar.Controls.Add(btnNotSil);
            tabNotlar.Controls.Add(btnNotListele);

            LoadNotlar(dgvNotlar);
            // Raporlar Tab
            TabPage tabRaporlar = new TabPage("Raporlar");
            tabControl.TabPages.Add(tabRaporlar);

            Label lblRaporBaslik = new Label()
            {
                Text = "Öğrenci Not Raporu",
                Location = new System.Drawing.Point(20, 20),
                Width = 200,
                Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold)
            };
            tabRaporlar.Controls.Add(lblRaporBaslik);

            Label lblRaporOgrenci = new Label() { Text = "Öğrenci Seç:", Location = new System.Drawing.Point(20, 70), Width = 100 };
            ComboBox cmbRaporOgrenci = new ComboBox() { Location = new System.Drawing.Point(130, 70), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            tabRaporlar.Controls.Add(lblRaporOgrenci);
            tabRaporlar.Controls.Add(cmbRaporOgrenci);

            // Rapor için öğrencileri yükle
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string queryOgrenci = "SELECT OgrenciID, (Ad || ' ' || Soyad) AS AdSoyad FROM Ogrenciler";
                SQLiteDataAdapter adapterOgrenci = new SQLiteDataAdapter(queryOgrenci, connection);
                DataTable dtOgrenci = new DataTable();
                adapterOgrenci.Fill(dtOgrenci);
                cmbRaporOgrenci.DataSource = dtOgrenci;
                cmbRaporOgrenci.DisplayMember = "AdSoyad";
                cmbRaporOgrenci.ValueMember = "OgrenciID";
            }

            DataGridView dgvRapor = new DataGridView();
            dgvRapor.Location = new System.Drawing.Point(20, 120);
            dgvRapor.Size = new System.Drawing.Size(700, 300);
            dgvRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabRaporlar.Controls.Add(dgvRapor);

            Button btnRaporGoster = new Button() { Text = "Rapor Göster", Location = new System.Drawing.Point(350, 70), Width = 120 };
            btnRaporGoster.Click += (s, e) =>
            {
                if (cmbRaporOgrenci.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen öğrenci seçin!");
                    return;
                }

                int ogrenciID = Convert.ToInt32(cmbRaporOgrenci.SelectedValue);

                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT 
                            d.DersAdi AS 'Ders',
                            d.DersKodu AS 'Kod',
                            d.Kredi,
                            n.Vize,
                            n.Final,
                            ROUND((n.Vize * 0.4) + (n.Final * 0.6), 2) AS Ortalama,
                            CASE 
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 90 THEN 'AA'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 85 THEN 'BA'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 80 THEN 'BB'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 75 THEN 'CB'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 70 THEN 'CC'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 65 THEN 'DC'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 60 THEN 'DD'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 50 THEN 'FD'
                                ELSE 'FF'
                            END AS 'Harf Notu'
                        FROM Notlar n
                        JOIN Dersler d ON n.DersID = d.DersID
                        WHERE n.OgrenciID = @ogrenciID
                    ";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ogrenciID", ogrenciID);
                        SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvRapor.DataSource = dt;
                    }
                }
            };

            Button btnPDFKaydet = new Button() { Text = "PDF Kaydet", Location = new System.Drawing.Point(480, 70), Width = 120 };
            btnPDFKaydet.Click += (s, e) =>
            {
                if (cmbRaporOgrenci.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen öğrenci seçin!");
                    return;
                }

                if (dgvRapor.Rows.Count == 0)
                {
                    MessageBox.Show("Önce raporu gösterin!");
                    return;
                }

                try
                {
                    SavePDFReport(Convert.ToInt32(cmbRaporOgrenci.SelectedValue), cmbRaporOgrenci.Text);
                    MessageBox.Show("PDF başarıyla kaydedildi!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("PDF oluşturulurken hata: " + ex.Message);
                }
            };

            tabRaporlar.Controls.Add(btnRaporGoster);
            tabRaporlar.Controls.Add(btnPDFKaydet);
        }

        private void LoadOgrenciler()
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Ogrenciler";
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvOgrenciler.DataSource = dt;
            }
        }

        private void LoadDersler(DataGridView dgv)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Dersler";
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        private void LoadComboBoxes(ComboBox cmbOgrenci, ComboBox cmbDers)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                string queryOgrenci = "SELECT OgrenciID, (Ad || ' ' || Soyad) AS AdSoyad FROM Ogrenciler";
                SQLiteDataAdapter adapterOgrenci = new SQLiteDataAdapter(queryOgrenci, connection);
                DataTable dtOgrenci = new DataTable();
                adapterOgrenci.Fill(dtOgrenci);
                cmbOgrenci.DataSource = dtOgrenci;
                cmbOgrenci.DisplayMember = "AdSoyad";
                cmbOgrenci.ValueMember = "OgrenciID";

                string queryDers = "SELECT DersID, DersAdi FROM Dersler";
                SQLiteDataAdapter adapterDers = new SQLiteDataAdapter(queryDers, connection);
                DataTable dtDers = new DataTable();
                adapterDers.Fill(dtDers);
                cmbDers.DataSource = dtDers;
                cmbDers.DisplayMember = "DersAdi";
                cmbDers.ValueMember = "DersID";
            }
        }

        private void LoadNotlar(DataGridView dgv)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT 
                        n.NotID,
                        (o.Ad || ' ' || o.Soyad) AS Ogrenci,
                        d.DersAdi,
                        n.Vize,
                        n.Final,
                        ROUND((n.Vize * 0.4) + (n.Final * 0.6), 2) AS Ortalama
                    FROM Notlar n
                    JOIN Ogrenciler o ON n.OgrenciID = o.OgrenciID
                    JOIN Dersler d ON n.DersID = d.DersID
                ";
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve Soyad boş olamaz!");
                return;
            }

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO Ogrenciler (Ad, Soyad, OgrenciNo, Bolum) VALUES (@ad, @soyad, @no, @bolum)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ad", txtAd.Text);
                    command.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                    command.Parameters.AddWithValue("@no", txtOgrenciNo.Text);
                    command.Parameters.AddWithValue("@bolum", txtBolum.Text);
                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Öğrenci eklendi!");
            LoadOgrenciler();
            ClearTextBoxes();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvOgrenciler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek öğrenciyi seçin!");
                return;
            }

            int ogrenciID = Convert.ToInt32(dgvOgrenciler.SelectedRows[0].Cells["OgrenciID"].Value);

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM Ogrenciler WHERE OgrenciID = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", ogrenciID);
                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Öğrenci silindi!");
            LoadOgrenciler();
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvOgrenciler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek öğrenciyi seçin!");
                return;
            }

            int ogrenciID = Convert.ToInt32(dgvOgrenciler.SelectedRows[0].Cells["OgrenciID"].Value);

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "UPDATE Ogrenciler SET Ad=@ad, Soyad=@soyad, OgrenciNo=@no, Bolum=@bolum WHERE OgrenciID=@id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ad", txtAd.Text);
                    command.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                    command.Parameters.AddWithValue("@no", txtOgrenciNo.Text);
                    command.Parameters.AddWithValue("@bolum", txtBolum.Text);
                    command.Parameters.AddWithValue("@id", ogrenciID);
                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Öğrenci güncellendi!");
            LoadOgrenciler();
            ClearTextBoxes();
        }

        private void ClearTextBoxes()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtOgrenciNo.Clear();
            txtBolum.Clear();
        }

        private void SavePDFReport(int ogrenciID, string ogrenciAdi)
        {
            string fileName = $"Rapor_{ogrenciAdi.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

            using (var fs = new System.IO.FileStream(fileName, System.IO.FileMode.Create))
            {
                var document = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4);
                iTextSharp.text.pdf.PdfWriter.GetInstance(document, fs);
                document.Open();

                // Başlık
                var titleFont = iTextSharp.text.FontFactory.GetFont("Arial", 18, iTextSharp.text.Font.BOLD);
                var title = new iTextSharp.text.Paragraph("ÖĞRENCİ NOT RAPORU\n\n", titleFont);
                title.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                document.Add(title);

                // Öğrenci bilgisi
                var infoFont = iTextSharp.text.FontFactory.GetFont("Arial", 12);
                document.Add(new iTextSharp.text.Paragraph($"Öğrenci: {ogrenciAdi}", infoFont));
                document.Add(new iTextSharp.text.Paragraph($"Tarih: {DateTime.Now:dd.MM.yyyy}\n\n", infoFont));

                // Tablo
                var table = new iTextSharp.text.pdf.PdfPTable(7);
                table.WidthPercentage = 100;

                // Başlıklar
                var headerFont = iTextSharp.text.FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD);
                table.AddCell(new iTextSharp.text.Phrase("Ders", headerFont));
                table.AddCell(new iTextSharp.text.Phrase("Kod", headerFont));
                table.AddCell(new iTextSharp.text.Phrase("Kredi", headerFont));
                table.AddCell(new iTextSharp.text.Phrase("Vize", headerFont));
                table.AddCell(new iTextSharp.text.Phrase("Final", headerFont));
                table.AddCell(new iTextSharp.text.Phrase("Ortalama", headerFont));
                table.AddCell(new iTextSharp.text.Phrase("Harf", headerFont));

                // Verileri çek
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT 
                            d.DersAdi,
                            d.DersKodu,
                            d.Kredi,
                            n.Vize,
                            n.Final,
                            ROUND((n.Vize * 0.4) + (n.Final * 0.6), 2) AS Ortalama,
                            CASE 
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 90 THEN 'AA'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 85 THEN 'BA'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 80 THEN 'BB'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 75 THEN 'CB'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 70 THEN 'CC'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 65 THEN 'DC'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 60 THEN 'DD'
                                WHEN ((n.Vize * 0.4) + (n.Final * 0.6)) >= 50 THEN 'FD'
                                ELSE 'FF'
                            END AS HarfNotu
                        FROM Notlar n
                        JOIN Dersler d ON n.DersID = d.DersID
                        WHERE n.OgrenciID = @ogrenciID
                    ";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ogrenciID", ogrenciID);
                        using (var reader = command.ExecuteReader())
                        {
                            var cellFont = iTextSharp.text.FontFactory.GetFont("Arial", 9);
                            while (reader.Read())
                            {
                                table.AddCell(new iTextSharp.text.Phrase(reader["DersAdi"].ToString(), cellFont));
                                table.AddCell(new iTextSharp.text.Phrase(reader["DersKodu"].ToString(), cellFont));
                                table.AddCell(new iTextSharp.text.Phrase(reader["Kredi"].ToString(), cellFont));
                                table.AddCell(new iTextSharp.text.Phrase(reader["Vize"].ToString(), cellFont));
                                table.AddCell(new iTextSharp.text.Phrase(reader["Final"].ToString(), cellFont));
                                table.AddCell(new iTextSharp.text.Phrase(reader["Ortalama"].ToString(), cellFont));
                                table.AddCell(new iTextSharp.text.Phrase(reader["HarfNotu"].ToString(), cellFont));
                            }
                        }
                    }
                }

                document.Add(table);
                document.Close();
            }
        }
    }
}