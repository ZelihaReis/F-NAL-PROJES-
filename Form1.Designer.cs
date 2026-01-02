namespace FİNAL_PROJESİ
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.oyun = new System.Windows.Forms.Label();
            this.btnkayıtol = new System.Windows.Forms.Button();
            this.tbxkullaniciadi = new System.Windows.Forms.TextBox();
            this.tbxsifre = new System.Windows.Forms.TextBox();
            this.btngiris = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Colonna MT", 32.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Lime;
            this.label1.Location = new System.Drawing.Point(237, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(282, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "SAYI TAHMİN";
            // 
            // oyun
            // 
            this.oyun.AutoSize = true;
            this.oyun.BackColor = System.Drawing.Color.Transparent;
            this.oyun.Font = new System.Drawing.Font("Colonna MT", 32.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.oyun.ForeColor = System.Drawing.Color.Lime;
            this.oyun.Location = new System.Drawing.Point(294, 93);
            this.oyun.Name = "oyun";
            this.oyun.Size = new System.Drawing.Size(171, 46);
            this.oyun.TabIndex = 1;
            this.oyun.Text = "OYUNU";
            // 
            // btnkayıtol
            // 
            this.btnkayıtol.BackColor = System.Drawing.Color.Black;
            this.btnkayıtol.Font = new System.Drawing.Font("Poor Richard", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnkayıtol.ForeColor = System.Drawing.Color.Lime;
            this.btnkayıtol.Location = new System.Drawing.Point(318, 154);
            this.btnkayıtol.Name = "btnkayıtol";
            this.btnkayıtol.Size = new System.Drawing.Size(105, 33);
            this.btnkayıtol.TabIndex = 3;
            this.btnkayıtol.Text = "KAYIT OL";
            this.btnkayıtol.UseVisualStyleBackColor = false;
            this.btnkayıtol.Click += new System.EventHandler(this.button2_Click);
            // 
            // tbxkullaniciadi
            // 
            this.tbxkullaniciadi.BackColor = System.Drawing.Color.White;
            this.tbxkullaniciadi.ForeColor = System.Drawing.Color.Navy;
            this.tbxkullaniciadi.Location = new System.Drawing.Point(343, 214);
            this.tbxkullaniciadi.Name = "tbxkullaniciadi";
            this.tbxkullaniciadi.Size = new System.Drawing.Size(191, 20);
            this.tbxkullaniciadi.TabIndex = 4;
            // 
            // tbxsifre
            // 
            this.tbxsifre.ForeColor = System.Drawing.Color.Navy;
            this.tbxsifre.Location = new System.Drawing.Point(343, 250);
            this.tbxsifre.Name = "tbxsifre";
            this.tbxsifre.Size = new System.Drawing.Size(191, 20);
            this.tbxsifre.TabIndex = 5;
            this.tbxsifre.UseSystemPasswordChar = true;
            // 
            // btngiris
            // 
            this.btngiris.BackColor = System.Drawing.Color.Lime;
            this.btngiris.Font = new System.Drawing.Font("Poor Richard", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btngiris.ForeColor = System.Drawing.Color.Black;
            this.btngiris.Location = new System.Drawing.Point(302, 298);
            this.btngiris.Name = "btngiris";
            this.btngiris.Size = new System.Drawing.Size(163, 35);
            this.btngiris.TabIndex = 6;
            this.btngiris.Text = "BAŞLA";
            this.btngiris.UseVisualStyleBackColor = false;
            this.btngiris.Click += new System.EventHandler(this.button3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Black;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.Lime;
            this.label2.Location = new System.Drawing.Point(183, 214);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 17);
            this.label2.TabIndex = 7;
            this.label2.Text = "Kullanıcı Adı/Email:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Black;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.Color.Lime;
            this.label3.Location = new System.Drawing.Point(183, 253);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 17);
            this.label3.TabIndex = 8;
            this.label3.Text = "Parola:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Blue;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btngiris);
            this.Controls.Add(this.tbxsifre);
            this.Controls.Add(this.tbxkullaniciadi);
            this.Controls.Add(this.btnkayıtol);
            this.Controls.Add(this.oyun);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label oyun;
        private System.Windows.Forms.Button btnkayıtol;
        private System.Windows.Forms.TextBox tbxkullaniciadi;
        private System.Windows.Forms.TextBox tbxsifre;
        private System.Windows.Forms.Button btngiris;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

