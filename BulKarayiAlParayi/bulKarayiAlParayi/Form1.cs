using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bulKarayiAlParayi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random rastgele=new Random();
        private void buttonBaslat_Click(object sender, EventArgs e)
        {
            sayac = 20;
            toplamPuan = 0;
            labelToplamPuan.Text = toplamPuan.ToString();
            timerSure.Start();
            labelKalanSure.Text = "20 sn";
            buttonBaslat.Enabled = false;
            
            pictureBoxKart1.Enabled = true;
            pictureBoxKart2.Enabled = true;
            pictureBoxKart3.Enabled = true;

            listBoxKarisikKartlar.Items.Clear();

            listBoxKartlar.Items.Add("A.png");
            listBoxKartlar.Items.Add("A.png");
            listBoxKartlar.Items.Add("B.png");

            pictureBoxKart1.ImageLocation = "resimler/question.png";
            pictureBoxKart2.ImageLocation = "resimler/question.png";
            pictureBoxKart3.ImageLocation = "resimler/question.png";

            //rastgele listBoxKartlar'den eleman seçip listBoxKarisikKartlar'ye atıyor.
            // listBoxKartlar'den de seçtiği elemanı siliyor.

            for(int i=1;i<=3;i++)
            {
                int sayi = rastgele.Next(0, listBoxKartlar.Items.Count);
                listBoxKarisikKartlar.Items.Add(listBoxKartlar.Items[sayi].ToString());
                listBoxKartlar.Items.RemoveAt(sayi);
            }

        }

        int sayac = 20;
        private void timerSure_Tick(object sender, EventArgs e)
        {
            sayac--;
            labelKalanSure.Text = "";
            labelKalanSure.Text = sayac + " sn";

            if(sayac==0)
            {
                timerSure.Stop();
                pictureBoxKart1.Enabled = false;
                pictureBoxKart2.Enabled = false;
                pictureBoxKart3.Enabled = false;
                buttonYenile.Enabled = false;
                buttonBaslat.Enabled = true;


                DialogResult sonuc= MessageBox.Show($"Oyun Bitti... \nPuanınız : {toplamPuan} \nOyun kapatılsın mı ?","Sonuç",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

                if(sonuc==DialogResult.Yes)
                {
                    Application.Exit();
                }

            }
        }

        int toplamPuan = 0;

        // Kart açıldıktan sonra tekrar tıklanıp puan alınmasın diye kartları kilitler.
        private void KartlariAc(bool acik)
        {
            pictureBoxKart1.Enabled = acik;
            pictureBoxKart2.Enabled = acik;
            pictureBoxKart3.Enabled = acik;
        }

        private void pictureBoxKart1_Click(object sender, EventArgs e)
        {
            KartlariAc(false);

            pictureBoxKart1.ImageLocation = $"resimler/{listBoxKarisikKartlar.Items[0]}";
            pictureBoxKart2.ImageLocation = $"resimler/{listBoxKarisikKartlar.Items[1]}";
            pictureBoxKart3.ImageLocation = $"resimler/{listBoxKarisikKartlar.Items[2]}";

            buttonYenile.Enabled = true;

            if (listBoxKarisikKartlar.Items[0].ToString()=="B.png")
            {
                toplamPuan++;
                labelToplamPuan.Text = toplamPuan.ToString();
            }


        }

        private void pictureBoxKart2_Click(object sender, EventArgs e)
        {
            KartlariAc(false);

            pictureBoxKart1.ImageLocation = $"resimler/{listBoxKarisikKartlar.Items[0]}";
            pictureBoxKart2.ImageLocation = $"resimler/{listBoxKarisikKartlar.Items[1]}";
            pictureBoxKart3.ImageLocation = $"resimler/{listBoxKarisikKartlar.Items[2]}";

            buttonYenile.Enabled = true;

            if (listBoxKarisikKartlar.Items[1].ToString() == "B.png")
            {
                toplamPuan++;
                labelToplamPuan.Text = toplamPuan.ToString();
            }
        }

        private void pictureBoxKart3_Click(object sender, EventArgs e)
        {
            KartlariAc(false);

            pictureBoxKart1.ImageLocation = $"resimler/{listBoxKarisikKartlar.Items[0]}";
            pictureBoxKart2.ImageLocation = $"resimler/{listBoxKarisikKartlar.Items[1]}";
            pictureBoxKart3.ImageLocation = $"resimler/{listBoxKarisikKartlar.Items[2]}";

            buttonYenile.Enabled = true;


            if (listBoxKarisikKartlar.Items[2].ToString() == "B.png")
            {
                toplamPuan++;
                labelToplamPuan.Text = toplamPuan.ToString();
            }
        }

        private void buttonYenile_Click(object sender, EventArgs e)
        {
            KartlariAc(true);
            listBoxKarisikKartlar.Items.Clear();

            listBoxKartlar.Items.Add("A.png");
            listBoxKartlar.Items.Add("A.png");
            listBoxKartlar.Items.Add("B.png");

            pictureBoxKart1.ImageLocation = "resimler/question.png";
            pictureBoxKart2.ImageLocation = "resimler/question.png";
            pictureBoxKart3.ImageLocation = "resimler/question.png";

            //rastgele listBoxKartlar'den eleman seçip listBoxKarisikKartlar'ye atıyor.
            // listBoxKartlar'den de seçtiği elemanı siliyor.

            for (int i = 1; i <= 3; i++)
            {
                int sayi = rastgele.Next(0, listBoxKartlar.Items.Count);
                listBoxKarisikKartlar.Items.Add(listBoxKartlar.Items[sayi].ToString());
                listBoxKartlar.Items.RemoveAt(sayi);
            }
        }
    }
}
