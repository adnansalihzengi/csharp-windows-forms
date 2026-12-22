using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrenUcreti
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
          
            comboBox1.Items.Clear();
            comboBox2.Items.Clear();
            comboBox1.Items.Add("Gebze İstasyonu");
            comboBox1.Items.Add("Darıca İstasyonu");
            comboBox1.Items.Add("Osmangazi İstasyonu");
            comboBox1.Items.Add("Fatih İstasyonu");
            comboBox1.Items.Add("Çayırova İstasyonu");
            comboBox1.Items.Add("Tuzla İstasyonu");
            comboBox1.Items.Add("İçmeler İstasyonu");
            comboBox1.Items.Add("Aydıntepe İstasyonu");
            comboBox1.Items.Add("Güzelyalı İstasyonu");
            comboBox1.Items.Add("Tersane İstasyonu");
            comboBox1.Items.Add("Kaynarca İstasyonu");
            comboBox1.Items.Add("Pendik İstasyonu");
            comboBox1.Items.Add("Yunus İstasyonu");
            comboBox1.Items.Add("Kartal İstasyonu");
            comboBox1.Items.Add("Başak İstasyonu");
            comboBox1.Items.Add("Atalar İstasyonu");
            comboBox1.Items.Add("Cevizli İstasyonu");
            comboBox1.Items.Add("Maltepe İstasyonu");
            comboBox1.Items.Add("Süreyya Plajı İstasyonu");
            comboBox1.Items.Add("İdealtepe İstasyonu");
            comboBox1.Items.Add("Küçükyalı İstasyonu");
            comboBox1.Items.Add("Bostancı İstasyonu");
            comboBox1.Items.Add("Suadiye İstasyonu");
            comboBox1.Items.Add("Erenköy İstasyonu");
            comboBox1.Items.Add("Göztepe İstasyonu");
            comboBox1.Items.Add("Feneryolu İstasyonu");
            comboBox1.Items.Add("Söğütlüçeşme İstasyonu");
            comboBox1.Items.Add("Ayrılık Çeşmesi İstasyonu");
            comboBox1.Items.Add("Üsküdar İstasyonu");
            comboBox1.Items.Add("Sirkeci İstasyonu");
            comboBox1.Items.Add("Yenikapı İstasyonu");
            comboBox1.Items.Add("Kazlıçeşme İstasyonu");
            comboBox1.Items.Add("Zeytinburnu İstasyonu");
            comboBox1.Items.Add("Yenimahalle İstasyonu");
            comboBox1.Items.Add("Bakırköy İstasyonu");
            comboBox1.Items.Add("Ataköy İstasyonu");
            comboBox1.Items.Add("Yeşilyurt İstasyonu");
            comboBox1.Items.Add("Yeşilköy İstasyonu");
            comboBox1.Items.Add("Florya Akvaryum İstasyonu");
            comboBox1.Items.Add("Florya İstasyonu");
            comboBox1.Items.Add("Küçükçekmece İstasyonu");
            comboBox1.Items.Add("Mustafa Kemal İstasyonu");
            comboBox1.Items.Add("Halkalı İstasyonu");

            comboBox2.Items.Add("Gebze İstasyonu");
            comboBox2.Items.Add("Darıca İstasyonu");
            comboBox2.Items.Add("Osmangazi İstasyonu");
            comboBox2.Items.Add("Fatih İstasyonu");
            comboBox2.Items.Add("Çayırova İstasyonu");
            comboBox2.Items.Add("Tuzla İstasyonu");
            comboBox2.Items.Add("İçmeler İstasyonu");
            comboBox2.Items.Add("Aydıntepe İstasyonu");
            comboBox2.Items.Add("Güzelyalı İstasyonu");
            comboBox2.Items.Add("Tersane İstasyonu");
            comboBox2.Items.Add("Kaynarca İstasyonu");
            comboBox2.Items.Add("Pendik İstasyonu");
            comboBox2.Items.Add("Yunus İstasyonu");
            comboBox2.Items.Add("Kartal İstasyonu");
            comboBox2.Items.Add("Başak İstasyonu");
            comboBox2.Items.Add("Atalar İstasyonu");
            comboBox2.Items.Add("Cevizli İstasyonu");
            comboBox2.Items.Add("Maltepe İstasyonu");
            comboBox2.Items.Add("Süreyya Plajı İstasyonu");
            comboBox2.Items.Add("İdealtepe İstasyonu");
            comboBox2.Items.Add("Küçükyalı İstasyonu");
            comboBox2.Items.Add("Bostancı İstasyonu");
            comboBox2.Items.Add("Suadiye İstasyonu");
            comboBox2.Items.Add("Erenköy İstasyonu");
            comboBox2.Items.Add("Göztepe İstasyonu");
            comboBox2.Items.Add("Feneryolu İstasyonu");
            comboBox2.Items.Add("Söğütlüçeşme İstasyonu");
            comboBox2.Items.Add("Ayrılık Çeşmesi İstasyonu");
            comboBox2.Items.Add("Üsküdar İstasyonu");
            comboBox2.Items.Add("Sirkeci İstasyonu");
            comboBox2.Items.Add("Yenikapı İstasyonu");
            comboBox2.Items.Add("Kazlıçeşme İstasyonu");
            comboBox2.Items.Add("Zeytinburnu İstasyonu");
            comboBox2.Items.Add("Yenimahalle İstasyonu");
            comboBox2.Items.Add("Bakırköy İstasyonu");
            comboBox2.Items.Add("Ataköy İstasyonu");
            comboBox2.Items.Add("Yeşilyurt İstasyonu");
            comboBox2.Items.Add("Yeşilköy İstasyonu");
            comboBox2.Items.Add("Florya Akvaryum İstasyonu");
            comboBox2.Items.Add("Florya İstasyonu");
            comboBox2.Items.Add("Küçükçekmece İstasyonu");
            comboBox2.Items.Add("Mustafa Kemal İstasyonu");
            comboBox2.Items.Add("Halkalı İstasyonu");


        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox2.Items.Clear();
            comboBox1.Items.Add("Halkalı İstasyonu");
            comboBox1.Items.Add("Mustafa Kemal İstasyonu");
            comboBox1.Items.Add("Küçükçekmece İstasyonu");
            comboBox1.Items.Add("Halkalı İstasyonu");
            comboBox1.Items.Add("Florya İstasyonu");
            comboBox1.Items.Add("Florya Akvaryum İstasyonu");
            comboBox1.Items.Add("Yeşilköy İstasyonu");
            comboBox1.Items.Add("Yeşilyurt İstasyonu");
            comboBox1.Items.Add("Ataköy İstasyonu");
            comboBox1.Items.Add("Bakırköy İstasyonu");
            comboBox1.Items.Add("Yenimahalle İstasyonu");
            comboBox1.Items.Add("Zeytinburnu İstasyonu");
            comboBox1.Items.Add("Kazlıçeşme İstasyonu");
            comboBox1.Items.Add("Yenikapı İstasyonu");
            comboBox1.Items.Add("Sirkeci İstasyonu");
            comboBox1.Items.Add("Üsküdar İstasyonu");
            comboBox1.Items.Add("Ayrılık Çeşmesi İstasyonu");
            comboBox1.Items.Add("Söğütlüçeşme İstasyonu");
            comboBox1.Items.Add("Feneryolu İstasyonu");
            comboBox1.Items.Add("Göztepe İstasyonu");
            comboBox1.Items.Add("Erenköy İstasyonu");
            comboBox1.Items.Add("Suadiye İstasyonu");
            comboBox1.Items.Add("Bostancı İstasyonu");
            comboBox1.Items.Add("Küçükyalı İstasyonu");
            comboBox1.Items.Add("İdealtepe İstasyonu");
            comboBox1.Items.Add("Süreyya Plajı İstasyonu");
            comboBox1.Items.Add("Maltepe İstasyonu");
            comboBox1.Items.Add("Cevizli İstasyonu");
            comboBox1.Items.Add("Atalar İstasyonu");
            comboBox1.Items.Add("Başak İstasyonu");
            comboBox1.Items.Add("Kartal İstasyonu");
            comboBox1.Items.Add("Yunus İstasyonu");
            comboBox1.Items.Add("Pendik İstasyonu");
            comboBox1.Items.Add("Kaynarca İstasyonu");
            comboBox1.Items.Add("Tersane İstasyonu");
            comboBox1.Items.Add("Güzelyalı İstasyonu");
            comboBox1.Items.Add("Aydıntepe İstasyonu");
            comboBox1.Items.Add("İçmeler İstasyonu");
            comboBox1.Items.Add("Tuzla İstasyonu");
            comboBox1.Items.Add("Çayırova İstasyonu");
            comboBox1.Items.Add("Fatih İstasyonu");
            comboBox1.Items.Add("Osmangazi İstasyonu");
            comboBox1.Items.Add("Darıca İstasyonu");
            comboBox1.Items.Add("Gebze İstasyonu");

            comboBox2.Items.Add("Halkalı İstasyonu");
            comboBox2.Items.Add("Mustafa Kemal İstasyonu");
            comboBox2.Items.Add("Küçükçekmece İstasyonu");
            comboBox2.Items.Add("Halkalı İstasyonu");
            comboBox2.Items.Add("Florya İstasyonu");
            comboBox2.Items.Add("Florya Akvaryum İstasyonu");
            comboBox2.Items.Add("Yeşilköy İstasyonu");
            comboBox2.Items.Add("Yeşilyurt İstasyonu");
            comboBox2.Items.Add("Ataköy İstasyonu");
            comboBox2.Items.Add("Bakırköy İstasyonu");
            comboBox2.Items.Add("Yenimahalle İstasyonu");
            comboBox2.Items.Add("Zeytinburnu İstasyonu");
            comboBox2.Items.Add("Kazlıçeşme İstasyonu");
            comboBox2.Items.Add("Yenikapı İstasyonu");
            comboBox2.Items.Add("Sirkeci İstasyonu");
            comboBox2.Items.Add("Üsküdar İstasyonu");
            comboBox2.Items.Add("Ayrılık Çeşmesi İstasyonu");
            comboBox2.Items.Add("Söğütlüçeşme İstasyonu");
            comboBox2.Items.Add("Feneryolu İstasyonu");
            comboBox2.Items.Add("Göztepe İstasyonu");
            comboBox2.Items.Add("Erenköy İstasyonu");
            comboBox2.Items.Add("Suadiye İstasyonu");
            comboBox2.Items.Add("Bostancı İstasyonu");
            comboBox2.Items.Add("Küçükyalı İstasyonu");
            comboBox2.Items.Add("İdealtepe İstasyonu");
            comboBox2.Items.Add("Süreyya Plajı İstasyonu");
            comboBox2.Items.Add("Maltepe İstasyonu");
            comboBox2.Items.Add("Cevizli İstasyonu");
            comboBox2.Items.Add("Atalar İstasyonu");
            comboBox2.Items.Add("Başak İstasyonu");
            comboBox2.Items.Add("Kartal İstasyonu");
            comboBox2.Items.Add("Yunus İstasyonu");
            comboBox2.Items.Add("Pendik İstasyonu");
            comboBox2.Items.Add("Kaynarca İstasyonu");
            comboBox2.Items.Add("Tersane İstasyonu");
            comboBox2.Items.Add("Güzelyalı İstasyonu");
            comboBox2.Items.Add("Aydıntepe İstasyonu");
            comboBox2.Items.Add("İçmeler İstasyonu");
            comboBox2.Items.Add("Tuzla İstasyonu");
            comboBox2.Items.Add("Çayırova İstasyonu");
            comboBox2.Items.Add("Fatih İstasyonu");
            comboBox2.Items.Add("Osmangazi İstasyonu");
            comboBox2.Items.Add("Darıca İstasyonu");
            comboBox2.Items.Add("Gebze İstasyonu");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex==-1)
            {
                MessageBox.Show("Lütfen istasyon seçimi yapınız.","İstasyon Seçimi !",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            else
            {
                if(comboBox2.SelectedIndex<=comboBox1.SelectedIndex)
                {
                    MessageBox.Show("İniş Durağı biniş durağından önce olamaz.", "Durak Seçimi !", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    if(textBox1.Text.Trim()=="")
                    {
                        MessageBox.Show("Lütfen Yolcu sayısını giriniz.", "Veri hatası !", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                    else
                    {
                        int yolcuSayisi = Convert.ToInt32(textBox1.Text.Trim());
                        
                        if(textBox2.Text.Trim()=="")
                        {
                            textBox2.Text = "0";
                        }

                        int ogrenciSayisi = Convert.ToInt32(textBox2.Text.Trim());

                        int binisDuragi = comboBox1.SelectedIndex;
                        int inisDuragi = comboBox2.SelectedIndex;

                        int durakSayisi = inisDuragi - binisDuragi;

                        double ucret;

                        if(durakSayisi<=7)
                        {
                            ucret = 27.00;
                        }
                        else if(durakSayisi<=14)
                        {
                            ucret = 34.72;
                        }
                        else if (durakSayisi <= 21)
                        {
                            ucret = 40.08;
                        }
                        else if (durakSayisi <= 28)
                        {
                            ucret = 46.22;
                        }
                        else if (durakSayisi <= 35)
                        {
                            ucret = 53.99;
                        }
                        else
                        {
                            ucret = 59.76;
                        }

                        int tamYolcuSayisi = yolcuSayisi - ogrenciSayisi;

                        double indirimliUcret = ucret * 48 / 100;

                        double toplamFiyat = tamYolcuSayisi * ucret + ogrenciSayisi * indirimliUcret;

                        label6.Text = toplamFiyat.ToString() + " TL";
                        label10.Text = durakSayisi.ToString();

                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
