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
            if (textBox1.Text.Trim() == "" || textBox2.Text.Trim() == "" || comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen ad, soyad ve sınıf bilgilerini doldurunuz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void KayitSec(int indeks)
        {
            listView1.Items[indeks].Selected = true;
            listView1.Items[indeks].EnsureVisible();
            listView1.Focus();
        }

        // Kayıt sayısını yazar, gezinme düğmelerini seçili kayda göre açar veya kapatır.
        private void DurumuGuncelle()
        {
            int adet = listView1.Items.Count;
            int secili = listView1.SelectedIndices.Count > 0 ? listView1.SelectedIndices[0] : -1;
            bool aramaAcik = button9.Enabled;

            label16.Text = adet.ToString();
            button5.Enabled = !aramaAcik && adet > 0 && secili != 0;
            button6.Enabled = !aramaAcik && secili > 0;
            button7.Enabled = !aramaAcik && secili < adet - 1;
            button8.Enabled = !aramaAcik && adet > 0 && secili != adet - 1;
        }

        // EKLE
        private void button1_Click(object sender, EventArgs e)
        {
            int numara;
            if (!int.TryParse(textBox3.Text.Trim(), out numara))
            {
                MessageBox.Show("Lütfen geçerli bir numara giriniz.", "Hatalı Numara", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!BilgilerTamMi())
            {
                return;
            }

            foreach (ListViewItem kayit in listView1.Items)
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
                ogrenci = new Ogrenci(listView1.Items.Count + 1, numara, textBox1.Text.Trim(), textBox2.Text.Trim(), comboBox1.SelectedItem.ToString());
            }
            catch (Exception hata)
            {
                // Ogrenci sınıfı 0 ve eksi numarayı kabul etmiyor.
                MessageBox.Show(hata.Message, "Hatalı Numara", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem yeni = listView1.Items.Add(ogrenci.No.ToString());
            yeni.SubItems.Add(ogrenci.Ad);
            yeni.SubItems.Add(ogrenci.Soyad);
            yeni.SubItems.Add(ogrenci.Sinif);

            textBox3.Text = "";
            textBox1.Text = "";
            textBox2.Text = "";
            comboBox1.SelectedIndex = -1;
            KayitSec(yeni.Index);
            DurumuGuncelle();
        }

        // SİL
        private void button2_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Lütfen listeden silinecek öğrenciyi seçiniz.", "Seçim Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem secili = listView1.SelectedItems[0];
            string adSoyad = secili.SubItems[1].Text + " " + secili.SubItems[2].Text;
            DialogResult cevap = MessageBox.Show(adSoyad + " silinsin mi?", "Kayıt Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                secili.Remove();
                labelkayitno.Text = "";
                labelno.Text = "";
                labelad.Text = "";
                labelsoyad.Text = "";
                labelsinif.Text = "";
                DurumuGuncelle();
            }
        }

        // İLK KAYIT
        private void button5_Click(object sender, EventArgs e)
        {
            KayitSec(0);
        }

        // ÖNCEKİ KAYIT
        private void button6_Click(object sender, EventArgs e)
        {
            KayitSec(listView1.SelectedIndices[0] - 1);
        }

        // SONRAKİ KAYIT
        private void button7_Click(object sender, EventArgs e)
        {
            int secili = listView1.SelectedIndices.Count > 0 ? listView1.SelectedIndices[0] : -1;
            KayitSec(secili + 1);
        }

        // SON KAYIT
        private void button8_Click(object sender, EventArgs e)
        {
            KayitSec(listView1.Items.Count - 1);
        }

        // >>>> : öğrenci listesini gizler veya gösterir.
        private void button10_Click(object sender, EventArgs e)
        {
            int bosluk = groupBox1.Left;
            groupBox3.Visible = !groupBox3.Visible;
            int genislik = groupBox3.Visible ? groupBox3.Right + bosluk : groupBox1.Right + bosluk;
            ClientSize = new Size(genislik, ClientSize.Height);
            button10.Text = groupBox3.Visible ? "<<<<" : ">>>>";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listView1.Items.Add("1");
            listView1.Items[0].SubItems.Add("Ali");
            listView1.Items[0].SubItems.Add("YILMAZ");
            listView1.Items[0].SubItems.Add("10");

            listView1.Items.Add("2");
            listView1.Items[1].SubItems.Add("Ayşe");
            listView1.Items[1].SubItems.Add("KAYA");
            listView1.Items[1].SubItems.Add("10");

            listView1.Items.Add("3");
            listView1.Items[2].SubItems.Add("Mehmet");
            listView1.Items[2].SubItems.Add("ÖZTÜRK");
            listView1.Items[2].SubItems.Add("10");


            listView1.Items.Add("4");
            listView1.Items[3].SubItems.Add("Elif");
            listView1.Items[3].SubItems.Add("ÇELİK");
            listView1.Items[3].SubItems.Add("10");


            listView1.Items.Add("5");
            listView1.Items[4].SubItems.Add("Can");
            listView1.Items[4].SubItems.Add("ŞAHİN");
            listView1.Items[4].SubItems.Add("10");

            DurumuGuncelle();
        }
        bool arananBulunduMu = false;
        int bulunanIndis = -1;
        private void button4_Click(object sender, EventArgs e)
        {
            for(int i=0;i<listView1.Items.Count;i++)
            {
                if (listView1.Items[i].SubItems[0].Text == textBox3.Text)
                {
                    arananBulunduMu = true;
                    bulunanIndis = i;
                    listView1.Items[i].Selected = true;
                    listView1.Focus();

                    textBox1.Text = listView1.Items[i].SubItems[1].Text;
                    textBox2.Text = listView1.Items[i].SubItems[2].Text;
                    comboBox1.SelectedItem = listView1.Items[i].SubItems[3].Text;

                    textBox3.Enabled = false;
                    button1.Enabled = false;
                    button2.Enabled = false;
                    button4.Enabled = false;
                    button3.Enabled = true;
                    button9.Enabled = true;
                    DurumuGuncelle();

                    break;
                }

                


            }



            if (arananBulunduMu==false)
            {
                MessageBox.Show("Öğrenci listede bulunamadı.");
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox3.Enabled = true;
            button1.Enabled = true;
            button2.Enabled = true;
            button4.Enabled = true;
            button3.Enabled = false;
            button9.Enabled = false;
            textBox3.Text = "";
            comboBox1.SelectedIndex = -1;
            textBox1.Text = "";
            textBox2.Text = "";
            listView1.SelectedItems.Clear();
            arananBulunduMu = false;
            DurumuGuncelle();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!BilgilerTamMi())
            {
                return;
            }

            listView1.Items[bulunanIndis].SubItems[1].Text = textBox1.Text;
            listView1.Items[bulunanIndis].SubItems[2].Text = textBox2.Text;
            listView1.Items[bulunanIndis].SubItems[3].Text = comboBox1.SelectedItem.ToString();


            textBox3.Enabled = true;
            button1.Enabled = true;
            button2.Enabled = true;
            button4.Enabled = true;
            button3.Enabled = false;
            button9.Enabled = false;
            textBox3.Text = "";
            comboBox1.SelectedIndex = -1;
            textBox1.Text = "";
            textBox2.Text = "";
            listView1.SelectedItems.Clear();
            arananBulunduMu = false;
            DurumuGuncelle();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(listView1.SelectedItems.Count != 0)
            {
                int kayitNumarasi = listView1.Items.IndexOf(listView1.SelectedItems[0]) + 1;
                labelkayitno.Text = kayitNumarasi.ToString();
                labelno.Text = listView1.SelectedItems[0].SubItems[0].Text;
                labelad.Text = listView1.SelectedItems[0].SubItems[1].Text;
                labelsoyad.Text = listView1.SelectedItems[0].SubItems[2].Text;
                labelsinif.Text = listView1.SelectedItems[0].SubItems[3].Text;
            }

            DurumuGuncelle();
        }
    }
}
