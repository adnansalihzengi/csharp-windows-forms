using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace listboxOrnek06102025
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonTemizle_Click(object sender, EventArgs e)
        {
            listBoxMeyve.Items.Clear();
        }

        private void buttonSil_Click(object sender, EventArgs e)
        {
            listBoxMeyve.Items.RemoveAt(4);
        }

        private void buttonEkle_Click(object sender, EventArgs e)
        {
            listBoxMeyve.Items.Add("ERİK");
        }

        private void buttonKontrolEt_Click(object sender, EventArgs e)
        {
            if(listBoxMeyve.Items.Contains("ERİK"))
            {
                MessageBox.Show("Erik Listede Mevcut");
            }
            else
            {
                MessageBox.Show("Erik listede yoktur.");
            }
        }

        private void buttonElemanSayisi_Click(object sender, EventArgs e)
        {
            int sayi=listBoxMeyve.Items.Count;
            MessageBox.Show("Eleman Sayısı = "+sayi);
        }

        private void buttonSirasiniBul_Click(object sender, EventArgs e)
        {
            int arananElemanIndeksi=listBoxMeyve.Items.IndexOf("MUŞMULA");
            MessageBox.Show("Aranan Eleman "+(arananElemanIndeksi+1)+". sıradadır.");
        }

        private void buttonArayaEkle_Click(object sender, EventArgs e)
        {
            listBoxMeyve.Items.Insert(3, "KİVİ");
        }

        private void buttonSeciliElemaniGoster_Click(object sender, EventArgs e)
        {
            if(listBoxMeyve.SelectedItem==null)
            {
                MessageBox.Show("Bir şey seçilmedi.");
            }
            else
            {
                string seciliEleman = listBoxMeyve.SelectedItem.ToString();

                MessageBox.Show("Seçili Eleman =" + seciliEleman);

            }
            
        }

        private void buttonSeciliIndeksiGoster_Click(object sender, EventArgs e)
        {
            if(listBoxMeyve.SelectedIndex==-1)
            {
                MessageBox.Show("Bir Öge Seçiniz...");
            }
            else
            {
                int seciliIndeks = listBoxMeyve.SelectedIndex;

                MessageBox.Show("Seçili Ögenin İndeksi = " + seciliIndeks);
            }
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listBoxMeyve.Sorted=true;
        }
    }
}
