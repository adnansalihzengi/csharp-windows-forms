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

        private void button1_Click(object sender, EventArgs e)
        {


        }

        private void button2_Click(object sender, EventArgs e)
        {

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

            label16.Text = listView1.Items.Count.ToString();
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
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listView1.Items[bulunanIndis].SubItems[1].Text = textBox1.Text;
            listView1.Items[bulunanIndis].SubItems[2].Text = textBox2.Text;
            listView1.Items[bulunanIndis].SubItems[3].Text = comboBox1.SelectedItem.ToString(); ;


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
            
        }
    }
}
