using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rastgeleOgrenciAtama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random rastgeleNesnesi=new Random();

        private void SayilariGuncelle()
        {
            labelGrup1Sayisi.Text = listBoxGrup1.Items.Count.ToString();
            labelGrup2Sayisi.Text = listBoxGrup2.Items.Count.ToString();
        }
        
        private void buttonRastgeleAta_Click(object sender, EventArgs e)
        {
            if(listBoxSinifListesi.Items.Count>0)
            {
                int secilenOgrenciIndeksi = rastgeleNesnesi.Next(0, listBoxSinifListesi.Items.Count);
                string secilenOgrenci = listBoxSinifListesi.Items[secilenOgrenciIndeksi].ToString();

                int rastgeleGrupSec = rastgeleNesnesi.Next(1, 3); // 1 ya da 2 üretecek
                if (rastgeleGrupSec == 1)
                {
                    listBoxGrup1.Items.Add(secilenOgrenci);
                }
                else
                {
                    listBoxGrup2.Items.Add(secilenOgrenci);
                }

                listBoxSinifListesi.Items.RemoveAt(secilenOgrenciIndeksi);
                SayilariGuncelle();
            }
            else
            {
                MessageBox.Show("Sınıf Listesi Boş.","Dikkat !",MessageBoxButtons.OK,MessageBoxIcon.Stop);
            }


        }

        private void buttonRastgeleGrup2_Click(object sender, EventArgs e)
        {
            if (listBoxGrup1.Items.Count > 0)
            {
                int rastgelesec = rastgeleNesnesi.Next(0, listBoxGrup1.Items.Count);
                string secilenOgrenci = listBoxGrup1.Items[rastgelesec].ToString();

                listBoxGrup2.Items.Add(secilenOgrenci);
                listBoxGrup1.Items.RemoveAt(rastgelesec);
                SayilariGuncelle();
            }
            else
            {

                MessageBox.Show("Grup 1 listesi boş","Dikkat",MessageBoxButtons.OK,MessageBoxIcon.Stop);

            }



        }

        private void buttonRastgeleGrup1_Click(object sender, EventArgs e)
        {
            if (listBoxGrup2.Items.Count>0)
            {
                int rastgelesec = rastgeleNesnesi.Next(0, listBoxGrup2.Items.Count);
                string secilenOgrenci = listBoxGrup2.Items[rastgelesec].ToString();
                listBoxGrup1.Items.Add(secilenOgrenci);
                listBoxGrup2.Items.RemoveAt(rastgelesec);
                SayilariGuncelle();
            }
            else
            {
                MessageBox.Show("Grup 2 listesi boş", "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            }
        }

        private void buttonGrup2yeTasi_Click(object sender, EventArgs e)
        {

            if(listBoxGrup1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen öğrenci seçimi yapınız.","Hata",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            else
            {
                string secilenOge = listBoxGrup1.SelectedItem.ToString();
                listBoxGrup2.Items.Add(secilenOge);
                listBoxGrup1.Items.Remove(secilenOge);
                SayilariGuncelle();

            }




            
        }

        private void buttonGrup1eTasi_Click(object sender, EventArgs e)
        {
            if(listBoxGrup2.SelectedItem == null)
            {
                MessageBox.Show("lütfen öğrenci seçiniz.","HATA!!",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            else
            {
                string secob = listBoxGrup2.SelectedItem.ToString();
                listBoxGrup1.Items.Add(secob);
                listBoxGrup2.Items.Remove(secob);
                SayilariGuncelle();
            }
        }   
            
    }
    
}
