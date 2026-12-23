using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace listboxOrnek2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonEkle_Click(object sender, EventArgs e)
        {
            if(textBoxIsim.Text.Trim()=="")
            {
                MessageBox.Show("Lütfen İsim Giriniz...");
            }
            else
            {
                string isim = textBoxIsim.Text.Trim().ToUpper();

                if (listBoxIsimler.Items.Contains(isim))
                {
                    
                    MessageBox.Show("Aynı isim listede mevcuttur.","Uyarı !",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
                }
                else
                {
                    listBoxIsimler.Items.Add(isim);
                    textBoxIsim.Clear();
                    textBoxIsim.Focus();
                }
            }


            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Random rastgele = new Random();
            int sayi = rastgele.Next(0, 101);
        }

        private void buttonGoster_Click(object sender, EventArgs e)
        {
            MessageBox.Show(listBoxIsimler.Items[2].ToString());
        }
    }
}
