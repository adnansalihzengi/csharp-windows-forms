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
            label4.Text = toplamPuan.ToString();
            timer1.Start();
            label2.Text = "20 sn";
            buttonBaslat.Enabled = false;
            
            pictureBox1.Enabled = true;
            pictureBox2.Enabled = true;
            pictureBox3.Enabled = true;

            listBox2.Items.Clear();

            listBox1.Items.Add("A.png");
            listBox1.Items.Add("A.png");
            listBox1.Items.Add("B.png");

            pictureBox1.ImageLocation = "resimler/question.png";
            pictureBox2.ImageLocation = "resimler/question.png";
            pictureBox3.ImageLocation = "resimler/question.png";

            //rastgele listbox1'den eleman seçip listbox2'ye atıyor.
            // listbox1'den de seçtiği elemanı siliyor.

            for(int i=1;i<=3;i++)
            {
                int sayi = rastgele.Next(0, listBox1.Items.Count);
                listBox2.Items.Add(listBox1.Items[sayi].ToString());
                listBox1.Items.RemoveAt(sayi);
            }

        }

        int sayac = 20;
        private void timer1_Tick(object sender, EventArgs e)
        {
            sayac--;
            label2.Text = "";
            label2.Text = sayac + " sn";

            if(sayac==0)
            {
                timer1.Stop();
                pictureBox1.Enabled = false;
                pictureBox2.Enabled = false;
                pictureBox3.Enabled = false;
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
            pictureBox1.Enabled = acik;
            pictureBox2.Enabled = acik;
            pictureBox3.Enabled = acik;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            KartlariAc(false);

            pictureBox1.ImageLocation = $"resimler/{listBox2.Items[0]}";
            pictureBox2.ImageLocation = $"resimler/{listBox2.Items[1]}";
            pictureBox3.ImageLocation = $"resimler/{listBox2.Items[2]}";

            buttonYenile.Enabled = true;

            if (listBox2.Items[0].ToString()=="B.png")
            {
                toplamPuan++;
                label4.Text = toplamPuan.ToString();
            }


        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            KartlariAc(false);

            pictureBox1.ImageLocation = $"resimler/{listBox2.Items[0]}";
            pictureBox2.ImageLocation = $"resimler/{listBox2.Items[1]}";
            pictureBox3.ImageLocation = $"resimler/{listBox2.Items[2]}";

            buttonYenile.Enabled = true;

            if (listBox2.Items[1].ToString() == "B.png")
            {
                toplamPuan++;
                label4.Text = toplamPuan.ToString();
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            KartlariAc(false);

            pictureBox1.ImageLocation = $"resimler/{listBox2.Items[0]}";
            pictureBox2.ImageLocation = $"resimler/{listBox2.Items[1]}";
            pictureBox3.ImageLocation = $"resimler/{listBox2.Items[2]}";

            buttonYenile.Enabled = true;


            if (listBox2.Items[2].ToString() == "B.png")
            {
                toplamPuan++;
                label4.Text = toplamPuan.ToString();
            }
        }

        private void buttonYenile_Click(object sender, EventArgs e)
        {
            KartlariAc(true);
            listBox2.Items.Clear();

            listBox1.Items.Add("A.png");
            listBox1.Items.Add("A.png");
            listBox1.Items.Add("B.png");

            pictureBox1.ImageLocation = "resimler/question.png";
            pictureBox2.ImageLocation = "resimler/question.png";
            pictureBox3.ImageLocation = "resimler/question.png";

            //rastgele listbox1'den eleman seçip listbox2'ye atıyor.
            // listbox1'den de seçtiği elemanı siliyor.

            for (int i = 1; i <= 3; i++)
            {
                int sayi = rastgele.Next(0, listBox1.Items.Count);
                listBox2.Items.Add(listBox1.Items[sayi].ToString());
                listBox1.Items.RemoveAt(sayi);
            }
        }
    }
}
