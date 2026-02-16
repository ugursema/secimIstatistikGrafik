
namespace secimIstatistikGrafik
{
    partial class FrmOyGiris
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtIlce = new System.Windows.Forms.TextBox();
            this.txtAparti = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBparti = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCparti = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDparti = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtEparti = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnOyGrs = new System.Windows.Forms.Button();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.btnGrafik = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(22, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "İlçe Ad";
            // 
            // txtIlce
            // 
            this.txtIlce.Location = new System.Drawing.Point(131, 37);
            this.txtIlce.Name = "txtIlce";
            this.txtIlce.Size = new System.Drawing.Size(258, 22);
            this.txtIlce.TabIndex = 1;
            // 
            // txtAparti
            // 
            this.txtAparti.Location = new System.Drawing.Point(131, 111);
            this.txtAparti.Name = "txtAparti";
            this.txtAparti.Size = new System.Drawing.Size(258, 22);
            this.txtAparti.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(22, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 32);
            this.label2.TabIndex = 2;
            this.label2.Text = "A PARTİ";
            // 
            // txtBparti
            // 
            this.txtBparti.Location = new System.Drawing.Point(131, 149);
            this.txtBparti.Name = "txtBparti";
            this.txtBparti.Size = new System.Drawing.Size(258, 22);
            this.txtBparti.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(22, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 32);
            this.label3.TabIndex = 4;
            this.label3.Text = "B PARTİ";
            // 
            // txtCparti
            // 
            this.txtCparti.Location = new System.Drawing.Point(131, 189);
            this.txtCparti.Name = "txtCparti";
            this.txtCparti.Size = new System.Drawing.Size(258, 22);
            this.txtCparti.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(22, 179);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 32);
            this.label4.TabIndex = 6;
            this.label4.Text = "C PARTİ";
            // 
            // txtDparti
            // 
            this.txtDparti.Location = new System.Drawing.Point(131, 224);
            this.txtDparti.Name = "txtDparti";
            this.txtDparti.Size = new System.Drawing.Size(258, 22);
            this.txtDparti.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(22, 214);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 32);
            this.label5.TabIndex = 8;
            this.label5.Text = "D PARTİ";
            // 
            // txtEparti
            // 
            this.txtEparti.Location = new System.Drawing.Point(131, 267);
            this.txtEparti.Name = "txtEparti";
            this.txtEparti.Size = new System.Drawing.Size(258, 22);
            this.txtEparti.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(22, 257);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 32);
            this.label6.TabIndex = 10;
            this.label6.Text = "E PARTİ";
            // 
            // btnOyGrs
            // 
            this.btnOyGrs.Location = new System.Drawing.Point(131, 306);
            this.btnOyGrs.Name = "btnOyGrs";
            this.btnOyGrs.Size = new System.Drawing.Size(258, 29);
            this.btnOyGrs.TabIndex = 12;
            this.btnOyGrs.Text = "Oy Girişi Yap";
            this.btnOyGrs.UseVisualStyleBackColor = true;
            this.btnOyGrs.Click += new System.EventHandler(this.btnOyGrs_Click);
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.Location = new System.Drawing.Point(265, 353);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(124, 29);
            this.btnCikisYap.TabIndex = 13;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = true;
            // 
            // btnGrafik
            // 
            this.btnGrafik.Location = new System.Drawing.Point(131, 353);
            this.btnGrafik.Name = "btnGrafik";
            this.btnGrafik.Size = new System.Drawing.Size(128, 29);
            this.btnGrafik.TabIndex = 14;
            this.btnGrafik.Text = "Grafikler";
            this.btnGrafik.UseVisualStyleBackColor = true;
            this.btnGrafik.Click += new System.EventHandler(this.btnGrafik_Click);
            // 
            // FrmOyGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(456, 450);
            this.Controls.Add(this.btnGrafik);
            this.Controls.Add(this.btnCikisYap);
            this.Controls.Add(this.btnOyGrs);
            this.Controls.Add(this.txtEparti);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtDparti);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtCparti);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtBparti);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtAparti);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtIlce);
            this.Controls.Add(this.label1);
            this.Name = "FrmOyGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.FrmOyGiris_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtIlce;
        private System.Windows.Forms.TextBox txtAparti;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBparti;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCparti;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDparti;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtEparti;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnOyGrs;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.Button btnGrafik;
    }
}

