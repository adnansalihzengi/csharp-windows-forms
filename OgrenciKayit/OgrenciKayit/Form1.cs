using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OgrenciKayit
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Formdaki bilgiler eksikse uyarır, tamamsa true döner.
        private bool BilgilerTamMi()
        {
            if (textBoxAd.Text.Trim() == "" || textBoxSoyad.Text.Trim() == "" || comboBoxSinif.SelectedItem == null)
            {
                MessageBox.Show("Lütfen ad, soyad ve sınıf bilgilerini doldurunuz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void KayitSec(int indeks)
        {
            listViewOgrenciler.Items[indeks].Selected = true;
            listViewOgrenciler.Items[indeks].EnsureVisible();
            listViewOgrenciler.Focus();
        }

        // Kayıt sayısını yazar, gezinme düğmelerini seçili kayda göre açar veya kapatır.
        private void DurumuGuncelle()
        {
            int adet = listViewOgrenciler.Items.Count;
            int secili = listViewOgrenciler.SelectedIndices.Count > 0 ? listViewOgrenciler.SelectedIndices[0] : -1;
            bool aramaAcik = buttonIptal.Enabled;

            labelOgrenciSayisi.Text = adet.ToString();
            buttonIlkKayit.Enabled = !aramaAcik && adet > 0 && secili != 0;
            buttonOncekiKayit.Enabled = !aramaAcik && secili > 0;
            buttonSonrakiKayit.Enabled = !aramaAcik && secili < adet - 1;
            buttonSonKayit.Enabled = !aramaAcik && adet > 0 && secili != adet - 1;
        }

        // EKLE
        private void buttonEkle_Click(object sender, EventArgs e)
        {
            int numara;
            if (!int.TryParse(textBoxNo.Text.Trim(), out numara))
            {
                MessageBox.Show("Lütfen geçerli bir numara giriniz.", "Hatalı Numara", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!BilgilerTamMi())
            {
                return;
            }

            foreach (ListViewItem kayit in listViewOgrenciler.Items)
            {
                if (kayit.SubItems[0].Text == numara.ToString())
                {
                    MessageBox.Show("Bu numarayla kayıtlı bir öğrenci var.", "Aynı Numara", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            Ogrenci ogrenci;
            try
            {
                ogrenci = new Ogrenci(listViewOgrenciler.Items.Count + 1, numara, textBoxAd.Text.Trim(), textBoxSoyad.Text.Trim(), comboBoxSinif.SelectedItem.ToString());
            }
            catch (Exception hata)
            {
                // Ogrenci sınıfı 0 ve eksi numarayı kabul etmiyor.
                MessageBox.Show(hata.Message, "Hatalı Numara", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem yeni = listViewOgrenciler.Items.Add(ogrenci.No.ToString());
            yeni.SubItems.Add(ogrenci.Ad);
            yeni.SubItems.Add(ogrenci.Soyad);
            yeni.SubItems.Add(ogrenci.Sinif);

            textBoxNo.Text = "";
            textBoxAd.Text = "";
            textBoxSoyad.Text = "";
            comboBoxSinif.SelectedIndex = -1;
            KayitSec(yeni.Index);
            DurumuGuncelle();
        }

        // SİL
        private void buttonSil_Click(object sender, EventArgs e)
        {
            if (listViewOgrenciler.SelectedItems.Count == 0)
            {
                MessageBox.Show("Lütfen listeden silinecek öğrenciyi seçiniz.", "Seçim Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem secili = listViewOgrenciler.SelectedItems[0];
            string adSoyad = secili.SubItems[1].Text + " " + secili.SubItems[2].Text;
            DialogResult cevap = MessageBox.Show(adSoyad + " silinsin mi?", "Kayıt Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                secili.Remove();
                labelKayitNo.Text = "";
                labelNo.Text = "";
                labelAd.Text = "";
                labelSoyad.Text = "";
                labelSinif.Text = "";
                DurumuGuncelle();
            }
        }

        // İLK KAYIT
        private void buttonIlkKayit_Click(object sender, EventArgs e)
        {
            KayitSec(0);
        }

        // ÖNCEKİ KAYIT
        private void buttonOncekiKayit_Click(object sender, EventArgs e)
        {
            KayitSec(listViewOgrenciler.SelectedIndices[0] - 1);
        }

        // SONRAKİ KAYIT
        private void buttonSonrakiKayit_Click(object sender, EventArgs e)
        {
            int secili = listViewOgrenciler.SelectedIndices.Count > 0 ? listViewOgrenciler.SelectedIndices[0] : -1;
            KayitSec(secili + 1);
        }

        // SON KAYIT
        private void buttonSonKayit_Click(object sender, EventArgs e)
        {
            KayitSec(listViewOgrenciler.Items.Count - 1);
        }

        // >>>> : öğrenci listesini gizler veya gösterir.
        private void buttonListeyiGizle_Click(object sender, EventArgs e)
        {
            int bosluk = groupBoxOgrenci.Left;
            groupBoxListe.Visible = !groupBoxListe.Visible;
            int genislik = groupBoxListe.Visible ? groupBoxListe.Right + bosluk : groupBoxOgrenci.Right + bosluk;
            ClientSize = new Size(genislik, ClientSize.Height);
            buttonListeyiGizle.Text = groupBoxListe.Visible ? "<<<<" : ">>>>";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listViewOgrenciler.Items.Add("1");
            listViewOgrenciler.Items[0].SubItems.Add("Ali");
            listViewOgrenciler.Items[0].SubItems.Add("YILMAZ");
            listViewOgrenciler.Items[0].SubItems.Add("10");

            listViewOgrenciler.Items.Add("2");
            listViewOgrenciler.Items[1].SubItems.Add("Ayşe");
            listViewOgrenciler.Items[1].SubItems.Add("KAYA");
            listViewOgrenciler.Items[1].SubItems.Add("10");

            listViewOgrenciler.Items.Add("3");
            listViewOgrenciler.Items[2].SubItems.Add("Mehmet");
            listViewOgrenciler.Items[2].SubItems.Add("ÖZTÜRK");
            listViewOgrenciler.Items[2].SubItems.Add("10");


            listViewOgrenciler.Items.Add("4");
            listViewOgrenciler.Items[3].SubItems.Add("Elif");
            listViewOgrenciler.Items[3].SubItems.Add("ÇELİK");
            listViewOgrenciler.Items[3].SubItems.Add("10");


            listViewOgrenciler.Items.Add("5");
            listViewOgrenciler.Items[4].SubItems.Add("Can");
            listViewOgrenciler.Items[4].SubItems.Add("ŞAHİN");
            listViewOgrenciler.Items[4].SubItems.Add("10");

            DurumuGuncelle();
        }
        bool arananBulunduMu = false;
        int bulunanIndis = -1;
        private void buttonAra_Click(object sender, EventArgs e)
        {
            for(int i=0;i<listViewOgrenciler.Items.Count;i++)
            {
                if (listViewOgrenciler.Items[i].SubItems[0].Text == textBoxNo.Text)
                {
                    arananBulunduMu = true;
                    bulunanIndis = i;
                    listViewOgrenciler.Items[i].Selected = true;
                    listViewOgrenciler.Focus();

                    textBoxAd.Text = listViewOgrenciler.Items[i].SubItems[1].Text;
                    textBoxSoyad.Text = listViewOgrenciler.Items[i].SubItems[2].Text;
                    comboBoxSinif.SelectedItem = listViewOgrenciler.Items[i].SubItems[3].Text;

                    textBoxNo.Enabled = false;
                    buttonEkle.Enabled = false;
                    buttonSil.Enabled = false;
                    buttonAra.Enabled = false;
                    buttonGuncelle.Enabled = true;
                    buttonIptal.Enabled = true;
                    DurumuGuncelle();

                    break;
                }

                


            }



            if (arananBulunduMu==false)
            {
                MessageBox.Show("Öğrenci listede bulunamadı.");
            }
        }

        private void buttonIptal_Click(object sender, EventArgs e)
        {
            textBoxNo.Enabled = true;
            buttonEkle.Enabled = true;
            buttonSil.Enabled = true;
            buttonAra.Enabled = true;
            buttonGuncelle.Enabled = false;
            buttonIptal.Enabled = false;
            textBoxNo.Text = "";
            comboBoxSinif.SelectedIndex = -1;
            textBoxAd.Text = "";
            textBoxSoyad.Text = "";
            listViewOgrenciler.SelectedItems.Clear();
            arananBulunduMu = false;
            DurumuGuncelle();
        }

        private void buttonGuncelle_Click(object sender, EventArgs e)
        {
            if (!BilgilerTamMi())
            {
                return;
            }

            listViewOgrenciler.Items[bulunanIndis].SubItems[1].Text = textBoxAd.Text;
            listViewOgrenciler.Items[bulunanIndis].SubItems[2].Text = textBoxSoyad.Text;
            listViewOgrenciler.Items[bulunanIndis].SubItems[3].Text = comboBoxSinif.SelectedItem.ToString();


            textBoxNo.Enabled = true;
            buttonEkle.Enabled = true;
            buttonSil.Enabled = true;
            buttonAra.Enabled = true;
            buttonGuncelle.Enabled = false;
            buttonIptal.Enabled = false;
            textBoxNo.Text = "";
            comboBoxSinif.SelectedIndex = -1;
            textBoxAd.Text = "";
            textBoxSoyad.Text = "";
            listViewOgrenciler.SelectedItems.Clear();
            arananBulunduMu = false;
            DurumuGuncelle();
        }

        private void listViewOgrenciler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(listViewOgrenciler.SelectedItems.Count != 0)
            {
                int kayitNumarasi = listViewOgrenciler.Items.IndexOf(listViewOgrenciler.SelectedItems[0]) + 1;
                labelKayitNo.Text = kayitNumarasi.ToString();
                labelNo.Text = listViewOgrenciler.SelectedItems[0].SubItems[0].Text;
                labelAd.Text = listViewOgrenciler.SelectedItems[0].SubItems[1].Text;
                labelSoyad.Text = listViewOgrenciler.SelectedItems[0].SubItems[2].Text;
                labelSinif.Text = listViewOgrenciler.SelectedItems[0].SubItems[3].Text;
            }

            DurumuGuncelle();
        }
    }
}
