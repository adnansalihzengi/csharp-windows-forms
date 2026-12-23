namespace listboxOrnek2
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
            this.buttonEkle = new System.Windows.Forms.Button();
            this.labelIsimGiris = new System.Windows.Forms.Label();
            this.textBoxIsim = new System.Windows.Forms.TextBox();
            this.listBoxIsimler = new System.Windows.Forms.ListBox();
            this.labelIsimler = new System.Windows.Forms.Label();
            this.buttonGoster = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonEkle
            // 
            this.buttonEkle.Location = new System.Drawing.Point(56, 118);
            this.buttonEkle.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.buttonEkle.Name = "buttonEkle";
            this.buttonEkle.Size = new System.Drawing.Size(150, 56);
            this.buttonEkle.TabIndex = 0;
            this.buttonEkle.Text = "Ekle";
            this.buttonEkle.UseVisualStyleBackColor = true;
            this.buttonEkle.Click += new System.EventHandler(this.buttonEkle_Click);
            // 
            // labelIsimGiris
            // 
            this.labelIsimGiris.AutoSize = true;
            this.labelIsimGiris.Location = new System.Drawing.Point(26, 25);
            this.labelIsimGiris.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.labelIsimGiris.Name = "labelIsimGiris";
            this.labelIsimGiris.Size = new System.Drawing.Size(169, 32);
            this.labelIsimGiris.TabIndex = 1;
            this.labelIsimGiris.Text = "İsim Giriniz :";
            // 
            // textBoxIsim
            // 
            this.textBoxIsim.Location = new System.Drawing.Point(32, 64);
            this.textBoxIsim.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.textBoxIsim.Name = "textBoxIsim";
            this.textBoxIsim.Size = new System.Drawing.Size(196, 38);
            this.textBoxIsim.TabIndex = 2;
            // 
            // listBoxIsimler
            // 
            this.listBoxIsimler.FormattingEnabled = true;
            this.listBoxIsimler.ItemHeight = 31;
            this.listBoxIsimler.Location = new System.Drawing.Point(276, 64);
            this.listBoxIsimler.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.listBoxIsimler.Name = "listBoxIsimler";
            this.listBoxIsimler.Size = new System.Drawing.Size(184, 345);
            this.listBoxIsimler.TabIndex = 3;
            // 
            // labelIsimler
            // 
            this.labelIsimler.AutoSize = true;
            this.labelIsimler.Location = new System.Drawing.Point(270, 17);
            this.labelIsimler.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.labelIsimler.Name = "labelIsimler";
            this.labelIsimler.Size = new System.Drawing.Size(97, 32);
            this.labelIsimler.TabIndex = 1;
            this.labelIsimler.Text = "İsimler";
            // 
            // buttonGoster
            // 
            this.buttonGoster.Location = new System.Drawing.Point(56, 196);
            this.buttonGoster.Margin = new System.Windows.Forms.Padding(6);
            this.buttonGoster.Name = "buttonGoster";
            this.buttonGoster.Size = new System.Drawing.Size(150, 56);
            this.buttonGoster.TabIndex = 0;
            this.buttonGoster.Text = "GÖSTER";
            this.buttonGoster.UseVisualStyleBackColor = true;
            this.buttonGoster.Click += new System.EventHandler(this.buttonGoster_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(510, 451);
            this.Controls.Add(this.listBoxIsimler);
            this.Controls.Add(this.textBoxIsim);
            this.Controls.Add(this.labelIsimler);
            this.Controls.Add(this.labelIsimGiris);
            this.Controls.Add(this.buttonGoster);
            this.Controls.Add(this.buttonEkle);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "Form1";
            this.Text = "Listbox";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonEkle;
        private System.Windows.Forms.Label labelIsimGiris;
        private System.Windows.Forms.TextBox textBoxIsim;
        private System.Windows.Forms.ListBox listBoxIsimler;
        private System.Windows.Forms.Label labelIsimler;
        private System.Windows.Forms.Button buttonGoster;
    }
}

