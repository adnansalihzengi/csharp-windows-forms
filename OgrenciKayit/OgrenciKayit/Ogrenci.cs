using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OgrenciKayit
{
    internal class Ogrenci
    {
        int kayitNo, no;
        string ad, soyad, sinif;

        public int KayitNo { get => kayitNo; set => kayitNo = value; }
        public int No
        {
            get => no;

            set
            {
                if (value <= 0)
                {
                    throw new Exception("Hatalı veri girişi yapıldı.\n 0 veya Eksi bir numara değeri girilemez.");
                }
                else
                    no = value;
            }
        }
        public string Ad { get => ad; set => ad = value; }
        public string Soyad { get => soyad; set => soyad = value; }
        public string Sinif { get => sinif; set => sinif = value; }

       /* public Ogrenci()
        { }*/
        public Ogrenci(int kayitNumarasi, int numara, string adi, string soyadi, string sinifi)
        {
            KayitNo = kayitNumarasi;
            No = numara;
            Ad = adi;
            Soyad = soyadi;
            Sinif = sinifi;
        }
        /*public Ogrenci(string adi)
        {
            Ad = adi;
        }*/
    }
}
