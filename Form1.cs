using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private sealed record DilSecenegi(string Ad, string Kod)
        {
            public override string ToString() => $"{Ad} ({Kod})";
        }

        private readonly CeviriServisi _ceviriServisi = new CeviriServisi();
        private readonly List<string> _ceviriGecmisi = new List<string>();

        public Form1()
        {
            InitializeComponent();
            DilleriYukle();
            OlaylariBagla();
        }

        private void DilleriYukle()
        {
            var diller = new List<DilSecenegi>
            {
                new("Türkçe", "tr"),
                new("İngilizce", "en"),
                new("Almanca", "de"),
                new("Fransızca", "fr"),
                new("İspanyolca", "es"),
                new("İtalyanca", "it"),
                new("Arapça", "ar"),
                new("Rusça", "ru")
            };

            cmbKaynakDil.DataSource = new List<DilSecenegi>(diller);
            cmbHedefDil.DataSource = new List<DilSecenegi>(diller);

            cmbKaynakDil.SelectedIndex = 0; // Türkçe
            cmbHedefDil.SelectedIndex = 1;  // İngilizce
        }

        private void OlaylariBagla()
        {
            btnCevir.Click += async (_, _) => await CeviriIsleminiCalistirAsync();
            btnDilDegistir.Click += BtnDilDegistir_Click;
            btnGecmisKaydet.Click += BtnGecmisKaydet_Click;
            lstGecmis.SelectedIndexChanged += LstGecmis_SelectedIndexChanged;
        }

        private void BtnDilDegistir_Click(object? sender, EventArgs e)
        {
            int kaynakIndex = cmbKaynakDil.SelectedIndex;
            cmbKaynakDil.SelectedIndex = cmbHedefDil.SelectedIndex;
            cmbHedefDil.SelectedIndex = kaynakIndex;
        }

        private async Task CeviriIsleminiCalistirAsync()
        {
            if (cmbKaynakDil.SelectedItem is not DilSecenegi kaynak ||
                cmbHedefDil.SelectedItem is not DilSecenegi hedef)
            {
                lblDurum.Text = "Lütfen kaynak ve hedef dili seçin.";
                return;
            }

            string kaynakMetin = txtKaynakMetin.Text;
            if (string.IsNullOrWhiteSpace(kaynakMetin))
            {
                lblDurum.Text = "Lütfen çevrilecek bir metin girin.";
                txtKaynakMetin.Focus();
                return;
            }

            btnCevir.Enabled = false;
            btnDilDegistir.Enabled = false;
            lblDurum.Text = "Çeviri yapılıyor, lütfen bekleyin...";
            txtCeviriSonuc.Clear();

            try
            {
                CeviriSonucu sonuc = await _ceviriServisi.CevirAsync(kaynakMetin, kaynak.Kod, hedef.Kod);

                if (sonuc.Basarili)
                {
                    txtCeviriSonuc.Text = sonuc.CevrilenMetin;
                    lblDurum.Text = sonuc.Mesaj;

                    string kayitSatiri = $"[{DateTime.Now:HH:mm}] ({kaynak.Kod} -> {hedef.Kod}) {kaynakMetin.Trim()}  =>  {sonuc.CevrilenMetin}";
                    _ceviriGecmisi.Add(kayitSatiri);
                    lstGecmis.Items.Insert(0, kayitSatiri);
                }
                else
                {
                    txtCeviriSonuc.Clear();
                    lblDurum.Text = sonuc.Mesaj;
                    MessageBox.Show(sonuc.Mesaj, "Çeviri Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                btnCevir.Enabled = true;
                btnDilDegistir.Enabled = true;
            }
        }

        private void LstGecmis_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstGecmis.SelectedItem is string seciliSatir)
            {
                lblDurum.Text = seciliSatir;
            }
        }

        private void BtnGecmisKaydet_Click(object? sender, EventArgs e)
        {
            if (_ceviriGecmisi.Count == 0)
            {
                MessageBox.Show("Kaydedilecek çeviri geçmişi henüz bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Çeviri Geçmişini Kaydet",
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"ceviri-gecmisi-{DateTime.Now:yyyyMMdd-HHmm}.txt"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllLines(dialog.FileName, _ceviriGecmisi, Encoding.UTF8);
                    lblDurum.Text = $"Geçmiş kaydedildi: {Path.GetFileName(dialog.FileName)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Geçmiş dosyaya kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}