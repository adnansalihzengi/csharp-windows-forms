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

        private void comboBoxSecim_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBoxListe.Items.Clear();
            if (comboBoxSecim.SelectedIndex==0)
            {
                listBoxListe.Items.Add("Ocak");
                listBoxListe.Items.Add("Şubat");
                listBoxListe.Items.Add("Mart");
                listBoxListe.Items.Add("Nisan");
                listBoxListe.Items.Add("Mayıs");
                listBoxListe.Items.Add("Haziran");
                listBoxListe.Items.Add("Temmuz");
                listBoxListe.Items.Add("Ağustos");
                listBoxListe.Items.Add("Eylül");
                listBoxListe.Items.Add("Ekim");
                listBoxListe.Items.Add("Kasım");
                listBoxListe.Items.Add("Aralık");

            }
            else if(comboBoxSecim.SelectedIndex==1)
            {
                listBoxListe.Items.Add("Pazartesi");
                listBoxListe.Items.Add("Salı");
                listBoxListe.Items.Add("Çarşamba");
                listBoxListe.Items.Add("Perşembe");
                listBoxListe.Items.Add("Cuma");
                listBoxListe.Items.Add("Cumartesi");
                listBoxListe.Items.Add("Pazar");
            }
            else if(comboBoxSecim.SelectedIndex==2)
            {
                listBoxListe.Items.Add("23 Eylül");
                listBoxListe.Items.Add("21 Mart");

            }
            else if(comboBoxSecim.SelectedIndex==3)
            {
                listBoxListe.Items.Add("21 Haziran");

            }
            else
            {
                listBoxListe.Items.Add("21 Aralık");
            }
        }
    }
}
