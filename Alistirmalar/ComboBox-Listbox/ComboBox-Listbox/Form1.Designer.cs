namespace ComboBox_Listbox
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.comboBoxSecim = new System.Windows.Forms.ComboBox();
            this.listBoxListe = new System.Windows.Forms.ListBox();
            this.labelSecim = new System.Windows.Forms.Label();
            this.labelListe = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // comboBoxSecim
            // 
            this.comboBoxSecim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSecim.FormattingEnabled = true;
            this.comboBoxSecim.Items.AddRange(new object[] {
            "Aylar",
            "Günler",
            "Ekinoks Tarihleri",
            "En uzun gündüz",
            "En uzun gece"});
            this.comboBoxSecim.Location = new System.Drawing.Point(24, 72);
            this.comboBoxSecim.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.comboBoxSecim.Name = "comboBoxSecim";
            this.comboBoxSecim.Size = new System.Drawing.Size(238, 39);
            this.comboBoxSecim.TabIndex = 0;
            this.comboBoxSecim.SelectedIndexChanged += new System.EventHandler(this.comboBoxSecim_SelectedIndexChanged);
            // 
            // listBoxListe
            // 
            this.listBoxListe.FormattingEnabled = true;
            this.listBoxListe.ItemHeight = 31;
            this.listBoxListe.Location = new System.Drawing.Point(302, 72);
            this.listBoxListe.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.listBoxListe.Name = "listBoxListe";
            this.listBoxListe.Size = new System.Drawing.Size(236, 469);
            this.listBoxListe.TabIndex = 1;
            // 
            // labelSecim
            // 
            this.labelSecim.AutoSize = true;
            this.labelSecim.Location = new System.Drawing.Point(26, 25);
            this.labelSecim.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.labelSecim.Name = "labelSecim";
            this.labelSecim.Size = new System.Drawing.Size(195, 32);
            this.labelSecim.TabIndex = 2;
            this.labelSecim.Text = "Seçim Yapınız";
            // 
            // labelListe
            // 
            this.labelListe.AutoSize = true;
            this.labelListe.Location = new System.Drawing.Point(296, 25);
            this.labelListe.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.labelListe.Name = "labelListe";
            this.labelListe.Size = new System.Drawing.Size(98, 32);
            this.labelListe.TabIndex = 3;
            this.labelListe.Text = "Listem";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(565, 570);
            this.Controls.Add(this.labelListe);
            this.Controls.Add(this.labelSecim);
            this.Controls.Add(this.listBoxListe);
            this.Controls.Add(this.comboBoxSecim);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "Form1";
            this.Text = "ComboBox - ListBox";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxSecim;
        private System.Windows.Forms.ListBox listBoxListe;
        private System.Windows.Forms.Label labelSecim;
        private System.Windows.Forms.Label labelListe;
    }
}

