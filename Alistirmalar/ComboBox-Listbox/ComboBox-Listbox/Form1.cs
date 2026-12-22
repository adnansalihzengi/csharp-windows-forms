using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComboBox_Listbox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (comboBox1.SelectedIndex==0)
            {
                listBox1.Items.Add("Ocak");
                listBox1.Items.Add("Şubat");
                listBox1.Items.Add("Mart");
                listBox1.Items.Add("Nisan");
                listBox1.Items.Add("Mayıs");
                listBox1.Items.Add("Haziran");
                listBox1.Items.Add("Temmuz");
                listBox1.Items.Add("Ağustos");
                listBox1.Items.Add("Eylül");
                listBox1.Items.Add("Ekim");
                listBox1.Items.Add("Kasım");
                listBox1.Items.Add("Aralık");

            }
            else if(comboBox1.SelectedIndex==1)
            {
                listBox1.Items.Add("Pazartesi");
                listBox1.Items.Add("Salı");
                listBox1.Items.Add("Çarşamba");
                listBox1.Items.Add("Perşembe");
                listBox1.Items.Add("Cuma");
                listBox1.Items.Add("Cumartesi");
                listBox1.Items.Add("Pazar");
            }
            else if(comboBox1.SelectedIndex==2)
            {
                listBox1.Items.Add("23 Eylül");
                listBox1.Items.Add("21 Mart");

            }
            else if(comboBox1.SelectedIndex==3)
            {
                listBox1.Items.Add("21 Haziran");

            }
            else
            {
                listBox1.Items.Add("21 Aralık");
            }
        }
    }
}
