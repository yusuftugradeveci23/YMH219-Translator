using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_Translator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private ComboBox cmbKaynakDil;
        private ComboBox cmbHedefDil;
        private Button btnDilDegistir;
        private TextBox txtKaynakMetin;
        private Button btnCevir;
        private TextBox txtCeviriSonuc;
        private Label lblDurum;
        private ListBox lstGecmis;
        private Button btnGecmisKaydet;

        private Label lblBaslikKaynak;
        private Label lblBaslikSonuc;
        private Label lblBaslikGecmis;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cmbKaynakDil = new ComboBox();
            cmbHedefDil = new ComboBox();
            btnDilDegistir = new Button();
            txtKaynakMetin = new TextBox();
            btnCevir = new Button();
            txtCeviriSonuc = new TextBox();
            lblDurum = new Label();
            lstGecmis = new ListBox();
            btnGecmisKaydet = new Button();
            lblBaslikKaynak = new Label();
            lblBaslikSonuc = new Label();
            lblBaslikGecmis = new Label();

            SuspendLayout();

            // Form ayarları
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(920, 610);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(820, 540);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Çok Dilli Sözlük ve Çeviri";

            // Üst kontrol çubuğu: Kaynak Dil | Değiştir | Hedef Dil | Çevir | Geçmişi Kaydet
            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.FormattingEnabled = true;
            cmbKaynakDil.Location = new Point(28, 24);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(195, 28);
            cmbKaynakDil.TabIndex = 0;

            btnDilDegistir.BackColor = Color.FromArgb(226, 232, 240);
            btnDilDegistir.Cursor = Cursors.Hand;
            btnDilDegistir.FlatAppearance.BorderSize = 0;
            btnDilDegistir.FlatStyle = FlatStyle.Flat;
            btnDilDegistir.ForeColor = Color.FromArgb(15, 23, 42);
            btnDilDegistir.Location = new Point(231, 24);
            btnDilDegistir.Name = "btnDilDegistir";
            btnDilDegistir.Size = new Size(46, 28);
            btnDilDegistir.TabIndex = 1;
            btnDilDegistir.Text = "⇄";
            btnDilDegistir.UseVisualStyleBackColor = false;

            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.FormattingEnabled = true;
            cmbHedefDil.Location = new Point(285, 24);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(195, 28);
            cmbHedefDil.TabIndex = 2;

            btnCevir.BackColor = Color.FromArgb(37, 99, 235);
            btnCevir.Cursor = Cursors.Hand;
            btnCevir.FlatAppearance.BorderSize = 0;
            btnCevir.FlatStyle = FlatStyle.Flat;
            btnCevir.ForeColor = Color.White;
            btnCevir.Location = new Point(496, 23);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(130, 30);
            btnCevir.TabIndex = 3;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = false;

            btnGecmisKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnGecmisKaydet.Cursor = Cursors.Hand;
            btnGecmisKaydet.FlatAppearance.BorderSize = 0;
            btnGecmisKaydet.FlatStyle = FlatStyle.Flat;
            btnGecmisKaydet.ForeColor = Color.White;
            btnGecmisKaydet.Location = new Point(722, 23);
            btnGecmisKaydet.Name = "btnGecmisKaydet";
            btnGecmisKaydet.Size = new Size(170, 30);
            btnGecmisKaydet.TabIndex = 4;
            btnGecmisKaydet.Text = "Geçmişi Kaydet";
            btnGecmisKaydet.UseVisualStyleBackColor = false;

            // Bölüm başlıkları
            lblBaslikKaynak.AutoSize = true;
            lblBaslikKaynak.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBaslikKaynak.ForeColor = Color.FromArgb(30, 41, 59);
            lblBaslikKaynak.Location = new Point(28, 70);
            lblBaslikKaynak.Name = "lblBaslikKaynak";
            lblBaslikKaynak.Text = "Çevrilecek Metin";

            lblBaslikSonuc.AutoSize = true;
            lblBaslikSonuc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBaslikSonuc.ForeColor = Color.FromArgb(30, 41, 59);
            lblBaslikSonuc.Location = new Point(470, 70);
            lblBaslikSonuc.Name = "lblBaslikSonuc";
            lblBaslikSonuc.Text = "Çeviri Sonucu";

            // Kaynak ve hedef metin kutuları (yan yana)
            txtKaynakMetin.BackColor = Color.White;
            txtKaynakMetin.BorderStyle = BorderStyle.FixedSingle;
            txtKaynakMetin.ForeColor = Color.FromArgb(15, 23, 42);
            txtKaynakMetin.Location = new Point(28, 98);
            txtKaynakMetin.Multiline = true;
            txtKaynakMetin.Name = "txtKaynakMetin";
            txtKaynakMetin.ScrollBars = ScrollBars.Vertical;
            txtKaynakMetin.Size = new Size(422, 155);
            txtKaynakMetin.TabIndex = 5;

            txtCeviriSonuc.BackColor = Color.White;
            txtCeviriSonuc.BorderStyle = BorderStyle.FixedSingle;
            txtCeviriSonuc.ForeColor = Color.FromArgb(15, 23, 42);
            txtCeviriSonuc.Location = new Point(470, 98);
            txtCeviriSonuc.Multiline = true;
            txtCeviriSonuc.Name = "txtCeviriSonuc";
            txtCeviriSonuc.ReadOnly = true;
            txtCeviriSonuc.ScrollBars = ScrollBars.Vertical;
            txtCeviriSonuc.Size = new Size(422, 155);
            txtCeviriSonuc.TabIndex = 6;

            // Durum etiketi
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblDurum.ForeColor = Color.FromArgb(71, 85, 105);
            lblDurum.Location = new Point(28, 266);
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "Hazır.";

            // Geçmiş başlığı ve listesi
            lblBaslikGecmis.AutoSize = true;
            lblBaslikGecmis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBaslikGecmis.ForeColor = Color.FromArgb(30, 41, 59);
            lblBaslikGecmis.Location = new Point(28, 302);
            lblBaslikGecmis.Name = "lblBaslikGecmis";
            lblBaslikGecmis.Text = "Çeviri Geçmişi";

            lstGecmis.BackColor = Color.White;
            lstGecmis.BorderStyle = BorderStyle.FixedSingle;
            lstGecmis.ForeColor = Color.FromArgb(15, 23, 42);
            lstGecmis.FormattingEnabled = true;
            lstGecmis.HorizontalScrollbar = true;
            lstGecmis.ItemHeight = 22;
            lstGecmis.Location = new Point(28, 330);
            lstGecmis.Name = "lstGecmis";
            lstGecmis.Size = new Size(864, 248);
            lstGecmis.TabIndex = 7;

            // Kontrolleri forma ekle
            Controls.Add(cmbKaynakDil);
            Controls.Add(btnDilDegistir);
            Controls.Add(cmbHedefDil);
            Controls.Add(btnCevir);
            Controls.Add(btnGecmisKaydet);
            Controls.Add(lblBaslikKaynak);
            Controls.Add(lblBaslikSonuc);
            Controls.Add(txtKaynakMetin);
            Controls.Add(txtCeviriSonuc);
            Controls.Add(lblDurum);
            Controls.Add(lblBaslikGecmis);
            Controls.Add(lstGecmis);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}