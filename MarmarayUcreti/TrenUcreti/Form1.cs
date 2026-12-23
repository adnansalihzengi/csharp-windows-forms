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

        private void radioButtonGebzeHalkali_CheckedChanged(object sender, EventArgs e)
        {
          
            comboBoxBinis.Items.Clear();
            comboBoxInis.Items.Clear();
            comboBoxBinis.Items.Add("Gebze İstasyonu");
            comboBoxBinis.Items.Add("Darıca İstasyonu");
            comboBoxBinis.Items.Add("Osmangazi İstasyonu");
            comboBoxBinis.Items.Add("Fatih İstasyonu");
            comboBoxBinis.Items.Add("Çayırova İstasyonu");
            comboBoxBinis.Items.Add("Tuzla İstasyonu");
            comboBoxBinis.Items.Add("İçmeler İstasyonu");
            comboBoxBinis.Items.Add("Aydıntepe İstasyonu");
            comboBoxBinis.Items.Add("Güzelyalı İstasyonu");
            comboBoxBinis.Items.Add("Tersane İstasyonu");
            comboBoxBinis.Items.Add("Kaynarca İstasyonu");
            comboBoxBinis.Items.Add("Pendik İstasyonu");
            comboBoxBinis.Items.Add("Yunus İstasyonu");
            comboBoxBinis.Items.Add("Kartal İstasyonu");
            comboBoxBinis.Items.Add("Başak İstasyonu");
            comboBoxBinis.Items.Add("Atalar İstasyonu");
            comboBoxBinis.Items.Add("Cevizli İstasyonu");
            comboBoxBinis.Items.Add("Maltepe İstasyonu");
            comboBoxBinis.Items.Add("Süreyya Plajı İstasyonu");
            comboBoxBinis.Items.Add("İdealtepe İstasyonu");
            comboBoxBinis.Items.Add("Küçükyalı İstasyonu");
            comboBoxBinis.Items.Add("Bostancı İstasyonu");
            comboBoxBinis.Items.Add("Suadiye İstasyonu");
            comboBoxBinis.Items.Add("Erenköy İstasyonu");
            comboBoxBinis.Items.Add("Göztepe İstasyonu");
            comboBoxBinis.Items.Add("Feneryolu İstasyonu");
            comboBoxBinis.Items.Add("Söğütlüçeşme İstasyonu");
            comboBoxBinis.Items.Add("Ayrılık Çeşmesi İstasyonu");
            comboBoxBinis.Items.Add("Üsküdar İstasyonu");
            comboBoxBinis.Items.Add("Sirkeci İstasyonu");
            comboBoxBinis.Items.Add("Yenikapı İstasyonu");
            comboBoxBinis.Items.Add("Kazlıçeşme İstasyonu");
            comboBoxBinis.Items.Add("Zeytinburnu İstasyonu");
            comboBoxBinis.Items.Add("Yenimahalle İstasyonu");
            comboBoxBinis.Items.Add("Bakırköy İstasyonu");
            comboBoxBinis.Items.Add("Ataköy İstasyonu");
            comboBoxBinis.Items.Add("Yeşilyurt İstasyonu");
            comboBoxBinis.Items.Add("Yeşilköy İstasyonu");
            comboBoxBinis.Items.Add("Florya Akvaryum İstasyonu");
            comboBoxBinis.Items.Add("Florya İstasyonu");
            comboBoxBinis.Items.Add("Küçükçekmece İstasyonu");
            comboBoxBinis.Items.Add("Mustafa Kemal İstasyonu");
            comboBoxBinis.Items.Add("Halkalı İstasyonu");

            comboBoxInis.Items.Add("Gebze İstasyonu");
            comboBoxInis.Items.Add("Darıca İstasyonu");
            comboBoxInis.Items.Add("Osmangazi İstasyonu");
            comboBoxInis.Items.Add("Fatih İstasyonu");
            comboBoxInis.Items.Add("Çayırova İstasyonu");
            comboBoxInis.Items.Add("Tuzla İstasyonu");
            comboBoxInis.Items.Add("İçmeler İstasyonu");
            comboBoxInis.Items.Add("Aydıntepe İstasyonu");
            comboBoxInis.Items.Add("Güzelyalı İstasyonu");
            comboBoxInis.Items.Add("Tersane İstasyonu");
            comboBoxInis.Items.Add("Kaynarca İstasyonu");
            comboBoxInis.Items.Add("Pendik İstasyonu");
            comboBoxInis.Items.Add("Yunus İstasyonu");
            comboBoxInis.Items.Add("Kartal İstasyonu");
            comboBoxInis.Items.Add("Başak İstasyonu");
            comboBoxInis.Items.Add("Atalar İstasyonu");
            comboBoxInis.Items.Add("Cevizli İstasyonu");
            comboBoxInis.Items.Add("Maltepe İstasyonu");
            comboBoxInis.Items.Add("Süreyya Plajı İstasyonu");
            comboBoxInis.Items.Add("İdealtepe İstasyonu");
            comboBoxInis.Items.Add("Küçükyalı İstasyonu");
            comboBoxInis.Items.Add("Bostancı İstasyonu");
            comboBoxInis.Items.Add("Suadiye İstasyonu");
            comboBoxInis.Items.Add("Erenköy İstasyonu");
            comboBoxInis.Items.Add("Göztepe İstasyonu");
            comboBoxInis.Items.Add("Feneryolu İstasyonu");
            comboBoxInis.Items.Add("Söğütlüçeşme İstasyonu");
            comboBoxInis.Items.Add("Ayrılık Çeşmesi İstasyonu");
            comboBoxInis.Items.Add("Üsküdar İstasyonu");
            comboBoxInis.Items.Add("Sirkeci İstasyonu");
            comboBoxInis.Items.Add("Yenikapı İstasyonu");
            comboBoxInis.Items.Add("Kazlıçeşme İstasyonu");
            comboBoxInis.Items.Add("Zeytinburnu İstasyonu");
            comboBoxInis.Items.Add("Yenimahalle İstasyonu");
            comboBoxInis.Items.Add("Bakırköy İstasyonu");
            comboBoxInis.Items.Add("Ataköy İstasyonu");
            comboBoxInis.Items.Add("Yeşilyurt İstasyonu");
            comboBoxInis.Items.Add("Yeşilköy İstasyonu");
            comboBoxInis.Items.Add("Florya Akvaryum İstasyonu");
            comboBoxInis.Items.Add("Florya İstasyonu");
            comboBoxInis.Items.Add("Küçükçekmece İstasyonu");
            comboBoxInis.Items.Add("Mustafa Kemal İstasyonu");
            comboBoxInis.Items.Add("Halkalı İstasyonu");


        }

        private void radioButtonHalkaliGebze_CheckedChanged(object sender, EventArgs e)
        {
            comboBoxBinis.Items.Clear();
            comboBoxInis.Items.Clear();
            comboBoxBinis.Items.Add("Halkalı İstasyonu");
            comboBoxBinis.Items.Add("Mustafa Kemal İstasyonu");
            comboBoxBinis.Items.Add("Küçükçekmece İstasyonu");
            comboBoxBinis.Items.Add("Florya İstasyonu");
            comboBoxBinis.Items.Add("Florya Akvaryum İstasyonu");
            comboBoxBinis.Items.Add("Yeşilköy İstasyonu");
            comboBoxBinis.Items.Add("Yeşilyurt İstasyonu");
            comboBoxBinis.Items.Add("Ataköy İstasyonu");
            comboBoxBinis.Items.Add("Bakırköy İstasyonu");
            comboBoxBinis.Items.Add("Yenimahalle İstasyonu");
            comboBoxBinis.Items.Add("Zeytinburnu İstasyonu");
            comboBoxBinis.Items.Add("Kazlıçeşme İstasyonu");
            comboBoxBinis.Items.Add("Yenikapı İstasyonu");
            comboBoxBinis.Items.Add("Sirkeci İstasyonu");
            comboBoxBinis.Items.Add("Üsküdar İstasyonu");
            comboBoxBinis.Items.Add("Ayrılık Çeşmesi İstasyonu");
            comboBoxBinis.Items.Add("Söğütlüçeşme İstasyonu");
            comboBoxBinis.Items.Add("Feneryolu İstasyonu");
            comboBoxBinis.Items.Add("Göztepe İstasyonu");
            comboBoxBinis.Items.Add("Erenköy İstasyonu");
            comboBoxBinis.Items.Add("Suadiye İstasyonu");
            comboBoxBinis.Items.Add("Bostancı İstasyonu");
            comboBoxBinis.Items.Add("Küçükyalı İstasyonu");
            comboBoxBinis.Items.Add("İdealtepe İstasyonu");
            comboBoxBinis.Items.Add("Süreyya Plajı İstasyonu");
            comboBoxBinis.Items.Add("Maltepe İstasyonu");
            comboBoxBinis.Items.Add("Cevizli İstasyonu");
            comboBoxBinis.Items.Add("Atalar İstasyonu");
            comboBoxBinis.Items.Add("Başak İstasyonu");
            comboBoxBinis.Items.Add("Kartal İstasyonu");
            comboBoxBinis.Items.Add("Yunus İstasyonu");
            comboBoxBinis.Items.Add("Pendik İstasyonu");
            comboBoxBinis.Items.Add("Kaynarca İstasyonu");
            comboBoxBinis.Items.Add("Tersane İstasyonu");
            comboBoxBinis.Items.Add("Güzelyalı İstasyonu");
            comboBoxBinis.Items.Add("Aydıntepe İstasyonu");
            comboBoxBinis.Items.Add("İçmeler İstasyonu");
            comboBoxBinis.Items.Add("Tuzla İstasyonu");
            comboBoxBinis.Items.Add("Çayırova İstasyonu");
            comboBoxBinis.Items.Add("Fatih İstasyonu");
            comboBoxBinis.Items.Add("Osmangazi İstasyonu");
            comboBoxBinis.Items.Add("Darıca İstasyonu");
            comboBoxBinis.Items.Add("Gebze İstasyonu");

            comboBoxInis.Items.Add("Halkalı İstasyonu");
            comboBoxInis.Items.Add("Mustafa Kemal İstasyonu");
            comboBoxInis.Items.Add("Küçükçekmece İstasyonu");
            comboBoxInis.Items.Add("Florya İstasyonu");
            comboBoxInis.Items.Add("Florya Akvaryum İstasyonu");
            comboBoxInis.Items.Add("Yeşilköy İstasyonu");
            comboBoxInis.Items.Add("Yeşilyurt İstasyonu");
            comboBoxInis.Items.Add("Ataköy İstasyonu");
            comboBoxInis.Items.Add("Bakırköy İstasyonu");
            comboBoxInis.Items.Add("Yenimahalle İstasyonu");
            comboBoxInis.Items.Add("Zeytinburnu İstasyonu");
            comboBoxInis.Items.Add("Kazlıçeşme İstasyonu");
            comboBoxInis.Items.Add("Yenikapı İstasyonu");
            comboBoxInis.Items.Add("Sirkeci İstasyonu");
            comboBoxInis.Items.Add("Üsküdar İstasyonu");
            comboBoxInis.Items.Add("Ayrılık Çeşmesi İstasyonu");
            comboBoxInis.Items.Add("Söğütlüçeşme İstasyonu");
            comboBoxInis.Items.Add("Feneryolu İstasyonu");
            comboBoxInis.Items.Add("Göztepe İstasyonu");
            comboBoxInis.Items.Add("Erenköy İstasyonu");
            comboBoxInis.Items.Add("Suadiye İstasyonu");
            comboBoxInis.Items.Add("Bostancı İstasyonu");
            comboBoxInis.Items.Add("Küçükyalı İstasyonu");
            comboBoxInis.Items.Add("İdealtepe İstasyonu");
            comboBoxInis.Items.Add("Süreyya Plajı İstasyonu");
            comboBoxInis.Items.Add("Maltepe İstasyonu");
            comboBoxInis.Items.Add("Cevizli İstasyonu");
            comboBoxInis.Items.Add("Atalar İstasyonu");
            comboBoxInis.Items.Add("Başak İstasyonu");
            comboBoxInis.Items.Add("Kartal İstasyonu");
            comboBoxInis.Items.Add("Yunus İstasyonu");
            comboBoxInis.Items.Add("Pendik İstasyonu");
            comboBoxInis.Items.Add("Kaynarca İstasyonu");
            comboBoxInis.Items.Add("Tersane İstasyonu");
            comboBoxInis.Items.Add("Güzelyalı İstasyonu");
            comboBoxInis.Items.Add("Aydıntepe İstasyonu");
            comboBoxInis.Items.Add("İçmeler İstasyonu");
            comboBoxInis.Items.Add("Tuzla İstasyonu");
            comboBoxInis.Items.Add("Çayırova İstasyonu");
            comboBoxInis.Items.Add("Fatih İstasyonu");
            comboBoxInis.Items.Add("Osmangazi İstasyonu");
            comboBoxInis.Items.Add("Darıca İstasyonu");
            comboBoxInis.Items.Add("Gebze İstasyonu");
        }

        private void buttonHesapla_Click(object sender, EventArgs e)
        {
            if(comboBoxBinis.SelectedIndex == -1 || comboBoxInis.SelectedIndex==-1)
            {
                MessageBox.Show("Lütfen istasyon seçimi yapınız.","İstasyon Seçimi !",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            else
            {
                if(comboBoxInis.SelectedIndex<=comboBoxBinis.SelectedIndex)
                {
                    MessageBox.Show("İniş Durağı biniş durağından önce olamaz.", "Durak Seçimi !", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    if(textBoxYolcuSayisi.Text.Trim()=="")
                    {
                        MessageBox.Show("Lütfen Yolcu sayısını giriniz.", "Veri hatası !", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                    else
                    {
                        int yolcuSayisi;
                        if (!int.TryParse(textBoxYolcuSayisi.Text.Trim(), out yolcuSayisi) || yolcuSayisi <= 0)
                        {
                            MessageBox.Show("Yolcu sayısı 1 veya daha büyük bir sayı olmalıdır.", "Veri hatası !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        
                        if(textBoxOgrenciSayisi.Text.Trim()=="")
                        {
                            textBoxOgrenciSayisi.Text = "0";
                        }

                        int ogrenciSayisi;
                        if (!int.TryParse(textBoxOgrenciSayisi.Text.Trim(), out ogrenciSayisi) || ogrenciSayisi < 0)
                        {
                            MessageBox.Show("Öğrenci sayısı 0 veya daha büyük bir sayı olmalıdır.", "Veri hatası !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (ogrenciSayisi > yolcuSayisi)
                        {
                            MessageBox.Show("Öğrenci sayısı yolcu sayısından fazla olamaz.", "Veri hatası !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        int binisDuragi = comboBoxBinis.SelectedIndex;
                        int inisDuragi = comboBoxInis.SelectedIndex;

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

                        labelToplamUcret.Text = toplamFiyat.ToString("0.00") + " TL";
                        labelDurakSayisi.Text = durakSayisi.ToString();

                    }
                }
            }
        }

        private void buttonKapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
